// The creatures that have art (the catalog's numbered docs, creatures/{number}), as every chest move needs them
// (2027-01-01). The whole list used to be read on every chest: ~120 billed reads each time, nearly all of a chest's
// cost. Now each running copy of a function keeps it for TTL_MS: a creature added to the catalog can come out of chests
// that much later at most. What's hidden (config/roster) isn't kept: it's read every time, as before.

const TTL_MS = 5 * 60 * 1000;

function makeArtIds({ db, ttlMs = TTL_MS, now = Date.now }) {
  let ids = null;
  let at = 0;
  let reading = null;
  return async function artIds() {
    if (ids && now() - at < ttlMs) return ids;
    // (calls that come in together share one read)
    reading = reading || (async () => {
      try {
        const from = now();
        const snap = await db().collection('creatures').select().get();
        const list = Object.freeze(snap.docs.map((d) => d.id).filter((id) => /^\d+$/.test(id)));
        // (an empty list, a catalog being made again, isn't kept)
        if (list.length) { ids = list; at = from; }
        return list;
      } finally {
        reading = null;
      }
    })();
    return reading;
  };
}

module.exports = { makeArtIds, TTL_MS };
