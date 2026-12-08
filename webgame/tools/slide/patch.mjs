// Slide & Splash, the user's version (2026-12, worked out in a play-test copy): laid over the designer's yg-slide.js
// (yard-mini-games.zip, app/yg-slide.js, sha256 ccaf9abd99ea716e3c0eba9823de0680973860f1257eb99da7dca18483c62fcc).
// The result is webgame/app/yg-slide.js, which the build takes in place of the zip's. Run it again on a new designer drop:
//   node webgame/tools/slide/patch.mjs webgame/.cache/yard-mini-games-*/yard-mini-games/app/yg-slide.js webgame/app/yg-slide.js
// Every edit must match exactly once, so a changed original stops it with the line that no longer fits.
import fs from 'node:fs';
const [from, to] = process.argv.slice(2);
let t = fs.readFileSync(from, 'utf8');
const rep = (a, b) => { const n = t.split(a).length - 1; if (n !== 1) throw new Error('found ' + n + 'x: ' + a.slice(0, 80)); t = t.replace(a, () => b); };

// ---- 3 lanes on a wider chute ----
rep('HW = 52;', 'HW = 80;');
rep('const KV = 4, VB = 37, VMAX = 125, DEC = 0.1, LMAX = 0.58,', 'let VB = 40; const LANES = [-0.667, 0, 0.667]; const KV = 7, VMAX = 135, DEC = 5, LMAX = 0.667,');
// things sized to one lane
rep('rock: { hs: 18, hw: 0.34,', 'rock: { hs: 18, hw: 0.3,');
rep('hay: { hs: 20, hw: 0.38,', 'hay: { hs: 20, hw: 0.3,');
rep('log: { hs: 12, hw: 0.75,', 'log: { hs: 12, hw: 0.95,');
rep('sand: { hs: 18, hw: 0.32,', 'sand: { hs: 18, hw: 0.3,');
rep('leaves: { hs: 20, hw: 0.34,', 'leaves: { hs: 20, hw: 0.3,');
rep('mud: { hs: 50, hw: 0.44,', 'mud: { hs: 50, hw: 0.3,');
rep('slick: { hs: 50, hw: 0.42,', 'slick: { hs: 50, hw: 0.3,');
rep('gold: { hs: 30, hw: 0.4,', 'gold: { hs: 30, hw: 0.3,');
rep('const a = G3(0, -38, 9), b = G3(0, 38, 9);', 'const a = G3(0, -HW * 0.95, 9), b = G3(0, HW * 0.95, 9);');
// the rows use the 3 lanes
rep('LN = [-0.5, 0.5];', 'LN = LANES;');
rep('A = LN[R() < 0.5 ? 0 : 1], B = -A,', 'ai = Math.floor(R() * 3), A = LN[ai], B = LN[(ai + 1 + Math.floor(R() * 2)) % 3],');
// the lanes painted on the chute: white dashed dividers + chevrons down each lane (they also show the speed)
rep("        // ripples every 50 + a seam every 150: what you see rush past\n",
  "        for (const lb of [-1 / 3, 1 / 3]) for (let s = Math.floor(a / 70) * 70; s < b; s += 70) { const x0 = Math.max(s, a), x1 = Math.min(s + 42, b); if (x1 > x0) d += '<path d=\"' + quad(x0, x1, lb - 0.04, lb + 0.04, SH) + '\" fill=\"#ffffff\"/>'; }\n"
  + "        for (const lc of LANES) for (let s = Math.ceil(a / 210) * 210 + 100; s + 30 < b; s += 210) d += '<path d=\"' + poly([Wp(s, lc - 0.22, SH), Wp(s + 22, lc, SH), Wp(s, lc + 0.22, SH), Wp(s - 12, lc + 0.22, SH), Wp(s + 10, lc, SH), Wp(s - 12, lc - 0.22, SH)]) + '\" fill=\"#ffffff\" opacity=\"0.55\"/>';\n"
  + "        // ripples every 50 + a seam every 150: what you see rush past\n");
rep("opacity=\"' + (seam ? 0.6 : 0.35) + '\"", "opacity=\"' + (seam ? 0.75 : 0.45) + '\"");
// the lane you're in (or going to) lit up ahead of you
rep("const meSh = S('ellipse',",
  "const laneHi = S('g', {}, wB); wB.insertBefore(laneHi, gDecal); { const w = 0.3 * HW; laneHi.innerHTML = [[-30, 110, 0.34], [110, 230, 0.2], [230, 360, 0.09]].map(([a, b, o]) => '<path d=\"' + poly([G3(a, -w), G3(b, -w), G3(b, w), G3(a, w)]) + '\" fill=\"#ffffff\" opacity=\"' + o + '\"/>').join(''); }\n      const meSh = S('ellipse',");
rep("meSh.setAttribute('transform', 'translate(' + P2(gp) + ') rotate(' + EL.rot + ')');",
  "meSh.setAttribute('transform', 'translate(' + P2(gp) + ') rotate(' + EL.rot + ')'); laneHi.setAttribute('transform', 'translate(' + P2(Wp(st.s, LANES[st.lane], SH)) + ')'); laneHi.style.display = st.phase === 'ride' || st.phase === 'ramp' ? '' : 'none';");
// steering: a swipe / an arrow key moves you one lane, quickly
rep('function reset() {', 'function lane(d) { st.lane = cl(st.lane + d, 0, 2); st.tgt = LANES[st.lane]; }\n      function reset() {');
rep("Object.assign(st, { phase: 'ready', s: ST0, l: 0, tgt: 0,", "Object.assign(st, { lane: 1, phase: 'ready', s: ST0, l: 0, tgt: 0,");
rep('move(p) { if (!drag) return; st.tgt = cl(drag.l + ((p.x - drag.x) - (p.y - drag.y)) * 0.011, -LMAX, LMAX); }',
  'move(p) { if (!drag) return; const d = (p.x - drag.x) - (p.y - drag.y); if (Math.abs(d) > 26) { lane(d > 0 ? 1 : -1); drag.x = p.x; drag.y = p.y; } }');
rep('st.key = dn ? d : (st.key === d ? 0 : st.key); return true;', 'if (dn) lane(d); return true;');
rep('const ls = (st.stun > 0 ? 1.3 : 3.2) * L.steer', 'const ls = (st.stun > 0 ? 3 : 7) * L.steer');
rep('for (let c = -LMAX; c <= LMAX + 1e-6; c += 0.11) {', 'for (const c of LANES) {');
rep('st.tgt = Math.random() < sk ? best : cl(st.tgt + (Math.random() - 0.5) * 0.5, -LMAX, LMAX); }', 'if (Math.random() < sk) { st.tgt = best; st.lane = LANES.indexOf(best); } }');
rep("'Drag up / down to switch sides'", "'Swipe up / down to change lanes'");

// ---- speed: faster on screen, a base speed that rises down the hill, boosts that are big and wear off ----
rep('if (st.bot) botSteer(t);', 'VB = 40 + 32 * cl(st.s / LEN, 0, 1); if (st.bot) botSteer(t);');
rep("(q.k === 'gold' ? 13 : 8) * L.boost * (1 - st.v / 160)", "(q.k === 'gold' ? 26 : 15) * L.boost * (1 - st.v / 240)");
rep('st.z = lerp(st.z, Z0 * (1 + 0.07 * st.punch), 1 - Math.exp(-dt * 6));', 'st.z = lerp(st.z, Z0 * (1 - 0.16 * cl((st.v - 40) / 70, 0, 1)) * (1 + 0.07 * st.punch), 1 - Math.exp(-dt * 6));');
rep('sk = go ? cl((v - 42) / 55, 0, 1) : 0', 'sk = go ? cl((v - 30) / 50, 0, 1) : 0');

// ---- the view: the run flatter across the wide screen (see further ahead), the lanes stacked more clearly ----
rep('FA = rad(32), LA = rad(-24)', 'FA = rad(22), LA = rad(-40)');
rep('const C0 = [186, 142], C1 = [150, 128], Z0 = 1.08;', 'const C0 = [170, 158], C1 = [150, 150], Z0 = 1.0;');   // 7% further out (the user, 2026-12-06: 'it feels too close')
// the backyard keeps its distance from the wider chute
rep('Lp = px => px / HW;', 'Lp = px => px / 52;');
// ---- the splash: a fat column of water off the top of the screen, a wide crown, the pool floods the lawn, rain ----
rep(`<radialGradient id="ygpSun"`, `<linearGradient id="ygpSp" x1="0" y1="0" x2="0" y2="1"><stop offset="0" stop-color="#ffffff"/><stop offset="0.55" stop-color="#dff4ff"/><stop offset="1" stop-color="#8fd6ff"/></linearGradient><radialGradient id="ygpSun"`);
rep(`d: 'M-' + r2(16 + 14 * k) + ' 0C-' + r2(18 + 16 * k) + ' -55 -9 -96 0 -100C9 -96 ' + r2(18 + 16 * k) + ' -55 ' + r2(16 + 14 * k) + ' 0Z', fill: '#ffffff', opacity: 0,`,
  `d: 'M-' + r2(30 + 70 * k) + ' 0C-' + r2(34 + 80 * k) + ' -50 -' + r2(18 + 30 * k) + ' -96 0 -100C' + r2(18 + 30 * k) + ' -96 ' + r2(34 + 80 * k) + ' -50 ' + r2(30 + 70 * k) + ' 0Z', fill: 'url(#ygpSp)', stroke: '#ffffff', 'stroke-width': 3, opacity: 0,`);
rep('hc = (60 + 270 * k) / 100', 'hc = (80 + 520 * k) / 100');
rep('const nj = 2 + Math.round(6 * k);', 'const nj = 3 + Math.round(9 * k);');
rep('w = 5 + 5 * k, lx = a * (50 + 120 * k), hj = (40 + 190 * k)', 'w = 9 + 16 * k, lx = a * (70 + 260 * k), hj = (50 + 340 * k)');
rep('const n = Math.round(12 + 10 * k), cr = 26 + 34 * k;', 'const n = Math.round(14 + 16 * k), cr = 36 + 110 * k;');
rep('hh = (24 + 80 * k)', 'hh = (30 + 160 * k)');
rep('st.shake = 2 + 12 * k;', 'st.shake = 3 + 26 * k;');
rep(`'drop', Math.round(24 + 110 * k), { v: 170 + 340 * k,`, `'drop', Math.round(30 + 170 * k), { v: 200 + 520 * k,`);
rep('if (k > 0.6) for (let i = 0; i < Math.round(4 + 8 * (k - 0.6) * 2); i++)', 'if (k > 0.5) for (let i = 0; i < Math.round(6 + 30 * (k - 0.5)); i++)');
rep('r: r2(8 + Math.random() * 18),', 'r: r2(12 + Math.random() * 30),');
rep('if (k >= 0.5) [-0.62, -0.2, 0.3, 0.7].slice(0, k > 0.85 ? 4 : 2)', 'if (k >= 0.4) [-0.8, -0.62, -0.4, -0.2, 0.05, 0.3, 0.5, 0.7, 0.85].slice(0, k > 0.7 ? 9 : 5)');
rep(`b += ell(PX + 6, PY + 3 * TB + 6, RX + 18, RY * 0.7, 'fill="#2a4a20" opacity="0.22"');`, `b += '<g id="ygpFlood"></g>'; b += ell(PX + 6, PY + 3 * TB + 6, RX + 18, RY * 0.7, 'fill="#2a4a20" opacity="0.22"');`);
rep('scB.innerHTML = b; scB.appendChild(water);', `scB.innerHTML = b; scB.appendChild(water); const flood = S('ellipse', { cx: PX, cy: PY + 3 * TB + 16, rx: 1, ry: 1, fill: '#8fd6ff', stroke: '#ffffff', 'stroke-width': 3, opacity: 0 }, scB.querySelector('#ygpFlood'));`);
rep('            // the water sloshing\n', `            if (k > 0.45) { const fw = cl((u - 0.15) / 0.9, 0, 1), fe = 1 - Math.pow(1 - fw, 3); flood.setAttribute('rx', r2(RX + 10 + (120 + 320 * (k - 0.45)) * fe)); flood.setAttribute('ry', r2(RY * 0.8 + (14 + 40 * (k - 0.45)) * fe)); flood.setAttribute('opacity', r2(0.8 * Math.min(1, fw * 4) * cl(1 - (u - 2.4) / 1, 0, 1))); }
            if (k > 0.5 && u > 0.55 && u < 2.2) { st.rainT = (st.rainT || 0) - dt; if (st.rainT <= 0) { st.rainT = 0.03; ctx.burst(Math.random() * W, -10, 'drop', Math.round(1 + 3 * k), { v: 80, dir: Math.PI / 2, spread: 0.3, life: 1.4, g: 600, k: 1.2 + k }); } }
            if (k > 0.7) flash.setAttribute('opacity', r2(Math.max(0, 0.75 - u * 4)));
            // the water sloshing\n`);
rep("const wy = 'translate(0 ' + r2(Math.sin(u * 12) * k * 5 * Math.exp(-u * 1.6)) + ')';", "const wy = 'translate(0 ' + r2(Math.sin(u * 12) * k * 5 * Math.exp(-u * 1.6) + Math.max(0, k - 0.5) * 22 * cl(u / 0.5, 0, 1)) + ')';");
rep('fr.knock = fr.in ? k >= 0.6 : k >= 0.85;', 'fr.knock = fr.in ? k >= 0.5 : k >= 0.7;');
rep('fr.dx = kn * fr.side * 26 + lb * fr.side * 10;', 'fr.dx = kn * fr.side * (26 + 80 * k) + lb * fr.side * 10;');
rep('fr.dy = -a * (60 + 120 * k);', 'fr.dy = -a * (80 + 220 * k);');
fs.writeFileSync(to, t);
console.log('patched', to);

// ---- the start up in the sky (the user, 2026-12-06: 'make the beginning with the stairs much much higher, so that you only see
//      the stairs' + 'at first it looks like we start from the sky, then gradually go down and start seeing the ground'),
//      supports only at the tower ('remove the supporting cables below the slide, only in the beginning') and the chute up in
//      the air all the way ('it needs to give the impression that it's in the air and not connected to the ground') ----
t = fs.readFileSync(to, 'utf8');
// the height: the tower deck at HT, the chute eases down from it to SH by DS1, stays up at SH, then the lip
rep('const HS = s => s <= RS ? SH : SH + RH * Math.pow(cl((s - RS) / (LEN - RS), 0, 1), 2);',
  'const HT = 700, DS1 = 6200, HS = s => s > RS ? SH + RH * Math.pow(cl((s - RS) / (LEN - RS), 0, 1), 2) : s <= SD0 ? HT : s >= DS1 ? SH : SH + (HT - SH) * (0.5 + 0.5 * Math.cos(Math.PI * (s - SD0) / (DS1 - SD0)));');
// layers: the lawn (world) under a sky that covers it while you're high up; then the clouds + the chute; the near lawn things in front
rep("const wB = S('g', {}, bg), gStart = S('g', {}, wB),",
  "const wL = S('g', {}, bg), gLawn = S('g', {}, wL), gLawnFar = S('g', {}, wL); S('defs', {}, bg).innerHTML = '<linearGradient id=\"ygsSky\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"#a9dcf7\"/><stop offset=\"1\" stop-color=\"#e6f6fd\"/></linearGradient>';\n"
  + "      const skyR = S('rect', { x: -20, y: -20, width: W + 40, height: H + 40, fill: 'url(#ygsSky)' }, bg);\n      const wB = S('g', {}, bg), gCloud = S('g', {}, wB), gStart = S('g', {}, wB),");
rep("gFront = S('g', {}, wF);", "gFront = S('g', {}, wF), gLawnNear = S('g', {}, wF), gCloudF = S('g', {}, wF);");
rep("[slideBg, wB, wF, speedL].forEach(e => e.style.display = 'none');", "[slideBg, wL, skyR, wB, wF, speedL].forEach(e => e.style.display = 'none');");
// the camera: on the lawn group too, and the sky fades out (the lawn in) as the chute comes down from ~410 to ~150
rep("wB.setAttribute('transform', tr); wF.setAttribute('transform', tr);",
  "wB.setAttribute('transform', tr); wF.setAttribute('transform', tr); wL.setAttribute('transform', tr);\n"
  + "        const gv = r2(1 - cl((HS(st.sc) - 150) / 260, 0, 1)); if (gv !== st.gv) { st.gv = gv; skyR.style.display = gv >= 1 ? 'none' : ''; skyR.setAttribute('opacity', r2(1 - gv)); wL.style.display = gv <= 0 ? 'none' : ''; gLawnNear.style.display = gv <= 0 ? 'none' : ''; gLawnNear.setAttribute('opacity', gv); }");
rep('const cam = Wp(st.sc, st.lc, SH * 0.85);', 'const cam = Wp(st.sc, st.lc, HS(st.sc) - 0.15 * SH);');
{ const n = t.split('tgt: 0, h: SH,').length - 1; if (n !== 2) throw new Error('h: SH x' + n); t = t.split('tgt: 0, h: SH,').join('tgt: 0, h: HS(ST0),'); }
// things on the slide + the lit lane sit on the chute wherever it is
rep("it.el = S('g', { transform: 'translate(' + P2(Wp(it.s, it.l, SH)) + ')' }, gDecal);", "it.el = S('g', { transform: 'translate(' + P2(Wp(it.s, it.l, HS(it.s))) + ')' }, gDecal);");
rep('it.o = addStand(html, it.s, it.l, SH);', 'it.o = addStand(html, it.s, it.l, HS(it.s));');
rep("P2(Wp(st.s, LANES[st.lane], SH))", "P2(Wp(st.s, LANES[st.lane], HS(st.s)))");
// the rider leans nose-down on the way down
rep("st.phase === 'ramp' ? -(HS(st.s) - SH) / RH * 16 : 0,", "st.phase === 'ramp' ? -(HS(st.s) - SH) / RH * 16 : st.phase === 'ride' && st.s > SD0 && st.s < DS1 ? 7 * Math.sin(Math.PI * (st.s - SD0) / (DS1 - SD0)) : 0,");
// the chute + the ground round it, in chunks
{ const a = t.indexOf('      function surface(a, b) {'), b = t.indexOf('      function ensure(sc, z) {'); if (a < 0 || b < a) throw new Error('chute block');
  const old = t.slice(a, b), sc0 = old.indexOf('        const clear = '), sc1 = old.indexOf("        if (s0 < RS && s1 > SD0) {"), st0 = old.indexOf('        const st = [], n = '), st1 = old.indexOf('        chunks.set(i, { g, gn, st }); }');
  if ([sc0, sc1, st0, st1].some(x => x < 0)) throw new Error('chunk parts');
  const decor = old.slice(sc0, sc1), scenery = old.slice(st0, st1).replace('if (html && !clear(s, lp)) st.push(addStand(html, s, Lp(lp)));', 'if (html && !clear(s, lp)) st.push(addGround(html, s, Lp(lp)));');
  if (!scenery.includes('addGround')) throw new Error('scenery');
  t = t.slice(0, a) + String.raw`      // where the chute's height changes (the way down from the tower, the lip) it's drawn in short steps
      const spans = (a, b) => { const o = []; let s = a; while (s < b) { const e = Math.min(b, s < DS1 + 20 || s > RS - 20 ? s + 24 : b); o.push([s, e]); s = e; } return o; };
      const qh = (a, b, l0, l1, dh) => spans(a, b).map(([x, y]) => quad(x, y, l0, l1, HS(x) + dh, HS(y) + dh)).join('');
      const strip = (a, b, l, h0, h1) => spans(a, b).map(([x, y]) => poly([Wp(x, l, HS(x) + h0), Wp(y, l, HS(y) + h0), Wp(y, l, HS(y) + h1), Wp(x, l, HS(x) + h1)])).join('');
      function surface(a, b) { const L = LOOK[look]; let d = ''; if (b <= a) return d;
        if (L.bands) { const n = L.bands.length; L.bands.forEach((c, i) => { d += '<path d="' + qh(a, b, -1 + 2 * i / n, -1 + 2 * (i + 1) / n, 0) + '" fill="' + c + '" stroke="' + c + '" stroke-width="0.7"/>'; }); }
        else for (let s = Math.floor(a / 36) * 36; s < b; s += 36) { const x0 = Math.max(s, a), x1 = Math.min(s + 36, b); d += '<path d="' + quad(x0, x1, -1, 1, HS(x0), HS(x1)) + '" fill="' + L.planks[Math.round(s / 36) & 1] + '" stroke="' + L.seam + '" stroke-width="1"/>'; }
        // the lanes: white dashed dividers + arrows down each lane (they also show the speed)
        for (const lb of [-1 / 3, 1 / 3]) for (let s = Math.floor(a / 70) * 70; s < b; s += 70) { const x0 = Math.max(s, a), x1 = Math.min(s + 42, b); if (x1 > x0) d += '<path d="' + quad(x0, x1, lb - 0.04, lb + 0.04, HS(x0), HS(x1)) + '" fill="#ffffff" opacity="' + (L.lane || 1) + '"/>'; }
        for (const lc of LANES) for (let s = Math.ceil(a / 210) * 210 + 100; s + 30 < b; s += 210) d += '<path d="' + poly([Wp(s, lc - 0.22, HS(s)), Wp(s + 22, lc, HS(s + 22)), Wp(s, lc + 0.22, HS(s)), Wp(s - 12, lc + 0.22, HS(s - 12)), Wp(s + 10, lc, HS(s + 10)), Wp(s - 12, lc - 0.22, HS(s - 12))]) + '" fill="#ffffff" opacity="' + (L.arrow || 0.55) + '"/>';
        // ripples every 50 + a seam every 150: what you see rush past
        for (let s = Math.ceil(a / 50) * 50; s < b; s += 50) { const seam = s % 150 === 0; d += '<path d="M' + P2(Wp(s, -1, HS(s))) + 'L' + P2(Wp(s, 1, HS(s))) + '" stroke="' + L.seam + '" stroke-width="' + (seam ? 2.6 : 1.3) + '" opacity="' + (seam ? 0.75 : 0.45) + '"/>'; }
        const R = rnd(Math.round(a) + 7); for (let k = 0; k < 4; k++) { const s = a + R() * (b - a), l = -0.8 + R() * 1.6, e = s + 26 + R() * 20; if (s + 40 < b) d += '<path d="M' + P2(Wp(s, l, HS(s))) + 'L' + P2(Wp(e, l, HS(e))) + '" stroke="' + L.shine + '" stroke-width="2" stroke-linecap="round" opacity="0.5"/>'; }
        return d; }
      // no posts along the run (only the tower stands on the ground). Its shadow on the lawn lies in front of it, not under its
      // edge, so there's grass between the two (two layers = a soft edge, no blur filter)
      const SHL = [-2.5, -0.45];
      const shadow = (a, b) => '<path d="' + quad(a, b, SHL[0] - 0.12, SHL[1] + 0.1, 0) + '" fill="#2a3a20" opacity="0.08"/><path d="' + quad(a, b, SHL[0], SHL[1], 0) + '" fill="#2a3a20" opacity="0.15"/>';
      const farWall = (a, b) => { const L = LOOK[look]; return '<path d="' + strip(a, b, 1, 0, WH) + '" fill="' + L.face + '"/><path d="' + qh(a, b, 1, 1.12, WH) + '" fill="' + L.top + '" stroke="' + L.side + '" stroke-width="1"/>'; };
      // the near wall: its outer face down to the chute's underside (a darker band at the bottom: it has a bottom, nothing below it)
      const nearSide = (a, b) => { const L = LOOK[look]; return '<path d="' + strip(a, b, -1.12, -9, WH) + '" fill="' + L.side + '"/><path d="' + strip(a, b, -1.12, -9, -2) + '" fill="' + (L.under || '#000') + '" opacity="' + (L.under ? 1 : 0.12) + '"/>'
        + '<path d="' + qh(a, b, -1.12, -1, WH) + '" fill="' + L.top + '" stroke="' + L.side + '" stroke-width="1"/>'; };
      // the lawn things: far side under the chute (with the lawn), near side in front of it; sorted by depth among themselves
      function addGround(html, s, l) { const par = l > 0 ? gLawnFar : gLawnNear, d = Wp(s, l, 0)[1], el = S('g', { transform: 'translate(' + P2(Wp(s, l, 0)) + ')' }); el.innerHTML = html; el._d = d;
        let ref = null; for (let c = par.firstChild; c; c = c.nextSibling) if (c._d > d) { ref = c; break; } par.insertBefore(el, ref); return { el }; }
      const ins = (par, el, i) => { el._i = i; let ref = null; for (let c = par.firstChild; c; c = c.nextSibling) if (c._i > i) { ref = c; break; } par.insertBefore(el, ref); return el; };
      // clouds while the chute is high: puffs below it (behind it) both sides, now + then a thin wisp above it (in front)
      const cloud = (k, base) => '<g transform="scale(' + r2(k) + ')"><ellipse cx="0" cy="7" rx="62" ry="15" fill="' + base + '"/>' + [[-36, -2, 19], [-14, -15, 25], [14, -12, 23], [38, -1, 17], [0, 3, 22]].map(([x, y, r]) => '<circle cx="' + x + '" cy="' + y + '" r="' + r + '" fill="#ffffff"/>').join('') + '</g>';
      function buildChunk(i) { const s0 = i * CS, s1 = s0 + CS, R = rnd(1000 + i * 37), sec = secAt(s0); let d = '', dn = '', dc = '', dcf = '';
` + decor + String.raw`        if (s0 < RS && s1 > SD0) d += shadow(Math.max(s0, SD0), Math.min(s1, RS));
        const gl = ins(gLawn, S('g', {}), i); gl.innerHTML = d; d = '';
        if (s0 < RS && s1 > SD0) { const a = Math.max(s0, SD0), b = Math.min(s1, RS); d += surface(a, b) + farWall(a, b); dn += nearSide(a, b); }
        const g = ins(gGround, S('g', {}), i); g.innerHTML = d; const gn = ins(gNear, S('g', {}), i); gn.innerHTML = dn;
        for (let k = 0; k < 5; k++) { const s = s0 + R() * CS, hs = HS(s), far = R() < 0.55, l = far ? 1.7 + R() * 3.6 : -1.8 - R() * 2.8, h = hs - 70 - R() * 200, q = 0.7 + R() * 0.8; if (hs > 240 && h > 60) dc += '<g transform="translate(' + P2(Wp(s, l, h)) + ')">' + cloud(q, '#d6eaf6') + '</g>'; }
        { const s = s0 + R() * CS, hs = HS(s); if (hs > 280 && R() < 0.7) dcf += '<path d="' + blob(90 + R() * 60, 26 + R() * 14, 0.25, i) + '" transform="translate(' + P2(Wp(s, -1.6 - R() * 1.2, hs + 50 + R() * 60)) + ')" fill="#ffffff" fill-opacity="0.6"/>'; }
        const gc = ins(gCloud, S('g', {}), i); gc.innerHTML = dc; const gcf = ins(gCloudF, S('g', {}), i); gcf.innerHTML = dcf;
` + scenery + `        chunks.set(i, { g, gn, gl, gc, gcf, st }); }
      function dropChunk(i) { const c = chunks.get(i); if (!c) return; c.g.remove(); c.gn.remove(); c.gl.remove(); c.gc.remove(); c.gcf.remove(); c.st.forEach(dropStand); chunks.delete(i); }
` + t.slice(b); }
// the tower: as high as the start of the chute (HT), four tall legs with X-braces all the way up, and a long ladder
{ const a = t.indexOf('        const a = T0, z = SD0, lN = -1.15'), b = t.indexOf('        // the lip:', a); if (a < 0 || b < a) throw new Error('tower');
  let tw = t.slice(a, b).replace(/\bSH\b/g, 'HT');
  const br = "b += bar([Wp(a, lF, 10), Wp(z, lF, HT - 14)], 3.6) + bar([Wp(a, lN, 10), Wp(a, lF, HT - 14)], 3.6);"; if (!tw.includes(br)) throw new Error('braces');
  tw = tw.replace(br, "for (let h = 6; h + 80 < HT; h += 92) b += bar([Wp(a, lF, h), Wp(z, lF, h + 80)], 3) + bar([Wp(z, lF, h), Wp(a, lF, h + 80)], 3) + bar([Wp(a, lN, h), Wp(a, lF, h + 80)], 3) + bar([Wp(a, lF, h), Wp(a, lN, h + 80)], 3);");
  t = t.slice(0, a) + tw + t.slice(b); }
{ const a = t.indexOf('        // the ladder up the near side of the tower'), b = t.indexOf('        gStartF.innerHTML = f; }', a); if (a < 0 || b < a) throw new Error('ladder');
  let ld = t.slice(a, b).replace(/\bSH\b/g, 'HT');
  const rg = 'for (let k = 1; k <= 4; k++) { const h = k * HT / 5,'; if (!ld.includes(rg)) throw new Error('rungs');
  ld = ld.replace(rg, 'for (let h = 6; h + 80 < HT; h += 92) f += bar([Wp(a, lN, h), Wp(z, lN, h + 80)], 3) + bar([Wp(z, lN, h), Wp(a, lN, h + 80)], 3); for (let k = 1; k <= 38; k++) { const h = k * HT / 39,');
  t = t.slice(0, a) + ld + t.slice(b); }
