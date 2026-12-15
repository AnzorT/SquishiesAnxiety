// Yard Mini Games: HOOP CLIMB (Dec 7, user: 'we will take the current game i have, hoop climb and bounce dunk as the games for the
// basketball yard games'). The Yard Hoops prototype's Hoop Climb on the yard games' engine, its rules as the user set them there:
// the ball sits in a hoop's net; a target (red and white rings, no dotted line) sweeps side to side at the height of the next hoop
// up, starting from the end nearer that hoop. Tap anywhere to stop it: the ball is thrown to come down right on that spot, and it
// stays there even when the hoop slides (from hoop 11 on), so you lead a sliding hoop. Stop it in the hoop to climb; near the rim
// the ball hits it and the bounce decides. Every hoop is 2 coins (no stars). The physics are the prototype's, unchanged (world
// units: 380 tall on screen, the ball's hoop 62% of the way down, the backyard's ground at 450).
// Drawing (OPTIMIZATION.md): the backyard and the cloud rows are drawn once and slid; each hoop (a small board behind its rim) is
// drawn once into its groups (board and back of the rim in bg, net and front of the rim in fg) and slid; the target and the ball
// are groups moved; only a swishing net is redrawn.
(function () {
  const go = () => { const YG = window.YardGames; if (!YG || !YG.add) return setTimeout(go, 30); const { S, cl, lerp, SM, r2, SFX } = YG;
  const ICON = '<svg viewBox="0 0 120 84" aria-hidden="true"><rect width="120" height="84" fill="#bfe6ff"/><rect y="74" width="120" height="10" fill="#9fdc6e"/>' +
    '<g transform="translate(34 58)"><rect x="-17" y="-16" width="34" height="19" rx="2" fill="#f7fbff" stroke="#e8473a" stroke-width="1.6"/><path d="M-11 0A11 3 0 0 1 11 0" fill="none" stroke="#c85a1c" stroke-width="2"/><path d="M-11 0L-6 9M0 0V9M11 0L6 9" stroke="#fff" stroke-width="1"/><path d="M-11 0A11 3 0 0 0 11 0" fill="none" stroke="#f07a2e" stroke-width="2.4"/></g>' +
    '<g transform="translate(84 32)"><rect x="-17" y="-16" width="34" height="19" rx="2" fill="#f7fbff" stroke="#e8473a" stroke-width="1.6"/><path d="M-11 0A11 3 0 0 1 11 0" fill="none" stroke="#c85a1c" stroke-width="2"/><path d="M-11 0L-6 9M0 0V9M11 0L6 9" stroke="#fff" stroke-width="1"/><path d="M-11 0A11 3 0 0 0 11 0" fill="none" stroke="#f07a2e" stroke-width="2.4"/></g>' +
    '<circle cx="84" cy="22" r="6" fill="#e8332e" stroke="#3d1268" stroke-width="1"/><circle cx="84" cy="22" r="4" fill="#fff"/><circle cx="84" cy="22" r="2.4" fill="#e8332e"/>' +
    '<path d="M36 52Q52 0 80 20" fill="none" stroke="#fff" stroke-width="2" stroke-dasharray="1 5" stroke-linecap="round"/><circle cx="36" cy="54" r="5.5" fill="#f07a2e"/><path d="M30.5 54H41.5M36 48.5V59.5" stroke="#7a3410" stroke-width="1"/>' +
    '<circle cx="14" cy="14" r="5" fill="#ffd84a" stroke="#e09a14" stroke-width="1.4"/><circle cx="25" cy="10" r="4" fill="#ffd84a" stroke="#e09a14" stroke-width="1.2"/></svg>';
  // world units: VIEW tall on screen, the ball's hoop AT of the way down; hoops GAP apart in height; the throw's top is APEX above
  // the higher of the ball and the target. EASE: how much of the sideways move eases out, so the ball drops onto the target almost
  // straight down (a flat 45° drop clips the near rim even 10 units off the middle)
  const VIEW = 380, AT = 0.62, RB = 12, RR = 30, G = 980, GAP = [65, 95], APEX = 60, GROUND = 450, EASE = 0.8, SLIDE = 11, COIN = 2;
  const rand = (a, b) => a + Math.random() * (b - a);
  // the intro poster (yg-intros.js' kit; landscape, the how-to sheet down the right): hoops on little boards climbing up the sky
  // over the backyard, the ball arcing from one to the target on the next, coins, your creature down on the lawn looking up
  const K = YG.POSTER_KIT; if (K) (YG.POSTER = YG.POSTER || {}).climb = (u, c) => { const { f, lg, rg, spark, cloud, logo, stk, wrapL, backdrop } = K;
    const L = logo(u, ['HOOP CLIMB'], 200, 62, { size: 50, top: '#ffffff', bot: '#9fe0ff', hi: '#ffffff', ink: '#123a7a', shade: '#0a2050', rot: -4 });
    const defs = L.defs + lg(u + 'sk', 0, 1, [[0, '#3aa4f4'], [0.6, '#a6dcff'], [1, '#e8f7ff']]) + lg(u + 'gr', 0, 1, [[0, '#9fdc6e'], [1, '#5fb04a']]) + rg(u + 'bl', '35%', '30%', '75%', [[0, '#ffbb80'], [0.55, '#f27a2c'], [1, '#a8400f']]);
    const hoop = (x, y, k) => { let net = ''; const R = 30 * k; for (let i = 0; i <= 6; i++) { const t = i / 6; net += 'M' + f(x - R + 2 * R * t) + ' ' + f(y) + 'L' + f(x - R * 0.58 + 2 * R * 0.58 * t) + ' ' + f(y + R * 1.15); }
      net += 'M' + f(x - R * 0.86) + ' ' + f(y + R * 0.38) + 'H' + f(x + R * 0.86) + 'M' + f(x - R * 0.72) + ' ' + f(y + R * 0.77) + 'H' + f(x + R * 0.72);
      return '<rect x="' + f(x - 48 * k) + '" y="' + f(y - 46 * k) + '" width="' + f(96 * k) + '" height="' + f(56 * k) + '" rx="' + f(4 * k) + '" fill="#f7fbff" stroke="#e8473a" stroke-width="' + f(3 * k) + '"/><rect x="' + f(x - 15 * k) + '" y="' + f(y - 26 * k) + '" width="' + f(30 * k) + '" height="' + f(22 * k) + '" fill="none" stroke="#e8473a" stroke-width="' + f(2.4 * k) + '"/>'
        + '<path d="M' + f(x - R) + ' ' + f(y) + 'A' + f(R) + ' ' + f(R * 0.24) + ' 0 0 1 ' + f(x + R) + ' ' + f(y) + '" fill="none" stroke="#c85a1c" stroke-width="' + f(5 * k) + '"/><path d="' + net + '" fill="none" stroke="#ffffff" stroke-width="' + f(2 * k) + '" stroke-linecap="round"/>'
        + '<path d="M' + f(x - R) + ' ' + f(y) + 'A' + f(R) + ' ' + f(R * 0.24) + ' 0 0 0 ' + f(x + R) + ' ' + f(y) + '" fill="none" stroke="#f07a2e" stroke-width="' + f(6 * k) + '" stroke-linecap="round"/>'; };
    let b = '<rect width="780" height="360" fill="url(#' + u + 'sk)"/>' + cloud(70, 150, 0.8, 0.8) + cloud(330, 210, 0.6, 0.7) + cloud(620, 90, 0.9, 0.8) + cloud(250, 40, 0.5, 0.6);
    b += backdrop(318, ['#57a854', '#7cc46a'], 1) + '<rect y="318" width="780" height="42" fill="url(#' + u + 'gr)"/>';
    b += hoop(300, 262, 1.1) + hoop(120, 170, 1) + hoop(372, 112, 0.92);
    // the throw: from the low hoop's net up and over onto the target sitting on the top hoop's rim
    b += '<path d="M300 250Q306 40 374 90" fill="none" stroke="#ffffff" stroke-width="5" stroke-dasharray="1 12" stroke-linecap="round" opacity="0.95"/>';
    b += '<g transform="translate(374 92)"><circle r="16" fill="#e8332e" stroke="#3d1268" stroke-width="3"/><circle r="11.8" fill="#ffffff"/><circle r="7.7" fill="#e8332e"/><circle r="3.5" fill="#ffffff"/><circle r="1.6" fill="#e8332e"/></g>';
    b += '<g transform="translate(352 66) rotate(-20)"><circle r="17" fill="url(#' + u + 'bl)"/><path d="M-17 0H17M0 -17V17M-12 -12Q0 0 -12 12M12 -12Q0 0 12 12" stroke="#6e2c0c" stroke-width="2" fill="none" opacity="0.9"/><ellipse cx="-6" cy="-7" rx="6" ry="3.6" fill="#ffffff" opacity="0.35"/></g>';
    [[160, 128, 11], [186, 112, 9], [92, 120, 8]].forEach(([x, y, r]) => { b += '<g transform="translate(' + x + ' ' + y + ')"><circle r="' + r + '" fill="#ffd84a" stroke="#e09a14" stroke-width="2.4"/><circle r="' + f(r * 0.6) + '" fill="none" stroke="#f2b42a" stroke-width="1.8"/></g>'; });
    b += '<ellipse cx="96" cy="340" rx="50" ry="9" fill="#3a2a55" opacity="0.22"/>' + stk(u, c.src, 96, 344, 136, 2, false, { armL: 150, armR: 60, pitch: 1.3, ly: -1, lx: 0.8, open: 0.5, smile: 0.5, hap: 1, noArm: 1 });   // (noArm: no upper arms joining the paws to the body, as Bounce Dunk's and Hoop Shot's pictures; the user 2026-12-07)
    b += spark(404, 56, 7, '#fff6c8') + spark(208, 150, 6, '#ffffff') + spark(270, 120, 5, '#ffffff');
    return wrapL(u, defs, b + L.body); };
  YG.add({ id: 'climb', land: true, noScore: true,   /* (no coins pill: the user, 2026-12-15) */ name: 'Hoop Climb', item: 'Basketball Hoop', color: '#46b4ff', icon: ICON, coinK: 1,
    hint: 'Tap anywhere to stop the target in the hoop',
    how: ['A target sweeps left and right at the height of the next hoop up.', 'Tap anywhere to stop it: the ball is thrown to come down right where it stopped.', 'Every hoop you make is 2 coins. In the middle it swishes; near the rim the ball hits it, and the bounce decides.', 'The target speeds up as you climb. From 10 hoops the hoops slide: the ball still goes where you stopped the target, so stop it where the hoop will be!'],
    make(ctx) {
      const { bg, fg, W, H } = ctx, s = Math.min(H / VIEW, W / 400), LW = W / s, VH = H / s, X = x => x * s;
      let cam = 0; const Yy = y => (y - cam) * s;
      // ---------- the sky and the backyard, drawn once ----------
      // (2026-12-14, the outdoor look as Bounce Dunk's: YARD_SCENERY.md, the pieces from YG.ST) Stack's sky and sun, its clouds
      const ST = YG.ST; ST.sky(bg, -20, H + 20, W * 0.93, H * 0.16, 1);
      const CT = 720, clouds = S('g', {}, bg);   // a cloud tile (stage units), drawn twice one over the other, slid as you climb
      for (const y0 of [0, CT]) [[0.14, 40, 0.9], [0.72, 150, 0.7], [0.4, 300, 0.8], [0.86, 420, 0.6], [0.22, 540, 0.75], [0.6, 640, 0.55]].forEach(([x, y, k]) => ST.cloud(clouds, r2(x * W), y0 + y, k));
      // the tall building the hoops hang on (the user, 2026-12-14: 'put the hoops on a building that is high'), in the houses' look
      // (YG.ST: outlined dark brown, siding; no windows: the user, 2026-12-14): one storey FH tall, NF of them drawn once up from the ground (local y 0),
      // the group slid with the climb and stepped back a storey at a time, so it never ends (OPTIMIZATION.md: one path a colour)
      const BW = 300 * s, BX0 = W / 2 - BW, BX1 = W / 2 + BW, FH = r2(88 * s), NF = Math.ceil(H / FH) + 2, tower = S('g', {}, bg);
      { const Rc = (x, y, w, h) => 'M' + r2(x) + ' ' + r2(y) + 'h' + r2(w) + 'v' + r2(h) + 'h' + r2(-w) + 'Z', top = -NF * FH, INK = ST.INK, pw = 16 * s;
        let sd = '', band = '';
        for (let i = 0; i < NF; i++) { const yb = -i * FH, yt = yb - FH;
          for (let yy = yt + 10 * s; yy < yb - 7 * s; yy += 10 * s) sd += 'M' + r2(BX0 + pw) + ' ' + r2(yy) + 'H' + r2(BX1 - pw);
          band += Rc(BX0 - 5, yb - 7 * s, 2 * BW + 10, 7 * s);
        }
        ST.P(tower, Rc(BX0, top, 2 * BW, -top + 4), '#f2cfae', { stroke: INK, 'stroke-width': 2.4 });
        ST.P(tower, sd, 'none', { stroke: '#e6bb94', 'stroke-width': 1.3 });
        ST.P(tower, Rc(BX0, top, pw, -top + 4) + Rc(BX1 - pw, top, pw, -top + 4), '#e2ad85', { stroke: INK, 'stroke-width': 1.6 });
        ST.P(tower, band, '#fff3df', { stroke: INK, 'stroke-width': 1.4 });
      }
      // the backyard round the building's foot (stage units round the ground line, y 0 = the fence's foot): a few trees either side
      // (the user 2026-12-14: not a forest), the crib's fence with bushes over it, the lawn
      const yard = S('g', {}, bg), onTower = x => x > BX0 - 40 && x < BX1 + 40;
      ST.P(yard, 'M-10 0V-16Q' + r2(W * 0.25) + ' -28 ' + r2(W * 0.5) + ' -17T' + r2(W + 10) + ' -16V0Z', '#cfe7bf');
      ST.trees(yard, 40, W + 30, -12, 115, 0.5, ST.PALE, 11, onTower);   // a backyard, not a forest (the user, 2026-12-14): a few trees
      ST.trees(yard, 30, W + 40, 2, 150, 1, ST.LIVE, 5, onTower);
      ST.fence(yard, -10, W + 10, -38, 40);
      S('rect', { x: -20, y: 0, width: W + 40, height: 260, fill: 'url(#ygGrassS)' }, yard);
      ST.lawn(yard, -10, W + 10, 0, 92, { blades: 50 });
      // ---------- layers the game moves ----------
      const hoopsB = S('g', {}, bg), tgt = S('g', {}, bg), shK = S('ellipse', { rx: 26, ry: 5, fill: '#3a2a55', opacity: 0.18 }, bg);
      const slotA = S('g', {}, fg), hoopsF = S('g', {}, fg), slotB = S('g', {}, fg), coinsL = S('g', {}, fg);
      // the target: red and white rings (gold once stopped) and its shadow on the rim line, in target units (its radius 1)
      const tSh = S('ellipse', { cy: 1.3, rx: 0.7, ry: 0.13, fill: '#3d1268', opacity: 0.18 }, tgt), tRed = S('g', {}, tgt), tGold = S('g', { visibility: 'hidden' }, tgt);
      [[tRed, '#e8332e'], [tGold, '#ffb800']].forEach(([g, red]) => { S('circle', { r: 1, fill: red, stroke: '#3d1268', 'stroke-width': 0.14 }, g); [[0.74, '#ffffff'], [0.48, red], [0.22, '#ffffff'], [0.1, red]].forEach(([q, c]) => S('circle', { r: q, fill: c }, g)); });
      const ballB = S('g', {}, slotB), ballS = S('g', {}, slotB), R0 = RB * s; let ballIn = slotB;
      S('circle', { r: r2(R0), fill: 'url(#ygBall)' }, ballB); S('ellipse', { cx: r2(-R0 * 0.35), cy: r2(-R0 * 0.4), rx: r2(R0 * 0.4), ry: r2(R0 * 0.25), fill: '#ffffff', opacity: 0.35 }, ballB);
      S('path', { d: 'M' + r2(-R0) + ' 0H' + r2(R0) + 'M' + r2(R0 * 0.1) + ' ' + r2(-R0) + 'Q' + r2(-R0 * 0.3) + ' 0 ' + r2(R0 * 0.1) + ' ' + r2(R0) + 'M' + r2(-R0 * 0.62) + ' ' + r2(-R0 * 0.78) + 'Q' + r2(-R0 * 0.2) + ' 0 ' + r2(-R0 * 0.62) + ' ' + r2(R0 * 0.78) + 'M' + r2(R0 * 0.66) + ' ' + r2(-R0 * 0.74) + 'Q' + r2(R0 * 0.3) + ' 0 ' + r2(R0 * 0.66) + ' ' + r2(R0 * 0.74),
        fill: 'none', stroke: '#7a3410', 'stroke-width': 1.3, 'stroke-linecap': 'round', opacity: 0.85 }, ballS);
      const me = ctx.creature(ctx.playerKey, { yaw: 0 }), KXc = LW / 2 + 150, KSZ = 118;   // your creature on the lawn, right of the middle, cheering you on
      // ---------- state ----------
      let hoops, made, cur, coins, fly, climbed, swishes, dead, touched, t, cheerT, launched, acc, b, mk, settled, fly2 = [], live = false;
      // the start (the user, 2026-12-15: 'like Bounce Dunk'): your creature dribbles on the lawn while the target already sweeps at the
      // first hoop; a tap stops it, the creature takes the ball up over its head and throws it there. phase: dribble, windup, play.
      // base: the first hoop (the camera holds on it until the ball's in); g0: the lawn the ball starts from (cur until the first hoop)
      let phase, wind, kst, kt, dribU, base, g0;
      const WIND = [0.12, 0.2, 0.41], FOOT = 93, KY = GROUND + 40, RU = () => KSZ / 100 / s, rigAt = (rx, ry) => [KXc + (rx - 50) * RU(), KY + (ry - FOOT) * RU()];
      // ---------- hoops: a small board behind the rim; drawn once in units round the rim's middle ----------
      function netD(o) { const R = RR, sw = o.sway, d = R * 1.15 * (1 + sw * 0.25), bw = R * 0.58 * (1 - sw * 0.15); let p = '';
        for (let i = 0; i <= 6; i++) { const u = i / 6; p += 'M' + r2(-R + 2 * R * u) + ' 0L' + r2(-bw + 2 * bw * u + sw * R * 0.1) + ' ' + r2(d); }
        for (let j = 1; j <= 2; j++) { const f = j / 3, w = lerp(R, bw, f); p += 'M' + r2(-w) + ' ' + r2(d * f) + 'L' + r2(w) + ' ' + r2(d * f); } return p; }
      // the rim low on its board, as a real hoop's (the user, 2026-12-15); the hoops in gold, outlined dark brown as Stack's drawings (2026-12-14, as Bounce Dunk's: YARD_SCENERY.md)
      const HI = '#4b3b22', GT = '#e0a21c', SQ = -27.5;   // SQ: the middle of the board's small square, over the rim (the target sweeps through it: the user, 2026-12-15)
      function drawHoop(o) { const g = o.gB = S('g', {}, hoopsB), ry = r2(RR * 0.24), rb = 'M' + -RR + ' 0A' + RR + ' ' + ry + ' 0 0 1 ' + RR + ' 0', rf = 'M' + -RR + ' 0A' + RR + ' ' + ry + ' 0 0 0 ' + RR + ' 0';
        S('rect', { x: -61, y: -66, width: 130, height: 76, rx: 5, fill: HI, 'fill-opacity': 0.2 }, g);   // its shadow on the building's wall
        S('rect', { x: -65, y: -70, width: 130, height: 76, rx: 5, fill: '#fffdf5', stroke: HI, 'stroke-width': 5 }, g); S('rect', { x: -65, y: -70, width: 130, height: 76, rx: 5, fill: 'none', stroke: GT, 'stroke-width': 2.6 }, g);
        S('rect', { x: -20, y: -42, width: 40, height: 29, fill: 'none', stroke: GT, 'stroke-width': 2.2 }, g);
        S('rect', { x: -5, y: -13, width: 10, height: 13, fill: GT, stroke: HI, 'stroke-width': 1.2 }, g);
        S('path', { d: rb, fill: 'none', stroke: HI, 'stroke-width': 7.2, 'stroke-linecap': 'round' }, g); S('path', { d: rb, fill: 'none', stroke: '#c98f14', 'stroke-width': 4.8, 'stroke-linecap': 'round' }, g);
        const f = o.gF = S('g', {}, hoopsF); o.net = S('path', { d: netD(o), fill: 'none', stroke: '#ffffff', 'stroke-opacity': 0.95, 'stroke-width': 1.8, 'stroke-linecap': 'round' }, f); o.netSw = 0;
        S('path', { d: rf, fill: 'none', stroke: HI, 'stroke-width': 7.8, 'stroke-linecap': 'round' }, f); S('path', { d: rf, fill: 'none', stroke: '#ffcf33', 'stroke-width': 5.4, 'stroke-linecap': 'round' }, f);
        S('path', { d: rf, fill: 'none', stroke: '#fff3b0', 'stroke-width': 1.6, 'stroke-linecap': 'round', transform: 'translate(0 -1.2)' }, f); }
      const mkHoop = (x, y, vx) => { const o = { x, y, vx, sway: 0 }; drawHoop(o); return o; }, dropHoop = o => { o.gB.remove(); o.gF.remove(); };
      function addHoops() { while (hoops.filter(h => h.y < cur.y).length < 2) { const p = hoops[hoops.length - 1], n = made++, c = LW / 2;
        const x = cl(p.x < c ? c + rand(95, 200) : c - rand(95, 200), RR + 20, LW - RR - 20), vx = n >= SLIDE ? (Math.random() < 0.5 ? -1 : 1) * rand(24, 36 + Math.min(36, n - SLIDE)) : 0;
        hoops.push(mkHoop(x, p.y - rand(GAP[0], GAP[1]), vx)); } }
      // the next hoop up: the target sweeps at its height; where it sweeps (the hoops stay in this part of the width, sliding ones too) and how fast
      const next = () => hoops.filter(o => o.y < cur.y - 5).reduce((a, o) => (!a || o.y > a.y ? o : a), null);
      const range = () => { const c = LW / 2; return [Math.max(RR + 14, c - 250), Math.min(LW - RR - 14, c + 250)]; }, speed = () => Math.min(420, 190 + 9 * climbed);
      // a new target starts at the end of its sweep nearer the next hoop, so it gets to the hoop first
      function newMarker() { const [lo, hi] = range(), o = next(), right = !o || o.x >= LW / 2; mk = { x: right ? hi : lo, dir: right ? -1 : 1, stop: false, t: 0 }; }
      function pill() { ctx.timer(String(climbed), 'hoop'); }   // (a hoop icon, the number: the user, 2026-12-15)
      function pillXY() { try { const st = fg.parentNode, p = st.querySelector('.yg-score'), r = p && p.getBoundingClientRect(), R = st.getBoundingClientRect(); if (r && r.width > 0 && R.width > 0) return [(r.left + r.width / 2 - R.left) / R.width * W, (r.top + r.height / 2 - R.top) / R.height * H]; } catch (e) {} return [W - 120, 30]; }
      // a tap stops the target and throws: up to APEX above the higher end, then down onto the target
      function down() { const o = next(); if (!ctx.playing || fly || dead || !o) return;
        if (phase === 'windup') return;
        if (phase === 'dribble') { phase = 'windup'; kst = 'windup'; kt = 0; wind = { x: b.x, y: b.y, t: 0 }; Object.assign(mk, { stop: true, y: o.y, t: 0 }); ctx.hint(''); SFX.tap(); return; }
        throwTo(o); SFX.tap(); }
      // the throw onto the stopped target: up to APEX above the higher end, then down onto it
      function throwTo(o) {
        const tx = mk.x, ty = o.y, top = Math.min(b.y, ty) - APEX, vy = -Math.sqrt(2 * G * (b.y - top)), T = -vy / G + Math.sqrt(2 * (ty - top) / G);
        Object.assign(b, { vx: (tx - b.x) / T * (1 + EASE), vy, k: { x0: b.x, D: tx - b.x, T, t: 0 } }); Object.assign(mk, { stop: true, y: ty, t: 0 });
        fly = true; touched = false; if (!launched) ctx.hint(''); launched = true; acc = 0; }
      // the creature dribbles at its side; after the tap both paws take the ball at its chest, it crouches, pushes the ball up over
      // its head and lets go: the throw onto the target (Bounce Dunk's, the same timing)
      function dribble(dt) {
        if (phase === 'dribble') { const top = rigAt(0, 60)[1] + RB * 0.7, bot = KY - RB, u = (t % 0.5) / 0.5, d = Math.abs(2 * u - 1);
          if (dribU < 0.5 && u >= 0.5 && live) SFX.thud(); dribU = u; b.y = bot - (bot - top) * d * (2 - d); b.x = rigAt(86, 0)[0]; b.rot += dt * 2; return; }
        const w = wind, [T1, T2, T3] = WIND, chest = rigAt(50, 70), up = rigAt(50, 14); w.t += dt;
        if (w.t < T1) { const p = SM(w.t / T1); b.x = lerp(w.x, chest[0], p); b.y = lerp(w.y, chest[1], p); }
        else if (w.t < T2) { b.x = chest[0]; b.y = chest[1] + 2 * SM((w.t - T1) / (T2 - T1)); }
        else { const p = Math.pow(Math.min(1, (w.t - T2) / (T3 - T2)), 1.6); b.x = chest[0] - 10 * p; b.y = lerp(chest[1] + 2, up[1], p); }
        b.rot += dt * 1.5;
        if (w.t >= T3) { phase = 'play'; kst = 'throw'; kt = 0; throwTo(base); SFX.whoosh(); } }
      // one physics step of h seconds: gravity, the side walls, the rims (two points each); landing and falling off
      function step(h) { const r = RB, py = b.y, k = b.k; b.vy += G * h; b.y += b.vy * h;
        if (k && (k.t += h) < k.T) { const u = k.t / k.T; b.x = k.x0 + k.D * ((1 - EASE) * u + EASE * (1 - (1 - u) * (1 - u))); b.vx = k.D * ((1 - EASE) + 2 * EASE * (1 - u)) / k.T; }   // the throw: x eases onto the target until it touches anything
        else { b.k = null; b.x += b.vx * h; }
        b.rot += b.vx * h / r;
        if (b.x < r) { b.k = null; b.x = r; b.vx = Math.abs(b.vx) * 0.75; touched = true; SFX.thud(); }
        if (b.x > LW - r) { b.k = null; b.x = LW - r; b.vx = -Math.abs(b.vx) * 0.75; touched = true; SFX.thud(); }
        for (const o of hoops) { if (Math.abs(o.y - b.y) > 60) continue; if (b.k && b.vy < 0) continue;   // a throw on its way up clears the rims
          for (const ex of [o.x - RR, o.x + RR]) { let nx = b.x - ex, ny = b.y - o.y; const d = Math.hypot(nx, ny), m = r + 3;
            if (d < m && d > 1e-6) { nx /= d; ny /= d; b.k = null; b.x += nx * (m - d); b.y += ny * (m - d); const vn = b.vx * nx + b.vy * ny;
              if (vn < 0) { b.vx -= 1.55 * vn * nx; b.vy -= 1.55 * vn * ny; touched = true; if (-vn > 80) SFX.clang(); } } }
          if (py < o.y && b.y >= o.y && b.vy > 0 && Math.abs(b.x - o.x) < RR - 3) { land(o); return; } }
        if (cur === g0 && b.vy > 0 && b.y >= KY - RB) { b.y = b.floor = KY - RB; b.vy = -b.vy * 0.4; b.vx *= 0.6; die(); return; }   // the first throw missed: back on the lawn
        if (b.y > cam + VH + 60) die(); }
      function land(o) { fly = false; o.sway = 1;
        if (o === cur || o.y > cur.y) { cur = o; newMarker(); return; }   // back into its own hoop: go again
        const swish = !touched, sx = X(o.x), sy = Yy(o.y); coins += COIN; climbed++; cur = o; cheerT = t; if (swish) swishes++;
        ctx.toast(swish ? 'Swish!' : 'Nice!', sx, sy - 34, swish ? '#8fe0ff' : '#ffffff'); spawnCoins(sx, sy, COIN); if (swish) ctx.burst(sx, sy, 'star', 8, { v: 100, life: 0.5, g: 160 });
        SFX.swish(); setTimeout(SFX.score, 80);
        const keep = hoops.filter(h => h.y <= o.y + 40); hoops.filter(h => !keep.includes(h)).forEach(dropHoop); hoops = keep;
        addHoops(); newMarker(); pill(); if (climbed === 10) setTimeout(() => ctx.toast('The hoops start to slide!', W / 2, H * 0.3, '#ffe36e', true), 400); }
      // coins fly from the rim up into the coin pill, one after another
      function spawnCoins(sx, sy, n) { const [tx, ty] = pillXY();
        for (let i = 0; i < n; i++) { const g = S('g', { visibility: 'hidden' }, coinsL); S('circle', { r: 7, fill: '#ffd84a', stroke: '#e09a14', 'stroke-width': 1.6 }, g); S('circle', { r: 4.2, fill: 'none', stroke: '#f2b42a', 'stroke-width': 1.2 }, g); S('ellipse', { cx: -2.2, cy: -2.6, rx: 2, ry: 1.2, fill: '#ffffff', opacity: 0.6 }, g);
          fly2.push({ g, sx: sx + rand(-10, 10), sy: sy + rand(-4, 4), tx, ty, t: -i * 0.1, d: 0.6 }); } }
      function die() { if (dead) return; dead = true; fly = false; SFX.miss(); settled = true; ctx.setScore(coins); ctx.hint('');
        ctx.finish({ title: 'Missed!', sub: climbed + (climbed === 1 ? ' hoop · ' : ' hoops · ') + swishes + (swishes === 1 ? ' swish' : ' swishes'), delay: 800 }); }
      // ---------- drawing this frame ----------
      function view(dt) {
        YG.set(clouds, 'transform', 'translate(0 ' + r2(((-cam * 0.6 * s) % CT + CT) % CT - CT) + ')');
        const gy = Yy(GROUND), seen = gy < H + 130; YG.set(yard, 'transform', 'translate(0 ' + r2(gy) + ')');
        YG.set(tower, 'transform', 'translate(0 ' + r2(gy < H + FH ? gy : gy - Math.floor((gy - H) / FH) * FH) + ')'); YG.set(yard, 'visibility', gy < H + 60 ? 'visible' : 'hidden');
        for (const o of hoops) { const tr = 'translate(' + r2(X(o.x)) + ' ' + r2(Yy(o.y)) + ') scale(' + r2(s) + ')'; YG.set(o.gB, 'transform', tr); YG.set(o.gF, 'transform', tr); if (o.sway !== o.netSw) { o.netSw = o.sway; o.net.setAttribute('d', netD(o)); } }
        // the target sits on the next hoop's rim line; it pops when a tap stops it. In front of the boards, behind the rims' fronts and the ball: the ball drops in front of it
        const o = next(); if (o && !dead && (!mk.stop || fly || phase === 'windup')) { const r = RB * 1.3 * s, pop = mk.stop ? 1 + 0.4 * Math.max(0, 1 - mk.t * 6) : 1;
          YG.set(tgt, 'visibility', 'visible'); YG.set(tgt, 'transform', 'translate(' + r2(X(mk.x)) + ' ' + r2(Yy((mk.stop ? mk.y : o.y) + SQ)) + ') scale(' + r2(r * pop) + ')'); YG.set(tRed, 'visibility', mk.stop ? 'hidden' : 'visible'); YG.set(tGold, 'visibility', mk.stop ? 'visible' : 'hidden'); }
        else YG.set(tgt, 'visibility', 'hidden');
        // the ball: behind the net while it's in a rim, else in front
        const inside = hoops.some(q => Math.abs(b.x - q.x) < RR && b.y > q.y - RB && b.y < q.y + RR * 1.2), slot = inside ? slotA : slotB;
        if (ballIn !== slot) { ballIn = slot; slot.appendChild(ballB); slot.appendChild(ballS); }
        const bx = r2(X(b.x)), by = r2(Yy(b.y)); YG.set(ballB, 'transform', 'translate(' + bx + ' ' + by + ')'); YG.set(ballS, 'transform', 'translate(' + bx + ' ' + by + ') rotate(' + Math.round(b.rot * 57.3 % 360) + ')');
        // your creature on the lawn: eyes on the ball, a hop and arms up for a hoop, a droop for the miss; hidden once the lawn is out of sight
        me.hide(!seen); YG.set(shK, 'visibility', seen ? 'visible' : 'hidden');
        if (seen) { const kx = X(KXc), cheer = t - cheerT < 1 || !launched, hop = cheer && launched ? Math.abs(Math.sin(t * 8)) * 6 : 0, ky = gy + 40 * s - hop;
          me.set(kx, ky, KSZ); YG.set(shK, 'cx', r2(kx)); YG.set(shK, 'cy', r2(gy + 40 * s + 2));
          const dx = X(b.x) - kx, dy = (ky - KSZ * 0.55) - Yy(b.y), el = Math.atan2(dy, Math.max(30, Math.abs(dx))), E = { armL: 40, armR: 40, pitch: cl(el / 0.42, -0.35, 1.8), ly: -cl(el / 0.8, -0.7, 1), lx: cl(dx / 120, -1, 1) };
          let yw = dead ? 0 : cl(dx / 6, -35, 35);
          if (kst === 'dribble') { const u = (t % 0.5) / 0.5, d = Math.abs(2 * u - 1); Object.assign(E, { armR: lerp(14, 62, d * d), armL: 32, sq: 0.03 * Math.sin(t * Math.PI * 4), pitch: -0.3, ly: 0.5, lx: 0.4 }); yw = 16; }
          else if (kst === 'windup') { const [T1, T2, T3] = WIND, wt = wind ? wind.t : 0; yw = -6;
            if (wt < T1) { const a = SM(wt / T1); Object.assign(E, { armL: lerp(32, 112, a), armR: lerp(40, 112, a), sq: 0.08 * a }); }
            else if (wt < T2) Object.assign(E, { armL: 112, armR: 112, sq: 0.08 + 0.08 * SM((wt - T1) / (T2 - T1)), pitch: -0.2, ly: 0.4 });
            else { const c = Math.min(1, (wt - T2) / (T3 - T2)); Object.assign(E, { armL: lerp(112, 172, c), armR: lerp(112, 172, c), sq: lerp(0.16, -0.12, c), lift: 4 * c, pitch: lerp(-0.2, 1.3, c), ly: lerp(0.4, -1, c) }); } }
          else if (kst === 'throw') { const a = SM(Math.min(1, kt / 0.12)), d = SM(cl((kt - 0.16) / 0.28, 0, 1)); Object.assign(E, { armL: lerp(lerp(172, 150, a), 40, d), armR: lerp(lerp(172, 150, a), 40, d), sq: -0.12 * (1 - a * 0.6) * (1 - d) }); yw = -6; }
          else if (dead) Object.assign(E, { sq: 0.14, pitch: -0.55, ly: 0.55, lx: 0, frown: 1, teary: 0.7, armL: 12, armR: 12 });
          else if (cheer && launched) { const wv = Math.sin(t * 20) * 14; Object.assign(E, { armL: 150 + wv, armR: 150 - wv, hap: 1, smile: 1, open: 0.6, lift: hop }); }
          else if (!launched) Object.assign(E, { armL: 60 + Math.sin(t * 3) * 10, armR: 60 - Math.sin(t * 3) * 10, smile: 0.5 });
          me.pose(E); me.yaw(yw); }
        // coins on their way to the pill
        for (let i = fly2.length - 1; i >= 0; i--) { const p = fly2[i]; p.t += dt; if (p.t < 0) continue;
          if (p.t >= p.d) { p.g.remove(); fly2.splice(i, 1); if (!settled) ctx.add(1); SFX.pop(); continue; }
          const q = YG.ease.io(p.t / p.d), x = lerp(p.sx, p.tx, q), y = lerp(p.sy, p.ty, q) - Math.sin(Math.PI * q) * 50, k = 1 + 0.25 * Math.sin(Math.PI * q), w = Math.cos(p.t * 14);
          p.g.setAttribute('visibility', 'visible'); p.g.setAttribute('transform', 'translate(' + r2(x) + ' ' + r2(y) + ') scale(' + r2(k * Math.max(0.15, Math.abs(w))) + ' ' + r2(k) + ')'); } }
      // ---------- the round ----------
      function reset() { if (hoops) hoops.forEach(dropHoop); fly2.forEach(p => p.g.remove()); fly2 = [];
        const h0 = mkHoop(LW / 2 - 150, 380, 0); hoops = [h0]; made = 1; cur = h0; coins = 0; climbed = 0; swishes = 0; dead = false; fly = false; touched = false; t = 0; cheerT = -9; launched = false; acc = 0; settled = false;
        b = { x: h0.x, y: h0.y + 9, vx: 0, vy: 0, rot: 0 }; addHoops(); cam = h0.y - VH * AT;
        base = h0; g0 = { x: KXc, y: KY }; cur = g0; phase = 'dribble'; kst = 'dribble'; kt = 0; dribU = 0; wind = null; b.x = rigAt(86, 0)[0]; b.y = KY - RB;
        newMarker(); view(0); }
      const api = {
        start() { live = true; reset(); pill(); ctx.hint('Tap anywhere to stop the target in the hoop!'); },   // (it dribbles; the tap throws into the first hoop)
        update(dt) { t += dt; kt += dt; if (kst === 'throw' && kt > 0.45) kst = 'watch';
          if (phase === 'dribble' || phase === 'windup') dribble(dt);
          if (live) { mk.t += dt;
            for (const o of hoops) { o.sway = Math.max(0, o.sway - dt * 2); if (o.vx) { o.x += o.vx * dt; const [lo, hi] = range(); if (o.x < lo) { o.x = lo; o.vx = Math.abs(o.vx); } if (o.x > hi) { o.x = hi; o.vx = -Math.abs(o.vx); } } }
            // the target sweeps until a tap stops it; then it stays put
            if (!mk.stop && !dead) { const [lo, hi] = range(); mk.x += mk.dir * speed() * dt; if (mk.x < lo) { mk.x = lo; mk.dir = 1; } if (mk.x > hi) { mk.x = hi; mk.dir = -1; } }
            // fixed 1/240 s steps, so the ball comes down on the target whatever the frame rate
            if (fly) { acc += dt; while (acc >= 1 / 240 && fly && !dead) { acc -= 1 / 240; step(1 / 240); } }
            else if (!dead && cur !== g0) { b.x = cur.x; b.y = cur.y + 9; }
            if (!dead) cam += ((cur === g0 ? base.y : cur.y) - VH * AT - cam) * Math.min(1, dt * 3.5);
            else if (b.y < cam + VH + 200) { b.vy += G * dt; b.y += b.vy * dt; b.x += b.vx * dt; b.rot += b.vx * dt / RB;
              if (b.floor != null && b.y > b.floor) { b.y = b.floor; b.vy = Math.abs(b.vy) < 40 ? 0 : -Math.abs(b.vy) * 0.45; b.vx *= 0.7; } } }
          view(dt); },
        down, key(k, dn) { if (k === ' ' || k === 'Enter') { if (dn) down(); return true; } return false; },
        timeUp() {}, celebrate() {}, destroy() { fly2.forEach(p => p.g.remove()); },
        // test hooks: the state, a throw's flight time to a target at x, a tap
        _st: () => { const o = next(); return { climbed, coins, swishes, dead, fly, mk: { x: mk.x, dir: mk.dir, stop: mk.stop }, speed: speed(), range: range(), o: o ? { x: o.x, y: o.y, vx: o.vx } : null, b: { x: b.x, y: b.y }, cam }; },
        _T: tx => { const o = next(); if (!o) return 0; const top = Math.min(b.y, o.y) - APEX, vy = -Math.sqrt(2 * G * (b.y - top)); return -vy / G + Math.sqrt(2 * (o.y - top) / G); }, _tap: () => down(),
      };
      reset(); return api;
    } });
    // the hoop's games side by side on the Yard Games page (its cards in YG.GAMES' order): after Bounce Dunk
    const L = YG.GAMES, at = L.findIndex(x => x.id === 'climb'), af = L.findIndex(x => x.id === 'dunk');
    if (at > af + 1 && af >= 0) L.splice(af + 1, 0, L.splice(at, 1)[0]);
  }; go();
})();
