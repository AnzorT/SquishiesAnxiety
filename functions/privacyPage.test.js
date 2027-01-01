// The privacy policy's page, on its own (no emulators): node privacyPage.test.js
// `--release`: also that it names who makes the game and an email (Google Play asks for both).
const assert = require('assert');
const { privacyPage, OWNER, EMAIL } = require('./privacyPage');

const { html, csp } = privacyPage({ deleteUrl: 'https://example.com/del', owner: 'A & "B"', email: 'a@example.com' });
assert(csp.startsWith("default-src 'none'") && !csp.includes('script-src'), 'nothing runs, nothing is fetched');
assert(!/<script|src="http/.test(html), 'no scripts, no pictures from elsewhere');
assert(html.includes('made by A &amp; &quot;B&quot;') && html.includes('mailto:a@example.com') && html.includes('https://example.com/del'));
for (const w of ['AdMob', 'Firebase', 'Google Play', 'advertising ID', 'under Ad choices', 'under 13', 'Under 16', 'Delete my game data', 'birthday', 'no sign-up']) assert(html.includes(w), w);
assert(!/undefined|NaN|\[object/.test(html.replace(/base64,[^)]*/g, '')));
// (without them it still reads: the game's own Send feedback)
assert(privacyPage({ deleteUrl: 'https://example.com/del', owner: '', email: '' }).html.includes('Use Settings, Send feedback'));
if (process.argv.includes('--release')) assert(OWNER && EMAIL, 'OWNER and EMAIL in privacyPage.js are still empty');
else if (!OWNER || !EMAIL) console.log('note: OWNER and EMAIL in privacyPage.js are still empty (needed for Google Play)');
console.log('privacyPage: ok');
