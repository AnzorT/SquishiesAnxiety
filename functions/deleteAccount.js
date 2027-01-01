// deleteAccount — a player deletes their account and everything kept about them (Google Play and the App Store both
// ask for it, in the app; Google Play also for a way without the app: deletePage.js).
//
//   The app (Settings > Delete account) and the page call it: { confirm: 'DELETE', reason? }, signed in. It answers
//   { ok: true }. `reason` (REASONS; anything else is ignored): why, kept as leaveReasons/{auto} = { reason, day }, with
//   nothing about whose it was.
//
// Deleted, in this order (the sign-in last, so a call that fails half-way can be made again):
//   · Storage customUploads/{uid}/ and customModels/{uid}/ (the photos and models of the player's own creatures)
//   · feedback notes the player sent
//   · their invite code, inviteCodes/{code} (a friend who typed it keeps what they got)
//   · users/{uid} and everything under it (the profile with its email, age, name and phone token; crib; customCreatures)
//   · the Firebase Auth account
// Kept: the receipts in purchases/, without the player on them (uid 'deleted'). The order number stays, for refunds and
// the books, and the record itself is what stops a used purchase from being granted a second time.
//
// The player's ID token outlives the account by up to an hour (firestore.rules only looks at the token), and a 3D
// creation may still be running for some minutes: another phone still signed in, or that job, could write a piece back.
// So a deletion leaves deletedAccounts/{uid} = { at }, and `sweep` (every hour) clears the data once more after SWEEP_MS
// and lets the mark go. A social account has the same uid if the player comes back (`google:<id>`): one that exists again
// is a new account, and only its mark goes.
//
// Everything is passed in (makeDeleteAccount), so it can be tested with the emulators: deleteAccount.test.js.

const CONFIRM = 'DELETE';
// (the app's: Screens/Settings/LeaveView.cs)
const REASONS = ['break', 'bored', 'ads', 'hard', 'bug', 'other'];
// the ID token's hour, and some
const SWEEP_MS = 70 * 60 * 1000;

function makeDeleteAccount({ db, auth, bucket, HttpsError, logger, now = Date.now }) {
  const marks = db.collection('deletedAccounts');

  // everything but the sign-in; nothing to delete is fine
  async function erase(uid) {
    // (the folder's own '/' matters: a prefix without it would take in every uid that starts with this one)
    await Promise.all(['customUploads', 'customModels'].map((dir) => bucket().deleteFiles({ prefix: `${dir}/${uid}/` })));

    const [notes, codes, receipts] = await Promise.all(['feedback', 'inviteCodes', 'purchases'].map((c) => db.collection(c).where('uid', '==', uid).get()));
    const writer = db.bulkWriter();
    // (each write's own promise: close() doesn't say when one failed)
    const writes = [...[...notes.docs, ...codes.docs].map((d) => writer.delete(d.ref)), ...receipts.docs.map((d) => writer.update(d.ref, { uid: 'deleted' }))];
    await Promise.all([...writes, writer.close()]);

    await db.recursiveDelete(db.collection('users').doc(uid));
  }

  async function hasAccount(uid) {
    try {
      await auth.getUser(uid);
      return true;
    } catch (e) {
      if (e.code === 'auth/user-not-found') return false;
      throw e;
    }
  }

  async function deleteAccount(request) {
    const uid = request.auth && request.auth.uid;
    if (!uid) throw new HttpsError('unauthenticated', 'Sign in first.');
    if (!request.data || request.data.confirm !== CONFIRM) throw new HttpsError('invalid-argument', 'Not confirmed.');
    let first = true;
    try {
      await erase(uid);
      await auth.deleteUser(uid).catch((e) => {
        // (a second call after one that got this far)
        if (e.code !== 'auth/user-not-found') throw e;
        first = false;
      });
    } catch (e) {
      logger.error(`[${uid}] account deletion failed`, e);
      throw new HttpsError('internal', 'Could not delete the account. Please try again.');
    }
    // the account is gone: a mark that can't be written doesn't undo that
    await marks
      .doc(uid)
      .set({ at: now() })
      .catch((e) => logger.error(`[${uid}] deleted, but not marked for the sweep`, e));
    const { reason } = request.data;
    if (first && REASONS.includes(reason)) {
      await db
        .collection('leaveReasons')
        .add({ reason, day: new Date(now()).toISOString().slice(0, 10) })
        .catch((e) => logger.error('a leaving reason was not kept', e));
    }
    logger.info(`[${uid}] account deleted`);
    return { ok: true };
  }

  async function sweep() {
    const due = await marks.where('at', '<=', now() - SWEEP_MS).get();
    let swept = 0;
    for (const mark of due.docs) {
      try {
        if (!(await hasAccount(mark.id))) await erase(mark.id);
        await mark.ref.delete();
        swept++;
      } catch (e) {
        // (its mark stays: the next hour tries again)
        logger.error(`[${mark.id}] sweep after deletion failed`, e);
      }
    }
    return swept;
  }

  return { deleteAccount, sweep };
}

module.exports = { CONFIRM, REASONS, SWEEP_MS, makeDeleteAccount };
