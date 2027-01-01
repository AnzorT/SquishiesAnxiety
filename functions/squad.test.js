// The squad economy's rules (squad.js), no Firebase needed:
//   cd functions && node squad.test.js

const assert = require('assert');
const S = require('./squad');

const ART = S.ROSTER.filter((c) => Number(c.id) < 30).map((c) => c.id); // the 30 with art today
const DAY = '2026-10-06';
const seq = (...xs) => {
  let i = 0;
  return () => xs[i++ % xs.length];
};
// what a move's `set` does to a profile (col.<id> paths included)
function apply(p, set) {
  const out = { ...p, col: { ...(p.col || {}) } };
  Object.entries(set).forEach(([k, v]) => {
    if (k.startsWith('col.')) out.col[k.slice(4)] = v;
    else out[k] = v;
  });
  return out;
}

// roster: the 2026-10-19 design's 86 plus the Nov 13 design's 33, in 11 groups
assert.strictEqual(S.ROSTER.length, 119);
assert.strictEqual(S.GROUPS.length, 11);
assert.strictEqual(S.BY_ID['1'].name, 'Mittens');
assert.strictEqual(S.BY_ID['28'].rar, 3); // Boba is Legendary in the new design
assert.strictEqual(S.BY_ID['59'].key, 'ember'); // renamed Flicker, same art
S.ROSTER.forEach((c) => assert.ok(S.GROUPS.some((g) => g.key === c.set), c.name));
S.SETS.filter((k) => k !== 'dream' && k !== 'pet').forEach((k) => assert.ok(S.SET_OF[k].ids.length >= 3 && S.SET_OF[k].reward, k));
assert.strictEqual(S.SET_OF.dream.reward, null); // Jinni is a Legendary now
assert.strictEqual(S.SET_OF.pet.reward, null); // Nov 13: Pet Shop has no reward (Mama Paws is a Rare)
assert.strictEqual(S.BY_ID[S.SET_OF.snack.reward].key, 'corny'); // Nov 13: Corny, not Chef Bun (now an Epic)
// Avo and Duchess are Legendaries (no Rainbow chest holds them), so the only Rainbows are the groups' rewards
for (const key of ['avo', 'duchess']) {
  const c = S.ROSTER.find((x) => x.key === key);
  assert.ok(c.rar === 3 && !c.reward && c.base, key);
}
assert.deepStrictEqual(S.ROSTER.filter((c) => c.rar === 4).map((c) => c.key).sort(), [...S.REWARD_KEYS].sort());
// Prickle left the design: never out again (a player who owns him keeps him)
assert.ok(S.hiddenOf(null).includes('15') && !S.isOut(S.BY_ID['15'], S.hiddenOf({ groups: { pet: true } })));
// config/roster { groups }: only the groups switched on are out
assert.deepStrictEqual(S.hiddenOf({ groups: { snack: true, pet: true }, hidden: ['3', 'fruit'], shown: S.LATER }).sort(),
  ['15', '3', 'bakery', 'dream', 'elemental', 'forest', 'fruit', 'heroes', 'ocean', 'sky', 'spooky']);
assert.deepStrictEqual(S.SET_OF.elemental.ids, ['80', '81', '82', '83', '84', '85']);
// Ids are permanent (the collection is keyed by them): this list only ever
// grows at the end. Never edit an entry in it.
const KEYS_BY_ID = [
  'nimbo', 'mittens', 'mallow', 'bao', 'dunkie', 'frybo', 'pip', 'bunbun', 'jelli', 'pina', 'finn', 'sealy',
  'biscuit', 'hana', 'choco', 'prickle', 'lumi', 'kiko', 'bubbly', 'twinkle', 'zappi', 'scoop', 'teddy',
  'hoot', 'leo', 'nibbles', 'quill', 'panko', 'boba', 'avo', 'berri', 'lemmy', 'kiwi', 'melo', 'peachy',
  // 38: the turtle, 'shelly' until the Nov 13 design renamed it Sea Turtle and gave 'shelly' to a new pet (99)
  'pitaya', 'tutti', 'puff', 'seaturtle', 'octo', 'marina', 'pearl', 'waffles', 'poppy', 'duchess', 'mamapaws',
  'acorn', 'fawn', 'moss', 'sprout', 'plip', 'breeze', 'dusty', 'aurora', 'boo', 'pixie', 'floof', 'unibun',
  'gumdrop', 'ember', 'drako', 'jinni', 'cuppy', 'chip', 'twisty', 'crois', 'maca', 'puddi', 'mochi',
  'cakey', 'sugarplum', 'chefbun', 'gourdy', 'batty', 'kernel', 'hexie', 'mumbles', 'hocus',
  'countsquishula', 'wisecrack', 'gigagrowth', 'crystalline', 'aeroswift', 'phantasm', 'magmara',
  'chronoshade',
  // the Nov 13 design's
  'truffle', 'ribbit', 'frankie', 'corny', 'peppi', 'nori', 'sunny', 'toco', 'churro', 'khinki', 'maki', 'noodle',
  'flossie', 'shelly', 'tilly', 'pico', 'clover', 'chilla', 'mimi', 'puddles', 'bean', 'zippy', 'nana', 'bing',
  'plummy', 'clemmy', 'appy', 'blueby', 'coco', 'perry', 'grana', 'mangie', 'razzy',
];
assert.deepStrictEqual(S.ROSTER.slice(0, KEYS_BY_ID.length).map((c) => c.key), KEYS_BY_ID);
assert.deepStrictEqual(S.ROSTER.map((c) => c.id), S.ROSTER.map((c, i) => String(i)));
assert.strictEqual(new Set(S.ROSTER.map((c) => c.key)).size, S.ROSTER.length);

// buying chests
let p = { coins: 1000, gems: 200 };
let g;
assert.strictEqual(S.MOVES.buyChest(p, { tier: 'gold', day: DAY }).error, 'not_enough_coins');
let m = S.MOVES.buyChest(p, { tier: 'silver', day: DAY });
assert.deepStrictEqual(m.set, { coins: 400, chestBag: { silver: 1 } });
m = S.MOVES.buyChest(p, { tier: 'crystal', day: DAY });
assert.deepStrictEqual(m.set, { gems: 50, chestBag: { crystal: 1 } });
m = S.MOVES.buyChest(p, { deal: true, day: DAY });
assert.strictEqual(m.set.gems, 95);
assert.strictEqual(m.set.dealDay, DAY);
assert.strictEqual(S.MOVES.buyChest(apply(p, m.set), { deal: true, day: DAY }).error, 'deal_used');

// video chestBag: 3 a day
p = {};
for (let i = 0; i < 3; i++) p = apply(p, S.MOVES.videoChest(p, { day: DAY }).set);
assert.strictEqual(p.chestBag.basic, 3);
assert.strictEqual(S.MOVES.videoChest(p, { day: DAY }).error, 'no_videos_left');
assert.ok(S.MOVES.videoChest(p, { day: '2026-10-07' }).set);

// copies: Common 5, Rare 10, Epic 12, Legendary 14; no Rainbow count (Rainbow takes Legendary's)
assert.deepStrictEqual(S.COPIES, [5, 10, 12, 14]);
const rainbows = S.ROSTER.filter((c) => c.rar === 4);
assert.deepStrictEqual(rainbows.map((c) => S.needOf(c)), rainbows.map(() => 14));
assert.strictEqual(S.needOf(S.ROSTER.find((c) => c.key === 'avo'), [1, 2, 3, 4]), 4);
assert.deepStrictEqual(S.copiesOf({ copies: [1, 2, 3, 4] }), [1, 2, 3, 4]);
// an old five-count list: the Rainbow count is dropped
assert.deepStrictEqual(S.copiesOf({ copies: [1, 2, 3, 4, 5] }), [1, 2, 3, 4]);
assert.deepStrictEqual(S.copiesOf({ copies: [1, 2] }), S.COPIES);
assert.deepStrictEqual(S.copiesOf({ copies: [0, 2, 3, 4] }), S.COPIES);
assert.deepStrictEqual(S.copiesOf({ copies: [1, 2, 3, 4, 5, 6] }), S.COPIES);
// one short of a creature's count
const ready = (id, n = S.needOf(S.BY_ID[id]) - 1) => ({ [id]: n });

