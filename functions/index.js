// PlushCrush Cloud Functions — image-to-3D generation via Tripo.
//
// Flow (see the client's CreateScreen / SquishyToy):
//   1. The app uploads a resized JPEG to Storage (customUploads/{uid}/{id}.jpg),
//      then creates users/{uid}/customCreatures/{id} with
//      { status: 'pending', sourceImageUrl }.
//   2. `generateCustomModel` (below) fires on that doc create. All talk to
//      Tripo happens *here*, server-side — the client never calls Tripo
//      directly. First it spends the player's `generationCredits` (a plain
//      counter on users/{uid}; the client SDK is blocked by firestore.rules
//      from writing that field itself — see below): 1 is granted free per
//      profile at signup, more are bought in the app (Google Play / the
//      App Store; the verifyPurchase function below grants them, and counts
//      them in `paidCredits` too). If the player has none, the job ends at
//      `status: 'blocked'` without ever calling Tripo. Otherwise it hands
//      Tripo the image URL (with the same TRIPO_TASK_OPTS tuning used for
//      every 3D creature, so custom ones run the physics just as smoothly),
//      polls the task to completion, downloads the resulting GLB, stores it
//      at customModels/{uid}/{id}.glb, and patches the doc with
//      { status: 'ready', modelUrl, modelPath }. A credit is refunded if the
//      job fails for any reason that isn't the player's fault (low platform
//      balance, a Tripo-side error, a timeout) — it's only ever *kept* spent
//      on a real `ready` result.
//   3. The app watches the doc; once `ready` the creature plays on the 3D
//      squish rig (SquishyToy loads modelUrl and runs the same soft-body
//      physics as the built-in 3D creatures — nothing is baked into the GLB).
//
// Tripo billing is PREPAID ("pay-before-you-go" — their own term), not
// auto-charged: a task simply fails once the balance runs out, and nothing
// refills it automatically. `checkTripoBalance` (below) is the safety net —
// it polls the balance on a schedule and stops new generations *before* they
// fail on the player, instead of after.
//
// Verified against the live API (2026-09-19):
//   - Task create/poll:  https://api.tripo3d.ai/v2/openapi/task[/{id}]
//   - Account balance:   https://openapi.tripo3d.ai/v3/account/balance
//   (different hosts — this is correct, not a typo; Tripo runs task
//   generation and account management on separate API surfaces.)
//
// `model_version` must be one of Tripo's current H3 versions (their docs
// only list v3.0-20250812 / v3.1-20260211 now) — the old 'v2.5-20250123'
// this used to be pinned to is stale enough that it silently ignored
// `face_limit` and produced a ~101k-triangle mesh for a custom creature
// instead of the intended ~10k, which is what actually made that specific
// toy laggy on-device (see the per-frame weld/normal cost in SquishyToy.js's
// tickPhysics — it scales with the real mesh, not with what we asked for).
// On the current model version, `face_limit` alone is a real ceiling via
// ordinary decimation — see the tuning section below for why
// `smart_low_poly` was tried and deliberately dropped.
//
// Setup:
//   cd functions && npm install
//   firebase functions:secrets:set TRIPO_API_KEY      # paste your Tripo key
//   firebase deploy --only functions,firestore:rules,storage
//
// Node 20 has global fetch/Blob/crypto — no node-fetch needed.

const { onDocumentWritten } = require('firebase-functions/v2/firestore');
const { onSchedule } = require('firebase-functions/v2/scheduler');
const { defineSecret } = require('firebase-functions/params');
const { setGlobalOptions } = require('firebase-functions/v2');
const logger = require('firebase-functions/logger');
const admin = require('firebase-admin');
const { randomUUID } = require('crypto');
const { spendCredit } = require('./purchases');

admin.initializeApp();
setGlobalOptions({ region: 'us-central1', maxInstances: 10 });

// The creature maker is off (2027-01-01, the user: "for now, no option to create a creature"): every new account gets
// one free creature and Tripo is paid for each, while the Unity app doesn't offer it. Nothing is asked of Tripo while
// this is false. Back on: true here, and the rules that go with it (firestore.rules customCreatures, storage.rules
// customUploads), then deploy functions, firestore:rules and storage.
const CREATOR_ON = false;
const CREATOR_OFF_MESSAGE = 'Making your own squishy is closed for now. You have not been charged.';

const TRIPO_API_KEY = defineSecret('TRIPO_API_KEY');
const TRIPO_TASK_BASE = 'https://api.tripo3d.ai/v2/openapi';
const TRIPO_ACCOUNT_BASE = 'https://openapi.tripo3d.ai/v3';

// --- tuning ---------------------------------------------------------------
// Tripo model tier + generation options. `face_limit` keeps the GLB small
// enough that the on-device adjacency build + per-frame physics stay smooth
// (computeVertexNormals + weldNormals in tickPhysics scale with mesh size) —
// 2500 matches the premade roster's own target polycount.
//
// `smart_low_poly` was tried alongside face_limit (2026-09-19) and made
// quality on a detailed/fuzzy-textured source photo (a piped-icing plush
// penguin) collapse into a crude cone shape instead of the actual silhouette
// — Tripo's own docs describe it as forcing "hand-crafted" retopology, which
// at only 2500 faces has too little budget to preserve high-frequency detail
// and instead mangles the shape. Deliberately left off: plain `face_limit`
// on its own is still a real ceiling on v3.x (unlike the stale v2.5 this
// used to be pinned to, which ignored it outright), just via ordinary
// decimation instead of forced retopology — shape-preserving, not just
// triangle-count-preserving.
// `quad` is left unset (defaults to false), which is triangle topology.
const TRIPO_MODEL_VERSION = 'v3.0-20250812';
const TRIPO_TASK_OPTS = { texture: true, pbr: true, face_limit: 2500, auto_size: true };
// How many custom creatures a single user may generate per rolling 24h.
const DAILY_LIMIT = 10;
// Poll cadence / ceiling (image-to-model is typically 30–90s).
const POLL_MS = 3000;
const POLL_MAX = 170; // ~8.5 min

// image_to_model with texture+pbr on H3 runs ~30–60 credits per Tripo's own
// pricing table; this is a safety margin above the worst case. Below this,
// generateCustomModel refuses new jobs (status: 'capacity') instead of
// letting the player wait through a poll that's doomed to fail on credit.
const MIN_CREDITS_PER_JOB = 80;
// checkTripoBalance flags this as "getting low" well before it's actually 0,
// so there's lead time to top up (see functions/index.js's header comment).
const LOW_BALANCE_ALERT_CREDITS = 1000; // ≈ 15–30 generations of runway

