// The free recordings the game's sounds are cut from (tools/sound-gen/game.mjs). All of them are CC0 1.0 (public domain:
// free in a paid game, no credit needed). They come from npm packages and aren't kept in the repo:
//   node tools/sound-gen/sources.mjs <dir>      downloads and unpacks them there (~150 MB unpacked)
// get('oga/splash-1') then gives a recording's samples (mono, 44.1 kHz) from $SOUND_SOURCES or <dir>.
import fs from 'node:fs';
import path from 'node:path';
import { execFileSync } from 'node:child_process';
import { fileURLToPath } from 'node:url';

export const PACKAGES = {
  'game-sound-effects@0.2.6': 'Kenney (kenney.nl), OpenGameArt authors, Freesound authors (the clips FSD50K marks CC0); CC0 1.0',
  '@fastmotion/sfx@0.7.0': 'SFX Kit by Wyzowl; CC0 1.0',
  'media-cut-workbench-sounds-sfx@0.1.0': 'Ben Burnes, The Motion Monkey, Kenney; CC0 1.0',
  'com.mavrodiev.asset-library@1.4.0': 'Freesound recordings, each listed CC0 1.0 in its "Third Party Notices.md"',
};
const G = 'game-sound-effects/public/sounds/';
const DIRS = {
  oga: G + 'opengameart/*.mp3', fs: G + 'freesound/*.mp3', rpg: G + 'rpg-audio/*.mp3', imp: G + 'impact-sounds/*.mp3', int: G + 'interface-sounds/*.mp3',
  jin: G + 'music-jingles/*.mp3', cas: G + 'casino-audio/*.mp3', sci: G + 'sci-fi-sounds/*.mp3', ui: G + 'ui-audio/*.mp3',
  mc: 'media-cut-workbench-sounds-sfx/audio/*.wav',
  mav: 'com.mavrodiev.asset-library/Sounds/*.ogg',
};
const WHO = {
  oga: 'an OpenGameArt author (game-sound-effects)', fs: 'a Freesound author, through FSD50K (game-sound-effects)', rpg: 'Kenney, RPG Audio', imp: 'Kenney, Impact Sounds',
  int: 'Kenney, Interface Sounds', jin: 'Kenney, Music Jingles', cas: 'Kenney, Casino Audio', sci: 'Kenney, Sci-fi Sounds', ui: 'Kenney, UI Audio',
  mc: 'media-cut-workbench-sounds-sfx (its sounds.json names each author)', mav: 'com.mavrodiev.asset-library (its Third Party Notices.md names each author)', kit: 'SFX Kit by Wyzowl',
};
/** "oga/splash-1" -> who made it. */
export const who = (id) => WHO[id.split('/')[0]];

let root = process.env.SOUND_SOURCES;
export const setRoot = (d) => { root = d; };
let kit = null;
function fileOf(id) {
  const i = id.indexOf('/'), k = id.slice(0, i), n = id.slice(i + 1);
  if (k === 'kit') {
    if (!kit) { const j = JSON.parse(fs.readFileSync(path.join(root, '@fastmotion/sfx/sounds.json'), 'utf8')); kit = Object.fromEntries((j.sounds ?? j).map((s) => [s.id, s.file])); }
    return path.join(root, '@fastmotion/sfx', kit[n]);
  }
  if (k === 'mc') { const d = path.join(root, 'media-cut-workbench-sounds-sfx/audio'); return path.join(d, fs.readdirSync(d).find((f) => f.startsWith(n + '-'))); }
  return path.join(root, DIRS[k].replace('*', n));
}
const cache = new Map();
/** The recordings used since the last call of used(). */
let log = new Set();
export const used = () => { const l = [...log]; log = new Set(); return l; };
export function get(id) {
  log.add(id);
  if (!cache.has(id)) {
    const b = execFileSync('ffmpeg', ['-v', 'error', '-i', fileOf(id), '-ac', '1', '-ar', '44100', '-f', 'f32le', '-'], { maxBuffer: 1 << 28 });
    cache.set(id, new Float32Array(b.buffer.slice(b.byteOffset, b.byteOffset + b.length)));
  }
  return cache.get(id).slice();
}

if (process.argv[1] === fileURLToPath(import.meta.url)) {
  const dir = path.resolve(process.argv[2] ?? '.sound-sources');
  for (const p of Object.keys(PACKAGES)) {
    const at = p.lastIndexOf('@'), name = p.slice(0, at), to = path.join(dir, name);
    if (fs.existsSync(to)) continue;
    const { dist } = await (await fetch(`https://registry.npmjs.org/${name}/${p.slice(at + 1)}`)).json();
    fs.mkdirSync(to, { recursive: true });
    const tgz = to + '.tgz';
    fs.writeFileSync(tgz, Buffer.from(await (await fetch(dist.tarball)).arrayBuffer()));
    execFileSync('tar', ['xzf', tgz, '-C', to, '--strip-components=1']);
    fs.rmSync(tgz);
    console.log(p, '->', to);
  }
}
