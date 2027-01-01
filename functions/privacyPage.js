// The privacy policy (exports.privacy; its address is Settings > Privacy policy in the Unity app, FirebaseConfig.PrivacyUrl,
// and goes in the Play Console: App content > Privacy policy). One page, readable signed out, nothing asked of any other
// site; it looks as deletePage.js does and uses its pictures.
//
// Every line says what the game does today. Keep it true: something new collected, or a new service, is written here
// first (what's kept: users/{uid} in index.js newProfile, reminders.js, purchases.js; the ads: Ui/AdHook.AudienceOf).
const fs = require('fs');
const path = require('path');

// Who is behind the game and where to write: both must be here before the game is on Google Play (privacyPage.test.js
// says so). Shown to everyone.
const OWNER = '';
const EMAIL = '';
const UPDATED = 'January 1, 2027';

const asset = (name, type) => `data:${type};base64,${fs.readFileSync(path.join(__dirname, 'deletePage', name)).toString('base64')}`;
const esc = (t) => t.replace(/&/g, '&amp;').replace(/</g, '&lt;').replace(/"/g, '&quot;');
const link = (href, label) => `<a href="${href}" target="_blank" rel="noopener">${label}</a>`;

function privacyPage({ deleteUrl, owner = OWNER, email = EMAIL }) {
  const us = owner ? `Squish Squad is made by ${esc(owner)}. ` : '';
  const write = email ? `Write to <a href="mailto:${esc(email)}">${esc(email)}</a>, or use` : 'Use';
  const parts = [
    ['What we keep', `<p>There is no sign-up: we don't ask for your name, email or a password. To save your game:</p><ul>
<li><b>A player number.</b> If your phone has Google Play Games, its player number too, so your game comes back on a new phone. We don't get your email from it.</li>
<li><b>Your birthday.</b> It tells us which ads are right for you, whether a parent has to say yes before you buy something, and when to give you a birthday present.</li>
<li><b>Your nickname</b> (please don't use your real name) <b>and your game:</b> squad, house, level, coins, gems, scores and settings.</li>
<li><b>Purchases:</b> the receipt number Google Play sends us. We never see your card.</li>
<li><b>Reminders,</b> if you allow notifications: a code for your phone, your time zone, and when you last played.</li>
<li><b>Feedback</b> you choose to send (from 13).</li></ul>
<p>If you signed up in an older version of the game, we also have the email you used.</p>`],
    ['What we never do', '<ul><li>We never sell your information for money.</li><li>We never ask for your location, contacts, photos or microphone.</li><li>Nobody else in the game can see your nickname or birthday.</li></ul>'],
    ['Ads', `<p>The game shows ads from Google AdMob. To show them, Google may use your phone's advertising ID, your internet address (which gives a rough area), and how you use the ads. ${link('https://policies.google.com/technologies/partner-sites', 'How Google uses this')}.</p><ul>
<li><b>Under 16, or if we don't know your age:</b> the ads are not based on you, and only ads fit for everyone are shown.</li>
<li><b>In places where the law asks for it,</b> like Europe and the UK, we ask you first. You can change your answer in Settings, under Ad choices.</li>
<li>You can reset or delete the advertising ID in your phone's own settings.</li></ul>`],
    ['Who helps us', `<p>We use these services. They get only what they need to do their part:</p><ul>
<li><b>Google Firebase:</b> saved games and reminders.</li><li><b>Google Play:</b> knowing your saved game on a new phone, and purchases.</li><li><b>Google AdMob:</b> ads.</li>
<li><b>Unity,</b> which the game is built with: basic facts about the phone, like its model and Android version.</li></ul>
<p>Their computers can be in other countries, including the United States. The ${link('https://policies.google.com/privacy', 'Google')} and ${link('https://unity.com/legal/game-player-and-app-user-privacy-policy', 'Unity')} privacy policies say more. We also share information if the law makes us.</p>`],
    ['How long we keep it', `<p>Until you delete it. You can do that any time in the game (Settings, Delete my game data) or ${deleteUrl ? link(deleteUrl, 'on this page') : 'on our web page'}. Your game and everything about you is then erased. We keep store receipts, without your name on them, for refunds and our books.</p>`],
    ['Children', "<p>Children can play. When the birthday says a player is under 16, we ask for a parent or guardian before anything is bought with real money. They fill in a short form, and we don't keep what they type.</p><p>When a player is under 13, also:</p><ul><li>their ads are the kind made for children, and never based on them;</li><li>they can't send us messages;</li><li>we keep only what the game needs to work: the list at the top.</li></ul><p>If you're a parent, you can see or delete your child's game data any time in the game, or write to us and we'll do it.</p>"],
    ['Your rights', '<p>You can ask to see your information, fix it, get a copy, or have it deleted. You can also say no to a use of it. If you live in Europe or the UK, we use it to run the game you asked for, to keep it safe, and, for ads based on you, only with your permission. You can also complain to the data protection office where you live.</p>'],
    ['Keeping it safe', '<p>Everything travels locked (encrypted) between your phone and our servers, and only you can open your saved game.</p>'],
    ['If this changes', "<p>We'll put the new policy on this page with a new date. If it's a big change, we'll tell you in the game.</p>"],
    ['Talk to us', `<p>${us}${write} Settings, Send feedback, in the game.</p>`],
  ];
  const csp = "default-src 'none'; img-src data:; font-src data:; style-src 'unsafe-inline'; base-uri 'none'; form-action 'none'; frame-ancestors 'none'";
  const html = `<!doctype html>
<html lang="en"><head><meta charset="utf-8"><meta name="viewport" content="width=device-width,initial-scale=1"><meta name="theme-color" content="#a5dc62"><title>Squish Squad privacy policy</title>
<style>
@font-face{font-family:Fredoka;font-weight:700;src:url(${asset('fredoka.woff2', 'font/woff2')}) format("woff2")}
@font-face{font-family:Nunito;font-weight:700;src:url(${asset('nunito.woff2', 'font/woff2')}) format("woff2")}
*{box-sizing:border-box}
body{margin:0;background:#a5dc62;color:#6b4426;font:700 17px/1.5 Nunito,sans-serif}
#sky{position:fixed;inset:0;z-index:-1;background:url(${asset('house.webp', 'image/webp')}) center/cover}
main{position:relative;max-width:760px;margin:150px auto 40px;background:linear-gradient(#fff,#fff6e6 420px);border:5px solid #dca86e;border-radius:28px;box-shadow:0 0 0 2px #6b4426,0 6px 0 2px #6b4426;padding:22px 32px 26px}
/* Mittens, waving's first frame, sitting on the card */
#cat{position:absolute;left:50%;bottom:100%;margin:0 0 -12px -62px;width:124px;height:161px;background:url(${asset('mittens.webp', 'image/webp')}) ${((10 / 13) * 100).toFixed(4)}% 0/1400% 100%}
h1{position:relative;width:max-content;max-width:100%;margin:0 auto;font:700 38px/1.15 Fredoka,sans-serif;text-align:center;color:#6b3f1d;-webkit-text-stroke:8px #6b3f1d;filter:drop-shadow(0 2px 0 #6b3f1d)}
h1::after{content:attr(data-t);content:attr(data-t)/"";position:absolute;inset:0;-webkit-text-stroke:0;color:transparent;background:linear-gradient(#fff3b8,#ffd34d 45%,#f5a01f);-webkit-background-clip:text;background-clip:text}
#date{margin:6px 0 14px;text-align:center;font-size:14px;color:#8a5c33}
#short{background:#dff3ff;border:2px solid #a5d3ee;border-radius:16px;padding:12px 18px;margin:0 0 6px}
h2{font:700 22px/1.2 Fredoka,sans-serif;margin:24px 0 6px;color:#6b3f1d}
p{margin:0 0 10px}ul{margin:0 0 10px;padding-left:22px}li{margin:5px 0}li::marker{color:#f0a01f}b{color:#4f2f14}
a{color:#7a3f9c}a:focus-visible{outline:3px solid #2b8fd6;outline-offset:2px}
@media(max-width:820px){main{margin:140px 12px 24px;padding:18px 20px 20px}h1{font-size:31px}}
@media(max-height:480px){#cat{width:86px;height:112px;margin-left:-43px;margin-bottom:-9px}main{margin-top:104px}}
</style></head><body><div id="sky"></div>
<main><div id="cat" role="img" aria-label="Mittens the cat"></div><h1 data-t="Privacy policy">Privacy policy</h1>
<p id="date">Squish Squad. Last changed ${UPDATED}.</p>
<p id="short"><b>In short:</b> we keep what the game needs to save your squad. The ads come from Google, and we ask first where the law says so. You can delete it all, any time.</p>
${parts.map(([h, body]) => `<section><h2>${h}</h2>${body}</section>`).join('\n')}
</main></body></html>`;
  return { html, csp };
}

module.exports = { privacyPage, OWNER, EMAIL };