const STATUS_DOC = 'system/tripoStatus';
const CAPACITY_MESSAGE = "We're topping up 3D credits — try again shortly. You have not been charged.";
// Every profile is born with one free generation (see createUserProfile in
// src/firebase/firestore.js); further ones are bought — see the header
// comment above.
const NO_CREDIT_MESSAGE = 'No creature generations available. Purchase one to create another squishy.';

// One credit spent from a profile snapshot — see spendCredit in
// purchases.js (a bought credit goes first).
const spendCreditUpdate = (snap) => spendCredit(snap.exists ? snap.data() : {});

// --- balance watcher --------------------------------------------------
// Runs hourly. Writes the live balance to Firestore (so generateCustomModel
// can check it cheaply, and so you can glance at it) and logs at ERROR
// severity when it's low — wire a Cloud Logging alert on that to get pinged
// (Console → Logging → create alert on `severity=ERROR AND
// jsonPayload.message=~"Tripo balance low"`, or on this function's logs).
exports.checkTripoBalance = onSchedule(
  { schedule: 'every 60 minutes', secrets: [TRIPO_API_KEY] },
  async () => {
    if (!CREATOR_ON) return;
    const res = await fetch(`${TRIPO_ACCOUNT_BASE}/account/balance`, {
      headers: { Authorization: `Bearer ${TRIPO_API_KEY.value()}` },
    });
    const body = await res.json();
    if (!res.ok || body.code !== 0) {
      logger.error('checkTripoBalance: could not read balance', body);
      return;
    }
    const balance = body.data.balance;
    const low = balance < LOW_BALANCE_ALERT_CREDITS;
    await admin
      .firestore()
      .doc(STATUS_DOC)
      .set(
        { balance, frozen: body.data.frozen, low, checkedAt: admin.firestore.FieldValue.serverTimestamp() },
        { merge: true }
      );
    if (low) {
      logger.error(`Tripo balance low: ${balance} credits left (alert threshold ${LOW_BALANCE_ALERT_CREDITS}) — top up soon.`);
    } else {
      logger.info(`Tripo balance OK: ${balance} credits`);
    }
  }
);

exports.generateCustomModel = onDocumentWritten(
  {
    document: 'users/{uid}/customCreatures/{id}',
    secrets: [TRIPO_API_KEY],
    timeoutSeconds: 540,
    memory: '512MiB',
  },
  async (event) => {
    const before = event.data?.before?.data();
    const after = event.data?.after?.data();
    if (!after) return; // deleted
    const { uid, id } = event.params;
    if (!CREATOR_ON) {
      // (no credit spent; the rules don't let the app write one either: this is for one already on its way)
      if (after.status === 'pending') await event.data.after.ref.set({ status: 'blocked', error: CREATOR_OFF_MESSAGE }, { merge: true });
      return;
    }
    const userRef = admin.firestore().doc(`users/${uid}`);

    // Assemble-path creatures are born 'ready' client-side straight away —
    // no Tripo call, nothing else below this ever touches them — so without
    // this branch a fresh one would never spend the generation credit the
    // client's CREATE button already gated on, leaving "1 free generation"
    // incorrectly still showing as available after it was used. The client
    // already prevents pressing CREATE at 0 credits, so this is bookkeeping
    // to match that, not a gate — clamp at 0 instead of letting a rare
    // double-tap race go negative.
    if (!before && after.status === 'ready' && !after.sourceImageUrl) {
      await admin.firestore().runTransaction(async (tx) => {
        const update = spendCreditUpdate(await tx.get(userRef));
        if (update) tx.set(userRef, update, { merge: true });
      });
      return;
    }

    // Run once when the job enters 'pending' (initial create or a retry) and
    // has a source image. Assemble-path creatures are handled above.
    if (after.status !== 'pending' || !after.sourceImageUrl) return;
    if (before && before.status === 'pending') return; // already handled / no-op write

    const ref = event.data.after.ref;
    const data = after;
    const patch = (fields) => ref.set(fields, { merge: true });
    const headers = {
      Authorization: `Bearer ${TRIPO_API_KEY.value()}`,
      'Content-Type': 'application/json',
    };
    // set by the spend below: whether the credit used was a bought one
    let spentPaid = false;
    const refundCredit = () =>
      userRef
        .set(
          {
            generationCredits: admin.firestore.FieldValue.increment(1),
            ...(spentPaid ? { paidCredits: admin.firestore.FieldValue.increment(1) } : {}),
          },
          { merge: true }
        )
        .catch((e) => logger.error(`[${uid}/${id}] credit refund failed`, e));

    try {
      // --- rate limit --------------------------------------------------
      const since = admin.firestore.Timestamp.fromMillis(Date.now() - 24 * 60 * 60 * 1000);
      const recent = await admin
        .firestore()
        .collection(`users/${uid}/customCreatures`)
        .where('createdAt', '>=', since)
        .count()
        .get();
      if (recent.data().count > DAILY_LIMIT) {
        await patch({ status: 'failed', error: 'Daily creation limit reached — try again tomorrow.' });
        return;
      }

      // --- spend a generation credit --------------------------------------
      // Atomic so two jobs created back-to-back can't both spend the same
      // last credit. Missing field (profile predates this system) defaults
      // to the same one-free-generation every profile is meant to start
      // with (see createUserProfile). This is the ONLY gate that decides
      // whether Tripo ever gets called — everything below it either
      // succeeds (credit stays spent) or refunds via refundCredit().
      const hasCredit = await admin.firestore().runTransaction(async (tx) => {
        const update = spendCreditUpdate(await tx.get(userRef));
        if (!update) return false;
        spentPaid = 'paidCredits' in update;
        tx.set(userRef, update, { merge: true });
        return true;
      });
      if (!hasCredit) {
        await patch({ status: 'blocked', error: NO_CREDIT_MESSAGE });
        return;
      }

      // --- balance guard -------------------------------------------------
      // Cheap Firestore read against checkTripoBalance's last snapshot — fail
      // fast with a friendly status instead of burning a poll cycle on a job
      // that's going to hit "insufficient credit" anyway. If the watcher
      // hasn't run yet (fresh deploy), there's no doc and we proceed —
      // Tripo's own error (below) is still the final backstop.
      const statusSnap = await admin.firestore().doc(STATUS_DOC).get();
      if (statusSnap.exists && statusSnap.data().balance < MIN_CREDITS_PER_JOB) {
        await refundCredit();
        await patch({ status: 'capacity', error: CAPACITY_MESSAGE });
        return;
      }

      await patch({ status: 'running', progress: 0 });

      // --- 1. create the Tripo task ----------------------------------------
      const createRes = await fetch(`${TRIPO_TASK_BASE}/task`, {
        method: 'POST',
        headers,
        body: JSON.stringify({
          type: 'image_to_model',
          model_version: TRIPO_MODEL_VERSION,
          file: { type: 'jpg', url: data.sourceImageUrl },
          ...TRIPO_TASK_OPTS,
        }),
      });
      const create = await createRes.json();
      if (create.code === 2010) {
        // "You don't have enough credit to create this task" — Tripo froze
        // nothing for a failed create, so no Tripo credit was spent, but we
        // did spend the player's generation credit above — give it back.
        // Surface the same friendly capacity state as the pre-check above.
        await refundCredit();
        await patch({ status: 'capacity', error: CAPACITY_MESSAGE });
        return;
      }
      if (!createRes.ok || create.code !== 0 || !create.data?.task_id) {
        throw new Error(`Tripo create task failed: ${JSON.stringify(create)}`);
      }
      const taskId = create.data.task_id;
      await patch({ tripoTaskId: taskId });
      logger.info(`[${uid}/${id}] Tripo task ${taskId} created`);

      // --- 2. poll to completion -----------------------------------------
      let output = null;
      for (let i = 0; i < POLL_MAX; i++) {
        await sleep(POLL_MS);
        const t = await (await fetch(`${TRIPO_TASK_BASE}/task/${taskId}`, { headers })).json();
        const d = t.data || {};
        if (typeof d.progress === 'number') await patch({ progress: d.progress });
        if (d.status === 'success') {
          output = d.output || {};
          break;
        }
        if (['failed', 'cancelled', 'unknown', 'banned', 'expired'].includes(d.status)) {
          throw new Error(`Tripo task ${d.status}`);
        }
      }
      const glbUrl = output && (output.pbr_model || output.model || output.base_model);
      if (!glbUrl) throw new Error('Tripo task did not return a model URL in time');

      // --- 3. download the GLB (its URL expires within minutes) ----------
      const glbRes = await fetch(glbUrl);
      if (!glbRes.ok) throw new Error(`GLB download failed: ${glbRes.status}`);
      const glb = Buffer.from(await glbRes.arrayBuffer());
      logger.info(`[${uid}/${id}] GLB downloaded (${(glb.length / 1024 / 1024).toFixed(2)} MB)`);

      // --- 4. store it in our own bucket with a download token ----------
      const token = randomUUID();
      const modelPath = `customModels/${uid}/${id}.glb`;
      const bucket = admin.storage().bucket();
      await bucket.file(modelPath).save(glb, {
        resumable: false,
        contentType: 'model/gltf-binary',
        metadata: { metadata: { firebaseStorageDownloadTokens: token } },
      });
      const modelUrl =
        `https://firebasestorage.googleapis.com/v0/b/${bucket.name}/o/` +
        `${encodeURIComponent(modelPath)}?alt=media&token=${token}`;

      // --- 5. done -----------------------------------------------------
      await patch({ status: 'ready', progress: 100, modelUrl, modelPath, error: admin.firestore.FieldValue.delete() });
      logger.info(`[${uid}/${id}] ready`);
    } catch (err) {
      logger.error(`[${uid}/${id}] generation failed`, err);
      // Whatever failed here happened after the credit was spent (the
      // daily-limit and no-credit exits above return before this point) and
      // isn't the player's fault — give the credit back.
      await refundCredit();
      await patch({ status: 'failed', error: String((err && err.message) || err) });
    }
  }
);

