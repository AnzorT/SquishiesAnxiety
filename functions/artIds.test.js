// The kept list of creatures with art (artIds.js), no Firebase needed:
//   cd functions && node artIds.test.js

const assert = require('assert');
const { makeArtIds } = require('./artIds');

(async () => {
  let docs = ['1', '2', 'config', '30'];
  let reads = 0;
  let fail = false;
  let t = 0;
  const db = () => ({ collection: (c) => ({ select: () => ({ get: async () => {
    assert.strictEqual(c, 'creatures');
    reads++;
    await null;
    if (fail) throw new Error('unavailable');
    return { docs: docs.map((id) => ({ id })) };
  } }) }) });
  const artIds = makeArtIds({ db, ttlMs: 1000, now: () => t });

  // the numbered ones only; calls together, and later ones, share one read
  const [a, b] = await Promise.all([artIds(), artIds()]);
  assert.deepStrictEqual([...a], ['1', '2', '30']);
  assert.strictEqual(a, b);
  t = 999;
  await artIds();
  assert.strictEqual(reads, 1);

  // read again once it's old: a new creature is in
  docs = ['1', '2', '30', '31'];
  t = 1000;
  assert.strictEqual((await artIds()).length, 4);
  assert.strictEqual(reads, 2);

  // a failed read is the caller's error, and the next call reads again
  t = 2000;
  fail = true;
  await assert.rejects(artIds(), /unavailable/);
  fail = false;
  assert.strictEqual((await artIds()).length, 4);

  // an empty catalog isn't kept
  t = 3000;
  docs = [];
  assert.strictEqual((await artIds()).length, 0);
  docs = ['1'];
  assert.strictEqual((await artIds()).length, 1);
  console.log('artIds: ok');
})().catch((e) => { console.error(e); process.exit(1); });
