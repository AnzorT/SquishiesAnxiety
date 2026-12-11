// The push reminders' rules (reminders.js), no Firebase needed:
//   cd functions && node reminders.test.js

const assert = require('assert');
const R = require('./reminders');

const at = (iso) => Date.parse(iso);
const H = 36e5;
const SEASON = { key: 'spooky', name: 'Spooky Squish' };

// slot hours: 7 pm / noon local in UTC, rounded up
assert.strictEqual(R.reminderHour(0), 19);
assert.strictEqual(R.reminderHour(120), 17); // Israel in winter (UTC+2)
assert.strictEqual(R.reminderHour(240), 15); // Tbilisi (UTC+4)
assert.strictEqual(R.reminderHour(-300), 0); // New York in winter: midnight UTC
assert.strictEqual(R.reminderHour(-480), 3); // Los Angeles
assert.strictEqual(R.reminderHour(330), 14); // India: 13:30 UTC -> 14:00 (7:30 pm there)
assert.strictEqual(R.reminderHour(780), 6); // UTC+13
assert.strictEqual(R.slotHour(240, R.NOON), 8);
assert.strictEqual(R.slotHour(-480, R.NOON), 20);
assert.strictEqual(R.slotHour(330, R.NOON), 7); // 6:30 UTC -> 7:00 (12:30 there)

// the run's hour, even a little late or early
assert.strictEqual(R.runHour(at('2026-11-29T15:00:00Z')), 15);
assert.strictEqual(R.runHour(at('2026-11-29T15:02:30Z')), 15);
assert.strictEqual(R.runHour(at('2026-11-29T14:59:10Z')), 15);
assert.strictEqual(R.runHour(at('2026-11-29T23:59:00Z')), 0);

// A player in Tbilisi (UTC+4). 15:00 UTC is 7 pm there, 08:00 UTC is noon.
const EVE = at('2026-11-29T15:00:00Z');
const NOON = at('2026-11-29T08:00:00Z');
const push = { token: 'tok', tz: 240, hour: 15, noon: 8, season: 'spooky', open: at('2026-11-28T16:00:00Z') };
const base = { push, lastSpinDay: '2026-11-29' };
const plan = (p, now, slots) => R.plan(p, now, slots, SEASON);
const kind = (p, now, slots) => { const r = plan(p, now, slots); return r && r.message ? r.message.data.kind : null; };

// --- 7 pm ---------------------------------------------------------------------
const streaky = { ...base, streak: 5, lastFull: '2026-11-28' };
let r = plan(streaky, EVE, ['evening']);
assert.strictEqual(r.message.token, 'tok');
assert.deepStrictEqual(r.message.data, {
  kind: 'streak', icon: 'streak',
  title: 'Your 5-day streak ends at midnight! 🔥',
  body: "Finish today's challenges and open the daily chest to keep it.",
});
assert.strictEqual(r.message.android.priority, 'high');
assert.strictEqual(r.message.android.ttl, 5 * H); // until midnight there
assert.deepStrictEqual(r.mark, { sent: '2026-11-29', day: '2026-11-29', n: 1 });

assert.strictEqual(kind({ ...streaky, lastFull: '2026-11-29' }, EVE, ['evening']), null); // chest open today
assert.strictEqual(kind({ ...streaky, lastFull: '2026-11-27' }, EVE, ['evening']), null); // streak already over
assert.strictEqual(kind({ ...streaky, streak: 0 }, EVE, ['evening']), null);
assert.strictEqual(plan({ ...streaky, push: { ...push, sent: '2026-11-29' } }, EVE, ['evening']), null); // once a day
assert.strictEqual(kind({ ...streaky, push: { ...push, sent: '2026-11-28' } }, EVE, ['evening']), 'streak'); // yesterday's doesn't block
assert.strictEqual(plan({ ...streaky, push: { tz: 240 } }, EVE, ['evening']), null); // no token
assert.strictEqual(plan({ streak: 5, lastFull: '2026-11-28' }, EVE, ['evening']), null); // no push at all
assert.strictEqual(plan(null, EVE, ['evening']), null);
assert.strictEqual(kind(streaky, at('2026-11-29T09:00:00Z'), ['evening']), null); // 1 pm there (a stale push.hour)
assert.strictEqual(kind(streaky, at('2026-11-29T19:30:00Z'), ['evening']), null); // 11:30 pm there
// the evening's goes out even after two others today
assert.strictEqual(kind({ ...streaky, push: { ...push, day: '2026-11-29', n: 2 } }, EVE, ['evening']), 'streak');
assert.strictEqual(plan({ ...streaky, push: { ...push, day: '2026-11-29', n: 2 } }, EVE, ['evening']).mark.n, 3);

