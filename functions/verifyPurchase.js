// verifyPurchase — the callable the app sends every store purchase to (right
// after buying, and again at sign-in for anything the store still lists; see
// src/billing). It checks the purchase with the store, grants what it pays
// for (rules in purchases.js) exactly once — `purchases/{id}` records every
// grant — and, for Google Play, acknowledges or consumes it. (On iOS the app
// finishes the transaction once this answers.)
//
//   Android: { platform: 'android', productId, purchaseToken, packageName }
//            — packageName: the app it was bought in (purchases.js
//            PACKAGE_NAMES); left out, the React Native app's
//   iOS:     { platform: 'ios', productId, jws } — the StoreKit 2 signed
//            transaction (react-native-iap's verificationResultIOS)
//
// The stores are passed in (makeVerifyPurchase), so the whole handler can be
// tested against the Firestore emulator with fakes: verifyPurchase.test.js.

const { SignedDataVerifier, Environment } = require('@apple/app-store-server-library');
const { CREATURE_KEY, BUNDLE_ID, PACKAGE_NAME, PACKAGE_NAMES, baseProduct, isConsumable, sha256, checkPlayPurchase, checkAppleTransaction, grantFor } = require('./purchases');
const { hiddenOf, allOut, setRewardsOf, copiesOf, rainbowOf } = require('./squad');
const { dayKey } = require('./dailySpin');

// verifyApple(jws) for makeVerifyPurchase: checks a StoreKit 2 signed
// transaction's certificate chain up to `roots` (Apple's root CA in
// production) and decodes it. The transaction names its environment;
// 'Production' needs the app's numeric Apple ID (`appAppleId()`), 'Sandbox'
// (TestFlight, sandbox testers) doesn't, and 'Xcode' (local StoreKit test
// files, signed by Xcode rather than Apple) is refused.
function makeVerifyApple({ roots, onlineChecks = true, appAppleId = () => 0 }) {
  return async function verifyApple(jws) {
    let env;
    try {
      env = JSON.parse(Buffer.from(jws.split('.')[1], 'base64url').toString('utf8')).environment;
    } catch (e) {
      throw new Error('not a signed transaction');
    }
    if (env === 'Production') {
      const appId = Number(appAppleId());
      if (!appId) throw new Error('APPLE_APP_ID is not set');
      return new SignedDataVerifier(roots(), onlineChecks, Environment.PRODUCTION, BUNDLE_ID, appId).verifyAndDecodeTransaction(jws);
    }
    if (env === 'Sandbox') return new SignedDataVerifier(roots(), onlineChecks, Environment.SANDBOX, BUNDLE_ID).verifyAndDecodeTransaction(jws);
    throw new Error(`unsupported environment ${env}`);
  };
}

// What a product pays, written to the player's profile in one transaction: grant({ uid, productId, creatureId,
// tzOffsetMinutes, record }) → { result (for the app), offers (config/offers, as it was read) }. `record`: { id, data } the ledger's entry (purchases/{id}), which
// makes it pay once; null: a tester's purchase (makeTestPurchase), in no ledger.
function makeGrant({ db, FieldValue, HttpsError, logger }) {
  return async function grant({ uid, productId, creatureId = null, tzOffsetMinutes, record = null }) {
    const userRef = db.collection('users').doc(uid);
    const recordRef = record ? db.collection('purchases').doc(record.id) : null;
    const base = baseProduct(productId);
    const isOffer = base.startsWith('offer_');
    const rosterIds =
      base === CREATURE_KEY ? (await db.collection('creatures').select().get()).docs.map((d) => d.id).filter((id) => /^\d+$/.test(id)) : [];
    // what the offers sell (config/offers; the gem packs' amounts too)
    const offersSnap = await db.collection('config').doc('offers').get();
    const offers = offersSnap.exists ? offersSnap.data() : null;
    // a bundle's chests drop only what's out, by the set-reward rule
    // (config/roster: squad.js HIDDEN, SET_REWARDS)
    const rosterSnap = isOffer ? await db.collection('config').doc('roster').get() : null;
    const rosterCfg = rosterSnap && rosterSnap.exists ? rosterSnap.data() : null;
    const hidden = hiddenOf(rosterCfg);
    const setRewards = setRewardsOf(rosterCfg);
    const need = copiesOf(rosterCfg);
    const rainbow = rainbowOf(rosterCfg);
    const day = dayKey(Date.now(), tzOffsetMinutes);

    const result = await db.runTransaction(async (tx) => {
      const [done, user] = await Promise.all([recordRef ? tx.get(recordRef) : null, tx.get(userRef)]);
      if (done && done.exists) {
        if (done.data().uid !== uid) throw new HttpsError('permission-denied', 'This purchase belongs to another player.');
        return { ...done.data().result, already: true };
      }
      if (!user.exists) throw new HttpsError('failed-precondition', 'No profile.');
      const got = grantFor({ productId, creatureId, profile: user.data(), rosterIds, offers, artIds: allOut(hidden), hidden, setRewards, need, rainbow, day });
      if (got.error) throw new HttpsError('failed-precondition', got.error);

      const g = got.update;
      const update = {};
      if (g.adsFree) update.adsFree = true;
      if (g.coins) {
        update.coins = FieldValue.increment(g.coins);
        update.totalEarned = FieldValue.increment(g.coins);
      }
      if (g.gems) update.gems = FieldValue.increment(g.gems);
      if (g.gemFirst) update[`gemFirst.${g.gemFirst}`] = true;
      if (g.credits) update.generationCredits = FieldValue.increment(g.credits);
      if (g.paidCredits) update.paidCredits = FieldValue.increment(g.paidCredits);
      if (g.clearDiscount) update.creationDiscountPct = FieldValue.delete();
      if (g.clearStreakDiscount) update.streakDiscount = FieldValue.delete();
      Object.entries(g.keys || {}).forEach(([id, v]) => {
        update[`keys.${id}`] = v;
      });
      // an offer's fields, written as they are (purchases.js offerGrant)
      if (g.set) Object.assign(update, g.set);
      tx.update(userRef, update);
      if (recordRef) tx.set(recordRef, { uid, productId, ...record.data, result: got.result, createdAt: FieldValue.serverTimestamp() });
      logger.info(`[${uid}] ${record ? `${record.data.platform} purchase` : 'test purchase'} ${productId} ${(record && record.data.orderId) || ''}`, got.result);
      return got.result;
    });
    return { result, offers };
  };
}