const sleep = (ms) => new Promise((r) => setTimeout(r, ms));

// --- Daily Spin ---------------------------------------------------------
// One free spin of the wheel per calendar day (the player's own day — the
// app sends its UTC offset). The server rolls the prize and hands it out in
// the same transaction, so the app can't grant itself gems (firestore.rules
// stops the client writing `lastSpinDay`, `spins` and `wheelJackpot`, and
// the squad economy's fields). Rules and odds live in dailySpin.js. The app
// calls this over plain HTTPS with its ID token
// (src/firebase/callFunction.js), so it needs no extra native module.
//
// `bonus: true` is "Watch ad, spin again", paid with a rewarded video the
// app played: allowed after the day's free spin, MAX_AD_SPINS a day.
//
// Returns { already: true } if today's spin is used (or, for a bonus spin,
// the day's video spin), otherwise the prize:
// { index, kind: 'coins' | 'gems' | 'chest', amount, jackpot? } — a chest
// (2026-11-17, one Common chest of today's first HOT group) is opened here
// and comes with `size` and `chest`: the group chest's result, for the
// app's chest smash (as a level road chest's).
//
// A profile that hasn't made a squad move yet gets its starting gems first
// (squad.withStart), or a gems prize would stand in for them.
const { onCall, HttpsError } = require('firebase-functions/v2/https');
const { FieldValue, Timestamp, FieldPath } = require('firebase-admin/firestore');
const { rollWheel, isChest, dayKey, spinOutcome, spinAllowed } = require('./dailySpin');
const { runReminders } = require('./reminders-run');
// (config/roster, offers, levels, invite: kept a minute, configNow.js)
const configNow = require('./configNow').makeConfigNow({ db: () => admin.firestore() });
const { withStart, hiddenOf, allOut, setRewardsOf, copiesOf, rainbowOf } = require('./squad');

exports.spinWheel = onCall(async (request) => {
  const uid = request.auth && request.auth.uid;
  if (!uid) throw new HttpsError('unauthenticated', 'Sign in to spin.');
  const db = admin.firestore();
  const day = dayKey(Date.now(), request.data && request.data.tzOffsetMinutes);
  const bonus = !!(request.data && request.data.bonus);
  const index = rollWheel();
  // the chest slice: what a squad chest move reads first (config/roster: the
  // creatures that are out)
  let chestArgs = {};
  if (isChest(index)) {
    const rosterCfg = await configNow('roster');
    const hidden = hiddenOf(rosterCfg);
    chestArgs = {
      hidden,
      artIds: allOut(hidden),
      setRewards: setRewardsOf(rosterCfg),
      need: copiesOf(rosterCfg),
      rainbow: rainbowOf(rosterCfg),
    };
  }

  const userRef = db.collection('users').doc(uid);
  return db.runTransaction(async (tx) => {
    const snap = await tx.get(userRef);
    if (!snap.exists) throw new HttpsError('failed-precondition', 'No profile.');
    const allowed = spinAllowed(snap.data(), day, bonus);
    if (!allowed) return { already: true, day, bonus };

    const begun = withStart(snap.data());
    const { result, changes } = spinOutcome({ day, index, p: begun.p, chestArgs });
    // (a chest's fields first: whole values, as the squad moves write them)
    const update = { ...begun.set, ...(changes.set || {}), ...allowed, spins: FieldValue.increment(changes.spins) };
    if (changes.coins) {
      update.coins = FieldValue.increment(changes.coins);
      update.totalEarned = FieldValue.increment(changes.coins);
    }
    if (changes.gems) update.gems = (Number(begun.p.gems) || 0) + changes.gems;
    if (changes.jackpot) update.wheelJackpot = true;
    tx.update(userRef, update);
    logger.info(`[${uid}] daily spin ${day}${bonus ? ' (video)' : ''}: ${result.amount} ${result.kind}`, result);
    return result;
  });
});