// the Deals streak, when the daily one isn't at risk
const deals = { ...base, shopStreak: { count: 3, last: '2026-11-28' } };
r = plan(deals, EVE, ['evening']);
assert.strictEqual(r.message.data.kind, 'deals');
assert.strictEqual(r.message.data.title, 'Day 4 of your Deals streak is waiting! 🔥');
assert.strictEqual(kind({ ...deals, shopStreak: { count: 3, last: '2026-11-29' } }, EVE, ['evening']), null); // claimed today
assert.strictEqual(kind({ ...deals, shopStreak: { count: 3, last: '2026-11-26' } }, EVE, ['evening']), null); // already over
assert.strictEqual(kind({ ...deals, streak: 2, lastFull: '2026-11-28' }, EVE, ['evening']), 'streak'); // the daily streak first

// challenges started today, chest still closed
const started = { ...base, daily: { date: '2026-11-29', prog: { squish: 3 }, claimed: {}, chest: false } };
assert.strictEqual(kind(started, EVE, ['evening']), 'daily');
assert.strictEqual(kind({ ...started, daily: { ...started.daily, chest: true } }, EVE, ['evening']), null);
assert.strictEqual(kind({ ...started, daily: { ...started.daily, date: '2026-11-28' } }, EVE, ['evening']), null); // yesterday's

// --- noon ---------------------------------------------------------------------
const spinner = { ...base, lastSpinDay: '2026-11-28' };
r = plan(spinner, NOON, ['noon']);
assert.strictEqual(r.message.data.kind, 'spin');
assert.strictEqual(r.message.data.icon, 'cat');
assert.deepStrictEqual(r.mark, { day: '2026-11-29', n: 1 });
assert.strictEqual(kind({ ...spinner, lastSpinDay: undefined }, NOON, ['noon']), 'spin'); // never spun
assert.strictEqual(kind(base, NOON, ['noon']), null); // spun today
assert.strictEqual(kind({ ...spinner, push: { ...push, open: at('2026-11-29T05:00:00Z') } }, NOON, ['noon']), null); // opened the app today
assert.strictEqual(kind({ ...spinner, push: { ...push, day: '2026-11-29', n: 1 } }, NOON, ['noon']), null); // something went out today
assert.strictEqual(kind(spinner, at('2026-11-29T13:00:00Z'), ['noon']), null); // 5 pm there (stale push.noon)

// away AWAY_DAYS days: the come-back one, once per time away
const away = { ...spinner, push: { ...push, open: NOON - 3 * 24 * H } };
r = plan(away, NOON, ['noon']);
assert.strictEqual(r.message.data.kind, 'back');
assert.strictEqual(r.mark.back, NOON - 3 * 24 * H);
assert.strictEqual(kind({ ...away, push: { ...away.push, back: away.push.open } }, NOON, ['noon']), 'spin'); // told already: the spin's
assert.strictEqual(kind({ ...spinner, push: { ...push, open: NOON - 2 * 24 * H } }, NOON, ['noon']), 'spin'); // 2 days: not yet

