// Checks deleteAccount.js against the Auth, Firestore and Storage emulators:
//
//   cd functions
//   firebase emulators:exec --only auth,firestore,storage --project demo-plushcrush "node deleteAccount.test.js"
//
// (or with emulators already up: FIRESTORE_EMULATOR_HOST, FIREBASE_AUTH_EMULATOR_HOST and
// FIREBASE_STORAGE_EMULATOR_HOST set). It refuses to run without all three: it deletes accounts.

const assert = require('assert');
for (const k of ['FIRESTORE_EMULATOR_HOST', 'FIREBASE_AUTH_EMULATOR_HOST', 'FIREBASE_STORAGE_EMULATOR_HOST']) {
  if (!process.env[k]) {
    console.error(`${k} is not set: run under the emulators (see the top of this file).`);
    process.exit(1);
  }
}
const admin = require('firebase-admin');
const { HttpsError } = require('firebase-functions/v2/https');
const { makeDeleteAccount, SWEEP_MS } = require('./deleteAccount');

const projectId = process.env.GCLOUD_PROJECT || 'demo-plushcrush';
assert(projectId.startsWith('demo-'), 'a demo- project only');
admin.initializeApp({ projectId, storageBucket: `${projectId}.appspot.com` });
const db = admin.firestore();
const auth = admin.auth();
const bucket = admin.storage().bucket();
const logger = { info() {}, warn() {}, error() {} };
let clock = Date.now();
const make = (over = {}) => makeDeleteAccount({ db, auth, bucket: () => bucket, HttpsError, logger, now: () => clock, ...over });
const run = Date.now().toString(36);
const call = (d, uid, data = { confirm: 'DELETE' }) => d.deleteAccount({ auth: uid ? { uid } : null, data });
const fails = (p, code) => assert.rejects(p, (e) => e.code === code || assert.fail(`${e.code}: ${e.message}`));
const exists = async (path) => (await db.doc(path).get()).exists;
const hasAuth = (uid) => auth.getUser(uid).then(() => true, () => false);
const files = async (uid) => (await Promise.all(['customUploads', 'customModels'].map((d) => bucket.getFiles({ prefix: `${d}/${uid}/` })))).reduce((n, [f]) => n + f.length, 0);

async function player(uid) {
  await auth.createUser({ uid, email: `${uid.replace(/\W/g, '-')}@example.com`, password: 'secret12' });
  await db.doc(`users/${uid}`).set({ email: 'x@example.com', age: 14, nickname: 'Mia', push: { token: 't' } });
  await db.doc(`users/${uid}/crib/house6`).set({ data: '{}' });
  await db.doc(`users/${uid}/crib/saves`).set({ data: {} });
  await db.doc(`users/${uid}/customCreatures/c1`).set({ status: 'ready' });
  await db.doc(`feedback/${uid}-1`).set({ uid, text: 'hi' });
  await db.doc(`inviteCodes/${uid}-i`).set({ uid });
  await db.doc(`purchases/${uid}-r`).set({ uid, productId: 'gems_80', orderId: 'GPA.1', result: { gems: 80 } });
  await bucket.file(`customUploads/${uid}/c1.jpg`).save('jpg');
  await bucket.file(`customModels/${uid}/c1.glb`).save('glb');
}
async function whole(uid, what) {
  for (const p of [`users/${uid}`, `users/${uid}/crib/house6`, `users/${uid}/crib/saves`, `users/${uid}/customCreatures/c1`, `feedback/${uid}-1`, `inviteCodes/${uid}-i`]) assert(await exists(p), `${what}: ${p} is still there`);
  assert.strictEqual((await db.doc(`purchases/${uid}-r`).get()).data().uid, uid, `${what}: the receipt is still theirs`);
  assert.strictEqual(await files(uid), 2, `${what}: both files are still there`);
  assert(await hasAuth(uid), `${what}: the sign-in still works`);
}
async function gone(uid) {
  for (const p of [`users/${uid}`, `users/${uid}/crib/house6`, `users/${uid}/crib/saves`, `users/${uid}/customCreatures/c1`, `feedback/${uid}-1`, `inviteCodes/${uid}-i`]) assert(!(await exists(p)), `${p} is deleted`);
  assert.strictEqual(await files(uid), 0, 'the files are deleted');
  assert(!(await hasAuth(uid)), 'the sign-in is deleted');
}

