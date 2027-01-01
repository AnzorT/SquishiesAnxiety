// The page where a player deletes their account without the app (exports.deleteAccountPage; its address goes in the Play
// Console's data safety form). It looks as the app's own Delete account does (Screens/Settings/LeaveView): the squad
// crying in the rain outside the house, and a card beside it, as in the game, on a phone held sideways too (under it on
// one held upright).
//
//   1. "Leaving already?": signing in, with Google or with the account's email and password.
//        Google: /oauth/start?provider=google&to=delete, the app's own way in (index.js, oauth.js). It comes back here with
//        #t=<custom token>, or #no=<why not> (NO below). An account is never made on the way: there'd be nothing to delete.
//        Email: straight at Firebase Auth, as the app does (the password never comes to our functions).
//   2. "Say goodbye?": which account it is, why (none needed; the app's reasons), the word DELETE.
//   3. gone: the squad waves. Or "Keep my squad": the rain stops.
//
// Everything is in the one answer (deletePage/: nothing is asked of any other site but Firebase Auth and our functions,
// which the page's CSP holds it to). deletePage/<squishy>.webp: 14 frames side by side from the app's rig: crying (10, a
// loop), waving (2), happy (2).
const fs = require('fs');
const path = require('path');

const NO = {
  cancelled: 'Sign-in cancelled. Nothing was deleted.',
  none: 'No Squish Squad account uses that Google account. If you signed up with an email, use it here.',
  off: "Google sign-in isn't working right now. Please try again later.",
  failed: "That sign-in didn't work. Please try again.",
};

const asset = (name, type) => `data:${type};base64,${fs.readFileSync(path.join(__dirname, 'deletePage', name)).toString('base64')}`;
const webp = (name) => asset(`${name}.webp`, 'image/webp');
const svg = (body) => `url("data:image/svg+xml,${encodeURIComponent(body)}")`;

const RAIN = svg('<svg xmlns="http://www.w3.org/2000/svg" width="260" height="240"><path d="M22 14l-4 20M96 58l-4 20M58 122l-4 20M168 20l-4 20M214 92l-4 20M136 148l-4 20M26 190l-4 20M232 186l-4 20M182 210l-4 20" stroke="#cfe4ff" stroke-opacity=".6" stroke-width="2.6" stroke-linecap="round"/></svg>');
const PUFFS = '<circle cx="36" cy="56" r="26"/><circle cx="76" cy="38" r="34"/><circle cx="122" cy="42" r="32"/><circle cx="162" cy="58" r="25"/><path d="M36 50h126v32H36z"/>';
const CLOUD = svg(`<svg xmlns="http://www.w3.org/2000/svg" viewBox="0 0 200 92"><defs><linearGradient id="g" gradientUnits="userSpaceOnUse" x1="0" y1="4" x2="0" y2="84"><stop stop-color="#b9bfe8"/><stop offset="1" stop-color="#7980bd"/></linearGradient></defs><g fill="#4b4f8c" stroke="#4b4f8c" stroke-width="5">${PUFFS}</g><g fill="url(#g)">${PUFFS}</g><path d="M52 30a27 27 0 0 1 24-18M102 26a24 24 0 0 1 18-9" fill="none" stroke="#fff" stroke-opacity=".45" stroke-width="5" stroke-linecap="round"/></svg>`);
// the hill's grass: blades and a few flowers, repeated
const GRASS = svg('<svg xmlns="http://www.w3.org/2000/svg" width="300" height="130"><path d="M20 40q-1-9-6-13M20 40q0-11 1-16M20 40q2-8 7-11M128 86q-1-9-6-13M128 86q0-11 1-16M128 86q2-8 7-11M226 46q-1-9-6-13M226 46q0-11 1-16M226 46q2-8 7-11M70 118q-1-8-5-11M70 118q1-9 5-12M270 112q-1-8-5-11M270 112q1-9 5-12" fill="none" stroke="#3f8a2e" stroke-width="3" stroke-linecap="round"/><g fill="#fff"><circle cx="74" cy="58" r="3.4"/><circle cx="80" cy="62" r="3.4"/><circle cx="78" cy="69" r="3.4"/><circle cx="70" cy="69" r="3.4"/><circle cx="68" cy="62" r="3.4"/></g><circle cx="74" cy="64" r="3" fill="#ffc83d"/><g fill="#ff9cc0"><circle cx="184" cy="98" r="3"/><circle cx="189" cy="102" r="3"/><circle cx="187" cy="108" r="3"/><circle cx="181" cy="108" r="3"/><circle cx="179" cy="102" r="3"/></g><circle cx="184" cy="103" r="2.6" fill="#ffe27a"/></svg>');
const GOOGLE =
  '<svg viewBox="0 0 24 24" width="24" height="24" aria-hidden="true"><path d="M21.6 12.2c0-.7-.1-1.4-.2-2H12v3.8h5.4a4.6 4.6 0 0 1-2 3v2.5h3.2c1.9-1.7 3-4.3 3-7.3z" fill="#4285F4"/><path d="M12 22c2.7 0 5-.9 6.6-2.5l-3.2-2.5c-.9.6-2 1-3.4 1a5.9 5.9 0 0 1-5.6-4.1H3.1v2.6A10 10 0 0 0 12 22z" fill="#34A853"/><path d="M6.4 13.9a6 6 0 0 1 0-3.8V7.5H3.1a10 10 0 0 0 0 9z" fill="#FBBC05"/><path d="M12 6c1.5 0 2.8.5 3.8 1.5l2.9-2.9A10 10 0 0 0 3.1 7.5l3.3 2.6A5.9 5.9 0 0 1 12 6z" fill="#EA4335"/></svg>';