// --- The squad economy: chests, gems, the collection -------------------------
//
// One callable for every move (the rules: squad.js). The app sends
// { move, ...args, tzOffsetMinutes }; the move runs in a transaction on the
// player's profile and the result goes back. Chests can only drop creatures
// that have art (the catalog's numbered creature docs) and are out (not on
// config/roster's hidden list: squad.js HIDDEN).
const squad = require('./squad');

exports.squad = onCall(async (request) => {
  const uid = request.auth && request.auth.uid;
  if (!uid) throw new HttpsError('unauthenticated', 'Sign in first.');
  const data = request.data || {};
  const fn = squad.MOVES[data.move];
  if (!fn) throw new HttpsError('invalid-argument', 'Unknown move.');
  const db = admin.firestore();
  const day = dayKey(Date.now(), data.tzOffsetMinutes);
  const needsRoster = ['buyChest', 'openChest', 'groupChest', 'freeChest', 'adChest', 'dealChest', 'passClaim', 'streakClaim', 'rainbowChest'].includes(data.move);
  // the season pass, the 7-day streak and the gem jar read what config/offers sets, the
  // level road what config/levels does
  const needsOffers = ['passClaim', 'streakClaim', 'jarVideo', 'jarClaim'].includes(data.move);
  const needsLevels = ['levelClaim', 'levelClaimAll'].includes(data.move);
  const [offersCfg, levelsCfg, rosterCfg] = await Promise.all([
    needsOffers ? configNow('offers') : null, needsLevels ? configNow('levels') : null, needsRoster ? configNow('roster') : null,
  ]);
  const hidden = squad.hiddenOf(rosterCfg);
  const artIds = needsRoster ? squad.allOut(hidden) : [];
  const args = {
    tier: String(data.tier || ''),
    deal: !!data.deal,
    id: String(data.id ?? ''),
    f: String(data.f || ''),
    i: Number(data.i),
    reward: data.reward && typeof data.reward === 'object' ? { kind: String(data.reward.kind || ''), amount: Number(data.reward.amount) || 0 } : null,
    // a group chest (REDESIGN_V6 step 5)
    group: String(data.group || ''),
    size: String(data.size || ''),
    now: Date.now(),
    offers: offersCfg,
    levels: levelsCfg,
    day,
    artIds,
    hidden,
    setRewards: squad.setRewardsOf(rosterCfg),
    // how many copies unlock a creature (config/roster, else squad.js COPIES)
    need: squad.copiesOf(rosterCfg),
    // Rainbow chests earned or sold (config/roster, else squad.js RAINBOW)
    rainbow: squad.rainbowOf(rosterCfg),
  };

  const userRef = db.collection('users').doc(uid);
  return db.runTransaction(async (tx) => {
    const snap = await tx.get(userRef);
    if (!snap.exists) throw new HttpsError('failed-precondition', 'No profile.');
    const begun = squad.withStart(snap.data());
    const out = fn(begun.p, { ...args, createdMs: snap.createTime ? snap.createTime.toMillis() : null });
    if (out.error) {
      if (Object.keys(begun.set).length) tx.update(userRef, begun.set);
      return { error: out.error };
    }
    const update = { ...begun.set, ...out.set };
    if (Object.keys(update).length) tx.update(userRef, update);
    logger.info(`[${uid}] squad ${data.move}`, out.result);
    return out.result;
  });
});

// --- Starting the game (start.js, 2027-01-01): no registration --------------------
//
// The app signs in by itself (Google Play Games, or a guest's account) and sends what it asked a new player:
// { birthday: 'YYYY-MM-DD', nickname, friend: a creature id, tzOffsetMinutes }. The profile is made here. Answers
// { ok: true }, or { error: 'birthday' | 'nickname' | 'friend' }. A player from before sends only their birthday.
const { startWith } = require('./start');

exports.startGame = onCall(async (request) => {
  const uid = request.auth && request.auth.uid;
  if (!uid) throw new HttpsError('unauthenticated', 'Sign in first.');
  const data = request.data || {};
  const db = admin.firestore();
  const hidden = squad.hiddenOf(await configNow('roster'));
  const day = dayKey(Date.now(), data.tzOffsetMinutes);
  const userRef = db.collection('users').doc(uid);
  return db.runTransaction(async (tx) => {
    const snap = await tx.get(userRef);
    const p = snap.exists ? snap.data() : null;
    const out = startWith(p, data, { day, hidden });
    if (out.error) return { error: out.error };
    if (out.set) tx.update(userRef, out.set);
    else if (out.make) {
      // (Developer mode's reset leaves what was paid for: testWallet)
      const { fresh, ...kept } = p || {};
      tx.set(userRef, { ...kept, ...newProfile(out.make), ...keptPaid(kept) });
      logger.info(`[${uid}] a new player, with ${squad.BY_ID[out.make.friend].name}`);
    }
    return { ok: true };
  });
});

// --- Squish Time's coins (squishPay.js) ----------------------------------------
//
// The app sends a visit once it's over: { id, coins, ms, boosts }. Paid if that many can be earned in that time with those
// multipliers; if not, none of it and { error: 'failed' }, which doesn't say why (the log does).
const { checkVisit } = require('./squishPay');

exports.squishEnd = onCall(async (request) => {
  const uid = request.auth && request.auth.uid;
  if (!uid) throw new HttpsError('unauthenticated', 'Sign in first.');
  const data = request.data || {};
  const db = admin.firestore();
  const userRef = db.collection('users').doc(uid);
  const out = await db.runTransaction(async (tx) => {
    const snap = await tx.get(userRef);
    if (!snap.exists) throw new HttpsError('failed-precondition', 'No profile.');
    const r = checkVisit(snap.data(), data, { now: Date.now(), createdMs: snap.createTime.toMillis() });
    if (r.pay === undefined) return r;
    tx.update(userRef, {
      coins: FieldValue.increment(r.pay), totalEarned: FieldValue.increment(r.pay),
      squishPaid: r.paid, earn: { at: Timestamp.fromMillis(r.earn.at), n: r.earn.n },
    });
    return r;
  });
  if (out.refused) {
    logger.warn(`[${uid}] squish refused: ${out.refused}`, { coins: data.coins, ms: data.ms, boosts: data.boosts });
    return { error: 'failed' };
  }
  return { coins: out.pay || 0 };
});

