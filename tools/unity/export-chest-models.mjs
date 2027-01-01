// Only Resources/Chests/models.json (Chest Smash v2's chest models), the same way tools/unity/export-shop.mjs builds it,
// without the rest of that script (its pictures go through Pillow and its page needs Expo web): for a change to the
// chest models' code (android/app/src/main/assets/chest/chest-*.js) alone.
//   node tools/unity/export-chest-models.mjs
// An unchanged chest-*.js gives the committed models.json byte for byte (checked 2026-12-08).
import fs from 'node:fs';
import path from 'node:path';
import vm from 'node:vm';
import { fileURLToPath } from 'node:url';

const ROOT = path.resolve(path.dirname(fileURLToPath(import.meta.url)), '..', '..');
const CHESTS = path.join(ROOT, 'unity', 'Assets', 'Resources', 'Chests');
const CHEST_DIR = path.join(ROOT, 'android', 'app', 'src', 'main', 'assets', 'chest');
// (keep in step with export-shop.mjs's SCRIPTS)
export const SCRIPTS = ['chest-models.js', 'chest-fruit.js', 'chest-ocean.js', 'chest-pet.js', 'chest-kit.js', 'chest-forest.js', 'chest-sky.js', 'chest-dream.js', 'chest-bakery.js', 'chest-heroes.js', 'chest-elemental.js', 'chest-spooky.js', 'chest-jar.js', 'chest-gems.js', 'chest-coins.js'];

const ctx = { console, Math: Object.create(Math), performance: { now: () => 0 } };
ctx.window = ctx;
// (the models don't roll anything while they're built: fin()'s `peeks` do, and Unity rolls those itself)
let rolls = 0;
ctx.Math.random = () => (rolls++, 0.5);
vm.createContext(ctx);
for (const f of SCRIPTS) vm.runInContext(fs.readFileSync(path.join(CHEST_DIR, f), 'utf8'), ctx, { filename: f });
const CM = ctx.ChestModels;
const shape = (s) => {
  const o = {};
  for (const k of ['d', 'clip', 'f', 's', 'w', 'a', 'op', 'g', 'gb', 'txt', 'x', 'y', 'font', 'rot', 'img', 'sz']) if (s[k] !== undefined) o[k] = s[k];
  if (o.d) o.d = CM.H.P_(o.d);
  if (o.clip) o.clip = CM.H.P_(o.clip);
  return o;
};
const models = {};
for (const g of CM.groups) {
  models[g] = [];
  for (let t = 0; t < 5; t++) {
    rolls = 0;
    const m = CM.model(g, t);
    const peekRolls = rolls;
    models[g].push({
      name: m.name, mat: m.mat, hp: m.hp, W: m.W, H: m.H, ko: m.ko, pieN: m.pieN, ring: m.ring, rows: m.rows, loot: m.loot,
      hull: CM.H.P_(m.hull), rolls: peekRolls,
      parts: m.parts.map((p) => {
        const o = { id: p.id, sh: p.sh.map(shape) };
        for (const k of ['launch', 'launchV', 'tear', 'hang', 'loose', 'hmax', 'hdir', 'spin', 'door', 'own']) if (p[k] !== undefined) o[k] = p[k];
        if (p.scar) o.scar = p.scar.map(shape);
        return o;
      }),
    });
  }
}
// (numbers to 1/1000 of a unit: the chests are ~300 units across)
const r3 = (k, v) => (typeof v === 'number' && !Number.isInteger(v) ? Math.round(v * 1000) / 1000 : v);
const out = process.argv[2] || path.join(CHESTS, 'models.json');
fs.writeFileSync(out, JSON.stringify({ groups: CM.groups, mat: CM.MAT, crack: CM.CRACK, tier: CM.TIER, models }, r3));
console.log(`${path.basename(out)}: ${CM.groups.length} groups x 5, ${(fs.statSync(out).size / 1e6).toFixed(2)} MB`);
