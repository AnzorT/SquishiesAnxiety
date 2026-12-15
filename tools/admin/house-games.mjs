// Shows or changes Firestore config/hiddenGames: which games each room of the house hides (the Unity app,
// unity/Assets/Scripts/House/HouseGames.cs). One switch per game, per room, named by the game (2026-12-08, the user:
// "give them their full names"; the app reads a short id such as hoop too); true = hidden:
//   { backyard: { "Hoop Shot": false, "Bounce Dunk": false, "Hoop Climb": false, "Penalty Kick": false, "Hopscotch": false,
//                 "Bounce Up": false, "Slide & Splash": false, "Cornhole": false, "Ping-Pong": false },
//     kitchen:  { "Feed Squad": false },
//     bedroom:  { "Shh! Sleepover": false },
//     dance:    { "Drop the Beat": false, "Dance Machine": false, "Air Hockey": false, "Pinball": false } }
// The Firebase console can flip them too. The app reads the doc when its menu opens (signed in) and keeps the last one
// read on the phone, so a change shows the next time the app starts: no app update, no deploy.
// Hidden: the backyard game's card is off the Yard Games page (and its toy off the Backyard catalog once every game
// that toy opens is hidden; all nine hidden: no YARD GAMES button); the kitchen's FEED SQUAD button goes; the bedroom's
// BEDROOM GAMES button goes; the Dance Club's game is off CLUB GAMES, Dance Machine's / Air Hockey's / Pinball's machine
// off its catalog's Games tab (the three hidden: no Games tab; all four: no CLUB GAMES button).
//
//   GOOGLE_APPLICATION_CREDENTIALS=<key.json> node tools/admin/house-games.mjs                          (shows it)
//   GOOGLE_APPLICATION_CREDENTIALS=<key.json> node tools/admin/house-games.mjs --seed                   (writes every
//                                     switch by its game's name, as things are now: the doc to edit; short keys go)
//   GOOGLE_APPLICATION_CREDENTIALS=<key.json> node tools/admin/house-games.mjs --hide backyard:dunk backyard:climb
//   GOOGLE_APPLICATION_CREDENTIALS=<key.json> node tools/admin/house-games.mjs --show kitchen:feed
import { createRequire } from 'node:module';
import path from 'node:path';
import { fileURLToPath } from 'node:url';

const ROOT = path.resolve(path.dirname(fileURLToPath(import.meta.url)), '../..');
const require = createRequire(path.join(ROOT, 'functions', 'package.json'));
const { initializeApp, applicationDefault } = require('firebase-admin/app');
const { getFirestore } = require('firebase-admin/firestore');

// HouseGames.Rooms and the games' names (HouseYard.Names)
const ROOMS = {
  backyard: { hoop: 'Hoop Shot', dunk: 'Bounce Dunk', climb: 'Hoop Climb', soccer: 'Penalty Kick', hop: 'Hopscotch', tramp: 'Bounce Up', slide: 'Slide & Splash', corn: 'Cornhole', pong: 'Ping-Pong' },
  kitchen: { feed: 'Feed Squad' },
  bedroom: { sleepover: 'Shh! Sleepover' },
  dance: { beat: 'Drop the Beat', machine: 'Dance Machine', hockey: 'Air Hockey', pinball: 'Pinball' },
};

if (!process.env.GOOGLE_APPLICATION_CREDENTIALS) {
  console.error('Set GOOGLE_APPLICATION_CREDENTIALS to the service-account key.');
  process.exit(1);
}
const [flag, ...pairs] = process.argv.slice(2);
if (flag && !['--seed', '--hide', '--show'].includes(flag)) {
  console.error('Use --seed, or --hide / --show then room:game pairs (backyard:dunk kitchen:feed).');
  process.exit(1);
}
const bad = pairs.filter((p) => { const [r, g] = p.split(':'); return !ROOMS[r] || !ROOMS[r][g]; });   // (room:id, e.g. backyard:dunk)
if (bad.length || ((flag === '--hide' || flag === '--show') && !pairs.length)) {
  console.error(`Not a room:game: ${bad.join(', ') || '(none given)'}. Rooms and games: ${Object.entries(ROOMS).map(([r, g]) => `${r}: ${Object.keys(g).join(' ')}`).join('; ')}`);
  process.exit(1);
}

const db = getFirestore(initializeApp({ credential: applicationDefault(), projectId: 'squishy-app-61445' }));
const ref = db.collection('config').doc('hiddenGames');
const snap = await ref.get();
const cfg = snap.exists ? snap.data() : {};
// every switch by id: the doc's own (under the game's name or its short id; true / false), else false (shown)
const on = (r, g) => !!(cfg[r] && typeof cfg[r] === 'object' && (cfg[r][ROOMS[r][g]] === true || cfg[r][g] === true));
const doc = Object.fromEntries(Object.entries(ROOMS).map(([r, games]) => [r, Object.fromEntries(Object.keys(games).map((g) => [g, on(r, g)]))]));
if (flag) {
  for (const p of pairs) { const [r, g] = p.split(':'); doc[r][g] = flag === '--hide'; }
  // written by the games' names, each room's map whole (a short key left from before goes)
  const named = Object.fromEntries(Object.entries(ROOMS).map(([r, games]) => [r, Object.fromEntries(Object.entries(games).map(([g, name]) => [name, doc[r][g]]))]));
  if (snap.exists) await ref.update(named); else await ref.set(named);
  console.log('config/hiddenGames written');
}
for (const [r, games] of Object.entries(ROOMS)) {
  const hidden = Object.keys(games).filter((g) => doc[r][g]);
  console.log(`${r}: ${hidden.length ? 'hidden ' + hidden.map((g) => `${games[g]} (${g})`).join(', ') : 'all shown'}`);
}
if (!snap.exists && !flag) console.log('(config/hiddenGames does not exist yet: every game is shown. --seed writes it with every switch off)');
