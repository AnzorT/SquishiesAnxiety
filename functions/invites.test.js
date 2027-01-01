// Invite friends' rules (invites.js), no Firebase needed:
//   cd functions && node invites.test.js

const assert = require('assert');
const I = require('./invites');
const S = require('./squad');

const DAY = 864e5;
const NOW = Date.parse('2026-12-31T12:00:00Z');
const at = (level) => ({ pxp: S.xpToReach(level, null) });

// the codes: the letters only, read back however they're typed
let k = 0;
const code = I.newCode((n) => (k += 7) % n);
assert.strictEqual(code.length, 6);
assert.strictEqual(I.cleanCode(` ${code.slice(0, 3).toLowerCase()}-${code.slice(3)} `), code);
for (const s of ['', null, undefined, 'BCDF', 'BCDFGHJ', 'ABCDFG', 'BCDF0G', {}]) assert.strictEqual(I.cleanCode(s), null);
assert.ok(!/[AEIOU01L]/.test(I.LETTERS));

// the config: the defaults, a change, and broken values falling back
assert.deepStrictEqual(I.inviteOf(null), I.DEFAULT_INVITE);
const own = I.inviteOf({ level: 3, gift: null, steps: [{ n: 2, k: 'coins', x: 900 }, { n: 1, k: 'chest', t: 'rare' }, { n: 1, k: 'gems', x: 5 }, { n: 4, k: 'chest', t: 'huge' }] });
assert.strictEqual(own.level, 3);
assert.strictEqual(own.gift, null);
assert.deepStrictEqual(own.steps, [{ n: 1, k: 'chest', t: 'rare' }, { n: 2, k: 'coins', x: 900 }]);
const broken = I.inviteOf({ level: 'five', days: -1, steps: 'x', link: 'javascript:1', gift: { k: 'moon' } });
assert.deepStrictEqual(broken, I.DEFAULT_INVITE);
I.DEFAULT_INVITE.steps.forEach((s) => assert.ok(I.prizeOf(s), JSON.stringify(s)));

// a friend counts from the level on
const f = I.countFriends([at(1), at(4), at(5), at(9), {}], null, null);
assert.strictEqual(f.joined, 5);
assert.strictEqual(f.ready, 2);
assert.deepStrictEqual(f.pals.map((x) => x.lv), [5, 9, 1, 4, 1]);
// each friend as the character they've picked, when it's theirs (Mittens else); ten at most, in the order they came
const pal = (lobby, when, rest = {}) => ({ ...at(6), lobby, invite: { at: when }, ...rest });
const party = I.countFriends([pal({ sel: '12' }, 3, { ownedIds: ['12'] }), pal({ sel: 9 }, 1, { col: { 9: { st: 1 } } }), pal({ sel: '30' }, 2), pal({ sel: { x: 1 } }, 4), pal(null, 5)], null, null);
assert.deepStrictEqual(party.pals, [{ c: '9', lv: 6 }, { c: '1', lv: 6 }, { c: '12', lv: 6 }, { c: '1', lv: 6 }, { c: '1', lv: 6 }]);
assert.strictEqual(I.countFriends(Array.from({ length: 14 }, () => at(5)), null, null).pals.length, I.PALS);

// a new player types a friend's code: the gift, once
const owner = { invite: { code: 'BCDFGH' } };
const base = { cfg: null, code: 'BCDFGH', owner, now: NOW, createdMs: NOW - DAY };
const used = I.useCode({ invite: { code: 'MNPQRS' } }, base);
assert.deepStrictEqual(used, { invite: { code: 'MNPQRS', from: 'BCDFGH', at: NOW }, prize: { k: 'chest', t: 'rare' } });
assert.strictEqual(I.useCode({ invite: used.invite }, base).error, 'invite_used');
assert.strictEqual(I.useCode({}, { ...base, code: null }).error, 'invite_bad_code');
assert.strictEqual(I.useCode({}, { ...base, owner: null }).error, 'invite_bad_code');
assert.strictEqual(I.useCode({ invite: { code: 'BCDFGH' } }, base).error, 'invite_own_code');
assert.strictEqual(I.useCode({}, { ...base, createdMs: NOW - 8 * DAY }).error, 'invite_too_late');
assert.strictEqual(I.useCode({}, { ...base, createdMs: null }).error, 'invite_too_late');
assert.ok(I.useCode({}, { ...base, createdMs: NOW - 8 * DAY, tester: true }).invite);
assert.strictEqual(I.useCode({ invite: { code: 'MNPQRS' } }, { ...base, owner: { invite: { code: 'BCDFGH', from: 'MNPQRS' } } }).error, 'invite_each_other');
assert.strictEqual(I.useCode({}, { ...base, cfg: { on: false } }).error, 'invite_off');
assert.strictEqual(I.useCode({}, { ...base, cfg: { gift: null } }).prize, null);

// the prizes: enough friends, once each, the rest of the field kept
const p = { invite: { code: 'BCDFGH', got: { 1: true } } };
assert.strictEqual(I.claimStep(p, { cfg: null, n: 1, ready: 3 }).error, 'claimed');
assert.strictEqual(I.claimStep(p, { cfg: null, n: 5, ready: 3 }).error, 'need_friends');
assert.strictEqual(I.claimStep(p, { cfg: null, n: 2, ready: 3 }).error, 'unknown_reward');
assert.deepStrictEqual(I.claimStep(p, { cfg: null, n: 3, ready: 3 }), { invite: { code: 'BCDFGH', got: { 1: true, 3: true } }, prize: { k: 'gems', x: 500 } });

// what the screen shows
const st = I.statusOf(p, { cfg: null, friends: f, now: NOW, createdMs: NOW - 30 * DAY });
assert.strictEqual(st.code, 'BCDFGH');
assert.deepStrictEqual(st.steps.map((s) => [s.n, s.got]), [[1, true], [3, false], [5, false], [10, false]]);
assert.strictEqual(st.canEnter, false);
assert.strictEqual(st.invited, false);

// every prize can be given by the squad's rules (index.js: squad.giveReward)
const ART = S.outIds(S.ROSTER.map((c) => c.id), S.hiddenOf(null));
const args = { day: '2026-12-31', now: NOW, artIds: ART, hidden: S.hiddenOf(null), setRewards: S.setRewardsOf(null), need: S.copiesOf(null), rainbow: S.rainbowOf(null) };
for (const s of [I.DEFAULT_INVITE.gift, ...I.DEFAULT_INVITE.steps]) {
  const r = I.prizeOf(s);
  const g = S.giveReward({ gems: 10, coins: 0, col: {} }, { ...r, n: r.x }, S.prizeGroup(r, args.day, args.hidden), args);
  assert.ok(g && g.set, JSON.stringify(s));
  if (r.k === 'gems') assert.strictEqual(g.set.gems, 10 + r.x);
  if (r.k === 'chest') assert.strictEqual(g.result.chest.size, r.t);
}

console.log('invites: ok');
