// Dance Machine's pictures for Unity (unity/Assets/Resources/Club/Machine), cut from the playable sketch itself
// (prototypes/dance-machine/demo.html in Chrome, its own drawing code): the club (the backdrop, 2x), the barrier in front
// of the crowd, the crowd as stills (each of the six in its four moods: dancing, cheering, "aww", FEVER, a few frames a
// beat, its glow sticks in its paws, 2x: "photos", as Drop the Beat's sketch has its crowd), the FEVER beams and flash, and
// the cabinet (CLB-051 "BEAT STEP", 3x) as a base with its lit parts apart: each pad panel lit, the marquee's bulbs lit in
// each of the four beats. art.json: each picture's box in the sketch's stage px (852 x 393; the cabinet's in its 1-player
// solo place), the crowd's frames per mood, the beams' places.
//   node tools/unity/club-machine-test/cut-art.mjs [playwright's node_modules] [--crowd]      (or PW=<it>; --crowd: the crowd only)
// 2026-12-11 (the owner's second round: one wide cabinet drawn in code, MachineArt.Cabinet): the game uses only the cabinet's
// mat, mat.png = cab.png's rows 772..1043 (the 3x picture, its full width); cab.png, bulbs-*.png and barrier.png were
// deleted from Resources after that cut (this script still makes them: crop mat.png from cab.png, then delete them). The
// CLUB GAMES card's poster moved to Resources/Posters/club-machine(-lock).png.bytes (PosterCard); this script's poster step is gone.
import fs from 'node:fs'; import path from 'node:path'; import crypto from 'node:crypto'; import { createRequire } from 'node:module'; import { fileURLToPath } from 'node:url';
const here = path.dirname(fileURLToPath(import.meta.url));
const repo = path.resolve(here, '../../..');
const pwArg = process.argv.slice(2).find(a => !a.startsWith('--'));
const req = createRequire(pwArg ? path.resolve(pwArg) + '/' : (process.env.PW ? path.resolve(process.env.PW) + '/' : import.meta.url));
const { chromium } = req('playwright');
const out = path.join(repo, 'unity/Assets/Resources/Club/Machine'); fs.mkdirSync(out, { recursive: true });
const url = 'file:///' + path.join(repo, 'prototypes/dance-machine/demo.html').replace(/\\/g, '/');
const crowdNew = process.argv.includes('--crowd-new');   // (2026-12-15) only the crowd members art.json doesn't have yet (the back row)
const crowdOnly = crowdNew || process.argv.includes('--crowd');   // only the crowd again (art.json's other entries kept)
const art = { note: 'Cut from prototypes/dance-machine/demo.html (the playable sketch) by tools/unity/club-machine-test/cut-art.mjs: boxes [x, y, w, h] in the sketch\'s stage px (852 x 393).', stage: [852, 393], pieces: {}, crowd: [], beams: [] };
const metaFor = f => { const m = f + '.meta'; if (!fs.existsSync(m)) fs.writeFileSync(m, 'fileFormatVersion: 2\nguid: ' + crypto.randomBytes(16).toString('hex') + '\n'); };
if (crowdOnly) { const old = JSON.parse(fs.readFileSync(path.join(out, 'art.json'), 'utf8')); Object.assign(art, old); if (!crowdNew) art.crowd = []; }
const save = (name, buf, box) => { const f = path.join(out, name + '.png'); fs.writeFileSync(f, buf); metaFor(f); if (box) art.pieces[name] = box.map(v => +(+v).toFixed(2)); };