// --- Invite friends (invites.js: the rules and what can be set in config/invite) ---
//
// `move`: 'status' (the player's code, made the first time; how many friends came with it), 'use' { code } (a new
// player types a friend's code: their gift) and 'claim' { n } (the prize for n friends). Every answer has `status`; a
// prize given has `prize` ({ kind: 'coins' | 'gems', n } or { kind: 'chest', chest }), a rule that says no { error }.
const invites = require('./invites');
const { randomInt } = require('crypto');

exports.invite = onCall(async (request) => {
  const uid = request.auth && request.auth.uid;
  if (!uid) throw new HttpsError('unauthenticated', 'Sign in first.');
  const data = request.data || {};
  const move = String(data.move || '');
  if (!['status', 'use', 'claim'].includes(move)) throw new HttpsError('invalid-argument', 'Unknown move.');
  const db = admin.firestore();
  const users = db.collection('users');
  const codes = db.collection('inviteCodes');
  const userRef = users.doc(uid);
  const tester = !!(request.auth.token && request.auth.token.tester === true);
  const pays = move !== 'status';
  const [cfg, levels, rosterCfg] = await Promise.all([configNow('invite'), configNow('levels'), pays ? configNow('roster') : null]);
  const hidden = squad.hiddenOf(rosterCfg);
  const now = Date.now();
  const args = {
    now,
    day: dayKey(now, data.tzOffsetMinutes),
    artIds: pays ? squad.allOut(hidden) : [],
    hidden,
    setRewards: squad.setRewardsOf(rosterCfg),
    need: squad.copiesOf(rosterCfg),
    rainbow: squad.rainbowOf(rosterCfg),
  };
  const code = move === 'use' ? invites.cleanCode(data.code) : null;

  return db.runTransaction(async (tx) => {
    // (a transaction reads everything before it writes)
    const snap = await tx.get(userRef);
    if (!snap.exists) throw new HttpsError('failed-precondition', 'No profile.');
    const begun = squad.withStart(snap.data());
    let p = begun.p;
    const set = { ...begun.set };
    const createdMs = snap.createTime ? snap.createTime.toMillis() : null;
    let fresh = null;
    if (!(p.invite && p.invite.code)) {
      for (let i = 0; i < 5 && !fresh; i++) {
        const c = invites.newCode(randomInt);
        if (!(await tx.get(codes.doc(c))).exists) fresh = c;
      }
      if (!fresh) throw new HttpsError('aborted', 'Try again.');
      p = { ...p, invite: { ...(p.invite || {}), code: fresh } };
      set.invite = p.invite;
    }
    // (a new code has no friends yet)
    const came = fresh ? [] : (await tx.get(users.where('invite.from', '==', p.invite.code).select('pxp', 'lobby', 'col', 'ownedIds', 'invite.at').limit(500))).docs.map((d) => d.data());
    const friends = invites.countFriends(came, cfg, levels);

    let out = null;
    if (move === 'use') {
      const codeSnap = code ? await tx.get(codes.doc(code)) : null;
      const ownerSnap = codeSnap && codeSnap.exists ? await tx.get(users.doc(codeSnap.data().uid)) : null;
      out = invites.useCode(p, { cfg, code, owner: ownerSnap && ownerSnap.exists ? ownerSnap.data() : null, now, createdMs, tester });
    } else if (move === 'claim') out = invites.claimStep(p, { cfg, n: data.n, ready: friends.ready });

    let prize = null;
    if (out && !out.error) {
      set.invite = out.invite;
      if (out.prize) {
        const r = { ...out.prize, n: out.prize.x };
        const g = squad.giveReward(p, r, squad.prizeGroup(r, args.day, hidden), args);
        if (!g) throw new HttpsError('internal', 'No such prize.');
        Object.assign(set, g.set);
        prize = g.result;
      }
      p = { ...p, invite: out.invite };
    }
    if (fresh) tx.create(codes.doc(fresh), { uid, at: FieldValue.serverTimestamp() });
    if (Object.keys(set).length) tx.update(userRef, set);
    if (move !== 'status') logger.info(`[${uid}] invite ${move}`, out && out.error ? { error: out.error } : { prize: prize && prize.kind });
    return { ...(out && out.error ? { error: out.error } : {}), prize, status: invites.statusOf(p, { cfg, friends, now, createdMs, tester }) };
  });
});

// --- In-app purchases -------------------------------------------------------
//
// The app sends every Google Play / App Store purchase to verifyPurchase
// (the handler and its rules: verifyPurchase.js, purchases.js). Here it's
// wired to the real stores.
//
// Setup, Google Play (once): enable the "Google Play Android Developer API"
// in this Firebase project's Google Cloud console, and in the Play Console →
// Users and permissions, invite the functions' service account (the Compute
// Engine default one, PROJECT_NUMBER-compute@developer.gserviceaccount.com)
// with "View financial data" and "Manage orders and subscriptions".
//
// Setup, App Store (once): set APPLE_APP_ID to the app's numeric Apple ID
// (App Store Connect → the app → App Information), e.g. in functions/.env:
//   APPLE_APP_ID=1234567890
// Apple signs every StoreKit 2 transaction; they're checked against Apple's
// root certificate (apple/AppleRootCA-G3.cer, from
// https://www.apple.com/certificateauthority/), with online revocation
// checks. Sandbox purchases (TestFlight, sandbox testers) verify without the
// app id; live ones need it.
const fs = require('fs');
const path = require('path');
const { GoogleAuth } = require('google-auth-library');
const { defineString } = require('firebase-functions/params');
const { PACKAGE_NAME } = require('./purchases');
const { makeVerifyPurchase, makeVerifyApple, makeTestPurchase } = require('./verifyPurchase');

const APPLE_APP_ID = defineString('APPLE_APP_ID', { default: '' });
const playAuth = new GoogleAuth({ scopes: ['https://www.googleapis.com/auth/androidpublisher'] });

async function playApi(tokenPath, method = 'GET', packageName = PACKAGE_NAME) {
  const client = await playAuth.getClient();
  const url = `https://androidpublisher.googleapis.com/androidpublisher/v3/applications/${packageName}/purchases/products/${tokenPath}`;
  const res = await client.request({ url, method, data: method === 'POST' ? {} : undefined, validateStatus: () => true });
  if (res.status >= 300) {
    const err = new Error(`Play API ${method} ${tokenPath.split('/')[0]}: HTTP ${res.status} ${JSON.stringify(res.data && res.data.error && res.data.error.message)}`);
    err.status = res.status;
    throw err;
  }
  return res.data || {};
}

