// Invite friends (2026-12-31, the user: "a feature where users can share the game with others, and then they receive a
// prize"): the rules, no Firebase needed (functions/index.js `invite` runs them; tests: node invites.test.js).
//
// Every player has a code of their own (made by the server the first time they open Invite friends: `inviteCodes/{code}`
// → { uid }). A new player types a friend's code within `days` of starting and gets `gift`. Once that new player is
// `level`, they count for the friend who invited them, and the friend claims the `steps`: the prizes for 1, 3, 5 and 10
// friends, once each. Nothing is paid for a tap on SHARE (nobody can tell whether a message was really sent), and only
// numbers and the character each friend plays go back to the app, no names.
//
// The player's own part is the profile's `invite` field, written by the server only (firestore.rules):
//   { code: their code, from: the code they typed (none: not invited), at: when (ms), got: { [step n]: true } }
//
// What the prizes are is data: Firestore config/invite sets any of these without an app update or a deploy; anything
// missing or broken there falls back to DEFAULT_INVITE. Prizes as the level road's (squad.js DEFAULT_LEVELS):
// { k: 'coins' | 'gems', n } or { k: 'chest', t: 'common' | 'rare' | 'epic' | 'legendary', g (its group, optional) }.
//   steps    up to four (the screen has room for four)
//   on       false switches the whole feature off
//   gift     null: nothing for the new player (Apple may ask for that on iOS)

const { playerLevel, owns } = require('./squad');

const DEFAULT_INVITE = {
  on: true,
  level: 5,
  days: 7,
  gift: { k: 'chest', t: 'rare' },
  steps: [
    { n: 1, k: 'chest', t: 'epic' },
    { n: 3, k: 'gems', x: 500 },
    { n: 5, k: 'chest', t: 'legendary' },
    { n: 10, k: 'gems', x: 1500 },
  ],
  link: 'https://play.google.com/store/apps/details?id=com.plushcrush.unity',
};

const num = (v) => (Number.isFinite(Number(v)) ? Number(v) : 0);
const bad = (error) => ({ error });
const CHESTS = ['common', 'rare', 'epic', 'legendary'];

// A prize in one form: { k, t } for a chest, { k, x } for coins or gems (a step's own `n` is its friends).
function prizeOf(r) {
  if (!r || typeof r !== 'object') return null;
  if (r.k === 'chest' && CHESTS.includes(r.t)) return { k: 'chest', t: r.t, ...(typeof r.g === 'string' ? { g: r.g } : {}) };
  if ((r.k === 'coins' || r.k === 'gems') && num(r.x) > 0) return { k: r.k, x: Math.floor(num(r.x)) };
  return null;
}

function inviteOf(cfg) {
  const c = cfg && typeof cfg === 'object' ? cfg : {};
  const whole = (v, d, lo, hi) => (Number.isInteger(v) && v >= lo && v <= hi ? v : d);
  let steps = Array.isArray(c.steps)
    ? c.steps.map((s) => ({ n: whole(s && s.n, 0, 1, 100), ...prizeOf(s) })).filter((s) => s.n && s.k).sort((a, b) => a.n - b.n)
    : [];
  steps = steps.filter((s, i) => i === 0 || s.n !== steps[i - 1].n).slice(0, 4);
  return {
    on: c.on !== false,
    level: whole(c.level, DEFAULT_INVITE.level, 2, 50),
    days: whole(c.days, DEFAULT_INVITE.days, 1, 365),
    gift: c.gift === null ? null : prizeOf(c.gift) || DEFAULT_INVITE.gift,
    steps: steps.length ? steps : DEFAULT_INVITE.steps,
    link: typeof c.link === 'string' && /^https:\/\/\S+$/.test(c.link) ? c.link : DEFAULT_INVITE.link,
  };
}

