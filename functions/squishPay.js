// What a visit to Squish Time may pay (2027-01-02, the user: the coins are sent once the game is over, and the server
// checks them against how long it was played and the multipliers used; more than that: none of them, and an error that
// doesn't say why). The app sends { id, coins, ms, boosts: [{ x, ms }] }: the coins it counted, the time played, and each
// video multiplier (x2, x3, x4) with how long it ran. Pure: index.js squishEnd reads, writes and logs.
//
// The most a second can pay is the game's own rules (unity Games/Squish/SquishRules.cs; change them together):
//   a tap 1 coin, at most 3 a second; a press held 0.5 s 2 coins, once; each 1.5 s of moving 5 coins;
//   each of them x the boost x the streak's bonus (+5 % a day, at most +50 %), rounded.

const TAP = 1, TAPS = 3, HOLD = 2, HOLD_S = 0.5, MOVE = 5, MOVE_S = 1.5;
const STREAK_BONUS = 0.05, STREAK_DAYS = 10;
// (room for playing it better than anyone does: taps squeezed in between holds; and a visit's first coins)
const ROOM = 1.25, ROOM_COINS = 30;
const VISIT_MS = 35 * 60 * 1000; // (the app sends a longer one in parts of 30 minutes: SquishVisit.PartMs)
const BOOST_MS = 63 * 1000, // (60 s, and the frames it begins and ends in)
  BOOSTS = 100;
// The time played can't be more than the time there was: since the account was made, and not the same minutes twice. Up to
// a day is let add up, for visits played without network and sent together.
const DAY_MS = 24 * 3600 * 1000, CLOCK_MS = 10 * 1000;
// One count a day with the coins the app adds itself (firestore.rules dayCoins: the same number)
const DAY_COINS = 100000;
const IDS = 10;

const num = (v, d = 0) => (typeof v === 'number' && Number.isFinite(v) ? v : d);

/** The most coins a second can pay with the boost `x` and the streak `bonus`. */
function perSecond(x, bonus) {
  const s = (n) => Math.max(1, Math.round(n * x * bonus));
  return ROOM * Math.max(TAPS * s(TAP), s(HOLD) / HOLD_S, (s(HOLD) + s(MOVE)) / MOVE_S);
}

// (a day more than it says: today's may just have been added)
const bonusOf = (p) => 1 + STREAK_BONUS * Math.min(STREAK_DAYS, Math.max(0, Math.floor(num(p.streak))) + 1);

/**
 * `p` the profile, `createdMs` when it was made, `now`. What to do:
 *   { refused: why }              none of it counts
 *   { again: true }               this visit was paid already (its answer got lost)
 *   { pay, paid, earn }           the coins to add, `squishPaid` and the day's count (`earn`: { at, n } in ms)
 */
function checkVisit(p, data, { now, createdMs }) {
  const id = typeof data.id === 'string' && /^[A-Za-z0-9]{8,40}$/.test(data.id) ? data.id : null;
  const { coins, ms } = data;
  if (!id) return { refused: 'no id' };
  const was = p.squishPaid && typeof p.squishPaid === 'object' ? p.squishPaid : {};
  const ids = Array.isArray(was.ids) ? was.ids : [];
  if (ids.includes(id)) return { again: true };
  if (!Number.isSafeInteger(coins) || coins < 0) return { refused: 'not a number of coins' };
  if (!(num(ms, -1) >= 0) || ms > VISIT_MS) return { refused: `played ${ms} ms` };

  const boosts = data.boosts == null ? [] : data.boosts;
  if (!Array.isArray(boosts) || boosts.length > BOOSTS) return { refused: 'boosts' };
  let boosted = 0, most = ROOM_COINS;
  const bonus = bonusOf(p);
  for (const b of boosts) {
    if (!b || ![2, 3, 4].includes(b.x)) return { refused: `a boost of x${b && b.x}` };
    if (!(num(b.ms, -1) >= 0) || b.ms > BOOST_MS) return { refused: `a boost of ${b.ms} ms` };
    boosted += b.ms;
    most += (b.ms / 1000) * perSecond(b.x, bonus);
  }
  // (one runs at a time)
  if (boosted > ms + 1000) return { refused: `boosts of ${boosted} ms in ${ms} ms` };
  most += (Math.max(0, ms - boosted) / 1000) * perSecond(1, bonus);
  if (coins > most) return { refused: `${coins} coins, at most ${Math.floor(most)} in ${Math.round(ms / 1000)} s` };

  // the minutes played, after the ones paid before
  const from = Math.max(num(was.until), now - DAY_MS, num(createdMs));
  const until = from + ms;
  if (until > now + CLOCK_MS) return { refused: `${ms} ms played, ${Math.max(0, now - from)} ms since the last` };

  const e = p.earn && typeof p.earn === 'object' ? p.earn : null;
  const at = e && e.at ? (typeof e.at.toMillis === 'function' ? e.at.toMillis() : num(e.at)) : 0;
  const sameDay = at > 0 && now - at < DAY_MS;
  const n = sameDay ? Math.max(0, num(e.n)) : 0;
  const pay = Math.floor(Math.min(coins, Math.max(0, DAY_COINS - n)));
  return { pay, paid: { until, ids: [...ids, id].slice(-IDS) }, earn: { at: sameDay ? at : now, n: n + pay } };
}

module.exports = { checkVisit, perSecond, bonusOf, DAY_COINS, VISIT_MS };
