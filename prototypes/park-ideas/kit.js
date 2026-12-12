// Park game ideas: what every sketch shares. A 1280x720 stage that scales to fit the screen (the app plays sideways),
// the top bar (back, title, hearts, score, best, sound), the cards (how to play, game over), sounds from assets/audio,
// pop-ups (points, hearts, stars, the banner), a frame loop, and the squishies' art from the repo's assets.
// Used as a global: window.Kit. A page loads kit.css and kit.js, then its own script, which calls Kit.start({...}).
(() => {
'use strict';
const BASE = '../../assets/';        // tools/build.mjs points this at the packed copy
const W = 1280, H = 720;

// the squishies with a full-body cut-out (assets/stack) and three faces (assets/squishdoku/heads: idle, happy, sad)
const ROSTER = 'acorn aurora avo bao batty berri biscuit boba boo breeze bubbly bunbun cakey chefbun chip choco countsquishula crois cuppy drako duchess dunkie dusty ember fawn finn floof frybo gourdy gumdrop hana hexie hocus hoot jelli jinni kernel kiko kiwi lemmy leo lumi maca mallow mamapaws marina melo mittens mochi moss mumbles nibbles nimbo octo panko peachy pearl pina pip pitaya pixie plip poppy prickle puddi puff quill scoop sealy shelly sprout sugarplum teddy tutti twinkle twisty unibun waffles zappi'.split(' ');
const NAMES = { countsquishula: 'Count Squishula', mamapaws: 'Mama Paws', chefbun: 'Chef Bun', sugarplum: 'Sugar Plum' };
const name = k => NAMES[k] || k[0].toUpperCase() + k.slice(1);
const body = k => BASE + 'stack/' + k + '.webp';
const head = (k, mood = 'idle') => BASE + 'squishdoku/heads/' + k + '-' + mood + '.webp';
const room = f => BASE + 'crib/rooms/' + f + '.webp';
const asset = p => BASE + p;

// ---- sounds (WAV / MP3 only)
const SND = {
  pop: 'audio/pop.mp3', bubble: 'audio/bubble_tap.wav', slime: 'audio/slime.wav', coin: 'audio/sfx/coin.wav',
  bonk: 'audio/sfx/bonk.wav', fail: 'audio/sfx/fail.wav', tap: 'audio/sfx/tap.wav', blip: 'audio/sfx/blip.wav',
  swipe: 'audio/sfx/swipe.wav', swoosh: 'audio/sfx/swoosh.wav', whoosh: 'audio/sfx/whoosh.wav', tick: 'audio/sfx/tick.wav',
  bell: 'audio/sfx/boxBell.wav', thump: 'audio/sfx/boxThump.wav', open: 'audio/sfx/popOpen.wav', close: 'audio/sfx/popClose.wav',
  squeak: 'audio/squishdoku/sd_squeak.wav', place: 'audio/squishdoku/sd_place.wav', go: 'audio/squishdoku/sd_go.wav',
  count: 'audio/squishdoku/sd_count.wav', hop: 'audio/squishdoku/sd_hop.wav', confetti: 'audio/squishdoku/sd_confetti.wav',
  wrong: 'audio/squishdoku/sd_wrong.wav', star: 'audio/squishdoku/sd_star1.wav', timeUp: 'audio/squishdoku/sd_timeUp.wav',
  unlock: 'audio/squishdoku/sd_unlock.wav', select: 'audio/squishdoku/sd_select.wav', nodePop: 'audio/squishdoku/sd_nodePop.wav',
  heart: 'audio/sort/fs_heart.wav', jump: 'audio/sort/fs_jump.wav', tumble: 'audio/sort/fs_tumble.wav', land: 'audio/sort/fs_land.wav',
  rattle: 'audio/sort/fs_rattle.wav', doorOpen: 'audio/sort/fs_doorOpen.wav', doorClose: 'audio/sort/fs_doorClose.wav', snap: 'audio/sort/fs_snap.wav',
  lift: 'audio/stack/st_lift.wav', stLand: 'audio/stack/st_land.wav', bounce: 'audio/stack/st_bounce.wav', ouch: 'audio/stack/st_ouch.wav',
  cushion: 'audio/stack/st_cushion.wav', news: 'audio/stack/st_news.wav',
};
let ac = null, muted = false;
const bufs = {}, els = {};
try { muted = localStorage.getItem('parkIdeas.muted') === '1'; } catch (e) {}
function audio() {
  if (!ac) { try { ac = new (window.AudioContext || window.webkitAudioContext)(); } catch (e) { ac = null; } }
  if (ac && ac.state === 'suspended') ac.resume().catch(() => {});
  return ac;
}
function loadSound(k) {
  const url = BASE + SND[k];
  return fetch(url).then(r => { if (!r.ok) throw 0; return r.arrayBuffer(); })
    .then(b => new Promise((res, rej) => audio().decodeAudioData(b, res, rej)))
    .then(b => { bufs[k] = b; })
    .catch(() => { const a = new Audio(url); a.preload = 'auto'; els[k] = a; });   // file:// pages: plain <audio>
}
function sfx(k, o = {}) {
  if (muted || !SND[k]) return;
  const vol = o.vol == null ? 0.7 : o.vol, rate = o.rate || 1;
  const c = audio();
  if (c && bufs[k]) {
    const s = c.createBufferSource(), g = c.createGain();
    s.buffer = bufs[k]; s.playbackRate.value = rate; g.gain.value = vol;
    s.connect(g).connect(c.destination); s.start();
  } else if (els[k]) {
    const a = els[k].cloneNode(); a.volume = Math.min(1, vol); a.playbackRate = rate; a.play().catch(() => {});
  }
}

// ---- helpers
const rand = (a, b) => a + Math.random() * (b - a);
const randi = (a, b) => Math.floor(rand(a, b + 1));
const pick = a => a[Math.floor(Math.random() * a.length)];
const shuffle = a => { a = a.slice(); for (let i = a.length - 1; i > 0; i--) { const j = Math.floor(Math.random() * (i + 1)); [a[i], a[j]] = [a[j], a[i]]; } return a; };
const clamp = (v, a, b) => Math.max(a, Math.min(b, v));
const lerp = (a, b, t) => a + (b - a) * t;
const dist = (a, b) => Math.hypot(a.x - b.x, a.y - b.y);
const esc = s => String(s).replace(/[&<>"']/g, c => ({ '&': '&amp;', '<': '&lt;', '>': '&gt;', '"': '&quot;', "'": '&#39;' }[c]));
const el = (tag, cls, html) => { const e = document.createElement(tag); if (cls) e.className = cls; if (html != null) e.innerHTML = html; return e; };
const wait = ms => new Promise(r => setTimeout(r, ms));

// ---- the stage
let stage, scale = 1, hudEl, scoreEl, bestEl, heartsEl, gameId = 'x';
function fit() {
  const w = innerWidth, h = innerHeight;
  scale = Math.min(w / W, h / H);
  stage.style.transform = `translate(${(w - W * scale) / 2}px, ${(h - H * scale) / 2}px) scale(${scale})`;
  const t = document.querySelector('.turn');
  if (t) t.hidden = !(h > w && w < 700);
}
// a pointer event's place on the stage, in stage pixels
function pt(e) {
  const r = stage.getBoundingClientRect();
  return { x: (e.clientX - r.left) / scale, y: (e.clientY - r.top) / scale };
}

const ICON = {
  back: '<svg viewBox="0 0 24 24"><path d="M15 4 7 12l8 8" fill="none" stroke="#fff" stroke-width="4" stroke-linecap="round" stroke-linejoin="round"/></svg>',
  heart: '<svg viewBox="0 0 24 24"><path d="M12 21s-8.5-5.3-8.5-11.2A4.8 4.8 0 0 1 12 6.6a4.8 4.8 0 0 1 8.5 3.2C20.5 15.7 12 21 12 21z" fill="#ff5c8a" stroke="#fff" stroke-width="2"/><ellipse cx="8.2" cy="9.6" rx="1.8" ry="1.2" fill="#fff" opacity=".7"/></svg>',
  star: '<svg viewBox="0 0 24 24"><path d="m12 2 3 6.3 6.9.9-5 4.8 1.2 6.9L12 17.6 5.9 20.9l1.2-6.9-5-4.8 6.9-.9z" fill="#ffd23a" stroke="#fff" stroke-width="1.6" stroke-linejoin="round"/></svg>',
  sound: '<svg viewBox="0 0 24 24"><path d="M4 9h4l5-4v14l-5-4H4z" fill="#fff"/><path d="M16 8.5a5 5 0 0 1 0 7M18.5 6a8.5 8.5 0 0 1 0 12" fill="none" stroke="#fff" stroke-width="2.2" stroke-linecap="round"/></svg>',
  mute: '<svg viewBox="0 0 24 24"><path d="M4 9h4l5-4v14l-5-4H4z" fill="#fff"/><path d="m16 9 6 6m0-6-6 6" stroke="#fff" stroke-width="2.4" stroke-linecap="round"/></svg>',
  spark: '<svg viewBox="0 0 24 24"><path d="M12 1c1 7 4 10 11 11-7 1-10 4-11 11-1-7-4-10-11-11 7-1 10-4 11-11z" fill="#fff6a8"/></svg>',
};

/* Kit.start({ id, title, sub, hearts, bg, edge, sounds, images }) -> Promise
   Builds the stage and the top bar, preloads the images and sounds, shows the loading bar. */
async function start(o) {
  gameId = o.id || 'x';
  if (o.edge) document.body.style.setProperty('--edge', o.edge);
  stage = el('div'); stage.id = 'stage';
  if (o.bg) stage.style.background = o.bg;
  document.body.appendChild(stage);
  document.body.appendChild(el('div', 'turn', 'Turn your phone sideways to play'));
  addEventListener('resize', fit); fit();
  addEventListener('pointerdown', audio, { capture: true });
  addEventListener('keydown', audio, { capture: true });
  // the top bar
  hudEl = el('div', 'hud');
  const back = el('button', 'rbtn', '<span class="c1"></span><span class="c0"></span><span class="f">' + ICON.back + '</span>');
  back.setAttribute('aria-label', 'All game ideas');
  back.onclick = () => { sfx('tap'); location.href = 'index.html'; };
  const t = el('div', 'hudTitle', esc(o.title) + (o.sub ? '<small>' + esc(o.sub) + '</small>' : ''));
  const right = el('div', 'hudRight');
  if (o.hearts) { heartsEl = el('div', 'hearts'); right.appendChild(heartsEl); setHearts(o.hearts, o.hearts); }
  bestEl = el('div', 'pill', '<i>BEST</i><span>' + best() + '</span>');
  scoreEl = el('div', 'pill score', '<span>0</span>');
  const m = el('button', 'mute', muted ? ICON.mute : ICON.sound); m.setAttribute('aria-label', 'Sound on or off');
  m.onclick = () => { muted = !muted; m.innerHTML = muted ? ICON.mute : ICON.sound; try { localStorage.setItem('parkIdeas.muted', muted ? '1' : '0'); } catch (e) {} };
  gearEl = el('div', 'pill gear', '<span><b>x1</b><span class="gbar"><div></div></span></span>'); gearEl.title = 'Score multiplier: up every 30 seconds';
  right.append(bestEl, gearEl, scoreEl, m);
  hudEl.append(back, t, right);
  stage.appendChild(hudEl);
  // preload
  const ld = el('div', 'load', '<div>Loading…</div><div class="bar"><div></div></div>');
  stage.appendChild(ld);
  const imgs = o.images || [], snds = o.sounds || Object.keys(SND);
  let done = 0; const total = imgs.length + snds.length || 1;
  const tick = () => { done++; ld.querySelector('.bar div').style.width = (100 * done / total) + '%'; };
  audio();
  await Promise.all([
    ...imgs.map(src => new Promise(res => { const i = new Image(); i.onload = i.onerror = () => { tick(); res(); }; i.src = src; })),
    ...snds.map(k => loadSound(k).then(tick)),
  ]);
  ld.remove();
  return stage;
}

// ---- the pace: one endless climb for every game, like a runner (no levels). It starts at PLAY and ticks while no card
// is open. pace.p eases from 0 (calm) toward 1 (top speed): 1 - e^(-t / 85), so about 0.5 at 1 minute, 0.85 at
// 2.7 minutes, flat-out from 4. Games read their knobs with pace.at(easy, hard). The score multiplier (x1 .. x10) goes up
// every 30 s survived, with a SPEED UP! pop; addScore and '+N' pop-ups are multiplied by it.
const GEAR_S = 30, GEAR_MAX = 10, TAU = 85;
let gearEl = null;
const pace = {
  t: 0, p: 0, gear: 1, on: false, top: 1,
  at(easy, hard) { return easy + (hard - easy) * this.p; },
  start() { this.t = 0; this.p = 0; this.gear = 1; this.top = 1; this.on = true; showGear(); },
  stop() { this.on = false; },
};
function paceTick(dt) {
  if (!pace.on || document.querySelector('.ov')) return;
  pace.t += dt; pace.p = 1 - Math.exp(-pace.t / TAU);
  const g = Math.min(GEAR_MAX, 1 + Math.floor(pace.t / GEAR_S));
  if (g > pace.gear) {
    pace.gear = g; pace.top = g;
    banner('SPEED UP!  x' + g, null, '#c02bd9', true); sfx('unlock', { vol: 0.6 });
  }
  showGear();
}
function showGear() {
  if (!gearEl) return;
  gearEl.querySelector('b').textContent = 'x' + pace.gear;
  gearEl.querySelector('.gbar div').style.width = (pace.gear >= GEAR_MAX ? 100 : 100 * (pace.t % GEAR_S) / GEAR_S) + '%';
  gearEl.classList.toggle('maxed', pace.gear >= GEAR_MAX);
}
{ let last = performance.now(); const f = now => { paceTick(Math.min(0.05, (now - last) / 1000)); last = now; requestAnimationFrame(f); }; requestAnimationFrame(f); }

// ---- score, best, hearts
let score = 0;
function setScore(n, bump = true) {
  score = n; scoreEl.querySelector('span').textContent = n;
  if (bump) { scoreEl.classList.remove('bump'); void scoreEl.offsetWidth; scoreEl.classList.add('bump'); }
}
const addScore = n => setScore(score + Math.round(n * pace.gear));
function best(v) {
  const k = 'parkIdeas.' + gameId + '.best';
  let b = 0; try { b = +localStorage.getItem(k) || 0; } catch (e) {}
  if (v != null && v > b) { b = v; try { localStorage.setItem(k, v); } catch (e) {} if (bestEl) bestEl.querySelector('span').textContent = v; return true; }
  return v == null ? b : false;
}
function setHearts(n, max) {
  if (!heartsEl) return;
  max = max || heartsEl.childElementCount;
  if (heartsEl.childElementCount !== max) heartsEl.innerHTML = ICON.heart.repeat(max);
  [...heartsEl.children].forEach((h, i) => {
    const lost = i >= n;
    if (lost && !h.classList.contains('lost')) { h.classList.add('hit'); setTimeout(() => h.classList.remove('hit'), 500); }
    h.classList.toggle('lost', lost);
  });
}

// ---- cards
function btn(label, kind = 'gold') {
  return '<button class="sd k-' + kind + '"><span class="lip"></span><span class="rg"><span class="face"><span class="lbl">' + esc(label) + '</span></span></span></button>';
}
/* Kit.card({ title, sub, html, buttons: [{ key, label, kind }] }) -> Promise(key) */
function card(o) {
  return new Promise(res => {
    const ov = el('div', 'ov');
    ov.innerHTML = '<div class="tint"></div><div class="card"><div class="rim"><div class="cfill">' +
      (o.title ? '<div class="ctitle">' + esc(o.title) + '</div>' : '') + (o.sub ? '<div class="csub">' + esc(o.sub) + '</div>' : '') +
      (o.html || '') + '<div class="btns">' + (o.buttons || []).map(b => btn(b.label, b.kind)).join('') + '</div></div></div></div>';
    stage.appendChild(ov);
    sfx('open', { vol: 0.5 });
    const bs = ov.querySelectorAll('.btns .sd');
    let gone = false;
    const close = key => {
      if (gone) return; gone = true; sfx('tap'); removeEventListener('keydown', kd);
      ov.classList.add('out'); setTimeout(() => { ov.remove(); res(key); }, 170);
    };
    const kd = e => { if (e.key === 'Enter' || e.key === ' ') { e.preventDefault(); close(o.buttons[0].key); } };
    bs.forEach((b, i) => { b.onclick = () => close(o.buttons[i].key); });
    addEventListener('keydown', kd);
    if (bs[0]) setTimeout(() => bs[0].focus({ preventScroll: true }), 50);
  });
}
/* Kit.intro({ title, sub, how: [[iconHTML, text], ...] }) -> Promise */
function intro(o) {
  const gear = '<svg viewBox="0 0 24 24"><path d="M5 17 12 7l7 10" fill="none" stroke="#8f3cf2" stroke-width="3.2" stroke-linecap="round" stroke-linejoin="round"/><path d="M5 12 12 2l7 10" fill="none" stroke="#ff5cc6" stroke-width="3.2" stroke-linecap="round" stroke-linejoin="round"/></svg>';
  o = Object.assign({}, o, { how: o.how.concat([[gear, 'No levels: it just keeps getting faster. Every 30 seconds you last, your score multiplier goes up (x2, x3 ...).']]) });
  const how = '<ul class="how">' + o.how.map(([ic, tx]) => '<li><span class="ic">' + ic + '</span><span>' + tx + '</span></li>').join('') + '</ul>';
  return card({ title: o.title, sub: o.sub, html: how, buttons: [{ key: 'play', label: 'PLAY', kind: 'gold' }] });
}
/* Kit.over({ title, stats: [[label, value]], sub }) -> Promise('again' | 'all'). Saves the best score. */
function over(o = {}) {
  pace.stop();
  o.stats = (o.stats || []).concat([['top speed', 'x' + pace.top]]);
  const isBest = best(score);
  sfx(isBest ? 'confetti' : 'timeUp');
  const html = '<div class="big">' + score + '</div>' + (isBest && score > 0 ? '<div class="newbest">New best!</div>' : '') +
    (o.stats ? '<div class="stats">' + o.stats.map(([l, v]) => '<div><b>' + esc(v) + '</b>' + esc(l) + '</div>').join('') + '</div>' : '');
  return card({ title: o.title || 'Game over', sub: o.sub, html, buttons: [{ key: 'again', label: 'PLAY AGAIN', kind: 'gold' }, { key: 'all', label: 'ALL IDEAS', kind: 'purple' }] })
    .then(k => { if (k === 'all') location.href = 'index.html'; return k; });
}

// ---- pop-ups
function float(text, x, y, color) {
  const m = /^\+(\d+)$/.exec(text); if (m && pace.gear > 1) text = '+' + (m[1] * pace.gear);
  const f = el('div', 'float'); f.textContent = text; f.style.left = x + 'px'; f.style.top = y + 'px';
  if (color) f.style.setProperty('--c', color);
  stage.appendChild(f); setTimeout(() => f.remove(), 1000);
}
/* Kit.burst(x, y, kind = 'heart' | 'star' | 'spark' | 'dot', n, opts { color, spread, size }) */
function burst(x, y, kind = 'spark', n = 10, o = {}) {
  const spread = o.spread || 120, size = o.size || 26;
  for (let i = 0; i < n; i++) {
    const p = el('div', 'part');
    const a = rand(0, Math.PI * 2), d = rand(spread * 0.4, spread);
    if (kind === 'dot') { p.style.width = p.style.height = size * rand(.4, 1) + 'px'; p.style.borderRadius = '50%'; p.style.background = o.color || pick(['#ff5cc6', '#ffd23a', '#8fc4f0', '#3ddc97', '#b48bff']); }
    else { p.innerHTML = ICON[kind]; p.style.width = p.style.height = size * rand(.7, 1.2) + 'px'; }
    p.style.setProperty('--x0', (x - size / 2) + 'px'); p.style.setProperty('--y0', (y - size / 2) + 'px');
    p.style.setProperty('--x1', (x - size / 2 + Math.cos(a) * d) + 'px'); p.style.setProperty('--y1', (y - size / 2 + Math.sin(a) * d - (o.up || 30)) + 'px');
    p.style.setProperty('--r', rand(-120, 120) + 'deg'); p.style.setProperty('--d', rand(.6, 1.1) + 's');
    stage.appendChild(p); setTimeout(() => p.remove(), 1200);
  }
}
function banner(text, sub, color, mini) {
  const b = el('div', 'banner' + (mini ? ' mini' : ''), '<b>' + esc(text) + '</b>' + (sub ? '<span>' + esc(sub) + '</span>' : ''));
  if (color) b.style.setProperty('--c', color);
  stage.appendChild(b); setTimeout(() => b.remove(), 1300);
}
function shakeEl(e) { e.classList.remove('shake'); void e.offsetWidth; e.classList.add('shake'); setTimeout(() => e.classList.remove('shake'), 420); }

// ---- the frame loop: fn(dt seconds, t seconds). Returns stop().
function loop(fn) {
  let last = performance.now(), on = true, t = 0;
  const f = now => { if (!on) return; const dt = Math.min(0.05, (now - last) / 1000); last = now; t += dt; fn(dt, t); requestAnimationFrame(f); };
  requestAnimationFrame(f);
  return () => { on = false; };
}

/* Kit.swipe(target, cb(dir: 'up' | 'down' | 'left' | 'right' | 'tap', point)) on pointers, plus the arrow keys and space */
function swipe(target, cb) {
  let s = null;
  target.addEventListener('pointerdown', e => { s = pt(e); s.t = performance.now(); s.done = false; });
  target.addEventListener('pointermove', e => {
    if (!s || s.done) return; const p = pt(e), dx = p.x - s.x, dy = p.y - s.y;
    if (Math.hypot(dx, dy) > 40) { s.done = true; cb(Math.abs(dx) > Math.abs(dy) ? (dx > 0 ? 'right' : 'left') : (dy > 0 ? 'down' : 'up'), s); }
  });
  target.addEventListener('pointerup', e => { if (s && !s.done) cb('tap', pt(e)); s = null; });
  target.addEventListener('pointercancel', () => { s = null; });
  addEventListener('keydown', e => {
    const d = { ArrowUp: 'up', ArrowDown: 'down', ArrowLeft: 'left', ArrowRight: 'right', ' ': 'tap' }[e.key];
    if (d && !document.querySelector('.ov')) { e.preventDefault(); cb(d, null); }
  });
}

window.Kit = {
  W, H, BASE, ROSTER, name, body, head, room, asset, ICON,
  start, pace, pt, sfx, setScore, addScore, get score() { return score; }, best, setHearts,
  card, intro, over, btn, float, burst, banner, shake: shakeEl, loop, swipe,
  rand, randi, pick, shuffle, clamp, lerp, dist, esc, el, wait,
  get stage() { return stage; },
};
})();
