// The config documents the functions read on each call (config/roster, offers, levels, invite), kept TTL_MS by each running
// copy of a function (2027-01-01): a chest used to read one or two every time. A change in the console counts within a
// minute. `configNow(name)`: the document's data, null when there's none.

const TTL_MS = 60 * 1000;

function makeConfigNow({ db, ttlMs = TTL_MS, now = Date.now }) {
  const kept = new Map(); // name → { at, data: a promise }
  return function configNow(name) {
    const had = kept.get(name);
    if (had && now() - had.at < ttlMs) return had.data;
    const entry = { at: now(), data: null };
    entry.data = db().collection('config').doc(name).get().then(
      (snap) => (snap.exists ? snap.data() : null),
      (e) => {
        // (a read that failed isn't kept)
        if (kept.get(name) === entry) kept.delete(name);
        throw e;
      }
    );
    kept.set(name, entry);
    return entry.data;
  };
}

module.exports = { makeConfigNow, TTL_MS };