let appleRoots = null;
const verifyApple = makeVerifyApple({
  roots: () => (appleRoots = appleRoots || [fs.readFileSync(path.join(__dirname, 'apple', 'AppleRootCA-G3.cer'))]),
  appAppleId: () => APPLE_APP_ID.value(),
});

exports.verifyPurchase = onCall(
  makeVerifyPurchase({ db: admin.firestore(), FieldValue, HttpsError, logger, playApi, verifyApple })
);

// --- game config (the in-app game's creatures, animations, house items) -------------
// The admin edits gameCreatures/*, gameItems/* and config/animations in the console (see gameConfig.js). Each edit
// only marks config/gameDirty; once a minute, if something changed, config/game (the one small doc the app reads)
// is rebuilt. A burst of edits (or a re-seed of ~900 docs) costs one rebuild, and the app sees it within a minute.
const { rebuildGameConfig } = require('./gameConfig');
const markGameDirty = () => admin.firestore().doc('config/gameDirty').set({ at: FieldValue.serverTimestamp() });
exports.gameCreatureWritten = onDocumentWritten('gameCreatures/{key}', markGameDirty);
exports.gameItemWritten = onDocumentWritten('gameItems/{itemId}', markGameDirty);
exports.gameAnimationsWritten = onDocumentWritten('config/animations', markGameDirty);
// config/rev { n }: moved whenever a config document the app reads at its start changes. The app keeps those on the phone
// and reads only this one while it stands still (unity UserData.ReadConfig): one read a start, not seven. Made by the
// first rebuild below; taken away by hand, the app reads them all every time.
const APP_CONFIG = ['foods', 'hiddenGames', 'levels', 'offers', 'pricing', 'roster', 'weather'];
const moveConfigRev = () => admin.firestore().doc('config/rev').set({ n: FieldValue.increment(1) }, { merge: true });
exports.configWritten = onDocumentWritten('config/{doc}', async (event) => {
  if (APP_CONFIG.includes(event.params.doc)) await moveConfigRev();
});
let revThere = false;
exports.rebuildGameConfig = onSchedule('every 1 minutes', async () => {
  const db = admin.firestore();
  if (!revThere) {
    if (!(await db.doc('config/rev').get()).exists) await moveConfigRev();
    revThere = true;
  }
  const dirty = await db.doc('config/gameDirty').get();
  if (!dirty.exists) return;
  const at = dirty.data().at;
  const live = await rebuildGameConfig(db, FieldValue);
  // only clear the flag if no edit came in while rebuilding (else the next run picks it up)
  await db.runTransaction(async (tx) => {
    const now = await tx.get(db.doc('config/gameDirty'));
    if (now.exists && now.data().at && at && now.data().at.isEqual(at)) tx.delete(db.doc('config/gameDirty'));
  });
  logger.info('config/game rebuilt', { creatures: Object.keys(live.creatures).length, items: Object.keys(live.items).length, animsOff: live.animsOff.length });
});

// --- Social sign-in: Google, Facebook, TikTok (REDESIGN_V6 step 8) -----------
//
// One web flow for all three (the rules and pages: oauth.js). The browser
// opens /oauth/start?provider=…; the provider sends it back to
// /oauth/callback; the player comes back to the app with a custom token for
// the Firebase user `<provider>:<id>` (made, with a profile, the first time).
// Setup (once per provider): its client id + secret in Firestore
// secrets/oauth (tools/admin/oauth.mjs), with this redirect URI registered at
// the provider:
//   https://us-central1-squishy-app-61445.cloudfunctions.net/oauth/callback
// and the functions' service account allowed to sign tokens ("Service
// Account Token Creator" on itself, in Google Cloud IAM).
const { onRequest } = require('firebase-functions/v2/https');
const oauth = require('./oauth');

const FUNCTIONS_URL = 'https://us-central1-squishy-app-61445.cloudfunctions.net';
const OAUTH_REDIRECT = `${FUNCTIONS_URL}/oauth/callback`;

async function oauthFetch(req) {
  const res = await fetch(req.url, { method: req.method, headers: req.headers, body: req.body });
  const text = await res.text();
  let json = null;
  try {
    json = JSON.parse(text);
  } catch (e) {
    // not JSON
  }
  if (!res.ok || !json) throw new Error(`${req.url.split('?')[0]} → HTTP ${res.status} ${text.slice(0, 200)}`);
  return json;
}

