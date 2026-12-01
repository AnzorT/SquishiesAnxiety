// Shh! Sleepover: how the squishies move (included inside view.js). Drawing only: the rules never read any of this, and a
// dive's progress is the rules' own cover (q.c), so what you see is exactly what Mama would see.
//   fight: a director picks who attacks whom; every attack has a wind-up, a strike, a hit (with a short hit-stop) and a reaction
//   dive:  each squishy has its own way into bed, in its own time
const RKV = window.RiveRig.kv, K = (L, t) => RKV(L, t);
var SPR = (k, d, x) => ({ x: x || 0, v: 0, step(to, dt) { const n = Math.max(1, Math.ceil(dt / 0.006)), h = dt / n; for (let i = 0; i < n; i++) { this.v += ((to - this.x) * k - this.v * d) * h; this.x += this.v * h; } return this.x; } });

// f: where it fights [x, floor y, size]; b: its place in bed; paw: its paws on the quilt's edge; st: how it dives; mv: its attacks
const CAST = {
  duchess: { f: [482, 342, 142], b: [478, 380, 142], slot: 0, pc: 2, paw: ['#f3effa', '#6f6790'], st: 'twirl', mv: { swing: 4, toss: 3 } },
  nibbles: { f: [562, 436, 136], b: [560, 388, 130], slot: 1, pc: 1, paw: ['#f9bfca', '#8a4a5a'], st: 'scurry', mv: { whirl: 3, swing: 3 } },
  mittens: { f: [642, 356, 154], b: [642, 380, 142], slot: 2, pc: 0, paw: ['#f4b878', '#7a4a1c'], st: 'dive', mv: { slam: 4, swing: 2, toss: 1 } },
  biscuit: { f: [724, 432, 146], b: [722, 380, 138], slot: 3, pc: 3, paw: ['#e9b878', '#7a4a1c'], st: 'flop', mv: { swing: 4, toss: 2 } },
  bao: { f: [822, 382, 132], b: [802, 356, 128], slot: 4, pc: 4, paw: ['#fdf6ea', '#7d6a52'], st: 'roll', mv: { bump: 5 } },
};
const CR = {};
const shad = svg('', 4); // the shadows on the mattress
for (const key in CAST) {
  const c = CR[key] = Object.assign({ key, c: 1, on: false, side: 1, dir: 1, ch: {}, hop: Math.random(), wait: Math.random(), px: SPR(170, 17), py: SPR(260, 18), pr: SPR(190, 14), ps: SPR(300, 15), bend: SPR(150, 9), spd: 1, stop: 0, pa: 1 }, CAST[key]);
  c.el = $('div', 'cr', CAM); c.el.innerHTML = '<div></div>';
  const [p0, p1] = PC[c.pc]; c.pg = document.createElementNS(NS, 'g'); c.pg.setAttribute('data-lt', '1'); c.pg.innerHTML = `<path stroke="${BR}" stroke-width="1.9" stroke-linejoin="round" fill="${p0}"/><path fill="${p1}" opacity=".95"/><path fill="none" stroke="${p1}" stroke-width="2.4" stroke-linecap="round"/><path fill="none" stroke="${p1}" stroke-width="2.4" stroke-linecap="round"/><path fill="none" stroke="#fff" stroke-width="2" stroke-linecap="round" opacity=".9"/>`; c.pg.style.display = 'none';
  c.pp = [...c.pg.children]; c.rig = window.RiveRig.mount(c.el.lastChild, key, { fidgets: false, look: 3 }); c.I = c.rig._I;
  c.sh = document.createElementNS(NS, 'ellipse'); c.sh.setAttribute('fill', '#4a2a7a'); shad.appendChild(c.sh);
}
const onList = () => Object.values(CR).filter(c => c.on);

// ---- the pillow: held at its end, floppy (it bends against the way it's swung) ------------------------------------------
const PL = 43, PW = 27;
function pillow(c, x, y, ang, sx, sy) {
  const b = c.bend.x, w = PW / 2, f = n => n.toFixed(1), X = (u, side) => side * w * (0.86 + 0.2 * Math.sin(Math.PI * u)) + b * u * u, Y = u => 4 - PL * u + Math.abs(b) * 0.25 * u * u;
  const tipL = [X(1, -0.98), Y(1) + b * 0.16], tipR = [X(1, 0.98), Y(1) - b * 0.16];
  c.pp[0].setAttribute('d', `M${f(X(0, -0.96))} ${f(Y(0))} C${f(X(0.35, -1.22))} ${f(Y(0.35))} ${f(X(0.7, -1.22))} ${f(Y(0.7))} ${f(tipL[0] - 1)} ${f(tipL[1])} Q${f(b + 0)} ${f(Y(1) - 4.5)} ${f(tipR[0] + 1)} ${f(tipR[1])} C${f(X(0.7, 1.22))} ${f(Y(0.7))} ${f(X(0.35, 1.22))} ${f(Y(0.35))} ${f(X(0, 0.96))} ${f(Y(0))} Q0 ${f(Y(0) + 4)} ${f(X(0, -0.96))} ${f(Y(0))}Z`);
  c.pp[1].setAttribute('d', `M${f(X(0.04, 0.2))} ${f(Y(0.02))} Q${f(X(0.5, 0.62))} ${f(Y(0.5))} ${f(X(0.96, 0.34))} ${f(Y(0.95))} L${f(tipR[0] - 2)} ${f(tipR[1] + 3)} Q${f(X(0.5, 1.16))} ${f(Y(0.5))} ${f(X(0.04, 0.82))} ${f(Y(0.03))}Z`);
  c.pp[2].setAttribute('d', `M${f(X(0.16, -0.86))} ${f(Y(0.16))} Q${f(X(0.18, 0))} ${f(Y(0.16) + 3)} ${f(X(0.16, 0.86))} ${f(Y(0.16))}`);
  c.pp[3].setAttribute('d', `M${f(X(0.84, -0.86))} ${f(Y(0.84))} Q${f(X(0.82, 0))} ${f(Y(0.84) - 3)} ${f(X(0.84, 0.86))} ${f(Y(0.84))}`);
  c.pp[4].setAttribute('d', `M${f(X(0.4, -0.66))} ${f(Y(0.4))} Q${f(X(0.62, -0.78))} ${f(Y(0.62))} ${f(X(0.84, -0.62))} ${f(Y(0.84))}`);
  c.pg.setAttribute('transform', `translate(${f(x)} ${f(y)}) rotate(${f(ang)}) scale(${sx.toFixed(3)} ${sy.toFixed(3)})`);
}
// pillows in the air (thrown, or dropped on the way to bed)
const PRJ = []; const prjG = svg('', 14), prjB = svg('', 4);
function throwPillow(c, x, y, o) { const g = document.createElementNS(NS, 'g'); g.innerHTML = `<g>${pil(0, 0, PL * c.f[2] * 0.0096, PW * c.f[2] * 0.0104, 90, ...PC[c.pc])}</g>`; (o.to ? prjG : prjB).appendChild(g); PRJ.push(Object.assign({ g, x, y, r: 0, t: 0 }, o)); }
function stepPillows(dt) {
  for (let i = PRJ.length - 1; i >= 0; i--) {
    const p = PRJ[i]; p.t += dt; let x, y, a = 1, s = 1;
    if (p.to) { const u = Math.min(1, p.t / p.dur); x = lerp(p.x, p.to[0], u); y = lerp(p.y, p.to[1], u) - Math.sin(Math.PI * u) * p.h; p.r += p.w * dt; s = 1 + 0.12 * Math.sin(Math.PI * u); if (u >= 1) { if (p.hit) p.hit(x, y); p.x = x; p.y = y; p.vx = -p.dx * 190; p.vy = -150; p.to = null; p.t = 0; p.fade = 0.24; p.w *= 0.6; } }
    else { p.vy += 900 * dt; p.x += p.vx * dt; p.y += p.vy * dt; p.r += p.w * dt * 0.5; x = p.x; y = p.y; a = 1 - Math.max(0, (p.t - p.fade * 0.4) / (p.fade * 0.6)); }
    if (a <= 0) { p.g.remove(); PRJ.splice(i, 1); continue; }
    p.g.setAttribute('transform', `translate(${x.toFixed(1)} ${y.toFixed(1)}) rotate(${p.r.toFixed(1)}) scale(${s.toFixed(3)})`); p.g.style.opacity = a.toFixed(2);
  }
}
// the swoosh behind a swung pillow
const TR = [];
function swoosh(x, y, x0, y0, id) { TR.push({ x, y, x0, y0, t: 0, id }); }
swoosh.id = 0;
function drawSwoosh(ctx, dt) {
  for (let i = TR.length - 1; i >= 0; i--) { TR[i].t += dt; if (TR[i].t > 0.13) TR.splice(i, 1); }
  ctx.save(); ctx.fillStyle = '#fff';
  const lastOf = {}; for (let i = 0; i < TR.length; i++) { const b = TR[i], a = lastOf[b.id]; lastOf[b.id] = b; if (!a) continue; ctx.globalAlpha = 0.5 * (1 - b.t / 0.13); ctx.beginPath(); ctx.moveTo(a.x, a.y); ctx.lineTo(b.x, b.y); ctx.lineTo(b.x0, b.y0); ctx.lineTo(a.x0, a.y0); ctx.fill(); }
  ctx.restore();
}