// opening: a Common, Normal: its first copy, not in the squad yet
p = { chestBag: { basic: 1 } };
m = S.MOVES.openChest(p, { tier: 'basic', artIds: ART, random: seq(0.1, 0, 0.99) });
assert.strictEqual(m.result.rar, 0);
assert.strictEqual(m.result.isNew, false);
assert.strictEqual(m.result.copies, 1);
assert.strictEqual(m.result.need, 5);
assert.strictEqual(m.result.f, 'n');
assert.strictEqual(m.set.chestBag.basic, 0);
assert.strictEqual(m.set.chestOpens, 1);
assert.deepStrictEqual(m.set.tierPulls, { Common: 1 });
assert.deepStrictEqual(m.set.copies, { [m.result.id]: 1 });
assert.strictEqual(m.set.ownedIds, undefined);
assert.strictEqual(Object.keys(m.set).some((k) => k.startsWith('col.')), false);
assert.strictEqual(S.MOVES.openChest(apply(p, m.set), { tier: 'basic', artIds: ART }).error, 'no_chest');
const id = m.result.id;
// copies 2-4, then the 5th unlocks it and leaves the copies list
p = apply(p, m.set);
for (let n = 2; n <= 4; n++) {
  g = S.grant(p, id, 'n');
  assert.strictEqual(g.result.copies, n);
  assert.strictEqual(g.result.isNew, false);
  p = apply(p, g.set);
}
p.copies = { ...p.copies, 99: 3 };
g = S.grant(p, id, 'n');
assert.ok(g.result.isNew);
assert.strictEqual(g.result.copies, 5);
assert.deepStrictEqual(g.set.ownedIds, [id]);
assert.deepStrictEqual(g.set[`col.${id}`], { f: { n: 1 }, eq: 'n', st: 0 });
assert.deepStrictEqual(g.set.copies, { 99: 3 });
// config/roster's counts
assert.strictEqual(S.grant({}, id, 'n', S.DUPE, false, { need: [1, 1, 1, 1] }).result.isNew, true);

// a duplicate pays coins; a duplicate Shiny pays double
p = { chestBag: { basic: 2 }, ownedIds: [id], coins: 7 };
g = S.grant(p, id, 'n');
assert.strictEqual(g.result.coins, S.DUPE[0]);
assert.strictEqual(g.set.coins, 7 + S.DUPE[0]);
p = apply(p, S.grant(p, id, 's').set);
assert.strictEqual(S.grant(p, id, 's').result.coins, S.DUPE[0] * 2);

// pity: the 30th Gold chest is a Legendary
p = { chestBag: { gold: 1 }, pity: 29 };
m = S.MOVES.openChest(p, { tier: 'gold', artIds: ART, random: seq(0, 0.5, 0.99) });
assert.strictEqual(m.result.rar, 3);
assert.strictEqual(m.set.pity, 0);
// the epic guarantee
p = { chestBag: { basic: 1 }, epic: 9 };
m = S.MOVES.openChest(p, { tier: 'basic', artIds: ART, random: seq(0, 0.5, 0.99) });
assert.strictEqual(m.result.rar, 2);
assert.strictEqual(m.set.epic, 0);

// season chest: no spooky art yet → nothing to give
assert.strictEqual(S.MOVES.openChest({ chestBag: { season: 1 } }, { tier: 'season', artIds: ART }).error, 'empty_chest');

// finishes in a Rainbow chest are 3× as likely: 0.3 → Golden
m = S.MOVES.openChest({ chestBag: { rainbow: 1 } }, { tier: 'rainbow', artIds: ART, random: seq(0.5, 0, 0.003) });
assert.strictEqual(m.result.f, 'g');

// with set rewards on, a set's last member brings its reward and the bonus
const fruit = S.SET_OF.fruit;
const allArt = S.ROSTER.map((c) => c.id);
p = { ownedIds: fruit.ids.slice(0, -1), coins: 0, copies: ready(fruit.ids[fruit.ids.length - 1]) };
// for now (SET_REWARDS off, config/roster's setRewards) it brings nothing extra
assert.strictEqual(S.SET_REWARDS, false);
assert.strictEqual(S.setRewardsOf(null), false);
// (only with Rainbow chests sold: while they're earned, set rewards are off)
assert.strictEqual(S.setRewardsOf({ setRewards: true }), false);
assert.strictEqual(S.setRewardsOf({ setRewards: true, rainbow: 'shop' }), true);
assert.strictEqual(S.setRewardsOf({ setRewards: 'yes', rainbow: 'shop' }), false);
g = S.grant(p, fruit.ids[fruit.ids.length - 1], 'n');
assert.strictEqual(g.result.reward, null);
assert.strictEqual(g.result.coins, 0);
assert.ok(!g.set.ownedIds.includes(fruit.reward));
g = S.grant(p, fruit.ids[fruit.ids.length - 1], 'n', S.DUPE, true);
assert.strictEqual(g.result.reward, fruit.reward);
assert.strictEqual(g.set.coins, S.SET_BONUS);
assert.strictEqual(g.result.coins, S.SET_BONUS);
assert.ok(g.set.ownedIds.includes(fruit.reward));
assert.ok(allArt.length);
// a group with no reward (Dreamland) completes without one
const dream = S.SET_OF.dream;
g = S.grant({ ownedIds: dream.ids.slice(0, -1), coins: 0, copies: ready(dream.ids[dream.ids.length - 1]) }, dream.ids[dream.ids.length - 1], 'n', S.DUPE, true);
assert.strictEqual(g.result.reward, null);
assert.strictEqual(g.result.coins, 0);

// no squishy is sold for coins: chest copies are the only way in
assert.strictEqual(S.MOVES.buyCreature, undefined);
assert.strictEqual(S.creaturePrice, undefined);
assert.strictEqual(S.picks, undefined);

// growing: XP only (written by the app)
p = { ownedIds: ['1'], xp: { 1: 99 } };
assert.strictEqual(S.MOVES.grow(p, { id: '1' }).error, 'need_xp');
p.xp = { 1: 120 };
m = S.MOVES.grow(p, { id: '1' });
assert.deepStrictEqual(Object.keys(m.set), ['col.1']);
assert.strictEqual(m.set['col.1'].st, 1);
p = apply(p, m.set);
assert.strictEqual(S.MOVES.grow(p, { id: '1' }).error, 'need_xp');

// finishes come from chests only; equip one you own
assert.strictEqual(S.MOVES.buyFinish, undefined);
p = apply({ ownedIds: ['1'] }, S.grant({ ownedIds: ['1'] }, '1', 's').set);
assert.strictEqual(S.MOVES.equip(p, { id: '1', f: 's' }).set['col.1'].eq, 's');
p = apply(p, S.MOVES.equip(p, { id: '1', f: 's' }).set);
assert.strictEqual(p.col['1'].eq, 's');
assert.strictEqual(S.MOVES.equip(p, { id: '1', f: 'n' }).set['col.1'].eq, 'n');
assert.strictEqual(S.MOVES.equip(p, { id: '1', f: 'r' }).error, 'not_owned');

// gems → coins
assert.deepStrictEqual(S.MOVES.swap({ gems: 250, coins: 5 }, { i: 1 }).set, { gems: 50, coins: 2255 });
// Blitz saves: 10 gems, then twice the last each time in the run, never past 320
assert.deepStrictEqual(S.MOVES.blitzSave({ gems: 25 }, { i: 0 }), { set: { gems: 15 }, result: { gems: 10 } });
assert.deepStrictEqual(S.MOVES.blitzSave({ gems: 25 }, { i: 1 }).set, { gems: 5 });
assert.strictEqual(S.MOVES.blitzSave({ gems: 25 }, { i: 2 }).error, 'not_enough_gems');
assert.strictEqual(S.blitzSaveGems(9), 320);
assert.strictEqual(S.blitzSaveGems(NaN), 10);
// a hint past the level's first: 5 gems
assert.deepStrictEqual(S.MOVES.hintGems({ gems: 12 }, {}), { set: { gems: 7 }, result: { gems: 5 } });
assert.strictEqual(S.MOVES.hintGems({ gems: 4 }, {}).error, 'not_enough_gems');

// the start: 600 gems, once
let st = S.withStart({});
assert.deepStrictEqual(st.set, { gems: 600 });
assert.deepStrictEqual(S.MOVES.start(st.p).result, { gems: 600 });
assert.deepStrictEqual(S.withStart({ gems: 0 }).set, {});

