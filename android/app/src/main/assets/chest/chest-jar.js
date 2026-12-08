// The gem jar for ChestModels (2026-12-08, the user: "when we choose to break the gems jar i want there to be same as the
// chest vault to be a gems vault ... and also the mini game that we did for smashing the chest only that here it will be
// smashing a glass container"): the Shop's gem jar (Unity Screens/Shop/ShopDeals.cs JarArt, its 89 x 113.5 box) at 1.6x
// in the chest's units, its foot's middle at 0, 0: the gold screw lid with its ridges (it flies off at the knock-out), the
// glass lip, the jar's shoulders and round body in a purple ring, the gems packed inside (the Shop's 6 rows of 4, the same
// rolls), the glass's tint, shines and white rim.
// Parts: 'back' (the ring and the glass behind), 'gems' (they don't go with the shards: Unity's engine spills them as the
// loot, ChestEngine.SpillPart), 'glass' (the front's tint and shine), 'lip', 'lid'. Its material, 'jarglass': no dents to
// speak of, no holes punched, star cracks ('star': straight arms and rings, drawn white over a blue-grey line), glass
// shards and glints flying, its own sound ('jar' in Audio/ChestSounds.cs). The jar has one size: the five tiers are the
// jar (the engine asks for one by rarity; a jar is never upgraded, and opens as tier 0: 1-4 are left without the gems).
// Only Unity draws it (tools/unity/export-chest-models.mjs -> Resources/Chests/models.json, group 'jar'); host.html,
// vault-room.mjs and the Shop's chest pictures list their own groups and don't load this file.
(function () {
'use strict';
function run() {
const CM = window.ChestModels, H = CM.H;
const { parse, poly, line, rect, ell, lg, sh, st, cvx } = H;
const K = 1.6, X = (x) => +((x - 44.5) * K).toFixed(2), Y = (y) => +((y - 111) * K).toFixed(2), J = (x, y) => [X(x), Y(y)];
const P = (x, y) => `${X(x)} ${Y(y)}`;
const INK = '#45189a';

// the jar's outline (JarArt's `body`): the neck (19..70) out to the shoulders and down to the round bottom
const BODY = parse(`M${P(19, 19)} C${P(19, 31)} ${P(2, 27)} ${P(2, 46)} L${P(2, 96)} Q${P(2, 111)} ${P(17, 111)} L${P(72, 111)} Q${P(87, 111)} ${P(87, 96)} L${P(87, 46)} C${P(87, 27)} ${P(70, 31)} ${P(70, 19)} Z`);

// JarArt's JAR_GEMS: 6 rows of 4 (bottom row first), staggered, each a little turned (the same generator, seed 7)
function jarGems() {
  let seed = 7;
  const rnd = () => { seed = (Math.imul(seed, 1664525) + 1013904223) >>> 0; return (seed >>> 8) / 16777216; };
  const rows = [];
  for (let row = 0; row < 6; row++) {
    const y = 96 - row * 13.5, x0 = row % 2 === 0 ? 15 : 24.5, cells = [];
    for (let c = 0; c < 4; c++) cells.push({ x: x0 + c * 19 + (rnd() - 0.5) * 4, y: y + (rnd() - 0.5) * 3, size: 25 + rnd() * 5, rot: (rnd() - 0.5) * 50, i: row * 4 + c });
    rows.push(cells);
  }
  return rows;
}

// one crystal squishy (the Shop's gem pictures are crystal pals: a round body, ears on some, two eyes, white facets):
// its pieces' paths, added to the row's
const COLS = [['#dfeaff', '#a9c8ff', '#5a3ad8'], ['#efe4ff', '#c9a8ff', '#6a22d6'], ['#e2f7ff', '#9fdcff', '#3a5ad0']];
function gem(g, out) {
  const cx = X(g.x), cy = Y(g.y), r = g.size * K * 0.4, a = (g.rot * Math.PI) / 180, kind = g.i % 3;
  const R = (dx, dy) => [+(cx + dx * Math.cos(a) - dy * Math.sin(a)).toFixed(2), +(cy + dx * Math.sin(a) + dy * Math.cos(a)).toFixed(2)];
  const col = out.col[g.i % 2 === 0 ? 0 : 1];
  if (kind === 1) {
    // cat ears
    col.ears.push(...poly([R(-r * 0.78, -r * 0.35), R(-r * 0.62, -r * 1.12), R(-r * 0.12, -r * 0.78)]), ...poly([R(r * 0.78, -r * 0.35), R(r * 0.62, -r * 1.12), R(r * 0.12, -r * 0.78)]));
  } else if (kind === 2) {
    // round ears
    const [lx, ly] = R(-r * 0.66, -r * 0.7), [rx, ry] = R(r * 0.66, -r * 0.7);
    col.ears.push(...ell(lx, ly, r * 0.34), ...ell(rx, ry, r * 0.34));
  }
  col.body.push(...ell(cx, cy, r, r * 0.92));
  // the facets: from a point over the middle out to the edge, white
  const [fx, fy] = R(r * 0.08, -r * 0.18);
  for (const t of [-2.5, -1.2, 0.3, 1.6, 2.6]) { const e = R(Math.cos(t) * r * 0.92, Math.sin(t) * r * 0.85); out.facets.push(...line([[fx, fy], e])); }
  const [hx, hy] = R(-r * 0.4, -r * 0.42);
  out.shine.push(...ell(hx, hy, r * 0.26, r * 0.16));
  for (const s of [-1, 1]) { const [ex, ey] = R(s * r * 0.3, r * 0.08); out.eyes.push(...ell(ex, ey, r * 0.1, r * 0.13)); }
}

function gems() {
  const out = [];
  // the glow behind the pile (JarArt: from the pile's top down, deepening purple)
  out.push(sh(BODY, lg(0, Y(24), 0, 0, 'rgba(185,164,255,0)', 'rgba(165,138,255,0.3)', 'rgba(106,34,214,0.55)')));
  for (const row of jarGems()) {
    const o = { col: [{ ears: [], body: [] }, { ears: [], body: [] }], facets: [], shine: [], eyes: [] };
    for (const g of row) gem(g, o);
    const y0 = Math.min(...row.map((g) => Y(g.y) - g.size * K * 0.45)), y1 = Math.max(...row.map((g) => Y(g.y) + g.size * K * 0.45));
    o.col.forEach((c, i) => {
      const [hi, mid, lo] = COLS[i];
      const fill = lg(0, y0, 0, y1, hi, mid, lo);
      if (c.ears.length) out.push(sh(c.ears, fill, { s: INK, w: 1.8, clip: BODY }));
      if (c.body.length) out.push(sh(c.body, fill, { s: INK, w: 1.8, clip: BODY }));
    });
    out.push(st(o.facets, 'rgba(255,255,255,0.55)', 1.1, { clip: BODY }));
    out.push(sh(o.shine, 'rgba(255,255,255,0.9)', { clip: BODY }));
    out.push(sh(o.eyes, '#2a0f5a', { clip: BODY }));
  }
  return out;
}

function gemJar(empty) {
  // the purple ring round it and the glass behind the gems
  const back = [
    sh(BODY, INK, { s: INK, w: 9.6 }),
    sh(BODY, lg(X(2), 0, X(87), 0, '#d9ecff', '#f4fbff', '#c7dcff')),
  ];
  // the glass in front: a pale tint, a long shine down the left, a dot under it, a short one on the right, the shoulder's
  // glint, the base's thick glass, the white rim
  const glass = [
    sh(BODY, 'rgba(225,242,255,0.16)'),
    sh(rect(X(9), Y(44), 7 * K, 50 * K, 3.5 * K), 'rgba(255,255,255,0.7)'),
    sh(rect(X(10), Y(98), 5 * K, 5 * K, 2.5 * K), 'rgba(255,255,255,0.6)'),
    sh(rect(X(76), Y(52), 4 * K, 30 * K, 2 * K), 'rgba(255,255,255,0.45)'),
    st(parse(`M${P(13, 37)} C${P(16, 31)} ${P(21, 29)} ${P(26, 28)}`), 'rgba(255,255,255,0.8)', 3.5 * K),
    st(parse(`M${P(14, 107)} Q${P(44.5, 112)} ${P(75, 107)}`), 'rgba(255,255,255,0.45)', 2.2 * K),
    st(BODY, '#ffffff', 2.5 * K),
  ];
  const lip = [
    sh(rect(X(16), Y(14), 57 * K, 9 * K, 3 * K), '#e8f4ff', { s: INK, w: 2.5 * K }),
    sh(rect(X(19), Y(17), 51 * K, 2.5 * K, 1.25 * K), 'rgba(255,255,255,0.9)'),
  ];
  const lid = [sh(rect(X(12), Y(0), 65 * K, 17 * K, 6 * K), lg(0, Y(0), 0, Y(17), '#fff3b0', '#ffc933', '#f08c00'), { s: '#a04a00', w: 2.5 * K })];
  for (let rx = 19; rx <= 70; rx += 5.5) lid.push(st(line([J(rx, 5), J(rx, 13)]), 'rgba(160,74,0,0.45)', 1.6 * K));
  lid.push(sh(rect(X(17), Y(3), 55 * K, 3 * K, 1.5 * K), 'rgba(255,255,255,0.65)'));
  // the silhouette (its ring's width out)
  const out = 4.8, pts = [[2 - out / K, 46], [2 - out / K, 96], [6, 107], [17, 111 + out / K], [72, 111 + out / K], [83, 107], [87 + out / K, 96], [87 + out / K, 46], [81, 33], [70, 24], [19, 24], [8, 33], [12, 0], [77, 0], [12, 17], [77, 17]].map(([x, y]) => J(x, y));
  return {
    name: 'Gem Jar', mat: 'jarglass', hp: 16, W: X(87 + out / K) - X(2 - out / K), H: -Y(0), ko: 'pie', pieN: 7, ring: true,
    hull: cvx(pts),
    parts: [{ id: 'back', sh: back }, { id: 'gems', sh: empty ? [] : gems() }, { id: 'glass', sh: glass }, { id: 'lip', sh: lip }, { id: 'lid', sh: lid, launch: true, launchV: 560 }],
    loot: ['gem'],
  };
}

// (tiers 1-4: the jar without its gems, kept small: models.json is parsed whole when a chest opens)
const bare = () => gemJar(true);
CM.register('jar', [() => gemJar(false), bare, bare, bare, bare], {
  mat: {
    jarglass: {
      soft: 0, lean: 1.5, sag: 1, dentK: 0.8, dentShade: 0.04, holeFrom: 2, holeP: 0, holeR: [14, 20], jag: 'shard', edge: '#ffffff', edgeW: 4, crack: 'star',
      chips: ['#ffffff', '#eef7ff', '#d6eaff', '#e4dcff', '#c4b0ff'], deb: 'glass', deb2: 'gem', dust: '#f1ecff', mass: 1.3,
      sfx: { m: 'jar', p: 1, x: ['clink'] }, rest: 0.26, spark: '#ffffff', cav: ['#1a0838', '#3a1468'], glow: '#c9a8ff',
    },
  },
  // the star crack: a blue-grey line under, the white crack over it (no glow: a glow is a blur filter)
  crack: { star: [['rgba(58,70,130,0.45)', 2.4, 0.7, 0.9], ['rgba(255,255,255,0.95)', 1.25, 0, 0]] },
});
}
(function go() { if (window.ChestModels && window.ChestModels.H) run(); else setTimeout(go, 30); })();
})();