// ---- the attacks: u = 0 … 1 through the move, d = which way. Each returns where it is and how the rig is posed ---------------
const base = c => ({ low: c && c.key === 'bao' ? 11 : 0, dx: 0, up: 0, rot: 0, sq: 0, e: { smile: 1, open: 0.35, blush: 0.5 }, g: null, rate: 20 });
const HUG = [6, 1, -6, 1], COCK = [-3, -14, -18, -10], STRIKE = [18, -8, 7, -12], TIGHT = [9, -11, -9, -11], OVER = [2, -23, -2, -23];
const mixA = (A, B, k) => A.map((v, i) => v + (B[i] - v) * k);
// where the hands are: [[u, pose, ease], ...]
const paws = (P, d, u, L) => { let A = L[0][1]; for (let i = 1; i < L.length; i++) { if (u >= L[i][0]) { A = L[i][1]; continue; } const t0 = L[i - 1][0], k = K([[0, 0], [1, 1, L[i][2] || 'io']], clamp((u - t0) / (L[i][0] - t0), 0, 1)); A = mixA(L[i - 1][1], L[i][1], k); break; }
  if (d > 0) { P.e.hLx = A[0]; P.e.hLy = A[1]; P.e.hRx = A[2]; P.e.hRy = A[3]; } else { P.e.hLx = -A[2]; P.e.hLy = A[3]; P.e.hRx = -A[0]; P.e.hRy = A[1]; } P.e.hLz = P.e.hRz = 14; if (P.low) { P.e.hLx = 3.5 + P.e.hLx * 0.25; P.e.hRx = -3.5 + P.e.hRx * 0.25; P.e.hLy = P.low + P.e.hLy * 0.25; P.e.hRy = P.low + P.e.hRy * 0.25; } };
