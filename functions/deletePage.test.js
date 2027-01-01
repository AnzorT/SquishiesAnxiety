// Checks the web page that deletes an account and its way in with Google (index.js: oauth, deleteAccountPage), as they're
// deployed, against the emulators; only Google's own answer is made up:
//
//   cd functions
//   firebase emulators:exec --only auth,firestore,storage --project demo-plushcrush "node deletePage.test.js"
//
// (or with emulators already up, as deleteAccount.test.js.)

const assert = require('assert');
const http = require('http');
for (const k of ['FIRESTORE_EMULATOR_HOST', 'FIREBASE_AUTH_EMULATOR_HOST']) {
  if (!process.env[k]) {
    console.error(`${k} is not set: run under the emulators (see the top of this file).`);
    process.exit(1);
  }
}
process.env.GCLOUD_PROJECT = process.env.GCLOUD_PROJECT || 'demo-plushcrush';
assert(process.env.GCLOUD_PROJECT.startsWith('demo-'), 'a demo- project only');
const express = require('express');
const admin = require('firebase-admin');
const F = require('./index');
const O = require('./oauth');
const { NO } = require('./deletePage');
const { REASONS } = require('./deleteAccount');
const db = admin.firestore();
const auth = admin.auth();
const run = Date.now().toString(36);

// Google's token endpoint: the code is who it is (`bad`: it says no)
const realFetch = global.fetch;
global.fetch = async (url, init) => {
  if (String(url) !== O.PROVIDERS.google.token) return realFetch(url, init);
  const sub = new URLSearchParams(init.body).get('code');
  if (sub === 'bad') return new Response('{"error":"invalid_grant"}', { status: 400 });
  const claims = Buffer.from(JSON.stringify({ sub, email: `${sub}@example.com`, email_verified: true, given_name: 'Ana' })).toString('base64url');
  return new Response(JSON.stringify({ id_token: `x.${claims}.y` }), { status: 200 });
};