// the old welcome chest (a pre-v6 bag): always Mittens, and not for sale
m = S.MOVES.openChest({ chestBag: { welcome: 1 } }, { tier: 'welcome', artIds: ART, random: seq(0.99) });
assert.strictEqual(m.result.id, '1');
assert.ok(m.result.isNew);
assert.strictEqual(S.MOVES.buyChest({ coins: 1e6, gems: 1e6 }, { tier: 'welcome', day: DAY }).error, 'unknown_chest');

// the daily gift: once a day; the streak day's gems (up to 20), or an extra free chest
m = S.MOVES.dailyGift({ gems: 1 }, { day: DAY, reward: { kind: 'gems', amount: 99 } });
assert.strictEqual(m.set.gems, 1 + 20);
assert.deepStrictEqual(S.MOVES.dailyGift({ gems: 1 }, { day: DAY, reward: { kind: 'coins', amount: 100 } }).set, { giftDay: DAY });
assert.strictEqual(S.MOVES.dailyGift({ giftDay: DAY }, { day: DAY }).error, 'gift_used');
m = S.MOVES.dailyGift({ freeBonus: 1 }, { day: DAY, reward: { kind: 'chest' } });
assert.strictEqual(m.set.freeBonus, 2);
assert.strictEqual(m.set.chestBag, undefined);

// --- v6 group chests (REDESIGN_V6 step 5) ---
const ALL = S.ROSTER.map((c) => c.id);
const NOW = Date.parse('2026-10-20T12:00:00Z');
const D20 = '2026-10-20';
// the lineup: three of the ten non-season groups, the same for one day, changing by day
const L20 = S.lineup(D20);
assert.strictEqual(L20.length, 3);
assert.ok(L20.every((k) => k !== 'spooky' && S.GROUPS.some((g) => g.key === k)));
assert.deepStrictEqual(S.lineup(D20), L20);
assert.notDeepStrictEqual(S.lineup('2026-10-21'), L20);

// not out yet: the Heroes groups (squad.js HIDDEN, or config/roster's list), and the retired creatures always
assert.deepStrictEqual(S.hiddenOf(null), ['heroes', 'elemental', ...S.OFF, '15', ...S.LATER]);
assert.deepStrictEqual(S.hiddenOf({ hidden: [] }), ['15', ...S.LATER]);
assert.deepStrictEqual(S.hiddenOf({ hidden: 'x' }), S.HIDDEN.concat(S.OFF, S.RETIRED, S.LATER));
// the launch's 30: 3 Common, 3 Rare, 2 Epic and 2 Legendary (no Rainbow) of each of the three groups; every chest of a
// group has something in it; config/roster's `shown` brings one of the others out
{
  const launch = { groups: { snack: true, fruit: true, pet: true } };
  const out = S.ROSTER.filter((c) => S.isOut(c, S.hiddenOf(launch)));
  assert.strictEqual(out.length, 30);
  for (const k of ['snack', 'fruit', 'pet']) {
    assert.deepStrictEqual([0, 1, 2, 3, 4].map((r) => out.filter((c) => c.set === k && c.rar === r).length), [3, 3, 2, 2, 0], k);
    for (const size of ['common', 'rare', 'epic', 'legendary']) assert.ok(S.chestPool(k, size, out.map((c) => c.id)).length, k + ' ' + size);
  }
  assert.ok(['bunbun', 'boba', 'sunny', 'pitaya', 'melo'].every((k) => out.some((c) => c.key === k)) && !out.some((c) => ['choco', 'noodle', 'avo', 'corny', 'tutti', 'churro', 'razzy'].includes(c.key)));
  assert.ok(!S.hiddenOf({ ...launch, shown: ['94'] }).includes('94') && S.hiddenOf({ ...launch, shown: ['94'] }).includes('97'));
}
assert.ok(!S.groupOut('elemental') && S.groupOut('elemental', []) && S.groupOut('ocean'));
assert.deepStrictEqual(S.outIds(['1', '79', '80', '85', 'x']), ['1']);
assert.deepStrictEqual(S.outIds(['1', '79', '80'], ['80']), ['1', '79']); // one creature by id
// no HOT slot is a hidden group, on any day; there are three either way
for (let d = 1; d <= 60; d++) {
  const day = `2026-11-${String((d % 30) + 1).padStart(2, '0')}`;
  assert.ok(S.lineup(day).every((k) => !S.HIDDEN.includes(k)), day);
  assert.strictEqual(S.lineup(day, []).length, 3);
}
// a hidden group's chest isn't for sale; once it's out it is
assert.strictEqual(S.MOVES.groupChest({ coins: 1000 }, { group: 'elemental', size: 'common', artIds: ALL, random: seq(0.99) }).error, 'unknown_chest');
assert.ok(S.MOVES.groupChest({ gems: 2000 }, { group: 'elemental', size: 'epic', artIds: ALL, hidden: [], random: seq(0.99, 0.1, 0.1, 0.5) }).result.id);

// a Common chest, no upgrade (first roll 0.99), a Common pull of the group
m = S.MOVES.groupChest({ coins: 1000, gems: 0 }, { group: 'ocean', size: 'common', artIds: ALL, random: seq(0.99, 0.1, 0.1, 0.5) });
assert.strictEqual(m.result.final, 'common');
assert.strictEqual(m.result.upgraded, false);
assert.strictEqual(S.BY_ID[m.result.id].set, 'ocean');
assert.strictEqual(m.result.rar, 0);
assert.strictEqual(m.result.isNew, false); // a first copy
assert.strictEqual(m.result.copies, 1);
assert.strictEqual(m.result.need, 5);
assert.deepStrictEqual(m.set.copies, { [m.result.id]: 1 });
// no coins from a chest unless it's a duplicate (the user, 2026-10-25)
assert.strictEqual(m.result.dupeCoins, 0);
assert.strictEqual(m.result.coins, 0);
assert.strictEqual(m.set.coins, 1000 - 500);
assert.strictEqual(m.set.passXp, 20);
// its last copy from a chest unlocks it
const oceanId = m.result.id;
m = S.MOVES.groupChest({ coins: 1000, copies: ready(oceanId) }, { group: 'ocean', size: 'common', artIds: [oceanId], random: seq(0.99, 0.1, 0.1, 0.5) });
assert.ok(m.result.isNew);
assert.strictEqual(m.result.copies, 5);
assert.deepStrictEqual(m.set.ownedIds, [oceanId]);
// the first-run tutorial's chest (tut "2"): a Snack Shack common the player hasn't got, never upgraded
// (an upgrade roll of 0 would upgrade an ordinary chest), once
{
  const snackCommons = S.ROSTER.filter((c) => c.set === 'snack' && c.rar === 0).map((c) => c.id);
  const had = snackCommons[0];
  for (let i = 0; i < 12; i++) {
    const t = S.MOVES.groupChest({ coins: 500, tut: '2', copies: { [had]: 1 } }, { group: 'snack', size: 'common', artIds: ALL, random: seq((i + 0.5) / 12) });
    assert.ok(snackCommons.includes(t.result.id) && t.result.id !== had, 'a snack common not had');
    assert.strictEqual(t.result.upgraded, false);
    assert.strictEqual(t.result.copies, 1);
    assert.strictEqual(t.set['tutPaid.chest'], true);
    assert.strictEqual(t.set.coins, 0);
  }
  // with the 300 coins the tutorial gave before (or anything up to the price): all of them; not with less, nor
  // for another chest
  const cheap = (p, group = 'snack') => S.MOVES.groupChest(p, { group, size: 'common', artIds: ALL, random: seq(0.5, 0.5, 0.5) });
  assert.strictEqual(cheap({ coins: 300, tut: '2' }).set.coins, 0);
  assert.strictEqual(cheap({ coins: 420, tut: '2' }).set.coins, 0);
  assert.strictEqual(cheap({ coins: 700, tut: '2' }).set.coins, 200);
  assert.strictEqual(cheap({ coins: 299, tut: '2' }).error, 'not_enough_coins');
  assert.strictEqual(cheap({ coins: 300, tut: '2' }, 'ocean').error, 'not_enough_coins');
  assert.strictEqual(cheap({ coins: 300, tut: '2', tutPaid: { chest: true } }).error, 'not_enough_coins');
  assert.strictEqual(cheap({ coins: 300 }).error, 'not_enough_coins');
  // paid already, another step, another chest: as ever
  assert.strictEqual(S.MOVES.groupChest({ coins: 500, tut: '2', tutPaid: { chest: true } }, { group: 'snack', size: 'common', artIds: ALL, random: seq(0.99, 0.1, 0.5) }).set['tutPaid.chest'], undefined);
  assert.strictEqual(S.MOVES.groupChest({ coins: 500, tut: '3' }, { group: 'snack', size: 'common', artIds: ALL, random: seq(0.99, 0.1, 0.5) }).set['tutPaid.chest'], undefined);
  assert.strictEqual(S.MOVES.groupChest({ coins: 500, tut: '2' }, { group: 'ocean', size: 'common', artIds: ALL, random: seq(0.99, 0.1, 0.5) }).set['tutPaid.chest'], undefined);
}
// a Rainbow (a set reward from a chest) takes Legendary's 14 (whichever roll of the snack set chest gives Corny)
const cornyRoll = Array.from({ length: 40 }, (_, i) => (i + 0.5) / 40)
  .map((r) => S.MOVES.groupChest({ gems: 1e4, ownedIds: ['28'] }, { group: 'snack', size: 'set', artIds: ALL, rainbow: 'shop', random: seq(0.99, r, 0.5) }))
  .find((x) => x.result && x.result.id === S.SET_OF.snack.reward);