// the pillow in those hands: ang (0 up, 90 to the right), bat 0: hugged across the front, 1: held by its end
const grip = (P, ang, bat) => { P.g = { ang, bat }; };
const MOVES = {
  // an overhand swing, with a hop into it
  swing: { dur: 0.9, hits: [0.5], pose(c, u, d) {
    const P = base(c);
    P.dx = d * K([[0, 0], [0.3, -13, 'io'], [0.5, c.reach, 'i'], [0.64, c.reach * 0.9], [1, 0, 'io']], u); P.up = K([[0, 0], [0.28, 0], [0.42, 26, 'o'], [0.53, 2, 'i'], [0.7, 0], [0.84, 10, 'o'], [1, 0, 'i']], u);
    P.rot = d * K([[0, 0], [0.3, -13, 'io'], [0.5, 17, 'i'], [0.62, 12, 'o'], [0.86, -3, 'io'], [1, 0, 'io']], u); P.sq = K([[0, 0], [0.22, 0.17, 'io'], [0.42, -0.16, 'o'], [0.54, 0.15, 'i'], [0.7, -0.06, 'io'], [0.84, -0.06], [1, 0.05]], u);
    P.e.turn = d * K([[0, 0], [0.28, -0.38, 'io'], [0.5, 0.46, 'i'], [0.72, 0.38], [1, 0, 'io']], u); P.e.lean = -d * K([[0, 0], [0.3, 5, 'io'], [0.5, -6, 'i'], [1, 0, 'io']], u); P.e.htilt = -P.e.lean;
    P.e.open = u < 0.34 ? 0.15 : u < 0.6 ? 1 : 0.8; P.e.hap = u > 0.54 ? 1 : 0; P.e.lx = d * (u < 0.5 ? 0.9 : 0); P.e.footL = 5 * Math.sin(Math.PI * clamp((u - 0.3) / 0.24, 0, 1)); P.e.footR = -P.e.footL * 0.6; P.e.earL = P.e.earR = K([[0, 0], [0.3, -10], [0.44, 14, 'o'], [0.56, -16, 'i'], [0.8, 4], [1, 0]], u);
    paws(P, d, u, [[0, HUG], [0.28, COCK], [0.37, COCK], [0.5, STRIKE, 'i'], [0.74, STRIKE], [1, HUG]]);
    grip(P, d * K([[0, -86], [0.28, -64, 'io'], [0.37, -70], [0.44, -6, 'i'], [0.5, 84], [0.57, 108, 'o'], [0.74, 88, 'io'], [1, 86]], u), K([[0, 0], [0.24, 1, 'io'], [0.76, 1], [1, 0, 'io']], u));
    P.rate = u > 0.3 && u < 0.56 ? 60 : 20; P.trail = u > 0.38 && u < 0.55; return P; } },
  // Mittens: a big jump off the mattress, and down on somebody
  slam: { dur: 1.2, hits: [0.66], pose(c, u, d) {
    const P = base(c);
    P.dx = d * K([[0, 0], [0.2, -4], [0.66, c.reach * 1.1, 'io'], [0.74, c.reach * 1.1], [1, 0, 'io']], u); P.up = K([[0, 0], [0.2, 0], [0.44, 92, 'o'], [0.52, 92], [0.66, 4, 'i'], [0.74, 0], [0.86, 20, 'o'], [1, 0, 'i']], u);
    P.rot = d * K([[0, 0], [0.2, -4], [0.42, -18, 'o'], [0.54, -12], [0.66, 18, 'i'], [0.78, 6, 'o'], [1, 0, 'io']], u); P.sq = K([[0, 0], [0.18, 0.3, 'io'], [0.3, -0.24, 'o'], [0.5, -0.08], [0.62, -0.18, 'i'], [0.68, 0.32, 'o'], [0.8, -0.08, 'io'], [1, 0]], u);
    P.e.open = u < 0.2 ? 0.1 : 1; P.e.hap = u > 0.22 ? 1 : 0; P.e.footL = K([[0, 0], [0.24, 0], [0.4, 8, 'o'], [0.62, 4], [0.68, 0]], u); P.e.footR = -P.e.footL * 0.7; P.e.earL = P.e.earR = K([[0, 0], [0.18, -14], [0.32, -10], [0.6, 18, 'i'], [0.68, -20, 'o'], [1, 0]], u); P.e.turn = d * K([[0, 0], [0.4, -0.3], [0.54, -0.3], [0.66, 0.42], [1, 0]], u); P.e.ly = u > 0.3 && u < 0.66 ? 0.6 : 0;
    paws(P, d, u, [[0, HUG], [0.2, TIGHT], [0.38, COCK, 'o'], [0.56, COCK], [0.66, STRIKE, 'i'], [0.82, STRIKE], [1, HUG]]);
    grip(P, d * K([[0, -86], [0.2, -86], [0.38, -40, 'o'], [0.54, -56], [0.61, 0, 'i'], [0.66, 92], [0.72, 116, 'o'], [0.84, 90], [1, 86, 'io']], u), K([[0, 0], [0.2, 0], [0.34, 1, 'io'], [0.84, 1], [1, 0, 'io']], u));
    P.rate = u > 0.5 && u < 0.7 ? 60 : 22; P.trail = u > 0.55 && u < 0.69; P.bed = u > 0.64 && u < 0.7 ? 1 : 0; return P; } },
  // a throw: the pillow flies across the bed, then a new one comes up from under the covers
  toss: { dur: 1.0, hits: [], rel: 0.46, pose(c, u, d) {
    const P = base(c);
    P.dx = d * K([[0, 0], [0.32, -14, 'io'], [0.46, 12, 'i'], [1, 0, 'io']], u); P.up = K([[0, 0], [0.34, 0], [0.46, 12, 'o'], [0.58, 0, 'i']], u); P.rot = d * K([[0, 0], [0.32, -16, 'io'], [0.46, 16, 'i'], [0.64, 8], [1, 0, 'io']], u); P.sq = K([[0, 0], [0.3, 0.14], [0.46, -0.14, 'o'], [0.6, 0.1], [0.76, 0.16, 'io'], [0.9, -0.08, 'o'], [1, 0]], u);
    P.e.turn = d * K([[0, 0], [0.32, -0.42, 'io'], [0.46, 0.5, 'i'], [0.7, 0.4], [1, 0, 'io']], u); P.e.lean = -d * K([[0, 0], [0.32, 7], [0.46, -7, 'i'], [1, 0]], u); P.e.lx = d; P.e.open = u < 0.4 ? 0.1 : 0.9; P.e.hap = u > 0.6 ? 1 : 0; P.e.winkL = d > 0 && u < 0.4 ? 1 : 0; P.e.winkR = d < 0 && u < 0.4 ? 1 : 0; P.e.pitch = -0.5 * Math.sin(Math.PI * clamp((u - 0.62) / 0.26, 0, 1));
    paws(P, d, u, [[0, HUG], [0.32, COCK], [0.46, STRIKE, 'i'], [0.62, STRIKE], [0.78, [6, 8, -6, 8]], [1, HUG]]);
    if (u < 0.46) grip(P, d * K([[0, -86], [0.32, -72, 'io'], [0.46, 50, 'i']], u), K([[0, 0], [0.26, 1, 'io']], u)); else grip(P, d * 86, 0);
    c.pa = u < 0.46 ? 1 : u < 0.76 ? 0 : sm(0.76, 0.9, u); P.rate = u > 0.3 && u < 0.5 ? 60 : 20; P.trail = u > 0.38 && u < 0.46; return P; } },
  // Nibbles: round and round, pillow out in front
  whirl: { dur: 1.15, hits: [0.36, 0.62], pose(c, u, d) {
    const P = base(c), a = K([[0, 0], [0.18, -20, 'io'], [0.82, 720, 'io'], [1, 720]], u), k = sm(0.1, 0.24, u) * (1 - sm(0.84, 0.95, u));
    P.e.spin = a * d; P.up = 8 * Math.abs(Math.sin(u * 14)) * sm(0.15, 0.25, u) * (1 - sm(0.75, 0.85, u)); P.sq = K([[0, 0], [0.16, 0.2], [0.26, -0.1], [0.8, -0.08], [0.88, 0.14], [1, 0]], u); P.rot = 6 * Math.sin(u * 22) * sm(0.2, 0.3, u) * (1 - sm(0.8, 1, u)); P.dx = d * 22 * Math.sin(Math.PI * clamp((u - 0.15) / 0.7, 0, 1));
    P.e.open = 1; P.e.hap = u < 0.86 ? 1 : 0; P.e.sqz = u > 0.86 ? 1 - sm(0.94, 1, u) : 0; P.e.earL = P.e.earR = 12 * k;
    // its front swings from us to the side to away: the pillow points out of it, short when it points at us
    paws(P, 1, u, [[0, HUG], [0.2, TIGHT], [0.84, TIGHT], [1, HUG]]); grip(P, c.side * 88, 0); P.spinning = 1; P.rate = 40; P.trail = k > 0.8; return P; } },
  // Bao has no reach: he bounces into people behind his pillow
  bump: { dur: 0.95, hits: [0.48], pose(c, u, d) {
    const P = base(c); P.dx = d * K([[0, 0], [0.26, -18, 'io'], [0.48, c.reach * 1.35, 'i'], [0.56, c.reach * 1.1], [0.8, 4, 'o'], [1, 0]], u); P.up = K([[0, 0], [0.26, 0], [0.4, 34, 'o'], [0.5, 12, 'i'], [0.62, 26, 'o'], [0.8, 0, 'i'], [0.88, 7, 'o'], [1, 0, 'i']], u); P.sq = K([[0, 0], [0.24, 0.3, 'io'], [0.36, -0.2, 'o'], [0.49, 0.28, 'i'], [0.62, -0.16, 'o'], [0.81, 0.24, 'i'], [0.92, -0.08], [1, 0]], u); P.rot = d * K([[0, 0], [0.26, -12], [0.46, 20, 'i'], [0.62, -14, 'o'], [0.84, 4], [1, 0]], u);
    P.e.turn = d * K([[0, 0], [0.4, 0.4, 'io'], [0.6, 0.3], [1, 0]], u); P.e.open = u < 0.3 ? 0 : 0.9; P.e.hap = u > 0.3 ? 1 : 0; paws(P, d, u, [[0, HUG], [0.26, TIGHT], [0.48, [12, -6, 4, -6], 'i'], [0.7, TIGHT], [1, HUG]]); grip(P, d * K([[0, 86], [0.3, 70], [0.48, 40, 'i'], [0.7, 80], [1, 86]], u), 0); P.rate = 30; return P; } },
  // what happens to the one who's hit
  stagger: { dur: 0.62, react: 1, pose(c, u, d) { const P = base(c), k = 1 - u; P.dx = d * K([[0, 0], [0.18, 26, 'o'], [0.5, 18], [1, 0, 'io']], u); P.rot = d * K([[0, 0], [0.14, 24, 'o'], [0.36, -10, 'io'], [0.56, 7, 'io'], [1, 0, 'io']], u); P.up = K([[0, 0], [0.14, 12, 'o'], [0.34, 0, 'i']], u); P.sq = K([[0, 0.2], [0.12, 0.2], [0.26, -0.12, 'o'], [0.44, 0.1, 'io'], [0.66, -0.04], [1, 0]], u); P.e.sqz = u < 0.46 ? 1 : 0; P.e.open = u < 0.46 ? 0.75 : 0.8; P.e.mw = -0.2 * k; P.e.hap = u > 0.5 ? 1 : 0; P.e.earL = P.e.earR = -18 * k * Math.cos(u * 14); P.e.turn = d * 0.25 * k; paws(P, d, u, [[0, TIGHT], [0.4, TIGHT], [1, HUG]]); grip(P, c.side * (86 + 22 * Math.sin(u * 16) * k), 0); P.rate = 40; return P; } },
  plop: { dur: 0.95, react: 1, pose(c, u, d) { const P = base(c); P.dx = d * K([[0, 0], [0.2, 20, 'o'], [0.8, 18], [1, 0, 'io']], u); P.up = K([[0, 0], [0.14, 22, 'o'], [0.28, -3, 'i'], [0.38, 4], [0.48, -3], [0.8, 0], [0.9, 12, 'o'], [1, 0, 'i']], u); P.sq = K([[0, 0.16], [0.14, -0.14, 'o'], [0.28, 0.28, 'i'], [0.4, -0.04], [0.52, 0.06], [0.78, 0.1], [0.9, -0.14, 'o'], [1, 0]], u); P.rot = d * K([[0, 0], [0.14, 16, 'o'], [0.3, 6], [0.8, 5], [1, 0]], u); P.e.sit = u > 0.12 && u < 0.82 ? 1 : 0; P.e.sqz = u < 0.4 ? 1 : 0; P.e.open = 0.9; P.e.hap = u > 0.46 ? 1 : 0; P.e.earL = P.e.earR = K([[0, 12], [0.28, -20, 'i'], [0.6, 0]], u); paws(P, d, u, [[0, HUG], [0.16, TIGHT], [0.5, HUG], [1, HUG]]); grip(P, c.side * (86 + 16 * Math.sin(u * 15) * (1 - u)), 0); P.rate = 34; return P; } },
  reel: { dur: 0.9, react: 1, pose(c, u, d) { const P = base(c), a = K([[0, 0], [0.6, 360, 'o'], [1, 360]], u); P.e.spin = d * a; P.dx = d * K([[0, 0], [0.3, 24, 'o'], [1, 0, 'io']], u); P.rot = d * 9 * Math.sin(u * 16) * (1 - u); P.up = 7 * Math.abs(Math.sin(u * 12)) * (1 - u); P.sq = 0.08 * Math.sin(u * 18) * (1 - u); P.e.sqz = u < 0.3 || u > 0.55 ? 1 - sm(0.85, 1, u) : 0; P.e.open = 0.6; paws(P, 1, u, [[0, TIGHT], [0.7, TIGHT], [1, HUG]]); grip(P, c.side * 86, 0); P.spinning = 1; P.rate = 34; return P; } },
  // ducking under a swing, pillow over the head
  duck: { dur: 0.6, react: 1, pose(c, u, d) { const P = base(c); P.sq = K([[0, 0], [0.22, 0.36, 'o'], [0.55, 0.34], [0.72, -0.12, 'o'], [1, 0]], u); P.e.pitch = -0.4 * Math.sin(Math.PI * u); P.e.hap = u > 0.6 ? 1 : 0; P.e.close = u < 0.5 ? 0.7 : 0; P.e.open = u > 0.55 ? 0.8 : 0.1; P.e.earL = P.e.earR = -16 * Math.sin(Math.PI * u); paws(P, d, u, [[0, HUG], [0.24, OVER, 'o'], [0.62, OVER], [1, HUG]]); grip(P, c.side * 88, 0); P.rate = 40; return P; } },
  laugh: { dur: 1.1, react: 1, pose(c, u) { const P = base(c), k = Math.sin(Math.PI * u); P.sq = 0.07 * Math.sin(u * 40) * k; P.up = 3 * Math.abs(Math.sin(u * 20)) * k; P.rot = 4 * Math.sin(u * 13) * k; P.e.hap = 1; P.e.open = 0.75 + 0.25 * Math.sin(u * 40); P.e.blush = 0.9; P.e.pitch = 0.3 * k; paws(P, 1, u, [[0, HUG], [0.3, TIGHT], [0.7, TIGHT], [1, HUG]]); grip(P, c.side * (86 + 6 * Math.sin(u * 30) * k), 0); return P; } },
};
// waiting for a turn: bouncing on the mattress, hugging the pillow; hiding behind it, stiff, when somebody's at the door
function idlePose(c, t, scared) {
  const P = base(c), p = c.hop % 1, air = p < 0.2 ? 0 : Math.sin(Math.PI * clamp((p - 0.2) / 0.62, 0, 1)), amp = c.key === 'mittens' ? 24 : c.key === 'bao' ? 11 : 14, s = c.side;
  if (scared) { P.sq = -0.05 + 0.012 * Math.sin(t * 46); P.dx = Math.sin(t * 52) * 0.9; P.e = { wide: 1, open: 0.2, mw: -0.35, smile: 0, lx: 1, turn: 0.3, earL: 10, earR: 10, blush: 0 }; paws(P, 1, 0, [[0, [9, -14, -9, -14]], [1, HUG]]); grip(P, s * 88, 0); P.rate = 26; return P; }
  P.up = amp * air; P.sq = p < 0.2 ? 0.15 * Math.sin(Math.PI * (p / 0.2)) : -0.07 * air; P.rot = 3 * Math.sin(c.hop * Math.PI) * air;
  const look = Math.sin(t * 0.9 + c.slot * 2); P.e.turn = 0.22 * look; P.e.lx = 0.7 * look; P.e.hap = Math.sin(t * 1.3 + c.slot * 1.7) > 0.5 ? 1 : 0; P.e.open = 0.35 + 0.35 * air; P.e.footL = 4 * air; P.e.footR = -3 * air; P.e.earL = P.e.earR = 9 * (p < 0.5 ? -air : air); P.e.htilt = 4 * look; P.e.wag = 12 * Math.sin(t * 8 + c.slot);
  paws(P, 1, 0, [[0, [6, 1 - 3 * air, -6, 1 - 3 * air]], [1, HUG]]); grip(P, s * (86 + 6 * Math.sin(c.hop * Math.PI * 2)), 0); return P;
}
// in the air and out of bed again: own ways in. k: cover, 0 fighting … 1 under the quilt
function divePose(c, k, t) {
  const P = base(c), l = clamp((k - 0.14) / 0.52, 0, 1), s = clamp((k - 0.66) / 0.34, 0, 1), a = sm(0, 0.1, k) * (1 - sm(0.12, 0.3, k)), F = c.from, B = c.b, e = l * l * (3 - 2 * l), dir = Math.abs(B[0] - F.x) > 4 ? Math.sign(B[0] - F.x) : c.slot < 2 ? 1 : -1, arc = Math.sin(Math.PI * l);
  let H = 48, rot = 0, pv = 0; P.e = { wide: a, open: 0.5 * (1 - s), smile: 0.6, earL: 12 * a - 10 * arc, earR: 12 * a - 10 * arc, hap: 0 }; P.sq = -0.16 * a - 0.13 * arc + 0.2 * Math.sin(Math.PI * clamp(s * 1.6, 0, 1)) * (1 - s);
  if (c.st === 'dive') { H = 66; rot = dir * 62 * Math.sin(Math.PI * Math.min(1, l * 1.05)); pv = 1; P.e.hLx = 2; P.e.hRx = -2; P.e.hLy = P.e.hRy = -18 * arc; P.e.footL = P.e.footR = -6 * arc; }
  else if (c.st === 'scurry') { H = 12 + 14 * Math.abs(Math.sin(l * Math.PI * 3)); rot = dir * 12 * arc; P.e.turn = dir * 0.5 * arc; P.e.footL = 8 * Math.sin(l * 28); P.e.footR = -P.e.footL; P.e.hLy = P.e.hRy = -6 * arc; P.e.hLx = 5 * Math.sin(l * 28); P.e.hRx = 5 * Math.sin(l * 28); }
  else if (c.st === 'flop') { H = 54; rot = dir * 40 * arc; pv = 0.7; P.e.armL = P.e.armR = 60 * arc; P.e.earL = P.e.earR = 24 * arc - 24 * sm(0.8, 1, l) * (1 - s); P.e.open = 0.8 * (1 - s); P.e.tongue = arc; P.e.footL = P.e.footR = 6 * arc; }
  else if (c.st === 'twirl') { H = 44; P.e.spin = dir * 360 * e; P.e.hLx = 8 * arc; P.e.hRx = -8 * arc; P.e.hLy = P.e.hRy = -8 * arc; rot = dir * 5 * arc; }
  else { H = 30; rot = dir * 360 * e; pv = 1; P.sq += 0.1 * arc; P.e.close = 0.6 * arc; }
  const y = lerp(F.y, B[1] - 14, e) - H * arc;
  P.X = lerp(F.x, B[0], e); P.Y = l < 1 ? y : lerp(B[1] - 14, B[1], s * s) ; P.S = lerp(F.s, B[2], e); P.rot = rot * (c.st === 'roll' ? 1 : 1 - s); P.pv = pv * (1 - s); P.rate = 45; return P;
}
// in bed. open: the door's open; relief: just after it shut
function bedPose(c, t, o) {
  const b = Math.sin(t * (1.5 + c.slot * 0.12) + c.slot), P = base(); P.X = c.b[0]; P.Y = c.b[1] + 1.5 * b; P.S = c.b[2]; P.sq = 0.025 * b; P.rate = 16; P.e = { close: 1, smile: 0.5, blush: 0.6 };
  const tw = Math.sin(t * 0.53 + c.slot * 2.1);
  if (o.open) { P.X += Math.sin(t * 58 + c.slot) * 0.8; P.Y += 7; P.e = { close: 1, sqz: 0, frown: 0, smile: 0.2, blush: 0.2, earL: -6, earR: -6 }; if (c.key === 'nibbles') P.e.sqz = 1; return P; }
  if (o.relief > 0) { P.Y -= 9 * Math.sin(Math.PI * Math.min(1, o.relief)); P.e = { hap: c.slot % 2, close: 0, open: 0.35, smile: 1, blush: 0.8, lx: c.slot < 2 ? 0.8 : -0.8, turn: c.slot < 2 ? 0.2 : -0.2 }; P.rate = 24; return P; }
  if (c.key === 'bao') { P.e.open = 0.16 + 0.16 * b; P.e.mw = -0.4; } if (c.key === 'nibbles' && tw > 0.2) { P.e.close = 0; P.e.winkL = 1; P.e.lx = 1; P.Y -= 4; } if (c.key === 'biscuit') { P.e.earL = tw > 0.85 ? 10 * Math.sin(t * 22) : 0; P.e.tongue = tw < -0.3 ? 0.6 : 0; P.e.open = tw < -0.3 ? 0.12 : 0; } if (c.key === 'mittens') { P.e.earR = tw > 0.7 ? -12 * Math.abs(Math.sin(t * 12)) : 0; P.e.htilt = 5 * Math.sin(t * 0.4); } if (c.key === 'duchess') P.e.htilt = -6 + 2 * b;
  return P;
}

