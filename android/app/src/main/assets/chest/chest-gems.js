// The Gems tab's six packs as things to smash, for ChestModels (2026-12-26, the user: "no need for chests: the pouch, bag
// and treasure, they will be the chests, we just need them to be closed ... the vault, an actual safe that players need to
// break, for the mountain something epic, handful needs also a chest or something else"). As the gem jar (chest-jar.js),
// smashed in the crystal cave after a pack is bought (Unity ChestSmashView.StartPack), its gems bursting out:
//   gemhandful   a china piggy bank, a gem half in its slot; its ears chip off
//   gempouch     the pack's leather pouch (tools/shop-cards/bake.cjs G.pouch), drawn shut, its gold cord tied
//   gembag       the pack's sack (G.bag), its neck tied with rope, patched and full
//   gemtreasure  the pack's chest (G.treasure), its lid down and a padlock on it
//   gemvault     a bank vault's great round gold door, its wheel spinning with every hit; its four bolts shoot out, then the door flies off
//   gemmountain  a crystal volcano: its spires break off one by one, then its peak blows and the gems erupt
// Front on, in the packs' own drawing (ink outline, light from the left), the foot's middle at 0, 0. Kept small (a shape is
// parsed with every chest opened: models.json). Each has the one size: tiers 1-4 are the same model without its shapes.
// Only Unity draws them (tools/unity/export-chest-models.mjs -> Resources/Chests/models.json).
(function () {
'use strict';
function run() {
const CM = window.ChestModels, H = CM.H;
const { parse, poly, line, rect, ell, lg, rg, sh, st, cvx, mapD } = H;
const INK = '#2a1006';
// a path of the pack's own drawing (tools/shop-cards), its foot's middle (cx, by) at 0, 0, k times its size
const from = (cx, by, k) => { const f = (x, y) => [(x - cx) * k, (y - by) * k], g = (d) => mapD(parse(d), f); g.p = f; return g; };
const paw = (x, y, k, c, a) => [ell(x, y + 3 * k, 5 * k, 4 * k), ell(x - 5.4 * k, y - 2.4 * k, 2 * k), ell(x - 2 * k, y - 5 * k, 2.2 * k), ell(x + 2 * k, y - 5 * k, 2.2 * k), ell(x + 5.4 * k, y - 2.4 * k, 2 * k)].map((d) => sh(d, c, a == null ? {} : { a }));
// a cut gem, point down: r its half width
const VIO = ['#f0e0ff', '#c79bff', '#8f4df2', '#5a1ec8', '#3a0f98'];
function cut(x, y, r, c, ink) {
  c = c || VIO; const P = (a, b) => [x + a * r, y + b * r];
  const A = P(-0.62, -0.75), B = P(0.62, -0.75), L = P(-1, -0.25), R = P(1, -0.25), l = P(-0.45, -0.25), m = P(0.45, -0.25), F = P(0, 1);
  return [sh(poly([A, B, R, F, L]), c[2], { s: ink || '#2a0b60', w: Math.max(2, r * 0.2) }), sh(poly([A, l, L]), c[1]), sh(poly([A, B, m, l]), c[0]), sh(poly([B, R, m]), c[2]), sh(poly([L, l, F]), c[1]), sh(poly([l, m, F]), c[2]), sh(poly([m, R, F]), c[3])];
}
const gold = (x0, y0, x1, y1) => lg(x0, y0, x1, y1, '#fff6b0', '#ffc42a', '#c06a0c');
// the outline (what a hit's flash and the shards cover): convex pieces laid over each other, all wound the same way
const hull = (...pieces) => [].concat(...pieces.map((p) => cvx(p)));
const round = (x, y, a, b) => Array.from({ length: 24 }, (_, i) => [x + a * Math.cos(i * 0.2618), y + b * Math.sin(i * 0.2618)]);
// a model made smaller (or larger) about its foot's middle, lines and all
const scaled = (m, k) => {
  const f = (x, y) => [x * k, y * k], q = (l) => H.onP(l, f).map((s) => Object.assign(s, s.w ? { w: s.w * (0.4 + 0.6 * k) } : {}));
  m.parts.forEach((p) => { p.sh = q(p.sh); if (p.scar) p.scar = q(p.scar); if (p.hang) p.hang = f(...p.hang); });
  m.hull = mapD(m.hull, f); m.W *= k; m.H *= k; return m;
};
// a small ball drawn round: ell()'s curve is cut into a dozen straight bits at this size
const disc = (x, y, r) => poly(Array.from({ length: 28 }, (_, i) => [x + r * Math.cos(i * 0.2244), y + r * Math.sin(i * 0.2244)]));

/* ---------- Handful: a china piggy bank (2026-12-26, the user: "make it a piggy bank"), as they are: from the side, facing right, a fat body, the snout out, stubby legs, a curly tail, the slot in its back ---------- */
function handful() {
  const ink = '#7a1846', leg = (x, w, h, far) => [
    sh(parse(`M${x - w} -36 L${x - w * 0.86} ${h - 5} Q${x - w * 0.84} ${h} ${x - w * 0.6} ${h} L${x + w * 0.6} ${h} Q${x + w * 0.84} ${h} ${x + w * 0.86} ${h - 5} L${x + w} -36 Z`), far ? '#d4588f' : lg(x - w, 0, x + w, 0, '#ffb6d3', '#ff8fbc', '#e2679d'), { s: ink, w: 4.4 }),
    sh(parse(`M${x - w * 0.9} ${h - 10} L${x - w * 0.84} ${h - 4} Q${x - w * 0.8} ${h} ${x - w * 0.6} ${h} L${x + w * 0.6} ${h} Q${x + w * 0.8} ${h} ${x + w * 0.84} ${h - 4} L${x + w * 0.9} ${h - 10} Z`), far ? '#8a2456' : '#a8326c', { s: ink, w: 3 })];
  const body = parse('M-98 -72 C-98 -114 -62 -138 -16 -138 C24 -138 56 -128 74 -106 C86 -92 90 -76 84 -60 C76 -38 40 -21 -10 -21 C-62 -21 -98 -38 -98 -72 Z');
  const curl = parse('M-94 -84 C-108 -84 -118 -94 -112 -104 C-105 -114 -92 -104 -100 -95 C-108 -87 -124 -96 -124 -112'), slot = parse('M-46 -118 Q-16 -127 14 -119');
  const tail = [st(curl, ink, 13), st(curl, '#ff9cc6', 6.4)];
  const B = [
    ...leg(-32, 14, -1, 1), ...leg(58, 13, -1, 1), ...leg(-60, 18, 4), ...leg(30, 18, 4), sh(body, rg(-34, -106, 128, [0, '#fff2f8'], [0.3, '#ffc4dc'], [0.7, '#ff93c0'], [1, '#e0629a']), { s: ink, w: 5 }),
    sh(body, lg(0, -62, 0, -21, 'rgba(150,20,80,0)', 'rgba(150,20,80,0.3)')),
    // the snout, its nostrils, the smile
    sh(parse('M72 -100 L98 -101.5 Q112 -80 100 -55.5 L72 -53 Q58 -76 72 -100 Z'), lg(0, -100, 0, -54, '#ffc8de', '#ff90be', '#e2689e'), { s: ink, w: 4.6 }),
    sh(ell(102, -78.5, 11.5, 23), lg(92, -100, 112, -58, '#ffe0ec', '#ffa6cb', '#f278aa'), { s: ink, w: 4.4 }), sh(ell(99, -79, 2.9, 6.4), '#7a1846'), sh(ell(107, -78, 2.7, 6), '#7a1846'),
    st(parse('M50 -50 Q58 -39 72 -44'), ink, 3.8),
    // the eye, the cheek
    sh(ell(56, -92, 7.6, 9.4), '#3a0c28'), sh(ell(58.5, -96, 3), '#ffffff'), sh(ell(54, -88, 1.6), '#ffffff'), sh(ell(46, -66, 11, 7), 'rgba(255,60,125,0.4)'),
    // the slot in its back, the china's shine
    st(slot, '#ffe6f0', 17), st(slot, ink, 11.5),
    st(parse('M-84 -78 Q-82 -104 -60 -119'), 'rgba(255,255,255,0.95)', 9), sh(ell(-84, -62, 4.6), 'rgba(255,255,255,0.9)'),
  ];
  const farEar = [sh(parse('M52 -128 Q60 -154 80 -156 Q86 -132 72 -112 Z'), '#e0689c', { s: ink, w: 4.2 })];
  const ear = [sh(parse('M18 -126 Q22 -164 48 -170 Q66 -146 54 -112 Q36 -106 18 -126 Z'), lg(18, -170, 58, -110, '#ffd6e6', '#ff9ac4', '#ec74a8'), { s: ink, w: 4.6 }), sh(parse('M29 -127 Q32 -150 46 -156 Q55 -140 48 -118 Q38 -115 29 -127 Z'), lg(0, -156, 0, -114, '#e84f8e', '#ff86b6'))];
  const broken = (x, y) => [sh(poly([[x - 17, y - 2], [x - 9, y - 11], [x - 2, y - 5], [x + 6, y - 12], [x + 15, y - 3], [x + 9, y + 8], [x - 1, y + 5], [x - 10, y + 9]]), '#4a0c34', { s: '#fff4fa', w: 2.6 })];
  // the gem halfway in, cut off along the slot
  const above = parse('M-60 -190 L30 -190 L30 -116 L14 -117.5 Q-16 -125.5 -46 -116.5 L-60 -112 Z'), gem = cut(-16, -139, 24).map((s) => Object.assign(s, { clip: above }));
  const pts = [round(-6, -79, 95, 61), [[70, -103], [100, -104], [116, -78], [102, -53], [70, -50]], [[16, -126], [47, -173], [66, -140], [52, -108]], [[52, -126], [80, -158], [86, -134], [70, -106]],
    [[-128, -114], [-92, -110], [-92, -78], [-122, -86]], [[-80, -44], [-40, -44], [-43, 6], [-77, 6]], [[10, -44], [50, -44], [47, 6], [13, 6]], [[44, -44], [73, -44], [71, 1], [44, 1]], [[-43, -161], [11, -161], [-16, -114]]];
  return { name: 'Piggy Bank', mat: 'china', hp: 8, W: 212, H: 158, ko: 'pie', pieN: 8, ring: true, hull: hull(...pts), loot: ['gem'],
    parts: [{ id: 'tail', sh: tail, tear: 0.36 }, { id: 'earF', sh: farEar, tear: 0.6 }, { id: 'body', sh: B }, { id: 'ear', sh: ear, tear: 0.85, scar: broken(38, -118) }, { id: 'gem', sh: gem, launch: true, launchV: 760 }] };
}

/* ---------- Pouch: the pack's, drawn shut ---------- */
function pouch() {
  const ink = '#3a1408', U = from(55, 132, 2.05), leather = (a, b) => lg(a, 0, b, 0, '#e08a48', '#ffb878', '#c8682c', '#7a3414');
  const bodyD = U('M44 78 Q3 94 13 119 Q23 132 55 132 Q87 132 97 119 Q107 94 66 78 Q55 82 44 78 Z');
  const B = [
    sh(bodyD, leather(-88, 88), { s: ink, w: 4.2 }),
    sh(bodyD, lg(0, -110, 0, 0, [0, 'rgba(90,30,8,0)'], [0.6, 'rgba(90,30,8,0)'], [1, 'rgba(90,30,8,0.42)'])),
    // the folds from the neck, the seam round the foot
    ...['M47 82 Q34 90 30 104', 'M51 83 Q46 94 45 106', 'M59 83 Q64 94 65 106', 'M63 82 Q76 90 80 104'].map((d) => st(U(d), 'rgba(90,34,12,0.55)', 2.8)),
    st(U('M16 120 Q30 129 55 128 Q80 129 94 120'), 'rgba(255,226,180,0.75)', 2.2),
    ...paw(0, -34, 3.1, '#8a3c14', 0.8),
    st(U('M20 110 Q20 98 32 90'), 'rgba(255,240,208,0.85)', 6.5),
  ];
  // the ruffled mouth, gathered over the cord
  const ruff = [
    sh(U('M43 78 Q34 66 26 58 Q33 53 38 57 Q42 49 49 55 Q55 47 61 55 Q68 49 72 57 Q77 53 84 58 Q76 66 67 78 Q55 83 43 78 Z'), lg(-60, 0, 60, 0, '#ffb878', '#ffd6a0', '#e08a48', '#a8501e'), { s: ink, w: 4 }),
    ...['M46 75 Q42 66 38 60', 'M52 76 Q51 66 50 58', 'M58 76 Q59 66 61 58', 'M64 75 Q68 66 72 60'].map((d) => st(U(d), 'rgba(90,34,12,0.6)', 2.8)),
  ];
  const cordD = 'M42 78 Q55 84 68 78', bow = ['M55 81 Q38 70 35 82 Q36 92 55 81 Z', 'M55 81 Q72 70 75 82 Q74 92 55 81 Z'], tails = ['M53 82 Q43 87 42 95', 'M57 82 Q67 87 68 96'];
  const cord = [st(U(cordD), ink, 14), st(U(cordD), '#ffd23a', 8.5), st(U('M43 77.4 Q55 82.6 67 77.4'), 'rgba(255,255,255,0.7)', 2)];
  const knot = [...tails.map((d) => st(U(d), ink, 9)), ...tails.map((d) => st(U(d), '#ffc42a', 4.8)), ...tails.map((d, i) => { const [a, b] = U.p(...(i ? [68, 96.5] : [42, 95.5])); return sh(ell(a, b, 5.4), gold(0, b - 6, 0, b + 6), { s: ink, w: 2.6 }); }),
    ...bow.map((d) => st(U(d), ink, 9.6)), ...bow.map((d) => st(U(d), '#ffd23a', 5)), sh(ell(0, -104.5, 9, 8), gold(0, -112, 0, -97), { s: ink, w: 3 })];
  const u = (l) => l.map(([x, y]) => U.p(x, y)), pts = [u([[13, 119], [8, 108], [12, 96], [26, 84], [44, 78], [66, 78], [84, 84], [98, 96], [102, 108], [97, 119], [84, 131], [55, 133], [26, 131]]), u([[42, 80], [25, 57], [38, 54], [55, 48], [72, 54], [85, 57], [68, 80]])];
  return { name: 'Gem Pouch', mat: 'leather', hp: 10, W: 184, H: 172, ko: 'halves', hull: hull(...pts), loot: ['gem'],
    parts: [{ id: 'body', sh: B }, { id: 'ruff', sh: ruff }, { id: 'cord', sh: cord }, { id: 'knot', sh: knot, tear: 0.7, hang: [0, -104.5], loose: 0.2, hmax: 0.5, hdir: 1, launch: true, launchV: 520 }] };
}

/* ---------- Bag: the pack's sack, tied and full ---------- */
function bag() {
  const U = from(57, 133, 2.05), cloth = lg(-92, 0, 92, 0, '#c8a06a', '#ffe6b4', '#d8a868', '#7a4e2a');
  const bodyD = U('M43 66 Q14 78 9 104 Q7 124 18 131 Q38 134 57 133 Q76 134 96 131 Q107 124 105 104 Q100 78 71 66 Q57 71 43 66 Z');
  const weave = []; for (let i = 0; i < 7; i++) { const y = -118 + i * 17.5, w = 62 + Math.sin(((i + 1) / 8) * 3.1) * 32; weave.push(st(parse(`M${-w} ${y} Q0 ${y + 9} ${w} ${y}`), 'rgba(122,78,42,0.26)', 1.6)); }
  const patch = (x, y, w, h, a, c, ink) => { const s = Math.sin(a), q = Math.cos(a), R = (u, v) => [x + u * q - v * s, y + u * s + v * q], box = (e) => mapD(rect(-w / 2 + e, -h / 2 + e, w - 2 * e, h - 2 * e, 7), R), o = [sh(box(0), c, { s: ink || INK, w: 3.2 })];
    for (let u = -w / 2 + 9; u < w / 2 - 6; u += 10) for (const v of [-h / 2 + 5.5, h / 2 - 5.5]) o.push(st(line([R(u, v), R(u + 5, v)]), '#ffffff', 2.2));
    for (let v = -h / 2 + 11; v < h / 2 - 9; v += 10) for (const u of [-w / 2 + 5.5, w / 2 - 5.5]) o.push(st(line([R(u, v), R(u, v + 5)]), '#ffffff', 2.2));
    return o; };
  const B = [
    sh(bodyD, cloth, { s: INK, w: 4.4 }), ...weave.map((s) => Object.assign(s, { clip: bodyD })),
    sh(bodyD, lg(0, -130, 0, 0, [0, 'rgba(80,40,10,0)'], [0.6, 'rgba(80,40,10,0)'], [1, 'rgba(80,40,10,0.42)'])),
    ...['M47 70 Q32 82 26 100', 'M52 71 Q45 86 44 98', 'M62 71 Q69 86 70 98', 'M67 70 Q82 82 88 100'].map((d) => st(U(d), 'rgba(110,64,28,0.55)', 3)),
    // the corners' ears, a darn
    ...['M9 116 Q0 124 5 132 Q13 134 20 130', 'M105 116 Q114 124 109 132 Q101 134 94 130'].map((d) => sh(U(d), 'rgba(200,152,96,1)', { s: INK, w: 4 })),
    ...[0, 1, 2, 3].map((i) => st(line([[-68 + i * 7, -76 + i * 2], [-66 + i * 7, -64 + i * 2]]), '#8a5a2c', 2.6)), st(line([[-72, -71], [-42, -62]]), '#8a5a2c', 2.6),
    st(U('M17 112 Q15 96 28 84'), 'rgba(255,251,232,0.9)', 7),
  ];
  const ruff = [
    sh(U('M43 66 Q32 54 25 44 Q33 38 40 43 Q45 34 53 41 Q60 33 66 41 Q74 35 79 43 Q85 39 90 45 Q82 55 71 66 Q57 72 43 66 Z'), lg(-66, 0, 66, 0, '#ffe6b4', '#fff4d4', '#e0b478', '#a87840'), { s: INK, w: 4.2 }),
    ...['M46 63 Q41 53 37 47', 'M53 64 Q52 54 51 46', 'M61 64 Q63 54 65 46', 'M68 63 Q74 54 79 48'].map((d) => st(U(d), 'rgba(110,64,28,0.6)', 3)),
  ];
  const [, ry] = U.p(57, 67), rope = [];
  for (const dy of [-5, 5]) { const d = parse(`M-33 ${ry + dy - 3} Q0 ${ry + dy + 9} 33 ${ry + dy - 3}`); rope.push(st(d, INK, 12.5), st(d, '#d8763a', 8)); for (let i = -3; i <= 3; i++) rope.push(st(line([[i * 9 - 3, ry + dy + 6 - i * i * 0.7], [i * 9 + 3, ry + dy - 1 - i * i * 0.7]]), 'rgba(90,30,8,0.6)', 2)); }
  const tag = [st(line([[24, ry + 4], [40, ry + 24]]), INK, 3), ...cut(46, ry + 40, 19)];
  const u = (l) => l.map(([x, y]) => U.p(x, y)), pts = [u([[4, 131], [4, 118], [8, 98], [22, 78], [43, 66], [71, 66], [92, 78], [106, 98], [110, 118], [110, 131], [57, 135]]), u([[41, 68], [24, 44], [57, 33], [91, 45], [73, 68]])];
  return scaled({ name: 'Gem Sack', mat: 'burlap', hp: 12, W: 208, H: 204, ko: 'pie', pieN: 6, hull: hull(...pts), loot: ['gem'],
    parts: [{ id: 'body', sh: B }, { id: 'patchB', sh: patch(52, -30, 40, 34, 0.16, '#7ac8f0'), tear: 0.42 }, { id: 'patch', sh: [...patch(-8, -58, 62, 54, -0.12, '#ff7a8a'), ...paw(-8, -57, 2.7, '#ffffff')], tear: 0.68 }, { id: 'ruff', sh: ruff }, { id: 'rope', sh: rope, launch: true, launchV: 480 }, { id: 'tag', sh: tag, tear: 0.86, hang: [26, ry + 5], loose: 0.15, hmax: 0.7, hdir: 1 }] }, 0.95);
}

/* ---------- Treasure: the pack's chest, its lid down ---------- */
function treasure() {
  const ink = '#24080a', wood = ['#b8602e', '#8a3c1c', '#5a2010'], rivet = (x, y) => sh(ell(x, y, 3.2), '#fffbe0', { s: '#8a4a0c', w: 1.4 });
  const front = parse('M-98 -84 L98 -84 L88 -8 Q86 0 77 0 L-77 0 Q-86 0 -88 -8 Z');
  const B = [
    sh(front, lg(0, -84, 0, 0, ...wood), { s: ink, w: 4.4 }), st(line([[-93, -54], [93, -54]]), 'rgba(58,16,8,0.75)', 3), st(line([[-89, -28], [89, -28]]), 'rgba(58,16,8,0.75)', 3),
    ...[[-40, -68, 26], [12, -42, 30], [-30, -14, 22], [74, -68, 12]].map(([x, y, w]) => st(line([[x - w, y], [x + w * 0.4, y + 1]]), 'rgba(255,190,130,0.3)', 2)),
    ...[-1, 1].flatMap((s) => [sh(poly([[s * 68, -76], [s * 48, -76], [s * 45, 0], [s * 63, 0]]), gold(s < 0 ? -68 : 45, 0, s < 0 ? -45 : 68, 0), { s: ink, w: 3.4 }), rivet(s * 57.5, -62), rivet(s * 55, -34), rivet(s * 54, -10)]),
    ...[-1, 1].map((s) => sh(poly([[s * 94, -30], [s * 88, 1], [s * 64, 1], [s * 78, -12]]), gold(0, -28, 0, 2), { s: ink, w: 3.2 })),
    sh(front, lg(-98, 0, 98, 0, [0, 'rgba(255,210,160,0.2)'], [0.25, 'rgba(255,210,160,0)'], [0.75, 'rgba(30,4,20,0)'], [1, 'rgba(30,4,20,0.36)'])),
  ];
  const lidD = parse('M-100 -92 L-96 -122 Q-90 -156 -56 -156 L56 -156 Q90 -156 96 -122 L100 -92 Z');
  const lid = [
    sh(lidD, lg(0, -156, 0, -92, '#d8803e', '#a04c22', '#6a2812'), { s: ink, w: 4.4 }), st(parse('M-94 -122 Q0 -128 94 -122'), 'rgba(58,16,8,0.7)', 3),
    st(parse('M-93 -106 L-90 -122 Q-86 -150 -56 -150 L56 -150 Q86 -150 90 -122 L93 -106'), ink, 12), st(parse('M-93 -106 L-90 -122 Q-86 -150 -56 -150 L56 -150 Q86 -150 90 -122 L93 -106'), '#ffc42a', 7),
    ...[-1, 1].flatMap((s) => [sh(poly([[s * 62, -156], [s * 42, -156], [s * 47, -96], [s * 68, -96]]), gold(s < 0 ? -66 : 44, 0, s < 0 ? -44 : 66, 0), { s: ink, w: 3.4 }), rivet(s * 53.5, -142), rivet(s * 56, -118)]),
    st(parse('M-76 -140 Q-66 -147 -34 -147'), 'rgba(255,255,255,0.8)', 4),
    ...cut(0, -132, 20), sh(rect(-104, -100, 208, 18, 5), gold(0, -100, 0, -82), { s: ink, w: 4 }), st(line([[-98, -95], [98, -95]]), 'rgba(255,255,255,0.85)', 3),
  ];
  const lock = [st(parse('M-13 -80 L-13 -92 C-13 -110 13 -110 13 -92 L13 -80'), ink, 12), st(parse('M-13 -80 L-13 -92 C-13 -110 13 -110 13 -92 L13 -80'), '#d8dde8', 6.4),
    sh(rect(-26, -84, 52, 46, 11), gold(0, -84, 0, -38), { s: ink, w: 4 }), st(line([[-17, -77], [17, -77]]), 'rgba(255,255,255,0.8)', 3.2), sh(ell(0, -65, 6.4), ink), sh(poly([[-3, -63], [3, -63], [5, -49], [-5, -49]]), ink)];
  return { name: 'Treasure Chest', mat: 'chestwood', hp: 15, W: 214, H: 158, ko: 'pie', pieN: 7, hull: hull([[-106, -80], [-106, -102], [-98, -124], [-78, -158], [78, -158], [98, -124], [106, -102], [106, -80], [92, 3], [-92, 3]]), loot: ['gem'],
    parts: [{ id: 'body', sh: B }, { id: 'lid', sh: lid, launch: true, launchV: 700 }, { id: 'lock', sh: lock, tear: 0.8, hang: [0, -96], loose: 0.2, hmax: 0.45, hdir: 1, scar: [sh(ell(0, -88, 7), ink)] }] };
}

/* ---------- Vault: a bank vault's great round gold door in its gold wall (2026-12-26, the user: "big and strong, gold, no unnecessary details, the spinning wheel in the middle and big", then "BIGGER, also needs a remodel") ---------- */
function vault() {
  const ink = '#4a1f02', CY = -108, G = (x0, y0, x1, y1, ...c) => lg(x0, y0, x1, y1, ...(c.length ? c : ['#fff3a8', '#ffcb2e', '#e0920c', '#a85c04']));
  const wall = rect(-140, -206, 280, 194, 24), at = (a, q) => [q * Math.cos(a), CY + q * Math.sin(a)];
  const B = [
    // the wall it's set in, thick, on its plinth
    sh(wall, G(-120, -206, 120, -12), { s: ink, w: 6 }), sh(rect(-125, -191, 250, 164, 14), G(-120, -191, 120, -27, '#e8a01c', '#c47a0a', '#96540a'), { s: 'rgba(74,31,2,0.7)', w: 3 }),
    st(line([[-132, -40], [-132, -184], [-117, -198], [112, -198]]), 'rgba(255,255,255,0.8)', 4.6),
    sh(rect(-145, -22, 290, 25, 8), G(0, -22, 0, 3, '#ffe066', '#e8a01c', '#a85c04'), { s: ink, w: 5.4 }), st(line([[-136, -15], [134, -15]]), 'rgba(255,255,255,0.75)', 3.4),
    ...[[-117, -183], [117, -183], [-117, -36], [117, -36]].flatMap(([x, y]) => [sh(disc(x, y, 9), rg(x - 3, y - 3, 13, '#ffffff', '#ffd83a', '#a85c04'), { s: ink, w: 3.4 })]),
    // the ring the door shuts into, the dark behind the door
    sh(ell(0, CY, 98), G(-80, CY - 80, 80, CY + 80, '#fff6bc', '#ffd23a', '#d8860a', '#8a4a04'), { s: ink, w: 6 }), st(parse(`M${at(3.35, 91).join(' ')} Q${at(3.95, 98).join(' ')} ${at(4.55, 91).join(' ')}`), 'rgba(255,255,255,0.85)', 4.4),
    sh(ell(0, CY, 88), rg(0, CY, 88, '#ff9af4', '#8f4df2', '#2a0b60'), { s: ink, w: 5 }),
  ];
  // the door: a thick disc, a step in it, the light across it
  const face = ell(0, CY, 85), door = [
    sh(face, G(-60, CY - 64, 60, CY + 64, '#fff3a8', '#ffc62a', '#d8860a'), { s: ink, w: 5 }), sh(poly([[-86, CY + 6], [6, CY - 86], [40, CY - 86], [-86, CY + 40]]), 'rgba(255,255,255,0.32)', { clip: face }),
    sh(ell(0, CY, 66), lg(0, CY - 66, 0, CY + 66, '#8a4704', '#d8900f'), { s: ink, w: 4.4 }),
  ];
  // the wheel: a thick rim, five spokes with their knobs past it, the hub
  const wheel = [], spokes = Array.from({ length: 5 }, (_, i) => { const a = -Math.PI / 2 + i * 1.25664; return [line([[0, CY], at(a, 66)]), ...at(a, 70)]; });
  spokes.forEach(([d]) => wheel.push(st(d, ink, 19)));
  wheel.push(st(ell(0, CY, 46), ink, 21));
  spokes.forEach(([d]) => wheel.push(st(d, '#ffd545', 11.5)));
  wheel.push(st(ell(0, CY, 46), '#ffd545', 13.5), st(ell(0, CY, 48.6), '#fff3a8', 4), st(ell(0, CY, 40.6), '#c87a0a', 3));
  spokes.forEach(([, x, y]) => wheel.push(sh(disc(x, y, 13), rg(x - 4, y - 4.5, 17, '#ffffff', '#ffe066', '#e0920c'), { s: ink, w: 4 })));
  wheel.push(sh(disc(0, CY, 22), rg(-6, CY - 8, 28, '#ffffff', '#ffd83a', '#c87a0a'), { s: ink, w: 4.4 }));
  // the four great bolts that lock the door into its ring; they shoot out one by one
  const box = (a, r0, r1, w) => { const c = Math.cos(a), s = Math.sin(a), P = (q, v) => [c * q - s * v, CY + s * q + c * v]; return [P, poly([P(r0, -w), P(r1 - 4, -w), P(r1, -w + 4), P(r1, w - 4), P(r1 - 4, w), P(r0, w)])]; };
  const bolt = (i) => { const a = i * 1.5708 + 0.7854, [P, d] = box(a, 85, 122, 15); const p = P(0, -15), q = P(0, 15), up = p[1] < q[1]; return [sh(d, lg(...(up ? p : q), ...(up ? q : p), '#ffffff', '#ffe27a', '#d8860a'), { s: ink, w: 4.6 }), st(line([P(111, -10), P(111, 10)]), 'rgba(74,31,2,0.55)', 3)]; };
  const hole = (i) => [sh(box(i * 1.5708 + 0.7854, 92, 114, 11)[1], '#2a0b60', { s: ink, w: 3 })];
  return { name: 'Great Gold Vault', mat: 'safegold', hp: 20, W: 284, H: 208, ko: 'pie', pieN: 8, ring: true, hull: hull([[-143, -190], [-124, -209], [124, -209], [143, -190], [148, -22], [147, 5], [-147, 5], [-148, -22]]), loot: ['gem'],
    parts: [{ id: 'body', sh: B }, { id: 'door', sh: door, launch: true, launchV: 700 }, { id: 'wheel', sh: wheel, tear: 0.94, hang: [0, CY], spin: 1 },
      ...[2, 0, 3, 1].map((i, k) => ({ id: 'b' + i, sh: bolt(i), tear: +(0.22 + k * 0.2).toFixed(2), scar: hole(i) }))] };
}

/* ---------- Mountain: a crystal volcano ---------- */
function mountain() {
  const ink = '#2a0b60';
  // a standing crystal: its foot (x, y), half width, height, lean, colours (light, mid, dark)
  const C = { v: ['#f0d6ff', '#b05cff', '#5e18cc'], b: ['#d2f8ff', '#38ccff', '#1668d0'], p: ['#ffd6f0', '#ff54c4', '#aa1698'], g: ['#dcffe8', '#4ae8a8', '#0e8a70'] };
  const xtal = (x, y, w, h, l, c) => { const R = (u, v) => [x + u + (-v * l), y + v], T = R(0, -h), a = R(-w, -h * 0.74), b = R(w, -h * 0.74), m = R(-w * 0.16, -h * 0.66), A = R(-w * 0.8, 0), Bb = R(w * 0.8, 0), M = R(-w * 0.12, 3);
    return [sh(poly([A, a, T, b, Bb, M]), c[1], { s: ink, w: 4 }), sh(poly([A, a, m, M]), c[0]), sh(poly([a, T, m]), '#ffffff', { a: 0.75 }), sh(poly([T, b, m]), c[1]), sh(poly([m, b, Bb, M]), c[2]), st(line([R(-w * 0.62, -h * 0.62), R(-w * 0.5, -h * 0.2)]), 'rgba(255,255,255,0.85)', 2.6)]; };
  // the mountain's faces, row by row down to its foot
  const rim = [[-34, -150], [-14, -158], [10, -154], [34, -148]], r2 = [[-66, -96], [-26, -104], [14, -92], [62, -102]], r3 = [[-98, -44], [-48, -50], [0, -38], [50, -50], [100, -46]], r4 = [[-126, 0], [-74, 4], [-18, 3], [40, 4], [84, 3], [126, 0]];
  let n = 0;
  const col = (x, y, up) => { const k = (x + 126) / 252; const L = ['#dcb8ff', '#b07cff', '#8544f0', '#6226d0', '#42149c'], i = Math.max(0, Math.min(4.99, k * 3.8 + (up ? 0 : 1.05) + (n++ % 3) * 0.35)); return L[Math.floor(i)]; };
  const faces = [], strip = (a, b) => { let i = 0, j = 0; while (i < a.length - 1 || j < b.length - 1) { const up = j >= b.length - 1 || (i < a.length - 1 && a[i + 1][0] < b[j + 1][0]), t = up ? [a[i], a[i + 1], b[j]] : [a[i], b[j + 1], b[j]]; const cx = (t[0][0] + t[1][0] + t[2][0]) / 3; const c = col(cx, 0, up); faces.push(sh(poly(t), c, { s: 'rgba(240,220,255,0.35)', w: 1.4 })); if (up) i++; else j++; } };
  strip(rim, r2); strip(r2, r3); strip(r3, r4);
  const out = [[-126, 0], [-98, -44], [-66, -96], [-34, -150], [-14, -158], [10, -154], [34, -148], [62, -102], [100, -46], [126, 0], [84, 4], [-74, 5]];
  // the light in it, showing through its cracks, hotter up to the mouth
  const veins = [[[-6, -152], [-14, -126], [2, -104], [-12, -78], [4, -52], [-6, -26]], [[-14, -126], [-36, -108], [-44, -82], [-62, -66]], [[2, -104], [26, -90], [32, -64], [54, -44], [58, -20]], [[-12, -78], [-34, -52], [-38, -26]], [[14, -152], [30, -128], [44, -112]]];
  const B = [
    sh(poly(out), '#5a22c8', { s: ink, w: 5 }), ...faces,
    ...veins.map((v) => st(line(v), 'rgba(255,90,210,0.55)', 9)), ...veins.map((v) => st(line(v), '#ffb0f0', 4.4)), ...veins.map((v) => st(line(v), '#ffffff', 1.8)),
    st(line([[-120, -4], [-94, -46], [-62, -98], [-34, -146]]), 'rgba(255,255,255,0.75)', 3.4),
    sh(poly(out), lg(0, -60, 0, 4, 'rgba(42,11,96,0)', 'rgba(42,11,96,0.5)')),
  ];
  // the peak: a white cap of crystals over the mouth, the biggest in its middle
  const mouth = [sh(ell(0, -153, 33, 9), rg(0, -153, 33, '#ffffff', '#ffc0f4', '#ff54c4'), { s: ink, w: 3 })];
  const peak = [...xtal(-22, -146, 14, 48, -0.3, C.b), ...xtal(22, -146, 14, 50, 0.32, C.p), ...xtal(0, -144, 20, 84, 0, ['#ffffff', '#d8b8ff', '#8a4af0']),
    sh(parse('M-42 -142 Q-36 -156 -24 -150 Q-14 -160 -2 -151 Q10 -161 20 -151 Q34 -157 42 -142 Q30 -132 22 -140 Q12 -128 2 -138 Q-10 -128 -18 -139 Q-32 -131 -42 -142 Z'), lg(0, -158, 0, -130, '#ffffff', '#d8ccff'), { s: ink, w: 3.6 })];
  const SPIRES = [[-88, -34, 13, 58, -0.42, C.b], [92, -36, 13, 60, 0.42, C.p], [-52, -78, 10, 44, -0.3, C.p], [54, -84, 10, 44, 0.32, C.b], [-112, 3, 14, 52, -0.24, C.v], [114, 3, 14, 54, 0.24, C.g], [-66, 5, 15, 46, -0.1, C.g], [66, 5, 16, 50, 0.1, C.v]];
  const sp = (i, tear) => ({ id: 's' + i, sh: xtal(...SPIRES[i]), tear });
  const pts = [[[-128, 0], [-36, -152], [-14, -160], [10, -156], [36, -150], [128, 0], [84, 6], [-74, 7]], [[-44, -134], [-42, -150], [0, -160], [42, -150], [44, -134], [0, -128]], [[-20, -146], [-22, -204], [0, -232], [22, -204], [20, -146]],
    [[-36, -146], [-52, -184], [-36, -198], [-18, -186], [-8, -146]], [[36, -146], [54, -186], [38, -200], [18, -186], [8, -146]], ...SPIRES.map(([x, y, w, h, l]) => { const R = (a, b) => [x + a - b * l, y + b]; return [R(-w, 4), R(-w - 2, -h * 0.74), R(0, -h - 3), R(w + 2, -h * 0.74), R(w, 4)]; })];
  return scaled({ name: 'Crystal Volcano', mat: 'gemrock', hp: 24, W: 262, H: 230, ko: 'pie', pieN: 9, ring: true, hull: hull(...pts), loot: ['gem'],
    parts: [{ id: 'mouth', sh: mouth }, sp(0, 0.18), sp(1, 0.3), { id: 'body', sh: B }, sp(2, 0.42), sp(3, 0.54), sp(4, 0.64), sp(5, 0.74), sp(6, 0.84), sp(7, 0.92), { id: 'peak', sh: peak, launch: true, launchV: 980 }] }, 0.9);
}

// (tiers 1-4: the model without its shapes, as the jar's: only tier 0 is ever opened)
const one = (f) => { const bare = () => { const m = f(); m.parts = []; return m; }; return [f, bare, bare, bare, bare]; };
const GEMS = ['#f0e0ff', '#c79bff', '#8f4df2'], CAV = ['#1a0838', '#4a1a8c'];
CM.register('gemhandful', one(handful));
CM.register('gempouch', one(pouch));
CM.register('gembag', one(bag));
CM.register('gemtreasure', one(treasure));
CM.register('gemvault', one(vault));
CM.register('gemmountain', one(mountain), {
  mat: {
    china: { soft: 0, lean: 2, sag: 1, dentK: 0.8, dentShade: 0.05, holeFrom: 0.3, holeP: 0.5, holeR: [13, 18], jag: 'shard', edge: '#ffffff', edgeW: 6, crack: 'china', chips: ['#ffffff', '#ffc2dc', '#ff8dbd', '#ffe6f2'], deb: 'chip', deb2: 'gem', dust: '#fff0f6', mass: 1, sfx: { m: 'jar', p: 1.18, x: ['clink'] }, rest: 0.26, spark: '#ffffff', cav: CAV, glow: '#d9a6ff' },
    leather: { soft: 2.2, lean: 8, sag: 6, dentK: 6, dentShade: 0.24, holeFrom: 0.3, holeP: 0.55, holeR: [13, 19], jag: 'ragged', edge: '#ffdcae', edgeW: 6, crack: 'crease', chips: ['#e08a48', '#ffb878', '#c8682c', '#ffd23a'], deb: 'shred', deb2: 'gem', dust: '#f6d8b4', mass: 0.8, sfx: { m: 'velvet', p: 1.15, x: ['clink'] }, rest: 0.14, cav: CAV, glow: '#d9a6ff' },
    burlap: { soft: 1.8, lean: 7, sag: 6, dentK: 7, dentShade: 0.26, holeFrom: 0.25, holeP: 0.6, holeR: [15, 21], jag: 'tear', edge: '#fff4d4', edgeW: 6, crack: 'rip', chips: ['#ffe6b4', '#d8a868', '#c8a06a', '#ff7a8a'], deb: 'shred', deb2: 'gem', dust: '#f2e2c6', mass: 1.1, sfx: { m: 'velvet', p: 0.9, x: ['clink'] }, rest: 0.12, cav: CAV, glow: '#d9a6ff' },
    chestwood: { soft: 0.2, lean: 4, sag: 3, dentK: 4, dentShade: 0.26, holeFrom: 0.25, holeP: 0.55, holeR: [14, 20], jag: 'splinter', edge: '#ffcf9a', edgeW: 6, crack: 'split', chips: ['#a04c22', '#8a3c1c', '#d8803e', '#ffc42a'], deb: 'splinter', deb2: 'gem', dust: '#ebd6b6', mass: 1.4, sfx: { m: 'hardwood', p: 1, x: ['goldx'] }, rest: 0.28, spark: '#fff2a8', cav: CAV, glow: '#d9a6ff' },
    safegold: { soft: 0, lean: 3, sag: 1, dentK: 2, dentShade: 0.45, holeFrom: 0.45, holeP: 0.45, holeR: [13, 18], jag: 'petal', edge: '#fff6c0', edgeW: 6, crack: 'scratch', chips: ['#ffd23a', '#fff0a0', '#e0920c', '#a85c04'], deb: 'bolt', deb2: 'gem', dust: '#fff0c8', mass: 2.1, sfx: { m: 'steel', p: 1, x: ['vault'] }, rest: 0.32, spark: '#fff2a8', cav: CAV, glow: '#d9a6ff' },
    gemrock: { soft: 0, lean: 2, sag: 1, dentK: 1.6, dentShade: 0.1, holeFrom: 0.3, holeP: 0.4, holeR: [15, 21], jag: 'shard', edge: '#ffe0ff', edgeW: 6, crack: 'magma', chips: GEMS.concat(['#38ccff', '#ff54c4', '#4ae8a8']), deb: 'gem', deb2: 'gem', dust: '#ecdcff', mass: 2, sfx: { m: 'crystal', p: 0.72, x: ['chime', 'fire'] }, rest: 0.3, spark: '#ffd6f8', cav: ['#ff54c4', '#5e18cc'], glow: '#ff9aec' },
  },
  // (no glow on them: a glow is a blur filter)
  crack: { china: [['rgba(110,20,64,0.75)', 2.4, 0, 0], ['rgba(255,255,255,0.9)', 1.1, 1.2, 1.2]], magma: [['rgba(255,90,210,0.7)', 5, 0, 0], ['#ffffff', 1.8, 0, 0]] },
});
}
(function go() { if (window.ChestModels && window.ChestModels.H) run(); else setTimeout(go, 30); })();
})();