// The codes: six characters, no vowels (so no words come out) and none that look alike (0 O, 1 I L).
const LETTERS = 'BCDFGHJKMNPQRSTVWXYZ23456789';
const CODE_LEN = 6;
function newCode(randomInt) {
  let s = '';
  for (let i = 0; i < CODE_LEN; i++) s += LETTERS[randomInt(LETTERS.length)];
  return s;
}
// What a player typed as a code (any case, spaces or dashes in it), or null.
function cleanCode(s) {
  const c = String(s ?? '').toUpperCase().replace(/[\s-]/g, '');
  return c.length === CODE_LEN && [...c].every((x) => LETTERS.includes(x)) ? c : null;
}

// The character a player has picked on the Characters page (the profile's `lobby.sel`), or Mittens when it isn't theirs.
function pickOf(p) {
  const sel = p.lobby && typeof p.lobby === 'object' ? p.lobby.sel : null;
  const id = typeof sel === 'string' || typeof sel === 'number' ? String(sel) : '';
  return /^\d{1,4}$/.test(id) && owns(p, id) ? id : '1';
}

// The friends who came with a player's code: how many, how many are far enough to count, and the first PALS of them as
// the screen's party shows them ({ c: their character's id, lv: their level }): those who count first, then as they came.
const PALS = 10;
function countFriends(profiles, cfg, levels) {
  const need = inviteOf(cfg).level;
  const all = profiles.map((p) => ({ c: pickOf(p), lv: playerLevel(p.pxp, levels).level, at: num((p.invite || {}).at) }));
  const ready = all.filter((f) => f.lv >= need).length;
  const pals = all.sort((a, b) => (b.lv >= need) - (a.lv >= need) || a.at - b.at).slice(0, PALS).map(({ c, lv }) => ({ c, lv }));
  return { joined: all.length, ready, pals };
}

// Whether a player may still type a friend's code: `createdMs` is when their profile was made (the server's own
// record of it), or null for "not known".
function canEnter(p, cfg, now, createdMs, tester = false) {
  const c = inviteOf(cfg);
  if (!c.on || (p.invite || {}).from) return false;
  return tester || (createdMs != null && now - createdMs < c.days * 864e5);
}

// Typing a friend's code: { invite, prize } or { error }. `code` is cleaned, `owner` is the friend's profile
// (null: no such code).
function useCode(p, { cfg, code, owner, now, createdMs, tester }) {
  const c = inviteOf(cfg);
  if (!c.on) return bad('invite_off');
  const mine = p.invite || {};
  if (mine.from) return bad('invite_used');
  if (!code) return bad('invite_bad_code');
  if (mine.code === code) return bad('invite_own_code');
  if (!canEnter(p, cfg, now, createdMs, tester)) return bad('invite_too_late');
  if (!owner) return bad('invite_bad_code');
  // two players can't both be the other's friend
  if (mine.code && (owner.invite || {}).from === mine.code) return bad('invite_each_other');
  return { invite: { ...mine, from: code, at: now }, prize: c.gift };
}

// Claiming the prize for `n` friends: { invite, prize } or { error }.
function claimStep(p, { cfg, n, ready }) {
  const c = inviteOf(cfg);
  if (!c.on) return bad('invite_off');
  const step = c.steps.find((s) => s.n === Number(n));
  if (!step) return bad('unknown_reward');
  const mine = p.invite || {};
  const got = mine.got || {};
  if (got[step.n]) return bad('claimed');
  if (num(ready) < step.n) return bad('need_friends');
  return { invite: { ...mine, got: { ...got, [step.n]: true } }, prize: prizeOf(step) };
}

// What the app's Invite friends screen shows.
function statusOf(p, { cfg, friends, now, createdMs, tester }) {
  const c = inviteOf(cfg);
  const mine = p.invite || {};
  const got = mine.got || {};
  return {
    on: c.on,
    code: mine.code || null,
    link: c.link,
    level: c.level,
    joined: friends.joined,
    ready: friends.ready,
    pals: friends.pals,
    gift: c.gift,
    invited: !!mine.from,
    canEnter: canEnter(p, cfg, now, createdMs, tester),
    steps: c.steps.map((s) => ({ ...s, got: !!got[s.n] })),
  };
}

module.exports = { PALS, pickOf, DEFAULT_INVITE, inviteOf, prizeOf, newCode, cleanCode, countFriends, canEnter, useCode, claimStep, statusOf, LETTERS, CODE_LEN };