(async () => {
  const d = make();
  // (B's uid starts with A's: a deletion by prefix must not reach it)
  const A = `a${run}`;
  const B = `${A}b`;
  await Promise.all([player(A), player(B)]);

  // --- refused: nothing changes
  await fails(call(d, null), 'unauthenticated');
  await fails(call(d, A, {}), 'invalid-argument');
  await fails(call(d, A, { confirm: 'delete' }), 'invalid-argument');
  await fails(d.deleteAccount({ auth: { uid: A } }), 'invalid-argument');
  await whole(A, 'before');

  // --- the sign-in can't be deleted: an error, and the account can be deleted by a second call
  const stuck = make({ auth: { getUser: (u) => auth.getUser(u), deleteUser: async () => { throw Object.assign(new Error('down'), { code: 'auth/internal-error' }); } } });
  const C = `c${run}`;
  await player(C);
  await fails(call(stuck, C), 'internal');
  assert(await hasAuth(C), 'the sign-in outlives a failed call');
  assert(!(await exists(`deletedAccounts/${C}`)), 'a failed call leaves no mark');
  assert.deepStrictEqual(await call(d, C), { ok: true });
  await gone(C);

  // --- storage down: nothing else is touched
  const noStorage = make({ bucket: () => ({ deleteFiles: async () => { throw new Error('down'); } }) });
  await fails(call(noStorage, A), 'internal');
  await whole(A, 'storage down');

  // --- deleted, and only A
  const reasons = async () => (await db.collection('leaveReasons').get()).docs.map((x) => x.data());
  const before = (await reasons()).length;
  assert.deepStrictEqual(await call(d, A, { confirm: 'DELETE', reason: 'ads' }), { ok: true });
  await gone(A);
  const receipt = (await db.doc(`purchases/${A}-r`).get()).data();
  assert.deepStrictEqual(receipt, { uid: 'deleted', productId: 'gems_80', orderId: 'GPA.1', result: { gems: 80 } }, 'the receipt is kept without the player');
  await whole(B, 'another player');
  assert.deepStrictEqual(await call(d, A, { confirm: 'DELETE', reason: 'ads' }), { ok: true }, 'a second call is fine');
  // --- why: counted once, with nothing about the player; only the known ones
  const said = await reasons();
  assert.strictEqual(said.length, before + 1, 'the reason is kept once');
  assert(said.every((r) => Object.keys(r).sort().join() === 'day,reason' && /^\d{4}-\d\d-\d\d$/.test(r.day)), 'only the reason and the day');
  const E = `e${run}`;
  await player(E);
  assert.deepStrictEqual(await call(d, E, { confirm: 'DELETE', reason: 'my name is Mia' }), { ok: true });
  assert.strictEqual((await reasons()).length, before + 1, 'anything else is not kept');

  // --- the sweep: not before its time, then what came back goes, another player untouched
  await db.doc(`users/${A}/crib/house6`).set({ data: 'written by another phone' });
  await bucket.file(`customModels/${A}/late.glb`).save('glb');
  await d.sweep();
  assert(await exists(`users/${A}/crib/house6`), 'not swept while the token is good');
  // a social account deleted and made again meanwhile: the new one is left alone
  const G = `google:${run}`;
  await player(G);
  await call(d, G);
  await gone(G);
  await player(G);
  clock += SWEEP_MS + 1000;
  await d.sweep();
  await gone(A);
  await whole(G, 'made again');
  await whole(B, 'another player, after the sweep');
  for (const u of [A, C, E, G]) assert(!(await exists(`deletedAccounts/${u}`)), 'the marks are gone');

  console.log('deleteAccount: all checks passed');
  process.exit(0);
})().catch((e) => {
  console.error(e);
  process.exit(1);
});