// ---- the director ----------------------------------------------------------------------------------------------------------
const DIR = { t: 0 };
function start(c, name, d, target) { const M2 = MOVES[name]; if (!M2.react && name !== 'whirl' && c.side !== -d) { c.side = -d; if (c.ga != null) c.ga = -c.ga; }
  c.m = { id: ++swoosh.id, n: name, M: M2, t: 0, d, target, done: 0, rel: false }; c.reach = target ? clamp(Math.abs(target.f[0] - c.f[0]) - 62, 8, 46) : 24; }
const free = c => c.on && c.c < 0.02 && !c.m;
function direct(dt, speed) {
  DIR.t -= dt; if (DIR.t > 0) return; DIR.t = (0.2 + Math.random() * 0.22) / speed;
  const A = onList().filter(free); if (!A.length) return;
  const c = A.sort((a, b) => (b.wait || 0) - (a.wait || 0))[0]; c.wait = 0;
  if (Math.random() < 0.12) { start(c, 'laugh', 1); snd.giggle((c.f[0] - 585) / 585); return; }
  const T2 = onList().filter(o => o !== c && o.c < 0.02 && Math.abs(o.f[0] - c.f[0]) < 260).sort((a, b) => Math.abs(a.f[0] - c.f[0]) - Math.abs(b.f[0] - c.f[0])).slice(0, 2); if (!T2.length) return;
  const tg = T2[(Math.random() * T2.length) | 0], d = Math.sign(tg.f[0] - c.f[0]) || 1; let sum = 0; for (const n in c.mv) sum += c.mv[n]; let r = Math.random() * sum, name = 'swing'; for (const n in c.mv) { r -= c.mv[n]; if (r <= 0) { name = n; break; } }
  start(c, name, d, tg);
}
function land(tg, d, x, y, hard) {
  if (!tg || !tg.on || tg.c > 0.15) return;
  if (tg.m && tg.m.M.react && tg.m.t < 0.15) return;
  const k = Math.random(); tg.m = null; start(tg, hard ? (k < 0.6 || tg.key === 'bao' ? 'plop' : 'reel') : k < 0.55 ? 'stagger' : k < 0.8 || tg.key === 'bao' ? 'plop' : 'reel', d); tg.stop = 0.055; tg.spd = 1;
  feather(x, y, hard ? 6 : 4, d); HITS.push({ x, y, t: 0, big: hard }); snd.thump(hard ? 1.25 : 1, (x - 585) / 585);
  if (hard) BED.v += 90; else BED.v += 30; for (const o of onList()) if (o !== tg && o.c < 0.1 && !o.m && hard) o.py.v -= 130;
  if (POP.filter(p => p.burst).length < 1 && Math.random() < (hard ? 0.7 : 0.2)) pop(hard ? ['WHAM!', 'BOING!'][(Math.random() * 2) | 0] : ['POOF!', 'FWUMP!', 'PAFF!'][(Math.random() * 3) | 0], x + d * 34, y - 64, { burst: 1, size: 16, col: '#ff6a3d', edge: '#fff', dur: 0.5, rise: 8 });
  if (Math.random() < 0.4) snd.giggle((x - 585) / 585);
}
const HITS = []; const BED = { x: 0, v: 0 };
function drawHits(ctx, dt) { for (let i = HITS.length - 1; i >= 0; i--) { const h = HITS[i]; h.t += dt; const u = h.t / 0.2; if (u >= 1) { HITS.splice(i, 1); continue; } const R = (h.big ? 44 : 30) * (0.35 + 0.65 * u); ctx.save(); ctx.translate(h.x, h.y); ctx.globalAlpha = 1 - u; ctx.strokeStyle = '#fff'; ctx.lineWidth = 5 * (1 - u) + 1; for (let j = 0; j < 8; j++) { const a = (j * Math.PI) / 4 + 0.3; ctx.beginPath(); ctx.moveTo(Math.cos(a) * R * 0.55, Math.sin(a) * R * 0.55); ctx.lineTo(Math.cos(a) * R, Math.sin(a) * R); ctx.stroke(); } ctx.restore(); } }

