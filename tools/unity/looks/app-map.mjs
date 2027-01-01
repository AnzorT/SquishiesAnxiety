// the app's own island map, level 30, in the three weathers (house-test `mapsvg`; made once a run)
import fs from 'node:fs'; import os from 'node:os'; import path from 'node:path'; import { execFileSync } from 'node:child_process'; import { fileURLToPath } from 'node:url';
const REPO = path.resolve(path.dirname(fileURLToPath(import.meta.url)), '../../..'); let got = null;
export function appMaps() {
  if (got) return got; got = {}; const d = fs.mkdtempSync(path.join(os.tmpdir(), 'looks-'));
  for (const s of ['sunny', 'rainy', 'snowy']) { const f = path.join(d, s + '.svg'); execFileSync('dotnet', ['run', '--no-build', '-c', 'Release', '--project', path.join(REPO, 'tools/unity/house-test'), '--', 'mapsvg', '30', s, f], { stdio: ['ignore', 'ignore', 'inherit'] }); got[s] = fs.readFileSync(f, 'utf8'); }
  return got;
}
