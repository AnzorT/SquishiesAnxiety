// deleteAccount — a player deletes their account and everything kept about them (Google Play and the App Store both
// ask for it, in the app; Google Play also for a way without the app: the page below).
//
//   The app (Settings > Delete account) and the page call it: { confirm: 'DELETE', reason? }, signed in. It answers
//   { ok: true }. `reason` (REASONS; anything else is ignored): why, kept as leaveReasons/{auto} = { reason, day }, with
//   nothing about whose it was.
//
// Deleted, in this order (the sign-in last, so a call that fails half-way can be made again):
//   · Storage customUploads/{uid}/ and customModels/{uid}/ (the photos and models of the player's own creatures)
//   · feedback notes the player sent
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

    const [notes, receipts] = await Promise.all([db.collection('feedback').where('uid', '==', uid).get(), db.collection('purchases').where('uid', '==', uid).get()]);
    const writer = db.bulkWriter();
    // (each write's own promise: close() doesn't say when one failed)
    const writes = [...notes.docs.map((d) => writer.delete(d.ref)), ...receipts.docs.map((d) => writer.update(d.ref, { uid: 'deleted' }))];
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

// The page for a player without the app (its address goes in the Play Console's data safety form). It signs in with
// the account's email and password straight at Firebase Auth, as the app does (the password never comes to our
// functions), and calls deleteAccount. `apiKey` names the project, it isn't a secret (FirebaseConfig.cs);
// `authBase` / `callUrl`: where to ask (the emulators', in the tests).
function deletePage({ apiKey, callUrl, authBase = 'https://identitytoolkit.googleapis.com' }) {
  const js = (v) => JSON.stringify(v).replace(/</g, '\\u003c');
  return `<!doctype html>
<html lang="en"><head><meta charset="utf-8"><meta name="viewport" content="width=device-width,initial-scale=1"><title>Delete your Squish Squad account</title>
<style>
body{margin:0;font-family:sans-serif;background:#b9e2ff;color:#45107a;padding:24px;line-height:1.45}
main{max-width:440px;margin:0 auto;background:#fff;border-radius:20px;padding:24px}
h1{font-size:24px;margin:0 0 12px}label{display:block;margin:14px 0 4px;font-weight:bold}
input{width:100%;box-sizing:border-box;font-size:16px;padding:10px;border:2px solid #b9a0d4;border-radius:10px}
button{font-size:16px;font-weight:bold;border:0;border-radius:12px;padding:12px 18px;margin-top:18px;cursor:pointer}
#go{width:100%;background:#c62f1c;color:#fff}#go:disabled{opacity:.5}
#forgot{background:none;color:#8a1fa3;padding:0;text-decoration:underline}#msg{font-weight:bold;min-height:1.4em}
</style></head><body><main>
<h1>Delete your Squish Squad account</h1>
<div id="ask">
<p>This deletes your account for good: your email, age and name, your squad, house, coins, gems, levels and records, the creatures you made, and the feedback you sent. Things you bought are lost too. It can't be undone.</p>
<p>We keep store purchase receipts, without your account on them.</p>
<form id="f">
<label for="email">Email</label><input id="email" type="email" autocomplete="username" required>
<label for="pw">Password</label><input id="pw" type="password" autocomplete="current-password" required>
<button type="button" id="forgot">Forgot your password?</button>
<label for="sure">Type DELETE to confirm</label><input id="sure" autocomplete="off" autocapitalize="characters" required>
<button id="go">Delete my account</button>
</form></div>
<p id="msg" role="status"></p>
</main><script>
const KEY=${js(apiKey)},AUTH=${js(authBase)},CALL=${js(callUrl)};
const $=(id)=>document.getElementById(id),say=(t)=>{$('msg').textContent=t};
async function post(url,body,token){
  const r=await fetch(url,{method:'POST',headers:{'Content-Type':'application/json',...(token?{Authorization:'Bearer '+token}:{})},body:JSON.stringify(body)});
  const j=await r.json().catch(()=>({}));
  if(!r.ok||j.error)throw new Error((j.error&&j.error.message)||'HTTP '+r.status);
  return j;
}
const auth=(m,b)=>post(AUTH+'/v1/accounts:'+m+'?key='+encodeURIComponent(KEY),b);
const why=(e)=>/INVALID_LOGIN|INVALID_PASSWORD|EMAIL_NOT_FOUND|INVALID_EMAIL/.test(e.message)?"That email and password don't match an account."
  :/TOO_MANY/.test(e.message)?'Too many tries. Please wait a few minutes.':'Something went wrong. Please try again.';
$('forgot').onclick=async()=>{
  const email=$('email').value.trim();
  if(!email)return say('Type your email first.');
  try{await auth('sendOobCode',{requestType:'PASSWORD_RESET',email})}
  catch(e){if(!/EMAIL_NOT_FOUND/.test(e.message))return say(why(e))}
  say('If that email has an account, a link to set a new password is on its way.');
};
$('f').onsubmit=async(ev)=>{
  ev.preventDefault();
  if($('sure').value.trim().toUpperCase()!=='DELETE')return say('Type DELETE to confirm.');
  $('go').disabled=true;say('Deleting\\u2026');
  try{
    const who=await auth('signInWithPassword',{email:$('email').value.trim(),password:$('pw').value,returnSecureToken:true});
    await post(CALL,{data:{confirm:'DELETE'}},who.idToken);
    $('ask').remove();say('Your account is deleted.');
  }catch(e){$('go').disabled=false;say(why(e))}
};
</script></body></html>`;
}

module.exports = { CONFIRM, REASONS, SWEEP_MS, makeDeleteAccount, deletePage };
