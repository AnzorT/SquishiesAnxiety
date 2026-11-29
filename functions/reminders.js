// The evening streak reminder (2026-11-29), sent through Firebase Cloud
// Messaging by `streakReminders` (index.js) once an hour. No Firebase here,
// so the rules can be tested on their own: node reminders.test.js
//
// The Unity app saves each signed-in phone on its player's document
// (Assets/Scripts/Backend/PushFields.cs):
//   push: { token, tz, hour, at }
//     token  the phone's FCM registration token
//     tz     the phone's UTC offset in minutes (east positive, as dailySpin.js dayKey)
//     hour   the UTC hour at which it's REMIND_AT there (rounded up), so the
//            hourly run only reads the players whose evening it is
//     at     when it was saved (ms)
//     sent   the player's local day the last reminder went out (written here)
//
// A reminder goes out when the streak is alive but today's daily chest isn't
// open yet: `lastFull` (the last day the chest was opened, src/progression.js)
// is yesterday, so at midnight the streak drops back to 0. At most one a day.

const { dayKey } = require('./dailySpin');

const REMIND_AT = 19 * 60; // 7 pm, the player's time (minutes after midnight)

// push.hour for an offset: the UTC hour of REMIND_AT there, rounded up (a
// half-hour zone gets it at 7:30 rather than 6:30).
function reminderHour(tzMinutes) {
  const utc = (((REMIND_AT - Math.round(Number(tzMinutes) || 0)) % 1440) + 1440) % 1440;
  return Math.ceil(utc / 60) % 24;
}

// The UTC hour a run at `nowMs` is for (the scheduler can fire a little late).
const runHour = (nowMs) => Math.round((nowMs % 864e5) / 36e5) % 24;

// The reminder for one player at `nowMs`, or null if none is due.
// `p`: the users/{uid} document's data.
function streakReminder(p, nowMs) {
  const push = p && p.push;
  if (!push || typeof push.token !== 'string' || !push.token) return null;
  const tz = Number(push.tz) || 0;
  const today = dayKey(nowMs, tz);
  if (push.sent === today) return null;
  const streak = Math.max(0, Math.floor(Number(p.streak) || 0));
  if (streak < 1 || p.lastFull !== dayKey(nowMs - 864e5, tz)) return null;
  // its local time: only in the evening (an old push.hour after a time-zone change waits for the app's next start)
  const local = (((nowMs / 60000 + tz) % 1440) + 1440) % 1440;
  if (local < REMIND_AT - 60 || local >= 23 * 60) return null;
  const midnight = (1440 - local) * 60000;
  return {
    token: push.token,
    day: today,
    message: {
      token: push.token,
      notification: {
        title: `Your ${streak}-day streak ends at midnight! 🔥`,
        body: "Finish today's challenges and open the daily chest to keep it.",
      },
      android: {
        priority: 'high',
        // a reminder that arrives after midnight would be wrong: drop it then
        ttl: Math.max(60000, Math.floor(midnight)),
        notification: { channelId: 'reminders', icon: 'squish_notify', color: '#FF7A1A', tag: 'streak' },
      },
    },
  };
}

// FCM errors that mean the token is gone for good (app uninstalled, signed
// out: the Unity app deletes its token then): the push field is removed.
// (not invalid-argument: a mistake in the message itself would remove everyone's)
const DEAD_TOKEN = ['messaging/registration-token-not-registered', 'messaging/invalid-registration-token'];
const isDeadToken = (code) => DEAD_TOKEN.includes(code);

module.exports = { REMIND_AT, reminderHour, runHour, streakReminder, isDeadToken };