assert.ok(cornyRoll, 'the snack set chest can give its reward');
assert.strictEqual(cornyRoll.result.need, 14);
// prices and money checks
assert.strictEqual(S.MOVES.groupChest({ coins: 499 }, { group: 'ocean', size: 'common', artIds: ALL }).error, 'not_enough_coins');
assert.strictEqual(S.MOVES.groupChest({ gems: 1499 }, { group: 'ocean', size: 'epic', artIds: ALL }).error, 'not_enough_gems');
assert.strictEqual(S.MOVES.groupChest({ gems: 1e4 }, { group: 'nope', size: 'epic', artIds: ALL }).error, 'unknown_chest');
assert.strictEqual(S.MOVES.groupChest({ gems: 1e4 }, { group: 'ocean', size: 'huge', artIds: ALL }).error, 'unknown_chest');
m = S.MOVES.groupChest({ gems: 700, coins: 0 }, { group: 'snack', size: 'set', artIds: ALL, rainbow: 'shop', random: seq(0.5) });
assert.strictEqual(m.set.gems, 20);
assert.strictEqual(m.result.rar, 4); // a Rainbow chest holds only a Rainbow
assert.strictEqual(m.set.passXp, 80);
// the prices (the user, 2026-12-24)
assert.deepStrictEqual(S.SIZES.slice(0, 4).map((x) => `${x.price.n} ${x.price.cur}`), ['500 coins', '1200 coins', '1500 gems', '1700 gems']);
// the first-smash upgrade, one roll: a Common to Rare 5%, Epic 3%, Legendary 2.2%; a Rare to Epic 3%, Legendary 2.2%
{
  const upTo = (size, roll) => S.MOVES.groupChest({ coins: 5000 }, { group: 'snack', size, artIds: ALL, random: seq(roll, 0.5, 0.5) }).result;
  for (const [roll, final] of [[0, 'rare'], [0.0499, 'rare'], [0.0501, 'epic'], [0.0799, 'epic'], [0.0801, 'legendary'], [0.1019, 'legendary'], [0.1021, 'common'], [0.99, 'common']]) {
    assert.strictEqual(upTo('common', roll).final, final, `common ${roll}`);
    assert.strictEqual(upTo('common', roll).upgraded, final !== 'common');
  }
  for (const [roll, final] of [[0, 'epic'], [0.0299, 'epic'], [0.0301, 'legendary'], [0.0519, 'legendary'], [0.0521, 'rare'], [0.99, 'rare']]) assert.strictEqual(upTo('rare', roll).final, final, `rare ${roll}`);
}
// an Epic never upgrades
m = S.MOVES.groupChest({ gems: 2000 }, { group: 'snack', size: 'epic', artIds: ALL, random: seq(0.01, 0.01, 0.5) });
assert.strictEqual(m.result.final, 'epic');
// no Lucky meter any more: a Common chest stays Common however long the run without an Epic
m = S.MOVES.groupChest({ coins: 1000, epic: 9 }, { group: 'ocean', size: 'common', artIds: ALL, random: seq(0.99, 0.01, 0.5, 0.5) });
assert.strictEqual(m.result.rar, 0);
assert.strictEqual(m.result.luck, undefined);
assert.strictEqual(m.set.epic, undefined);

// --- each chest holds only its own rarity (user, 2026-11-18) ---
const OUT_NOW = S.outIds(ALL);
// (2026-12-28) the Fruit Patch's Common and Rare pals are all newer than the old catalog's documents: with only those
// their chests are empty (the user's report); with every pal that's out, each chest sold holds something
{
  const catalog = ALL.filter((id) => Number(id) < 86);
  for (const size of ['common', 'rare']) assert.strictEqual(S.MOVES.groupChest({ coins: 1e6 }, { group: 'fruit', size, artIds: S.outIds(catalog) }).error, 'empty_chest');
  const groups = { snack: true, fruit: true, pet: true };
  const hid = S.hiddenOf({ groups });
  assert.deepStrictEqual([...new Set(S.allOut(hid).map((id) => S.BY_ID[id].set))].sort(), Object.keys(groups).sort());
  for (const group of Object.keys(groups))
    for (const size of ['common', 'rare', 'epic', 'legendary']) {
      const r = S.MOVES.groupChest({ coins: 1e6, gems: 1e6 }, { group, size, artIds: S.allOut(hid) });
      assert.ok(r.result && S.BY_ID[r.result.id].set === group, `${group} ${size}: ${r.error}`);
    }
}
const SOLD_SIZES = ['common', 'rare', 'epic', 'legendary'];
for (const group of S.GROUPS.map((x) => x.key).filter((k) => S.groupOut(k))) {
  SOLD_SIZES.forEach((size, rar) => {
    for (let i = 0; i < 150; i++) {
      const r = S.MOVES.groupChest({ coins: 1e6, gems: 1e6 }, { group, size, artIds: OUT_NOW }).result;
      assert.strictEqual(r.group, group);
      // an upgraded chest holds the rarity it became; every other chest its own
      assert.strictEqual(S.BY_ID[r.id].rar, S.SIZE_I[r.final], `${group} ${size} gave ${S.BY_ID[r.id].name}`);
      assert.strictEqual(r.rar, S.SIZE_I[r.final]);
      if (!r.upgraded) assert.strictEqual(r.rar, rar);
      assert.strictEqual(S.BY_ID[r.id].set, group);
    }
  });
}
// sold with Rainbow chests on (config/roster rainbow: 'shop'), a Rainbow chest holds only its group's Rainbow
for (const group of ['snack', 'fruit', 'ocean', 'forest', 'sky', 'bakery']) {
  const r = S.MOVES.groupChest({ gems: 1e4 }, { group, size: 'set', artIds: ALL, rainbow: 'shop' }).result;
  assert.strictEqual(r.id, S.SET_OF[group].reward, group);
}
// every creature that's out can still be found: its own chest, or its group's Rainbow chest
for (const id of OUT_NOW) {
  const c = S.BY_ID[id];
  if (c.pass) continue;
  if (c.reward) assert.strictEqual(S.SET_OF[c.set].reward, id, c.name);
  else assert.ok(S.chestPool(c.set, S.SIZES[c.rar].k, OUT_NOW).includes(c), c.name);
}
// a group with none of a rarity doesn't sell that chest, and charges nothing
assert.strictEqual(S.MOVES.groupChest({ coins: 1000 }, { group: 'elemental', size: 'common', artIds: ALL, hidden: [] }).error, 'empty_chest');
assert.strictEqual(S.MOVES.groupChest({ gems: 1e4 }, { group: 'pet', size: 'set', artIds: ALL, rainbow: 'shop' }).error, 'empty_chest');
// a chest that's given for such a group still keeps its rarity, from a group that has some
m = S.openGroup({}, 'elemental', 'common', { artIds: ALL, random: seq(0.99, 0.5) });
assert.strictEqual(m.result.rar, 0);
assert.strictEqual(S.BY_ID[m.result.id].rar, 0);
assert.strictEqual(m.result.group, S.BY_ID[m.result.id].set);
assert.notStrictEqual(m.result.group, 'elemental');
// an upgrade only goes to a chest the group can fill (here only its Commons are out)
m = S.openGroup({}, 'ocean', 'common', { artIds: S.ROSTER.filter((c) => c.set === 'ocean' && c.rar === 0).map((c) => c.id), random: seq(0.06, 0.5, 0.5) });
assert.strictEqual(m.result.final, 'common');
assert.strictEqual(m.result.upgraded, false);
// a duplicate pays 7% of the chest's worth in coins (a gem at 40 coins)
const dupId = S.ROSTER.find((c) => c.set === 'ocean' && c.rar === 0).id;
assert.deepStrictEqual(S.SIZES.map((t) => S.dupeCoinsFor(t.k)), [35, 84, 1050, 1190, 476]);
assert.strictEqual(S.chestWorth('legendary'), 1700 * 10);
m = S.MOVES.groupChest({ coins: 1000, ownedIds: S.ROSTER.filter((c) => c.set === 'ocean').map((c) => c.id) }, { group: 'ocean', size: 'common', artIds: ALL, random: seq(0.99, 0.01, 0.01, 0.5) });
assert.strictEqual(m.result.isNew, false);
assert.strictEqual(m.result.dupeCoins, 35);
assert.strictEqual(m.result.coins, 0);
assert.strictEqual(m.set.coins, 500 + 35);
// …of the chest it opened as: a Common that upgraded to Epic pays an Epic's
m = S.MOVES.groupChest({ coins: 1000, ownedIds: S.ROSTER.filter((c) => c.set === 'snack').map((c) => c.id) }, { group: 'snack', size: 'common', artIds: ALL, random: seq(0.06, 0.5, 0.5, 0.5, 0.5) });
assert.strictEqual(m.result.final, 'epic');
assert.strictEqual(m.result.dupeCoins, 1050);
assert.strictEqual(m.set.coins, 500 + 1050);
// with set rewards on, never a set reward; never a creature without art
assert.strictEqual(S.MOVES.groupChest({ gems: 1e4 }, { group: 'snack', size: 'set', artIds: ALL, rainbow: 'shop', setRewards: true }).error, 'empty_chest');
for (let i = 0; i < 200; i++) {
  const r = S.MOVES.groupChest({ gems: 1e4 }, { group: 'snack', size: 'legendary', artIds: ALL, rainbow: 'shop', setRewards: true }).result;
  assert.ok(!S.BY_ID[r.id].reward);
}
// sold, a group's Rainbow chest always holds its reward (Corny, since the Nov 13 design)
const chefBun = S.SET_OF.snack.reward;
for (let i = 0; i < 100; i++) assert.strictEqual(S.MOVES.groupChest({ gems: 1e4 }, { group: 'snack', size: 'set', artIds: ALL, rainbow: 'shop' }).result.id, chefBun);
// it comes as a Rainbow (rar 4), with no set bonus
const rollReward = (owned, fin) => Array.from({ length: 40 }, (_, i) => (i + 0.5) / 40)
  .map((r) => S.MOVES.groupChest({ gems: 1e4, ownedIds: owned }, { group: 'snack', size: 'set', artIds: ALL, rainbow: 'shop', random: seq(0.99, r, fin) }))
  .find((x) => x.result && x.result.id === chefBun);
