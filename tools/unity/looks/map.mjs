// The island map (My House's map) in a group's look: the app's own map picture (house-test `mapsvg`, level 30) with the
// island, the garden and the three houses drawn again in the look's parts. The labels, padlocks and tap outlines are the
// app's (House/View/HouseMapView.cs); the windows, the hoop, the grill and the beach keep their places.
import { ROOM_LV } from './look.mjs';
export async function readBase(page, svgs) {   // svgs: { sunny, rainy, snowy } the app's map markup
  const out = {};
  for (const s in svgs) { await page.setContent('<body style="margin:0">' + svgs[s]);
    out[s] = await page.evaluate(() => { const a = [...document.querySelector('svg').children], H = i => a[i] ? [...a[i].children].map(x => x.outerHTML) : [];
      let last = 0; a.forEach((x, i) => { if (x.getAttribute('fill-opacity') === '0.18') last = i; });
      const L = a[5], n = L.getTotalLength ? L.getTotalLength() : 0, edge = []; for (let i = 0; i < 640; i++) { const q = L.getPointAtLength(n * i / 640), w = L.getPointAtLength(n * ((i + 1) % 640) / 640); edge.push([q.x, q.y, w.x - q.x, w.y - q.y]); }
      return { nodes: a.map(x => x.outerHTML), tail: a.slice(last + 1).map(x => x.outerHTML), edge, kids: { pool: H(21), up: H(92), mov: H(23) } }; }); }
  return out;
}
export function mapSvg(Sc, st, look, base) {
  const { p: LP } = Sc, { tree, bush, sprinkle, SK, SPR, rnd, r1, OL, plank, K } = LP, season = st.season, snow = season === 'snowy', B = base.sunny, { edge, kids } = B, N = B.nodes.slice(), O = '#4a2e1a';
  const S = (o, f, w = 2) => 'fill="' + f + '" stroke="' + o + '" stroke-width="' + w + '" stroke-linejoin="round"', { pop, donut, cookie } = LP, P = K || null, mp = P ? P.map : null, dull = season === 'rainy' ? c => LP.mix(c, '#6f8a78', 0.28) : c => c;
  const grass = snow ? ['#ffffff', '#dce8f2'] : (P ? mp.grass : ['#bdf3d6', '#86dcae']).map(dull), rim = P ? mp.rim : '#e9b063';
  N[0] = base[season].nodes[0].replace(/(id="mp-grass"[\s\S]*?stop-color=")#\w+("[\s\S]*?stop-color=")#\w+/, '$1' + grass[0] + '$2' + grass[1]).replace('</defs>', (P ? P.defs(st) + '<linearGradient id="skPool" x1="0" y1="0" x2="0" y2="1"><stop offset="0" stop-color="' + mp.pool[0] + '"/><stop offset="1" stop-color="' + mp.pool[1] + '"/></linearGradient>' : '<linearGradient id="skBun" x1="0" y1="0" x2="0" y2="1"><stop offset="0" stop-color="#ffc978"/><stop offset=".55" stop-color="#eaa147"/><stop offset="1" stop-color="#c97a2a"/></linearGradient><linearGradient id="skWall" x1="0" y1="0" x2="1" y2="0"><stop offset="0" stop-color="#ffe6b8"/><stop offset="1" stop-color="#f8d08c"/></linearGradient><radialGradient id="skScoop" cx=".36" cy=".3" r=".85"><stop offset="0" stop-color="#ffd9e8"/><stop offset=".55" stop-color="#ff9fc6"/><stop offset="1" stop-color="#e4689c"/></radialGradient><radialGradient id="skCh" cx=".35" cy=".3" r=".8"><stop offset="0" stop-color="#ff8a7a"/><stop offset=".5" stop-color="#e3242b"/><stop offset="1" stop-color="#96101c"/></radialGradient><linearGradient id="skPool" x1="0" y1="0" x2="0" y2="1"><stop offset="0" stop-color="#ff8a1e"/><stop offset="1" stop-color="#ffc04a"/></linearGradient>') + '</defs>');
  N[1] = base[season].nodes[1]; N[2] = base[season].nodes[2];
  // ---- the sea's things, the island ----
  if (P) N[2] += mp.bits(); else { let g = '<g fill="#ffffff" fill-opacity=".28" stroke="#ffffff" stroke-opacity=".8" stroke-width="1.3">'; [[30, 60, 7], [46, 82, 4], [104, 28, 5], [22, 210, 6], [40, 232, 9], [52, 330, 6], [96, 366, 9], [118, 378, 4], [700, 376, 8], [724, 384, 4], [812, 330, 9], [830, 306, 5], [826, 190, 7], [812, 60, 9], [834, 88, 4], [470, 22, 5]].forEach(([x, y, r]) => { g += '<circle cx="' + x + '" cy="' + y + '" r="' + r + '"/>'; }); N[2] += g + '</g>'; }
  N[4] = N[4].replace(/fill="[^"]*"/, 'fill="' + rim + '"');
  const line = (amp, off) => { let q = ''; edge.forEach(([x, y, dx, dy], i) => { const l = Math.hypot(dx, dy) || 1, w = amp ? Math.sin(i * 0.245) * 2.6 * amp + Math.sin(i * 0.11 + 1) * 1.6 * amp + 1.5 : off; q += (i ? 'L' : 'M') + r1(x + dy / l * w) + ' ' + r1(y - dx / l * w); }); return q + 'Z'; };
  if (!P) N[5] = '<path d="' + line(1) + '" transform="translate(0 3)" fill="#a86a2a" opacity=".45"/><path d="' + line(1) + '" fill="url(#mp-grass)" stroke="' + (snow ? '#a9c2d4' : '#5cb88a') + '" stroke-width="2"/>';
  else if (mp.bed) { const D = edge.length, step = 16; let g = ''; // the pet bed's stuffed rim: stitches across it
    const ring = line(0, 0); for (let i = 0; i < D; i += step) { const [x, y, dx, dy] = edge[i], l = Math.hypot(dx, dy) || 1; if (x > 590 && y < 200) continue; g += '<path d="M' + r1(x) + ' ' + r1(y) + ' L' + r1(x + dy / l * 17) + ' ' + r1(y - dx / l * 17) + '" stroke="' + mp.edgeD + '" stroke-opacity=".55" stroke-width="1.6" stroke-linecap="round"/>'; }
    N[5] = g + '<path d="' + ring + '" fill="none" stroke="' + mp.edgeD + '" stroke-opacity=".35" stroke-width="7"/><path d="' + ring + '" fill="url(#mp-grass)" stroke="' + mp.edgeD + '" stroke-opacity=".7" stroke-width="1.6"/>'; }
  else { let g = ''; edge.forEach(([x, y, dx, dy], i) => { if (i % 4) return; const l = Math.hypot(dx, dy) || 1, a = 5 + rnd(i, 2) * 8; g += '<path d="M' + r1(x + dy / l * a) + ' ' + r1(y - dx / l * a) + ' l' + r1(dy / l * 3) + ' ' + r1(-dx / l * 3) + '" stroke="' + mp.edgeD + '" stroke-opacity=".6" stroke-width="1" stroke-linecap="round"/>'; });
    N[5] = g + '<path d="' + line(0, 3) + '" fill="' + (snow ? '#ffffff' : mp.edge) + '" stroke="' + mp.edgeD + '" stroke-opacity=".6" stroke-width="1.4"/><path d="' + line(0, -4) + '" fill="url(#mp-grass)"/>'; }
  // the beach is sand, whatever the island is made of
  if (P) N[5] += '<path d="' + /d="([^"]+)"/.exec(N[34])[1] + '" fill="' + (snow ? '#f1ecdc' : '#ffe6a8') + '" stroke="#d9ae62" stroke-width="1.4"/>';
  const road = snow ? '#ebe6e0' : P ? P.road : '#c98b52', roadD = LP.mix(road, '#4a2410', 0.4);
  N[9] = N[9].replace(/fill="[^"]*"/, 'fill="' + road + '"'); N[10] = N[10].replace(/stroke="[^"]*"/, 'stroke="' + roadD + '"'); N[12] = N[12].replace(/fill="[^"]*"/, 'fill="' + road + '"'); N[13] = N[13].replace(/stroke="[^"]*"/, 'stroke="' + roadD + '"');
  N[11] = [[393, 297, 8.5], [385, 320, 9.5], [375, 346, 11]].map(([x, y, r], i) => P ? P.stone(x, y, r, r * 0.42, i, roadD) : cookie(x, y, r, r * 0.42, i, roadD)).join('');
  { let g = '<g clip-path="url(#mpNatClip)">'; const n = P ? Math.round(P.specks * 0.8) : 130; for (let i = 0; i < n; i++) { const x = 100 + rnd(i, 1) * 670, y = 66 + rnd(i, 2) * 300; if (x > 345 && x < 415 && y > 270) continue; g += P ? P.speck(st, x, y, 0.62, i) : sprinkle(x, y, rnd(i, 3) * 3.1, SPR[i % 6], 0.72); } g += '</g>';
    N[14] = N[14].replace(/<g clip-path[\s\S]*$/, '') + g + tree(131, 206, 0.6, st, 3, { hue: 0 }) + tree(574, 152, 0.52, st, 4, { hue: 1 }) + '</g>'; }
  // ---- the garden ----
  { let g = '<path d="M600 198 H732 V301 H600 Z" fill="' + LP.mix(grass[1], '#ffffff', 0.25) + '" stroke="' + LP.mix(grass[1], '#1f5a3a', 0.4) + '" stroke-width="1.5"/>';
    const fries = (x, y, i) => { const h = 11 + rnd(i, 4) * 5; return '<rect x="' + r1(x - 2.6) + '" y="' + r1(y - h) + '" width="5.2" height="' + r1(h + 1) + '" rx=".8" fill="' + (i % 2 ? '#ffd55e' : '#ffc13a') + '" stroke="#7a4e14" stroke-width=".9" transform="rotate(' + r1((rnd(i, 5) - 0.5) * 10) + ' ' + r1(x) + ' ' + y + ')"/>'; };
    const post = P ? mp.post : fries, sp = P ? mp.step : 5.8, rc = P ? mp.rail : [SK.red, '#fff6e4'], cnt = Math.round(132 / sp), n1 = P ? 9 : 13, dy = 97.5 / n1;
    const rail = (x, y, w) => '<rect x="' + x + '" y="' + (y - 6) + '" width="' + w + '" height="8" rx="2" fill="' + rc[0] + '" stroke="' + O + '" stroke-width="1.3"/><path d="M' + (x + 3) + ' ' + (y - 2) + ' h' + (w - 6) + '" stroke="' + rc[1] + '" stroke-width="1.8" stroke-linecap="round"/>', row = (y, k) => { let r = ''; for (let i = 0; i < cnt; i++) r += post(600 + (i + 0.5) * 132 / cnt, y, i + k); return r; };
    const under = P && mp.bed;   // (bones stand in front of their rail)
    g += under ? rail(598, 200, 136) + row(202, 0) : row(P ? 195 : 200, 0) + rail(598, 200, 136); for (let i = 0; i < n1; i++) { const y = 208 + i * dy; g += post(732, y, i + 40); if (y < 256 || y > 294) g += post(600, y, i + 60); }
    N[15] = g; N[16] = N[17] = N[18] = N[19] = '';
    N[21] = '<g>' + kids.pool.map((k, i) => i === 3 ? k.replace('url(#mp-pool)', 'url(#skPool)') : i === 4 ? k.replace('#2a78ae', LP.mix(P ? mp.pool[0] : '#ff8a1e', '#5a2010', 0.2)) : i === 7 && !(P && mp.bed) ? k.replace('#9fdcf4', '#ffe8c0') : i === 10 && !P ? donut(686, 281, 7, SK.pink, 9, 0.6) : k).join('') + '</g>';
    N[22] += under ? rail(598, 303, 136) + row(305, 80) : row(P ? 298 : 303, 80) + rail(598, 303, 136); }
  // ---- the houses ----
  let H = '';
  if (!P) {
const trim = '#ffd66b';
// fries chimney
{ let c = ''; for (let i = 0; i < 8; i++) c += '<rect x="' + (196 + i * 4) + '" y="' + r1(66 + rnd(i, 71) * 11) + '" width="4.8" height="40" rx=".8" fill="' + (i % 2 ? '#ffd55e' : '#ffc13a') + '" stroke="#7a4e14" stroke-width=".9" transform="rotate(' + ((i - 3.5) * 3.4) + ' 212 116)"/>'; H += '<g transform="translate(-6 -2) rotate(-10 212 116)">' + c + '<path d="M192 88 Q212 98 232 88 L228 132 H196Z" ' + S(O, SK.red) + '/><path d="M204 93 L206 132 M220 93 L218 132" stroke="#fff6e4" stroke-width="4"/></g>'; }
// burger
H += '<rect x="190" y="146" width="128" height="128" fill="url(#skWall)" stroke="' + O + '" stroke-width="2.2"/><rect x="190" y="146" width="128" height="128" fill="url(#mp-wall)"/>';
H += N.slice(38, 43).join('') + N[43].replace('#c4651f', SK.choc) + N[44];
H += '<rect x="184" y="202" width="140" height="10" rx="5" ' + S(O, '#7a4326', 1.8) + '/><path d="M186 199 H322 L312 206 L300 201 L284 210 L268 201 L250 207 L234 201 L214 210 L198 201Z" ' + S(O, SK.cheese, 1.4) + '/>';
H += N.slice(46, 51).join('') + N[51].replace('#7cc9a8', SK.red) + N.slice(52, 56).join('');
{ let l = 'M180 146 Q172 148 177 154'; for (let i = 0; i < 11; i++) l += ' q7 ' + (i % 2 ? 13 : 8) + ' 14 0'; H += '<path d="' + l + ' Q336 148 328 146Z" ' + S(O, SK.let0, 1.8) + '/><rect x="179" y="141" width="150" height="8" rx="4" ' + S(O, '#ef4a35', 1.8) + '/>';
  H += '<path d="M175 136 C175 106 208 91 254 91 C300 91 333 106 333 136 Q333 143 325 143 H183 Q175 143 175 136Z" ' + S(O, 'url(#skBun)', 2.2) + '/><path d="M187 124 C193 108 220 99 248 98" stroke="#fff0c8" stroke-width="4.4" fill="none" stroke-linecap="round" opacity=".75"/>';
  [[208, 118, -24], [228, 107, -14], [232, 126, 8], [252, 114, 20], [270, 103, 6], [280, 120, -10], [296, 110, 24], [310, 126, 30], [208, 132, -6], [266, 132, 0]].forEach(([x, y, a]) => { H += '<ellipse cx="' + x + '" cy="' + y + '" rx="3.9" ry="2.2" transform="rotate(' + a + ' ' + x + ' ' + y + ')" fill="#fff4d2" stroke="#a8691f" stroke-width=".8"/>'; });
  H += '<path d="M254 93 V68" stroke="#c98f4a" stroke-width="2.4" stroke-linecap="round"/><path d="M255 68 L272 73 L255 79Z" ' + S(O, SK.red, 1.2) + '/><ellipse cx="254" cy="87" rx="5" ry="4.2" ' + S(O, '#8cbf3a', 1.2) + '/>'; }
H += '<path d="M184 266 H318 V275 H192 Q184 275 184 266Z" ' + S(O, 'url(#skBun)', 1.8) + '/>';
// popcorn box
{ const w = 108 / 7; for (let i = 0; i < 7; i++) H += '<rect x="' + r1(470 + i * w) + '" y="156" width="' + r1(w + 0.3) + '" height="118" fill="' + (i % 2 ? '#fff8ea' : '#ea4a38') + '"/>'; H += '<rect x="470" y="156" width="108" height="118" fill="url(#mp-wall)" stroke="' + O + '" stroke-width="2.2"/>';
  H += '<g transform="rotate(8 556 120)"><rect x="551" y="84" width="9" height="50" fill="#fff6e4" stroke="' + O + '" stroke-width="1.6"/><path d="M551 96 l9 -5 M551 107 l9 -5 M551 118 l9 -5" stroke="' + SK.red + '" stroke-width="3.6"/></g>';
  const pts = []; [[0, 7], [1, 6], [2, 4], [3, 2]].forEach(([r, n]) => { for (let i = 0; i < n; i++) pts.push([524 + (i - (n - 1) / 2) * 17.4 + (rnd(i, r + 80) - 0.5) * 3, 150 - r * 11.6 + (rnd(i, r + 90) - 0.5) * 3, 10.6 + rnd(i, r + 95) * 1.4]); }); pts.reverse().forEach(([x, y, r], i) => { H += pop(x, y, r, i + 200); });
  H += pop(486, 100, 5, 301) + pop(530, 92, 5.4, 303);
  for (let i = 0; i < 7; i++) H += '<path d="M' + r1(464 + i * 17.14) + ' 156 h17.14 v4 q-8.6 11 -17.14 0Z" ' + S(O, i % 2 ? '#fff8ea' : '#ea4a38', 1.5) + '/>'; H += '<rect x="462" y="152" width="124" height="5.5" rx="2" ' + S(O, trim, 1.6) + '/>';
  const up = kids.up.slice(8).join(''); H += '<g transform="translate(0 -59)">' + up + '</g><rect x="466" y="213" width="116" height="7" rx="2" ' + S(O, trim, 1.6) + '/>';
  const mv = kids.mov.slice(2).join(''); H += '<g transform="translate(0 87)">' + mv + '</g><rect x="466" y="268" width="116" height="8" rx="2" ' + S(O, SK.redD, 1.8) + '/>'; }
// sundae
H += '<rect x="318" y="188" width="152" height="86" fill="#fff6e4" stroke="' + O + '" stroke-width="2.2"/><rect x="318" y="188" width="152" height="86" fill="url(#mp-wall)"/>';
H += '<clipPath id="skWf"><path d="M322 136 H466 L450 186 H338Z"/></clipPath><path d="M322 136 H466 L450 186 H338Z" fill="#f0b45e"/><g clip-path="url(#skWf)" stroke="#b9762a" stroke-width="1.8">' + Array.from({ length: 20 }, (_, i) => '<path d="M' + (270 + i * 13) + ' 190 l56 -56 M' + (270 + i * 13) + ' 134 l56 56"/>').join('') + '</g><path d="M322 136 H466 L450 186 H338Z" fill="none" stroke="' + O + '" stroke-width="2.2" stroke-linejoin="round"/>';
H += '<path d="M333 138 C328 98 354 72 394 72 C434 72 460 98 455 138 Q460 150 451 151 Q443 152 440 143 Q432 158 421 149 Q414 141 408 148 Q398 162 388 150 Q382 141 374 148 Q363 160 355 146 Q347 152 341 150 Q330 150 333 138Z" ' + S(O, 'url(#skScoop)', 2.2) + '/>';
H += '<path d="M349 96 C359 78 376 71 394 71 C412 71 430 78 440 96 Q444 108 437 110 Q430 111 430 101 Q423 96 420 102 Q420 119 412 119 Q403 119 404 105 Q398 98 391 103 Q391 114 383 114 Q376 114 377 102 Q369 95 364 103 Q363 117 355 116 Q345 113 349 96Z" ' + S(O, SK.sauce, 1.6) + '/><path d="M364 87 Q376 78 391 77" stroke="#a5674a" stroke-width="3" fill="none" stroke-linecap="round"/>';
[[368, 91, 0.4], [384, 86, 2], [404, 85, 1], [420, 91, 2.6], [396, 95, 0.2], [346, 125, 1], [366, 131, 2.4], [394, 131, 0.6], [420, 131, 1.8], [444, 122, 0.3], [430, 122, 2.8]].forEach(([x, y, a], i) => { H += sprinkle(x, y, a, SPR[i % 6], 1.15); });
H += '<path d="M394 56 Q397 42 408 38" stroke="#4a7a2a" stroke-width="2.4" fill="none" stroke-linecap="round"/><circle cx="394" cy="64" r="10.5" fill="url(#skCh)" stroke="' + O + '" stroke-width="1.8"/><circle cx="390.5" cy="60.5" r="2.6" fill="#ffffff" opacity=".85"/>';
H += '<rect x="312" y="182" width="164" height="12" rx="1.5" ' + S(O, SK.choc, 1.8) + '/>' + Array.from({ length: 10 }, (_, i) => '<rect x="' + r1(315 + i * 15.9) + '" y="184.6" width="13.6" height="6.8" rx="1" fill="#8a5234"/>').join('');
H += N[67].replace('#6a1a28', SK.choc) + N.slice(68, 75).join('');
H += '<path d="M364 226 L394 203 L424 226Z" ' + S(O, '#ffc94a', 1.8) + '/>' + [[384, 219], [403, 220], [394, 211.5]].map(([x, y]) => '<circle cx="' + x + '" cy="' + y + '" r="3" fill="#e0402c" stroke="#8a1e12" stroke-width=".8"/>').join('') + '<rect x="361" y="223" width="66" height="6" rx="3" ' + S(O, '#e0a050', 1.5) + '/>';
H += N[75].replace('#9a5a34', SK.choc) + [[384, 247], [395, 247], [384, 256], [395, 256], [384, 265], [395, 265]].map(([x, y]) => '<rect x="' + x + '" y="' + y + '" width="9" height="7.4" rx="1" fill="#8a5234"/>').join('') + donut(394, 238, 6, SK.pink, 5) + N[78] + N[79].replace('#e3d6ba', '#f0c27c') + N[80].replace('#e3d6ba', '#e0a75c');
  } else {
    const T = (tx, ty, sx, sy, cx, cy, g) => '<g transform="translate(' + tx + ' ' + ty + ') scale(' + sx + ' ' + sy + ') translate(' + -cx + ' ' + -cy + ')">' + g + '</g>', W = '<rect x="X" y="Y" width="WW" height="HH" fill="url(#mp-wall)"/>', shade = (x, y, w, h) => W.replace('X', x).replace('Y', y).replace('WW', w).replace('HH', h);
    const L = g => T(254, 149, 0.84, 0.84, 340, 148, g), R = g => T(524, 157, 0.72, 0.8, 660, 148, g);
    H += L(P.backL(st)) + P.wallL(st, 190, 146, 128, 128) + shade(190, 146, 128, 128) + N.slice(38, 43).join('') + N[43].replace('#c4651f', P.box) + N[44] + P.bandL(st, 184, 202, 140) + N.slice(46, 51).join('') + N[51].replace('#7cc9a8', P.awn) + N.slice(52, 56).join('') + L(P.roofL(st, true)) + P.footL(st, 184, 265, 140);
    H += R(P.backR(st)) + P.wallR(st, 470, 156, 108, 118) + shade(470, 156, 108, 118) + '<g transform="translate(0 -59)">' + kids.up.slice(8).join('') + '</g>' + P.bandR(st, 466, 213, 116) + '<g transform="translate(0 87)">' + kids.mov.slice(2).join('') + '</g>' + R(P.roofR(st, true)) + P.footR(st, 466, 266, 116);
    H += '<rect x="318" y="188" width="152" height="86" fill="' + P.wall[0] + '" stroke="' + O + '" stroke-width="2.2"/>' + shade(318, 188, 152, 86) + T(394, 186, 1.3, 1.3, 500, 187, P.dome(st, true)) + P.ledge(st, 312, 182, 164) + N[67].replace(/#6a1a28/g, P.shutter) + N.slice(68, 75).join('') + P.porch(st, 394, 224);
    H += '<path d="M377 274 V240 A17 17 0 0 1 411 240 V274Z" fill="#ffd66b" stroke="' + O + '" stroke-width="1.8"/>' + T(394, 274, 1.14, 0.94, 500, 300, P.doorArt(st, 500, 300)) + N[79].replace('#e3d6ba', P.step[0]) + N[80].replace('#e3d6ba', P.step[1]);
  }
  // rooms still locked: dark, boarded up (their padlocks are the labels')
  const shut = k => !st.open[k], bd = (x, y, w, h, i) => '<rect x="' + x + '" y="' + y + '" width="' + w + '" height="' + h + '" fill="#2a2030" opacity=".3"/>' + plank(x + 8, y + h * 0.28, x + w - 8, y + h * 0.66, 8, i) + plank(x + 8, y + h * 0.74, x + w - 8, y + h * 0.3, 8, i + 1);
  if (shut('kitchen')) H += bd(191, 213, 126, 52, 1); if (shut('bedroom')) H += bd(191, 158, 126, 42, 2); if (shut('movie')) H += bd(471, 222, 106, 46, 3); if (shut('bathroom')) H += bd(471, 165, 106, 46, 4);
  if (shut('dance')) H += '<path d="' + (P && mp.shade || 'M334 148 C326 98 354 72 394 72 C434 72 462 98 454 148Z') + '" fill="#2a2030" opacity=".32"/>' + plank(342, 128, 446, 98, 9, 5) + plank(346, 96, 442, 130, 9, 6);
  for (let i = 35; i <= 92; i++) N[i] = ''; N[35] = H; N[23] = '';
  if (shut('backyard')) N[22] += plank(608, 214, 724, 288, 9, 7) + plank(608, 288, 724, 214, 9, 8);
  if (season !== 'sunny') N[25] = '';   // (the sun)
  // ---- in front ----
  N[93] = '<g>' + [[199, 283, 0.62], [317, 284, 0.55], [477, 284, 0.55], [577, 283, 0.6]].map(([x, y, s], i) => bush(x, y, s, st, i + 11)).join('') + tree(118, 268, 0.4, st, 5, { hue: 1 }) + tree(160, 320, 0.55, st, 6, { hue: P ? 2 : 0 }) + tree(232, 353, 0.46, st, 7, { hue: P ? 3 : 1 }) + tree(500, 355, 0.47, st, 8, { hue: 0 }) + '</g>';
  for (let i = 94; i < N.length; i++) N[i] = '';   // (the app's own boards and touch glows)
  if (shut('beach')) N[94] = plank(660, 129, 748, 148.6, 9, 1) + plank(662, 162.6, 746, 137.4, 9, 2);
  // the clouds, the rain and the snow of the season (its house has no snow of its own here: the look's roofs have theirs)
  const body = N.join('').replace(/<(\w+)[^>]* opacity="0"[^>]*>(?:(?!<\1)[\s\S])*?<\/\1>/g, m => m.length < 500 ? '' : m) + base[season].tail.join('');
  return '<svg viewBox="0 0 852 393" xmlns="http://www.w3.org/2000/svg" width="852" height="393" style="display:block">' + body.replace(/(id="|url\(#)mm/g, '$1mp_mm') + '</svg>';
}