// ---- every frame ------------------------------------------------------------------------------------------------------------
function drawSquish(c, t, dt, o) {
  const q = c.q, cov0 = c.c, cov = o.slink && c.culprit ? lerp(q.c, 1, o.slink) : q ? q.c : 0, sp = (c.spd || 1) * o.speed; c.c = cov;
  let P, dt2 = dt; if (c.stop > 0) { c.stop -= dt; dt2 = 0; }
  if (cov > 0 && cov0 <= 0) { c.from = { x: c.wx == null ? c.f[0] : c.wx, y: c.wy == null ? c.f[1] : c.wy, s: c.f[2] }; c.m = null; if (c.pa > 0.4 && !c.drop) { const p = world(c, c.gc ? c.gc[0] : 50, c.gc ? c.gc[1] : 70); throwPillow(c, p[0], p[1], { vx: c.side * 110, vy: -190, w: c.side * 420, fade: 0.36 }); } c.pa = 0; }
  if (cov >= 1) { c.from = { x: c.f[0], y: c.f[1], s: c.f[2] }; }
  if (cov <= 0 && cov0 > 0) { c.ps.x = 0.16 + Math.random() * 0.1; c.hop = Math.random() * 0.3; c.pa = 0; c.m = null; c.wait = Math.random() * 0.4; }
  if (cov <= 0) {
    c.pa = c.m && c.m.n === 'toss' ? c.pa : Math.min(1, c.pa + dt * 9); c.wait = (c.wait || 0) + dt;
    if (o.frozen) { P = base(c); P.e = { wide: 1, open: 0.5, mw: -0.4, smile: 0, frown: 0.5, lx: 1, turn: 0.2, earL: 6, earR: 6, teary: o.slinkT > 0.9 ? 1 : 0 }; P.sq = -0.1 + 0.01 * Math.sin(t * 60); P.dx = Math.sin(t * 60) * 0.7; paws(P, 1, 0, [[0, [8, -8, -8, -8]], [1, HUG]]); grip(P, c.side * 86, 0); c.m = null; }
    else if (c.m) {
      const m = c.m, u0 = m.t / m.M.dur; m.t += dt2 * sp; const u = Math.min(1, m.t / m.M.dur);
      if (m.M.rel && !m.rel && u >= m.M.rel) { m.rel = true; const p = world(c, c.gc ? c.gc[0] : 50 + m.d * 24, c.gc ? c.gc[1] : 40), tg = m.target, to = [tg.f[0], tg.f[1] - tg.f[2] * 0.5]; throwPillow(c, p[0], p[1], { to, dur: 0.3, h: 46, w: m.d * 900, dx: m.d, hit: (x, y) => { if (o.fightNow()) land(tg, m.d, x, y, false); } }); snd.whoosh((p[0] - 585) / 585); }
      for (const h of m.M.hits || []) if (u0 < h && u >= h) { const tg = m.target; const dodge = tg && tg.on && !tg.m && Math.random() < 0.16 && m.n === 'swing'; if (dodge) { start(tg, 'duck', m.d); snd.whoosh(0); } else if (tg) { c.stop = 0.06; const mx = (c.f[0] + tg.f[0]) / 2 + m.d * 18, my = tg.f[1] - tg.f[2] * 0.52; land(m.n === 'whirl' ? onList().filter(x => x !== c && Math.abs(x.f[0] - c.f[0]) < 190 && x.c < 0.02)[m.done % 2] || tg : tg, m.d, mx, my, m.n === 'slam' || m.n === 'bump'); } m.done++; }
      P = m.M.pose(c, u, m.d); if (u0 < 0.34 && u >= 0.34 && /swing|whirl/.test(m.n)) snd.whoosh((c.f[0] - 585) / 585); if (P.bed) BED.v += 14;
      if (u >= 1) { c.m = null; c.hop = 0.02; if (!m.M.react) c.side = m.n === 'bump' || m.n === 'whirl' ? c.side : m.d; }
    } else { c.hop += (dt2 * sp) / (c.key === 'bao' ? 0.7 : 0.58); P = idlePose(c, t, o.scared); if (Math.floor(c.hop) !== Math.floor(c.hop - (dt2 * sp) / 0.58) && !o.scared) BED.v += 10; }
    P.X = c.f[0] + P.dx; P.Y = c.f[1] - P.up; P.S = c.f[2]; P.pv = 0;
  } else if (cov < 1) { P = divePose(c, cov, t); }
  else { P = bedPose(c, t, o); }
  // smooth the rig's channels, so one move runs into the next
  const r = 1 - Math.exp(-P.rate * dt), e = c.ch; P.e.sq = (P.e.sq || 0) + P.sq; const keys = new Set([...Object.keys(e), ...Object.keys(P.e)]);
  for (const n of keys) { const to = P.e[n] || 0; if (n === 'spin') { e.spin = to; if (Math.abs(to) >= 359) e.spin = to % 360; continue; } e[n] = e[n] == null ? to : e[n] + (to - e[n]) * (n === 'sqz' || n === 'wide' ? Math.min(1, r * 2) : r); if (Math.abs(e[n]) < 1e-3 && !to) delete e[n]; }
  c.ps.step(0, dt); c.py.step(0, dt); const sqx = c.ps.x; c.rig.ext(Object.assign({}, e, { sq: clamp((e.sq || 0) + sqx, -0.45, 0.42) }));
  c.wx = P.X; c.wy = P.Y + (cov <= 0 ? Math.min(6, c.py.x) : 0) ; const s = P.S / 100, pvY = 96 - 42 * (P.pv || 0); c.ws = s; c.wr = P.rot; c.wpv = pvY;
  c.el.style.transform = `translate(${c.wx.toFixed(1)}px,${(c.wy - (96 - pvY) * s + (cov < 0.6 ? BED.x * 0.4 : 0)).toFixed(1)}px) rotate(${P.rot.toFixed(1)}deg) scale(${s.toFixed(4)}) translate(-50px,-${pvY.toFixed(1)}px)`;
  c.el.style.zIndex = cov > 0.5 ? 5 : 12 + (c.f[1] > 400 ? 1 : 0);
  // its shadow on the mattress
  const up = Math.max(0, (cov <= 0 ? c.f[1] : lerp(c.f[1], 400, cov)) - c.wy), sa = cov > 0.5 ? 0 : 0.26 * (1 - clamp(up / 120, 0, 0.75)); c.sh.setAttribute('cx', c.wx.toFixed(1)); c.sh.setAttribute('cy', ((cov <= 0 ? c.f[1] : c.wy) + 1).toFixed(1)); c.sh.setAttribute('rx', (P.S * 0.36 * (1 - clamp(up / 220, 0, 0.5)) * (1 + (e.sq || 0) * 0.5)).toFixed(1)); c.sh.setAttribute('ry', (P.S * 0.075).toFixed(1)); c.sh.setAttribute('opacity', sa.toFixed(2));
  c.P = P; c.covNow = cov;
}
// The pillow in its paws. It's in the rig's own prop part and sorted by the rig itself (as the yard games' ping-pong paddle
// is: propArm, propK): over the body and the face, under both paws; behind the body when it's seen from behind. Placed
// right after every rig update (SquishPerf.rigCost), where the paws are in that very picture.
function rigProp(c) {
  const I = c.I; if (!I.root) return; I.propK = -1.5;
  Object.defineProperty(I, 'propArm', { configurable: true, get() { const o = (I.order || '').split(','), l = o.indexOf('armL'), r = o.indexOf('armR'), h = o.indexOf('head'), nl = l > h, nr = r > h; return nl === nr ? (l < r ? 'armL' : 'armR') : nl ? 'armL' : 'armR'; } });
}
// (two arms passing each other swap places in one update, and the rig's sort goes by the last one: put right here, in the same frame)
function settle(I) {
  const kids = [...I.root.children], at = k => kids.indexOf(I.pg[k]), P = at('prop'), h = at('head'), b = at('body'), arms = ['armL', 'armR'].sort((x, y) => at(x) - at(y)), front = arms.filter(k => at(k) > h);
  if (front.length) { if (P > at(front[0]) || P < b || P < h) I.root.insertBefore(I.pg.prop, I.pg[front[0]]); }
  else if (P > b) I.root.insertBefore(I.pg.prop, I.pg[arms[0]]);
}
let pilT = 0;
function pillows() {
  const now = performance.now(), dt = clamp((now - pilT) / 1000, 0.001, 0.05); pilT = now;
  for (const k in CR) {
    const c = CR[k], P = c.P, I = c.I, W = I.W || {}, pa = W.pawL, pb = W.pawR, bao = k === 'bao', slot = I.pg && I.pg.prop;
    if (slot && c.pg.parentNode !== slot) { slot.appendChild(c.pg); rigProp(c); }
    // an upper arm is there or it isn't (the rig fades it in as the paw moves off: a half-faded one left a grey smudge on the pillow)
    if (I.E && I.E.armT) I.E.armT.forEach(e => { const on = +e.getAttribute('opacity') > 0.4 ? '1' : '0'; if (e.__on === on) return; e.__on = on; e.style.opacity = on; const t2 = (I.olTubes || []).find(x => x.e === e); if (t2 && t2.p) t2.p.style.opacity = on; });
    if (!c.on || !P || !P.g || !slot || !I.olEls || !pa || !pb || c.pa <= 0.02 || c.covNow >= 0.02) { c.pg.style.display = 'none'; continue; }
    if (I.root) settle(I);
    const d2 = c.stop > 0 ? 0 : dt, k2 = P.rate >= 60 ? 1 : 1 - Math.exp(-(P.rate + 14) * dt), a0 = c.ga == null ? P.g.ang : c.ga; c.ga = c.ga == null || c.pa < 0.3 ? P.g.ang : lerp(c.ga, P.g.ang, k2); c.gb = c.gb == null ? P.g.bat : lerp(c.gb, P.g.bat, k2);
    const rad = (c.ga * Math.PI) / 180, ux = Math.sin(rad), uy = -Math.cos(rad), side = 0.5 + 0.5 * clamp(ux * 1.7, -1, 1), mx = (pa[0] + pb[0]) / 2, my = (pa[1] + pb[1]) / 2 + (bao ? 4 : 6), ox = lerp(pa[0], pb[0], side), oy = lerp(pa[1], pb[1], side);
    let ax = lerp(mx, ox, c.gb), ay = lerp(my, oy, c.gb), thin = 1; const off = lerp(PL / 2 - 4, 9, c.gb);
    // spinning: it goes round with the paws, out in front of him, thin when it's side-on to us
    if (P.spinning) { const o = clamp((mx - 50) / 13, -1, 1); ax = mx + o * 11; thin = Math.max(0.42, Math.sqrt(1 - o * o * 0.85)); }
    const av = d2 > 0 ? (c.ga - a0) / d2 : 0; c.bend.step(clamp(-av * 0.02, -17, 17), d2); const st = 1 + Math.min(0.2, Math.abs(av) / 4400);
    // Bao's paws are far apart: his is a bolster, as long as from one paw to the other
    const len = bao ? clamp((Math.abs(pb[0] - pa[0]) + 12) / PL, 0.9, 1.75) : 1, wid = bao ? 0.78 : 1;
    c.gx = ax - ux * off * len; c.gy = ay - uy * off * len; c.gc = [ax + ux * (PL / 2 - 4 - off), ay + uy * (PL / 2 - 4 - off)];
    pillow(c, c.gx, c.gy, c.ga, c.pa * (2 - st) * wid, c.pa * st * thin * len); c.pg.style.display = '';
    if (P.trail && c.m) { const tip = world(c, c.gx + ux * 40, c.gy + uy * 40), mid = world(c, c.gx + ux * 16, c.gy + uy * 16); swoosh(tip[0], tip[1], mid[0], mid[1], c.m.id); }
  }
}
// a point of its own 0-100 box on the stage
function world(c, x, y) { const s = c.ws || 1, a = ((c.wr || 0) * Math.PI) / 180, pv = c.wpv || 96, lx = (x - 50) * s, ly = (y - pv) * s; return [c.wx + lx * Math.cos(a) - ly * Math.sin(a), c.wy - (96 - pv) * s + lx * Math.sin(a) + ly * Math.cos(a)]; }

