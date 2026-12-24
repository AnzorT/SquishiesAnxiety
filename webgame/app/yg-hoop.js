// Yard Mini Games: HOOP SHOT v2 (Nov 17, user: 'the distance from the hoop needs to be a bit further' + 'in order to shoot I want the user to take his hand
// backwards and then it shows the projection ... show the line in red when the shot would not work, else show it in green that will definitely make the shot
// enter' + 'an animation of the characters throwing the ball' + 'make the environment more detailed / realistic').
// - Pull back from anywhere, like a slingshot: the pull's length is the power, pulling to one side aims to the other. While you pull, the ball's whole flight
//   is simulated with the game's own physics (rim, backboard, net, ground, and where the hoop will be while the ball flies) and drawn as a dotted path:
//   GREEN = this throw goes in, RED = it misses. Let go to throw. The flight you then see is that same simulation played back, so green always scores.
// - Your creature (from behind) winds up as you pull (crouches, the ball sinks behind its head), then pushes up, jumps, follows through with its arms up,
//   lands, lowers its arms and takes the next ball. A hop + cheer on a basket, a little slump on a miss.
// - The hoop is farther: rim 5.0 m from you (was 3.8). It stands at the end of a concrete driveway in front of the garage: painted key, free-throw circle and
//   arc, expansion joints, cracks, an oil stain, leaves; the garage door, siding, a side door, a window with a flower box, wall lamps, the roof + gutter;
//   lawn, hedges, flower pots, a tree, a ball rack and a water bottle + towel; trees and rooftops behind; the afternoon sun's shadows falling towards you.
//   The static scene is its own <svg> under the game's layers (drawn once); only the hoop, the shadows it casts, the path and the balls redraw.
// Swish +3, rim-in / bank +2, 3 in a row = On fire (double points). From 20 points the hoop slides side to side, faster from 50 (it only starts or speeds up
// when no ball is in the air, so a green path stays true). 45 s.
// v3 (Nov 17, user: 'all the games need to be horizontal not vertical'): land: true, the 780 x 360 stage - camera YG.cam(2.4, 1.9, 166, 112) (the ball's arc
//  stays on screen), the backdrop placed from the camera (sky, tree lines, roofs, fence + trees either side of the house, flower beds), PULL 150.
// v4 (Dec 7, the user: 'the original basketball game i want it to behave like the horse game, the only thing i want to take from the horse game is
//  the changing of positions ... that will require a sort of 3d environment' + 'every 3 baskets'): every 3 baskets you walk round to the next of 6 spots
//  (round the arc: middle, right wing, right side, deep, left side, left wing); the camera comes round behind you, looking at the hoop. The yard is now seen in 3D from any spot: the house has
//  a side wall and a roof slope, fences run down the sides of the yard, more trees, the concrete is a half court (DW 4.2) with the whole three-point line.
// v5 (Dec 7, the user: 'in the hoop shoot when changing position it doesn't look good, the map just fades away which is weird, it needs to be
//  seamless like a movie scene'): the walk is one camera move. The camera comes round to the next spot (its angle and distance eased in and out,
//  a bigger turn taking longer) and the yard is drawn again from it every frame: one drawing, nothing fades or slides. While it moves, the
//  yard's <svg> has the class yg-cam (Unity draws such a layer whole, every frame, at half the px), and where YG.camLite is set (Unity:
//  yard-host.js) it is drawn without its small details (drawCourt lo: mowing stripes, the concrete's grain, cracks, leaves, fence boards,
//  siding and tile lines, door panels, the window box's and pots' flowers); the whole yard again once the camera stops.
// v5.1 (Dec 7, the user: 'when the hoop starts moving ... the marking when aiming is kind of hard'): once the hoop moves, a ring shows
//  where it will be when the ball gets there (in the path's colour, red or green), so you line the path up with it, not with the hoop.
// v6 (Dec 8, the user: 'maybe we change it to a target moving ... when it's the right place to hit to get the hoop it turns green and the
//  hoop continues to go so you continue to do shots ... instead of having to aim'): no more pulling to aim. A target (a ring at the rim's
//  height) slides to and fro along the hoop's line; tap (or space) and the ball is thrown at it. It turns GREEN while a throw now goes in
//  (that throw simulated with the game's own physics, as the path was, so green always scores; dead centre swishes). The ball is thrown
//  where the hoop will be when it gets there, as far off it as the target is off the hoop now, so a target over the moving hoop is still a
//  basket: the hoop keeps sliding and you keep shooting. The target slides to and fro across the hoop (0.6 m each way of its middle, so
//  it goes with the hoop once that moves) at 0.6 m/s: green for ~0.3 s every ~2 s; 0.7 m/s once the hoop moves, 0.8 from 50 points.
//  (Sliding on its own, not with the hoop, the green came and went with the two speeds: 0.1 s at 50 points, a ~2.8 s wait between.)
//  The slingshot band and the dotted path are gone; nothing to aim, so you stand ready with the ball up and throw on the tap.
// v7 (Dec 12, the user: 'replace the moving white marker with hoop climb's marker ... you need to press to make the marker stop above the
//  hoop, so that when the ball throws, it throws him and then it hits'): the white ring and its ticks are Hoop Climb's target now - red and
//  white rings standing on the rim's line (behind the rim's front and the ball, as in Hoop Climb), sliding to and fro across the hoop as
//  before, its red rings GREEN while a throw now goes in. A tap stops it where it is (red, with Hoop Climb's pop: the user, Dec 12, 'change the orange color to red') and the ball comes down on
//  it; it slides on once the ball is in or down, and the next ball comes then. Drawn once and moved (no markup made each frame).
// v9 (2026-12-22, the user: 'a separate counter for them next to the regular counter ... that gives player extra coins'): baskets in a row
//  are a combo (YG.combo, tools/unity/rig/yard-host.js): +2 coins at 3 in a row, +4 at 6, +8 at 10 and every 5 after; a miss ends it.
// (2026-12-22, the user: 'I always see +6 ... remove it', then 'the swish is irrelevant, delete it') a basket has no words of its own: the
//  confetti, the net and the basket counter say it. A clean one still scores more (3, else 2).
(function () {
  const go = () => { const YG = window.YardGames; if (!YG || !YG.add || !YG.cam) return setTimeout(go, 30); const { S, cl, lerp, r2, SFX } = YG;
  const ICON = '<svg viewBox="0 0 120 84" aria-hidden="true"><rect width="120" height="84" fill="#cfeaff"/><rect y="58" width="120" height="26" fill="#9fdc6e"/><path d="M14 84L36 58H84L106 84Z" fill="#d9d4cc"/>' +
    '<rect x="57" y="22" width="5" height="40" rx="2" fill="#3a3a44"/><rect x="38" y="8" width="44" height="28" rx="3" fill="#fff" stroke="#e8483c" stroke-width="2.5"/><rect x="51" y="18" width="18" height="12" fill="none" stroke="#e8483c" stroke-width="2"/>' +
    '<ellipse cx="60" cy="34" rx="10" ry="3" fill="none" stroke="#f07a2e" stroke-width="2.4"/><path d="M51 35L54 46H66L69 35M55 35L57 46M65 35L63 46M60 35V46" stroke="#fff" stroke-width="1.2" fill="none"/>' +
    '<circle cx="34" cy="40" r="9" fill="#f07a2e"/><path d="M25 40H43M34 31V49M27.5 33.5Q34 40 27.5 46.5M40.5 33.5Q34 40 40.5 46.5" stroke="#7a3410" stroke-width="1.2" fill="none"/></svg>';
  YG.add({ id: 'hoop', land: true, noScore: true, name: 'Hoop Shot', item: 'Basketball Hoop', color: '#ff9a4a', icon: ICON, stars: [30, 60, 100], coinK: 0.35,   // (no clock since 2026-12-15, the user: 3 hearts, a miss costs one; the top right counts the baskets made with a hoop icon, no coins pill)
    hint: 'Tap when the target turns green',
    how: ['A red and white target slides across the hoop. It turns GREEN when a shot would go in.', 'Tap anywhere while it\'s green: the ball flies to it! It keeps sliding, so keep shooting.', 'Every basket is 2 coins. You have 3 hearts: a miss costs one. Three in a row = on fire, and a long combo wins extra coins!', 'Every 3 baskets you move to a new spot. From 20 points the hoop moves too: keep shooting!'],
    make(ctx) {
      const { bg, W, H } = ctx, P0 = YG.cam(2.4, 1.9, 166, 112), G = 9.8, BR = 0.12, RR = 0.23, RT = 0.018, RY = 3.05, RZ = 5.0, BZ = 5.38, PZ = 5.72, BT = 4.0, SQY = BT - 1.07 * 0.5235, GZ = 7.6, DW = 4.2;
      // v4: the camera stands behind you and looks at the hoop from whichever spot round it you shoot from. toC turns a world point (x, z) into the
      // spot's camera space - as if you stood at the first spot, D0 in front of the hoop - and P0 projects that; fromC goes back. World physics stay.
      const D0 = RZ - 1.2, V = { a: 0, d: D0, c: 1, s: 0 };
      const toC = (x, z) => { const dz = z - RZ; return [x * V.c + dz * V.s, RZ + V.d - D0 - x * V.s + dz * V.c]; };
      const fromC = (x, z) => { const zr = z - RZ - V.d + D0; return [x * V.c - zr * V.s, RZ + x * V.s + zr * V.c]; };
      const P = (x, y, z) => { const c = toC(x, z); return P0(c[0], y, c[1]); };
      // you stand a little left of the hoop's line (PX), so the ball's arc reads as a curve up and over from behind you, not a straight up-and-down streak
      const FZ = 0.95, PX = 0, TH = 62 * Math.PI / 180, THROW = 120, NEXT = 380, READY = 0, DT = 1 / 240, LIFE = 3.2;
      const SM = YG.SM, eo = u => 1 - (1 - u) * (1 - u), ei = u => u * u;
      // speed needed to drop the ball in the middle of the rim from the release point (hoop in the middle) (v6: aimAt finds it for any point)
      // (a 62 deg lob comes down at ~49 deg, steep enough to drop clean through)
      // v4: per spot (setView): where the ball is held and let go (just in front of your feet, towards the hoop), the aim straight at the hoop's middle
      let HOLD, REL, L0, PH0, vMid;
      function setView(a, d) { Object.assign(V, { a, d, c: Math.cos(a), s: Math.sin(a) }); const fx = d * V.s, fz = RZ - d * V.c, ux = -V.s, uz = V.c;
        HOLD = [fx + ux * 0.11, 1.0, fz + uz * 0.11]; REL = [fx + ux * 0.19, 1.34, fz + uz * 0.19];
        L0 = Math.hypot(0 - REL[0], RZ + 0.03 - REL[2]); PH0 = Math.atan2(0 - REL[0], RZ + 0.03 - REL[2]);   // straight at the hoop's middle
        const dz = L0, dy = RY - REL[1], ct = Math.cos(TH); vMid = Math.sqrt(G * dz * dz / (2 * ct * ct * (dz * Math.tan(TH) - dy))); }
      setView(0, D0);
      // ---------- the hoop's motion: a pure function of time, so a flight can be simulated ahead ----------
      const AMP = 0.75, W1 = 0.9, W2 = 1.35, M = { t1: Infinity, t2: Infinity };
      const hxAt = t => { if (api._still || t <= M.t1) return 0; const a = AMP * Math.min(1, (t - M.t1) / 1500), ph = t <= M.t2 ? (t - M.t1) / 1000 * W1 : (M.t2 - M.t1) / 1000 * W1 + (t - M.t2) / 1000 * W2; return Math.sin(ph) * a; };
      // ---------- the static scene (its own svg, under the game's bg layer) ----------
      let court = S('svg', { viewBox: '0 0 ' + W + ' ' + H, class: 'yg-layer', preserveAspectRatio: 'none', style: 'overflow:visible' }); bg.parentNode.insertBefore(court, bg); drawCourt(court);
      function drawCourt(sv, lo) {
        // v4 (spots): the yard is seen from the spot's camera. Every point goes through toC (the spot's camera space) and P0; polygons and lines are
        // clipped at the camera's near plane; the upright things (fences, the house, trees, hedges, pots, the rack) are drawn far to near after the
        // ground. The far scenery (sky, tree lines, roofs, clouds) turns with the view: it shifts by tan(angle) x the camera's focal length.
        // v5: lo = the walk's lighter yard (Unity, YG.camLite): the same big shapes, none of the small details.
        const NEAR = 0.3 - 2.4, cpt = ([x, z, y]) => { const c = toC(x, z); return [c[0], y || 0, c[1]]; }, spt = c => { const s = P0(c[0], c[1], c[2]); return r2(s[0]) + ' ' + r2(s[1]); };
        const clipP = ps => { const o = []; for (let i = 0; i < ps.length; i++) { const A = ps[i], B = ps[(i + 1) % ps.length], ia = A[2] > NEAR, ib = B[2] > NEAR; if (ia) o.push(A); if (ia !== ib) { const u = (NEAR - A[2]) / (B[2] - A[2]); o.push([A[0] + (B[0] - A[0]) * u, A[1] + (B[1] - A[1]) * u, NEAR]); } } return o; };
        const clipL = ps => { const out = []; let cur = []; ps.forEach((A, i) => { const ia = A[2] > NEAR; if (i > 0) { const B = ps[i - 1], ib = B[2] > NEAR; if (ia !== ib) { const u = (NEAR - B[2]) / (A[2] - B[2]); cur.push([B[0] + (A[0] - B[0]) * u, B[1] + (A[1] - B[1]) * u, NEAR]); if (!ia) { out.push(cur); cur = []; } } } if (ia) cur.push(A); }); if (cur.length > 1) out.push(cur); return out.filter(c => c.length > 1); };
        const q = (pts, a, p) => { const c = clipP(pts.map(cpt)); return c.length < 3 ? null : S('path', Object.assign({ d: 'M' + c.map(spt).join('L') + 'Z' }, a), p || sv); };   // a ground (or wall) polygon: [x, z, y]
        const ln = (pts, a, p) => { const r = clipL(pts.map(cpt)); return r.length ? S('path', Object.assign({ d: r.map(c => 'M' + c.map(spt).join('L')).join(''), fill: 'none' }, a), p || sv) : null; };
        const wp = (x, y) => P(x, y, GZ), wr = (x0, y0, x1, y1, a, p) => q([[x0, GZ, y0], [x1, GZ, y0], [x1, GZ, y1], [x0, GZ, y1]], a, p);   // a point / a rect on the house wall
        const k0 = P(0, 0, GZ)[2];   // px per metre on the wall
        const kAt = (x, z) => { const c = toC(x, z); return c[1] > NEAR ? P0(c[0], 0, c[1])[2] : 300; };
        const circ = (x, y, r) => 'M' + r2(x - r) + ' ' + r2(y) + 'a' + r2(r) + ' ' + r2(r) + ' 0 1 0 ' + r2(2 * r) + ' 0a' + r2(r) + ' ' + r2(r) + ' 0 1 0 ' + r2(-2 * r) + ' 0Z';   // a circle as a subpath (several in one path)
        const props = [], prop = (x, z, f) => { const d = toC(x, z)[1]; if (d > NEAR + 0.6) props.push([d, f]); };   // an upright thing standing at (x, z)
        const cam = fromC(0, -2.4), off = Math.tan(V.a) * 2.4 * 112, XM = W / 2, wrap = v => ((v + XM) % (W + 2 * XM) + W + 2 * XM) % (W + 2 * XM) - XM;   // XM: drawn this far past each side (v4 slid the drawing; v5 redraws it, so only the clouds wrap round it)
        const pad = clipP([[-DW, -1], [DW, -1], [DW, GZ], [-DW, GZ]].map(([x, z]) => cpt([x, z, 0]))), clipId = 'hcDrive';   // (one yard drawing at a time since v5)
        S('defs', {}, sv).innerHTML =
          '<linearGradient id="hcSky" x1="0" y1="0" x2="0" y2="1"><stop offset="0" stop-color="#5f9fd5"/><stop offset="0.6" stop-color="#9dcff0"/><stop offset="1" stop-color="#d6edf2"/></linearGradient>' +
          '<radialGradient id="hcSun" cx="50%" cy="50%" r="50%"><stop offset="0" stop-color="#fffbe6" stop-opacity="0.95"/><stop offset="0.35" stop-color="#fff2b8" stop-opacity="0.55"/><stop offset="1" stop-color="#ffe9a0" stop-opacity="0"/></radialGradient>' +
          '<linearGradient id="hcCon" x1="0" y1="0" x2="0" y2="1"><stop offset="0" stop-color="#e9e4dc"/><stop offset="1" stop-color="#cdc5b8"/></linearGradient>' +
          '<linearGradient id="hcLawn" x1="0" y1="0" x2="0" y2="1"><stop offset="0" stop-color="#b2df8a"/><stop offset="1" stop-color="#8ccc66"/></linearGradient>' +
          '<linearGradient id="hcWall" x1="0" y1="0" x2="0" y2="1"><stop offset="0" stop-color="#f6eedf"/><stop offset="1" stop-color="#e9dcc6"/></linearGradient>' +
          '<linearGradient id="hcDoor" x1="0" y1="0" x2="0" y2="1"><stop offset="0" stop-color="#fdfaf3"/><stop offset="1" stop-color="#e8e0d0"/></linearGradient>' +
          '<linearGradient id="hcRoof" x1="0" y1="0" x2="0" y2="1"><stop offset="0" stop-color="#9a4e3e"/><stop offset="1" stop-color="#c0664e"/></linearGradient>' +
          '<linearGradient id="hcGlass" x1="0" y1="0" x2="1" y2="1"><stop offset="0" stop-color="#a9d6f2"/><stop offset="0.5" stop-color="#6aa8d8"/><stop offset="1" stop-color="#3f7fb8"/></linearGradient>' +
          '<linearGradient id="hcAO" x1="0" y1="0" x2="0" y2="1"><stop offset="0" stop-color="#3a2a3a" stop-opacity="0.32"/><stop offset="1" stop-color="#3a2a3a" stop-opacity="0"/></linearGradient>' +
          '<radialGradient id="hcBall" cx="35%" cy="30%" r="75%"><stop offset="0" stop-color="#ffb070"/><stop offset="0.55" stop-color="#f07a2e"/><stop offset="1" stop-color="#b44a14"/></radialGradient>' +
          '<filter id="hcGrain" x="0" y="0" width="100%" height="100%"><feTurbulence type="fractalNoise" baseFrequency="0.85" numOctaves="3" seed="11"/><feColorMatrix values="0 0 0 0 0.35  0 0 0 0 0.32  0 0 0 0 0.3  0 0 0 0.55 -0.12"/><feComposite in2="SourceGraphic" operator="in"/></filter>' +
          '<filter id="hcBlur" x="-20%" y="-20%" width="140%" height="140%"><feGaussianBlur stdDeviation="2"/></filter>' +
          (lo ? '' : '<clipPath id="' + clipId + '"><path d="M' + pad.map(spt).join('L') + 'Z"/></clipPath>');   // (lo: no grain, and the defs the same each frame)
        // sky, the sun up left, soft clouds (v3 landscape: the backdrop is placed from the camera, P0, so it fits the wide stage; v4: it turns with the view)
        const yAt = z => P0(0, 0, z)[1], yF = yAt(26), yT = yAt(14);
        S('rect', { x: -XM, y: -20, width: W + 2 * XM, height: yT + 40, fill: 'url(#hcSky)' }, sv); S('circle', { cx: 90, cy: 40, r: 130, fill: 'url(#hcSun)' }, sv);
        // (v5: each cloud one outline, its puffs as one path at 0.9, its base line opaque in the colour it had over the sky: no group opacity,
        //  so no layer for Unity to draw it in - the yard is drawn every frame of the walk)
        const puffs = [[-28, 6, 17], [-6, -6, 24], [20, 0, 20], [38, 8, 13], [4, 10, 18], [-18, 12, 14]].map(([a, b, r]) => 'M' + (a - r) + ' ' + b + 'a' + r + ' ' + r + ' 0 1 0 ' + 2 * r + ' 0a' + r + ' ' + r + ' 0 1 0 ' + -2 * r + ' 0Z').join('');
        [[110, 52, 0.8], [300, 34, 0.6], [560, 50, 0.75], [700, 24, 0.5], [450, 92, 0.42], [190, 104, 0.4]].forEach(([x, y, k]) => { const g = S('g', { transform: 'translate(' + r2(wrap(x + off)) + ' ' + y + ') scale(' + k + ')' }, sv);
          S('path', { d: 'M-46 20H54', stroke: '#d5e3ef', 'stroke-width': 9, 'stroke-linecap': 'round' }, g); S('path', { d: puffs, fill: '#f5f6fa' }, g); });
        // far: hazy tree line + neighbours' roofs, then a nearer darker tree line (a bumpy line hashed on its world position, so it turns with the view)
        const hills = (yb, y1, y2, st, m1, d1, m2, d2, yEnd, a) => { const o = ((off % st) + st) % st, x0 = -XM - st + o; let d = 'M' + r2(x0) + ' ' + r2(yb);
          for (let x = x0; x <= W + XM; x += st) { const u = Math.round(x - off); d += 'Q' + r2(x + st / 2) + ' ' + r2(y1 - ((u * m1) % d1)) + ' ' + r2(x + st) + ' ' + r2(y2 - ((u * m2) % d2)); }
          S('path', Object.assign({ d: d + 'V' + r2(yEnd) + 'H' + r2(x0) + 'Z' }, a), sv); };
        hills(yF + 6, yF - 22, yF - 12, 14, 37, 23, 53, 11, yT + 10, { fill: '#c6e1b6' });
        [[40, 1], [150, 0.8], [640, 1.1], [745, 0.85]].forEach(([x0, k]) => { const x = r2(wrap(x0 + off)), y = yF + 4; S('path', { d: 'M' + (x - 34 * k) + ' ' + r2(y - 22 * k) + 'L' + x + ' ' + r2(y - 44 * k) + 'L' + (x + 34 * k) + ' ' + r2(y - 22 * k) + 'V' + r2(y) + 'H' + (x - 34 * k) + 'Z', fill: '#c9a596', opacity: 0.8 }, sv);
          S('path', { d: 'M' + (x - 40 * k) + ' ' + r2(y - 18 * k) + 'L' + x + ' ' + r2(y - 48 * k) + 'L' + (x + 40 * k) + ' ' + r2(y - 18 * k), fill: 'none', stroke: '#a87a6a', 'stroke-width': 3, 'stroke-opacity': 0.8 }, sv); });
        hills(yT + 8, yT - 18, yT - 6, 18, 29, 19, 41, 9, yT + 26, { fill: '#3f9e37', stroke: '#4b3b22', 'stroke-width': 2.2, 'stroke-linejoin': 'round' });
        // the lawn (mowing stripes run towards the house)
        S('rect', { x: -XM, y: r2(yT), width: W + 2 * XM, height: H, fill: 'url(#hcLawn)' }, sv);
        if (!lo) for (let i = -30; i <= 30; i++) { const x0 = i * 0.9; q([[x0, -9], [x0 + 0.45, -9], [x0 + 0.45, GZ], [x0, GZ]], { fill: '#ffffff', opacity: 0.06 }); }
        // ---- the ground first: the wall's foot in shade, the concrete pad (v4: a half court, DW wide, so every spot is on it) ----
        q([[-7, GZ], [3.5, GZ], [3.5, GZ - 0.5], [-7, GZ - 0.5]], { fill: 'url(#hcAO)' });
        // ---- the pad: concrete, grain, edges, joints, cracks, an oil stain, leaves ----
        q([[-DW, -1], [DW, -1], [DW, GZ], [-DW, GZ]], { fill: 'url(#hcCon)' });
        if (!lo) { const y0 = Math.min(...pad.map(c => P0(c[0], c[1], c[2])[1])) - 6; S('rect', { x: -XM, y: r2(y0), width: W + 2 * XM, height: r2(H - y0), fill: '#ffffff', filter: 'url(#hcGrain)', 'clip-path': 'url(#' + clipId + ')', opacity: 0.9 }, sv); }
        q([[-DW, -1], [-DW + 0.06, -1], [-DW + 0.06, GZ], [-DW, GZ]], { fill: '#b8b0a2' }); q([[DW - 0.06, -1], [DW, -1], [DW, GZ], [DW - 0.06, GZ]], { fill: '#b8b0a2' });
        [1.4, 3.0, 4.6, 6.2].forEach(z => { ln([[-DW, z], [DW, z]], { stroke: '#a89e90', 'stroke-width': r2(cl(1.6 * kAt(0, z) / 100, 0.5, 3)) }); if (!lo) ln([[-DW, z + 0.03], [DW, z + 0.03]], { stroke: '#f4f0ea', 'stroke-width': r2(cl(1.2 * kAt(0, z) / 100, 0.4, 2.4)), opacity: 0.8 }); });
        if (!lo) ln([[0, -1], [0, GZ]], { stroke: '#b5ab9c', 'stroke-width': 1, opacity: 0.6 });
        if (!lo) { ln([[-1.5, 2.3], [-1.28, 2.55], [-1.36, 2.8], [-1.1, 3.0]], { stroke: '#8f8578', 'stroke-width': 1.1, opacity: 0.7 }); ln([[1.2, 5.1], [1.36, 5.4], [1.25, 5.7]], { stroke: '#8f8578', 'stroke-width': 0.9, opacity: 0.6 }); }
        if (!lo) { const p = P(0.7, 0, 6.9), k = p[2]; S('ellipse', { cx: r2(p[0]), cy: r2(p[1]), rx: r2(0.45 * k), ry: r2(0.12 * k), fill: '#5a5450', opacity: 0.22, filter: 'url(#hcBlur)' }, sv); }
        if (!lo) [[-1.2, 1.9, '#d9883a', 20], [1.5, 2.4, '#c8642e', -30], [-0.4, 4.0, '#e0a040', 60], [1.1, 0.8, '#c8642e', 10], [-1.6, 5.6, '#d9883a', -50]].forEach(([x, z, c, r]) => { if (toC(x, z)[1] < NEAR + 0.4) return; const p = P(x, 0, z), k = p[2] / 100;
          S('path', { d: 'M0 -6Q5 -2 0 6Q-5 -2 0 -6Z', fill: c, opacity: 0.85, transform: 'translate(' + r2(p[0]) + ' ' + r2(p[1]) + ') rotate(' + r + ') scale(' + r2(k * 1.4) + ' ' + r2(k * 0.7) + ')' }, sv); });
        // painted court (worn white): the key, the free-throw circle, the arc
        const pa = { stroke: '#ffffff', 'stroke-width': 2.4, opacity: 0.82, 'stroke-linejoin': 'round' };
        ln([[-0.9, BZ - 0.02], [-0.9, 2.3], [0.9, 2.3], [0.9, BZ - 0.02]], pa); ln([[-DW + 0.08, BZ], [DW - 0.08, BZ]], pa);
        { const pts = []; for (let i = 0; i <= 24; i++) { const a = Math.PI * i / 24; pts.push([Math.cos(a) * 0.9, 2.3 - Math.sin(a) * 0.9]); } ln(pts, pa); const p2 = []; for (let i = 0; i <= 24; i++) { const a = Math.PI * i / 24; p2.push([Math.cos(a) * 0.9, 2.3 + Math.sin(a) * 0.9]); } ln(p2, Object.assign({}, pa, { 'stroke-dasharray': '5 6', opacity: 0.6 })); }
        { const pts = [], R = 3.6; pts.push([-R, BZ]); for (let i = 0; i <= 48; i++) { const a = -Math.PI / 2 + Math.PI * i / 48; pts.push([Math.sin(a) * R, RZ - Math.cos(a) * R]); } pts.push([R, BZ]); ln(pts, pa); }   // the whole three-point line now
        // ---- the upright things, far to near ----
        // the back fence either side of the house, and (v4) down both sides of the yard, in 2 m pieces (so they sort with the trees)
        const fence = (x0, z0, x1, z1) => { const n = Math.max(1, Math.round(Math.hypot(x1 - x0, z1 - z0) / 2));
          for (let i = 0; i < n; i++) { const ax = x0 + (x1 - x0) * i / n, az = z0 + (z1 - z0) * i / n, bx = x0 + (x1 - x0) * (i + 1) / n, bz = z0 + (z1 - z0) * (i + 1) / n;
            prop((ax + bx) / 2, (az + bz) / 2, () => { q([[ax, az, 0], [bx, bz, 0], [bx, bz, 1.7], [ax, az, 1.7]], { fill: '#ecdcbc' });
              const m = lo ? -1 : Math.round(Math.hypot(bx - ax, bz - az) / 0.36), g = lo ? null : S('g', { stroke: '#6e5236', 'stroke-width': 1 }, sv); for (let j = 0; j <= m; j++) { const x = ax + (bx - ax) * j / m, z = az + (bz - az) * j / m; ln([[x, z, 0], [x, z, 1.72]], {}, g); }
              ln([[ax, az, 1.3], [bx, bz, 1.3]], { stroke: '#d8bf94', 'stroke-width': 2.4 }); ln([[ax, az, 0.45], [bx, bz, 0.45]], { stroke: '#d8bf94', 'stroke-width': 2.4 }); ln([[ax, az, 1.7], [bx, bz, 1.7]], { stroke: '#6e5236', 'stroke-width': 1.6 }); }); } };
        fence(-16, GZ + 0.4, -7, GZ + 0.4); fence(3.5, GZ + 0.4, 16, GZ + 0.4); fence(-16, -9, -16, GZ + 0.4); fence(16, -9, 16, GZ + 0.4);
        [[-11.5, GZ + 2.2, 1.15], [-7.8, GZ + 3.4, 0.9], [7.2, GZ + 2.6, 1.2], [11.8, GZ + 1.6, 0.95]].forEach(([x, z, kk]) => prop(x, z, () => { const p = P(x, 0, z), k = p[2] * kk; YG.ST.tree(sv, p[0], p[1], 4.1 * k / 140, YG.ST.LIVE, Math.round(x * 9 + 200), ['white', 'apple', 'pink', 'white'][Math.round(Math.abs(x)) % 4]); }));
        // ---- the house (v4: with depth: the side wall facing the camera and a real roof slope), garage door, side door, window + flower box, lamps ----
        prop(-1.75, GZ, () => {
        [[3.5, 1], [-7, -1]].forEach(([x, sd]) => { if ((cam[0] - x) * sd <= 0.05) return; q([[x, GZ, 0], [x, GZ + 6.4, 0], [x, GZ + 6.4, 2.75], [x, GZ + 3.2, 4.1], [x, GZ, 2.75]], { fill: '#eadcc4' });
          const g = lo ? null : S('g', { stroke: '#d6c6aa', 'stroke-width': 0.8, 'stroke-opacity': 0.9 }, sv); if (g) for (let y = 0.25; y < 2.7; y += 0.24) ln([[x, GZ, y], [x, GZ + 6.4, y]], {}, g); q([[x, GZ, 0], [x, GZ + 6.4, 0], [x, GZ + 6.4, 0.16], [x, GZ, 0.16]], { fill: '#b5ab9e' }); });
        q([[-7, GZ, 0], [3.5, GZ, 0], [3.5, GZ, 2.75], [-7, GZ, 2.75]], { fill: 'url(#hcWall)', stroke: '#4b3b22', 'stroke-width': 1.6 });
        if (!lo) { const g = S('g', { stroke: '#dccdb3', 'stroke-width': 0.8, 'stroke-opacity': 0.9 }, sv); for (let y = 0.25; y < 2.7; y += 0.24) ln([[-7, GZ, y], [3.5, GZ, y]], {}, g); }
        q([[-7, GZ, 0], [3.5, GZ, 0], [3.5, GZ, 0.16], [-7, GZ, 0.16]], { fill: '#bdb3a6' });
        // the roof: one slope from the eave (over the wall) up to the ridge, rows of tiles; the gutter; then the gable over the garage in front of it
        q([[-7.2, GZ - 0.15, 2.72], [3.7, GZ - 0.15, 2.72], [3.7, GZ + 3.2, 4.1], [-7.2, GZ + 3.2, 4.1]], { fill: 'url(#hcRoof)', stroke: '#4b3b22', 'stroke-width': 1.6, 'stroke-linejoin': 'round' });
        if (!lo) { const g = S('g', { stroke: '#8a4434', 'stroke-width': 0.9, 'stroke-opacity': 0.55 }, sv); for (let f = 0.14; f < 1; f += 0.16) ln([[-7.1, GZ - 0.15 + 3.35 * f, 2.72 + 1.38 * f], [3.6, GZ - 0.15 + 3.35 * f, 2.72 + 1.38 * f]], {}, g); }
        ln([[-7.2, GZ + 3.2, 4.1], [3.7, GZ + 3.2, 4.1]], { stroke: '#8a4434', 'stroke-width': 2.2 }); ln([[3.7, GZ - 0.15, 2.72], [3.7, GZ + 3.2, 4.1]], { stroke: '#8a4434', 'stroke-width': 1.6 }); ln([[-7.2, GZ - 0.15, 2.72], [-7.2, GZ + 3.2, 4.1]], { stroke: '#8a4434', 'stroke-width': 1.6 });
        q([[-7.2, GZ, 2.68], [3.7, GZ, 2.68], [3.7, GZ, 2.76], [-7.2, GZ, 2.76]], { fill: '#e7e2d8' }); wr(-7, 2.5, 3.5, 2.68, { fill: '#3a2a3a', opacity: 0.08 });
        q([[-1.9, GZ, 2.7], [1.9, GZ, 2.7], [0, GZ, 4.05]], { fill: '#f6eedf', stroke: '#4b3b22', 'stroke-width': 1.4 });
        { const a = wp(-2.05, 2.62), b = wp(0, 4.2), c = wp(2.05, 2.62); S('path', { d: 'M' + r2(a[0]) + ' ' + r2(a[1]) + 'L' + r2(b[0]) + ' ' + r2(b[1]) + 'L' + r2(c[0]) + ' ' + r2(c[1]), fill: 'none', stroke: '#9a4e3e', 'stroke-width': 4.5, 'stroke-linejoin': 'round' }, sv); }
        if (!lo) { const v = wp(0, 3.35); S('circle', { cx: r2(v[0]), cy: r2(v[1]), r: r2(0.22 * k0), fill: '#e4d6bf', stroke: '#c9b89c', 'stroke-width': 1 }, sv); S('path', { d: 'M' + r2(v[0] - 0.16 * k0) + ' ' + r2(v[1]) + 'H' + r2(v[0] + 0.16 * k0) + 'M' + r2(v[0]) + ' ' + r2(v[1] - 0.16 * k0) + 'V' + r2(v[1] + 0.16 * k0), stroke: '#c9b89c', 'stroke-width': 1 }, sv); }
        wr(3.18, 0.1, 3.3, 2.7, { fill: '#e2ddd2', stroke: '#c9c2b4', 'stroke-width': 0.6 });
        // garage door: trim, 4 rows of raised panels, a row of windows on top, a handle
        wr(-1.35, 0, 1.35, 2.22, { fill: '#e6dccb' }); wr(-1.25, 0, 1.25, 2.12, { fill: 'url(#hcDoor)' });
        for (let r = 0; r < 4; r++) { const y0 = r * 0.53, y1 = y0 + 0.53; if (lo && r < 3) continue; if (!lo) ln([[-1.25, GZ, y1], [1.25, GZ, y1]], { stroke: '#d3c8b4', 'stroke-width': 1.2 });
          for (let c = 0; c < 4; c++) { const x0 = -1.18 + c * 0.6; if (r === 3) wr(x0 + 0.05, y0 + 0.14, x0 + 0.5, y0 + 0.42, { fill: 'url(#hcGlass)', stroke: '#cfc4b0', 'stroke-width': 1 }); else wr(x0 + 0.05, y0 + 0.1, x0 + 0.5, y0 + 0.42, { fill: 'none', stroke: '#d8cdb9', 'stroke-width': 1 }); } }
        if (!lo) wr(-0.16, 0.5, 0.16, 0.55, { fill: '#9a9488', rx: 1 });
        // side door (left), window with shutters + flower box (left), wall lamps by the garage
        wr(-2.45, 0, -1.75, 2.08, { fill: '#7fa3c4' }); wr(-2.4, 0, -1.8, 2.03, { fill: '#8fb2d2' }); wr(-2.3, 1.3, -1.9, 1.9, { fill: 'url(#hcGlass)' }); { const k = wp(-1.88, 1.0); S('circle', { cx: r2(k[0]), cy: r2(k[1]), r: 1.6, fill: '#e6c060' }, sv); }
        wr(-4.9, 0.95, -3.5, 2.05, { fill: '#ffffff' }); wr(-4.83, 1.02, -3.57, 1.98, { fill: 'url(#hcGlass)' }); ln([[-4.2, GZ, 1.02], [-4.2, GZ, 1.98]], { stroke: '#ffffff', 'stroke-width': 1.6 }); ln([[-4.83, GZ, 1.5], [-3.57, GZ, 1.5]], { stroke: '#ffffff', 'stroke-width': 1.6 });
        wr(-5.25, 0.95, -4.95, 2.05, { fill: '#6f8fb0' }); wr(-3.45, 0.95, -3.15, 2.05, { fill: '#6f8fb0' }); wr(-4.95, 0.8, -3.45, 0.95, { fill: '#a8764a' });
        if (!lo) [[-4.8, '#ff6f91'], [-4.55, '#ffd84a'], [-4.3, '#ff9fd0'], [-4.05, '#ffffff'], [-3.8, '#ff6f91'], [-3.6, '#ffd84a']].forEach(([x, col]) => { const p = wp(x, 1.0); S('circle', { cx: r2(p[0]), cy: r2(p[1]), r: 2.4, fill: '#5fa84c' }, sv); S('circle', { cx: r2(p[0]), cy: r2(p[1] - 1.5), r: 1.7, fill: col }, sv); });
        [-1.6, 1.6].forEach(x => { const p = wp(x, 1.95); S('rect', { x: r2(p[0] - 2.2), y: r2(p[1] - 4), width: 4.4, height: 7, rx: 1.4, fill: '#3a3a44' }, sv); S('rect', { x: r2(p[0] - 1.4), y: r2(p[1] - 3), width: 2.8, height: 4.6, rx: 0.8, fill: '#fff2c4' }, sv); });
        });
        // flower pots by the door; hedges in front of the wall and the fence
        [-1.6, 1.6].forEach(x => prop(x, GZ - 0.25, () => { const p = P(x, 0, GZ - 0.25), k = p[2]; S('path', { d: 'M' + r2(p[0] - 0.16 * k) + ' ' + r2(p[1] - 0.3 * k) + 'L' + r2(p[0] + 0.16 * k) + ' ' + r2(p[1] - 0.3 * k) + 'L' + r2(p[0] + 0.12 * k) + ' ' + r2(p[1]) + 'L' + r2(p[0] - 0.12 * k) + ' ' + r2(p[1]) + 'Z', fill: '#c96a44' }, sv);
          [[-0.1, -0.42, 0.14], [0.08, -0.46, 0.15], [0, -0.55, 0.13]].forEach(([a, b, r]) => S('circle', { cx: r2(p[0] + a * k), cy: r2(p[1] + b * k), r: r2(r * k), fill: '#58a64a' }, sv)); if (!lo) [[-0.08, -0.5], [0.07, -0.56], [0.02, -0.44]].forEach(([a, b], i) => S('circle', { cx: r2(p[0] + a * k), cy: r2(p[1] + b * k), r: r2(0.05 * k), fill: ['#ff6f91', '#ffd84a', '#ffffff'][i] }, sv)); }));
        [[-4.5, -16], [4.5, 16]].forEach(([x0, x1]) => { for (let x = Math.min(x0, x1); x < Math.max(x0, x1); x += 0.42) { const x2 = x + 0.2; prop(x2, GZ - 0.35, () => { const p = P(x2, 0, GZ - 0.35), k = p[2], g = S('g', {}, sv);
          const HB = [[-0.24, -0.34, 0.3], [0.04, -0.46, 0.34], [0.26, -0.32, 0.28]]; if (!lo) YG.ST.P(g, HB.map(([a, b, r]) => circ(p[0] + a * k, p[1] + b * k, r * k + 1.4)).join(''), '#4b3b22'); YG.ST.P(g, HB.map(([a, b, r]) => circ(p[0] + a * k, p[1] + b * k, r * k)).join(''), '#3f9e37'); if (!lo) YG.ST.P(g, circ(p[0] - 0.02 * k, p[1] - 0.52 * k, 0.2 * k) + circ(p[0] - 0.28 * k, p[1] - 0.4 * k, 0.15 * k), '#6cc24f'); }); } });
        // trees on the lawn (right + left, off the pad) and (v4) down the sides of the yard, seen from the side spots
        [[5.6, 6.5], [-5.8, 5.6], [-12.4, 2.2], [12.6, 0.6], [-10.6, -4.4], [11.2, -5.4], [-13.4, -1.4], [13.2, 4.6]].forEach(([tx, tz]) => prop(tx, tz, () => { const p = P(tx, 0, tz), k = p[2]; S('ellipse', { cx: r2(p[0] - 0.4 * k), cy: r2(p[1] + 0.05 * k), rx: r2(1.1 * k), ry: r2(0.25 * k), fill: '#2a4a20', opacity: 0.25 }, sv); YG.ST.tree(sv, p[0], p[1], 3.6 * k / 140, YG.ST.LIVE, Math.round(tx * 7 + tz * 3 + 300), ['apple', 'white', 'pink'][Math.round(Math.abs(tx + tz)) % 3]); }));
        // flower beds + bushes on the side lawns
        [[-5.4, 1.6], [5.2, 1.2], [-6.8, 3.4], [6.4, 3.6], [-9.5, 0.2], [9.8, -1.2]].forEach(([x, z], i) => prop(x, z, () => { const p = P(x, 0, z), k = p[2]; S('ellipse', { cx: r2(p[0]), cy: r2(p[1]), rx: r2(0.7 * k), ry: r2(0.16 * k), fill: '#8a5a34', opacity: 0.85 }, sv);
          // (v5: the 7 stems as one path, the flowers one path a colour - none of them overlap, so it looks the same - 5 shapes, not 14: kept in the lighter yard too)
          const st = [], fl = {}; for (let j = 0; j < 7; j++) { const a = -0.55 + j * 0.18, c = ['#ff6f91', '#ffd84a', '#ffffff', '#ff9fd0'][(i + j) % 4], h = Math.abs(Math.sin(j * 1.7)) * 0.1 * k;
            st.push(circ(p[0] + a * k, p[1] - 0.12 * k - h, 0.07 * k)); (fl[c] = fl[c] || []).push(circ(p[0] + a * k, p[1] - 0.2 * k - h, 0.055 * k)); }
          S('path', { d: st.join(''), fill: '#58a64a' }, sv); for (const c in fl) S('path', { d: fl[c].join(''), fill: c }, sv); }));
        // the ball rack (right, off the pad) with two spare balls, a water bottle + towel (left)
        prop(4.9, 4.6, () => { const p = P(4.9, 0, 4.6), k = p[2], b = (dx, dy) => { const cx = p[0] + dx * k, cy = p[1] + dy * k, r = 0.12 * k; S('circle', { cx: r2(cx), cy: r2(cy), r: r2(r), fill: 'url(#hcBall)' }, sv); S('path', { d: 'M' + r2(cx - r) + ' ' + r2(cy) + 'H' + r2(cx + r) + 'M' + r2(cx) + ' ' + r2(cy - r) + 'V' + r2(cy + r), fill: 'none', stroke: '#7a3410', 'stroke-width': 0.7, opacity: 0.8 }, sv); };   // (fill none: a fill (black, of no area) and a stroke at 0.8 were a layer each in Unity)
          S('ellipse', { cx: r2(p[0] - 0.1 * k), cy: r2(p[1]), rx: r2(0.4 * k), ry: r2(0.07 * k), fill: '#2a4a20', opacity: 0.25 }, sv); S('path', { d: 'M' + r2(p[0] - 0.3 * k) + ' ' + r2(p[1]) + 'V' + r2(p[1] - 0.55 * k) + 'M' + r2(p[0] + 0.3 * k) + ' ' + r2(p[1]) + 'V' + r2(p[1] - 0.55 * k) + 'M' + r2(p[0] - 0.32 * k) + ' ' + r2(p[1] - 0.3 * k) + 'H' + r2(p[0] + 0.32 * k) + 'M' + r2(p[0] - 0.32 * k) + ' ' + r2(p[1] - 0.55 * k) + 'H' + r2(p[0] + 0.32 * k), stroke: '#4a4a56', 'stroke-width': 1.4, 'stroke-linecap': 'round' }, sv);
          b(-0.14, -0.43); b(0.14, -0.43); b(0.02, -0.15); });
        prop(-5.0, 5.2, () => { const p = P(-5.0, 0, 5.2), k = p[2]; S('ellipse', { cx: r2(p[0]), cy: r2(p[1]), rx: r2(0.3 * k), ry: r2(0.06 * k), fill: '#2a4a20', opacity: 0.22 }, sv);
          S('path', { d: 'M' + r2(p[0] - 0.28 * k) + ' ' + r2(p[1] - 0.02 * k) + 'Q' + r2(p[0] - 0.1 * k) + ' ' + r2(p[1] - 0.1 * k) + ' ' + r2(p[0] + 0.02 * k) + ' ' + r2(p[1] - 0.04 * k) + 'L' + r2(p[0] + 0.06 * k) + ' ' + r2(p[1] + 0.02 * k) + 'L' + r2(p[0] - 0.3 * k) + ' ' + r2(p[1] + 0.04 * k) + 'Z', fill: '#ff8fb8', stroke: '#e0608e', 'stroke-width': 0.8 }, sv);
          S('rect', { x: r2(p[0] + 0.1 * k), y: r2(p[1] - 0.24 * k), width: r2(0.08 * k), height: r2(0.24 * k), rx: 1.2, fill: '#5cc2ff', stroke: '#2f86c8', 'stroke-width': 0.7 }, sv); S('rect', { x: r2(p[0] + 0.11 * k), y: r2(p[1] - 0.29 * k), width: r2(0.06 * k), height: r2(0.05 * k), rx: 0.8, fill: '#f0f4f8' }, sv); });
        props.sort((a, b) => b[0] - a[0]).forEach(p => p[1]());
        // warm afternoon light: a soft gold wash from the sun's side
        S('rect', { x: -XM, y: -20, width: W + 2 * XM, height: H + 40, fill: 'url(#hcSun)', opacity: 0.25, transform: 'translate(-180 -300) scale(2.2)' }, sv);
      }
      // ---------- the dynamic layers in bg: shadows, the hoop (back / the target (v7) / ball slot / front), the held + flying balls ----------
      const shG = S('g', {}, bg), hoopG = S('g', {}, bg), backG = S('g', {}, hoopG), tgL = S('g', {}, hoopG), slotB = S('g', {}, hoopG), frontG = S('g', {}, hoopG), slotH = S('g', {}, bg);
      // the hoop is the gold one (2026-12-13, the user: "hoop shot - unlocked by purchasing the gold basketball item"; it was hand-edited
      // into the C# then): the pole, its base, the arms, the bracket, the board's square and the rim in gold, outlined (2026-12-14) as Stack's
      { const d = S('defs', {}, bg); d.innerHTML = '<linearGradient id="hcPole" x1="0" y1="0" x2="1" y2="0"><stop offset="0" stop-color="#a8781e"/><stop offset="0.45" stop-color="#f6d677"/><stop offset="1" stop-color="#a8781e"/></linearGradient>' +
        '<linearGradient id="hcPad" x1="0" y1="0" x2="1" y2="0"><stop offset="0" stop-color="#1f4fa8"/><stop offset="0.45" stop-color="#3f7fe0"/><stop offset="1" stop-color="#1f4fa8"/></linearGradient>' +
        '<linearGradient id="hcBoard" x1="0" y1="0" x2="1" y2="1"><stop offset="0" stop-color="#ffffff" stop-opacity="0.92"/><stop offset="1" stop-color="#d9ecf8" stop-opacity="0.92"/></linearGradient>'; }
      let hx = 0, netSw = 0, netAt = -9, lastHx = null;
      function drawHoop(t) { const moving = Math.abs(hx - (lastHx == null ? 1e9 : lastHx)) > 1e-4, swaying = t - netAt < 1600; if (!moving && !swaying && lastHx != null) return; lastHx = hx; backG.innerHTML = ''; frontG.innerHTML = ''; shG.querySelectorAll('.hs').forEach(e => e.remove());
        const sun = S('g', { class: 'hs', opacity: 0.2 }, shG); shG.insertBefore(sun, shG.firstChild);   // its shadows on the concrete, falling towards you and right
        const gq = pts => S('path', { d: 'M' + pts.map(([x, z]) => { const s = P(x, 0, z); return r2(s[0]) + ' ' + r2(s[1]); }).join('L') + 'Z', fill: '#2a2034' }, sun);
        gq([[hx - 0.06, PZ], [hx + 0.06, PZ], [hx + 1.05, PZ - 3.2], [hx + 0.93, PZ - 3.2]]); gq([[hx + 0.95, PZ - 2.95], [hx + 2.55, PZ - 2.95], [hx + 2.75, PZ - 4.05], [hx + 1.15, PZ - 4.05]]);
        const pb = P(hx, 0, PZ), pt = P(hx, 3.75, PZ), pw = 0.11 * pb[2];
        S('ellipse', { cx: r2(pb[0]), cy: r2(pb[1]), rx: r2(0.55 * pb[2]), ry: r2(0.1 * pb[2]), fill: '#2a2034', opacity: 0.28 }, backG);
        S('path', { d: 'M' + r2(pb[0] - 0.42 * pb[2]) + ' ' + r2(pb[1]) + 'L' + r2(pb[0] - 0.36 * pb[2]) + ' ' + r2(pb[1] - 0.22 * pb[2]) + 'H' + r2(pb[0] + 0.36 * pb[2]) + 'L' + r2(pb[0] + 0.42 * pb[2]) + ' ' + r2(pb[1]) + 'Z', fill: '#b8862a', stroke: '#4b3b22', 'stroke-width': 1.4, 'stroke-linejoin': 'round' }, backG);
        S('rect', { x: r2(pb[0] - pw / 2), y: r2(pt[1]), width: r2(pw), height: r2(pb[1] - pt[1]), fill: 'url(#hcPole)', stroke: '#4b3b22', 'stroke-width': 1.2 }, backG);
        const pd = P(hx, 1.5, PZ); S('rect', { x: r2(pb[0] - pw * 0.9), y: r2(pd[1]), width: r2(pw * 1.8), height: r2(pb[1] - 0.22 * pb[2] - pd[1]), rx: 3, fill: 'url(#hcPad)' }, backG);
        const a1 = P(hx, 3.65, PZ), a2 = P(hx, 3.57, BZ + 0.05), a3 = P(hx, 3.25, PZ), a4 = P(hx, 3.15, BZ + 0.05);
        S('path', { d: 'M' + r2(a1[0]) + ' ' + r2(a1[1]) + 'L' + r2(a2[0]) + ' ' + r2(a2[1]) + 'M' + r2(a3[0]) + ' ' + r2(a3[1]) + 'L' + r2(a4[0]) + ' ' + r2(a4[1]), stroke: '#b8862a', 'stroke-width': 4, 'stroke-linecap': 'round' }, backG);
        // backboard: shadow, white frame, see-through acrylic with reflections, the red shooter's square. Its top BT: 4.0 m (it was 3.85),
        // so the rim (3.05) sits low on it, 12 cm over its foot, as a real hoop's (the user, 2026-12-15)
        // backboard (v4: a quad, it turns with the spot): shadow, white frame, see-through acrylic with a reflection, the red shooter's square, the red foot
        const bp = (u, v) => P(hx - 0.9 + 1.8 * u, BT - 1.07 * v, BZ), bq = (pts, a, dx, dy) => S('path', Object.assign({ d: pts.map(([u, v], i) => { const p = bp(u, v); return (i ? 'L' : 'M') + r2(p[0] + (dx || 0)) + ' ' + r2(p[1] + (dy || 0)); }).join('') + 'Z' }, a), backG), box = (u0, v0, u1, v1) => [[u0, v0], [u1, v0], [u1, v1], [u0, v1]];
        bq(box(0, 0, 1, 1), { fill: '#2a2034', opacity: 0.25 }, 2, 3); bq(box(0, 0, 1, 1), { fill: 'url(#hcBoard)', stroke: '#f4f6fa', 'stroke-width': 4, 'stroke-linejoin': 'round' }); bq(box(0, 0, 1, 1), { fill: 'none', stroke: '#9aa4b4', 'stroke-width': 1 });
        bq([[0.12, 0.03], [0.3, 0.03], [0.12, 0.97], [0.02, 0.97], [0.02, 0.4]], { fill: '#ffffff', opacity: 0.6 });
        bq(box(1 / 3, 0.327, 2 / 3, 0.72), { fill: 'none', stroke: '#d4a52e', 'stroke-width': 2.4 }); bq(box(0, 0.965, 1, 1), { fill: '#d4a52e' }); bq(box(0, 0, 1, 1), { fill: 'none', stroke: '#4b3b22', 'stroke-width': 1.2 }, -0, -0);
        const br = P(hx, RY - 0.02, BZ - 0.01), c = P(hx, RY, RZ); S('path', { d: 'M' + r2(br[0] - 3.5) + ' ' + r2(br[1] - 2) + 'L' + r2(br[0] + 3.5) + ' ' + r2(br[1] - 2) + 'L' + r2(c[0] + 2) + ' ' + r2(c[1] - 1 - RR * c[2] * 0.3) + 'L' + r2(c[0] - 2) + ' ' + r2(c[1] - 1 - RR * c[2] * 0.3) + 'Z', fill: '#c9962a', stroke: '#4b3b22', 'stroke-width': 1 }, backG);
        // rim: back half behind the ball slot, front half + the net in front
        const arc = (a0, a1, w, col, g) => { let d = ''; for (let i = 0; i <= 16; i++) { const a = a0 + (a1 - a0) * i / 16, s = P(hx + Math.cos(a) * RR, RY, RZ + Math.sin(a) * RR); d += (i ? 'L' : 'M') + r2(s[0]) + ' ' + r2(s[1]); } S('path', { d, fill: 'none', stroke: col, 'stroke-width': w, 'stroke-linecap': 'round' }, g); };
        arc(V.a, V.a + Math.PI, 4.2, '#4b3b22', backG); arc(V.a, V.a + Math.PI, 2.6, '#c9962a', backG);   // the far half (from this spot) behind the ball slot
        const sw = netSw * Math.sin((t - netAt) / 70) * Math.exp(-(t - netAt) / 500); let nd = '';
        const ring = (yy, rr, k) => [...Array(12)].map((_, i) => { const a = i / 12 * Math.PI * 2; return P(hx + Math.cos(a) * rr + sw * 0.05 * k, yy, RZ + Math.sin(a) * rr); });
        const r0 = ring(RY, RR, 0), r1 = ring(RY - 0.22, RR * 0.82, 1), r2b = ring(RY - 0.42, RR * 0.6, 2);
        for (let i = 0; i < 12; i++) { const j = (i + 1) % 12; nd += 'M' + r2(r0[i][0]) + ' ' + r2(r0[i][1]) + 'L' + r2(r1[j][0]) + ' ' + r2(r1[j][1]) + 'L' + r2(r2b[i][0]) + ' ' + r2(r2b[i][1]); nd += 'M' + r2(r0[j][0]) + ' ' + r2(r0[j][1]) + 'L' + r2(r1[i][0]) + ' ' + r2(r1[i][1]) + 'L' + r2(r2b[j][0]) + ' ' + r2(r2b[j][1]); }
        S('path', { d: nd, fill: 'none', stroke: '#ffffff', 'stroke-width': 0.9, opacity: 0.95 }, frontG); arc(V.a + Math.PI, V.a + Math.PI * 2, 4.6, '#4b3b22', frontG); arc(V.a + Math.PI, V.a + Math.PI * 2, 3, '#f2c24e', frontG);
        S('ellipse', { cx: r2(c[0]), cy: r2(c[1]), rx: r2(RR * c[2]), ry: r2(RR * c[2] * 0.3), fill: 'none', stroke: '#ffb070', 'stroke-width': 0.8, opacity: 0.6 }, frontG); }
      // ---------- physics (metres, seconds): one step, then a whole flight simulated ahead ----------
      function stepB(b, dt, h, t, out) { const py = b.y, ins0 = Math.hypot(b.x - h, b.z - RZ);
        b.vy -= G * dt; b.x += b.vx * dt; b.y += b.vy * dt; b.z += b.vz * dt;
        const rx = b.x - h, rz = b.z - RZ, d = Math.hypot(rx, rz) || 1e-6, qx = h + RR * rx / d, qz = RZ + RR * rz / d, ex = b.x - qx, ey = b.y - RY, ez = b.z - qz, dist = Math.hypot(ex, ey, ez);
        if (dist < BR + RT) { const nx = ex / dist, ny = ey / dist, nz = ez / dist, vn = b.vx * nx + b.vy * ny + b.vz * nz;
          if (vn < 0) { b.vx -= 1.55 * vn * nx; b.vy -= 1.55 * vn * ny; b.vz -= 1.55 * vn * nz; b.vx *= 0.92; b.vz *= 0.92; b.rim++; out.ev.push([t, 'rim']); }
          b.x = qx + nx * (BR + RT); b.y = RY + ny * (BR + RT); b.z = qz + nz * (BR + RT); }
        if (b.vz > 0 && b.z + BR > BZ && b.z < BZ + 0.08 && Math.abs(b.x - h) < 0.9 + BR * 0.5 && b.y > BT - 1.07 - BR * 0.5 && b.y < BT + BR * 0.5) { b.vz = -b.vz * 0.6; b.vx *= 0.9; b.z = BZ - BR; b.board++; out.ev.push([t, 'board']); }
        const din = Math.hypot(b.x - h, b.z - RZ); if (b.y < RY && b.y > RY - 0.45 && ins0 < RR && py >= RY - 0.45) { if (din > RR * 0.78 - BR * 0.4) { const k = (RR * 0.78 - BR * 0.4) / din; b.x = h + (b.x - h) * k; b.z = RZ + (b.z - RZ) * k; } b.vx *= 0.9; b.vz *= 0.9; b.vy *= 0.97; }
        if (!b.scored && py >= RY && b.y < RY && b.vy < 0 && Math.hypot(b.x - h, b.z - RZ) < RR - 0.02) { b.scored = 1; out.scored = 1; out.swish = !b.rim && !b.board ? 1 : 0; out.tScore = t; out.ev.push([t, 'basket']); }
        if (b.y < BR) { b.y = BR; if (Math.abs(b.vy) > 1.2) { b.bounces++; out.ev.push([t, 'ground']); if (out.tGround < 0) out.tGround = t; } b.vy = -b.vy * 0.55; b.vx *= 0.8; b.vz *= 0.8; if (Math.abs(b.vy) < 0.6) b.vy = 0; } }
      // a throw at speed v, heading ph (the 62 deg lob), launched at tL (ms): its whole flight + events, and whether it goes in. quick (the
      // target's colour, each frame): only till that's known - in, on the ground, or 2.4 s (the same steps, so the same answer as the whole one)
      function sim(v, ph, tL, quick) { const ct = Math.cos(TH), b = { x: REL[0], y: REL[1], z: REL[2], vx: Math.sin(ph) * v * ct, vz: Math.cos(ph) * v * ct, vy: v * Math.sin(TH), rim: 0, board: 0, scored: 0, bounces: 0 };
        const out = { pos: [], ev: [], scored: 0, swish: 0, tScore: -1, tGround: -1, tL }, n = Math.round(LIFE / DT);
        for (let i = 0; i <= n; i++) { const t = i * DT; out.pos.push([b.x, b.y, b.z]); stepB(b, DT, hxAt(tL + t * 1000), t, out); if (quick && (out.scored || out.tGround >= 0 || t > 2.4)) break; } return out; }
      // v6: the throw at the target: it comes down d off the hoop's middle (world x, as the target is off it now) where the hoop will be when
      // it gets there (the 62 deg lob's speed to drop it there, its flight time, the hoop then: three rounds); d = 0 is the old middle pull, a swish
      function aimAt(d, tL) { const ct = Math.cos(TH), dy = RY - REL[1]; let X = hxAt(tL) + d, v = vMid, ph = PH0;
        for (let i = 0; i < 3; i++) { const dx = X - REL[0], dz = RZ + 0.03 - REL[2], L = Math.hypot(dx, dz); ph = Math.atan2(dx, dz); v = Math.sqrt(G * L * L / (2 * ct * ct * (L * Math.tan(TH) - dy))); X = hxAt(tL + L / (v * ct) * 1000) + d; }
        return { v, ph }; }
      const posAt = (S1, t) => { const f = cl(t / DT, 0, S1.pos.length - 1.001), i = Math.floor(f), u = f - i, A = S1.pos[i], B = S1.pos[i + 1]; return [lerp(A[0], B[0], u), lerp(A[1], B[1], u), lerp(A[2], B[2], u)]; };
      // ---------- the player: your creature from behind; a ball in its paws ----------
      const me = ctx.creature(ctx.playerKey, { yaw: 180 }); const f0 = P(PX, 0, 0.25 + FZ); me.set(f0[0], f0[1], 1.12 * f0[2]);
      const meSh = YG.shadow(shG, f0[0] + 10 * f0[2] / 101.4, f0[1] - 2, 46 * f0[2] / 101.4, 0.2);
      let balls = [], held = null, nextAt = 0, streak = 0, fire = 0, cheerT = -9, missT = -9, made = 0, tNow = 0, thr = null, lastThrow = null, clangAt = 0;
      function mkBall(layer) { const g = S('g', {}, layer || slotH), sh = S('ellipse', { fill: '#2a2034', opacity: 0.18 }, shG), b = S('circle', { r: 10, fill: 'url(#ygBall)' }, g),
          sm = S('path', { fill: 'none', stroke: '#7a3410', 'stroke-width': 1.4, 'stroke-linecap': 'round', opacity: 0.85 }, g), hl = S('ellipse', { fill: '#ffffff', opacity: 0.35 }, g), fl = S('circle', { fill: 'none', stroke: '#ffd84a', 'stroke-width': 2, opacity: 0 }, g);
        return { g, sh, b, sm, hl, fl, x: HOLD[0], y: HOLD[1], z: HOLD[2], spin: 0, born: tNow, fire: 0 }; }
      function drawBall(o, t) { const s = P(o.x, o.y, o.z), r = BR * s[2] * (o.pop == null ? 1 : o.pop); o.b.setAttribute('cx', r2(s[0])); o.b.setAttribute('cy', r2(s[1])); o.b.setAttribute('r', r2(r));
        const sp = o.spin, c = Math.cos(sp), sn = Math.sin(sp); o.sm.setAttribute('d', 'M' + r2(s[0] - r * c) + ' ' + r2(s[1] - r * sn) + 'L' + r2(s[0] + r * c) + ' ' + r2(s[1] + r * sn) + 'M' + r2(s[0] + r * sn) + ' ' + r2(s[1] - r * c) + 'Q' + r2(s[0] - r * 0.25 * c) + ' ' + r2(s[1] - r * 0.25 * sn) + ' ' + r2(s[0] - r * sn) + ' ' + r2(s[1] + r * c));
        o.hl.setAttribute('cx', r2(s[0] - r * 0.35)); o.hl.setAttribute('cy', r2(s[1] - r * 0.4)); o.hl.setAttribute('rx', r2(r * 0.4)); o.hl.setAttribute('ry', r2(r * 0.25));
        o.fl.setAttribute('cx', r2(s[0])); o.fl.setAttribute('cy', r2(s[1])); o.fl.setAttribute('r', r2(r + 2)); o.fl.setAttribute('opacity', o.fire ? 0.5 + 0.4 * Math.sin(t / 60) : 0);
        const g0 = P(o.x, 0, o.z), hgt = cl(1 - o.y / 4, 0.25, 1); o.sh.setAttribute('cx', r2(g0[0] + o.y * 3)); o.sh.setAttribute('cy', r2(g0[1])); o.sh.setAttribute('rx', r2(BR * g0[2] * 1.1 * hgt)); o.sh.setAttribute('ry', r2(BR * g0[2] * 0.3 * hgt)); o.sh.setAttribute('opacity', r2(0.2 * hgt)); }
      // ---------- v7: the target - Hoop Climb's red and white rings on the rim's line, sliding to and fro along the hoop's line; green while a throw now goes in ----------
      // tg.u: how far it is off the hoop's middle (world x; + = right from the first spot); to and fro at a steady speed, TA m each way, TV m/s
      // (faster once the hoop moves, faster again from 50 points); it rides along with the hoop, so a pass is as long whatever the hoop does.
      // tg.stop: a tap stopped it (the time it slides on: the ball in or down); tg.st: when it stopped (Hoop Climb's pop; red, not gold)
      const tg = { u: -0.6, dir: 1, lt: -1, ok: 0, d: 0, tL: -1, stop: 0, st: -9999 }, TA = 0.6, TV = () => ctx.score >= 50 ? 0.8 : M.t1 < Infinity ? 0.7 : 0.6;
      function slideTarget(t) { if (tg.stop > 0) { if (t < tg.stop) { tg.lt = t; return; } tg.stop = 0; }
        const dt = tg.lt < 0 ? 0 : cl((t - tg.lt) / 1000, 0, 0.1); tg.lt = t; tg.u += tg.dir * TV() * dt;
        if (tg.u > TA) { tg.u = 2 * TA - tg.u; tg.dir = -1; } else if (tg.u < -TA) { tg.u = -2 * TA - tg.u; tg.dir = 1; } }
      // the throw a tap would make now (launched THROW ms on): simulated while the target is near the hoop (farther, it can't go in). Green:
      // a swish, or in off the rim right after one (a lucky rim-in a little outside, after red, doesn't flash green for a frame: a tap then still scores)
      function judge(t) { const was = tg.ok; tg.ok = 0; tg.tL = -1; if (!held || thr || mv || wantMove || !ctx.playing) return; tg.d = tg.u; tg.tL = t + THROW; if (Math.abs(tg.d) > 0.5) return;
        const A1 = aimAt(tg.d, tg.tL), S1 = sim(A1.v, A1.ph, tg.tL, true); tg.ok = S1.scored && (S1.swish || was) ? 1 : 0; }
      // drawn once, in target units (its radius 1), as Hoop Climb's: its shadow on the rim's line, the red rings (sliding, and stopped), the green ones (a throw now goes in)
      const tgG = S('g', { visibility: 'hidden' }, tgL); S('ellipse', { cy: 1.3, rx: 0.7, ry: 0.13, fill: '#3d1268', opacity: 0.18 }, tgG);
      const tRed = S('g', {}, tgG), tGreen = S('g', { visibility: 'hidden' }, tgG);
      [[tRed, '#e8332e'], [tGreen, '#2fbf5c']].forEach(([g, red]) => { S('circle', { r: 1, fill: red, stroke: '#3d1268', 'stroke-width': 0.14 }, g); [[0.74, '#ffffff'], [0.48, red], [0.22, '#ffffff'], [0.1, red]].forEach(([q, c]) => S('circle', { r: q, fill: c }, g)); });
      // where it stands: on the rim's line at its x, about half the rim, its middle passing right through the middle of the board's small square (the user, 2026-12-15) (as v6's ring was: Hoop Climb's own size, 1.3 balls, is
      // small from here); dimmed while there's no ball to throw; hidden while you walk
      function drawTarget(t) { if (mv) { YG.set(tgG, 'visibility', 'hidden'); return; }
        const c = P(hx + tg.u, RY, RZ), q = P(hx + tg.u, SQY, BZ), stop = tg.stop > 0, r = RR * c[2] * 0.55 + 2, pop = 1 + 0.4 * Math.max(0, 1 - (t - tg.st) / 160), ready = held && !thr && !wantMove;
        YG.set(tgG, 'visibility', 'visible'); YG.set(tgG, 'opacity', stop || ready ? 1 : 0.45);
        YG.set(tgG, 'transform', 'translate(' + r2(q[0]) + ' ' + r2(q[1]) + ') scale(' + r2(r * pop) + ')');
        YG.set(tRed, 'visibility', stop || !tg.ok ? 'visible' : 'hidden'); YG.set(tGreen, 'visibility', !stop && tg.ok ? 'visible' : 'hidden'); }
      // ---------- throwing ----------
      // a tap: the throw judged this frame (the same launch time, so the same flight: green goes in), else one judged now
      function shoot() { if (!held || thr || mv || wantMove) return;   // (after the 3rd basket at a spot: none till you've walked to the next)
        const d = tg.tL > 0 ? tg.d : tg.u, tL = tg.tL > 0 ? tg.tL : tNow + THROW, A1 = aimAt(d, tL);
        thr = { t0: tNow, tL, k: READY, a: cl(d * 1.5, -1, 1), S: sim(A1.v, A1.ph, tL), from: [held.x, held.y, held.z] }; tg.ok = 0; tg.tL = -1; SFX.whoosh();
        // v8 (2026-12-22, the user: 'once I toss the ball the target stops and I can't shoot more balls, I want it to be possible and for the target
        // to continue moving'): the target keeps sliding (a little pop where you tapped) and the next ball is in your paws right after the throw
        tg.st = tNow; }
      function launch() { const b = held; held = null; b.S = thr.S; b.tl = thr.tL; b.fired = 0; b.fire = fire > 0 ? 1 : 0; b.missed = 0; balls.push(b); lastThrow = { tL: thr.tL, k: thr.k }; thr = null; nextAt = tNow + NEXT; }
      function basket(b) { if (!ctx.playing) { netSw = 1; netAt = tNow; SFX.swish(); return; }   // (2026-12-23: in the air when the last heart went: the card's baskets are counted by then)
        made++; ctx.timer(String(made), 'hoop'); if (++atSpot >= 3) wantMove = true; const sw = b.S.swish; streak++; if (streak >= 3 && !fire) { fire = 1; ctx.toast('On fire!', W / 2, H * 0.34, '#ffb03a', true); SFX.win(); }
        const pts = (sw ? 3 : 2) * (fire ? 2 : 1), c = P(hx, RY, RZ); ctx.add(pts); if (YG.pay) YG.pay.hit(0, c[0], c[1] - 34);   // (2026-12-23, the user: every basket 2 coins, said so; the points only steer the game)
        { const w = YG.combo ? YG.combo.hit(c[0], c[1]) : 0; if (w) { ctx.toast('Combo! +' + w, W * 0.8, H * 0.27, '#ffd84a'); if (streak !== 3) SFX.win(); } }   // (v9: the streak's own coins, Unity's host)
        ctx.burst(c[0], c[1] + 8, 'confetti', 14, { v: 120, life: 0.9 }); netSw = 1; netAt = tNow; cheerT = tNow; SFX.swish(); setTimeout(SFX.score, 80);
        }
      // a miss costs a heart (the user, 2026-12-15: 3 hearts, no clock); the last one ends the game
      function missed() { missT = tNow; if (YG.combo) YG.combo.miss(); if (streak) { streak = 0; if (fire) { fire = 0; ctx.toast('Fire out', W / 2, H * 0.34, '#ffffff'); } }
        if (!ctx.playing) return; const h = Math.max(0, (ctx.heartsLeft == null ? 3 : ctx.heartsLeft) - 1); ctx.hearts(h);
        if (h <= 0) ctx.finish({ sub: made + ' basket' + (made === 1 ? '' : 's'), delay: 900 }); }
      // the hoop starts sliding at 20 points, speeds up at 50 - only once nothing is in the air (a green target stays true)
      function schedule() { const busyTo = Math.max(tNow + THROW + 2400, ...balls.map(b => b.tl + 2400), thr ? thr.tL + 2400 : 0) + 300;   // incl. a throw you may tap now
        if (ctx.score >= 20 && M.t1 === Infinity && !api._still) { M.t1 = busyTo; setTimeout(() => { if (ctx.playing) ctx.toast('The hoop moves! Keep shooting', W / 2, H * 0.34, '#ffe36e'); }, Math.max(0, M.t1 - tNow)); }
        if (ctx.score >= 50 && M.t1 < Infinity && M.t2 === Infinity) M.t2 = Math.max(busyTo, M.t1 + 1500); }
      // ---------- v4: the spots. Every 3 baskets you walk round to the next spot; the camera comes round behind you ----------
      // v5: one camera move, like a film's: the camera's angle and distance go from the spot to the next, eased in and out, over mv.ms (longer
      // for a bigger turn), and the yard is drawn again from the camera every frame (drawCourt), as the hoop, the ball and you are. One drawing:
      // nothing fades or slides. The yard's <svg> has the class yg-cam while it moves (Unity: a picture that changes every frame, drawn whole at
      // half the px each frame), and with YG.camLite (Unity) it's the lighter yard (drawCourt lo) till the camera stops: then the whole one.
      const SPOTS = [[0, D0], [32, D0], [52, D0 - 0.1], [0, D0 + 0.8], [-52, D0 - 0.1], [-32, D0]].map(([a, d]) => [a * Math.PI / 180, d]);
      const moveMs = (a0, a1) => Math.round(700 + 14 * Math.abs(a1 - a0) * 180 / Math.PI);   // 20 deg: ~1 s, 32: ~1.15 s, 52: ~1.43 s
      let spot = 0, atSpot = 0, wantMove = false, mv = null;
      function redraw(lo) { court.innerHTML = ''; drawCourt(court, lo); }
      function startMove(t) { const to = (spot + 1) % SPOTS.length, [a1, d1] = SPOTS[to];
        balls.forEach(b => { b.g.remove(); b.sh.remove(); }); balls = [];
        mv = { t0: t, a0: V.a, d0: V.d, a1, d1, dir: Math.sign(a1 - V.a), ms: moveMs(V.a, a1), lt: 0 }; spot = to; atSpot = 0; wantMove = false; tg.stop = 0;
        court.classList.add('yg-cam');
        ctx.toast('New spot!', W / 2, H * 0.6, '#ffe36e'); }
      function stepMove(t) { if (!mv) return; const u = cl((t - mv.t0) / mv.ms, 0, 1), e = SM(u);
        setView(lerp(mv.a0, mv.a1, e), lerp(mv.d0, mv.d1, e)); lastHx = null;
        if (u >= 1) { mv = null; court.classList.remove('yg-cam'); redraw(false); } else redraw(!!YG.camLite); }
      function goSpot(i) { if (mv) { mv = null; court.classList.remove('yg-cam'); } spot = i % SPOTS.length; atSpot = 0; wantMove = false; const [a, d] = SPOTS[spot]; if (a === V.a && d === V.d && court.firstChild) return;
        setView(a, d); lastHx = null; redraw(false); }
      // ---------- the creature's pose: hold, wind up with the pull, push + jump, follow through, land, reach for the next ball ----------
      function poseMe(t) { let E = { armL: 40, armR: 40, lift: 0, sq: 0, tilt: 0, lean: 0 };
        if (thr) { const u = cl((t - thr.t0) / Math.max(1, thr.tL - thr.t0), 0, 1), k = thr.k, w = { armL: 128 - 34 * k, armR: 128 - 34 * k, lift: -1.6 * k, sq: 0.12 * k };
          E = { armL: lerp(w.armL, 172, eo(u)), armR: lerp(w.armR, 172, eo(u)), lift: lerp(w.lift, 7, eo(u)), sq: lerp(w.sq, -0.1, eo(u)), tilt: thr.a * 6 * (1 - u), lean: 0 }; }
        else if (lastThrow && t - lastThrow.tL < 900) { const tt = t - lastThrow.tL, up = tt < 360 ? 1 : 1 - SM((tt - 360) / 360);
          E.armL = E.armR = lerp(40, 172, up); E.lift = tt < 380 ? 7 + Math.sin(Math.min(1, tt / 380) * Math.PI) * 5 - 7 * SM(tt / 380) : 0; E.sq = tt < 380 ? -0.1 * (1 - tt / 380) : 0.08 * Math.sin(cl((tt - 380) / 260, 0, 1) * Math.PI); }
        if (held && !thr) { const k = mv ? 0 : READY, kk = held.kk = lerp(held.kk || 0, k, 0.2), born = cl((t - held.born) / 260, 0, 1);
          E.armL = lerp(E.armL, 128 - 34 * kk, born); E.armR = lerp(E.armR, 128 - 34 * kk, born); E.sq += 0.12 * kk; E.lift += -1.6 * kk; E.tilt += cl(tg.u * 1.5, -1, 1) * 3 * born; }   // leaning a little after the target
        const tc = t - cheerT; if (tc < 700) { const u = tc / 700, s = Math.sin(u * Math.PI); E.lift += s * 9; E.armL = lerp(E.armL, 150 + 20 * Math.sin(tc / 60), s); E.armR = lerp(E.armR, 150 - 20 * Math.sin(tc / 60), s); E.smile = s; }
        const tm = t - missT; if (tm < 600 && tc > 700) { const s = Math.sin(tm / 600 * Math.PI); E.sq += 0.05 * s; E.armL -= 14 * s; E.armR -= 14 * s; }
        me.pose(E); let yw = 180 - (PH0 + V.a) * 57.3 * 0.8 + Math.sin(t / 900) * 4 + E.tilt * 0.6;
        if (mv) { const u = cl((t - mv.t0) / mv.ms, 0, 1), w = Math.sin(Math.PI * u); yw -= mv.dir * 72 * w; me.walk(t - (mv.lt || t), 0.4 + 0.6 * w, 0); mv.lt = t; }   // walking round to the next spot
        me.yaw(yw); }   // turned a touch towards the hoop
      // (app, 2026-11-18) the held ball: half way between the creature's paws, a touch up (they hold it from below)
      function pawsAt() { const I = me.I, L = I && I.W && I.W.pawL, R = I && I.W && I.W.pawR; if (!L || !R || !isFinite(L[0] + L[1] + R[0] + R[1])) return null; const sz = me.size, sx = me.x - sz / 2 + (L[0] + R[0]) / 200 * sz, sy = me.y - sz * 0.93 + (L[1] + R[1]) / 200 * sz, zc = toC(HOLD[0], HOLD[2])[1], p0 = P0(0, 0, zc), w = fromC((sx - p0[0]) / p0[2], zc);
        return [w[0], (p0[1] - sy) / p0[2] + BR * 0.3, w[1]]; }
      // ---------- input + loop ----------
      const api = {
        start() { ctx.hearts(3); ctx.timer('0', 'hoop'); if (YG.combo) YG.combo.start(ctx, [[3, 2], [6, 4], [10, 8]]); if (YG.pay) YG.pay.start(ctx, [['basket', 'baskets', 2]]); goSpot(0); if (!held) held = mkBall(); balls.forEach(b => { b.g.remove(); b.sh.remove(); }); balls = []; streak = 0; fire = 0; made = 0; M.t1 = M.t2 = Infinity; hx = 0; lastHx = null; thr = null; tg.u = -0.6; tg.dir = 1; tg.lt = -1; tg.ok = 0; tg.tL = -1; tg.stop = 0; tg.st = -9999; },
        down() { if (mv || !ctx.playing) return; shoot(); },   // a tap anywhere throws at the target
        key(k, dn) { if (dn && (k === ' ' || k === 'ArrowUp')) { if (ctx.playing) shoot(); return true; } },
        // for automated tests: throw now; where the target is (world x, off the hoop's middle, green); put it u off the middle; a throw at offset d from now: in? swish?
        _shoot: () => shoot(), _tg: () => ({ x: hx + tg.u, d: tg.u, ok: tg.ok, dir: tg.dir }), _tgAt: u => { tg.u = u; }, _sim: d => { const tL = tNow + THROW, A1 = aimAt(d, tL), S1 = sim(A1.v, A1.ph, tL); return { scored: S1.scored, swish: S1.swish }; },
        _balls: () => balls.map(b => [b.S.scored, b.fired]), _M: M, _still: false, _ready: () => !!held && !thr && !mv && !wantMove,
        timeUp() { ctx.finish({ sub: made + ' basket' + (made === 1 ? '' : 's') }); },
        celebrate(st) { if (st >= 2) cheerT = tNow; },
        destroy() { court.remove(); },
        _spot: () => ({ spot, atSpot, a: V.a, d: V.d, moving: !!mv, ms: mv ? mv.ms : 0 }), _goSpot: i => goSpot(i), _walk: () => { if (!mv) { startMove(tNow); stepMove(tNow); } }, _now: () => tNow,
        update(dt, t) { tNow = t; hx = hxAt(t); schedule();
          if (wantMove && !mv && !thr && ctx.playing && balls.every(b => b.S.scored ? (t - b.tl) / 1000 > b.S.tScore + 0.45 : b.missed)) startMove(t);
          stepMove(t);
          if (!held && !thr && t > nextAt && ctx.playing) { held = mkBall(); held.pop = 0; }
          if (held && held.pop != null) { held.pop = Math.min(1, (t - held.born) / 220); if (held.pop >= 1) held.pop = null; }
          if (thr && t >= thr.tL) launch();
          // the held ball: in the paws over the head; sinks behind the head as you pull; rises to the release point during the throw
          if (held) { if (thr) { const u = cl((t - thr.t0) / Math.max(1, thr.tL - thr.t0), 0, 1), e = ei(u); held.x = lerp(thr.from[0], REL[0], e); held.y = lerp(thr.from[1], REL[1], e); held.z = lerp(thr.from[2], REL[2], e); }
            else { const kk = held.kk || 0, pw = pawsAt(); if (pw) { held.x = pw[0]; held.y = pw[1]; held.z = pw[2]; } else { held.x = HOLD[0]; held.y = HOLD[1] - 0.22 * kk + Math.sin(t / 400) * 0.012 * (1 - kk); held.z = HOLD[2] - 0.05 * kk; } held.fire = fire > 0 ? 1 : 0; } }
          // flying balls: the simulated flight played back; its events (rim clang, board thud, basket, bounces) fire as they come
          for (const b of balls) { const tt = (t - b.tl) / 1000, p = posAt(b.S, tt); b.x = p[0]; b.y = p[1]; b.z = p[2]; b.spin = tt * 9;
            while (b.fired < b.S.ev.length && b.S.ev[b.fired][0] <= tt) { const e = b.S.ev[b.fired++][1];
              if (e === 'rim') { if (t - clangAt > 120) { SFX.clang(); clangAt = t; } } else if (e === 'board' || e === 'ground') SFX.thud(); else if (e === 'basket') basket(b); }
            if (!b.S.scored && !b.missed && (tt >= 2.2 || (b.S.tGround >= 0 && tt >= b.S.tGround))) { b.missed = 1; missed(); }
            const behind = toC(b.x, b.z)[1] > toC(0, RZ)[1] - 0.3 && b.y < RY + 0.9, lay = behind ? slotB : slotH; if (b.g.parentNode !== lay) lay.appendChild(b.g);
            if (b.fire && Math.random() < 0.5 && tt < 1.2) { const s = P(b.x, b.y, b.z); ctx.burst(s[0], s[1], 'spark', 1, { v: 30, life: 0.4, g: -40, col: '#ffb03a' }); } }
          balls = balls.filter(b => { if ((t - b.tl) / 1000 > LIFE) { b.g.remove(); b.sh.remove(); return false; } return true; });
          slideTarget(t); judge(t); drawTarget(t); poseMe(t); drawHoop(t); for (const b of [held, ...balls]) if (b) drawBall(b, t);
        } };
      drawHoop(0); held = mkBall(); return api;
    } });
  }; go();
})();
