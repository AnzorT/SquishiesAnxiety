// Social sign-in (REDESIGN_V6 step 8, ruling 4): Google, Facebook and TikTok,
// all through one web flow, so the app needs no native SDK per provider:
//
//   app → browser: GET /oauth/start?provider=google
//   function → the provider's consent page (redirect_uri = /oauth/callback)
//   provider → GET /oauth/callback?code&state
//   function: code → token → the provider's user id (and email, name) →
//     the Firebase user `<provider>:<id>` (made the first time, with a
//     profile) → a custom token → com.plushcrush.app://auth?token=…
//   app: signInWithCustomToken
//
// The Unity app (2026-12-28) starts with to=unity&c=<challenge>, the SHA-256 of a random verifier only it knows, and comes
// back with com.plushcrush.unity://auth?code=…: a code good for 5 minutes and only with that verifier, which the app
// sends to POST /oauth/exchange for the custom token. So another app on the phone that also claims the address, or a link
// somebody sends, gets a code it can't use.
//
// The providers' client ids and secrets live in Firestore `secrets/oauth`
// (admin-only: firestore.rules denies every client), written by
// tools/admin/oauth.mjs. A provider without them shows a "not set up yet"
// page instead. This file is the pure part (tested by oauth.test.js); the
// HTTP handler is in index.js.

const crypto = require('crypto');

const APP_RETURN = 'com.plushcrush.app://auth';
const UNITY_RETURN = 'com.plushcrush.unity://auth';
// the app a state goes back to
const returnOf = (to) => (to === 'unity' ? UNITY_RETURN : APP_RETURN);
const STATE_TTL_MS = 10 * 60 * 1000;
const CODE_TTL_MS = 5 * 60 * 1000;

const PROVIDERS = {
  google: {
    name: 'Google',
    authorize: 'https://accounts.google.com/o/oauth2/v2/auth',
    token: 'https://oauth2.googleapis.com/token',
    scope: 'openid email profile',
    idKey: 'clientId',
  },
  facebook: {
    name: 'Facebook',
    authorize: 'https://www.facebook.com/v19.0/dialog/oauth',
    token: 'https://graph.facebook.com/v19.0/oauth/access_token',
    scope: 'public_profile,email',
    idKey: 'clientId',
  },
  tiktok: {
    name: 'TikTok',
    authorize: 'https://www.tiktok.com/v2/auth/authorize/',
    token: 'https://open.tiktokapis.com/v2/oauth/token/',
    scope: 'user.info.basic',
    idKey: 'clientKey',
  },
};

const b64u = (buf) => Buffer.from(buf).toString('base64url');

// A signed, short-lived state: which provider, when, a nonce, and where it goes back to (`to`: 'delete', the page that
// deletes an account, deletePage.js; 'unity': the Unity app, with its challenge `c`; nothing: the React Native app).
function makeState(provider, key, now = Date.now(), to = undefined, c = undefined) {
  const body = b64u(JSON.stringify({ p: provider, t: now, n: b64u(crypto.randomBytes(9)), to, c }));
  const sig = b64u(crypto.createHmac('sha256', key).update(body).digest());
  return `${body}.${sig}`;
}

function readState(state, key, now = Date.now()) {
  const [body, sig] = String(state || '').split('.');
  if (!body || !sig) return null;
  const want = b64u(crypto.createHmac('sha256', key).update(body).digest());
  if (want.length !== sig.length || !crypto.timingSafeEqual(Buffer.from(want), Buffer.from(sig))) return null;
  let s;
  try {
    s = JSON.parse(Buffer.from(body, 'base64url').toString('utf8'));
  } catch (e) {
    return null;
  }
  if (!PROVIDERS[s.p] || !(now - s.t >= 0 && now - s.t < STATE_TTL_MS)) return null;
  return s;
}

// The Unity app's challenge: a SHA-256 in base64url.
const isChallenge = (c) => typeof c === 'string' && /^[A-Za-z0-9_-]{43}$/.test(c);

// The code the Unity app comes back with: who signed in, bound to the challenge it started with.
const codeSig = (body, key) => crypto.createHmac('sha256', key).update(`code.${body}`).digest();
function makeCode({ uid, provider, c }, key, now = Date.now()) {
  const body = b64u(JSON.stringify({ u: uid, p: provider, c, t: now }));
  return `${body}.${b64u(codeSig(body, key))}`;
}
// → { uid, provider }, or null: not ours, too old, or not this app's (the verifier isn't the challenge's)
function readCode(code, verifier, key, now = Date.now()) {
  const [body, sig] = String(code || '').split('.');
  if (!body || !sig || typeof verifier !== 'string' || !verifier) return null;
  const want = codeSig(body, key);
  const got = Buffer.from(sig, 'base64url');
  if (want.length !== got.length || !crypto.timingSafeEqual(want, got)) return null;
  let s;
  try {
    s = JSON.parse(Buffer.from(body, 'base64url').toString('utf8'));
  } catch (e) {
    return null;
  }
  if (!s.u || !(now - s.t >= 0 && now - s.t < CODE_TTL_MS)) return null;
  if (b64u(crypto.createHash('sha256').update(verifier).digest()) !== s.c) return null;
  return { uid: s.u, provider: s.p };
}

