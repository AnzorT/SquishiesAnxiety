// The Unity app's push reminders (2026-11-29), sent through Firebase Cloud
// Messaging by `streakReminders` (index.js) once an hour. No Firebase here,
// so the rules can be tested on their own: node reminders.test.js
//
// The Unity app saves each signed-in phone on its player's document
// (Assets/Scripts/Backend/PushFields.cs):
//   push: { token, tz, hour, noon, at, open }
//     token  the phone's FCM registration token
//     tz     the phone's UTC offset in minutes (east positive, as dailySpin.js dayKey)
//     hour   the UTC hour at which it's EVENING there, noon: NOON there (rounded
//            up), so each hourly run only reads the players whose slot it is
//     at     when the token was saved (ms); open: when the app was last opened (ms)
//     need   { at, kind, key, name, local }: when the house's next creature gets
//            hungry ('h'), smelly ('c') or sleepy ('e'), already moved into
//            9:00-21:59 there (2026-12-01; HouseCreatures.SyncSave ->
//            App/Reminders.cs). local: true when the phone reminds of it itself
//            (2026-12-08: App/LocalReminders.cs, Android alarms with no
//            internet): not sent from here then, so never twice
//   and this file writes back (marks):
//     day, n   the player's local day of the last send, and how many that day
//     sent     the day an evening reminder went out
//     chest    the day a free-chest one went out
//     back     the `open` a come-back one went out for (once per time away)
//     lost     the `lastFull` of the streak a "streak ended" one went out for
//     season   the season the player was told about (set quietly the first time)
//     needSent the need.at a need reminder went out for (once per need)
//
// What goes out, at most one a run and MAX_A_DAY a day (the evening's always
// can, it's the one that saves a streak):
//   7 pm  the daily streak ends at midnight (today's chest not open yet), or
//         else the Deals streak does (today's reward not claimed), or else
//         today's challenges were started but the daily chest is still closed
//   noon  back after AWAY_DAYS away, or else the daily streak (LOST_MIN days or
//         more) ended at the last midnight, or else a new season is out, or else
//         the Daily Spin hasn't been spun and the app not opened today
//   any   the free chest's timer ran out in the last hour (FREE_HOURS of the
//         day only, not if the app was opened since)
//   any   a creature got hungry, smelly or sleepy in the last hour (push.need;
//         NEED_HOURS only, not if the app was opened since, once per need, not
//         one the phone reminds of itself: need.local)
// Each is data only: the app's own service (Push.androidlib SquishMessaging)
// shows it with the game's picture, and not while the game is open.

const { dayKey } = require('./dailySpin');

const EVENING = 19 * 60; // 7 pm, the player's time (minutes after midnight)
const NOON = 12 * 60;
const MAX_A_DAY = 2;
const AWAY_DAYS = 3;
const LOST_MIN = 2; // the "streak ended" note only for a streak of 2 days or more
const FREE_HOURS = [9, 21]; // the free-chest note only from 9:00 to 21:59 there
const NEED_HOURS = [9, 21]; // a need's note too (the app moves a night one to 9:00)
const DAY_MS = 864e5;

// push.hour / push.noon for an offset: the UTC hour of `at` there, rounded up
// (a half-hour zone gets it at 7:30 rather than 6:30).
function slotHour(tzMinutes, at = EVENING) {
  const utc = (((at - Math.round(Number(tzMinutes) || 0)) % 1440) + 1440) % 1440;
  return Math.ceil(utc / 60) % 24;
}
const reminderHour = (tz) => slotHour(tz, EVENING);

// The UTC hour a run at `nowMs` is for (the scheduler can fire a little late).
const runHour = (nowMs) => Math.round((nowMs % DAY_MS) / 36e5) % 24;

const num = (v) => (Number.isFinite(Number(v)) ? Number(v) : 0);
const localMinutes = (nowMs, tz) => (((nowMs / 60000 + tz) % 1440) + 1440) % 1440;

// The message itself: data only (see above). `icon`: 'streak' (the flame) or
// 'cat'; `ttlMs`: dropped if it can't be delivered by then.
function message(token, kind, title, body, ttlMs, icon = 'cat') {
  return {
    token,
    data: { kind, title, body, icon },
    android: { priority: 'high', ttl: Math.max(60000, Math.floor(ttlMs)) },
  };
}

// 7 pm: the first of the evening's that applies, or null.
function evening(p, push, nowMs, today, yesterday, untilMidnight) {
  const streak = Math.max(0, Math.floor(num(p.streak)));
  if (streak >= 1 && p.lastFull === yesterday) {
    return message(push.token, 'streak', `Your ${streak}-day streak ends at midnight! 🔥`,
      "Finish today's challenges and open the daily chest to keep it.", untilMidnight, 'streak');
  }
  const shop = p.shopStreak || {};
  if (num(shop.count) >= 1 && shop.last === yesterday) {
    return message(push.token, 'deals', `Day ${Math.floor(num(shop.count)) + 1} of your Deals streak is waiting! 🔥`,
      "Claim today's reward in the Shop before midnight, or it starts over.", untilMidnight, 'streak');
  }
  const daily = p.daily || {};
  if (daily.date === today && !daily.chest) {
    return message(push.token, 'daily', "Today's daily chest is still closed 🎁",
      'Finish your challenges before midnight to open it.', untilMidnight);
  }
  return null;
}