m = rollReward(['28'], 0.5);
assert.ok(m);
assert.strictEqual(m.result.rar, 4);
assert.strictEqual(m.result.reward, null);
// its duplicate pays 7% of the Rainbow chest's worth
m = rollReward(['28', chefBun], 0.9);
assert.strictEqual(m.result.dupeCoins, S.dupeCoinsFor('set'));
// with set rewards on, a set's last member from a chest brings the reward
const snackLast = S.SET_OF.snack.ids.find((id) => S.BY_ID[id].rar === 0);
m = S.MOVES.groupChest({ coins: 1e4, ownedIds: S.SET_OF.snack.ids.filter((id) => id !== snackLast), copies: ready(snackLast) }, { group: 'snack', size: 'common', artIds: [snackLast], setRewards: true, rainbow: 'shop', random: seq(0.99, 0.1, 0.1, 0.5) });
assert.strictEqual(m.result.reward, chefBun);
assert.strictEqual(S.MOVES.groupChest({ gems: 1e4 }, { group: 'snack', size: 'epic', artIds: [] }).error, 'empty_chest');
// the free chest: today's first HOT group, Common, every 4 h
m = S.MOVES.freeChest({ ownedIds: ['1'] }, { now: NOW, day: D20, artIds: ALL, random: seq(0.99, 0.1, 0.1, 0.5) });
assert.strictEqual(m.result.group, L20[0]);
assert.strictEqual(m.result.size, 'common');
assert.strictEqual(m.set.freeAt, NOW + S.FREE_MS);
assert.strictEqual(S.MOVES.freeChest({ freeAt: NOW + 1 }, { now: NOW, day: D20, artIds: ALL }).error, 'not_yet');
// a streak's extra free chest: used while the timer runs, the timer kept
m = S.MOVES.freeChest({ ownedIds: ['1'], freeAt: NOW + 1, freeBonus: 2 }, { now: NOW, day: D20, artIds: ALL });
assert.strictEqual(m.set.freeBonus, 1);
assert.strictEqual(m.set.freeAt, undefined);
// the timer first when both are there
m = S.MOVES.freeChest({ ownedIds: ['1'], freeBonus: 2 }, { now: NOW, day: D20, artIds: ALL });
assert.strictEqual(m.set.freeBonus, undefined);
assert.strictEqual(m.set.freeAt, NOW + S.FREE_MS);
// a new player's first free chest is the welcome one: Mittens, from its
// group, no upgrade (a roll that would upgrade)
m = S.MOVES.freeChest({ epic: 9 }, { now: NOW, day: D20, artIds: ALL, random: seq(0.001, 0.001, 0.5) });
assert.strictEqual(m.result.id, '1');
assert.ok(m.result.isNew); // whole, not a copy
assert.deepStrictEqual(m.set.ownedIds, ['1']);
assert.strictEqual(m.result.group, S.BY_ID['1'].set);
assert.strictEqual(m.result.final, 'common');
assert.strictEqual(m.set.chestOpens, 1);
assert.strictEqual(m.set.freeAt, NOW + S.FREE_MS);
// not once a chest is opened, nor with Mittens
for (const p of [{ chestOpens: 1 }, { ownedIds: ['1'] }]) assert.strictEqual(S.MOVES.freeChest(p, { now: NOW, day: D20, artIds: ALL, random: seq(0.99, 0.1, 0.1, 0.5) }).result.group, L20[0]);
// the ad chest: the second HOT group's Rare, 3 a day
m = S.MOVES.adChest({}, { now: NOW, day: D20, artIds: ALL, random: seq(0.99, 0.1, 0.1, 0.5) });
assert.strictEqual(m.result.group, L20[1]);
assert.strictEqual(m.result.size, 'rare');
assert.deepStrictEqual(m.set.adChests, { day: D20, n: 1 });
assert.strictEqual(S.MOVES.adChest({ adChests: { day: D20, n: 3 } }, { day: D20, artIds: ALL }).error, 'no_videos_left');
assert.ok(!S.MOVES.adChest({ adChests: { day: '2026-10-19', n: 3 } }, { day: D20, artIds: ALL }).error);
// the daily deal: 850 gems (half a Legendary's price) for a Legendary of the first HOT group + 2,000 coins, once a day
assert.strictEqual(S.GDEAL.was, S.SIZES[S.SIZE_I[S.GDEAL.size]].price.n);
assert.strictEqual(S.GDEAL.gems * 2, S.GDEAL.was);
m = S.MOVES.dealChest({ gems: 930, coins: 5 }, { day: D20, artIds: ALL, random: seq(0.5) });
assert.strictEqual(m.result.group, L20[0]);
assert.strictEqual(m.result.final, 'legendary');
assert.strictEqual(m.set.gems, 80);
assert.strictEqual(m.set.dealDay, D20);
assert.strictEqual(m.set.coins, 5 + 2000 + m.result.coins + m.result.dupeCoins + m.result.setBonus);
assert.strictEqual(S.MOVES.dealChest({ gems: 930, dealDay: D20 }, { day: D20, artIds: ALL }).error, 'deal_used');
assert.strictEqual(S.MOVES.dealChest({ gems: 849 }, { day: D20, artIds: ALL }).error, 'not_enough_gems');