// [id (deleteAccount.js REASONS), label, what the squad says]
const WHYS = [
  ['break', 'I need a break', 'A break? We can wait for you!'],
  ['bored', 'It got boring', 'Oh... should we learn new games?'],
  ['ads', 'Too many ads', 'Too many ads? Thanks for saying so.'],
  ['hard', "It's too hard", 'Some levels are tricky for us too!'],
  ['bug', 'Something broke', 'Uh-oh! What broke?'],
  ['other', 'Something else', "We're listening..."],
];

// `apiKey` names the project, it isn't a secret (FirebaseConfig.cs); `googleUrl`, `callUrl`, `authBase`: where the Google
// button goes and where to ask (the emulators', in the tests). { html, csp }
function deletePage({ apiKey, callUrl, googleUrl, authBase = 'https://identitytoolkit.googleapis.com' }) {
  const js = (v) => JSON.stringify(v).replace(/</g, '\\u003c');
  const title = (t) => `<h1 data-t="${t}" tabindex="-1">${t}</h1>`;
  const csp = [
    "default-src 'none'", 'img-src data:', 'font-src data:', "style-src 'unsafe-inline'", "script-src 'unsafe-inline'",
    `connect-src ${new URL(authBase).origin} ${new URL(callUrl).origin}`, "base-uri 'none'", "form-action 'none'", "frame-ancestors 'none'",
  ].join('; ');
  const html = `<!doctype html>
<html lang="en"><head><meta charset="utf-8"><meta name="viewport" content="width=device-width,initial-scale=1"><meta name="theme-color" content="#3f3c78"><title>Delete your Squish Squad account</title>
<style>
@font-face{font-family:Fredoka;font-weight:700;src:url(${asset('fredoka.woff2', 'font/woff2')}) format("woff2")}
@font-face{font-family:Nunito;font-weight:700;src:url(${asset('nunito.woff2', 'font/woff2')}) format("woff2")}
*{box-sizing:border-box}[hidden]{display:none!important}
body{margin:0;min-height:100vh;background:#4d4a80;color:#6b4426;font:700 16px/1.35 Nunito,sans-serif;overflow-x:hidden}
#sky,#dusk,#rain{position:fixed;inset:0;z-index:-4}#dusk{z-index:-2}#rain{z-index:-1}
#sky{background:url(${webp('house')}) center/cover}
#dusk{background:rgba(30,26,84,.62);transition:opacity .7s}
#rain{inset:-240px -60px 0 0;background:${RAIN};animation:rain .85s linear infinite;transition:opacity .5s;pointer-events:none}
@keyframes rain{to{transform:translate(-44px,240px)}}
#clouds{position:absolute;left:0;right:0;top:0;height:120px;overflow:hidden;transition:transform .8s,opacity .8s;pointer-events:none}
#clouds i{position:absolute;width:210px;height:97px;background:${CLOUD} center/contain no-repeat;animation:drift 7s ease-in-out infinite alternate}
#clouds i:nth-child(1){left:-24px;top:-34px}#clouds i:nth-child(2){left:27%;top:-16px;animation-duration:9s;animation-direction:alternate-reverse}#clouds i:nth-child(3){right:-30px;top:-38px;animation-duration:8s}
@keyframes drift{to{transform:translateX(22px)}}
#all{position:relative;min-height:100vh;display:flex;align-items:center;justify-content:center;gap:28px;max-width:1060px;margin:0 auto;padding:24px 20px}
#scene{flex:1 1 0;min-width:0;display:flex;flex-direction:column;align-items:center;justify-content:flex-end;align-self:flex-start;position:sticky;top:0;height:100vh;height:100svh;margin:-24px 0;padding-bottom:13vh}
/* the ground they stand on: a hill in front of the house, under the evening (the dusk is over both). #near: a phone held
   upright, where the squad scrolls with the page; #far: anywhere else, at the window's bottom */
.hill{position:fixed;z-index:-3;left:-15%;right:-15%;bottom:0;height:calc(13vh + 112px);border-radius:50% 50% 0 0/64px 64px 0 0;background:${GRASS} 40px 14px,linear-gradient(#a5dc62,#74bd48 34px,#4c9a38 200px,#3d8531);box-shadow:inset 0 5px 0 #c4ee82}#near{display:none}
#say{position:relative;background:#fff;border:3px solid #5b3a86;border-radius:20px;color:#5b3a86;font:700 17px/1.2 Fredoka,sans-serif;padding:11px 18px;text-align:center;margin-bottom:22px}
#say::before,#say::after{content:"";position:absolute;left:50%;border:solid transparent;border-bottom:0}
#say::before{margin-left:-11px;top:100%;border-width:15px 11px 0;border-top-color:#5b3a86}#say::after{margin-left:-8px;top:calc(100% - 2px);border-width:12px 8px 0;border-top-color:#fff}
#say.pop{animation:pop .28s cubic-bezier(.3,1.7,.5,1)}@keyframes pop{from{transform:scale(.5);opacity:0}}
#squad{position:relative;flex:none;width:430px;height:230px}
#squad::before{content:"";position:absolute;left:-10px;right:-10px;bottom:-7px;height:64px;background:radial-gradient(50% 50%,rgba(16,30,12,.62) 35%,transparent) 50% 100%/170px 26px no-repeat,radial-gradient(50% 50%,rgba(16,30,12,.55) 35%,transparent) 8px 8px/150px 22px no-repeat,radial-gradient(50% 50%,rgba(16,30,12,.55) 35%,transparent) calc(100% - 10px) 8px/126px 22px no-repeat}
#squad i{position:absolute;bottom:0;background-size:1400% 100%}
#mallow{left:0;bottom:34px!important;width:150px;height:110px;background-image:url(${webp('mallow')});animation:sob 1.15s steps(10) infinite}
#frybo{right:0;bottom:34px!important;width:128px;height:136px;background-image:url(${webp('frybo')});animation:sob .87s steps(10) infinite}
#mittens{left:50%;width:162px;height:211px;background-image:url(${webp('mittens')});animation:sob 1s steps(10) infinite;margin-left:-81px}
@keyframes sob{to{background-position:${((10 / 13) * 100).toFixed(4)}% 0}}
@keyframes wave{0%,100%{background-position:${((10 / 13) * 100).toFixed(4)}% 0}50%{background-position:${((11 / 13) * 100).toFixed(4)}% 0}}
@keyframes joy{0%,100%{background-position:100% 0;transform:none}50%{background-position:${((12 / 13) * 100).toFixed(4)}% 0;transform:translateY(-16px)}}
.bye #squad i{animation:wave .6s step-end infinite}.stay #squad i{animation:joy .7s step-end infinite}.stay #squad i:nth-child(2){animation-delay:-.35s}
.stay #dusk,.stay #rain{opacity:0}.stay #clouds{transform:translateY(-120px);opacity:0}
main{flex:0 1 480px;min-width:0;background:linear-gradient(#fff,#fff6e6 45%,#f8e6c6);border:5px solid #dca86e;border-radius:28px;box-shadow:0 0 0 2px #6b4426,0 6px 0 2px #6b4426;padding:18px 24px 22px}
h1{position:relative;width:max-content;max-width:100%;margin:0 auto 8px;font:700 32px/1.15 Fredoka,sans-serif;text-align:center;color:#6b3f1d;-webkit-text-stroke:7px #6b3f1d;filter:drop-shadow(0 2px 0 #6b3f1d);outline:0}
h1::after{content:attr(data-t);content:attr(data-t)/"";position:absolute;inset:0;-webkit-text-stroke:0;color:transparent;background:linear-gradient(#fff3b8,#ffd34d 45%,#f5a01f);-webkit-background-clip:text;background-clip:text}
p{margin:0 0 12px;text-align:center}.small{font-size:13.5px;color:#8a5c33}
button,.btn{display:flex;align-items:center;justify-content:center;gap:10px;width:100%;min-height:48px;border:2px solid #6b4426;border-radius:15px;padding:8px 14px;font:700 17px/1.15 Fredoka,sans-serif;color:#6b4426;background:linear-gradient(#fff,#fbeed8);box-shadow:0 3px 0 #6b4426;cursor:pointer;text-decoration:none}
button:active,.btn:active{transform:translateY(2px);box-shadow:0 1px 0 #6b4426}
.gold{background:linear-gradient(#ffe88f,#ffc83d 55%,#f7ac2c)}.red{background:linear-gradient(#f4705a,#c9331f);color:#fff}.google{background:#fff}
button:disabled{opacity:.45;cursor:default;transform:none}
:focus-visible{outline:3px solid #2b8fd6;outline-offset:2px}h1:focus-visible{outline:0}
.or{display:flex;align-items:center;gap:12px;margin:16px 0 4px;color:#8a5c33;font-size:14px}.or::before,.or::after{content:"";flex:1;border-top:2px solid #ead2ab}
label{display:block;margin:10px 0 4px}
input{width:100%;font:700 17px/1.2 Nunito,sans-serif;color:#6b4426;padding:10px 13px;border:2px solid #cfae80;border-radius:13px;background:#fff}
#sure{text-align:center}#sure::placeholder{color:#a58c74}
#forgot{width:auto;min-height:0;margin:8px 0 14px;padding:4px 0;border:0;background:none;box-shadow:none;color:#7a3f9c;font:700 14.5px Nunito,sans-serif;text-decoration:underline}
#why{border:0;margin:0 0 6px;padding:0;display:grid;grid-template-columns:1fr 1fr;gap:8px}#why legend{padding:0 0 6px;width:100%;text-align:center}
#why label{margin:0;cursor:pointer}#why input{position:absolute;opacity:0;width:1px;height:1px}
#why span{display:flex;align-items:center;justify-content:center;min-height:42px;padding:4px 8px;text-align:center;font:700 15px/1.15 Fredoka,sans-serif;background:#fffaf0;border:2px solid #e0c498;border-radius:14px}
#why input:checked+span{background:#ffe89a;border-color:#e08d0c}#why input:focus-visible+span{outline:3px solid #2b8fd6;outline-offset:2px}
#g{display:grid;grid-template-columns:1fr 1fr;gap:0 12px}#why,#type,#sure{grid-column:1/-1}#type{text-align:center}#sure{margin-bottom:16px}
#who{overflow-wrap:anywhere;background:#dff3ff;border:2px solid #a5d3ee;border-radius:14px;padding:8px 12px}
#msg{margin:12px 0 0;color:#b52a17}#msg:empty{display:none}
@media(max-width:599px),(max-width:980px) and (orientation:portrait){#all{overflow:hidden;flex-direction:column;gap:0;justify-content:flex-start;padding:0 14px 24px}#scene{flex:none;align-self:auto;position:relative;height:auto;width:100%;margin:0;padding:86px 0 26px}#squad{transform:scale(.66);transform-origin:50% 100%;margin:-78px 0 0}#far{display:none}#near{display:block;position:absolute;left:-20%;right:-20%;height:auto;top:calc(100% - 100px);bottom:-3000px;border-radius:50% 50% 0 0/42px 42px 0 0}main{flex:none;width:100%;max-width:480px;padding:16px 16px 20px}h1{font-size:28px}#say{font-size:16px;margin-bottom:16px}}
@media(min-width:600px) and (max-width:980px) and (orientation:landscape),(min-width:981px) and (max-height:560px){
#all{overflow:hidden;overflow:clip;align-items:flex-start;gap:10px;padding:0 16px;max-width:980px}
#scene{margin:0;padding-bottom:12vh}#far{height:calc(12vh + 70px);border-radius:50% 50% 0 0/40px 40px 0 0}#squad{transform:scale(.62);transform-origin:50% 100%;margin:-87px 0 0}#say{font-size:15px;padding:8px 14px;margin-bottom:14px}#clouds i{width:140px;height:65px}#clouds i:nth-child(n){top:-18px}
main{flex:0 0 60%;margin:auto 0;padding:8px 16px 11px;border-width:4px;border-radius:22px;font-size:14px;line-height:1.25}
h1{font-size:23px;-webkit-text-stroke-width:6px;margin-bottom:3px}h1::after{-webkit-text-stroke-width:0}p{margin-bottom:6px}.small{font-size:12px}
button,.btn{min-height:42px;padding:5px 12px;font-size:16px;border-radius:13px}input{padding:8px 11px;font-size:16px}.or{margin:8px 0 0;font-size:13px}label{margin:4px 0 2px}
#f{display:grid;grid-template-columns:1fr 1fr;gap:0 12px;align-items:center}#forgot{margin:8px 0 2px;justify-content:flex-start;font-size:13.5px}#next{margin-top:8px}
#who{padding:4px 10px}#why{grid-template-columns:1fr 1fr 1fr;gap:6px;margin-bottom:2px}#why legend{padding-bottom:3px}#why span{min-height:36px;font-size:13.5px;padding:2px 6px}
#g{grid-template-columns:1.1fr 1.2fr 1fr;gap:0 10px}#sure{grid-column:auto;margin:0}#msg{margin-top:6px}}
@media(prefers-reduced-motion:reduce){#rain,#clouds i,#squad i,#say.pop{animation:none!important}.bye #squad i{background-position:${((10 / 13) * 100).toFixed(4)}% 0}.stay #squad i{background-position:100% 0}}
</style></head><body>
<div id="sky"></div><div class="hill" id="far"></div><div id="dusk"></div><div id="rain"></div>
<div id="clouds" aria-hidden="true"><i></i><i></i><i></i></div>
<div id="all">
<div id="scene"><div class="hill" id="near"></div><div id="say" role="status">Oh no... are you leaving?</div><div id="squad" role="img" aria-label="Three squishies from the squad"><i id="mallow"></i><i id="frybo"></i><i id="mittens"></i></div></div>
<main>
<section id="in">${title('Leaving already?')}
<p><b>In the game:</b> open Settings, then Delete my game data. It's gone at once.</p>
<p class="small">Signed up in an older version, with Google or an email? Sign in here.</p>
<a class="btn google" id="google" href="${googleUrl.replace(/&/g, '&amp;')}">${GOOGLE}Continue with Google</a>
<div class="or">or with your email</div>
<form id="f">
<div><label for="email">Email</label><input id="email" type="email" autocomplete="username" required></div>
<div><label for="pw">Password</label><input id="pw" type="password" autocomplete="current-password" required></div>
<button type="button" id="forgot">Forgot your password?</button>
<button class="gold" id="next">Continue</button>
</form></section>
<section id="bye" hidden>${title('Say goodbye?')}
<p id="who"></p>
<p>This will be gone for good: your squad, house, coins, gems, levels and records, creatures you made, feedback you sent, and everything you bought. Your email, nickname and birthday go too.</p>
<p class="small">We keep store receipts, without your name on them.</p>
<form id="g">
<fieldset id="why"><legend>Why are you leaving? You can skip this.</legend>${WHYS.map(([id, label]) => `<label><input type="radio" name="why" value="${id}"><span>${label}</span></label>`).join('')}</fieldset>
<label for="sure" id="type">Type DELETE to confirm</label><input id="sure" placeholder="DELETE" autocomplete="off" autocapitalize="characters" spellcheck="false">
<button type="button" class="gold" id="keep">Keep my squad</button><button class="red" id="go" disabled>Delete</button>
</form></section>
<section id="gone" hidden>${title('Bye!')}<p>Your account is deleted. Thank you for playing with us!</p><p class="small">You can close this page.</p></section>
<section id="stay" hidden>${title("You're staying!")}<p>Nothing was deleted. Your squad is safe and sound.</p><p class="small">You can close this page.</p></section>
<p id="msg" role="alert"></p>
</main></div><script>
const KEY=${js(apiKey)},AUTH=${js(authBase)},CALL=${js(callUrl)},NO=${js(NO)},SAYS=${js(Object.fromEntries(WHYS.map(([id, , says]) => [id, says])))};
const $=(id)=>document.getElementById(id),msg=(t)=>{$('msg').textContent=t||''};
let token=null;
function says(t){const b=$('say');if(b.textContent===t)return;b.textContent=t;b.classList.remove('pop');void b.offsetWidth;b.classList.add('pop')}
function show(id){for(const s of document.querySelectorAll('section'))s.hidden=s.id!==id;msg();$(id).querySelector('h1').focus({preventScroll:true});scrollTo(0,0)}
async function post(url,body,bearer){
  const r=await fetch(url,{method:'POST',headers:{'Content-Type':'application/json',...(bearer?{Authorization:'Bearer '+bearer}:{})},body:JSON.stringify(body)});
  const j=await r.json().catch(()=>({}));
  if(!r.ok||j.error)throw new Error((j.error&&(j.error.status||'')+' '+j.error.message)||'HTTP '+r.status);
  return j;
}
const auth=(m,b)=>post(AUTH+'/v1/accounts:'+m+'?key='+encodeURIComponent(KEY),b);
const why=(e)=>/INVALID_LOGIN|INVALID_PASSWORD|EMAIL_NOT_FOUND|INVALID_EMAIL/.test(e.message)?"That email and password don't match an account."
  :/TOO_MANY/.test(e.message)?'Too many tries. Please wait a few minutes.'
  :/UNAUTHENTICATED|TOKEN/.test(e.message)?'Please sign in again.':'Something went wrong. Please try again.';
async function signIn(method,body){
  const s=await auth(method,{...body,returnSecureToken:true});
  const u=((await auth('lookup',{idToken:s.idToken})).users||[])[0]||{};
  token=s.idToken;
  $('who').textContent='Signed in as '+(u.email||u.displayName||'a player without an email');
  show('bye');says('We had so much fun with you!');
}
$('f').onsubmit=async(ev)=>{
  ev.preventDefault();$('next').disabled=true;msg();
  try{await signIn('signInWithPassword',{email:$('email').value.trim(),password:$('pw').value});$('pw').value=''}catch(e){msg(why(e))}
  $('next').disabled=false;
};
$('forgot').onclick=async()=>{
  const email=$('email').value.trim();
  if(!email)return msg('Type your email first.');
  try{await auth('sendOobCode',{requestType:'PASSWORD_RESET',email})}
  catch(e){if(!/EMAIL_NOT_FOUND/.test(e.message))return msg(why(e))}
  msg('If that email has an account, a link to set a new password is on its way.');
};
const sure=()=>$('sure').value.trim().toUpperCase()==='DELETE';
$('sure').oninput=()=>{$('go').disabled=!sure()};
$('why').onchange=(ev)=>says(SAYS[ev.target.value]);
$('keep').onclick=()=>{token=null;document.body.className='stay';show('stay');says("Yay! We're so happy!")};
$('g').onsubmit=async(ev)=>{
  ev.preventDefault();if(!sure()||!token)return;
  const picked=$('why').querySelector(':checked');
  $('go').disabled=$('keep').disabled=true;msg();says('Sniff...');$('go').textContent='Deleting\\u2026';
  try{
    await post(CALL,{data:{confirm:'DELETE',reason:picked&&picked.value}},token);
    token=null;document.body.className='bye';show('gone');says('Bye-bye! Take care!');
  }catch(e){
    $('go').disabled=$('keep').disabled=false;$('go').textContent='Delete';says("Hm, that didn't work.");
    if(/UNAUTHENTICATED/.test(e.message)){token=null;show('in')}
    msg(why(e));
  }
};
// back from Google
(async()=>{
  const h=new URLSearchParams(location.hash.slice(1)),t=h.get('t'),no=h.get('no');
  if(!t&&!no)return;
  history.replaceState(null,'',location.pathname+location.search);
  if(no)return msg(NO[no]||NO.failed);
  msg('Signing in\\u2026');
  try{await signIn('signInWithCustomToken',{token:t})}catch(e){msg(NO.failed)}
})();
</script></body></html>`;
  return { html, csp };
}

module.exports = { deletePage, NO };
