// Yard Mini Games: SLIDE & SPLASH - the big slide run (Nov 17, user: 'i want it to be like in club penguin with the sledding game: a 1-2 minute sliding where
// the goal is to make us go faster, obstacles slow us down, stuff boosts us up, at the end we jump into a pool and our speed decides how strong the splash is'
// + a reference screenshot for the angle; 'they dont need to be on sleds': your creature slides on its own bottom).
// v4 (Nov 17, user: 'the change of slope is not good, it's a slide, it should only go down; the slide itself is really really wide, look how a slide
//  looks, it's not that wide; I want the character's speed to be felt in the game, not just written; the pool: a pool like the rubber one in the yard, on
//  its own screen - the character goes up in the air, disappears, then a screen with the pool and a few characters, the character drops into the pool, the
//  faster the bigger the splash and you see the characters getting wet; that scene not from the angle but a regular view'):
//  - the slide is a narrow chute (HW 60 = about two creatures wide, walls WH 24) up on posts at one height SH all the way down the hill: no drop, no bend,
//    it only goes down the screen (down-right, like the reference); a little tower at the top (deck level with the chute, rails, a ladder on the near
//    side); the last stretch curves up into a lip (RH) that throws you up and out of sight.
//  - two halves: things sit on the left or right half (l = -0.5 / +0.5), you switch sides (LMAX 0.55); wooden bumps run full width (hop over logs).
//  - speed you can feel: ripples every 50 + seams every 150 + posts every 70 rush past, speed lines (more, longer, brighter with speed) + wind dashes
//    round you, the camera holds you further back and shakes a little when fast, a zoom punch + star trail on a boost, you lean back + squint + arms
//    swept back, and a wind / slide sound (looped noise) rising in pitch + volume with speed.
//  - the end: off the lip you fly up off the top of the screen, a white flash, and the pool scene (side on, its own layers scB / scF): the backyard's
//    three-ring kiddie pool (blue / white tube with fish + starfish / blue, crown ring, water with a rubber duck + a beach ball), three friends (two on
//    the grass, one sitting in the pool), you drop in from the sky (cannonball spin at 75+). The splash (column, fan of jets, crown, rings, drops, water
//    sheets thrown at the friends, spills over the rim + puddles, sloshing water, the toys tossed, screen shake, lens drops) and how wet / knocked over
//    the friends get grow with your speed at the lip: k < 0.3 they just cheer; from 0.3 they're splashed (soaked look, drips, shake it off, laugh);
//    from 0.6 the one in the pool is thrown up; from 0.85 the two on the grass are knocked over. Score = speed x 10.
// View on the slide: oblique top-down like the reference: down the slide = screen down-right (32 deg), across = up-right (-24 deg), height = up.
// World point (s along px, l across -1..1 = the chute's walls, h up px) -> Wp(); the world groups (bg + fg) share one camera transform; standing things
// are depth sorted round your creature (in front = fg, behind = bg); the near wall + near posts are in fg (they hide your bottom like a real chute).
// Hooks: _state, _bot(skill), _ff(sec), _setV(v), _items.
(function () {
  const go = () => { const YG = window.YardGames; if (!YG || !YG.add) return setTimeout(go, 30); const { S, cl, lerp, r2, SFX, TAU } = YG;
  const rad = d => d * Math.PI / 180, FA = rad(17), LA = rad(-40), F = [Math.cos(FA), Math.sin(FA)], LV = [Math.cos(LA), Math.sin(LA)], HW = 143;
  const Wp = (s, l, h) => [s * F[0] + l * HW * LV[0], s * F[1] + l * HW * LV[1] - (h || 0)], P2 = p => r2(p[0]) + ' ' + r2(p[1]);
  const G3 = (ds, lp, h) => [ds * F[0] + lp * LV[0], ds * F[1] + lp * LV[1] - (h || 0)];   // local: ds along, lp across (px), h up
  const poly = pts => 'M' + pts.map(P2).join('L') + 'Z', quad = (s0, s1, l0, l1, h0, h1) => poly([Wp(s0, l0, h0), Wp(s1, l0, h1 == null ? h0 : h1), Wp(s1, l1, h1 == null ? h0 : h1), Wp(s0, l1, h0)]);
  // a circle lying on the ground looks like this ellipse (kx, ky, rotated rot deg)
  const EL = (() => { const a = F[0] * F[0] + LV[0] * LV[0], b = F[0] * F[1] + LV[0] * LV[1], c = F[1] * F[1] + LV[1] * LV[1], m = (a + c) / 2, d = Math.sqrt((a - c) * (a - c) / 4 + b * b); return { kx: Math.sqrt(m + d), ky: Math.sqrt(m - d), rot: r2(Math.atan2(2 * b, a - c) / 2 * 180 / Math.PI) }; })();
  const gEl = (x, y, r, a) => '<ellipse cx="' + r2(x) + '" cy="' + r2(y) + '" rx="' + r2(r * EL.kx) + '" ry="' + r2(r * EL.ky) + '" transform="rotate(' + EL.rot + ' ' + r2(x) + ' ' + r2(y) + ')" ' + (a || '') + '/>';
  // an organic blob lying on the ground: half-length hs along the slide, half-width wp across (px)
  const blob = (hs, wp, wob, sd) => { const pts = []; for (let i = 0; i < 18; i++) { const t = i / 18 * TAU, k = 1 + wob * Math.sin(t * 3 + sd) * 0.6 + wob * Math.sin(t * 5 + sd * 2) * 0.4; pts.push(G3(Math.cos(t) * hs * k, Math.sin(t) * wp * k, 0)); }
    let d = 'M' + P2(pts[0]); for (let i = 0; i < pts.length; i++) { const a = pts[i], b = pts[(i + 1) % pts.length], m = [(a[0] + b[0]) / 2, (a[1] + b[1]) / 2]; d += 'Q' + P2(a) + ' ' + P2(m); } return d + 'Z'; };
  const rnd = sd => () => (sd = (sd * 9301 + 49297) % 233280) / 233280;
  // ---------- tuning ----------
  let VB = 40; const LANES = [-0.6, 0, 0.6]; const KV = 10, VMIN = 30, VMAX = 135, DEC = 0, LMAX = 0.6, RW = 0.2 * 80 / HW, CS = 480, RH = 40, SH = 56, WH = 40, GA = 900, GF = 560, K = 80;
  const T0 = -150, SD0 = -40, ST0 = -96;   // the tower's deck (T0..SD0) and where you sit on it
  // the run's length: the one picked on the sheet (G._len: Unity's 1,500 / 2,300 / 3,100 m, 14.4 a metre: yard-host.js lens),
  // else 43,200 as designed; the end ramp and the sections move with it. Set as the game is made and at each start (reset).
  // (2026-12-13; it was a hand edit of the compiled S_yg_slide_js.cs, lost when that was compiled again: kept here since)
  const LONG = 44640; let LEN = 43200, RS = LEN - 370, SECT = [];
  const setLen = n => { LEN = n || 43200; RS = LEN - 370; const f = LEN / 43200; SECT = [[0, 'meadow'], [7400 * f, 'garden'], [16500 * f, 'farm'], [26000 * f, 'sprinkle'], [35000 * f, 'final']]; };
  const secAt = s => { let n = 'meadow'; for (const [a, b] of SECT) if (s >= a) n = b; return n; };
  const HT = 700, DS1 = 8840, HS = s => s > RS ? SH + RH * Math.pow(cl((s - RS) / (LEN - RS), 0, 1), 2) : s <= SD0 ? HT : s >= DS1 ? SH : SH + (HT - SH) * (0.5 + 0.5 * Math.cos(Math.PI * (s - SD0) / (DS1 - SD0)));   // the chute's height: one level all the way, the lip curves up
  const TIERS = [[0, 'Splish!', '#bfe8ff'], [42, 'Splash!', '#8fe0ff'], [60, 'Big Splash!', '#7ee0d6'], [80, 'Mega Splash!', '#ffe36e'], [100, 'TIDAL WAVE!', '#ff8fc8']], tierOf = v => { v = Math.round(v); let t = TIERS[0]; for (const q of TIERS) if (v >= q[0]) t = q; return t; };
  // what's on the slide: hs = half length (px along), hw = half width (across, l units; the chute is +-1), hh = height (px), k = kind
  const DEF = { rock: { hs: 18, hw: 0.3, hh: 26, k: 'hard' }, gnome: { hs: 12, hw: 0.24, hh: 46, k: 'hard' }, hay: { hs: 20, hw: 0.3, hh: 30, k: 'hard' }, log: { hs: 16, hw: 0.95, hh: 28, k: 'hard' },
    bucket: { hs: 12, hw: 0.2, hh: 22, k: 'soft' }, sand: { hs: 18, hw: 0.3, hh: 12, k: 'soft' }, leaves: { hs: 20, hw: 0.3, hh: 10, k: 'soft' },
    mud: { hs: 50, hw: 0.3, hh: 3, k: 'mud', flat: 1 }, slick: { hs: 50, hw: 0.3, hh: 3, k: 'boost', flat: 1 }, gold: { hs: 30, hw: 0.3, hh: 3, k: 'gold', flat: 1 }, ramp: { hs: 40, hw: 0.87, hh: 30, k: 'ramp', flat: 1 } }; for (const k in DEF) if (DEF[k].hw < 0.9) DEF[k].hw *= 80 / HW;
  Object.assign(DEF.sand, { hs: 26, hw: 30 / HW, hh: 11 }); Object.assign(DEF.leaves, { hs: 26, hw: 30 / HW, hh: 8 }); Object.assign(DEF.bucket, { hs: 25, hw: 28 / HW, hh: 9 });
  Object.assign(DEF.slick, { hw: 0.24 }); Object.assign(DEF.mud, { hw: 0.22 }); Object.assign(DEF.gold, { hs: 102, hw: 0.27 }); Object.assign(DEF.ramp, { hs: 48, hh: 36 });
  // (2026-12-15, the user: the chute and its borders told apart, outlined as the yard's drawings: the borders a colour of their own (gut: the
  // gutter along each wall, so the three lanes are as wide as each other))
  const LOOK = { orange: { bands: ['#fb8a52', '#ff9660', '#ff9d68', '#ff9d68', '#ff9660', '#fb8a52'], top: '#fff3c4', face: '#ffbf3d', side: '#e99a2a', under: '#b9741c', ol: '#4b3b22', rim: '#ffffff', gut: '#ffd46a', seam: '#e66a35', shine: '#fff1e6', deck: '#ffc94a', post: '#d5dade', postD: '#7d8690', lane: 0.8, arrow: 0.45, boost: 1, hit: 1, steer: 1.05 },
    rainbow: { bands: ['#f59aa0', '#f8b47c', '#f6d77c', '#a0d58c', '#88c4ec', '#b5a3e6'], top: '#fffaf1', face: '#ece6f4', side: '#dad2ea', under: '#b8afd2', ol: '#4b3b22', gut: '#fffaf1', rim: '#ffffff', seam: '#ffffff', shine: '#ffffff', deck: '#ffc94a', post: '#f4efe6', postD: '#9a92b0', boost: 1, hit: 1, steer: 1.1 },
    gold: { bands: ['#f6c94a', '#fbd96e', '#f6c94a', '#fbd96e'], top: '#fff2c0', face: '#e8b43a', side: '#cf9a24', ol: '#4b3b22', rim: '#ffffff', gut: '#fff2c0', seam: '#fff6d0', shine: '#ffffff', deck: '#f3d27a', post: '#f4f6fb', postD: '#b9a060', boost: 1.12, hit: 1, steer: 1, turbo: ['#ff6a1a', '#fff8dc', '#ffb070'] },
    wood: { planks: ['#d9a066', '#cd9358'], top: '#e8b67c', face: '#b47740', side: '#9a6232', seam: '#9a6232', shine: '#fff2dc', deck: '#e2ad74', post: '#a46c3a', postD: '#6b4426', boost: 1, hit: 0.85, steer: 1 } };
  const ICON = '<svg viewBox="0 0 120 84" aria-hidden="true"><rect width="120" height="84" fill="#79c25c"/><path d="M20 -4L44 -12L124 46L100 54Z" fill="#ffffff"/><path d="M26 -4L44 -10L118 44L100 50Z" fill="#ff7a8a"/><path d="M32 -4L44 -8L112 42L100 46Z" fill="#ffdc5a"/><path d="M38 -4L44 -6L106 40L100 42Z" fill="#5cb8ff"/>'
    + '<path d="M40 30V54M70 52V76M100 54V80" stroke="#ffffff" stroke-width="3"/><ellipse cx="22" cy="70" rx="20" ry="7" fill="#2a86e6"/><ellipse cx="22" cy="66" rx="17" ry="5" fill="#8fe6ff"/><path d="M14 64Q16 50 20 62M22 62Q25 44 28 62" stroke="#ffffff" stroke-width="2.6" fill="none" stroke-linecap="round"/>'
    + '<circle cx="58" cy="18" r="8" fill="#ffe7c8" stroke="#6b4426" stroke-width="2"/><path d="M38 6h-10M40 14h-12M38 22h-9" stroke="#ffffff" stroke-width="2.4" stroke-linecap="round" opacity="0.9"/></svg>';
  // ---------- art: things on the slide (drawn round their base point) ----------
  // the slide's own plane: a smooth oval (half lengths a along, b across, at height h, centred ds / dl, wobbly), a rounded rectangle, a path
  const pOv = (a, b, h, ds, dl, wob, sd) => { const p = []; for (let i = 0; i < 16; i++) { const q = i / 16 * TAU, k = 1 + (wob || 0) * Math.sin(q * 3 + (sd || 0)); p.push(G3((ds || 0) + Math.cos(q) * a * k, (dl || 0) + Math.sin(q) * b * k, h)); }
      let d = 'M' + P2([(p[15][0] + p[0][0]) / 2, (p[15][1] + p[0][1]) / 2]); for (let i = 0; i < 16; i++) { const q = p[i], n = p[(i + 1) % 16]; d += 'Q' + P2(q) + ' ' + P2([(q[0] + n[0]) / 2, (q[1] + n[1]) / 2]); } return d + 'Z'; },
    pRr = (a, b, h, r) => { const P = (x, y) => P2(G3(x, y, h)); return 'M' + P(-a + r, -b) + 'L' + P(a - r, -b) + 'Q' + P(a, -b) + ' ' + P(a, -b + r) + 'L' + P(a, b - r) + 'Q' + P(a, b) + ' ' + P(a - r, b) + 'L' + P(-a + r, b) + 'Q' + P(-a, b) + ' ' + P(-a, b - r) + 'L' + P(-a, -b + r) + 'Q' + P(-a, -b) + ' ' + P(-a + r, -b) + 'Z'; },
    pth = (pts, a) => '<path d="' + poly(pts) + '" ' + a + '/>';
  const GOLDAT = [-87, -29, 29, 87], TURBO = 3;   // (the turbo's four arrows along the lane; how long it lasts, s)
  const ART = { look: 'orange',
    rock: () => gEl(0, 2, 22, 'fill="#2d4a22" opacity="0.22"') + '<path d="M-24 2C-26 -10 -16 -24 -2 -25C12 -26 24 -16 25 -4C26 2 20 6 0 6C-16 6 -23 5 -24 2Z" fill="#a3a9b2" stroke="#5c6470" stroke-width="2.2"/><path d="M-15 -14C-9 -21 3 -22 9 -18" stroke="#d2d6dc" stroke-width="4.5" fill="none" stroke-linecap="round"/><path d="M5 3C14 1 20 -4 22 -9" stroke="#7e8690" stroke-width="3" fill="none" stroke-linecap="round"/><path d="M-20 -2Q-16 -8 -10 -6" stroke="#7fb06a" stroke-width="3" fill="none" stroke-linecap="round"/>',
    gnome: () => gEl(0, 2, 14, 'fill="#2d4a22" opacity="0.22"') + '<g class="ygs-tip"><ellipse cx="-6" cy="-2" rx="6.5" ry="4" fill="#6b4426"/><ellipse cx="6" cy="-2" rx="6.5" ry="4" fill="#6b4426"/><path d="M-12 -4C-13 -16 -9 -22 0 -22C9 -22 13 -16 12 -4Z" fill="#4f8ee8" stroke="#2c5aa8" stroke-width="1.6"/><path d="M-11.5 -10H11.5" stroke="#6b4426" stroke-width="3"/><rect x="-2.5" y="-12" width="5" height="4" rx="1" fill="#ffd84a"/>'
      + '<path d="M-9 -26C-13 -16 -6 -7 0 -6C6 -7 13 -16 9 -26Z" fill="#ffffff" stroke="#d8d2c6" stroke-width="1.4"/><ellipse cy="-28" rx="8" ry="6.2" fill="#ffd2b0"/><circle cy="-25.5" r="2.8" fill="#ff9a8a"/><path d="M-4.5 -29h2.4M2.1 -29h2.4" stroke="#4a3a2e" stroke-width="1.5" stroke-linecap="round"/><path d="M-10.5 -31C-9 -39 -4 -49 2 -51C3 -44 8 -37 10.5 -31Z" fill="#ff5e6c" stroke="#b8304a" stroke-width="1.6" stroke-linejoin="round"/><path d="M-10 -31.5H10.5" stroke="#b8304a" stroke-width="2" stroke-linecap="round"/></g>',
    hay: () => gEl(4, 2, 28, 'fill="#2d4a22" opacity="0.22"') + '<g class="ygs-pop"><path d="M-24 -26L-12 -34L36 -34L24 -26Z" fill="#fae39a" stroke="#b88a2a" stroke-width="1.6" stroke-linejoin="round"/><path d="M24 -26L36 -34L36 -8L24 0Z" fill="#dcb24e" stroke="#b88a2a" stroke-width="1.6" stroke-linejoin="round"/><rect x="-24" y="-26" width="48" height="26" rx="4" fill="#f2cf6a" stroke="#b88a2a" stroke-width="1.8"/>'
      + '<path d="M-20 -20h12M-4 -18h14M-18 -9h9M2 -7h16M14 -21h7" stroke="#c99a36" stroke-width="1.6" stroke-linecap="round"/><path d="M-9 -26V0M9 -26V0M-3 -34L9 -26M15 -34L27 -26" stroke="#b0453a" stroke-width="2.2"/></g>',
    log: () => { const x = HW * 0.86, a = G3(0, -x, 15), b = G3(0, x, 15), Ln = (p, q, c, w, o) => '<path d="M' + P2(p) + 'L' + P2(q) + '" stroke="' + c + '" stroke-width="' + w + '" stroke-linecap="round"' + (o || '') + '/>';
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
    mud: (it) => '<path d="' + blob(DEF.mud.hs, DEF.mud.hw * HW, 0.18, it.s % 7) + '" fill="#8a5a34" stroke="#6e4426" stroke-width="2"/><path d="' + blob(DEF.mud.hs * 0.55, DEF.mud.hw * HW * 0.5, 0.25, it.s % 5) + '" fill="#6e4426" transform="translate(-6 2)"/>'
      + gEl(-18, -2, 4, 'fill="#a87a4e"') + gEl(14, 4, 3, 'fill="#a87a4e"') + gEl(24, -8, 2.4, 'fill="#c49a6a"'),
    slick: (it) => '<path class="ygs-shim" d="' + blob(DEF.slick.hs, DEF.slick.hw * HW, 0.12, it.s % 9) + '" fill="#8fdcff" stroke="#ffffff" stroke-width="2.5"/><path d="M' + P2(G3(-30, -6)) + 'L' + P2(G3(20, -10)) + 'M' + P2(G3(-14, 10)) + 'L' + P2(G3(30, 6)) + '" stroke="#ffffff" stroke-width="3" stroke-linecap="round" opacity="0.85"/>'
      + '<path class="ygs-tw" d="M0 -9C0.9 -3 3 -1 9 0C3 1 0.9 3 0 9C-0.9 3 -3 1 -9 0C-3 -1 -0.9 -3 0 -9Z" fill="#ffffff" transform="translate(' + P2(G3(8, 2, 6)) + ')"/>',
    // the turbo: four glowing arrows lying in the lane, apart (GOLDAT), no plate under them, so the lane's dashes and the slide's
    // seams go on through it (the user, 2026-12-28); one arrow, each its own element, lit one after the other (goldGlow)
    gold: () => { const c = LOOK[ART.look].turbo || ['#ffd62e', '#fffbe0', '#fff0a0'], ch = (w, k, b, a) => pth([G3(-k / 2 - 9 - b, -w), G3(k / 2 - 9 - b, -w), G3(k / 2 + 9 + b, 0), G3(k / 2 - 9 - b, w), G3(-k / 2 - 9 - b, w), G3(-k / 2 + 9 - b, 0)], a);
      return ch(35, 25, 1, 'fill="' + c[2] + '" opacity="0.45"') + ch(29, 16, 0, 'fill="' + c[0] + '" stroke="' + c[1] + '" stroke-width="1.8" stroke-linejoin="round"'); },
    ramp: (it) => { const w = (it.hw || 0.87) * HW, a = 48, H = 36, h = ds => (ds + a) / (2 * a) * H, ln = 'stroke="#5c3a1c" stroke-width="1.6" stroke-linejoin="round"';
      let s = pth([G3(-a, -w, 0), G3(a, -w, 0), G3(a, -w, H)], 'fill="#8a5428" ' + ln) + pth([G3(a, -w, 0), G3(a, w, 0), G3(a, w, H), G3(a, -w, H)], 'fill="#a86c38" ' + ln) + pth([G3(-a, -w, 0), G3(a, -w, H), G3(a, w, H), G3(-a, w, 0)], 'fill="#e2ad74" ' + ln);
      for (let ds = -a + 16; ds < a - 6; ds += 16) s += '<path d="M' + P2(G3(ds, -w + 1, h(ds))) + 'L' + P2(G3(ds, w - 1, h(ds))) + '" stroke="#b47740" stroke-width="1.4"/>';
      const bw = Math.min(w - 8, 36); s += pth([G3(a - 11, -w, h(a - 11)), G3(a, -w, H), G3(a, w, H), G3(a - 11, w, h(a - 11))], 'fill="#ffd84a"')
        + pth([G3(-17, -bw, h(-17) + 0.5), G3(17, 0, h(17) + 0.5), G3(-17, bw, h(-17) + 0.5), G3(-31, bw, h(-31) + 0.5), G3(2, 0, h(2) + 0.5), G3(-31, -bw, h(-31) + 0.5)], 'fill="#ffffff" opacity="0.9"');
      return s; } };
  // ---------- art: the backyard round the slide ----------
  const tree = (k, c1, c2) => gEl(0, 2, 30 * k, 'fill="#2d4a22" opacity="0.22"') + '<rect x="' + r2(-5 * k) + '" y="' + r2(-38 * k) + '" width="' + r2(10 * k) + '" height="' + r2(40 * k) + '" rx="3" fill="#8a5a34"/>'
    + [[-17, -48, 21], [15, -50, 23], [0, -70, 25], [-4, -46, 18]].map(([x, y, r]) => '<circle cx="' + r2(x * k) + '" cy="' + r2(y * k) + '" r="' + r2(r * k) + '" fill="' + c1 + '"/>').join('') + '<circle cx="' + r2(-7 * k) + '" cy="' + r2(-76 * k) + '" r="' + r2(10 * k) + '" fill="' + c2 + '" opacity="0.9"/><circle cx="' + r2(12 * k) + '" cy="' + r2(-56 * k) + '" r="' + r2(7 * k) + '" fill="' + c2 + '" opacity="0.7"/>';
  const bush = (k, c) => gEl(0, 2, 20 * k, 'fill="#2d4a22" opacity="0.2"') + [[-11, -9, 11], [9, -10, 12], [0, -18, 13]].map(([x, y, r]) => '<circle cx="' + r2(x * k) + '" cy="' + r2(y * k) + '" r="' + r2(r * k) + '" fill="#57a854"/>').join('') + '<circle cx="' + r2(-3 * k) + '" cy="' + r2(-22 * k) + '" r="' + r2(5 * k) + '" fill="#7cc46a"/>'
    + (c ? [[-8, -14], [8, -18], [2, -8]].map(([x, y]) => '<circle cx="' + r2(x * k) + '" cy="' + r2(y * k) + '" r="' + r2(2.6 * k) + '" fill="' + c + '"/>').join('') : '');
  const flowers = (sd) => { const R = rnd(sd); let s = ''; for (let i = 0; i < 5; i++) { const x = (R() - 0.5) * 30, y = (R() - 0.5) * 10, h = 8 + R() * 8, c = ['#ff8fc8', '#fff3a8', '#ffffff', '#d9c8ff', '#ffb0a0'][i % 5];
      s += '<path d="M' + r2(x) + ' ' + r2(y) + 'V' + r2(y - h) + '" stroke="#4f9a3e" stroke-width="1.6"/>'; for (let j = 0; j < 5; j++) s += '<circle cx="' + r2(x + Math.cos(j * 1.2566) * 2.8) + '" cy="' + r2(y - h + Math.sin(j * 1.2566) * 2.8) + '" r="2.2" fill="' + c + '"/>'; s += '<circle cx="' + r2(x) + '" cy="' + r2(y - h) + '" r="1.5" fill="#ffb84a"/>'; } return s; };
  const pinwheel = c => '<path d="M0 0V-40" stroke="#e8e0d4" stroke-width="2.6" stroke-linecap="round"/><g transform="translate(0 -40)"><g class="ygs-spin">' + [0, 90, 180, 270].map((a, i) => '<path transform="rotate(' + a + ')" d="M0 0L0 -12L9 -9Z" fill="' + [c, '#ffffff', c, '#ffd84a'][i] + '" stroke="#4a3a2e" stroke-width="0.8"/>').join('') + '</g><circle r="1.8" fill="#ffd84a"/></g>';
  const sprinkler = () => '<ellipse cy="1" rx="8" ry="3" fill="#2d4a22" opacity="0.25"/><path d="M-3 0V-10H3V0Z" fill="#9aa0a8"/><circle cy="-11" r="3.4" fill="#5cb8ff"/><path class="ygs-spr" d="M0 -12Q-26 -60 -58 -14" stroke="#bfe8ff" stroke-width="3.4" fill="none" stroke-linecap="round" stroke-dasharray="6 9"/><path class="ygs-spr" d="M0 -12Q22 -52 50 -18" stroke="#dff4ff" stroke-width="2.6" fill="none" stroke-linecap="round" stroke-dasharray="5 10"/>';
  const birdhouse = () => '<path d="M0 0V-46" stroke="#a46c3a" stroke-width="4"/><path d="M-10 -46V-62H10V-46Z" fill="#ffb0a0" stroke="#b05a4a" stroke-width="1.4"/><path d="M-13 -60L0 -72L13 -60Z" fill="#7a5ad0" stroke="#4a2e8a" stroke-width="1.4" stroke-linejoin="round"/><circle cy="-54" r="3" fill="#5a3a2a"/>';
  const shed = () => gEl(0, 4, 46, 'fill="#2d4a22" opacity="0.2"') + '<path d="M-34 0V-38H22V0Z" fill="#ffd2a0" stroke="#b07a46" stroke-width="2"/><path d="M22 0V-38L40 -48V-10Z" fill="#e8b67c" stroke="#b07a46" stroke-width="2" stroke-linejoin="round"/><path d="M-40 -36L-6 -62L28 -36Z" fill="#e06a5a" stroke="#9a3a2e" stroke-width="2" stroke-linejoin="round"/><path d="M28 -36L-6 -62L12 -72L46 -46Z" fill="#c85848" stroke="#9a3a2e" stroke-width="2" stroke-linejoin="round"/>'
    + '<rect x="-14" y="-26" width="14" height="26" rx="2" fill="#a46c3a"/><rect x="4" y="-30" width="12" height="10" rx="2" fill="#bfe8ff" stroke="#ffffff" stroke-width="2"/>';
  const haystack = () => gEl(0, 2, 26, 'fill="#2d4a22" opacity="0.2"') + '<path d="M-26 0C-26 -22 -12 -40 0 -40C12 -40 26 -22 26 0Z" fill="#f2cf6a" stroke="#b88a2a" stroke-width="1.8"/><path d="M-14 -10l6 -12M2 -6l3 -16M14 -12l-4 -10M-4 -26l2 -8" stroke="#c99a36" stroke-width="1.6" stroke-linecap="round"/>';
  const sunflower = () => '<path d="M0 0V-48" stroke="#4f9a3e" stroke-width="2.6"/><path d="M0 -20Q8 -26 12 -20Q6 -16 0 -20Z" fill="#57a854"/>' + [...Array(10)].map((_, i) => '<ellipse transform="translate(0 -52) rotate(' + i * 36 + ')" cy="-8" rx="3.4" ry="6" fill="#ffd84a"/>').join('') + '<circle cy="-52" r="6" fill="#8a5a34"/>';
  const lounger = () => gEl(10, 4, 34, 'fill="#2d4a22" opacity="0.18"') + '<path d="M-28 0V-8M28 0V-8M-28 -8H14L30 -30" stroke="#e8e0d4" stroke-width="3" fill="none" stroke-linecap="round" stroke-linejoin="round"/><path d="M-26 -12H14L28 -32" stroke="#5cb8ff" stroke-width="7" fill="none" stroke-linecap="round" stroke-linejoin="round"/><path d="M-20 -12H8" stroke="#ffffff" stroke-width="2" stroke-dasharray="4 4"/>';
  const umbrella = () => '<path d="M0 0V-70" stroke="#e8e0d4" stroke-width="3"/><path d="M-40 -62Q0 -96 40 -62Q30 -66 20 -62Q10 -66 0 -62Q-10 -66 -20 -62Q-30 -66 -40 -62Z" fill="#ff7a8a" stroke="#c8485a" stroke-width="1.6" stroke-linejoin="round"/><path d="M-20 -62Q-12 -84 0 -88M20 -62Q12 -84 0 -88" stroke="#ffffff" stroke-width="5" fill="none" opacity="0.85"/>';
  const ball = () => '<g class="ygs-bob">' + gEl(0, 0, 11, 'fill="#2d4a22" opacity="0.18"') + '<circle cy="-11" r="11" fill="#ffffff" stroke="#c8c0b4" stroke-width="1.4"/><path d="M0 -22A11 11 0 0 1 11 -11L0 -11Z" fill="#ff7a8a"/><path d="M0 0A11 11 0 0 1 -11 -11L0 -11Z" fill="#5cb8ff"/><path d="M-11 -11A11 11 0 0 1 0 -22L0 -11Z" fill="#ffd84a"/><circle cx="-4" cy="-15" r="3" fill="#ffffff" opacity="0.7"/></g>';
  const donut = () => '<g class="ygs-bob">' + gEl(0, 0, 26, 'fill="#ff8fc8" stroke="#d05a98" stroke-width="2"') + gEl(0, -1, 11, 'fill="#4fb4ec"') + gEl(-6, -6, 8, 'fill="#ffffff" opacity="0.4"') + '</g>';
  const fence = (len) => { let s = gEl(len / 2, 3, len * 0.42, 'fill="#2d4a22" opacity="0.12"'); const a = G3(0, 0, 9), b = G3(len, 0, 9), a2 = G3(0, 0, 18), b2 = G3(len, 0, 18);
    s += '<path d="M' + P2(a) + 'L' + P2(b) + 'M' + P2(a2) + 'L' + P2(b2) + '" stroke="#e8dccb" stroke-width="4" stroke-linecap="round"/>'; for (let d = 0; d <= len; d += 14) { const q = G3(d, 0, 0); s += '<path d="M' + r2(q[0] - 3) + ' ' + r2(q[1]) + 'V' + r2(q[1] - 22) + 'L' + r2(q[0]) + ' ' + r2(q[1] - 26) + 'L' + r2(q[0] + 3) + ' ' + r2(q[1] - 22) + 'V' + r2(q[1]) + 'Z" fill="#fffaf2" stroke="#d8c9b0" stroke-width="1"/>'; } return s; };
  const bed = (sd) => '<path d="' + blob(46, 22, 0.12, sd) + '" fill="#a8754a" stroke="#8a5a34" stroke-width="2"/>' + flowers(sd);
  function css() { if (document.getElementById('ygs-css')) return; const st = document.createElement('style'); st.id = 'ygs-css'; st.textContent =
    '.ygs-spin{animation:ygsSpin 1.1s linear infinite;}@keyframes ygsSpin{to{transform:rotate(360deg);}}'
    + '.ygs-spr{animation:ygsSpr .6s linear infinite;}@keyframes ygsSpr{to{stroke-dashoffset:-30;}}'
    + '.ygs-bob{animation:ygsBob 1.8s ease-in-out infinite;}@keyframes ygsBob{50%{transform:translateY(-2.5px);}}'
    + '.ygs-glow{animation:ygsGlow .7s ease-in-out infinite alternate;}@keyframes ygsGlow{to{fill:#fff3b0;}}'
    + '.ygs-shim{animation:ygsShim 1.2s ease-in-out infinite alternate;}@keyframes ygsShim{to{fill:#b6ecff;}}'
    + '.ygs-tw{animation:ygsTw .9s ease-in-out infinite alternate;transform-box:fill-box;transform-origin:center;}@keyframes ygsTw{from{opacity:.3;}to{opacity:1;}}'
    + '.ygs-tip,.ygs-pop{transform-box:fill-box;transform-origin:50% 100%;transition:transform .35s cubic-bezier(.3,1.5,.5,1),opacity .4s;}'
    + '.ygs-hit .ygs-tip{transform:rotate(78deg) translateY(4px);}.ygs-hit .ygs-pop{transform:scale(1.25,0.35);opacity:0.6;}';
    document.head.appendChild(st); }

  YG.add({ id: 'slide', land: true, name: 'Slide & Splash', item: 'Slides', color: '#3fd0c0', icon: ICON, stars: [550, 750, 950], coinK: 0.08,
    hint: 'Drag up or down to switch sides · grab splash slicks + gold arrows · dodge the rest',
    how: ['Slide down the big backyard slide: tap the arrow buttons on the left and right (or swipe, or use the arrow keys) to change lanes.', 'Splash slicks and gold arrows speed you up. Buckets, sand, leaves and mud slow you down. Wooden bumps hop you over logs.', 'At the end you fly off into the kiddie pool: the faster you go, the bigger the splash - your friends get soaked!'],
    options: [{ id: 'orange', label: 'Orange' }, { id: 'rainbow', label: 'Rainbow' }, { id: 'gold', label: 'Gold' }, { id: 'wood', label: 'Wooden' }],
    make(ctx) { { const mk0 = ctx.creature, NOTUBE = (I => { const D = I && I.D; if (!D || !D.arms || D.wing) return null;
  const SMf = x => { x = Math.max(0, Math.min(1, x)); return x * x * (3 - 2 * x); }, RT = 7.2, kx = I.mapHand ? Math.max(0.5, Math.abs(50 - D.arms[0].e[0]) / 18) : (I.hkx || 1), pawY = (D.arms[0].e[1] + D.arms[1].e[1]) / 2;
  let last = {};
  return p => { if (I.E && I.E.armT) I.E.armT.forEach(e => { if (e.style.display !== 'none') e.style.display = 'none'; });
    p = Object.assign({}, p || {}); const LP = I.lastP || {};
    D.arms.forEach(a => { const Lf = a.side < 0, kA = Lf ? 'armL' : 'armR', kX = Lf ? 'hLx' : 'hRx', kY = Lf ? 'hLy' : 'hRy'; if (p[kX] || p[kY]) return;
      const av = (p[kA] || 0) + (LP[kA] || 0) - (last[kA] || 0), wr = SMf(Math.abs(av) / 45), ang = ((Lf ? av : -av) + ((Lf ? 20 : -20) - a.e[4]) * wr) * Math.PI / 180,
        cs = Math.cos(ang), sn = Math.sin(ang), px = a.pivot[0], py = a.pivot[1], vx = a.e[0] - px, vy = a.e[1] - py,
        cx = px + vx * cs - vy * sn + (I.ed || 0) * 0.35 + (I.mapHand ? a.side * 7 * wr : 0), cy = py + vx * sn + vy * cs,
        sx = px - a.side * 1.2, sy = py + 1.5, dx = cx - sx, dy = cy - sy, L = Math.hypot(dx, dy);
      if (L > RT) { const f = RT / L, ox = sx + dx * f - cx, oy = sy + dy * f - cy; p[kX] = ox / kx; p[kY] = I.mapHand && I.toM ? I.toM(0, pawY + oy)[1] - 76 : oy; } });
    last = { armL: p.armL || 0, armR: p.armR || 0 }; return p; }; }); ctx.creature = (k, o) => { const c = mk0.call(ctx, k, o); if (c.I && c.I.D && c.I.D.wing) { const p0 = c.pose.bind(c), ph = Math.random() * 6; c.pose = p => { if (p && (p.armL > 115 || p.armR > 115)) { const f = 80 + 36 * Math.sin(performance.now() / 1000 * 26 + ph); p = Object.assign({}, p); if (p.armL > 115) p.armL = f; if (p.armR > 115) p.armR = f; } return p0(p); }; } else { const NT = c.I ? NOTUBE(c.I) : null; if (NT) { const p0 = c.pose.bind(c); c.pose = p => p0(NT(p)); if (c.I.E && c.I.E.armT) c.I.E.armT.forEach(e => e.style.display = 'none'); } } return c; }; }
      const { bg, fg, W, H } = ctx; css(); let look = ctx.G._opt || 'orange'; setLen(ctx.G._len);
      const slideBg = S('rect', { x: -20, y: -20, width: W + 40, height: H + 40, fill: '#84c35b' }, bg);
      const wL = S('g', {}, bg), gMow = S('g', {}, wL), gLawn = S('g', {}, wL), gLawnFar = S('g', {}, wL); S('defs', {}, bg).innerHTML = '<linearGradient id="ygsSky" x1="0" y1="0" x2="0" y2="1"><stop offset="0" stop-color="#a9dcf7"/><stop offset="1" stop-color="#e6f6fd"/></linearGradient>';
      { let m = ''; for (let s = -3000; s < LONG + 3000; s += 220) m += quad(s, s + 110, -40, 46, 0); S('path', { d: m, fill: '#8ec866' }, gMow); }
      const skyR = S('rect', { x: -20, y: -20, width: W + 40, height: H + 40, fill: 'url(#ygsSky)' }, bg);
      const wB = S('g', {}, bg), gCloud = S('g', {}, wB), gStart = S('g', {}, wB), gGround = S('g', {}, wB), gEnd = S('g', {}, wB), gDecal = S('g', {}, wB), gShadow = S('g', {}, wB), gBack = S('g', {}, wB);
      // the turbo on you: a glow round you (drawn once, then moved and faded). No golden tail behind you: the user, 2026-12-28
      const gAura = S('g', { opacity: 0 }, bg);
      gAura.innerHTML = '<circle r="58" fill="#ffd62e" opacity="0.22"/><circle r="49" fill="#ffe36e" opacity="0.4"/><circle r="40" fill="#fff6c8" opacity="0.6"/>';
      const scB = S('g', { style: 'display:none' }, bg);
      const wF = S('g', {}, fg), gStartF = S('g', {}, wF), gFront = S('g', {}, wF), gNear = S('g', {}, wF), gEndF = S('g', {}, wF), gLawnNear = S('g', { 'data-fade': 'each' }, wF), gCloudF = S('g', {}, wF);
      const scF = S('g', { style: 'display:none' }, fg), speedL = S('g', {}, fg), hud = S('g', {}, fg);
      const meSh = S('ellipse', { rx: r2(20 * EL.kx), ry: r2(20 * EL.ky), fill: '#2a3a20', opacity: 0.22 }, gShadow);
      // ---------- standing things: depth sorted round the creature ----------
      const stands = []; let riderD = 0;
      function sortIn(o, fr) { const par = fr ? gFront : gBack; let ref = null; for (let c = par.firstChild; c; c = c.nextSibling) if (c._d > o.d) { ref = c; break; } o.el._d = o.d; par.insertBefore(o.el, ref); o.fr = fr; }
      function addStand(html, s, l, h) { const el = S('g', { transform: 'translate(' + P2(Wp(s, l, h || 0)) + ')' }); el.innerHTML = html; const o = { el, d: Wp(s, l, 0)[1], fr: null }; stands.push(o); sortIn(o, o.d > riderD); return o; }
      function dropStand(o) { o.el.remove(); const i = stands.indexOf(o); if (i >= 0) stands.splice(i, 1); }
      // ---------- the slide: a narrow chute up on posts, level all the way down the hill (in chunks) ----------
      const chunks = new Map(), Lp = px => px / 52;
      const post = (L, s, l, h0, h1, w) => '<path d="M' + P2(Wp(s, l, h0)) + 'L' + P2(Wp(s, l, h1)) + '" stroke="' + L.postD + '" stroke-width="' + ((w || 6) + 2.4) + '" stroke-linecap="round"/><path d="M' + P2(Wp(s, l, h0)) + 'L' + P2(Wp(s, l, h1)) + '" stroke="' + L.post + '" stroke-width="' + (w || 6) + '" stroke-linecap="round"/>';
      // where the chute's height changes (the way down from the tower, the lip) it's drawn in short steps
      const spans = (a, b) => { const o = []; let s = a; while (s < b) { const e = Math.min(b, s < DS1 + 20 || s > RS - 20 ? s + 24 : b); o.push([s, e]); s = e; } return o; };
      const qh = (a, b, l0, l1, dh) => spans(a, b).map(([x, y]) => quad(x, y, l0, l1, HS(x) + dh, HS(y) + dh)).join('');
      const strip = (a, b, l, h0, h1) => spans(a, b).map(([x, y]) => poly([Wp(x, l, HS(x) + h0), Wp(y, l, HS(y) + h0), Wp(y, l, HS(y) + h1), Wp(x, l, HS(x) + h1)])).join('');
      const edge2 = (a, b, l, dh) => 'M' + P2(Wp(a, l, HS(a) + dh)) + spans(a, b).map(([x, y]) => 'L' + P2(Wp(y, l, HS(y) + dh))).join('');
      function surface(a, b) { const L = LOOK[look]; let d = ''; if (b <= a) return d;
        if (L.bands) { const n = L.bands.length; L.bands.forEach((c, i) => { d += '<path d="' + qh(a, b, -1 + 2 * i / n, -1 + 2 * (i + 1) / n, 0) + '" fill="' + c + '" stroke="' + c + '" stroke-width="0.7"/>'; }); }
        else for (let s = Math.floor(a / 36) * 36; s < b; s += 36) { const x0 = Math.max(s, a), x1 = Math.min(s + 36, b); d += '<path d="' + quad(x0, x1, -1, 1, HS(x0), HS(x1)) + '" fill="' + L.planks[Math.round(s / 36) & 1] + '" stroke="' + L.seam + '" stroke-width="1"/>'; }
        // the gutters along the walls (0.9 to 1 each side: the three lanes 0.6 wide each, as the lanes' middles are 0.6 apart; the
        // user, 2026-12-15), outlined on the chute's side
        if (L.gut) { d += '<path d="' + qh(a, b, -1, -0.9, 0) + qh(a, b, 0.9, 1, 0) + '" fill="' + L.gut + '"/>'; d += '<path d="' + edge2(a, b, -0.9, 0) + edge2(a, b, 0.9, 0) + '" fill="none" stroke="' + (L.ol || '#4b3b22') + '" stroke-opacity="0.55" stroke-width="1.4"/>'; }
        // the lanes: white dashed dividers + arrows down each lane (they also show the speed)
        for (const lb of [-0.3, 0.3]) for (let s = Math.floor(a / 70) * 70; s < b; s += 70) { const x0 = Math.max(s, a), x1 = Math.min(s + 42, b); if (x1 > x0) d += '<path d="' + quad(x0, x1, lb - 0.04, lb + 0.04, HS(x0), HS(x1)) + '" fill="#ffffff" opacity="' + (L.lane || 1) + '"/>'; }
        for (const lc of LANES) for (let s = Math.ceil(a / 210) * 210 + 100; s + 30 < b; s += 210) if (!items.some(q => q.k === 'gold' && q.l === lc && Math.abs(q.s - s) < 140)) d += '<path d="' + poly([Wp(s, lc - 0.22, HS(s)), Wp(s + 22, lc, HS(s + 22)), Wp(s, lc + 0.22, HS(s)), Wp(s - 12, lc + 0.22, HS(s - 12)), Wp(s + 10, lc, HS(s + 10)), Wp(s - 12, lc - 0.22, HS(s - 12))]) + '" fill="#ffffff" opacity="' + (L.arrow || 0.55) + '"/>';
        // ripples every 50 + a seam every 150: what you see rush past
        for (let s = Math.ceil(a / 50) * 50; s < b; s += 50) { const seam = s % 150 === 0; d += '<path d="M' + P2(Wp(s, -1, HS(s))) + 'L' + P2(Wp(s, 1, HS(s))) + '" stroke="' + L.seam + '" stroke-width="' + (seam ? 2.6 : 1.3) + '" opacity="' + (seam ? 0.75 : 0.45) + '"/>'; }
        const R = rnd(Math.round(a) + 7); for (let k = 0; k < 4; k++) { const s = a + R() * (b - a), l = -0.8 + R() * 1.6, e = s + 26 + R() * 20; if (s + 40 < b) d += '<path d="M' + P2(Wp(s, l, HS(s))) + 'L' + P2(Wp(e, l, HS(e))) + '" stroke="' + L.shine + '" stroke-width="2" stroke-linecap="round" opacity="0.5"/>'; }
        return d; }
      // no posts along the run (only the tower stands on the ground). Its shadow on the lawn lies in front of it, not under its
      // edge, so there's grass between the two (two layers = a soft edge, no blur filter)
      const SHL = [-3.05, -1.05];
      const shadow = (a, b) => '<path d="' + quad(a, b, SHL[0] - 0.12, SHL[1] + 0.1, 0) + '" fill="#2a3a20" opacity="0.08"/><path d="' + quad(a, b, SHL[0], SHL[1], 0) + '" fill="#2a3a20" opacity="0.15"/>';
      const farWall = (a, b) => { const L = LOOK[look]; return '<path d="' + strip(a, b, 1, 0, WH) + '" fill="' + L.face + '"/><path d="' + qh(a, b, 1, 1.12, WH) + '" fill="' + L.top + '" stroke="' + L.side + '" stroke-width="1"/>'
        + (L.ol ? '<path d="' + edge2(a, b, 1.12, WH) + '" fill="none" stroke="' + L.ol + '" stroke-opacity="0.5" stroke-width="1.6"/><path d="' + edge2(a, b, 1, WH) + '" fill="none" stroke="' + L.rim + '" stroke-width="1.6" stroke-opacity="0.8"/>' : ''); };
      // the near wall: its outer face down to the chute's underside (a darker band at the bottom: it has a bottom, nothing below it)
      const nearSide = (a, b) => { const L = LOOK[look]; return '<path d="' + strip(a, b, -1.12, -9, WH) + '" fill="' + L.side + '"/><path d="' + strip(a, b, -1.12, -9, -2) + '" fill="' + (L.under || '#000') + '" opacity="' + (L.under ? 1 : 0.12) + '"/>'
        + '<path d="' + qh(a, b, -1.12, -1, WH) + '" fill="' + L.top + '" stroke="' + L.side + '" stroke-width="1"/>'
        + (L.ol ? '<path d="' + edge2(a, b, -1.12, -9) + edge2(a, b, -1.12, WH) + '" fill="none" stroke="' + L.ol + '" stroke-opacity="0.55" stroke-width="1.6"/><path d="' + edge2(a, b, -1, WH) + '" fill="none" stroke="' + L.rim + '" stroke-width="1.8" stroke-opacity="0.85"/>' : ''); };
      // the lawn things: far side under the chute (with the lawn), near side in front of it; sorted by depth among themselves
      function addGround(html, s, l) { const par = l > 0 ? gLawnFar : gLawnNear, d = Wp(s, l, 0)[1], el = S('g', { transform: 'translate(' + P2(Wp(s, l, 0)) + ')' }); el.innerHTML = html; el._d = d;
        let ref = null; for (let c = par.firstChild; c; c = c.nextSibling) if (c._d > d) { ref = c; break; } par.insertBefore(el, ref); return { el }; }
      const ins = (par, el, i) => { el._i = i; let ref = null; for (let c = par.firstChild; c; c = c.nextSibling) if (c._i > i) { ref = c; break; } par.insertBefore(el, ref); return el; };
      // clouds while the chute is high: puffs below it (behind it) both sides, now + then a thin wisp above it (in front)
      const cloud = (k, base) => '<g transform="scale(' + r2(k) + ')"><ellipse cx="0" cy="7" rx="62" ry="15" fill="' + base + '"/>' + [[-36, -2, 19], [-14, -15, 25], [14, -12, 23], [38, -1, 17], [0, 3, 22]].map(([x, y, r]) => '<circle cx="' + x + '" cy="' + y + '" r="' + r + '" fill="#ffffff"/>').join('') + '</g>';
      function buildChunk(i) { const s0 = i * CS, s1 = s0 + CS, R = rnd(1000 + i * 37), sec = secAt(s0); let d = '', dn = '', dc = '', dcf = '';
        const clear = (s, lp) => s < 60 && s > T0 - 170 && lp > -170 && lp < 120;   // the tower's spot
        for (let k = 0; k < 4; k++) { const s = s0 + R() * CS, lp = k > 1 ? -90 - R() * 230 : 90 + R() * 380; if (clear(s, lp)) continue; d += '<path d="' + blob(60 + R() * 60, 30 + R() * 30, 0.15, k + i) + '" transform="translate(' + P2(Wp(s, Lp(lp), 0)) + ')" fill="' + (k & 1 ? '#86cc66' : '#6cb551') + '" opacity="0.55"/>'; }
        for (let k = 0; k < 26; k++) { const s = s0 + R() * CS, lp = k < 11 ? -75 - R() * 260 : 75 + R() * 420, p = Wp(s, Lp(lp), 0), q = 0.8 + R() * 0.5; if (clear(s, lp)) continue; d += '<path d="M' + r2(p[0] - 4 * q) + ' ' + r2(p[1]) + 'l' + r2(2 * q) + ' ' + r2(-7 * q) + 'l' + r2(2 * q) + ' ' + r2(5 * q) + 'l' + r2(2 * q) + ' ' + r2(-8 * q) + 'l' + r2(2 * q) + ' ' + r2(8 * q) + 'Z" fill="#5aa946" opacity="0.8"/>'; }
        for (let k = 0; k < 8; k++) { const s = s0 + R() * CS, lp = R() < 0.4 ? -80 - R() * 230 : 80 + R() * 380, p = Wp(s, Lp(lp), 0), c = ['#ffd1e8', '#fff3a8', '#ffffff', '#d9c8ff'][k % 4]; if (clear(s, lp)) continue; for (let j = 0; j < 5; j++) d += '<circle cx="' + r2(p[0] + Math.cos(j * 1.2566) * 2.4) + '" cy="' + r2(p[1] + Math.sin(j * 1.2566) * 2.4) + '" r="1.8" fill="' + c + '"/>'; }
        if (sec === 'farm') for (let k = 0; k < 2; k++) { const s = s0 + R() * CS, lp = 120 + R() * 200; d += '<path d="' + blob(70, 22, 0.1, k) + '" transform="translate(' + P2(Wp(s, Lp(lp), 0)) + ')" fill="#c9a456" opacity="0.35"/>'; }
        if (s0 < RS && s1 > SD0) d += shadow(Math.max(s0, SD0), Math.min(s1, RS));
        const gl = ins(gLawn, S('g', {}), i); gl.innerHTML = d; d = '';
        if (s0 < RS && s1 > SD0) { const a = Math.max(s0, SD0), b = Math.min(s1, RS); d += surface(a, b) + farWall(a, b); dn += nearSide(a, b); }
        const g = ins(gGround, S('g', {}), i); g.innerHTML = d; const gn = ins(gNear, S('g', {}), i); gn.innerHTML = dn;
        for (let k = 0; k < 5; k++) { const s = s0 + R() * CS, hs = HS(s), far = R() < 0.55, l = far ? 1.7 + R() * 3.6 : -1.8 - R() * 2.8, h = hs - 70 - R() * 200, q = 0.7 + R() * 0.8; if (hs > 240 && h > 60) dc += '<g transform="translate(' + P2(Wp(s, l, h)) + ')">' + cloud(q, '#d6eaf6') + '</g>'; }
        R(); R(); R(); R(); R();
        const gc = ins(gCloud, S('g', {}), i); gc.innerHTML = dc; const gcf = ins(gCloudF, S('g', {}), i); gcf.innerHTML = dcf;
        const st = [], n = 8 + Math.floor(R() * 4); for (let k = 0; k < n; k++) { const s = s0 + R() * CS, far = R() < 0.62, r = R(); let html, lp;
          if (far) { lp = 95 + R() * 380; html = sec === 'farm' ? (r < 0.6 ? sunflower() : tree(0.9, '#57a854', '#7cc46a')) : sec === 'sprinkle' ? (r < 0.45 ? sprinkler() : r < 0.7 ? pinwheel('#5cb8ff') : tree(1, '#4f9e45', '#6cbb5c'))
              : sec === 'garden' ? (r < 0.3 ? birdhouse() : r < 0.55 ? bush(1, '#ff8fc8') : r < 0.65 && lp > 200 ? shed() : tree(1.05, '#57a854', '#7cc46a')) : (r < 0.5 ? tree(0.8 + R() * 0.4, '#57a854', '#7cc46a') : r < 0.75 ? bush(0.9, '#fff3a8') : pinwheel('#ff7a8a')); }
          else { lp = -85 - R() * 30; html = r < 0.45 ? flowers(i * 7 + k) : r < 0.55 ? flowers(i * 7 + k + 3) : r < 0.65 ? pinwheel(['#ff7a8a', '#5cb8ff', '#ffb84a'][k % 3]) : '';
            if (r >= 0.65) { lp = -140 - R() * 180; html = r > 0.9 ? tree(0.8, '#5fb04a', '#7cc46a') : r > 0.8 ? bush(1, sec === 'garden' ? '#ff8fc8' : '#fff3a8') : r > 0.72 ? fence(84 + Math.round(R() * 3) * 14) : bed(i * 5 + k); } }
          if (html && !clear(s, lp)) st.push(addGround(html, s, Lp(lp))); }
        chunks.set(i, { g, gn, gl, gc, gcf, st }); }
      function dropChunk(i) { const c = chunks.get(i); if (!c) return; c.g.remove(); c.gn.remove(); c.gl.remove(); c.gc.remove(); c.gcf.remove(); c.st.forEach(dropStand); chunks.delete(i); }
      function ensure(sc, z) { const a = Math.floor((sc - 700 / z) / CS), b = Math.floor((sc + 1300 / z) / CS); for (const i of [...chunks.keys()]) if (i < a || i > b) dropChunk(i); for (let i = a; i <= b; i++) if (!chunks.has(i)) buildChunk(i); }
      // ---------- the tower at the top (deck level with the chute) + the lip at the end (built once) ----------
      function buildStatic() { const L = LOOK[look]; let b = '', f = '';
        const a = T0, z = SD0, lN = -1.15, lF = 1.15, RT = HT + 56, bar = (pts, w) => '<path d="M' + pts.map(P2).join('L') + '" stroke="' + L.postD + '" stroke-width="' + (w + 2.4) + '" fill="none" stroke-linecap="round" stroke-linejoin="round"/><path d="M' + pts.map(P2).join('L') + '" stroke="' + L.post + '" stroke-width="' + w + '" fill="none" stroke-linecap="round" stroke-linejoin="round"/>';
        b += '<path d="' + quad(a - 14, z + 20, lN - 0.15, lF + 0.15, 0) + '" fill="#2a3a20" opacity="0.16"/>' + post(L, a, lF, 0, RT, 7) + post(L, a, lN, 0, RT, 7) + post(L, z, lF, 0, RT, 7);
        for (let h = 6; h + 80 < HT; h += 92) b += bar([Wp(a, lF, h), Wp(z, lF, h + 80)], 3) + bar([Wp(z, lF, h), Wp(a, lF, h + 80)], 3) + bar([Wp(a, lN, h), Wp(a, lF, h + 80)], 3) + bar([Wp(a, lF, h), Wp(a, lN, h + 80)], 3);
        b += '<path d="' + quad(a, z, lN, lF, HT) + '" fill="' + L.deck + '" stroke="' + L.postD + '" stroke-width="1.5" stroke-linejoin="round"/>'; for (let s = a + 22; s < z - 5; s += 22) b += '<path d="M' + P2(Wp(s, lN, HT)) + 'L' + P2(Wp(s, lF, HT)) + '" stroke="' + L.postD + '" stroke-width="1" opacity="0.45"/>';
        [28, 54].forEach(h => { b += bar([Wp(a, lN, HT + h), Wp(a, lF, HT + h), Wp(z, lF, HT + h)], 4.4); }); for (let l = lN + 0.38; l < lF - 0.1; l += 0.38) b += bar([Wp(a, l, HT), Wp(a, l, HT + 54)], 2.8); for (let s = a + 30; s < z - 8; s += 30) b += bar([Wp(s, lF, HT), Wp(s, lF, HT + 54)], 2.8);
        b += '<circle cx="' + r2(Wp(z, lF, RT + 3)[0]) + '" cy="' + r2(Wp(z, lF, RT + 3)[1]) + '" r="5.5" fill="' + (L.bands ? L.bands[0] : '#ff7a8a') + '" stroke="' + L.postD + '" stroke-width="1.5"/><circle cx="' + r2(Wp(a, lF, RT + 3)[0]) + '" cy="' + r2(Wp(a, lF, RT + 3)[1]) + '" r="5.5" fill="' + (L.bands ? L.bands[4] : '#5cb8ff') + '" stroke="' + L.postD + '" stroke-width="1.5"/>';
        const fp = Wp(a, lN, RT); b += '<path d="M' + P2(fp) + 'V' + r2(fp[1] - 30) + '" stroke="' + L.postD + '" stroke-width="2.2"/><path d="M' + r2(fp[0]) + ' ' + r2(fp[1] - 30) + 'l20 5.5l-20 6.5Z" fill="#ff7a8a" stroke="#c8485a" stroke-width="1.3" stroke-linejoin="round"/>';
        // the lip: the last stretch curves up (far side behind you), its near panel + end face in front
        const N = 12, sAt = j => RS + (LEN - RS) * j / N; let lip = '';
        for (let j = 0; j < N; j++) { const s0 = sAt(j), s1 = sAt(j + 1), h0 = HS(s0), h1 = HS(s1);
          if (L.bands) L.bands.forEach((c, i) => { const n = L.bands.length; lip += '<path d="' + quad(s0, s1, -1 + 2 * i / n, -1 + 2 * (i + 1) / n, h0, h1) + '" fill="' + c + '" stroke="' + c + '" stroke-width="0.8"/>'; });
          else lip += '<path d="' + quad(s0, s1, -1, 1, h0, h1) + '" fill="' + L.planks[j & 1] + '" stroke="' + L.seam + '" stroke-width="1"/>';
          lip += '<path d="M' + P2(Wp(s0, -1, h0)) + 'L' + P2(Wp(s0, 1, h0)) + '" stroke="' + L.seam + '" stroke-width="1.3" opacity="0.35"/>'; }
        const edge = (l, dh) => { const o = []; for (let j = 0; j <= N; j++) o.push(Wp(sAt(j), l, HS(sAt(j)) + dh)); return o; }, rev = q => q.slice().reverse();
        const endArt = () => { const P = (s, l) => Wp(s, l, HS(s) + 0.6), FZ = RS - 1080; let e = '';
          for (let r = 0; r < 2; r++) for (let k = 0; k < 10; k++) e += '<path d="' + poly([P(FZ + r * 26, -1 + k / 5), P(FZ + (r + 1) * 26, -1 + k / 5), P(FZ + (r + 1) * 26, -1 + (k + 1) / 5), P(FZ + r * 26, -1 + (k + 1) / 5)]) + '" fill="' + ((r + k) & 1 ? '#4a1a73' : '#ffffff') + '"/>';
          const pc = q => { const o = []; for (let j = 0; j < q.length; j++) { const A = q[j], B = q[(j + 1) % q.length]; for (let m = 0; m < 4; m++) o.push(P(lerp(A[0], B[0], m / 4), lerp(A[1], B[1], m / 4))); } return o; };   // edges cut so they follow the lip's curve
          for (let s0 = LEN - 246; s0 > FZ + 60; s0 -= 260) e += '<path d="' + poly(pc([[s0, -0.92], [s0 + 170, 0], [s0, 0.92], [s0 + 64, 0.92], [s0 + 234, 0], [s0 + 64, -0.92]])) + '" fill="#ffe14a" stroke="#ffffff" stroke-width="4" stroke-linejoin="round"/>';
          return e; };
        let lipB = shadow(RS, LEN + 10);
        lipB += lip + endArt() + '<path d="' + poly(edge(1, 0).concat(rev(edge(1, WH)))) + '" fill="' + L.face + '"/><path d="' + poly(edge(1, WH).concat(rev(edge(1.12, WH)))) + '" fill="' + L.top + '" stroke="' + L.side + '" stroke-width="1"/>';
        let lipF = '';
        lipF += '<path d="' + poly(edge(-1.12, -9).concat(rev(edge(-1.12, WH)))) + '" fill="' + L.side + '"/><path d="' + poly(edge(-1.12, WH).concat(rev(edge(-1, WH)))) + '" fill="' + L.top + '" stroke="' + L.side + '" stroke-width="1"/>';
        { const hE = HS(LEN), cap = (l0, l1) => '<path d="' + poly([Wp(LEN, l0, hE - 9), Wp(LEN, l1, hE - 9), Wp(LEN, l1, hE + WH), Wp(LEN, l0, hE + WH)]) + '" fill="' + L.side + '" stroke="#000" stroke-opacity="0.12" stroke-width="1.4"/>';
          lipB += '<path d="' + poly([Wp(LEN, -1.12, hE - 9), Wp(LEN, 1.12, hE - 9), Wp(LEN, 1.12, hE), Wp(LEN, -1.12, hE)]) + '" fill="' + L.side + '" stroke="#000" stroke-opacity="0.12" stroke-width="1.4"/><path d="M' + P2(Wp(LEN, -1, hE + 1)) + 'L' + P2(Wp(LEN, 1, hE + 1)) + '" stroke="#ffffff" stroke-width="3" stroke-linecap="round"/>' + cap(1, 1.12);
          lipF += cap(-1.12, -1); }
        gStart.innerHTML = b; gEnd.innerHTML = lipB; gEndF.innerHTML = lipF;
        // the ladder up the near side of the tower (in front of you)
        f += post(L, a, lN, 0, RT, 7) + post(L, z, lN, 0, RT, 7); const lad = s => [Wp(s, lN - 1.0, 0), Wp(s, lN, HT + 18)]; f += bar(lad(-128), 3.8) + bar(lad(-84), 3.8);
        for (let h = 6; h + 80 < HT; h += 92) f += bar([Wp(a, lN, h), Wp(z, lN, h + 80)], 3) + bar([Wp(z, lN, h), Wp(a, lN, h + 80)], 3); for (let k = 1; k <= 38; k++) { const h = k * HT / 39, l = lN - 1.0 + 1.0 * h / (HT + 18); f += bar([Wp(-128, l, h), Wp(-84, l, h)], 3); }
        gStartF.innerHTML = f; }
      // ---------- the run: what's on the slide (two halves: left / right) ----------
      let items = [], nextI = 0, alive = [];
      function gen(seed) { const R = rnd(seed), out = [], SW = ['bucket', 'sand', 'leaves'], OUT = { rock: 1, gnome: 1, hay: 1 }; let sw = 0; const add = (t, s, l, x) => { if (OUT[t]) t = SW[sw++ % 3]; out.push(Object.assign({ t, s, l, hit: 0 }, DEF[t], x)); }, LN = LANES,
          rampRow = s => { const r = R(), n = r < 0.4 ? 1 : r < 0.8 ? 2 : 3, a = Math.floor(R() * (4 - n)); add('ramp', s, (LN[a] + LN[a + n - 1]) / 2, { hw: Math.min(0.95, 1.2 * (0.3 * n - 0.03)), n }); add('log', s + 175, 0); };
        let s = 740;
        while (s < RS - 1150) { const sec = secAt(s), r = R(), ai = Math.floor(R() * 3), A = LN[ai], B = LN[(ai + 1 + Math.floor(R() * 2)) % 3], soft = () => ['sand', 'leaves', 'bucket'][Math.floor(R() * 3)];
          if (sec === 'meadow') { if (r < 0.34) add(soft(), s, A); else if (r < 0.6) add('slick', s, A); else if (r < 0.85) { add(soft(), s, A); add('slick', s + 20, B); } else if (s > 3000) rampRow(s); else add(soft(), s, A); }
          else if (sec === 'garden') { if (r < 0.25) add('gnome', s, A); else if (r < 0.45) { add('gnome', s, A); add('bucket', s + 200, B); } else if (r < 0.6) add('mud', s, A); else if (r < 0.8) { add('slick', s, A); add('gnome', s + 190, A); } else if (r < 0.9) add('gold', s, A); else rampRow(s); }
          else if (sec === 'farm') { if (r < 0.25) add('hay', s, A); else if (r < 0.45) { add('hay', s, A); add('hay', s + 210, B); } else if (r < 0.62) { rampRow(s); } else if (r < 0.78) add('mud', s, A); else if (r < 0.92) { add('hay', s, A); add('slick', s, B); } else { add('hay', s, A); add('gold', s + 160, B); } }
          else if (sec === 'sprinkle') { if (r < 0.28) { add('slick', s, A); add('slick', s + 200, B); } else if (r < 0.45) { add('rock', s, A); add('slick', s, B); } else if (r < 0.62) { add('rock', s, A); add('rock', s + 210, B); } else if (r < 0.74) add('mud', s, A); else if (r < 0.86) add('gold', s, A); else { rampRow(s); } }
          else { if (r < 0.3) { add('rock', s, A); add('gnome', s + 210, B); } else if (r < 0.55) { add('slick', s, A); add('rock', s + 200, A); } else if (r < 0.75) { add('hay', s, A); add('slick', s, B); } else if (r < 0.82) add('mud', s, A); else if (r < 0.92) rampRow(s); else { add('rock', s, A); add('gold', s + 170, B); } }
          s += lerp(600, 470, s / LEN) * (0.88 + R() * 0.3); }
        const GAP = 460, GAPL = 1150, res = []; let rowS = -1e9, sh = 0, aft = 0;
        out.sort((a, b) => a.s - b.s).forEach(q => { q.s += sh; const g = q.s - rowS; if (q.t === 'log') { rowS = q.s; aft = 1; res.push(q); return; } const gp = aft ? GAPL : GAP;
          if (g >= 40 && g < gp) { sh += gp - g; q.s += gp - g; } if (g >= 40) { rowS = q.s; aft = 0; } res.push(q); });
        return res.filter(q => q.s < RS - 1150 && (q.t !== 'slick' || R() < 0.65)); }
      function spawn(it) { ART.look = look; const html = ART[it.t](it);
        if (it.k === 'gold') { it.els = GOLDAT.map(d => { const e = S('g', { transform: 'translate(' + P2(Wp(it.s + d, it.l, HS(it.s + d))) + ')', opacity: 0.6 }, gDecal); e.innerHTML = html; return e; }); alive.push(it); return; }
        if (it.flat) { it.el = S('g', { transform: 'translate(' + P2(Wp(it.s, it.l, HS(it.s))) + ')' }, gDecal); it.el.innerHTML = html; }
        else { it.o = addStand(html, it.s, it.l, HS(it.s)); it.el = it.o.el; } alive.push(it); }
      function despawn(it) { if (it.els) it.els.forEach(e => e.remove()); if (it.o) dropStand(it.o); else if (it.el) it.el.remove(); it.el = it.o = it.els = null; }
      // the turbo's arrows: a light running down them, the way you go; once you've had it they flash and go out (each drawn once, only faded)
      function goldGlow(t, dt) { for (const q of alive) { if (!q.els) continue; if (q.hit) q.gone = Math.min(1, (q.gone || 0) + dt * 2.2);
          for (let i = 0; i < 4; i++) { const u = q.hit ? 0 : ((t / 720 - i * 0.2) % 1 + 1) % 1, o = Math.round((q.hit ? 1 - 0.85 * q.gone : 0.72 + 0.28 * Math.pow(Math.max(0, Math.cos(u * TAU)), 1.5)) * 20) / 20; if (q['o' + i] !== o) { q['o' + i] = o; q.els[i].setAttribute('opacity', o); } } } }
      // what you run into during the turbo is thrown off the slide (moved, never drawn again)
      const flung = []; function fling(q, side) { if (!q.o || !q.el) return; q.o.d = 1e9; const V = (st.v + 62 * st.sur) * KV + 230; flung.push({ q, u: 0, p: Wp(q.s, q.l, HS(q.s)), vx: F[0] * V + side * 60, vy: F[1] * V - 520 - Math.random() * 90, r: (Math.random() < 0.5 ? -1 : 1) * (420 + Math.random() * 240) }); }
      function flingAll(dt) { for (let i = flung.length - 1; i >= 0; i--) { const f = flung[i], e = f.q.el; f.u += dt; if (!e || f.u > 0.95) { if (e) e.setAttribute('opacity', 0); flung.splice(i, 1); continue; }
          e.setAttribute('transform', 'translate(' + r2(f.p[0] + f.vx * f.u) + ' ' + r2(f.p[1] + f.vy * f.u + 520 * f.u * f.u) + ') rotate(' + r2(f.r * f.u) + ')'); e.setAttribute('opacity', r2(cl((0.95 - f.u) / 0.3, 0, 1))); } }
      function feed(sc, z) { const lo = sc - 700 / z, hi = sc + 1300 / z; while (nextI < items.length && items[nextI].s < hi) { if (items[nextI].s > lo) spawn(items[nextI]); nextI++; }
        for (let i = alive.length - 1; i >= 0; i--) if (alive[i].s < lo) { despawn(alive[i]); alive.splice(i, 1); } }
      // ---------- HUD: the speed meter (bottom left, under the left arrow) ----------
      const sp = S('g', { transform: 'translate(66 ' + (H - 58) + ')' }, hud); S('g', { transform: 'translate(0 0)' }, sp).innerHTML = '<defs><linearGradient id="ygsW1" x1="0" y1="0" x2="0" y2="1"><stop offset="0" stop-color="rgb(248,220,174)"/><stop offset="0.5" stop-color="rgb(217,160,102)"/><stop offset="1" stop-color="rgb(168,110,58)"/></linearGradient><linearGradient id="ygsW2" x1="0" y1="0" x2="0" y2="1"><stop offset="0" stop-color="rgb(242,204,152)"/><stop offset="0.5" stop-color="rgb(222,170,112)"/><stop offset="1" stop-color="rgb(196,140,82)"/></linearGradient></defs><rect x="-52" y="-47" width="104" height="72" rx="24" fill="#6b4426"/><rect x="-52" y="-50" width="104" height="72" rx="24" fill="url(#ygsW1)" stroke="#6b4426" stroke-width="1.5"/><rect x="-48.5" y="-46.5" width="97" height="65" rx="20.5" fill="url(#ygsW2)"/><rect x="-34" y="-46.5" width="68" height="1.5" fill="#ffffff" opacity="0.55"/>';   // (the hub's wooden plaque, 2026-12-14)
      // the speed's arc as Squishdoku's plush bar (the user, 2026-12-15: its texture): its drop, the brown ring, the white piping, the
      // groove; the plush fill (its colour by the speed), white stitching along it and a shine
      const ARC = 'M-36 4A36 36 0 0 1 36 4', arcL = Math.PI * 36, arc = (st, w, o) => S('path', Object.assign({ d: ARC, fill: 'none', stroke: st, 'stroke-width': w, 'stroke-linecap': 'round' }, o || {}), sp);
      arc('rgba(60,30,10,0.35)', 15, { transform: 'translate(0 2)' }); arc('#6b4426', 15); arc('#ffffff', 12); arc('#6b4426', 9); arc('#7a4e2c', 7.5);
      const spArc = arc('#3aa774', 7.5, { 'stroke-dasharray': '0 999' }), spSt = arc('#ffffff', 1, { 'stroke-dasharray': '0 999', 'stroke-opacity': 0.8 }), spSh = S('path', { d: 'M-33.5 2A33.5 33.5 0 0 1 33.5 2', fill: 'none', stroke: '#ffffff', 'stroke-width': 1.8, 'stroke-linecap': 'round', 'stroke-opacity': 0.45, 'stroke-dasharray': '0 999' }, sp);
      const spTx = S('text', { y: 0, 'text-anchor': 'middle', 'font-family': 'Fredoka, sans-serif', 'font-weight': 700, 'font-size': 25, fill: '#5b3418' }, sp); spTx.textContent = '0';
      S('text', { y: 15, 'text-anchor': 'middle', 'font-family': 'Nunito, sans-serif', 'font-weight': 800, 'font-size': 9.5, fill: '#7a4a22', 'letter-spacing': 1 }, sp).textContent = 'KM/H';
      const tierG = S('g', { transform: 'translate(0 36)' }, sp); S('rect', { x: -48, y: -8, width: 96, height: 20, rx: 10, fill: '#6b4426', opacity: 0.55 }, tierG); const tierR = S('rect', { x: -48, y: -10, width: 96, height: 20, rx: 10, fill: '#5fb8ff', stroke: '#ffffff', 'stroke-width': 2 }, tierG), tierTx = S('text', { y: 4.5, 'text-anchor': 'middle', 'font-family': 'Fredoka, sans-serif', 'font-weight': 700, 'font-size': 12, fill: '#ffffff' }, tierG);
      let spK = -1, spAt = -1e9; function meter(v) { const k = Math.round(v); if (k === spK || (k && tNow - spAt < 125 && tNow >= spAt)) return; spK = k; spAt = tNow; const tr = tierOf(k);
        const fl = r2(arcL * cl(k / 110, 0, 1)); spArc.setAttribute('stroke-dasharray', fl + ' 999'); spArc.setAttribute('stroke', k < 42 ? '#3aa774' : k < 60 ? '#2fa9c4' : k < 80 ? '#f0a020' : k < 100 ? '#f06a30' : '#e8407e');
        let sd = ''; for (let q = 3; q + 3 < fl; q += 5.4) sd += r2(Math.min(3, fl - q - 3)) + ' 2.4 '; spSt.setAttribute('stroke-dasharray', (sd || '0 ') + '999'); spSh.setAttribute('stroke-dasharray', r2(Math.max(0, fl * 0.93 - 4)) + ' 999');
        spTx.textContent = String(k); if (tierTx.textContent !== tr[1]) { tierTx.textContent = tr[1]; tierR.setAttribute('fill', k < 42 ? '#5fb8ff' : k < 60 ? '#3c9fdc' : k < 80 ? '#2ba7a6' : k < 100 ? '#ff8a4a' : '#e0408a'); } }
      const nStreak = [...Array(16)].map((_, i) => S('path', { d: 'M0 0H100', stroke: i < 9 ? '#ffffff' : '#ffe36e', 'stroke-width': 3.2, 'stroke-linecap': 'round', fill: 'none', opacity: 0 }, speedL));   // (moved, never drawn again)
      // speed: lines streaming past (more, longer, brighter the faster you go) + wind dashes round you
      const NLINES = 0, lines = []; for (let i = 0; i < NLINES; i++) lines.push({ e: S('path', { stroke: '#ffffff', 'stroke-width': i % 3 ? 2.2 : 3.2, 'stroke-linecap': 'round', opacity: 0 }, speedL), x: Math.random() * W, y: Math.random() * H, n: 0.6 + Math.random() * 0.8, near: i < 6 });
      const flash = S('rect', { x: -10, y: -10, width: W + 20, height: H + 20, fill: '#ffffff', opacity: 0, 'pointer-events': 'none' }, fg);
      // ---------- the wind / sliding sound: rises in pitch + volume with your speed ----------
      let AU = null;
      function windOn() { try { if (localStorage.getItem('yardgames.v1.mute') === '1') return; } catch (e) {} if (AU) return;
        try { const AC = window.AudioContext || window.webkitAudioContext, c = new AC(), n = c.sampleRate * 2, b = c.createBuffer(1, n, c.sampleRate), d = b.getChannelData(0); for (let i = 0; i < n; i++) d[i] = Math.random() * 2 - 1;
          const src = c.createBufferSource(); src.buffer = b; src.loop = true; const f = c.createBiquadFilter(); f.type = 'bandpass'; f.Q.value = 0.9; const g = c.createGain(); g.gain.value = 0; src.connect(f); f.connect(g); g.connect(c.destination); src.start(); AU = { c, f, g, src }; } catch (e) { AU = null; } }
      function windSet(v, on) { if (!AU) return; const t = AU.c.currentTime; AU.f.frequency.setTargetAtTime(260 + v * 13, t, 0.12); AU.g.gain.setTargetAtTime(on ? cl((v - 15) / 110, 0.02, 0.2) : 0, t, on ? 0.15 : 0.35); }
      function windOff() { if (!AU) return; const a = AU; AU = null; try { a.g.gain.setTargetAtTime(0, a.c.currentTime, 0.1); setTimeout(() => { try { a.src.stop(); a.c.close(); } catch (e) {} }, 500); } catch (e) {} }
      // ---------- your creature ----------
      const me = ctx.creature(ctx.playerKey, { yaw: 58 }); me.depth(0);   // depth 0: stays under the fg layer (the chute's near wall, the pool's front + its water hide your bottom)
      const C0 = [165, 135], C1 = [140, 132], RIDE0 = [213, 155], RIDE1 = [198, 152], Z0 = 0.86; let tNow = 0, friends = null, pool = null, dive = null; const WINGED = !!(me.I && me.I.D && me.I.D.wing), HUP = q => WINGED ? { armL: 78 + 38 * Math.sin(q * 26), armR: 78 + 38 * Math.sin(q * 26) } : { armL: 150 + 12 * Math.sin(q * 13), armR: 150 - 12 * Math.sin(q * 13 + 0.6) };
      const st = { off: 0, phase: 'ready', s: ST0, l: 0, tgt: 0, h: HS(ST0), ha: 0, vh: 0, v: 0, top: 0, z: Z0, lc: 0, sc: ST0, cx: RIDE0[0], cy: RIDE0[1], stun: 0, boostT: 0, punch: 0, mud: 0, key: 0, t0: 0, yaw: 58, boosts: 0, bonks: 0, shake: 0, toldPool: 0, lipV: 0, k: 0, trail: 0, bot: 0, botT: 0, sparkT: 0 };
      const scr = (s, l, h) => { const p = Wp(s, l, h); return [st.tx + st.z * p[0], st.ty + st.z * p[1]]; };
      let pad = null;
      function padOn(on) { if (on && !pad) { pad = ctx.D('div', { cls: 'ygs-pad', style: 'position:absolute;inset:0;pointer-events:none;z-index:7' }, ctx.crl.parentNode);
          [[-1, 'left:3.5%', 'M15 5L8 12L15 19'], [1, 'right:3.5%', 'M9 5L16 12L9 19']].forEach(([d, side, path]) => {
            const b = ctx.D('div', { cls: 'ygs-btn', style: 'position:absolute;top:calc(50% - 9cqh);' + side + ';width:18cqh;height:18cqh;border-radius:50%;pointer-events:auto;touch-action:none;cursor:pointer;-webkit-tap-highlight-color:transparent;background:rgba(255,255,255,0.82);border:0.9cqh solid #4a1a73;box-shadow:0 0.9cqh 0 #4a1a73;display:flex;align-items:center;justify-content:center;transition:transform 0.08s' }, pad);
            b.innerHTML = '<svg viewBox="0 0 24 24" style="width:62%;height:62%;pointer-events:none"><path d="' + path + '" fill="none" stroke="#4a1a73" stroke-width="3.8" stroke-linecap="round" stroke-linejoin="round"/></svg>';
            b.addEventListener('pointerdown', e => { e.preventDefault(); e.stopPropagation(); if (st.phase !== 'ride') return; lane(d); b.style.transform = 'translateY(0.7cqh) scale(0.92)'; setTimeout(() => { b.style.transform = ''; }, 120); });
            ['pointerup', 'pointermove', 'click', 'touchstart'].forEach(ev => b.addEventListener(ev, e => e.stopPropagation())); }); }
        if (pad) pad.style.display = on ? '' : 'none'; }
      // how often the rigs are drawn (OPTIMIZATION.md): `n` friends' frames apart, taking turns, yours `m` (moving and turning go on every frame); 0: the friends held still
      let warm = 0; function pace(n, m) { const P = window.__ygPace; if (n && P) { n = Math.floor(P / 10); m = P % 10; } friends.forEach((f, i) => { const I = f.c.I; if (I) { I.sqHold = !n; I.sqEvery = n || 2; I.sqK = i; } }); if (me.I) { me.I.sqEvery = m || 1; me.I.sqK = 0; } }
      function lane(d) { const o = st.lane; st.lane = cl(st.lane + d, 0, 2); st.tgt = LANES[st.lane]; if (st.lane !== o && st.phase === 'ride') { const p = scr(st.s, st.l, st.h); ctx.burst(p[0] - 14, p[1] + 6, 'drop', 5, { col: '#ffffff', v: 90 }); } }
      function reset() { setLen(ctx.G._len); Object.assign(st, { lane: 1, lv: 0, phase: 'ready', s: ST0, l: 0, tgt: 0, h: HS(ST0), ha: 0, vh: 0, v: 0, top: 0, lc: 0, sc: ST0, stun: 0, boostT: 0, punch: 0, nitro: 0, inv: 0, sur: 0, mud: 0, boosts: 0, bonks: 0, shake: 0, toldPool: 0, k: 0, fan: 0 });
        flung.length = 0;        alive.forEach(despawn); alive = []; items = gen(1234 + Math.floor(Math.random() * 9000)); nextI = 0; for (const i of [...chunks.keys()]) dropChunk(i); buildStatic(); me.hide(false); me.play('idle'); }
      // ---------- input: drag (up / right = far side, down / left = near side) ----------
      let drag = null; const api = {
        option(id) { look = id; for (const i of [...chunks.keys()]) dropChunk(i); buildStatic(); },
        start() { look = ctx.G._opt || look; reset(); st.phase = 'ride'; st.t0 = tNow; ctx.hint(''); padOn(1); SFX.whoosh(); windOn(); setTimeout(() => st.phase === 'ride' && ctx.toast('Tap the arrows or swipe to change lanes', W / 2, H - 70, '#ffffff'), 900); },
        down(p) { drag = { x: p.x, y: p.y, l: st.tgt }; }, move(p) { if (!drag) return; const d = (p.x - drag.x) - (p.y - drag.y); if (Math.abs(d) > 26) { lane(d > 0 ? 1 : -1); drag.x = p.x; drag.y = p.y; } }, up() { drag = null; },
        key(k, dn) { const d = (k === 'ArrowUp' || k === 'ArrowRight' || k === 'w' || k === 'd') ? 1 : (k === 'ArrowDown' || k === 'ArrowLeft' || k === 's' || k === 'a') ? -1 : 0; if (!d) return; if (dn) lane(d); return true; },
        _state: () => ({ phase: st.phase, s: Math.round(st.s), l: +st.l.toFixed(2), v: +st.v.toFixed(1), h: Math.round(st.h), top: Math.round(st.top), boosts: st.boosts, bonks: st.bonks, t: +((tNow - st.t0) / 1000).toFixed(1), k: +st.k.toFixed(2), lip: Math.round(st.lipV), z: +st.z.toFixed(2) }),
        _bot(k) { st.bot = k; }, _setV(v) { st.v = v; st.top = Math.max(st.top, v); }, _items: () => items.map(q => [q.t, Math.round(q.s), +q.l.toFixed(2)]), _look: () => look,
        // (yard-test turbo: a thing put in your lane `ds` ahead, the turbo's time left set, the skid of a hit let go)
        _put(t, ds, inv) { const q = Object.assign({ t, s: st.s + ds, l: st.tgt }, DEF[t]); st.inv = inv; st.stun = 0; st.mud = 0; st.ha = 0; st.vh = 0; items = items.filter(x => x.s < st.s - 200); alive.filter(x => x.s >= st.s - 200).forEach(despawn); alive = alive.filter(x => x.s < st.s - 200); items.push(q); nextI = items.length - 1; feed(st.sc, st.z); return 1; }, _turbo: () => [st.inv, st.sur, st.stun, st.mud],
        _ff(sec) { const n = Math.round(sec * 60), tr = tNow - st.off; for (let i = 0; i < n; i++) { st.off += 1000 / 60; api.update(1 / 60, tr); } return api._state(); },
        celebrate(s) { me.play(s >= 2 ? 'happy' : 'idle'); if (friends) friends.forEach(f => f.c.play(s >= 2 ? 'happy' : 'idle')); },
        destroy() { windOff(); },
        update(dt, t) { t += st.off; tNow = t; const L = LOOK[look]; let E = { sit: 1, armL: 64, armR: 64, lean: -0.3, smile: 0.7 };
          if (st.phase === 'ride' || st.phase === 'ramp') {
            VB = 40 + 32 * cl(st.s / LEN, 0, 1); if (st.bot) botSteer(t); if (st.key) st.tgt = cl(st.tgt + st.key * 2.4 * dt, -LMAX, LMAX);
            const w = (st.stun > 0 ? 9 : 17) * L.steer, nn = Math.max(1, Math.ceil(dt / 0.008)), hh = dt / nn; for (let i = 0; i < nn; i++) { st.lv = (st.lv || 0) + (w * w * (st.tgt - st.l) - 2 * w * (st.lv || 0)) * hh; st.l += st.lv * hh; } st.steer = cl(st.lv / 4.2, -1, 1);
            // speed: scoot to the edge of the deck, then gravity takes you to VB + 8 at least; extra speed bleeds off slowly; mud drags
            if (st.s < SD0) st.v = Math.min(14, st.v + 30 * dt); else if (st.v < VB + 8 && st.s < 1000) st.v = Math.min(VB + 8, st.v + 34 * dt); else st.v = Math.max(VMIN, st.v);
            if (st.mud > 0) { st.v = Math.max(VMIN, st.v - 24 * dt); st.mud -= dt; } st.v = Math.min(VMAX, st.v); st.top = Math.max(st.top, st.v);
            // the turbo (the four arrows): TURBO s of rushing down far faster than your speed says, eased in and out; nothing slows you while it lasts (hits)
            st.inv = Math.max(0, (st.inv || 0) - dt);
            st.ps = st.s; st.s += (st.v + Math.max((st.nitro || 0) > 0 ? 26 * (st.nk || 1) * Math.pow(st.nitro, 1.5) : 0, Math.min(62, 172 - st.v) * (st.sur || 0))) * KV * dt; st.stun = Math.max(0, st.stun - dt); st.boostT = Math.max(0, st.boostT - dt); st.nitro = Math.max(0, (st.nitro || 0) - dt); st.punch = Math.max(0, st.punch - dt * 2.5);
            // hops off the wooden bumps (ha = height over the chute)
            if (st.phase === 'ride' && (st.ha > 0 || st.vh > 0)) { st.vh -= GA * dt; st.ha += st.vh * dt; if (st.ha <= 0) { st.ha = 0; st.vh = 0; st.v += 2; ctx.burst(...scr(st.s, st.l, HS(st.s)), 'drop', 6, { col: '#ffffff', v: 70 }); SFX.tap(); } }
            if (st.s >= RS && st.phase === 'ride') { padOn(0); st.phase = 'ramp'; st.ha = 0; st.vh = 0; }
            st.h = HS(st.s) + st.ha;
            if (!st.toldPool && st.s > RS - 2140) { st.toldPool = 1; ctx.toast('Almost there! Go go go!', W / 2, 84, '#ffe36e'); }
            hits();
            if (st.s >= LEN) launch(); }
          { const on = st.inv > 0.45 && (st.phase === 'ride' || st.phase === 'ramp'); st.sur = lerp(st.sur || 0, on ? 1 : 0, 1 - Math.exp(-dt * (on ? 8 : 3.4))); if (st.sur < 0.004) st.sur = 0; }
          if (st.phase === 'fly') { st.s += st.vs * dt; st.vh -= GF * dt; st.h += st.vh * dt; const p = scr(st.s, st.l, st.h); if ((p[1] < -90 || t - st.tf > 1300) && !st.tr) transition(); }
          // pose: the faster you go, the further you lean back, arms swept back, eyes squinting into the wind
          const fast = cl((st.v - 55) / 50, 0, 1);
          if (!warm && st.phase === 'ride') { warm = 1; pace(0); friends.forEach(f => f.c.hide(true)); }
          if (st.phase === 'ready') E = { sit: 1, armL: 50 + 20 * Math.sin(t / 260), armR: 50 + 20 * Math.sin(t / 260 + 1.4), lean: -0.2, smile: 0.8, sq: 0.03 * Math.sin(t / 180) };
          else if (st.phase === 'ride' || st.phase === 'ramp') {
            const sw = st.steer || 0; E = { sit: 1, armL: 60 + sw * 25 + fast * 70, armR: 60 - sw * 25 + fast * 70, lean: -0.35 - (st.v - VB) / 120, smile: 0.7, open: 0.25 + fast * 0.5, close: fast * 0.35, tilt: -sw * 13 + Math.sin(t / 37) * fast * 2.5, ly: -0.3, lx: 0.6 };
            if (st.s < SD0) Object.assign(E, { armL: 20 + 22 * Math.sin(t / 90), armR: 20 - 22 * Math.sin(t / 90), lean: 0.3, smile: 0.9, sq: 0.04 * Math.sin(t / 90) });
            if (st.boostT > 0 || st.ha > 4) Object.assign(E, { armL: 158, armR: 152, hap: 1, open: 0.85, smile: 1, close: 0 });
            if (st.inv > 0) Object.assign(E, HUP(t / 1000), { hap: 1, open: 1, smile: 1, close: 0, lean: -0.9, sq: -0.05 + 0.03 * Math.sin(t / 45), tilt: -sw * 13 + Math.sin(t / 52) * 4 });
            if (st.stun > 0) { const u = st.stun / 0.6; Object.assign(E, { tilt: Math.sin(t / 40) * 12 * u, sq: 0.1 * u, armL: 110, armR: 40, open: 0.5, hap: 0, smile: 0, close: 0 }); }
            if (st.mud > 0) Object.assign(E, { armL: 30, armR: 30, smile: 0, open: 0.2 }); }
          else if (st.phase === 'fly') { const q = (t - st.tf) / 1000; E = { sit: 0.3, ...HUP(q), open: 0.9, hap: 1, smile: 1, lean: -0.5, footL: 3 + 5 * Math.sin(q * 19), footR: 3 - 5 * Math.sin(q * 19) }; }
          if (st.phase === 'dive') { if (dive) dive.update(dt, t); return; } if (st.phase === 'pool') { pool.update(dt, t); return; }
          me.pose(E); st.yaw = lerp(st.yaw, 58 + (st.phase === 'ride' ? cl(st.steer || 0, -1, 1) * 6 : 0), 1 - Math.exp(-dt * 6)); me.yaw(st.yaw);
          camera(dt, t); place(t, dt); hud_(dt, t); windSet(st.v + 50 * st.sur, st.phase === 'ride' || st.phase === 'ramp');
        } };
      function botSteer(t) { if (t - st.botT < 120 - st.bot * 60) return; st.botT = t; const sk = st.bot, ahead = 290 + sk * 370; let best = st.tgt, bs = -1e9;
        for (const c of LANES) { let sc = -Math.abs(c - st.l) * 0.6;
          for (const q of alive) { const ds = q.s - st.s; if (ds < -10 || ds > ahead || q.hit) continue; const near = Math.abs(c - q.l) < q.hw + RW + 0.03, w = 1 - ds / ahead * 0.5;
            if (near) sc += (st.inv > 0.3 && q.k !== 'gold' && q.k !== 'boost' ? 0 : q.k === 'hard' ? -10 : q.k === 'soft' ? -6 : q.k === 'mud' ? -7 : q.k === 'gold' ? 9 : q.k === 'boost' ? 7 : q.k === 'ramp' ? 8 : 0) * w; }
          if (sc > bs) { bs = sc; best = c; } }
        if (Math.random() < sk) { st.tgt = best; st.lane = LANES.indexOf(best); } }
      function hits() { const L = LOOK[look];
        const sP = Math.min(st.ps || st.s, st.s); for (const q of alive) { const bo = q.k === 'boost' || q.k === 'gold'; if (q.hit || q.s < sP - q.hs - 10 || q.s > st.s + q.hs + 10 || Math.abs(q.l - st.l) > q.hw + RW + (bo ? 0.06 : 0)) continue; if (st.ha > (bo ? 12 : q.hh - 2) && q.k !== 'ramp') continue;
          const p = scr(st.s, st.l, st.h);
          if (q.k === 'ramp') { if (st.ha < 8) { q.hit = 1; st.vh = 470; st.ha = Math.max(st.ha, 1); SFX.boing(); ctx.toast('Hop!', p[0], p[1] - 70, '#ffffff'); } continue; }
          q.hit = 1;
          if (q.k === 'boost' || q.k === 'gold') { const dv = (q.k === 'gold' ? 12 : 6) * L.boost * cl(1.2 - st.v / 125, 0.6, 1); st.v += dv; st.boostT = 1; st.punch = 1; st.nitro = 1; st.nk = q.k === 'gold' ? 1 : 0.65; st.shake = Math.max(st.shake, q.k === 'gold' ? 4 : 2.5); st.boosts++; SFX.whoosh(); if (q.k === 'gold') { SFX.pop(); st.inv = TURBO; st.mud = 0; st.stun = 0; st.shake = 7; }
            ctx.toast((q.k === 'gold' ? 'Turbo! +' : 'Splash! +') + Math.round(dv), p[0] + 20, p[1] - 80, q.k === 'gold' ? '#ffe36e' : '#bfe8ff', q.k === 'gold'); ctx.burst(p[0], p[1] - 10, q.k === 'gold' ? 'star' : 'drop', 14, { v: 160, spread: 2.4 }); if (q.el) q.el.style.opacity = 0.45; continue; }
          // the turbo: nothing slows you, stuns you or pushes you; what stood in the way flies off
          if (st.inv > 0) { if (q.k === 'mud') { SFX.pop(); ctx.burst(p[0], p[1] - 6, 'dust', 10, { col: '#8a5a34', v: 150 }); continue; }
            SFX.pop(); st.shake = Math.max(st.shake, 4); ctx.toast('Smash!', p[0] + 20, p[1] - 80, '#ffe36e'); ctx.burst(p[0] + 14, p[1] - 24, 'star', 8, { v: 210, spread: 2.6 }); fling(q, st.l > q.l ? -1 : 1); continue; }
          if (q.k === 'mud') { st.mud = 0.55; st.bonks++; SFX.thud(); ctx.toast('Mud!', p[0] + 20, p[1] - 80, '#e2b98a'); ctx.burst(p[0], p[1] - 6, 'dust', 10, { col: '#8a5a34', v: 90 }); continue; }
          const hard = q.k === 'hard', dv = (hard ? 9 + 0.25 * Math.max(0, st.v - VB) : 5 + 0.16 * Math.max(0, st.v - VB)) * L.hit, v0 = st.v; st.v = Math.max(VMIN, st.v - dv); st.stun = hard ? 0.6 : 0.35; st.bonks++; st.shake = hard ? 7 : 3.5; st.lv = (st.lv || 0) + (st.l > q.l ? 2.4 : -2.4);
          if (hard) { SFX.thud(); me.play('surprised'); setTimeout(() => st.phase === 'ride' && me.play('idle'), 650); } else SFX.pop();
          ctx.toast((hard ? 'Bonk!' : 'Oof!') + (v0 - st.v >= 0.5 ? ' -' + Math.round(v0 - st.v) : ''), p[0] + 20, p[1] - 80, '#ffb0a0'); ctx.burst(p[0], p[1] - 30, hard ? 'star' : 'dust', hard ? 8 : 9, { v: 110, col: q.t === 'sand' ? '#f1d48a' : q.t === 'leaves' ? '#ff9a3a' : q.t === 'hay' ? '#f2cf6a' : undefined });
          if (q.el && q.t !== 'rock' && q.t !== 'log') q.el.classList.add('ygs-hit'); } }
      // ---------- the end: off the lip, up and out of sight -> the kiddie pool scene ----------
      function launch() { st.phase = 'fly'; st.lipV = st.v; st.tf = tNow; const vs = st.v * KV; st.vs = vs * 0.45; st.vh = 360 + 0.35 * vs; st.h = HS(LEN);
        SFX.boing(); SFX.whoosh(); const p = scr(st.s, st.l, st.h); ctx.burst(p[0], p[1], 'drop', 16, { v: 170 }); const tr = tierOf(st.v); ctx.toast(Math.round(st.v) + ' km/h!', W / 2, 96, tr[2], true);
        if (Math.round(st.v) >= 75) setTimeout(() => st.phase === 'fly' && ctx.toast('Wheee!', W / 2, 150, '#ffffff'), 250);
        windSet(st.v, false); }
      // the white fades off the new scene; in the Unity app only once its pictures are there (window.__ygBusy: something in view still to be drawn; 0.7 s at most): the pool came in without its pool and with half a fence
      function unflash(ms) { const t1 = performance.now(); let n = 0, t2 = 0; const out = () => { const now = performance.now(); if (!t2) { if (window.__ygBusy !== undefined && now - t1 < 700 && (++n < 4 || window.__ygBusy)) return requestAnimationFrame(out); t2 = now; }
        const v = 1 - (now - t2) / ms; flash.setAttribute('opacity', r2(Math.max(0, v))); if (v > 0) requestAnimationFrame(out); }; requestAnimationFrame(out); }
      function transition() { st.tr = 1; const t0 = performance.now(); SFX.whoosh();
        const fade = () => { const u = (performance.now() - t0) / 160; flash.setAttribute('opacity', r2(Math.min(1, u))); if (u < 1) return requestAnimationFrame(fade);
          // swap scenes under the white
          [slideBg, wL, skyR, wB, wF, speedL, hud].forEach(e => e.style.display = 'none'); stands.length = 0; scB.style.display = ''; scF.style.display = '';
          windOff(); if (Math.round(st.lipV) >= 90) { dive = diveScene(); st.phase = 'dive'; } else { pool = poolScene(); st.phase = 'pool'; }
          unflash(320); };
        requestAnimationFrame(fade); }
      // ---------- sounds of the landing: a falling whistle, yelps (own little synth; off when the yard games are muted) ----------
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
        const cloud = '<g fill="#ffffff"><circle cx="-26" cy="4" r="18"/><circle cx="0" cy="-8" r="25"/><circle cx="27" cy="2" r="19"/><circle cx="10" cy="10" r="18"/><circle cx="-12" cy="11" r="16"/></g>';
        const layer = (n, par, s0, s1, o, spd) => { const L = []; for (let j = 0; j < n; j++) { const e = S('g', { opacity: o }, par), s = r2(s0 + R() * (s1 - s0)); e.innerHTML = cloud; L.push({ e, s, x: (j + R()) / n * W, y: R() * (H + 300) - 150, spd: spd * (0.8 + R() * 0.4) }); } return L; };
        const far = layer(9, gB, 0.5, 0.9, 0.55, 260), mid = layer(5, gB, 1.2, 1.8, 0.85, 760), near = layer(3, gF, 2.6, 3.6, 0.5, 1700);
        me.hide(false); me.yaw(0); me.depth(0); me.play('idle'); ctx.timer(''); beep(1700, 520, 1.45, 0.07, 'sine', 0, 'whoosh');
        return { update(dt, t) { const u = (t - T0) / DUR, q = (t - T0) / 1000, acc = 1 + 1.2 * cl((u - 0.75) / 0.25, 0, 1);
            [far, mid, near].forEach(L => L.forEach(c => { c.y -= c.spd * acc * dt; if (c.y < -220) { c.y = H + 160 + R() * 120; c.x = R() * W; } c.e.setAttribute('transform', 'translate(' + r2(c.x) + ' ' + r2(c.y) + ') scale(' + c.s + ')'); }));
            // in from the top, hang mid-screen while the sky rushes past, then drop out of the bottom faster and faster
            const y = u < 0.18 ? lerp(-130, H * 0.56, 1 - Math.pow(1 - u / 0.18, 2)) : u > 0.8 ? H * 0.56 + Math.pow(cl((u - 0.8) / 0.2, 0, 1), 2) * (H * 0.6 + 170) : H * 0.56 + 6 * Math.sin(q * 9);
            me.set(W / 2 + 10 * Math.sin(q * 3) + (Math.random() - 0.5) * 3, y + (Math.random() - 0.5) * 3, 150); me.rot(5 * Math.sin(q * 4), 50, 60);
            me.pose({ ...HUP(q), footL: 3 + 5 * Math.sin(q * 19), footR: 3 - 5 * Math.sin(q * 19), wide: 1, open: 0.9, bristle: 1, earL: 18 * Math.sin(q * 40), earR: -18 * Math.sin(q * 40), sq: -0.06 });
            if (u >= 1 && !done) { done = true; const t0 = performance.now();
              const fade = () => { const w = (performance.now() - t0) / 110; flash.setAttribute('opacity', r2(Math.min(1, w))); if (w < 1) return requestAnimationFrame(fade);
                gB.remove(); gF.remove(); me.rot(0); dive = null; pool = poolScene(); st.phase = 'pool';
                unflash(280); };
              requestAnimationFrame(fade); } } }; }
      // ---------- the kiddie pool, side on: the backyard's blue + white three-ring pool, three friends, your creature dropping in from the sky ----------
      function poolScene() { const k = st.k = cl((st.lipV - 25) / 85, 0, 1.15), v = st.lipV, tr = tierOf(v), pts = Math.round(v) * 10;
        const PX = 390, PY = 244, RX = 186, RY = 44, TB = 19, IR = 24, WY = PY + 9, LX = 370;   // pool centre / rim top / radii / tube height / crown width / water line / where you land
        const ell = (cx, cy, rx, ry, a) => '<ellipse cx="' + r2(cx) + '" cy="' + r2(cy) + '" rx="' + r2(rx) + '" ry="' + r2(ry) + '" ' + a + '/>';
        let b = '<defs><linearGradient id="ygpSky" x1="0" y1="0" x2="0" y2="1"><stop offset="0" stop-color="#6fc0ff"/><stop offset="0.7" stop-color="#c4e8ff"/><stop offset="1" stop-color="#e6f6ff"/></linearGradient>'
          + '<linearGradient id="ygpGr" x1="0" y1="0" x2="0" y2="1"><stop offset="0" stop-color="#9fdc6e"/><stop offset="1" stop-color="#5aaa48"/></linearGradient><linearGradient id="ygpW" x1="0" y1="0" x2="0" y2="1"><stop offset="0" stop-color="#a6ecff"/><stop offset="1" stop-color="#3ea8ea"/></linearGradient>'
          + '<linearGradient id="ygpBl" x1="0" y1="0" x2="0" y2="1"><stop offset="0" stop-color="#6cbcff"/><stop offset="0.45" stop-color="#2a86e6"/><stop offset="1" stop-color="#1a5fb0"/></linearGradient><linearGradient id="ygpWt" x1="0" y1="0" x2="0" y2="1"><stop offset="0" stop-color="#ffffff"/><stop offset="0.5" stop-color="#f2f6fb"/><stop offset="1" stop-color="#c9d6e6"/></linearGradient>'
          + '<linearGradient id="ygpSp" x1="0" y1="0" x2="0" y2="1"><stop offset="0" stop-color="#ffffff"/><stop offset="0.55" stop-color="#dff4ff"/><stop offset="1" stop-color="#8fd6ff"/></linearGradient><radialGradient id="ygpSun" cx="50%" cy="50%" r="50%"><stop offset="0" stop-color="#fffbe0"/><stop offset="0.5" stop-color="#ffe680" stop-opacity="0.7"/><stop offset="1" stop-color="#ffe680" stop-opacity="0"/></radialGradient></defs>';
        b += '<rect x="-20" y="-20" width="' + (W + 40) + '" height="260" fill="url(#ygpSky)"/><circle cx="676" cy="56" r="70" fill="url(#ygpSun)"/><circle cx="676" cy="56" r="24" fill="#fff3a0"/>';
        [[110, 58, 0.9], [300, 38, 0.65], [520, 74, 0.75], [760, 30, 0.55]].forEach(([x, y, s]) => { b += '<g transform="translate(' + x + ' ' + y + ') scale(' + s + ')" fill="#ffffff" opacity="0.95"><circle cx="-26" cy="4" r="18"/><circle cx="0" cy="-8" r="25"/><circle cx="27" cy="2" r="19"/><circle cx="10" cy="10" r="18"/><circle cx="-12" cy="11" r="16"/></g>'; });
        // trees behind the fence, the white picket fence, the lawn
        [[30, 1.1], [130, 0.85], [250, 1.0], [540, 0.9], [650, 1.15], [760, 0.9]].forEach(([x, s]) => { b += '<g transform="translate(' + x + ' 196) scale(' + s + ')"><rect x="-6" y="-60" width="12" height="62" rx="3" fill="#8a5a34"/><circle cx="-22" cy="-70" r="28" fill="#57a854"/><circle cx="20" cy="-74" r="30" fill="#57a854"/><circle cx="0" cy="-98" r="32" fill="#6cbb5c"/><circle cx="-10" cy="-106" r="13" fill="#8fd47a" opacity="0.85"/></g>'; });
        b += '<rect x="-20" y="166" width="' + (W + 40) + '" height="6" fill="#f3e8da"/><rect x="-20" y="188" width="' + (W + 40) + '" height="6" fill="#f3e8da"/>'; for (let x = -10; x < W + 20; x += 20) b += '<path d="M' + x + ' 210V164L' + (x + 7) + ' 156L' + (x + 14) + ' 164V210Z" fill="#fffaf2" stroke="#e2cfb8" stroke-width="1"/>';
        b += '<rect x="-20" y="206" width="' + (W + 40) + '" height="' + (H - 186) + '" fill="url(#ygpGr)"/>'; for (let i = 0; i < 9; i++) b += '<path d="M' + (i * 100 - 60) + ' ' + (H + 10) + 'L' + (i * 100 + 10) + ' 206H' + (i * 100 + 50) + 'L' + (i * 100 - 10) + ' ' + (H + 10) + 'Z" fill="#ffffff" opacity="0.05"/>';
        const R = rnd(42); for (let i = 0; i < 70; i++) { const x = R() * W, y = 212 + R() * (H - 212), q = 0.7 + (y - 206) / 150; b += '<path d="M' + r2(x - 3 * q) + ' ' + r2(y) + 'l' + r2(2 * q) + ' ' + r2(-7 * q) + 'l' + r2(2 * q) + ' ' + r2(5 * q) + 'l' + r2(2 * q) + ' ' + r2(-8 * q) + 'l' + r2(2 * q) + ' ' + r2(8 * q) + 'Z" fill="#4f9a3e" opacity="0.55"/>'; }
        [[60, 214], [200, 212], [470, 213], [600, 214], [720, 212]].forEach(([x, y], i) => { for (let j = 0; j < 6; j++) { const fx = x + j * 9 - 22, fy = y - 6 - (j % 2) * 5; b += '<path d="M' + fx + ' ' + (y + 2) + 'V' + fy + '" stroke="#4f9a3e" stroke-width="1.6"/><circle cx="' + fx + '" cy="' + fy + '" r="3.2" fill="' + ['#ff8fc8', '#fff3a8', '#ffffff', '#d9c8ff', '#ffb0a0'][(i + j) % 5] + '"/>'; } });
        // props: a striped towel, flip-flops, the garden hose snaking to the pool, a sun lounger
        b += '<g transform="translate(250 350) rotate(-4)"><rect x="-46" y="-12" width="92" height="26" rx="4" fill="#ffffff"/><path d="M-46 -6H46M-46 4H46" stroke="#ff7a8a" stroke-width="5"/></g><g fill="#ffd84a" stroke="#d09a20" stroke-width="1.2"><ellipse cx="36" cy="350" rx="9" ry="4.5"/><ellipse cx="56" cy="353" rx="9" ry="4.5"/></g>';
        b += '<path d="M-10 300C40 312 70 290 110 296S196 262 212 240" fill="none" stroke="#3a9a4a" stroke-width="6" stroke-linecap="round"/><path d="M-10 300C40 312 70 290 110 296S196 262 212 240" fill="none" stroke="#6fcf6a" stroke-width="2" stroke-linecap="round" opacity="0.7"/>';
        b += '<g transform="translate(742 302)"><path d="M-44 0V-10M44 0V-10M-44 -10H18L40 -38" stroke="#e8e0d4" stroke-width="3.4" fill="none" stroke-linecap="round" stroke-linejoin="round"/><path d="M-42 -14H18L38 -40" stroke="#5cb8ff" stroke-width="9" fill="none" stroke-linecap="round" stroke-linejoin="round"/></g>';
        // the pool, back: its shadow, the crown ring all round, the dark inner wall, the water (caustics, prints), the duck + the beach ball afloat
        b += '<g id="ygpFlood"></g>'; b += ell(PX + 6, PY + 3 * TB + 6, RX + 18, RY * 0.7, 'fill="#2a4a20" opacity="0.22"');
        b += '<path d="M' + (PX - RX) + ' ' + PY + 'A' + RX + ' ' + RY + ' 0 1 1 ' + (PX + RX) + ' ' + PY + 'A' + RX + ' ' + RY + ' 0 1 1 ' + (PX - RX) + ' ' + PY + 'Z" fill="#3f9af0"/>' + ell(PX, PY - 3, RX - 9, RY - 4, 'fill="none" stroke="#9ad6ff" stroke-width="3" opacity="0.6"');
        b += ell(PX, PY + 2, RX - IR, RY - 7, 'fill="#1b5fae"');
        const water = S('g', {}); water.innerHTML = ell(PX, WY, RX - IR - 3, RY - 13, 'fill="url(#ygpW)"') + [[-70, -4], [40, 6], [-10, -8], [80, -2], [-40, 8]].map(([x, y], i) => '<path d="M' + (PX + x - 16) + ' ' + (WY + y) + 'q8 -4 16 0t16 0" stroke="#ffffff" stroke-width="2" fill="none" opacity="0.6" stroke-linecap="round" class="ygs-bob" style="animation-delay:' + (i * 0.3) + 's"/>').join('')
          + '<g opacity="0.35" transform="translate(' + (PX + 60) + ' ' + (WY + 4) + ')"><path d="M-4.2 0Q-1 -3 3 0Q-1 3 -4.2 0Z" fill="#ff8a3a" transform="scale(1.6)"/></g><g opacity="0.35" transform="translate(' + (PX - 90) + ' ' + (WY + 2) + ') scale(1.5)"><path d="M0 -3.6L1 -1.2L3.5 -1.1L1.5 0.6L2.2 3.1L0 1.7L-2.2 3.1L-1.5 0.6L-3.5 -1.1L-1 -1.2Z" fill="#ffd23a"/></g>';
        const duck = '<g class="ygs-bob"><ellipse cx="0" cy="2" rx="13" ry="4" fill="#1a5fb0" opacity="0.25"/><path d="M-12 -2Q-12 -12 0 -12Q8 -12 10 -6Q12 -2 6 0H-8Q-12 0 -12 -2Z" fill="#ffd84a" stroke="#d09a20" stroke-width="1.2"/><circle cx="4" cy="-17" r="7" fill="#ffd84a" stroke="#d09a20" stroke-width="1.2"/><path d="M10 -17l6 1l-6 3Z" fill="#ff8a3a"/><circle cx="6" cy="-19" r="1.3" fill="#2a1a10"/><path d="M-8 -6q5 -3 9 0" stroke="#e8b82a" stroke-width="1.5" fill="none"/></g>';
        const ballS = '<g class="ygs-bob" style="animation-delay:.6s"><circle cy="-10" r="11" fill="#ffffff" stroke="#c8c0b4" stroke-width="1.2"/><path d="M0 -21A11 11 0 0 1 11 -10L0 -10Z" fill="#ff7a8a"/><path d="M0 1A11 11 0 0 1 -11 -10L0 -10Z" fill="#5cb8ff"/><path d="M-11 -10A11 11 0 0 1 0 -21L0 -10Z" fill="#ffd84a"/></g>';
        const duckG = S('g', { transform: 'translate(' + (PX - 112) + ' ' + (WY + 2) + ')' }), ballG = S('g', { transform: 'translate(' + (PX + 122) + ' ' + (WY + 2) + ')' }); duckG.innerHTML = duck; ballG.innerHTML = ballS;
        scB.innerHTML = b; const waterW = S('g', { 'clip-path': 'url(#ygpOp)' }); { const oc = S('clipPath', { id: 'ygpOp' }, S('defs', {}, scB)); S('ellipse', { cx: PX, cy: PY + 2, rx: RX - IR, ry: RY - 7 }, oc); scB.appendChild(waterW); waterW.appendChild(water); } const flood = S('ellipse', { rx: 440, ry: 64, fill: '#8fd6ff', stroke: '#ffffff', 'stroke-width': 3, opacity: 0 }, scB.querySelector('#ygpFlood'));
        // front (over anyone in the pool): the splash, the crown's front half, the three tubes (blue / white with fish + starfish / blue), spills, puddles
        // the water in front of you + the friend in the pool: the same water, clipped below the waterline, so only your upper body shows above it
        const YW = WY + 2, splG = S('g', {}, scF), wc = S('clipPath', { id: 'ygpWc' }, S('defs', {}, scF)); S('rect', { x: -20, y: YW, width: W + 40, height: H }, wc);
        const waterF = water.cloneNode(true); waterF.setAttribute('clip-path', 'url(#ygpWc)'); scF.appendChild(waterF);
        const ringG = S('g', {}, scF), rings = [LX, 506, 274].map(x => S('ellipse', { cx: x, cy: YW + 1, rx: 32, ry: 6.5, fill: 'none', stroke: '#ffffff', 'stroke-width': 2.4, opacity: 0, class: 'ygs-bob' }, ringG));
        scF.appendChild(duckG); scF.appendChild(ballG);
        const front = S('g', {}, scF), spillG = S('g', {}, scF); let f = '';
        f += '<path d="M' + (PX - RX) + ' ' + PY + 'A' + RX + ' ' + RY + ' 0 0 0 ' + (PX + RX) + ' ' + PY + 'L' + (PX + RX - IR) + ' ' + (PY + 2) + 'A' + (RX - IR) + ' ' + (RY - 7) + ' 0 0 1 ' + (PX - RX + IR) + ' ' + (PY + 2) + 'Z" fill="#3f9af0"/>';
        f += '<path d="M' + (PX - RX + 8) + ' ' + (PY + 6) + 'A' + (RX - 8) + ' ' + (RY - 2) + ' 0 0 0 ' + (PX + RX - 8) + ' ' + (PY + 6) + '" fill="none" stroke="#9ad6ff" stroke-width="3" opacity="0.7"/>';
        [['url(#ygpBl)', 0], ['url(#ygpWt)', 1], ['url(#ygpBl)', 2]].forEach(([c, j]) => { const yt = PY + 4 + j * TB, yb = yt + TB;
          f += '<path d="M' + (PX - RX) + ' ' + yt + 'A' + RX + ' ' + RY + ' 0 0 0 ' + (PX + RX) + ' ' + yt + 'L' + (PX + RX) + ' ' + yb + 'A' + RX + ' ' + RY + ' 0 0 1 ' + (PX - RX) + ' ' + yb + 'Z" fill="' + c + '" stroke="' + (j === 1 ? '#c9d6e6' : '#1a5fb0') + '" stroke-width="1"/>'
            + '<circle cx="' + (PX - RX) + '" cy="' + (yt + TB / 2) + '" r="' + (TB / 2) + '" fill="' + c + '"/><circle cx="' + (PX + RX) + '" cy="' + (yt + TB / 2) + '" r="' + (TB / 2) + '" fill="' + c + '"/>'
            + '<path d="M' + (PX - RX + 12) + ' ' + (yt + 5) + 'A' + (RX - 12) + ' ' + RY + ' 0 0 0 ' + (PX + RX - 12) + ' ' + (yt + 5) + '" fill="none" stroke="#ffffff" stroke-width="2.6" opacity="' + (j === 1 ? 0.9 : 0.45) + '"/>'; });
        // fish + starfish printed round the white tube
        [-0.75, -0.42, -0.1, 0.22, 0.55, 0.85].forEach((u, i) => { const x = PX + u * RX * 0.92, y = PY + 4 + TB * 1.5 + RY * Math.sqrt(1 - u * u * 0.85) * 0.98, sc = 1.25 * Math.sqrt(1 - u * u * 0.7);
          f += '<g transform="translate(' + r2(x) + ' ' + r2(y) + ') scale(' + r2(sc) + ')">' + (i % 2 ? '<path d="M0 -3.6L1 -1.2L3.5 -1.1L1.5 0.6L2.2 3.1L0 1.7L-2.2 3.1L-1.5 0.6L-3.5 -1.1L-1 -1.2Z" fill="#ffd23a" stroke="#e8a81a" stroke-width="0.3"/>' : '<path d="M-4.2 0Q-1 -3 3 0Q-1 3 -4.2 0Z" fill="#ff8a3a"/><path d="M2.6 0L5.6 -2.2V2.2Z" fill="#ff8a3a"/><circle cx="-2.2" cy="-0.5" r="0.45" fill="#1d2a3a"/>') + '</g>'; });
        f += '<circle cx="' + (PX + RX * 0.7) + '" cy="' + (PY + 4 + TB * 0.5 + RY * 0.7) + '" r="2.6" fill="#f6f9fc" stroke="#9aa1ad" stroke-width="0.8"/>';
        front.innerHTML = f;
        // people: three friends (left + right on the grass, one sitting in the pool), you up in the sky
        const spots = [{ x: 136, y: 342, side: -1, in: 0 }, { x: 650, y: 342, side: 1, in: 0 }, { x: 506, y: WY + 36, side: 1, in: 1, ri: 1 }, { x: 274, y: WY + 36, side: -1, in: 1, ri: 2 }];
        friends.forEach((fr, i) => Object.assign(fr, spots[i], { size: 128, wet: 0, hitAt: Infinity, knock: 0, rot: 0, dx: 0, dy: 0, dripT: 0 }));
        pace(3, 2); friends.forEach(fr => { fr.c.hide(false); fr.c.yaw(fr.in ? 0 : fr.side < 0 ? 22 : -22); fr.c.set(fr.x, fr.y, fr.size); fr.c.depth(0); fr.c.play('idle'); });
        me.yaw(0); me.rot(0); me.depth(0); me.hide(false); me.play('idle');
        rings[1].setAttribute('opacity', 0.85); rings[2].setAttribute('opacity', 0.85);
        const vr = Math.round(v), LV = vr >= 100 ? 2 : vr >= 80 ? 1 : 0, BIG = vr >= 90, PLAY = 1300, T0p = tNow, noticeAt = T0p + PLAY, fallAt = noticeAt + [800, 1100, 1400][LV], hitAt = fallAt + 560, FX0 = BIG ? LX - 330 : LX, meXA = t => lerp(FX0, LX, cl((t - fallAt) / (hitAt - fallAt), 0, 1)),
          UPL = (lx, ly) => ({ lx, ly, hyaw: 0.45 * lx, pitch: 0.55 * cl(-ly, 0, 1), htilt: -14 * cl(-ly, 0, 1) }), fx = { ring: [], drop: [], sheets: [], spills: [] };
        const r4 = x => Math.round(x * 1e4) / 1e4, at = (e, x, y, sx, sy) => e.setAttribute('transform', 'translate(' + r2(x) + ' ' + r2(y) + ') scale(' + r4(sx) + ' ' + r4(sy) + ')');   // (an ellipse placed and sized by its transform: its picture is moved, not drawn again)
        const pre = preScene(LV), BIGs = BIG ? bigScene() : null;
        let hit = false;
        // ---- the splash: solid blue water, deep-blue outline, light core, white highlights ----
        const WO = '#1a5fb0', WB = '#46aef0', WL = '#a6e3ff', km = Math.min(k, 1.1), HSTOP = 0.06 + 0.06 * km, H1 = 26 + 130 * km, R1 = 30 + 92 * Math.min(k, 1.05), H2 = k < 0.2 ? 0 : 40 + 215 * Math.min(k, 1.15), WC = 20 + 34 * km;
        const CV = Math.round(v) >= 90 ? 1 : 0, LENS = CV <= 0 && Math.round(v) >= 80, T2 = 0.16, HOLD = T2 + 0.42 + 0.16 + (CV >= 1 ? 0.78 + 0.08 * km : CV > 0 ? 0.25 : 0), T3 = HOLD + (CV >= 1 ? 0.22 : 0.3), POP = (H2 > 0 ? T3 + 0.52 : 0.45) + HSTOP, Rq = rnd(7);
        const ringL = S('g', {}, splG), jetG = S('g', {}, splG), dropG = S('g', {}, scF);
        // foam: the white plate that pops out on impact, and the foam left on the water
        const foam = S('path', { fill: '#ffffff', stroke: WL, 'stroke-width': 1.5, opacity: 0 }, ringL), foamPatch = S('ellipse', { rx: 100, ry: 21, fill: '#ffffff', opacity: 0 }, ringL);
        { let d = ''; for (let i = 0; i < 16; i++) { const a = i / 16 * TAU, r = i % 2 ? 0.62 : 1; d += (i ? 'L' : 'M') + r2(Math.cos(a) * r * 100) + ' ' + r2(Math.sin(a) * r * 26); } foam.setAttribute('d', d + 'Z'); }
        const srings = [0, 0.32, 1.0].map(d0 => ({ d0, e: S('ellipse', { rx: 140, ry: 28, fill: 'none', stroke: '#ffffff', 'stroke-width': 2.6, opacity: 0 }, ringL) }));
        const minis = [...Array(12)].map(() => ({ e: S('ellipse', { rx: 23, ry: 6.4, fill: 'none', stroke: '#ffffff', 'stroke-width': 2.4, opacity: 0 }, ringL), t0: -9 }));
        const splats = [...Array(12)].map(() => ({ e: S('ellipse', { rx: 9, ry: 3, fill: WL, stroke: WB, 'stroke-width': 1.2, opacity: 0 }, ringL), t0: -9 }));
        // drops: round blobs with an outline and a highlight, stretched along their flight while fast
        const drops = [...Array(Math.round(30 + 110 * km))].map(() => { const g = S('g', { style: 'display:none' }, dropG); g.innerHTML = '<circle r="5" fill="' + WB + '" stroke="' + WO + '" stroke-width="1.5"/><circle r="1.6" cx="-1.6" cy="-1.6" fill="#ffffff"/>'; return { g, on: 0 }; });
        const spawn = (x, y, vx, vy, r, ly, ns) => { const q = drops.find(d => !d.on); if (!q) return; Object.assign(q, { on: 1, x, y, vx, vy, ly, ns }); q.g.style.display = ''; r = r < 5 ? Math.round(r * 2) / 2 : Math.round(r); if (q.r === r) return; q.r = r;   /* (a few sizes: each is drawn once and shared) */ q.g.firstChild.setAttribute('r', r); const h = q.g.lastChild; h.setAttribute('r', r2(r * 0.32)); h.setAttribute('cx', r2(-r * 0.35)); h.setAttribute('cy', r2(-r * 0.35)); };
        const inPool = (x, y) => Math.abs(x - PX) < RX - IR - 8 && y < WY + 28;
        let su = 0;
        const land = (x, y) => { const L2 = inPool(x, y) ? minis : splats, q = L2.find(o => su - o.t0 > 0.9) || L2[0]; Object.assign(q, { t0: su, x, y }); };
        // the crowns: a ring of wall, its far half (inside face, light) behind the jet, its near half (outside face) in front
        const crowns = [{ t0: 0, H: H1 * (CV >= 1 ? 0.7 : 1), R: R1, n: 11, out: 0, on: 1 }, { t0: T3, H: H1 * 0.45, R: R1 * 0.72, n: 8, out: 0, on: H2 > 0, sp: 1.4 }].map(c => Object.assign(c, {
          b: S('path', { fill: WL, stroke: WO, 'stroke-width': 2.2, 'stroke-linejoin': 'round' }, jetG), f: S('path', { fill: WB, stroke: WO, 'stroke-width': 2.2, 'stroke-linejoin': 'round' }, jetG), hl: S('path', { fill: 'none', stroke: '#ffffff', 'stroke-width': 2.6, 'stroke-linecap': 'round', 'stroke-linejoin': 'round', opacity: 0.9 }, jetG) }));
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
        const colE = S('path', { fill: WB, stroke: WO, 'stroke-width': 2.4, 'stroke-linejoin': 'round' }, jetG), colC = S('path', { fill: WL }, jetG), colH = S('path', { fill: 'none', stroke: '#ffffff', 'stroke-width': 3, 'stroke-linecap': 'round', opacity: 0.9 }, jetG);
        crowns.slice().reverse().forEach(c => jetG.insertBefore(c.b, jetG.firstChild)); crowns.forEach(c => { jetG.appendChild(c.f); jetG.appendChild(c.hl); });   // (back walls, the jet, front walls)
        let headOut = 0;
        const colD = (h, wb, wn, rh, dx) => { rh = Math.min(rh, h / 2.6); const yc = -h + rh, yn = yc + rh * 0.7, X = x => r2(LX + dx + x), Y = y => r2(WY + y);
          return 'M' + X(-wb) + ' ' + Y(0) + 'C' + X(-wb * 0.55) + ' ' + Y(-h * 0.15) + ' ' + X(-wn) + ' ' + Y(-h * 0.42) + ' ' + X(-wn) + ' ' + Y(yn) + 'C' + X(-wn) + ' ' + Y(yn - rh * 0.3) + ' ' + X(-rh) + ' ' + Y(yc + rh * 0.3) + ' ' + X(-rh) + ' ' + Y(yc)
            + 'A' + r2(rh) + ' ' + r2(rh) + ' 0 0 1 ' + X(rh) + ' ' + Y(yc) + 'C' + X(rh) + ' ' + Y(yc + rh * 0.3) + ' ' + X(wn) + ' ' + Y(yn - rh * 0.3) + ' ' + X(wn) + ' ' + Y(yn) + 'C' + X(wn) + ' ' + Y(-h * 0.42) + ' ' + X(wb * 0.55) + ' ' + Y(-h * 0.15) + ' ' + X(wb) + ' ' + Y(0) + 'Z'; };
        function colUpd(w) { if (H2 <= 0 || w < 0) return;
          const up = 1 - Math.pow(1 - cl(w / 0.42, 0, 1), 3), fall = cl((w - HOLD + T2) / 0.45, 0, 1), wob = w > 0.42 && w < HOLD - T2 ? Math.sin(w * 34) * 3 : 0, h = H2 * up * (1 - fall * fall) + wob;
          if (w >= HOLD - T2 && !headOut) { headOut = 1; const rh = WC * 0.7; spawn(LX, WY - H2 + rh, (Rq() - 0.5) * 30, -90 - 60 * km, rh, WY + 4); for (let i = 0; i < 6 + 8 * km; i++) spawn(LX + (Rq() - 0.5) * WC, WY - H2 + rh, (Rq() - 0.5) * (160 + 200 * km), -(60 + Rq() * 200), 2.5 + Rq() * 3.5, WY - 10 + Rq() * 40); }
          if (h < 4) { colE.setAttribute('d', ''); colC.setAttribute('d', ''); colH.setAttribute('d', ''); return; }
          const wb = WC * (1.1 + 0.7 * fall), wn = WC * 0.56 * (1 - 0.25 * fall), rh = headOut ? wn * 0.95 : WC * 0.7;
          colE.setAttribute('d', colD(h, wb, wn, rh, 0)); colC.setAttribute('d', colD(h * 0.92, wb * 0.4, wn * 0.38, rh * 0.42, -wn * 0.2));
          colH.setAttribute('d', 'M' + r2(LX - wn * 0.62) + ' ' + r2(WY - h * 0.2) + 'L' + r2(LX - wn * 0.62) + ' ' + r2(WY - h + rh * 2.2)); }
        // a rainbow in the spray after a tidal wave
        const bow = k >= 0.88 ? S('g', { opacity: 0 }, scB) : null; if (bow) bow.innerHTML = ['#ff8a8a', '#ffc46a', '#fff07a', '#8fe07a', '#7ac8ff', '#b49cff'].map((c, i) => '<path d="M' + (LX - 300 + i * 9) + ' ' + (WY - 10) + 'A' + (300 - i * 9) + ' ' + (210 - i * 7) + ' 0 0 1 ' + (LX + 300 - i * 9) + ' ' + (WY - 10) + '" fill="none" stroke="' + c + '" stroke-width="9" stroke-opacity="0.55"/>').join('');
        if (bow) scB.insertBefore(bow, waterW);
        function splashUpd(u, dt) { const w = u - HSTOP; su = u;
          // impact: the foam plate (shown through the freeze), then it spreads + fades into foam on the water
          const fo = u < HSTOP ? cl(u / 0.03, 0, 1) : 1, fs = (0.35 + 0.65 * fo + 0.5 * cl(w / 0.5, 0, 1)) * (0.45 + 0.75 * km);
          foam.setAttribute('transform', 'translate(' + LX + ' ' + (WY + 2) + ') scale(' + r2(fs) + ')'); foam.setAttribute('opacity', r2(fo * cl(1 - (w - 0.15) / 0.35, 0, 1)));
          at(foamPatch, LX, WY + 2, (0.4 + 0.6 * km) * cl(w / 0.4, 0.01, 1), (9 + 12 * km) / 21 * cl(w / 0.4, 0.01, 1)); foamPatch.setAttribute('opacity', r2(0.75 * cl(1 - (w - 0.6) / 1.8, 0, 1) * (w > 0 ? 1 : 0)));
          if (w < 0) return;   // the freeze: nothing else moves yet
          if (!st.fan) { st.fan = 1; const n = Math.round(10 + 40 * km); for (let i = 0; i < n; i++) { const a = -Math.PI / 2 + (Rq() - 0.5) * 2.3, sp = (150 + 380 * km) * (0.4 + Rq() * 0.8); spawn(LX + Math.cos(a) * 12, WY - 6, Math.cos(a) * sp, Math.sin(a) * sp, 2.5 + Rq() * (3 + 4 * km), Math.abs(Math.cos(a) * sp) > 220 ? WY + 50 + Rq() * 90 : WY - 12 + Rq() * 36); } }
          crowns.forEach(c => crownUpd(c, (w - c.t0) * (c.sp || 1))); colUpd(w - T2);
          srings.forEach(r => { const q = w - r.d0; if (q < 0 || (r.d0 > 0.5 && H2 <= 0)) return; const rr = 14 + (RX - IR - 24) * (1 - Math.exp(-q * 2.2)) * (r.d0 > 0.5 ? 0.7 : 1); at(r.e, LX, WY + 2, rr / 140, rr / 140); r.e.setAttribute('opacity', r2(0.9 * cl(1 - q / 1.5, 0, 1))); });
          for (const q of drops) { if (!q.on) continue; q.vy += 900 * dt; q.x += q.vx * dt; q.y += q.vy * dt;
            if (q.vy > 0 && q.y >= q.ly) { q.on = 0; q.g.style.display = 'none'; if (!q.ns) land(q.x, q.ly); continue; }
            const sp = Math.hypot(q.vx, q.vy), sx = 1 + Math.min(0.7, sp / 1000); q.g.setAttribute('transform', 'translate(' + r2(q.x) + ' ' + r2(q.y) + ') rotate(' + r2(Math.atan2(q.vy, q.vx) * 57.3) + ') scale(' + r2(sx) + ' ' + r2(1 / sx) + ')'); }
          minis.forEach(o => { const q = su - o.t0; if (q > 0.6) { if (q < 0.7) o.e.setAttribute('opacity', 0); return; } { const z = (3 + 20 * Math.max(0, q) / 0.6) / 23; at(o.e, o.x, o.y, z, z); } o.e.setAttribute('opacity', r2(0.9 * (1 - q / 0.6))); });
          splats.forEach(o => { const q = su - o.t0; if (q > 1.2) { if (q < 1.3) o.e.setAttribute('opacity', 0); return; } const g = cl(q / 0.08, 0.1, 1); at(o.e, o.x, o.y, g, g); o.e.setAttribute('opacity', r2(0.85 * cl(1 - (q - 0.5) / 0.7, 0, 1))); });
          cvUpd(w, dt); if (bow) bow.setAttribute('opacity', r2(cl((w - (CV >= 1 ? CD : 1.3)) / 0.9, 0, 1))); }
        // water sheets thrown at the friends on the grass (k >= 0.3), spills over the front + puddles (k >= 0.5)
        if (k >= 0.4) [-0.78, -0.45, 0.08, 0.36, -0.15, 0.62, 0.84].slice(0, k > 0.7 ? 7 : 4).forEach((u, i) => { const x = PX + u * RX, y0 = PY + 4 + RY * Math.sqrt(1 - u * u) * 0.95; const e = S('path', { d: (hw => 'M' + r2(-hw) + ' 0Q' + r2(-hw - 3) + ' 22 ' + r2(-hw + 2) + ' ' + r2(40 + hw) + 'Q0 ' + r2(50 + hw) + ' ' + r2(hw - 2) + ' ' + r2(40 + hw) + 'Q' + r2(hw + 3) + ' 22 ' + r2(hw) + ' 0Z')(5 + (i * 5) % 7), fill: '#a6e3ff', stroke: '#46aef0', 'stroke-width': 1.8, opacity: 0 }, spillG);
          const pd = S('ellipse', { rx: 40, ry: 8, fill: '#8fd6ff', opacity: 0.7, transform: 'translate(' + r2(x) + ' ' + r2(y0 + 50) + ') scale(0.02)' }, spillG); fx.spills.push({ e, pd, x, y: y0 + 50, dl: 0.12 + i * 0.07 }); });
        friends.forEach(fr => { fr.pud = S('ellipse', { rx: 50, ry: 10, fill: '#8fd6ff', opacity: 0.75, transform: 'translate(' + fr.x + ' ' + (fr.in ? -99 : fr.y + 2) + ') scale(0.02)' }); scB.insertBefore(fr.pud, waterW); fr.slap = S('path', { d: 'M-30 10C-40 -30 -20 -70 0 -76C20 -70 40 -30 30 10C14 -2 -14 -2 -30 10Z', fill: '#a6e3ff', stroke: '#1a5fb0', 'stroke-width': 2.2, opacity: 0, transform: 'translate(' + fr.x + ' ' + (fr.y - 40) + ')' }, scF); });
        // ---- the wave over the screen: rises from the bottom with a foam crest and spray, holds (bubbles, light patches, streaks
        //      drifting inside), then drains down with drips hanging off its edge; drops stay on the screen and slide down ----
        // round 6 (the user: 'the drop in the pool should make a really huge splash, then that splash goes above the screen and when it
        // starts dropping down it drops down to cover the screen' - an upside-down parabola): a column of water shoots up out of the pool
        // and off the top of the screen (U0), a beat of sky, then it falls back over the screen from the top (F0..F1: its front edge round
        // bulges with fingers, drops ahead of it), hits (jolt), holds to CH, then slides down off the screen by CD
        const U0 = 0.04, F0 = CV >= 1 ? 0.72 : 0.66, F1 = F0 + (CV >= 1 ? 0.26 : 0.24), CR0 = U0, CR1 = F1, CBR = F0 - 0.12, CH = CR1 + (CV >= 1 ? 0.12 + 0.08 * km : 0.1), CD = CH + (CV >= 1 ? 0.55 : 0.5), CTOP = -30, cvId = 'ygpCv' + Math.floor(Rq() * 1e6);
        const cvG = S('g', { style: 'display:none' }, scF), lensG = S('g', {}, scF);
        cvG.innerHTML = '<defs><linearGradient id="' + cvId + 'g" x1="0" y1="0" x2="0" y2="1"><stop offset="0" stop-color="#62c6f8"/><stop offset="0.55" stop-color="#3a9cec"/><stop offset="1" stop-color="#2479d6"/></linearGradient></defs>';
        // the up-splash (one picture, drawn each frame): its body, the light in it, the foam on its crest, its edge
        const plG = S('g', {}, cvG), cvBody = S('path', { fill: 'url(#' + cvId + 'g)' }, plG), cvLight = S('path', { fill: '#a6e3ff', opacity: 0.35 }, plG), cvFoam = S('path', { fill: 'none', stroke: '#ffffff', 'stroke-width': 9, 'stroke-linecap': 'round', 'stroke-linejoin': 'round' }, plG), cvEdge = S('path', { fill: 'none', stroke: WO, 'stroke-width': 3, 'stroke-linejoin': 'round' }, plG);
        // the water that falls back over the screen: pictures that slide (2026-12-19; it was one shape over the whole screen, drawn again each
        // frame): a sheet with a front edge under it as it falls (shB, stB), the same sheet with a trailing edge on top as it drains (shT, stT);
        // what drifts in it (cvIn) shows while it covers the screen
        const SH = H + 200, fallG = S('g', {}, cvG), sheet = y => S('rect', { x: -40, y, width: W + 80, height: SH, fill: 'url(#' + cvId + 'g)', opacity: 0 }, fallG), shB = sheet(-SH), shT = sheet(0), stB = S('g', { opacity: 0 }, fallG), stT = S('g', { opacity: 0 }, fallG);
        const cvIn = S('g', {}, cvG);
        const caus = [...Array(CV > 0 ? 7 : 0)].map(() => ({ e: S('ellipse', { rx: r2(40 + Rq() * 70), ry: r2(12 + Rq() * 18), fill: '#a6e3ff', opacity: 0 }, cvIn), x: Rq() * W, y: 30 + Rq() * (H - 60), vx: (Rq() - 0.5) * 70 }));
        const bubs = [...Array(CV > 0 ? 16 : 0)].map(() => ({ e: S('circle', { r: Math.round(2.5 + Rq() * 6), fill: '#ffffff', 'fill-opacity': 0.25, stroke: '#ffffff', 'stroke-width': 1.6, opacity: 0 }, cvIn), x: Rq() * W, y: H * (0.3 + Rq() * 0.9), vy: -(70 + Rq() * 150), ph: Rq() * 6 }));
        const strk = [...Array(CV > 0 ? 6 : 0)].map(() => ({ e: S('path', { d: 'M0 0q12 50 0 100', fill: 'none', stroke: '#ffffff', 'stroke-width': 3, 'stroke-linecap': 'round', opacity: 0 }, cvIn), x: Rq() * W, y: H * Rq(), l: 40 + Rq() * 70 }));
        const nB = 7, blg = [...Array(nB)].map((_, i) => ({ u: (i + 0.5 + (Rq() - 0.5) * 0.3) / nB, r: (0.56 + Rq() * 0.12) / nB, A: 28 + Rq() * 22 }));
        const fng = [...Array(3)].map((_, i, a) => ({ u: (i + 0.3 + Rq() * 0.4) / a.length, w: 11 + Rq() * 5, L: 62 + Rq() * 30 })), hmp = [...Array(9)].map((_, i) => ({ u: (i + 0.5 + (Rq() - 0.5) * 0.3) / 9, r: (0.56 + Rq() * 0.1) / 9, A: 9 + Rq() * 9 }));
        if (CV > 0) { const bt = [], tp = [], wd = W + 80, N = 172;
          for (let i = 0; i <= N; i++) { const u = i / N, x = -40 + wd * u; let b = 0, f = 0, hu = 0;
            for (const q of blg) { const d = (u - q.u) / q.r; if (d * d < 1) b = Math.max(b, q.A * Math.sqrt(1 - d * d)); }
            for (const q of fng) { const d = (u - q.u) * wd / q.w; if (d * d < 1) f = Math.max(f, q.L - q.w + q.w * Math.sqrt(1 - d * d)); }
            for (const q of hmp) { const d = (u - q.u) / q.r; if (d * d < 1) hu = Math.max(hu, q.A * Math.sqrt(1 - d * d)); }
            bt.push([x, Math.max(b, f) + 3 * Math.sin(u * 23)]); tp.push([x, -hu + 3 * Math.sin(u * 17)]); }
          const pl = (a, dy) => a.map((p, i) => (i ? 'L' : 'M') + r2(p[0]) + ' ' + r2(p[1] + dy)).join(''), strip = (g, a, y, col, dy) => { g.innerHTML = '<path d="' + pl(a, 0) + 'L' + (W + 40) + ' ' + y + 'L-40 ' + y + 'Z" fill="' + col + '"/><path d="' + pl(a, dy) + '" fill="none" stroke="#ffffff" stroke-width="5" stroke-linecap="round" stroke-linejoin="round" opacity="0.7"/><path d="' + pl(a, 0) + '" fill="none" stroke="' + WO + '" stroke-width="3" stroke-linejoin="round"/>'; };
          strip(stB, bt, -8, '#2479d6', -9); strip(stT, tp, 8, '#62c6f8', 9); }
        const fdr = [...Array(CV >= 1 ? 14 : CV > 0 ? 7 : 0)].map(() => { const g = S('g', { style: 'display:none' }, cvG), r = 5 + Rq() * 9; cvG.insertBefore(g, plG);
          g.innerHTML = '<ellipse rx="' + r2(r) + '" ry="' + r2(r * 1.25) + '" fill="' + WB + '" stroke="' + WO + '" stroke-width="2"/><circle r="' + r2(r * 0.3) + '" cx="' + r2(-r * 0.35) + '" cy="' + r2(-r * 0.4) + '" fill="#ffffff"/>';
          return { g, x: CV >= 1 ? 20 + Rq() * (W - 40) : PX + (Rq() - 0.5) * 0.6 * W, t0: F0 - 0.14 + Rq() * 0.14, v: 700 + Rq() * 300, on: 0 }; });
        const cspr = [...Array(CV >= 1 ? 26 : CV > 0 ? 12 : 0)].map(() => ({ e: S('circle', { r: Math.round(3 + Rq() * 6), fill: WB, stroke: WO, 'stroke-width': 2, opacity: 0 }, cvG), on: 0 }));
        const nL = CV >= 1 ? Math.round(6 + 4 * km) : CV > 0 ? 4 : LENS ? 11 : 0, eTop = y0 => CH + Math.sqrt(cl((y0 - CTOP) / (H + 110 - CTOP), 0, 1)) * (CD - CH);
        const lens = [...Array(nL)].map((_, i) => { const r = LENS ? 15 + Rq() * 17 : 11 + Rq() * 12, g = S('g', { opacity: 0 }, lensG), y0 = CV >= 1 ? 16 + Rq() * (H - 66) : CV > 0 ? H * 0.22 + Rq() * H * 0.5 : H * 0.1 + Rq() * (H * 0.8 - 50);
          const c = r2(r * 0.35), tr = S('path', { d: 'M' + -c + ' -90A' + c + ' ' + c + ' 0 0 1 ' + c + ' -90V0A' + c + ' ' + c + ' 0 0 1 ' + -c + ' 0Z', fill: '#e6f6ff', 'fill-opacity': 0.5, opacity: 0 }); lensG.insertBefore(tr, g);
          g.innerHTML = '<ellipse rx="' + r2(r) + '" ry="' + r2(r * 1.08) + '" fill="#bfe8ff" fill-opacity="0.35"/>'
            + '<path d="M' + r2(-r * 0.86) + ' ' + r2(r * 0.1) + 'A' + r2(r) + ' ' + r2(r * 1.08) + ' 0 0 0 ' + r2(r * 0.86) + ' ' + r2(r * 0.1) + '" fill="none" stroke="#2a86e6" stroke-opacity="0.55" stroke-width="' + r2(r * 0.26) + '" stroke-linecap="round"/>'
            + '<path d="M' + r2(-r * 0.62) + ' ' + r2(-r * 0.2) + 'A' + r2(r * 0.66) + ' ' + r2(r * 0.7) + ' 0 0 1 ' + r2(-r * 0.05) + ' ' + r2(-r * 0.72) + '" fill="none" stroke="#ffffff" stroke-width="' + r2(r * 0.22) + '" stroke-linecap="round"/><circle r="' + r2(r * 0.12) + '" cx="' + r2(r * 0.3) + '" cy="' + r2(-r * 0.5) + '" fill="#ffffff"/>';
          return { g, tr, r, x: CV > 0 && CV < 1 ? PX + (Rq() - 0.5) * 420 : 30 + Rq() * (W - 60), y0, ta: CV >= 1 ? eTop(y0) : CV > 0 ? CH + 0.06 + Rq() * 0.2 : 0.34 + Rq() * 0.32, v0: 8 + Rq() * 14, a: 40 + Rq() * 110, ph: Rq() * 6, life: 1.0 + Rq() * 0.8 }; });
        let cvSfx = 0, cvHit = 0, cvFell = 0, cvIO = 0; const cvB = { x: PX, y: WY, bw: 150, top: WY };
        function cvUpd(w, dt) {
          for (const q of lens) { const tau = w - q.ta; if (tau < 0) continue; if (tau > q.life) { if (!q.gone) { q.gone = 1; q.g.setAttribute('opacity', 0); q.tr.setAttribute('opacity', 0); } continue; }
            const s = q.v0 * tau + 0.5 * q.a * tau * tau, sc = tau < 0.08 ? 1.25 - 0.25 * tau / 0.08 : 1;
            q.g.setAttribute('transform', 'translate(' + r2(q.x + 2 * Math.sin(tau * 5 + q.ph)) + ' ' + r2(q.y0 + s) + ') scale(' + r2(sc) + ')'); const lo = r2(cl((q.life - tau) / 0.35, 0, 1)); q.g.setAttribute('opacity', lo); at(q.tr, q.x + 2 * Math.sin(tau * 5 + q.ph), q.y0 + s, sc, sc * Math.max(0.01, Math.min(s, 90) / 90)); q.tr.setAttribute('opacity', lo); }
          if (CV <= 0) return;
          if (w < CR0 || w > CD + 0.05) { if (cvG.style.display !== 'none') cvG.style.display = 'none'; return; }
          cvG.style.display = ''; if (!cvSfx) { cvSfx = 1; SFX.splash(); } if (!cvHit && w >= CR1 && CV > 0) { cvHit = 1; SFX.splash(); }
          // the up-splash: its top flies up and off the screen, slowing like a thrown ball; its foot lets go of the pool and follows it up
          const tau = w - U0, put = (e, y, on) => { if (on) at(e, 0, y, 1, 1); e.setAttribute('opacity', on ? 1 : 0); };
          if (w < F0) { const xt = cl(tau / 0.55, 0, 1), xb = cl((tau - 0.2) / 0.42, 0, 1), yT = WY - (WY + 0.6 * H) * xt * (1.6 - 0.6 * xt), yB = WY - (WY + 0.25 * H) * xb * (1.4 - 0.4 * xb);
            const wb0 = 150 * (0.85 + 0.25 * cl(tau / 0.15, 0, 1)), wb = wb0 * (1 - 0.55 * xb), wt = wb0 * (1.15 + 1.9 * xt); let body = '', foam = '', light = '';
            if (yB + 50 > 0 && yB - yT > 2) { const P = plumeP(yT, yB, wb, wt, w, xb <= 0); body = P[0]; foam = P[1]; light = plumeP(yT + 0.14 * (yB - yT), yB, wb * 0.5, wt * 0.58, w + 1.7, xb <= 0)[0]; Object.assign(cvB, { bw: wt, top: yT }); }
            else cvB.top = -999;
            cvBody.setAttribute('d', body); cvEdge.setAttribute('d', body); cvFoam.setAttribute('d', foam); cvLight.setAttribute('d', light); }
          // then it comes back down over the screen from the top, holds, and slides down off it
          else { cvB.top = -999; if (!cvFell) { cvFell = 1; plG.style.display = 'none'; }
            const q = cl((w - F0) / (F1 - F0), 0, 1), qd = cl((w - CH) / (CD - CH), 0, 1), yB = w < F1 ? -70 + (H + 140) * (0.35 * q + 0.65 * q * q) : H + 70 + 100 * cl((w - F1) / (CH - F1), 0, 1), yT = lerp(CTOP, H + 110, qd * qd);
            put(shB, yB, w < CH); put(stB, yB, w < F1); put(shT, yT, w >= CH); put(stT, yT, w >= CH); }
          const inO = cl((w - F1 + 0.05) / 0.06, 0, 1) * cl(1 - (w - CH - 0.06) / 0.14, 0, 1);
          fdr.forEach(q => { const ta = w - q.t0; if (ta < 0 || w > F1 + 0.02) { if (q.on) { q.on = 0; q.g.style.display = 'none'; } return; } const y = -20 + q.v * ta + 700 * ta * ta; if (y > H + 40) return;
            if (!q.on) { q.on = 1; q.g.style.display = ''; } q.g.setAttribute('transform', 'translate(' + r2(q.x) + ' ' + r2(y) + ') scale(' + r2(1 + ta * 1.5) + ')'); });
          if (inO > 0 || cvIO > 0) { cvIO = inO;
            caus.forEach(c => { c.x += c.vx * dt; if (c.x < -120) c.x += W + 240; if (c.x > W + 120) c.x -= W + 240; at(c.e, c.x, c.y + 6 * Math.sin(w * 3 + c.x * 0.01), 1, 1); c.e.setAttribute('opacity', r2(0.3 * inO)); });
            bubs.forEach(b => { b.y += b.vy * dt; if (b.y < -20) b.y += H + 60; at(b.e, b.x + 5 * Math.sin(w * 7 + b.ph), b.y, 1, 1); b.e.setAttribute('opacity', r2(inO)); });
            strk.forEach(s => { const fl = w < F1 + 0.08, L = fl ? s.l * 1.8 : s.l; s.y += (fl ? 1100 : -90) * dt; if (s.y < -s.l * 2) s.y += H + s.l * 4; if (s.y > H + s.l) s.y -= H + s.l * 4; at(s.e, s.x, s.y, 1, L / 100); s.e.setAttribute('opacity', r2(0.45 * inO)); }); }
          cspr.forEach((q, i) => { const tl = U0 + 0.03 + 0.2 * i / cspr.length; if (!q.on && w < F0 && cvB.top > -10 && w >= tl) { const x = PX + (Rq() * 2 - 1) * cvB.bw * 0.9; Object.assign(q, { on: 1, t0: w, x, y: cvB.top - 6, vx: (x - PX) * 1.4 + (Rq() - 0.5) * 90, vy: -(200 + Rq() * 300) }); }
            if (q.on === 1) { q.vy += 900 * dt; q.x += q.vx * dt; q.y += q.vy * dt; const g = 1 + (w - q.t0) * 2; if (w - q.t0 > 0.7 || q.y > H + 30) { q.on = 2; q.e.setAttribute('opacity', 0); } else { at(q.e, q.x, q.y, g, g); q.e.setAttribute('opacity', 1); } } }); }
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
        // the friends' (and your) shake-off + laugh, shared
        const shakeOff = (fr, q, E) => { const s = q / 0.55, dec = 1 - s; E.spin = (E.spin || 0) + 34 * Math.sin(q * TAU * 6.5) * dec; E.sq = (E.sq || 0) + 0.07 * Math.sin(q * TAU * 13) * dec; E.earL = 30 * Math.sin(q * TAU * 6.5); E.earR = -E.earL; E.close = 1; E.open = 0.3;
          fr.flT = (fr.flT || 0) - 1 / 60; if (fr.flT <= 0 && s < 0.85) { fr.flT = 0.03; const dir = Rq() < 0.5 ? -1 : 1; spawn(fr.x + (fr.dx || 0) + dir * 16, (fr.in ? WY - 24 : fr.y - 44) + (Rq() - 0.5) * 30, dir * (120 + Rq() * 160), -(60 + Rq() * 180), 2.5 + Rq() * 3, fr.in ? WY + 4 : fr.y + 4); } };
        const laugh = (fr, q, E, i) => { const hp = fr.in ? 0 : Math.max(0, Math.sin(q * TAU / 0.5 + i)), dn = fr.in ? 0 : Math.max(0, -Math.sin(q * TAU / 0.5 + i));
          Object.assign(E, { hap: 1, smile: 1, close: 1, open: 0.8, blush: 0.6, lift: 12 * hp, sq: -0.12 * hp + 0.13 * dn, lean: 5 * Math.sin(q * 9 + i), armL: 150 + 30 * Math.sin(q * 14 + i), armR: 150 - 30 * Math.sin(q * 14 + i), lx: cl((LX - fr.x) / 260, -1, 1) * 0.6 }); };
        const shakeG = [scB, scF];
        const DROP = 41 * (Math.round(v) >= 100 ? 0.7 : Math.round(v) >= 90 ? 0.3 : 0); let lvlY = 0;
        return { update(dt, t) {
          if (DROP > 0 && hit) { const w = (t - hitAt) / 1000 - HSTOP, a = cl((w - 0.08) / 0.5, 0, 1), y = r2(DROP * (1 - Math.pow(1 - a, 3)) + (a >= 1 ? 2.5 * Math.exp(-(w - 0.58) * 3) * Math.sin((w - 0.58) * 9) : 0));
            if (y !== lvlY) { lvlY = y; const tr = 'translate(0 ' + y + ')'; water.setAttribute('transform', tr); waterF.setAttribute('transform', tr); ringG.setAttribute('transform', tr);
              duckG.setAttribute('transform', 'translate(' + (PX - 112) + ' ' + r2(WY + 2 + y) + ')'); ballG.setAttribute('transform', 'translate(' + (PX + 122) + ' ' + r2(WY + 2 + y) + ')'); } }
          const ts = (t - T0p) / 1000; pre.update(t, dt, hit); if (BIGs) BIGs.frame(t, dt);
          // you: fall from the sky (spinning if it was a cannonball), vanish under, pop up and wave
          if (!hit) { const u = cl((t - fallAt) / (hitAt - fallAt), 0, 1), y = lerp(-100, WY + 48, u * u);
            me.set(lerp(FX0, LX, u), y, 128); me.rot(4 * Math.sin(ts * 9) + (BIG ? 16 * (1 - u) : 0), 50, 62); me.pose({ ...HUP(ts), open: 0.9, wide: vr >= 80 ? 0.8 : 0, hap: vr >= 80 ? 0 : 1, footL: 3 + 5 * Math.sin(ts * 19), footR: 3 - 5 * Math.sin(ts * 19) }); me.hide(t < fallAt);
            if (t >= hitAt) { hit = true; pre.commit(); boom(t); if (BIGs) BIGs.afterBoom(); } }
          else { const u = (t - hitAt) / 1000; me.rot(0); rings[0].setAttribute('opacity', u < POP ? 0 : 0.85); if (u < HSTOP) { me.hide(false); me.set(LX, WY + 30, 128); me.pose({ sit: 1, sq: 0.22, armL: 12, armR: 12, close: 0.8, hap: 1 }); } else if (u < POP) me.hide(true); else { const q = u - POP, E = { sit: 1, wet: 1 }; me.hide(false); me.set(LX, WY + 36 + Math.sin(u * 3) * 2 + (q < 0.22 ? (0.22 - q) * 60 : 0), 128);
            if (q < 0.22) Object.assign(E, { sq: -0.22, hap: 1, open: 0.9, close: 0.6, armL: 160, armR: 160 }); else if (q < 0.34) Object.assign(E, { sq: 0.2 * (0.34 - q) / 0.12, open: 0.8 }); else if (q < 0.89) shakeOff(me.fr || (me.fr = { x: LX, in: 1 }), q - 0.34, E); else laugh({ x: LX - 1, in: 1 }, q - 0.89, E, 0);
            me.pose(E); } }
          // the splash animating
          if (hit) { const u = (t - hitAt) / 1000;
            splashUpd(u, dt);
            fx.sheets.forEach(q => { const w = cl((u - 0.05) / 0.32, 0, 1), fade = cl(1 - (u - 0.45) / 0.4, 0, 1); q.e.setAttribute('stroke-dasharray', r2(q.len * w) + ' 999'); q.e.setAttribute('opacity', r2(0.85 * fade)); });
            fx.spills.forEach(q => { const w = cl((u - q.dl) / 0.35, 0, 1), fade = cl(1 - (u - 1.6) / 0.8, 0, 1); at(q.e, q.x, q.y - 50, 1, Math.max(0.01, w)); q.e.setAttribute('opacity', r2(0.85 * fade)); at(q.pd, q.x, q.y, (4 + 26 * w * (0.5 + k)) / 40, (1 + 5 * w * (0.5 + k)) / 8); });
            if (k > 0.45) { const fw = cl((u - 0.15) / 0.9, 0, 1), fe = 1 - Math.pow(1 - fw, 3); at(flood, PX, PY + 3 * TB + 16, (RX + 10 + (120 + 320 * (k - 0.45)) * fe) / 440, (RY * 0.8 + (14 + 40 * (k - 0.45)) * fe) / 64); flood.setAttribute('opacity', r2(0.8 * Math.min(1, fw * 4) * cl(1 - (u - 2.4) / 1, 0, 1))); }
            if (k > 0.5 && u > 0.55 && u < 2.2) { st.rainT = (st.rainT || 0) - dt; if (st.rainT <= 0) { st.rainT = 0.03; ctx.burst(Math.random() * W, -10, 'drop', Math.round(1 + 3 * k), { v: 80, dir: Math.PI / 2, spread: 0.3, life: 1.4, g: 600, k: 1.2 + k }); } }
            
            // the water sloshing
            const wy = 'translate(0 ' + r2(Math.sin(u * 12) * k * 5 * Math.exp(-u * 1.6) + Math.max(0, k - 0.5) * 22 * cl(u / 0.5, 0, 1)) + ')'; water.setAttribute('transform', wy); waterF.setAttribute('transform', wy);
            [duckG, ballG].forEach((g, i) => { const bx = (i ? 1 : -1) * 18 * k * Math.min(1, u * 3), by = -Math.max(0, Math.sin(Math.min(1, u * 2.2) * Math.PI)) * (20 + 70 * k) * (k > 0.4 ? 1 : 0.3); g.setAttribute('transform', 'translate(' + r2((i ? PX + 122 : PX - 112) + bx) + ' ' + r2(WY + 2 + by) + ') rotate(' + r2(by * (i ? 2 : -2)) + ')'); });
            let sh = (u < HSTOP ? st.shake : st.shake * Math.exp(-(u - HSTOP) * 5)) + (CV > 0 && u - HSTOP > CR1 ? (CV >= 1 ? 9 : 5) * Math.exp(-(u - HSTOP - CR1) * 8) : 0); const sx = (Math.random() - 0.5) * sh, sy = (Math.random() - 0.5) * sh; shakeG.forEach(g => g.setAttribute('transform', 'translate(' + r2(sx) + ' ' + r2(sy) + ')')); ctx.crl.style.transform = sh > 0.05 ? 'translate(' + r2(sx / W * 100) + '%,' + r2(sy / H * 100) + '%)' : ''; }
          // the friends, alive: they cheer and follow you down with their eyes, brace (eyes shut, squashed, leaning away) as the water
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
              rings[fr.ri || 1].setAttribute('opacity', dy < -12 ? 0 : 0.85); }
            else { E = { wet: Math.max(0, 1 - Math.max(0, u - 2) * 0.3) };
              if (BIG) { const D2 = sd * 34, GU = Math.max(1.2, CD - CR1 + 0.06 + 0.45);
                if (u < 0.35) { const a = u / 0.35, e = 1 - (1 - a) * (1 - a); dx = D2 * e; dy = -26 * Math.sin(a * Math.PI); rot = sd * 86 * e;
                  Object.assign(E, { open: 1, wide: 1, close: 0, armL: 170 + 25 * Math.sin(u * 40), armR: 170 - 25 * Math.sin(u * 40), footL: 5, footR: 5, sq: -0.12 }); }
                else if (u < GU) { const q = u - 0.35; dx = D2; rot = sd * (86 + 7 * Math.exp(-q * 9) * Math.cos(q * 30));
                  Object.assign(E, { close: q < 0.45 ? 0.95 : 0.55 + 0.2 * Math.sin(q * 5), open: 0.3, cross: 0.6, armL: 105 + 8 * Math.sin(q * 4), armR: 105, footL: 2 * Math.sin(q * 3), sq: 0.05 }); }
                else if (u < GU + 0.35) { const a = (u - GU) / 0.35, e = a * a * (3 - 2 * a); dx = D2; rot = sd * 86 * (1 - e); dy = -20 * Math.sin(a * Math.PI);
                  Object.assign(E, { open: 0.5, armL: 120 + 50 * a, armR: 120 + 50 * a, sq: a < 0.5 ? -0.1 : 0.12 * (1 - a) }); }
                else if (u < GU + 0.9) { dx = D2; shakeOff(fr, u - GU - 0.35, E); }
                else { dx = D2; laugh(fr, u - GU - 0.9, E, i); if (!fr.said) { fr.said = 1; BIGs.say(fr.x + D2, fr.y - 150, i ? 'Yay!' : 'Again!'); } } }
              else if (fr.knock) { const F = 0.5, D2 = sd * (20 + 40 * k);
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
              const pw = cl(u / 0.8, 0, 1) * (0.5 + 0.7 * k); at(fr.pud, fr.x + dx * 0.5, fr.y + 2, (8 + 34 * pw) / 50, (2 + 6 * pw) / 10); }
            if (fr.wetOn && u >= 0 && CV < 1) { const w2 = cl(u / 0.35, 0, 1); fr.slap.setAttribute('opacity', r2(0.8 * (1 - w2) * (u < 0.35 ? 1 : 0))); fr.slap.setAttribute('transform', 'translate(' + r2(fr.x + dx) + ' ' + r2(fr.y + dy - 30) + ') scale(' + r2(0.6 + 0.8 * w2) + ')'); }
            { const PR = pre.friend(fr, i, t, dt); if (PR) { const w = PR.w; const M = {}; for (const kk in PR.E) M[kk] = PR.E[kk] * (1 - w); for (const kk in E) M[kk] = (M[kk] || 0) + E[kk] * w; E = M; dx = lerp(PR.dx, dx, w); dy = lerp(PR.dy, dy, w); rot = lerp(PR.rot, rot, w); } }
            if (BIGs && BIGs.own(fr, t)) return; fr.dx = dx; c.pose(E); c.rot(rot, 50, 92); c.set(fr.x + dx, fr.y + dy, fr.size); });
          if (hit && t - hitAt > Math.max(3300, (POP + (CV >= 1 ? 1.9 : 1.5)) * 1000) && !st.done) { st.done = 1; pace(6, 2); ctx.finish({ sub: 'Hit the pool at ' + Math.round(v) + ' km/h · top ' + Math.round(st.top) + ' · ' + st.boosts + ' boosts', delay: 700 }); }
          hud_(dt, t); } };
        // ---- before you land: the two friends on the grass play catch over the pool and the one in the pool splashes about (little music notes).
        //      Then they hear you coming (a falling whistle, your shadow growing on the water) and react by your speed:
        //      LV 0 calm: look up, smile and wave (the ball is caught and held).   LV 1 stressed: wide eyes, a frown, an orange "!", a sweat drop,
        //      a step back, trembling (the ball is dropped).   LV 2 freaked out: a red "!!", screaming, teary, fur on end, flailing, jumping about and
        //      running back and forth; the one in the pool bobs up and down trying to get out.
        function preScene(LV) {
          const G = S('g', {}, scF), BG = S('g', {}); scF.insertBefore(BG, scF.firstChild);
          const shad = S('ellipse', { rx: 49, ry: 10, fill: '#0b3a78', opacity: 0 }, scB);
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
              const fs = hit ? 0 : Math.pow(cl((t - noticeAt) / (hitAt - noticeAt), 0, 1), 1.6); at(shad, LX, WY - 7, (3 + 46 * fs) / 49, (1 + 9 * fs) / 10); shad.setAttribute('opacity', r2(0.34 * fs));
              // "!" / "!!" over their heads, a sweat drop
              friends.forEach((fr, i) => { const show = !hit && tn > 0.08 && LV > 0, x = fr.x + (fr.rdx || 0) + (fr.rx || 0), top = fr.y - (fr.in ? 112 : 150);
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
              const lookX = cl((meXA(t) - fr.x) / 260, -1, BIG && !falling ? -0.5 : 1), lookY = falling ? cl((meYn - (fr.y - 70)) / 220, -1, 0.3) : -1, up = BIG ? UPL(lookX, lookY) : null;
              const bl = [cl((ball.x - fr.x) / 260, -1, 1), cl((ball.y - (fr.y - 80)) / 200, -1, 1)], holds = ball.st === 'held' && ball.by === fr, catching = ball.st === 'fly' && ball.to === fr && t - ball.t0 > 480;
              let Ep, Er, dx = 0, dy = 0, rot = 0;
              if (fr.in) Ep = { sit: 1, hap: 1, smile: 1, open: 0.6, armL: 95 + 55 * Math.sin(ts * 9 + ph), armR: 95 - 55 * Math.sin(ts * 9 + ph), lean: 5 * Math.sin(ts * 5 + ph), sq: 0.05 * Math.sin(ts * 9), lx: bl[0], ly: bl[1] };
              else { const up = holds || catching, hp = Math.abs(Math.sin(ts * 6 + ph)); Ep = { hap: 1, smile: 1, open: 0.45, lift: 5 * hp, sq: -0.04 * hp, armL: up ? 172 : 120 + 20 * Math.sin(ts * 5 + ph), armR: up ? 172 : 120 - 20 * Math.sin(ts * 5 + ph), lx: bl[0], ly: bl[1] }; }
              if (LV === 0) Er = { hap: 0.8, smile: 1, open: 0.35, blush: 0.4, lx: lookX, ly: lookY, sit: fr.in ? 1 : 0, lift: fr.in ? 0 : 6 * Math.abs(Math.sin(ts * 7 + ph)),
                armL: holds ? 172 : 165 + 22 * Math.sin(ts * 13 + ph), armR: holds ? 172 : fr.in ? 165 - 22 * Math.sin(ts * 13 + ph) : 118 };
              else if (LV === 1) { const tr = Math.sin(ts * 46 + ph); Er = { wide: 0.75, open: 0.55, frown: 0.7, lx: lookX, ly: lookY, sit: fr.in ? 1 : 0, armL: 150, armR: 150, sq: 0.1, htilt: 3.5 * tr, lean: (fr.in ? 0 : 7 * sd) + 1.5 * tr }; if (up) { Object.assign(Er, up); Er.htilt += 3.5 * tr; }
                if (!fr.in) dx = sd * 20 * eo(cl(tn / 0.45, 0, 1)); else dy = 7 * cl(tn / 0.4, 0, 1); }
              else { const fa = Math.sin(ts * 24 + ph), jp = Math.abs(Math.sin(ts * 10.5 + ph)), go = cl(tn / 0.35, 0, 1);
                Er = { wide: 1, open: 1, frown: 0.35, teary: 0.7, bristle: 1, lx: lookX + 0.3 * Math.sin(ts * 7 + ph), ly: lookY, sit: fr.in ? 1 : 0,
                  armL: 165 + 50 * fa, armR: 165 - 50 * fa, lift: (fr.in ? 14 : 24) * jp, sq: jp > 0.6 ? -0.14 : 0.12 * (0.6 - jp), htilt: 9 * Math.sin(ts * 17 + ph), earL: 16 * fa, earR: -16 * fa }; if (up) Object.assign(Er, up, { lx: lookX + 0.12 * Math.sin(ts * 7 + ph), htilt: up.htilt + 4 * Math.sin(ts * 17 + ph) });
                rot = 6 * Math.sin(ts * 12 + ph) * go;
                if (!fr.in) { dx = sd * (26 * eo(go) + 22 * Math.sin(ts * 6.5 + ph) * go); const yt = tn > 0.1 && !committed ? (Math.cos(ts * 6.5 + ph) * sd > 0 ? 55 : -55) : (sd < 0 ? 22 : -22); fr.yw += (yt - fr.yw) * (1 - Math.exp(-dt * 10)); fr.c.yaw(fr.yw); } }
              const E = tn < 0 ? Ep : (() => { const M = {}; for (const kk in Ep) M[kk] = Ep[kk] * (1 - nw); for (const kk in Er) M[kk] = (M[kk] || 0) + Er[kk] * nw; return M; })();
              dx *= nw; dy *= nw; rot *= nw; if (!committed) fr.rdx = dx; else dx = 0;
              return { E, dx, dy, rot, w }; } }; }
        // ---- 90+ km/h (user, Dec 7: "the characters inside the pool also get launched at the screen with the water, then they all have an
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
          function run(fr, t) { const n = (t - noticeAt) / 1000, w = (t - hitAt) / 1000 - HSTOP, c = fr.c, sd = fr.side, i = friends.indexOf(fr); if (n < 0) return false;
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
            if (c.I && c.I.sqHold) c.I.sqHold = false; c.yaw(yaw); c.pose(E); c.rot(0, 50, 92); c.set(x, y, fr.size); fr.dx = x - fr.x; fr.rx = x - fr.x - (fr.rdx || 0); return true; }
          return {
            own: (fr, t) => LAUNCH && (fr === pinL ? fly(A[0], t) : fr === pinR ? fly(A[1], t) : !fr.in ? run(fr, t) : false), afterBoom() { if (LAUNCH) { pinL.knock = 0; pinR.knock = 0; } }, say: (x, y, txt) => bubble(x, y, txt),
            frame(t, dt) { FL.style.transform = FS.style.transform = ctx.crl.style.transform;
              bubbles.forEach((b, j) => { const a = (t - b.t0) / 1000, p = cl(a / 0.28, 0, 1), sc = p < 1 ? 0.3 + 0.7 * p + 0.25 * Math.sin(p * Math.PI) : 1;
                b.g.setAttribute('opacity', r2(Math.min(1, a / 0.08))); b.g.setAttribute('transform', 'translate(' + r2(b.x) + ' ' + r2(b.y - 4 * Math.sin(a * 4 + j)) + ') scale(' + r2(sc) + ')'); }); } }; }
        function boom(t) { SFX.splash(); if (k > 0.5) setTimeout(SFX.splash, 120); if (k > 0.85) setTimeout(SFX.splash, 260); st.shake = 3 + 26 * k;
          ctx.burst(LX, WY - 6, 'drop', Math.round(8 + 30 * k), { v: 200 + 520 * k, spread: 1.4, life: 0.9 + 0.7 * k, g: 520, k: 1 + 0.6 * k }); ctx.burst(LX, WY, 'drop', Math.round(10 + 30 * k), { v: 100 + 150 * k, spread: 3.2, life: 0.9, g: 420, col: '#ffffff', k: 1.2 });
          // drops thrown at each friend (they reach them if the splash is big enough), and their reaction when it lands
          friends.forEach((fr, i) => { const tx = fr.x - LX, ty = (fr.y - 60) - WY, reach = fr.in ? 1 : cl((k - 0.2) / 0.6, 0, 1), T = 0.42 + Math.abs(tx) / 1400;
            if (reach > 0 && CV < 1) for (let j = 0, n = Math.round(5 + 16 * reach); j < n; j++) { const Tj = T * (0.92 + Rq() * 0.16), ex = tx + (Rq() - 0.5) * 50, ey = ty + (Rq() - 0.5) * 50, vx = ex / Tj, vy = (ey - 0.5 * 900 * Tj * Tj) / Tj; spawn(LX + Math.sign(tx) * 14, WY - 8, vx, vy, 3 + Rq() * (2 + 4 * k), WY + ey + 4, 1); }
            fr.hitAt = t + HSTOP * 1000 + (fr.in ? 120 : CV >= 1 ? (CR1 - 0.06) * 1000 : T * 1000); fr.knock = fr.in ? k >= 0.5 : k >= 0.7; fr.wetOn = fr.in || k >= 0.3;
            setTimeout(() => { if (fr.wetOn && fr.knock && !fr.in) SFX.thud(); }, Math.max(0, fr.hitAt - t)); });
                    setTimeout(() => { ctx.toast(tr[1], W / 2, 70, tr[2], true); ctx.add(pts, W / 2, 124, '+' + Math.max(1, Math.round(pts * ctx.G.coinK)) + ' coins', tr[2]);   /* (the coins it pays, as the pill counts them, not the points: the user, 2026-12-23) */ if (k > 0.55) SFX.score(); }, 520); } }
      // ---------- camera: holds you up left, shakes a little at speed, never zooms ----------
      function camera(dt, t) { const fly = st.phase === 'fly', fk = cl((st.v - VB) / 70, 0, 1);
        st.z = Z0;   // (one scale the whole ride: the user, 2026-12-19, doesn't like the camera zooming out at each boost; it pulled back up to 10 % with the speed and 9 % more on a boost, and the whole hill was drawn again each time)
        st.lc = 0;
        if (!fly) st.sc = st.s; else st.sc = lerp(st.sc, LEN + 30, 1 - Math.exp(-dt * 3));
        const A = fly ? C0 : RIDE0, B = fly ? C1 : RIDE1, ct = [lerp(A[0], B[0], fk), lerp(A[1], B[1], fk)]; st.cx = lerp(st.cx, ct[0], 1 - Math.exp(-dt * 2.5)); st.cy = lerp(st.cy, ct[1], 1 - Math.exp(-dt * 2.5));
        let sx = 0, sy = 0; if (st.shake > 0.2) { sx = (Math.random() - 0.5) * 2 * st.shake; sy = (Math.random() - 0.5) * 2 * st.shake; st.shake *= Math.exp(-dt * 7); }
        if ((st.phase === 'ride' || st.phase === 'ramp') && st.v > 62) { const a = (st.v - 62) / 45 * 1.4; sx += (Math.random() - 0.5) * a; sy += (Math.random() - 0.5) * a; }
        st.hc = lerp(st.hc || 0, st.phase === 'ride' ? 0.7 * st.ha : 0, 1 - Math.exp(-dt * 12)); const cam = Wp(st.sc, st.lc, HS(st.sc) - 0.15 * SH + st.hc), fw = 58 * (st.sur || 0);   // (the turbo: you shoot ahead on the screen, the zoom stays)
        st.tx = st.cx + sx + F[0] * fw - st.z * cam[0]; st.ty = st.cy + sy + F[1] * fw - st.z * cam[1];
        const zz = st.z.toFixed(5), tr = 'matrix(' + zz + ' 0 0 ' + zz + ' ' + r2(st.tx) + ' ' + r2(st.ty) + ')'; wB.setAttribute('transform', tr); wF.setAttribute('transform', tr); wL.setAttribute('transform', tr);
        const gv = r2(1 - cl((HS(st.sc) - 150) / 260, 0, 1)); if (gv !== st.gv) { st.gv = gv; skyR.style.display = gv >= 1 ? 'none' : ''; skyR.setAttribute('opacity', r2(1 - gv)); wL.style.display = gv <= 0 ? 'none' : ''; gLawnNear.style.display = gv <= 0 ? 'none' : ''; gLawnNear.setAttribute('opacity', gv); }
        ensure(st.sc, st.z); feed(st.sc, st.z); }
      function place(t, dt) {
        const gh = st.phase === 'fly' ? (st.s < LEN ? HS(st.s) : 0) : HS(st.s), gp = Wp(st.s, st.l, gh), air = st.h - gh;
        meSh.setAttribute('transform', 'translate(' + P2(gp) + ') rotate(' + EL.rot + ') scale(' + r2(cl(1 - air / 300, 0.5, 1)) + ' 1)'); meSh.setAttribute('opacity', r2(0.22 * cl(1 - air / 220, 0.2, 1)));
        riderD = Wp(st.s, st.l, 0)[1] + 1; for (const o of stands) { const fr = o.d > riderD; if (fr !== o.fr) sortIn(o, fr); }
        const ride = st.phase === 'ride' || st.phase === 'ramp', bob = ride && st.ha <= 0.5 ? Math.sin(t / 34) * 0.9 * cl(st.v / 70, 0, 1.6) : 0;
        const p = scr(st.s, st.l, st.h); me.set(p[0], p[1] + (5 + bob) * st.z, K * st.z);
        me.rot(st.phase === 'fly' ? cl(-st.vh / 18, -20, 24) : st.phase === 'ramp' ? -(HS(st.s) - SH) / RH * 16 : st.phase === 'ride' && st.s > SD0 && st.s < DS1 ? 7 * Math.sin(Math.PI * (st.s - SD0) / (DS1 - SD0)) : 0, 50, st.phase === 'fly' && st.lipV >= 75 ? 62 : 80);
        // water spray off your bottom + a star trail while boosted
        if (ride && st.ha <= 1 && st.v > 42) { st.trail -= dt; if (st.trail <= 0) { st.trail = st.v > 85 ? 0.045 : st.v > 65 ? 0.056 : 0.07; const q = scr(st.s - 14, st.l, st.h); ctx.burst(q[0], q[1] - 4, 'drop', 2 + (st.v > 80 ? 1 : 0) + ((st.nitro || 0) > 0.3 ? 2 : 0), { v: 60 + st.v * 1.4, dir: Math.atan2(-F[1], -F[0]) - 0.5, spread: 0.9, life: 0.45, g: 300, col: '#dff4ff' }); } }
        goldGlow(t, dt); if (flung.length) flingAll(dt);
        const nI = ride ? Math.max((st.nitro || 0) * (st.nk || 0), 1.5 * st.sur) : 0, nN = st.sur > 0.02 ? 16 : 9;
        if (nI > 0.02) { if (!st.nS) st.nS = []; while (st.nS.length < 16) st.nS.push({ s: st.s + 150 + Math.random() * 650, l: (Math.random() * 2 - 1) * 0.92, n: 60 + Math.random() * 90 });
          const nO = r2(0.85 * Math.min(1, nI * 1.6)); st.nS.forEach((q, i) => { if (i >= nN) { nStreak[i].setAttribute('opacity', 0); return; } q.s -= (st.v + 60 * st.sur) * KV * 0.9 * dt; if (q.s < st.s - 260 || (Math.abs(q.l - st.l) < 0.2 && Math.abs(q.s - st.s) < 60)) { q.s = st.s + 450 + Math.random() * 450; q.l = (Math.random() * 2 - 1) * 0.92; }
            const a = scr(q.s, q.l, HS(q.s) + 1), b = scr(q.s + q.n * (0.6 + nI), q.l, HS(q.s + q.n) + 1); const ex = b[0] - a[0], ey = b[1] - a[1];
            nStreak[i].setAttribute('transform', 'translate(' + r2(a[0]) + ' ' + r2(a[1]) + ') rotate(' + r2(Math.atan2(ey, ex) * 57.2958) + ') scale(' + r2(Math.hypot(ex, ey) / 100) + ' 1)'); nStreak[i].setAttribute('opacity', nO); }); st.nOn = 1; }
        else if (st.nOn) { st.nOn = 0; nStreak.forEach(e => e.setAttribute('opacity', 0)); }
        if (ride && st.sur > 0.02) { const m = scr(st.s, st.l, st.h + 26), bl = st.inv < 0.8 && Math.floor(st.inv * 11) % 2 === 0 ? 0.25 : 1;   // (it blinks before it ends)
          gAura.setAttribute('transform', 'translate(' + r2(m[0]) + ' ' + r2(m[1]) + ') scale(' + r2(1 + 0.05 * Math.sin(t / 60)) + ')'); gAura.setAttribute('opacity', st.inv > 0 ? r2(bl * Math.min(1, st.sur * 1.6)) : 0); st.gOn = 1; }
        else if (st.gOn) { st.gOn = 0; gAura.setAttribute('opacity', 0); }
        if (ride && (st.boostT > 0 || st.inv > 0)) { st.sparkT -= dt; if (st.sparkT <= 0) { st.sparkT = 0.05; const q = scr(st.s - 10, st.l, st.h + 20); ctx.burst(q[0], q[1], 'star', 1, { v: 90, dir: Math.atan2(-F[1], -F[0]), spread: 0.8, life: 0.5, g: 0 }); } } }
      function hud_(dt, t) { const v = st.v; meter(v); hud.style.opacity = st.phase === 'ready' ? 0 : 1;
        if (st.phase === 'ride' || st.phase === 'ramp') ctx.timer(Math.max(0, Math.ceil((LEN - st.s) / 144) * 10) + ' m'); else if (st.phase === 'ready' || st.phase === 'pool') ctx.timer('');
        if (st.phase === 'pool') return;
        const go = st.phase === 'ride' || st.phase === 'ramp' || st.phase === 'fly', sk = go ? cl((v - 30) / 50, 0, 1) : 0, spd = v * KV * st.z * 1.7, n = Math.round(6 + 12 * sk), me0 = scr(st.s, st.l, st.h + 30);
        lines.forEach((q, i) => { const on = i < n && sk > 0; q.x -= F[0] * spd * dt * q.n; q.y -= F[1] * spd * dt * q.n;
          if (q.x < -120 || q.y < -120 || q.x > W + 200 || q.y > H + 200) { if (q.near) { q.x = me0[0] + 40 + Math.random() * 160; q.y = me0[1] - 40 + Math.random() * 80; } else { q.x = W * (0.25 + Math.random() * 0.9); q.y = H * (0.05 + Math.random() * 1.05); if (q.x < W && q.y < H && Math.random() < 0.6) q.x = W + 20; } }
          const len = (24 + 120 * sk) * q.n; q.e.setAttribute('d', 'M' + r2(q.x) + ' ' + r2(q.y) + 'l' + r2(F[0] * len) + ' ' + r2(F[1] * len)); q.e.setAttribute('opacity', on ? r2((q.near ? 0.85 : 0.6) * sk) : 0); }); }
      // the pool's four friends, made with the stage, off the stage: they run and are drawn behind the how-to (a rig's first frames and first pictures are its dearest: all four at once froze the pool's first frame for 0.13-0.37 s), then are hidden and held still from GO till the pool shows them
      // (made at the jump, 0.5 s of a Galaxy A16: you hung in the air; run from the jump, 0.2-0.3 s at the lip and four rigs nobody saw through the fall)
      friends = ctx.opponent(4).map((key, i) => { const c = ctx.creature(key, { yaw: i === 1 ? -20 : i === 2 ? 20 : 0 }); c.set(-600, 342, 128); return { c, key }; }); pace(6, 1);
      reset(); camera(1, 0); place(0, 0); hud_(0, 0); return api;
    } });
  }; go();
})();