// the lip: no posts either; its shadow in front like the run's
rep("let lipB = '<path d=\"' + quad(RS, LEN + 10, -1.1, 1.1, 0) + '\" fill=\"#2a3a20\" opacity=\"0.14\"/>' + post(L, RS + 90, 1.06, 0, HS(RS + 90) - 6, 5) + post(L, LEN - 8, 1.06, 0, HS(LEN - 8) - 6, 6);",
  "let lipB = shadow(RS, LEN + 10);");
rep('let lipF = post(L, RS + 90, -1.06, 0, HS(RS + 90) - 6, 5) + post(L, LEN - 8, -1.06, 0, HS(LEN - 8) - 6, 6);', "let lipF = '';");
// ---- the Squish Squad look (the user, 2026-12-06: 'the model and texture doesn't fit the style of the Squish Squad game'):
//      the slide as the game draws one (the orange plastic slide with the yellow deck + grey ladder on the menu), softer colours,
//      thin warm outlines + a rim highlight, the lawn of the backyard / Hoop Shot (#84c35b, mowing stripes) ----
rep("  const LOOK = { rainbow: { bands: ['#ff7a8a', '#ffa95a', '#ffdc5a', '#7fd870', '#5cb8ff', '#a98bff'], top: '#ffffff', face: '#e6e0f6', side: '#cfc6ec', seam: '#ffffff', shine: '#ffffff', deck: '#c9b8f2', post: '#ffffff', postD: '#a89ad0',",
  "  const LOOK = { orange: { bands: ['#f2783f', '#fb8650', '#ff935f', '#ff9a68', '#ff935f', '#f9844d'], top: '#ffcf55', face: '#e0612f', side: '#df6232', under: '#b04e27', ol: '#8a4424', rim: '#fff2c4', seam: '#e66a35', shine: '#fff1e6', deck: '#ffc94a', post: '#d5dade', postD: '#7d8690', lane: 0.8, arrow: 0.45, boost: 1, hit: 1, steer: 1.05 },\n"
  + "    rainbow: { bands: ['#f59aa0', '#f8b47c', '#f6d77c', '#a0d58c', '#88c4ec', '#b5a3e6'], top: '#fffaf1', face: '#ece6f4', side: '#dad2ea', under: '#b8afd2', ol: '#7a6a9a', rim: '#ffffff', seam: '#ffffff', shine: '#ffffff', deck: '#ffc94a', post: '#f4efe6', postD: '#9a92b0',");
rep("options: [{ id: 'rainbow', label: 'Rainbow' },", "options: [{ id: 'orange', label: 'Orange' }, { id: 'rainbow', label: 'Rainbow' },");
rep("let look = ctx.G._opt || 'rainbow';", "let look = ctx.G._opt || 'orange';");
// the lawn: the backyard green with wide mowing stripes across the run (drawn once, they rush past as you slide)
rep("fill: '#79c25c' }, bg);", "fill: '#84c35b' }, bg);");
rep("gLawn = S('g', {}, wL),", "gMow = S('g', {}, wL), gLawn = S('g', {}, wL),");
rep("      const skyR = S('rect',", "      { let m = ''; for (let s = -3000; s < LEN + 3000; s += 220) m += quad(s, s + 110, -40, 46, 0); S('path', { d: m, fill: '#8ec866' }, gMow); }\n      const skyR = S('rect',");
// the side walls taller + in their own colours (the user: 'the sides need to be visible, that they're there and you can't fall off
//   the slide by mistake'): 30 high instead of 21, a darker inner face, a yellow rail on top with a light edge + an outline
rep('RH = 40, SH = 56, WH = 21,', 'RH = 40, SH = 56, WH = 30,');
// outlines + the rim's highlight; the shadow a little further out so there's always grass between it and the chute; no wisps
rep("      const SHL = [-2.5, -0.45];", "      const SHL = [-3.05, -1.05];\n      const edge2 = (a, b, l, dh) => 'M' + P2(Wp(a, l, HS(a) + dh)) + spans(a, b).map(([x, y]) => 'L' + P2(Wp(y, l, HS(y) + dh))).join('');");
rep("return '<path d=\"' + strip(a, b, 1, 0, WH) + '\" fill=\"' + L.face + '\"/><path d=\"' + qh(a, b, 1, 1.12, WH) + '\" fill=\"' + L.top + '\" stroke=\"' + L.side + '\" stroke-width=\"1\"/>'; };",
  "return '<path d=\"' + strip(a, b, 1, 0, WH) + '\" fill=\"' + L.face + '\"/><path d=\"' + qh(a, b, 1, 1.12, WH) + '\" fill=\"' + L.top + '\" stroke=\"' + L.side + '\" stroke-width=\"1\"/>'\n"
  + "        + (L.ol ? '<path d=\"' + edge2(a, b, 1.12, WH) + '\" fill=\"none\" stroke=\"' + L.ol + '\" stroke-opacity=\"0.5\" stroke-width=\"1.6\"/><path d=\"' + edge2(a, b, 1, WH) + '\" fill=\"none\" stroke=\"' + L.rim + '\" stroke-width=\"1.6\" stroke-opacity=\"0.8\"/>' : ''); };");
rep("        + '<path d=\"' + qh(a, b, -1.12, -1, WH) + '\" fill=\"' + L.top + '\" stroke=\"' + L.side + '\" stroke-width=\"1\"/>'; };",
  "        + '<path d=\"' + qh(a, b, -1.12, -1, WH) + '\" fill=\"' + L.top + '\" stroke=\"' + L.side + '\" stroke-width=\"1\"/>'\n"
  + "        + (L.ol ? '<path d=\"' + edge2(a, b, -1.12, -9) + edge2(a, b, -1.12, WH) + '\" fill=\"none\" stroke=\"' + L.ol + '\" stroke-opacity=\"0.55\" stroke-width=\"1.6\"/><path d=\"' + edge2(a, b, -1, WH) + '\" fill=\"none\" stroke=\"' + L.rim + '\" stroke-width=\"1.8\" stroke-opacity=\"0.85\"/>' : ''); };");
{ const w = t.indexOf("        { const s = s0 + R() * CS, hs = HS(s); if (hs > 280 && R() < 0.7) dcf +="); const e = t.indexOf('\n', w); if (w < 0) throw new Error('wisp'); t = t.slice(0, w) + '        R(); R(); R(); R(); R();' + t.slice(e); }
// no speed meter and no progress map on screen (the user, 2026-12-06: 'its not needed'); the metres left stay top right
{ const a = t.indexOf('      // ---------- HUD: speedometer (bottom left) + progress (bottom middle) ----------'), b = t.indexOf('      // speed: lines streaming past'); if (a < 0 || b < a) throw new Error('hud block');
  t = t.slice(0, a) + t.slice(b); }
rep(" pg.style.display = 'none'; sp.style.display = 'none';", '');
{ const a = t.indexOf('      function hud_(dt, t) {'), b = t.indexOf("hud.style.opacity = st.phase === 'ready' ? 0 : 1;", a); if (a < 0 || b < a) throw new Error('hud_');
  t = t.slice(0, a) + '      function hud_(dt, t) { const v = st.v; ' + t.slice(b); }
// ---- round 3 (the user, 2026-12-06) ----
// 'changing lanes doesn't feel smooth: it stops for a second, moves me, then continues' - the move was a 0.1 s snap at a constant
// 7 lane-widths/s, the creature turned 16 deg sideways for it and the camera caught up after it. Now: a critically damped spring
// (soft start + stop, ~0.25 s to the next lane, sliding on the whole time), a bank into the move instead of a turn, and the camera
// following along with it rather than after it; a little spray off the side as you go.
rep('const ls = (st.stun > 0 ? 3 : 7) * L.steer, dl = cl(st.tgt - st.l, -ls * dt, ls * dt); st.l += dl; st.steer = lerp(st.steer || 0, dl / Math.max(dt, 1e-3) / ls, 1 - Math.exp(-dt * 8));',
  'const w = (st.stun > 0 ? 9 : 17) * L.steer, nn = Math.max(1, Math.ceil(dt / 0.008)), hh = dt / nn; for (let i = 0; i < nn; i++) { st.lv = (st.lv || 0) + (w * w * (st.tgt - st.l) - 2 * w * (st.lv || 0)) * hh; st.l += st.lv * hh; } st.steer = cl(st.lv / 4.2, -1, 1);');
rep('reset() { Object.assign(st, { lane: 1, phase:', 'reset() { Object.assign(st, { lane: 1, lv: 0, phase:');
rep('function lane(d) { st.lane = cl(st.lane + d, 0, 2); st.tgt = LANES[st.lane]; }',
  "function lane(d) { const o = st.lane; st.lane = cl(st.lane + d, 0, 2); st.tgt = LANES[st.lane]; if (st.lane !== o && st.phase === 'ride') { const p = scr(st.s, st.l, st.h); ctx.burst(p[0] - 14, p[1] + 6, 'drop', 5, { col: '#ffffff', v: 90 }); } }");
rep("58 + (st.phase === 'ride' ? cl(st.steer || 0, -1, 1) * 16 : 0)", "58 + (st.phase === 'ride' ? cl(st.steer || 0, -1, 1) * 6 : 0)");
rep('tilt: -sw * 9 + Math.sin(t / 37) * fast * 2.5', 'tilt: -sw * 13 + Math.sin(t / 37) * fast * 2.5');
rep('st.lc = lerp(st.lc, fly ? st.lc : 0.5 * st.l, 1 - Math.exp(-dt * 5));', 'st.lc = lerp(st.lc, fly ? st.lc : 0.35 * st.l, 1 - Math.exp(-dt * 10));');
// 'there's some sort of white board below the character, remove it' - the lit band of your lane: gone
{ const a = t.indexOf("      const laneHi = S('g', {}, wB);"), e = t.indexOf('\n', a); if (a < 0) throw new Error('laneHi'); t = t.slice(0, a) + t.slice(e + 1); }
rep(" laneHi.setAttribute('transform', 'translate(' + P2(Wp(st.s, LANES[st.lane], HS(st.s))) + ')'); laneHi.style.display = st.phase === 'ride' || st.phase === 'ramp' ? '' : 'none';", '');
// 'the speed doesn't feel fast enough' - the screen moves 10 px a second per km/h instead of 7 (400-1000 px/s), and the run is
// 1.43x longer so it still lasts as long (the sections, the way down from the tower, the gaps between things, the lip all scaled);
// the camera zooms out less with speed (10% not 16%) and holds you further left at speed so you still see as far ahead in time
rep('const KV = 7,', 'const KV = 10,');
rep('LEN = 16000, RS = LEN - 260,', 'LEN = 22800, RS = LEN - 370,');
rep("[[0, 'meadow'], [3200, 'garden'], [6800, 'farm'], [10400, 'sprinkle'], [13800, 'final']]", "[[0, 'meadow'], [4560, 'garden'], [9690, 'farm'], [14820, 'sprinkle'], [19660, 'final']]");
rep('const HT = 700, DS1 = 6200,', 'const HT = 700, DS1 = 8840,');
rep('        let s = 520;', '        let s = 740;');
rep('lerp(420, 330, s / LEN)', 'lerp(600, 470, s / LEN)');
rep('st.s < 700) st.v = Math.min(VB + 8', 'st.s < 1000) st.v = Math.min(VB + 8');
rep('st.s > RS - 1500)', 'st.s > RS - 2140)');
rep('ahead = 200 + sk * 260;', 'ahead = 290 + sk * 370;');
rep('st.z = lerp(st.z, Z0 * (1 - 0.16 * cl((st.v - 40) / 70, 0, 1))', 'st.z = lerp(st.z, Z0 * (1 - 0.1 * cl((st.v - 40) / 70, 0, 1))');
rep('C1 = [150, 150], Z0 = 1.0;', 'C1 = [124, 150], Z0 = 1.0;');
// ---- the lane buttons (the user, 2026-12-07: 'give me 2 controls, 1 arrow at the left end and one at the right'): two round arrow
//      buttons halfway up the left and right edges (the user: 'they should be in the middle', not at the bottom). The left one moves you a lane toward the near edge of the slide, the right one toward the far edge
//      (the same as the arrow keys). Shown only while you ride; a press never starts a swipe ----
rep("'Swipe up / down to change lanes'", "'Tap the arrows or swipe to change lanes'");
rep("'Slide down the big backyard slide: drag up or down (or use the arrow keys) to switch sides.'", "'Slide down the big backyard slide: tap the arrow buttons on the left and right (or swipe, or use the arrow keys) to change lanes.'");
rep("function lane(d) {", `let pad = null;
      function padOn(on) { if (on && !pad) { pad = ctx.D('div', { cls: 'ygs-pad', style: 'position:absolute;inset:0;pointer-events:none;z-index:7' }, ctx.crl.parentNode);
          [[-1, 'left:3.5%', 'M15 5L8 12L15 19'], [1, 'right:3.5%', 'M9 5L16 12L9 19']].forEach(([d, side, path]) => {
            const b = ctx.D('div', { cls: 'ygs-btn', style: 'position:absolute;top:calc(50% - 9cqh);' + side + ';width:18cqh;height:18cqh;border-radius:50%;pointer-events:auto;touch-action:none;cursor:pointer;-webkit-tap-highlight-color:transparent;background:rgba(255,255,255,0.82);border:0.9cqh solid #4a1a73;box-shadow:0 0.9cqh 0 #4a1a73;display:flex;align-items:center;justify-content:center;transition:transform 0.08s' }, pad);
            b.innerHTML = '<svg viewBox="0 0 24 24" style="width:62%;height:62%;pointer-events:none"><path d="' + path + '" fill="none" stroke="#4a1a73" stroke-width="3.8" stroke-linecap="round" stroke-linejoin="round"/></svg>';
            b.addEventListener('pointerdown', e => { e.preventDefault(); e.stopPropagation(); if (st.phase !== 'ride') return; lane(d); b.style.transform = 'translateY(0.7cqh) scale(0.92)'; setTimeout(() => { b.style.transform = ''; }, 120); });
            ['pointerup', 'pointermove', 'click', 'touchstart'].forEach(ev => b.addEventListener(ev, e => e.stopPropagation())); }); }
        if (pad) pad.style.display = on ? '' : 'none'; }
      function lane(d) {`);
rep("start() { look = ctx.G._opt || look; reset(); st.phase = 'ride'; st.t0 = tNow; ctx.hint('');", "start() { look = ctx.G._opt || look; reset(); st.phase = 'ride'; st.t0 = tNow; ctx.hint(''); padOn(1);");
rep("if (st.s >= RS && st.phase === 'ride') { st.phase = 'ramp';", "if (st.s >= RS && st.phase === 'ride') { padOn(0); st.phase = 'ramp';");
// ---- no rocks, gnomes or hay bales on the slide (user, Dec 7: "they don't make sense in a slide, take them out"): their spots get the
//      slide's own soft things in turn (bucket, sand, leaves), so the course keeps its rhythm. The scenery beside the slide is unchanged.
rep("function gen(seed) { const R = rnd(seed), out = [], add = (t, s, l) => out.push(Object.assign({ t, s, l, hit: 0 }, DEF[t])), LN = LANES;",
    "function gen(seed) { const R = rnd(seed), out = [], SW = ['bucket', 'sand', 'leaves'], OUT = { rock: 1, gnome: 1, hay: 1 }; let sw = 0; const add = (t, s, l) => { if (OUT[t]) t = SW[sw++ % 3]; out.push(Object.assign({ t, s, l, hit: 0 }, DEF[t])); }, LN = LANES;");
rep("Rocks, gnomes, hay, mud and sand slow you down.", "Buckets, sand, leaves and mud slow you down.");
// ... and none beside it either: the farm's haystacks become sunflowers and trees, the little rocks by the slide become flowers
rep("sec === 'farm' ? (r < 0.4 ? haystack() : r < 0.75 ? sunflower() :", "sec === 'farm' ? (r < 0.6 ? sunflower() :");
rep("r < 0.55 ? '<g transform=\"scale(0.55)\">' + ART.rock() + '</g>' :", "r < 0.55 ? flowers(i * 7 + k + 3) :");
// ---- easier to read (user, Dec 7: "maybe we should make the slide wider, it feels harder than subway surfer"): measured before, you saw
//      things coming ~0.95 s ahead (0.54 s at worst) and the lanes were 53 px apart for an 80 px creature. Now: a wider chute (HW 80 -> 108)
//      with the same hit sizes in px (so the gap past a thing in the next lane is 32 px, not 13), a flatter run across the screen (22 -> 17 deg)
//      and a camera that holds you a bit higher, zoomed out 10% and following more of your lane (so you never sit behind an arrow button).
rep(", HW = 80;", ", HW = 108;");
rep("RW = 0.2,", "RW = 0.2 * 80 / HW,");
rep("ramp: { hs: 26, hw: 0.95, hh: 18, k: 'ramp', flat: 1 } };", "ramp: { hs: 26, hw: 0.95, hh: 18, k: 'ramp', flat: 1 } }; for (const k in DEF) if (DEF[k].hw < 0.9) DEF[k].hw *= 80 / HW;");
rep("FA = rad(22)", "FA = rad(17)");
rep("const C0 = [170, 158], C1 = [124, 150], Z0 = 1.0;", "const C0 = [165, 135], C1 = [140, 132], Z0 = 0.9;");
rep("st.lc = lerp(st.lc, fly ? st.lc : 0.35 * st.l,", "st.lc = lerp(st.lc, fly ? st.lc : 0.6 * st.l,");
//      ... and rises with you 70% of a hop over a log, so a hop never takes you up behind the title bar
rep("const cam = Wp(st.sc, st.lc, HS(st.sc) - 0.15 * SH);", "st.hc = lerp(st.hc || 0, st.phase === 'ride' ? 0.7 * st.ha : 0, 1 - Math.exp(-dt * 12)); const cam = Wp(st.sc, st.lc, HS(st.sc) - 0.15 * SH + st.hc);");
// ---- no wind animation while sliding (user, Dec 7: "get rid of the wind animations we have during sledding"): none of the white speed lines
//      streaming past and the wind dashes round you are made. The spray off your bottom, the boost stars and the wind sound stay.
rep("const lines = []; for (let i = 0; i < 18; i++) lines.push(", "const NLINES = 0, lines = []; for (let i = 0; i < NLINES; i++) lines.push(");
// ---- room between things (user, Dec 7: "a puddle and then an item that slows me down quite close to each other"): measured before, a row
//      could come 160 px after the one before (~0.2 s at speed), 1 gap in 10 was 200 px or less. Now every row (things within 40 px of each
//      other = one row, side by side) is at least GAP after the row before; the later rows move down the slide with it, and what no longer
//      fits before the end is left out. A bump's log stays right behind its bump.
rep("          s += lerp(600, 470, s / LEN) * (0.88 + R() * 0.3); }\n        return out.sort((a, b) => a.s - b.s); }",
    "          s += lerp(600, 470, s / LEN) * (0.88 + R() * 0.3); }\n"
  + "        const GAP = 460, res = []; let rowS = -1e9, sh = 0;\n"
  + "        out.sort((a, b) => a.s - b.s).forEach(q => { q.s += sh; const g = q.s - rowS; if (q.t === 'log') { rowS = q.s; res.push(q); return; }\n"
  + "          if (g >= 40 && g < GAP) { sh += GAP - g; q.s += GAP - g; } if (g >= 40) rowS = q.s; res.push(q); });\n"
  + "        return res.filter(q => q.s < RS - 600); }");
