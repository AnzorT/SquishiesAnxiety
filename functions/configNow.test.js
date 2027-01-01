const { test } = require('node:test');
const assert = require('node:assert/strict');
const { makeConfigNow } = require('./configNow');

function fake(docs) {
  const reads = [];
  const db = () => ({ collection: () => ({ doc: (n) => ({ get: async () => {
    reads.push(n);
    if (docs[n] instanceof Error) throw docs[n];
    return { exists: n in docs, data: () => docs[n] };
  } }) }) });
  return { db, reads, docs };
}

test('kept for a minute, each on its own, then read again', async () => {
  const f = fake({ roster: { hidden: ['pet'] } });
  let t = 0;
  const c = makeConfigNow({ db: f.db, now: () => t });
  assert.deepEqual(await c('roster'), { hidden: ['pet'] });
  assert.equal(await c('offers'), null);
  await Promise.all([c('roster'), c('roster'), c('offers')]);
  assert.deepEqual(f.reads, ['roster', 'offers']);
  f.docs.roster = { hidden: [] };
  t = 59999;
  assert.deepEqual(await c('roster'), { hidden: ['pet'] });
  t = 60000;
  assert.deepEqual(await c('roster'), { hidden: [] });
});

test('a failed read is tried again', async () => {
  const f = fake({ roster: new Error('no') });
  const c = makeConfigNow({ db: f.db });
  await assert.rejects(c('roster'));
  f.docs.roster = { a: 1 };
  assert.deepEqual(await c('roster'), { a: 1 });
});
