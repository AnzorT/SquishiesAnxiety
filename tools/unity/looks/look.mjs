// The groups' looks: the main house, the Game Park and the island map in a group's own design, which a player who owns
// every character of the group can put on (Common/IslandLook.cs). The rooms, windows, door and tap areas stay where the
// game's own pictures have them; only the drawing changes.
//   base-scene.js   the menu's picture as the prototype drew it (squish-squad/main-menu-scene.js, from the repo's history)
//   common.js       the house, garden, trees and ground every look shares; fruit.js / pet.js: a look's own parts (K)
//   snack.js        Snack Shack (its own whole drawing: the first look)
//   The park is webgame/app/menu.js's parkArt with a look's parts put in (park.mjs).
import fs from 'node:fs'; import path from 'node:path'; import vm from 'node:vm'; import { fileURLToPath } from 'node:url';
import snackPark from './park-snack.mjs'; import lookPark from './park.mjs';
const HERE = path.dirname(fileURLToPath(import.meta.url)), REPO = path.resolve(HERE, '../../..'), read = f => fs.readFileSync(path.join(HERE, f), 'utf8');
export const LOOKS = ['snack', 'fruit', 'pet'];

export function load(look) {
  let s = read('base-scene.js');
  const rep = (a, b) => { if (!s.includes(a)) throw new Error('base-scene.js: no ' + a.slice(0, 60)); s = s.replace(a, () => b); };
  // as the app draws it (webgame/patches.mjs): no weather, no lock signs, the road to the park, no stone pad, no vignette (its own picture)
  rep('  function weather(st) {\n', '  function weather(st) {\n    return "";\n');
  rep('  function lockSign(x, y, lv, name, sc) {\n', '  function lockSign(x, y, lv, name, sc) {\n    return "";\n');
  rep('g += tree(92, 372, 1.55, st, 9, { fruit: true }) + tree(178, 330, 0.95, st, 10) + ', 'g += tree(178, 330, 0.95, st, 10) + tree(92, 372, 1.55, st, 9, { fruit: true }) + ');
  rep('g += bush(40, 420, 1.4, st, 21) + ', 'g += bush(40, 466, 1.4, st, 21) + ');
  rep("    g += '<ellipse cx=\"500\" cy=\"420\" rx=\"118\"", "    g += M.houseRoad(st, c0, c1, mix); if (0) g += '<ellipse cx=\"500\" cy=\"420\" rx=\"118\"");
  rep('<rect x="-60" y="-20" width="1120" height="500" fill="url(#mmVig)" pointer-events="none"/>', '');
  rep('    let g = defs + sky(st) + ground(st);', "    if (st.park) { const pg = (defs + M.parkArt(st, LP)).replace(/(id=\"|url\\(#)mm/g, '$1pk_'); return '<svg xmlns=\"http://www.w3.org/2000/svg\" viewBox=\"0 0 1000 460\" preserveAspectRatio=\"xMidYMax slice\" width=\"100%\" height=\"100%\" style=\"display:block\">' + pg + '</svg>'; }\n    let g = defs + sky(st) + ground(st);");
  const parts = !look ? 'const LP = { sky, ground, tree, bush, palm, weather, mix, rnd, SS };'
    : look === 'snack' ? read('snack.js') + '\nconst C = (x, y, r, f, ex) => \'<circle cx="\' + x + \'" cy="\' + y + \'" r="\' + r + \'" fill="\' + f + \'"\' + (ex || \'\') + \'/>\', A = 0, LN = 0;\nconst LP = { sky, ground, tree, bush, palm, weather, mix, rnd, SS, r1, pop, donut, cookie, sprinkle, SK, SPR, dimT, OL, plank, C, A, LN };'
    : read('common.js') + read(look + '.js') + '\nM.stone = K.stone;\nconst LP = { K, plank, sky, ground, tree, bush, palm, weather, mix, rnd, SS, r1, sprinkle, dimT, OL, C, E, A, LN, RR, O1, paw, attic, bone: typeof bone === "undefined" ? null : bone };';
  rep('  let UID = 0;', '  let UID = 0; const M = window.M;\n' + parts);
  if (look) rep('state, svg, mix };', 'state: o => ' + (look === 'snack' ? 'snackState' : 'lookState') + '(state(o)), svg, mix, p: LP };');
  let m = fs.readFileSync(path.join(REPO, 'webgame/app/menu.js'), 'utf8');
  m = m.slice(m.indexOf('  // ---------- 2. the Game Park'), m.indexOf('  // ---------- 3. PLAY'));
  if (look === 'snack') m = snackPark(m); else if (look) m = lookPark(m);
  const w = { M: {} }, c = vm.createContext({ window: w, Math, Date });
  vm.runInContext('(function(){const M=window.M, r1=x=>(Math.round(x*10)/10).toString(), clamp=(x,a,b)=>Math.max(a,Math.min(b,x));\n' + m + '})()', c);
  vm.runInContext(s, c);
  return Object.assign(w.MainMenuScene, { M: w.M });   // (M.doorLeaf, M.doorFront: the front door's parts, after an svg())
}

// a look is a prize: always at its best (the house's own run-down levels aren't in it); only the rooms still locked at a
// level stay boarded up. So its pictures differ only when a room opens, not at every level.
// (the levels the rooms open at: the app's own table, Screens/Common/Unlocks.cs `Rooms`; Soon: not out yet, boarded up at every level)
const SOON = 999, table = /Rooms = new Dictionary<string, int>\s*\{([^}]*)\}/.exec(fs.readFileSync(path.join(REPO, 'unity/Assets/Scripts/Screens/Common/Unlocks.cs'), 'utf8'))[1];
export const ROOM_LV = Object.fromEntries([...table.matchAll(/\["(\w+)"\] = (\w+)/g)].map(([, k, v]) => [k, v === 'Soon' ? SOON : +v]));
export const STEPS = [...new Set(Object.values(ROOM_LV))].filter((l) => l < SOON).sort((a, b) => a - b);
export function lookState(Sc, look, level, season) {
  const st = Sc.state({ level: look ? 30 : level, season });
  if (look) { st.open = {}; for (const k in ROOM_LV) st.open[k] = level >= ROOM_LV[k]; }
  return st;
}
