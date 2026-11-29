// The streak reminder's rules (reminders.js), no Firebase needed:
//   cd functions && node reminders.test.js

const assert = require('assert');
const R = require('./reminders');

const at = (iso) => Date.parse(iso);

// push.hour: 7 pm local in UTC, rounded up
assert.strictEqual(R.reminderHour(0), 19);
assert.strictEqual(R.reminderHour(120), 17); // Israel in winter (UTC+2)
assert.strictEqual(R.reminderHour(240), 15); // Tbilisi (UTC+4)
assert.strictEqual(R.reminderHour(-300), 0); // New York in winter: midnight UTC
assert.strictEqual(R.reminderHour(-480), 3); // Los Angeles
assert.strictEqual(R.reminderHour(330), 14); // India: 13:30 UTC -> 14:00 (7:30 pm there)
assert.strictEqual(R.reminderHour(540), 10); // Tokyo
assert.strictEqual(R.reminderHour(780), 6); // UTC+13

// the run's hour, even a little late or early
assert.strictEqual(R.runHour(at('2026-11-29T15:00:00Z')), 15);
assert.strictEqual(R.runHour(at('2026-11-29T15:02:30Z')), 15);
assert.strictEqual(R.runHour(at('2026-11-29T14:59:10Z')), 15);
assert.strictEqual(R.runHour(at('2026-11-29T23:59:00Z')), 0);

// a player in Tbilisi with a 5-day streak whose chest was last opened yesterday
const NOW = at('2026-11-29T15:00:00Z'); // 7 pm there
const p = { streak: 5, lastFull: '2026-11-28', push: { token: 'tok', tz: 240, hour: 15 } };
const r = R.streakReminder(p, NOW);
assert.ok(r);
assert.strictEqual(r.token, 'tok');
assert.strictEqual(r.day, '2026-11-29');
assert.strictEqual(r.message.token, 'tok');
assert.strictEqual(r.message.notification.title, 'Your 5-day streak ends at midnight! 🔥');
assert.strictEqual(r.message.android.notification.channelId, 'reminders');
assert.strictEqual(r.message.android.ttl, 5 * 3600 * 1000); // until midnight there

// none when...
const none = (q, now = NOW) => assert.strictEqual(R.streakReminder(q, now), null);
none({ ...p, lastFull: '2026-11-29' }); // today's chest is open already
none({ ...p, lastFull: '2026-11-27' }); // the streak already ended
none({ ...p, lastFull: undefined }); // never opened one
none({ ...p, streak: 0 });
none({ ...p, push: { ...p.push, sent: '2026-11-29' } }); // sent today already
none({ ...p, push: { tz: 240, hour: 15 } }); // no token
none({ streak: 5, lastFull: '2026-11-28' }); // no push at all
none(null);
none(p, at('2026-11-29T09:00:00Z')); // 1 pm there (a stale push.hour)
none(p, at('2026-11-29T19:30:00Z')); // 11:30 pm there
// yesterday's reminder doesn't block today's
assert.ok(R.streakReminder({ ...p, push: { ...p.push, sent: '2026-11-28' } }, NOW));

// a day boundary in another zone: Los Angeles, 7 pm on the 28th is 03:00 UTC on the 29th
const la = { streak: 2, lastFull: '2026-11-27', push: { token: 't', tz: -480, hour: 3 } };
assert.strictEqual(R.streakReminder(la, at('2026-11-29T03:00:00Z')).day, '2026-11-28');
none({ ...la, lastFull: '2026-11-28' }, at('2026-11-29T03:00:00Z'));

// dead tokens
assert.ok(R.isDeadToken('messaging/registration-token-not-registered'));
assert.ok(R.isDeadToken('messaging/invalid-registration-token'));
assert.ok(!R.isDeadToken('messaging/invalid-argument'));
assert.ok(!R.isDeadToken('messaging/internal-error'));

console.log('reminders: all passed');
