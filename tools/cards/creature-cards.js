// creature-cards.js v3b (Dec 4) - window.CreatureCards: creature card designs per GROUP x RARITY.
// v1 (Nov 26) built every frame out of the group's chest -> user: 'too much like the chests themselves'. v2 (Dec 4) one shiny cute frame family -> 'this looks too much basic'.
// From 3 concepts (stitched plush / shiny collector / squishy jelly) the user picked B: 'lets go with B (shiny collector) please'.
// v3 = SHINY COLLECTOR trading cards. The RARITY sets the foil frame and its ornaments:
//   0 Pearl Foil (pearl studs)   1 Sapphire Foil (silver bezels + blue gems, side diamonds, top diamond, streaks)
//   2 Amethyst Foil (gold bezels + purple gems, gold star jewel, star engraving, glitter, twinkles)
//   3 Gold Foil (gold filigree curls at every corner, ruby/sapphire bezels, heart jewel, sunburst engraving, rays + aura behind)
//   4 Rainbow Holo (drifting holo foil, prism engraving, pearl bezels, crystals, rainbow star jewel, bubbles, holo over the art)
// The GROUP sets the full-art scene (Pet Shop cozy room: window + curtains, wood floor, rug, yarn + food bowl / Snack Shack diner: neon signs,
// tiles, checker floor, soda + candies / Fruit Patch orchard: hills, fruit trees, flowers, butterflies), lit by the rarity (day, cool, twilight, golden hour, dream),
// and the medallion top-left. Bottom: dark glass panel = name, 1-5 stars, card No. (roster order), rarity, group. Rarity sash top-right.
// Motion (SMIL): foil light sweep (rare+), twinkles (epic+), rotating rays (legendary+), holo drift (rainbow), neon flicker, butterflies.
// API: CreatureCards.svg(group, rarity 0-4, { name, art, no, layer?, static? }) -> SVG string (layer: back / bg / creature / fg / text / fx / shine); .GROUPS, .STYLES[rar], .FR, .FRN, .VB; .mount(el) builds the design page.
// v3c (2026-12-04, PlushCrush, not the designer's): the hand-off drew Pet Shop, Snack Shack and Fruit Patch only; the app's
// other groups (Ocean Pals, Forest Friends, Sky & Stars, Dreamland, Sweet Bakery, Spooky Squish, Masked Heroes, Elemental
// Heroes) get a scene and a medallion in the same style (sceneMore / emblemMore below), so every creature has a card. Swap
// them for the designer's when those come. Also exported for node (module.exports) so tools/unity/export-creature-cards.mjs can run it.
(function () {
  'use strict';
  const VB = '-40 -44 680 982';
  const FR = ['common', 'rare', 'epic', 'legendary', 'rainbow'];
  const FRN = ['Common', 'Rare', 'Epic', 'Legendary', 'Rainbow'];
  let UID = 0;
  const r1 = v => Math.round(v * 10) / 10;
  const esc = s => String(s).replace(/&/g, '&amp;').replace(/</g, '&lt;').replace(/"/g, '&quot;');
  function at(o) { let s = ''; if (o) for (const k in o) { const v = o[k]; if (v == null || v === false) continue; s += ' ' + k + '="' + (typeof v === 'number' ? r1(v) : v) + '"'; } return s; }
  const LJ = { 'stroke-linejoin': 'round', 'stroke-linecap': 'round' };
  const P = (d, o) => '<path d="' + d + '"' + at(Object.assign({}, LJ, o)) + '/>';
  const C = (cx, cy, r, o) => '<circle' + at(Object.assign({ cx, cy, r }, o)) + '/>';
  const E = (cx, cy, rx, ry, o) => '<ellipse' + at(Object.assign({ cx, cy, rx, ry }, o)) + '/>';
  const Rc = (x, y, w, h, o) => '<rect' + at(Object.assign({ x, y, width: w, height: h }, o)) + '/>';
  const G = (s, o) => '<g' + at(o) + '>' + s + '</g>';
  const T = (x, y, s, o) => '<text' + at(Object.assign({ x, y, 'text-anchor': 'middle', 'dominant-baseline': 'central', 'font-family': "Fredoka, 'Nunito', sans-serif", 'font-weight': 700 }, o)) + '>' + esc(s) + '</text>';
  function rr(x, y, w, h, r) {
    if (typeof x === 'object') { const o = x; x = o.x; y = o.y; w = o.w; h = o.h; r = o.r; }
    const q = (Array.isArray(r) ? r : [r, r, r, r]).map(v => Math.max(0, Math.min(v || 0, w / 2, h / 2))); const [a, b, c, d] = q;
    return 'M' + r1(x + a) + ' ' + r1(y) + 'H' + r1(x + w - b) + (b ? 'A' + r1(b) + ' ' + r1(b) + ' 0 0 1 ' + r1(x + w) + ' ' + r1(y + b) : '') + 'V' + r1(y + h - c) + (c ? 'A' + r1(c) + ' ' + r1(c) + ' 0 0 1 ' + r1(x + w - c) + ' ' + r1(y + h) : '') +
      'H' + r1(x + d) + (d ? 'A' + r1(d) + ' ' + r1(d) + ' 0 0 1 ' + r1(x) + ' ' + r1(y + h - d) : '') + 'V' + r1(y + a) + (a ? 'A' + r1(a) + ' ' + r1(a) + ' 0 0 1 ' + r1(x + a) + ' ' + r1(y) : '') + 'Z';
  }
  const grow = (o, d) => ({ x: o.x - d, y: o.y - d, w: o.w + 2 * d, h: o.h + 2 * d, r: Array.isArray(o.r) ? o.r.map(v => Math.max(0, v + d)) : Math.max(0, (o.r || 0) + d) });
  function starD(cx, cy, R, r, n, rot) { n = n || 5; r = r == null ? R * 0.5 : r; rot = rot == null ? -90 : rot; let d = ''; for (let i = 0; i < n * 2; i++) { const a = (rot + i * 180 / n) * Math.PI / 180, q = i % 2 ? r : R; d += (i ? 'L' : 'M') + r1(cx + Math.cos(a) * q) + ' ' + r1(cy + Math.sin(a) * q); } return d + 'Z'; }
  const polyD = pts => 'M' + pts.map(p => r1(p[0]) + ' ' + r1(p[1])).join('L') + 'Z';
  const heartD = (cx, cy, s) => 'M' + r1(cx) + ' ' + r1(cy + s * 0.9) + 'C' + r1(cx - s * 1.35) + ' ' + r1(cy + s * 0.05) + ' ' + r1(cx - s * 0.95) + ' ' + r1(cy - s * 1.0) + ' ' + r1(cx) + ' ' + r1(cy - s * 0.4) + 'C' + r1(cx + s * 0.95) + ' ' + r1(cy - s * 1.0) + ' ' + r1(cx + s * 1.35) + ' ' + r1(cy + s * 0.05) + ' ' + r1(cx) + ' ' + r1(cy + s * 0.9) + 'Z';
  function rng(seed) { let s = seed >>> 0 || 1; return () => (s = (s * 1664525 + 1013904223) >>> 0) / 4294967296; }

  // ---------- per-card context: unique ids + defs ----------
  function K() {
    const p = 'cc' + (++UID) + 'x', defs = [], cache = {};
    const stops = s => s.map(t => '<stop offset="' + t[0] + '" stop-color="' + t[1] + '"' + (t[2] != null ? ' stop-opacity="' + t[2] + '"' : '') + '/>').join('');
    const k = { p, defs, cache,
      lg(n, s, x1, y1, x2, y2, ex) { defs.push('<linearGradient id="' + p + n + '" x1="' + (x1 == null ? 0 : x1) + '" y1="' + (y1 == null ? 0 : y1) + '" x2="' + (x2 == null ? 0 : x2) + '" y2="' + (y2 == null ? 1 : y2) + '"' + (ex || '') + '>' + stops(s) + '</linearGradient>'); return 'url(#' + p + n + ')'; },
      rg(n, s, cx, cy, r, fx, fy, ex) { cx = cx == null ? 0.5 : cx; cy = cy == null ? 0.5 : cy; defs.push('<radialGradient id="' + p + n + '" cx="' + cx + '" cy="' + cy + '" r="' + (r == null ? 0.5 : r) + '" fx="' + (fx == null ? cx : fx) + '" fy="' + (fy == null ? cy : fy) + '"' + (ex || '') + '>' + stops(s) + '</radialGradient>'); return 'url(#' + p + n + ')'; },
      pat(n, w, h, body, ex) { defs.push('<pattern id="' + p + n + '" width="' + w + '" height="' + h + '" patternUnits="userSpaceOnUse"' + (ex || '') + '>' + body + '</pattern>'); return 'url(#' + p + n + ')'; },
      clip(n, d, rule) { defs.push('<clipPath id="' + p + n + '"><path d="' + d + '"' + (rule ? ' clip-rule="evenodd"' : '') + '/></clipPath>'); return 'url(#' + p + n + ')'; },
      once(n, f) { return cache[n] || (cache[n] = f()); } };
    return k;
  }
  const US = ' gradientUnits="userSpaceOnUse"';
  const GOLD = [[0, '#fff7cc'], [0.22, '#ffd862'], [0.5, '#eba52a'], [0.74, '#ffe08c'], [1, '#ad680c']];
  const SILV = [[0, '#ffffff'], [0.25, '#e3e9f2'], [0.52, '#a4afc1'], [0.76, '#eef2f8'], [1, '#76829a']];
  const BALL = { gold: [[0, '#fffbe2'], [0.32, '#ffd650'], [0.72, '#e2991c'], [1, '#93540a']], silver: [[0, '#ffffff'], [0.38, '#dfe5ee'], [0.78, '#8e9aac'], [1, '#5b6678']],
    red: [[0, '#ffd0d0'], [0.35, '#ff5a5a'], [0.8, '#c41c2c'], [1, '#7a0c18']], green: [[0, '#d8ffe4'], [0.35, '#3fdc7a'], [0.8, '#159a4a'], [1, '#0a5a2a']],
    blue: [[0, '#e2f4ff'], [0.35, '#5ab4ff'], [0.8, '#1f62d0'], [1, '#0f327a']], purple: [[0, '#f6e4ff'], [0.35, '#c07cff'], [0.8, '#7a2ee0'], [1, '#3e1288']],
    pearl: [[0, '#ffffff'], [0.45, '#fff5fb'], [0.8, '#e7d6ee'], [1, '#b9a2c8']], pink: [[0, '#ffe4f2'], [0.35, '#ff7fbf'], [0.8, '#d63a8a'], [1, '#801a50']],
    amber: [[0, '#fff1c8'], [0.35, '#ffb43a'], [0.8, '#d0700c'], [1, '#7a3c06']], rainbow: [[0, '#ffffff'], [0.3, '#ffc7ea'], [0.55, '#c8b8ff'], [0.8, '#9ee6ff'], [1, '#6a8ae0']] };
  const RB = ['#ff9fcf', '#ffc08a', '#fff08a', '#a8f0a0', '#9fdcff', '#c8a8ff'];          // pastel rainbow
  const RBS = ['#ff5f9e', '#ff9a3c', '#ffd23c', '#4fd36a', '#3fa8ff', '#9a5cff'];          // saturated rainbow

  // ---------- shared painters ----------
  const shade = k => k.once('sh', () => k.lg('sh', [[0, '#ffffff', 0.4], [0.3, '#ffffff', 0], [0.7, '#000000', 0], [1, '#000000', 0.24]]));
  function lit(k, d, fill, ink, sw, o) { o = o || {}; const fr = o.evenodd ? { 'fill-rule': 'evenodd' } : {};
    return P(d, Object.assign({ fill }, fr, o.a || {})) + (o.noShade ? '' : P(d, Object.assign({ fill: shade(k) }, fr))) + (ink ? P(d, Object.assign({ fill: 'none', stroke: ink, 'stroke-width': sw || 5 }, fr)) : ''); }
  // shapes with one clean outline round their union: outline pass, then fill pass
  const stack = (ds, fill, ink, sw) => ds.map(d => P(d, { fill: ink, stroke: ink, 'stroke-width': sw * 2 })).join('') + ds.map(d => P(d, { fill })).join('');
  function trim(k, d, w, pal, ink, sw) { sw = sw == null ? 3.5 : sw; const nm = 'tr' + (k.cache.n = (k.cache.n || 0) + 1); const g = typeof pal === 'string' ? pal : k.lg(nm, pal, 0, 0, 0.7, 1);
    return P(d, { fill: 'none', stroke: ink, 'stroke-width': w + sw * 2 }) + P(d, { fill: 'none', stroke: g, 'stroke-width': w }) + P(d, { fill: 'none', stroke: '#ffffff', 'stroke-opacity': 0.55, 'stroke-width': Math.max(1.6, w * 0.16) }); }
  function ball(k, cx, cy, r, pal, ink, sw) { const g = k.once('b_' + pal, () => k.rg('b_' + pal, BALL[pal], 0.36, 0.32, 0.72));
    return C(cx, cy, r, { fill: g, stroke: ink || 'none', 'stroke-width': sw == null ? Math.max(2, r * 0.16) : sw }) + E(cx - r * 0.3, cy - r * 0.38, r * 0.3, r * 0.17, { fill: '#ffffff', opacity: 0.85, transform: 'rotate(-30 ' + r1(cx - r * 0.3) + ' ' + r1(cy - r * 0.38) + ')' }); }
  function gemOval(k, cx, cy, rx, ry, pal, ink) { const g = k.once('g_' + pal, () => k.rg('g_' + pal, BALL[pal], 0.4, 0.35, 0.75));
    return E(cx, cy, rx, ry, { fill: g, stroke: ink, 'stroke-width': 3 }) + E(cx, cy + ry * 0.12, rx * 0.58, ry * 0.52, { fill: '#ffffff', opacity: 0.22 }) + E(cx - rx * 0.32, cy - ry * 0.42, rx * 0.3, ry * 0.16, { fill: '#ffffff', opacity: 0.9 }); }
  function sparkle(cx, cy, s, fill, dur, delay) { const d = 'M' + r1(cx) + ' ' + r1(cy - s) + 'Q' + r1(cx + s * 0.16) + ' ' + r1(cy - s * 0.16) + ' ' + r1(cx + s) + ' ' + r1(cy) + 'Q' + r1(cx + s * 0.16) + ' ' + r1(cy + s * 0.16) + ' ' + r1(cx) + ' ' + r1(cy + s) + 'Q' + r1(cx - s * 0.16) + ' ' + r1(cy + s * 0.16) + ' ' + r1(cx - s) + ' ' + r1(cy) + 'Q' + r1(cx - s * 0.16) + ' ' + r1(cy - s * 0.16) + ' ' + r1(cx) + ' ' + r1(cy - s) + 'Z';
    const an = dur ? '<animate attributeName="opacity" values="0.15;1;0.15" dur="' + dur + 's" begin="' + (delay || 0) + 's" repeatCount="indefinite"/>' : '';
    return '<path d="' + d + '" fill="' + (fill || '#ffffff') + '">' + an + '</path>'; }
  function paw(cx, cy, s, fill, rot, o) { const a = Object.assign({ fill }, o || {});
    return G(E(0, s * 0.2, s * 0.46, s * 0.37, a) + E(-s * 0.44, -s * 0.2, s * 0.15, s * 0.2, Object.assign({ transform: 'rotate(-22 ' + r1(-s * 0.44) + ' ' + r1(-s * 0.2) + ')' }, a)) + E(-s * 0.16, -s * 0.45, s * 0.15, s * 0.2, a) + E(s * 0.16, -s * 0.45, s * 0.15, s * 0.2, a) + E(s * 0.44, -s * 0.2, s * 0.15, s * 0.2, Object.assign({ transform: 'rotate(22 ' + r1(s * 0.44) + ' ' + r1(-s * 0.2) + ')' }, a)),
      { transform: 'translate(' + r1(cx) + ' ' + r1(cy) + ') rotate(' + (rot || 0) + ')' }); }
  function bone(cx, cy, L, Tk, rot, fill, ink, sw) { const h = L / 2, rr2 = Tk * 0.42;
    const ds = [rr(-h + Tk * 0.3, -Tk * 0.3, L - Tk * 0.6, Tk * 0.6, Tk * 0.2), 'M' + r1(-h + rr2) + ' ' + r1(-Tk * 0.3) + 'm' + r1(-rr2) + ' 0a' + r1(rr2) + ' ' + r1(rr2) + ' 0 1 0 ' + r1(rr2 * 2) + ' 0a' + r1(rr2) + ' ' + r1(rr2) + ' 0 1 0 ' + r1(-rr2 * 2) + ' 0Z'];
    const circ = (x, y) => 'M' + r1(x - rr2) + ' ' + r1(y) + 'a' + r1(rr2) + ' ' + r1(rr2) + ' 0 1 0 ' + r1(rr2 * 2) + ' 0a' + r1(rr2) + ' ' + r1(rr2) + ' 0 1 0 ' + r1(-rr2 * 2) + ' 0Z';
    const all = [ds[0], circ(-h + rr2, -Tk * 0.3), circ(-h + rr2, Tk * 0.3), circ(h - rr2, -Tk * 0.3), circ(h - rr2, Tk * 0.3)];
    return G(stack(all, fill, ink, sw) + P('M' + r1(-h + Tk * 0.6) + ' ' + r1(-Tk * 0.12) + 'H' + r1(h - Tk * 0.6), { stroke: '#ffffff', 'stroke-opacity': 0.6, 'stroke-width': Tk * 0.14, fill: 'none' }), { transform: 'translate(' + r1(cx) + ' ' + r1(cy) + ') rotate(' + (rot || 0) + ')' }); }
  function pips(k, n, cx, cy, s) { const g = k.once('pip', () => k.lg('pip', [[0, '#fff6b0'], [0.45, '#ffd23c'], [1, '#f08c10']])); let out = '';
    for (let i = 0; i < n; i++) { const x = cx + (i - (n - 1) / 2) * s * 2.1, d = starD(x, cy, s, s * 0.5);
      out += P(d, { fill: '#7a3c06', stroke: '#7a3c06', 'stroke-width': 7 }) + P(d, { fill: g }) + P(starD(x - s * 0.12, cy - s * 0.14, s * 0.42, s * 0.2), { fill: '#ffffff', opacity: 0.55 }); }
    return out; }
  // the creature's name, sized to its box (Fredoka; paint-order stroke so outlines sit outside the letters)
  function nameT(name, cx, cy, w, h, o) { o = o || {}; const n = Math.max(3, String(name).length), fs = Math.min(h * 0.66, w / (n * (o.wk || 0.56)));
    return T(cx, cy, String(name).toUpperCase(), Object.assign({ 'font-size': r1(fs), fill: o.fill || '#ffffff', stroke: o.stroke || 'none', 'stroke-width': o.sw || 0, 'paint-order': 'stroke', 'stroke-linejoin': 'round', 'letter-spacing': o.ls || 1, transform: o.rot ? 'rotate(' + o.rot + ' ' + r1(cx) + ' ' + r1(cy) + ')' : null, style: o.style || null }, o.a || {})); }
  // slow light rays (behind crests / in backdrops)
  function rays(cx, cy, R, n, col, op, dur) { let d = ''; for (let i = 0; i < n; i++) { const a0 = (i / n) * Math.PI * 2, a1 = a0 + Math.PI / n * 0.9; d += 'M' + r1(cx) + ' ' + r1(cy) + 'L' + r1(cx + Math.cos(a0) * R) + ' ' + r1(cy + Math.sin(a0) * R) + 'L' + r1(cx + Math.cos(a1) * R) + ' ' + r1(cy + Math.sin(a1) * R) + 'Z'; }
    return G(P(d, { fill: col, opacity: op }) + (dur ? '<animateTransform attributeName="transform" type="rotate" from="0 ' + cx + ' ' + cy + '" to="360 ' + cx + ' ' + cy + '" dur="' + dur + 's" repeatCount="indefinite"/>' : '')); }
  function sweep(k, clip, w) { const g = k.once('sw', () => k.lg('sw', [[0, '#ffffff', 0], [0.5, '#ffffff', 0.55], [1, '#ffffff', 0]], 0, 0, 1, 0));
    return G(G(Rc(-120, -80, w || 110, 1100, { fill: g, transform: 'skewX(-16)' }) + '<animateTransform attributeName="transform" type="translate" values="-160 0;760 0;760 0" keyTimes="0;0.55;1" dur="3.8s" repeatCount="indefinite"/>'), { 'clip-path': clip, style: 'mix-blend-mode:screen' }); }
  // a holographic pastel gradient that drifts (rainbow tier)
  function holo(k, n, op) { k.defs.push('<linearGradient id="' + k.p + n + '" x1="0" y1="0" x2="420" y2="300"' + US + ' spreadMethod="reflect">' + RB.concat([RB[0]]).map((c, i) => '<stop offset="' + r1(i / RB.length * 100) / 100 + '" stop-color="' + c + '"' + (op != null ? ' stop-opacity="' + op + '"' : '') + '/>').join('') +
    '<animateTransform attributeName="gradientTransform" type="translate" values="0 0;420 300;0 0" dur="9s" repeatCount="indefinite"/></linearGradient>'); return 'url(#' + k.p + n + ')'; }
  function bubbles(list, ink) { return list.map(([x, y, r]) => C(x, y, r, { fill: '#ffffff', 'fill-opacity': 0.25, stroke: ink || '#ffffff', 'stroke-opacity': 0.8, 'stroke-width': 2.2 }) + E(x - r * 0.35, y - r * 0.4, r * 0.28, r * 0.16, { fill: '#ffffff', opacity: 0.9 })).join(''); }
  function specks(k, clip, seed, n, area, cols, rmax) { const R = rng(seed); let s = '';
    for (let i = 0; i < n; i++) s += C(area[0] + R() * area[2], area[1] + R() * area[3], 0.8 + R() * (rmax || 2.2), { fill: cols[i % cols.length], opacity: 0.35 + R() * 0.4 });
    return G(s, { 'clip-path': clip }); }

  // ---------- small props (the group emblems) ----------
  function friesCup(cx, cy, s, face) { // red cup + fries + smile (Snack Shack icon)
    let f = ''; const xs = [-0.34, -0.18, 0, 0.17, 0.33], hs = [0.5, 0.66, 0.74, 0.62, 0.48];
    xs.forEach((x, i) => { f += P(rr(cx + x * s - s * 0.07, cy - hs[i] * s - s * 0.05, s * 0.14, hs[i] * s + s * 0.2, s * 0.05), { fill: '#ffd23c', stroke: '#8a4a06', 'stroke-width': s * 0.045 }) + P('M' + r1(cx + x * s - s * 0.03) + ' ' + r1(cy - hs[i] * s) + 'v' + r1(hs[i] * s * 0.6), { stroke: '#fff3b0', 'stroke-width': s * 0.03, fill: 'none' }); });
    const cup = 'M' + r1(cx - s * 0.48) + ' ' + r1(cy - s * 0.08) + 'L' + r1(cx + s * 0.48) + ' ' + r1(cy - s * 0.08) + 'L' + r1(cx + s * 0.36) + ' ' + r1(cy + s * 0.62) + 'Q' + r1(cx) + ' ' + r1(cy + s * 0.7) + ' ' + r1(cx - s * 0.36) + ' ' + r1(cy + s * 0.62) + 'Z';
    f += P(cup, { fill: '#e8413c', stroke: '#6a1410', 'stroke-width': s * 0.05 }) + P('M' + r1(cx - s * 0.44) + ' ' + r1(cy + s * 0.02) + 'H' + r1(cx + s * 0.44), { stroke: '#ff8a80', 'stroke-width': s * 0.05 });
    if (face !== false) f += C(cx - s * 0.15, cy + s * 0.24, s * 0.045, { fill: '#3a0a08' }) + C(cx + s * 0.15, cy + s * 0.24, s * 0.045, { fill: '#3a0a08' }) + P('M' + r1(cx - s * 0.12) + ' ' + r1(cy + s * 0.38) + 'Q' + r1(cx) + ' ' + r1(cy + s * 0.48) + ' ' + r1(cx + s * 0.12) + ' ' + r1(cy + s * 0.38), { stroke: '#3a0a08', 'stroke-width': s * 0.04, fill: 'none' });
    return f; }
  function strawberry(cx, cy, s, rot) {
    const body = 'M' + r1(0) + ' ' + r1(s * 0.62) + 'C' + r1(-s * 0.5) + ' ' + r1(s * 0.35) + ' ' + r1(-s * 0.58) + ' ' + r1(-s * 0.2) + ' ' + r1(-s * 0.32) + ' ' + r1(-s * 0.36) + 'Q0 ' + r1(-s * 0.46) + ' ' + r1(s * 0.32) + ' ' + r1(-s * 0.36) + 'C' + r1(s * 0.58) + ' ' + r1(-s * 0.2) + ' ' + r1(s * 0.5) + ' ' + r1(s * 0.35) + ' 0 ' + r1(s * 0.62) + 'Z';
    let seeds = ''; [[-0.2, -0.12], [0.06, -0.18], [0.24, -0.05], [-0.28, 0.12], [-0.04, 0.06], [0.2, 0.18], [-0.12, 0.3], [0.06, 0.38]].forEach(([x, y]) => { seeds += E(x * s, y * s, s * 0.035, s * 0.05, { fill: '#fff4a0' }); });
    const leaf = 'M0 ' + r1(-s * 0.3) + 'L' + r1(-s * 0.34) + ' ' + r1(-s * 0.5) + 'L' + r1(-s * 0.12) + ' ' + r1(-s * 0.46) + 'L0 ' + r1(-s * 0.62) + 'L' + r1(s * 0.12) + ' ' + r1(-s * 0.46) + 'L' + r1(s * 0.34) + ' ' + r1(-s * 0.5) + 'Z';
    return G(P(body, { fill: '#ee3446', stroke: '#6a0c18', 'stroke-width': s * 0.06 }) + E(-s * 0.18, -s * 0.12, s * 0.12, s * 0.2, { fill: '#ffffff', opacity: 0.35, transform: 'rotate(20 ' + r1(-s * 0.18) + ' ' + r1(-s * 0.12) + ')' }) + seeds + P(leaf, { fill: '#4fbf3a', stroke: '#1d5a12', 'stroke-width': s * 0.05 }),
      { transform: 'translate(' + r1(cx) + ' ' + r1(cy) + ') rotate(' + (rot || 0) + ')' }); }
  function blueberry(cx, cy, r) { return C(cx, cy, r, { fill: '#3b5ad0', stroke: '#141f5a', 'stroke-width': r * 0.14 }) + C(cx - r * 0.1, cy - r * 0.05, r * 0.82, { fill: '#5a7ae8', opacity: 0.55 }) + P(starD(cx, cy - r * 0.1, r * 0.32, r * 0.14, 5), { fill: '#1d2a6a' }) + E(cx - r * 0.38, cy - r * 0.42, r * 0.22, r * 0.13, { fill: '#ffffff', opacity: 0.7 }); }
  function apple(cx, cy, s, col, rot) { const c = col || 'red', P1 = c === 'red' ? ['#ff6a5a', '#e8303a', '#9a1420', '#5a0a10'] : c === 'green' ? ['#d6ff8a', '#8acb3c', '#4a8a1c', '#23500c'] : ['#fff6c0', '#ffd34a', '#d88a0c', '#7a4206'];
    const body = 'M0 ' + r1(-s * 0.34) + 'C' + r1(s * 0.2) + ' ' + r1(-s * 0.5) + ' ' + r1(s * 0.62) + ' ' + r1(-s * 0.42) + ' ' + r1(s * 0.6) + ' ' + r1(s * 0.02) + 'C' + r1(s * 0.58) + ' ' + r1(s * 0.42) + ' ' + r1(s * 0.26) + ' ' + r1(s * 0.6) + ' 0 ' + r1(s * 0.5) + 'C' + r1(-s * 0.26) + ' ' + r1(s * 0.6) + ' ' + r1(-s * 0.58) + ' ' + r1(s * 0.42) + ' ' + r1(-s * 0.6) + ' ' + r1(s * 0.02) + 'C' + r1(-s * 0.62) + ' ' + r1(-s * 0.42) + ' ' + r1(-s * 0.2) + ' ' + r1(-s * 0.5) + ' 0 ' + r1(-s * 0.34) + 'Z';
    return G(P(body, { fill: P1[1], stroke: P1[3], 'stroke-width': s * 0.06 }) + E(s * 0.12, s * 0.16, s * 0.42, s * 0.3, { fill: P1[2], opacity: 0.35 }) + E(-s * 0.26, -s * 0.12, s * 0.12, s * 0.2, { fill: '#ffffff', opacity: 0.6, transform: 'rotate(25 ' + r1(-s * 0.26) + ' ' + r1(-s * 0.12) + ')' }) +
      P('M0 ' + r1(-s * 0.3) + 'q' + r1(s * 0.04) + ' ' + r1(-s * 0.16) + ' ' + r1(-s * 0.02) + ' ' + r1(-s * 0.3), { stroke: '#5a3410', 'stroke-width': s * 0.07, fill: 'none' }) + P('M' + r1(s * 0.02) + ' ' + r1(-s * 0.48) + 'q' + r1(s * 0.3) + ' ' + r1(-s * 0.16) + ' ' + r1(s * 0.38) + ' ' + r1(s * 0.02) + 'q' + r1(-s * 0.26) + ' ' + r1(s * 0.12) + ' ' + r1(-s * 0.38) + ' ' + r1(-s * 0.02) + 'Z', { fill: '#5ac83a', stroke: '#1d5a12', 'stroke-width': s * 0.045 }),
      { transform: 'translate(' + r1(cx) + ' ' + r1(cy) + ') rotate(' + (rot || 0) + ')' }); }
  function cherries(cx, cy, s, gold) { const f = gold ? '#ffcf3a' : '#e8303a', st = gold ? '#7a4206' : '#5a0a10';
    return P('M' + r1(cx - s * 0.28) + ' ' + r1(cy + s * 0.1) + 'Q' + r1(cx - s * 0.1) + ' ' + r1(cy - s * 0.4) + ' ' + r1(cx + s * 0.1) + ' ' + r1(cy - s * 0.55) + 'M' + r1(cx + s * 0.28) + ' ' + r1(cy + s * 0.12) + 'Q' + r1(cx + s * 0.2) + ' ' + r1(cy - s * 0.3) + ' ' + r1(cx + s * 0.1) + ' ' + r1(cy - s * 0.55), { stroke: gold ? '#a06808' : '#3a7a1a', 'stroke-width': s * 0.07, fill: 'none' }) +
      C(cx - s * 0.28, cy + s * 0.28, s * 0.24, { fill: f, stroke: st, 'stroke-width': s * 0.05 }) + C(cx + s * 0.3, cy + s * 0.3, s * 0.24, { fill: f, stroke: st, 'stroke-width': s * 0.05 }) + E(cx - s * 0.36, cy + s * 0.2, s * 0.07, s * 0.05, { fill: '#fff', opacity: 0.8 }) + E(cx + s * 0.22, cy + s * 0.22, s * 0.07, s * 0.05, { fill: '#fff', opacity: 0.8 }); }
  function grapes(cx, cy, s, col) { const c = col || ['#b07ae8', '#7a3ac8', '#3e1478']; let g = '';
    [[0, -0.36], [-0.22, -0.2], [0.22, -0.2], [-0.32, 0.02], [0, 0], [0.32, 0.02], [-0.18, 0.22], [0.18, 0.22], [0, 0.42]].forEach(([x, y]) => { g += C(cx + x * s, cy + y * s, s * 0.17, { fill: c[1], stroke: c[2], 'stroke-width': s * 0.035 }) + E(cx + x * s - s * 0.05, cy + y * s - s * 0.06, s * 0.05, s * 0.035, { fill: '#ffffff', opacity: 0.75 }); });
    return g + P('M' + r1(cx) + ' ' + r1(cy - s * 0.5) + 'q' + r1(s * 0.06) + ' ' + r1(-s * 0.14) + ' ' + r1(s * 0.2) + ' ' + r1(-s * 0.2), { stroke: '#5a3410', 'stroke-width': s * 0.06, fill: 'none' }) + P('M' + r1(cx + s * 0.04) + ' ' + r1(cy - s * 0.56) + 'q' + r1(-s * 0.34) + ' ' + r1(-s * 0.16) + ' ' + r1(-s * 0.4) + ' ' + r1(s * 0.06) + 'q' + r1(s * 0.24) + ' ' + r1(s * 0.06) + ' ' + r1(s * 0.4) + ' ' + r1(-s * 0.06) + 'Z', { fill: '#5ac83a', stroke: '#1d5a12', 'stroke-width': s * 0.04 }); }
  function pear(cx, cy, s, fill, ink) { const d = 'M0 ' + r1(-s * 0.5) + 'C' + r1(s * 0.2) + ' ' + r1(-s * 0.5) + ' ' + r1(s * 0.18) + ' ' + r1(-s * 0.12) + ' ' + r1(s * 0.4) + ' ' + r1(s * 0.14) + 'C' + r1(s * 0.6) + ' ' + r1(s * 0.4) + ' ' + r1(s * 0.3) + ' ' + r1(s * 0.6) + ' 0 ' + r1(s * 0.58) + 'C' + r1(-s * 0.3) + ' ' + r1(s * 0.6) + ' ' + r1(-s * 0.6) + ' ' + r1(s * 0.4) + ' ' + r1(-s * 0.4) + ' ' + r1(s * 0.14) + 'C' + r1(-s * 0.18) + ' ' + r1(-s * 0.12) + ' ' + r1(-s * 0.2) + ' ' + r1(-s * 0.5) + ' 0 ' + r1(-s * 0.5) + 'Z';
    return G(P(d, { fill, stroke: ink, 'stroke-width': s * 0.06 }) + E(-s * 0.16, s * 0.12, s * 0.08, s * 0.16, { fill: '#ffffff', opacity: 0.55 }) + P('M0 ' + r1(-s * 0.48) + 'v' + r1(-s * 0.16), { stroke: ink, 'stroke-width': s * 0.07 }), { transform: 'translate(' + r1(cx) + ' ' + r1(cy) + ')' }); }
  function citrus(cx, cy, r, rind, flesh) { let s = C(cx, cy, r, { fill: rind, stroke: '#5a3a0a', 'stroke-width': r * 0.08 }) + C(cx, cy, r * 0.84, { fill: '#fffbe8' });
    for (let i = 0; i < 8; i++) { const a0 = i * Math.PI / 4 + 0.06, a1 = (i + 1) * Math.PI / 4 - 0.06, R = r * 0.76; s += P('M' + r1(cx) + ' ' + r1(cy) + 'L' + r1(cx + Math.cos(a0) * R) + ' ' + r1(cy + Math.sin(a0) * R) + 'A' + r1(R) + ' ' + r1(R) + ' 0 0 1 ' + r1(cx + Math.cos(a1) * R) + ' ' + r1(cy + Math.sin(a1) * R) + 'Z', { fill: flesh }); }
    return s + C(cx, cy, r * 0.1, { fill: '#fffbe8' }) + E(cx - r * 0.35, cy - r * 0.4, r * 0.25, r * 0.12, { fill: '#ffffff', opacity: 0.6 }); }
  function crown(k, cx, cy, s, gems) { const d = 'M' + r1(cx - s) + ' ' + r1(cy + s * 0.45) + 'L' + r1(cx - s * 1.05) + ' ' + r1(cy - s * 0.45) + 'L' + r1(cx - s * 0.5) + ' ' + r1(cy) + 'L' + r1(cx) + ' ' + r1(cy - s * 0.7) + 'L' + r1(cx + s * 0.5) + ' ' + r1(cy) + 'L' + r1(cx + s * 1.05) + ' ' + r1(cy - s * 0.45) + 'L' + r1(cx + s) + ' ' + r1(cy + s * 0.45) + 'Z';
    const g = k.once('crg', () => k.lg('crg', GOLD));
    return P(d, { fill: g, stroke: '#7a4206', 'stroke-width': 4 }) + P(rr(cx - s * 1.02, cy + s * 0.28, s * 2.04, s * 0.32, s * 0.08), { fill: g, stroke: '#7a4206', 'stroke-width': 3.5 }) +
      ball(k, cx - s * 1.05, cy - s * 0.48, s * 0.14, 'gold', '#7a4206') + ball(k, cx, cy - s * 0.74, s * 0.16, (gems && gems[0]) || 'red', '#7a4206') + ball(k, cx + s * 1.05, cy - s * 0.48, s * 0.14, 'gold', '#7a4206') +
      gemOval(k, cx - s * 0.5, cy + s * 0.44, s * 0.12, s * 0.1, (gems && gems[1]) || 'blue', '#7a4206') + gemOval(k, cx, cy + s * 0.44, s * 0.14, s * 0.11, (gems && gems[2]) || 'red', '#7a4206') + gemOval(k, cx + s * 0.5, cy + s * 0.44, s * 0.12, s * 0.1, (gems && gems[3]) || 'green', '#7a4206'); }
  function heartLock(k, cx, cy, s, gem) { const g = k.once('hlg', () => k.lg('hlg', GOLD));
    return P('M' + r1(cx - s * 0.45) + ' ' + r1(cy - s * 0.6) + 'v' + r1(-s * 0.3) + 'a' + r1(s * 0.45) + ' ' + r1(s * 0.45) + ' 0 0 1 ' + r1(s * 0.9) + ' 0v' + r1(s * 0.3), { fill: 'none', stroke: '#7a4206', 'stroke-width': s * 0.3 }) + P('M' + r1(cx - s * 0.45) + ' ' + r1(cy - s * 0.6) + 'v' + r1(-s * 0.3) + 'a' + r1(s * 0.45) + ' ' + r1(s * 0.45) + ' 0 0 1 ' + r1(s * 0.9) + ' 0v' + r1(s * 0.3), { fill: 'none', stroke: g, 'stroke-width': s * 0.17 }) +
      P(heartD(cx, cy, s), { fill: g, stroke: '#7a4206', 'stroke-width': 4 }) + P(heartD(cx, cy - s * 0.04, s * 0.72), { fill: 'none', stroke: '#fff3b0', 'stroke-width': 2.5, opacity: 0.8 }) + gemOval(k, cx, cy - s * 0.02, s * 0.32, s * 0.3, gem || 'rainbow', '#7a4206'); }
  function stud(k, x, y, r, pal, ink) { return ball(k, x, y, r, pal || 'gold', ink, 1.6); }

  // ---------- backdrop inside the picture window ----------
  function backdrop(k, b, win) {
    const box = [win.x - 12, win.y - 12, win.w + 24, win.h + 24];
    let s = Rc(box[0], box[1], box[2], box[3], { fill: k.rg('bd', b.stops, 0.5, 0.66, 0.78) });
    if (b.scene) s += b.scene(k, win);
    if (b.rays) s += rays(300, 430, 620, 18, b.rays, b.rayOp || 0.16, 60);
    if (b.motif) s += Rc(box[0], box[1], box[2], box[3], { fill: k.pat('mo', b.mw || 110, b.mh || 110, b.motif), opacity: b.mop == null ? 0.22 : b.mop });
    s += E(300, 470, 210, 190, { fill: k.rg('glo', [[0, b.glow || '#ffffff', 0.55], [1, b.glow || '#ffffff', 0]]) });
    if (b.pod) s += b.pod(k);
    return s;
  }
  function podium(top, side, ink, o) { o = o || {}; const cx = 300, cy = o.y || 568, rx = o.rx || 150, ry = o.ry || 26, th = o.th == null ? 16 : o.th;
    return E(cx, cy + th, rx, ry, { fill: side, stroke: ink, 'stroke-width': 4 }) + Rc(cx - rx, cy, rx * 2, th, { fill: side }) + P('M' + (cx - rx) + ' ' + cy + 'v' + th + 'M' + (cx + rx) + ' ' + cy + 'v' + th, { stroke: ink, 'stroke-width': 4 }) +
      E(cx, cy, rx, ry, { fill: top, stroke: ink, 'stroke-width': 4 }) + E(cx - rx * 0.2, cy - ry * 0.25, rx * 0.55, ry * 0.4, { fill: '#ffffff', opacity: 0.28 }) + (o.extra || ''); }

  // ================= v3 CARD STYLE: SHINY COLLECTOR (the user picked concept B) =================
  // A trading-card look: a layered foil frame (metal band + texture + bevel + engraved dots + jewels), a full-art scene per group,
  // the group medallion top-left, a rarity ribbon top-right, a dark glass name panel (name, stars, card No., group). The RARITY sets the foil
  // (Pearl -> Sapphire -> Amethyst -> Gold -> Holo) and its ornaments; the GROUP sets the scene (cozy room / diner / orchard) and the medallion.
  const O = { x: 0, y: 0, w: 600, h: 894, r: 40 };
  const WN = { x: 34, y: 34, w: 532, h: 826, r: 26 };
  const PY = 672;                                    // top of the name panel
  const FOIL = [
    { name: 'Pearl Foil', st: [[0, '#ffffff'], [0.25, '#f7eee4'], [0.5, '#e0cfbd'], [0.72, '#fff9f2'], [1, '#d2bea8']], edge: '#9a7c5e', ink: '#4e3622', hi: '#ffffff',
      panel: [[0, '#7a6050'], [1, '#2a1c14']], jewel: null, gem: 'pearl', bez: 'pearl', ribbon: [[0, '#fff8ee'], [1, '#d8c2aa']], rtx: '#5a3e26' },
    { name: 'Sapphire Foil', st: [[0, '#e8f5ff'], [0.22, '#8cc8ff'], [0.48, '#2f7fe0'], [0.7, '#a6d8ff'], [1, '#2a62c4']], edge: '#173f8a', ink: '#0e2a66', hi: '#d8eeff',
      panel: [[0, '#2458b0'], [1, '#081a44']], jewel: 'blue', gem: 'blue', bez: 'silver', ribbon: [[0, '#7cc0ff'], [1, '#2a62c4']], rtx: '#ffffff' },
    { name: 'Amethyst Foil', st: [[0, '#f8ecff'], [0.22, '#cf9cff'], [0.48, '#7c34d4'], [0.7, '#dcb0ff'], [1, '#5a22aa']], edge: '#3a1078', ink: '#2a0a5a', hi: '#f0dcff',
      panel: [[0, '#5e22ae'], [1, '#170632']], jewel: 'purple', gem: 'purple', bez: 'gold', ribbon: [[0, '#c98cff'], [1, '#6a2cc4']], rtx: '#ffffff' },
    { name: 'Gold Foil', st: [[0, '#fff9d8'], [0.2, '#ffdc6a'], [0.45, '#d8900e'], [0.66, '#ffe792'], [0.85, '#e8a62a'], [1, '#a8620a']], edge: '#7a4204', ink: '#5a2e02', hi: '#fff6c8',
      panel: [[0, '#8c4c08'], [1, '#2a1402']], jewel: 'red', gem: 'red', bez: 'gold', ribbon: [[0, '#ffe27a'], [1, '#d8900e']], rtx: '#ffffff' },
    { name: 'Rainbow Holo', st: null, edge: '#7a3ac8', ink: '#4a1a8a', hi: '#ffffff',
      panel: [[0, '#6a34c0'], [1, '#1a0838']], jewel: 'rainbow', gem: 'rainbow', bez: 'pearl', ribbon: null, rtx: '#ffffff' }];

  // ---------- small helpers ----------
  function perim(x, y, w, h, r, step) {   // points along a rounded rect (straight runs + quarter arcs)
    const seg = [], out = [];
    const L = [[x + r, y, x + w - r, y], [x + w, y + r, x + w, y + h - r], [x + w - r, y + h, x + r, y + h], [x, y + h - r, x, y + r]];
    const A = [[x + w - r, y + r, -90], [x + w - r, y + h - r, 0], [x + r, y + h - r, 90], [x + r, y + r, 180]];
    for (let i = 0; i < 4; i++) { seg.push({ t: 'l', p: L[i], len: Math.hypot(L[i][2] - L[i][0], L[i][3] - L[i][1]) }); seg.push({ t: 'a', p: A[i], len: Math.PI * r / 2 }); }
    const tot = seg.reduce((a, s) => a + s.len, 0), n = Math.round(tot / step);
    for (let j = 0; j < n; j++) { let d = j * tot / n; for (const s of seg) { if (!s.len) continue; if (d > s.len) { d -= s.len; continue; } const f = d / s.len;
      if (s.t === 'l') out.push([s.p[0] + (s.p[2] - s.p[0]) * f, s.p[1] + (s.p[3] - s.p[1]) * f]); else { const a = (s.p[2] + 90 * f) * Math.PI / 180; out.push([s.p[0] + Math.cos(a) * r, s.p[1] + Math.sin(a) * r]); } break; } }
    return out;
  }
  function bezel(k, x, y, r, metal, gem, ink) { return ball(k, x, y, r, metal, ink) + C(x, y, r * 0.66, { fill: '#000000', opacity: 0.25 }) + ball(k, x, y, r * 0.6, gem, ink, 1.2); }
  function diamond(k, x, y, w, h, gem, ink) { const g = k.once('dm_' + gem, () => k.lg('dm_' + gem, BALL[gem], 0, 0, 1, 1));
    return P('M' + x + ' ' + (y - h) + 'L' + (x + w) + ' ' + y + 'L' + x + ' ' + (y + h) + 'L' + (x - w) + ' ' + y + 'Z', { fill: g, stroke: ink, 'stroke-width': 3 }) +
      P('M' + x + ' ' + (y - h) + 'L' + (x + w * 0.45) + ' ' + y + 'L' + x + ' ' + (y + h * 0.3) + 'L' + (x - w * 0.45) + ' ' + y + 'Z', { fill: '#ffffff', opacity: 0.35 }) + E(x - w * 0.25, y - h * 0.4, w * 0.16, h * 0.1, { fill: '#ffffff', opacity: 0.9 }); }
  function heartGem(k, x, y, s, ink) { const g = k.once('hg', () => k.rg('hg', BALL.red, 0.4, 0.35, 0.75));
    return P(heartD(x, y, s), { fill: g, stroke: ink, 'stroke-width': 3.5 }) + P(heartD(x, y - s * 0.06, s * 0.6), { fill: '#ffffff', opacity: 0.18 }) + E(x - s * 0.42, y - s * 0.45, s * 0.2, s * 0.12, { fill: '#ffffff', opacity: 0.9, transform: 'rotate(-30 ' + r1(x - s * 0.42) + ' ' + r1(y - s * 0.45) + ')' }); }
  // a filigree curl with a ball end (cute, round - not RPG): drawn in 100 units from (0,0) curling to the right / down
  function curl(x, y, s, rot, flip, metal, ink) { const d = 'M0 0C0 -34 46 -40 58 -12C66 8 46 20 34 10C26 3 32 -8 40 -5';
    return G(P(d, { fill: 'none', stroke: ink, 'stroke-width': 17 }) + P(d, { fill: 'none', stroke: metal, 'stroke-width': 10 }) + P(d, { fill: 'none', stroke: '#ffffff', 'stroke-width': 3, opacity: 0.6 }) + C(40, -5, 8, { fill: metal, stroke: ink, 'stroke-width': 3 }) + C(38, -7, 2.5, { fill: '#fff' }),
      { transform: 'translate(' + r1(x) + ' ' + r1(y) + ') rotate(' + rot + ') scale(' + (flip ? -s : s) + ' ' + s + ')' }); }
  function curlT(t, m, s, metal, ink) { const d = 'M0 0C0 -34 46 -40 58 -12C66 8 46 20 34 10C26 3 32 -8 40 -5';
    return G(P(d, { fill: 'none', stroke: ink, 'stroke-width': 17 }) + P(d, { fill: 'none', stroke: metal, 'stroke-width': 10 }) + P(d, { fill: 'none', stroke: '#ffffff', 'stroke-width': 3, opacity: 0.6 }) + C(40, -5, 8, { fill: metal, stroke: ink, 'stroke-width': 3 }) + C(38, -7, 2.5, { fill: '#fff' }),
      { transform: 'translate(' + t + ') ' + (m || '') + ' scale(' + s + ')' }); }
  function prism(k, x, y, h, rot, ink) { const g = k.once('pr', () => k.lg('pr', [[0, '#ffffff'], [0.3, '#ffd1ef'], [0.55, '#c8f0ff'], [0.8, '#e6d2ff'], [1, '#ffffff']], 0, 0, 1, 1));
    const w = h * 0.42, d = 'M0 ' + (-h) + 'L' + (w / 2) + ' ' + (-h + w * 0.55) + 'L' + (w / 2) + ' 0L0 ' + (w * 0.4) + 'L' + (-w / 2) + ' 0L' + (-w / 2) + ' ' + (-h + w * 0.55) + 'Z';
    return G(P(d, { fill: g, stroke: ink, 'stroke-width': 2.5 }) + P('M0 ' + (-h) + 'L0 ' + (w * 0.4) + 'L' + (-w / 2) + ' 0L' + (-w / 2) + ' ' + (-h + w * 0.55) + 'Z', { fill: '#ffffff', opacity: 0.4 }), { transform: 'translate(' + r1(x) + ' ' + r1(y) + ') rotate(' + rot + ')' }); }
  function emblemArt(g, cx, cy, s) {
    if (g === 'pet') return paw(cx, cy + s * 0.04, s * 0.9, '#ff8fb1', 0, { stroke: '#9a2a5a', 'stroke-width': s * 0.06 });
    if (g === 'snack') return friesCup(cx, cy + s * 0.06, s * 0.9);
    if (g === 'fruit') return strawberry(cx, cy + s * 0.04, s * 1.0, -8);
    return emblemMore(g, cx, cy, s);
  }

  // ---------- the full-art scenes ----------
  // rarity grade of the light: 0 day, 1 cool day, 2 twilight with stars, 3 golden hour with rays, 4 pastel dream with a rainbow
  const SKY = [['#fff6ea', '#ffe2c8'], ['#eaf6ff', '#b8dcff'], ['#e8d6ff', '#9a72e0'], ['#fff4c8', '#ffc26a'], ['#ffeefa', '#cfe6ff']];
  function persp(vx, vy, rows, cols, H, fill, alt, x0, x1) { // a checker / plank floor in perspective (rows = y lines, cols = x at the bottom line H)
    let s = ''; const X = (bx, y) => vx + (bx - vx) * (y - vy) / (H - vy);
    for (let j = 0; j < rows.length - 1; j++) for (let i = 0; i < cols.length - 1; i++) { if (alt && (i + j) % 2) continue; const y0 = rows[j], y1 = rows[j + 1];
      s += P('M' + r1(X(cols[i], y0)) + ' ' + y0 + 'L' + r1(X(cols[i + 1], y0)) + ' ' + y0 + 'L' + r1(X(cols[i + 1], y1)) + ' ' + y1 + 'L' + r1(X(cols[i], y1)) + ' ' + y1 + 'Z', { fill }); }
    return s; }
  function yarn(x, y, s) { return G(C(0, 0, 30, { fill: '#ff8fb8', stroke: '#a83a6a', 'stroke-width': 3 }) + P('M-24 -12Q0 -30 24 -14M-29 4Q0 -16 28 6M-22 20Q0 2 20 22M-6 -29Q14 0 -4 29', { fill: 'none', stroke: '#ffd0e4', 'stroke-width': 3 }) + P('M26 14Q48 22 58 10', { fill: 'none', stroke: '#ff8fb8', 'stroke-width': 3.5 }) + E(-10, -14, 8, 4, { fill: '#fff', opacity: 0.7 }), { transform: 'translate(' + x + ' ' + y + ') scale(' + s + ')' }); }
  function bowl(x, y, s) { return G(P('M-40 -6H40L32 16Q0 24 -32 16Z', { fill: '#4aa8ff', stroke: '#1d4a8a', 'stroke-width': 3.5 }) + E(0, -6, 40, 9, { fill: '#2a6ad0', stroke: '#1d4a8a', 'stroke-width': 3 }) + [[-16, -10], [-4, -12], [8, -10], [20, -9], [-8, -6], [12, -5]].map(p => C(p[0], p[1], 5, { fill: '#c9874a', stroke: '#7a4a1c', 'stroke-width': 1.5 })).join('') + bone(24, -22, 30, 12, -20, '#fff6e6', '#8a6a4a', 2) + P('M-30 4H24', { stroke: '#ffffff', 'stroke-width': 3, opacity: 0.5 }), { transform: 'translate(' + x + ' ' + y + ') scale(' + s + ')' }); }
  function soda(x, y, s) { return G(P('M-20 -50H20L15 20Q0 26 -15 20Z', { fill: '#ff5a6a', stroke: '#8a1a28', 'stroke-width': 3.5 }) + P('M-18 -30H18', { stroke: '#ffffff', 'stroke-width': 8 }) + P('M-18 -30H18', { stroke: '#ff9aa6', 'stroke-width': 3 }) + P(rr(-24, -60, 48, 12, 5), { fill: '#ffffff', stroke: '#8a1a28', 'stroke-width': 3 }) + P('M6 -60L16 -92', { stroke: '#8a1a28', 'stroke-width': 9 }) + P('M6 -60L16 -92', { stroke: '#7cc8ff', 'stroke-width': 5 }) + P('M-12 -20V10', { stroke: '#ffffff', 'stroke-width': 4, opacity: 0.5 }), { transform: 'translate(' + x + ' ' + y + ') scale(' + s + ')' }); }
  function candy(x, y, s, col, rot) { return G(P('M-14 0L-30 -12L-28 12Z', { fill: col, stroke: '#5a1a3a', 'stroke-width': 2.5 }) + P('M14 0L30 -12L28 12Z', { fill: col, stroke: '#5a1a3a', 'stroke-width': 2.5 }) + C(0, 0, 15, { fill: col, stroke: '#5a1a3a', 'stroke-width': 3 }) + P('M-10 -8Q0 2 10 -8M-10 6Q0 14 10 4', { fill: 'none', stroke: '#ffffff', 'stroke-width': 3, opacity: 0.8 }) + E(-5, -7, 4, 2.5, { fill: '#fff' }), { transform: 'translate(' + x + ' ' + y + ') rotate(' + (rot || 0) + ') scale(' + s + ')' }); }
  function tree(x, y, s, fruit) { return G(P(rr(-8, -10, 16, 60, 6), { fill: '#a8642e', stroke: '#5a3010', 'stroke-width': 3 }) + C(0, -40, 46, { fill: '#5cc44a', stroke: '#2a6a1c', 'stroke-width': 3.5 }) + C(-26, -20, 28, { fill: '#5cc44a', stroke: '#2a6a1c', 'stroke-width': 3.5 }) + C(26, -22, 30, { fill: '#5cc44a', stroke: '#2a6a1c', 'stroke-width': 3.5 }) +
      C(-4, -40, 40, { fill: '#6cd458' }) + C(-24, -20, 22, { fill: '#6cd458' }) + C(24, -22, 24, { fill: '#6cd458' }) + E(-14, -62, 16, 8, { fill: '#b8f08a', opacity: 0.7 }) + [[-20, -44], [14, -58], [22, -24], [-30, -14], [2, -20]].map(p => C(p[0], p[1], 6, { fill: fruit, stroke: '#7a1420', 'stroke-width': 1.8 }) + C(p[0] - 2, p[1] - 2, 1.8, { fill: '#fff' })).join(''), { transform: 'translate(' + x + ' ' + y + ') scale(' + s + ')' }); }
  function flower(x, y, s, col) { let p = ''; for (let i = 0; i < 5; i++) { const a = i * 72 * Math.PI / 180; p += E(Math.cos(a) * 7, Math.sin(a) * 7, 6, 4, { fill: col, transform: 'rotate(' + (i * 72) + ' ' + r1(Math.cos(a) * 7) + ' ' + r1(Math.sin(a) * 7) + ')' }); }
    return G(P('M0 6V26', { stroke: '#3a8a2a', 'stroke-width': 3 }) + p + C(0, 0, 4.5, { fill: '#ffc83c' }), { transform: 'translate(' + x + ' ' + y + ') scale(' + s + ')' }); }
  function butterfly(x, y, s, col) { return G(E(-9, -6, 10, 8, { fill: col, stroke: '#5a2a6a', 'stroke-width': 2 }) + E(9, -6, 10, 8, { fill: col, stroke: '#5a2a6a', 'stroke-width': 2 }) + E(-7, 6, 7, 5, { fill: col, stroke: '#5a2a6a', 'stroke-width': 2 }) + E(7, 6, 7, 5, { fill: col, stroke: '#5a2a6a', 'stroke-width': 2 }) + E(0, 0, 2.5, 9, { fill: '#5a2a6a' }) +
      '<animateTransform attributeName="transform" type="translate" additive="sum" values="0 0;4 -8;0 0" dur="2.6s" repeatCount="indefinite"/>', { transform: 'translate(' + x + ' ' + y + ') scale(' + s + ')' }); }

  function scene(k, g, rar, F) {
    const x = WN.x, y = WN.y, w = WN.w, fl = 548;   // fl = where the floor meets the wall
    const sky = SKY[rar];
    let s = Rc(x, y, w, PY - y + 20, { fill: k.lg('sky', [[0, sky[0]], [1, sky[1]]]) });
    if (rar === 2) s += specks(k, null, 7, 60, [x, y, w, fl - y], ['#ffffff', '#fff3b0'], 2.4);
    if (rar === 4) s += Rc(x, y, w, PY - y, { fill: holo(k, 'sh', 0.35) });
    if (rar >= 3) s += rays(300, 330, 640, 20, '#ffffff', rar === 3 ? 0.4 : 0.28, 80);
    if (g === 'pet') {
      // wallpaper: soft stripes + paws, a round window with curtains, a little framed heart
      s += Rc(x, y, w, fl - y, { fill: k.pat('stp', 60, 60, Rc(0, 0, 30, 60, { fill: '#ffffff', opacity: rar === 2 ? 0.08 : 0.3 })) });
      s += Rc(x, y, w, fl - y, { fill: k.pat('paws', 120, 120, paw(30, 34, 24, '#ffffff', -18, { opacity: 0.45 }) + paw(90, 94, 20, '#ffffff', 16, { opacity: 0.4 })) });
      s += C(468, 226, 58, { fill: '#ffffff', stroke: '#b07a4a', 'stroke-width': 8 }) + C(468, 226, 50, { fill: k.lg('win', [[0, rar === 2 ? '#3a2a8a' : rar === 3 ? '#ffcf6a' : '#9fdcff'], [1, rar === 2 ? '#8a5ae0' : rar === 3 ? '#ff9a5a' : '#e0f6ff']]) }) +
        P('M468 176V276M418 226H518', { stroke: '#b07a4a', 'stroke-width': 6 }) + (rar === 2 ? moonSm(488, 206, 14) : C(450, 208, 14, { fill: '#fff6a0', opacity: 0.9 })) +
        P('M402 160Q420 230 404 300Q392 300 384 296Q404 230 386 162Z', { fill: '#ff9fbc', stroke: '#b0506e', 'stroke-width': 3 }) + P('M534 160Q516 230 532 300Q544 300 552 296Q532 230 550 162Z', { fill: '#ff9fbc', stroke: '#b0506e', 'stroke-width': 3 }) + P(rr(380, 150, 176, 14, 7), { fill: '#b07a4a' });
      s += P(rr(76, 200, 80, 92, 10), { fill: '#fff6e6', stroke: '#b07a4a', 'stroke-width': 7 }) + P(heartD(116, 248, 22), { fill: '#ff7fa8' });
      // wood floor in perspective + a round rug + toys
      s += Rc(x, fl, w, PY - fl + 20, { fill: k.lg('flr', [[0, '#e8b47a'], [1, '#c4844a']]) });
      s += persp(300, 300, [fl, 560, 576, 598, 628, 668, 720], [-460, -340, -220, -100, 20, 140, 260, 380, 500, 620, 740, 860, 980, 1100], 720, '#d89a5c', true);
      s += Rc(x, fl - 4, w, 8, { fill: '#a8683a' }) + Rc(x, fl - 4, w, 3, { fill: '#ffffff', opacity: 0.4 });
      s += E(300, 640, 214, 36, { fill: '#b05070', opacity: 0.3 }) + E(300, 632, 210, 36, { fill: k.lg('rug', [[0, '#ffd6e2'], [1, '#ff9fbc']]), stroke: '#b0506e', 'stroke-width': 4 }) + E(300, 630, 176, 26, { fill: 'none', stroke: '#ffffff', 'stroke-width': 4, 'stroke-dasharray': '12 9', opacity: 0.9 });
      s += yarn(92, 620, 0.9) + bowl(512, 626, 0.9);
    } else if (g === 'snack') {
      // diner: tiled wall band, sprinkles, a neon star, checker floor, a soda + candies
      s += Rc(x, y, w, fl - y, { fill: k.pat('spr', 120, 120, [[14, 18, 30, '#ff7aa8'], [64, 30, -40, '#ffd23c'], [34, 66, 70, '#5ab8ff'], [92, 80, 10, '#5cd67a'], [8, 104, -70, '#b77cff'], [70, 112, 45, '#ff7aa8'], [104, 46, -15, '#ffffff']].map(q => Rc(q[0], q[1], 18, 6, { rx: 3, fill: q[3], transform: 'rotate(' + q[2] + ' ' + (q[0] + 9) + ' ' + (q[1] + 3) + ')', opacity: 0.75 })).join('')) });
      s += Rc(x, 420, w, fl - 420, { fill: k.pat('tile', 34, 34, Rc(0, 0, 34, 34, { fill: '#c8f2e6' }) + Rc(1.5, 1.5, 31, 31, { fill: '#e8fff8' })) }) + Rc(x, 412, w, 12, { fill: '#ff6f7d' }) + Rc(x, 412, w, 4, { fill: '#ffffff', opacity: 0.5 });
      s += G(P(starD(110, 190, 46, 22), { fill: 'none', stroke: '#ff5aa8', 'stroke-width': 14, opacity: 0.35 }) + P(starD(110, 190, 46, 22), { fill: 'none', stroke: '#ffd0ec', 'stroke-width': 5 }) + '<animate attributeName="opacity" values="1;0.55;1;1" dur="2.4s" repeatCount="indefinite"/>');
      s += G(P('M430 170Q470 140 510 170', { fill: 'none', stroke: '#5ad0ff', 'stroke-width': 12, opacity: 0.35 }) + P('M430 170Q470 140 510 170', { fill: 'none', stroke: '#d8f6ff', 'stroke-width': 4 }) + C(470, 196, 12, { fill: 'none', stroke: '#d8f6ff', 'stroke-width': 4 }));
      s += Rc(x, fl, w, PY - fl + 20, { fill: '#fff6f0' }) + persp(300, 290, [fl, 562, 580, 604, 636, 678, 730], [-560, -440, -320, -200, -80, 40, 160, 280, 400, 520, 640, 760, 880, 1000, 1120], 730, '#ff6f7d', true);
      s += Rc(x, fl - 6, w, 10, { fill: '#ffd23c' }) + Rc(x, fl - 6, w, 3, { fill: '#ffffff', opacity: 0.6 });
      s += E(300, 636, 190, 26, { fill: '#000000', opacity: 0.14 });
      s += soda(94, 640, 0.95) + candy(498, 628, 1, '#7cc8ff', -20) + candy(536, 650, 0.8, '#ff8fb8', 25);
    } else if (g !== 'fruit' && GROUPS.some(gg => gg[0] === g)) {
      s += sceneMore(k, g, rar, x, y, w, fl);
    } else {
      // orchard: clouds, far hills, two fruit trees, grass with flowers, butterflies
      s += C(300, 210, 90, { fill: rar === 2 ? '#fff3c0' : '#fff7c8', opacity: rar === 2 ? 0.5 : 0.75 }) + C(300, 210, 130, { fill: '#ffffff', opacity: 0.2 });
      s += E(110, 120, 56, 20, { fill: '#ffffff', opacity: 0.9 }) + E(146, 106, 36, 24, { fill: '#ffffff', opacity: 0.9 }) + E(470, 150, 52, 18, { fill: '#ffffff', opacity: 0.85 }) + E(500, 140, 30, 18, { fill: '#ffffff', opacity: 0.85 });
      s += P('M' + x + ' 470Q150 400 280 450T' + (x + w) + ' 430V' + (PY + 20) + 'H' + x + 'Z', { fill: rar === 2 ? '#7a6ac8' : '#a8dc8a' }) + P('M' + x + ' 500Q200 450 380 490T' + (x + w) + ' 470V' + (PY + 20) + 'H' + x + 'Z', { fill: rar === 2 ? '#5a8a7a' : '#8ccf6c' });
      s += tree(96, 470, 1.05, '#ff4d5e') + tree(508, 462, 0.95, rar === 3 ? '#ffc83c' : '#ff9a3c');
      s += P('M' + x + ' 560Q300 520 ' + (x + w) + ' 556V' + (PY + 20) + 'H' + x + 'Z', { fill: k.lg('grs', [[0, '#7fd662'], [1, '#4fae46']]) });
      s += [[70, 600, '#ffffff'], [120, 630, '#ffd6ea'], [480, 600, '#fff3a0'], [530, 636, '#ffffff'], [440, 646, '#ffd6ea'], [160, 590, '#fff3a0']].map(p => flower(p[0], p[1], 1, p[2])).join('');
      s += E(300, 632, 180, 22, { fill: '#1d5a12', opacity: 0.16 });
      s += butterfly(140, 330, 1.1, '#ffb0d8') + butterfly(470, 380, 0.9, '#a8dcff');
    }
    s += E(300, 400, 240, 230, { fill: k.rg('glo', [[0, '#ffffff', rar ? 0.7 : 0.55], [0.6, '#ffffff', 0.18], [1, '#ffffff', 0]]) });
    if (rar === 4) s += P('M90 330A210 210 0 0 1 510 330', { fill: 'none', stroke: k.lg('arc', RBS.map((c, i) => [i / 5, c]), 0, 0, 1, 0), 'stroke-width': 26, opacity: 0.35 });
    return s;
  }
  function moonSm(x, y, r) { return P('M' + (x + r * 0.2) + ' ' + (y - r) + 'A' + r + ' ' + r + ' 0 1 0 ' + r1(x + r * 0.95) + ' ' + r1(y + r * 0.45) + 'A' + r1(r * 0.78) + ' ' + r1(r * 0.78) + ' 0 1 1 ' + (x + r * 0.2) + ' ' + (y - r) + 'Z', { fill: '#fff3a0' }); }

  // ================= v3c (PlushCrush, 2026-12-04): the groups the hand-off left out =================
  // Same vocabulary as the three designed scenes: flat fills with a dark outline of their own colour, a white highlight,
  // the rarity's light under it all (scene() draws the sky, twilight specks, holo and rays first, the glow and the rainbow
  // arc after). The creature stands in the middle (x ~120-480, feet at ~656), so the props keep to the sides.
  const tr = (x, y, s, r) => 'translate(' + r1(x) + ' ' + r1(y) + ')' + (r ? ' rotate(' + r + ')' : '') + (s != null && s !== 1 ? ' scale(' + r1(s * 1000) / 1000 + ')' : '');
  function weed(x0, y0, h, col, dk) { const d = 'M' + x0 + ' ' + y0 + 'C' + (x0 - 18) + ' ' + r1(y0 - h * 0.3) + ' ' + (x0 + 18) + ' ' + r1(y0 - h * 0.5) + ' ' + x0 + ' ' + r1(y0 - h * 0.7) + 'S' + (x0 - 6) + ' ' + r1(y0 - h * 0.95) + ' ' + (x0 + 6) + ' ' + r1(y0 - h);
    return P(d, { fill: 'none', stroke: dk, 'stroke-width': 17 }) + P(d, { fill: 'none', stroke: col, 'stroke-width': 11 }) + P(d, { fill: 'none', stroke: '#ffffff', 'stroke-width': 3, opacity: 0.35, transform: 'translate(-3 0)' }); }
  function coral(x0, y0, s, col, dk) { const d = 'M0 0V-60M0 -30L-26 -58V-80M0 -42L24 -70V-92M-26 -58L-40 -70M24 -70L40 -78';
    return G(P(d, { fill: 'none', stroke: dk, 'stroke-width': 20 }) + P(d, { fill: 'none', stroke: col, 'stroke-width': 14 }) + P('M-4 -10V-52', { stroke: '#ffffff', 'stroke-width': 3, opacity: 0.45 }), { transform: tr(x0, y0, s) }); }
  function fish(cx, cy, s, col, dk, flip) { return G(P('M-30 0Q-8 -22 18 -6L34 -18L30 0L34 18L18 6Q-8 22 -30 0Z', { fill: col, stroke: dk, 'stroke-width': 3.5 }) + C(-16, -3, 4.5, { fill: '#1a1030' }) + C(-17.5, -4.5, 1.6, { fill: '#ffffff' }) +
      P('M0 -10Q6 0 0 10', { fill: 'none', stroke: dk, 'stroke-width': 2.5, opacity: 0.6 }) + E(-6, -9, 8, 3, { fill: '#ffffff', opacity: 0.5 }), { transform: tr(cx, cy) + ' scale(' + (flip ? -s : s) + ' ' + s + ')' }); }
  function shell(cx, cy, s, fill, ink) { const n = 7, a0 = -1.22, a1 = 1.22, R = 40; let d = 'M-8 2L' + r1(Math.sin(a0) * R) + ' ' + r1(-Math.cos(a0) * R), ribs = '';
    for (let i = 0; i < n; i++) { const b0 = a0 + (a1 - a0) * i / n, b1 = a0 + (a1 - a0) * (i + 1) / n, bm = (b0 + b1) / 2;
      d += 'Q' + r1(Math.sin(bm) * R * 1.14) + ' ' + r1(-Math.cos(bm) * R * 1.14) + ' ' + r1(Math.sin(b1) * R) + ' ' + r1(-Math.cos(b1) * R); if (i) ribs += 'M0 -2L' + r1(Math.sin(b0) * R * 0.9) + ' ' + r1(-Math.cos(b0) * R * 0.9); }
    return G(P(d + 'L8 2Z', { fill, stroke: ink, 'stroke-width': 3.5 }) + P(ribs, { fill: 'none', stroke: ink, 'stroke-width': 2.2, opacity: 0.5 }) + P(rr(-14, 0, 28, 9, 3), { fill, stroke: ink, 'stroke-width': 3 }) +
      E(-13, -24, 6, 10, { fill: '#ffffff', opacity: 0.6, transform: 'rotate(-20 -13 -24)' }), { transform: tr(cx, cy, s) }); }
  function starfish(cx, cy, s) { return G(P(starD(0, 0, 27, 12), { fill: '#ff9a5a', stroke: '#9a3a10', 'stroke-width': 3.5 }) + [[0, -15], [13, -4], [8, 11], [-8, 11], [-13, -4], [0, 0]].map(p => C(p[0], p[1], 2.4, { fill: '#ffe0b0' })).join(''), { transform: tr(cx, cy, s, -12) }); }
  function pine(x0, y0, s, col, dk) { const t = (w, y1, y2) => 'M' + (-w) + ' ' + y1 + 'L0 ' + y2 + 'L' + w + ' ' + y1 + 'Z';
    return G(P(rr(-7, -20, 14, 26, 4), { fill: '#8a5a2e', stroke: '#4a2a10', 'stroke-width': 3 }) + P(t(56, -16, -100), { fill: col, stroke: dk, 'stroke-width': 4 }) + P(t(46, -64, -146), { fill: col, stroke: dk, 'stroke-width': 4 }) + P(t(34, -112, -186), { fill: col, stroke: dk, 'stroke-width': 4 }) +
      P('M-6 -168L-20 -130M-8 -122L-30 -82M-10 -74L-40 -32', { stroke: '#ffffff', 'stroke-width': 4, opacity: 0.3 }), { transform: tr(x0, y0, s) }); }
  function mushroom(x0, y0, s, cap) { return G(P('M-12 0Q-14 -26 -10 -34H10Q14 -26 12 0Z', { fill: '#fff6e6', stroke: '#8a6a4a', 'stroke-width': 3 }) + P('M-34 -30Q-30 -66 0 -68Q30 -66 34 -30Q0 -22 -34 -30Z', { fill: cap, stroke: '#7a1a1a', 'stroke-width': 3.5 }) +
      C(-14, -48, 6, { fill: '#ffffff' }) + C(10, -54, 5, { fill: '#ffffff' }) + C(19, -38, 4, { fill: '#ffffff' }) + C(-24, -36, 3.5, { fill: '#ffffff' }), { transform: tr(x0, y0, s) }); }
  function logP(x0, y0, s) { return G(P(rr(-62, -34, 124, 38, 18), { fill: '#b06e36', stroke: '#5a3010', 'stroke-width': 3.5 }) + E(60, -15, 13, 19, { fill: '#f2cc94', stroke: '#5a3010', 'stroke-width': 3 }) + E(60, -15, 7, 11, { fill: 'none', stroke: '#c8905a', 'stroke-width': 2.5 }) +
      P('M-48 -22H26M-40 -8H16', { stroke: '#7a4218', 'stroke-width': 3, opacity: 0.55 }) + P('M-36 -32Q-28 -48 -14 -40Q-4 -52 8 -36Z', { fill: '#5cc44a', stroke: '#2a6a1c', 'stroke-width': 3 }), { transform: tr(x0, y0, s) }); }
  function bush(x0, y0, s, col, dk) { const b = [[-30, 0, 26], [0, -16, 32], [30, 0, 26]];
    return G(b.map(([x, y, r]) => C(x, y, r + 3.5, { fill: dk })).join('') + b.map(([x, y, r]) => C(x, y, r, { fill: col })).join('') + E(-6, -30, 14, 6, { fill: '#ffffff', opacity: 0.35 }), { transform: tr(x0, y0, s) }); }
  function cloud(cx, cy, s, shade) { const b = [[-36, 6, 26], [-10, -10, 32], [22, -4, 28], [44, 10, 20], [2, 12, 30]];
    return G(b.map(([x, y, r]) => C(x, y + 3, r + 3, { fill: shade || '#b8c4e8' })).join('') + b.map(([x, y, r]) => C(x, y, r, { fill: '#ffffff' })).join('') + E(-14, -22, 14, 6, { fill: '#ffffff' }), { transform: tr(cx, cy, s) }); }
  function crescent(cx, cy, r, fill, ink) { return P('M' + r1(cx + r * 0.2) + ' ' + r1(cy - r) + 'A' + r + ' ' + r + ' 0 1 0 ' + r1(cx + r * 0.95) + ' ' + r1(cy + r * 0.45) + 'A' + r1(r * 0.78) + ' ' + r1(r * 0.78) + ' 0 1 1 ' + r1(cx + r * 0.2) + ' ' + r1(cy - r) + 'Z', { fill, stroke: ink || 'none', 'stroke-width': ink ? 3 : 0 }); }
  function balloon(cx, cy, s) { return G(P('M0 -60C40 -60 46 -10 14 22H-14C-46 -10 -40 -60 0 -60Z', { fill: '#ff7a9a', stroke: '#8a1a3a', 'stroke-width': 3.5 }) + P('M0 -60C14 -40 14 0 6 22M0 -60C-14 -40 -14 0 -6 22', { fill: 'none', stroke: '#ffd23c', 'stroke-width': 5 }) +
      P('M-12 22L-8 36M12 22L8 36', { stroke: '#7a4a2a', 'stroke-width': 2 }) + P(rr(-10, 34, 20, 14, 3), { fill: '#c8844a', stroke: '#5a3010', 'stroke-width': 2.5 }) + E(-17, -36, 7, 12, { fill: '#ffffff', opacity: 0.55 }), { transform: tr(cx, cy, s) }); }
  function castle(x0, y0, s, wall, roof, ink) {
    const tower = (tx, ty, tw, th) => { const top = ty - th, tip = r1(top - tw * 1.15);
      return P(rr(tx - tw / 2, top, tw, th, 3), { fill: wall, stroke: ink, 'stroke-width': 3.5 }) + P('M' + r1(tx - tw / 2 - 6) + ' ' + top + 'L' + tx + ' ' + tip + 'L' + r1(tx + tw / 2 + 6) + ' ' + top + 'Z', { fill: roof, stroke: ink, 'stroke-width': 3.5 }) +
        P(rr(tx - 5, top + 16, 10, 16, [5, 5, 0, 0]), { fill: ink, opacity: 0.4 }) + P('M' + tx + ' ' + tip + 'v-18l14 5l-14 5', { fill: '#ff7ab8', stroke: ink, 'stroke-width': 2 }); };
    return G(tower(-58, 0, 34, 140) + tower(58, 0, 34, 120) + P(rr(-50, -96, 100, 96, 3), { fill: wall, stroke: ink, 'stroke-width': 3.5 }) + P('M-16 0V-28A16 16 0 0 1 16 -28V0Z', { fill: ink, opacity: 0.4 }) + tower(0, -96, 38, 60), { transform: tr(x0, y0, s) }); }
  function lolly(x0, y0, s, c1) { return G(P('M0 0V-80', { stroke: '#8a6aa8', 'stroke-width': 10 }) + P('M0 0V-80', { stroke: '#ffffff', 'stroke-width': 6 }) + C(0, -102, 30, { fill: c1, stroke: '#7a3a8a', 'stroke-width': 3.5 }) +
      P('M0 -102m-20 0a20 20 0 1 1 20 20a13 13 0 1 1 -13 -13a6 6 0 1 1 6 6', { fill: 'none', stroke: '#ffffff', 'stroke-width': 5 }) + E(-12, -116, 7, 4, { fill: '#ffffff', opacity: 0.8 }), { transform: tr(x0, y0, s) }); }
  function sprinkle(list) { return list.map(([x, y, a, c]) => Rc(x - 5, y - 1.6, 10, 3.2, { rx: 1.6, fill: c, transform: 'rotate(' + a + ' ' + x + ' ' + y + ')' })).join(''); }
  function cupcake(cx, cy, s, frost) { return G(P('M-24 0L-30 -34H30L24 0Z', { fill: '#ffb0c8', stroke: '#8a3a5a', 'stroke-width': 3 }) + P('M-17 0L-21 -34M-6 0L-7 -34M6 0L7 -34M17 0L21 -34', { stroke: '#d8708e', 'stroke-width': 2.5 }) +
      P('M-34 -34Q-38 -54 -18 -58Q-14 -76 4 -72Q22 -80 26 -60Q40 -54 34 -34Z', { fill: frost, stroke: '#8a3a5a', 'stroke-width': 3 }) + sprinkle([[-16, -46, 30, '#5ab8ff'], [6, -60, -40, '#ffd23c'], [18, -44, 60, '#5cd67a'], [-4, -40, -10, '#ff5a8a']]) +
      C(4, -80, 7, { fill: '#ff3a5a', stroke: '#7a0a1a', 'stroke-width': 2 }) + E(-14, -56, 8, 4, { fill: '#ffffff', opacity: 0.7 }), { transform: tr(cx, cy, s) }); }
  function loaf(cx, cy, s) { return G(P('M-40 0Q-44 -34 -20 -40Q0 -50 20 -40Q44 -34 40 0Z', { fill: '#e8a85a', stroke: '#7a4210', 'stroke-width': 3.5 }) + P('M-22 -30L-14 -18M-4 -36L4 -22M14 -32L22 -20', { stroke: '#fff0c8', 'stroke-width': 4 }) + E(-22, -28, 8, 4, { fill: '#ffffff', opacity: 0.45 }), { transform: tr(cx, cy, s) }); }
  function donut(cx, cy, s, glaze) { return G(E(0, -18, 34, 20, { fill: '#e0a05a', stroke: '#7a4210', 'stroke-width': 3.5 }) + P('M-30 -22Q-26 -38 0 -38Q26 -38 30 -22Q22 -12 12 -18Q0 -10 -12 -18Q-22 -12 -30 -22Z', { fill: glaze, stroke: '#8a3a5a', 'stroke-width': 3 }) +
      E(0, -25, 10, 5, { fill: '#7a4210' }) + sprinkle([[-18, -28, 20, '#ffffff'], [14, -31, -30, '#ffd23c'], [-4, -34, 70, '#5ab8ff'], [20, -22, 10, '#5cd67a']]), { transform: tr(cx, cy, s) }); }
  function cakeStand(cx, cy, s) { return G(P('M-10 0H10L6 -26H-6Z', { fill: '#ffffff', stroke: '#9a7aa8', 'stroke-width': 3 }) + E(0, -28, 50, 8, { fill: '#ffffff', stroke: '#9a7aa8', 'stroke-width': 3 }) + P(rr(-36, -84, 72, 54, [10, 10, 4, 4]), { fill: '#ffd6e8', stroke: '#a8506e', 'stroke-width': 3.5 }) +
      P('M-36 -62Q-30 -52 -24 -62T-12 -62T0 -62T12 -62T24 -62T36 -62', { fill: 'none', stroke: '#ffffff', 'stroke-width': 5 }) + P(rr(-36, -84, 72, 12, 6), { fill: '#fff6fa', stroke: '#a8506e', 'stroke-width': 3 }) + C(0, -94, 8, { fill: '#ff3a5a', stroke: '#7a0a1a', 'stroke-width': 2 }) + E(-20, -76, 8, 4, { fill: '#ffffff', opacity: 0.6 }), { transform: tr(cx, cy, s) }); }
  function macarons(cx, cy, s) { const m = (y, c, dk) => P(rr(-24, y - 10, 48, 10, 5), { fill: c, stroke: dk, 'stroke-width': 2.5 }) + P(rr(-21, y - 15, 42, 6, 2), { fill: '#fff6e6', stroke: dk, 'stroke-width': 2 }) + P(rr(-24, y - 25, 48, 11, 5), { fill: c, stroke: dk, 'stroke-width': 2.5 }) + E(-10, y - 21, 7, 2.2, { fill: '#ffffff', opacity: 0.6 });
    return G(m(0, '#9fe0c8', '#2a7a5a') + m(-27, '#ffb0d0', '#a8306e') + m(-54, '#c8b0ff', '#5a3aa8'), { transform: tr(cx, cy, s) }); }
  function shelf(x0, y0, w0) { return P(rr(x0, y0, w0, 12, 3), { fill: '#d8945a', stroke: '#7a4210', 'stroke-width': 3 }) + P('M' + (x0 + 14) + ' ' + (y0 + 12) + 'l10 18M' + (x0 + w0 - 14) + ' ' + (y0 + 12) + 'l-10 18', { stroke: '#7a4210', 'stroke-width': 5 }); }
  function bat(cx, cy, s) { return G(P('M0 -6C-10 -18 -26 -22 -46 -12C-36 -10 -34 -2 -38 6C-28 0 -18 2 -12 10C-8 2 -4 0 0 0C4 0 8 2 12 10C18 2 28 0 38 6C34 -2 36 -10 46 -12C26 -22 10 -18 0 -6Z', { fill: '#3a2a5a', stroke: '#1a0e30', 'stroke-width': 2.5 }) +
      P('M-7 -9L-9 -18L-2 -11ZM7 -9L9 -18L2 -11Z', { fill: '#3a2a5a', stroke: '#1a0e30', 'stroke-width': 2 }) + C(-4, -6, 2, { fill: '#ffd23c' }) + C(4, -6, 2, { fill: '#ffd23c' }), { transform: tr(cx, cy, s) }); }
  function pumpkin(cx, cy, s, face) { return G(E(-18, 0, 22, 28, { fill: '#ff8a1c', stroke: '#8a3a06', 'stroke-width': 3.5 }) + E(18, 0, 22, 28, { fill: '#ff8a1c', stroke: '#8a3a06', 'stroke-width': 3.5 }) + E(0, 0, 22, 30, { fill: '#ffa040', stroke: '#8a3a06', 'stroke-width': 3.5 }) +
      P('M0 -28Q2 -40 10 -44', { fill: 'none', stroke: '#3a7a1a', 'stroke-width': 6 }) + (face ? P('M-15 -5L-9 -14L-3 -5ZM3 -5L9 -14L15 -5Z', { fill: '#5a1a06' }) + P('M-15 6Q0 19 15 6Q0 12 -15 6Z', { fill: '#5a1a06' }) : '') + E(-9, -14, 5, 9, { fill: '#ffffff', opacity: 0.35 }), { transform: tr(cx, cy, s) }); }
  function grave(cx, cy, s) { return G(P('M-26 0V-46A26 26 0 0 1 26 -46V0Z', { fill: '#c0b8d8', stroke: '#4a3a6a', 'stroke-width': 3.5 }) + P('M-9 -48H9M0 -58V-30', { stroke: '#7a6a9a', 'stroke-width': 4.5 }) + E(-12, -56, 6, 4, { fill: '#ffffff', opacity: 0.55 }) + P('M-32 0H32', { stroke: '#3a6a3a', 'stroke-width': 7 }), { transform: tr(cx, cy, s) }); }
  function bareTree(x0, y0, s, col) { const d = 'M0 0V-120M0 -60L-40 -100L-58 -96M-40 -100L-44 -132M0 -90L36 -130L60 -136M36 -130L34 -158M0 -120L-16 -162M0 -120L14 -150';
    return G(P(d, { fill: 'none', stroke: '#1a0e30', 'stroke-width': 18 }) + P(d, { fill: 'none', stroke: col, 'stroke-width': 11 }), { transform: tr(x0, y0, s) }); }
  function fence(x0, y0, n, gap) { const rail = 'M' + (x0 - 12) + ' ' + (y0 - 36) + 'H' + (x0 + (n - 1) * gap + 12) + 'M' + (x0 - 12) + ' ' + (y0 - 16) + 'H' + (x0 + (n - 1) * gap + 12); let s = P(rail, { stroke: '#2a1e4a', 'stroke-width': 8 }) + P(rail, { stroke: '#d8d0e8', 'stroke-width': 4 });
    for (let i = 0; i < n; i++) s += G(P('M-7 0V-52L0 -60L7 -52V0Z', { fill: '#e8e0f4', stroke: '#2a1e4a', 'stroke-width': 3 }), { transform: tr(x0 + i * gap, y0, 1, (i % 3 - 1) * 6) });
    return s; }
  function burst(cx, cy, R, n, fill, ink) { let d = ''; for (let i = 0; i < n * 2; i++) { const a = i * Math.PI / n - Math.PI / 2, q = i % 2 ? R * 0.66 : R; d += (i ? 'L' : 'M') + r1(cx + Math.cos(a) * q) + ' ' + r1(cy + Math.sin(a) * q); } return P(d + 'Z', { fill, stroke: ink, 'stroke-width': 4 }); }
  const ORB = { fire: ['#fff0b0', '#ff9a2a', '#b83a0a'], water: ['#e0f8ff', '#4ab4ff', '#1a4ab0'], leaf: ['#e8ffd0', '#5cd65a', '#1d7a2a'], wind: ['#ffffff', '#b8e8f0', '#4a8aa8'] };
  const SYM = { fire: d => P('M0 -24C10 -12 18 -6 15 6C13 17 6 22 0 22C-6 22 -15 17 -15 6C-15 -2 -8 -6 -7 -15C-3 -9 -1 -5 0 -3C1 -11 0 -18 0 -24Z', { fill: '#fff6c0', stroke: d, 'stroke-width': 2.5 }),
    water: d => P('M0 -24C8 -12 16 -2 16 8A16 16 0 0 1 -16 8C-16 -2 -8 -12 0 -24Z', { fill: '#ffffff', stroke: d, 'stroke-width': 2.5 }),
    leaf: d => P('M-16 16C-18 -6 0 -22 18 -20C20 2 4 18 -16 16Z', { fill: '#ffffff', stroke: d, 'stroke-width': 2.5 }) + P('M-12 12L12 -14', { stroke: d, 'stroke-width': 2.5 }),
    wind: d => P('M-20 -6Q-4 -22 12 -10Q20 -2 10 6Q2 10 -2 2M-20 10H16M-14 18H6', { fill: 'none', stroke: d, 'stroke-width': 4.5 }) };
  function orb(k, cx, cy, r, kind) { const c = ORB[kind], g = k.once('orb' + kind, () => k.rg('orb' + kind, [[0, c[0]], [0.6, c[1]], [1, c[2]]], 0.4, 0.35, 0.7));
    return C(cx, cy, r * 1.55, { fill: c[1], opacity: 0.22 }) + C(cx, cy, r, { fill: g, stroke: c[2], 'stroke-width': 3.5 }) + G(SYM[kind](c[2]), { transform: tr(cx, cy, r / 34) }) + E(cx - r * 0.38, cy - r * 0.5, r * 0.26, r * 0.14, { fill: '#ffffff', opacity: 0.85 }); }
  function rockIsle(cx, cy, s) { return G(P('M-50 0Q-40 34 -10 50Q4 56 14 44Q40 30 50 0Z', { fill: '#9a90b0', stroke: '#4a3a6a', 'stroke-width': 3.5 }) + P('M-54 0Q0 -14 54 0Q0 10 -54 0Z', { fill: '#6cd458', stroke: '#2a6a1c', 'stroke-width': 3.5 }) + P('M-20 20L-6 32M14 16L22 28', { stroke: '#6a5a8a', 'stroke-width': 3 }), { transform: tr(cx, cy, s) }); }
  function pillar(x0, y0, h, s) { return G(P(rr(-22, -h, 44, h, 4), { fill: '#dcd8ea', stroke: '#4a3a6a', 'stroke-width': 3.5 }) + P('M-9 ' + (6 - h) + 'V-8M7 ' + (6 - h) + 'V-8', { stroke: '#aaa2c4', 'stroke-width': 3 }) +
      P(rr(-30, -h - 12, 60, 14, 4), { fill: '#eeeaf8', stroke: '#4a3a6a', 'stroke-width': 3.5 }) + P(rr(-30, -8, 60, 12, 4), { fill: '#eeeaf8', stroke: '#4a3a6a', 'stroke-width': 3.5 }), { transform: tr(x0, y0, s) }); }
  function acorn(cx, cy, s) { return G(P('M-22 -4Q-24 26 0 34Q24 26 22 -4Z', { fill: '#d8904a', stroke: '#5a3010', 'stroke-width': 3.5 }) + P('M-28 -4Q-28 -26 0 -28Q28 -26 28 -4Q0 4 -28 -4Z', { fill: '#8a5a2e', stroke: '#4a2a10', 'stroke-width': 3.5 }) +
      P('M-18 -14L-10 -6M-6 -19L2 -9M8 -18L14 -10', { stroke: '#5a3a1a', 'stroke-width': 2.5 }) + P('M0 -28Q2 -38 9 -41', { fill: 'none', stroke: '#4a2a10', 'stroke-width': 4.5 }) + E(-10, 9, 5, 10, { fill: '#ffffff', opacity: 0.45 }), { transform: tr(cx, cy, s) }); }
  function mask(cx, cy, s) { return G(P('M-40 -14L-52 -22M40 -14L52 -22', { stroke: '#5a0a10', 'stroke-width': 4 }) + P('M-42 -10Q-40 -26 -16 -22Q0 -16 16 -22Q40 -26 42 -10Q44 12 22 14Q8 14 0 4Q-8 14 -22 14Q-44 12 -42 -10Z', { fill: '#e8303a', stroke: '#5a0a10', 'stroke-width': 3.5 }) +
      E(-19, -5, 10, 7, { fill: '#ffffff', stroke: '#5a0a10', 'stroke-width': 2.5 }) + E(19, -5, 10, 7, { fill: '#ffffff', stroke: '#5a0a10', 'stroke-width': 2.5 }) + E(-26, -18, 8, 3, { fill: '#ffffff', opacity: 0.6 }), { transform: tr(cx, cy, s) }); }
  function flame(cx, cy, s) { return G(P('M0 -38C14 -20 28 -10 24 8C22 26 9 34 0 34C-9 34 -24 26 -24 8C-24 -4 -13 -10 -11 -24C-5 -15 -2 -9 0 -5C2 -17 0 -28 0 -38Z', { fill: '#ff8a1c', stroke: '#8a2a06', 'stroke-width': 3.5 }) +
      P('M0 -2C8 6 13 12 11 20C9 28 5 30 0 30C-5 30 -11 26 -11 18C-11 10 -5 6 0 -2Z', { fill: '#ffd23c' }) + E(-12, 0, 4, 8, { fill: '#ffffff', opacity: 0.5 }), { transform: tr(cx, cy, s) }); }

  // the scene for one of those groups (scene() calls it; x, y, w = the window, fl = where the floor meets the wall)
  function sceneMore(k, g, rar, x, y, w, fl) {
    const B = PY + 20;
    let s = '';
    if (g === 'ocean') {
      // under the sea: water over the rarity's light, light shafts, a reef, seaweed and coral, a sandy floor, fish, bubbles
      const wt = [['#c8f6ff', '#40b8e0'], ['#bfe6ff', '#2c7ad8'], ['#8c90f0', '#202c8c'], ['#d6f6e6', '#2aa0b8'], ['#eef0ff', '#80bcf0']][rar];
      s += Rc(x, y, w, B - y, { fill: k.lg('wtr', [[0, wt[0], 0.5], [1, wt[1], 0.8]]) });
      s += [[110, 46], [250, 64], [400, 40], [520, 56]].map(([cx, bw]) => P('M' + (cx - bw / 2) + ' ' + y + 'H' + (cx + bw / 2) + 'L' + (cx + bw - 50) + ' ' + fl + 'H' + (cx - 70) + 'Z', { fill: '#ffffff', opacity: 0.13 })).join('');
      let rip = 'M' + x + ' 62'; for (let i = 0; i < 8; i++) rip += 'q16.6 -10 33.25 0t33.25 0';
      s += P(rip, { fill: 'none', stroke: '#ffffff', 'stroke-width': 4, opacity: 0.55 });
      s += P('M34 520Q76 446 122 488Q160 430 214 498H390Q430 438 476 482Q522 424 566 470V' + B + 'H34Z', { fill: wt[1], opacity: 0.45 });
      s += weed(66, 640, 260, '#4cc46a', '#1d6a3a') + weed(100, 650, 190, '#7ad65a', '#2a7a2a') + weed(534, 646, 240, '#4cc46a', '#1d6a3a') + weed(500, 656, 160, '#7ad65a', '#2a7a2a');
      s += P('M34 566Q300 530 566 560V' + B + 'H34Z', { fill: k.lg('snd', [[0, '#fff2c4'], [1, '#e8bc70']]) });
      s += P('M70 600q20 -8 40 0M440 604q24 -8 48 0M250 676q30 -8 60 0M150 656q20 -6 40 0', { fill: 'none', stroke: '#c8964a', 'stroke-width': 3, opacity: 0.5 });
      s += coral(140, 618, 0.8, '#ff8fb1', '#9a2a5a') + coral(462, 620, 0.7, '#ffb05a', '#9a4a10');
      s += starfish(84, 650, 0.9) + shell(524, 656, 0.8, '#ffd0dc', '#a8506e');
      s += fish(150, 250, 0.9, '#ffb03a', '#8a4a06', false) + fish(480, 330, 0.75, '#ff7ab0', '#8a1a4a', true);
      s += bubbles([[86, 330, 9], [106, 292, 6], [500, 196, 10], [520, 158, 6], [470, 466, 7], [128, 462, 5]], '#ffffff');
    } else if (g === 'forest') {
      // the woods: far hills with pines, two big pines, a mossy floor with a log, mushrooms and bushes (fireflies at twilight)
      const far = rar === 2 ? ['#56609e', '#2a356a'] : rar === 3 ? ['#94b04e', '#4a6a1a'] : rar === 4 ? ['#9ad0b0', '#4a8a7a'] : ['#7ab88a', '#3a7a5a'];
      s += P('M34 470Q140 420 260 455T566 440V' + B + 'H34Z', { fill: far[0], opacity: 0.6 });
      s += [[50, 486, 0.5], [92, 476, 0.62], [148, 490, 0.46], [452, 480, 0.52], [502, 470, 0.66], [552, 488, 0.5]].map(([px, py, sc]) => pine(px, py, sc, far[0], far[1])).join('');
      s += pine(78, 574, 1.15, '#46b05a', '#1d5a2a') + pine(524, 568, 1.05, '#46b05a', '#1d5a2a');
      s += P('M34 560Q300 526 566 556V' + B + 'H34Z', { fill: k.lg('fgr', [[0, '#92d86a'], [1, '#3f9a3e']]) });
      s += [[60, 604], [196, 592], [404, 598], [300, 680], [560, 620]].map(([gx, gy]) => P('M' + gx + ' ' + gy + 'l6 -16l6 16l6 -12l4 12', { fill: 'none', stroke: '#2f7a2a', 'stroke-width': 3 })).join('');
      s += bush(56, 640, 0.75, '#5cc44a', '#2a6a1c') + logP(116, 660, 0.8) + mushroom(504, 660, 0.95, '#ff5a5a') + mushroom(548, 646, 0.6, '#ffb03a');
      s += [[160, 230, '#ffc83c', 30], [446, 270, '#ff9a3c', -20], [120, 380, '#9ad65a', 60]].map(([lx, ly, c, a]) => P('M0 -12C10 -6 10 6 0 12C-10 6 -10 -6 0 -12Z', { fill: c, stroke: '#5a3a10', 'stroke-width': 2, transform: tr(lx, ly, 1, a) })).join('');
      if (rar === 2) s += [[120, 300], [200, 420], [430, 360], [500, 230], [330, 180], [80, 470]].map(([fx, fy]) => C(fx, fy, 9, { fill: '#fff6a0', opacity: 0.3 }) + C(fx, fy, 3.5, { fill: '#fffbd0' })).join('');
    } else if (g === 'sky') {
      // up in the clouds: the sun (the moon at twilight), stars, clouds, a hot-air balloon far off, a bank of cloud to stand on
      s += rar === 2 ? C(458, 172, 60, { fill: '#fff6c0', opacity: 0.18 }) + crescent(458, 172, 42, '#fff6c0') : C(460, 172, 70, { fill: '#fff6b0', opacity: 0.3 }) + C(460, 172, 46, { fill: '#fff3a0', stroke: '#f0c040', 'stroke-width': 3 }) + E(446, 156, 14, 9, { fill: '#ffffff', opacity: 0.7 });
      s += [[70, 190], [250, 200], [340, 70], [560, 380], [70, 470], [390, 280], [200, 100], [520, 470]].map(([sx, sy], i) => P(starD(sx, sy, i % 2 ? 8 : 11, i % 2 ? 3.6 : 5), { fill: rar === 2 ? '#fff6c0' : '#ffffff', opacity: 0.9 })).join('');
      s += cloud(176, 160, 0.9) + cloud(380, 110, 0.62) + cloud(512, 300, 0.8) + cloud(86, 380, 0.62);
      s += balloon(100, 270, 0.62);
      const cb = [[40, 598, 58], [108, 578, 54], [186, 594, 58], [266, 572, 56], [346, 590, 60], [428, 574, 56], [508, 592, 58], [570, 580, 50]];
      s += cb.map(([cx, cy, r]) => C(cx, cy + 7, r, { fill: '#c4cff2' })).join('') + Rc(x, 600, w, B - 600, { fill: '#c4cff2' }) + cb.map(([cx, cy, r]) => C(cx, cy, r, { fill: '#ffffff' })).join('') + Rc(x, 608, w, B - 608, { fill: k.lg('cbk', [[0, '#ffffff'], [1, '#e0e7fc']]) });
      s += E(150, 540, 30, 10, { fill: '#ffffff' }) + E(440, 536, 34, 11, { fill: '#ffffff' });
    } else if (g === 'dream') {
      // dreamland: a pink-lilac wash, the moon and stars, candy hills with a fairy castle, cotton-candy clouds, lollipops
      s += Rc(x, y, w, B - y, { fill: k.lg('drm', [[0, '#ffd8f4', 0.5], [1, '#b0a0ff', 0.5]]) });
      s += C(456, 172, 66, { fill: '#fff3c0', opacity: 0.25 }) + crescent(456, 172, 46, '#fff3c0', '#e8c060');
      s += [[90, 200, '#ffffff'], [250, 110, '#fff3b0'], [380, 250, '#ffffff'], [530, 300, '#ffd0ef'], [190, 330, '#c8f0ff'], [70, 420, '#fff3b0']].map(([sx, sy, c], i) => P(starD(sx, sy, i % 2 ? 9 : 13, i % 2 ? 4 : 5.5), { fill: c, stroke: '#9a6ad0', 'stroke-width': 1.5 })).join('');
      s += P('M34 506Q130 456 220 496T420 486T566 474V' + B + 'H34Z', { fill: '#e6c8ff' }) + P('M34 506Q130 456 220 496T420 486T566 474', { fill: 'none', stroke: '#b088e0', 'stroke-width': 3 });
      s += castle(470, 520, 0.72, '#fbefff', '#ff9fd2', '#8a5ac0');
      const cb = [[40, 600, 56], [110, 582, 52], [190, 596, 56], [270, 576, 54], [350, 594, 58], [430, 578, 54], [510, 594, 56], [570, 584, 48]];
      s += cb.map(([cx, cy, r]) => C(cx, cy + 7, r, { fill: '#f0b4dc' })).join('') + Rc(x, 604, w, B - 604, { fill: '#f0b4dc' }) + cb.map(([cx, cy, r]) => C(cx, cy, r, { fill: '#ffe4f4' })).join('') + Rc(x, 612, w, B - 612, { fill: k.lg('ccd', [[0, '#ffe4f4'], [1, '#ffcce8']]) });
      s += lolly(78, 664, 0.8, '#ff9fd2') + lolly(530, 668, 0.66, '#9fdcff');
    } else if (g === 'bakery') {
      // a sweet shop: a striped awning, a dotted pastel wall with shelves of cakes and bread, a pastel checker floor, a cake stand + macarons
      s += Rc(x, y, w, fl - y, { fill: k.lg('bkw', [[0, '#fff2f8', 0.55], [1, '#ffd6e6', 0.55]]) });
      s += Rc(x, y, w, fl - y, { fill: k.pat('bdt', 48, 48, C(12, 12, 5, { fill: '#ffffff', opacity: 0.6 }) + C(36, 36, 5, { fill: '#ff9fc0', opacity: 0.3 })) });
      let aw = '', sc = 'M' + x + ' ' + (y + 60); const sw = w / 8;
      for (let i = 0; i < 8; i++) { const c = i % 2 ? '#ffffff' : '#ff8fb8'; aw += Rc(x + i * sw, y, sw, 60, { fill: c }) + C(x + i * sw + sw / 2, y + 60, sw / 2, { fill: c }); sc += 'a' + r1(sw / 2) + ' ' + r1(sw / 2) + ' 0 0 0 ' + r1(sw) + ' 0'; }
      s += aw + P(sc, { fill: 'none', stroke: '#b0506e', 'stroke-width': 3.5 }) + Rc(x, y, w, 10, { fill: '#ff6f9a' });
      s += shelf(44, 300, 132) + shelf(424, 300, 136) + shelf(44, 440, 132) + shelf(424, 440, 136);
      s += cupcake(80, 300, 0.62, '#ffd0e8') + loaf(140, 300, 0.62) + donut(462, 300, 0.75, '#ff9fd2') + cupcake(524, 300, 0.62, '#c8f0ff');
      s += donut(84, 440, 0.75, '#c8a8ff') + cupcake(144, 440, 0.62, '#fff3b0') + loaf(464, 440, 0.62) + cupcake(524, 440, 0.62, '#ffd0e8');
      s += Rc(x, fl, w, B - fl, { fill: '#fff6ee' }) + persp(300, 290, [fl, 562, 580, 604, 636, 678, 730], [-560, -440, -320, -200, -80, 40, 160, 280, 400, 520, 640, 760, 880, 1000, 1120], 730, '#ffc4d8', true);
      s += Rc(x, fl - 6, w, 10, { fill: '#ff8fb8' }) + Rc(x, fl - 6, w, 3, { fill: '#ffffff', opacity: 0.6 });
      s += E(300, 636, 190, 26, { fill: '#000000', opacity: 0.12 });
      s += cakeStand(92, 658, 0.9) + macarons(516, 656, 0.9);
    } else if (g === 'spooky') {
      // a cute haunted hill: the night (lighter by the rarity), a big moon with bats, a bare tree, a crooked fence, gravestones, pumpkins, mist
      const nt = [['#7a5ac0', '#3a2a7a', 0.5], ['#4a58b0', '#1e2a6a', 0.55], ['#3a2080', '#140a3a', 0.6], ['#a0508a', '#4a1a5a', 0.5], ['#9a80e0', '#5a40a0', 0.45]][rar];
      s += Rc(x, y, w, B - y, { fill: k.lg('ngt', [[0, nt[0], nt[2]], [1, nt[1], nt[2] + 0.2]]) });
      s += specks(k, null, 23, 40, [x, y, w, 300], ['#ffffff', '#fff3b0'], 2);
      s += C(448, 172, 78, { fill: '#fff6d0', opacity: 0.22 }) + C(448, 172, 54, { fill: '#fff6d0', stroke: '#e8c870', 'stroke-width': 3 }) + C(430, 160, 9, { fill: '#f0dca0' }) + C(468, 190, 7, { fill: '#f0dca0' }) + C(458, 150, 5, { fill: '#f0dca0' });
      s += bat(372, 136, 0.8) + bat(526, 244, 0.6) + bat(326, 214, 0.5);
      s += P('M34 520Q170 480 320 515T566 500V' + B + 'H34Z', { fill: '#4a3a7a' });
      s += bareTree(92, 566, 1.1, '#5a4a7a');
      s += fence(384, 562, 5, 42);
      s += P('M34 566Q300 534 566 562V' + B + 'H34Z', { fill: k.lg('sgr', [[0, '#6a5aa8'], [1, '#382a6a']]) });
      s += grave(162, 610, 0.8) + grave(462, 606, 0.7);
      s += pumpkin(84, 654, 1, true) + pumpkin(522, 658, 0.85, true) + pumpkin(556, 640, 0.5, false);
      s += E(160, 652, 120, 14, { fill: '#ffffff', opacity: 0.16 }) + E(440, 668, 140, 16, { fill: '#ffffff', opacity: 0.16 });
    } else if (g === 'heroes') {
      // a comic-book city: a burst of rays, halftone dots, a skyline with lit windows, a POW! burst, a rooftop to stand on
      s += rays(300, 330, 700, 14, rar === 2 ? '#c8a8ff' : '#ffd23c', 0.32, 0);
      s += Rc(x, y, w, fl - y, { fill: k.pat('ht', 18, 18, C(9, 9, 3, { fill: '#ffffff', opacity: 0.35 })) });
      const bl = [[34, 70, 300, '#5a6aa8'], [100, 54, 236, '#7a5aa8'], [150, 64, 330, '#4a5a98'], [210, 52, 262, '#6a7ab8'], [340, 62, 284, '#5a6aa8'], [398, 70, 356, '#4a4a90'], [464, 52, 242, '#7a6ab8'], [512, 54, 318, '#5a5aa0']];
      for (const [bx, bw, bh, c] of bl) { s += P(rr(bx, fl - bh, bw, bh + 10, [4, 4, 0, 0]), { fill: c, stroke: '#1e1a4a', 'stroke-width': 3.5 });
        for (let wy = fl - bh + 18; wy < fl - 20; wy += 30) for (let wx = bx + 10; wx < bx + bw - 14; wx += 18) s += Rc(wx, wy, 9, 13, { fill: (wx * 7 + wy * 3) % 5 < 3 ? '#ffe27a' : '#2a2a6a', rx: 1.5 }); }
      s += burst(474, 172, 56, 12, '#ff5a5a', '#7a0a1a') + burst(474, 172, 40, 12, '#ffd23c', '#7a0a1a') + T(474, 174, 'POW!', { 'font-size': 26, fill: '#ffffff', stroke: '#7a0a1a', 'stroke-width': 6, 'paint-order': 'stroke', transform: 'rotate(-10 474 174)' });
      s += Rc(x, fl, w, B - fl, { fill: k.lg('roof', [[0, '#b0b8d4'], [1, '#5c6488']]) }) + Rc(x, fl - 10, w, 16, { fill: '#dfe3f2', stroke: '#1e1a4a', 'stroke-width': 3 });
      s += P('M70 660V600M58 600H82', { stroke: '#3a3a6a', 'stroke-width': 5 }) + C(70, 592, 7, { fill: '#ff5a5a', stroke: '#3a3a6a', 'stroke-width': 3 });
      s += P(rr(486, 590, 64, 62, 8), { fill: '#8a92b4', stroke: '#1e1a4a', 'stroke-width': 3.5 }) + P('M486 612H550M486 632H550', { stroke: '#1e1a4a', 'stroke-width': 2.5, opacity: 0.6 });
    } else if (g === 'elemental') {
      // an elemental shrine: four orbs (fire, water, leaf, wind), floating rocks, broken pillars, a stone floor with a glowing rune ring
      s += Rc(x, y, w, B - y, { fill: k.lg('elm', [[0, '#c8f0ff', 0.25], [1, '#6a4ac8', 0.35]]) });
      s += P('M60 140Q160 90 240 140T420 130T560 170M40 260Q140 220 220 262M380 230Q470 196 560 240', { fill: 'none', stroke: '#ffffff', 'stroke-width': 4, opacity: 0.35 });
      s += rockIsle(196, 300, 0.6) + rockIsle(420, 250, 0.5);
      s += pillar(62, 580, 210, 0.9) + pillar(540, 574, 150, 0.9);
      s += orb(k, 108, 210, 30, 'fire') + orb(k, 500, 180, 28, 'water') + orb(k, 140, 440, 24, 'leaf') + orb(k, 470, 410, 26, 'wind');
      s += Rc(x, fl, w, B - fl, { fill: '#c8c4d8' }) + persp(300, 290, [fl, 562, 580, 604, 636, 678, 730], [-560, -440, -320, -200, -80, 40, 160, 280, 400, 520, 640, 760, 880, 1000, 1120], 730, '#aea8c4', true);
      s += Rc(x, fl - 6, w, 10, { fill: '#8a80a8' }) + Rc(x, fl - 6, w, 3, { fill: '#ffffff', opacity: 0.5 });
      s += E(300, 638, 214, 34, { fill: 'none', stroke: '#7ae8ff', 'stroke-width': 10, opacity: 0.4 }) + E(300, 638, 214, 34, { fill: 'none', stroke: '#ffffff', 'stroke-width': 2.5 }) + E(300, 638, 178, 26, { fill: 'none', stroke: '#c8f6ff', 'stroke-width': 3, 'stroke-dasharray': '14 10' });
    }
    return s;
  }
  // the medallion's picture for one of those groups (emblemArt's size s: the white disc is about 0.9 s across)
  function emblemMore(g, cx, cy, s) {
    const q = s / 45;
    if (g === 'ocean') return shell(cx, cy + 8 * q, 0.92 * q, '#ffc8d6', '#a8506e');
    if (g === 'forest') return acorn(cx, cy - 2 * q, 0.95 * q);
    if (g === 'sky') return cloud(cx + 6 * q, cy + 10 * q, 0.48 * q, '#9aaad8') + P(starD(cx - 10 * q, cy - 10 * q, 19 * q, 8.5 * q), { fill: '#ffd23c', stroke: '#8a5206', 'stroke-width': 3 * q });
    if (g === 'dream') return crescent(cx - 6 * q, cy + 2 * q, 28 * q, '#ffd86a', '#8a5206') + P(starD(cx + 18 * q, cy - 16 * q, 11 * q, 5 * q), { fill: '#ff9fd2', stroke: '#8a2a5a', 'stroke-width': 2.5 * q });
    if (g === 'bakery') return cupcake(cx, cy + 26 * q, 0.72 * q, '#ffb8d8');
    if (g === 'spooky') return pumpkin(cx, cy + 6 * q, 0.86 * q, true);
    if (g === 'heroes') return mask(cx, cy + 2 * q, 0.72 * q);
    if (g === 'elemental') return flame(cx, cy, 0.9 * q);
    return P(starD(cx, cy, 30 * q, 14 * q), { fill: '#ffd23c', stroke: '#8a5206', 'stroke-width': 3 * q });
  }

  // ---------- the card ----------
  function svg(group, rar, cr) {
    cr = cr || { name: '' };
    const k = K(), F = FOIL[rar], ink = F.ink, od = rr(O), wd = rr(WN), wc = k.clip('win', wd);
    const foil = rar === 4 ? holo(k, 'hf') : k.lg('foil', F.st, 0, 0, 1, 1);
    const band = od + wd;
    let back = '', s = '';
    // ---- behind the card ----
    if (rar >= 2) back += E(300, 447, 350, 500, { fill: k.rg('aura', [[0, rar === 2 ? '#c890ff' : rar === 3 ? '#ffd860' : '#ffb8ea', 0.55], [0.6, rar === 2 ? '#c890ff' : rar === 3 ? '#ffd860' : '#b8d8ff', 0.18], [1, '#ffffff', 0]]) });
    // ---- the foil frame ----
    s += P(od + wd, { fill: F.edge, 'fill-rule': 'evenodd' });                     // the window stays empty, so the 'fg' layer is see-through there
    s += P(rr(4, 4, 592, 886, 36) + wd, { fill: foil, 'fill-rule': 'evenodd' });
    const tex = [
      k.pat('t0', 16, 16, P('M0 16L16 0', { stroke: '#ffffff', 'stroke-width': 2, opacity: 0.5 }), ' patternTransform="rotate(10)"'),
      k.pat('t1', 44, 44, Rc(0, 0, 12, 44, { fill: '#ffffff', opacity: 0.28 }) + Rc(20, 0, 3, 44, { fill: '#ffffff', opacity: 0.2 }), ' patternTransform="rotate(35)"'),
      k.pat('t2', 52, 52, P(starD(14, 14, 6, 2.4), { fill: '#ffffff', opacity: 0.55 }) + P(starD(40, 38, 4, 1.6), { fill: '#fff3b0', opacity: 0.6 }) + C(40, 12, 1.6, { fill: '#ffffff', opacity: 0.7 }) + C(12, 42, 1.4, { fill: '#ffffff', opacity: 0.6 })),
      k.pat('t3', 40, 40, Rc(0, 0, 9, 40, { fill: '#ffffff', opacity: 0.3 }) + Rc(16, 0, 2, 40, { fill: '#7a4204', opacity: 0.2 }), ' patternTransform="rotate(32)"'),
      k.pat('t4', 60, 52, P('M0 0L30 52L60 0Z', { fill: '#ffffff', opacity: 0.22 }) + P('M30 52L60 0', { stroke: '#ffffff', 'stroke-width': 1.5, opacity: 0.5 }))][rar];
    s += P(band, { fill: tex, 'fill-rule': 'evenodd' });
    if (rar === 3) s += G(rays(300, 447, 720, 48, '#ffffff', 0.14), { 'clip-path': k.clip('bandc', band, true) });
    if (rar >= 2) s += specks(k, k.clip('bandg', band, true), 11 + rar, 90, [0, 0, 600, 894], ['#ffffff', rar === 3 ? '#fff6c0' : '#ffffff'], 2.2);
    // bevel: light top-left, shade bottom-right, inner shadow by the window
    s += P(band, { fill: k.lg('bev', [[0, '#ffffff', 0.45], [0.3, '#ffffff', 0.05], [0.7, '#000000', 0], [1, '#000000', 0.25]], 0, 0, 1, 1), 'fill-rule': 'evenodd' });
    s += P(rr(8, 8, 584, 878, 33), { fill: 'none', stroke: F.hi, 'stroke-width': 3, opacity: 0.85 });
    // engraved dots running round the band
    s += perim(17, 17, 566, 860, 30, 24).map(([px, py]) => C(px, py, 2.6, { fill: F.edge, opacity: 0.45 }) + C(px - 0.8, py - 0.8, 1.2, { fill: '#ffffff', opacity: 0.8 })).join('');
    const frameL = s; s = '';
    // ---- the art (scene under the creature; the rainbow holo sits on the scene so the creature keeps its colours) ----
    let sceneL = scene(k, group, rar, F);
    if (rar === 4) sceneL += Rc(WN.x, WN.y, WN.w, WN.h, { fill: holo(k, 'ah', 0.14), style: 'mix-blend-mode:soft-light' });
    const creatureL = !cr.art ? '' : '<image href="' + esc(cr.art) + '" x="' + (WN.x + 6) + '" y="' + (WN.y + 64) + '" width="' + (WN.w - 12) + '" height="' + (656 - WN.y - 64) + '" preserveAspectRatio="xMidYMax meet"/>';
    // the name panel (dark glass) at the bottom of the window
    let panelL = P('M' + WN.x + ' ' + PY + 'H' + (WN.x + WN.w) + 'V' + (WN.y + WN.h) + 'H' + WN.x + 'Z', { fill: k.lg('pn', F.panel) });
    panelL += Rc(WN.x, PY, WN.w, WN.h, { fill: k.pat('pnp', 22, 22, C(11, 11, 1.4, { fill: '#ffffff', opacity: 0.12 })), opacity: 1 });
    panelL += E(300, PY + 6, 260, 40, { fill: k.rg('pgl', [[0, '#ffffff', 0.22], [1, '#ffffff', 0]]) });
    // window rim: inner shadow + metal lip
    s += P(wd, { fill: 'none', stroke: '#000000', 'stroke-opacity': 0.25, 'stroke-width': 14, 'clip-path': wc }) + P(wd, { fill: 'none', stroke: F.edge, 'stroke-width': 4 }) + P(rr(grow(WN, 3)), { fill: 'none', stroke: F.hi, 'stroke-width': 2, opacity: 0.8 });
    // the foil bar on top of the panel + the rarity jewel in its middle
    s += P('M' + WN.x + ' ' + PY + 'H' + (WN.x + WN.w), { stroke: F.edge, 'stroke-width': 12 }) + P('M' + WN.x + ' ' + PY + 'H' + (WN.x + WN.w), { stroke: foil, 'stroke-width': 7 }) + P('M' + WN.x + ' ' + (PY - 2) + 'H' + (WN.x + WN.w), { stroke: '#ffffff', 'stroke-width': 1.5, opacity: 0.7 });
    s += rar ? diamond(k, 300, PY, 26, 18, F.gem, ink) : ball(k, 300, PY, 13, 'pearl', ink);
    // name + stars + footer
    const nm = String(cr.name || ''), fs = Math.min(64, 440 / (Math.max(4, nm.length) * 0.56));
    const nameL = T(300, PY + 60, nm, { 'font-size': r1(fs), fill: '#ffffff', stroke: '#0a0418', 'stroke-width': 8, 'paint-order': 'stroke', 'letter-spacing': 0.5 });
    for (let i = 0; i < 5; i++) { const x = 300 + (i - 2) * 46, on = i <= rar, d = starD(x, PY + 116, 17, 8.5);
      s += on ? P(d, { fill: '#2a1402', stroke: '#2a1402', 'stroke-width': 6 }) + P(d, { fill: k.once('pip', () => k.lg('pip', [[0, '#fff6b0'], [0.45, '#ffd23c'], [1, '#f08c10']])) }) + E(x - 4, PY + 110, 5, 3, { fill: '#ffffff', opacity: 0.85 }) : P(d, { fill: '#ffffff', opacity: 0.16 }); }
    s += P('M' + (WN.x + 22) + ' ' + (PY + 146) + 'H' + (WN.x + WN.w - 22), { stroke: '#ffffff', 'stroke-width': 1.5, opacity: 0.22 });
    const noL = T(WN.x + 24, PY + 166, 'No. ' + String(cr.no || 1).padStart(3, '0'), { 'font-size': 17, fill: '#ffffff', opacity: 0.7, 'text-anchor': 'start', 'font-weight': 600 });
    s += T(300, PY + 166, FRN[rar].toUpperCase(), { 'font-size': 15, fill: '#ffffff', opacity: 0.55, 'letter-spacing': 3, 'font-weight': 600 }) +
      T(WN.x + WN.w - 24, PY + 166, (GROUPS.find(gg => gg[0] === group) || ['', ''])[1], { 'font-size': 17, fill: '#ffffff', opacity: 0.7, 'text-anchor': 'end', 'font-weight': 600 });
    // ---- group medallion (top-left) ----
    const mx = 96, my = 96;
    s += C(mx, my + 5, 56, { fill: '#000000', opacity: 0.25 }) + C(mx, my, 56, { fill: F.edge }) + C(mx, my, 52, { fill: foil }) + C(mx, my, 52, { fill: k.lg('mbv', [[0, '#ffffff', 0.5], [0.5, '#ffffff', 0], [1, '#000000', 0.25]]) }) +
      C(mx, my, 40, { fill: k.rg('mdi', [[0, '#ffffff'], [1, '#eef0f6']]), stroke: F.edge, 'stroke-width': 3 }) + emblemArt(group, mx, my, 45) + E(mx - 14, my - 20, 12, 5, { fill: '#ffffff', opacity: 0.7, transform: 'rotate(-30 ' + (mx - 14) + ' ' + (my - 20) + ')' });
    if (rar >= 1) s += perim(mx - 46, my - 46, 92, 92, 46, 16).map(([px, py]) => C(px, py, 2.4, { fill: '#ffffff', opacity: 0.8 })).join('');
    // ---- rarity ribbon (top-right, a sash tucked under the frame) ----
    const rbf = rar === 4 ? k.lg('rbh', RBS.map((c, i) => [i / 5, c]), 0, 0, 1, 0) : k.lg('rb', F.ribbon);
    const rx0 = 352, rx1 = 572, ry = 76, rh = 52;
    s += P('M' + (rx1 + 22) + ' ' + (ry + rh / 2) + 'L' + (rx1 + 22) + ' ' + (ry + rh / 2 + 12) + 'L' + (rx1 + 4) + ' ' + (ry + rh / 2) + 'Z', { fill: F.edge, stroke: ink, 'stroke-width': 2 }) +
      P('M' + rx0 + ' ' + (ry - rh / 2) + 'H' + (rx1 + 22) + 'V' + (ry + rh / 2) + 'H' + rx0 + 'L' + (rx0 + 18) + ' ' + ry + 'Z', { fill: rbf, stroke: ink, 'stroke-width': 3.5 }) +
      P('M' + (rx0 + 10) + ' ' + (ry - rh / 2 + 5) + 'H' + (rx1 + 18), { stroke: '#ffffff', 'stroke-width': 3, opacity: 0.55 }) +
      T((rx0 + 18 + rx1) / 2 + 4, ry + 1, FRN[rar].toUpperCase(), { 'font-size': FRN[rar].length > 6 ? 21 : 24, fill: F.rtx, stroke: rar === 0 ? 'none' : ink, 'stroke-width': rar === 0 ? 0 : 5, 'paint-order': 'stroke', 'letter-spacing': 2 }) + C(rx0 + 30, ry, 5, { fill: '#ffffff', opacity: 0.9 });
    // ---- rarity ornaments on the frame ----
    const cor = [[20, 20], [580, 20], [20, 874], [580, 874]];
    const CT = [['38 24', ''], ['24 38', 'matrix(0 1 1 0 0 0)'], ['562 24', 'scale(-1 1)'], ['576 38', 'matrix(0 1 -1 0 0 0)'], ['38 870', 'scale(1 -1)'], ['24 856', 'matrix(0 -1 1 0 0 0)'], ['562 870', 'scale(-1 -1)'], ['576 856', 'matrix(0 -1 -1 0 0 0)']];
    if (rar >= 2) s += P('M' + (WN.x + 12) + ' ' + (PY - 6) + 'V' + (WN.y + 22) + 'Q' + (WN.x + 12) + ' ' + (WN.y + 12) + ' ' + (WN.x + 22) + ' ' + (WN.y + 12) + 'H' + (WN.x + WN.w - 22) + 'Q' + (WN.x + WN.w - 12) + ' ' + (WN.y + 12) + ' ' + (WN.x + WN.w - 12) + ' ' + (WN.y + 22) + 'V' + (PY - 6), { fill: 'none', stroke: F.hi, 'stroke-width': 2.5, opacity: 0.75 });
    if (rar === 1 || rar === 2 || rar === 4) { const mt = k.lg('cm', rar === 1 ? SILV : rar === 2 ? GOLD : [[0, '#ffffff'], [0.4, '#ffe6f6'], [0.7, '#d8ecff'], [1, '#e6d6ff']], 0, 0, 1, 1); s += CT.map(([t, m]) => curlT(t, m, rar === 1 ? 0.5 : 0.6, mt, ink)).join(''); }
    if (rar === 0) s += cor.map(([x, y]) => ball(k, x, y, 12, 'pearl', F.edge)).join('');
    if (rar === 1) { s += cor.map(([x, y]) => bezel(k, x, y, 18, 'silver', 'blue', ink)).join(''); s += [[17, 447], [583, 447]].map(([x, y]) => diamond(k, x, y, 11, 18, 'blue', ink)).join(''); s += diamond(k, 300, 17, 20, 14, 'blue', ink); }
    if (rar === 2) { s += cor.map(([x, y]) => bezel(k, x, y, 19, 'gold', 'purple', ink)).join(''); s += [[17, 447], [583, 447]].map(([x, y]) => diamond(k, x, y, 12, 20, 'purple', ink)).join('');
      s += G(P(starD(300, 16, 26, 12), { fill: k.lg('stg', [[0, '#fff6b0'], [0.5, '#ffd23c'], [1, '#e08a10']]), stroke: ink, 'stroke-width': 3.5 }) + ball(k, 300, 17, 8, 'purple', ink, 1.5)); }
    if (rar === 3) {
      const gm = k.lg('gm', GOLD, 0, 0, 1, 1);
      s += [['38 24', ''], ['24 38', 'matrix(0 1 1 0 0 0)'], ['562 24', 'scale(-1 1)'], ['576 38', 'matrix(0 1 -1 0 0 0)'], ['38 870', 'scale(1 -1)'], ['24 856', 'matrix(0 -1 1 0 0 0)'], ['562 870', 'scale(-1 -1)'], ['576 856', 'matrix(0 -1 -1 0 0 0)']].map(([t, m]) => curlT(t, m, 0.72, gm, ink)).join('');
      s += cor.map(([x, y], i) => bezel(k, x, y, 20, 'gold', i % 3 ? 'blue' : 'red', ink)).join('') + [[17, 447], [583, 447]].map(([x, y]) => diamond(k, x, y, 12, 20, 'red', ink)).join('');
      s += curlT('270 24', 'scale(-1 1)', 0.55, gm, ink) + curlT('330 24', '', 0.55, gm, ink) + heartGem(k, 300, 20, 24, ink);
    }
    if (rar === 4) {
      s += cor.map(([x, y]) => bezel(k, x, y, 19, 'pearl', 'rainbow', ink)).join('');
      s += prism(k, 8, 120, 34, -20, ink) + prism(k, 20, 112, 24, 10, ink) + prism(k, 592, 124, 34, 20, ink) + prism(k, 580, 114, 24, -10, ink) + prism(k, 10, 790, 30, -160, ink) + prism(k, 590, 790, 30, 160, ink);
      s += G(P(starD(300, 14, 30, 14), { fill: k.lg('rst', RB.map((c, i) => [i / 5, c]), 0, 0, 1, 1), stroke: ink, 'stroke-width': 3.5 }) + E(292, 4, 7, 4, { fill: '#ffffff', opacity: 0.9 }));
      s += bubbles([[-14, 300, 12], [612, 360, 10], [-10, 560, 8], [616, 620, 13], [140, 902, 9], [470, 906, 11]], ink);
    }
    // ---- shine: the light sweep + the twinkling sparkles ----
    let sweepL = '', fxL = '';
    if (rar >= 1) sweepL += G(G(Rc(-140, -100, rar >= 3 ? 120 : 90, 1200, { fill: k.lg('sw', [[0, '#ffffff', 0], [0.5, '#ffffff', 0.6], [1, '#ffffff', 0]], 0, 0, 1, 0), transform: 'skewX(-18)' }) +
      '<animateTransform attributeName="transform" type="translate" values="-200 0;860 0;860 0" keyTimes="0;0.5;1" dur="' + (rar >= 3 ? 3.2 : 4.4) + 's" repeatCount="indefinite"/>'), { 'clip-path': k.clip('cardc', od), style: 'mix-blend-mode:screen', opacity: rar === 1 ? 0.35 : 0.5 });
    if (rar >= 2) fxL += [[70, 220, 16], [520, 300, 14], [110, 520, 12], [500, 560, 18], [300, 150, 12], [596, 700, 13], [4, 640, 12]].map(([x, y, r], i) => sparkle(x, y, r, rar === 3 ? '#fff6c0' : '#ffffff', 2 + (i % 3) * 0.6, i * 0.45)).join('');
    if (rar >= 3) fxL += [[-20, 120, 18], [620, 220, 16], [300, -26, 16], [-24, 800, 14], [626, 860, 16]].map(([x, y, r], i) => sparkle(x, y, r, '#ffffff', 2.4 + i * 0.3, i * 0.5)).join('');
    // layers (cr.layer) for engines that stack images, all on the same VB canvas so they line up with no offsets:
    //   'back' = aura behind the card (epic+) | 'bg' = the scene inside the window | (creature art goes here) | 'fg' = frame, name panel, stars,
    //   rarity + group labels, medallion, sash, ornaments (transparent window) | 'text' = the name + No. | 'fx' = the sparkles (pulse their alpha)
    //   | 'shine' = the light sweep. No layer = the whole card. cr.static = no SMIL (a still, e.g. for PNG export).
    const win = x => G(x, { 'clip-path': wc });
    sceneL = G(sceneL, { 'clip-path': k.clip('scn', 'M' + WN.x + ' ' + WN.y + 'H' + (WN.x + WN.w) + 'V' + (PY + 14) + 'H' + WN.x + 'Z') });   // the scene stops under the name panel
    const L = { back, bg: win(sceneL), creature: win(creatureL), fg: frameL + win(panelL) + s, text: nameL + noL, fx: fxL, shine: sweepL };
    let body = cr.layer ? (L[cr.layer] || '') : back + frameL + win(sceneL + creatureL + panelL) + s + nameL + noL + sweepL + fxL;
    if (cr.static) body = body.replace(/<animate(Transform)?\b[^>]*\/>/g, '');
    let defs = k.defs.join('');
    if (cr.static) defs = defs.replace(/<animate(Transform)?\b[^>]*\/>/g, '');
    return '<svg xmlns="http://www.w3.org/2000/svg" viewBox="' + VB + '" class="cc-svg" role="img" aria-label="' + esc(cr.name || '') + ' card"><defs>' + defs + '</defs>' + body + '</svg>';
  }
  const MAT = FOIL;

  const GROUPS = [['pet', 'Pet Shop'], ['snack', 'Snack Shack'], ['fruit', 'Fruit Patch'],
    // v3c: the app's other groups (functions/squad.js GROUPS names)
    ['ocean', 'Ocean Pals'], ['forest', 'Forest Friends'], ['sky', 'Sky & Stars'], ['dream', 'Dreamland'], ['bakery', 'Sweet Bakery'],
    ['spooky', 'Spooky Squish'], ['heroes', 'Masked Heroes'], ['elemental', 'Elemental Heroes']];
  const STYLES = MAT.map(m => m.name);

  // ---------- the design page ----------
  const CSS = '.cc-page{min-height:100%;box-sizing:border-box;padding:22px 16px 40px;font-family:Nunito,system-ui,sans-serif;color:#f3e8ff;background:radial-gradient(ellipse at 50% 0%,#4a2a7a 0%,#24123f 62%,#1a0c30 100%)}' +
    '.cc-h1{margin:0 auto;max-width:1240px;font:700 30px/1.1 Fredoka,sans-serif;color:#fff;letter-spacing:.5px}.cc-sub{max-width:1240px;margin:6px auto 0;font:700 14px/1.4 Nunito,sans-serif;color:#cdb8f0}' +
    '.cc-grp{max-width:1240px;margin:26px auto 0}.cc-gh{display:flex;align-items:baseline;gap:12px;margin:0 0 10px;padding:0 4px}.cc-gn{font:700 24px/1 Fredoka,sans-serif;color:#fff}.cc-gv{font:800 13px/1 Nunito,sans-serif;color:#b9a2e0}' +
    '.cc-row{display:grid;grid-template-columns:repeat(5,minmax(0,1fr));gap:16px}@media (max-width:900px){.cc-row{grid-template-columns:none;grid-auto-flow:column;grid-auto-columns:minmax(200px,62vw);overflow-x:auto;scroll-snap-type:x mandatory;padding-bottom:10px}.cc-cell{scroll-snap-align:center}}' +
    '.cc-cell{display:flex;flex-direction:column;align-items:center;gap:8px;min-width:0}.cc-card{width:100%;aspect-ratio:680/982;position:relative;cursor:pointer;transition:transform .2s ease}.cc-card:hover{transform:translateY(-4px) scale(1.02)}.cc-card:focus-visible{outline:3px solid #ffd650;outline-offset:4px;border-radius:12px}' +
    '.cc-svg{width:100%;height:100%;display:block;overflow:visible;filter:drop-shadow(0 10px 14px rgba(10,0,30,.45))}' +
    '.cc-meta{display:flex;flex-direction:column;align-items:center;gap:5px;text-align:center}.cc-rar{font:800 11px/1 Nunito,sans-serif;letter-spacing:.12em;padding:5px 10px;border-radius:99px;color:#fff}.cc-style{font:800 12px/1.2 Nunito,sans-serif;color:#d9c8f5}' +
    '.cc-pick{display:flex;align-items:center;gap:6px;font:700 14px/1 Fredoka,sans-serif;color:#fff}.cc-pick button{width:26px;height:26px;border-radius:50%;border:0;background:rgba(255,255,255,.14);color:#fff;font:700 15px/1 Fredoka,sans-serif;cursor:pointer;padding:0}.cc-pick button:hover{background:rgba(255,255,255,.28)}.cc-pick button:focus-visible{outline:2px solid #ffd650}.cc-pick span{min-width:84px}' +
    '.cc-r0{background:#8a6a4a}.cc-r1{background:#2f7fd6}.cc-r2{background:#8f3cf2}.cc-r3{background:linear-gradient(90deg,#d9772f,#f2b52a)}.cc-r4{background:linear-gradient(90deg,#ff5f9e,#ff9a3c,#ffd23c,#4fd36a,#3fa8ff,#9a5cff)}';

  function mount(el) {
    const Q = window.SquishSquad, T = window.SQ_THUMBS || {};
    if (!document.getElementById('cc-css')) { const st = document.createElement('style'); st.id = 'cc-css'; st.textContent = CSS; document.head.appendChild(st); }
    else document.getElementById('cc-css').textContent = CSS;
    const pick = {}, reduce = window.matchMedia && window.matchMedia('(prefers-reduced-motion: reduce)').matches;
    const list = (g, r) => (Q ? Q.ROSTER.filter(c => c && c.set === g && c.rar === r) : []);
    const crOf = (g, r) => { const L = list(g, r); if (!L.length) return { name: '?', art: '' }; const c = L[(pick[g + r] || 0) % L.length], s = Q.src(c.id); return { name: c.name, art: s || T[s] || '', no: Q.ROSTER.indexOf(c) + 1, i: (pick[g + r] || 0) % L.length, n: L.length }; };
    let h = '<div class="cc-page"><h1 class="cc-h1">Creature Cards</h1><p class="cc-sub">Shiny collector cards: the foil shows the rarity (Pearl, Sapphire, Amethyst, Gold, Rainbow Holo) and the scene shows the group. Use the arrows (or tap a card) to try it on every creature of that rarity.</p>';
    for (const [g, gn] of GROUPS) {
      h += '<section class="cc-grp" aria-label="' + gn + '"><div class="cc-gh"><span class="cc-gn">' + gn + '</span><span class="cc-gv">' + ((Q && (Q.SETS.find(s => s.key === g) || {}).vibe) || '') + '</span></div><div class="cc-row">';
      for (let r = 0; r < 5; r++) h += '<div class="cc-cell"><div class="cc-card" tabindex="0" role="button" data-g="' + g + '" data-r="' + r + '"></div><div class="cc-meta"><span class="cc-rar cc-r' + r + '">' + FRN[r].toUpperCase() + '</span><span class="cc-style">' + STYLES[r] + '</span>' +
        '<span class="cc-pick"><button type="button" data-g="' + g + '" data-r="' + r + '" data-d="-1" aria-label="Previous ' + FRN[r] + ' ' + gn + ' creature">‹</button><span data-n="' + g + r + '"></span><button type="button" data-g="' + g + '" data-r="' + r + '" data-d="1" aria-label="Next ' + FRN[r] + ' ' + gn + ' creature">›</button></span></div></div>';
      h += '</div></section>';
    }
    el.innerHTML = h + '</div>';
    const draw = (g, r) => { const cr = crOf(g, r), cd = el.querySelector('.cc-card[data-g="' + g + '"][data-r="' + r + '"]'); cd.innerHTML = svg(g, r, cr); cd.setAttribute('aria-label', cr.name + ' - ' + FRN[r] + ' card');
      const lb = el.querySelector('[data-n="' + g + r + '"]'); if (lb) lb.textContent = cr.name + (cr.n > 1 ? '  ' + (cr.i + 1) + '/' + cr.n : ''); const sv = cd.querySelector('svg'); if (reduce && sv && sv.pauseAnimations) sv.pauseAnimations(); };
    const step = (g, r, d) => { const n = Math.max(1, list(g, r).length); pick[g + r] = (((pick[g + r] || 0) + d) % n + n) % n; draw(g, r); };   // v3: wraps both ways (the old +100 offset skipped creatures when the count did not divide 100)
    for (const [g] of GROUPS) for (let r = 0; r < 5; r++) draw(g, r);
    const onClick = e => { const b = e.target.closest('button[data-d]'); if (b) { step(b.dataset.g, +b.dataset.r, +b.dataset.d); return; } const cd = e.target.closest('.cc-card'); if (cd) step(cd.dataset.g, +cd.dataset.r, 1); };
    const onKey = e => { const cd = e.target.closest && e.target.closest('.cc-card'); if (cd && (e.key === 'Enter' || e.key === ' ')) { e.preventDefault(); step(cd.dataset.g, +cd.dataset.r, 1); } };
    el.addEventListener('click', onClick); el.addEventListener('keydown', onKey);
    return { destroy() { el.removeEventListener('click', onClick); el.removeEventListener('keydown', onKey); el.innerHTML = ''; }, redraw(g, r) { draw(g, r); } };
  }

  const API = { svg, mount, GROUPS, STYLES, FR, FRN, VB };
  if (typeof window !== 'undefined') window.CreatureCards = API;
  if (typeof module !== 'undefined' && module.exports) module.exports = API;   // (v3c: node, tools/unity/export-creature-cards.mjs)
})();
