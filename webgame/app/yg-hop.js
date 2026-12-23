// Yard Mini Games: HOPSCOTCH (the backyard's Chalk Hopscotch Court). A rhythm game: your creature hops up the court on the beat.
// Press the right move as the ring closes on the next square: Hop (one square), Split (the double squares, two feet) or Leap (jump over the
// square with the stone). Perfect / Good / OK by timing; a wrong move or a missed beat costs a heart (3). Each lap the stone moves on and the beat speeds up.
// v2 (Nov 17, user: 'all the games need to be horizontal not vertical'): land: true - camera YG.cam(2.0, 2.2, 24, 160), the Hop / Split / Leap buttons
//  sit bottom right (40% wide) beside the court.
// v3 (2026-12-15, the user: 'now lets work on hopscotch'; in the app now, webgame/app/yg-hop.js - v2 + the 2026-12-14 sidewalk and 2026-12-15
//  hearts / laps patches folded in): the court leads up to the backyard's fence and trees under the sky (YG.yard hz 150, was grass to the top; the camera pulled back so HOME sits under the fence),
//  your creature 1.25 x bigger. It bounces to the beat between hops and crouches as the press comes; a Hop is a one-footed hop (a leg
//  tucked, arms up, a stretch up, a squash down), a Split lands legs apart with arms out, a Leap is a big tucked jump over the stone (no
//  360 spin from behind); a wrong move is a wobbly stumble. The move to press: a bubble over its head (the move's colour and icon) with a
//  ring closing on it on the beat - the ring on the square stays, smaller - so the creature never hides it. The judgements beside the
//  court, no points shown ('Lap 2!', no '+70'), and no coins pill (noScore, the user: the hearts and the laps only). A lap: a happy jump on HOME facing you, then a quick run back.
(function () {
  const go = () => { const YG = window.YardGames; if (!YG || !YG.add || !YG.cam) return setTimeout(go, 30); const { S, D, cl, lerp, r2, SFX } = YG;
  const ICON = '<svg viewBox="0 0 120 84" aria-hidden="true"><rect width="120" height="84" fill="#9fdc6e"/><path d="M30 84L44 6H76L90 84Z" fill="#d9d4cc"/>' +
    '<g stroke="#fff" stroke-width="1.6"><path d="M50 74H70V84H50Z" fill="#ffd1e8"/><path d="M51 62H69V74H51Z" fill="#fff3a8"/><path d="M52 51H68V62H52Z" fill="#c8f0b6"/><path d="M45 41H60V51H45ZM60 41H75V51H60Z" fill="#cfe6ff"/><path d="M53 32H67V41H53Z" fill="#ffd9b8"/><path d="M47 23H60V32H47ZM60 23H73V32H60Z" fill="#e4d4ff"/><path d="M54 15H66V23H54Z" fill="#ffd1e8"/><path d="M53 15Q60 4 67 15Z" fill="#fff3a8"/></g>' +
    '<ellipse cx="60" cy="57" rx="4" ry="2" fill="#8a8f99"/></svg>';
  const ROWS = [[1], [2], [3], [4, 5], [6], [7, 8], [9], ['HOME']], COL = ['#ffd1e8', '#fff3a8', '#c8f0b6', '#cfe6ff', '#ffd9b8', '#e4d4ff', '#ffd1e8', '#fff3a8'];
  const ACT = { hop: { c: '#ff5cae', t: 'Hop', k: ['ArrowLeft', 'a', 'A'] }, split: { c: '#3d9bff', t: 'Split', k: ['ArrowDown', 's', 'S'] }, leap: { c: '#ffb020', t: 'Leap', k: ['ArrowUp', 'w', 'W', ' '] } };
  YG.add({ id: 'hop', land: true, noScore: true, name: 'Hopscotch', item: 'Hopscotch Court', color: '#ff7fc0', icon: ICON, coinK: 0.08,
    hint: 'Pink = Hop · Blue = Split · Yellow = Leap over the stone',
    how: ['Press the move as the ring closes on the next square.', 'Pink Hop for one square, blue Split for the double squares, yellow Leap over the stone.', 'Keys: ← hop · ↓ split · ↑ leap. 3 hearts: how many laps can you go? The beat speeds up each lap.'],
    make(ctx) {
      const { bg, fg, W, H } = ctx, P = YG.cam(2.0, 2.2, 95, 125), Z0 = 0.35, RL = 0.5, SW = 0.5;
      YG.yard(bg, { hz: 150, bits: false });   // (v3: the camera YG.cam(2, 2.2, 95, 125), was (.., 24, 160): the whole court and HOME under the fence)
      const rowZ = i => Z0 + RL * (i + 0.5), quad = (pts, a, p) => S('path', Object.assign({ d: 'M' + pts.map(q => { const s = P(q[0], 0, q[1]); return r2(s[0]) + ' ' + r2(s[1]); }).join('L') + 'Z' }, a), p || bg);
      // the sidewalk the court is chalked on
      // (2026-12-14, the outdoor look: YARD_SCENERY.md) concrete slabs with beveled joints between curbs outlined dark, speckles
      quad([[-0.95, -0.4], [0.95, -0.4], [0.95, 5.2], [-0.95, 5.2]], { fill: '#e8e1d5' });
      for (let z = -0.4; z < 5.2; z += 0.6) { quad([[-0.86, z + 0.012], [0.86, z + 0.012], [0.86, z + 0.026], [-0.86, z + 0.026]], { fill: '#faf6ef' }); quad([[-0.86, z], [0.86, z], [0.86, z + 0.012], [-0.86, z + 0.012]], { fill: '#9f9483' }); }
      { const rnd = YG.ST.rnd(31); let d = '', e = ''; for (let i = 0; i < 90; i++) { const s = P(-0.84 + rnd() * 1.68, 0, -0.3 + rnd() * 5.4), r = r2((0.6 + rnd() * 0.8) * s[2] / 245.7); if (i % 3) d += YG.ST.C(s[0], s[1], r); else e += YG.ST.C(s[0], s[1], r); } YG.ST.P(bg, d, '#cbc1b0'); YG.ST.P(bg, e, '#fbf8f2'); }
      [-1, 1].forEach(sd => { quad([[sd * 0.86, -0.4], [sd * 0.95, -0.4], [sd * 0.95, 5.2], [sd * 0.86, 5.2]], { fill: '#f8f4ec' }); quad([[sd * 0.855, -0.4], [sd * 0.875, -0.4], [sd * 0.875, 5.2], [sd * 0.855, 5.2]], { fill: '#c3b8a5' }); quad([[sd * 0.945, -0.4], [sd * 0.965, -0.4], [sd * 0.965, 5.2], [sd * 0.945, 5.2]], { fill: '#7d7262' }); });
      const court = S('g', {}, bg), chalk = { fill: 'none', stroke: '#ffffff', 'stroke-width': 2.2, 'stroke-linejoin': 'round', opacity: 0.92 }, cells = [];
      ROWS.forEach((r, i) => { const z0 = Z0 + RL * i, z1 = z0 + RL;
        if (r[0] === 'HOME') { let d = ''; const n = 20; for (let k = 0; k <= n; k++) { const a = Math.PI * k / n, s = P(-Math.cos(a) * SW * 0.9, 0, z0 + Math.sin(a) * RL * 1.3); d += (k ? 'L' : 'M') + r2(s[0]) + ' ' + r2(s[1]); }
          S('path', { d: d + 'Z', fill: COL[i], opacity: 0.75 }, court); S('path', Object.assign({ d: d + 'Z' }, chalk), court); cells.push([{ x: 0, z: z0 + RL * 0.55 }]); }
        else { const xs = r.length === 2 ? [[-SW, 0], [0, SW]] : [[-SW / 2, SW / 2]]; cells.push(xs.map(([a, b]) => { quad([[a, z0], [b, z0], [b, z1], [a, z1]], { fill: COL[i], opacity: 0.75 }, court); quad([[a, z0], [b, z0], [b, z1], [a, z1]], chalk, court); return { x: (a + b) / 2, z: (z0 + z1) / 2 }; })); }
        r.forEach((lb, j) => { const c = cells[i][j] || cells[i][0], s = P(c.x, 0, c.z), k = s[2] / 245.7; S('text', { x: 0, y: 0, transform: 'translate(' + r2(s[0]) + ' ' + r2(s[1] + 6 * k) + ') scale(' + r2(k * 1.1) + ' ' + r2(k * 0.62) + ')', 'text-anchor': 'middle', 'font-family': 'Fredoka, sans-serif', 'font-weight': 700, 'font-size': lb === 'HOME' ? 20 : 30, fill: '#ffffff', opacity: 0.9 }, court).textContent = lb; }); });
      // chalk dust smudges + a chalk piece
      for (let i = 0; i < 8; i++) { const s = P((i % 2 ? 1 : -1) * (0.62 + (i * 0.07) % 0.2), 0, 0.5 + i * 0.55); S('ellipse', { cx: r2(s[0]), cy: r2(s[1]), rx: r2(9 * s[2] / 245.7), ry: r2(3 * s[2] / 245.7), fill: COL[i], opacity: 0.4 }, court); }
      { const s = P(0.7, 0, 0.15); S('rect', { x: r2(s[0] - 9), y: r2(s[1] - 3), width: 18, height: 6, rx: 3, fill: '#ff8fc8', transform: 'rotate(-20 ' + r2(s[0]) + ' ' + r2(s[1]) + ')' }, court); }
      const stoneG = S('g', {}, bg), ringG = S('g', {}, bg), shG = S('g', {}, bg), tipG = S('g', {}, fg), CS = 1.25, JX = W * 0.22, JY = H * 0.6;
      const me = ctx.creature(ctx.playerKey, { yaw: 180 }), meSh = YG.shadow(shG, 0, 0, 30, 0.2);
      // the audience (2026-12-15, the user: 'in each level add an audience, 1 crowd member ... on the sides ... they look at him and when he
      //  succeeds they cheer, when he has a mistake they gulp, and when we fail ... they also start crying'): one more each lap, up to 6
      //  (3 a side: each is a whole rig - the A15), all mounted now (hidden) so one walking in mid-game costs no mount. Each walks in from its
      //  side to its spot on the grass by the court, turns to face your creature and keeps facing it; cheers a good move (a bounce, arms up;
      //  bigger for a lap), gulps at a mistake (surprised), sobs when the last heart goes.
      const ONE = r => r >= 0 && r < 7 && ROWS[r].length === 1;   /* a single square (not HOME, not the start) */
      const FAN = [[-1, 0.9, 1.35], [1, 1.45, 1.4], [-1, 2.7, 2.6], [1, 3.3, 2.75], [-1, 4.3, 1.45], [1, 4.9, 1.55]], fans = [];   /* (side, z, how far out: spread loose by the court, not lined up in pairs - the user, 2026-12-15) */
      { let ks = ctx.opponent(FAN.length); ks = Array.isArray(ks) ? ks : [ks]; FAN.forEach(([sd, z, ox], i) => { const k = ks[i % Math.max(1, ks.length)]; if (!k) return;
          const c = ctx.creature(k, { yaw: sd < 0 ? 62 : -62 }); c.hide(true); fans.push({ c, sd, x: sd * ox, z, x0: sd * (W / 2 / P(0, 0, z)[2] + 0.75), dur: 0, on: 0, t0: 0, yaw: sd < 0 ? 62 : -62, re: null, sh: YG.shadow(shG, -99, -99, 0, 0.18) }); }); }
      const react = (kind, t) => fans.forEach((f, i) => { if (f.on) f.re = { kind, t: t + i * 45 + Math.random() * 60 }; });
      function fansStep(dt, t, pz) { fans.forEach(f => { if (!f.on) return; const u = cl((t - f.t0) / f.dur, 0, 1), x = lerp(f.x0, f.x, 1 - (1 - u) * (1 - u)), g = P(x, 0, f.z);
          let lift = 0, E = {};
          if (u < 1) { f.c.walk(dt, 1, 0); f.yaw = f.sd < 0 ? 62 : -62; }
          else { const a0 = Math.atan2(0 - x, f.z - pz) * 180 / Math.PI, aa = Math.abs(a0), want = f.re && f.re.kind === 'sob' ? Math.sign(a0) * 25 : Math.sign(a0) * (aa < 90 ? aa * 0.72 : 180 - (180 - aa) * 0.72);   /* (crying: they turn to you, their tears showing) */   /* (looks at your creature: a 3/4 front while you're before them, a 3/4 back once you're past - never quite side-on: flat snacks are a stick side-on) */ f.yaw += (((want - f.yaw) % 360 + 540) % 360 - 180) * (1 - Math.pow(0.02, dt));   /* (dt is in seconds: turns most of the way in ~0.6 s) */
            const re = f.re, a = re ? t - re.t : -1;
            if (re && a >= 0) { if (re.kind === 'cheer' || re.kind === 'lap') { const L = re.kind === 'lap' ? 1300 : 600, q = a / L; if (q < 1) E = { lift: (re.kind === 'lap' ? 14 : 8) * Math.abs(Math.sin(q * Math.PI * (re.kind === 'lap' ? 3 : 1))), armL: 120, armR: 120, smile: 1, hap: 1 }; else f.re = null; }
              else if (re.kind === 'gulp') { if (!re.p) { re.p = 1; f.c.play('surprised'); } if (a > 1400) { f.c.play('idle'); f.re = null; } }
              else if (re.kind === 'sob') { if (!re.p) { re.p = 1; f.c.play('sob'); } } } }
          f.c.yaw(((f.yaw % 360) + 360) % 360); f.c.pose(E); f.c.set(g[0], g[1], 1.05 * g[2]); f.c.depth(Math.round(40 - f.z * 6));
          f.sh.setAttribute('cx', r2(g[0])); f.sh.setAttribute('cy', r2(g[1])); f.sh.setAttribute('rx', r2(0.3 * g[2])); f.sh.setAttribute('ry', r2(0.08 * g[2])); }); }
      function fanIn(t) { if (fans.filter(q => q.on).length > lap) return; const f = fans.find(q => !q.on); if (!f) return; f.on = 1; f.t0 = t; f.dur = Math.max(1100, Math.abs(f.x0 - f.x) * 520);   /* (from off the screen's side, at a walk - the user, 2026-12-15) */ f.re = null; f.c.hide(false); f.c.play('idle'); }   /* (one a lap: lap 0 has one) */
      // buttons
      const bar = D('div', { style: 'position:absolute;left:auto;right:2.5%;width:40%;bottom:4%;display:flex;gap:3%;justify-content:center;pointer-events:none;z-index:6;' }, ctx.crl.parentNode.querySelector('.yg-hud')), btn = {}; ctx.hint('');
      Object.keys(ACT).forEach(k => { const b = D('button', { 'aria-label': ACT[k].t, style: 'pointer-events:auto;flex:1;max-width:30%;aspect-ratio:1.65;border:0;border-radius:22%;background:#ffffff;color:' + ACT[k].c + ';font:700 clamp(12px,4.6cqw,20px)/1 Fredoka,sans-serif;box-shadow:0 1.2cqw 0 ' + ACT[k].c + ';cursor:pointer;display:flex;flex-direction:column;align-items:center;justify-content:center;gap:4%;touch-action:none;' }, bar);
        const ic = D('div', { style: 'width:46%;height:46%;' }, b); ic.innerHTML = k === 'hop' ? '<svg viewBox="0 0 24 24"><ellipse cx="12" cy="13" rx="4.5" ry="6.5" fill="currentColor"/><circle cx="9" cy="4.5" r="1.6" fill="currentColor"/><circle cx="12.5" cy="3.6" r="1.6" fill="currentColor"/><circle cx="15.6" cy="4.8" r="1.5" fill="currentColor"/></svg>'
          : k === 'split' ? '<svg viewBox="0 0 24 24"><ellipse cx="6.5" cy="14" rx="3.6" ry="5.6" fill="currentColor"/><ellipse cx="17.5" cy="14" rx="3.6" ry="5.6" fill="currentColor"/><circle cx="5" cy="6.2" r="1.3" fill="currentColor"/><circle cx="8" cy="5.6" r="1.3" fill="currentColor"/><circle cx="16" cy="5.6" r="1.3" fill="currentColor"/><circle cx="19" cy="6.2" r="1.3" fill="currentColor"/></svg>'
          : '<svg viewBox="0 0 24 24"><path d="M3 19Q12 -2 21 19" fill="none" stroke="currentColor" stroke-width="2.6" stroke-linecap="round"/><path d="M17.5 16.5L21 19.5L22 15" fill="none" stroke="currentColor" stroke-width="2.6" stroke-linecap="round" stroke-linejoin="round"/><ellipse cx="12" cy="20" rx="4" ry="2" fill="#8a8f99"/></svg>';
        D('div', {}, b, ACT[k].t); b.addEventListener('pointerdown', e => { e.preventDefault(); e.stopPropagation(); press(k); b.style.transform = 'translateY(3px)'; setTimeout(() => b.style.transform = '', 90); }); btn[k] = b; });
      let leg = 0, lastHop = null, lap = 0, beat = 760, hearts = 3, moves = [], mi = 0, t0 = 0, tNow = 0, cur = { z: 0.2, row: -1 }, hopA = null, phase = 'idle', ph0 = 0, stone = 0, stumbles = 0, perfect = 0;
      const STONES = [6, 4, 2, 1, 0];   // (the first lap's stone near the end: no Leap first; each lap it comes earlier)
      // (2026-12-15, the user: 'start easy and then boost up the difficulty'): slower at first, faster each lap than before, the timing
      //  windows wide at first and tighter each lap: lap 1 a hop every 950 ms (Perfect 110 / Good 200 / late 280), lap 6 every 474 (70 / 140 / 205)
      const WIN = () => ({ pf: Math.max(70, 110 - 8 * lap), gd: Math.max(130, 200 - 12 * lap), late: Math.max(200, 280 - 15 * lap) });
      function plan() { fanIn(tNow); stone = lap < STONES.length ? STONES[lap] : [0, 1, 2, 4][Math.floor(Math.random() * 4)];   /* (past lap 5: an early square at random) */ moves = []; let r = -1; while (r < 7) { let nx = r + 1, a; if (nx === stone) { nx++; a = 'leap'; } else a = ROWS[nx].length === 2 ? 'split' : 'hop'; moves.push({ row: nx, act: a, due: 0, done: 0 }); r = nx; }
        beat = Math.max(420, 950 * Math.pow(0.87, lap)); t0 = tNow + beat * 2; moves.forEach((m, i) => m.due = t0 + beat * i); mi = 0; drawStone(); ctx.hearts(hearts); ctx.timer(String(lap), 'hop'); }
      function drawStone() { stoneG.innerHTML = ''; const c = cells[stone][0], s = P(c.x, 0, c.z), k = s[2] / 245.7; S('ellipse', { cx: r2(s[0]), cy: r2(s[1] + 2 * k), rx: r2(11 * k), ry: r2(4.2 * k), fill: '#6f7480' }, stoneG); S('ellipse', { cx: r2(s[0]), cy: r2(s[1]), rx: r2(10 * k), ry: r2(4.6 * k), fill: '#9aa0ab' }, stoneG); S('ellipse', { cx: r2(s[0] - 3 * k), cy: r2(s[1] - 1.4 * k), rx: r2(4 * k), ry: r2(1.6 * k), fill: '#c9ced6' }, stoneG); }
      function judge(m, act, dt) { m.done = 1; mi++; const ok = act === m.act, a = Math.abs(dt);
        let txt, col, pts = 0; if (!ok) { txt = act ? 'Oops!' : 'Miss!'; col = '#ff7a8a'; if (!window.__ygGod) hearts--; stumbles = 1; SFX.miss(); } else if (a < WIN().pf) { txt = 'Perfect!'; col = '#ffe36e'; pts = 30; perfect++; } else if (a < WIN().gd) { txt = 'Good'; col = '#8fe0ff'; pts = 15; } else { txt = 'OK'; col = '#ffffff'; pts = 5; }
        if (ok) SFX.pop(); react(ok ? 'cheer' : 'gulp', tNow); if (pts) ctx.add(pts); ctx.toast(txt, JX, JY, col); if (ok && YG.pay) YG.pay.hit(0, JX, JY + 24);
        // (2026-12-23, the user: as Hoop Shot) the good hops in a row are a combo with its own counter and coins (YG.combo, yard-host.js); they
        //  were hidden points and an 'x8' after the word
        if (YG.combo) { if (ok) { const w = YG.combo.hit(JX, JY); if (w) { ctx.toast('Combo! +' + w, W * 0.8, H * 0.27, '#ffd84a'); SFX.win(); } } else YG.combo.miss(); }
        ctx.hearts(Math.max(0, hearts));
        // the hop itself
        hopA = { from: cur.z, to: cells[m.row][0].z, row: m.row, fromRow: cur.row, act: m.act, t0: tNow, dur: Math.min(420, beat * 0.7) * (m.act === 'leap' ? 1.2 : 1), bad: !ok }; cur.row = m.row;
        if (hearts <= 0) { phase = 'over'; ph0 = tNow; } }
      function press(k) { if (!ctx.playing || phase !== 'run') return; const m = moves[mi]; if (!m) return; const dt = tNow - m.due; if (dt < -WIN().late) { SFX.tap(); return; } judge(m, k, dt); }
      const api = {
        start() { api._sad = api._sob = api._fin = 0; leg = Math.random() < 0.5 ? 1 : 0; fans.forEach(f => { f.on = 0; f.re = null; f.c.hide(true); f.sh.setAttribute('cx', -99); }); lap = 0; hearts = 3; perfect = 0; if (YG.combo) YG.combo.start(ctx, [[5, 4], [10, 6], [15, 8]]); if (YG.pay) YG.pay.start(ctx, [['good hop', 'good hops', 2], ['lap', 'laps', 4]]); cur = { z: 0.2, row: -1 }; hopA = null; phase = 'run'; plan(); me.yaw(180); },
        key(k, dn) { if (!dn) return; for (const a in ACT) if (ACT[a].k.includes(k)) { press(a); return true; } },
        down() {}, _press: press, _state: () => ({ lap, hearts, mi, phase, due: moves[mi] && Math.round(moves[mi].due - tNow), act: moves[mi] && moves[mi].act, fy: fans.filter(f => f.on).map(f => Math.round(f.yaw)) }),
        celebrate(st) { me.yaw(0); me.play(st >= 2 ? 'happy' : 'idle'); },
        update(dt, t) { tNow = t;
          if (phase === 'run') { const m = moves[mi]; if (m && t > m.due + WIN().late) judge(m, null, 999);
            // a metronome tick on each beat
            const bi = Math.floor((t - t0) / beat); if (bi !== api._bi && bi >= -2) { api._bi = bi; if (bi < 0) SFX.tick(); }
            if (mi >= moves.length && !hopA) { phase = 'lap'; ph0 = t; lap++; if (Math.random() < 0.5) leg ^= 1; react('lap', t); ctx.timer(String(lap), 'hop'); ctx.add(50 + lap * 10); ctx.toast('Lap ' + lap + '!', W / 2, H * 0.36, '#ffe36e', true); if (YG.pay) YG.pay.hit(1, W / 2, H * 0.36 + 40); SFX.score(); me.yaw(0); me.play('happy'); } }
          if (phase === 'lap') { const u = (t - ph0) / 1000; if (u > 1.2 && u < 1.95) { cur.z = lerp(cells[7][0].z, 0.2, YG.SM((u - 1.2) / 0.75)); me.yaw(0); me.walk(dt * 1.8, 1, 0); } if (u >= 1.95) { me.yaw(180); me.play('idle'); cur.z = 0.2; cur.row = -1; phase = 'run'; plan(); ctx.toast(lap < 6 ? 'Faster!' : 'Keep going!', W / 2, H * 0.45, '#ffffff');   /* (endless till the 3 hearts are gone: the user, 2026-12-15; was 6 laps and Champion!) */ } }
          // (game over: your creature turns to you and cries, the audience sobs, then the card - the user, 2026-12-15)
          if (phase === 'over' && hearts <= 0) { const a = t - ph0;
            if (a > 300 && !api._sad) { api._sad = 1; me.pose({}); me.yaw(0); me.play('cry'); }
            if (a > 900 && !api._sob) { api._sob = 1; react('sob', t); }
            if (a > 2600 && !api._fin) { api._fin = 1; ctx.finish({ sub: lap + ' lap' + (lap === 1 ? '' : 's') + ' · ' + perfect + ' perfect', delay: 200, title: lap >= 6 ? 'Amazing!' : lap >= 3 ? 'Great job!' : lap >= 1 ? 'Nice!' : 'Good try!' });   /* (no stars on the card: the user, 2026-12-15; the title goes by the laps) */ } }
          // creature: where it stands, the hop (a crouch before, a stretch up, a squash down), its bounce to the beat between hops
          let z = cur.z, lift = 0, E = {};
          if (hopA) { const u = cl((t - hopA.t0) / hopA.dur, 0, 1), su = Math.sin(u * Math.PI), land = u > 0.86 ? (u - 0.86) / 0.14 : 0; z = lerp(hopA.from, hopA.to, YG.SM(u));
            const hh = hopA.act === 'leap' ? 0.5 : hopA.act === 'split' ? 0.3 : 0.26; lift = su * hh; const sq = -0.1 * su + 0.14 * land;
            // one leg (the user, 2026-12-15: 'hop on 1 leg when he is not on the 2 squares'): the tucked leg stays up from a single
            //  square and is up again before landing on one; both feet only on the split squares (and HOME, and the start)
            const UP = leg ? 'footL' : 'footR', DN = leg ? 'footR' : 'footL', SD = leg ? -1 : 1;   /* (the hopping leg: it may change each lap, if it wants - the user, 2026-12-15) */
            const fO = ONE(hopA.fromRow), tO = ONE(hopA.row), ft = fO && tO ? 1 : fO ? 1 - cl((u - 0.55) / 0.35, 0, 1) : tO ? cl((u - 0.15) / 0.35, 0, 1) : su, FT = 22 * ft;
            E = hopA.act === 'split' ? { armL: 40 + 70 * su, armR: 40 + 70 * su, sit: 0.75 * cl((u - 0.45) / 0.4, 0, 1), footL: 3 * su, footR: 3 * su, sq }
              : hopA.act === 'leap' ? { armL: 40 + 110 * su, armR: 40 + 110 * su, [DN]: 9 * su * (1 - land), [UP]: Math.max(9 * su, FT), lean: 10 * su, sq: -0.12 * su + 0.16 * land }
              : { armL: 40 + 65 * su, armR: 40 + 45 * su, [UP]: Math.max(FT, 4 * su), [DN]: 2.5 * su, lean: 6 * su, tilt: -6 * SD * ft, sq };
            if (hopA.bad) Object.assign(E, { tilt: Math.sin(u * 18) * 9 * (1 - u * 0.4), armL: 130 * su + 20, armR: 25, teary: 1, open: 1 });
            if (u >= 1) { cur.z = hopA.to; hopA.landT = t; lastHop = hopA; hopA = null; } }
          else if (phase === 'run') { const m = moves[mi], pre = m ? cl(1 - (m.due - t) / beat, 0, 1) : 0, bb = ((t - t0) / beat % 1 + 1) % 1, lt = lastHop ? t - lastHop.landT : 999, ls = lt < 170 ? 1 - lt / 170 : 0;
            E = { sq: 0.02 + 0.08 * pre * pre + 0.12 * ls, lift: 2.5 * Math.abs(Math.sin(bb * Math.PI)) * (1 - pre), armL: 20 + 30 * pre + 10 * Math.sin(bb * Math.PI * 2), armR: 20 + 30 * pre - 10 * Math.sin(bb * Math.PI * 2), htilt: 4 * Math.sin(bb * Math.PI * 2) };
            if (lastHop && lastHop.act === 'split' && lt < 260) E.sit = 0.75 * (1 - lt / 260);
            if (ONE(cur.row)) Object.assign(E, { [leg ? 'footL' : 'footR']: 22, armL: E.armL + 25, armR: E.armR + 25, tilt: -6 * (leg ? -1 : 1) + 2.5 * Math.sin(t / 260) });   /* (on a single square: on one leg, arms out for balance, a little wobble) */ }
          if (phase === 'run' || phase === 'lap') me.pose(E);
          if (phase === 'lap' && (t - ph0) < 1200) { const j = (t - ph0) / 1000; me.pose({ lift: 14 * Math.abs(Math.sin(j * Math.PI * 2.5)), armL: 120, armR: 120, smile: 1, hap: 1 }); }
          const s = P(0, lift, z), g = P(0, 0, z); me.set(s[0], s[1], CS * s[2]); me.depth(Math.round(40 - z * 6)); fansStep(dt, t, z); meSh.setAttribute('cx', r2(g[0])); meSh.setAttribute('cy', r2(g[1])); meSh.setAttribute('rx', r2(0.34 * g[2] * (1 - lift))); meSh.setAttribute('ry', r2(0.09 * g[2] * (1 - lift)));
          // ring on the next landing square(s), closing on the beat
          ringG.innerHTML = ''; tipG.innerHTML = ''; const m = phase === 'run' && moves[mi];
          if (m) { const u = cl(1 - (m.due - t) / beat, 0, 1.2), A = ACT[m.act], rad = lerp(0.62, 0.27, Math.min(1, u)), cs = cells[m.row];
            cs.forEach(c => { let d = ''; for (let i = 0; i <= 28; i++) { const a = i / 28 * Math.PI * 2, q = P(c.x + Math.cos(a) * rad * (cs.length === 2 ? 0.55 : 1), 0, c.z + Math.sin(a) * rad * 0.8); d += (i ? 'L' : 'M') + r2(q[0]) + ' ' + r2(q[1]); }
              S('path', { d: d + 'Z', fill: A.c, 'fill-opacity': 0.15 + 0.25 * u, stroke: A.c, 'stroke-width': 2.4, opacity: cl(u * 2, 0, 1) }, ringG); });
            // the bubble over its head: the move (its colour, its icon, its name) and a ring closing on it - press as they meet
            const hx = s[0], hy = s[1] - CS * s[2] * 0.95 - 26, op = cl(u * 2.5, 0, 1), tip = S('g', { transform: 'translate(' + r2(hx) + ' ' + r2(hy) + ')', opacity: r2(op) }, tipG);
            S('circle', { r: r2(lerp(44, 19, Math.min(1, u))), fill: 'none', stroke: A.c, 'stroke-width': r2(lerp(2, 4, Math.min(1, u))), opacity: 0.9 }, tip);
            S('path', { d: 'M-6 16L0 24L6 16Z', fill: '#ffffff' }, tip); S('circle', { r: 18, fill: '#ffffff', stroke: A.c, 'stroke-width': 3 }, tip);
            S('text', { y: 5, 'text-anchor': 'middle', 'font-family': 'Fredoka, sans-serif', 'font-weight': 700, 'font-size': 11.5, fill: A.c }, tip).textContent = A.t;
            Object.keys(btn).forEach(k => { btn[k].style.background = k === m.act && u > 0.5 ? A.c + '22' : '#ffffff'; }); }
        } };
      plan(); return api;
    } });
  }; go();
})();
