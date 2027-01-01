  // ===================== SNACK SHACK =====================
  const SK = { bun0: '#ffd08a', bun1: '#e39a3e', bun2: '#b86d22', choc: '#6b3a22', chocD: '#46230f', red: '#e8402f', redD: '#b5261a', cream: '#fff6e4', must: '#ffc93a', mustD: '#d9921a', let0: '#a8e05a', let1: '#58a82e', cheese: '#ffbf2e', dough: '#eab56a', doughD: '#b97a35',
    pink: '#ff9ec4', pinkD: '#e8649a', sauce: '#5a2a18' };
  const SPR = ['#ff4f7b', '#ffd23a', '#4fc3ff', '#ffffff', '#9a6bff', '#ff8a2e'];
  const dimT = (st, c) => st.tier === 0 ? mix(c, '#a99a86', 0.45) : c;
  function snackState(st) {
    const P = st.P, t = st.tier, sn = st.season === 'snowy', ra = st.season === 'rainy', g = (dead, live) => mix(dead, live, st.v);
    P.grass = sn ? '#f3f8fb' : g('#8f9a72', ra ? '#7cc9a0' : '#9be8bd');
    P.sand = g('#c4a27a', ra ? '#d9a663' : '#eab56a');
    P.tr0 = sn ? '#ffffff' : g('#c9b4b4', '#ffd3e6'); P.tr1 = g('#957a80', '#f07fb2');
    P.wall0 = dimT(st, '#fff6e4'); P.wall1 = dimT(st, '#f7d9a4');
    P.trim = t >= 3 ? '#ffd66b' : dimT(st, '#fffaf1'); P.trimD = t >= 3 ? '#c9952a' : '#d9cbb4';
    P.shutter = dimT(st, SK.choc); P.door = dimT(st, SK.choc); P.roof0 = dimT(st, '#ff6a52'); P.roof1 = dimT(st, SK.redD);
    if (st.season === 'sunny') { P.sky0 = g(P.sky0, '#74cdf5'); P.sky1 = g(P.sky1, '#ffe6ee'); }
    return st;
  }
  const sprinkle = (x, y, a, c, s) => '<path d="M' + r1(x - 2.6 * s * Math.cos(a)) + ' ' + r1(y - 2.6 * s * Math.sin(a)) + ' L' + r1(x + 2.6 * s * Math.cos(a)) + ' ' + r1(y + 2.6 * s * Math.sin(a)) + '" stroke="' + c + '" stroke-width="' + r1(1.9 * s) + '" stroke-linecap="round"/>';
  // one popped corn, about 2r wide
  function pop(x, y, r, seed) { const a = rnd(seed, 1) * 6.28, L = [];
    for (let i = 0; i < 4; i++) L.push([x + Math.cos(a + i * 1.57) * r * 0.5, y + Math.sin(a + i * 1.57) * r * 0.46, r * (0.52 + rnd(seed, i + 2) * 0.14)]);
    return L.map(([X, Y, R]) => '<circle cx="' + r1(X) + '" cy="' + r1(Y) + '" r="' + r1(R + 0.9) + '" fill="#8a5a24"/>').join('') + L.map(([X, Y, R], i) => '<circle cx="' + r1(X) + '" cy="' + r1(Y) + '" r="' + r1(R) + '" fill="' + (i === 1 ? '#ffe9a8' : '#fffbea') + '"/>').join('')
      + '<circle cx="' + r1(x) + '" cy="' + r1(y + r * 0.12) + '" r="' + r1(r * 0.24) + '" fill="#f2b63c"/>'; }
  function donut(x, y, r, ice, seed, k) { k = k || 1; let g = '<g transform="translate(' + r1(x) + ' ' + r1(y) + ') scale(1 ' + k + ')"><circle r="' + r + '" fill="' + SK.dough + '" stroke="' + OL + '" stroke-width="1.2"/><circle r="' + r1(r * 0.84) + '" fill="' + ice + '"/>';
    for (let i = 0; i < 9; i++) { const a = i * 0.7 + rnd(seed, i), R = r * (0.52 + rnd(seed, i + 20) * 0.2); g += sprinkle(Math.cos(a) * R, Math.sin(a) * R, rnd(seed, i + 40) * 3, SPR[i % 6], r / 16); }
    return g + '<circle r="' + r1(r * 0.3) + '" fill="' + mix(SK.doughD, '#3a2010', 0.35) + '" stroke="' + OL + '" stroke-width="0.9"/></g>'; }
  function cookie(x, y, a, b, seed, edge) { let g = '<ellipse cx="' + r1(x) + '" cy="' + r1(y + b * 0.3) + '" rx="' + r1(a) + '" ry="' + r1(b) + '" fill="' + edge + '"/><ellipse cx="' + r1(x) + '" cy="' + r1(y) + '" rx="' + r1(a) + '" ry="' + r1(b) + '" fill="#f0c27c" stroke="' + edge + '" stroke-width="0.9"/>';
    [[-0.55, -0.1], [-0.15, 0.42], [0.1, -0.45], [0.48, 0.22], [0.68, -0.25], [-0.3, -0.55]].forEach(([u, w], i) => { g += '<ellipse cx="' + r1(x + a * (u + (rnd(seed, i) - 0.5) * 0.12)) + '" cy="' + r1(y + b * w) + '" rx="' + r1(a * 0.1) + '" ry="' + r1(b * 0.15) + '" fill="' + SK.choc + '"/>'; });
    return g; }

  // cotton candy on a striped stick
  const FLOSS = [['#ffd9ea', '#ffaed0', '#ef78ad'], ['#d6f1ff', '#a3dcfb', '#5fb4e6'], ['#fff1b8', '#ffdc78', '#eeae3a']];
  tree = function (x, y, s, st, seed, o) {
    const v = st.v, snow = st.season === 'snowy', k = SS(0.04, 0.8, v), C3 = FLOSS[(o && o.hue) != null ? o.hue : (seed % 5 === 0 || seed % 5 === 2) ? 1 : 0].map(c => mix('#a99c94', c, SS(0, 0.55, v)));
    let g = '<g transform="translate(' + r1(x) + ' ' + r1(y) + ') scale(' + s + ')"><ellipse cx="6" cy="1" rx="' + r1(26 + 18 * k) + '" ry="7" fill="#1d2a16" opacity="0.22" filter="url(#mmB2)"/>';
    g += '<clipPath id="mmStk' + seed + '"><path d="M-6 2 L-4.5 -64 H4.5 L6 2Z"/></clipPath><path d="M-6 2 L-4.5 -64 H4.5 L6 2Z" fill="#fffaf0"/><g clip-path="url(#mmStk' + seed + ')">';
    for (let i = 0; i < 7; i++) g += '<path d="M-9 ' + (2 - i * 11) + ' L9 ' + (-6 - i * 11) + '" stroke="' + dimT(st, SK.red) + '" stroke-width="4.6"/>';
    g += '</g><path d="M-6 2 L-4.5 -64 H4.5 L6 2Z" fill="none" stroke="' + OL + '" stroke-width="1.4" stroke-linejoin="round"/>';
    const sc = 0.62 + 0.38 * k, B = [[-26, 8, 18], [26, 7, 18], [0, -20, 23], [-17, -11, 20], [17, -12, 20], [-14, 20, 16], [14, 20, 16], [0, 4, 24], [0, 27, 13]].map(([a, b, r], i) => [a * sc, -86 + b * sc, r * sc * (0.94 + rnd(seed, i) * 0.12)]);
    const all = (dr, f, dx, dy, m, ex) => B.map(([a, b, r]) => '<circle cx="' + r1(a + r * dx) + '" cy="' + r1(b + r * dy) + '" r="' + r1(r * m + dr) + '" fill="' + f + '"' + (ex || '') + '/>').join('');
    g += all(1.2, C3[2], 0, 0, 1, ' stroke="' + OL + '" stroke-width="2.4"') + all(0, C3[2], 0, 0, 1) + all(0, C3[1], -0.12, -0.16, 0.84);
    g += B.filter((c, i) => i < 5).map(([a, b, r]) => '<circle cx="' + r1(a - r * 0.3) + '" cy="' + r1(b - r * 0.34) + '" r="' + r1(r * 0.44) + '" fill="' + C3[0] + '"/>').join('');
    // the spun sugar's swirls
    g += '<path d="M' + r1(-34 * sc) + ' ' + r1(-74) + ' Q' + r1(-6 * sc) + ' ' + r1(-58) + ' ' + r1(32 * sc) + ' ' + r1(-78) + ' M' + r1(-26 * sc) + ' ' + r1(-92) + ' Q' + r1(2 * sc) + ' ' + r1(-76) + ' ' + r1(28 * sc) + ' ' + r1(-97) + '" stroke="' + C3[2] + '" stroke-width="2.2" fill="none" stroke-linecap="round" opacity="0.75"/>';
    if (snow) g += '<path d="M' + r1(-30 * sc) + ' ' + r1(-98) + ' Q' + r1(-20 * sc) + ' ' + r1(-86 - 38 * sc) + ' 0 ' + r1(-86 - 44 * sc) + ' Q' + r1(22 * sc) + ' ' + r1(-86 - 38 * sc) + ' ' + r1(31 * sc) + ' ' + r1(-98) + ' Q' + r1(16 * sc) + ' -108 0 -104 Q' + r1(-14 * sc) + ' -108 ' + r1(-30 * sc) + ' -98Z" fill="#ffffff"/>';
    return g + '</g>';
  };
  // a heap of popcorn
  bush = function (x, y, s, st, seed) {
    const k = SS(0.02, 0.6, st.v), B = [[-13, -5, 8], [-4, -4, 8], [6, -4, 8], [15, -5, 7.4], [-9, -12, 7.8], [1, -12, 8], [10, -12, 7.6], [-3, -19, 7], [5, -19, 6.6]];
    let g = '<g transform="translate(' + r1(x) + ' ' + r1(y) + ') scale(' + s + ')"><ellipse cx="2" cy="1" rx="23" ry="4" fill="#1d2a16" opacity="0.2" filter="url(#mmB1)"/>';
    const n = Math.round(3 + 6 * k); [0, 3, 1, 2, 4, 6, 5, 7, 8].slice(0, n).sort((a, b) => a - b).reverse().forEach(i => { const [a, b, r] = B[i]; g += pop(a, b, r, seed * 7 + i); });
    if (st.season === 'snowy') g += '<path d="M-14 -17 Q-6 -29 1 -28 Q9 -29 15 -17 Q6 -21 0 -20 Q-6 -21 -14 -17Z" fill="#ffffff"/>';
    return g + '</g>';
  };
  // the palm's trunk is a churro
  palm = function (x, y, s, st, seed) {
    const v = Math.max(st.v, 0.15), dark = mix('#7b7a52', '#2f9a4a', v), lite = mix('#a6a07a', '#7ed465', v);
    let g = '<g transform="translate(' + r1(x) + ' ' + r1(y) + ') scale(' + s + ')"><ellipse cx="4" cy="1" rx="18" ry="3.5" fill="#1d2a16" opacity="0.18"/>', tx = 31, ty = -84;
    const T = 'M0 0 C8 -30 16 -58 ' + tx + ' ' + ty; g += '<path d="' + T + '" stroke="' + OL + '" stroke-width="10.4" fill="none" stroke-linecap="round"/><path d="' + T + '" stroke="#c97f36" stroke-width="8" fill="none" stroke-linecap="round"/><path d="M-1.6 0 C6 -30 14 -58 ' + (tx - 1.6) + ' ' + ty + ' M2 0 C10 -30 18 -58 ' + (tx + 1.6) + ' ' + ty + '" stroke="#eeb468" stroke-width="1.7" fill="none"/>';
    for (let i = 0; i < 14; i++) { const t = i / 14; g += '<circle cx="' + r1(t * tx * (0.55 + 0.45 * t) + (rnd(i, seed) - 0.5) * 5) + '" cy="' + r1(t * ty) + '" r="0.8" fill="#fff6e4"/>'; }
    [[-150, 1], [-120, 0.9], [-60, 0.95], [-28, 1], [-90, 0.7], [-185, 0.8], [5, 0.8]].forEach(([a, l], i) => { const L = 34 * l, c = Math.cos(a * Math.PI / 180), sn = Math.sin(a * Math.PI / 180), ex = tx + c * L, ey = ty + sn * L + 12 * l, mx = tx + c * L * 0.5, my = ty + sn * L * 0.5 - 6;
      g += '<path d="M' + r1(tx) + ' ' + r1(ty) + ' Q' + r1(mx) + ' ' + r1(my - 6) + ' ' + r1(ex) + ' ' + r1(ey) + ' Q' + r1(mx + 2) + ' ' + r1(my + 4) + ' ' + r1(tx) + ' ' + r1(ty) + 'Z" fill="' + (i % 2 ? dark : lite) + '" stroke="' + OL + '" stroke-width="1"/>'; });
    return g + donut(tx, ty + 4, 6.5, SK.pink, seed) + '</g>';
  };

  ground = function (st) {
    const P = st.P, snow = st.season === 'snowy', v = st.v, D = 'M-60 240 Q120 232 300 236 Q500 240 700 234 Q860 230 1060 238';
    // the island is a big iced donut: its dough shows at the far edge, under the icing's wavy rim
    let g = '<path d="' + D + ' V480 H-60Z" fill="' + P.sand + '"/><path d="' + D + '" stroke="' + mix(P.sand, '#7a4a1a', 0.45) + '" stroke-width="1.4" fill="none"/>';
    let e = 'M-60 480 V249'; for (let i = 0; i < 28; i++) { const x = -60 + i * 40, y = 243 + (i % 2) * 2; e += ' Q' + (x + 10) + ' ' + (y + 6) + ' ' + (x + 20) + ' ' + y + ' T' + (x + 40) + ' ' + (y + 1); }
    g += '<path d="' + e + ' V480Z" fill="url(#mmGrass)"/>';
    g += '<path d="M-60 300 Q200 284 420 300 T1060 292 V330 Q700 312 420 326 T-60 330Z" fill="#ffffff" opacity="' + (snow ? 0.6 : 0.13) + '"/>';
    const n = Math.round(30 + 150 * v), inP = (x, y) => y > 300 && Math.abs(x - 500) < 44 + (y - 300) * 0.9;
    for (let i = 0; i < n; i++) { const y = 256 + Math.pow(rnd(i, 1), 0.8) * 200, x = -30 + rnd(i, 2) * 1060; if (inP(x, y)) continue; const s = 0.55 + (y - 256) / 200 * 1.1; g += sprinkle(x, y, rnd(i, 5) * 3.1, dimT(st, SPR[i % 6]), s); }
    return g;
  };
  path = function (st) {
    const snow = st.season === 'snowy', c0 = snow ? '#e9dccf' : dimT(st, '#c98b52'), c1 = mix(c0, '#4a2410', 0.4);
    let g = '<path d="M478 309 C470 340 440 372 404 470 H596 C560 372 530 340 522 309Z" fill="' + c0 + '"/><path d="M478 309 C470 340 440 372 404 470 M522 309 C530 340 560 372 596 470" stroke="' + c1 + '" stroke-width="1.8" fill="none"/>';
    [[500, 322, 13, 3.6], [494, 342, 17, 4.6], [506, 366, 21, 5.6], [496, 394, 26, 6.4]].forEach(([x, y, a, b], i) => { g += cookie(x, y, a, b, i, c1); });
    return g + M.houseRoad(st, c0, c1, mix);
  };

  backyard = function (st) {
    const O = st.open.backyard, snow = st.season === 'snowy'; let g = '';
    if (O) {
      g += '<path d="M790 300 V214" stroke="' + OL + '" stroke-width="5"/><path d="M790 300 V214" stroke="#fff6e4" stroke-width="3"/><path d="M790 300 V214" stroke="' + SK.red + '" stroke-width="3" stroke-dasharray="5 5"/><rect x="771" y="198" width="38" height="26" rx="4" fill="#f6cf8e" stroke="' + OL + '" stroke-width="1.4"/>' + [[776, 203], [804, 203], [776, 219], [804, 219]].map(([x, y]) => '<circle cx="' + x + '" cy="' + y + '" r="1.1" fill="#b97a35"/>').join('') + '<rect x="783" y="206" width="14" height="11" fill="none" stroke="' + SK.red + '" stroke-width="1.8"/>';
      g += '<path d="M782 228 L785 239 L795 239 L798 228 M786 228 L788 239 M794 228 L792 239" stroke="#ffffff" stroke-width="0.9" fill="none"/>' + donut(790, 227, 10.5, SK.pink, 3, 0.36);
      g += '<path d="M866 300 V230 M884 300 V230" stroke="' + OL + '" stroke-width="3.4"/><path d="M866 300 V230 M884 300 V230" stroke="#fff6e4" stroke-width="1.8"/>' + [240, 252, 264].map(y => '<path d="M866 ' + y + ' H884" stroke="' + OL + '" stroke-width="1.6"/>').join('')
        + '<path d="M880 226 C908 230 906 266 934 293 Q930 302 922 301 C896 274 896 242 880 236Z" fill="' + SK.red + '" stroke="' + OL + '" stroke-width="1.3" stroke-linejoin="round"/><path d="M884 231 C902 236 902 268 926 296" stroke="' + SK.must + '" stroke-width="2.4" fill="none" stroke-linecap="round" stroke-dasharray="5 4"/><rect x="861" y="223" width="27" height="8" rx="3" fill="' + SK.bun1 + '" stroke="' + OL + '" stroke-width="1.1"/>';
    }
    // the fence: a long tray of fries
    const f0 = dimT(st, '#ffd55e'), f1 = dimT(st, '#ffc13a');
    for (let i = 0; i < 25; i++) { const x = 752 + i * 6.1, h = 262 + rnd(i, 60) * 12, a = (rnd(i, 61) - 0.5) * 9; g += '<g transform="rotate(' + r1(a) + ' ' + r1(x + 3) + ' 304)"><rect x="' + r1(x) + '" y="' + r1(h) + '" width="6" height="' + r1(302 - h) + '" rx="1" fill="' + (i % 2 ? f0 : f1) + '" stroke="' + mix('#8a5a14', OL, 0.4) + '" stroke-width="0.9"/><path d="M' + r1(x + 1.6) + ' ' + r1(h + 2) + ' V292" stroke="#fff0b0" stroke-width="1"/></g>'; if (snow) g += '<ellipse cx="' + r1(x + 3) + '" cy="' + r1(h) + '" rx="3.6" ry="1.6" fill="#ffffff"/>'; }
    g += '<path d="M748 280 Q828 290 910 280 L906 307 H752Z" fill="' + dimT(st, SK.red) + '" stroke="' + OL + '" stroke-width="1.5" stroke-linejoin="round"/><path d="M750 287 Q828 297 908 287 L907.6 291 Q828 301 750.6 291Z" fill="#fff6e4"/>';
    if (!O) g += plank(790, 268, 870, 298, 7, 1) + plank(790, 298, 870, 268, 7, 2);
    return g;
  };
  beach = function (st) {
    const P = st.P; let g = '<path d="M900 300 Q940 268 1010 262 L1070 262 V332 Q960 322 900 318Z" fill="' + mix(P.sand, '#fff0c4', 0.45) + '" stroke="' + mix(P.sand, '#7a4a1a', 0.3) + '" stroke-width="1.2"/>';
    g += palm(948, 288, 1.1, st, 7) + palm(985, 298, 0.86, st, 8);
    if (st.open.beach) g += '<path d="M926 306 L932 272" stroke="' + OL + '" stroke-width="1.8"/><path d="M910 276 Q932 252 954 276 Q948 272 943 276 Q937 272 932 276 Q926 272 921 276 Q916 272 910 276Z" fill="' + SK.red + '" stroke="' + OL + '" stroke-width="1.1"/><path d="M921 276 Q922 263 932 263 Q942 263 943 276 Q937 272 932 276 Q926 272 921 276Z" fill="#fff6e4"/>';
    else g += plank(908, 300, 962, 306, 6, 1) + '<path d="M914 312 V288 M956 314 V292" stroke="#7a5a3a" stroke-width="2.4"/>';
    return g;
  };

  house = function (st) {
    const P = st.P, O = st.open, t = st.tier, snow = st.season === 'snowy', d = c => dimT(st, c), DK = '#2a2030';
    const B = 300, F = 225, T = 150, LX0 = 262, LX1 = 418, RX0 = 582, RX1 = 738, CT = 198;
    let g = '<linearGradient id="mmBun" x1="0" y1="0" x2="0" y2="1"><stop offset="0" stop-color="' + d('#ffc978') + '"/><stop offset="0.55" stop-color="' + d('#eaa147') + '"/><stop offset="1" stop-color="' + d('#c97a2a') + '"/></linearGradient>'
      + '<linearGradient id="mmBunW" x1="0" y1="0" x2="1" y2="0"><stop offset="0" stop-color="' + d('#ffe6b8') + '"/><stop offset="1" stop-color="' + d('#f8d08c') + '"/></linearGradient>'
      + '<radialGradient id="mmScoop" cx="0.36" cy="0.3" r="0.85"><stop offset="0" stop-color="' + d('#ffd9e8') + '"/><stop offset="0.55" stop-color="' + d('#ff9fc6') + '"/><stop offset="1" stop-color="' + d('#e4689c') + '"/></radialGradient>'
      + '<radialGradient id="mmCherry" cx="0.35" cy="0.3" r="0.8"><stop offset="0" stop-color="#ff8a7a"/><stop offset="0.5" stop-color="#e3242b"/><stop offset="1" stop-color="#96101c"/></radialGradient>';
    g += '<ellipse cx="500" cy="302" rx="270" ry="12" fill="#1d2a16" opacity="0.24" filter="url(#mmB3)"/>';
    const kit = O.kitchen, bed = O.bedroom, mov = O.movie, bat = O.bathroom, dan = O.dance;

    // ---------- the left wing is a burger ----------
    // the chimney: a box of fries
    { let c = ''; for (let i = 0; i < 9; i++) { const x = 272 + i * 4, h = 52 + rnd(i, 71) * 14, a = (i - 4) * 3.4; c += '<rect x="' + x + '" y="' + r1(h) + '" width="5" height="50" rx="0.8" fill="' + d(i % 2 ? '#ffd55e' : '#ffc13a') + '" stroke="#7a4e14" stroke-width="0.9" transform="rotate(' + r1(a) + ' 290 112)"/>'; }
      g += '<g transform="translate(-15 -11) rotate(' + (t === 0 ? -14 : -10) + ' 290 112)">' + c + '<path d="M266 80 Q290 92 314 80 L309 132 H271Z" fill="' + d(SK.red) + '" stroke="' + OL + '" stroke-width="1.5" stroke-linejoin="round"/><path d="M281 85.6 L283 132 M299 85.6 L297 132" stroke="#fff6e4" stroke-width="5"/></g>'; }
    // the walls: soft bun
    g += '<rect x="' + LX0 + '" y="' + T + '" width="156" height="150" fill="url(#mmBunW)" stroke="' + OL + '" stroke-width="1.5"/><path d="M264 152 V298" stroke="#ffffff" stroke-width="3" opacity="0.5"/>';
    // the middle: cheese and the patty, between the two floors
    { let l = 'M256 217'; for (let i = 0; i < 12; i++) l += ' q3.5 ' + (i % 2 ? 7 : 4) + ' 7 0 q3.5 -4 7 0'; g += '<rect x="255" y="219" width="170" height="11" rx="5.5" fill="' + d('#7a4326') + '" stroke="' + OL + '" stroke-width="1.4"/><path d="M262 222.4 H418" stroke="#a8643a" stroke-width="1.6" stroke-linecap="round" stroke-dasharray="9 7"/>'
      + '<path d="M257 215 H423 L410 222 L398 217 L378 227 L358 217 H352 L336 224 L322 217 H300 L282 227 L266 217Z" fill="' + d(SK.cheese) + '" stroke="' + OL + '" stroke-width="1.1" stroke-linejoin="round"/>'; }
    g += win(282, 246, 62, 36, { open: kit, room: RDOT.kitchen, curtain: kit ? '#fff3d8' : null, tape: true, box: true, inside: '<rect x="290" y="268" width="46" height="5" fill="#d9a06a"/><circle cx="302" cy="266" r="3.4" fill="#ffffff" stroke="#b07a4a" stroke-width="0.6"/><path d="M318 268 q5 -8 10 0Z" fill="#e8a24a"/>' }, st);
    if (kit) { const aw = [d(SK.red), '#fffaf1']; let a = ''; for (let i = 0; i < 8; i++) a += '<path d="M' + (276 + i * 9.25) + ' 232 h9.25 l' + (i < 4 ? -0.6 : 0.6) + ' 12 h-9.25Z" fill="' + aw[i % 2] + '"/>';
      g += a + '<path d="M276 232 H350 L350.6 244 H275.4Z" fill="none" stroke="' + OL + '" stroke-width="1.2"/>' + Array.from({ length: 8 }, (_, i) => '<path d="M' + (276 + i * 9.25) + ' 244 q4.6 5 9.25 0" fill="' + aw[i % 2] + '" stroke="' + OL + '" stroke-width="0.9"/>').join(''); }
    g += win(372, 252, 26, 26, { open: kit, room: RDOT.kitchen, shape: 'round' }, st);
    g += win(298, 164, 42, 48, { open: bed, room: RDOT.bedroom, shape: 'arch', curtain: bed ? '#e8e2f6' : null, inside: bed ? '<path d="M316 182 a7 7 0 1 0 8 9 a5.5 5.5 0 1 1 -8 -9Z" fill="#fff3b0"/><circle cx="330" cy="178" r="1.2" fill="#fff8d0"/>' : '' }, st);
    g += win(366, 176, 30, 30, { open: bed, room: RDOT.bedroom, tape: true }, st);
    if (!kit) g += '<rect x="262" y="230" width="156" height="70" fill="' + DK + '" opacity="0.18"/>';
    if (!bed) g += '<rect x="262" y="150" width="156" height="68" fill="' + DK + '" opacity="0.18"/>';
    // the roof: lettuce, tomato and the bun with its sesame seeds
    { let l = 'M250 138 Q240 140 246 147'; for (let i = 0; i < 12; i++) l += ' q8 ' + (i % 2 ? 16 : 10) + ' 15.7 0'; g += '<path d="M262 156 H418 V164 H262Z" fill="' + DK + '" opacity="0.14"/><path d="' + l + ' Q440 140 430 138Z" fill="' + d(SK.let0) + '" stroke="' + OL + '" stroke-width="1.4" stroke-linejoin="round"/><path d="M250 146 q8 7 14 0 M282 146 q8 7 14 0 M314 146 q8 7 14 0 M346 146 q8 7 14 0 M378 146 q8 7 14 0 M410 146 q8 7 14 0" stroke="' + d(SK.let1) + '" stroke-width="1.6" fill="none"/>';
      g += '<rect x="250" y="135" width="180" height="9" rx="4.5" fill="' + d('#ef4a35') + '" stroke="' + OL + '" stroke-width="1.3"/>';
      g += '<path d="M246 130 C246 94 288 76 340 76 C392 76 434 94 434 130 Q434 138 425 138 H255 Q246 138 246 130Z" fill="url(#mmBun)" stroke="' + OL + '" stroke-width="1.7"/><path d="M260 116 C268 96 300 85 334 84" stroke="#fff0c8" stroke-width="5" fill="none" stroke-linecap="round" opacity="0.75"/>';
      [[286, 108, -24], [306, 96, -14], [312, 118, 8], [330, 104, 20], [352, 90, 6], [366, 106, -10], [372, 122, 14], [388, 98, 24], [402, 114, 30], [288, 124, -6], [416, 126, 34]].forEach(([x, y, a]) => { g += '<ellipse cx="' + x + '" cy="' + y + '" rx="4.2" ry="2.3" transform="rotate(' + a + ' ' + x + ' ' + y + ')" fill="#fff4d2" stroke="#a8691f" stroke-width="0.8"/>'; });
      g += '<circle cx="340" cy="122" r="8" fill="' + P.trim + '" stroke="' + OL + '" stroke-width="1.2"/><circle cx="340" cy="122" r="5.2" fill="' + (bed ? mix(RDOT.bedroom, '#fff4d8', 0.3) : '#352f3e') + '"/><path d="M340 117 V127 M335 122 H345" stroke="' + P.trim + '" stroke-width="1.2"/>';
      if (t >= 2) g += '<path d="M340 78 V46" stroke="#c98f4a" stroke-width="2.4" stroke-linecap="round"/><path d="M341 47 L361 53 L341 60Z" fill="' + SK.red + '" stroke="' + OL + '" stroke-width="1"/><ellipse cx="340" cy="69" rx="6" ry="5" fill="#8cbf3a" stroke="' + OL + '" stroke-width="1.1"/><circle cx="343" cy="69" r="1.7" fill="' + SK.red + '"/>';
      if (snow) g += snowCap('M256 112 C268 90 300 76 340 76 C380 76 412 90 424 112 Q412 104 398 106 Q384 96 366 101 Q350 92 332 99 Q312 95 298 104 Q276 100 256 112Z'); }

    // ---------- the right wing is a box of popcorn ----------
    // a striped straw is the vent pipe
    g += '<g transform="rotate(8 706 100)"><rect x="701" y="58" width="11" height="60" fill="#fff6e4" stroke="' + OL + '" stroke-width="1.4"/><path d="M701 70 L712 64 M701 82 L712 76 M701 94 L712 88 M701 106 L712 100" stroke="' + d(SK.red) + '" stroke-width="4"/><rect x="701" y="58" width="11" height="60" fill="none" stroke="' + OL + '" stroke-width="1.4"/></g>';
    { const N = 9, w = 156 / N; for (let i = 0; i < N; i++) g += '<rect x="' + r1(RX0 + i * w) + '" y="' + T + '" width="' + r1(w + 0.3) + '" height="150" fill="' + d(i % 2 ? '#fff8ea' : '#ea4a38') + '"/>'; g += '<rect x="' + RX0 + '" y="' + T + '" width="156" height="150" fill="none" stroke="' + OL + '" stroke-width="1.5"/>'; }
    g += '<rect x="580" y="222" width="160" height="6" fill="' + P.trim + '" stroke="' + OL + '" stroke-width="1.1"/>';
    // its popcorn is the roof
    { const pts = []; [[0, 9, 0], [1, 8, 1], [2, 7, 2], [3, 5, 3], [4, 3, 4]].forEach(([r, n]) => { for (let i = 0; i < n; i++) pts.push([660 + (i - (n - 1) / 2) * (r === 0 ? 20.5 : 20) + (rnd(i, r + 80) - 0.5) * 4, 142 - r * 13.5 + (rnd(i, r + 90) - 0.5) * 4, 12.4 + rnd(i, r + 95) * 1.6]); });
      pts.reverse().forEach(([x, y, r], i) => { g += pop(x, y, r, i + 200); });
      if (t >= 1) g += pop(610, 74, 6, 301) + pop(742, 84, 5, 302) + pop(668, 60, 6, 303);
      g += '<circle cx="652" cy="122" r="8" fill="' + P.trim + '" stroke="' + OL + '" stroke-width="1.2"/><circle cx="652" cy="122" r="5" fill="' + (bat ? mix(RDOT.bathroom, '#fff4d8', 0.3) : '#352f3e') + '" stroke="' + OL + '" stroke-width="0.8"/>';
      if (snow) g += snowCap('M578 134 Q600 108 624 100 Q640 82 660 78 Q684 82 698 100 Q722 108 742 134 Q726 122 712 124 Q700 108 684 110 Q664 94 646 108 Q626 106 614 122 Q596 120 578 134Z'); }
    // the box's scalloped rim
    { let s = ''; for (let i = 0; i < 9; i++) s += '<path d="M' + r1(576 + i * 18.67) + ' 148 h18.67 v5 q-9.3 13 -18.67 0Z" fill="' + d(i % 2 ? '#fff8ea' : '#ea4a38') + '" stroke="' + OL + '" stroke-width="1.3"/>'; g += s + '<rect x="574" y="145" width="172" height="5" rx="2" fill="' + P.trim + '" stroke="' + OL + '" stroke-width="1.1"/>'; }
    g += win(604, 242, 92, 40, { open: mov, room: RDOT.movie, noBars: true, inside: mov ? '<rect x="612" y="248" width="76" height="26" rx="2" fill="#20263a"/><rect x="615" y="251" width="70" height="20" fill="#7fd2ff" opacity="0.85"/><path d="M626 266 q8 -10 16 0 q8 -8 16 0" fill="none" stroke="#ffffff" stroke-width="1.4" opacity="0.8"/><path d="M612 276 H688" stroke="#3a2a30" stroke-width="5"/>' : '' }, st);
    if (mov) for (let i = 0; i < 13; i++) g += '<circle cx="' + r1(601 + i * 8.2) + '" cy="238" r="2.2" fill="#ffe27a" stroke="#8a5a10" stroke-width="0.7"/>';
    g += win(712, 248, 16, 34, { open: mov, room: RDOT.movie, tape: true, noBars: true }, st);
    g += win(612, 168, 34, 34, { open: bat, room: RDOT.bathroom, shape: 'round', inside: bat ? '<path d="M624 190 q-1 -6 4 -7 q5 -1 6 3 l4 -1 l-2 3 q4 1 4 4 q0 4 -8 4 q-8 0 -8 -6Z" fill="#ffd54a" stroke="#a8781a" stroke-width="0.6"/><circle cx="630" cy="184" r="0.9" fill="#3a2a2a"/>' : '' }, st);
    g += win(668, 164, 46, 44, { open: bat, room: RDOT.bathroom, curtain: bat ? '#eaf8ff' : null, box: true, tape: true, inside: bat ? '<path d="M672 196 q5 -3 10 0 t10 0 t10 0 t10 0" stroke="#ffffff" stroke-width="1.4" fill="none" opacity="0.8"/>' : '' }, st);
    if (!mov) g += '<rect x="582" y="228" width="156" height="72" fill="' + DK + '" opacity="0.18"/>';
    if (!bat) g += '<rect x="582" y="160" width="156" height="62" fill="' + DK + '" opacity="0.18"/>';

    // ---------- the middle: an ice cream ----------
    const DX = 500, DY = 170, DR = 46;
    // the waffle cone the scoop sits in
    g += '<clipPath id="mmWf"><path d="M442 166 H558 L552 187 H448Z"/></clipPath><path d="M442 166 H558 L552 187 H448Z" fill="' + d('#f0b45e') + '"/><g clip-path="url(#mmWf)" stroke="' + d('#b9762a') + '" stroke-width="1.5">' + Array.from({ length: 16 }, (_, i) => '<path d="M' + (424 + i * 10) + ' 190 l26 -26 M' + (424 + i * 10) + ' 164 l26 26"/>').join('') + '</g><path d="M442 166 H558 L552 187 H448Z" fill="none" stroke="' + OL + '" stroke-width="1.5" stroke-linejoin="round"/>';
    g += '<path d="M451 170 C446 140 466 118 500 118 C534 118 554 140 549 170 Q553 178 546 179 Q540 180 538 174 Q532 184 524 178 Q519 172 514 176 Q507 187 499 179 Q493 172 487 177 Q479 185 473 176 Q467 172 463 177 Q454 182 451 170Z" fill="url(#mmScoop)" stroke="' + OL + '" stroke-width="1.8" stroke-linejoin="round"/>';
    if (dan) {
      // hot fudge, sprinkles and the cherry
      g += '<path d="M464 137 C472 122 486 117 500 117 C515 117 529 122 537 137 Q540 146 535 148 Q529 149 529 141 Q524 137 521 142 Q521 156 514 156 Q507 156 508 144 Q503 138 497 142 Q497 151 491 151 Q485 151 486 142 Q480 136 476 142 Q475 153 469 152 Q461 150 464 137Z" fill="' + d(SK.sauce) + '" stroke="' + OL + '" stroke-width="1.2" stroke-linejoin="round"/><path d="M476 129 Q486 122 498 122" stroke="#a5674a" stroke-width="2.4" fill="none" stroke-linecap="round"/>';
      [[480, 133, 0.4], [492, 129, 2], [508, 128, 1], [521, 132, 2.6], [504, 137, 0.2], [462, 158, 1], [478, 163, 2.4], [500, 164, 0.6], [521, 164, 1.8], [540, 157, 0.3], [530, 156, 2.8]].forEach(([x, y, a], i) => { g += sprinkle(x, y, a, SPR[i % 6], 1); });
    } else g += '<path d="M451 170 C446 140 466 118 500 118 C534 118 554 140 549 170Z" fill="' + DK + '" opacity="0.28"/>' + plank(462, 156, 538, 138, 6.5, 2) + plank(466, 138, 534, 160, 6.5, 3);
    g += '<path d="M500 104 Q502 90 512 86" stroke="#4a7a2a" stroke-width="2" fill="none" stroke-linecap="round"/><circle cx="500" cy="110" r="9" fill="url(#mmCherry)" stroke="' + OL + '" stroke-width="1.4"/><circle cx="497" cy="107" r="2.2" fill="#ffffff" opacity="0.85"/>';
    if (snow) g += snowCap('M462 138 Q478 116 500 116 Q522 116 538 138 Q522 128 500 129 Q478 128 462 138Z');
    // the ledge: a chocolate bar
    g += '<rect x="414" y="186" width="172" height="12" rx="1.5" fill="' + d(SK.choc) + '" stroke="' + OL + '" stroke-width="1.4"/>' + Array.from({ length: 11 }, (_, i) => '<rect x="' + r1(417 + i * 15.2) + '" y="188.4" width="13" height="7.2" rx="1" fill="' + d('#8a5234') + '"/><path d="M' + r1(418.5 + i * 15.2) + ' 190 h10" stroke="#b98058" stroke-width="1.2"/>').join('');
    if (snow) g += snowCap('M412 186 Q500 180 588 186 L588 189 Q500 185 412 189Z');
    g += '<rect x="418" y="198" width="164" height="102" fill="url(#mmWallC)" stroke="' + OL + '" stroke-width="1.4"/><rect x="418" y="198" width="8" height="102" fill="' + DK + '" opacity="0.12"/><rect x="574" y="198" width="8" height="102" fill="' + DK + '" opacity="0.08"/>';
    g += win(434, 218, 36, 40, { open: true, room: RDOT.living, shutters: true, curtain: '#fff3d8', box: true, tape: true }, st) + win(530, 218, 36, 40, { open: true, room: RDOT.living, shutters: true, curtain: '#fff3d8', box: true }, st);
    // the porch: a pizza slice
    g += '<path d="M472 238 L500 216 L528 238Z" fill="' + d('#ffc94a') + '" stroke="' + OL + '" stroke-width="1.3" stroke-linejoin="round"/>' + [[491, 231], [508, 232], [500, 223.5]].map(([x, y]) => '<circle cx="' + x + '" cy="' + y + '" r="3" fill="' + d('#e0402c') + '" stroke="#8a1e12" stroke-width="0.7"/>').join('') + '<rect x="469" y="235" width="62" height="6" rx="3" fill="' + d('#e0a050') + '" stroke="' + OL + '" stroke-width="1.2"/>';
    g += '<path d="M484 300 V258 A16 16 0 0 1 516 258 V300Z" fill="' + P.trim + '" stroke="' + OL + '" stroke-width="1.3"/>';
    g += M.doorLeaf = '<path d="M488 300 V259 A12 12 0 0 1 512 259 V300Z" fill="' + P.door + '" stroke="' + OL + '" stroke-width="1.1"/>'
      + [[491, 270], [501, 270], [491, 280], [501, 280], [491, 290], [501, 290]].map(([x, y]) => '<rect x="' + x + '" y="' + y + '" width="8" height="8" rx="1" fill="' + d('#8a5234') + '"/><path d="M' + (x + 1.4) + ' ' + (y + 1.6) + ' h5" stroke="#b98058" stroke-width="1"/>').join('') + donut(500, 260, 6, SK.pink, 5) + '<circle cx="508.6" cy="279" r="1.7" fill="#ffd66b" stroke="#8a6a1a" stroke-width="0.5"/>';
    [476, 524].forEach(x => { g += '<rect x="' + (x - 2.5) + '" y="246" width="5" height="9" rx="1.5" fill="#fff0b0" stroke="' + OL + '" stroke-width="0.9"/><circle cx="' + x + '" cy="250" r="7" fill="#fff0b0" opacity="' + (t === 0 ? 0.15 : 0.35) + '" filter="url(#mmB2)"/>'; });
    // the ground floor's feet: the bottom bun, wafers, the popcorn box's base
    g += '<path d="M254 290 H426 V295 Q426 303 416 303 H264 Q254 303 254 295Z" fill="url(#mmBun)" stroke="' + OL + '" stroke-width="1.4"/><rect x="579" y="293" width="162" height="9" rx="2" fill="' + d(SK.redD) + '" stroke="' + OL + '" stroke-width="1.3"/>';
    g += M.doorFront = '<rect x="418" y="292" width="164" height="9" fill="' + d('#f0b45e') + '" stroke="' + OL + '" stroke-width="1.1"/>' + Array.from({ length: 13 }, (_, i) => '<path d="M' + (424 + i * 12.6) + ' 301 l8 -9" stroke="' + d('#b9762a') + '" stroke-width="1.1"/>').join('') + '' + '<rect x="478" y="300" width="44" height="5" rx="1.5" fill="' + d('#f0c27c') + '" stroke="' + OL + '" stroke-width="1"/><rect x="472" y="304" width="56" height="5.5" rx="1.5" fill="' + d('#e0a75c') + '" stroke="' + OL + '" stroke-width="1"/>';
    if (t >= 2) { const cols = [SK.red, SK.must, '#fff6e4']; g += '<path d="M418 202 Q500 214 582 202" stroke="#7a5a3a" stroke-width="0.8" fill="none"/>'; for (let i = 0; i < 12; i++) { const u = (i + 0.5) / 12, x = 418 + 164 * u, y = 202 + 48 * u * (1 - u) * 0.5 * 1; g += '<path d="M' + r1(x - 4.5) + ' ' + r1(y) + ' L' + r1(x + 4.5) + ' ' + r1(y) + ' L' + r1(x) + ' ' + r1(y + 8) + 'Z" fill="' + cols[i % 3] + '" stroke="' + OL + '" stroke-width="0.6"/>'; } }
    return g;
  };