// --- offers: the season pass, the 7-day streak, the gem jar (REDESIGN_V6 step 7) ---
const OFF = S.DEFAULT_OFFERS;
const SEASON_ON = Date.parse('2026-10-25T12:00:00Z');
// node 0: 300 coins at 0 XP; once
m = S.MOVES.passClaim({ coins: 10 }, { i: 0, offers: OFF, now: SEASON_ON, day: D20, artIds: ALL });
assert.strictEqual(m.set.coins, 310);
assert.deepStrictEqual(m.set.passGot, { spooky: { 0: true } });
assert.strictEqual(S.MOVES.passClaim({ passGot: { spooky: { 0: true } } }, { i: 0, offers: OFF, now: SEASON_ON }).error, 'claimed');
// node 1: a gold one (needs the pass) at 100 XP; a chest of the season
assert.strictEqual(S.MOVES.passClaim({ passXp: 50 }, { i: 1, offers: OFF, now: SEASON_ON }).error, 'need_xp');
assert.strictEqual(S.MOVES.passClaim({ passXp: 150 }, { i: 1, offers: OFF, now: SEASON_ON }).error, 'need_pass');
m = S.MOVES.passClaim({ passXp: 150, passPrem: { spooky: true } }, { i: 1, offers: OFF, now: SEASON_ON, day: D20, artIds: ALL, random: seq(0.99, 0.1, 0.1, 0.5) });
assert.strictEqual(m.result.kind, 'chest');
assert.strictEqual(m.result.chest.group, 'spooky');
assert.strictEqual(S.MOVES.passClaim({}, { i: 0, offers: OFF, now: Date.parse('2026-11-02T00:00:00Z') }).error, 'season_over');
assert.strictEqual(S.MOVES.passClaim({}, { i: 9, offers: OFF, now: SEASON_ON }).error, 'unknown_reward');
// the streak: day 1 coins, then day 2 gems the next day, a missed day starts over
m = S.MOVES.streakClaim({ coins: 0 }, { offers: OFF, day: D20, artIds: ALL });
assert.strictEqual(m.result.day, 1);
assert.strictEqual(m.set.coins, 200);
assert.deepStrictEqual(m.set.shopStreak, { count: 1, last: D20 });
assert.strictEqual(S.MOVES.streakClaim({ shopStreak: { count: 1, last: D20 } }, { offers: OFF, day: D20 }).error, 'claimed');
m = S.MOVES.streakClaim({ gems: 5, shopStreak: { count: 1, last: D20 } }, { offers: OFF, day: '2026-10-21', artIds: ALL });
assert.strictEqual(m.result.day, 2);
assert.strictEqual(m.set.gems, 35);
m = S.MOVES.streakClaim({ shopStreak: { count: 4, last: '2026-10-18' } }, { offers: OFF, day: D20, artIds: ALL });
assert.strictEqual(m.result.day, 1);
// day 3: a Common chest of the third HOT group
m = S.MOVES.streakClaim({ shopStreak: { count: 2, last: '2026-10-19' } }, { offers: OFF, day: D20, artIds: ALL, random: seq(0.99, 0.1, 0.1, 0.5) });
assert.strictEqual(m.result.kind, 'chest');
assert.strictEqual(m.result.chest.group, S.lineup(D20)[2]);
assert.strictEqual(m.result.chest.size, 'common');
// the jar: 100 gems a video, 3 videos every 5 hours, free at 1500; never sold
const JAR = OFF.offers.find((o) => o.kind === 'jar');
assert.strictEqual(JAR.product, undefined);
{
  const H = 3600e3;
  const t0 = 1e12;
  let p = { gems: 7 };
  const go = (move, now, offers = null) => {
    const r = S.MOVES[move](p, { now, offers });
    if (!r.error) p = { ...p, ...r.set };
    return r.error || r.result;
  };
  assert.deepStrictEqual(S.jarOf(p, JAR, t0), { gems: 0, max: 1500, add: 100, videos: 3, left: 3, resetAt: 0, full: false });
  assert.deepStrictEqual(go('jarVideo', t0), { from: 0, gems: 100, max: 1500, left: 2, full: false });
  go('jarVideo', t0 + H);
  assert.strictEqual(go('jarVideo', t0 + 2 * H).left, 0);
  // the window runs from its first video, not its last
  assert.strictEqual(S.jarOf(p, JAR, t0 + 2 * H).resetAt, t0 + 5 * H);
  assert.strictEqual(go('jarVideo', t0 + 5 * H - 1), 'jar_wait');
  // over: 3 again; and 3 again after a window with only 1 watched
  assert.strictEqual(go('jarVideo', t0 + 5 * H).left, 2);
  assert.strictEqual(S.jarOf(p, JAR, t0 + 10 * H).left, 3);
  assert.strictEqual(go('jarVideo', t0 + 10 * H).left, 2);
  assert.strictEqual(p.gemJar.gems, 500);
  assert.strictEqual(p.gems, 7);
  assert.strictEqual(go('jarClaim', t0 + 10 * H), 'jar_not_full');
  // 15 videos fill it; no more until it's opened
  let now = t0 + 10 * H;
  let r;
  while (p.gemJar.gems < 1500) {
    r = go('jarVideo', now);
    if (r === 'jar_wait') now += 5 * H;
  }
  assert.strictEqual(r.full, true);
  assert.strictEqual(go('jarVideo', now + 5 * H), 'jar_full');
  const { at, n } = p.gemJar;
  assert.deepStrictEqual(go('jarClaim', now), { granted: 'gems', gems: 1500, offer: 'jar' });
  assert.strictEqual(p.gems, 1507);
  assert.deepStrictEqual(p.gemJar, { gems: 0, at, n }); // the window runs on
  assert.strictEqual(go('jarClaim', now), 'jar_not_full');
  // an old config/offers row (no new numbers) works the same; one switched off doesn't
  p = {};
  assert.strictEqual(go('jarVideo', t0, { offers: [{ id: 'jar', kind: 'jar', product: 'offer_gem_jar', max: 500, per: 25 }] }).max, 1500);
  assert.strictEqual(go('jarVideo', t0, { offers: [{ id: 'jar', kind: 'jar', enabled: false }] }), 'jar_off');
  // the gems the jar held before (jarFill, or a gem per 25 coins; up to 500) carry over, once
  assert.strictEqual(S.jarOf({ jarFill: 370, totalEarned: 1e7 }, JAR, t0).gems, 370);
  assert.strictEqual(S.jarOf({ jarFill: 9999 }, JAR, t0).gems, 500);
  assert.strictEqual(S.jarOf({ totalEarned: 2500, jarBase: 2000 }, JAR, t0).gems, 20);
  p = { jarFill: 500 };
  assert.strictEqual(go('jarVideo', t0).gems, 600);
  assert.strictEqual(S.jarOf({ ...p, jarFill: 500, gemJar: { ...p.gemJar, gems: 0 } }, JAR, t0).gems, 0);
}
// Developer mode fills it: from what's in it (from empty when it was full), the video window as it was, and it opens as any
{
  assert.deepStrictEqual(S.fillJar({ gemJar: { gems: 600, at: 5, n: 2 } }), { gemJar: { gems: 1500, at: 5, n: 2 }, jar: { from: 600, gems: 1500 } });
  assert.deepStrictEqual(S.fillJar({ gemJar: { gems: 1500, at: 5, n: 2 } }).jar, { from: 0, gems: 1500 });
  assert.deepStrictEqual(S.fillJar({}), { gemJar: { gems: 1500 }, jar: { from: 0, gems: 1500 } });
  assert.strictEqual(S.jarOf(S.fillJar({}), null, 0).full, true);
}
// a broken config falls back to the design's
assert.strictEqual(S.offersOf({ offers: 'x' }).offers.length, OFF.offers.length);