// ---- one smooth glide between lanes (user, Dec 7: "moving between lanes still isn't smooth enough"): measured before, a tap snapped you
//      ~30 px in under 0.1 s, then the camera (lagging behind on its own) caught up over ~0.35 s and slid you ~8 px back: two moves, not
//      one. Now the camera moves on the same smooth spring as you (no lag of its own), and a bump nudges you sideways as a push on that
//      spring instead of a jump.
rep("st.lc = lerp(st.lc, fly ? st.lc : 0.6 * st.l, 1 - Math.exp(-dt * 10));", "st.lc = fly ? st.lc : 0.6 * st.l;");
rep("st.l = cl(st.l + (st.l > q.l ? 0.12 : -0.12), -LMAX, LMAX);", "st.lv = (st.lv || 0) + (st.l > q.l ? 2.4 : -2.4);");
if (!process.env.NOSPLASH) {
// ---- the splash, round 2 (the user, 2026-12-06: 'the splash at the end is not so great ... look online for how it would look
//      better'): cartoon water in the pool's own colours instead of pale see-through white, in the beats of a real cannonball:
//      a short freeze + foam on impact, a crown wall that rises fast, hangs and breaks into drops at its points, then the jet out
//      of the middle (the second, taller beat: its head pinches off), drops raining back (rings in the pool, splats on the grass),
//      a smaller second crown as the jet falls back, rings out to the rim; a rainbow after a tidal wave ----
{ const a = t.indexOf('        // the splash pieces (scaled up with k), built now, shown at the hit'), b = t.indexOf('        // water sheets thrown at the friends on the grass'); if (a < 0 || b < a) throw new Error('splash build');
  t = t.slice(0, a) + String.raw`        // ---- the splash: solid blue water, deep-blue outline, light core, white highlights ----
        const WO = '#1a5fb0', WB = '#46aef0', WL = '#a6e3ff', km = Math.min(k, 1.1), HSTOP = 0.06 + 0.06 * km, H1 = 26 + 130 * km, R1 = 30 + 92 * Math.min(k, 1.05), H2 = k < 0.15 ? 0 : 40 + 290 * Math.min(k, 1.15), WC = 13 + 28 * km;
        const T2 = 0.16, HOLD = T2 + 0.42 + 0.16, T3 = HOLD + 0.3, POP = (H2 > 0 ? 1.25 : 0.45) + HSTOP, Rq = rnd(7);
        const ringL = S('g', {}, splG), backG = S('g', {}, splG), colG = S('g', {}, splG), frontG = S('g', {}, splG), dropG = S('g', {}, splG);
        // foam: the white plate that pops out on impact, and the foam left on the water
        const foam = S('path', { fill: '#ffffff', stroke: WL, 'stroke-width': 1.5, opacity: 0 }, ringL), foamPatch = S('ellipse', { cx: LX, cy: WY + 2, rx: 1, ry: 1, fill: '#ffffff', opacity: 0 }, ringL);
        { let d = ''; for (let i = 0; i < 16; i++) { const a = i / 16 * TAU, r = i % 2 ? 0.62 : 1; d += (i ? 'L' : 'M') + r2(Math.cos(a) * r * 100) + ' ' + r2(Math.sin(a) * r * 26); } foam.setAttribute('d', d + 'Z'); }
        const srings = [0, 0.32, 1.0].map(d0 => ({ d0, e: S('ellipse', { cx: LX, cy: WY + 2, rx: 1, ry: 1, fill: 'none', stroke: '#ffffff', 'stroke-width': 3, opacity: 0 }, ringL) }));
        const minis = [...Array(12)].map(() => ({ e: S('ellipse', { rx: 1, ry: 1, fill: 'none', stroke: '#ffffff', 'stroke-width': 2, opacity: 0 }, ringL), t0: -9 }));
        const splats = [...Array(12)].map(() => ({ e: S('ellipse', { rx: 1, ry: 1, fill: WL, stroke: WB, 'stroke-width': 1.2, opacity: 0 }, ringL), t0: -9 }));
        // drops: round blobs with an outline and a highlight, stretched along their flight while fast
        const drops = [...Array(Math.round(24 + 80 * km))].map(() => { const g = S('g', { style: 'display:none' }, dropG); g.innerHTML = '<circle r="5" fill="' + WB + '" stroke="' + WO + '" stroke-width="1.5"/><circle r="1.6" cx="-1.6" cy="-1.6" fill="#ffffff"/>'; return { g, on: 0 }; });
        const spawn = (x, y, vx, vy, r, ly) => { const q = drops.find(d => !d.on); if (!q) return; Object.assign(q, { on: 1, x, y, vx, vy, ly }); q.g.style.display = ''; q.g.firstChild.setAttribute('r', r2(r)); const h = q.g.lastChild; h.setAttribute('r', r2(r * 0.32)); h.setAttribute('cx', r2(-r * 0.35)); h.setAttribute('cy', r2(-r * 0.35)); };
        const inPool = (x, y) => Math.abs(x - PX) < RX - IR - 8 && y < WY + 28;
        let su = 0;
        const land = (x, y) => { const L2 = inPool(x, y) ? minis : splats, q = L2.find(o => su - o.t0 > 0.9) || L2[0]; Object.assign(q, { t0: su, x, y }); };
        // the crowns: a ring of wall, its far half (inside face, light) behind the jet, its near half (outside face) in front
        const crowns = [{ t0: 0, H: H1 * (CV >= 1 ? 0.7 : 1), R: R1, n: 11, out: 0, on: 1 }, { t0: T3, H: H1 * 0.45, R: R1 * 0.72, n: 8, out: 0, on: H2 > 0 }].map(c => Object.assign(c, {
          b: S('path', { fill: WL, stroke: WO, 'stroke-width': 2.2, 'stroke-linejoin': 'round' }, backG), f: S('path', { fill: WB, stroke: WO, 'stroke-width': 2.2, 'stroke-linejoin': 'round' }, frontG), hl: S('path', { fill: 'none', stroke: '#ffffff', 'stroke-width': 2.6, 'stroke-linecap': 'round', 'stroke-linejoin': 'round', opacity: 0.9 }, frontG) }));
        function crownUpd(c, w) { if (!c.on || w < 0) { c.b.setAttribute('d', ''); c.f.setAttribute('d', ''); c.hl.setAttribute('d', ''); return; }
          const up = 1 - Math.pow(1 - cl(w / 0.2, 0, 1), 3), fall = cl((w - 0.42) / 0.3, 0, 1), hk = up * (1 - fall * fall), rr = c.R * (0.45 + 0.55 * up + 0.3 * cl(w / 0.9, 0, 1)), ry = rr * 0.24, tr = 2.5 + 3 * km;
          const P = (a, h) => { const x = Math.cos(a) * rr, y = Math.sin(a) * ry, f = 1 + 0.2 * h / Math.max(1, c.H); return [LX + x * f, WY + y * f - h]; };
          if (w >= 0.42 && !c.out) { c.out = 1; for (let i = 0; i < 2 * c.n; i += 2) { const a = i / (2 * c.n) * TAU, p = P(a, c.H * 0.9); spawn(p[0], p[1], Math.cos(a) * (50 + 140 * km) * (0.6 + Rq() * 0.6), -(80 + 200 * km) * (0.5 + Rq() * 0.6), tr * 1.1, WY + Math.sin(a) * ry * 1.4 + 6); } }
          if (hk < 0.02) { c.b.setAttribute('d', ''); c.f.setAttribute('d', ''); c.hl.setAttribute('d', ''); return; }
          const half = (a0, a1, tips) => { const N = c.n, base = [], top = []; let tipd = '';
            for (let i = 0; i <= N; i++) { const a = a0 + (a1 - a0) * i / N, spike = i % 2 === 0, h = c.H * hk * (spike ? 0.85 + 0.3 * Math.abs(Math.sin(i * 2.7 + c.R)) : 0.5); base.push(P(a, 0)); const p = P(a, h); top.push(p); if (spike && tips) tipd += 'M' + r2(p[0] + tr) + ' ' + r2(p[1] - tr * 0.6) + 'a' + r2(tr) + ' ' + r2(tr) + ' 0 1 0 ' + r2(-2 * tr) + ' 0a' + r2(tr) + ' ' + r2(tr) + ' 0 1 0 ' + r2(2 * tr) + ' 0'; }
            let d = 'M' + base.map(p => r2(p[0]) + ' ' + r2(p[1])).join('L'); for (let i = N; i >= 0; i--) { const p = top[i]; if (i === N) d += 'L' + r2(p[0]) + ' ' + r2(p[1]); else { const q = top[i + 1]; d += 'Q' + r2((p[0] + q[0]) / 2) + ' ' + r2(Math.min(p[1], q[1]) - 2) + ' ' + r2(p[0]) + ' ' + r2(p[1]); } }
            return [d + 'Z' + tipd, top]; };
          c.b.setAttribute('d', half(Math.PI, TAU, hk > 0.5)[0]); const fr = half(0, Math.PI, hk > 0.5); c.f.setAttribute('d', fr[0]);
          c.hl.setAttribute('d', 'M' + fr[1].slice(2, -2).map(p => r2(p[0]) + ' ' + r2(p[1] + c.H * hk * 0.22)).join('L')); }
        // the jet: a tapered column with a round head (the head pinches off at the top and falls as one big drop)
        const colE = S('path', { fill: WB, stroke: WO, 'stroke-width': 2.4, 'stroke-linejoin': 'round' }, colG), colC = S('path', { fill: WL }, colG), colH = S('path', { fill: 'none', stroke: '#ffffff', 'stroke-width': 3, 'stroke-linecap': 'round', opacity: 0.9 }, colG);
        let headOut = 0;
        const colD = (h, wb, wn, rh, dx) => { rh = Math.min(rh, h / 2.6); const yc = -h + rh, yn = yc + rh * 0.7, X = x => r2(LX + dx + x), Y = y => r2(WY + y);
          return 'M' + X(-wb) + ' ' + Y(0) + 'C' + X(-wb * 0.55) + ' ' + Y(-h * 0.15) + ' ' + X(-wn) + ' ' + Y(-h * 0.42) + ' ' + X(-wn) + ' ' + Y(yn) + 'C' + X(-wn) + ' ' + Y(yn - rh * 0.3) + ' ' + X(-rh) + ' ' + Y(yc + rh * 0.3) + ' ' + X(-rh) + ' ' + Y(yc)
            + 'A' + r2(rh) + ' ' + r2(rh) + ' 0 0 1 ' + X(rh) + ' ' + Y(yc) + 'C' + X(rh) + ' ' + Y(yc + rh * 0.3) + ' ' + X(wn) + ' ' + Y(yn - rh * 0.3) + ' ' + X(wn) + ' ' + Y(yn) + 'C' + X(wn) + ' ' + Y(-h * 0.42) + ' ' + X(wb * 0.55) + ' ' + Y(-h * 0.15) + ' ' + X(wb) + ' ' + Y(0) + 'Z'; };
        function colUpd(w) { if (H2 <= 0 || w < 0) return;
          const up = 1 - Math.pow(1 - cl(w / 0.42, 0, 1), 3), fall = cl((w - HOLD + T2) / 0.45, 0, 1), wob = w > 0.42 && w < HOLD - T2 ? Math.sin(w * 34) * 3 : 0, h = H2 * up * (1 - fall * fall) + wob;
          if (w >= HOLD - T2 && !headOut) { headOut = 1; const rh = WC * 0.62; spawn(LX, WY - H2 + rh, (Rq() - 0.5) * 30, -90 - 60 * km, rh, WY + 4); for (let i = 0; i < 6 + 8 * km; i++) spawn(LX + (Rq() - 0.5) * WC, WY - H2 + rh, (Rq() - 0.5) * (160 + 200 * km), -(60 + Rq() * 200), 2.5 + Rq() * 3.5, WY - 10 + Rq() * 40); }
          if (h < 4) { colE.setAttribute('d', ''); colC.setAttribute('d', ''); colH.setAttribute('d', ''); return; }
          const wb = WC * (1 + 0.7 * fall), wn = WC * 0.42 * (1 - 0.25 * fall), rh = headOut ? wn * 0.95 : WC * 0.62;
          colE.setAttribute('d', colD(h, wb, wn, rh, 0)); colC.setAttribute('d', colD(h * 0.92, wb * 0.4, wn * 0.38, rh * 0.42, -wn * 0.2));
          colH.setAttribute('d', 'M' + r2(LX - wn * 0.62) + ' ' + r2(WY - h * 0.2) + 'L' + r2(LX - wn * 0.62) + ' ' + r2(WY - h + rh * 2.2)); }
        // a rainbow in the spray after a tidal wave
        const bow = k >= 0.88 ? S('g', { opacity: 0 }, scB) : null; if (bow) bow.innerHTML = ['#ff8a8a', '#ffc46a', '#fff07a', '#8fe07a', '#7ac8ff', '#b49cff'].map((c, i) => '<path d="M' + (LX - 300 + i * 9) + ' ' + (WY - 10) + 'A' + (300 - i * 9) + ' ' + (210 - i * 7) + ' 0 0 1 ' + (LX + 300 - i * 9) + ' ' + (WY - 10) + '" fill="none" stroke="' + c + '" stroke-width="9" stroke-opacity="0.55"/>').join('');
        if (bow) scB.insertBefore(bow, water);
        function splashUpd(u, dt) { const w = u - HSTOP; su = u;
          // impact: the foam plate (shown through the freeze), then it spreads + fades into foam on the water
          const fo = u < HSTOP ? cl(u / 0.03, 0, 1) : 1, fs = (0.35 + 0.65 * fo + 0.5 * cl(w / 0.5, 0, 1)) * (0.45 + 0.75 * km);
          foam.setAttribute('transform', 'translate(' + LX + ' ' + (WY + 2) + ') scale(' + r2(fs) + ')'); foam.setAttribute('opacity', r2(fo * cl(1 - (w - 0.15) / 0.35, 0, 1)));
          foamPatch.setAttribute('rx', r2((40 + 60 * km) * cl(w / 0.4, 0, 1))); foamPatch.setAttribute('ry', r2((9 + 12 * km) * cl(w / 0.4, 0, 1))); foamPatch.setAttribute('opacity', r2(0.75 * cl(1 - (w - 0.6) / 1.8, 0, 1) * (w > 0 ? 1 : 0)));
          if (w < 0) return;   // the freeze: nothing else moves yet
          if (!st.fan) { st.fan = 1; const n = Math.round(10 + 40 * km); for (let i = 0; i < n; i++) { const a = -Math.PI / 2 + (Rq() - 0.5) * 2.3, sp = (150 + 380 * km) * (0.4 + Rq() * 0.8); spawn(LX + Math.cos(a) * 12, WY - 6, Math.cos(a) * sp, Math.sin(a) * sp, 2.5 + Rq() * (3 + 4 * km), Math.abs(Math.cos(a) * sp) > 220 ? WY + 50 + Rq() * 90 : WY - 12 + Rq() * 36); } }
          crowns.forEach(c => crownUpd(c, w - c.t0)); colUpd(w - T2);
          srings.forEach(r => { const q = w - r.d0; if (q < 0 || (r.d0 > 0.5 && H2 <= 0)) return; const rr = 14 + (RX - IR - 24) * (1 - Math.exp(-q * 2.2)) * (r.d0 > 0.5 ? 0.7 : 1); r.e.setAttribute('rx', r2(rr)); r.e.setAttribute('ry', r2(rr * 0.2)); r.e.setAttribute('opacity', r2(0.9 * cl(1 - q / 1.5, 0, 1))); r.e.setAttribute('stroke-width', r2(3.5 - 2 * cl(q / 1.5, 0, 1))); });
          for (const q of drops) { if (!q.on) continue; q.vy += 900 * dt; q.x += q.vx * dt; q.y += q.vy * dt;
            if (q.vy > 0 && q.y >= q.ly) { q.on = 0; q.g.style.display = 'none'; land(q.x, q.ly); continue; }
            const sp = Math.hypot(q.vx, q.vy), sx = 1 + Math.min(0.7, sp / 1000); q.g.setAttribute('transform', 'translate(' + r2(q.x) + ' ' + r2(q.y) + ') rotate(' + r2(Math.atan2(q.vy, q.vx) * 57.3) + ') scale(' + r2(sx) + ' ' + r2(1 / sx) + ')'); }
          minis.forEach(o => { const q = su - o.t0; if (q > 0.6) { if (q < 0.7) o.e.setAttribute('opacity', 0); return; } o.e.setAttribute('cx', r2(o.x)); o.e.setAttribute('cy', r2(o.y)); o.e.setAttribute('rx', r2(3 + 20 * q / 0.6)); o.e.setAttribute('ry', r2((3 + 20 * q / 0.6) * 0.28)); o.e.setAttribute('opacity', r2(0.9 * (1 - q / 0.6))); });
          splats.forEach(o => { const q = su - o.t0; if (q > 1.2) { if (q < 1.3) o.e.setAttribute('opacity', 0); return; } const g = cl(q / 0.08, 0, 1); o.e.setAttribute('cx', r2(o.x)); o.e.setAttribute('cy', r2(o.y)); o.e.setAttribute('rx', r2(9 * g)); o.e.setAttribute('ry', r2(3 * g)); o.e.setAttribute('opacity', r2(0.85 * cl(1 - (q - 0.5) / 0.7, 0, 1))); });
          if (bow) bow.setAttribute('opacity', r2(cl((w - 1.3) / 0.9, 0, 1))); }
` + t.slice(b); }
{ const a = t.indexOf('            const ch = u < 0.28 ? Math.sin(u / 0.28'), b = t.indexOf('            fx.sheets.forEach(q =>', a); if (a < 0 || b < a) throw new Error('splash anim'); t = t.slice(0, a) + '            splashUpd(u, dt);\n' + t.slice(b); }
// the sheets thrown at the friends + the spills over the rim in the same water colours
rep("const e0 = S('path', { fill: 'none', stroke: '#ffffff', 'stroke-width': r2(10 + 16 * k),", "const e0 = S('path', { fill: 'none', stroke: '#1a5fb0', 'stroke-width': r2(10 + 16 * k),");
rep("e = S('path', { fill: 'none', stroke: '#8fd8ff', 'stroke-width': r2(6 + 12 * k),", "e = S('path', { fill: 'none', stroke: '#46aef0', 'stroke-width': r2(6 + 12 * k),");
rep("'Z', fill: '#9fe0ff', stroke: '#ffffff', 'stroke-width': 1.4, opacity: 0, transform: 'scale(1 0.01)'", "'Z', fill: '#46aef0', stroke: '#1a5fb0', 'stroke-width': 1.6, opacity: 0, transform: 'scale(1 0.01)'");
// fewer of the generic spray dots (the drops above do that now), no pale bubbles on the screen below a mega splash
rep("ctx.burst(LX, WY - 6, 'drop', Math.round(30 + 170 * k),", "ctx.burst(LX, WY - 6, 'drop', Math.round(8 + 30 * k),");
rep("if (k > 0.5) for (let i = 0; i < Math.round(6 + 30 * (k - 0.5)); i++) { const e = S('circle',", "if (k > 0.65) for (let i = 0; i < Math.round(4 + 14 * (k - 0.65)); i++) { const e = S('circle',");
// you: a squashed moment at the surface through the freeze, then under until the jet has fallen, then up
rep("rings[0].setAttribute('opacity', u < 0.38 ? 0 : 0.85); if (u < 0.38) me.hide(true); else { me.hide(false); me.set(LX, WY + 36 + Math.sin(u * 3) * 2 + (u < 0.6 ? (0.6 - u) * 60 : 0), 128);",
  "rings[0].setAttribute('opacity', u < POP ? 0 : 0.85); if (u < HSTOP) { me.hide(false); me.set(LX, WY + 30, 128); me.pose({ sit: 1, sq: 0.22, armL: 12, armR: 12, close: 0.8, hap: 1 }); } else if (u < POP) me.hide(true); else { me.hide(false); me.set(LX, WY + 36 + Math.sin(u * 3) * 2 + (u < POP + 0.22 ? (POP + 0.22 - u) * 60 : 0), 128);");
// the shake holds through the freeze, then dies away
rep('let sh = st.shake * Math.exp(-u * 4);', 'let sh = u < HSTOP ? st.shake : st.shake * Math.exp(-(u - HSTOP) * 5);');
rep("boosts: 0, bonks: 0, shake: 0, toldPool: 0, k: 0 });", "boosts: 0, bonks: 0, shake: 0, toldPool: 0, k: 0, fan: 0 });");
rep("if (k > 0.7) flash.setAttribute('opacity', r2(Math.max(0, 0.75 - u * 4)));", "if (k > 0.7) flash.setAttribute('opacity', r2(Math.max(0, 0.45 - Math.max(0, u - HSTOP) * 3)));");
// round 2b: the impact frame clean (no white flash, no pale bubbles over the screen); the water thrown at the friends as the same
// drops (no stroked arcs); the drops drawn over the pool's front tubes so the ones flying out to the grass don't vanish behind them
rep("if (k > 0.7) flash.setAttribute('opacity', r2(Math.max(0, 0.45 - Math.max(0, u - HSTOP) * 3)));", "");
{ const a = t.indexOf("if (k > 0.65) for (let i = 0; i < Math.round(4 + 14 * (k - 0.65)); i++) { const e = S('circle',"), b = t.indexOf('\n', a); if (a < 0) throw new Error('bubbles'); t = t.slice(0, a) + t.slice(b + 1); }
{ const a = t.indexOf("friends.filter(fr => !fr.in).forEach(fr => { if (k < 0.3) return; const e0 = S('path'"), b = t.indexOf("        if (k >= 0.4) [-0.8, -0.62", a); if (a < 0 || b < a) throw new Error('sheets'); t = t.slice(0, a) + t.slice(b + 8); }
rep("dropG = S('g', {}, splG);", "dropG = S('g', {}, scF);");
rep("const spawn = (x, y, vx, vy, r, ly) => { const q = drops.find(d => !d.on); if (!q) return; Object.assign(q, { on: 1, x, y, vx, vy, ly });",
  "const spawn = (x, y, vx, vy, r, ly, ns) => { const q = drops.find(d => !d.on); if (!q) return; Object.assign(q, { on: 1, x, y, vx, vy, ly, ns });");
rep("if (q.vy > 0 && q.y >= q.ly) { q.on = 0; q.g.style.display = 'none'; land(q.x, q.ly); continue; }", "if (q.vy > 0 && q.y >= q.ly) { q.on = 0; q.g.style.display = 'none'; if (!q.ns) land(q.x, q.ly); continue; }");
rep("const drops = [...Array(Math.round(24 + 80 * km))]", "const drops = [...Array(Math.round(30 + 110 * km))]");
rep("if (reach > 0) { const vx = tx / T, vy = (ty - 0.5 * 520 * T * T) / T; ctx.burst(LX + Math.sign(tx) * 14, WY - 8, 'drop', Math.round(6 + 26 * reach), { v: Math.hypot(vx, vy), dir: Math.atan2(vy, vx), spread: 0.22, life: T * 1.25, g: 520, k: 1 + 0.5 * k }); }\n            fr.hitAt = t + (fr.in ? 120 : T * 1000);",
  "if (reach > 0) for (let j = 0, n = Math.round(5 + 16 * reach); j < n; j++) { const Tj = T * (0.92 + Rq() * 0.16), ex = tx + (Rq() - 0.5) * 50, ey = ty + (Rq() - 0.5) * 50, vx = ex / Tj, vy = (ey - 0.5 * 900 * Tj * Tj) / Tj; spawn(LX + Math.sign(tx) * 14, WY - 8, vx, vy, 3 + Rq() * (2 + 4 * k), WY + ey + 4, 1); }\n            fr.hitAt = t + HSTOP * 1000 + (fr.in ? 120 : T * 1000);");
// round 2c: a chunkier jet (it read as a thin stick at Big Splash)
rep("WC = 13 + 28 * km;", "WC = 20 + 34 * km;");
rep("const wb = WC * (1 + 0.7 * fall), wn = WC * 0.42 * (1 - 0.25 * fall), rh = headOut ? wn * 0.95 : WC * 0.62;", "const wb = WC * (1.1 + 0.7 * fall), wn = WC * 0.56 * (1 - 0.25 * fall), rh = headOut ? wn * 0.95 : WC * 0.7;");
rep("if (w >= HOLD - T2 && !headOut) { headOut = 1; const rh = WC * 0.62;", "if (w >= HOLD - T2 && !headOut) { headOut = 1; const rh = WC * 0.7;");
// round 2d: the jet's head stays on screen at Tidal Wave; the second crown quicker; you pop up once it has fallen
rep("H2 = k < 0.15 ? 0 : 40 + 290 * Math.min(k, 1.15)", "H2 = k < 0.15 ? 0 : 40 + 215 * Math.min(k, 1.15)");
rep("{ t0: T3, H: H1 * 0.45, R: R1 * 0.72, n: 8, out: 0, on: H2 > 0 }", "{ t0: T3, H: H1 * 0.45, R: R1 * 0.72, n: 8, out: 0, on: H2 > 0, sp: 1.4 }");
rep("crowns.forEach(c => crownUpd(c, w - c.t0));", "crowns.forEach(c => crownUpd(c, (w - c.t0) * (c.sp || 1)));");
rep("POP = (H2 > 0 ? 1.25 : 0.45) + HSTOP", "POP = (H2 > 0 ? T3 + 0.52 : 0.45) + HSTOP");
rep("H2 = k < 0.15 ? 0 : 40", "H2 = k < 0.2 ? 0 : 40");   // no jet at Splish (under 42 km/h), a jet from Splash up
// round 2e: the last pale-glass bits in the water colours: the splash that hits the friend in the pool; the spills over the rim
// lighter, of uneven widths and with round ends, so they read as water running over and not as blue bars on the tubes
rep("fill: '#bfeaff', stroke: '#ffffff', 'stroke-width': 2, opacity: 0, transform: 'translate(' + fr.x", "fill: '#a6e3ff', stroke: '#1a5fb0', 'stroke-width': 2.2, opacity: 0, transform: 'translate(' + fr.x");
rep("d: 'M' + r2(x - 9) + ' ' + r2(y0) + 'Q' + r2(x - 12) + ' ' + r2(y0 + 26) + ' ' + r2(x - 7) + ' ' + r2(y0 + 46) + 'H' + r2(x + 7) + 'Q' + r2(x + 12) + ' ' + r2(y0 + 26) + ' ' + r2(x + 9) + ' ' + r2(y0) + 'Z', fill: '#46aef0', stroke: '#1a5fb0', 'stroke-width': 1.6,",
  "d: (hw => 'M' + r2(x - hw) + ' ' + r2(y0) + 'Q' + r2(x - hw - 3) + ' ' + r2(y0 + 22) + ' ' + r2(x - hw + 2) + ' ' + r2(y0 + 40 + hw) + 'Q' + r2(x) + ' ' + r2(y0 + 50 + hw) + ' ' + r2(x + hw - 2) + ' ' + r2(y0 + 40 + hw) + 'Q' + r2(x + hw + 3) + ' ' + r2(y0 + 22) + ' ' + r2(x + hw) + ' ' + r2(y0) + 'Z')(5 + (i * 5) % 7), fill: '#a6e3ff', stroke: '#46aef0', 'stroke-width': 1.8,");
rep("[-0.8, -0.62, -0.4, -0.2, 0.05, 0.3, 0.5, 0.7, 0.85].slice(0, k > 0.7 ? 9 : 5)", "[-0.78, -0.45, 0.08, 0.36, -0.15, 0.62, 0.84].slice(0, k > 0.7 ? 7 : 4)");
// ---- splash round 3 (the user, 2026-12-06: 'make the splash also cover the entire screen' + 'the characters' reactions don't look
//      like characters, they look like dolls'): a wave that washes over the whole screen (Big Splash and up; half the screen at Splash;
//      a few drops on the screen at Splish), drops left on the screen after it; the friends and you act with the rig's body channels ----
rep("const T2 = 0.16, HOLD = T2 + 0.42 + 0.16, T3 = HOLD + 0.3,", "const CV = k < 0.2 ? 0 : k < 0.4 ? 0.5 : 1, T2 = 0.16, HOLD = T2 + 0.42 + 0.16 + (CV >= 1 ? 0.78 + 0.08 * km : CV > 0 ? 0.25 : 0), T3 = HOLD + (CV >= 1 ? 0.22 : 0.3),");
rep("if (bow) bow.setAttribute('opacity', r2(cl((w - 1.3) / 0.9, 0, 1))); }", "cvUpd(w, dt); if (bow) bow.setAttribute('opacity', r2(cl((w - (CV >= 1 ? CD : 1.3)) / 0.9, 0, 1))); }");
rep("        const shakeG = [scB, scF];", String.raw`        // ---- the wave over the screen: rises from the bottom with a foam crest and spray, holds (bubbles, light patches, streaks
        //      drifting inside), then drains down with drips hanging off its edge; drops stay on the screen and slide down ----
        // round 6 (the user: 'the drop in the pool should make a really huge splash, then that splash goes above the screen and when it
        // starts dropping down it drops down to cover the screen' - an upside-down parabola): a column of water shoots up out of the pool
        // and off the top of the screen (U0), a beat of sky, then it falls back over the screen from the top (F0..F1: its front edge round
        // bulges with fingers, drops ahead of it), hits (jolt), holds to CH, then slides down off the screen by CD
        const U0 = 0.04, F0 = CV >= 1 ? 0.72 : 0.66, F1 = F0 + (CV >= 1 ? 0.26 : 0.24), CR0 = U0, CR1 = F1, CBR = F0 - 0.12, CH = CR1 + (CV >= 1 ? 0.12 + 0.08 * km : 0.1), CD = CH + (CV >= 1 ? 0.55 : 0.5), CTOP = -30, cvId = 'ygpCv' + Math.floor(Rq() * 1e6);
        const cvG = S('g', { style: 'display:none' }, scF), lensG = S('g', {}, scF);
        cvG.innerHTML = '<defs><linearGradient id="' + cvId + 'g" x1="0" y1="0" x2="0" y2="1"><stop offset="0" stop-color="#62c6f8"/><stop offset="0.55" stop-color="#3a9cec"/><stop offset="1" stop-color="#2479d6"/></linearGradient><clipPath id="' + cvId + 'c"><path/></clipPath></defs>';
        const cvClip = cvG.querySelector('clipPath path'), cvBody = S('path', { fill: 'url(#' + cvId + 'g)' }, cvG), cvIn = S('g', { 'clip-path': 'url(#' + cvId + 'c)' }, cvG);
        const cvLight = S('path', { fill: '#a6e3ff', opacity: 0.35 }, cvIn), cvFoam = S('path', { fill: 'none', stroke: '#ffffff', 'stroke-width': 9, 'stroke-linecap': 'round', 'stroke-linejoin': 'round' }, cvG), cvEdge = S('path', { fill: 'none', stroke: WO, 'stroke-width': 3, 'stroke-linejoin': 'round' }, cvG);
        const cvRim = S('path', { fill: 'none', stroke: '#ffffff', 'stroke-width': 5, 'stroke-linecap': 'round', 'stroke-linejoin': 'round', opacity: 0.7 }, cvIn);
        const caus = [...Array(CV > 0 ? 7 : 0)].map(() => ({ e: S('ellipse', { rx: r2(40 + Rq() * 70), ry: r2(12 + Rq() * 18), fill: '#a6e3ff', opacity: 0.3 }, cvIn), x: Rq() * W, y: 30 + Rq() * (H - 60), vx: (Rq() - 0.5) * 70 }));
        const bubs = [...Array(CV > 0 ? 16 : 0)].map(() => ({ e: S('circle', { r: r2(2.5 + Rq() * 6), fill: '#ffffff', 'fill-opacity': 0.25, stroke: '#ffffff', 'stroke-width': 1.6 }, cvIn), x: Rq() * W, y: H * (0.3 + Rq() * 0.9), vy: -(70 + Rq() * 150), ph: Rq() * 6 }));
        const strk = [...Array(CV > 0 ? 6 : 0)].map(() => ({ e: S('path', { fill: 'none', stroke: '#ffffff', 'stroke-width': 3, 'stroke-linecap': 'round', opacity: 0.45 }, cvIn), x: Rq() * W, y: H * Rq(), l: 40 + Rq() * 70 }));
        const nB = 7, blg = [...Array(nB)].map((_, i) => ({ u: (i + 0.5 + (Rq() - 0.5) * 0.3) / nB, r: (0.56 + Rq() * 0.12) / nB, A: 28 + Rq() * 22 }));
        const fng = [...Array(3)].map((_, i, a) => ({ u: (i + 0.3 + Rq() * 0.4) / a.length, w: 11 + Rq() * 5, L: 62 + Rq() * 30 })), hmp = [...Array(9)].map((_, i) => ({ u: (i + 0.5 + (Rq() - 0.5) * 0.3) / 9, r: (0.56 + Rq() * 0.1) / 9, A: 9 + Rq() * 9 }));
        const fdr = [...Array(CV >= 1 ? 14 : CV > 0 ? 7 : 0)].map(() => { const g = S('g', { style: 'display:none' }, cvG), r = 5 + Rq() * 9; cvG.insertBefore(g, cvBody);
          g.innerHTML = '<ellipse rx="' + r2(r) + '" ry="' + r2(r * 1.25) + '" fill="' + WB + '" stroke="' + WO + '" stroke-width="2"/><circle r="' + r2(r * 0.3) + '" cx="' + r2(-r * 0.35) + '" cy="' + r2(-r * 0.4) + '" fill="#ffffff"/>';
          return { g, x: CV >= 1 ? 20 + Rq() * (W - 40) : PX + (Rq() - 0.5) * 0.6 * W, t0: F0 - 0.14 + Rq() * 0.14, v: 700 + Rq() * 300, on: 0 }; });
        const cspr = [...Array(CV >= 1 ? 26 : CV > 0 ? 12 : 0)].map(() => ({ e: S('circle', { r: r2(3 + Rq() * 6), cy: -99, fill: WB, stroke: WO, 'stroke-width': 2 }, cvG), on: 0 }));
        const nL = CV >= 1 ? Math.round(6 + 4 * km) : CV > 0 ? 4 : 3, eTop = y0 => CH + Math.sqrt(cl((y0 - CTOP) / (H + 110 - CTOP), 0, 1)) * (CD - CH);
        const lens = [...Array(nL)].map((_, i) => { const r = 11 + Rq() * 12, g = S('g', { opacity: 0 }, lensG), y0 = CV >= 1 ? 16 + Rq() * (H - 66) : CV > 0 ? H * 0.22 + Rq() * H * 0.5 : H * 0.35 + Rq() * (H * 0.65 - 60);
          g.innerHTML = '<path stroke="#e6f6ff" stroke-opacity="0.5" stroke-linecap="round" fill="none" stroke-width="' + r2(r * 0.7) + '"/><ellipse rx="' + r2(r) + '" ry="' + r2(r * 1.08) + '" fill="#bfe8ff" fill-opacity="0.35"/>'
            + '<path d="M' + r2(-r * 0.86) + ' ' + r2(r * 0.1) + 'A' + r2(r) + ' ' + r2(r * 1.08) + ' 0 0 0 ' + r2(r * 0.86) + ' ' + r2(r * 0.1) + '" fill="none" stroke="#2a86e6" stroke-opacity="0.55" stroke-width="' + r2(r * 0.26) + '" stroke-linecap="round"/>'
            + '<path d="M' + r2(-r * 0.62) + ' ' + r2(-r * 0.2) + 'A' + r2(r * 0.66) + ' ' + r2(r * 0.7) + ' 0 0 1 ' + r2(-r * 0.05) + ' ' + r2(-r * 0.72) + '" fill="none" stroke="#ffffff" stroke-width="' + r2(r * 0.22) + '" stroke-linecap="round"/><circle r="' + r2(r * 0.12) + '" cx="' + r2(r * 0.3) + '" cy="' + r2(-r * 0.5) + '" fill="#ffffff"/>';
          return { g, tr: g.firstChild, r, x: CV > 0 && CV < 1 ? PX + (Rq() - 0.5) * 420 : 30 + Rq() * (W - 60), y0, ta: CV >= 1 ? eTop(y0) : CV > 0 ? CH + 0.06 + Rq() * 0.2 : 0.3 + i * 0.05, v0: 8 + Rq() * 14, a: 40 + Rq() * 110, ph: Rq() * 6, life: 1.0 + Rq() * 0.8 }; });
        let cvSfx = 0, cvHit = 0; const cvB = { x: PX, y: WY, bw: 150, top: WY };
        function cvUpd(w, dt) {
          for (const q of lens) { const tau = w - q.ta; if (tau < 0) continue; if (tau > q.life) { if (!q.gone) { q.gone = 1; q.g.setAttribute('opacity', 0); } continue; }
            const s = q.v0 * tau + 0.5 * q.a * tau * tau, sc = tau < 0.08 ? 1.25 - 0.25 * tau / 0.08 : 1;
            q.g.setAttribute('transform', 'translate(' + r2(q.x + 2 * Math.sin(tau * 5 + q.ph)) + ' ' + r2(q.y0 + s) + ') scale(' + r2(sc) + ')'); q.g.setAttribute('opacity', r2(cl((q.life - tau) / 0.35, 0, 1))); q.tr.setAttribute('d', 'M0 ' + r2(-Math.min(s, 90)) + 'L0 0'); }
          if (CV <= 0) return;
          if (w < CR0 || w > CD + 0.05) { if (cvG.style.display !== 'none') cvG.style.display = 'none'; return; }
          cvG.style.display = ''; if (!cvSfx) { cvSfx = 1; SFX.splash(); } if (!cvHit && w >= CR1 && CV > 0) { cvHit = 1; SFX.splash(); }
          // the up-splash: its top flies up and off the screen, slowing like a thrown ball; its foot lets go of the pool and follows it up
          const tau = w - U0; let body = '', edge = '', rim = '';
          if (w < F0) { const xt = cl(tau / 0.55, 0, 1), xb = cl((tau - 0.2) / 0.42, 0, 1), yT = WY - (WY + 0.6 * H) * xt * (1.6 - 0.6 * xt), yB = WY - (WY + 0.25 * H) * xb * (1.4 - 0.4 * xb);
            const wb0 = (CV >= 1 ? 150 : 105) * (0.85 + 0.25 * cl(tau / 0.15, 0, 1)), wb = wb0 * (1 - 0.55 * xb), wt = wb0 * (1.15 + (CV >= 1 ? 1.9 : 0.8) * xt);
            if (yB + 50 > 0 && yB - yT > 2) { const P = plumeP(yT, yB, wb, wt, w, xb <= 0); body = edge = P[0]; cvFoam.setAttribute('d', P[1]); cvLight.setAttribute('d', plumeP(yT + 0.14 * (yB - yT), yB, wb * 0.5, wt * 0.58, w + 1.7, xb <= 0)[0]); Object.assign(cvB, { bw: wt, top: yT }); }
            else { cvFoam.setAttribute('d', ''); cvLight.setAttribute('d', ''); cvB.top = -999; } }
          // then it comes back down over the screen from the top (all of it from Big Splash up; a smaller lump over the middle at Splash
          // that stops when it hits the screen and slides off)
          else { cvFoam.setAttribute('d', ''); cvLight.setAttribute('d', ''); cvB.top = -999;
            const full = CV >= 1, q = cl((w - F0) / (F1 - F0), 0, 1), qd = cl((w - CH) / (CD - CH), 0, 1);
            let yT, yB; if (full) { yB = w < F1 ? -70 + (H + 140) * (0.35 * q + 0.65 * q * q) : H + 200; yT = w < CH ? -400 : lerp(CTOP, H + 110, qd * qd); }
            else { const hb = 0.75 * H, ys = 0.52 * H; yB = w < CH ? -70 + (ys + 70) * (0.35 * q + 0.65 * q * q) + (w > F1 ? 8 * Math.sin((w - F1) * 30) * Math.exp(-(w - F1) * 12) : 0) : ys + (H - ys + hb + 110) * qd * qd; yT = yB - hb; }
            const F = fallP(-40, W + 40, yT, yB, w); body = F.body; edge = F.bot + F.top; rim = F.botIn + F.topIn; }
          fdr.forEach(q => { const ta = w - q.t0; if (ta < 0 || w > F1 + 0.02) { if (q.on) { q.on = 0; q.g.style.display = 'none'; } return; } const y = -20 + q.v * ta + 700 * ta * ta; if (y > H + 40) return;
            if (!q.on) { q.on = 1; q.g.style.display = ''; } q.g.setAttribute('transform', 'translate(' + r2(q.x) + ' ' + r2(y) + ') scale(' + r2(1 + ta * 1.5) + ')'); });
          cvBody.setAttribute('d', body); cvClip.setAttribute('d', body); cvEdge.setAttribute('d', edge); cvRim.setAttribute('d', rim);
          caus.forEach(c => { c.x += c.vx * dt; if (c.x < -120) c.x += W + 240; if (c.x > W + 120) c.x -= W + 240; c.e.setAttribute('cx', r2(c.x)); c.e.setAttribute('cy', r2(c.y + 6 * Math.sin(w * 3 + c.x * 0.01))); });
          bubs.forEach(b => { b.y += (w < F1 ? 700 : b.vy) * dt; if (b.y < -20) b.y += H + 60; if (b.y > H + 40) b.y -= H + 60; b.e.setAttribute('cx', r2(b.x + 5 * Math.sin(w * 7 + b.ph))); b.e.setAttribute('cy', r2(b.y)); });
          strk.forEach(s => { const fl = w < F1 + 0.08, L = fl ? s.l * 1.8 : s.l; s.y += (fl ? 1100 : -90) * dt; if (s.y < -s.l * 2) s.y += H + s.l * 4; if (s.y > H + s.l) s.y -= H + s.l * 4; s.e.setAttribute('d', 'M' + r2(s.x) + ' ' + r2(s.y) + 'q' + (fl ? 3 : 12) + ' ' + r2(L * 0.5) + ' 0 ' + r2(L)); });
          cspr.forEach((q, i) => { const tl = U0 + 0.03 + 0.2 * i / cspr.length; if (!q.on && w < F0 && cvB.top > -10 && w >= tl) { const x = PX + (Rq() * 2 - 1) * cvB.bw * 0.9; Object.assign(q, { on: 1, t0: w, x, y: cvB.top - 6, vx: (x - PX) * 1.4 + (Rq() - 0.5) * 90, vy: -(200 + Rq() * 300) }); }
            if (q.on === 1) { q.vy += 900 * dt; q.x += q.vx * dt; q.y += q.vy * dt; const g = 1 + (w - q.t0) * 2; if (w - q.t0 > 0.7 || q.y > H + 30) { q.on = 2; q.e.setAttribute('cy', -99); } else { q.e.setAttribute('cx', r2(q.x)); q.e.setAttribute('cy', r2(q.y)); q.e.setAttribute('transform', 'translate(' + r2(q.x * (1 - g)) + ' ' + r2(q.y * (1 - g)) + ') scale(' + r2(g) + ')'); } } }); }
        // the up-splash's outline: a column out of the pool, wider at the top, a crest of round lumps with points; while it still sits in
        // the pool its foot is the front half of the pool's water, then a lumpy tail. Returns [the closed shape, the crest for the foam]
        function plumeP(yT, yB, wb, wt, w, att) { const P = [], C = [], hg = Math.max(1, yB - yT), hw = s => wb + (wt - wb) * Math.pow(s, 1.4) + 6 * Math.sin(s * 8 + w * 13);
          for (let i = 0; i <= 12; i++) { const a = i / 12 * Math.PI; P.push([PX + Math.cos(a) * wb, yB + Math.sin(a) * (att ? 31 : 16 + 30 * Math.abs(Math.sin(i * 1.7 + w * 6)))]); }
          for (let i = 1; i <= 8; i++) P.push([PX - hw(i / 8), yB - hg * i / 8]);
          for (let i = 0; i <= 30; i++) { const u = i / 30, lump = Math.abs(Math.sin(u * Math.PI * 4.5 + w * 2.2)), pt = Math.pow(1 - lump, 10), p = [PX + (u * 2 - 1) * hw(1) * 0.98, yT - 12 * Math.sin(u * Math.PI) - 20 * lump - 26 * pt]; P.push(p); C.push(p); }
          for (let i = 8; i >= 1; i--) P.push([PX + hw(i / 8), yB - hg * i / 8]);
          const mid = (p, q) => r2((p[0] + q[0]) / 2) + ' ' + r2((p[1] + q[1]) / 2), N = P.length; let d = 'M' + mid(P[0], P[1]);
          for (let i = 1; i <= N; i++) { const p = P[i % N]; d += 'Q' + r2(p[0]) + ' ' + r2(p[1]) + ' ' + mid(p, P[(i + 1) % N]); }
          let f = 'M' + r2(C[0][0]) + ' ' + r2(C[0][1]); for (let i = 1; i < C.length - 1; i++) f += 'Q' + r2(C[i][0]) + ' ' + r2(C[i][1]) + ' ' + mid(C[i], C[i + 1]);
          return [d + 'Z', f]; }
        // the falling water between xL..xR, yT..yB: its bottom edge round bulges (points between them) and a few fingers hanging ahead, its
        // top edge (once it slides) trails left behind (tq: how long); at Splash its corners are round. Returns the shape, its edges and rims
        function fallP(xL, xR, yT, yB, w) { const wd = xR - xL, N = Math.round(wd / 3.5), bt = [], tp = [];
          for (let i = 0; i <= N; i++) { const u = i / N, x = xL + wd * u; let b = 0, f = 0, hu = 0;
            for (const q of blg) { const d = (u - q.u) / q.r; if (d * d < 1) b = Math.max(b, q.A * Math.sqrt(1 - d * d)); }
            for (const q of fng) { const d = (u - q.u) * wd / q.w; if (d * d < 1) f = Math.max(f, q.L - q.w + q.w * Math.sqrt(1 - d * d)); }
            for (const q of hmp) { const d = (u - q.u) / q.r; if (d * d < 1) hu = Math.max(hu, q.A * Math.sqrt(1 - d * d)); }
            bt.push([x, yB + Math.max(b, f) + 3 * Math.sin(u * 23 + w * 9)]); tp.push([x, yT - hu + 3 * Math.sin(u * 17 - w * 6)]); }
          const pl = (a, dy) => a.map((p, i) => (i ? 'L' : 'M') + r2(p[0]) + ' ' + r2(p[1] + dy)).join(''), on = yT > -60, bo = yB < H + 120;
          return { body: pl(bt, 0) + pl(tp.slice().reverse(), 0).replace('M', 'L') + 'Z', bot: bo ? pl(bt, 0) : '', top: on ? pl(tp, 0) : '', botIn: bo ? pl(bt, -9) : '', topIn: on ? pl(tp, 9) : '' }; }
        // the friends' (and your) shake-off + laugh, shared
        const shakeOff = (fr, q, E) => { const s = q / 0.55, dec = 1 - s; E.spin = (E.spin || 0) + 34 * Math.sin(q * TAU * 6.5) * dec; E.sq = (E.sq || 0) + 0.07 * Math.sin(q * TAU * 13) * dec; E.earL = 30 * Math.sin(q * TAU * 6.5); E.earR = -E.earL; E.close = 1; E.open = 0.3;
          fr.flT = (fr.flT || 0) - 1 / 60; if (fr.flT <= 0 && s < 0.85) { fr.flT = 0.03; const dir = Rq() < 0.5 ? -1 : 1; spawn(fr.x + (fr.dx || 0) + dir * 16, (fr.in ? WY - 24 : fr.y - 44) + (Rq() - 0.5) * 30, dir * (120 + Rq() * 160), -(60 + Rq() * 180), 2.5 + Rq() * 3, fr.in ? WY + 4 : fr.y + 4); } };
        const laugh = (fr, q, E, i) => { const hp = fr.in ? 0 : Math.max(0, Math.sin(q * TAU / 0.5 + i)), dn = fr.in ? 0 : Math.max(0, -Math.sin(q * TAU / 0.5 + i));
          Object.assign(E, { hap: 1, smile: 1, close: 1, open: 0.8, blush: 0.6, lift: 12 * hp, sq: -0.12 * hp + 0.13 * dn, lean: 5 * Math.sin(q * 9 + i), armL: 150 + 30 * Math.sin(q * 14 + i), armR: 150 - 30 * Math.sin(q * 14 + i), lx: cl((LX - fr.x) / 260, -1, 1) * 0.6 }); };
        const shakeG = [scB, scF];`);
// the friends: hit as the wave passes them (Big Splash and up), no separate drops thrown at them then; no rig states / filters / generic drips
rep("if (reach > 0) for (let j = 0, n = Math.round(5 + 16 * reach)", "if (reach > 0 && CV < 1) for (let j = 0, n = Math.round(5 + 16 * reach)");
{ const a = t.indexOf("            fr.hitAt = t + HSTOP * 1000 + (fr.in ? 120 : T * 1000); fr.knock = fr.in ? k >= 0.5 : k >= 0.7;"), b = t.indexOf("Math.max(0, fr.hitAt - t)); });", a); if (a < 0 || b < a) throw new Error('boom friends');
  t = t.slice(0, a) + "            fr.hitAt = t + HSTOP * 1000 + (fr.in ? 120 : CV >= 1 ? (CR1 - 0.06) * 1000 : T * 1000); fr.knock = fr.in ? k >= 0.5 : k >= 0.7; fr.wetOn = fr.in || k >= 0.3;\n            setTimeout(() => { if (fr.wetOn && fr.knock && !fr.in) SFX.thud(); }, " + t.slice(b); }
{ const a = t.indexOf('          // the friends: look up at you, then the water reaches them'), b = t.indexOf('          if (hit && t - hitAt > 3300 && !st.done)'); if (a < 0 || b < a) throw new Error('friends block');
  t = t.slice(0, a) + String.raw`          // the friends, alive: they cheer and follow you down with their eyes, brace (eyes shut, squashed, leaning away) as the water
          // comes, get hit (squashed + pushed back, or blown off their feet onto their bottoms, turning in the air), shake the water off
          // like a dog, then laugh and hop. All on the rig's own body channels (squash / stretch, lift, lean, spin, face, wet drips)
          const meY = !hit ? lerp(-100, WY + 48, Math.pow(cl((t - fallAt) / (hitAt - fallAt), 0, 1), 2)) : WY;
          friends.forEach((fr, i) => { const c = fr.c, sd = fr.side, ph = i * 1.7, wetK = fr.in || k >= 0.3; let E, dx = 0, dy = 0, rot = 0;
            const u = hit && isFinite(fr.hitAt) ? (t - fr.hitAt) / 1000 : -1, qh = hit ? (t - hitAt) / 1000 : -1;
            if (!hit || u < 0 || !fr.wetOn) {
              if (hit && !wetK) { laugh(fr, qh, E = {}, i); if (qh < POP) Object.assign(E, { close: 0, open: 0.9, ly: -0.2, lx: cl((LX - fr.x) / 260, -1, 1) }); }   // Splish: no water for the friends on the grass: they cheer you
              else { const brace = wetK ? cl((hit ? (CV >= 1 && !fr.in ? (t - hitAt) / 1000 - HSTOP - CBR : 0.3 + (t - fr.hitAt) / 1000) : CV >= 1 && !fr.in ? -1 : (t - hitAt) / 1000 + 0.2) / 0.15, 0, 1) : 0, hp = Math.max(0, Math.sin(ts * 10 + ph)), lu = hit && CV > 0 && !fr.in ? cl(((t - hitAt) / 1000 - HSTOP - 0.04) / 0.12, 0, 1) : 0;
                E = { lx: lerp(cl((LX - fr.x) / 260, -1, 1), cl((PX - fr.x) / 300, -0.6, 0.6), lu), ly: lerp(cl((meY - (fr.y - 70)) / 220, -1, 0.3), -1, lu) * (1 - brace), hap: (1 - brace) * (1 - lu), smile: (1 - brace) * (1 - lu), open: (0.6 + 0.4 * lu) * (1 - brace) + 0.35 * brace, close: 0.95 * brace, sit: fr.in ? 1 : 0,
                  armL: 150 + 25 * Math.sin(ts * 10 + ph), armR: 150 - 25 * Math.sin(ts * 10 + ph), lift: fr.in ? 0 : 9 * hp * (1 - brace) * (1 - 0.7 * lu),
                  sq: (fr.in ? 0.04 * Math.sin(ts * 9 + ph) : hp > 0.15 ? -0.08 * hp : 0.12 * (0.15 - hp) / 0.15) * (1 - brace) + 0.2 * brace, lean: (fr.in ? 6 * Math.sin(ts * 7 + ph) : 0) * (1 - brace) + 9 * sd * brace }; } }
            else if (fr.in) { E = { sit: 1, wet: 1 };
              if (fr.knock) { const F = 0.55 + 0.45 * Math.min(1, k), Hf = 80 + 220 * k;
                if (u < F) { const a = u / F; dy = -Hf * 4 * a * (1 - a); rot = 16 * sd * Math.sin(a * Math.PI);
                  Object.assign(E, { sq: a < 0.5 ? -0.24 * (1 - 2 * a) : -0.14 * (2 * a - 1), spin: 720 * a * sd, open: 1, close: 0, hap: a > 0.25 && a < 0.75 ? 1 : 0, armL: 160 + 40 * Math.sin(u * 30), armR: 160 - 40 * Math.sin(u * 30), ly: a < 0.5 ? -0.6 : 0.4 }); }
                else { const q = u - F; if (!fr.dunk) { fr.dunk = 1; land(fr.x, WY + 2); land(fr.x - 20, WY + 4); for (let j = 0; j < 10; j++) { const a2 = -Math.PI / 2 + (Rq() - 0.5) * 2.2, sp = 140 + Rq() * 160; spawn(fr.x + Math.cos(a2) * 10, WY - 4, Math.cos(a2) * sp, Math.sin(a2) * sp, 2.5 + Rq() * 3, WY - 6 + Rq() * 20); } }
                  dy = q < 0.14 ? 34 * q / 0.14 : 34 * Math.max(0, 1 - (q - 0.14) / 0.22);
                  if (q < 0.36) Object.assign(E, { sq: q < 0.14 ? 0.25 : -0.22, close: 1, open: 0.6 }); else if (q < 0.5) Object.assign(E, { sq: 0.15 * (0.5 - q) / 0.14, open: 0.9 }); else if (q < 1.05) shakeOff(fr, q - 0.5, E); else laugh(fr, q - 1.05, E, i); } }
              else { if (u < 0.12) Object.assign(E, { sq: 0.28, close: 1, open: 0.8, lean: 8 * sd }); else if (u < 0.6) Object.assign(E, { sq: 0.28 * Math.max(0, 1 - (u - 0.12) / 0.2), close: 1, open: 0.5, lean: 8 * sd * (1 - (u - 0.12) / 0.48), htilt: 8 * Math.sin(u * 20) }); else if (u < 1.15) shakeOff(fr, u - 0.6, E); else laugh(fr, u - 1.15, E, i); }
              rings[1].setAttribute('opacity', dy < -12 ? 0 : 0.85); }
            else { E = { wet: Math.max(0, 1 - Math.max(0, u - 2) * 0.3) };
              if (fr.knock) { const F = 0.5, D2 = sd * (20 + 40 * k);
                if (u < F) { const a = u / F; dx = D2 * (1 - (1 - a) * (1 - a)); dy = -(30 + 30 * k) * 4 * a * (1 - a); rot = sd * 22 * Math.sin(a * Math.PI);
                  Object.assign(E, { sq: -0.18, open: 1, close: 0.3, armL: 170 + 30 * Math.sin(u * 35), armR: 170 - 30 * Math.sin(u * 35), spin: sd * 260 * a, ly: -0.3 }); }
                else { const q = u - F; dx = D2;
                  if (q < 0.45) Object.assign(E, { sit: 1, sq: 0.35 * Math.exp(-q * 9) * Math.cos(q * 30) + 0.04, spin: sd * 260 * Math.max(0, 1 - q / 0.3), htilt: 14 * Math.sin(q * 9), close: 0.5, open: 0.35 });
                  else if (q < 1.0) { const g = q - 0.45; Object.assign(E, g < 0.15 ? { sit: 1 - g / 0.15, sq: 0.2, close: 0.7 } : g < 0.42 ? { lift: 20 * Math.sin((g - 0.15) / 0.27 * Math.PI), sq: -0.1, hap: 1, open: 0.5 } : { sq: 0.18 * (1 - (g - 0.42) / 0.13), hap: 1, open: 0.4 }); }
                  else if (q < 1.55) shakeOff(fr, q - 1.0, E); else laugh(fr, q - 1.55, E, i); } }
              else { const D2 = sd * (10 + 14 * k);
                if (u < 0.1) { dx = D2 * 0.4 * u / 0.1; Object.assign(E, { sq: 0.3, close: 1, open: 0.9, lean: 12 * sd }); }
                else if (u < 0.6) { const a = (u - 0.1) / 0.5; dx = D2 * (0.4 + 0.6 * (1 - (1 - a) * (1 - a))); Object.assign(E, { lift: 8 * Math.sin(Math.min(1, a * 1.6) * Math.PI), sq: a < 0.3 ? -0.12 : 0.1 * (1 - a), close: 1, open: 0.6, lean: 12 * sd * (1 - a), armL: 160, armR: 160 }); }
                else if (u < 1.15) { dx = D2; shakeOff(fr, u - 0.6, E); } else { dx = D2; laugh(fr, u - 1.15, E, i); } }
              const pw = cl(u / 0.8, 0, 1) * (0.5 + 0.7 * k); fr.pud.setAttribute('rx', r2(8 + 34 * pw)); fr.pud.setAttribute('ry', r2(2 + 6 * pw)); fr.pud.setAttribute('cx', r2(fr.x + dx * 0.5)); }
            if (fr.wetOn && u >= 0 && CV < 1) { const w2 = cl(u / 0.35, 0, 1); fr.slap.setAttribute('opacity', r2(0.8 * (1 - w2) * (u < 0.35 ? 1 : 0))); fr.slap.setAttribute('transform', 'translate(' + r2(fr.x + dx) + ' ' + r2(fr.y + dy - 30) + ') scale(' + r2(0.6 + 0.8 * w2) + ')'); }
            fr.dx = dx; c.pose(E); c.rot(rot, 50, 92); c.set(fr.x + dx, fr.y + dy, fr.size); });
` + t.slice(b); }
// you: burst up out of the water (stretch, then settle), shake the water off your head, then cheer and giggle, dripping
rep("else { me.hide(false); me.set(LX, WY + 36 + Math.sin(u * 3) * 2 + (u < POP + 0.22 ? (POP + 0.22 - u) * 60 : 0), 128); me.pose({ sit: 1, armL: 130 + 30 * Math.sin(u * 7), armR: 130 - 30 * Math.sin(u * 7), hap: 1, smile: 1, open: 0.5 }); }",
  "else { const q = u - POP, E = { sit: 1, wet: 1 }; me.hide(false); me.set(LX, WY + 36 + Math.sin(u * 3) * 2 + (q < 0.22 ? (0.22 - q) * 60 : 0), 128);\n            if (q < 0.22) Object.assign(E, { sq: -0.22, hap: 1, open: 0.9, close: 0.6, armL: 160, armR: 160 }); else if (q < 0.34) Object.assign(E, { sq: 0.2 * (0.34 - q) / 0.12, open: 0.8 }); else if (q < 0.89) shakeOff(me.fr || (me.fr = { x: LX, in: 1 }), q - 0.34, E); else laugh({ x: LX - 1, in: 1 }, q - 0.89, E, 0);\n            me.pose(E); }");
// the camera shake moves the creatures too (they used to stay still while the scene shook under them)
rep("const sx = (Math.random() - 0.5) * sh, sy = (Math.random() - 0.5) * sh; shakeG.forEach(g => g.setAttribute('transform', 'translate(' + r2(sx) + ' ' + r2(sy) + ')'));",
  "const sx = (Math.random() - 0.5) * sh, sy = (Math.random() - 0.5) * sh; shakeG.forEach(g => g.setAttribute('transform', 'translate(' + r2(sx) + ' ' + r2(sy) + ')')); ctx.crl.style.transform = sh > 0.05 ? 'translate(' + r2(sx / W * 100) + '%,' + r2(sy / H * 100) + '%)' : '';");
// a little longer before the result at the big tiers, so the laugh is seen
rep("if (hit && t - hitAt > 3300 && !st.done)", "if (hit && t - hitAt > Math.max(3300, (POP + (CV >= 1 ? 1.9 : 1.5)) * 1000) && !st.done)");
// a jolt when the wave hits the screen
rep("let sh = u < HSTOP ? st.shake : st.shake * Math.exp(-(u - HSTOP) * 5);", "let sh = (u < HSTOP ? st.shake : st.shake * Math.exp(-(u - HSTOP) * 5)) + (CV > 0 && u - HSTOP > CR1 ? (CV >= 1 ? 9 : 5) * Math.exp(-(u - HSTOP - CR1) * 8) : 0);");
}
// ==== REACT START ====
// ---- the landing, act 2 (user, Dec 7): "after he goes off the ramp ... an animation where he is falling down from the air fast (only if his
//      speed is fast, 100 km/h), after that the pool animation; before he lands we see them play and according to his speed they react:
//      calm, stress and freaked out levels; the freak-out at 100 km/h". Levels follow the splash names the game already shows:
//      calm under 80 (Big Splash and below), stressed 80-99 (Mega Splash), freaked out 100+ (TIDAL WAVE). The free fall and the knock-down come at 90+, the
//      two pool friends thrown at the screen at 100+ (all on the shown, rounded speed).
// birds: on the wing rig an arm raised past ~115 rolls the wing up over the face. In this game "arms up" on a bird (cheering, waving,
//      freaking out, falling) is an excited wing flap out at the sides instead, so you always see its face
const NOTUBE_SRC = fs.readFileSync(new URL('./notube-fn.js', import.meta.url), 'utf8').replace(/^window\.NOTUBE = /, '').trim().replace(/;$/, '');
// no arm tubes (user, Dec 7: "none of them will have arm extensions at all", the extension = "the thing that connects the hand to the body"):
//      every non-bird creature in this game gets a pose filter that keeps each paw within reach of its shoulder (it still points where the
//      pose wants - up, out, down - but stays touching the body), and its upper-arm tube is hidden
rep("    make(ctx) {", "    make(ctx) { { const mk0 = ctx.creature, NOTUBE = " + NOTUBE_SRC + "; ctx.creature = (k, o) => { const c = mk0.call(ctx, k, o); " +
    "if (c.I && c.I.D && c.I.D.wing) { const p0 = c.pose.bind(c), ph = Math.random() * 6; " +
    "c.pose = p => { if (p && (p.armL > 115 || p.armR > 115)) { const f = 80 + 36 * Math.sin(performance.now() / 1000 * 26 + ph); p = Object.assign({}, p); if (p.armL > 115) p.armL = f; if (p.armR > 115) p.armR = f; } return p0(p); }; } " +
    "else { const NT = c.I ? NOTUBE(c.I) : null; if (NT) { const p0 = c.pose.bind(c); c.pose = p => p0(NT(p)); if (c.I.E && c.I.E.armT) c.I.E.armT.forEach(e => e.style.display = 'none'); } } return c; }; }");