exports.oauth = onRequest(async (req, res) => {
  const db = admin.firestore();
  const sec = (await db.collection('secrets').doc('oauth').get()).data() || {};
  const page = (code, html) => res.status(code).set('Content-Type', 'text/html; charset=utf-8').send(html);
  const route = req.path.replace(/\/+$/, '');
  // (start?to=delete) back to the page that deletes an account, with a token or why there's none (deletePage.js NO). In the
  // address's #: a browser sends that to no server
  let toDelete = false;
  // (start?to=unity) back to the Unity app, with a code for it (oauth.js makeCode)
  let app;
  const back = (key, value) => res.redirect(`${FUNCTIONS_URL}/deleteAccountPage#${key}=${encodeURIComponent(value)}`);
  try {
    if (route.endsWith('/start')) {
      const provider = String(req.query.provider || '');
      const P = oauth.PROVIDERS[provider];
      toDelete = req.query.to === 'delete';
      if (req.query.to === 'unity') app = 'unity';
      const cfg = sec[provider];
      if (app && !oauth.isChallenge(req.query.c)) return page(400, oauth.messagePage("Sign-in didn't work", 'Please go back to the game and try again.', app));
      if (!P) return page(400, oauth.messagePage('Unknown sign-in', "That way of signing in isn't available."));
      if (!cfg || !cfg[P.idKey] || !cfg.secret || !sec.stateKey) return toDelete ? back('no', 'off') : page(200, oauth.messagePage(`${P.name} sign-in is coming soon`, 'For now, log in or register with your email.', app, 'off'));
      return res.redirect(oauth.authorizeUrl(provider, cfg, OAUTH_REDIRECT, oauth.makeState(provider, sec.stateKey, Date.now(), toDelete ? 'delete' : app, app ? req.query.c : undefined)));
    }
    if (route.endsWith('/callback')) {
      const st = sec.stateKey ? oauth.readState(req.query.state, sec.stateKey) : null;
      if (!st) return page(400, oauth.messagePage('That took too long', 'Please try signing in again.'));
      toDelete = st.to === 'delete';
      if (st.to === 'unity') app = 'unity';
      if (req.query.error || !req.query.code) return toDelete ? back('no', 'cancelled') : page(200, oauth.messagePage('Sign-in cancelled', 'No worries, try again any time.', app, 'cancelled'));
      const provider = st.p;
      const cfg = sec[provider];
      const tok = await oauthFetch(oauth.tokenRequest(provider, cfg, String(req.query.code), OAUTH_REDIRECT));
      const preq = oauth.profileRequest(provider, tok);
      const prof = preq ? await oauthFetch(preq) : null;
      const who = oauth.userOf(provider, tok, prof);
      if (!who) throw new Error(`${provider}: no user in the answer`);
      const uid = oauth.uidOf(provider, who.id);
      const auth = admin.auth();
      try {
        await auth.getUser(uid);
      } catch (e) {
        if (toDelete) {
          // (never made here: there'd be nothing to delete)
          if (e.code !== 'auth/user-not-found') throw e;
          return back('no', 'none');
        }
        await auth
          .createUser({ uid, displayName: who.name || undefined, ...(who.email ? { email: who.email, emailVerified: who.emailVerified } : {}) })
          // that email is already some other account's: make the user without it
          .catch(() => auth.createUser({ uid, displayName: who.name || undefined }));
      }
      // the profile Register would make (createUserProfile in the app); no
      // age is asked here: the provider's own age rules stand in
      const userRef = db.collection('users').doc(uid);
      if (!toDelete && !(await userRef.get()).exists) {
        await userRef.set(newProfile({ email: who.email || null, age: null, nickname: oauth.nicknameOf(who.name), provider }));
      }
      logger.info(`[${uid}] ${provider} sign-in${toDelete ? ', to delete the account' : ''}`);
      if (app) return page(200, oauth.returnPage(oauth.makeCode({ uid, provider, c: st.c }, sec.stateKey), app));
      const token = await auth.createCustomToken(uid, { provider });
      if (toDelete) return back('t', token);
      return page(200, oauth.returnPage(token));
    }
    // the Unity app's code for the token that signs it in
    if (route.endsWith('/exchange') && req.method === 'POST') {
      const b = req.body || {};
      const who = sec.stateKey ? oauth.readCode(b.code, b.verifier, sec.stateKey) : null;
      if (!who) return res.status(400).json({ error: 'bad_code' });
      return res.json({ token: await admin.auth().createCustomToken(who.uid, { provider: who.provider }) });
    }
    return page(404, oauth.messagePage('Not found', ''));
  } catch (e) {
    logger.error('oauth failed', e.message);
    if (toDelete) return back('no', 'failed');
    if (route.endsWith('/exchange')) return res.status(500).json({ error: 'failed' });
    return page(500, oauth.messagePage("Sign-in didn't work", 'Something went wrong on our side. Please try again in a moment.', app));
  }
});

// --- Deleting an account --------------------------------------------------------
//
// deleteAccount: the player's own account and everything about them (what goes, what stays and why: deleteAccount.js).
// deleteAccountPage: the same without the app. Its address goes in the Play Console (App content > Data safety):
//   https://us-central1-squishy-app-61445.cloudfunctions.net/deleteAccountPage
// sweepDeletedAccounts: clears what was written back while the deleted account's last token was still good.
const { makeDeleteAccount } = require('./deleteAccount');
const { deletePage } = require('./deletePage');
const deletion = makeDeleteAccount({ db: admin.firestore(), auth: admin.auth(), bucket: () => admin.storage().bucket(), HttpsError, logger });
exports.deleteAccount = onCall({ timeoutSeconds: 120 }, deletion.deleteAccount);
exports.sweepDeletedAccounts = onSchedule('every 60 minutes', async () => {
  const n = await deletion.sweep();
  if (n) logger.info(`sweepDeletedAccounts: ${n}`);
});
// (the project's web API key, as the app's: Backend/FirebaseConfig.cs. It names the project, it isn't a secret)
const WEB_API_KEY = 'AIzaSyA2bjX5Ny3IEinzowxFs-_eD6CNFM10p4E';
let deleteAccountPageMade = null;
exports.deleteAccountPage = onRequest((req, res) => {
  deleteAccountPageMade = deleteAccountPageMade || deletePage({ apiKey: WEB_API_KEY, callUrl: `${FUNCTIONS_URL}/deleteAccount`, googleUrl: `${FUNCTIONS_URL}/oauth/start?provider=google&to=delete` });
  const { html, csp } = deleteAccountPageMade;
  res.set({ 'Content-Type': 'text/html; charset=utf-8', 'Content-Security-Policy': csp, 'X-Frame-Options': 'DENY', 'Referrer-Policy': 'no-referrer' });
  res.send(html);
});

// The privacy policy (privacyPage.js), opened from the app's Settings and named in the Play Console:
//   https://us-central1-squishy-app-61445.cloudfunctions.net/privacy
const { privacyPage } = require('./privacyPage');
let privacyMade = null;
exports.privacy = onRequest((req, res) => {
  privacyMade = privacyMade || privacyPage({ deleteUrl: `${FUNCTIONS_URL}/deleteAccountPage` });
  res.set({ 'Content-Type': 'text/html; charset=utf-8', 'Content-Security-Policy': privacyMade.csp, 'Cache-Control': 'public, max-age=3600', 'Referrer-Policy': 'no-referrer' });
  res.send(privacyMade.html);
});

// A new player's profile, as startGame makes it (`who`: birthday, nickname, friend) and the OAuth sign-up of the older app
// above (email, nickname, provider). Also Developer mode's "Reset everything" (testWallet reset: 'all'), which keeps what
// was paid for and asks the rest again.
const { firstSquad } = require('./start');
const keptPaid = (p) => Object.fromEntries(['adsFree', 'generationCredits', 'paidCredits'].filter((k) => p[k] !== undefined).map((k) => [k, p[k]]));
function newProfile(who) {
  return {
    ...who,
    // no coins at sign-up: the app's first-run tutorial gives the first 200 (its welcome gift; 2026-12-15)
    coins: 0,
    totalEarned: 0,
    adsFree: false,
    generationCredits: 1,
    // the first friend, in use (start.js)
    ...firstSquad(who.friend),
    // the Unity app's first-run tutorial from its first step (2026-12-15, TUTORIAL_PLAN.md)
    tut: '0',
    stats: { presses: 0, longestHoldMs: 0, playTime: {} },
    achievements: { speedTap: false, watchAd: false },
    level: 1,
    pxp: 0,
    createdAt: FieldValue.serverTimestamp(),
  };
}