// ---- the quilt: five soft places that rise, flap over somebody sliding in, and ripple -------------------------------------------
const QX = [478, 560, 642, 722, 802], QS = QX.map(() => SPR(1500, 48, 1));
const quilt = svg(`<defs><linearGradient id="ql" x1="0" y1="0" x2="0" y2="1"><stop offset="0" stop-color="#a898f4"/><stop offset="1" stop-color="#7a68d4"/></linearGradient></defs><path id="q1" fill="url(#ql)" stroke="${BR}" stroke-width="4" stroke-linejoin="round"/><g id="qb">${QX.map(() => '<path fill="none" stroke="#c9bdfb" stroke-width="4.5" stroke-linecap="round"/>').join('')}</g><path id="q3" stroke="#6150b8" stroke-width="3" fill="none" stroke-linecap="round" opacity=".65"/>
  <g id="qs">${[[420, 432], [476, 444], [552, 430], [626, 450], [704, 432], [784, 448], [854, 430], [820, 472], [400, 464], [580, 470], [740, 468], [890, 460]].map(p => `<path transform="translate(${p[0]} ${p[1]}) scale(.62)" d="M0-11l3 7 8 .6-6 5 2 8-7-4-7 4 2-8-6-5 8-.6z" fill="#ffe27a"/>`).join('')}</g><path id="q2" fill="#fffaf2" stroke="${BR}" stroke-width="2.6" stroke-linejoin="round"/><path id="q4" fill="none" stroke="#e6d8c2" stroke-width="3" stroke-linecap="round"/><g id="qp"></g>`, 10);