// Developer mode's "Free purchases" (testWallet { buy }, 2026-12-28): the product paid out as a real purchase of it would,
// with no store and nothing paid. Only for an account with the `tester` claim: checked here, on the server, in the ID token
// Google signed, so nothing an app says or a changed app does can turn it on.
function makeTestPurchase({ db, FieldValue, HttpsError, logger }) {
  const grant = makeGrant({ db, FieldValue, HttpsError, logger });
  return async function testPurchase(request) {
    const auth = request.auth;
    if (!auth || !auth.uid) throw new HttpsError('unauthenticated', 'Sign in first.');
    if (!auth.token || auth.token.tester !== true) throw new HttpsError('permission-denied', 'Not a tester account.');
    const { buy, tzOffsetMinutes } = request.data || {};
    if (!baseProduct(buy)) throw new HttpsError('invalid-argument', 'Unknown purchase.');
    return (await grant({ uid: auth.uid, productId: buy, tzOffsetMinutes })).result;
  };
}

// playApi(path, method, packageName) → Google Play Developer API
//   purchases.products call for that app (index.js); verifyApple(jws) → the decoded, verified transaction.
function makeVerifyPurchase({ db, FieldValue, HttpsError, logger, playApi, verifyApple }) {
  const grant = makeGrant({ db, FieldValue, HttpsError, logger });
  return async function verifyPurchase(request) {
    const uid = request.auth && request.auth.uid;
    if (!uid) throw new HttpsError('unauthenticated', 'Sign in first.');
    const data = request.data || {};
    const platform = data.platform === 'ios' ? 'ios' : 'android';
    const { productId } = data;
    // a base product or one of its price levels (purchases.js)
    if (!baseProduct(productId)) throw new HttpsError('invalid-argument', 'Unknown purchase.');

    // --- 1. ask the store ---------------------------------------------------
    let checked;
    let recordId;
    let play = null;
    let tokenPath = null;
    let packageName = null;
    if (platform === 'android') {
      const token = data.purchaseToken;
      if (typeof token !== 'string' || !token) throw new HttpsError('invalid-argument', 'Missing purchase token.');
      packageName = data.packageName == null ? PACKAGE_NAME : data.packageName;
      if (!PACKAGE_NAMES.includes(packageName)) throw new HttpsError('invalid-argument', 'Unknown app.');
      tokenPath = `${encodeURIComponent(productId)}/tokens/${encodeURIComponent(token)}`;
      try {
        play = await playApi(tokenPath, 'GET', packageName);
      } catch (e) {
        logger.error(`[${uid}] Google Play couldn't look up ${productId}`, e.message);
        throw new HttpsError(e.status === 404 || e.status === 400 ? 'not-found' : 'unavailable', 'Google Play could not confirm this purchase.');
      }
      checked = checkPlayPurchase(play, uid);
      recordId = sha256(token);
    } else {
      if (typeof data.jws !== 'string' || !data.jws) throw new HttpsError('invalid-argument', 'Missing transaction.');
      let tx;
      try {
        tx = await verifyApple(data.jws);
      } catch (e) {
        logger.error(`[${uid}] App Store transaction failed verification for ${productId}`, e.message);
        throw new HttpsError('permission-denied', 'The App Store could not confirm this purchase.');
      }
      checked = checkAppleTransaction(tx, uid, productId);
      recordId = `ios_${tx.transactionId}`;
    }
    if (checked.error === 'pending') return { pending: true };
    if (checked.error) throw new HttpsError('failed-precondition', checked.error);

    // --- 2. grant it, once -------------------------------------------------
    const { result, offers } = await grant({
      uid,
      productId,
      creatureId: checked.creatureId,
      tzOffsetMinutes: data.tzOffsetMinutes,
      record: { id: recordId, data: { platform, orderId: checked.orderId, test: !!checked.test } },
    });

    // --- 3. Google Play: the purchase is delivered ---------------------------
    // (Unacknowledged purchases are refunded after 3 days; a failure here is
    // retried by the app's next sync, which lands on `already` above.)
    if (platform === 'android') {
      try {
        if (isConsumable(productId, offers)) {
          if (play.consumptionState !== 1) await playApi(`${tokenPath}:consume`, 'POST', packageName);
        } else if (play.acknowledgementState !== 1) {
          await playApi(`${tokenPath}:acknowledge`, 'POST', packageName);
        }
      } catch (e) {
        logger.warn(`[${uid}] couldn't acknowledge/consume ${productId}`, e.message);
      }
    }
    return result;
  };
}

module.exports = { makeVerifyPurchase, makeVerifyApple, makeTestPurchase };