// --- The test wallet (REDESIGN_V6 step 9, ruling 5) ---------------------------
//
// Sets coins, gems and the level (as the XP that reaches it) for testing — only for an account with the
// `tester: true` custom claim (set once with tools/admin/tester.mjs for the
// owner's own account). The claim is checked here, on the server; the app
// also hides the panel without it. Nobody else can use it, debug or release.
// Also replays rewards (2026-10-28): `streak: 'next'` makes the Deals
// streak's next day claimable now (its last claim moves to yesterday, the
// count kept), `streak: 'reset'` starts it over at day 1, and `road:
// 'replay'` makes every reached level's prize claimable again and brings the
// LEVEL UP card back for the level (`lvSeen` one below it).
// (2026-12-17, the full-screen Developer mode) A level set is the level as if
// reached and seen: `lvSeen` at it (no LEVEL UP card paying every level
// between; "Claim prizes again" brings it back) and the road's prizes above
// it no longer claimed (a lower level's road shows them waiting again).
// (2026-12-27) `jar: 'fill'` fills the Shop's gem jar and answers what it went
// from and to (`jar: { from, gems }`): the app plays its filling up.
// (2026-12-28, the user: "a button that lets me purchase the in app purchases items the moment i press them") `buy:
// <product id>` pays that product out as a real purchase would, with no store (verifyPurchase.js makeTestPurchase) and
// answers { grant }; `purchases: 'reset'` forgets what was bought once (Remove Ads, the one-time offers, the first-buy
// doubles, the season pass), so it can be bought again.
// `reset: 'all'` makes the account new again: the profile as a new player's
// (its email, provider, phone for reminders, paid Remove Ads and creation
// credits kept), its Crib and Squad House saves gone, the tutorial from its
// first step; `fresh`: the app asks the birthday, the nickname and the first
// friend again (startGame). Its creations (customCreatures) stay.
const testPurchase = makeTestPurchase({ db: admin.firestore(), FieldValue, HttpsError, logger });

exports.testWallet = onCall(async (request) => {
  const uid = request.auth && request.auth.uid;
  if (!uid) throw new HttpsError('unauthenticated', 'Sign in first.');
  if (!request.auth.token || request.auth.token.tester !== true) throw new HttpsError('permission-denied', 'Not a tester account.');
  const d = request.data || {};
  if (d.buy != null) return { ok: true, grant: await testPurchase(request) };
  const n = (v, lo, hi) => Math.max(lo, Math.min(hi, Math.round(Number(v) || 0)));
  const userRef = admin.firestore().collection('users').doc(uid);
  const levelsCfg = async () => {
    const levels = await admin.firestore().collection('config').doc('levels').get();
    return levels.exists ? levels.data() : null;
  };
  const update = {};
  if (d.coins != null) update.coins = n(d.coins, 0, 99999999);
  if (d.gems != null) update.gems = n(d.gems, 0, 99999999);
  if (d.reset === 'all') {
    const p = (await userRef.get()).data() || {};
    const keep = {};
    for (const k of ['email', 'provider', 'push']) if (p[k] !== undefined) keep[k] = p[k];
    const fresh = { ...newProfile(keep), ...keptPaid(p), fresh: true };
    // (the invite code stays theirs: inviteCodes still points here)
    if (p.invite && p.invite.code) fresh.invite = { code: p.invite.code };
    await admin.firestore().recursiveDelete(userRef.collection('crib'));
    await userRef.set(fresh);
    logger.info(`[${uid}] test wallet: reset everything`);
    return { ok: true, reset: true, coins: 0, level: 1, pxp: 0 };
  }
  if (d.level != null) {
    const cfg = await levelsCfg();
    update.level = n(d.level, 1, 999);
    update.pxp = squad.xpToReach(update.level, cfg);
    update.lvSeen = update.level;
    const got = ((await userRef.get()).data() || {}).levelGot || {};
    const kept = Object.fromEntries(Object.entries(got).filter(([k]) => Number(k) <= update.level));
    if (Object.keys(kept).length !== Object.keys(got).length) update.levelGot = Object.keys(kept).length ? kept : FieldValue.delete();
  }
  if (d.purchases === 'reset') {
    update.adsFree = false;
    for (const k of ['gemFirst', 'offersBought', 'passPrem']) update[k] = FieldValue.delete();
  }
  if (d.streak === 'reset') update.shopStreak = FieldValue.delete();
  if (d.streak === 'next' || d.road === 'replay') {
    const p = (await userRef.get()).data() || {};
    if (d.streak === 'next') update.shopStreak = { count: n((p.shopStreak || {}).count, 0, 99999), last: dayKey(Date.now() - 864e5, d.tzOffsetMinutes) };
    if (d.road === 'replay') {
      update.levelGot = FieldValue.delete();
      update.lvSeen = squad.playerLevel(p.pxp, await levelsCfg()).level - 1;
    }
  }
  let jar;
  if (d.jar === 'fill') {
    const f = squad.fillJar((await userRef.get()).data() || {});
    update.gemJar = f.gemJar;
    jar = f.jar;
  }
  if (!Object.keys(update).length) return { ok: true };
  await userRef.update(update);
  logger.info(`[${uid}] test wallet`, update);
  // the plain values only (a FieldValue.delete() can't go back as JSON)
  const { coins, gems, level, pxp } = update;
  return { ok: true, coins, gems, level, pxp, ...(jar ? { jar } : {}) };
});

// --- the push reminders (2026-11-29) -------------------------------------------
// Every hour on the hour: the players whose phone said it's 7 pm (push.hour)
// or noon (push.noon) where they are, and those whose free chest became ready
// in the last hour, get at most one reminder each through FCM (the rules and
// the caps: reminders.js). Only the Unity app saves phones (Backend/PushFields.cs).
// The marks (push.day / n / sent / ...) are written after; a token FCM says is
// gone is removed.
exports.pushReminders = onSchedule({ schedule: '0 * * * *', timeZone: 'Etc/UTC', timeoutSeconds: 540 }, async () => {
  const n = await runReminders({ db: admin.firestore(), messaging: admin.messaging(), FieldValue, FieldPath, logger, season: squad.SEASON });
  logger.info(`pushReminders: hour ${n.hour}: ${n.seen.evening} evening, ${n.seen.noon} noon, ${n.seen.chest} free chests, ${n.seen.need} needs; ${n.due} due ${JSON.stringify(n.kinds)}, ${n.sent} sent, ${n.dead} dead tokens removed${n.failedPages ? `, ${n.failedPages} pages failed` : ''}`);
});