(async () => {
  const app = express();
  app.use(express.json());   // (as Cloud Functions reads a JSON body)
  app.use((req, res) => {
    const name = req.path.split('/')[1];
    req.url = req.url.slice(name.length + 1) || '/';
    return F[name](req, res);
  });
  const server = http.createServer(app).listen(0, '127.0.0.1');
  await new Promise((ok) => server.once('listening', ok));
  const base = `http://127.0.0.1:${server.address().port}`;
  const get = (p) => realFetch(base + p, { redirect: 'manual' });
  const PAGE = 'https://us-central1-squishy-app-61445.cloudfunctions.net/deleteAccountPage';
  const start = async (q) => new URL((await get(`/oauth/start?provider=google${q}`)).headers.get('location'));
  const callback = (state, q) => get(`/oauth/callback?state=${encodeURIComponent(state)}${q}`);

  // --- not set up: back to the page, which says so
  await db.doc('secrets/oauth').delete();
  assert.strictEqual(String(await start('&to=delete')), `${PAGE}#no=off`);
  await db.doc('secrets/oauth').set({ stateKey: 'k3y', google: { clientId: 'cid', secret: 's' } });

  // --- the Unity game's own sign-in: its key's fingerprint goes out, a code comes back, the code and the key make a token
  {
    const crypto = require('crypto');
    const key = crypto.randomBytes(32).toString('base64url');
    const post = (body) => realFetch(`${base}/oauth/exchange`, { method: 'POST', headers: { 'Content-Type': 'application/json' }, body: JSON.stringify(body) });
    const to = await start(`&to=unity&c=${crypto.createHash('sha256').update(key).digest('base64url')}`);
    const back = await (await callback(to.searchParams.get('state'), `&code=u${run}`)).text();
    const code = decodeURIComponent(/com\.plushcrush\.unity:\/\/auth\?code=([^"]+)"/.exec(back)[1]);
    assert(!/token=/.test(back), 'no token in the address');
    const wrong = await post({ code, verifier: crypto.randomBytes(32).toString('base64url') });
    assert.strictEqual(wrong.status, 400);
    assert.deepStrictEqual(await wrong.json(), { error: 'bad_code' });
    const right = await (await post({ code, verifier: key })).json();
    assert.strictEqual(JSON.parse(Buffer.from(right.token.split('.')[1], 'base64url')).uid, `google:u${run}`);
    assert.strictEqual((await db.doc(`users/google:u${run}`).get()).get('ownedIds').length, 2, 'a new player\'s profile');
    assert.match(await (await callback(to.searchParams.get('state'), '&error=access_denied')).text(), /com\.plushcrush\.unity:\/\/auth\?error=/);
  }

  // --- a player who signed up with Google
  const uid = `google:${run}`;
  await auth.createUser({ uid });
  await db.doc(`users/${uid}`).set({ nickname: 'Ana', coins: 5 });
  const to = await start('&to=delete');
  assert.strictEqual(to.origin, 'https://accounts.google.com');
  const state = to.searchParams.get('state');
  const r = await callback(state, `&code=${run}`);
  assert.strictEqual(r.status, 302);
  const [page, hash] = r.headers.get('location').split('#');
  assert.strictEqual(page, PAGE);
  const token = new URLSearchParams(hash).get('t');
  const s = await (
    await realFetch(`http://${process.env.FIREBASE_AUTH_EMULATOR_HOST}/identitytoolkit.googleapis.com/v1/accounts:signInWithCustomToken?key=k`, {
      method: 'POST', headers: { 'Content-Type': 'application/json' }, body: JSON.stringify({ token, returnSecureToken: true }),
    })
  ).json();
  assert.strictEqual((await auth.verifyIdToken(s.idToken)).uid, uid, 'the token signs that player in');
  assert.deepStrictEqual((await db.doc(`users/${uid}`).get()).data(), { nickname: 'Ana', coins: 5 }, 'nothing changed by signing in');

  // --- no account: none is made
  assert.strictEqual((await callback(state, `&code=new${run}`)).headers.get('location'), `${PAGE}#no=none`);
  await assert.rejects(auth.getUser(`google:new${run}`), { code: 'auth/user-not-found' });
  assert(!(await db.doc(`users/google:new${run}`).get()).exists, 'no profile made');

  // --- cancelled, refused by Google
  assert.strictEqual((await callback(state, '&error=access_denied')).headers.get('location'), `${PAGE}#no=cancelled`);
  assert.strictEqual((await callback(state, '&code=bad')).headers.get('location'), `${PAGE}#no=failed`);

  // --- the app's own sign-in is as it was: a new player is made, and goes back to the app; so is any other `to`
  for (const q of ['', '&to=https://evil.example']) {
    const st = (await start(q)).searchParams.get('state');
    const a = await callback(st, `&code=app${run}`);
    assert.strictEqual(a.status, 200);
    assert((await a.text()).includes(`${O.APP_RETURN}?token=`), 'back to the app');
  }
  assert((await db.doc(`users/google:app${run}`).get()).exists, 'with a profile');

  // --- the page
  const p = await get('/deleteAccountPage');
  const html = await p.text();
  assert.strictEqual(p.status, 200);
  const csp = p.headers.get('content-security-policy');
  assert(csp.includes('connect-src https://identitytoolkit.googleapis.com https://us-central1-squishy-app-61445.cloudfunctions.net;') && csp.includes("frame-ancestors 'none'"), csp);
  assert(html.includes('/oauth/start?provider=google&amp;to=delete"'), 'the Google button');
  assert.deepStrictEqual([...html.matchAll(/name="why" value="(\w+)"/g)].map((m) => m[1]), REASONS, "the reasons are the server's");
  assert(!/(src|href)="(?!data:|https:\/\/us-central1-squishy-app-61445\.)|url\((?!data:|"data:|%23)/.test(html), 'nothing from another site');
  assert(Object.keys(NO).join() === 'cancelled,none,off,failed' && html.length < 600000, `${html.length} characters`);

  await Promise.all([uid, `google:app${run}`].map((u) => Promise.all([auth.deleteUser(u), db.doc(`users/${u}`).delete()])));
  console.log(`deletePage: all checks passed (the page: ${Math.round(html.length / 1024)} KB)`);
  process.exit(0);
})().catch((e) => {
  console.error(e);
  process.exit(1);
});