// splash names follow the speed you are shown too (99.6 shows "100 km/h", so it is a TIDAL WAVE)
rep("tierOf = v => { let t = TIERS[0];", "tierOf = v => { v = Math.round(v); let t = TIERS[0];");
rep("if (st.v >= 75) setTimeout(", "if (Math.round(st.v) >= 75) setTimeout(");
rep("let tNow = 0, friends = null, pool = null;", "let tNow = 0, friends = null, pool = null, dive = null; " +
    "const WINGED = !!(me.I && me.I.D && me.I.D.wing), HUP = q => WINGED ? { armL: 78 + 38 * Math.sin(q * 26), armR: 78 + 38 * Math.sin(q * 26) } : " +
    "{ armL: 150 + 12 * Math.sin(q * 13), armR: 150 - 12 * Math.sin(q * 13 + 0.6) };");   // paws up by the head; the no-tube filter keeps them on the body
// two friends sit in the pool now (user, Dec 7: "add another character to the pool and he along with the other character in the pool will be
//      tossed out and ours stays"): a 4th friend on the left of the pool (x 274, mirroring the one at 506), with its own water ring
rep("friends = ctx.opponent(3).map(", "friends = ctx.opponent(4).map(");
rep("{ x: 506, y: WY + 36, side: 1, in: 1 }];", "{ x: 506, y: WY + 36, side: 1, in: 1, ri: 1 }, { x: 274, y: WY + 36, side: -1, in: 1, ri: 2 }];");
rep("rings = [LX, 506].map(", "rings = [LX, 506, 274].map(");
rep("rings[1].setAttribute('opacity', 0.85);", "rings[1].setAttribute('opacity', 0.85); rings[2].setAttribute('opacity', 0.85);");
rep("rings[1].setAttribute('opacity', dy < -12 ? 0 : 0.85); }", "rings[fr.ri || 1].setAttribute('opacity', dy < -12 ? 0 : 0.85); }");
// the splash by speed band (user, Dec 7): under 80 no water reaches the screen - just the splash in the pool (column + crown, the
//      "mushroom"), growing with speed, biggest at 70-79; 80-89 that splash plus water splashing onto the screen (a burst of big drops landing
//      on the lens, no wave); 90+ the whole wave comes
//      out of the pool at the camera; only at 100+ do the two friends in the pool fly out with it. All on the shown (rounded) speed.
rep("const CV = k < 0.2 ? 0 : k < 0.4 ? 0.5 : 1,", "const CV = Math.round(v) >= 90 ? 1 : 0, LENS = CV <= 0 && Math.round(v) >= 80,");
rep("CV > 0 ? 4 : 3, eTop", "CV > 0 ? 4 : LENS ? 11 : 0, eTop");
rep("const r = 11 + Rq() * 12, g = S('g', { opacity: 0 }, lensG), y0 = CV >= 1 ? 16 + Rq() * (H - 66) : CV > 0 ? H * 0.22 + Rq() * H * 0.5 : H * 0.35 + Rq() * (H * 0.65 - 60);",
    "const r = LENS ? 15 + Rq() * 17 : 11 + Rq() * 12, g = S('g', { opacity: 0 }, lensG), y0 = CV >= 1 ? 16 + Rq() * (H - 66) : CV > 0 ? H * 0.22 + Rq() * H * 0.5 : H * 0.1 + Rq() * (H * 0.8 - 50);");