// --- the player level (PLAYER_XP.md) ---
const ROAD = S.DEFAULT_LEVELS.road;
// the curve: reaching level L takes 100 × L XP from 0 (3 → 4 400 … 9 → 10
// 1,000); 2 and 3 come with the tutorial
assert.strictEqual(S.xpToNext(1), 200);
assert.strictEqual(S.xpToNext(3), 400);
assert.strictEqual(S.xpToNext(9), 1000);
assert.strictEqual(S.xpToNext(49), 5000);
assert.deepStrictEqual([1, 2, 3, 4, 5, 10, 50, 100].map(S.xpToReach), [0, 200, 500, 900, 1400, 5400, 127400, 504900]);
assert.deepStrictEqual(S.playerLevel(0), { level: 1, into: 0, need: 200 });
assert.deepStrictEqual(S.playerLevel(499), { level: 2, into: 299, need: 300 });
assert.deepStrictEqual(S.playerLevel(500), { level: 3, into: 0, need: 400 });
assert.deepStrictEqual(S.playerLevel(942), { level: 4, into: 42, need: 500 });
assert.deepStrictEqual(S.playerLevel(4400 + 999), { level: 9, into: 999, need: 1000 });
assert.strictEqual(S.playerLevel(undefined).level, 1);
for (let L = 1; L <= 120; L++) assert.strictEqual(S.playerLevel(S.xpToReach(L)).level, L);
// the road: a prize for each level 1-50
assert.strictEqual(ROAD.length, 50);
// (no chests on it since 2026-12-28)
assert.ok(ROAD.every((r) => (r.k === 'coins' || r.k === 'gems') && r.n > 0));
// level 1's prize at once; once
m = S.MOVES.levelClaim({ coins: 10 }, { i: 1, day: D20, artIds: ALL });
assert.strictEqual(m.set.coins, 10 + ROAD[0].n);
assert.deepStrictEqual(m.set.levelGot, { 1: true });
assert.strictEqual(m.result.lv, 1);
assert.strictEqual(S.MOVES.levelClaim({ levelGot: { 1: true } }, { i: 1, day: D20 }).error, 'claimed');
// a level not reached yet; one reached (level 3)
assert.strictEqual(S.MOVES.levelClaim({ pxp: 499 }, { i: 3, day: D20 }).error, 'need_level');
m = S.MOVES.levelClaim({ pxp: 500, coins: 5, levelGot: { 1: true } }, { i: 3, day: D20 });
assert.strictEqual(m.result.kind, 'coins');
assert.strictEqual(m.set.coins, 5 + ROAD[2].n);
assert.deepStrictEqual(m.set.levelGot, { 1: true, 3: true });
// a chest still in config/levels pays its size's coins or gems, never a chest
const OLD = { road: [{ k: 'coins', n: 1 }, { k: 'chest', t: 'common' }, { k: 'chest', t: 'rare', g: 'pet' }, { k: 'chest', t: 'epic' }, { k: 'chest', t: 'legendary' }, { k: 'chest', t: 'set' }] };
assert.deepStrictEqual(S.levelsOf(OLD).road, [{ k: 'coins', n: 1 }, S.CHEST_PRIZE.common, S.CHEST_PRIZE.rare, S.CHEST_PRIZE.epic, S.CHEST_PRIZE.legendary, S.CHEST_PRIZE.set]);
m = S.MOVES.levelClaim({ pxp: 500, coins: 0 }, { i: 3, day: D20, levels: OLD });
assert.strictEqual(m.set.coins, S.CHEST_PRIZE.rare.n);
m = S.MOVES.levelClaimAll({ pxp: S.xpToReach(6), coins: 0, gems: 0 }, { day: D20, levels: OLD });
assert.strictEqual(m.set.coins, 1 + 500 + 1200);
assert.strictEqual(m.set.gems, 150 + 250 + 500);
assert.strictEqual(m.set.chestOpens, undefined);
// a prize chest's group (the Daily Spin's)
assert.strictEqual(S.prizeGroup({ k: 'chest', t: 'rare', g: 'nope' }, D20), S.lineup(D20)[0]);
assert.strictEqual(S.prizeGroup({ k: 'chest', t: 'rare' }, D20), S.lineup(D20)[0]);
assert.strictEqual(S.prizeGroup({ k: 'chest', t: 'rare', g: 'pet' }, D20, ['pet']), S.lineup(D20, ['pet'])[0]);
// gems (level 5)
m = S.MOVES.levelClaim({ pxp: S.xpToReach(5), gems: 1 }, { i: 5, day: D20 });
assert.strictEqual(m.set.gems, 1 + ROAD[4].n);
// past the road, and nonsense
assert.strictEqual(S.MOVES.levelClaim({ pxp: 1e9 }, { i: 51, day: D20 }).error, 'unknown_reward');
assert.strictEqual(S.MOVES.levelClaim({ pxp: 1e9 }, { i: NaN, day: D20 }).error, 'unknown_reward');
assert.strictEqual(S.MOVES.levelClaim({ pxp: 1e9 }, { i: 0, day: D20 }).error, 'unknown_reward');
// CLAIM ALL: every level reached and not claimed yet, in one go, each seeing the last
m = S.MOVES.levelClaimAll({ pxp: S.xpToReach(5), coins: 0, gems: 0, levelGot: { 2: true } }, { day: D20 });
assert.deepStrictEqual(m.result.results.map((r) => r.lv), [1, 3, 4, 5]);
assert.deepStrictEqual(m.result.results.map((r) => r.kind), ['coins', 'coins', 'coins', 'gems']);
assert.strictEqual(m.set.coins, ROAD[0].n + ROAD[2].n + ROAD[3].n);
assert.strictEqual(m.set.gems, ROAD[4].n);
assert.deepStrictEqual(m.set.levelGot, { 1: true, 2: true, 3: true, 4: true, 5: true });
assert.strictEqual(m.set.chestOpens, undefined);
assert.strictEqual(S.MOVES.levelClaimAll({ pxp: 0, levelGot: { 1: true } }, { day: D20 }).error, 'nothing_to_claim');
// config/offers can set its own road
// config/levels: its own road (a row more, a level more), curve and XP;
// anything broken falls back to DEFAULT_LEVELS
assert.strictEqual(S.MOVES.levelClaim({ coins: 0 }, { i: 1, levels: { road: [{ k: 'coins', n: 7 }] }, day: D20 }).set.coins, 7);
const longRoad = { road: [...ROAD, { k: 'gems', n: 999 }] };
assert.strictEqual(S.MOVES.levelClaim({ gems: 0, pxp: S.xpToReach(51) }, { i: 51, levels: longRoad, day: D20 }).set.gems, 999);
assert.strictEqual(S.MOVES.levelClaim({ pxp: S.xpToReach(51) }, { i: 51, day: D20 }).error, 'unknown_reward', 'not on the default road');
const half = { xpPerLevel: 50 };
assert.strictEqual(S.xpToNext(9, half), 500);
assert.strictEqual(S.MOVES.levelClaim({ pxp: 250 }, { i: 3, levels: half, day: D20, artIds: ALL, random: seq(0.99, 0.1, 0.1, 0.5) }).result.lv, 3);
assert.strictEqual(S.MOVES.levelClaim({ pxp: 250 }, { i: 3, day: D20 }).error, 'need_level', 'at 100 a level it takes 500');
assert.strictEqual(S.levelsOf({ road: [{ k: 'chest', t: 'huge' }], xpPerLevel: -3, xp: { replay: 7 } }).road, ROAD);
assert.strictEqual(S.levelsOf({ xpPerLevel: -3 }).xpPerLevel, 100);
assert.strictEqual(S.levelsOf({ xp: { replay: 7 } }).xp.replay, 0.5);
assert.strictEqual(S.levelsOf({ xp: { challenge: 40 } }).xp.challenge, 40);
assert.strictEqual(S.levelsOf({ xp: { challenge: 40 } }).xp.chest, 100);
assert.strictEqual(S.offersOf(null).road, undefined, 'the road left config/offers');