const q1 = quilt.querySelector('#q1'), q2 = quilt.querySelector('#q2'), q3 = quilt.querySelector('#q3'), q4 = quilt.querySelector('#q4'), qb = [...quilt.querySelector('#qb').children], qp = quilt.querySelector('#qp');
for (const k in CR) { const c = CR[k]; c.pw = document.createElementNS(NS, 'g'); c.pw.innerHTML = [-1, 1].map(s => `<g transform="translate(${s * 21} 0) rotate(${s * 8})"><path d="M-9 -6Q-10 9 0 10Q10 9 9 -6Q6 -11 0 -11Q-6 -11 -9 -6Z" fill="${c.paw[0]}" stroke="${c.paw[1]}" stroke-width="2.2"/><path d="M-3.4 4.4v3.4M3.4 4.4v3.4" stroke="${c.paw[1]}" stroke-width="1.8" stroke-linecap="round"/></g>`).join(''); qp.appendChild(c.pw); }
const smooth = (p, first) => { let d = first ? `M${p[0][0].toFixed(1)} ${p[0][1].toFixed(1)}` : `L${p[0][0].toFixed(1)} ${p[0][1].toFixed(1)}`; for (let i = 0; i < p.length - 1; i++) { const a = p[i - 1] || p[i], b = p[i], c = p[i + 1], e = p[i + 2] || c; d += ` C${(b[0] + (c[0] - a[0]) / 6).toFixed(1)} ${(b[1] + (c[1] - a[1]) / 6).toFixed(1)} ${(c[0] - (e[0] - b[0]) / 6).toFixed(1)} ${(c[1] - (e[1] - b[1]) / 6).toFixed(1)} ${c[0].toFixed(1)} ${c[1].toFixed(1)}`; } return d; };
function drawQuilt(dt, t, open) {
  const H = [], F = []; let mn = 1; for (const c of Object.values(CR)) { if (!c.on) { H[c.slot] = -1; continue; } const h = sm(0.42, 0.9, c.c); H[c.slot] = h; F[c.slot] = c.c < 1 ? 26 * Math.sin(Math.PI * clamp((c.c - 0.42) / 0.56, 0, 1)) : 0; mn = Math.min(mn, h); }
  for (let i = 0; i < 5; i++) if (H[i] < 0) { H[i] = mn * 0.9; F[i] = 0; }
  const Y = QS.map((s, i) => { const x = s.step(H[i] + (open && H[i] > 0.9 ? 0.2 : 0), dt); return lerp(406, 342, x) - (F[i] || 0) + (H[i] > 0.9 ? 1.6 * Math.sin(t * (1.5 + i * 0.12) + i) : 0) + BED.x * 0.5; });
  const h0 = QS[0].x, h4 = QS[4].x, x0 = lerp(358, 398, h0), x1 = lerp(922, 882, h4), e0 = lerp(424, 354, h0), e1 = lerp(424, 354, h4), dip = i => 5 + 6 * Math.max(0, Math.min(QS[i].x, QS[i + 1].x)), B = 25;
  const top = [[x0, e0]]; for (let i = 0; i < 5; i++) { top.push([QX[i], Y[i]]); if (i < 4) top.push([(QX[i] + QX[i + 1]) / 2, (Y[i] + Y[i + 1]) / 2 + dip(i)]); } top.push([x1, e1]);
  const T2 = smooth(top, true); q1.setAttribute('d', T2 + ` L936 446 Q948 478 924 484 Q880 470 840 486 Q780 470 730 488 Q660 472 600 488 Q540 470 480 486 Q420 470 356 484 Q334 478 346 446 Z`);
  const low = top.map((p, i) => [p[0] + (i === 0 ? -8 : i === top.length - 1 ? 8 : 0), p[1] + B + (i % 2 ? 0 : -2)]).reverse(); q2.setAttribute('d', T2 + ' ' + smooth(low, false) + 'Z'); q4.setAttribute('d', smooth(top.slice(1, -1).map(p => [p[0], p[1] + B - 7]), true));
  q3.setAttribute('d', [0, 1, 2, 3].map(i => { const m = top[2 + i * 2], bx = [508, 598, 686, 780][i]; return `M${m[0]} ${(m[1] + B + 12).toFixed(1)} Q${m[0]} 440 ${bx} 476`; }).join(''));
  qb.forEach((p, i) => { const b = H[i] > 0.9 && CR_BY_SLOT[i].on ? 0.75 : 0, w = 26 + 2 * Math.sin(t * (1.5 + i * 0.12) + i), y = 424 - 5 * QS[i].x - 2 * Math.sin(t * (1.5 + i * 0.12) + i); p.setAttribute('d', `M${QX[i] - w} ${y}Q${QX[i]} ${y - 24} ${QX[i] + w} ${y}`); p.setAttribute('opacity', b); });
  for (const c of Object.values(CR)) { const v = c.on ? sm(0.9, 1, c.c) : 0; c.pw.style.display = v > 0.02 ? '' : 'none'; if (v > 0.02) c.pw.setAttribute('transform', `translate(${QX[c.slot]} ${(Y[c.slot] + 10 + 14 * (1 - v) + (open ? Math.sin(t * 58 + c.slot) * 0.9 : 0)).toFixed(1)}) scale(${(v * 0.92).toFixed(2)})`); }
  return Math.min(...H);
}
const CR_BY_SLOT = []; for (const k in CR) CR_BY_SLOT[CR[k].slot] = CR[k];
