// Yard Mini Games: BOUNCE DUNK (Dec 7, user: 'we will take the current game i have, hoop climb and bounce dunk as the games for the
// basketball yard games; bounce and dunk need to match the texture and resolutions and characters of the original game').
// The Yard Hoops prototype's Bounce Dunk, on the yard games' engine: your own creature (the real rig, posed through ext) dribbles,
// then throws the ball up; tap to keep it bouncing and drop it DOWN through hoop after hoop on portable stands, seen from the side.
// Every hoop is 2 coins; 3 smooth hoops in a row (no rim, no board) double it. Touch a rim or a board and the taps stop: the bounce
// decides, and the moment it can't go in, the run is over. The hoops start giant and shrink to real size (hoop 15); from hoop 21
// they face you (no bank shots); hoop 999 is the golden hoop. The physics are the prototype's, unchanged (world units: 300 tall,
// ground at 278, s = H / 300).
// Drawing (OPTIMIZATION.md): the backyard rows are drawn once and slid (parallax groups: only their transform changes); each hoop
// is drawn once into its own groups (stand, board and back of the rim in bg; net and front of the rim in fg) and slid; the ball is
// two groups moved (its body) and turned (its seams); only a swishing net, the lock ring and the short trail are redrawn.
(function () {
  const go = () => { const YG = window.YardGames; if (!YG || !YG.add) return setTimeout(go, 30); const { S, cl, lerp, SM, r2, SFX } = YG;
  const ICON = '<svg viewBox="0 0 120 84" aria-hidden="true"><rect width="120" height="84" fill="#cfeaff"/><rect y="62" width="120" height="22" fill="#9fdc6e"/><rect y="70" width="120" height="14" fill="#e7dfd2"/>' +
    '<path d="M86 74V30" stroke="#3a3340" stroke-width="4"/><rect x="74" y="70" width="22" height="7" rx="3" fill="#2c3e5c"/><path d="M72 36L86 34M72 46L86 44" stroke="#3a3340" stroke-width="2"/><rect x="69" y="22" width="4" height="30" rx="2" fill="#f7fbff" stroke="#e8473a" stroke-width="1.5"/>' +
    '<path d="M50 38A13 3 0 0 1 68 38" fill="none" stroke="#c85a1c" stroke-width="2.4"/><path d="M50 38L54 50M56 38L57 50M62 38L61 50M68 38L64 50M53 44H65" stroke="#ffffff" stroke-width="1.2"/><path d="M50 38A13 3 0 0 0 68 38" fill="none" stroke="#f07a2e" stroke-width="2.8"/>' +
    '<path d="M14 60Q20 24 28 56Q34 30 42 50Q48 18 58 30" fill="none" stroke="#ffffff" stroke-width="2" stroke-dasharray="1 5" stroke-linecap="round"/><circle cx="59" cy="29" r="6" fill="#f07a2e"/><path d="M53 29H65M59 23V35" stroke="#7a3410" stroke-width="1"/>' +
    '<circle cx="20" cy="16" r="5" fill="#ffd84a" stroke="#e09a14" stroke-width="1.4"/><circle cx="31" cy="11" r="4" fill="#ffd84a" stroke="#e09a14" stroke-width="1.2"/></svg>';
  // world units (the prototype's): the ball's radius is 11 (1 m ≈ 92), a real-size rim 42 across; the first hoop is BIG times that
  const GROUND = 278, RB = 11, RR = 21, BIG = 2.3, REAL = 14, FACE = 20, LAST = 998, GRAV = 690, KICK = 255;
  const KX = -68, RU = 0.74, FOOT = 93, COIN = 2, WIND = [0.12, 0.2, 0.41];   // the creature: where it dribbles, world units per rig unit, its feet in its box; coins a hoop; the throw's timing
  const rand = (a, b) => a + Math.random() * (b - a), LS = 'yardgames.dunk';
  // the intro poster (yg-intros.js' kit; landscape, the how-to sheet down the right): a sunny backyard, a giant hoop on its stand seen
  // from the side, the ball bounced up in a dotted zigzag and dropping in, coins popping out of the net, your creature down left
  // cheering it in (arms up, eyes on the ball)
  const K = YG.POSTER_KIT; if (K) (YG.POSTER = YG.POSTER || {}).dunk = (u, c) => { const { f, lg, rg, rays, spark, cloud, logo, stk, wrapL, backdrop } = K;
    const L = logo(u, ['BOUNCE DUNK'], 214, 66, { size: 50, top: '#ffe36e', bot: '#ff7a2a', hi: '#fff8d8', ink: '#5a1e3c', shade: '#34102a', rot: -4 });
    const defs = L.defs + lg(u + 'sk', 0, 1, [[0, '#4fb8ff'], [0.55, '#a9e0ff'], [1, '#fff1d2']]) + lg(u + 'gr', 0, 1, [[0, '#9fdc6e'], [1, '#5fb04a']]) + lg(u + 'ct', 0, 1, [[0, '#efe8dc'], [1, '#d6ccbb']])
      + rg(u + 'bl', '35%', '30%', '75%', [[0, '#ffbb80'], [0.55, '#f27a2c'], [1, '#a8400f']]) + rg(u + 'sun', '50%', '50%', '50%', [[0, '#fffbe0', 0.95], [0.5, '#fff0a0', 0.4], [1, '#fff0a0', 0]]);
    let b = '<rect width="780" height="360" fill="url(#' + u + 'sk)"/>' + rays(300, 96, 22, '#ffffff', 0.12) + '<circle cx="300" cy="96" r="130" fill="url(#' + u + 'sun)"/>';
    b += cloud(80, 128, 0.7, 0.85) + cloud(420, 60, 0.6, 0.8) + cloud(640, 120, 0.8, 0.85) + backdrop(262, ['#57a854', '#7cc46a'], 1);
    b += '<rect y="262" width="780" height="98" fill="url(#' + u + 'gr)"/><rect y="314" width="780" height="46" fill="url(#' + u + 'ct)"/><rect y="314" width="780" height="3" fill="#cbbfab"/><path d="M150 317L136 360M420 317L406 360M690 317L676 360" stroke="#c9bda9" stroke-width="2"/>';
    // the giant hoop on its stand (side on): shadow, base, pole and brace, the arms, the board edge on, the bracket
    b += '<ellipse cx="350" cy="340" rx="60" ry="6" fill="#5a3a20" opacity="0.18"/><path d="M372 214L322 322" stroke="#4a4452" stroke-width="7" stroke-linecap="round"/><rect x="364" y="108" width="12" height="224" fill="#3a3340"/><rect x="366" y="108" width="3" height="224" fill="#ffffff" opacity="0.2"/>'
      + '<rect x="300" y="318" width="96" height="22" rx="8" fill="#2c3e5c"/><rect x="305" y="321" width="86" height="7" rx="3" fill="#3f5a82"/><circle cx="314" cy="338" r="6" fill="#1d2a40"/><circle cx="382" cy="338" r="6" fill="#1d2a40"/>'
      + '<text x="348" y="336" font-family="Fredoka, Nunito, sans-serif" font-weight="700" font-size="14" text-anchor="middle" fill="#ffffff">1</text>'
      + '<path d="M334 120L370 114M334 150L370 144" stroke="#3a3340" stroke-width="5" stroke-linecap="round"/><rect x="314" y="96" width="14" height="104" rx="6" fill="#f7fbff" stroke="#e8473a" stroke-width="3"/><rect x="314" y="150" width="5" height="30" fill="#e8473a"/>'
      + '<rect x="300" y="162" width="16" height="7" fill="#3a3340"/>';
    b += '<path d="M206 166A50 12 0 0 1 306 166" fill="none" stroke="#c85a1c" stroke-width="7" stroke-linecap="round"/>';
    // the bounces: a dotted zigzag from the creature's paws up to the top, and the ball dropping in
    b += '<path d="M128 214Q140 60 172 206Q196 30 226 150Q246 56 256 120" fill="none" stroke="#ffffff" stroke-width="5" stroke-dasharray="1 12" stroke-linecap="round" opacity="0.95"/>';
    [[172, 206], [226, 150]].forEach(([x, y]) => { b += '<path d="M' + (x - 12) + ' ' + (y + 6) + 'L' + (x - 20) + ' ' + (y + 12) + 'M' + x + ' ' + (y + 9) + 'V' + (y + 19) + 'M' + (x + 12) + ' ' + (y + 6) + 'L' + (x + 20) + ' ' + (y + 12) + '" stroke="#ffffff" stroke-width="3.5" stroke-linecap="round" opacity="0.9"/>'; });
    b += '<path d="M248 92V112M262 86V110M276 92V112" stroke="#ffffff" stroke-width="4" stroke-linecap="round" opacity="0.75"/><g transform="translate(260 140) rotate(18)"><circle r="21" fill="url(#' + u + 'bl)"/><path d="M-21 0H21M0 -21V21M-15 -15Q0 0 -15 15M15 -15Q0 0 15 15" stroke="#6e2c0c" stroke-width="2.2" fill="none" opacity="0.9"/><ellipse cx="-7" cy="-9" rx="7" ry="4.5" fill="#ffffff" opacity="0.35" transform="rotate(-30 -7 -9)"/></g>';
    let net = ''; for (let i = 0; i <= 8; i++) { const a = Math.PI * i / 8, x0 = 256 - Math.cos(a) * 50, y0 = 166 + Math.sin(a) * 12, x1 = 256 - Math.cos(a) * 28, y1 = 220 + Math.sin(a) * 6; net += 'M' + f(x0) + ' ' + f(y0) + 'L' + f(x1) + ' ' + f(y1); }
    for (let k = 1; k <= 2; k++) { const rr = 50 - k * 8, yy = 166 + k * 18; net += 'M' + f(256 - rr) + ' ' + yy + 'Q256 ' + f(yy + 12) + ' ' + f(256 + rr) + ' ' + yy; }
    b += '<path d="' + net + '" fill="none" stroke="#ffffff" stroke-width="2.4" stroke-linecap="round" opacity="0.95"/><path d="M206 166A50 12 0 0 0 306 166" fill="none" stroke="#f27a2c" stroke-width="8" stroke-linecap="round"/>';
    // coins popping out of the net
    [[196, 236, 13, -14], [236, 262, 11, 10], [300, 236, 12, 20], [178, 206, 9, -8]].forEach(([x, y, r, rot]) => { b += '<g transform="translate(' + x + ' ' + y + ') rotate(' + rot + ')"><circle r="' + r + '" fill="#ffd84a" stroke="#e09a14" stroke-width="2.6"/><circle r="' + f(r * 0.6) + '" fill="none" stroke="#f2b42a" stroke-width="2"/><ellipse cx="' + f(-r * 0.32) + '" cy="' + f(-r * 0.36) + '" rx="' + f(r * 0.3) + '" ry="' + f(r * 0.18) + '" fill="#ffffff" opacity="0.6"/></g>'; });
    b += '<text x="336" y="262" font-family="Fredoka, Nunito, sans-serif" font-weight="700" font-size="22" text-anchor="middle" fill="#ffe36e" stroke="#5a1e3c" stroke-width="6" stroke-linejoin="round" paint-order="stroke fill" transform="rotate(8 336 262)">+2</text>';
    // your creature, cheering the ball in (its paws up, without the upper arms joining them to its body: noArm, the user 2026-12-07)
    b += '<ellipse cx="118" cy="334" rx="58" ry="10" fill="#3a2a55" opacity="0.22"/>' + stk(u, c.src, 118, 338, 150, -3, false, { armL: 152, armR: 128, lift: 4, sq: -0.06, pitch: 1.1, ly: -0.9, lx: 0.6, open: 0.6, smile: 0.6, hap: 1, noArm: 1 });
    b += spark(206, 112, 8, '#fff6c8') + spark(320, 78, 6, '#ffffff') + spark(186, 160, 5, '#ffffff');
    return wrapL(u, defs, b + L.body); };
  YG.add({ id: 'dunk', land: true, name: 'Bounce Dunk', item: 'Basketball Hoop', color: '#ff7a59', icon: ICON, coinK: 1,
    hint: 'Tap to bounce the ball · drop it DOWN through each hoop',
    how: ['Tap to throw the ball up, tap to bounce it, and drop it DOWN through each hoop.', 'Every hoop is 2 coins. Three smooth hoops in a row (no rim, no board) double it: 4 coins a hoop.', 'Touch the rim or the board and your taps stop: the bounce decides. If it can\'t go in, the run is over.', 'The hoops start giant, shrink to real size, then turn to face you. Hoop 999 is the golden hoop!'],
    make(ctx) {
      const { bg, fg, W, H } = ctx, s = H / 300, LW = W / s, LEAD = 0.24, HZ = 236, CY = 312;   // HZ: the lawn's top (stage units), CY: the court's
      const df = S('defs', {}, bg); df.innerHTML = '<linearGradient id="dkGold" x1="0" y1="0" x2="0" y2="1"><stop offset="0" stop-color="#fff3a6"/><stop offset="1" stop-color="#ffc21a"/></linearGradient>'
        + '<linearGradient id="dkCourt" x1="0" y1="0" x2="0" y2="1"><stop offset="0" stop-color="#eee8dd"/><stop offset="1" stop-color="#dbd2c3"/></linearGradient>'
        + '<linearGradient id="dkSky" x1="0" y1="0" x2="0" y2="1"><stop offset="0" stop-color="#5f9fd5"/><stop offset="0.6" stop-color="#9dcff0"/><stop offset="1" stop-color="#d6edf2"/></linearGradient>'
        + '<radialGradient id="dkSun" cx="50%" cy="50%" r="50%"><stop offset="0" stop-color="#fff6d6" stop-opacity="0.85"/><stop offset="0.45" stop-color="#fff2c4" stop-opacity="0.35"/><stop offset="1" stop-color="#fff2c4" stop-opacity="0"/></radialGradient>'
        + '<linearGradient id="dkPane" x1="0" y1="0" x2="0" y2="1"><stop offset="0" stop-color="#8ccdf3"/><stop offset="1" stop-color="#d6f0ff"/></linearGradient>'
        + '<linearGradient id="dkGrass" x1="0" y1="0" x2="0" y2="1"><stop offset="0" stop-color="#b2df8a"/><stop offset="1" stop-color="#8ccc66"/></linearGradient>';
      // ---------- the backyard, drawn once; each row a tile drawn twice side by side and slid at its own speed. Squish Stack's
      // forest (2026-12-14, the user: the outdoor games' style should match Stack's): a deep blue sky with a soft sun, clouds with a
      // grey-blue underside, outlined round trees in two greens (blossoms, apples) before a pale far row, a lawn of blades, flowers,
      // mushrooms and stones, and a sandy path along the front. One path a colour a tree (no group opacity: OPTIMIZATION.md) ----------
      S('rect', { x: -20, y: -20, width: W + 40, height: HZ + 40, fill: 'url(#dkSky)' }, bg);
      S('circle', { cx: 470, cy: 64, r: 130, fill: 'url(#dkSun)' }, bg); S('circle', { cx: 470, cy: 64, r: 24, fill: '#fbefbd' }, bg);
      const rows = [];
      const row = (k, tw, draw) => { const g = S('g', {}, bg); draw(g, 0); draw(g, tw); rows.push({ g, k, tw }); return g; };
      const C = (x, y, r) => 'M' + r2(x - r) + ' ' + r2(y) + 'a' + r2(r) + ' ' + r2(r) + ' 0 1 0 ' + r2(2 * r) + ' 0a' + r2(r) + ' ' + r2(r) + ' 0 1 0 ' + r2(-2 * r) + ' 0';
      const P = (g, d, fill, more) => S('path', Object.assign({ d, fill }, more || {}), g);
      const cloud = (g, x, y, k) => { const p = (a, b, r) => C(x + a * k, y + b * k, r * k);
        P(g, 'M' + r2(x - 50 * k) + ' ' + r2(y + 12 * k) + 'a' + r2(50 * k) + ' ' + r2(9 * k) + ' 0 1 0 ' + r2(100 * k) + ' 0a' + r2(50 * k) + ' ' + r2(9 * k) + ' 0 1 0 ' + r2(-100 * k) + ' 0', '#d5e3ef');
        P(g, p(-24, 2, 16) + p(0, -8, 22) + p(22, 0, 17) + p(-36, 8, 10) + p(36, 8, 10), '#f5f6fa'); P(g, 'M' + r2(x - 42 * k) + ' ' + r2(y + 4 * k) + 'H' + r2(x + 42 * k) + 'V' + r2(y + 14 * k) + 'H' + r2(x - 42 * k) + 'Z', '#f5f6fa'); };
      row(0.1, 800, (g, x0) => [[70, 46, 0.9], [300, 30, 0.7], [560, 40, 0.85], [720, 88, 0.55]].forEach(([x, y, k]) => cloud(g, x0 + x, y, k)));
      // a tree at x (its foot at y), k its size; pal: [ink, trunk, dark leaves, leaves, light leaves], pale = no outline; dots: blossoms / apples
      const BL = [[-22, -74, 19], [22, -76, 19], [-12, -98, 22], [14, -100, 21], [0, -82, 24], [1, -116, 17]];
      const tree = (g, x, y, k, pal, seed, dots) => { let sd = seed; const rnd = () => (sd = (sd * 9301 + 49297) % 233280) / 233280;
        const q = (a, b) => [x + a * k, y + b * k], cs = BL.map(([a, b, r]) => [a + (rnd() - 0.5) * 6, b + (rnd() - 0.5) * 5, r * (0.9 + rnd() * 0.2)]);
        const [ink, trunk, dk, mid, lt] = pal, lw = 2.2 * k + 0.6;
        const [ax, ay] = q(-6, 0), [bx, by] = q(-4, -66), [cx, cy] = q(4, -66), [ex, ey] = q(6, 0);
        P(g, 'M' + r2(ax - 3 * k) + ' ' + r2(ay) + 'Q' + r2(ax) + ' ' + r2(ay - 6 * k) + ' ' + r2(bx) + ' ' + r2(by) + 'L' + r2(cx) + ' ' + r2(cy) + 'Q' + r2(ex) + ' ' + r2(ey - 6 * k) + ' ' + r2(ex + 3 * k) + ' ' + r2(ey) + 'Z', trunk, ink ? { stroke: ink, 'stroke-width': r2(lw), 'stroke-linejoin': 'round' } : null);
        if (ink) P(g, cs.map(([a, b, r]) => C(...q(a, b), (r + 2.4) * k + 0.6)).join(''), ink);
        P(g, cs.map(([a, b, r]) => C(...q(a, b), r * k)).join(''), dk);
        P(g, cs.map(([a, b, r]) => C(...q(a - r * 0.14, b - r * 0.16), r * k * 0.78)).join(''), mid);
        P(g, cs.filter((c, i) => i % 2 === 0).map(([a, b, r]) => C(...q(a - r * 0.3, b - r * 0.34), r * k * 0.36)).join(''), lt);
        if (!ink) return;
        let lf = ''; for (let i = 0; i < 7; i++) { const [a, b, r] = cs[i % 6], [lx, ly] = q(a + (rnd() - 0.5) * r, b + (rnd() - 0.3) * r * 0.8), w = 2.4 * k, h = 1.2 * k; lf += 'M' + r2(lx - w) + ' ' + r2(ly + h) + 'Q' + r2(lx) + ' ' + r2(ly - 2 * h) + ' ' + r2(lx + w) + ' ' + r2(ly - h) + 'Q' + r2(lx) + ' ' + r2(ly + 2 * h) + ' ' + r2(lx - w) + ' ' + r2(ly + h) + 'Z'; }
        P(g, lf, dk);
        if (dots) { let d = ''; const n = dots === 'apple' ? 6 : 9; for (let i = 0; i < n; i++) { const [a, b, r] = cs[i % 6], [px, py] = q(a + (rnd() - 0.5) * r * 1.3, b + (rnd() - 0.5) * r * 1.2); d += C(px, py, (dots === 'apple' ? 2.7 : 1.5) * k + 0.3); }
          P(g, d, dots === 'apple' ? '#e8392f' : dots === 'pink' ? '#ffd3e6' : '#ffffff', dots === 'apple' ? { stroke: '#8f1f18', 'stroke-width': r2(0.8 * k + 0.3) } : null); } };
      const LIVE = ['#4b3b22', '#7c5333', '#3f9e37', '#6cc24f', '#aee87c'], MIDP = ['#6a5a40', '#8f7256', '#63ad55', '#8fcc73', '#bfe6a2'], PALE = [null, '#c6c0b4', '#c6e1b6', '#d6ebc9', '#e7f4dc'];
      const DOTS = ['white', 'apple', 'white', 'pink', 'white', 'white', 'apple', 'pink'];
      row(0.22, 700, (g, x0) => { P(g, 'M' + x0 + ' ' + HZ + 'V' + (HZ - 16) + 'Q' + (x0 + 175) + ' ' + (HZ - 28) + ' ' + (x0 + 350) + ' ' + (HZ - 17) + 'T' + (x0 + 700) + ' ' + (HZ - 16) + 'V' + HZ + 'Z', '#cfe7bf');
        for (let i = 0; i < 14; i++) tree(g, x0 + 18 + i * 50, HZ - 14, 0.44 + (i * 37 % 10) / 70, PALE, 11 + i * 7); });
      row(0.32, 744, (g, x0) => { for (let i = 0; i < 12; i++) tree(g, x0 + 30 + i * 62, HZ - 6, 0.68 + (i * 53 % 10) / 60, MIDP, 3 + i * 17, i % 3 ? 'white' : 'pink'); });
      // the neighbours' houses, as the crib's backyard house (2026-12-14, the user: keep the houses and the fence, in the crib's look):
      // clapboard walls, an orange trim under the eaves, white-framed windows with blue shutters; outlined as Stack's trees
      const INK = '#4b3b22';
      const house = (g, x, k, wall, board, roof, roofHi) => { const w = 150 * k, h = 62 * k, rh = 44 * k, y = HZ - 30, L = x - w / 2, T = y - h, ol = { stroke: INK, 'stroke-width': 2, 'stroke-linejoin': 'round' };
        P(g, 'M' + r2(L) + ' ' + r2(T) + 'H' + r2(L + w) + 'V' + (y + 30) + 'H' + r2(L) + 'Z', wall, ol);
        let d = ''; for (let yy = T + 7 * k; yy < y + 30; yy += 7 * k) d += 'M' + r2(L + 1) + ' ' + r2(yy) + 'H' + r2(L + w - 1); P(g, d, 'none', { stroke: board, 'stroke-width': 1.2 });
        P(g, 'M' + r2(L - 2) + ' ' + r2(T) + 'H' + r2(L + w + 2) + 'V' + r2(T + 5 * k) + 'H' + r2(L - 2) + 'Z', '#d8691f', { stroke: INK, 'stroke-width': 1.4 });
        const ox = 10 * k; P(g, 'M' + r2(L - ox) + ' ' + r2(T + 1) + 'L' + r2(x) + ' ' + r2(T - rh) + 'L' + r2(L + w + ox) + ' ' + r2(T + 1) + 'Z', roof, ol);
        d = ''; for (let j = 1; j <= 3; j++) { const f = j / 4, yy = T - rh + rh * f; d += 'M' + r2(x - (w / 2 + ox) * f + 3) + ' ' + r2(yy) + 'H' + r2(x + (w / 2 + ox) * f - 3); } P(g, d, 'none', { stroke: roofHi, 'stroke-width': 1.4, 'stroke-linecap': 'round' });
        [-0.28, 0.28].forEach(u => { const cx = x + u * w, ww = 22 * k, hh = 20 * k, wy = T + 14 * k;
          P(g, 'M' + r2(cx - ww / 2 - 8 * k) + ' ' + r2(wy) + 'h' + r2(7 * k) + 'v' + r2(hh) + 'h' + r2(-7 * k) + 'ZM' + r2(cx + ww / 2 + k) + ' ' + r2(wy) + 'h' + r2(7 * k) + 'v' + r2(hh) + 'h' + r2(-7 * k) + 'Z', '#7cb6d3', { stroke: INK, 'stroke-width': 1.2 });
          S('rect', { x: r2(cx - ww / 2), y: r2(wy), width: r2(ww), height: r2(hh), rx: 2, fill: 'url(#dkPane)', stroke: '#ffffff', 'stroke-width': 2.6 }, g);
          P(g, 'M' + r2(cx) + ' ' + r2(wy) + 'v' + r2(hh) + 'M' + r2(cx - ww / 2) + ' ' + r2(wy + hh / 2) + 'h' + r2(ww), 'none', { stroke: '#ffffff', 'stroke-width': 1.8 });
          S('rect', { x: r2(cx - ww / 2 - 1.3), y: r2(wy - 1.3), width: r2(ww + 2.6), height: r2(hh + 2.6), rx: 3, fill: 'none', stroke: INK, 'stroke-width': 1 }, g); }); };
      const FT = 792, HS = [[150, 1, '#f6e7cf', '#e2cca6', '#d9826a', '#e9a28c'], [560, 0.85, '#ece3f4', '#d4c7e4', '#9a86c4', '#b7a6dc']];
      // the near row: big outlined trees close together (some in blossom, some with apples), the houses among them, round bushes
      // over the fence and the fence: weathered wooden pickets on two rails, as the crib's
      row(0.45, FT, (g, x0) => { const inHouse = x => HS.some(([hx, k]) => Math.abs(x - hx) < 75 * k - 10);
        for (let i = 0; i < 11; i++) { const x = 20 + i * 72; if (!inHouse(x)) tree(g, x0 + x, HZ + 2, 0.94 + (i * 71 % 10) / 45, LIVE, 5 + i * 13, DOTS[i % 8]); }
        HS.forEach(([x, k, wall, board, roof, hi]) => house(g, x0 + x, k, wall, board, roof, hi));
        const fy = HZ - 38; let bo = '', bd = '', bm = '', bl = '';
        for (let x = 8; x < FT; x += 30) { if (inHouse(x)) continue; const r = 11 + (x * 7 % 5), cx = x0 + x, cy = fy + 2;
          bo += C(cx, cy, r + 2.2); bd += C(cx, cy, r); bm += C(cx - r * 0.18, cy - r * 0.2, r * 0.74); bl += C(cx - r * 0.36, cy - r * 0.4, r * 0.3); }
        S('rect', { x: x0, y: fy + 4, width: FT, height: HZ - fy - 2, fill: '#5daa45' }, g); P(g, bo, INK); P(g, bd, '#3f9e37'); P(g, bm, '#6cc24f'); P(g, bl, '#aee87c');
        S('rect', { x: x0, y: fy + 10, width: FT, height: 6, fill: '#d8bf94', stroke: '#6e5236', 'stroke-width': 1 }, g); S('rect', { x: x0, y: fy + 26, width: FT, height: 6, fill: '#d8bf94', stroke: '#6e5236', 'stroke-width': 1 }, g);
        let d = '', gr = ''; for (let x = x0; x < x0 + FT; x += 18) { d += 'M' + x + ' ' + (fy + 40) + 'V' + (fy + 6) + 'L' + (x + 6) + ' ' + fy + 'L' + (x + 12) + ' ' + (fy + 6) + 'V' + (fy + 40) + 'Z'; if (x % 36 === 0) gr += 'M' + (x + 5) + ' ' + (fy + 14) + 'v' + (10 + x % 7); }
        P(g, d, '#ecdcbc', { stroke: '#6e5236', 'stroke-width': 1.2, 'stroke-linejoin': 'round' }); P(g, gr, 'none', { stroke: '#cfb68a', 'stroke-width': 0.9, 'stroke-linecap': 'round' }); });
      S('rect', { x: -20, y: HZ, width: W + 40, height: H - HZ + 20, fill: 'url(#dkGrass)' }, bg);
      // the lawn: blades in little fans, flowers, mushrooms and stones (deeper down = bigger)
      row(0.8, 780, (g, x0) => { let sd = 7; const rnd = () => (sd = (sd * 9301 + 49297) % 233280) / 233280; let d = '';
        for (let i = 0; i < 60; i++) { const x = x0 + rnd() * 780, y = HZ + 6 + rnd() * (CY - HZ - 6), k = 0.6 + (y - HZ) / (CY - HZ) * 0.8;
          d += 'M' + r2(x - 3 * k) + ' ' + r2(y - 6 * k) + 'L' + r2(x - 1 * k) + ' ' + r2(y) + 'M' + r2(x + 0.4 * k) + ' ' + r2(y - 8 * k) + 'L' + r2(x) + ' ' + r2(y) + 'M' + r2(x + 3.2 * k) + ' ' + r2(y - 5.5 * k) + 'L' + r2(x + 1 * k) + ' ' + r2(y); }
        P(g, d, 'none', { stroke: '#5fae46', 'stroke-width': 1.1, 'stroke-linecap': 'round' }); sd = 99;
        for (let i = 0; i < 14; i++) { const x = x0 + rnd() * 780, y = HZ + 12 + rnd() * (CY - HZ - 24), k = 0.7 + (y - HZ) / (CY - HZ) * 0.6, c = ['#ffd1e8', '#fff3a8', '#ffffff', '#d9c8ff'][i % 4];
          let f = ''; for (let j = 0; j < 5; j++) f += C(x + Math.cos(j * 1.2566) * 2.6 * k, y + Math.sin(j * 1.2566) * 2.6 * k, 1.9 * k); P(g, f, c); P(g, C(x, y, 1.3 * k), '#ffb84a'); }
        [[120, 0.4], [470, 0.75], [690, 0.3], [330, 0.15]].forEach(([x, u]) => { const y = HZ + 10 + u * (CY - HZ - 18), k = 1.6 + u * 1.1, mx = x0 + x;   // a mushroom
          P(g, 'M' + r2(mx - 1.6 * k) + ' ' + r2(y) + 'V' + r2(y - 4 * k) + 'H' + r2(mx + 1.6 * k) + 'V' + r2(y) + 'Z', '#f6ecdc', { stroke: '#8a6a4a', 'stroke-width': 0.7 });
          P(g, 'M' + r2(mx - 5 * k) + ' ' + r2(y - 3.6 * k) + 'Q' + r2(mx) + ' ' + r2(y - 10 * k) + ' ' + r2(mx + 5 * k) + ' ' + r2(y - 3.6 * k) + 'Z', '#d9824e', { stroke: '#7a4428', 'stroke-width': 0.8, 'stroke-linejoin': 'round' });
          P(g, C(mx - 1.6 * k, y - 5.6 * k, 0.8 * k) + C(mx + 1.8 * k, y - 4.9 * k, 0.6 * k), '#fff4e6'); });
        [[230, 0.55, 1.9], [560, 0.35, 1.5], [760, 0.7, 2.3], [380, 0.9, 1.7]].forEach(([x, u, k]) => { const y = HZ + 10 + u * (CY - HZ - 18), sx = x0 + x;   // a stone
          P(g, 'M' + r2(sx - 7 * k) + ' ' + r2(y) + 'Q' + r2(sx - 6 * k) + ' ' + r2(y - 6 * k) + ' ' + r2(sx) + ' ' + r2(y - 6 * k) + 'Q' + r2(sx + 7 * k) + ' ' + r2(y - 6 * k) + ' ' + r2(sx + 7 * k) + ' ' + r2(y) + 'Z', '#9ea4ab', { stroke: '#6f757d', 'stroke-width': 0.8 });
          P(g, 'M' + r2(sx - 4 * k) + ' ' + r2(y - 3.6 * k) + 'Q' + r2(sx) + ' ' + r2(y - 5.6 * k) + ' ' + r2(sx + 3 * k) + ' ' + r2(y - 4.4 * k), 'none', { stroke: '#c8cdd2', 'stroke-width': 1.2, 'stroke-linecap': 'round' }); }); });
      // the sidewalk (the old court, in the new look; the user 2026-12-14): concrete slabs under a curb with an outlined edge, the joints
      // cut with a bevel, speckles and hairline cracks, the lawn's blades over its edge; all sliding with the world
      S('rect', { x: -20, y: CY, width: W + 40, height: H - CY + 20, fill: 'url(#dkCourt)' }, bg);
      S('rect', { x: -20, y: CY, width: W + 40, height: 6, fill: '#f8f4ec' }, bg); S('rect', { x: -20, y: CY + 6, width: W + 40, height: 2, fill: '#c3b8a5' }, bg);
      S('rect', { x: -20, y: CY - 0.8, width: W + 40, height: 1.8, fill: '#7d7262' }, bg);
      const JT = 936;
      row(1, JT, (g, x0) => { let sd = 31; const rnd = () => (sd = (sd * 9301 + 49297) % 233280) / 233280; let j = '', jh = '', d = '', e = '', b = '', ck = '';
        for (let x = x0; x < x0 + JT; x += 156) { j += 'M' + x + ' ' + (CY + 8) + 'L' + (x - 14) + ' ' + H; jh += 'M' + (x + 2) + ' ' + (CY + 8) + 'L' + (x - 12) + ' ' + H; j += 'M' + (x + 2) + ' ' + CY + 'V' + (CY + 6); }
        for (let i = 0; i < 60; i++) { const x = x0 + rnd() * JT, y = CY + 11 + rnd() * (H - CY - 12); d += C(x, y, 0.8 + rnd() * 0.7); }
        for (let i = 0; i < 30; i++) { const x = x0 + rnd() * JT, y = CY + 11 + rnd() * (H - CY - 12); e += C(x, y, 0.7 + rnd() * 0.5); }
        for (let x = x0 + 6; x < x0 + JT; x += 22 + rnd() * 26) b += 'M' + r2(x - 3) + ' ' + (CY - 5) + 'L' + r2(x - 1) + ' ' + (CY + 1) + 'M' + r2(x + 0.5) + ' ' + (CY - 7) + 'L' + r2(x) + ' ' + (CY + 1) + 'M' + r2(x + 3.4) + ' ' + (CY - 4.5) + 'L' + r2(x + 1) + ' ' + (CY + 1);
        ck = 'M' + (x0 + 40) + ' ' + (CY + 24) + 'l14 -2l12 4l10 -3M' + (x0 + 520) + ' ' + (CY + 36) + 'l18 4l9 -2l11 1M' + (x0 + 790) + ' ' + (CY + 18) + 'l10 5l12 -1';
        P(g, jh, 'none', { stroke: '#faf6ef', 'stroke-width': 1.4 }); P(g, j, 'none', { stroke: '#9f9483', 'stroke-width': 1.8 });
        P(g, d, '#c9bfae'); P(g, e, '#fbf8f2'); P(g, ck, 'none', { stroke: '#aca18f', 'stroke-width': 1.1, 'stroke-linecap': 'round', 'stroke-linejoin': 'round' });
        P(g, b, 'none', { stroke: '#5fae46', 'stroke-width': 1.2, 'stroke-linecap': 'round' }); });
      // ---------- layers the game moves ----------
      const hoopsB = S('g', {}, bg), glow = S('ellipse', { fill: 'none', 'stroke-width': 0, opacity: 0 }, bg), shK = S('ellipse', { rx: 21 * s, ry: 3 * s, fill: '#3a2a55', opacity: 0.16 }, bg), shB = S('ellipse', { rx: RB * s, ry: 2.6 * s, fill: '#3a2a55', opacity: 0.18 }, bg);
      const trailP = S('path', { fill: '#ffffff', opacity: 0.55 }, fg), slotA = S('g', {}, fg), hoopsF = S('g', {}, fg), slotB = S('g', {}, fg), crownG = S('g', { visibility: 'hidden' }, fg), coinsL = S('g', {}, fg);
      S('path', { d: 'M-11 0L-12 -12L-5.5 -6L0 -15L5.5 -6L12 -12L11 0Z', fill: '#ffd84a', stroke: '#b97a00', 'stroke-width': 1.4, 'stroke-linejoin': 'round' }, crownG); S('circle', { cy: -4.5, r: 2, fill: '#ff6f91' }, crownG);
      const ballB = S('g', {}, slotA), ballS = S('g', {}, slotA), R0 = RB * s;
      S('circle', { r: r2(R0), fill: 'url(#ygBall)' }, ballB); S('ellipse', { cx: r2(-R0 * 0.35), cy: r2(-R0 * 0.4), rx: r2(R0 * 0.4), ry: r2(R0 * 0.25), fill: '#ffffff', opacity: 0.35 }, ballB);
      S('path', { d: 'M' + r2(-R0) + ' 0H' + r2(R0) + 'M' + r2(R0 * 0.1) + ' ' + r2(-R0) + 'Q' + r2(-R0 * 0.3) + ' 0 ' + r2(R0 * 0.1) + ' ' + r2(R0) + 'M' + r2(-R0 * 0.62) + ' ' + r2(-R0 * 0.78) + 'Q' + r2(-R0 * 0.2) + ' 0 ' + r2(-R0 * 0.62) + ' ' + r2(R0 * 0.78) + 'M' + r2(R0 * 0.66) + ' ' + r2(-R0 * 0.74) + 'Q' + r2(R0 * 0.3) + ' 0 ' + r2(R0 * 0.66) + ' ' + r2(R0 * 0.74),
        fill: 'none', stroke: '#7a3410', 'stroke-width': 1.3, 'stroke-linecap': 'round', opacity: 0.85 }, ballS);
      const me = ctx.creature(ctx.playerKey, { yaw: 14 });
      // ---------- state ----------
      let start0 = 0, b, phase, cam, hoops, coins, smooth, mult, made, real, facing, dead, won, tapped, t, trail, trailT, flapT, denyT, told, kid, wind, spd, dribU, live = false, crown = false, bestRun = 0, ballIn = null, lastTm = 0, settled = false, fly = [];
      try { crown = localStorage.getItem(LS + '.crown') === '1'; bestRun = +localStorage.getItem(LS + '.run') || 0; } catch (e) {}
      const size = i => i >= REAL ? 1 : 1 + (BIG - 1) * Math.pow(1 - i / REAL, 1.5), multOf = n => n < 3 ? 1 : 2, target = () => hoops.find(o => !o.scored), X = x => (x - cam) * s;
      // ---------- hoops: a hoop on its stand; (x, y) = the rim's middle. Side-on hoops: the board is a thin box past the rim
      // (face = its front), the pole behind it. Facing hoops: the board behind the rim, out of the ball's way. end = past this x the
      // hoop is missed; left / right = how far its drawing reaches ----------
      function mkHoop(i, x, y) { const k = size(i), R = RR * k, front = i >= FACE, face = x + R + Math.min(7 * k, 8), T = 5 * k;
        const o = { i, k, x, y, RR: R, front, gold: i === LAST, face, T, top: y - 41 * k, bot: y + 7 * k, pole: front ? x : face + T + 26 * k, scored: false, touched: false, sway: 0 };
        o.end = front ? x + R : face + T; o.left = front ? x - 41 * k : x - R; o.right = front ? x + 41 * k : o.pole + 16 * k; drawHoop(o); return o; }
      function nextHoop(p) { if (!p) return mkHoop(start0, cl(LW * (1 - LEAD) - 150, 230, 340), 172);
        const i = p.i + 1, k = size(i), f = Math.min(1, i / REAL), v = 55 + 25 * f, x = p.end + rand(170, 225) - 20 * f + RR * k;
        return mkHoop(i, x, i === LAST ? 150 : cl(p.y + rand(-v, v), Math.max(84, 41 * k + 22), 204)); }
      function more() { const l = hoops[hoops.length - 1]; if (l.i < LAST) hoops.push(nextHoop(l)); }
      // its drawing, in world units round the rim's x (the groups are slid and scaled by s)
      // the hoops are gold (2026-12-14, the user: 'it should be a golden hoop'), outlined dark brown as Stack's drawings; hoop 999,
      // the golden hoop, still stands out: an all-gold board, a trophy on top and twinkles
      const HI = '#4b3b22', GP = '#e9b23a', GPH = '#fff0a8', GB = '#d99a1c', GBH = '#ffd84a', GW = '#5a3b12', GT = '#e0a21c';
      const OW = sk => r2(Math.max(1.2 / s, 1.1 * sk));
      function sign(g, txt, x, y, fill, ink) { const w = txt.length * 6.2 + 12; x += w / 2 + 5;   // hung right of the pole, clear of the creature waiting on its left
        S('rect', { x: r2(x - w / 2), y: r2(y - 8), width: r2(w), height: 16, rx: 8, fill, stroke: HI, 'stroke-width': 1.5 }, g);
        S('text', { x: r2(x), y: r2(y + 4), 'font-family': 'Fredoka, Nunito, sans-serif', 'font-weight': 700, 'font-size': 11, 'text-anchor': 'middle', fill: ink }, g).textContent = txt; }
      function base(g, o, b0, gy, bw, bh) {   // the weighted base on small wheels, the hoop's number on it
        S('rect', { x: r2(b0), y: r2(gy - bh), width: r2(bw), height: r2(bh), rx: r2(Math.min(bh / 2, 5)), fill: GB, stroke: HI, 'stroke-width': OW(1) }, g);
        S('rect', { x: r2(b0 + 2), y: r2(gy - bh + 1.5), width: r2(bw - 4), height: r2(bh * 0.35), rx: 2, fill: GBH }, g);
        [b0 + 7, b0 + bw - 7].forEach(wx => S('circle', { cx: r2(wx), cy: r2(gy - 1.5), r: 3.2, fill: GW, stroke: HI, 'stroke-width': 1 }, g));
        const fz = Math.min(bh * 0.78, 9); S('text', { x: r2(b0 + bw / 2), y: r2(gy - bh * 0.42 + fz * 0.36), 'font-family': 'Fredoka, Nunito, sans-serif', 'font-weight': 700, 'font-size': r2(fz), 'text-anchor': 'middle', fill: '#4a2f00' }, g).textContent = String(o.i + 1); }
      function pole(g, x, y, pw, ph, sk) { S('rect', { x: r2(x - pw / 2), y: r2(y), width: r2(pw), height: r2(ph), fill: GP, stroke: HI, 'stroke-width': OW(sk) }, g);
        S('rect', { x: r2(x - pw / 2 + pw * 0.18), y: r2(y + 1), width: r2(pw * 0.22), height: r2(ph - 2), fill: GPH, opacity: 0.7 }, g); }
      function drawHoop(o) { const g = o.gB = S('g', {}, hoopsB), k = o.k, gy = GROUND, sk = Math.sqrt(k), L = x => x - o.x, ow = OW(sk);
        if (!o.front) { const px = L(o.pole), pw = 3 + 1.6 * k, armY = o.y - 19 * k, bx = L(o.face + o.T), bw = 40 * k, bh = 11 * sk, b0 = px - bw * 0.62, ph = gy - armY + 10 * k - bh * 0.5;
          S('ellipse', { cx: r2(px - bw * 0.12), cy: gy + 3, rx: r2(bw * 0.6), ry: 3.5, fill: '#5a3a20', opacity: 0.16 }, g);
          const brace = 'M' + r2(px) + ' ' + r2(gy - bh - 34 * k) + 'L' + r2(b0 + 6) + ' ' + r2(gy - bh * 0.6);
          S('path', { d: brace, stroke: HI, 'stroke-width': r2(pw * 0.55 + 2 * ow), 'stroke-linecap': 'round' }, g); S('path', { d: brace, stroke: GT, 'stroke-width': r2(pw * 0.55), 'stroke-linecap': 'round' }, g);
          pole(g, px, armY - 10 * k, pw, ph, sk);
          const aw = Math.max(1.5 / s, 2.2 * sk); let arms = ''; [-7, 7].forEach(dy => { arms += 'M' + r2(bx) + ' ' + r2(armY + dy * k) + 'L' + r2(px) + ' ' + r2(armY + (dy - 3) * k); });
          S('path', { d: arms, stroke: HI, 'stroke-width': r2(aw + 2 * ow), 'stroke-linecap': 'round' }, g); S('path', { d: arms, stroke: GT, 'stroke-width': r2(aw), 'stroke-linecap': 'round' }, g);
          base(g, o, b0, gy, bw, bh); if (o.i === REAL) sign(g, 'Real size!', px, gy - bh - 18, '#ffd84a', '#4a2f00');
          // the board seen edge on, the bracket that holds the rim
          const x0 = L(o.face), w = o.T, y0 = o.top, h = o.bot - o.top;
          S('rect', { x: r2(o.RR), y: r2(o.y - 1.5 * k), width: r2(x0 - o.RR + 1 / s), height: r2(3.5 * k), fill: GT, stroke: HI, 'stroke-width': ow }, g);
          S('path', { d: 'M' + r2(o.RR * 0.7) + ' ' + r2(o.y) + 'L' + r2(x0 + 1 / s) + ' ' + r2(o.y + 6 * k) + 'L' + r2(x0 + 1 / s) + ' ' + r2(o.y + 3 * k) + 'Z', fill: GT, stroke: HI, 'stroke-width': ow, 'stroke-linejoin': 'round' }, g);
          S('rect', { x: r2(x0), y: r2(y0), width: r2(w), height: r2(h), rx: r2(Math.min(w / 2, 2.5)), fill: o.gold ? 'url(#dkGold)' : '#fffdf5', stroke: HI, 'stroke-width': r2(Math.max(1.5 / s, 1.4 * sk)) }, g);
          S('rect', { x: r2(x0), y: r2(y0 + h * 0.52), width: r2(Math.max(1 / s, w * 0.35)), height: r2(h * 0.3), fill: GT }, g);
        } else { const pw = 3 + 1.6 * k, bw = 34 * k, bh = 11 * sk, py = o.top + 20 * k, ph = gy - py - bh * 0.5;   // facing you: the base and pole straight on, the whole board behind the rim
          S('ellipse', { cx: 0, cy: gy + 3, rx: r2(bw * 0.75), ry: 3.5, fill: '#5a3a20', opacity: 0.16 }, g);
          pole(g, 0, py, pw, ph, sk);
          base(g, o, -bw / 2, gy, bw, bh); if (o.i === FACE) sign(g, 'No bank shots!', 0, gy - bh - 18, '#ff8fb8', '#4b1a3a'); if (o.gold) sign(g, 'Golden hoop!', 0, gy - bh - 18, '#ffd84a', '#4a2f00');
          const lw = r2(Math.max(2 / s, 2.2 * sk));   // the board: white in a gold frame, a dark outline round it; the golden hoop's all gold
          S('rect', { x: r2(-41 * k), y: r2(o.top), width: r2(82 * k), height: r2(o.bot - o.top), rx: 3, fill: o.gold ? 'url(#dkGold)' : '#fffdf5', stroke: HI, 'stroke-width': r2(lw + 2 * ow) }, g);
          S('rect', { x: r2(-41 * k), y: r2(o.top), width: r2(82 * k), height: r2(o.bot - o.top), rx: 3, fill: 'none', stroke: GT, 'stroke-width': lw }, g);
          S('rect', { x: r2(-13 * k), y: r2(o.y - 20 * k), width: r2(26 * k), height: r2(19 * k), fill: 'none', stroke: GT, 'stroke-width': r2(Math.max(1.5 / s, 1.6 * sk)) }, g);
          S('rect', { x: r2(-5 * k), y: r2(o.y - 4 * k), width: r2(10 * k), height: r2(4 * k), fill: GT, stroke: HI, 'stroke-width': ow }, g);
          if (o.gold) { const y = o.top, tr = S('g', { transform: 'translate(0 ' + r2(y) + ')' }, g);   // the golden hoop: a trophy on top, twinkles round it
            S('rect', { x: -9, y: -5, width: 18, height: 5, rx: 1.5, fill: '#ffd84a', stroke: HI, 'stroke-width': 1.4 }, tr); S('rect', { x: -2, y: -11, width: 4, height: 6, fill: '#ffd84a', stroke: HI, 'stroke-width': 1 }, tr);
            S('path', { d: 'M-11 -26H11Q10 -11 0 -11Q-10 -11 -11 -26Z', fill: '#ffd84a', stroke: HI, 'stroke-width': 1.4 }, tr); [-1, 1].forEach(sd => S('circle', { cx: sd * 12, cy: -21, r: 4, fill: 'none', stroke: HI, 'stroke-width': 1.4 }, tr));
            for (let i = 0; i < 5; i++) { const a = i * 1.26, x = Math.cos(a) * 48, yy = 10 + Math.sin(a) * 30; S('path', { d: 'M0 -5Q0 0 5 0Q0 0 0 5Q0 0 -5 0Q0 0 0 -5Z', transform: 'translate(' + r2(x) + ' ' + r2(yy) + ')', fill: '#fff6a8' }, tr); } } }
        // the back of the rim (behind the ball), then in fg: the net and the front of the rim (over it); each rim on a dark outline
        const ry = r2(o.RR * 0.24), rb = 'M' + r2(-o.RR) + ' ' + r2(o.y) + 'A' + r2(o.RR) + ' ' + ry + ' 0 0 1 ' + r2(o.RR) + ' ' + r2(o.y), rf = 'M' + r2(-o.RR) + ' ' + r2(o.y) + 'A' + r2(o.RR) + ' ' + ry + ' 0 0 0 ' + r2(o.RR) + ' ' + r2(o.y);
        const wb = Math.max(2 / s, o.RR * 0.16), wf = Math.max(2.5 / s, o.RR * 0.18);
        S('path', { d: rb, fill: 'none', stroke: HI, 'stroke-width': r2(wb + 2 * ow), 'stroke-linecap': 'round' }, g); S('path', { d: rb, fill: 'none', stroke: '#c98f14', 'stroke-width': r2(wb), 'stroke-linecap': 'round' }, g);
        const f = o.gF = S('g', {}, hoopsF); o.net = S('path', { d: netD(o), fill: 'none', stroke: '#ffffff', 'stroke-opacity': 0.95, 'stroke-width': r2(Math.max(1 / s, o.RR * 0.06)), 'stroke-linecap': 'round' }, f); o.netSw = 0;
        S('path', { d: rf, fill: 'none', stroke: HI, 'stroke-width': r2(wf + 2 * ow), 'stroke-linecap': 'round' }, f); S('path', { d: rf, fill: 'none', stroke: '#ffcf33', 'stroke-width': r2(wf), 'stroke-linecap': 'round' }, f);
        S('path', { d: rf, fill: 'none', stroke: '#fff3b0', 'stroke-width': r2(wf * 0.3), 'stroke-linecap': 'round', transform: 'translate(0 ' + r2(-wf * 0.22) + ')' }, f); }
      function netD(o) { const R = o.RR, y = o.y, sw = o.sway, d = R * 1.15 * (1 + sw * 0.25), bw = R * 0.58 * (1 - sw * 0.15); let p = '';
        for (let i = 0; i <= 6; i++) { const u = i / 6; p += 'M' + r2(-R + 2 * R * u) + ' ' + r2(y) + 'L' + r2(-bw + 2 * bw * u + sw * R * 0.1) + ' ' + r2(y + d); }
        for (let j = 1; j <= 2; j++) { const f = j / 3, w = lerp(R, bw, f); p += 'M' + r2(-w) + ' ' + r2(y + d * f) + 'L' + r2(w) + ' ' + r2(y + d * f); } return p; }
      function dropHoop(o) { o.gB.remove(); o.gF.remove(); }
      // ---------- the HUD: the score pill is the coins; the second pill says which hoop (and the double) ----------
      function pill() { const o = target(); ctx.timer((mult > 1 ? '×2 · ' : '') + 'Hoop ' + (o ? o.i + 1 : LAST + 1)); }
      function pillXY() { try { const st = fg.parentNode, p = st.querySelector('.yg-score'), r = p && p.getBoundingClientRect(), R = st.getBoundingClientRect(); if (r && r.width > 0 && R.width > 0) return [(r.left + r.width / 2 - R.left) / R.width * W, (r.top + r.height / 2 - R.top) / R.height * H]; } catch (e) {} return [W - 120, 30]; }
      // ---------- physics (the prototype's): forward speed creeps up as you go (108 -> 148); when the hoops face you there's no board
      // to stop the ball, so it drops back to 112 and creeps up slower (+0.5 a hoop, to 132). Eased, so the ball never jerks ----------
      const speedFor = o => o && o.front ? Math.min(132, 112 + 0.5 * (o.i - FACE)) : 108 + Math.min(40, made * 1.4);
      // one step of h seconds for ball b among hoops hs: 1 when b drops through a hoop, -1 the moment it can no longer go in, else 0.
      // live = the real game (sounds, coins, the end); otherwise a dry run
      function step(b, hs, h, base, lv) { const r = RB, py = b.y;
        if (b.free > 0) { b.free -= h; if (b.free <= 0) b.kx = b.vx - base; } else { b.kx *= Math.pow(0.1, h); b.vx = b.dead ? b.vx * 0.995 : base + b.kx; }
        b.vy = Math.min(560, b.vy + GRAV * h); b.x += b.vx * h; b.y += b.vy * h; b.rot += b.vx * h / r;
        if (b.y > GROUND - r) { b.y = GROUND - r; if (b.vy > 0) { if (lv && b.vy > 140) SFX.thud(); b.vy = -b.vy * 0.5; } }
        if (b.y < r) { b.y = r; b.vy = Math.abs(b.vy) * 0.3; }
        if (b.lock >= 0 && (b.lockT += h) > 3) b.lock = -1;   // never stuck for good
        let res = 0;
        for (const o of hs) {
          if (b.x + r > o.x - o.RR - 8 && b.x - r < o.end + 8) { const rt = o.RR * 0.09;   // the rim's two edges are small posts; a side-on board is a thin box
            hit(b, o.x - o.RR, o.y, o.x - o.RR, o.y, r + rt, 0.55, o, base, lv, false); hit(b, o.x + o.RR, o.y, o.x + o.RR, o.y, r + rt, 0.55, o, base, lv, false);
            if (!o.front) hit(b, o.face, o.top, o.face + o.T, o.bot, r, 0.5, o, base, lv, true); }
          if (o.scored || b.dead || res) continue;
          if (py < o.y && b.y >= o.y && b.vy > 0 && Math.abs(b.x - o.x) < o.RR) { o.scored = true; res = 1; if (b.lock === o.i) b.lock = -1; if (lv) scored(o); continue; }
          let why = '';   // a miss is called the moment the ball can't go in, not when it has rolled past
          if (b.lock === o.i && b.y > o.y + r) why = o.rim ? 'Rimmed out!' : 'Off the backboard!';
          else if (b.y - r > o.y && b.x > o.x - o.RR) why = 'Too low!';
          else if (b.x - r > o.end + 2) why = o.front ? 'Too far!' : b.y < o.top ? 'Over the backboard!' : 'Missed!';
          if (why) { res = -1; if (lv) die(o, why); } }
        return res; }
      // a circle of radius m (the ball) against the box [x0, x1] x [y0, y1]; a box with no size is a point
      function hit(b, x0, y0, x1, y1, m, e, o, base, lv, board) { const cx = cl(b.x, x0, x1), cy = cl(b.y, y0, y1); let nx = b.x - cx, ny = b.y - cy; const d = Math.hypot(nx, ny);
        if (d >= m) return; if (d < 1e-6) { nx = -1; ny = 0; b.x = x0 - m; } else { nx /= d; ny /= d; b.x += nx * (m - d); b.y += ny * (m - d); }
        const vn = b.vx * nx + b.vy * ny; if (vn >= 0) return;
        b.vx -= (1 + e) * vn * nx; b.vy -= (1 + e) * vn * ny;
        if (board && nx < -0.7) { b.free = 0.55; b.vx = Math.max(b.vx, -75); }   // off the board's face: drop back toward the rim, not too fast
        if (b.free > 0) b.kx = 0; else b.kx = b.vx - base;
        o.touched = true; if (board) o.board = true; else o.rim = true;
        if (!o.scored) { if (b.lock !== o.i) { b.lock = o.i; b.lockT = 0; } if (lv && !o.broke) { o.broke = true; breakStreak(); } }   // touching a hoop takes the taps away and breaks the smooth streak
        if (lv && -vn > 50) { if (board) SFX.thud(); else SFX.clang(); } }
      function breakStreak() { if (!smooth && mult === 1) return; if (mult > 1) { SFX.miss(); ctx.toast('Double lost', W / 2, H * 0.24, '#ffb3c0'); } smooth = 0; mult = 1; pill(); }
      function scored(o) { o.sway = 1; made++; const smoothNow = !o.touched, sx = X(o.x), sy = o.y * s;
        if (smoothNow) { smooth++; const m = multOf(smooth); if (m > mult) { mult = m; setTimeout(() => ctx.toast('Double coins!', W / 2, H * 0.24, '#ffe36e', true), 250); }
          ctx.toast(mult > 1 ? 'Smooth!' : 'Smooth ' + smooth + '/3', sx, sy - 40, '#9dffb0'); ctx.burst(sx, sy, 'star', 10, { v: 110, life: 0.6, g: 160 }); }
        const got = COIN * mult; coins += got; spawnCoins(sx, sy, got);
        SFX.swish(); setTimeout(SFX.score, 80); react('cheer', smoothNow);
        if (o.k === 1 && !real) { real = 1; setTimeout(() => ctx.toast('Real-size hoops now!', W / 2, H * 0.4, '#ffe36e'), 450); }
        if (made > bestRun) { bestRun = made; try { localStorage.setItem(LS + '.run', String(made)); } catch (e) {} }
        if (o.gold) champion(o); pill(); }
      // coins fly from the rim up into the coin pill (two of them, the hoop's value split between them)
      function spawnCoins(sx, sy, val) { const [tx, ty] = pillXY(), n = val >= 4 ? 3 : 2; let left = val;
        for (let i = 0; i < n; i++) { const v = i === n - 1 ? left : Math.floor(val / n); left -= v; const g = S('g', {}, coinsL);
          S('circle', { r: 7, fill: '#ffd84a', stroke: '#e09a14', 'stroke-width': 1.6 }, g); S('circle', { r: 4.2, fill: 'none', stroke: '#f2b42a', 'stroke-width': 1.2 }, g); S('ellipse', { cx: -2.2, cy: -2.6, rx: 2, ry: 1.2, fill: '#ffffff', opacity: 0.6 }, g);
          fly.push({ g, sx: sx + rand(-10, 10), sy: sy + rand(-4, 4), tx, ty, t: -i * 0.08, d: 0.62, v }); } }
      function react(st, big) { kid.st = st; kid.t = 0; kid.big = !!big; }
      function finish(title, sub, delay) { settled = true; ctx.setScore(coins); ctx.finish({ title, sub, delay }); }
      function die(o, why) { if (dead) return; dead = b.dead = true; phase = 'over'; SFX.miss(); ctx.toast(why, W / 2, H * 0.32, '#ffffff', true); react('sad'); ctx.hint('');
        finish(why, made + (made === 1 ? ' hoop' : ' hoops') + ' · best run ' + bestRun, 1900); }
      function champion(o) { won = true; b.dead = true; phase = 'over'; crown = true; try { localStorage.setItem(LS + '.crown', '1'); } catch (e) {}   // hoop 999: confetti, 999 golden coins and a crown it keeps
        coins += 999; spawnCoins(X(o.x), o.y * s, 999); for (let i = 0; i < 5; i++) setTimeout(() => ctx.burst(rand(0.15, 0.85) * W, rand(0.15, 0.45) * H, 'confetti', 30, { v: 160, life: 1.4 }), 300 + i * 320);
        react('champ'); SFX.win(); setTimeout(SFX.win, 700); setTimeout(() => ctx.toast('THE GOLDEN HOOP!', W / 2, H * 0.3, '#ffe36e', true), 200);
        finish('Champion!', 'All 999 hoops! +999 golden coins, and your crown stays on.', 3400); }
      // ---------- the creature: dribbles at its side; a tap starts the throw (both paws take the ball at its chest, it crouches, pushes
      // the ball up over its head and lets go where the game starts); then it runs under the next hoop, watches the ball and reacts ----------
      const rigAt = (rx, ry) => [kid.x + (rx - 50) * RU, GROUND - kid.hop + (ry - FOOT) * RU];
      function dribble(dt) {
        if (phase === 'dribble') { const top = rigAt(0, 60)[1], bot = GROUND - RB, u = (t % 0.5) / 0.5, d = Math.abs(2 * u - 1);
          if (dribU < 0.5 && u >= 0.5 && live) SFX.thud(); dribU = u; b.y = bot - (bot - top) * d * (2 - d); b.x = rigAt(86, 0)[0]; b.rot += dt * 2; return; }
        const w = wind, [T1, T2, T3] = WIND, chest = rigAt(50, 70), up = rigAt(50, 14); w.t += dt;
        if (w.t < T1) { const p = SM(w.t / T1); b.x = lerp(w.x, chest[0], p); b.y = lerp(w.y, chest[1], p); }
        else if (w.t < T2) { b.x = chest[0]; b.y = chest[1] + 2 * SM((w.t - T1) / (T2 - T1)); }
        else { const p = Math.pow(Math.min(1, (w.t - T2) / (T3 - T2)), 1.6); b.x = chest[0] + 14 * p; b.y = lerp(chest[1] + 2, up[1], p); }
        b.rot += dt * 1.5;
        if (w.t >= T3) { b.vy = -Math.sqrt(2 * GRAV * Math.max(1, b.y - 150)); b.kx = 0; b.vx = spd; phase = 'throw'; kid.st = 'throw'; kid.t = 0; SFX.whoosh(); ctx.hint('Tap to bounce it · drop it DOWN through the hoop'); } }
      const spotX = o => o.x - o.RR - 16;
      function updKid(dt) { const k = kid; k.t += dt; const o = target();
        if (k.st === 'throw' && k.t > 0.45) { k.st = 'run'; k.t = 0; }
        if (k.st === 'cheer' && k.t > 0.75) { k.st = 'run'; k.t = 0; }
        k.run = 0;
        if ((k.st === 'run' || k.st === 'watch') && o) { const dx = spotX(o) - k.x;
          if (Math.abs(dx) > 3) { if (k.st === 'watch') { k.st = 'run'; k.t = 0; } const v = Math.min(330, 60 + Math.abs(dx) * 4); k.x += Math.sign(dx) * Math.min(Math.abs(dx), v * dt); k.dir = Math.sign(dx);
            k.ph += dt * 15; k.hop = Math.abs(Math.sin(k.ph)) * 7; k.run = Math.min(1, v / 200); }
          else { k.st = 'watch'; k.hop = Math.max(0, k.hop - dt * 60); } }
        if (k.st === 'cheer') k.hop = Math.max(0, Math.sin(Math.PI * Math.min(1, k.t / 0.45))) * (k.big ? 22 : 13);
        if (k.st === 'champ') k.hop = Math.abs(Math.sin(k.t * 6)) * 12;
        if (k.st === 'sad' || k.st === 'dribble' || k.st === 'windup' || k.st === 'throw') k.hop = Math.max(0, k.hop - dt * 60); }
      // its pose this frame (the rig's ext channels): it looks at the ball (head up or down, eyes after it), its arms tell the rest
      function poseKid(dt) { const k = kid, st = k.st, tt = k.t, [T1, T2, T3] = WIND, E = { armL: 40, armR: 40, lift: 0, sq: 0, tilt: 0, lean: 0 };
        const dx = b.x - k.x, dy = (GROUND - k.hop - 46 * RU) - b.y, el = Math.atan2(dy, Math.max(24, Math.abs(dx)));
        E.pitch = cl(el / 0.42, -0.35, 1.8); E.ly = -cl(el / 0.8, -0.7, 1); E.lx = cl(dx / 90, -1, 1); let yaw = cl(10 + dx / 5, -24, 34);
        if (st === 'dribble') { const u = (t % 0.5) / 0.5, d = Math.abs(2 * u - 1); E.armR = lerp(14, 62, d * d); E.armL = 32; E.sq = 0.03 * Math.sin(t * Math.PI * 4); E.pitch = -0.3; E.ly = 0.5; yaw = 16; }
        else if (st === 'windup') { const wt = wind ? wind.t : 0; yaw = 6;
          if (wt < T1) { const a = SM(wt / T1); E.armL = lerp(32, 112, a); E.armR = lerp(40, 112, a); E.sq = 0.08 * a; }
          else if (wt < T2) { E.armL = E.armR = 112; E.sq = 0.08 + 0.08 * SM((wt - T1) / (T2 - T1)); E.pitch = -0.2; E.ly = 0.4; }
          else { const c = Math.min(1, (wt - T2) / (T3 - T2)); E.armL = E.armR = lerp(112, 172, c); E.sq = lerp(0.16, -0.12, c); E.lean = 6 * c; E.lift = 4 * c; E.pitch = lerp(-0.2, 1.3, c); E.ly = lerp(0.4, -1, c); } }
        else if (st === 'throw') { const a = SM(Math.min(1, tt / 0.12)), d = SM(cl((tt - 0.16) / 0.28, 0, 1)); E.armL = E.armR = lerp(lerp(172, 150, a), 40, d); E.sq = -0.12 * (1 - a * 0.6) * (1 - d); yaw = 6; }
        else if (st === 'run') { yaw = 72 * k.dir; E.sq = k.hop < 1.5 ? 0.06 : -0.03; E.armL = 40 + Math.sin(k.ph) * 30; E.armR = 40 - Math.sin(k.ph) * 30; }
        else if (st === 'watch') { const o = target(), near = o && Math.abs(b.x - o.x) < o.RR + 40 && b.y > o.y - 60 && b.y < o.y + 10; if (near && !dead) Object.assign(E, { armL: 118, armR: 118, wide: 1, open: 0.35 }); }
        else if (st === 'cheer' || st === 'champ') { const wv = Math.sin(t * 20) * 14; Object.assign(E, { armL: 150 + wv, armR: 150 - wv, hap: 1, smile: 1, open: 0.6, blush: 0.6, pitch: 0.4, ly: 0, lx: 0 }); yaw = 0;
          if (st === 'cheer' && k.big) yaw = 360 * SM(Math.min(1, tt / 0.5));   // a smooth hoop: a spin in the air
          if (st === 'champ') { const f = (tt % 1.2) / 0.6; yaw = f < 1 ? 360 * SM(f) : 0; } }   // the champion spins on every other jump
        else if (st === 'sad') { const w = Math.sin(tt * Math.PI * 2 / 2.4); Object.assign(E, { sq: 0.14, pitch: -0.55, ly: 0.55, lx: 0, frown: 1, teary: 0.7, earL: -18, earR: -18, armL: 12, armR: 12, lean: 2.4 * w, tilt: 3 * w }); yaw = 0; }
        me.pose(E); if (k.run) me.walk(dt * 1000, k.run, 0); me.yaw(yaw); }
      // ---------- drawing this frame ----------
      function view(dt) {
        for (const w of rows) YG.set(w.g, 'transform', 'translate(' + r2(-(((cam * s * w.k) % w.tw) + w.tw) % w.tw) + ' 0)');
        for (const o of hoops) { const tr = 'translate(' + r2(X(o.x)) + ' 0) scale(' + r2(s) + ')'; YG.set(o.gB, 'transform', tr); YG.set(o.gF, 'transform', tr);
          if (o.sway !== o.netSw) { o.netSw = o.sway; o.net.setAttribute('d', netD(o)); } }
        // the hoop the ball touched glows: hands off now (red for a moment after a tap that didn't count)
        const lo = b.lock >= 0 && !dead && hoops.find(o => o.i === b.lock);
        if (lo) { YG.set(glow, 'cx', r2(X(lo.x))); YG.set(glow, 'cy', r2(lo.y * s)); YG.set(glow, 'rx', r2(lo.RR * s)); YG.set(glow, 'ry', r2(lo.RR * s * 0.24)); YG.set(glow, 'stroke-width', r2(lo.RR * s * 0.34)); YG.set(glow, 'stroke', t - denyT < 0.25 ? '#ff5a78' : '#ffd84a'); YG.set(glow, 'opacity', 0.75); }
        else YG.set(glow, 'opacity', 0);
        // the ball: behind the net while it's in a rim, else in front
        const inside = hoops.some(o => Math.abs(b.x - o.x) < o.RR && b.y > o.y - RB && b.y < o.y + o.RR * 1.2), slot = inside ? slotA : slotB;
        if (ballIn !== slot) { ballIn = slot; slot.appendChild(ballB); slot.appendChild(ballS); }
        const kq = cl((t - flapT) / 0.18, 0, 1), sq = 1 + 0.16 * Math.sin(kq * Math.PI), bx = r2(X(b.x)), by = r2(b.y * s), sc = ' scale(' + r2(1 / Math.sqrt(sq)) + ' ' + r2(sq) + ')';
        YG.set(ballB, 'transform', 'translate(' + bx + ' ' + by + ')' + sc); YG.set(ballS, 'transform', 'translate(' + bx + ' ' + by + ')' + sc + ' rotate(' + Math.round(b.rot * 57.3 % 360) + ')');
        const hg = cl(1 - (GROUND - RB - b.y) / 160, 0.25, 1); YG.set(shB, 'cx', bx); YG.set(shB, 'cy', r2(GROUND * s + 2)); YG.set(shB, 'rx', r2(RB * s * hg)); YG.set(shB, 'opacity', r2(0.2 * hg));
        // a short trail behind the flying ball
        let d = ''; if (phase === 'play' || phase === 'throw' || phase === 'over') trail.forEach(([x, y], i) => { const r = r2(0.8 + 1.6 * i / trail.length) ; d += 'M' + r2(X(x) - r) + ' ' + r2(y * s) + 'a' + r + ' ' + r + ' 0 1 0 ' + r2(2 * r) + ' 0a' + r + ' ' + r + ' 0 1 0 ' + r2(-2 * r) + ' 0'; });
        YG.set(trailP, 'd', d || 'M0 0');
        // the creature, its shadow, its crown
        const kx = X(kid.x), ky = (GROUND - kid.hop) * s; me.set(kx, ky, 100 * RU * s); poseKid(dt);
        YG.set(shK, 'cx', r2(kx)); YG.set(shK, 'cy', r2(GROUND * s + 1)); YG.set(shK, 'rx', r2(21 * s * (1 - kid.hop / 60)));
        if (crown || kid.st === 'champ') { const tw = me.I && me.I.topW, sz = 100 * RU * s, cx = tw ? kx - sz / 2 + tw[0] / 100 * sz : kx, cy = tw ? ky - sz * 0.93 + tw[1] / 100 * sz : ky - sz * 0.62;
          YG.set(crownG, 'visibility', 'visible'); YG.set(crownG, 'transform', 'translate(' + r2(cx) + ' ' + r2(cy + 4) + ') scale(' + r2(s * 0.8) + ')'); } else YG.set(crownG, 'visibility', 'hidden');
        // coins on their way to the pill
        for (let i = fly.length - 1; i >= 0; i--) { const p = fly[i]; p.t += dt; if (p.t < 0) { p.g.setAttribute('visibility', 'hidden'); continue; }
          if (p.t >= p.d) { p.g.remove(); fly.splice(i, 1); if (!settled) ctx.add(p.v); SFX.pop(); continue; }
          const q = YG.ease.io(p.t / p.d), x = lerp(p.sx, p.tx, q), y = lerp(p.sy, p.ty, q) - Math.sin(Math.PI * q) * 70, k = 1 + 0.25 * Math.sin(Math.PI * q), w = Math.cos(p.t * 14);
          p.g.setAttribute('visibility', 'visible'); p.g.setAttribute('transform', 'translate(' + r2(x) + ' ' + r2(y) + ') scale(' + r2(k * Math.max(0.15, Math.abs(w))) + ' ' + r2(k) + ')'); } }
      // ---------- the round ----------
      function reset() {
        if (hoops) hoops.forEach(dropHoop); fly.forEach(p => p.g.remove()); fly = [];
        b = { x: KX + 36, y: GROUND - 32, vy: 0, kx: 0, vx: 0, rot: 0, free: 0, lock: -1, lockT: 0, dead: false };
        phase = 'dribble'; hoops = []; coins = 0; smooth = 0; mult = 1; made = 0; real = start0 >= REAL ? 1 : 0; facing = start0 >= FACE ? 1 : 0; dead = false; won = false; tapped = false; settled = false;
        t = 0; trail = []; trailT = 0; flapT = -9; denyT = -9; told = -1; dribU = 0; wind = null; kid = { x: KX, hop: 0, st: 'dribble', t: 0, ph: 0, big: false, dir: 1, run: 0 };
        hoops.push(nextHoop(null)); for (let i = 0; i < 3; i++) more(); spd = speedFor(hoops[0]); cam = KX + 14 - LW * LEAD; ballIn = null; view(0);
      }
      function down() {
        if (!ctx.playing || dead || won) return;
        if (phase === 'dribble') { phase = 'windup'; kid.st = 'windup'; kid.t = 0; wind = { x: b.x, y: b.y, t: 0 }; return; }
        if (phase !== 'play') return;   // the ball is still on its way up from the throw
        if (b.lock >= 0) { denyT = t; if (told !== b.lock) { told = b.lock; ctx.toast('It\'s up to the bounce!', cl(X(b.x), 120, W - 120), cl((b.y - 40) * s, 70, H - 60), '#ffffff'); } return; }   // the ball touched the rim or the board: hands off
        if (!tapped) ctx.hint(''); tapped = true; b.vy = -KICK; flapT = t; SFX.tap();
      }
      const api = {
        start() { live = true; reset(); pill(); ctx.hint('Tap to throw!'); },
        update(dt) {
          if (!live) { t += dt; if (phase === 'dribble') dribble(dt); view(dt); return; }   // behind the intro: it dribbles
          t += dt; spd += (speedFor(target()) - spd) * Math.min(1, dt * 1.5);
          if (phase === 'dribble' || phase === 'windup') dribble(dt);
          else { const n = Math.max(1, Math.ceil(dt * 240)), h = dt / n; for (let i = 0; i < n; i++) step(b, hoops, h, spd, true);
            if (phase === 'throw' && b.vy >= 0) { phase = 'play'; if (!tapped) ctx.toast('Tap to bounce!', cl(X(b.x), 120, W - 120), cl((b.y - 36) * s, 70, H - 60), '#ffffff'); }
            if ((trailT += dt) > 0.045) { trailT = 0; trail.push([b.x, b.y]); if (trail.length > 10) trail.shift(); } }
          cam = (phase === 'dribble' || phase === 'windup' ? KX + 14 : b.x) - LW * LEAD;
          for (const o of hoops) o.sway = Math.max(0, o.sway - dt * 2);
          const keep = hoops.filter(o => o.right > cam - 60 || o === hoops[hoops.length - 1]); hoops.filter(o => !keep.includes(o)).forEach(dropHoop); hoops = keep;
          while (hoops[hoops.length - 1].i < LAST && hoops[hoops.length - 1].x < cam + LW + 320) more();
          const f = !facing && hoops.find(o => o.front && (o.left - cam) < LW * 0.95); if (f) { facing = 1; ctx.toast('The hoops face you now: no bank shots!', W / 2, H * 0.4, '#ffb3d0'); }
          updKid(dt); view(dt);
        },
        down, key(k, dn) { if (k === ' ' || k === 'ArrowUp' || k === 'Enter') { if (dn) down(); return true; } return false; },
        timeUp() {}, celebrate() {}, destroy() { fly.forEach(p => p.g.remove()); },
        // test hooks
        _st: () => { const o = hoops.find(q => !q.scored && b.x - RB <= q.end + 2), under = hoops.some(q => q.scored && b.x + RB > q.x - q.RR && b.x - RB < q.end && b.y > q.y - RB);
          return { phase, made, coins, mult, smooth, dead, won, hoop: target() ? target().i : null, b: { x: b.x, y: b.y, vx: b.vx, vy: b.vy, lock: b.lock }, o: o ? { y: o.y, k: o.k } : null, under, kid: kid.st, cam }; },
        _start: i => { start0 = i; }, _tap: () => down(),
        // a dry run with the game's own physics: taps at these times (s from now), for T s; 2 = drops smoothly through the next hoop, 1 = drops through, -1 = can't go in, 0 = still going
        _plan(taps, T) { const c = Object.assign({}, b), hs = hoops.map(o => Object.assign({}, o)), hh = 1 / 120, ti = hs.findIndex(q => !q.scored); let k = 0;
          for (let tt = 0; tt < T; tt += hh) { while (k < taps.length && tt >= taps[k] - 1e-9) { if (!(c.lock >= 0)) c.vy = -KICK; k++; } const r = step(c, hs, hh, spd, false); if (r) return r === 1 && !hs[ti].touched ? 2 : r; } return 0; },
      };
      reset(); return api;
    } });
    // the hoop's games side by side on the Yard Games page (its cards in YG.GAMES' order): after Hoop Shot
    const L = YG.GAMES, at = L.findIndex(x => x.id === 'dunk'), af = L.findIndex(x => x.id === 'hoop');
    if (at > af + 1 && af >= 0) L.splice(af + 1, 0, L.splice(at, 1)[0]);
  }; go();
})();
