// The reminders' hourly run (reminders-run.js) against the Firestore emulator, FCM faked:
//   cd functions
//   firebase emulators:exec --only firestore --project demo-plushcrush "node reminders-run.test.js"
// Every player due gets one reminder, the one reminders.js plan says, whatever page they're on.

const assert = require('assert');
const admin = require('firebase-admin');
const { FieldValue, FieldPath } = require('firebase-admin/firestore');
const R = require('./reminders');
const { runReminders, slotsOf } = require('./reminders-run');

assert.ok(process.env.FIRESTORE_EMULATOR_HOST, 'needs the Firestore emulator');
admin.initializeApp({ projectId: process.env.GCLOUD_PROJECT || 'demo-plushcrush' });
const db = admin.firestore();
const NOW = Date.parse('2026-11-29T15:00:20Z');   // 7 pm in Tbilisi (UTC+4), noon at UTC-3
const SEASON = { key: 'spooky', name: 'Spooky Squish' };
const quiet = { warn() {}, error() {}, info() {} };

(async () => {
  const old = await db.collection('users').get();
  for (const d of old.docs) await d.ref.delete();
  // 230 players: every mix of the four reasons, some with no phone, some whose phone is gone
  const want = new Map();
  const batch = db.batch();
  for (let i = 0; i < 230; i++) {
    const id = 'p' + String(i).padStart(3, '0');
    const push = { tz: i % 2 ? 240 : -180, open: NOW - 30 * 36e5, season: i % 5 ? 'spooky' : 'old' };
    if (i % 11) push.token = 'tok-' + id;
    if (i % 3 === 0) push.hour = 15;
    if (i % 4 === 0) push.noon = 15;
    if (i % 7 === 0) push.need = { at: NOW - 10 * 60e3, kind: 'hungry', name: 'mittens' };
    const p = { push, lastSpinDay: '2026-11-28', streak: i % 6, lastFull: '2026-11-28' };
    if (i % 2 === 0) p.freeAt = NOW - (i % 4 ? 5 : 90) * 60e3;
    batch.set(db.collection('users').doc(id), p);
    const r = R.plan(p, NOW, slotsOf(p, NOW, 15), SEASON);
    if (r) want.set(id, r);
  }
  await batch.commit();
  const messages = [...want.values()].filter((r) => r.message).map((r) => r.message.token).sort();
  assert.ok(messages.length > 60, 'enough players due: ' + messages.length);

  const got = [];
  const dead = messages[3];
  const messaging = { sendEach: async (list) => {
    assert.ok(list.length <= 7, 'a page at a time');
    return { responses: list.map((m) => { got.push(m); return m.token === dead ? { success: false, error: { code: 'messaging/registration-token-not-registered' } } : { success: true }; }) };
  } };
  const run = (now, m = messaging) => runReminders({ db, messaging: m, FieldValue, FieldPath, logger: quiet, season: SEASON, now, page: 7 });
  const n = await run(NOW);
  assert.deepStrictEqual(got.map((m) => m.token).sort(), messages, 'each player due, once');
  assert.deepStrictEqual([n.due, n.sent, n.dead, n.failedPages], [messages.length, messages.length - 1, 1, 0]);
  for (const m of got) assert.deepStrictEqual(m, want.get(m.token.slice(4)).message, m.token);
  for (const [id, r] of want) {
    const push = (await db.collection('users').doc(id).get()).data().push;
    if (r.message && r.message.token === dead) assert.strictEqual(push, undefined, 'a dead token is removed');
    else for (const k of Object.keys(r.mark)) assert.deepStrictEqual(push[k], r.mark[k], `${id} push.${k}`);
  }

  // a page whose sending fails: the other pages still go out
  let calls = 0;
  const count = new Set();
  const flaky = { sendEach: async (list) => { if (++calls === 1) throw new Error('down'); list.forEach((m) => count.add(m.token)); return { responses: list.map(() => ({ success: true })) }; } };
  const next = await run(NOW + 24 * 36e5, flaky);
  assert.strictEqual(next.failedPages, 1);
  assert.ok(next.sent > 0 && count.size === next.sent);
  console.log(`reminders-run: ok (${messages.length} reminders, 230 players, pages of 7)`);
  process.exit(0);
})().catch((e) => { console.error(e); process.exit(1); });
