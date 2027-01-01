const { test } = require('node:test');
const assert = require('node:assert/strict');
const { checkVisit, DAY_COINS } = require('./squishPay');

const H = 3600e3, now = 1800000000000;
const at = { now, createdMs: now - 100 * H };
const v = (o) => ({ id: 'visit00001', coins: 200, ms: 60000, boosts: [], ...o });
const ok = (r) => assert.equal(r.refused, undefined, r.refused);

// plays as the app counts (SquishRules: Earner, TapPay, Scaled): presses of `press` s, `gap` s apart, moving all along
function play(seconds, { press, gap, boosts = [], streak = 0 }) {
  const m = 1 + 0.05 * Math.min(10, streak);
  const end = []; let t0 = 0;
  for (const b of boosts) { t0 += b.ms / 1000; end.push([t0, b.x]); }
  const x = (t) => (end.find(([e]) => t < e) || [0, 1])[1];
  const s = (n, t) => Math.max(1, Math.round(n * x(t) * m));
  let coins = 0; const taps = [];
  for (let t = 0; t + press <= seconds; t += press + gap) {
    for (let k = 1.5; k <= press; k += 1.5) coins += s(5, t + k);
    if (press >= 0.5) coins += s(2, t + 0.5);
    else if (taps.filter((a) => t - a < 1).length < 3) { taps.push(t); coins += s(1, t); }
  }
  return coins;
}

test('whoever plays is paid: every way of playing, every boost and streak', () => {
  let tried = 0;
  for (const streak of [0, 1, 3, 7, 10, 40])
    for (const boosts of [[], [{ x: 2, ms: 60000 }], [{ x: 4, ms: 60000 }], [{ x: 3, ms: 20000 }, { x: 4, ms: 60000 }, { x: 2, ms: 60000 }]])
      for (const press of [0.05, 0.2, 0.5, 0.6, 1, 1.5, 3, 10, 90])
        for (const gap of [0.05, 0.15, 0.3, 1])
          for (const seconds of [5, 90, 600, 1800]) {
            const ms = seconds * 1000;
            if (boosts.reduce((a, b) => a + b.ms, 0) > ms) continue;
            const coins = play(seconds, { press, gap, boosts, streak });
            const r = checkVisit({ streak }, v({ coins, ms, boosts }), at);
            ok(r); assert.equal(r.pay, coins);
            tried++;
          }
  assert.ok(tried > 2000);
});

test('more than the time played can pay: refused', () => {
  assert.ok(checkVisit({}, v({ coins: 100000 }), at).refused);
  assert.ok(checkVisit({}, v({ coins: 600 }), at).refused);               // (a minute: 440 at the very most)
  ok(checkVisit({}, v({ coins: 1200, boosts: [{ x: 4, ms: 60000 }] }), at)); // (the whole minute at x4)
  assert.ok(checkVisit({}, v({ coins: 1200, boosts: [{ x: 2, ms: 60000 }] }), at).refused);
  assert.ok(checkVisit({}, v({ coins: 1200, boosts: [{ x: 4, ms: 10000 }] }), at).refused);
});

test('multipliers that do not exist, run too long or at the same time: refused', () => {
  for (const boosts of [[{ x: 10, ms: 1000 }], [{ x: 4, ms: 300000 }], [{ x: 4, ms: -1 }], [{ x: 4, ms: 40000 }, { x: 3, ms: 40000 }], 'x4', [null], [{ x: '4', ms: 1 }]])
    assert.ok(checkVisit({}, v({ coins: 1, boosts }), at).refused, JSON.stringify(boosts));
});

test('nonsense: refused', () => {
  for (const o of [{ coins: -5 }, { coins: 1.5 }, { coins: NaN }, { coins: '200' }, { coins: Infinity }, { ms: -1 }, { ms: 9 * H }, { ms: null }, { ms: 'long' }, { id: '' }, { id: null }, { id: 'a/b.c-dd' }])
    assert.ok(checkVisit({}, v(o), at).refused, JSON.stringify(o));
});

test('the same minutes are not paid twice', () => {
  const half = { coins: 100, ms: 30 * 60e3 };
  const p = { squishPaid: { until: now - 40 * 60e3, ids: [] } };
  const a = checkVisit(p, v(half), at); ok(a);
  p.squishPaid = a.paid;
  assert.ok(checkVisit(p, v({ ...half, id: 'visit00002' }), at).refused);           // (20 minutes too soon)
  ok(checkVisit(p, v({ ...half, id: 'visit00002' }), { ...at, now: now + 20 * 60e3 }));
  assert.ok(checkVisit({}, v(half), { now, createdMs: now - 60e3 }).refused);        // (an account a minute old)
});

test('sent again after a lost answer: not paid again, and no error', () => {
  const a = checkVisit({}, v({}), at);
  assert.deepEqual(checkVisit({ squishPaid: a.paid }, v({}), at), { again: true });
});

test('visits played without network, sent together', () => {
  const p = {};
  for (let i = 0; i < 20; i++) { const r = checkVisit(p, v({ id: 'offline' + (1000 + i), coins: 5000, ms: 30 * 60e3 }), at); ok(r); p.squishPaid = r.paid; }
});

test('the day: what is left of it is paid, a new one counts from nothing', () => {
  let r = checkVisit({ earn: { at: now - H, n: DAY_COINS - 50 } }, v({}), at);
  assert.equal(r.pay, 50); assert.deepEqual(r.earn, { at: now - H, n: DAY_COINS });
  r = checkVisit({ earn: { at: { toMillis: () => now - 25 * H }, n: DAY_COINS } }, v({}), at);
  assert.equal(r.pay, 200); assert.deepEqual(r.earn, { at: now, n: 200 });
});