// Noon: the first that applies, or null. `season`: { key, name }.
function noon(p, push, nowMs, today, season) {
  const open = num(push.open);
  if (open > 0 && nowMs - open >= AWAY_DAYS * DAY_MS && num(push.back) !== open) {
    return { mark: { back: open }, msg: message(push.token, 'back', 'Your squad misses you! 🧸',
      'Come back and squish: your free Daily Spin is waiting.', 6 * 36e5) };
  }
  const tz = num(push.tz);
  const openedToday = open > 0 && dayKey(open, tz) === today;
  // the chest was last opened the day before yesterday: yesterday was missed, the streak ended at midnight
  const streak = Math.floor(num(p.streak));
  if (!openedToday && streak >= LOST_MIN && p.lastFull === dayKey(nowMs - 2 * DAY_MS, tz) && push.lost !== p.lastFull) {
    return { mark: { lost: p.lastFull }, msg: message(push.token, 'lost', `Your ${streak}-day streak ended 💔`,
      "Open today's daily chest to start a new one!", 6 * 36e5) };
  }
  if (season && push.season && push.season !== season.key) {
    return { mark: { season: season.key }, msg: message(push.token, 'season', `New season: ${season.name}! ✨`,
      'New squishies to collect. Open the Shop to see them.', 6 * 36e5) };
  }
  if (!openedToday && (!p.lastSpinDay || p.lastSpinDay < today)) {
    return { mark: {}, msg: message(push.token, 'spin', 'Your free Daily Spin is waiting! 🎡',
      'Spin the wheel for coins, gems or a chest.', 6 * 36e5) };
  }
  return null;
}

// A creature's need (push.need), or null for one it doesn't know. The name is
// the player's own creature's (kept short and plain: it goes in a title).
const NEEDS = {
  h: { kind: 'hungry', title: (n) => `${n} is hungry! 🍎`, body: 'Come feed the squad in the kitchen.' },
  c: { kind: 'smelly', title: (n) => `${n} needs a bath 🛁`, body: 'Pop into the bathroom for a scrub.' },
  e: { kind: 'sleepy', title: (n) => `${n} is so sleepy 😴`, body: 'Time for a sleepover in the bedroom?' },
};
function needName(need) {
  const raw = typeof need.name === 'string' && need.name.trim() ? need.name : typeof need.key === 'string' ? need.key : '';
  const name = raw.replace(/[\u0000-\u001f]/g, '').trim().slice(0, 24);
  return name ? name.charAt(0).toUpperCase() + name.slice(1) : 'Your squishy';
}
function needMessage(token, need) {
  const n = NEEDS[need && need.kind];
  if (!n) return null;
  return message(token, n.kind, n.title(needName(need)), n.body, 3 * 36e5);
}

// What to send one player in a run at `nowMs`, and the push.* fields to write.
// `slots`: which of 'evening' / 'noon' / 'chest' / 'need' brought them into this run.
// Returns { message, mark } (message null: nothing to send, mark: still
// written when not empty), or null.
function plan(p, nowMs, slots, season) {
  const push = p && p.push;
  if (!push || typeof push.token !== 'string' || !push.token) return null;
  const tz = num(push.tz);
  const today = dayKey(nowMs, tz);
  const yesterday = dayKey(nowMs - DAY_MS, tz);
  const local = localMinutes(nowMs, tz);
  const sentToday = push.day === today ? Math.floor(num(push.n)) : 0;
  const sent = (msg, mark) => ({ message: msg, mark: { ...mark, day: today, n: sentToday + 1 } });
  // a new phone (or the first run after this shipped) learns the season without being told about it
  const quiet = season && !push.season && slots.includes('noon') ? { season: season.key } : {};

  // (only in the evening: an old push.hour after a time-zone change waits for the app's next start)
  if (slots.includes('evening') && push.sent !== today && local >= EVENING - 60 && local < 23 * 60) {
    const msg = evening(p, push, nowMs, today, yesterday, (1440 - local) * 60000);
    if (msg) return sent(msg, { ...quiet, sent: today });
  }
  if (sentToday < MAX_A_DAY && slots.includes('noon') && local >= NOON - 60 && local < 16 * 60) {
    const r = noon(p, push, nowMs, today, season);
    if (r && sentToday === 0) return sent(r.msg, { ...quiet, ...r.mark });
  }
  const hour = Math.floor(local / 60);
  if (sentToday < MAX_A_DAY && slots.includes('chest') && push.chest !== today && hour >= FREE_HOURS[0] && hour <= FREE_HOURS[1]) {
    const at = num(p.freeAt);
    if (at > 0 && at <= nowMs && nowMs - at <= 36e5 && num(push.open) < at) {
      return sent(message(push.token, 'chest', 'Your free chest is ready! 🎁', 'Open it in the Shop for a new squishy.', 3 * 36e5), { chest: today });
    }
  }
  if (sentToday < MAX_A_DAY && slots.includes('need') && hour >= NEED_HOURS[0] && hour <= NEED_HOURS[1]) {
    const need = push.need || {};
    const at = num(need.at);
    // (need.local: the phone arms this one itself, 2026-12-08; an older build's isn't marked and is sent from here)
    if (need.local !== true && at > 0 && at <= nowMs && nowMs - at <= 36e5 && num(push.needSent) !== at && num(push.open) < at) {
      const msg = needMessage(push.token, need);
      if (msg) return sent(msg, { ...quiet, needSent: at });
    }
  }
  return Object.keys(quiet).length ? { message: null, mark: quiet } : null;
}

// FCM errors that mean the token is gone for good (app uninstalled, signed
// out: the Unity app deletes its token then): the push field is removed.
// (not invalid-argument: a mistake in the message itself would remove everyone's)
const DEAD_TOKEN = ['messaging/registration-token-not-registered', 'messaging/invalid-registration-token'];
const isDeadToken = (code) => DEAD_TOKEN.includes(code);

module.exports = { EVENING, NOON, MAX_A_DAY, AWAY_DAYS, LOST_MIN, NEED_HOURS, slotHour, reminderHour, runHour, plan, isDeadToken };