const b = await chromium.launch({ args: ['--allow-file-access-from-files'] });
async function open(dsf, q = '') {
  const p = await b.newPage({ viewport: { width: 852, height: 393 }, deviceScaleFactor: dsf });
  await p.goto(url + q);
  await p.waitForFunction(() => window.READY, null, { timeout: 60000 });
  await p.evaluate(() => { window.FROZEN = true; document.getElementById('ov').style.display = 'none'; document.body.classList.add('sheet'); });
  return p;
}
// what's left shown: the stage's children that match `keep` (a function of the element), the stage see-through
const isolate = (p, keepJs) => p.evaluate((k) => {
  const keep = eval(k), st = document.getElementById('stage');
  st.style.background = 'transparent'; document.body.style.background = 'transparent'; document.documentElement.style.background = 'transparent';
  for (const e of st.children) e.style.visibility = keep(e) ? 'visible' : 'hidden';
}, keepJs);
// the box of the non-transparent pixels of a PNG (stage px), found in the page
async function alphaBox(p, buf, dsf, x0, y0) {
  return p.evaluate(async ([src, dsf, x0, y0]) => {
    const im = new Image(); im.src = src; await im.decode();
    const c = document.createElement('canvas'); c.width = im.width; c.height = im.height; const x = c.getContext('2d'); x.drawImage(im, 0, 0);
    const d = x.getImageData(0, 0, c.width, c.height).data; let a = 1e9, bb = 1e9, cc = -1, dd = -1;
    for (let j = 0; j < c.height; j++) for (let i = 0; i < c.width; i++) if (d[(j * c.width + i) * 4 + 3] > 3) { if (i < a) a = i; if (j < bb) bb = j; if (i > cc) cc = i; if (j > dd) dd = j; }
    return cc < 0 ? null : [x0 + a / dsf, y0 + bb / dsf, x0 + (cc + 1) / dsf, y0 + (dd + 1) / dsf];
  }, ['data:image/png;base64,' + buf.toString('base64'), dsf, x0, y0]);
}
const clip = (x, y, w, h) => ({ x, y, width: w, height: h });

