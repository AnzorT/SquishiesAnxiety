// The show build's Cloud Functions, in place of src/firebase/callFunction.js. The rules are the server's own files
// (functions/squad.js, functions/dailySpin.js), run on the page's player: what functions/index.js does around them
// (`squad`, `spinWheel`) is repeated here without the database and the sign-in. Keep the two alike.
import squad from '../../../functions/squad.js';
import spin from '../../../functions/dailySpin.js';
import { FieldValue, creatureIds, playerRef } from './store';

const wait = (ms) => new Promise((r) => setTimeout(r, ms));
const chestArgs = () => {
  const hidden = squad.hiddenOf(null);
  return {
    hidden,
    artIds: squad.outIds(creatureIds(), hidden),
    setRewards: squad.setRewardsOf(null),
    need: squad.copiesOf(null),
    rainbow: squad.rainbowOf(null),
  };
};

async function squadMove(data, p) {
  const fn = squad.MOVES[data.move];
  if (!fn) throw new Error('Unknown move.');
  const begun = squad.withStart(p);
  const out = fn(begun.p, {
    tier: String(data.tier || ''),
    deal: !!data.deal,
    id: String(data.id ?? ''),
    f: String(data.f || ''),
    i: Number(data.i),
    reward: data.reward && typeof data.reward === 'object' ? { kind: String(data.reward.kind || ''), amount: Number(data.reward.amount) || 0 } : null,
    group: String(data.group || ''),
    size: String(data.size || ''),
    now: Date.now(),
    offers: null,
    levels: null,
    day: spin.dayKey(Date.now(), data.tzOffsetMinutes),
    ...chestArgs(),
  });
  const update = { ...begun.set, ...(out.error ? {} : out.set) };
  if (Object.keys(update).length) await playerRef().update(update);
  return out.error ? { error: out.error } : out.result;
}

async function spinWheel(data, p) {
  const day = spin.dayKey(Date.now(), data.tzOffsetMinutes);
  const bonus = !!data.bonus;
  const allowed = spin.spinAllowed(p, day, bonus);
  if (!allowed) return { already: true, day, bonus };
  const begun = squad.withStart(p);
  const { result, changes } = spin.spinOutcome({ day, index: spin.rollWheel(), p: begun.p, chestArgs: chestArgs() });
  const update = { ...begun.set, ...(changes.set || {}), ...allowed, spins: FieldValue.increment(changes.spins) };
  if (changes.coins) {
    update.coins = FieldValue.increment(changes.coins);
    update.totalEarned = FieldValue.increment(changes.coins);
  }
  if (changes.gems) update.gems = (Number(begun.p.gems) || 0) + changes.gems;
  if (changes.jackpot) update.wheelJackpot = true;
  await playerRef().update(update);
  return result;
}

export default async function callFunction(name, data = {}) {
  await wait(250);
  const p = (await playerRef().get()).data();
  if (name === 'squad') return squadMove(data, p);
  if (name === 'spinWheel') return spinWheel(data, p);
  throw new Error('unavailable');
}
