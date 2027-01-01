// Starting the game, nicknames, birthdays and the birthday present, no Firebase needed: node start.test.js
const assert = require('assert');
const fs = require('fs');
const path = require('path');
const B = require('./birthday');
const N = require('./names');
const S = require('./squad');
const { friends, startWith, firstSquad } = require('./start');

const DAY = '2027-03-10', DAY_MS = 864e5, now = Date.parse('2027-03-10T12:00:00Z'), old = now - 30 * DAY_MS;

// --- birthdays
for (const b of ['2014-03-10', '2000-02-29', '1950-12-31', DAY]) assert(B.isBirthday(b, DAY), b);
for (const b of ['2014-02-30', '2015-02-29', '2027-03-11', '1900-01-01', '14-03-2010', '', null, 20140310, '2014-3-1']) assert(!B.isBirthday(b, DAY), String(b));
assert.strictEqual(B.ageOn('2014-03-10', DAY), 13, 'thirteen today');
assert.strictEqual(B.ageOn('2014-03-11', DAY), 12, 'tomorrow');
assert.strictEqual(B.birthdayIn('2012-02-29', 2027), '2027-02-28');
assert.strictEqual(B.birthdayIn('2012-02-29', 2028), '2028-02-29');

// --- the present
const due = (birthday, day = DAY, o = {}) => B.presentYear({ birthday, bday: o.bday }, { day, now: o.now || now, createdMs: o.made === undefined ? old : o.made });
assert.strictEqual(due('2014-03-10'), 2027, 'on the day');
assert.strictEqual(due('2014-03-04'), 2027, 'six days late');
assert.strictEqual(due('2014-03-03'), null, 'a week late');
assert.strictEqual(due('2014-03-11'), null, 'a day early');
assert.strictEqual(due('2014-12-29', '2027-01-02'), 2026, 'over the new year');
assert.strictEqual(due('2014-03-10', DAY, { bday: { y: 2027 } }), null, 'once a year');
assert.strictEqual(due('2014-12-29', '2027-01-02', { bday: { y: 2026 } }), null, 'once, over the new year too');
assert.strictEqual(due('2014-03-10', DAY, { bday: { y: 2026 } }), 2027, 'the next year');
assert.strictEqual(due('2014-03-10', DAY, { made: now - 6 * DAY_MS }), null, 'a squad made for it');
assert.strictEqual(due('2014-03-10', DAY, { made: null }), null);
assert.strictEqual(due(undefined), null, 'never asked');
assert.strictEqual(due('2027-03-08'), null, 'born this year: no birthday yet');

const args = { day: DAY, now, createdMs: old };
const got = S.MOVES.birthday({ birthday: '2014-03-10', gems: 20, coins: 5, totalEarned: 50 }, args);
assert.deepStrictEqual(got.set, { gems: 520, coins: 1005, totalEarned: 1050, bday: { y: 2027, until: now + 7 * DAY_MS } });
assert.deepStrictEqual(got.result, { gems: 500, coins: 1000, until: now + 7 * DAY_MS });
assert.strictEqual(S.MOVES.birthday({ birthday: '2014-03-10', bday: got.set.bday }, args).error, 'no_present');

// --- half price in the Shop, and only then
const art = S.allOut();
const buy = (p, size, t = now) => S.MOVES.groupChest({ gems: 5000, coins: 5000, ...p }, { group: 'snack', size, artIds: art, now: t, random: () => 0.5 });
const sale = { bday: { y: 2027, until: now + 1 } };
for (const [size, cur, n] of [['common', 'coins', 500], ['rare', 'coins', 1200], ['epic', 'gems', 1500], ['legendary', 'gems', 1700]]) {
  const spent = (r) => 5000 - r.set[cur];
  assert.strictEqual(spent(buy({}, size)), n, size);
  assert.strictEqual(spent(buy(sale, size)), n / 2, `${size} at half price`);
  assert.strictEqual(spent(buy(sale, size, now + 1)), n, `${size} once it's over`);
}
assert.strictEqual(S.MOVES.groupChest({ gems: 749, ...sale }, { group: 'snack', size: 'epic', artIds: art, now }).error, 'not_enough_gems');
assert.strictEqual(S.MOVES.swap({ gems: 25, coins: 0, ...sale }, { i: 0, now }).set.coins, 500);
assert.strictEqual(S.MOVES.swap({ gems: 25, coins: 0 }, { i: 0, now }).error, 'not_enough_gems');
assert.strictEqual(S.MOVES.dealChest({ gems: 425, ...sale }, { day: DAY, now, artIds: art, random: () => 0.5 }).set.gems, 0);
// a duplicate from a half-price chest pays back less than it cost: no coins from nothing
for (const [k, size] of ['common', 'rare'].entries()) assert(S.dupeCoinsFor(size, k) < S.SIZES[k].price.n / 2, size);