{
  // ---- the club, the barrier, the beams, the flash (2x) ----------------------------------------------------------------
  if (!crowdOnly) {
    const p = await open(2);
    await isolate(p, 'e => e === document.getElementById("stage").children[0]');
    save('club', await p.screenshot({ clip: clip(0, 0, 852, 393) }), [0, 0, 852, 393]);
    await isolate(p, 'e => e.tagName === "svg" && e !== document.getElementById("stage").children[0] && /<rect x="0" y="312"/.test(e.innerHTML)');
    save('barrier', await p.screenshot({ clip: clip(0, 309, 852, 43), omitBackground: true }), [0, 309, 852, 43]);
    // the beams: each alone, at full strength, not swaying (the game sways and fades them: .55 in FEVER)
    const beams = await p.evaluate(() => [...document.querySelectorAll('.beam')].map(e => { e.style.position = "absolute"; e.style.animation = "none"; e.style.transition = 'none'; e.style.opacity = '1'; e.style.transform = 'none'; const r = e.getBoundingClientRect(); return [r.x, r.y, r.width, r.height]; }));
    await isolate(p, 'e => e.id === "beams"');
    for (let i = 0; i < beams.length; i++) {
      await p.evaluate(i => document.querySelectorAll('.beam').forEach((e, j) => e.style.visibility = j === i ? 'visible' : 'hidden'), i);
      const [x, y, w, h] = beams[i];
      save('beam-' + i, await p.screenshot({ clip: clip(x, Math.max(0, y), w, h + Math.min(0, y)), omitBackground: true }), [x, Math.max(0, y), w, h + Math.min(0, y)]);
      art.beams.push({ x, y, w, h, period: 0.75 + i * 0.08 });
    }
    await p.evaluate(() => { const f = document.getElementById('flash'); f.style.transition = 'none'; f.style.opacity = '1'; f.style.mixBlendMode = 'normal'; });
    await isolate(p, 'e => e.id === "flash"');
    save('flash', await p.screenshot({ clip: clip(0, 0, 852, 393), omitBackground: true }), [0, 0, 852, 393]);
    await p.close();
  }

  // ---- the crowd: each of the six alone, posed (crowdTick) in each mood, a few frames a beat ------------------------------
  {
    const p = await open(2);
    const MOODS = [{ name: 'dance', n: 8, beats: 2 }, { name: 'cheer', n: 4, beats: 1 }, { name: 'aww', n: 4, beats: 1 }, { name: 'fever', n: 8, beats: 2 }];
    const members = await p.evaluate(() => crowd.map(c => ({ key: c.key, x: c.x, y: c.y, k: c.k, ph: c.ph })));
    for (let ci = crowdNew ? art.crowd.length : 0; ci < members.length; ci++) {
      const m = members[ci];
      await isolate(p, `e => e === crowd[${ci}].d`);
      // (posed away from the stage's edges, which cut the page: the end members stand at 46 and 796, their sticks and
      // sides past 0 / 852 were cut off before 2026-12-11; still looking the same way, o.x < 426 or not; the box is put
      // back about the member's own x)
      const cx = Math.min(852 - 120, Math.max(120, m.x)), sh = cx - m.x;
      await p.evaluate(([ci, cx]) => { const o = crowd[ci]; o.x = cx; place(o, 0, 0); }, [ci, cx]);
      const shots = []; const X0 = cx - 105, Y0 = m.y - 190, W0 = 210, H0 = 210;
      for (let mi = 0; mi < MOODS.length; mi++) {
        const M = MOODS[mi];
        for (let f = 0; f < M.n; f++) {
          const beat = f * M.beats / M.n;
          await p.evaluate(([ci, mi, beat]) => {
            const now = performance.now(), o = crowd[ci];
            cheerUntil = mi === 1 ? now + 1e7 : 0; awwUntil = mi === 2 ? now + 1e7 : 0;
            // the beat with the member's own offset taken out (crowdTick adds ph * .37): frame f is that beat for every member
            const b = beat - o.ph * .37;
            for (let i = 0; i < 24; i++) { o.I.blinkAt = 1e15; o.I.blinkT = -1e9; o.I.dbl = false; crowdTick(now, b, mi === 3, true); }
          }, [ci, mi, beat]);
          await p.waitForTimeout(30);
          const buf = await p.screenshot({ clip: clip(X0, Y0, W0, H0), omitBackground: true });
          shots.push({ name: `crowd-${m.key}-${M.name}-${f}`, buf, box: await alphaBox(p, buf, 2, X0, Y0) });
        }
      }
      // one box for all of a member's frames (so they line up), its own pixels only
      let u = [1e9, 1e9, -1e9, -1e9]; for (const s of shots) if (s.box) u = [Math.min(u[0], s.box[0]), Math.min(u[1], s.box[1]), Math.max(u[2], s.box[2]), Math.max(u[3], s.box[3])];
      u = [Math.max(0, Math.floor(u[0] * 2) / 2), Math.max(0, Math.floor(u[1] * 2) / 2), Math.min(852, Math.ceil(u[2] * 2) / 2), Math.min(393, Math.ceil(u[3] * 2) / 2)];   // (inside the stage: the page cuts there)
      const box = [u[0], u[1], u[2] - u[0], u[3] - u[1]];
      const saved = [+(u[0] - sh).toFixed(2), u[1], u[2] - u[0], u[3] - u[1]];
      // (cut again to that box: the same frames)
      for (const s of shots) {
        const [mood, f] = s.name.split('-').slice(-2), mi = MOODS.findIndex(q => q.name === mood), M = MOODS[mi];
        await p.evaluate(([ci, mi, beat]) => { const now = performance.now(), o = crowd[ci]; cheerUntil = mi === 1 ? now + 1e7 : 0; awwUntil = mi === 2 ? now + 1e7 : 0; const b = beat - o.ph * .37;
          for (let i = 0; i < 24; i++) { o.I.blinkAt = 1e15; o.I.blinkT = -1e9; o.I.dbl = false; crowdTick(now, b, mi === 3, true); } }, [ci, mi, +f * M.beats / M.n]);
        await p.waitForTimeout(30);
        save(s.name, await p.screenshot({ clip: clip(...box), omitBackground: true }));
      }
      art.crowd.push({ key: m.key, x: m.x, y: m.y, k: m.k, ph: m.ph, box: saved, moods: MOODS.map(q => ({ name: q.name, n: q.n, beats: q.beats })) });
    }
    await p.close();
  }

  // ---- the cabinet (3x): the base (pads dark, bulbs dim), each pad panel lit, the bulbs of each beat lit --------------------
  if (!crowdOnly) {
    const p = await open(3);
    const scr = await p.evaluate(() => { const q = CABS[0].cv.getBoundingClientRect(); return [q.x, q.y, q.width, q.height]; });
    await p.evaluate(() => { CABS[0].cv.style.display = 'none'; CABS[0].wrap.style.transition = 'none'; CABS[0].cab.style.transform = 'none'; });
    await isolate(p, 'e => e === CABS[0].wrap');
    const geo = await p.evaluate(() => {
      const R = e => { const q = e.getBoundingClientRect(); return [q.x, q.y, q.width, q.height]; }, c = CABS[0];
      const u = (rs) => { let a = [1e9, 1e9, -1e9, -1e9]; for (const r of rs) a = [Math.min(a[0], r[0]), Math.min(a[1], r[1]), Math.max(a[2], r[0] + r[2]), Math.max(a[3], r[1] + r[3])]; return a; };
      const svg = c.cab.querySelector('svg'), bb = svg.getBoundingClientRect();
      return { wrap: R(c.wrap), svg: [bb.x, bb.y, bb.width, bb.height], scr: R(c.cv), panels: c.panel.map(q => u([R(q.r), R(q.p)])), bulbs: u(c.bulbs.map(R)) };
    });
    const dark = () => p.evaluate(() => { for (const q of CABS[0].panel) { q.r.setAttribute('opacity', '0.22'); q.p.setAttribute('opacity', '0.30'); } CABS[0].bulbs.forEach(b => b.setAttribute('opacity', '0.28')); });
    await dark();
    const [wx, wy, ww, wh] = geo.wrap;
    const cabBuf = await p.screenshot({ clip: clip(wx, wy, ww, wh), omitBackground: true });
    const cb = await alphaBox(p, cabBuf, 3, wx, wy);
    const cbox = [Math.floor(cb[0] * 3) / 3, Math.floor(cb[1] * 3) / 3, 0, 0]; cbox[2] = Math.ceil((cb[2] - cbox[0]) * 3) / 3; cbox[3] = Math.ceil((cb[3] - cbox[1]) * 3) / 3;
    save('cab', await p.screenshot({ clip: clip(...cbox), omitBackground: true }), cbox);
    for (let d = 0; d < 4; d++) {
      await dark();
      await p.evaluate(d => { const q = CABS[0].panel[d]; q.r.setAttribute('opacity', '0.97'); q.p.setAttribute('opacity', '1.00'); }, d);
      const r = geo.panels[d], box = [Math.floor(r[0] * 3 - 3) / 3, Math.floor(r[1] * 3 - 3) / 3, 0, 0]; box[2] = Math.ceil((r[2] - box[0]) * 3 + 3) / 3; box[3] = Math.ceil((r[3] - box[1]) * 3 + 3) / 3;
      save('pad-' + d, await p.screenshot({ clip: clip(...box), omitBackground: true }), box);
    }
    for (let ph = 0; ph < 4; ph++) {
      await dark();
      await p.evaluate(ph => CABS[0].bulbs.forEach((b, i) => b.setAttribute('opacity', (i & 3) === ph ? '1' : '0.28')), ph);
      const r = geo.bulbs, box = [Math.floor(r[0] * 3 - 3) / 3, Math.floor(r[1] * 3 - 3) / 3, 0, 0]; box[2] = Math.ceil((r[2] - box[0]) * 3 + 3) / 3; box[3] = Math.ceil((r[3] - box[1]) * 3 + 3) / 3;
      save('bulbs-' + ph, await p.screenshot({ clip: clip(...box), omitBackground: true }), box);
    }
    art.cabinet = { wrap: geo.wrap, screen: scr };
    await p.close();
  }
  const meta = path.join(out, 'art.json');
  fs.writeFileSync(meta, JSON.stringify(art, null, 1)); metaFor(meta);
}

await b.close();
console.log('cut into', out, Object.keys(art.pieces).length, 'pieces,', art.crowd.length, 'crowd members');