rep(": CV > 0 ? CH + 0.06 + Rq() * 0.2 : 0.3 + i * 0.05,", ": CV > 0 ? CH + 0.06 + Rq() * 0.2 : 0.34 + Rq() * 0.32,");
rep("pool = poolScene(); st.phase = 'pool'; windOff();", "windOff(); if (Math.round(st.lipV) >= 90) { dive = diveScene(); st.phase = 'dive'; } else { pool = poolScene(); st.phase = 'pool'; }");
rep("if (st.phase === 'pool') { pool.update(dt, t); return; }", "if (st.phase === 'dive') { if (dive) dive.update(dt, t); return; } if (st.phase === 'pool') { pool.update(dt, t); return; }");
rep("      // ---------- the kiddie pool, side on:", String.raw`      // ---------- sounds of the landing: a falling whistle, yelps (own little synth; off when the yard games are muted) ----------
      let AC2 = null; const NOAC = !(window.AudioContext || window.webkitAudioContext);   // no WebAudio (the Unity app): named game sounds instead
      const snd = () => { try { if (localStorage.getItem('yardgames.v1.mute') === '1') return null; } catch (e) {} try { if (!AC2) AC2 = new (window.AudioContext || window.webkitAudioContext)(); if (AC2.state === 'suspended') AC2.resume(); } catch (e) { return null; } return AC2; };
      function beep(f0, f1, dur, vol, type, delay, nm) { if (NOAC) { if (nm && SFX[nm]) SFX[nm](); return; } const a = snd(); if (!a) return; const t = a.currentTime + (delay || 0), o = a.createOscillator(), g = a.createGain(); o.type = type || 'sine';
        o.frequency.setValueAtTime(f0, t); o.frequency.exponentialRampToValueAtTime(f1, t + dur); g.gain.setValueAtTime(0.0001, t); g.gain.exponentialRampToValueAtTime(vol, t + Math.min(0.06, dur / 4));
        g.gain.setValueAtTime(vol, t + dur * 0.8); g.gain.exponentialRampToValueAtTime(0.0001, t + dur); o.connect(g); g.connect(a.destination); o.start(t); o.stop(t + dur + 0.02); }
      // ---------- the free fall (90+ km/h): you drop through the sky, hands up in the air and legs kicking (no spinning), clouds rushing up past you ----------
      function diveScene() { const T0 = tNow, DUR = 1500, R = rnd(9), gB = S('g', {}, scB), gF = S('g', {}, scF); let done = false;
        scB.style.display = ''; scF.style.display = '';
        gB.innerHTML = '<defs><linearGradient id="ygdSky" x1="0" y1="0" x2="0" y2="1"><stop offset="0" stop-color="#2f7fe0"/><stop offset="0.6" stop-color="#6cbcff"/><stop offset="1" stop-color="#c8ecff"/></linearGradient></defs>'
          + '<rect x="-20" y="-20" width="' + (W + 40) + '" height="' + (H + 40) + '" fill="url(#ygdSky)"/>';
        const cloud = (s, o) => '<g transform="scale(' + r2(s) + ')" fill="#ffffff" opacity="' + o + '"><circle cx="-26" cy="4" r="18"/><circle cx="0" cy="-8" r="25"/><circle cx="27" cy="2" r="19"/><circle cx="10" cy="10" r="18"/><circle cx="-12" cy="11" r="16"/></g>';
        const layer = (n, par, s0, s1, o, spd) => { const L = []; for (let j = 0; j < n; j++) { const e = S('g', {}, par); e.innerHTML = cloud(s0 + R() * (s1 - s0), o); L.push({ e, x: (j + R()) / n * W, y: R() * (H + 300) - 150, spd: spd * (0.8 + R() * 0.4) }); } return L; };
        const far = layer(9, gB, 0.5, 0.9, 0.55, 260), mid = layer(5, gB, 1.2, 1.8, 0.85, 760), near = layer(3, gF, 2.6, 3.6, 0.5, 1700);
        me.hide(false); me.yaw(0); me.depth(0); me.play('idle'); ctx.timer(''); beep(1700, 520, 1.45, 0.07, 'sine', 0, 'whoosh');
        return { update(dt, t) { const u = (t - T0) / DUR, q = (t - T0) / 1000, acc = 1 + 1.2 * cl((u - 0.75) / 0.25, 0, 1);
            [far, mid, near].forEach(L => L.forEach(c => { c.y -= c.spd * acc * dt; if (c.y < -220) { c.y = H + 160 + R() * 120; c.x = R() * W; } c.e.setAttribute('transform', 'translate(' + r2(c.x) + ' ' + r2(c.y) + ')'); }));
            // in from the top, hang mid-screen while the sky rushes past, then drop out of the bottom faster and faster
            const y = u < 0.18 ? lerp(-130, H * 0.56, 1 - Math.pow(1 - u / 0.18, 2)) : u > 0.8 ? H * 0.56 + Math.pow(cl((u - 0.8) / 0.2, 0, 1), 2) * (H * 0.6 + 170) : H * 0.56 + 6 * Math.sin(q * 9);
            me.set(W / 2 + 10 * Math.sin(q * 3) + (Math.random() - 0.5) * 3, y + (Math.random() - 0.5) * 3, 150); me.rot(5 * Math.sin(q * 4), 50, 60);
            me.pose({ ...HUP(q), footL: 3 + 5 * Math.sin(q * 19), footR: 3 - 5 * Math.sin(q * 19), wide: 1, open: 0.9, bristle: 1, earL: 18 * Math.sin(q * 40), earR: -18 * Math.sin(q * 40), sq: -0.06 });
            if (u >= 1 && !done) { done = true; const t0 = performance.now();
              const fade = () => { const w = (performance.now() - t0) / 110; flash.setAttribute('opacity', r2(Math.min(1, w))); if (w < 1) return requestAnimationFrame(fade);
                gB.remove(); gF.remove(); me.rot(0); dive = null; pool = poolScene(); st.phase = 'pool';
                const t1 = performance.now(), out = () => { const v = 1 - (performance.now() - t1) / 280; flash.setAttribute('opacity', r2(Math.max(0, v))); if (v > 0) requestAnimationFrame(out); }; requestAnimationFrame(out); };
              requestAnimationFrame(fade); } } }; }
      // ---------- the kiddie pool, side on:`);
// the pool scene's clock: the friends play first (PLAY), then hear you coming and react (for longer, the faster you come), then you drop in
rep("const T0p = tNow, fallAt = T0p + 380, hitAt = fallAt + 560, fx = { ring: [], drop: [], sheets: [], spills: [] };",
    "const vr = Math.round(v), LV = vr >= 100 ? 2 : vr >= 80 ? 1 : 0, BIG = vr >= 90, PLAY = 1300, T0p = tNow, noticeAt = T0p + PLAY, fallAt = noticeAt + [800, 1100, 1400][LV], hitAt = fallAt + 560, fx = { ring: [], drop: [], sheets: [], spills: [] };\n        const pre = preScene(LV), BIGs = BIG ? bigScene() : null;");
rep("const ts = (t - T0p) / 1000;", "const ts = (t - T0p) / 1000; pre.update(t, dt, hit);");
rep("if (t >= hitAt) { hit = true; boom(t); }", "if (t >= hitAt) { hit = true; pre.commit(); boom(t); }");
// the friends' own reaction pose wins until you land, then hands over (in 0.18 s) to the splash reactions (in ~0.3 s before you land, for the
// small splashes where they brace before the water comes)
rep("fr.dx = dx; c.pose(E); c.rot(rot, 50, 92); c.set(fr.x + dx, fr.y + dy, fr.size); });",
    "{ const PR = pre.friend(fr, i, t, dt); if (PR) { const w = PR.w; const M = {}; for (const kk in PR.E) M[kk] = PR.E[kk] * (1 - w); for (const kk in E) M[kk] = (M[kk] || 0) + E[kk] * w; E = M; dx = lerp(PR.dx, dx, w); dy = lerp(PR.dy, dy, w); rot = lerp(PR.rot, rot, w); } }\n"
  + "            fr.dx = dx; c.pose(E); c.rot(rot, 50, 92); c.set(fr.x + dx, fr.y + dy, fr.size); });");