// The provider's consent page.
function authorizeUrl(provider, cfg, redirectUri, state) {
  const P = PROVIDERS[provider];
  const q = new URLSearchParams({ response_type: 'code', redirect_uri: redirectUri, state, scope: P.scope });
  q.set(P.idKey === 'clientKey' ? 'client_key' : 'client_id', cfg[P.idKey]);
  if (provider === 'google') q.set('prompt', 'select_account');
  return `${P.authorize}?${q}`;
}

// What to POST (or GET) to swap the code for a token.
function tokenRequest(provider, cfg, code, redirectUri) {
  const P = PROVIDERS[provider];
  if (provider === 'facebook') {
    const q = new URLSearchParams({ client_id: cfg.clientId, client_secret: cfg.secret, redirect_uri: redirectUri, code });
    return { method: 'GET', url: `${P.token}?${q}` };
  }
  const body = new URLSearchParams({ code, grant_type: 'authorization_code', redirect_uri: redirectUri });
  if (provider === 'tiktok') {
    body.set('client_key', cfg.clientKey);
    body.set('client_secret', cfg.secret);
  } else {
    body.set('client_id', cfg.clientId);
    body.set('client_secret', cfg.secret);
  }
  return { method: 'POST', url: P.token, body: body.toString(), headers: { 'Content-Type': 'application/x-www-form-urlencoded' } };
}

// The provider's user from its token answer (and, for Facebook and TikTok,
// a profile call): { id, email, emailVerified, name }.
function decodeJwtPayload(jwt) {
  try {
    return JSON.parse(Buffer.from(String(jwt).split('.')[1], 'base64url').toString('utf8'));
  } catch (e) {
    return null;
  }
}
function profileRequest(provider, tokenAnswer) {
  if (provider === 'facebook') return { method: 'GET', url: `https://graph.facebook.com/me?fields=id,name,email&access_token=${encodeURIComponent(tokenAnswer.access_token)}` };
  if (provider === 'tiktok') return { method: 'GET', url: 'https://open.tiktokapis.com/v2/user/info/?fields=open_id,union_id,display_name', headers: { Authorization: `Bearer ${tokenAnswer.access_token}` } };
  return null; // Google: the id_token holds it
}
function userOf(provider, tokenAnswer, profile) {
  if (provider === 'google') {
    // the id_token came straight from Google's token endpoint over TLS, in
    // answer to our own code: its claims are trusted as they are
    const c = decodeJwtPayload(tokenAnswer.id_token);
    if (!c || !c.sub) return null;
    return { id: String(c.sub), email: c.email || null, emailVerified: !!c.email_verified, name: c.given_name || c.name || null };
  }
  if (provider === 'facebook') {
    if (!profile || !profile.id) return null;
    // Facebook only shares confirmed emails
    return { id: String(profile.id), email: profile.email || null, emailVerified: !!profile.email, name: profile.name || null };
  }
  if (provider === 'tiktok') {
    const u = profile && profile.data && profile.data.user;
    const id = (u && (u.union_id || u.open_id)) || tokenAnswer.open_id;
    if (!id) return null;
    return { id: String(id), email: null, emailVerified: false, name: (u && u.display_name) || null };
  }
  return null;
}

const uidOf = (provider, id) => `${provider}:${id}`.slice(0, 128);
// a squad name from the provider's name (2-10 letters, as Register allows)
function nicknameOf(name) {
  const n = String(name || '').trim().split(/\s+/)[0].slice(0, 10);
  return n.length >= 2 ? n : 'Squisher';
}

// The page the browser ends on: back to the app with the token (the Unity app: with its code, returnPage(code, 'unity')).
function returnPage(value, app = undefined) {
  const to = `${returnOf(app)}?${app === 'unity' ? 'code' : 'token'}=${encodeURIComponent(value)}`;
  return `<!doctype html><html><head><meta charset="utf-8"><meta name="viewport" content="width=device-width,initial-scale=1"><title>Squish Squad</title></head>
<body style="margin:0;font-family:sans-serif;background:#b9e2ff;color:#45107a;display:flex;align-items:center;justify-content:center;height:100vh;text-align:center">
<div><h2>You're in!</h2><p><a href="${to}" style="color:#c02bd9;font-weight:bold">Back to Squish Squad</a></p></div>
<script>location.replace(${JSON.stringify(to)});</script></body></html>`;
}
// `app`: where its link goes back to; `error`: what it tells the app ('off': not set up, 'cancelled' …)
function messagePage(title, text, app = undefined, error = '1') {
  const esc = (s) => String(s).replace(/[&<>"]/g, (c) => ({ '&': '&amp;', '<': '&lt;', '>': '&gt;', '"': '&quot;' })[c]);
  return `<!doctype html><html><head><meta charset="utf-8"><meta name="viewport" content="width=device-width,initial-scale=1"><title>Squish Squad</title></head>
<body style="margin:0;font-family:sans-serif;background:#b9e2ff;color:#45107a;display:flex;align-items:center;justify-content:center;height:100vh;text-align:center;padding:24px;box-sizing:border-box">
<div><h2>${esc(title)}</h2><p>${esc(text)}</p><p><a href="${returnOf(app)}?error=${encodeURIComponent(error)}" style="color:#c02bd9;font-weight:bold">Back to Squish Squad</a></p></div></body></html>`;
}

module.exports = { PROVIDERS, APP_RETURN, UNITY_RETURN, STATE_TTL_MS, CODE_TTL_MS, makeState, readState, isChallenge, makeCode, readCode, authorizeUrl, tokenRequest, profileRequest, userOf, uidOf, nicknameOf, returnPage, messagePage };
