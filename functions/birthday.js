// The player's birthday (2027-01-01): asked once, at the start of the game (start.js), and never changed after. From it come
// their age (which ads they get, and under 13 a parent is asked before buying with real money: the app's Backend/Birthday.cs, the same rules) and
// the birthday present. Pure: squad.js and index.js read and write.
//
//   birthday  'YYYY-MM-DD', written by the server only
//   bday      { y, until }: the year of the last present, and when its half price ends (ms)
//
// The present (the user: "50% off on all shop purchases + 500 gems and 1k coins"): once a year, from the day itself and for
// a week after, so nobody misses it. Only for a squad that's at least a week old, so that a new one can't be made just for
// it. Half price lasts a week: the Shop's gem and coin prices here (salePrice), the ones in real money by the
// half-price products in the store (Backend/Billing.cs).

const DAY_MS = 24 * 3600 * 1000;
const PRESENT = { gems: 500, coins: 1000, off: 0.5, days: 7 };
const WINDOW_DAYS = 7;
const MIN_SQUAD_MS = 7 * DAY_MS;
const OLDEST = 120;
const ADULT_BUYS = 13; // (under it, a parent buys)

const num = (n) => (typeof n === 'number' && Number.isFinite(n) ? n : 0);
const utc = (day) => Date.parse(`${day}T00:00:00Z`);

/** Whether `b` is a real date a player alive on `day` can have been born on. */
function isBirthday(b, day) {
  if (typeof b !== 'string' || !/^\d{4}-\d{2}-\d{2}$/.test(b)) return false;
  const t = utc(b);
  if (Number.isNaN(t) || new Date(t).toISOString().slice(0, 10) !== b) return false;
  return b <= day && Number(day.slice(0, 4)) - Number(b.slice(0, 4)) <= OLDEST;
}

/** How old someone born on `b` is on `day`. */
function ageOn(b, day) {
  const years = Number(day.slice(0, 4)) - Number(b.slice(0, 4));
  return day.slice(5) < b.slice(5) ? years - 1 : years;
}

/** The birthday of the year `y` (the 29th of February: the 28th in a year without one). */
function birthdayIn(b, y) {
  const leap = (y % 4 === 0 && y % 100 !== 0) || y % 400 === 0;
  return `${y}-${b.slice(5) === '02-29' && !leap ? '02-28' : b.slice(5)}`;
}

/** The year whose present waits for the player on `day`, or null. */
function presentYear(p, { day, now, createdMs }) {
  if (!isBirthday(p.birthday, day) || createdMs == null || now - createdMs < MIN_SQUAD_MS) return null;
  const year = Number(day.slice(0, 4));
  // (last year's too: a birthday at the end of December, opened in January)
  for (const y of [year, year - 1]) {
    const since = (utc(day) - utc(birthdayIn(p.birthday, y))) / DAY_MS;
    if (since >= 0 && since < WINDOW_DAYS && y > Number(p.birthday.slice(0, 4))) return num(p.bday && p.bday.y) >= y ? null : y;
  }
  return null;
}

/** Whether the birthday's half price is on. */
const onSale = (p, now) => num(p.bday && p.bday.until) > now;
/** What costs `n` gems or coins in the Shop costs this player now. */
const salePrice = (n, p, now) => (onSale(p, now) ? Math.ceil(n * PRESENT.off) : n);

/** The present opened (a squad move). */
function birthday(p, args) {
  const y = presentYear(p, args);
  if (!y) return { error: 'no_present' };
  const until = args.now + PRESENT.days * DAY_MS;
  return {
    set: {
      gems: num(p.gems) + PRESENT.gems,
      coins: num(p.coins) + PRESENT.coins,
      totalEarned: num(p.totalEarned) + PRESENT.coins,
      bday: { y, until },
    },
    result: { gems: PRESENT.gems, coins: PRESENT.coins, until },
  };
}

module.exports = { PRESENT, WINDOW_DAYS, MIN_SQUAD_MS, ADULT_BUYS, isBirthday, ageOn, birthdayIn, presentYear, onSale, salePrice, birthday };