// the streak ended at the last midnight (yesterday missed): once, only from 2 days
const lost = { ...spinner, streak: 6, lastFull: '2026-11-27' };
r = plan(lost, NOON, ['noon']);
assert.deepStrictEqual(r.message.data, {
  kind: 'lost', icon: 'cat',
  title: 'Your 6-day streak ended 💔',
  body: "Open today's daily chest to start a new one!",
});
assert.strictEqual(r.mark.lost, '2026-11-27');
assert.strictEqual(kind({ ...lost, push: { ...push, lost: '2026-11-27' } }, NOON, ['noon']), 'spin'); // told already
assert.strictEqual(kind({ ...lost, streak: 1 }, NOON, ['noon']), 'spin'); // a 1-day streak: not worth it
assert.strictEqual(kind({ ...lost, lastFull: '2026-11-28' }, NOON, ['noon']), 'spin'); // still alive (the evening's job)
assert.strictEqual(kind({ ...lost, lastFull: '2026-11-26' }, NOON, ['noon']), 'spin'); // ended a day earlier
assert.strictEqual(kind({ ...lost, push: { ...push, open: at('2026-11-29T05:00:00Z') } }, NOON, ['noon']), null); // opened the app today
assert.strictEqual(kind({ ...lost, push: { ...push, open: NOON - 3 * 24 * H } }, NOON, ['noon']), 'back'); // away 3 days: the come-back one first

// a new season
const old = { ...base, push: { ...push, season: 'summer' } };
r = plan(old, NOON, ['noon']);
assert.strictEqual(r.message.data.kind, 'season');
assert.strictEqual(r.message.data.title, 'New season: Spooky Squish! ✨');
assert.strictEqual(r.mark.season, 'spooky');
// a phone that never had one learns it quietly (nothing sent)
r = plan({ ...base, push: { ...push, season: undefined } }, NOON, ['noon']);
assert.deepStrictEqual(r, { message: null, mark: { season: 'spooky' } });
// ... or along with what does go out
r = plan({ ...spinner, push: { ...push, season: undefined } }, NOON, ['noon']);
assert.strictEqual(r.message.data.kind, 'spin');
assert.strictEqual(r.mark.season, 'spooky');

// --- the free chest -----------------------------------------------------------
const NOW = at('2026-11-29T10:00:00Z'); // 2 pm there
const chesty = { ...base, freeAt: NOW - 20 * 60000 };
r = plan(chesty, NOW, ['chest']);
assert.strictEqual(r.message.data.kind, 'chest');
assert.strictEqual(r.message.android.ttl, 3 * H);
assert.deepStrictEqual(r.mark, { chest: '2026-11-29', day: '2026-11-29', n: 1 });
assert.strictEqual(kind({ ...chesty, push: { ...push, chest: '2026-11-29' } }, NOW, ['chest']), null); // one a day
assert.strictEqual(kind({ ...chesty, push: { ...push, open: NOW - 5 * 60000 } }, NOW, ['chest']), null); // opened the app since
assert.strictEqual(kind({ ...chesty, freeAt: NOW + 60000 }, NOW, ['chest']), null); // not yet
assert.strictEqual(kind({ ...chesty, freeAt: NOW - 2 * H }, NOW, ['chest']), null); // ready long ago (told in its own hour)
assert.strictEqual(kind({ ...chesty, push: { ...push, day: '2026-11-29', n: 2 } }, NOW, ['chest']), null); // two today already
assert.strictEqual(kind({ ...chesty, push: { ...push, day: '2026-11-29', n: 1 } }, NOW, ['chest']), 'chest'); // one: fine
const night = at('2026-11-29T20:00:00Z'); // midnight there
assert.strictEqual(kind({ ...base, freeAt: night - 60000 }, night, ['chest']), null);
// the evening's comes first when both apply
assert.strictEqual(kind({ ...streaky, freeAt: EVE - 60000 }, EVE, ['evening', 'chest']), 'streak');