// --- nicknames
for (const n of ['Mia', 'FluffyPop', 'Grape', 'Peacock', 'Cassie', 'Bob', 'Dora 7', 'Ana-Lu', 'מיקה', 'Essex', 'Titan', '  Mia  ']) assert.strictEqual(N.cleanName(n), n.trim(), n);
for (const n of ['', 'A', 'ElevenChars', '..', '<b>hi</b>', 'a@b.com', 'sh1t', 'Shiiit', 'F.u.c.k', 'a s s', 'big dick', 'N1gga', 'b00bs', '$exy', null]) assert.strictEqual(N.cleanName(n), null, String(n));
// the app's lists are these
const cs = fs.readFileSync(path.join(__dirname, '../unity/Assets/Scripts/Backend/Names.cs'), 'utf8');
const list = (name) => [...new RegExp(`${name} =\\s*\\{([^}]*)\\}`).exec(cs)[1].matchAll(/"([^"]+)"/g)].map((m) => m[1]);
assert.deepStrictEqual(list('Anywhere'), N.ANYWHERE);
assert.deepStrictEqual(list('Words'), N.WORDS);

// --- starting
const hidden = S.hiddenOf(null);
assert.deepStrictEqual(friends(hidden).map((id) => S.BY_ID[id].key).sort(), ['appy', 'bean', 'biscuit', 'blueby', 'dunkie', 'frybo', 'mittens', 'nana', 'sunny'], "the launch's nine Commons");
const idOf = (key) => S.ROSTER.find((c) => c.key === key).id;
const data = { birthday: '2014-03-10', nickname: ' Mia ', friend: idOf('biscuit') };
const start = (p, d = {}) => startWith(p, { ...data, ...d }, { day: DAY, hidden });
assert.deepStrictEqual(start(null), { make: { birthday: '2014-03-10', nickname: 'Mia', friend: idOf('biscuit') } });
assert.deepStrictEqual(start({ fresh: true, adsFree: true }).make.nickname, 'Mia', "Developer mode's reset asks again");
assert.strictEqual(start(null, { birthday: '2030-01-01' }).error, 'birthday');
assert.strictEqual(start(null, { nickname: 'x' }).error, 'nickname');
for (const f of ['boba', 'ribbit', 'bao']) assert.strictEqual(start(null, { friend: idOf(f) }).error, 'friend', `${f} can't be the first friend`);
assert.strictEqual(start(null, { friend: undefined }).error, 'friend');
assert.deepStrictEqual(start({ nickname: 'Old' }), { set: { birthday: '2014-03-10' } }, 'one from before: only the birthday');
assert.deepStrictEqual(start({ nickname: 'Old', birthday: '2000-01-01' }), { already: true }, 'never changed');
assert.deepStrictEqual(firstSquad('12'), { ownedIds: ['0', '12'], lobby: { sel: '12', seen: ['0', '12'] } });
assert.deepStrictEqual(firstSquad(undefined), { ownedIds: ['0', '1'] });
// the chosen friend is the free one: no welcome chest with Mittens on top
const free = (p) => S.MOVES.freeChest(p, { now, day: DAY, artIds: art, random: () => 0.9 }).result.id;
assert.strictEqual(free({ ownedIds: ['0'] }), '1');
assert(!S.owns({ ownedIds: ['0', '12'] }, free({ ownedIds: ['0', '12'], friend: '12' })));
const r = S.MOVES.freeChest({ ownedIds: ['0', '12'], friend: '12' }, { now, day: DAY, artIds: art, random: () => 0.9 });
assert(!(r.set.ownedIds || []).includes('1') && !('col.1' in r.set), 'nobody comes whole');
console.log('start: ok');