rep("        function boom(t) {", String.raw`        // ---- before you land: the two friends on the grass play catch over the pool and the one in the pool splashes about (little music notes).
        //      Then they hear you coming (a falling whistle, your shadow growing on the water) and react by your speed:
        //      LV 0 calm: look up, smile and wave (the ball is caught and held).   LV 1 stressed: wide eyes, a frown, an orange "!", a sweat drop,
        //      a step back, trembling (the ball is dropped).   LV 2 freaked out: a red "!!", screaming, teary, fur on end, flailing, jumping about and
        //      running back and forth; the one in the pool bobs up and down trying to get out.
        function preScene(LV) {
          const G = S('g', {}, scF), BG = S('g', {}); scF.insertBefore(BG, scF.firstChild);
          const shad = S('ellipse', { cx: LX, cy: WY - 7, rx: 2, ry: 1, fill: '#0b3a78', opacity: 0 }, scB);
          const fl = friends.find(f => !f.in && f.side < 0), fr2 = friends.find(f => !f.in && f.side > 0), pins = friends.filter(f => f.in);
          const bEl = S('g', {}, BG); bEl.innerHTML = '<ellipse cx="0" cy="12" rx="9" ry="2.5" fill="#000" opacity="0" class="ygsBs"/><g class="ygsBr"><circle r="12" fill="#ffffff" stroke="#c8c0b4" stroke-width="1.2"/><path d="M0 -12A12 12 0 0 1 12 0L0 0Z" fill="#ff7a8a"/><path d="M0 12A12 12 0 0 1 -12 0L0 0Z" fill="#ff7a8a"/><path d="M-12 0A12 12 0 0 1 0 -12L0 0Z" fill="#ffd84a"/><path d="M12 0A12 12 0 0 1 0 12L0 0Z" fill="#5cb8ff"/><circle r="2.6" fill="#ffffff"/></g>';
          const bR = bEl.querySelector('.ygsBr');
          const hand = f => [f.x + (f.rdx || 0) - 4 * f.side, f.y - 116];
          const ball = { st: 'held', by: fl, t0: 0, from: fl, to: fr2, x: 0, y: 0, vx: 0, vy: 0, gy: 0 }; let tossN = 0, s1 = 0, committed = false;
          const mk = (txt, col) => '<text y="0" text-anchor="middle" font-family="Fredoka, Nunito, sans-serif" font-weight="700" font-size="38" fill="' + col + '" stroke="#ffffff" stroke-width="6" paint-order="stroke" stroke-linejoin="round">' + txt + '</text>';
          friends.forEach(fr => { fr.rdx = 0; fr.yw = fr.in ? 0 : fr.side < 0 ? 22 : -22;
            fr.mk = S('g', { opacity: 0 }, G); fr.mk.innerHTML = LV === 2 ? mk('!!', '#ff3d6a') : LV === 1 ? mk('!', '#ff9a1a') : '';
            fr.sw = S('path', { d: 'M0 -7C3 -2 5 1 5 3.5A5 5 0 0 1 -5 3.5C-5 1 -3 -2 0 -7Z', fill: '#bfe8ff', stroke: '#2a86e6', 'stroke-width': 1.4, opacity: 0 }, G); });
          const notes = []; for (let j = 0; j < 4; j++) { const e = S('g', { opacity: 0 }, G); e.innerHTML = '<ellipse cx="0" cy="0" rx="5" ry="3.8" transform="rotate(-20)" fill="#7a3fd0"/><path d="M4.2 -1V-17Q10 -15 11 -9" stroke="#7a3fd0" stroke-width="2.4" fill="none" stroke-linecap="round"/>'; notes.push({ e, t0: -9, x: 0, y: 0 }); }
          let noteN = 0, noteT = 0, splT = 0;
          const eo = x => 1 - (1 - x) * (1 - x);
          return {
            update(t, dt, hit) { const ts = (t - T0p) / 1000, tn = (t - noticeAt) / 1000;
              // the game of catch: a throw every 0.95 s while they haven't noticed you; after that the ball in the air is caught (calm) or dropped
              if (ball.st === 'held') { const h = hand(ball.by); ball.x = h[0]; ball.y = h[1] + 2.5 * Math.sin(ts * 8);
                if (ts >= 0.2 + tossN * 0.95 && t < noticeAt && !hit) { ball.st = 'fly'; ball.t0 = t; ball.from = ball.by; ball.to = ball.by === fl ? fr2 : fl; tossN++; SFX.tap(); }
                if (hit || (LV > 0 && tn > 0.05)) { ball.st = 'fall'; ball.vx = -ball.by.side * 70; ball.vy = -120; ball.gy = ball.by.y + 6; } }
              else if (ball.st === 'fly') { const a = (t - ball.t0) / 800, A = hand(ball.from), B = hand(ball.to);
                if (a < 1) { ball.x = lerp(A[0], B[0], a); ball.y = lerp(A[1], B[1], a) - 500 * a * (1 - a); }
                else if (t < noticeAt + 150 || LV === 0) { ball.st = 'held'; ball.by = ball.to; SFX.tap(); }
                else { ball.st = 'fall'; ball.x = B[0]; ball.y = B[1]; ball.vx = (B[0] - A[0]) / 0.8 * 0.45; ball.vy = 620; ball.gy = ball.to.y + 6; } }
              else if (ball.st === 'fall') { ball.vy += 900 * dt; ball.x += ball.vx * dt; ball.y += ball.vy * dt;
                if (ball.y > ball.gy) { ball.y = ball.gy; if (ball.vy > 140) { ball.vy *= -0.42; ball.vx *= 0.7; SFX.tap(); } else { ball.vy = 0; ball.vx *= Math.exp(-dt * 3); } } }
              bEl.setAttribute('transform', 'translate(' + r2(ball.x) + ' ' + r2(ball.y) + ')'); bR.setAttribute('transform', 'rotate(' + r2(ball.st === 'held' ? 0 : ts * 400 + ball.x * 0.8) + ')');
              // little music notes over them while they play (and on, if they stay calm)
              noteT -= dt; if (!hit && (tn < 0 || LV === 0) && noteT <= 0) { noteT = 0.42; const f = friends[noteN % friends.length], n = notes[noteN % 4]; noteN++; Object.assign(n, { t0: ts, x: f.x + (f.rdx || 0) + (Math.random() - 0.5) * 50, y: f.y - (f.in ? 100 : 140) }); }
              notes.forEach(n => { const a = (ts - n.t0) / 1.0; if (a < 0 || a > 1 || hit) { n.e.setAttribute('opacity', 0); return; } n.e.setAttribute('opacity', r2(Math.sin(a * Math.PI) * 0.9)); n.e.setAttribute('transform', 'translate(' + r2(n.x + 8 * Math.sin(a * 7)) + ' ' + r2(n.y - 40 * a) + ')'); });
              // the one in the pool splashes about (more, and wilder, when freaked out)
              splT -= dt; if (!hit && splT <= 0) { splT = tn > 0 && LV === 2 ? 0.12 : 0.28; ctx.burst(pins[Math.floor(Math.random() * pins.length)].x + (Math.random() < 0.5 ? -24 : 24), WY - 2, 'drop', tn > 0 && LV === 2 ? 3 : 2, { v: tn > 0 && LV === 2 ? 200 : 120, spread: 1.1, life: 0.6, g: 500 }); }
              // they hear you coming: a falling whistle, and the friends' first sound
              if (!s1 && t >= noticeAt) { s1 = 1; const d = (hitAt - noticeAt) / 1000;
                if (LV === 0) { beep(950, 620, d, 0.03, 'sine', 0, 'pop'); beep(620, 900, 0.14, 0.05, 'triangle', 0.12); }
                else if (LV === 1) { beep(1400, 420, d, 0.055, 'sine', 0, 'boing'); beep(420, 230, 0.16, 0.06, 'triangle', 0.2); beep(400, 220, 0.16, 0.05, 'triangle', 0.32); }
                else { beep(1750, 360, d, 0.075, 'sine', 0, 'boing'); [0, 1, 2].forEach(j => { beep(520 + j * 60, 1150 + j * 80, 0.3, 0.045, 'triangle', 0.12 + j * 0.11); beep(560 + j * 50, 1250, 0.34, 0.04, 'triangle', 0.75 + j * 0.1); }); } }
              // your shadow on the water, growing as you come down
              const fs = hit ? 0 : Math.pow(cl((t - noticeAt) / (hitAt - noticeAt), 0, 1), 1.6); shad.setAttribute('rx', r2(3 + 46 * fs)); shad.setAttribute('ry', r2(1 + 9 * fs)); shad.setAttribute('opacity', r2(0.34 * fs));
              // "!" / "!!" over their heads, a sweat drop
              friends.forEach((fr, i) => { const show = !hit && tn > 0.08 && LV > 0, x = fr.x + (fr.rdx || 0), top = fr.y - (fr.in ? 112 : 150);
                if (show) { const a = cl((tn - 0.08) / 0.14, 0, 1), sc = (a < 1 ? 0.4 + 0.9 * eo(a) : 1) * (LV === 2 ? 1 + 0.08 * Math.sin(ts * 30 + i) : 1), jx = LV === 2 ? 3 * Math.sin(ts * 41 + i * 2) : 0;
                  fr.mk.setAttribute('opacity', 1); fr.mk.setAttribute('transform', 'translate(' + r2(x + jx) + ' ' + r2(top - 6 * Math.abs(Math.sin(ts * 6 + i))) + ') scale(' + r2(sc) + ')');
                  const P = LV === 2 ? 0.42 : 0.9, ph = ((ts + i * 0.31) % P) / P, sx = (fr.in ? 26 : 34) * (i % 2 ? 1 : -1), out = LV === 2 ? 26 * ph : 4 * ph;
                  fr.sw.setAttribute('opacity', r2(Math.sin(ph * Math.PI) * 0.95)); fr.sw.setAttribute('transform', 'translate(' + r2(x + sx + Math.sign(sx) * out) + ' ' + r2(top + 48 + (LV === 2 ? -10 * Math.sin(ph * Math.PI) + 18 * ph : 16 * ph)) + ') scale(' + r2(LV === 2 ? 1.2 : 1.05) + ')'); }
                else { fr.mk.setAttribute('opacity', 0); fr.sw.setAttribute('opacity', 0); } }); },
            commit() { committed = true; friends.forEach(fr => { if (!fr.in) fr.x += fr.rdx || 0; fr.rdx = 0; fr.c.yaw(fr.in ? 0 : fr.side < 0 ? 22 : -22); }); },
            // each friend's pose before you land (and the blend weight w toward the splash reactions)
            friend(fr, i, t, dt) { const w = k < 0.4 ? cl((t - (hitAt - 250)) / 300, 0, 1) : cl((t - hitAt) / 180, 0, 1); if (w >= 1) return null;
              const ts = (t - T0p) / 1000, ph = i * 1.7, sd = fr.side, tn = (t - noticeAt) / 1000, nw = cl(tn / 0.25, 0, 1);
              const falling = t >= fallAt, meYn = lerp(-100, WY + 48, Math.pow(cl((t - fallAt) / (hitAt - fallAt), 0, 1), 2));
              const lookX = cl((LX - fr.x) / 260, -1, 1), lookY = falling ? cl((meYn - (fr.y - 70)) / 220, -1, 0.3) : -1;
              const bl = [cl((ball.x - fr.x) / 260, -1, 1), cl((ball.y - (fr.y - 80)) / 200, -1, 1)], holds = ball.st === 'held' && ball.by === fr, catching = ball.st === 'fly' && ball.to === fr && t - ball.t0 > 480;
              let Ep, Er, dx = 0, dy = 0, rot = 0;
              if (fr.in) Ep = { sit: 1, hap: 1, smile: 1, open: 0.6, armL: 95 + 55 * Math.sin(ts * 9 + ph), armR: 95 - 55 * Math.sin(ts * 9 + ph), lean: 5 * Math.sin(ts * 5 + ph), sq: 0.05 * Math.sin(ts * 9), lx: bl[0], ly: bl[1] };
              else { const up = holds || catching, hp = Math.abs(Math.sin(ts * 6 + ph)); Ep = { hap: 1, smile: 1, open: 0.45, lift: 5 * hp, sq: -0.04 * hp, armL: up ? 172 : 120 + 20 * Math.sin(ts * 5 + ph), armR: up ? 172 : 120 - 20 * Math.sin(ts * 5 + ph), lx: bl[0], ly: bl[1] }; }
              if (LV === 0) Er = { hap: 0.8, smile: 1, open: 0.35, blush: 0.4, lx: lookX, ly: lookY, sit: fr.in ? 1 : 0, lift: fr.in ? 0 : 6 * Math.abs(Math.sin(ts * 7 + ph)),
                armL: holds ? 172 : 165 + 22 * Math.sin(ts * 13 + ph), armR: holds ? 172 : fr.in ? 165 - 22 * Math.sin(ts * 13 + ph) : 118 };
              else if (LV === 1) { const tr = Math.sin(ts * 46 + ph); Er = { wide: 0.75, open: 0.55, frown: 0.7, lx: lookX, ly: lookY, sit: fr.in ? 1 : 0, armL: 150, armR: 150, sq: 0.1, htilt: 3.5 * tr, lean: (fr.in ? 0 : 7 * sd) + 1.5 * tr };
                if (!fr.in) dx = sd * 20 * eo(cl(tn / 0.45, 0, 1)); else dy = 7 * cl(tn / 0.4, 0, 1); }
              else { const fa = Math.sin(ts * 24 + ph), jp = Math.abs(Math.sin(ts * 10.5 + ph)), go = cl(tn / 0.35, 0, 1);
                Er = { wide: 1, open: 1, frown: 0.35, teary: 0.7, bristle: 1, lx: lookX + 0.3 * Math.sin(ts * 7 + ph), ly: lookY, sit: fr.in ? 1 : 0,
                  armL: 165 + 50 * fa, armR: 165 - 50 * fa, lift: (fr.in ? 14 : 24) * jp, sq: jp > 0.6 ? -0.14 : 0.12 * (0.6 - jp), htilt: 9 * Math.sin(ts * 17 + ph), earL: 16 * fa, earR: -16 * fa };
                rot = 6 * Math.sin(ts * 12 + ph) * go;
                if (!fr.in) { dx = sd * (26 * eo(go) + 22 * Math.sin(ts * 6.5 + ph) * go); const yt = tn > 0.1 && !committed ? (Math.cos(ts * 6.5 + ph) * sd > 0 ? 55 : -55) : (sd < 0 ? 22 : -22); fr.yw += (yt - fr.yw) * (1 - Math.exp(-dt * 10)); fr.c.yaw(fr.yw); } }
              const E = tn < 0 ? Ep : (() => { const M = {}; for (const kk in Ep) M[kk] = Ep[kk] * (1 - nw); for (const kk in Er) M[kk] = (M[kk] || 0) + Er[kk] * nw; return M; })();
              dx *= nw; dy *= nw; rot *= nw; if (!committed) fr.rdx = dx; else dx = 0;
              return { E, dx, dy, rot, w }; } }; }
        function boom(t) {`);
// ---- no spinning in the air (user, Dec 7: "do not make him spin 360, he is falling, his hands in the air and legs moving"): off the ramp,
//      in the free fall and dropping into the pool you go hands up, legs kicking, a little sway; no cannonball curl, no flips
rep("else if (st.phase === 'fly') E = st.lipV >= 75 ? { sit: 1, armL: 12, armR: 12, open: 0.6, hap: 1, smile: 1, sq: 0.08, close: 0.4 } : { sit: 0.6, armL: 165, armR: 165, open: 0.9, hap: 1, smile: 1, lean: -0.5, footL: 2, footR: 2 };",
    "else if (st.phase === 'fly') { const q = (t - st.tf) / 1000; E = { sit: 0.3, ...HUP(q), open: 0.9, hap: 1, smile: 1, lean: -0.5, footL: 3 + 5 * Math.sin(q * 19), footR: 3 - 5 * Math.sin(q * 19) }; }");
rep("(st.lipV >= 75 ? Math.min(360, (t - st.tf) / 1000 * 1.6 * 360) : cl(-st.vh / 18, -20, 24))", "cl(-st.vh / 18, -20, 24)");
rep("ctx.toast('Cannonball!', W / 2, 150, '#ffffff')", "ctx.toast('Wheee!', W / 2, 150, '#ffffff')");
rep("me.rot(v >= 75 ? u * 540 : 0, 50, 62); me.pose(v >= 75 ? { sit: 1, armL: 12, armR: 12, sq: 0.08, close: 0.4, open: 0.6, hap: 1 } : { armL: 165, armR: 165, open: 0.9, hap: 1, footL: 2, footR: 2 });",
    "me.rot(4 * Math.sin(ts * 9), 50, 62); me.pose({ ...HUP(ts), open: 0.9, wide: vr >= 80 ? 0.8 : 0, hap: vr >= 80 ? 0 : 1, footL: 3 + 5 * Math.sin(ts * 19), footR: 3 - 5 * Math.sin(ts * 19) });");
// ---- 90+ km/h: hooks into the pool scene
rep("if (t >= hitAt) { hit = true; pre.commit(); boom(t); }", "if (t >= hitAt) { hit = true; pre.commit(); boom(t); if (BIGs) BIGs.afterBoom(); }");
rep("pre.update(t, dt, hit);", "pre.update(t, dt, hit); if (BIGs) BIGs.frame(t, dt);");
rep("fr.dx = dx; c.pose(E); c.rot(rot, 50, 92); c.set(fr.x + dx, fr.y + dy, fr.size); });", "if (BIGs && BIGs.own(fr, t)) return; fr.dx = dx; c.pose(E); c.rot(rot, 50, 92); c.set(fr.x + dx, fr.y + dy, fr.size); });");
// the two on the grass: knocked flat by the water, lying dazed until it has drained, back up with a hop, shake off, cheer
rep("if (fr.knock) { const F = 0.5, D2 = sd * (20 + 40 * k);", String.raw`if (BIG) { const D2 = sd * 34, GU = Math.max(1.2, CD - CR1 + 0.06 + 0.45);
                if (u < 0.35) { const a = u / 0.35, e = 1 - (1 - a) * (1 - a); dx = D2 * e; dy = -26 * Math.sin(a * Math.PI); rot = sd * 86 * e;
                  Object.assign(E, { open: 1, wide: 1, close: 0, armL: 170 + 25 * Math.sin(u * 40), armR: 170 - 25 * Math.sin(u * 40), footL: 5, footR: 5, sq: -0.12 }); }
                else if (u < GU) { const q = u - 0.35; dx = D2; rot = sd * (86 + 7 * Math.exp(-q * 9) * Math.cos(q * 30));
                  Object.assign(E, { close: q < 0.45 ? 0.95 : 0.55 + 0.2 * Math.sin(q * 5), open: 0.3, cross: 0.6, armL: 105 + 8 * Math.sin(q * 4), armR: 105, footL: 2 * Math.sin(q * 3), sq: 0.05 }); }
                else if (u < GU + 0.35) { const a = (u - GU) / 0.35, e = a * a * (3 - 2 * a); dx = D2; rot = sd * 86 * (1 - e); dy = -20 * Math.sin(a * Math.PI);
                  Object.assign(E, { open: 0.5, armL: 120 + 50 * a, armR: 120 + 50 * a, sq: a < 0.5 ? -0.1 : 0.12 * (1 - a) }); }
                else if (u < GU + 0.9) { dx = D2; shakeOff(fr, u - GU - 0.35, E); }
                else { dx = D2; laugh(fr, u - GU - 0.9, E, i); if (!fr.said) { fr.said = 1; BIGs.say(fr.x + D2, fr.y - 150, i ? 'Yay!' : 'Again!'); } } }
              else if (fr.knock) { const F = 0.5, D2 = sd * (20 + 40 * k);`);
rep("        function boom(t) {", String.raw`        // ---- 90+ km/h (user, Dec 7: "the characters inside the pool also get launched at the screen with the water, then they all have an
        //      entering animation to the screen and say Yay; the ones outside the pool are knocked flat by the force of the water, then get
        //      back up"): the two friends in the pool (not you: you stay in the pool and pop up as usual) shoot up with the column of water and off the top (U0..F0), come back down at the
        //      camera with the falling water, splat on the screen as it hits (F1: squashed, cheeks puffed, eyes squeezed), slide down off it
        //      with the water (CH..CD), then jump back in close to the camera and cheer with speech bubbles. They ride on a layer above the
        //      water (and the pool's front), the bubbles on one above them; both under the HUD.
        function bigScene() {
          const stg = ctx.crl.parentNode, hudEl = stg.querySelector('.yg-hud'), LS = 'position:absolute;left:0;top:0;width:100%;height:100%;pointer-events:none;overflow:hidden;';
          const FL = document.createElement('div'); FL.className = 'yg-layer yg-crl'; FL.style.cssText = LS; stg.insertBefore(FL, hudEl);   // yg-crl: a creature layer (the Unity app draws only the stage's svgs and these)
          const FS = S('svg', { viewBox: '0 0 ' + W + ' ' + H, preserveAspectRatio: 'none', style: LS }); stg.insertBefore(FS, hudEl);
          const LAUNCH = vr >= 100, pinL = friends.find(f => f.in && f.side < 0), pinR = friends.find(f => f.in && f.side > 0), A = [{ c: pinL.c, fr: pinL, x0: pinL.x, y0: pinL.y, xE: W * 0.24, sd: -1, say: 'YAY!', sayAt: 0.3 }, { c: pinR.c, fr: pinR, x0: pinR.x, y0: pinR.y, xE: W * 0.76, sd: 1, say: 'Woohoo!', sayAt: 0.5 }];
          const bubbles = [];
          function bubble(x, y, txt) { const g = S('g', { opacity: 0 }, FS), w = 26 + 14 * txt.length;
            g.innerHTML = '<rect x="' + (-w / 2) + '" y="-46" width="' + w + '" height="40" rx="17" fill="#ffffff" stroke="#4a1a73" stroke-width="3"/><path d="M-8 -7.5L0 7L8 -7.5" fill="#ffffff" stroke="#4a1a73" stroke-width="3" stroke-linejoin="round"/><path d="M-6.4 -6.2H6.4" stroke="#ffffff" stroke-width="4"/>'
              + '<text y="-17" text-anchor="middle" font-family="Fredoka, Nunito, sans-serif" font-weight="700" font-size="24" fill="#4a1a73">' + txt + '</text>';
            const b = { g, x, y, t0: tNow }; bubbles.push(b); beep(700 + 120 * bubbles.length, 1100 + 120 * bubbles.length, 0.16, 0.045, 'triangle', 0, 'pop'); return b; }
          function fly(a, t) { const w = (t - hitAt) / 1000 - HSTOP, c = a.c; if (w < U0) return false;
            if (!a.on) { a.on = 1; FL.appendChild(c.host); c.hide(false); c.yaw(0); c.depth(a.sd < 0 ? 2 : 1); rings[a.fr.ri].setAttribute('opacity', 0); }
            const EN = CD + 0.3, kick = { footL: 3 + 5 * Math.sin(w * 19 + a.sd), footR: 3 - 5 * Math.sin(w * 19 + a.sd) }; let x, y, s, r = 0, E;
            if (w < F0) { const p = (w - U0) / (F0 - U0), e = 1 - Math.pow(1 - p, 1.6); x = a.x0 + a.sd * 50 * p; y = lerp(a.y0, -300, e); s = lerp(128, 180, p); r = a.sd * 10 * Math.sin(p * Math.PI);
              E = Object.assign({ wet: 1, wide: 1, open: 1, armL: 166 + 22 * Math.sin(w * 16), armR: 166 - 22 * Math.sin(w * 16) }, kick); }
            else if (w < F1) { const p = (w - F0) / (F1 - F0); x = lerp(a.x0 + a.sd * 50, a.xE + a.sd * 10, p); y = lerp(-320, H + 20, Math.pow(p, 1.25)); s = lerp(180, 430, Math.pow(p, 1.4)); r = -a.sd * 6 * p;
              E = Object.assign({ wet: 1, wide: 1, open: 1, armL: 105, armR: 105 }, kick); }
            else if (w < CH) { const d = w - F1, im = Math.exp(-d * 12) * Math.cos(d * 38); x = a.xE + a.sd * 10; y = H + 20 + 10 * d; s = 430 + 14 * im; r = -a.sd * 6;
              E = { wet: 1, sq: 0.26 + 0.12 * im, puff: 1, sqz: 1, open: 0.25, armL: 100, armR: 100, footL: 2, footR: 2 }; }
            else if (w < CD + 0.1) { const p = (w - CH) / (CD - CH); x = a.xE + a.sd * 10; y = H + 24 + (H + 480) * Math.pow(p, 1.8); s = 430; r = a.sd * (-6 + 14 * p);
              E = { wet: 1, sq: 0.24 - 0.1 * p, puff: 1, sqz: 1, open: 0.25, armL: 100 + 40 * p, armR: 100 + 40 * p }; }
            else if (w < EN) { c.hide(true); return true; }
            else { const e = w - EN, b = cl(e / 0.42, 0, 1), yE = H + 46; c.hide(false); x = a.xE; s = 236;
              if (b < 1) { y = lerp(H + 300, yE, 1 - Math.pow(1 - b, 3)) - 50 * Math.sin(b * Math.PI); E = { wet: 1, sq: -0.15 * (1 - b), hap: 1, smile: 1, open: 0.9, armL: 170, armR: 170 }; }
              else { const h = e - 0.42, hp = Math.abs(Math.sin(h * 7 + a.sd)); y = yE - 16 * hp;
                E = { wet: Math.max(0, 1 - h * 0.4), hap: 1, smile: 1, open: 0.85, blush: 0.5, sq: hp < 0.2 ? 0.1 : -0.06 * hp, armL: 162 + 18 * Math.sin(h * 12 + a.sd), armR: 162 - 18 * Math.sin(h * 12 + a.sd) }; }
              if (!a.b && e >= a.sayAt) a.b = bubble(x, yE - 236 * 0.93 - 8, a.say); }
            c.pose(E); c.rot(r, 50, 60); c.set(x, y, s); return true; }
          return {
            own: (fr, t) => LAUNCH && (fr === pinL ? fly(A[0], t) : fr === pinR ? fly(A[1], t) : false), afterBoom() { if (LAUNCH) { pinL.knock = 0; pinR.knock = 0; } }, say: (x, y, txt) => bubble(x, y, txt),
            frame(t, dt) { FL.style.transform = FS.style.transform = ctx.crl.style.transform;
              bubbles.forEach((b, j) => { const a = (t - b.t0) / 1000, p = cl(a / 0.28, 0, 1), sc = p < 1 ? 0.3 + 0.7 * p + 0.25 * Math.sin(p * Math.PI) : 1;
                b.g.setAttribute('opacity', r2(Math.min(1, a / 0.08))); b.g.setAttribute('transform', 'translate(' + r2(b.x) + ' ' + r2(b.y - 4 * Math.sin(a * 4 + j)) + ') scale(' + r2(sc) + ')'); }); } }; }
        function boom(t) {`);
