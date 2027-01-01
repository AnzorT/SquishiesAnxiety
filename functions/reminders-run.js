// One hourly run of the push reminders (functions/index.js pushReminders; who gets what: reminders.js plan).
//
// The players due are read, sent to and marked PAGE at a time (2027-01-01): all of them used to be read into memory
// first, which a big hour (tens of thousands of players) wouldn't have fitted. A player can be due for more than one
// reason (the evening, noon, the free chest, a need) and gets one reminder a run: they're taken by the first of their
// reasons and left by the others'. A page that fails is logged, and the rest still go out.

const reminders = require('./reminders');

const PAGE = 500;   // (an FCM batch's and a Firestore batch's most)
const HOUR = 36e5;
const SLOTS = ['evening', 'noon', 'chest', 'need'];

// Why this player is in the run: the queries below, asked of the profile itself.
function slotsOf(p, now, h) {
  const push = p.push || {};
  const lately = (at) => typeof at === 'number' && at > now - HOUR && at <= now;
  const on = { evening: push.hour === h, noon: push.noon === h, chest: lately(p.freeAt), need: lately((push.need || {}).at) };
  return SLOTS.filter((s) => on[s]);
}

async function runReminders({ db, messaging, FieldValue, FieldPath, logger, season, now = Date.now(), page = PAGE }) {
  const h = reminders.runHour(now);
  const users = db.collection('users');
  const lately = (field) => users.where(field, '>', now - HOUR).where(field, '<=', now).orderBy(field);
  const queries = {
    evening: users.where('push.hour', '==', h).orderBy(FieldPath.documentId()),
    noon: users.where('push.noon', '==', h).orderBy(FieldPath.documentId()),
    chest: lately('freeAt'),
    // (2026-12-01) a creature got hungry, smelly or sleepy in the last hour (push.need: the house's next need;
    // one marked local, 2026-12-08, the phone reminds of itself: reminders.js plan leaves it)
    need: lately('push.need.at'),
  };
  const marks = (mark) => Object.fromEntries(Object.entries(mark).map(([k, v]) => ['push.' + k, v]));
  const n = { hour: h, seen: { evening: 0, noon: 0, chest: 0, need: 0 }, due: 0, kinds: {}, sent: 0, dead: 0, failedPages: 0 };

  async function handle(docs, slot) {
    const due = [];
    const batch = db.batch();
    let writes = 0;
    for (const doc of docs) {
      const p = doc.data();
      const slots = slotsOf(p, now, h);
      if (slots[0] !== slot) continue;
      const r = reminders.plan(p, now, slots, season);
      if (!r) continue;
      if (r.message) due.push({ ref: doc.ref, ...r });
      else { batch.update(doc.ref, marks(r.mark)); writes++; }
    }
    if (due.length) {
      n.due += due.length;
      due.forEach((d) => { n.kinds[d.message.data.kind] = (n.kinds[d.message.data.kind] || 0) + 1; });
      const res = await messaging.sendEach(due.map((d) => d.message));
      res.responses.forEach((r, k) => {
        const d = due[k];
        if (r.success) {
          n.sent++;
          batch.update(d.ref, marks(d.mark));
          writes++;
        } else if (reminders.isDeadToken(r.error && r.error.code)) {
          n.dead++;
          batch.update(d.ref, { push: FieldValue.delete() });
          writes++;
        } else {
          logger.warn('pushReminders: send failed', { kind: d.message.data.kind, code: r.error && r.error.code, message: r.error && r.error.message });
        }
      });
    }
    if (writes) await batch.commit();
  }

  for (const slot of SLOTS) {
    let last = null;
    for (;;) {
      const q = queries[slot].limit(page);
      const snap = await (last ? q.startAfter(last) : q).get();
      n.seen[slot] += snap.size;
      try {
        await handle(snap.docs, slot);
      } catch (e) {
        n.failedPages++;
        logger.error('pushReminders: a page failed', { slot, players: snap.size, message: e && e.message });
      }
      if (snap.size < page) break;
      last = snap.docs[snap.size - 1];
    }
  }
  return n;
}

module.exports = { runReminders, slotsOf, PAGE };
