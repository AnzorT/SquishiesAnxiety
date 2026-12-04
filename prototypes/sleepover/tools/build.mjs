// Packs src/ and the game's own rigs, fonts and room picture into one page that opens anywhere: ../index.html
//   node tools/build.mjs      (the rigs come from the local web build, webgame/test/out/unity-house)
import fs from 'node:fs';
import path from 'node:path';
import { fileURLToPath } from 'node:url';
const HERE = path.dirname(fileURLToPath(import.meta.url)), P = path.resolve(HERE, '..'), REPO = path.resolve(P, '../..'), RIG = path.join(REPO, 'webgame/test/out/unity-house');
const rd = f => fs.readFileSync(f, 'utf8'), b64 = f => fs.readFileSync(f).toString('base64'), esc = s => s.replace(/<\/script/gi, '<\\/script');
const FONT = path.join(REPO, 'android/app/src/main/assets/chest/fonts');
// Bao's rig reads its drawing with fetch(): it's in the page
const bao = rd(path.join(RIG, 'export/tripo/bao/bao-front.svg'));
const shim = `window.fetch=u=>/bao-front\\.svg/.test(String(u))?Promise.resolve({ok:true,status:200,text:()=>Promise.resolve(${JSON.stringify(bao)})}):Promise.reject(new TypeError('no network'));`;
const rigs = ['<script>' + esc(shim) + '</script>'].concat(['rive-rig.js', 'rive-generic.js', 'pet-defs.js', 'pet2-defs.js', 'mittens-moves.js'].map(f => '<script>' + esc(rd(path.join(RIG, f))) + '</script>')).join('\n');
const map = { FREDOKA: 'data:font/ttf;base64,' + b64(path.join(FONT, 'Fredoka_700Bold.ttf')), NUNITO: 'data:font/ttf;base64,' + b64(path.join(FONT, 'Nunito_800ExtraBold.ttf')), RIGS: rigs, ENGINE: esc(rd(path.join(P, 'src/engine.js'))), BG: 'data:image/jpeg;base64,' + b64(path.join(P, 'src/room.jpg')), VIEW: esc(rd(path.join(P, 'src/view.js')).split('%%SQUAD%%').join(rd(path.join(P, 'src/squad.js')))) };
let html = rd(path.join(P, 'src/page.html')); for (const k in map) html = html.split('%%' + k + '%%').join(map[k]);
fs.writeFileSync(path.join(P, 'index.html'), html);
console.log('index.html', (html.length / 1048576).toFixed(2) + ' MB');