// --- the squad's needs (push.need: the house's next creature to get hungry, smelly or sleepy) ---
const needy = (need, extra = {}) => ({ ...base, push: { ...push, need, ...extra } });
const hungry = { at: NOW - 15 * 60000, kind: 'h', key: 'mittens', name: 'Mittens' };
r = plan(needy(hungry), NOW, ['need']);
assert.deepStrictEqual(r.message.data, { kind: 'hungry', title: 'Mittens is hungry! 🍎', body: 'Come feed the squad in the kitchen.', icon: 'cat' });
assert.strictEqual(r.message.android.ttl, 3 * H);
assert.deepStrictEqual(r.mark, { needSent: hungry.at, day: '2026-11-29', n: 1 });
assert.strictEqual(plan(needy({ ...hungry, kind: 'c' }), NOW, ['need']).message.data.title, 'Mittens needs a bath 🛁');
assert.strictEqual(plan(needy({ ...hungry, kind: 'e' }), NOW, ['need']).message.data.title, 'Mittens is so sleepy 😴');
assert.strictEqual(plan(needy({ ...hungry, kind: 'e' }), NOW, ['need']).message.data.kind, 'sleepy');
assert.strictEqual(kind(needy({ ...hungry, kind: 'x' }), NOW, ['need']), null); // a need the app doesn't have: not reminded
assert.strictEqual(kind(needy(hungry, { needSent: hungry.at }), NOW, ['need']), null); // once per need
// the phone reminds of it itself (Unity 2026-12-08, App/LocalReminders.cs: push.need.local): never from here too
assert.strictEqual(plan(needy({ ...hungry, local: true }), NOW, ['need']), null);
assert.strictEqual(kind({ ...chesty, push: { ...push, need: { ...hungry, local: true } } }, NOW, ['chest', 'need']), 'chest'); // the rest still goes out
assert.strictEqual(kind(needy({ ...hungry, local: false }), NOW, ['need']), 'hungry'); // marked not local: sent
assert.strictEqual(kind(needy({ ...hungry, local: 'yes' }), NOW, ['need']), 'hungry'); // only a real true counts
assert.strictEqual(kind(needy(hungry, { needSent: hungry.at - H }), NOW, ['need']), 'hungry'); // an older one's mark doesn't block
assert.strictEqual(kind(needy(hungry, { open: NOW - 5 * 60000 }), NOW, ['need']), null); // opened the app since
assert.strictEqual(kind(needy({ ...hungry, at: NOW + 60000 }), NOW, ['need']), null); // not yet
assert.strictEqual(kind(needy({ ...hungry, at: NOW - 2 * H }), NOW, ['need']), null); // long ago (told in its own hour)
assert.strictEqual(kind(needy(hungry, { day: '2026-11-29', n: 2 }), NOW, ['need']), null); // two today already
assert.strictEqual(kind(needy(hungry), night, ['need']), null); // midnight there: not at night
assert.strictEqual(kind(needy({ ...hungry, at: night - 60000 }), night, ['need']), null);
assert.strictEqual(kind({ ...base }, NOW, ['need']), null); // no need saved
assert.strictEqual(plan(needy({ ...hungry, name: '', key: 'bao' }), NOW, ['need']).message.data.title, 'Bao is hungry! 🍎'); // no name: its key
assert.strictEqual(plan(needy({ ...hungry, name: undefined, key: undefined }), NOW, ['need']).message.data.title, 'Your squishy is hungry! 🍎');
assert.strictEqual(plan(needy({ ...hungry, name: 'A\nvery long name for a squishy indeed' }), NOW, ['need']).message.data.title, 'Avery long name for a sq is hungry! 🍎');
// the free chest first when both are due
assert.strictEqual(kind(needy(hungry, {}), NOW, ['chest', 'need']), 'hungry'); // (no chest due here)
assert.strictEqual(kind({ ...chesty, push: { ...push, need: hungry } }, NOW, ['chest', 'need']), 'chest');
assert.deepStrictEqual(R.NEED_HOURS, [9, 21]);

// dead tokens
assert.ok(R.isDeadToken('messaging/registration-token-not-registered'));
assert.ok(R.isDeadToken('messaging/invalid-registration-token'));
assert.ok(!R.isDeadToken('messaging/invalid-argument'));
assert.ok(!R.isDeadToken('messaging/internal-error'));

console.log('reminders: all passed');
