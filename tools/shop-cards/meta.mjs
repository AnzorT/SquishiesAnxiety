// The .meta files of the Deals cards' pictures (tools/shop-cards/bake.cjs), for the ones that have none: the vault room's
// import settings (its own size, no mipmaps, ASTC 4x4 on Android, exact elsewhere: Editor/ProjectSetup.cs MenuArtImport)
// with a guid made from the picture's path.
//   node tools/shop-cards/meta.mjs
import fs from 'node:fs';
import path from 'node:path';
import crypto from 'node:crypto';
import { fileURLToPath } from 'node:url';
const RES = path.join(path.dirname(fileURLToPath(import.meta.url)), '../../unity/Assets/Resources');
const like = fs.readFileSync(path.join(RES, 'Chests/vault/jar.jpg.meta'), 'utf8');
const guid = (p) => crypto.createHash('md5').update('plushcrush/' + p).digest('hex');
let n = 0;
const write = (p, text) => { const f = path.join(RES, p + '.meta'); if (!fs.existsSync(f)) { fs.writeFileSync(f, text); n++; } };
for (const dir of ['Shop/deals', 'Chests/gemcard']) {
  write(dir, `fileFormatVersion: 2\nguid: ${guid(dir)}\nfolderAsset: yes\nDefaultImporter:\n  externalObjects: {}\n  userData: \n  assetBundleName: \n  assetBundleVariant: \n`);
  for (const f of fs.readdirSync(path.join(RES, dir))) if (f.endsWith('.png')) write(`${dir}/${f}`, like.replace(/^guid: .*/m, 'guid: ' + guid(`${dir}/${f}`)));
}
for (const f of ['Chests/vault/coins.jpg', 'Chests/vault/coins-vault.jpg']) write(f, like.replace(/^guid: .*/m, 'guid: ' + guid(f)));
for (const f of ['Shop/deals/heap.json', 'Chests/vault/coins-spots.json']) write(f, `fileFormatVersion: 2\nguid: ${guid(f)}\nTextScriptImporter:\n  externalObjects: {}\n  userData: \n  assetBundleName: \n  assetBundleVariant: \n`);
console.log(`${n} .meta files written`);