// --- the Rainbow chest (user, 2026-11-12): earned once, never sold ---------------
// config/roster { rainbow }: 'chest' (also missing or anything else) or 'shop'
assert.strictEqual(S.RAINBOW, 'chest');
assert.strictEqual(S.rainbowOf(null), 'chest');
assert.strictEqual(S.rainbowOf({ rainbow: 'shop' }), 'shop');
assert.strictEqual(S.rainbowOf({ rainbow: 'chest' }), 'chest');
assert.strictEqual(S.rainbowOf({ rainbow: 'yes' }), 'chest');
assert.strictEqual(S.givenSize('set'), 'legendary');
assert.strictEqual(S.givenSize('set', 'shop'), 'set');
assert.strictEqual(S.givenSize('epic'), 'epic');
// not sold: neither the group chest nor the old Rainbow tier
assert.strictEqual(S.MOVES.groupChest({ gems: 1e4 }, { group: 'snack', size: 'set', artIds: ALL }).error, 'unknown_chest');
assert.strictEqual(S.MOVES.groupChest({ gems: 1e4 }, { group: 'snack', size: 'set', artIds: ALL, rainbow: 'chest' }).error, 'unknown_chest');
assert.strictEqual(S.MOVES.buyChest({ gems: 1e4 }, { tier: 'rainbow', day: DAY }).error, 'unknown_chest');
assert.ok(!S.MOVES.buyChest({ gems: 1e4 }, { tier: 'rainbow', day: DAY, rainbow: 'shop' }).error);
// a set reward drops from no chest (a Legendary chest's top is a Legendary of the group)
for (let i = 0; i < 300; i++) {
  const r = S.MOVES.groupChest({ gems: 1e4 }, { group: 'snack', size: 'legendary', artIds: ALL }).result;
  assert.ok(!S.BY_ID[r.id].reward);
}
m = S.MOVES.groupChest({ gems: 1e4, ownedIds: ['28'] }, { group: 'snack', size: 'legendary', artIds: ALL, random: seq(0.99, 0.99, 0.5) });
assert.ok(!S.BY_ID[m.result.id].reward && S.dropRar(S.BY_ID[m.result.id]) === 3 && S.BY_ID[m.result.id].set === 'snack');
// nor from the old tiers' chests
for (let i = 0; i < 100; i++) {
  const r = S.MOVES.openChest({ chestBag: { rainbow: 1 } }, { tier: 'rainbow', artIds: ALL }).result;
  assert.ok(!S.BY_ID[r.id].reward);
}
// a Rainbow chest from anywhere else is a Legendary: a reward, a bundle…
m = S.openGroup({}, 'snack', 'set', { artIds: ALL, random: seq(0.5) });
assert.strictEqual(m.result.size, 'legendary');
assert.strictEqual(m.result.final, 'legendary');
assert.ok(!m.result.upgraded);
assert.strictEqual(S.openGroup({}, 'snack', 'set', { artIds: ALL, random: seq(0.5), rainbow: 'shop' }).result.size, 'set');
// …and the first-smash upgrade tops out at Legendary, however the Rainbow chests are had
for (const rainbow of ['chest', 'shop']) for (let i = 0; i < 100; i++) {
  const x = S.MOVES.groupChest({ coins: 1000 }, { group: 'snack', size: 'common', artIds: ALL, rainbow, random: seq((i + 0.5) / 100, 0.5) }).result;
  assert.ok(['common', 'rare', 'epic', 'legendary'].includes(x.final));
}
// the way to it: the group's other creatures that are out
const snack = S.SET_OF.snack;
assert.deepStrictEqual(S.rainbowProgress({}, 'snack', ALL), { have: 0, need: snack.ids.length, reward: snack.reward });
assert.deepStrictEqual(S.rainbowProgress({ ownedIds: snack.ids.slice(1) }, 'snack', ALL).have, snack.ids.length - 1);
// one hidden (not in artIds) isn't needed
assert.strictEqual(S.rainbowProgress({}, 'snack', ALL.filter((id) => id !== snack.ids[0])).need, snack.ids.length - 1);
assert.strictEqual(S.rainbowReady({ ownedIds: snack.ids.slice(1) }, 'snack', ALL), false);
assert.strictEqual(S.rainbowReady({ ownedIds: snack.ids.slice(1) }, 'snack', ALL.filter((id) => id !== snack.ids[0])), true);
assert.strictEqual(S.rainbowReady({ ownedIds: snack.ids }, 'snack', ALL), true);
// not once the Rainbow creature is owned, nor with it hidden; no group
// without one has a Rainbow chest
assert.strictEqual(S.rainbowReady({ ownedIds: [...snack.ids, snack.reward] }, 'snack', ALL), false);
assert.strictEqual(S.rainbowReady({ ownedIds: snack.ids }, 'snack', ALL.filter((id) => id !== snack.reward)), false);
assert.strictEqual(S.rainbowReady({ ownedIds: S.SET_OF.dream.ids }, 'dream', ALL), false);
assert.strictEqual(S.rainbowReady({ ownedIds: ALL }, 'spooky', ALL), false);
// the chest that unlocks a group's last creature says it earned the Rainbow
// chest (the last: the first Common, the one a 0.1 pick lands on)
const last = snack.ids.find((id) => S.BY_ID[id].rar === 0);
const others = snack.ids.filter((id) => id !== last);
m = S.MOVES.groupChest({ coins: 1e4, ownedIds: others, copies: ready(last) }, { group: 'snack', size: 'common', artIds: [...snack.ids, snack.reward], random: seq(0.99, 0.1, 0.1, 0.5) });
assert.strictEqual(m.result.id, last);
assert.ok(m.result.isNew);
assert.strictEqual(m.result.rainbow, 'snack');
assert.strictEqual(m.result.reward, null);
assert.ok(!m.set.ownedIds.includes(snack.reward));
// a copy short of it, or with set rewards' old way, it doesn't
m = S.MOVES.groupChest({ coins: 1e4, ownedIds: others }, { group: 'snack', size: 'common', artIds: [...snack.ids, snack.reward], random: seq(0.99, 0.1, 0.1, 0.5) });
assert.strictEqual(m.result.id, last);
assert.strictEqual(m.result.rainbow, null);
m = S.MOVES.groupChest({ coins: 1e4, ownedIds: others, copies: ready(last) }, { group: 'snack', size: 'common', artIds: [...snack.ids, snack.reward], rainbow: 'shop', random: seq(0.99, 0.1, 0.1, 0.5) });
assert.strictEqual(m.result.id, last);
assert.strictEqual(m.result.rainbow, null);
// opening it: free, the Rainbow creature whole, once
p = { coins: 50, gems: 7, ownedIds: [...snack.ids], copies: { [snack.reward]: 3 }, chestOpens: 4, passXp: 10 };
m = S.MOVES.rainbowChest(p, { group: 'snack', artIds: ALL });
assert.ok(!m.error, m.error);
assert.strictEqual(m.result.id, snack.reward);
assert.strictEqual(m.result.size, 'set');
assert.strictEqual(m.result.final, 'set');
assert.strictEqual(m.result.rar, 4);
assert.ok(m.result.isNew);
assert.strictEqual(m.result.copies, m.result.need);
assert.ok(m.set.ownedIds.includes(snack.reward));
assert.deepStrictEqual(m.set[`col.${snack.reward}`], { f: { n: 1 }, eq: 'n', st: 0 });
assert.deepStrictEqual(m.set.copies, {});
assert.strictEqual(m.set.coins, undefined);
assert.strictEqual(m.set.gems, undefined);
assert.strictEqual(m.set.chestOpens, 5);
assert.strictEqual(m.set.passXp, 10 + 80);
assert.strictEqual(m.set.tierPulls['Set reward'], 1);
p = { ...p, ownedIds: m.set.ownedIds, col: { [snack.reward]: m.set[`col.${snack.reward}`] } };
assert.strictEqual(S.MOVES.rainbowChest(p, { group: 'snack', artIds: ALL }).error, 'rainbow_opened');
// not before the group is done, not for a group without one, not when sold
assert.strictEqual(S.MOVES.rainbowChest({ ownedIds: snack.ids.slice(1) }, { group: 'snack', artIds: ALL }).error, 'rainbow_locked');
assert.strictEqual(S.MOVES.rainbowChest({ ownedIds: S.SET_OF.dream.ids }, { group: 'dream', artIds: ALL }).error, 'unknown_chest');
assert.strictEqual(S.MOVES.rainbowChest({ ownedIds: snack.ids }, { group: 'nope', artIds: ALL }).error, 'unknown_chest');
assert.strictEqual(S.MOVES.rainbowChest({ ownedIds: snack.ids }, { group: 'snack', artIds: ALL, rainbow: 'shop' }).error, 'unknown_chest');
// every group with a Rainbow creature can earn it
for (const k of S.SETS) {
  const s = S.SET_OF[k];
  if (!s.reward) continue;
  m = S.MOVES.rainbowChest({ ownedIds: s.ids }, { group: k, artIds: ALL });
  assert.strictEqual(m.result.id, s.reward, k);
}

console.log('squad.test.js: all passed');
