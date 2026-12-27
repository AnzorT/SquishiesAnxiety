// The Coins tab's three packs as things to smash, for ChestModels (2026-12-27, the user: "I wanna do the same for coins", "they
// also need gold vault or something"): as the gem packs (chest-gems.js), smashed in the treasury (Resources/Chests/vault/
// coins.jpg) after a swap, their coins bursting out (Unity ChestSmashView.StartPack):
//   coinpot     the pot at the rainbow's end, glazed green, its gold lid shut; its handles snap off
//   coinbarrel  the pirate ship's barrel, full to the lid; its hoops and its tap break away
//   coinvault   the card's gold vault, its red door open, the coins pouring out; its corner plates break off, then the door flies
// Front on, ink outline, light from the left, the foot's middle at 0, 0. Each has the one size, as chest-gems.js's.
// Only Unity draws them (tools/unity/export-chest-models.mjs -> Resources/Chests/models.json).
(function () {
'use strict';
function run() {
const CM = window.ChestModels, H = CM.H;
const { parse, poly, line, rect, ell, lg, rg, sh, st, cvx, mapD } = H;
const gold = (x0, y0, x1, y1) => lg(x0, y0, x1, y1, '#fff6b0', '#ffc42a', '#c06a0c');
const hull = (...pieces) => [].concat(...pieces.map((p) => cvx(p)));
const round = (x, y, a, b) => Array.from({ length: 24 }, (_, i) => [x + a * Math.cos(i * 0.2618), y + b * Math.sin(i * 0.2618)]);
const disc = (x, y, r) => poly(Array.from({ length: 28 }, (_, i) => [x + r * Math.cos(i * 0.2244), y + r * Math.sin(i * 0.2244)]));
const paw = (x, y, k, c) => [ell(x, y + 3 * k, 5 * k, 4 * k), ell(x - 5.4 * k, y - 2.4 * k, 2 * k), ell(x - 2 * k, y - 5 * k, 2.2 * k), ell(x + 2 * k, y - 5 * k, 2.2 * k), ell(x + 5.4 * k, y - 2.4 * k, 2 * k)].map((d) => sh(d, c));
// a gold coin with a paw on it
const coin = (x, y, r, ink) => [sh(disc(x, y, r), rg(x - r * 0.35, y - r * 0.4, r * 1.5, '#fffbd8', '#ffcf3a', '#d8820a'), { s: ink, w: Math.max(2.6, r * 0.17) }), st(disc(x, y, r * 0.76), 'rgba(168,92,4,0.75)', Math.max(1.4, r * 0.08)), ...paw(x, y, r * 0.085, '#b06a08')];
// (drawn at the size it's easiest to, then to the size that stands under the HP plate: chest-gems.js's)
const scaled = (m, k) => {
  const f = (x, y) => [x * k, y * k], q = (l) => H.onP(l, f).map((s) => Object.assign(s, s.w ? { w: s.w * (0.4 + 0.6 * k) } : {}));
  m.parts.forEach((p) => { p.sh = q(p.sh); if (p.scar) p.scar = q(p.scar); if (p.hang) p.hang = f(...p.hang); });
  m.hull = mapD(m.hull, f); m.W *= k; m.H *= k; return m;
};
const rivet = (x, y, r, ink) => sh(disc(x, y, r), rg(x - r * 0.3, y - r * 0.3, r * 1.5, '#ffffff', '#ffd83a', '#a85c04'), { s: ink, w: Math.max(1.6, r * 0.36) });

/* ---------- Pot: the pot at the rainbow's end ---------- */
function pot() {
  const ink = '#06301e';
  const bodyD = parse('M-72 -124 C-112 -112 -124 -78 -116 -48 C-108 -18 -78 -4 -46 -2 L46 -2 C78 -4 108 -18 116 -48 C124 -78 112 -112 72 -124 Z');
  const foot = (s) => sh(parse(`M${s * 74} -16 Q${s * 80} 2 ${s * 62} 3 L${s * 42} 3 Q${s * 34} 2 ${s * 34} -10 Z`), '#0f7a4c', { s: ink, w: 4.4 });
  const B = [
    foot(-1), foot(1),
    sh(bodyD, rg(-42, -88, 168, [0, '#c8ffdc'], [0.22, '#4ae8a0'], [0.6, '#16b070'], [1, '#07603e']), { s: ink, w: 5.4 }),
    sh(bodyD, lg(0, -60, 0, 0, 'rgba(2,48,32,0)', 'rgba(2,48,32,0.42)')),
    // the gold band round its belly, the coin on it
    sh(parse('M-119 -78 Q0 -50 119 -78 L117 -50 Q0 -22 -117 -50 Z'), lg(-119, 0, 119, 0, '#e8a01c', '#fff3a8', '#ffc62a', '#b86a08'), { s: ink, w: 4.2 }),
    st(parse('M-113 -72 Q0 -44 113 -72'), 'rgba(255,255,255,0.75)', 3),
    ...[-92, -64, 64, 92].map((x) => rivet(x, -64 + 14 * (1 - (x / 119) * (x / 119)), 6, ink)),
    ...coin(0, -51, 27, ink),
    // the glaze's shine
    st(parse('M-100 -84 Q-94 -106 -70 -114'), 'rgba(255,255,255,0.92)', 9), sh(ell(-104, -68, 1, 1), 'rgba(255,255,255,0)'),
  ];
  // the rim it's shut into
  const rim = [sh(rect(-88, -140, 176, 24, 12), lg(-88, 0, 88, 0, '#1aa86a', '#a8ffd0', '#22c080', '#0a6a44'), { s: ink, w: 4.8 }), st(line([[-74, -133], [40, -133]]), 'rgba(255,255,255,0.8)', 3.6)];
  // the handles: rings of gold at its sides
  const ring = (s) => { const d = parse(`M${s * 104} -104 C${s * 148} -112 ${s * 150} -58 ${s * 114} -66`); return [st(d, ink, 19), st(d, '#ffc42a', 10.5), st(parse(`M${s * 112} -102 C${s * 136} -104 ${s * 138} -82 ${s * 132} -76`), 'rgba(255,255,255,0.75)', 3), rivet(s * 104, -103, 7.5, ink), rivet(s * 113, -66, 7.5, ink)]; };
  const stub = (s) => [sh(disc(s * 104, -103, 6), ink), sh(disc(s * 113, -66, 6), ink)];
  // the lid: a gold dome, a coin standing on it for its knob
  const lid = [
    ...coin(0, -188, 22, ink),
    sh(parse('M-82 -138 C-78 -176 -40 -184 0 -184 C40 -184 78 -176 82 -138 Z'), lg(-70, -184, 60, -138, '#fff8c0', '#ffd23a', '#d8860a'), { s: ink, w: 4.8 }),
    st(parse('M-64 -148 Q-58 -168 -30 -174'), 'rgba(255,255,255,0.92)', 7), st(parse('M-70 -143 L70 -143'), 'rgba(168,92,4,0.55)', 3.4),
  ];
  const pts = [round(0, -64, 119, 62), [[-92, -116], [-92, -140], [-80, -166], [-40, -186], [40, -186], [80, -166], [92, -140], [92, -116]], round(0, -188, 24, 24), [[-78, -20], [78, -20], [72, 6], [-72, 6]],
    ...[-1, 1].map((s) => [[s * 100, -112], [s * 134, -108], [s * 146, -84], [s * 132, -58], [s * 104, -58]])];
  return scaled({ name: 'Pot of Gold', mat: 'glaze', hp: 8, W: 250, H: 206, ko: 'pie', pieN: 8, ring: true, hull: hull(...pts), loot: ['coin'],
    parts: [{ id: 'hl', sh: ring(-1), tear: 0.42, scar: stub(-1) }, { id: 'hr', sh: ring(1), tear: 0.76, scar: stub(1) }, { id: 'body', sh: B }, { id: 'lid', sh: lid, launch: true, launchV: 760 }, { id: 'rim', sh: rim }] }, .8);
}

/* ---------- Barrel: the pirate ship's, full to the lid ---------- */
function barrel() {
  const ink = '#2a1006', side = (s, y) => s * (76 + 24 * (1 - Math.pow((y + 92) / 92, 2)));   // its bulge at y (0 the foot, -184 the top)
  const edge = (s, up) => { const o = []; for (let i = 0; i <= 12; i++) o.push([side(s, -184 * (i / 12)), -184 * (i / 12)]); return up ? o : o.reverse(); };
  const body = poly([...edge(-1, 1), ...edge(1, 0)]), wood = ['#ffc27a', '#e8964a', '#d07c34', '#f0a458', '#c46e2c', '#9a4e1c'];
  const B = [sh(body, '#c8742e', { s: ink, w: 5.4 })];
  // its staves: each a strip between two curves, lit from the left
  const N = 6, at = (k, y) => { const t = -1 + (2 * k) / N, q = Math.sin(t * 1.35) / Math.sin(1.35); return side(1, y) * q; };
  for (let k = 0; k < N; k++) {
    const a = [], b = []; for (let i = 0; i <= 8; i++) { const y = -184 * (i / 8); a.push([at(k, y), y]); b.unshift([at(k + 1, y), y]); }
    B.push(sh(poly([...a, ...b]), wood[k]));
    if (k) B.push(st(line(a), 'rgba(58,20,4,0.75)', 3));
  }
  for (const [x, y, l] of [[-62, -148, 30], [-36, -34, 26], [8, -150, 26], [38, -30, 24], [-10, -22, 16], [66, -120, 22]]) B.push(st(line([[x, y], [x + 1, y + l]]), 'rgba(90,34,8,0.45)', 2.6));
  B.push(sh(body, lg(-100, 0, 100, 0, [0, 'rgba(255,236,190,0.3)'], [0.3, 'rgba(255,236,190,0)'], [0.65, 'rgba(50,14,0,0)'], [1, 'rgba(50,14,0,0.42)'])), st(poly([...edge(-1, 1), ...edge(1, 0)]), ink, 5.4));
  B.push(st(parse('M-84 -128 Q-92 -100 -88 -66'), 'rgba(255,248,220,0.7)', 6));
  // the plate on its belly: a coin as big as it holds
  const plate = [...coin(0, -94, 37, ink), st(parse('M-24 -106 Q-18 -120 -4 -123'), 'rgba(255,255,255,0.95)', 5)];
  // a hoop at height y: bent round the bulge, riveted
  const hoop = (y, h) => { const a = side(1, y), b = side(1, y - h), q = 13; return [sh(parse(`M${-a - 3} ${y} Q0 ${y + q * 2} ${a + 3} ${y} L${b + 3} ${y - h} Q0 ${y - h + q * 2} ${-b - 3} ${y - h} Z`), lg(-a, 0, a, 0, '#e8a01c', '#fff3a8', '#ffc42a', '#a85c04'), { s: ink, w: 4.2 }), st(parse(`M${-b + 4} ${y - h + 5} Q0 ${y - h + q * 2 + 4} ${b - 6} ${y - h + 5}`), 'rgba(255,255,255,0.7)', 2.8), ...[-0.62, 0.62].map((t) => rivet(a * t, y - h / 2 + q * (1 - t * t), 4.6, ink))]; };
  // the lid, seen a little from above: its boards, its rope handle
  const lid = [
    sh(ell(0, -186, 80, 19), lg(-80, 0, 80, 0, '#c4702c', '#e8964a', '#9a4e1c'), { s: ink, w: 5 }), sh(ell(0, -188, 66, 13.5), lg(0, -202, 0, -174, '#ffd090', '#d8843a'), { s: ink, w: 3.4 }),
    st(line([[-22, -200], [-26, -176]]), 'rgba(58,20,4,0.7)', 2.8), st(line([[22, -200], [26, -176]]), 'rgba(58,20,4,0.7)', 2.8),
    st(parse('M-26 -190 C-26 -213 26 -213 26 -190'), ink, 14), st(parse('M-26 -190 C-26 -213 26 -213 26 -190'), '#f0d8a0', 8), ...[-0.7, -0.2, 0.3, 0.8].map((t) => st(line([[24 * t - 3, -209 + 12 * t * t], [24 * t + 3, -203 + 12 * t * t]]), 'rgba(122,78,42,0.8)', 2.4)),
  ];
  // its tap, a drip of gold under it
  const tap = [st(line([[40, -44], [70, -44]]), ink, 17), st(line([[40, -44], [70, -44]]), '#ffc42a', 9), sh(parse('M62 -52 L80 -52 L80 -26 L66 -26 L66 -38 Z'), gold(62, -52, 80, -26), { s: ink, w: 3.6 }), st(line([[56, -50], [56, -66]]), ink, 9), st(line([[46, -66], [66, -66]]), ink, 13), st(line([[46, -66], [66, -66]]), '#ff5a4a', 7)];
  const pts = [[...edge(-1, 1).map(([x, y]) => [x - 5, y]), ...edge(1, 0).map(([x, y]) => [x + 5, y])], round(0, -188, 82, 20), [[-32, -190], [-24, -212], [24, -212], [32, -190]]];
  return scaled({ name: 'Pirate Barrel', mat: 'barrel', hp: 14, W: 206, H: 210, ko: 'pie', pieN: 8, hull: hull(...pts), loot: ['coin'],
    parts: [{ id: 'body', sh: B }, { id: 'hoopA', sh: hoop(-138, 20), tear: 0.4 }, { id: 'tap', sh: tap, tear: 0.6, scar: [sh(disc(44, -44, 8), ink)] }, { id: 'hoopB', sh: hoop(-18, 20), tear: 0.82 }, { id: 'plate', sh: plate }, { id: 'lid', sh: lid, launch: true, launchV: 720 }] }, .8);
}

/* ---------- Vault: the +25 % card's own (tools/shop-cards/bake.cjs M.vault; the user, 2026-12-27: "change the gold vault to the gold vault in the +25% image"): a wall of gold plates, the great riveted ring, its red door thrown open at the side, the hill of coins pouring out (one picture, `gems`: SpillPart, gone at the burst as they fly out). Its four corner plates break off, then the door flies ---------- */
function vault() {
  const ink = '#4a1f02', q = 1.7, X = (x) => (x - 90) * q - 15, Y = (y) => (y - 142) * q, CX = X(84), CY = Y(74);   // (the card's places)
  const at = (a, r) => [CX + r * Math.cos(a), CY + r * Math.sin(a)], G = (x0, y0, x1, y1) => lg(x0, y0, x1, y1, '#fff6bc', '#ffd23a', '#d8860a', '#8a4a04');
  // the wall: 4 x 3 plates, riveted; the corners are parts of their own
  const L = X(17), T = Y(9), pw = 59.5, ph = 74, cols = 4, rows = 3;
  const plate = (c, r) => { const x = L + c * pw, y = T + r * ph; return [
    sh(rect(x + 1.5, y + 1.5, pw - 3, ph - 3, 6), lg(x, y, x + pw * 0.4, y + ph, '#ffd766', '#d8961f', '#96560c'), { s: ink, w: 3.4 }),
    st(line([[x + 8, y + ph - 13], [x + 8, y + 9], [x + pw - 12, y + 9]]), 'rgba(255,246,192,0.75)', 3),
    ...[[11, 12], [pw - 11, 12], [11, ph - 12], [pw - 11, ph - 12]].map(([i, j]) => sh(disc(x + i, y + j, 3.4), '#fffbe0', { s: ink, w: 1.8 })) ]; };
  const scar = (c, r) => [sh(rect(L + c * pw + 3, T + r * ph + 3, pw - 6, ph - 6, 5), lg(0, T + r * ph, 0, T + (r + 1) * ph, '#5a0a1e', '#8a1230'), { s: ink, w: 2.6 })];
  const corner = (c, r) => c % (cols - 1) === 0 && r % (rows - 1) === 0;
  const B = [sh(rect(L - 5, T - 5, cols * pw + 10, rows * ph + 5, 12), '#6a2a04', { s: ink, w: 5.4 })];
  for (let r = 0; r < rows; r++) for (let c = 0; c < cols; c++) if (!corner(c, r)) B.push(...plate(c, r));
  // the ring, the light in it
  const R = 58 * q, R1 = 47 * q, hole = disc(CX, CY, R1 - 1), ring = [
    sh(disc(CX, CY, R), G(CX - 72, CY - 72, CX + 72, CY + 72), { s: ink, w: 4.2 }),
    st(line(Array.from({ length: 9 }, (_, i) => at(3.35 + i * 0.15, R - 5.5))), 'rgba(255,255,255,0.9)', 3.6),
    sh(disc(CX, CY, R1), rg(CX, CY, R1, '#fffbe0', '#ffc62a', '#b0480a'), { s: ink, w: 3.6 }),
    ...Array.from({ length: 16 }, (_, i) => { const a = (i / 16) * 6.2832; return sh(poly([[CX, CY], at(a - 0.09, R1), at(a + 0.09, R1)]), 'rgba(255,251,224,0.5)', { clip: hole }); }),
    ...Array.from({ length: 16 }, (_, i) => sh(disc(...at((i / 16) * 6.2832 + 0.2, 52.5 * q), 4), '#fffbe0', { s: ink, w: 1.7 })),
  ];
  // the door, open: its thick gold edge, its red face, the wheel
  const DX = X(163), e = (x, rx, ry) => ell(X(x), CY, rx * q, ry * q), spoke = (k) => { const a = -1.5708 + k * 1.2566; return line([[DX + 1.5, CY], [DX + 1.5 + 9.5 * q * Math.cos(a), CY + 27 * q * Math.sin(a)]]); }, five = [0, 1, 2, 3, 4];
  const gx = lg(X(139), 0, X(178), 0, '#fff6b0', '#ffc42a', '#c06a0c');
  const door = [
    ...[50, 90].map((y) => sh(rect(X(136), Y(y), 15 * q, 9 * q, 3), gx, { s: ink, w: 3 })),
    sh(e(156, 17, 55), gx, { s: ink, w: 4.8 }), sh(e(162, 16, 54), gx, { s: ink, w: 4 }),
    sh(e(163, 12.5, 46), lg(X(151), CY - 78, X(175), CY + 78, '#ff8a7a', '#e8243c', '#8a0a2a'), { s: ink, w: 3.6 }),
    st(parse(`M${X(155)} ${CY - 24 * q} Q${X(157)} ${CY - 37 * q} ${X(162)} ${CY - 41 * q}`), 'rgba(255,255,255,0.8)', 3.6),
    ...five.map((k) => st(spoke(k), ink, 9)), st(ell(DX + 1.5, CY, 6.6 * q, 19 * q), ink, 9.6), ...five.map((k) => st(spoke(k), '#ffd545', 4.8)), st(ell(DX + 1.5, CY, 6.6 * q, 19 * q), '#ffd545', 5.4),
    sh(ell(DX + 2, CY, 3.6 * q, 8 * q), '#fff0a0', { s: ink, w: 3 }),
  ];
  const k = 0.85, m = scaled({ name: 'Gold Vault', mat: 'vaultgold', hp: 20, W: 288, H: 226, ko: 'pie', pieN: 8, ring: true, hull: hull([[L - 7, T - 7], [L + cols * pw + 7, T - 7], [L + cols * pw + 7, 3], [L - 7, 3]], round(X(156), CY, 17 * q + 3, 55 * q + 3), round(X(162), CY, 16 * q + 3, 54 * q + 3), [[X(16), 6], [X(156), 6]]), loot: ['coin'],
    parts: [{ id: 'body', sh: B }, ...[[0, 0], [3, 2], [3, 0], [0, 2]].map(([c, r], i) => ({ id: 'p' + c + r, sh: plate(c, r), tear: +(0.22 + i * 0.2).toFixed(2), scar: scar(c, r) })),
      { id: 'ring', sh: ring }, { id: 'door', sh: door, launch: true, launchV: 700 }, { id: 'gems', sh: [] }] }, k);
  // (the coins' picture: 168 x 168 of the card's units round (84, 84), bake.cjs vault-coins)
  m.parts[m.parts.length - 1].sh = [{ img: 'Chests/gemcard/vault-coins', x: X(84) * k, y: Y(84) * k, sz: 168 * q * k }];
  return m;
}

// (tiers 1-4: the model without its shapes, as chest-gems.js's: only tier 0 is ever opened)
const one = (f) => { const bare = () => { const m = f(); m.parts = []; return m; }; return [f, bare, bare, bare, bare]; };
const CAV = ['#ffe88a', '#a8480a'];   // (what shows through a hole: the light of the coins)
CM.register('coinpot', one(pot));
CM.register('coinbarrel', one(barrel));
CM.register('coinvault', one(vault), {
  mat: {
    glaze: { soft: 0, lean: 2, sag: 1, dentK: 0.8, dentShade: 0.05, holeFrom: 0.3, holeP: 0.5, holeR: [13, 18], jag: 'shard', edge: '#eafff4', edgeW: 6, crack: 'glaze', chips: ['#4ae8a0', '#16b070', '#c8ffdc', '#ffc42a'], deb: 'chip', deb2: 'gem', dust: '#e6fff0', mass: 1.2, sfx: { m: 'jar', p: 0.92, x: ['clink'] }, rest: 0.26, spark: '#fff2a8', cav: CAV, glow: '#ffe27a' },
    barrel: { soft: 0.2, lean: 4, sag: 3, dentK: 4, dentShade: 0.26, holeFrom: 0.25, holeP: 0.55, holeR: [14, 20], jag: 'splinter', edge: '#ffdca8', edgeW: 6, crack: 'split', chips: ['#e8964a', '#c46e2c', '#ffc27a', '#ffc42a'], deb: 'splinter', deb2: 'gem', dust: '#ebd6b6', mass: 1.4, sfx: { m: 'hardwood', p: 0.92, x: ['goldx'] }, rest: 0.28, spark: '#fff2a8', cav: CAV, glow: '#ffe27a' },
    vaultgold: { soft: 0, lean: 3, sag: 1, dentK: 2, dentShade: 0.12, holeFrom: 2, holeP: 0, holeR: [13, 18], jag: 'petal', edge: '#fff6c0', edgeW: 6, crack: 'scratch', chips: ['#ffd23a', '#fff0a0', '#e0920c', '#e8243c'], deb: 'chip', deb2: 'gem', dust: '#fff0c8', mass: 2.1, sfx: { m: 'steel', p: 0.95, x: ['vault'] }, rest: 0.32, spark: '#fff2a8', cav: CAV, glow: '#ffe27a' },
  },
  crack: { glaze: [['rgba(2,48,32,0.75)', 2.4, 0, 0], ['rgba(255,255,255,0.9)', 1.1, 1.2, 1.2]] },
});
}
(function go() { if (window.ChestModels && window.ChestModels.H) run(); else setTimeout(go, 30); })();
})();