// ==== REACT END ====
// ---- the edges (the user, Dec 7: "make the slide a bit wider and raise its sides: right now you see the things at the sides
//      'above' the slide, especially the log and the sandbox"): measured before, a thing in an edge lane stood 36 px from the
//      wall (a sandbox reached over the far wall's rail), the near wall was drawn under the things ahead of you (so a bucket or a
//      sandbox in the near lane sat on top of it), and the log and the plank ran out over both walls (95% of the width + their
//      round ends). Now: the chute 15% wider (HW 108 -> 124) with the lanes at 0.6 instead of 0.667 of it (74 px apart, was 72),
//      so the extra width goes to the edges (50 px to each wall); the walls 40 high instead of 30; the near wall drawn over
//      everything on the chute (it is the nearest thing to you); the log and the plank 86% / 88% of the width, inside the walls.
rep(", HW = 108;", ", HW = 124;");
rep("const LANES = [-0.667, 0, 0.667];", "const LANES = [-0.6, 0, 0.6];");
rep("LMAX = 0.667,", "LMAX = 0.6,");
rep("for (const lb of [-1 / 3, 1 / 3])", "for (const lb of [-0.3, 0.3])");
rep("RH = 40, SH = 56, WH = 30,", "RH = 40, SH = 56, WH = 40,");
rep("gNear = S('g', {}, wF), gEndF = S('g', {}, wF), gFront = S('g', {}, wF),", "gFront = S('g', {}, wF), gNear = S('g', {}, wF), gEndF = S('g', {}, wF),");
rep("const a = G3(0, -HW * 0.95, 9), b = G3(0, HW * 0.95, 9);", "const a = G3(0, -HW * 0.86, 9), b = G3(0, HW * 0.86, 9);");
rep("ramp: () => { const w = 0.95 * HW,", "ramp: () => { const w = 0.88 * HW,");
// ---- the camera holds still across the lanes (the user, Dec 7: "when we move lanes the camera moves, I don't want that"):
//      it followed 60% of the lane you were in, so every lane change slid the whole view sideways; now it stays on the chute's
//      middle line and only the rider moves. (It still goes down the chute with you, up over a log and out for the drop.)
rep("st.lc = fly ? st.lc : 0.6 * st.l;", "st.lc = 0;");
//      With the view still, the rider crosses 2.5 times as much of the screen between the edge lanes (74 px of chute, was 30
//      on the screen), so the ride is framed a little to the right and lower (RIDE0 / RIDE1, by 38-48 px and 15 px): measured on
//      a 844 x 390 phone, the rider in the near lane stood over the left arrow and in the far lane under the title; now 30+ px
//      clear of the arrow, and right of the title. Mostly to the right because the chute runs out at the bottom-right corner:
//      down costs 2.7 times as much of the view ahead. The flight off the lip keeps C0 / C1 (the landing is framed for them).
rep("const C0 = [165, 135], C1 = [140, 132], Z0 = 0.9;", "const C0 = [165, 135], C1 = [140, 132], RIDE0 = [213, 155], RIDE1 = [198, 152], Z0 = 0.9;");
rep("cx: C0[0], cy: C0[1],", "cx: RIDE0[0], cy: RIDE0[1],");
rep("const ct = [lerp(C0[0], C1[0], fk), lerp(C0[1], C1[1], fk)];", "const A = fly ? C0 : RIDE0, B = fly ? C1 : RIDE1, ct = [lerp(A[0], B[0], fk), lerp(A[1], B[1], fk)];");
// ---- the speed meter back, below (the user, Dec 8: "please add the speed meter below"; it went on Dec 6): the game's own
//      gauge (the arc filling to 110 km/h, the speed, KM/H, the splash you'd make now in the pill under it), bottom left
//      under the left arrow, where it hides nothing ahead of you (the chute runs to the bottom right). It shows the speed
//      rounded, as the landing counts it, so the pill names the landing you get (99.6 shows 100, TIDAL WAVE!), and it
//      changes only when that number does (a few times a second; Unity redraws the meter only then). Not the progress map.
//      Hidden before the start, as the HUD was; gone with the slide when the landing scene comes in.
{ const a = t.indexOf('      // speed: lines streaming past'); if (a < 0) throw new Error('meter spot');
  t = t.slice(0, a) + String.raw`      // ---------- HUD: the speed meter (bottom left, under the left arrow) ----------
      const sp = S('g', { transform: 'translate(66 ' + (H - 58) + ')' }, hud); S('rect', { x: -52, y: -50, width: 104, height: 72, rx: 24, fill: '#ffffff', opacity: 0.94, stroke: '#4a1a73', 'stroke-width': 2.5 }, sp);
      const ARC = 'M-36 4A36 36 0 0 1 36 4', arcL = Math.PI * 36; S('path', { d: ARC, fill: 'none', stroke: '#ece6fa', 'stroke-width': 9, 'stroke-linecap': 'round' }, sp);
      const spArc = S('path', { d: ARC, fill: 'none', stroke: '#5cc87a', 'stroke-width': 9, 'stroke-linecap': 'round', 'stroke-dasharray': '0 999' }, sp);
      const spTx = S('text', { y: 0, 'text-anchor': 'middle', 'font-family': 'Fredoka, sans-serif', 'font-weight': 700, 'font-size': 25, fill: '#4a1a73' }, sp); spTx.textContent = '0';
      S('text', { y: 15, 'text-anchor': 'middle', 'font-family': 'Nunito, sans-serif', 'font-weight': 800, 'font-size': 9.5, fill: '#8a6ab0', 'letter-spacing': 1 }, sp).textContent = 'KM/H';
      const tierG = S('g', { transform: 'translate(0 36)' }, sp), tierR = S('rect', { x: -48, y: -10, width: 96, height: 20, rx: 10, fill: '#bfe8ff', stroke: '#4a1a73', 'stroke-width': 2 }, tierG), tierTx = S('text', { y: 4.5, 'text-anchor': 'middle', 'font-family': 'Fredoka, sans-serif', 'font-weight': 700, 'font-size': 12, fill: '#4a1a73' }, tierG);
      let spK = -1; function meter(v) { const k = Math.round(v); if (k === spK) return; spK = k; const tr = tierOf(k);
        spArc.setAttribute('stroke-dasharray', r2(arcL * cl(k / 110, 0, 1)) + ' 999'); spArc.setAttribute('stroke', k < 42 ? '#5cc87a' : k < 60 ? '#3fc0d8' : k < 80 ? '#ffb020' : k < 100 ? '#ff7a3a' : '#ff4d8a');
        spTx.textContent = String(k); if (tierTx.textContent !== tr[1]) { tierTx.textContent = tr[1]; tierR.setAttribute('fill', tr[2]); } }
` + t.slice(a); }
rep("function hud_(dt, t) { const v = st.v; hud.style.opacity", "function hud_(dt, t) { const v = st.v; meter(v); hud.style.opacity");
rep("[slideBg, wL, skyR, wB, wF, speedL].forEach(e => e.style.display = 'none');", "[slideBg, wL, skyR, wB, wF, speedL, hud].forEach(e => e.style.display = 'none');");
// ---- round 4 (the user, Dec 8) ----
//  "make the sled wider by 15% and also the columns ... the obstacles on it wide spread (they also look like they don't fit
//  the sled's texture, weird items put on it)"; "make the ramps higher and not on all the board, right after a ramp the huge
//  log on all the sled, the ramp can take 1-3 columns"; "make the run much longer, like 3 km"; "when we get the speed boost
//  ... for a second a fast speed as if we picked up nitro ... the 3 arrows boost doesn't fit the sled at all, looks dropped,
//  too short"; "the end ramp: customise it, a huge arrow that spans the entire board"; "some puddles did not really boost my
//  speed, and the arrow boost went up but then gradually down".
// the chute 15% wider (124 -> 143 px half width), the lanes with it (86 px apart, was 74)
rep(", HW = 124;", ", HW = 143;");
// 3000 m (the metres shown are 14.4 px each): 43200 px, the sections stretched with it; nothing in the last 1150 px (the end)
rep("LEN = 22800, RS = LEN - 370", "LEN = 43200, RS = LEN - 370");
rep("const SECT = [[0, 'meadow'], [4560, 'garden'], [9690, 'farm'], [14820, 'sprinkle'], [19660, 'final']]", "const SECT = [[0, 'meadow'], [7400, 'garden'], [16500, 'farm'], [26000, 'sprinkle'], [35000, 'final']]");
{ const n = t.split('RS - 600').length - 1; if (n !== 2) throw new Error('RS - 600 x' + n); t = t.split('RS - 600').join('RS - 1150'); }
// speed: what a boost gives stays (no bleeding back down to the slide's own speed), from at least that speed (a puddle after a
// bump still lifts you above it); only things you hit take speed away
rep("VMAX = 135, DEC = 5,", "VMAX = 135, DEC = 0,");
// (balanced with the game's bot over whole runs: with nothing bleeding off, the old boosts took even a bot that never steers to
//  81-106 and any good one to 135; now a puddle is +6 (gold +12) at the start, less the faster you go (a third at 112+),
//  a third fewer puddles, a bump costs a little more at speed: no steering 72-85 at the lip, a fair bot 99-128, the best
//  102-120: the four landings still come apart)
rep("const dv = (q.k === 'gold' ? 26 : 15) * L.boost * (1 - st.v / 240);", "const dv = (q.k === 'gold' ? 12 : 6) * L.boost * cl(1.2 - st.v / 125, 0.3, 1);");
rep("dv = (hard ? 9 + 0.25 * (st.v - VB) : 5 + 0.12 * (st.v - VB)) * L.hit;", "dv = (hard ? 9 + 0.25 * (st.v - VB) : 5 + 0.16 * (st.v - VB)) * L.hit;");
rep("return res.filter(q => q.s < RS - 1150);", "return res.filter(q => q.s < RS - 1150 && (q.t !== 'slick' || R() < 0.65));");
rep("st.v += dv; st.boostT = 0.7; st.punch = 1;", "st.v = Math.max(st.v, VB) + dv; st.boostT = 1; st.punch = 1; st.nitro = 1; st.nk = q.k === 'gold' ? 1 : 0.65; st.shake = Math.max(st.shake, q.k === 'gold' ? 4 : 2.5);");
rep("punch: 0, mud: 0, boosts: 0", "punch: 0, nitro: 0, mud: 0, boosts: 0");
// the nitro second: you rush ahead faster than the meter (up to +26 km/h on gold, fading over 1 s), the view pulls back,
// streaks race past on the chute, more spray; at any speed the spray comes faster the faster you go
rep("st.s += st.v * KV * dt;", "st.s += (st.v + ((st.nitro || 0) > 0 ? 26 * (st.nk || 1) * Math.pow(st.nitro, 1.5) : 0)) * KV * dt;");
rep("st.boostT = Math.max(0, st.boostT - dt);", "st.boostT = Math.max(0, st.boostT - dt); st.nitro = Math.max(0, (st.nitro || 0) - dt);");
rep("(1 + 0.07 * st.punch)", "(1 - 0.09 * (st.nk || 0) * Math.pow(st.nitro || 0, 0.7))");
rep("st.trail = 0.07; const q = scr(st.s - 14, st.l, st.h); ctx.burst(q[0], q[1] - 4, 'drop', 2 + (st.v > 80 ? 1 : 0),", "st.trail = st.v > 85 ? 0.045 : st.v > 65 ? 0.056 : 0.07; const q = scr(st.s - 14, st.l, st.h); ctx.burst(q[0], q[1] - 4, 'drop', 2 + (st.v > 80 ? 1 : 0) + ((st.nitro || 0) > 0.3 ? 2 : 0),");
rep("      // speed: lines streaming past", "      const nStreak = S('path', { d: 'M0 0', stroke: '#ffffff', 'stroke-width': 3.2, 'stroke-linecap': 'round', fill: 'none', opacity: 0 }, speedL);\n      // speed: lines streaming past");
rep("        if (ride && st.boostT > 0) { st.sparkT -= dt;", String.raw`        const nI = ride ? (st.nitro || 0) * (st.nk || 0) : 0;
        if (nI > 0.02) { if (!st.nS) st.nS = []; while (st.nS.length < 9) st.nS.push({ s: st.s + 150 + Math.random() * 650, l: (Math.random() * 2 - 1) * 0.92, n: 60 + Math.random() * 90 });
          let d = ''; for (const q of st.nS) { q.s -= st.v * KV * 0.9 * dt; if (q.s < st.s - 260 || (Math.abs(q.l - st.l) < 0.2 && Math.abs(q.s - st.s) < 60)) { q.s = st.s + 450 + Math.random() * 450; q.l = (Math.random() * 2 - 1) * 0.92; }
            const a = scr(q.s, q.l, HS(q.s) + 1), b = scr(q.s + q.n * (0.6 + nI), q.l, HS(q.s + q.n) + 1); d += 'M' + r2(a[0]) + ' ' + r2(a[1]) + 'L' + r2(b[0]) + ' ' + r2(b[1]); }
          nStreak.setAttribute('d', d); nStreak.setAttribute('opacity', r2(0.85 * Math.min(1, nI * 1.6))); st.nOn = 1; }
        else if (st.nOn) { st.nOn = 0; nStreak.setAttribute('d', 'M0 0'); nStreak.setAttribute('opacity', 0); }
        if (ride && st.boostT > 0) { st.sparkT -= dt;`);
// sizes: the things you hit drawn in the chute's plane, as big as they're drawn; the boosts as wide as a lane, the gold strip long
rep("ramp: { hs: 26, hw: 0.95, hh: 18, k: 'ramp', flat: 1 } }; for (const k in DEF) if (DEF[k].hw < 0.9) DEF[k].hw *= 80 / HW;",
  "ramp: { hs: 40, hw: 0.87, hh: 30, k: 'ramp', flat: 1 } }; for (const k in DEF) if (DEF[k].hw < 0.9) DEF[k].hw *= 80 / HW;\n"
  + "  Object.assign(DEF.sand, { hs: 26, hw: 30 / HW, hh: 11 }); Object.assign(DEF.leaves, { hs: 26, hw: 30 / HW, hh: 8 }); Object.assign(DEF.bucket, { hs: 25, hw: 28 / HW, hh: 9 });\n"
  + "  Object.assign(DEF.slick, { hw: 0.24 }); Object.assign(DEF.mud, { hw: 0.22 }); Object.assign(DEF.gold, { hs: 80, hw: 0.27 }); Object.assign(DEF.ramp, { hs: 48, hh: 36 });");
rep("log: { hs: 12, hw: 0.95, hh: 18, k: 'hard' }", "log: { hs: 16, hw: 0.95, hh: 28, k: 'hard' }");
// ramps: 1, 2 or 3 lanes wide (40% / 40% / 20%), 36 px high and 96 long (was 18 high, all the width; Dec 8: 30 high, then
// 'the ramp needs to be bigger': 20% more each way), always a big log across the whole chute 175 px after; the hop off them
// higher (470, was 370: up to 123 px, 1.04 s)
rep("let sw = 0; const add = (t, s, l) => { if (OUT[t]) t = SW[sw++ % 3]; out.push(Object.assign({ t, s, l, hit: 0 }, DEF[t])); }, LN = LANES;",
  "let sw = 0; const add = (t, s, l, x) => { if (OUT[t]) t = SW[sw++ % 3]; out.push(Object.assign({ t, s, l, hit: 0 }, DEF[t], x)); }, LN = LANES,\n"
  + "          rampRow = s => { const r = R(), n = r < 0.4 ? 1 : r < 0.8 ? 2 : 3, a = Math.floor(R() * (4 - n)); add('ramp', s, (LN[a] + LN[a + n - 1]) / 2, { hw: Math.min(0.95, 1.2 * (0.3 * n - 0.03)), n }); add('log', s + 175, 0); };");
rep("else add('ramp', s, 0); }", "else if (s > 3000) rampRow(s); else add(soft(), s, A); }");
{ const a = "add('ramp', s, 0); add('log', s + 100, 0);", n = t.split(a).length - 1; if (n !== 2) throw new Error('ramp+log x' + n); t = t.split(a).join('rampRow(s);'); }
rep("else if (r < 0.82) { add('slick', s, A); add('gnome', s + 190, A); } else add('gold', s, A); }", "else if (r < 0.8) { add('slick', s, A); add('gnome', s + 190, A); } else if (r < 0.9) add('gold', s, A); else rampRow(s); }");
rep("else if (r < 0.88) add('mud', s, A); else { add('rock', s, A); add('gold', s + 170, B); } }", "else if (r < 0.82) add('mud', s, A); else if (r < 0.92) rampRow(s); else { add('rock', s, A); add('gold', s + 170, B); } }");
rep("st.vh = 370;", "st.vh = 470;");
rep("q.k === 'boost' ? 7 : 0) * w;", "q.k === 'boost' ? 7 : q.k === 'ramp' ? 8 : 0) * w;");
// the art: in the chute's plane (G3: along, across, up), sized to the lane; a sand drift, a leaf pile lying flat, a striped
// swim ring (the bucket's place), a lane-wide gold boost strip set into the chute, a tall kicker ramp, a big log
{ const a = t.indexOf('    log: () => {'), b = t.indexOf('    mud: (it) =>'), c = t.indexOf('    gold: () =>'), e = t.indexOf('  // ---------- art: the backyard round the slide ----------');
  if (a < 0 || b < a || c < b || e < c) throw new Error('art');
  const L1 = String.raw`    log: () => { const x = HW * 0.86, a = G3(0, -x, 15), b = G3(0, x, 15), Ln = (p, q, c, w, o) => '<path d="M' + P2(p) + 'L' + P2(q) + '" stroke="' + c + '" stroke-width="' + w + '" stroke-linecap="round"' + (o || '') + '/>';
      return pth([G3(-14, -x, 0), G3(18, -x, 0), G3(18, x, 0), G3(-14, x, 0)], 'fill="#2d4a22" opacity="0.18"') + Ln(a, b, '#6b3f1e', 32) + Ln(a, b, '#a46c3a', 25)
        + Ln([a[0] + 3, a[1] - 9], [b[0] - 3, b[1] - 9], '#c48a52', 5) + Ln([a[0] + 6, a[1] + 5], [b[0] - 6, b[1] + 5], '#7a4a26', 2.2, ' opacity="0.7"')
        + '<ellipse cx="' + r2(a[0]) + '" cy="' + r2(a[1]) + '" rx="11" ry="15.5" transform="rotate(-24 ' + P2(a) + ')" fill="#f0c98e" stroke="#6b3f1e" stroke-width="2.4"/><ellipse cx="' + r2(a[0]) + '" cy="' + r2(a[1]) + '" rx="6" ry="9" transform="rotate(-24 ' + P2(a) + ')" fill="none" stroke="#c49058" stroke-width="1.6"/>'
        + '<path d="M' + P2([b[0] - 22, b[1] - 13]) + 'q4 -12 12 -10" stroke="#6fbf55" stroke-width="3" fill="none" stroke-linecap="round"/><ellipse cx="' + r2(b[0] - 9) + '" cy="' + r2(b[1] - 26) + '" rx="5" ry="3" fill="#7fd06a"/>'; },
    bucket: () => { const R0 = 27, R1 = 11, H = 9, n = 10, A = (r, q, h) => G3(Math.cos(q) * r, Math.sin(q) * r, h);
      let s = '<path d="' + pOv(R0 + 3, R0 + 3, 0, 4, 0) + '" fill="#2d4a22" opacity="0.15"/><path d="' + pOv(R0, R0, 0) + '" fill="#b8324a"/><path d="' + pOv(R0, R0, H * 0.55) + '" fill="#d94a5e"/>';
      for (let i = 0; i < n; i++) { const q0 = i / n * TAU, q1 = (i + 1) / n * TAU, p = []; for (let k = 0; k <= 3; k++) p.push(A(R0 - 1, q0 + (q1 - q0) * k / 3, H)); for (let k = 3; k >= 0; k--) p.push(A(R1, q0 + (q1 - q0) * k / 3, H)); s += pth(p, 'fill="' + (i & 1 ? '#ffffff' : '#ff5a6e') + '"'); }
      const hl = []; for (let k = 0; k <= 6; k++) hl.push(A(R0 * 0.7, 2.3 + k * 0.22, H + 0.6));
      return s + '<path d="' + pOv(R1, R1, H) + '" fill="#000000" opacity="0.12"/><path d="M' + hl.map(P2).join('L') + '" stroke="#ffffff" stroke-width="2.6" stroke-linecap="round" fill="none" opacity="0.75"/>'; },
    sand: (it) => { const sd = it.s % 7; return '<path d="' + pOv(31, 32, 0, 0, 0, 0.1, sd) + '" fill="#d6ad60"/><path d="' + pOv(25, 26, 5, -1, 0, 0.12, sd + 1) + '" fill="#ecca80"/><path d="' + pOv(16, 17, 9, -3, -2, 0.15, sd + 2) + '" fill="#f6dea0"/><path d="' + pOv(7, 7, 11, -5, -4) + '" fill="#fff0c8" opacity="0.9"/>'
      + [[12, -14, 3], [-14, 10, 2], [6, 18, 4], [-6, -20, 1], [20, 6, 1]].map(([x, y, h]) => '<path d="' + pOv(2.2, 2.2, h, x, y) + '" fill="#b98a46"/>').join(''); },
    leaves: () => { let s = '<path d="' + pOv(31, 32, 0, 0, 0, 0.12, 2) + '" fill="#a9502a" opacity="0.9"/><path d="' + pOv(23, 24, 4, -2, 0, 0.15, 4) + '" fill="#c95f2c"/>';
      [[-14, -12, 0.4, '#ff9a3a', 5], [8, -16, 1.9, '#ffcf3a', 6], [16, 4, 2.6, '#e8623a', 5], [-4, 14, 0.9, '#ffb84a', 6], [2, -2, 2.2, '#d9482a', 8], [-18, 6, 1.4, '#ffd84a', 4], [12, 18, 0.2, '#ff8a3a', 4], [-8, -24, 2.9, '#e8623a', 3], [20, -10, 1.1, '#ffb84a', 5]].forEach(([x, y, a, c, h]) => {
        const u = [Math.cos(a), Math.sin(a)], P = (p, q) => P2(G3(x + u[0] * p - u[1] * q, y + u[1] * p + u[0] * q, h));
        s += '<path d="M' + P(-10, 0) + 'Q' + P(-2, 6) + ' ' + P(10, 0) + 'Q' + P(-2, -6) + ' ' + P(-10, 0) + 'Z" fill="' + c + '" stroke="#8a3416" stroke-width="0.9"/><path d="M' + P(-9, 0) + 'L' + P(9, 0) + '" stroke="#8a3416" stroke-width="0.8" opacity="0.6"/>'; }); return s; },
`;
  const L2 = String.raw`    gold: () => { const w = 0.27 * HW, a = 80, bw = w - 11; let s = '<path d="' + pRr(a, w, 0, 12) + '" fill="#b8641c"/><path d="' + pRr(a - 3, w - 3, 0.6, 10) + '" fill="#ffc531"/><path class="ygs-glow" d="' + pRr(a - 9, w - 8, 1, 7) + '" fill="#ffe27a"/>';
      [-44, -4, 36].forEach(d => { s += pth([G3(d - 8, -bw, 1.4), G3(d + 16, 0, 1.4), G3(d - 8, bw, 1.4), G3(d - 22, bw, 1.4), G3(d + 2, 0, 1.4), G3(d - 22, -bw, 1.4)], 'fill="#ff6a1a" stroke="#fff4c2" stroke-width="1.6" stroke-linejoin="round"'); }); return s; },
    ramp: (it) => { const w = (it.hw || 0.87) * HW, a = 48, H = 36, h = ds => (ds + a) / (2 * a) * H, ln = 'stroke="#5c3a1c" stroke-width="1.6" stroke-linejoin="round"';
      let s = pth([G3(-a, -w, 0), G3(a, -w, 0), G3(a, -w, H)], 'fill="#8a5428" ' + ln) + pth([G3(a, -w, 0), G3(a, w, 0), G3(a, w, H), G3(a, -w, H)], 'fill="#a86c38" ' + ln) + pth([G3(-a, -w, 0), G3(a, -w, H), G3(a, w, H), G3(-a, w, 0)], 'fill="#e2ad74" ' + ln);
      for (let ds = -a + 16; ds < a - 6; ds += 16) s += '<path d="M' + P2(G3(ds, -w + 1, h(ds))) + 'L' + P2(G3(ds, w - 1, h(ds))) + '" stroke="#b47740" stroke-width="1.4"/>';
      const bw = Math.min(w - 8, 36); s += pth([G3(a - 11, -w, h(a - 11)), G3(a, -w, H), G3(a, w, H), G3(a - 11, w, h(a - 11))], 'fill="#ffd84a"')
        + pth([G3(-17, -bw, h(-17) + 0.5), G3(17, 0, h(17) + 0.5), G3(-17, bw, h(-17) + 0.5), G3(-31, bw, h(-31) + 0.5), G3(2, 0, h(2) + 0.5), G3(-31, -bw, h(-31) + 0.5)], 'fill="#ffffff" opacity="0.9"');
      return s; } };
`;
  t = t.slice(0, a) + L1 + t.slice(b, c) + L2 + t.slice(e); }
