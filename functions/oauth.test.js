// node oauth.test.js
const assert = require('assert');
const O = require('./oauth');

const KEY = 'k3y';
const st = O.makeState('google', KEY, 1000);
assert.strictEqual(O.readState(st, KEY, 2000).p, 'google');
assert.strictEqual(O.readState(st, 'other', 2000), null);
assert.strictEqual(O.readState(st, KEY, 1000 + O.STATE_TTL_MS + 1), null);
assert.strictEqual(O.readState(`${st.slice(0, -1)}${st.endsWith('A') ? 'B' : 'A'}`, KEY, 2000), null);
assert.strictEqual(O.readState('junk', KEY), null);
assert.strictEqual(O.readState(st, KEY, 2000).to, undefined);
assert.strictEqual(O.readState(O.makeState('google', KEY, 1000, 'delete'), KEY, 2000).to, 'delete');

const u = new URL(O.authorizeUrl('google', { clientId: 'cid' }, 'https://x/cb', 's'));
assert.strictEqual(u.searchParams.get('client_id'), 'cid');
assert.strictEqual(u.searchParams.get('redirect_uri'), 'https://x/cb');
assert.strictEqual(new URL(O.authorizeUrl('tiktok', { clientKey: 'ck' }, 'r', 's')).searchParams.get('client_key'), 'ck');

const t = O.tokenRequest('google', { clientId: 'a', secret: 'b' }, 'c', 'r');
assert.strictEqual(t.method, 'POST');
assert.ok(t.body.includes('client_secret=b'));
assert.ok(O.tokenRequest('facebook', { clientId: 'a', secret: 'b' }, 'c', 'r').url.includes('client_secret=b'));

const jwt = `x.${Buffer.from(JSON.stringify({ sub: '42', email: 'e@x.com', email_verified: true, given_name: 'Ana' })).toString('base64url')}.y`;
assert.deepStrictEqual(O.userOf('google', { id_token: jwt }), { id: '42', email: 'e@x.com', emailVerified: true, name: 'Ana' });
assert.deepStrictEqual(O.userOf('facebook', {}, { id: '7', name: 'Bo Li' }), { id: '7', email: null, emailVerified: false, name: 'Bo Li' });
assert.strictEqual(O.userOf('tiktok', {}, { data: { user: { open_id: 'o1', display_name: 'Tik' } } }).id, 'o1');
assert.strictEqual(O.userOf('google', { id_token: 'bad' }), null);
assert.strictEqual(O.uidOf('google', '42'), 'google:42');
assert.strictEqual(O.nicknameOf('Anastasia Long'), 'Anastasia');
assert.strictEqual(O.nicknameOf(''), 'Squisher');
assert.ok(O.returnPage('t0k').includes('com.plushcrush.app://auth?token=t0k'));
assert.ok(!O.messagePage('<b>', 'x').includes('<b>'));
// the Unity app: its state carries the challenge; its code works only with the verifier, for 5 minutes
const crypto = require('crypto');
const V = 'v'.repeat(43);
const CH = crypto.createHash('sha256').update(V).digest('base64url');
assert.ok(O.isChallenge(CH) && !O.isChallenge('') && !O.isChallenge(undefined) && !O.isChallenge(`${CH}"`) && !O.isChallenge([CH]));
const us = O.readState(O.makeState('google', KEY, 1000, 'unity', CH), KEY, 2000);
assert.deepStrictEqual([us.to, us.c], ['unity', CH]);
const code = O.makeCode({ uid: 'google:42', provider: 'google', c: CH }, KEY, 1000);
assert.deepStrictEqual(O.readCode(code, V, KEY, 2000), { uid: 'google:42', provider: 'google' });
assert.strictEqual(O.readCode(code, 'another', KEY, 2000), null, 'another app');
assert.strictEqual(O.readCode(code, undefined, KEY, 2000), null);
assert.strictEqual(O.readCode(code, V, 'other', 2000), null);
assert.strictEqual(O.readCode(code, V, KEY, 1000 + O.CODE_TTL_MS + 1), null, 'too old');
assert.strictEqual(O.readCode(`x${code}`, V, KEY, 2000), null);
assert.strictEqual(O.readCode(O.makeState('google', KEY, 1000, 'unity', CH), V, KEY, 2000), null, "a state isn't a code");
assert.strictEqual(O.readState(code, KEY, 2000), null, "nor a code a state");
assert.ok(O.returnPage(code, 'unity').includes('com.plushcrush.unity://auth?code='));
assert.ok(O.messagePage('a', 'b', 'unity', 'off').includes('com.plushcrush.unity://auth?error=off'));
assert.ok(O.messagePage('a', 'b').includes('com.plushcrush.app://auth?error=1'));
console.log('oauth.test.js: all passed');