rep("  const ART = {", String.raw`  // the slide's own plane: a smooth oval (half lengths a along, b across, at height h, centred ds / dl, wobbly), a rounded rectangle, a path
  const pOv = (a, b, h, ds, dl, wob, sd) => { const p = []; for (let i = 0; i < 16; i++) { const q = i / 16 * TAU, k = 1 + (wob || 0) * Math.sin(q * 3 + (sd || 0)); p.push(G3((ds || 0) + Math.cos(q) * a * k, (dl || 0) + Math.sin(q) * b * k, h)); }
      let d = 'M' + P2([(p[15][0] + p[0][0]) / 2, (p[15][1] + p[0][1]) / 2]); for (let i = 0; i < 16; i++) { const q = p[i], n = p[(i + 1) % 16]; d += 'Q' + P2(q) + ' ' + P2([(q[0] + n[0]) / 2, (q[1] + n[1]) / 2]); } return d + 'Z'; },
    pRr = (a, b, h, r) => { const P = (x, y) => P2(G3(x, y, h)); return 'M' + P(-a + r, -b) + 'L' + P(a - r, -b) + 'Q' + P(a, -b) + ' ' + P(a, -b + r) + 'L' + P(a, b - r) + 'Q' + P(a, b) + ' ' + P(a - r, b) + 'L' + P(-a + r, b) + 'Q' + P(-a, b) + ' ' + P(-a, b - r) + 'L' + P(-a, -b + r) + 'Q' + P(-a, -b) + ' ' + P(-a + r, -b) + 'Z'; },
    pth = (pts, a) => '<path d="' + poly(pts) + '" ' + a + '/>';
  const ART = {`);
// the end: a checkered band where the end starts, then huge yellow arrows across the whole chute all the way to its edge, the
// last one on the lip (Dec 8: 'instead of these [yellow] lines resume the arrows until the end'); the lip keeps the slide's planks
rep("        let lipB = shadow(RS, LEN + 10);", String.raw`        const endArt = () => { const P = (s, l) => Wp(s, l, HS(s) + 0.6), FZ = RS - 1080; let e = '';
          for (let r = 0; r < 2; r++) for (let k = 0; k < 10; k++) e += '<path d="' + poly([P(FZ + r * 26, -1 + k / 5), P(FZ + (r + 1) * 26, -1 + k / 5), P(FZ + (r + 1) * 26, -1 + (k + 1) / 5), P(FZ + r * 26, -1 + (k + 1) / 5)]) + '" fill="' + ((r + k) & 1 ? '#4a1a73' : '#ffffff') + '"/>';
          const pc = q => { const o = []; for (let j = 0; j < q.length; j++) { const A = q[j], B = q[(j + 1) % q.length]; for (let m = 0; m < 4; m++) o.push(P(lerp(A[0], B[0], m / 4), lerp(A[1], B[1], m / 4))); } return o; };   // edges cut so they follow the lip's curve
          for (let s0 = LEN - 246; s0 > FZ + 60; s0 -= 260) e += '<path d="' + poly(pc([[s0, -0.92], [s0 + 170, 0], [s0, 0.92], [s0 + 64, 0.92], [s0 + 234, 0], [s0 + 64, -0.92]])) + '" fill="#ffe14a" stroke="#ffffff" stroke-width="4" stroke-linejoin="round"/>';
          return e; };
        let lipB = shadow(RS, LEN + 10);`);
rep("lipB += lip + '<path d=\"' + poly(edge(1, 0)", "lipB += lip + endArt() + '<path d=\"' + poly(edge(1, 0)");
// ---- the landing (the user, Dec 8): "in the 100+ pool animation the characters outside: a panic running-away animation, then
//      they come back once the screen clears of water and continue their yay"; "in the 90+ animation decrease the water inside the
//      pool by 30% and in 100+ by 70%". The water left in the pool drops as the splash throws it out (from just after you hit,
//      over half a second, a little slosh after): its surface, the copy in front of whoever sits in it (so more of them shows
//      above it), their rings, the duck and the ball go down by that share of the pool's ~41 px of water; the back water is cut to
//      the pool's opening, so the dark inner wall shows above it.
rep("scB.innerHTML = b; scB.appendChild(water);", "scB.innerHTML = b; const waterW = S('g', { 'clip-path': 'url(#ygpOp)' }); { const oc = S('clipPath', { id: 'ygpOp' }, scB); S('ellipse', { cx: PX, cy: PY + 2, rx: RX - IR, ry: RY - 7 }, oc); scB.appendChild(waterW); waterW.appendChild(water); }");
rep("if (bow) scB.insertBefore(bow, water);", "if (bow) scB.insertBefore(bow, waterW);");
rep("scB.insertBefore(fr.pud, water);", "scB.insertBefore(fr.pud, waterW);");
rep("        return { update(dt, t) {\n", String.raw`        const DROP = 41 * (Math.round(v) >= 100 ? 0.7 : Math.round(v) >= 90 ? 0.3 : 0); let lvlY = 0;
        return { update(dt, t) {
          if (DROP > 0 && hit) { const w = (t - hitAt) / 1000 - HSTOP, a = cl((w - 0.08) / 0.5, 0, 1), y = r2(DROP * (1 - Math.pow(1 - a, 3)) + (a >= 1 ? 2.5 * Math.exp(-(w - 0.58) * 3) * Math.sin((w - 0.58) * 9) : 0));
            if (y !== lvlY) { lvlY = y; const tr = 'translate(0 ' + y + ')'; water.setAttribute('transform', tr); waterF.setAttribute('transform', tr); ringG.setAttribute('transform', tr);
              duckG.setAttribute('transform', 'translate(' + (PX - 112) + ' ' + r2(WY + 2 + y) + ')'); ballG.setAttribute('transform', 'translate(' + (PX + 122) + ' ' + r2(WY + 2 + y) + ')'); } }
`);
// the two on the grass at 100+: startled by the column going up (a jump, eyes wide), they turn and run off the screen looking back,
// stay away while the water is on the screen, run back in once it has cleared (CD), turn to the pool and laugh, one says Yay!
rep("          return {\n            own: (fr, t) =>", String.raw`          function run(fr, t) { const w = (t - hitAt) / 1000 - HSTOP, c = fr.c, sd = fr.side, i = friends.indexOf(fr); if (w < 0.06) return false;
            fr.wetOn = 0; if (!fr.yelp) { fr.yelp = 1; beep(880 + 140 * i, 1320, 0.16, 0.04, 'triangle', 0.05 * i, 'pop'); }
            const OUT = sd < 0 ? -90 : W + 90, R1 = 0.36, R2 = 1.0, B0 = CD + 0.15, B1 = B0 + 0.9, Y0 = sd < 0 ? 22 : -22, legs = (q, f) => ({ footL: 7 * Math.sin(q * f), footR: -7 * Math.sin(q * f) }); let x = fr.x, y = fr.y, E, yaw;
            if (w < R1) { const a = (w - 0.06) / (R1 - 0.06); y = fr.y - 30 * Math.sin(a * Math.PI); yaw = lerp(Y0, sd * 70, cl(a * 2 - 0.6, 0, 1));
              E = { open: 1, wide: 1, close: 0, armL: 175, armR: 175, sq: a < 0.2 ? 0.2 : -0.15, ly: -0.6, lx: cl((PX - fr.x) / 260, -1, 1) }; }
            else if (w < R2) { const a = (w - R1) / (R2 - R1), q = w - R1; x = lerp(fr.x, OUT, a * a * (1.4 - 0.4 * a)); y = fr.y - 9 * Math.abs(Math.sin(q * 16)); yaw = sd * 70;
              E = Object.assign({ open: 1, wide: 1, close: 0, armL: 165 + 25 * Math.sin(q * 32), armR: 165 - 25 * Math.sin(q * 32), lean: sd * 12, lx: -sd * 0.8, ly: -0.2, sq: -0.06 }, legs(q, 32)); }
            else if (w < B0) { c.hide(true); return true; }
            else if (w < B1) { c.hide(false); const a = (w - B0) / (B1 - B0), q = w - B0; x = lerp(OUT, fr.x, 1 - Math.pow(1 - a, 2)); y = fr.y - 8 * Math.abs(Math.sin(q * 14)); yaw = -sd * 60;
              E = Object.assign({ hap: 1, smile: 1, open: 0.7, armL: 150, armR: 150, lean: -sd * 8 }, legs(q, 28)); }
            else { const q = w - B1; yaw = lerp(-sd * 60, Y0, cl(q / 0.25, 0, 1)); E = {}; laugh(fr, q, E, i); if (!fr.said) { fr.said = 1; bubble(fr.x, fr.y - 150, i ? 'Yay!' : 'Again!'); } }
            c.yaw(yaw); c.pose(E); c.rot(0, 50, 92); c.set(x, y, fr.size); fr.dx = x - fr.x; return true; }
          return {
            own: (fr, t) =>`);
rep("own: (fr, t) => LAUNCH && (fr === pinL ? fly(A[0], t) : fr === pinR ? fly(A[1], t) : false),", "own: (fr, t) => LAUNCH && (fr === pinL ? fly(A[0], t) : fr === pinR ? fly(A[1], t) : !fr.in ? run(fr, t) : false),");
// ---- round 5 (the user, Dec 8) ----
// The end: "at the end when the character is about to leave the ramp ... part of the slide covers him": the end face was a full wall
// (floor to the top of the walls) drawn in front of you, so you went behind it on the way out. Now the end is open: the slab under
// the floor and the far wall's end go behind you, the near wall's end in front (as the near wall is).
rep(`        lipF += '<path d="' + poly([Wp(LEN, -1.12, HS(LEN) - 9), Wp(LEN, 1.12, HS(LEN) - 9), Wp(LEN, 1.12, HS(LEN) + WH), Wp(LEN, -1.12, HS(LEN) + WH)]) + '" fill="' + L.side + '" stroke="#000" stroke-opacity="0.12" stroke-width="1.4"/><path d="M' + P2(Wp(LEN, -1, HS(LEN) + 1)) + 'L' + P2(Wp(LEN, 1, HS(LEN) + 1)) + '" stroke="#ffffff" stroke-width="3" stroke-linecap="round"/>';`,
  `        { const hE = HS(LEN), cap = (l0, l1) => '<path d="' + poly([Wp(LEN, l0, hE - 9), Wp(LEN, l1, hE - 9), Wp(LEN, l1, hE + WH), Wp(LEN, l0, hE + WH)]) + '" fill="' + L.side + '" stroke="#000" stroke-opacity="0.12" stroke-width="1.4"/>';
          lipB += '<path d="' + poly([Wp(LEN, -1.12, hE - 9), Wp(LEN, 1.12, hE - 9), Wp(LEN, 1.12, hE), Wp(LEN, -1.12, hE)]) + '" fill="' + L.side + '" stroke="#000" stroke-opacity="0.12" stroke-width="1.4"/><path d="M' + P2(Wp(LEN, -1, hE + 1)) + 'L' + P2(Wp(LEN, 1, hE + 1)) + '" stroke="#ffffff" stroke-width="3" stroke-linecap="round"/>' + cap(1, 1.12);
          lipF += cap(-1.12, -1); }`);
// The speed ("after the beginning if I hit anything and it makes my speed go low, even if it's 40 or below, do not fix it to 50 ...
// of course do not let it go below 30"): past the start nothing pulls you back up to the base speed any more; bumps and mud take
// you down to 30 at the lowest, and you stay at what you have until a boost. The bump's toast says what you really lost.
// (the game's bot over whole runs, with round 5's pickups: never steering 30-51 at the lip, in 114-132 s; a fair bot 81-124, a good
//  one 121-135, the best 78-122. Before: 72-85 / 99-128 / 78-129 / 102-120. Bad play now stays slow: that is what was asked for.)
rep("const KV = 10, VMAX = 135,", "const KV = 10, VMIN = 30, VMAX = 135,");
rep("else if (st.v < VB) st.v = Math.min(VB, st.v + 14 * dt); else st.v = Math.max(VB, st.v - DEC * dt);", "else st.v = Math.max(VMIN, st.v);");
rep("st.v = Math.max(VB * 0.8, st.v - 24 * dt);", "st.v = Math.max(VMIN, st.v - 24 * dt);");
rep("const hard = q.k === 'hard', dv = (hard ? 9 + 0.25 * (st.v - VB) : 5 + 0.16 * (st.v - VB)) * L.hit; st.v = Math.max(VB * (hard ? 0.7 : 0.85), st.v - dv);",
  "const hard = q.k === 'hard', dv = (hard ? 9 + 0.25 * Math.max(0, st.v - VB) : 5 + 0.16 * Math.max(0, st.v - VB)) * L.hit, v0 = st.v; st.v = Math.max(VMIN, st.v - dv);");
rep("ctx.toast((hard ? 'Bonk! -' : 'Oof! -') + Math.round(dv)", "ctx.toast((hard ? 'Bonk!' : 'Oof!') + (v0 - st.v >= 0.5 ? ' -' + Math.round(v0 - st.v) : '')");
// The puddles ("sometimes it doesn't add the speed"): a boost adds to the speed you have (it no longer first jumps you up to the base,
// which made a puddle's +6 look like nothing), and never less than 60% of its full size at speed (was 30%: +2 at 112+). Picking
// one up is forgiving: a little wider than the puddle, also while skimming low over it, and checked along the whole step you made
// this frame (at a low frame rate one step could jump a puddle). And the hop off a ramp no longer flies you over the next row: the
// row after a ramp's log comes 1150 px after it (was 460).
rep("cl(1.2 - st.v / 125, 0.3, 1); st.v = Math.max(st.v, VB) + dv;", "cl(1.2 - st.v / 125, 0.6, 1); st.v += dv;");
rep("st.s += (st.v + ((st.nitro || 0) > 0", "st.ps = st.s; st.s += (st.v + ((st.nitro || 0) > 0");
rep("for (const q of alive) { if (q.hit || Math.abs(q.s - st.s) > q.hs + 10 || Math.abs(q.l - st.l) > q.hw + RW) continue; if (st.ha > q.hh - 2 && q.k !== 'ramp') continue;",
  "const sP = Math.min(st.ps || st.s, st.s); for (const q of alive) { const bo = q.k === 'boost' || q.k === 'gold'; if (q.hit || q.s < sP - q.hs - 10 || q.s > st.s + q.hs + 10 || Math.abs(q.l - st.l) > q.hw + RW + (bo ? 0.06 : 0)) continue; if (st.ha > (bo ? 12 : q.hh - 2) && q.k !== 'ramp') continue;");
rep("const GAP = 460, res = []; let rowS = -1e9, sh = 0;", "const GAP = 460, GAPL = 1150, res = []; let rowS = -1e9, sh = 0, aft = 0;");
rep("if (q.t === 'log') { rowS = q.s; res.push(q); return; }\n          if (g >= 40 && g < GAP) { sh += GAP - g; q.s += GAP - g; } if (g >= 40) rowS = q.s; res.push(q); });",
  "if (q.t === 'log') { rowS = q.s; aft = 1; res.push(q); return; } const gp = aft ? GAPL : GAP;\n          if (g >= 40 && g < gp) { sh += gp - g; q.s += gp - g; } if (g >= 40) { rowS = q.s; aft = 0; } res.push(q); });");
// The landing at 90+ ("their heads are supposed to look at the air to the left side, tilted, because that's where the character will
// be dropping from"): you come down from the upper left (an arc into the pool, leaning into it), and from the moment they notice you
// everyone looks up there: eyes up-left, head turned a little, tipped back and tilted; they follow you down.
rep("hitAt = fallAt + 560, fx = { ring: [", "hitAt = fallAt + 560, FX0 = BIG ? LX - 330 : LX, meXA = t => lerp(FX0, LX, cl((t - fallAt) / (hitAt - fallAt), 0, 1)),\n          UPL = (lx, ly) => ({ lx, ly, hyaw: 0.45 * lx, pitch: 0.55 * cl(-ly, 0, 1), htilt: -14 * cl(-ly, 0, 1) }), fx = { ring: [");
rep("me.set(LX, y, 128); me.rot(4 * Math.sin(ts * 9), 50, 62);", "me.set(lerp(FX0, LX, u), y, 128); me.rot(4 * Math.sin(ts * 9) + (BIG ? 16 * (1 - u) : 0), 50, 62);");
rep("const lookX = cl((LX - fr.x) / 260, -1, 1), lookY = falling ? cl((meYn - (fr.y - 70)) / 220, -1, 0.3) : -1;",
  "const lookX = cl((meXA(t) - fr.x) / 260, -1, BIG && !falling ? -0.5 : 1), lookY = falling ? cl((meYn - (fr.y - 70)) / 220, -1, 0.3) : -1, up = BIG ? UPL(lookX, lookY) : null;");
rep("htilt: 3.5 * tr, lean: (fr.in ? 0 : 7 * sd) + 1.5 * tr };", "htilt: 3.5 * tr, lean: (fr.in ? 0 : 7 * sd) + 1.5 * tr }; if (up) { Object.assign(Er, up); Er.htilt += 3.5 * tr; }");
rep("earL: 16 * fa, earR: -16 * fa };", "earL: 16 * fa, earR: -16 * fa }; if (up) Object.assign(Er, up, { lx: lookX + 0.12 * Math.sin(ts * 7 + ph), htilt: up.htilt + 4 * Math.sin(ts * 17 + ph) });");
rep("x = fr.x + (fr.rdx || 0), top = fr.y - (fr.in ? 112 : 150);", "x = fr.x + (fr.rdx || 0) + (fr.rx || 0), top = fr.y - (fr.in ? 112 : 150);");
// 100+ ("the characters outside of the pool were supposed to run away before he landed in the pool"): the two on the grass hear you
// coming, jump and look up to the left where you'll drop from, turn and run off the screen before you land, stay away while the
// water's on the screen, run back and laugh, then yay. Their "!!" goes with them.
{ const A0 = '          function run(fr, t) {', E0 = 'fr.dx = x - fr.x; return true; }', a = t.indexOf(A0), b = t.indexOf(E0, a);
  if (a < 0 || b < 0 || t.indexOf(A0, a + 1) >= 0) throw new Error('run() not found once');
  t = t.slice(0, a) + String.raw`          function run(fr, t) { const n = (t - noticeAt) / 1000, w = (t - hitAt) / 1000 - HSTOP, c = fr.c, sd = fr.side, i = friends.indexOf(fr); if (n < 0) return false;
            fr.wetOn = 0; if (!fr.yelp && n > 0.05) { fr.yelp = 1; beep(880 + 140 * i, 1320, 0.16, 0.04, 'triangle', 0.05 * i, 'pop'); } if (fr.hx === undefined) fr.hx = fr.x + (fr.rdx || 0);
            const X0 = fr.hx, OUT = sd < 0 ? -90 : W + 90, R1 = 0.5, R2 = 1.3, B0 = CD + 0.15, B1 = B0 + 0.9, Y0 = sd < 0 ? 22 : -22, legs = (q, f) => ({ footL: 7 * Math.sin(q * f), footR: -7 * Math.sin(q * f) }); let x = X0, y = fr.y, E, yaw;
            if (t >= hitAt && w >= B0) { c.hide(false);
              if (w < B1) { const a = (w - B0) / (B1 - B0), q = w - B0; x = lerp(OUT, X0, 1 - Math.pow(1 - a, 2)); y = fr.y - 8 * Math.abs(Math.sin(q * 14)); yaw = -sd * 60;
                E = Object.assign({ hap: 1, smile: 1, open: 0.7, armL: 150, armR: 150, lean: -sd * 8 }, legs(q, 28)); }
              else { const q = w - B1; yaw = lerp(-sd * 60, Y0, cl(q / 0.25, 0, 1)); E = {}; laugh(fr, q, E, i); if (!fr.said) { fr.said = 1; bubble(X0, fr.y - 150, i ? 'Yay!' : 'Again!'); } } }
            else if (n < R1) { const a = n / R1, j = cl(a / 0.6, 0, 1); y = fr.y - 34 * Math.sin(j * Math.PI); yaw = lerp(Y0, sd * 70, cl((a - 0.75) / 0.25, 0, 1));
              E = Object.assign({ open: 1, wide: 1, close: 0, bristle: 1, armL: 175, armR: 175, sq: j < 0.12 ? 0.2 : -0.15, earL: 14, earR: -14 }, UPL(-0.9, -1)); }
            else if (n < R2) { const a = (n - R1) / (R2 - R1), q = n - R1; x = lerp(X0, OUT, a * a * (1.4 - 0.4 * a)); y = fr.y - 9 * Math.abs(Math.sin(q * 16)); yaw = sd * 70;
              E = Object.assign({ open: 1, wide: 1, close: 0, teary: 0.6, armL: 165 + 25 * Math.sin(q * 32), armR: 165 - 25 * Math.sin(q * 32), lean: sd * 12, lx: -sd * 0.8, ly: -0.5, sq: -0.06 }, legs(q, 32)); }
            else { c.hide(true); if (c.I) c.I.sqHold = true; fr.rx = OUT - fr.x - (fr.rdx || 0); return true; }   // off the screen: its rig held still (OPTIMIZATION.md)
            if (c.I && c.I.sqHold) c.I.sqHold = false; c.yaw(yaw); c.pose(E); c.rot(0, 50, 92); c.set(x, y, fr.size); fr.dx = x - fr.x; fr.rx = x - fr.x - (fr.rdx || 0); return true; }` + t.slice(b + E0.length); }
fs.writeFileSync(to, t);
console.log('the start in the sky, supports only at the tower, the chute in the air');
