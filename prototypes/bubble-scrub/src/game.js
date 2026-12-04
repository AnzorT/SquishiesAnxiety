// Bubble Scrub: the bathroom's game (2026-12-01, a playable sketch; not in the app). The point is each squishy's clean
// meter (the user: "the whole point of the game is to fill up the character clean meter"), so there are no levels and
// no stars: you pick who needs a bath (their meters shown, the dirty ones picked for you), and how dirty each one is
// comes from its meter (a little mud at 80 %; mud, earwax and a messy head near 0). Scrubbing each spot with the right
// tool fills the meter, the rinse with the shower tops it up to full. Each tool is taught by a tip the first time its
// dirt shows up; the wrong tool just makes them grumpy for a moment. Duchess is ticklish (her pink spot: slowly); on a
// bath of three or more the water cools (the hot tap glows). No clock (the user: "there is no need for a timer").
// Blitz is the coin mode and leaves the meters alone: dirty squishies keep arriving, faster as you go; three hearts (a
// wrong tool, a splash, cold water) and it's over when the line is full.
// The bathroom is the player's own at its renovation tier (the user: "the bathroom needs to match the room's texture
// level"): its walls, floor, ceiling and pieces drawn by the house (src/rooms: house-test kitchenbg, one per tier; in the
// app, the player's own bathroom), the tub's look by the tier too; the tub and shower are drawn here (art/*.svg,
// tools/unity/bedroom-test bathart). The squishies are the house's own rigs (RiveRig), the dirt sticks to each one's
// live nose (its rig's W points).
(() => {
  const S = document.getElementById('s'), BOX = document.getElementById('box');
  const NS = 'http://www.w3.org/2000/svg', BR = '#4a2a18';
  const $ = (t, c, p) => { const e = document.createElement(t); if (c) e.className = c; if (p) p.appendChild(e); return e; };
  const clamp = (v, a, b) => Math.max(a, Math.min(b, v)), lerp = (a, b, t) => a + (b - a) * t, ease = t => t * t * (3 - 2 * t);
  const calm = matchMedia('(prefers-reduced-motion: reduce)').matches;
  const ART = window.BATH_ART;
  const CAM = $('div', 'layer', S); CAM.style.cssText = 'z-index:1;transition:transform .55s cubic-bezier(.3,.7,.3,1)';
  const layer = (html, z, top) => { const d = $('div'); d.innerHTML = html; const e = d.firstElementChild; e.classList.add('layer'); e.style.zIndex = z; e.style.position = 'absolute'; e.style.left = e.style.top = '0'; (top ? S : CAM).appendChild(e); return e; };
  const svgLayer = (z, inner, top) => layer(`<svg xmlns="${NS}" viewBox="0 0 1170 540" width="1170" height="540">${inner || ''}</svg>`, z, top);

  // ---- the squad and their clean meters -----------------------------------------------------------------------------------
  // (in the app: the house's "c" need, the one the "smells bad" reminder is about; here a stand-in kept in the browser)
  const KEYS = ['mittens', 'nibbles', 'biscuit', 'duchess', 'bao'];
  const NAME = { mittens: 'Mittens', nibbles: 'Nibbles', biscuit: 'Biscuit', duchess: 'Duchess', bao: 'Bao' };
  const TICKLISH = { duchess: 1 }, NO_EARS = { bao: 1 };   // (Bao is a bun: no ears)
  // the earwax: from the rig's own ear point (W.earL / earR) in to the ear's middle, in its 0-100 box (R mirrored);
  // Biscuit's ears hang down by her cheeks
  const EAR_IN = { mittens: [6.4, 13], nibbles: [4.1, 5.3], biscuit: [0, -14.8], duchess: [7.1, 8.1] };
  const METER0 = { mittens: 0.42, nibbles: 0.78, biscuit: 0.16, duchess: 0.55, bao: 0.9 };
  let METER = Object.assign({}, METER0); try { Object.assign(METER, JSON.parse(localStorage.getItem('bubblescrub.clean') || '{}')); } catch (e) { /* none */ }
  const saveMeters = () => { try { localStorage.setItem('bubblescrub.clean', JSON.stringify(METER)); } catch (e) { /* full */ } };
  const meterCol = m => (m < 0.3 ? '#e0533d' : m < 0.6 ? '#f0a020' : '#4cae5c');
  // the tips, each shown the first time its moment comes
  const TIP = {
    mud: ['sponge', 'Mud! Scrub it off with the SPONGE.'],
    ear: ['swab', 'Earwax! Clean the ears with the EARS swab.'],
    head: ['shampoo', 'A messy head! Wash it with SHAMPOO.'],
    rinse: ['rinse', 'All scrubbed! Grab the SHOWER and rinse the suds off.'],
    tickle: [null, 'Duchess is ticklish! Scrub her pink spot slowly.'],
    cold: [null, 'The water’s getting cold. Tap the hot tap!'],
  };
  let SEEN = {}; try { SEEN = JSON.parse(localStorage.getItem('bubblescrub.tips') || '{}'); } catch (e) { /* none */ }
  const saveSeen = () => { try { localStorage.setItem('bubblescrub.tips', JSON.stringify(SEEN)); } catch (e) { /* full */ } };
  // the tools, and what each cleans
  const TOOLS = [{ id: 'sponge', name: 'SPONGE', kind: 'mud' }, { id: 'shampoo', name: 'SHAMPOO', kind: 'head' }, { id: 'swab', name: 'EARS', kind: 'ear' }, { id: 'rinse', name: 'RINSE', kind: 'foam' }];
  const TOOL_OF = { mud: 'sponge', head: 'shampoo', ear: 'swab' }, WORD = { sponge: 'sponge', shampoo: 'shampoo', swab: 'ear swab', rinse: 'shower' };
  const ICON = {
    sponge: `<rect x="-15" y="-10" width="30" height="20" rx="6" fill="#ffe36e" stroke="${BR}" stroke-width="2.4"/><rect x="-15" y="4" width="30" height="6" rx="3" fill="#7fcf7a" stroke="${BR}" stroke-width="2"/><circle cx="-6" cy="-3" r="1.8" fill="#e0b53a"/><circle cx="3" cy="-5" r="1.8" fill="#e0b53a"/><circle cx="8" cy="0" r="1.6" fill="#e0b53a"/>`,
    shampoo: `<rect x="-9" y="-12" width="18" height="24" rx="5" fill="#ff9ec4" stroke="${BR}" stroke-width="2.4"/><rect x="-4" y="-18" width="8" height="7" fill="#fff" stroke="${BR}" stroke-width="2"/><circle cx="8" cy="-16" r="4" fill="#fff" stroke="#9fd8f0" stroke-width="1.5"/>`,
    swab: `<path d="M-12 10L12 -10" stroke="#fff" stroke-width="5" stroke-linecap="round"/><path d="M-12 10L12 -10" stroke="${BR}" stroke-width="1.4"/><ellipse cx="-12" cy="10" rx="6" ry="5" fill="#fff" stroke="${BR}" stroke-width="2"/><ellipse cx="12" cy="-10" rx="6" ry="5" fill="#fff" stroke="${BR}" stroke-width="2"/>`,
    rinse: `<g transform="rotate(-30)"><rect x="-4" y="0" width="8" height="18" rx="3" fill="#dfe8ec" stroke="${BR}" stroke-width="2"/><ellipse cy="-2" rx="14" ry="7" fill="#dfe8ec" stroke="${BR}" stroke-width="2.2"/></g><path d="M4 10v6M10 8v6M-2 12v6" stroke="#5ab0d8" stroke-width="2.6" stroke-linecap="round"/>`,
  };

  // ---- the room's layers -------------------------------------------------------------------------------------------------
  const roomImg = $('img', 'layer', CAM); roomImg.alt = ''; roomImg.style.cssText = 'z-index:0;position:absolute;left:0;top:0;width:1170px;height:540px';
  const showerHead = layer(ART.shower, 1).querySelector('#showerHead'); layer(ART.tubBack, 2);
  const crl = $('div', 'layer', CAM); crl.style.cssText = 'z-index:3;position:absolute;left:0;top:0';               // the squishies (in the tub, on the mat, done)
  // the dirt's soft edges: gradients (a blur filter on every smudge, redrawn every frame, was too slow for a phone)
  const SOFT = ['#9a6a3c', '#6e4422', '#d08a1a', '#8a5410', '#8a6440'];
  const spotL = svgLayer(4); spotL.style.mixBlendMode = 'multiply';    // the earwax, riding each ear (the room's units)
  spotL.innerHTML = '<defs>' + SOFT.map(c => `<radialGradient id="bsS${c.slice(1)}"><stop offset="0" stop-color="${c}"/><stop offset=".5" stop-color="${c}" stop-opacity=".85"/><stop offset="1" stop-color="${c}" stop-opacity="0"/></radialGradient>`).join('') + '</defs>';
  // the face's own layers (the user's phone: the dirt, suds and shampoo were redrawn every frame, about 10 fps on a mid
  // phone): everything on the face is drawn once, in the face's units (100 = the space between its eyes, from their
  // middle), and each layer is moved as a whole every frame by a CSS matrix, which the GPU does without redrawing it
  const faceLayer = blend => { const d = $('div', '', CAM); d.style.cssText = `position:absolute;left:0;top:0;width:1px;height:1px;z-index:4;transform-origin:0 0;will-change:transform;pointer-events:none;${blend ? 'mix-blend-mode:multiply;' : ''}`; d.innerHTML = `<svg xmlns="${NS}" width="1" height="1" style="position:absolute;left:0;top:0;overflow:visible"></svg>`; return d; };
  const faceDirtL = faceLayer(true), faceTopL = faceLayer(false);   // the dirt (multiplied into the fur); the shampoo, suds and marks
  const front = layer(ART.tubFront, 5); layer(ART.taps, 6);
  const matL = svgLayer(6);                                             // the bath mat the line waits on
  // the bathroom's tier: its picture, and the tub to match (1 the chipped cast-iron clawfoot ... 5 burgundy and gold)
  const TUBS = {
    1: { e: ['#f4efe2', '#e6dcc8', '#cdbfa3'], stripe: '#b8733a', feet: ['#a9a49a', '#6f6a60'] },
    2: { e: ['#ffffff', '#eef5f8', '#d4e2ea'], stripe: '#9fd8f0', feet: ['#ffffff', '#9fb2bc'] },
    3: { e: ['#fbfaf6', '#efede7', '#d9d6cd'], stripe: '#d9d6cd', feet: ['#e9e6de', '#bdb8ad'] },
    4: { e: ['#ecc48c', '#d6a462', '#b07a3c'], stripe: '#8a5a2b', feet: ['#d6a462', '#8a5a2b'] },
    5: { e: ['#a8284e', '#8a1f3d', '#5a0f25'], stripe: '#ffd23d', feet: ['#ffe39a', '#d99a2b'] },
  };
  let tier = 2; try { tier = +(localStorage.getItem('bubblescrub.tier') || 2) || 2; } catch (e) { /* none */ }
  function setTier(t) {
    const have = Object.keys(window.BATH_ROOMS || {}).map(Number); tier = clamp(t | 0, 1, 5); if (have.length && have.indexOf(tier) < 0) tier = have[have.length - 1]; try { localStorage.setItem('bubblescrub.tier', tier); } catch (e) { /* none */ }
    roomImg.src = (window.BATH_ROOMS || {})[tier] || '';
    const T0 = TUBS[tier];
    document.querySelectorAll('#s linearGradient[id="enamel"]').forEach(gr => gr.querySelectorAll('stop').forEach((st, i) => st.setAttribute('stop-color', T0.e[Math.min(i, 2)])));
    document.querySelectorAll('#s linearGradient[id="gold"]').forEach(gr => gr.querySelectorAll('stop').forEach((st, i) => st.setAttribute('stop-color', T0.feet[Math.min(i, 1)])));
    front.querySelectorAll('path[stroke="#ffb3c8"], path[data-stripe]').forEach(pth => { pth.setAttribute('data-stripe', 1); pth.setAttribute('stroke', T0.stripe); });
  }
  const crl2 = $('div', 'layer', CAM); crl2.style.cssText = 'z-index:7;position:absolute;left:0;top:0';             // the ones on the floor (in front of the tub's shadow)
  const mudL = svgLayer(8); mudL.style.mixBlendMode = 'multiply';      // a little mud on the ones waiting on the mat
  const fx = svgLayer(9);                                               // sparkles, drops, words, the tool in your hand
  const hud = svgLayer(40, '', true);
  const tray = $('div', '', S); tray.id = 'tray';
  const g = (p, html) => { const e = document.createElementNS(NS, 'g'); if (html) e.innerHTML = html; p.appendChild(e); return e; };
  const fxs = fx.firstElementChild || fx, hs = hud.firstElementChild || hud, ft = faceTopL.firstChild;
  const spotG = g(faceDirtL.firstChild), earG = g(spotL), gelG = g(ft), foamG = g(ft), tkG = g(ft), sparkG = g(fxs), dropG = g(fxs), popG = g(fxs), handG = g(fxs);

  // ---- sounds (made here; nothing loads) ------------------------------------------------------------------------------------
  const snd = (() => {
    let A = null, out, noise, muted = false;
    const on = () => {
      if (!A) { const C = window.AudioContext || window.webkitAudioContext; if (!C) return; A = new C(); out = A.createGain(); out.gain.value = muted ? 0 : 0.9; out.connect(A.destination); noise = A.createBuffer(1, A.sampleRate, A.sampleRate); const d = noise.getChannelData(0); for (let i = 0; i < d.length; i++) d[i] = Math.random() * 2 - 1; }
      if (A.state === 'suspended') A.resume().catch(() => {});
    };
    const env = (gn, t, a, v, d) => { gn.gain.setValueAtTime(0.0001, t); gn.gain.linearRampToValueAtTime(v, t + a); gn.gain.exponentialRampToValueAtTime(0.0001, t + a + d); };
    const tone = (f, t, d, v, type, f2) => { const o = A.createOscillator(), gn = A.createGain(); o.type = type || 'sine'; o.frequency.setValueAtTime(f, t); if (f2) o.frequency.exponentialRampToValueAtTime(f2, t + d); env(gn, t, 0.006, v, d); o.connect(gn); gn.connect(out); o.start(t); o.stop(t + d + 0.1); };
    const puff = (t, d, v, freq, type, q, f2) => { const s = A.createBufferSource(), f = A.createBiquadFilter(), gn = A.createGain(); s.buffer = noise; s.loop = true; f.type = type || 'lowpass'; f.frequency.setValueAtTime(freq, t); if (f2) f.frequency.exponentialRampToValueAtTime(f2, t + d); f.Q.value = q || 0.7; env(gn, t, 0.004, v, d); s.connect(f); f.connect(gn); gn.connect(out); s.start(t); s.stop(t + d + 0.1); };
    const ok = () => A && !muted, now = () => A.currentTime;
    return {
      on, get muted() { return muted; }, mute(m) { muted = m; if (out) out.gain.value = m ? 0 : 0.9; },
      squeak() { if (!ok()) return; const f = 1100 + Math.random() * 500; tone(f, now(), 0.07, 0.05, 'sine', f * 1.35); },
      scrub() { if (!ok()) return; puff(now(), 0.09, 0.08, 2400 + Math.random() * 1200, 'bandpass', 1.4); },
      squirt() { if (!ok()) return; puff(now(), 0.13, 0.12, 1100, 'lowpass', 2.5, 320); tone(560, now(), 0.09, 0.04, 'sine', 240); },
      fizz() { if (!ok()) return; for (let i = 0; i < 4; i++) tone(1800 + Math.random() * 1600, now() + i * 0.03, 0.03, 0.02, 'sine'); },
      clean() { if (!ok()) return; [0, 4, 7, 12].forEach((s, i) => tone(880 * Math.pow(2, s / 12), now() + i * 0.06, 0.2, 0.09, 'triangle')); },
      grump() { if (!ok()) return; tone(180, now(), 0.22, 0.12, 'sawtooth', 120); tone(150, now() + 0.1, 0.2, 0.08, 'sawtooth', 110); },
      giggle() { if (!ok()) return; const b = 700 + Math.random() * 300; for (let i = 0; i < 4; i++) tone(b * (1 + i * 0.08), now() + i * 0.07, 0.06, 0.05, 'triangle', b * 1.3); },
      splash() { if (!ok()) return; puff(now(), 0.45, 0.32, 900, 'lowpass', 0.7, 300); puff(now() + 0.05, 0.25, 0.12, 3000, 'bandpass', 1); },
      rinse() { if (!ok()) return; puff(now(), 0.16, 0.05, 5000, 'highpass', 0.6); },
      plop() { if (!ok()) return; tone(420, now(), 0.12, 0.12, 'sine', 160); puff(now(), 0.2, 0.15, 700, 'lowpass', 0.7, 250); },
      tap() { if (!ok()) return; tone(720, now(), 0.06, 0.1, 'triangle', 980); },
      warm() { if (!ok()) return; puff(now(), 0.8, 0.12, 600, 'lowpass', 0.6, 1200); },
      shiver() { if (!ok()) return; for (let i = 0; i < 5; i++) tone(260 + (i % 2) * 40, now() + i * 0.05, 0.04, 0.04, 'square'); },
      star(i) { if (!ok()) return; tone(784 * Math.pow(2, i * 4 / 12), now(), 0.35, 0.14, 'triangle'); },
      coins() { if (!ok()) return; for (let i = 0; i < 5; i++) tone(1320 + i * 110, now() + i * 0.06, 0.12, 0.06, 'triangle', 1760 + i * 110); },
      bad() { if (!ok()) return; [0, -3, -8].forEach((s, i) => tone(392 * Math.pow(2, s / 12), now() + i * 0.16, 0.3, 0.14, 'sawtooth')); },
    };
  })();

  // ---- the squishies ------------------------------------------------------------------------------------------------------
  // where they stand (their feet): in the tub, waiting in line on the mat (left, the front one by the tub), done (right)
  const SEAT = { x: 585, y: 394, s: 300 }, MAT = i => ({ x: 252 - i * 50, y: 498 - (i % 2) * 6, s: 80 }), DONE = i => ({ x: 908 + (i % 5) * 36, y: 512 - (i % 2) * 6, s: 70 });
  const LINE = 4;   // the mat holds four
  const CR = {};
  function creature(key) {
    if (CR[key]) return CR[key];
    const el = $('div', 'cr', crl); el.innerHTML = '<div></div>';
    let rig = null; try { rig = window.RiveRig.mount(el.lastChild, key, { fidgets: false, look: 3 }); } catch (e) { console.warn('rig', key, e); }
    return (CR[key] = { key, el, rig, x: 0, y: 0, s: 80, hop: null, mud: g(mudL) });
  }
  const ext = (c, o) => { try { c.rig && c.rig.ext(o); } catch (e) { /* none */ } };
  const play = (c, m) => { try { c.rig && c.rig.play(m); } catch (e) { /* none */ } };
  function put(c, p, parent) { c.x = p.x; c.y = p.y; c.s = p.s; if (parent && c.el.parentNode !== parent) parent.appendChild(c.el); draw(c); }
  function draw(c, dx, dy) { c.ox = c.x - c.s / 2 + (dx || 0); c.oy = c.y - 0.93 * c.s + (dy || 0); c.el.style.transform = `translate(${c.ox.toFixed(1)}px,${c.oy.toFixed(1)}px) scale(${(c.s / 100).toFixed(4)})`; }
  // the head as it's drawn this frame (its box in the rig's own 0-100 units): the dirt, the suds and the shampoo stick to
  // it, so they follow every wiggle, shake and squash (the rig redraws its shapes each frame; its named W points stay at
  // rest). Bao is all head: its body.
  function headOf(c) {
    if (!c.headEl || !c.headEl.isConnected) { const svg = c.el.querySelector('svg'); c.headEl = svg && (svg.querySelector('[id^=pghead]') || bodyOf(c)); }
    let bb = null; try { bb = c.headEl && c.headEl.getBBox(); } catch (e) { /* not drawn yet */ }
    return bb && bb.width > 1 ? { x: bb.x, y: bb.y, w: bb.width, h: bb.height } : null;
  }
  // what things on the squishy ride on, each frame, as drawn (the user: the dirt didn't follow the body in the
  // animation; in a splash the face slides across the head as it turns): 'face' from its two eyes (where they are, the
  // way they tilt, how far apart; up and down by the head's height), 'earL' / 'earR' each ear's own shape (a floppy one
  // swinging); each { o, ax, ay } in the rig's 0-100 units, ax and ay square to each other
  function framesOf(c) {
    const svg = c.el.querySelector('svg'), fr = Object.assign({}, c.fr); if (!svg) return fr;
    if (!c.eyeEls || c.eyeEls.length < 2 || !c.eyeEls.every(e => e.isConnected)) c.eyeEls = [...svg.querySelectorAll('[fill^="url(#ey"]')];
    if (c.eyeEls.length >= 2) {
      const P = c.eyeEls.map(e => { const b = e.getBBox(); return [b.x + b.width / 2, b.y + b.height / 2]; }).sort((a, b) => a[0] - b[0]), A = P[0], B = P[P.length - 1];
      const ax = [B[0] - A[0], B[1] - A[1]], n = Math.hypot(ax[0], ax[1]);
      if (n > 2) fr.face = { o: [(A[0] + B[0]) / 2, (A[1] + B[1]) / 2], ax, ay: [-ax[1], ax[0]] };
    }
    if (!fr.face) { const hb = headOf(c); if (hb) fr.face = { o: [hb.x + hb.w / 2, hb.y + hb.h * 0.55], ax: [hb.w * 0.35, 0], ay: [0, hb.w * 0.35] }; }
    if (c.spots && c.spots.some(s => s.kind === 'ear' && s.hp > 0)) for (const side of ['L', 'R']) {
      let el = c['ear' + side + 'El']; if (!el || !el.isConnected) el = c['ear' + side + 'El'] = svg.querySelector(`[id^=pgear${side}]`);
      let b = null; try { b = el && el.getBBox(); } catch (e) { /* none */ }
      if (b && b.width > 0.5) fr['ear' + side] = { o: [b.x + b.width / 2, b.y + b.height / 2], ax: [b.width, 0], ay: [0, b.height] };
    }
    return fr;
  }
  // a point in the rig's units to (u, v) on one of those, and a stage point; and back to the stage
  const locB = (c, key, bx, by) => { const F = c.fr[key] || c.fr.face, x = bx - F.o[0], y = by - F.o[1]; return [(x * F.ax[0] + y * F.ax[1]) / (F.ax[0] * F.ax[0] + F.ax[1] * F.ax[1]), (x * F.ay[0] + y * F.ay[1]) / (F.ay[0] * F.ay[0] + F.ay[1] * F.ay[1])]; };
  const loc = (c, key, x, y) => { const k = c.s / 100; return locB(c, key, (x - c.ox) / k, (y - c.oy) / k); };
  const glob = (c, key, u, v) => { const F = c.fr[key] || c.fr.face, k = c.s / 100; return [c.ox + (F.o[0] + u * F.ax[0] + v * F.ay[0]) * k, c.oy + (F.o[1] + u * F.ax[1] + v * F.ay[1]) * k]; };
  // the face's units (X, Y) to the stage and back; the stage px in one face unit
  const toFace = (c, x, y) => { const [u, v] = loc(c, 'face', x, y); return [u * 100, v * 100]; };
  const fromFace = (c, X, Y) => glob(c, 'face', X / 100, Y / 100);
  const faceScale = c => Math.hypot(c.fr.face.ax[0], c.fr.face.ax[1]) * c.s / 10000;
  // the face's layers onto the face as drawn this frame (one matrix for both; the GPU moves them)
  function placeFace(c) {
    const F = c.fr && c.fr.face; if (!F) return; const k = c.s / 10000;
    const m = `matrix(${(F.ax[0] * k).toFixed(4)},${(F.ax[1] * k).toFixed(4)},${(F.ay[0] * k).toFixed(4)},${(F.ay[1] * k).toFixed(4)},${(c.ox + F.o[0] * c.s / 100).toFixed(1)},${(c.oy + F.o[1] * c.s / 100).toFixed(1)})`;
    if (m !== placeFace.m) faceDirtL.style.transform = faceTopL.style.transform = placeFace.m = m;
  }
  // its body: the rig's biggest group (named once, named again if the rig ever rebuilds it)
  function bodyOf(c) {
    if (c.body && c.body.isConnected) return c.body;
    const svg = c.el.querySelector('svg'); if (!svg) return null;
    let best = null; for (const e of svg.children) if (e.tagName === 'g' && (!best || e.children.length > best.children.length)) best = e;
    if (best) { best.id = best.id || 'bsBody-' + c.key; c.body = best; }
    return best;
  }
  function hop(c, to, ms, done, parent) { c.hop = { fx: c.x, fy: c.y, fs: c.s, to, t: 0, ms, done, parent }; }
  // a point of the rig's own (its W: head, nose...) in stage px, else a fallback on its 0-100 box
  function pt(c, name, fb) {
    const W = c.rig && c.rig._I && c.rig._I.W; const p = W && W[name];
    const bx = p && isFinite(p[0]) ? p[0] : fb[0], by = p && isFinite(p[1]) ? p[1] : fb[1];
    return [c.x - c.s / 2 + bx * c.s / 100, c.y - 0.93 * c.s + by * c.s / 100];
  }

  // ---- the spots ----------------------------------------------------------------------------------------------------------
  // each one where it sits on the squishy, in its 0-100 box from one of its rig's own points (W: nose, earL, earR); a head
  // spot goes up from the nose by a share of the squishy's own nose-to-top height (its D)
  const PLACES = {
    head: [['nose', 0, -0.68, 1]],
    mud: [['nose', -18, -3], ['nose', 18, -3], ['nose', 0, -15], ['nose', -10, 9], ['nose', 11, 9], ['nose', -13, -21], ['nose', 13, -21]],
  };
  const earPlaces = k => { const e = EAR_IN[k] || [5, 10]; return [['earL', e[0], e[1]], ['earR', -e[0], e[1]]]; };
  const FB = { head: [50, 14], nose: [50, 50], earL: [27, 14], earR: [73, 14] };
  // the dirt sits in the fur (the user: the mess "looks like it's not part of the face, just simple bits"): soft-edged
  // smudges with no outline, drawn multiplied onto the squishy (its own fur colour shows through, darker), flecks round
  // the edge; earwax a waxy smear in the ear; a messy head a patch of matted, clumped fur (and the stink over it)
  const rng = seed => { let a = seed; return () => (a = (a * 16807) % 2147483647) / 2147483647; };
  const blobs = (r, rn, col, n, op) => { let p = ''; for (let i = 0; i < n; i++) { const t = rn() * 6.283, d = r * 0.45 * Math.sqrt(rn()), cx = Math.cos(t) * d, cy = Math.sin(t) * d * 0.8, rx = r * (0.55 + 0.4 * rn()), ry = rx * (0.55 + 0.4 * rn()); p += `<ellipse cx="${cx.toFixed(1)}" cy="${cy.toFixed(1)}" rx="${rx.toFixed(1)}" ry="${ry.toFixed(1)}" transform="rotate(${(rn() * 180).toFixed(0)} ${cx.toFixed(1)} ${cy.toFixed(1)})" fill="url(#bsS${col.slice(1)})" opacity="${(op * (0.75 + 0.3 * rn())).toFixed(2)}"/>`; } return p; };
  const flecks = (r, rn, col, n) => { let p = ''; for (let i = 0; i < n; i++) { const t = rn() * 6.283, d = r * (0.8 + 0.55 * rn()); p += `<circle cx="${(Math.cos(t) * d).toFixed(1)}" cy="${(Math.sin(t) * d * 0.85).toFixed(1)}" r="${(r * (0.05 + 0.07 * rn())).toFixed(2)}" fill="${col}" opacity="${(0.45 + 0.35 * rn()).toFixed(2)}"/>`; } return p; };
  const mudSvg = (r, seed) => { const rn = rng(seed); return `<g>${blobs(r, rn, '#9a6a3c', 6, 0.6)}${blobs(r * 0.55, rn, '#6e4422', 3, 0.55)}</g>${flecks(r, rn, '#7a4c26', 7)}`; };
  const SPOT_SVG = {
    mud: (r, s) => mudSvg(r, s),
    ear: (r, s) => { const rn = rng(s); return `<g>${blobs(r, rn, '#d08a1a', 5, 0.9)}${blobs(r * 0.55, rn, '#8a5410', 3, 0.75)}</g>${flecks(r * 0.9, rn, '#a8701c', 4)}`; },
    head: (r, s) => {
      // matted fur: a grubby patch, tufts of it clumped and sticking up every which way, and the stink over it
      const rn = rng(s); let p = '';
      for (let i = 0; i < 6; i++) { const x = (i / 5 - 0.5) * r * 1.5 + (rn() - 0.5) * r * 0.2, y = -r * 0.1 + Math.abs(i / 5 - 0.5) * r * 0.5, k = r * (0.42 + 0.22 * rn()), w = r * (0.13 + 0.05 * rn()), bend = (i / 5 - 0.5) * r * 0.9 + (rn() - 0.5) * r * 0.3;
        p += `<path d="M${(x - w).toFixed(1)} ${y.toFixed(1)}Q${(x + bend * 0.3).toFixed(1)} ${(y - k * 0.6).toFixed(1)} ${(x + bend).toFixed(1)} ${(y - k).toFixed(1)}Q${(x + bend * 0.2 + w).toFixed(1)} ${(y - k * 0.45).toFixed(1)} ${(x + w).toFixed(1)} ${y.toFixed(1)}Z" fill="#6e4a2a" opacity="${(0.5 + 0.2 * rn()).toFixed(2)}"/>`; }
      return `<g>${blobs(r * 1.05, rn, '#8a6440', 6, 0.55)}</g>${p}${flecks(r, rn, '#6b4320', 6)}`;
    },
  };
  // the stink over a messy head (in the air above it; not multiplied into the fur)
  const STINK_SVG = r => `<path d="M${-r * 0.35} ${-r * 1.3}q-5-7 0-14q5-7 0-14M${r * 0.3} ${-r * 1.4}q-5-7 0-14q5-7 0-14" stroke="#7fae3c" stroke-width="2.6" fill="none" stroke-linecap="round" opacity=".85"/>`;
  // Duchess's ticklish spot: pink wiggles round it
  const TICKLE_SVG = r => `<g><circle r="${r + 10}" fill="none" stroke="#ff7eb3" stroke-width="3" stroke-dasharray="5 6"/><path d="M${-r - 24} ${-r}q4-7 8 0t8 0M${r + 8} ${-r - 8}q4-7 8 0t8 0M${r + 6} ${r + 12}q4-7 8 0t8 0" stroke="#ff5ea0" stroke-width="3" fill="none" stroke-linecap="round"/></g>`;

  // ---- the game ---------------------------------------------------------------------------------------------------------------
  let L = null, mode = 'home', tool = 'sponge', cur = null, queue = [], done = [], away = [], T = 0, hearts = 0, coldT = 0, temp = 80, score = 0, mistakes = 0, cleaned = 0, spotsDone = 0, combo = 0, bestCombo = 0;
  let foam = [], rinseNeed = false, rinse0 = 1, finishing = 0, tickleAt = 0, shiverAt = 0, endAt = 0, endHow = '', run = 0;
  let before = {}, arriveT = 0, gap = 11, hint = null, hintUntil = 0, tip = null, tipQ = [], picks = null;
  let SAVE = {}; try { SAVE = JSON.parse(localStorage.getItem('bubblescrub.v1') || '{}'); } catch (e) { /* none */ }
  const save = () => { try { localStorage.setItem('bubblescrub.v1', JSON.stringify(SAVE)); } catch (e) { /* full */ } };
  let seed = 1; const rnd = () => (seed = (seed * 16807) % 2147483647) / 2147483647;

  // how dirty one is (0 clean ... 1 filthy): from its clean meter; in Blitz, a little dirtier as it goes
  function dirtOf(k) { return L && L.blitz ? clamp(0.3 + 0.04 * cleaned + rnd() * 0.35, 0.3, 0.95) : clamp(1 - (METER[k] == null ? 0.5 : METER[k]), 0.05, 1); }
  // its spots: mud always, earwax when it's grubby, a messy head when it's filthy; more the dirtier
  function newSpots(c) {
    const dirt = c.dirt = dirtOf(c.key), kinds = ['mud'];
    if (dirt >= 0.4 && !NO_EARS[c.key]) kinds.push('ear');
    if (dirt >= 0.62) kinds.push('head');
    const n = clamp(Math.round(dirt * 6), kinds.length, 6), places = { head: PLACES.head, mud: PLACES.mud, ear: earPlaces(c.key) }, out = [], used = {};
    const want = kinds.slice(); while (want.length < n) want.push(kinds[Math.floor(rnd() * kinds.length)]);
    const W = c.rig && c.rig._I && c.rig._I.W, nz = (W && W.nose) || [50, 52], eyes = ['eyeL', 'eyeR'].map(e => (W && W[e] ? [W[e][0] - nz[0], W[e][1] - nz[1]] : [e === 'eyeL' ? -12 : 12, -7]));
    for (let k of want) {
      if (!places[k].some((p, i) => !used[k + i])) k = 'mud';   // (no room left for that kind: mud)
      const P = places[k], free = P.filter((p, i) => !used[k + i]); if (!free.length) continue;
      const i = P.indexOf(free[Math.floor(rnd() * free.length)]); used[k + i] = 1;
      let [anchor, dx, dy, rel] = P[i];
      // (not over an eye: pushed out from the rig's own eye points)
      if (anchor === 'nose' && !rel) for (const e of eyes) { const vx = dx - e[0], vy = dy - e[1], d = Math.hypot(vx, vy); if (d < 12) { const q = 12 / Math.max(d, 0.5); dx = e[0] + vx * q; dy = e[1] + vy * q; } }
      out.push({ kind: k, anchor, dx, dy, rel, r: k === 'ear' ? 12 : k === 'head' ? 19 : 14 + dirt * 6 + rnd() * 3, hp: 100, seed: 1 + Math.floor(rnd() * 9999), x: 0, y: 0, el: null, tickle: false });
    }
    if (TICKLISH[c.key]) { const m = out.find(s => s.kind === 'mud') || out[0]; if (m) m.tickle = true; }
    return out;
  }
  // a bath: the picked ones, dirtiest first (Bath Time); or Blitz
  function begin(kind, keys) {
    run++; const bz = kind === 'blitz';
    L = bz ? { name: 'Bath Blitz', blitz: 1, temp: 1, squad: KEYS.slice() } : { name: 'Bath Time', temp: keys.length >= 3 ? 0.35 + 0.3 * (keys.length - 3) : 0, squad: keys.slice() };
    mode = 'play'; seed = 7 + (Date.now() % 100000);
    T = 0; hearts = bz ? 3 : 0; coldT = 0; temp = 82; score = 0; mistakes = 0; cleaned = 0; spotsDone = 0; combo = 0; bestCombo = 0; endAt = 0; tool = 'sponge'; hint = null; tip = null; tipQ = [];
    for (const k in CR) { CR[k].el.style.visibility = 'hidden'; CR[k].mud.innerHTML = ''; CR[k].hop = null; }
    demoC = null; done = []; away = []; cur = null; foam.forEach(f => f.el.remove()); foam = []; clearGel(); clearSpots(); sparkG.innerHTML = ''; popG.innerHTML = ''; before = {};
    if (bz) { const sh = KEYS.slice().sort(() => rnd() - 0.5); queue = sh.slice(0, 2); away = sh.slice(2); gap = 11; arriveT = 9; }
    else { queue = keys.slice().sort((a, b) => METER[a] - METER[b]); queue.forEach(k => { before[k] = METER[k]; }); }
    queue.forEach((k, j) => { const c = creature(k); c.el.style.visibility = ''; c.spots = newSpots(c); put(c, MAT(j), crl2); ext(c, { frown: 0.25, smile: -0.2, close: 0 }); dressMud(c); });
    show(null); drawTray(); drawMat(); big(bz ? 'BATH BLITZ!' : 'BATH TIME!', 1.2); next();
  }
  // the next one hops in from the mat
  function next() {
    cur = null; rinseNeed = false; finishing = 0; hint = null; swabDirt = 0;
    if (!queue.length) { if (L.blitz) { if (!away.length) return; arrive(); } else return end('clean'); }
    const k = queue.shift(), c = creature(k), r = run; c.mud.innerHTML = '';
    queue.forEach((q, j) => hop(CR[q], MAT(j), 380, null));
    hop(c, SEAT, 700, () => { if (r !== run) return; cur = c; snd.plop(); splash(585, 330, 10); ext(c, { frown: 0.3, smile: -0.25 }); buildSpots(c); tipsFor(c); }, crl);
    drawMat();
  }
  // Blitz: one more dirty one arrives at the end of the line (from those away)
  function arrive() {
    const k = away.splice(Math.floor(rnd() * away.length), 1)[0], c = creature(k);
    c.spots = newSpots(c); c.el.style.visibility = ''; c.hop = null; put(c, { x: -70, y: 500, s: 80 }, crl2); ext(c, { frown: 0.25, smile: -0.2, close: 0 }); dressMud(c);
    queue.push(k); hop(c, MAT(queue.length - 1), 650, null); snd.plop(); drawMat();
  }
  function dressMud(c) { // a little mud on the ones waiting
    c.mud.innerHTML = c.spots.slice(0, 3).map((s, i) => `<g data-i="${i}">${mudSvg(6 + (i % 2) * 2, s.seed)}</g>`).join('');
  }
  // its height from the nose to the top of its head (ears included), measured on its drawing once
  function height(c) {
    if (c.D) return c.D;
    let top = 14; try { const svg = c.el.querySelector('svg'); const bb = svg && svg.getBBox(); if (bb && bb.height > 10) top = bb.y; } catch (e) { /* none */ }
    const W = c.rig && c.rig._I && c.rig._I.W, ny = W && W.nose ? W.nose[1] : 54;
    return (c.D = clamp(ny - top, 24, 56));
  }
  function buildSpots(c) {
    height(c); clearSpots();
    c.spots.forEach(s => { s.placed = false; s.el = g(s.kind === 'ear' ? earG : spotG, `<g class="d">${SPOT_SVG[s.kind](s.r, s.seed)}</g>`); s.el.setAttribute('transform', 'scale(0)'); s.d = s.el.firstChild; s.tk = s.tickle ? g(tkG, TICKLE_SVG(s.r)) : null; s.st = s.kind === 'head' ? g(tkG, STINK_SVG(s.r)) : null; });
  }
  function clearSpots() { spotG.innerHTML = ''; earG.innerHTML = ''; tkG.innerHTML = '';
  }
  function end(how) {
    if (endAt) return; endAt = T + (how === 'clean' ? 0.9 : 0.6); endHow = how; tip = null; tipQ = [];
    if (how === 'clean') { big('ALL CLEAN!', 1.4, '#9fe0f8'); snd.clean(); }
    else if (how === 'hearts') { big('BATH’S OVER!', 1.4, '#ffb3a8'); snd.bad(); }
    else if (how === 'line') { big('TOO MANY WAITING!', 1.6, '#ffb3a8'); snd.bad(); }
  }
  // an oops (Blitz: a heart): a wrong tool, a splash, cold water
  const OOPS = []; function oops(why) { OOPS.push(why + "@" + T.toFixed(1)); mistakes++; combo = 0; if (L.blitz && hearts > 0) { hearts--; heartPop = 1; if (hearts <= 0) end('hearts'); } }
  let heartPop = 0;
  // the one in the tub: its clean meter now (from where it started to 90 % as the spots go, the rinse the rest)
  function meterOf(c) {
    if (!c || !c.spots) return 0;
    if (finishing) return 1;
    if (rinseNeed) return lerp(0.9, 1, clamp(1 - foam.filter(x => !x.gone).length / rinse0, 0, 1));
    const prog = c.spots.length ? c.spots.reduce((a, s) => a + (100 - s.hp), 0) / (c.spots.length * 100) : 1;
    return lerp(1 - c.dirt, 0.9, prog);
  }

  // ---- the tips: each the first time its moment comes, one at a time, its tool pulsing ---------------------------------------
  function tipOnce(k) { if (SEEN[k] || (tip && tip.k === k) || tipQ.indexOf(k) >= 0) return; tipQ.push(k); }
  function tipsFor(c) { for (const k of ['mud', 'ear', 'head']) if (c.spots.some(s => s.kind === k)) tipOnce(k); if (TICKLISH[c.key]) tipOnce('tickle'); }
  function tipDone(k, after) { if (tip && tip.k === k) tip.until = Math.min(tip.until, T + (after || 0.6)); }
  function tipFits(k) {
    if (k === 'rinse') return rinseNeed && !finishing;
    if (k === 'cold') return L.temp && temp < 55;
    if (k === 'tickle') return cur.spots.some(s => s.tickle && s.hp > 0);
    return !rinseNeed && cur.spots.some(s => s.kind === k && s.hp > 0);
  }
  function stepTip() {
    if (tip && T > tip.until) { SEEN[tip.k] = 1; saveSeen(); tip = null; }
    while (!tip && tipQ.length && cur && !endAt) { const k = tipQ.shift(); if (!SEEN[k] && tipFits(k)) tip = { k, t0: T, until: T + 9 }; }
  }
  // the tool to pulse: the tip's, the rinse when it's time, the right one after a wrong one
  function hintTool() {
    if (mode !== 'play') return null;
    if (tip && TIP[tip.k][0] && tool !== TIP[tip.k][0]) return TIP[tip.k][0];
    if (rinseNeed && tool !== 'rinse') return 'rinse';
    if (hint && T < hintUntil && tool !== hint) return hint;
    return null;
  }

  // ---- your finger ---------------------------------------------------------------------------------------------------------
  let down = false, px = 0, py = 0, lx = 0, ly = 0, rubbed = 0, speed = 0, over = false, touchWrong = false, touchCleaned = false, wrongRub = 0, touchT0 = 0, ptrType = 'mouse';
  const TAP = { x: 328, y: 312 }, HOOK = { x: 866, y: 150 };
  function toStage(e) { const r = S.getBoundingClientRect(), k = r.width / 1170; return [(e.clientX - r.left) / k, (e.clientY - r.top) / k]; }
  S.addEventListener('pointerdown', e => {
    ptrType = e.pointerType || 'mouse';
    if (mode !== 'play' || e.target.closest('button,.card')) return;
    e.preventDefault(); snd.on(); try { S.setPointerCapture(e.pointerId); } catch (x) { /* none */ }
    [px, py] = toStage(e); lx = px; ly = py; down = true; over = true; touchWrong = false; touchCleaned = false; wrongRub = 0; touchT0 = T;
    // the hot tap (or its thermometer) warms the water
    if (L.temp && (Math.hypot(px - TAP.x, py - TAP.y) < 46 || (Math.abs(px - 268) < 24 && py > 172 && py < 340))) { temp = Math.min(100, temp + 38); snd.warm(); pop('warmer!', TAP.x, 262, 22, '#ffb08a'); steam(TAP.x, 296); down = false; tipDone('cold', 0.2); return; }
    // the shower on its hook: take it
    if (tool !== 'rinse' && (Math.hypot(px - HOOK.x, py - HOOK.y) < 50 || (px > 828 && px < 902 && py > 150 && py < 300))) pick('rinse');
  });
  S.addEventListener('pointermove', e => { ptrType = e.pointerType || ptrType; [px, py] = toStage(e); over = true; });
  const up = () => { down = false; }; S.addEventListener('pointerup', up); S.addEventListener('pointercancel', up); S.addEventListener('pointerleave', () => { over = false; });
  addEventListener('keydown', e => { const i = '1234'.indexOf(e.key); if (i >= 0 && mode === 'play') pick(TOOLS[i].id); });

  function rub(dt) {
    const d = Math.hypot(px - lx, py - ly); lx = px; ly = py; speed = lerp(speed, d / Math.max(dt, 0.001), 0.3); squeezing = false;
    if (!down || !cur || finishing || endAt) return;
    const c = cur, onBody = Math.hypot(px - c.x, (py - (c.y - 0.55 * c.s)) * 1.25) < c.s * 0.42;
    if (tool === 'rinse') { rinse(d); return; }
    // the shampoo: the first moment of each touch squeezes some out; holding still keeps squeezing, slower
    squeezing = tool === 'shampoo' && onBody && (T - touchT0 < 0.5 || d < 1.5);
    if (squeezing && T - lastSqueeze > (T - touchT0 < 0.5 ? 0.1 : 0.3)) squeeze();
    if (tool === 'shampoo' && d > 0) for (const q of GEL) if (q.landed && !q.gone && (([gx, gy]) => Math.hypot(gx - px, gy - py))(gelPos(q)) < 18 + q.r) { q.hp -= d * 1.4; if (q.hp <= 0) { q.gone = T; for (let j = 0; j < 4; j++) addFoam(q.x, q.y, 30, true); } }
    if (!onBody || d <= 0) return;
    const cold = L.temp && temp < 35;
    // the spot under the finger: the nearest one this tool cleans (so a neighbour doesn't count as the wrong tool), else the nearest
    let hit = null, hd = 1e9, near = null, nd = 1e9;
    for (const s of c.spots) { if (s.hp <= 0) continue; const dd = Math.hypot(px - s.x, py - s.y); if (dd >= s.r * 1.25 + 10) continue; if (TOOL_OF[s.kind] === tool && dd < hd) { hit = s; hd = dd; } if (dd < nd) { near = s; nd = dd; } }
    if (!hit) hit = near;
    if (hit && TOOL_OF[hit.kind] !== tool) {   // the wrong tool on a spot: grumpy (once a touch, after a real rub on it, not just after a spot came clean), and the right one pulses
      wrongRub += d;
      if (!touchWrong && !touchCleaned && wrongRub > 34) {
        touchWrong = true; oops('wrong ' + hit.kind + ' with ' + tool); snd.grump(); ext(c, { frown: 0.9, smile: -0.8 }); wobble = 0.5;
        const want = TOOL_OF[hit.kind]; hint = want; hintUntil = T + 3.5;
        pop(`Try the ${WORD[want]}!`, hit.x, hit.y - 44, 24, '#ffe27a');
        setTimeout(() => cur === c && ext(c, { frown: 0.2, close: 0.6, smile: 0.5 }), 900);
      }
      return;
    }
    if (hit && hit.tickle && speed > 520) {   // the ticklish spot rubbed too fast: a splash
      if (T > tickleAt) { tickleAt = T + 1.6; oops('tickle'); snd.giggle(); setTimeout(() => snd.splash(), 120); play(c, 'bath_splash'); splash(c.x, 320, 16); hit.hp = Math.min(100, hit.hp + 25); pop('Ticklish! Slower…', hit.x, hit.y - 46, 24, '#ffd6e4'); setTimeout(() => cur === c && play(c, 'idle'), 1400); }
      return;
    }
    rubbed += d; if (tool !== 'swab') addFoam(px, py, d, tool === 'shampoo');   // (the swab isn't soap: no suds)
    if (rubbed > 46) { rubbed = 0; Math.random() < 0.5 ? snd.squeak() : snd.scrub(); }
    if (!hit) return;
    if (hit.tickle && T > tickleAt - 1) { if (Math.random() < 0.04) snd.giggle(); wobble = Math.max(wobble, 0.12); }
    hit.hp -= d * (cold ? 0.14 : 0.36);
    // the ear swab: its cotton tip picks up the wax, flecks of it flick out of the ear
    if (hit.kind === 'ear') { swabDirt = Math.min(1, swabDirt + d * 0.006); if (Math.random() < Math.min(0.5, d / 30)) wax(hit.x, hit.y, Math.sign(hit.x - c.x) || 1); }
    ext(c, { frown: 0, close: 0.65, smile: 0.55, hap: 0.3 });
    if (hit.hp <= 0) {
      hit.hp = 0; spotsDone++; touchCleaned = true; combo++; bestCombo = Math.max(bestCombo, combo); score += 100 * Math.min(5, combo);
      snd.clean(); sparkle(hit.x, hit.y, 6); if (L.blitz) pop('+' + 100 * Math.min(5, combo), hit.x, hit.y - 30, 22, '#ffe27a');
      tipDone(hit.kind); if (hit.tickle) tipDone('tickle'); if (hit.kind === 'ear') setTimeout(() => snd.giggle(), 150);
      if (c.spots.every(s => s.hp <= 0)) { rinseNeed = true; rinse0 = Math.max(1, foam.filter(f => !f.gone).length); pop('Now rinse!', c.x, 120, 32, '#9fe0f8'); tipOnce('rinse'); }
    }
  }
  function rinse(d) {
    // the shower in your hand: suds near its spray wash away
    if (Math.random() < 0.6) drop(px + (Math.random() - 0.5) * 30, py + 18, 1);
    if (Math.random() < 0.15) snd.rinse();
    for (const f of foam) if (!f.gone && f.X != null) { const [x, y] = fromFace(cur, f.X, f.Y); if (Math.hypot(x - px, y - (py + 30)) < 62) f.gone = T; }
    for (const q of GEL) if (!q.gone) { const [x, y] = gelPos(q); if (Math.hypot(x - px, y - (py + 30)) < 62) q.gone = T; }
    if (cur && rinseNeed && foam.filter(f => !f.gone).length < 10 && !finishing) { tipDone('rinse', 0.2); finish(); }
  }
  function finish() {
    const c = cur, r = run; finishing = 1; rinseNeed = false; cleaned++; hint = null;
    foam.forEach(f => { if (!f.gone) { f.gone = T; f.still = false; } }); GEL.forEach(q => { if (!q.gone) q.gone = T; });
    play(c, 'bath_shake'); ext(c, { frown: 0, smile: 0.8, hap: 0.6 }); snd.splash(); splash(c.x, 300, 12); sparkle(c.x, c.y - 0.6 * c.s, 10);
    score += 250; pop(L.blitz ? 'SQUEAKY CLEAN! +250' : 'SQUEAKY CLEAN!', c.x, 110, 32, '#9fe0f8');
    if (!L.blitz) { METER[c.key] = 1; saveMeters(); }
    if (L.blitz && cleaned % 5 === 0 && hearts < 3) { hearts++; pop('+1 heart', 1000, 90, 22, '#ff9ec4'); }   // (every five clean: a heart back)
    setTimeout(() => {
      if (r !== run || cur !== c) return; play(c, 'happy'); clearSpots();
      const slot = done.length; done.push(c.key); cur = null;
      hop(c, DONE(slot % 5), 700, () => {
        if (r !== run) return; setTimeout(() => r === run && play(c, 'idle'), 800);
        // Blitz: the clean ones head off (and come back dirty later)
        if (L.blitz) setTimeout(() => { if (r !== run) return; hop(c, { x: 1260, y: 500, s: 70 }, 800, () => { if (r !== run) return; c.el.style.visibility = 'hidden'; done = done.filter(x => x !== c.key); away.push(c.key); }); }, 1500);
      }, crl2);
      next();
    }, 1300);
  }

  // ---- particles: suds, sparkles, drops, words ------------------------------------------------------------------------------
  function addFoam(x, y, d, pink) {
    if (foam.length > 170 || Math.random() > Math.min(1, d / 14)) return;
    const r = 5 + Math.random() * 9, f = { x: x + (Math.random() - 0.5) * 30, y: y + (Math.random() - 0.5) * 20, r, born: T, gone: 0, c: cur || demoC, X: null, Y: null, s0: 1, still: false };
    f.el = g(foamG, `<circle r="${r.toFixed(1)}" fill="${pink ? '#ffe6f1' : '#fff'}" stroke="${pink ? '#f4a6c8' : '#bfe3f2'}" stroke-width="1.6"/><circle cx="${(-r * 0.3).toFixed(1)}" cy="${(-r * 0.3).toFixed(1)}" r="${(r * 0.25).toFixed(1)}" fill="${pink ? '#fff6fa' : '#e8f7ff'}"/>`);
    f.el.setAttribute('transform', 'scale(0)');   // (onto the face on the next frame)
    foam.push(f); if (Math.random() < 0.25) snd.fizz();
  }
  // shampoo: drops squeezed from the upturned bottle fall onto the fur, slide down a little (a drip), and lather into pink
  // suds as you rub them in
  const GEL = []; let lastSqueeze = -9, squeezeN = 0, squeezing = false;
  function squeeze() {
    if (GEL.filter(q => !q.gone).length > 16) return;
    const r = 7 + Math.random() * 3.5, x = px + (Math.random() - 0.5) * 14;
    const q = { x, y: py - 40, x0: x, y0: py - 40, y1: py + (Math.random() - 0.5) * 10, t: 0, fall: 0.2, r, hp: 100, landed: false, lt: 0, slide: 0, drip: 10 + Math.random() * 16, gone: 0, c: cur, X: null, Y: null, s0: 1, lastHp: -1 };
    q.el = g(gelG, `<path d="M0 0V0" stroke="#ff7fb6" stroke-opacity=".75" stroke-width="${(r * 1.05).toFixed(1)}" stroke-linecap="round"/><g><ellipse rx="${r.toFixed(1)}" ry="${(r * 1.1).toFixed(1)}" fill="#ff7fb6" fill-opacity=".94" stroke="#d94c8c" stroke-width="1.5"/><ellipse cx="${(-r * 0.35).toFixed(1)}" cy="${(-r * 0.42).toFixed(1)}" rx="${(r * 0.32).toFixed(1)}" ry="${(r * 0.22).toFixed(1)}" fill="#fff" opacity=".85"/></g>`);
    q.tail = q.el.firstChild; q.blob = q.el.lastChild; GEL.push(q); lastSqueeze = T;
    if (squeezeN++ % 2 === 0) snd.squirt();
  }
  const gelPos = q => (q.X == null || !cur || !cur.fr ? [q.x, q.y] : fromFace(cur, q.X, q.Y + q.slide / q.s0));
  function stepGel(dt, sc) {
    const ok = sc && sc.fr && sc.fr.face;
    for (let i = GEL.length - 1; i >= 0; i--) {
      const q = GEL[i]; q.t += dt;
      if (q.c !== sc) { q.el.remove(); GEL.splice(i, 1); continue; }
      if (!ok) continue;
      let X, Y, s0;
      if (!q.landed) { const u = clamp(q.t / q.fall, 0, 1); q.y = lerp(q.y0, q.y1, u * u); [X, Y] = toFace(sc, q.x, q.y); s0 = faceScale(sc); if (u >= 1) { q.landed = true; q.lt = T; q.X = X; q.Y = Y; q.s0 = s0; } }
      else { if (T - q.lt > 1.9 && !q.gone && q.hp === q.lastHp) continue; q.lastHp = q.hp; q.slide = q.drip * ease(clamp((T - q.lt) / 1.8, 0, 1)); X = q.X; Y = q.Y + q.slide / q.s0; s0 = q.s0; }   // (still once it has dripped, till it's rubbed)
      let op = 1; if (q.gone) { const u = (T - q.gone) / 0.3; if (u >= 1) { q.el.remove(); GEL.splice(i, 1); continue; } op = 1 - u; }
      const spread = q.landed ? 0.75 + 0.25 * ease(clamp((T - q.lt) / 0.2, 0, 1)) + 0.12 * Math.max(0, 1 - (T - q.lt) / 0.25) : 1, k = (0.45 + 0.55 * q.hp / 100) * spread, sy = q.landed ? k * (1 - 0.12 * Math.min(1, q.slide / 10)) : 1.35;
      q.el.setAttribute('transform', `translate(${X.toFixed(1)} ${Y.toFixed(1)}) scale(${(1 / s0).toFixed(4)})`); if (op < 1) q.el.setAttribute('opacity', op.toFixed(2));
      q.blob.setAttribute('transform', `scale(${(q.landed ? k : 0.8).toFixed(2)} ${sy.toFixed(2)})`);
      q.tail.setAttribute('d', `M0 ${(-q.slide).toFixed(1)}V0`); q.tail.setAttribute('stroke-width', (q.r * 1.05 * k).toFixed(1));
    }
  }
  function clearGel() { GEL.forEach(q => q.el.remove()); GEL.length = 0; }
  const PARTS = []; let swabDirt = 0;
  function wax(x, y, dir) { for (let i = 0; i < 2; i++) PARTS.push({ kind: 'wax', x: x + (Math.random() - 0.5) * 8, y: y + (Math.random() - 0.5) * 6, vx: dir * (50 + Math.random() * 90), vy: -70 - Math.random() * 90, t: 0, life: 0.8, r: 2.6 + Math.random() * 2 }); }
  function sparkle(x, y, n) { for (let i = 0; i < n; i++) PARTS.push({ kind: 'spark', x, y, vx: (Math.random() - 0.5) * 260, vy: -80 - Math.random() * 200, t: 0, life: 0.7 + Math.random() * 0.4, r: 6 + Math.random() * 8 }); }
  function drop(x, y, n) { for (let i = 0; i < n; i++) PARTS.push({ kind: 'drop', x, y, vx: (Math.random() - 0.5) * 60, vy: 120 + Math.random() * 160, t: 0, life: 0.5, r: 4 }); }
  function splash(x, y, n) { for (let i = 0; i < n; i++) PARTS.push({ kind: 'drop', x: x + (Math.random() - 0.5) * 160, y, vx: (Math.random() - 0.5) * 320, vy: -220 - Math.random() * 260, t: 0, life: 1, r: 5, g: 1 }); }
  function steam(x, y) { for (let i = 0; i < 5; i++) PARTS.push({ kind: 'steam', x: x + (Math.random() - 0.5) * 30, y, vx: (Math.random() - 0.5) * 20, vy: -50 - Math.random() * 30, t: 0, life: 1.4, r: 14 + Math.random() * 10 }); }
  const SPARK = r => `<path d="M0 ${-r}Q${r * 0.18} ${-r * 0.18} ${r} 0Q${r * 0.18} ${r * 0.18} 0 ${r}Q${-r * 0.18} ${r * 0.18} ${-r} 0Q${-r * 0.18} ${-r * 0.18} 0 ${-r}Z" fill="#fff6b0" stroke="${BR}" stroke-width="1.4"/>`;
  function stepParts(dt) {
    let sp = '', dp = '';
    for (let i = PARTS.length - 1; i >= 0; i--) {
      const p = PARTS[i]; p.t += dt; if (p.t > p.life) { PARTS.splice(i, 1); continue; }
      p.vy += (p.kind === 'drop' ? (p.g ? 900 : 500) : p.kind === 'wax' ? 650 : p.kind === 'spark' ? 300 : -10) * dt; p.x += p.vx * dt; p.y += p.vy * dt;
      const a = clamp(1 - p.t / p.life, 0, 1).toFixed(2);
      if (p.kind === 'spark') sp += `<g transform="translate(${p.x.toFixed(1)} ${p.y.toFixed(1)}) rotate(${(p.t * 200).toFixed(0)})" opacity="${a}">${SPARK(p.r)}</g>`;
      else if (p.kind === 'drop') dp += `<path transform="translate(${p.x.toFixed(1)} ${p.y.toFixed(1)}) rotate(${(Math.atan2(p.vy, p.vx) * 180 / Math.PI - 90).toFixed(0)})" d="M0-7q6 8 0 12q-6-4 0-12z" fill="#bfe9fa" stroke="#4aa3d0" stroke-width="1.4" opacity="${a}"/>`;
      else if (p.kind === 'wax') dp += `<circle cx="${p.x.toFixed(1)}" cy="${p.y.toFixed(1)}" r="${p.r.toFixed(1)}" fill="#d6a034" stroke="#8a5a12" stroke-width=".9" opacity="${a}"/>`;
      else dp += `<circle cx="${p.x.toFixed(1)}" cy="${p.y.toFixed(1)}" r="${(p.r * (1 + p.t)).toFixed(1)}" fill="#fff" opacity="${(a * 0.5).toFixed(2)}"/>`;
    }
    if (sp !== stepParts.sp) sparkG.innerHTML = stepParts.sp = sp; if (dp !== stepParts.dp) dropG.innerHTML = stepParts.dp = dp;   // (nothing written when nothing changed)
  }
  const POPS = [];
  const outText = (t, x, y, size, fill, edge) => `<text x="${x}" y="${y}" font-family="Fredoka,sans-serif" font-weight="700" font-size="${size}" text-anchor="middle" fill="${fill}" stroke="${edge || BR}" stroke-width="${(size * 0.28).toFixed(1)}" stroke-linejoin="round" paint-order="stroke">${t}</text>`;
  function pop(text, x, y, size, col) { POPS.push({ text, x: clamp(x, 130, 1020), y, size, col, t: 0, dur: 1.8 }); if (POPS.length > 8) POPS.shift(); }
  let bigText = '', bigCol = '#fff', bigT = 0;
  function big(t, d, col) { bigText = t; bigT = d; bigCol = col || '#fff'; }
  function stepPops(dt) {
    let h = '';
    for (let i = POPS.length - 1; i >= 0; i--) { const p = POPS[i]; p.t += dt; if (p.t > p.dur) { POPS.splice(i, 1); continue; } const k = p.t / p.dur, sc = p.t < 0.1 ? lerp(0.4, 1.15, p.t / 0.1) : p.t < 0.18 ? lerp(1.15, 1, (p.t - 0.1) / 0.08) : 1; h += `<g transform="translate(${p.x.toFixed(1)} ${(p.y - 30 * k).toFixed(1)}) scale(${sc.toFixed(3)})" opacity="${(k > 0.75 ? (1 - k) * 4 : 1).toFixed(2)}">${outText(p.text, 0, 0, p.size, p.col)}</g>`; }
    if (bigT > 0) { bigT -= dt; h += `<g opacity="${clamp(bigT * 4, 0, 1).toFixed(2)}">${outText(bigText, 585, 112, 50, bigCol)}</g>`; }
    if (h !== stepPops.h) popG.innerHTML = stepPops.h = h;
  }

  // ---- the HUD -----------------------------------------------------------------------------------------------------------
  const pillTxt = (x, y, w, txt, icon, col) => `<rect x="${x}" y="${y}" width="${w}" height="38" rx="19" fill="${BR}"/><rect x="${x + 3}" y="${y + 3}" width="${w - 6}" height="31" rx="15.5" fill="#fff6e4"/>${icon ? `<g transform="translate(${x + 20} ${y + 18})">${icon}</g>` : ''}<text x="${x + w / 2 + 12}" y="${y + 26}" font-family="Fredoka,sans-serif" font-weight="700" font-size="20" text-anchor="middle" fill="${col || '#5a3320'}">${txt}</text>`;
  const tag = (x, y, w, txt, col) => `<rect x="${x}" y="${y}" width="${w}" height="22" rx="11" fill="#fff"/><rect x="${x + 2}" y="${y + 2}" width="${w - 4}" height="18" rx="9" fill="${col}"/><text x="${x + w / 2}" y="${y + 16}" font-family="Fredoka,sans-serif" font-weight="700" font-size="12.5" text-anchor="middle" fill="#fff" letter-spacing=".6">${txt}</text>`;
  const STAR = `<path transform="scale(.85)" d="M0-12l3.7 7.6 8.3 1.2-6 5.9 1.4 8.3L0 7.1l-7.4 3.9 1.4-8.3-6-5.9 8.3-1.2z" fill="#ffd23d" stroke="${BR}" stroke-width="2.4" stroke-linejoin="round"/>`;
  const TUB = `<path d="M-11 -2h22q0 9-11 9t-11-9z" fill="#fff" stroke="${BR}" stroke-width="2"/><circle cx="-4" cy="-6" r="3" fill="#bfe9fa" stroke="${BR}" stroke-width="1.2"/><circle cx="3" cy="-7" r="2.4" fill="#bfe9fa" stroke="${BR}" stroke-width="1.2"/>`;
  const FEATHER = `<path d="M-12 12C-6-2 2-10 12-14C10-4 2 6-10 12z" fill="#ffd6e4" stroke="${BR}" stroke-width="2.2" stroke-linejoin="round"/><path d="M-12 12L6-6" stroke="${BR}" stroke-width="1.6"/>`;
  const THERMO = `<rect x="-5" y="-15" width="10" height="22" rx="5" fill="#fff6e4" stroke="${BR}" stroke-width="2.2"/><circle cy="9" r="7" fill="#5aa9ff" stroke="${BR}" stroke-width="2.2"/><rect x="-2" y="-4" width="4" height="12" fill="#5aa9ff"/>`;
  const mixCol = (a, b, t) => { const p = h => [1, 3, 5].map(i => parseInt(h.slice(i, i + 2), 16)), A = p(a), B = p(b); return '#' + A.map((v, i) => Math.round(v + (B[i] - v) * t).toString(16).padStart(2, '0')).join(''); };
  const wrap = (t, n) => { const out = []; let l = ''; for (const w of t.split(' ')) { if (l && (l + ' ' + w).length > n) { out.push(l); l = w; } else l = l ? l + ' ' + w : w; } if (l) out.push(l); return out; };
  let hudKey = '';
  function drawHud() {
    if (mode !== 'play' || !L) { hs.innerHTML = ''; hudKey = ''; return; }
    const c = cur, f = c ? meterOf(c) : 0, cool = L.temp && temp < 55, cold = L.temp && temp < 35, grab = rinseNeed && tool !== 'rinse' && !finishing;
    const tipU = tip ? clamp((T - tip.t0) / 0.25, 0, 1) : 0, n = L.squad.length;
    const key = [L.name, c ? c.key : '', hearts, Math.round(heartPop * 8), Math.round(f * 200), score, cleaned, queue.length, Math.round(temp / 4), grab ? Math.round(T * 15) : 0, cool ? Math.round(T * 15) : 0, tip ? tip.k + Math.round(tipU * 10) : '', Math.round(T * 4) % 2].join('|');
    if (key === hudKey) return; hudKey = key;
    const pul = 0.5 + 0.5 * Math.sin(T * 7);
    let h = '';
    // who's in the tub (Blitz: the line)
    const name = L.blitz ? 'Bath Blitz' : c ? NAME[c.key] : 'Bath Time';
    h += `<g transform="translate(92 22)">${outText(name, 0, 30, 30, '#fff0c4').replace('text-anchor="middle"', 'text-anchor="start"')}`;
    if (L.blitz) { const full = queue.length >= LINE - 1; h += tag(0, 44, 70, 'BLITZ', '#3fa9dc') + tag(76, 44, 92, 'LINE ' + queue.length + '/' + LINE, full && Math.round(T * 4) % 2 ? '#e0533d' : full ? '#f47c2c' : '#ff8a3d'); }
    else h += tag(0, 44, 112, 'BATH ' + Math.min(cleaned + 1, n) + ' OF ' + n, '#ff8a3d');
    h += '</g>';
    // CLEAN: the one in the tub's own meter (where it started marked), filling as it's scrubbed and rinsed
    const MX = 440, MW = 262, bw = MW - 23;
    h += outText('CLEAN', MX - 46, 44, 20, '#ffe27a') + `<rect x="${MX}" y="20" width="${MW}" height="30" rx="15" fill="${BR}"/><rect x="${MX + 2.5}" y="22.5" width="${MW - 5}" height="24" rx="12" fill="#8a5530"/><rect x="${MX + 10}" y="27" width="${MW - 20}" height="15" rx="7.5" fill="${BR}"/>`;
    h += `<rect x="${MX + 11.5}" y="28.5" width="${Math.max(0, bw * f).toFixed(1)}" height="12" rx="6" fill="url(#cleanG)"/>`;
    if (c && !L.blitz) h += `<rect x="${(MX + 11.5 + bw * (1 - c.dirt) - 1.5).toFixed(1)}" y="25" width="3" height="19" rx="1.5" fill="#fff" opacity=".85"/>`;
    if (c) h += outText(Math.round(f * 100) + '%', MX + MW - 34, 41, 14, '#fff');
    h += `<defs><linearGradient id="cleanG" x1="0" y1="0" x2="0" y2="1"><stop offset="0" stop-color="#c9f3ff"/><stop offset="1" stop-color="#3fb4e8"/></linearGradient></defs>`;
    // how many bathed of how many (Blitz: the score, the hearts)
    if (L.blitz) {
      h += `<g>${pillTxt(716, 16, 140, score.toLocaleString('en-US'), STAR)}</g>`;
      h += `<rect x="900" y="16" width="116" height="46" rx="23" fill="${BR}"/><rect x="903" y="19" width="110" height="38" rx="19" fill="#fff6e4"/>`;
      for (let i = 0; i < 3; i++) { const hp = i === hearts ? heartPop : 0; h += `<path transform="translate(${930 + i * 28} ${38 + 3 * hp}) scale(${(1 + 0.6 * hp).toFixed(2)})" d="M0 11l-10.5-10a6.6 6.6 0 0 1 10.5-8a6.6 6.6 0 0 1 10.5 8z" fill="${i < hearts ? '#ff4f6d' : '#d9c9bb'}" stroke="${BR}" stroke-width="2.6" stroke-linejoin="round"/>`; }
    } else h += `<g>${pillTxt(716, 16, 112, cleaned + ' / ' + n, TUB)}</g>`;
    // the water's warmth, by the hot tap; cooling: the tap glows and says so
    if (L.temp) {
      const t = clamp(temp / 100, 0, 1), col = cold ? '#5aa9ff' : cool ? '#f0a020' : '#ff8a3d';
      h += `<g transform="translate(268 246)"><rect x="-14" y="-70" width="28" height="118" rx="14" fill="${BR}"/><rect x="-10" y="-66" width="20" height="110" rx="10" fill="#fff6e4"/><rect x="-10" y="${(-66 + 110 * 0.62).toFixed(1)}" width="20" height="2" fill="#5aa9ff"/><rect x="-5" y="${(36 - 96 * t).toFixed(1)}" width="10" height="${(96 * t).toFixed(1)}" rx="5" fill="${col}"/><circle cy="40" r="16" fill="${col}" stroke="${BR}" stroke-width="3"/></g>` + outText(cold ? 'COLD!' : cool ? 'COOL' : 'WARM', 268, 322, 15, cold ? '#bfe9fa' : '#ffd2a8');
      if (cool) h += `<circle cx="${TAP.x}" cy="${TAP.y}" r="${(24 + 7 * pul).toFixed(1)}" fill="#ffb08a" fill-opacity="${(0.2 + 0.25 * pul).toFixed(2)}" stroke="#ff8a3d" stroke-width="3.5"/><g transform="translate(${TAP.x} ${(TAP.y - 50 - 7 * pul).toFixed(1)})"><path d="M-8 -16h16v13h9l-17 17-17-17h9z" fill="#ff8a3d" stroke="${BR}" stroke-width="2.6" stroke-linejoin="round"/></g>` + outText('TAP!', TAP.x, TAP.y - 76 - 7 * pul, 17, '#ffe3cc');
    }
    // all scrubbed: the shower on its hook glows
    if (grab) h += `<circle cx="${HOOK.x}" cy="${HOOK.y - 6}" r="${(30 + 7 * pul).toFixed(1)}" fill="#9fe0f8" fill-opacity="${(0.2 + 0.25 * pul).toFixed(2)}" stroke="#3fa9dc" stroke-width="3.5"/>` + outText('GRAB IT!', HOOK.x, HOOK.y - 52 - 5 * pul, 17, '#c9f3ff');
    // a tip, under the tub: what this dirt is and which tool cleans it
    if (tip) {
      const [tl, text] = TIP[tip.k], lines = wrap(text, 38), W = 470, Hh = lines.length > 1 ? 64 : 48, x0 = 585 - W / 2, y0 = 534 - Hh;
      const ic = tl ? ICON[tl] : tip.k === 'tickle' ? FEATHER : THERMO;
      h += `<g transform="translate(0 ${((1 - tipU) * 30).toFixed(1)})" opacity="${tipU.toFixed(2)}"><rect x="${x0}" y="${y0}" width="${W}" height="${Hh}" rx="22" fill="${BR}"/><rect x="${x0 + 3}" y="${y0 + 3}" width="${W - 6}" height="${Hh - 6}" rx="19" fill="#fffaf0"/><circle cx="${x0 + 34}" cy="${y0 + Hh / 2}" r="20" fill="#ffe9b0"/><g transform="translate(${x0 + 34} ${y0 + Hh / 2})">${ic}</g>`;
      h += lines.map((l, i) => `<text x="${x0 + 64}" y="${y0 + (lines.length > 1 ? 27 + i * 22 : 31)}" font-family="Nunito,sans-serif" font-weight="800" font-size="18" fill="#5a3320">${l.replace(/\b([A-Z]{3,})\b/g, '<tspan fill="#e0702c">$1</tspan>')}</text>`).join('') + '</g>';
    }
    hs.innerHTML = h;
  }
  // the bath mat the line waits on (Blitz: red when it's nearly full)
  function drawMat() {
    if (mode !== 'play' || !L) { matL.innerHTML = ''; return; }
    const full = L.blitz && queue.length >= LINE - 1;
    matL.innerHTML = `<rect x="44" y="478" width="252" height="32" rx="16" fill="${full ? '#ef8a7a' : '#7cc0e4'}" stroke="${BR}" stroke-width="3"/><rect x="54" y="485" width="232" height="18" rx="9" fill="none" stroke="#fff" stroke-width="2.5" stroke-dasharray="7 7" opacity=".8"/>`;
  }
  // the tools, down the right
  let trayKey = '';
  function drawTray() {
    const ht = hintTool();
    tray.innerHTML = TOOLS.map((t, i) => { const sel = t.id === tool, hot = t.id === ht; return `<button class="tool${hot ? ' pulse' : ''}" data-t="${t.id}" aria-label="${t.name}" style="top:${i * 86}px"><svg width="64" height="90" viewBox="-32 -32 64 90">${hot ? '<circle r="37" fill="#9fe0f8" opacity=".6"/>' : ''}<circle r="${sel ? 33 : 28}" fill="${sel ? '#ffd23d' : BR}"/><circle r="${sel ? 28 : 25}" fill="#fff6e4"/><g transform="scale(${sel ? 1.35 : 1.12})">${ICON[t.id]}</g>${outText(t.name, 0, sel ? 47 : 44, sel ? 13 : 11.5, sel ? '#ffe27a' : '#fff6e4')}</svg></button>`; }).join('');
    tray.style.visibility = mode === 'play' ? '' : 'hidden'; trayKey = tool + '|' + ht;
  }
  function pick(id) { if (tool === id) return; tool = id; snd.tap(); drawTray(); }
  tray.addEventListener('pointerdown', e => { const b = e.target.closest('.tool'); if (!b) return; e.stopPropagation(); snd.on(); pick(b.dataset.t); });
  // the tool in your hand (only while you touch; a mouse shows it as you hover); the shower comes off its hook on its hose
  function drawHand() {
    const held = mode === 'play' && tool === 'rinse' && down;
    showerHead.style.visibility = held ? 'hidden' : '';
    if (mode !== 'play' || !over || (!down && ptrType !== 'mouse')) { handG.innerHTML = ''; return; }
    const w = down ? Math.sin(T * 30) * 8 : 0, X = px.toFixed(1), Y = py.toFixed(1);
    if (held) {
      const hx = HOOK.x, hy = HOOK.y + 8, ex = px, ey = py - 26, mx = (hx + ex) / 2, my = Math.max(hy, ey) + 120, hose = `M${hx} ${hy}Q${mx.toFixed(1)} ${my.toFixed(1)} ${ex.toFixed(1)} ${ey.toFixed(1)}`;
      handG.innerHTML = `<path d="${hose}" stroke="${BR}" stroke-width="9" fill="none" stroke-linecap="round"/><path d="${hose}" stroke="#dfe8ec" stroke-width="5" fill="none" stroke-linecap="round"/>`
        + `<g transform="translate(${X} ${Y}) rotate(${(-8 + w * 0.5).toFixed(1)})"><rect x="-6" y="-30" width="12" height="28" rx="5" fill="#dfe8ec" stroke="${BR}" stroke-width="2.4"/><ellipse cy="0" rx="20" ry="9" fill="#dfe8ec" stroke="${BR}" stroke-width="2.6"/><path d="M-12 10l-6 26M0 12v28M12 10l6 26" stroke="#5ab0d8" stroke-width="3" stroke-linecap="round" stroke-dasharray="5 7" stroke-dashoffset="${(-T * 60 % 12).toFixed(1)}"/></g>`;
      return;
    }
    if (tool === 'shampoo' && down && squeezing) { const q = 1 + 0.12 * Math.sin(T * 40), wv = Math.sin(T * 31) * 3; handG.innerHTML = `<path d="M${X} ${(py - 42).toFixed(1)}Q${(px + wv).toFixed(1)} ${(py - 22).toFixed(1)} ${(px - wv * 0.5).toFixed(1)} ${(py - 2).toFixed(1)}" stroke="#d94c8c" stroke-width="8" fill="none" stroke-linecap="round"/><path d="M${X} ${(py - 42).toFixed(1)}Q${(px + wv).toFixed(1)} ${(py - 22).toFixed(1)} ${(px - wv * 0.5).toFixed(1)} ${(py - 2).toFixed(1)}" stroke="#ff7fb6" stroke-width="5" fill="none" stroke-linecap="round"/><g transform="translate(${X} ${(py - 70).toFixed(1)}) rotate(180) scale(${(1.6 * q).toFixed(2)} ${(1.6 / q).toFixed(2)})">${ICON.shampoo}</g>`; return; }
    if (tool === 'swab' && down && cur) {
      const hx = cur.x, hy = cur.y - 0.55 * cur.s, ang = Math.atan2(py - hy, px - hx) + Math.sin(T * 16) * 0.12, ca = Math.cos(ang), sa = Math.sin(ang), jig = Math.sin(T * 22) * 3;
      const tx = px - ca * jig, ty = py - sa * jig, ex = tx + ca * 60, ey = ty + sa * 60, deg = (ang * 180 / Math.PI).toFixed(1), F = v => v.toFixed(1);
      const tip = mixCol('#ffffff', '#c98a1e', swabDirt);
      handG.innerHTML = `<line x1="${F(tx)}" y1="${F(ty)}" x2="${F(ex)}" y2="${F(ey)}" stroke="${BR}" stroke-width="7" stroke-linecap="round"/><line x1="${F(tx)}" y1="${F(ty)}" x2="${F(ex)}" y2="${F(ey)}" stroke="#f6f2ea" stroke-width="4" stroke-linecap="round"/>`
        + `<ellipse cx="${F(ex)}" cy="${F(ey)}" rx="10" ry="7" transform="rotate(${deg} ${F(ex)} ${F(ey)})" fill="#fff" stroke="${BR}" stroke-width="2.2"/>`
        + `<g transform="translate(${F(tx)} ${F(ty)}) rotate(${deg})"><ellipse rx="10.5" ry="7.5" fill="${tip}" stroke="${BR}" stroke-width="2.2"/><g transform="scale(1 ${(Math.cos(T * 20) * 0.8).toFixed(2)})"><path d="M-6 -4q3 4 0 8M0 -5q3 5 0 10M6 -4q3 4 0 8" stroke="#00000026" stroke-width="1.6" fill="none"/></g></g>`;
      return;
    }
    handG.innerHTML = `<g transform="translate(${X} ${Y}) rotate(${(-12 + w).toFixed(1)}) scale(1.6)">${ICON[tool]}</g>`;
  }

  // ---- buttons in the room: back, sound --------------------------------------------------------------------------------------
  const orb = (x, y, html, label) => { const b = $('button', 'orb', S); b.style.left = x + 'px'; b.style.top = y + 'px'; b.setAttribute('aria-label', label); b.innerHTML = `<svg viewBox="0 0 62 66" width="62" height="66"><circle cx="31" cy="35" r="31" fill="${BR}"/><circle cx="31" cy="31" r="31" fill="#6e3c1b"/><circle cx="31" cy="31" r="27.5" fill="#fff"/><circle cx="31" cy="31" r="24.5" fill="#f98a37"/>${html}</svg>`; return b; };
  const bBack = orb(19, 17, '<path d="M36 20L25 31l11 11" stroke="#fff" stroke-width="5" fill="none" stroke-linecap="round" stroke-linejoin="round"/>', 'Back to the bathroom');
  const bSnd = orb(10, 466, '<path d="M19 26h6l8-7v24l-8-7h-6z" fill="#fff"/><path id="sw" d="M38 24a10 10 0 0 1 0 14M42 19a17 17 0 0 1 0 24" stroke="#fff" stroke-width="3.4" fill="none" stroke-linecap="round"/><path id="sx" d="M38 26l9 10M47 26l-9 10" stroke="#fff" stroke-width="3.4" stroke-linecap="round" style="display:none"/>', 'Sound on or off');
  bSnd.style.transform = 'scale(.7)'; bSnd.style.transformOrigin = '0 100%';
  bSnd.onclick = () => { snd.on(); snd.mute(!snd.muted); bSnd.querySelector('#sw').style.display = snd.muted ? 'none' : ''; bSnd.querySelector('#sx').style.display = snd.muted ? '' : 'none'; };
  bBack.onclick = () => { snd.tap(); home(); };

  // ---- the cards -------------------------------------------------------------------------------------------------------------
  const veil = $('div', 'veil', S), ttl = $('h1', '', S); ttl.id = 'ttl'; ttl.innerHTML = 'Bubble <em>Scrub</em><small>Scrub, rinse, and fill up their clean meter!</small>';
  const card = $('div', 'card', S);
  function show(html) { CAM.style.transform = html ? 'translateX(-300px)' : ''; card.hidden = veil.hidden = !html; if (html) card.innerHTML = html; ttl.hidden = mode !== 'home'; bBack.style.display = mode === 'home' ? 'none' : ''; tray.style.visibility = html || mode !== 'play' ? 'hidden' : ''; if (html) hs.innerHTML = ''; hudKey = ''; }
  // home: who needs a bath (their meters; the dirty ones picked), Bath Time or Blitz
  function home() {
    if (mode === 'play' && L && !L.blitz && cur && !finishing) { METER[cur.key] = Math.max(METER[cur.key] || 0, meterOf(cur)); saveMeters(); }   // (a bath left midway keeps what was scrubbed)
    run++; mode = 'home'; L = null; cur = null; endAt = 0; tip = null; tipQ = []; clearSpots(); foam.forEach(f => f.el.remove()); foam = []; clearGel(); handG.innerHTML = ''; matL.innerHTML = ''; showerHead.style.visibility = '';
    if (!picks) picks = new Set(KEYS.filter(k => METER[k] < 0.6));
    for (const k of [...picks]) if (METER[k] >= 0.95) picks.delete(k);
    demo();
    for (const k of KEYS) if (CR[k] && CR[k] !== demoC) ext(CR[k], { frown: 0, close: 0, smile: 0.35, hap: 0 });
    drawHome(); setTimeout(() => { if (mode === 'home') drawHome(); }, 450);   // (again once every rig has drawn: the portraits)
  }
  function tile(k) {
    const m = clamp(METER[k], 0, 1), on = picks.has(k), clean = m >= 0.95, c = creature(k), pic = c.el.lastChild ? c.el.lastChild.innerHTML : '';
    const W = c.rig && c.rig._I && c.rig._I.W, nose = (W && W.nose) || [50, 52], head = (W && W.head) || [50, 15];
    const nm = clean ? 0 : Math.max(1, Math.round((1 - m) * 5));
    let mud = PLACES.mud.slice(0, nm).map(([, dx, dy], i) => `<g transform="translate(${nose[0] + dx * 0.8} ${nose[1] + dy * 0.8})">${mudSvg(6, 11 + i * 7)}</g>`).join('');
    if (m < 0.3) mud += `<path d="M${head[0] - 9} ${head[1] - 2}q-4-5 0-10t0-10M${head[0] + 9} ${head[1] - 4}q-4-5 0-10t0-10" stroke="#8bc34a" stroke-width="2.6" fill="none" stroke-linecap="round"/>`;
    return `<button class="sq${on ? ' on' : ''}" data-k="${k}"${clean ? ' disabled' : ''} aria-pressed="${on}" aria-label="${NAME[k]}, ${Math.round(m * 100)} percent clean"><div class="pic">${pic}<svg class="dirt" viewBox="0 0 100 100">${mud}</svg></div><b>${NAME[k]}</b><div class="bar"><i style="width:${(m * 100).toFixed(0)}%;background:${meterCol(m)}"></i></div><span class="pc">${clean ? 'Clean!' : Math.round(m * 100) + '% clean'}</span>${on ? '<span class="ck">✓</span>' : ''}</button>`;
  }
  function drawHome() {
    const n = picks.size;
    show(`<h2>WHO NEEDS A BATH?</h2><div class="sub">The dirty ones are picked for you. Scrub each spot with the right tool, rinse, and their clean meter fills up!</div>
      <div class="squad">${KEYS.map(tile).join('')}</div>
      <div class="row"><button class="b" data-bath${n ? '' : ' disabled'}>${n ? 'BATH TIME' : 'PICK SOMEONE'}</button><button class="b hot" data-blitz>BLITZ</button></div>
      <div class="note tiers">Your bathroom's renovation: ${Object.keys(window.BATH_ROOMS || {}).map(Number).map(t => `<button class="tr${t === tier ? ' on' : ''}" data-tier="${t}" aria-label="Tier ${t}">Tier ${t}</button>`).join('')}</div>
      <div class="note" style="margin-top:6px">A sketch: in the app it's your own bathroom and your squad's real clean meters. <button class="lnk" data-muddy>Muddy them up</button> · <button class="lnk" data-tips>Show the tips again</button></div>`);
  }
  // the room at rest: the dirtiest one in the tub mid-scrub
  function demo() {
    L = { name: '', squad: [] }; seed = 42;
    for (const k in CR) { CR[k].el.style.visibility = 'hidden'; CR[k].hop = null; CR[k].mud.innerHTML = ''; }
    const k = KEYS.slice().sort((a, b) => METER[a] - METER[b])[0], c = creature(k);
    c.el.style.visibility = ''; c.spots = newSpots(c); c.mud.innerHTML = ''; put(c, SEAT, crl); cur = null;
    buildSpots(c); demoC = c; ext(c, { frown: 0, close: 0.65, smile: 0.55 });
    for (let i = 0; i < 26; i++) { const a = i / 26 * Math.PI * 2; addFoam(c.x + 40 + Math.cos(a) * 34, c.y - 0.62 * c.s + Math.sin(a) * 20, 30); }
  }
  let demoC = null;
  function intro() {
    mode = 'intro';
    show(`<div class="mid"><div><span class="pill" style="background:#3fa9dc">BLITZ</span></div><div class="big">Bath Blitz</div><div class="tip">Dirty squishies keep coming, faster and faster. Scrub them before the mat fills up! A wrong tool, a splash or cold water costs a heart.</div><div class="tip" style="font-size:15px;color:#9a6a44">Just for coins: it doesn’t change anyone’s clean meter. Best: ${(SAVE.blitz || 0).toLocaleString('en-US')}</div></div><div class="row"><button class="b alt" data-home>BACK</button><button class="b hot" data-go-blitz>PLAY</button></div>`);
  }
  function result() {
    mode = 'done';
    if (L.blitz) {
      const coins = score > 0 ? Math.max(5, Math.min(500, Math.floor(score / 20))) : 0;
      SAVE.blitz = Math.max(SAVE.blitz || 0, score); save();
      show(`<div class="mid" style="gap:12px"><div><span class="pill" style="background:#3fa9dc">BLITZ</span></div><div class="big">${score.toLocaleString('en-US')} points</div><div class="tip"><b style="color:#c26a0a">+${coins} coins!</b> ${cleaned} squishies scrubbed. Best: ${(SAVE.blitz || 0).toLocaleString('en-US')}</div>
        <div class="stats"><div><b>${spotsDone}</b>spots</div><div><b>${cleaned}</b>squishies</div><div><b>${mistakes}</b>oops</div><div><b>×${bestCombo}</b>combo</div></div></div>
        <div class="row"><button class="b alt" data-home>BATHROOM</button><button class="b hot" data-go-blitz>AGAIN</button></div>`);
      if (coins) setTimeout(() => snd.coins(), 300);
      return;
    }
    picks = null;
    const rows = L.squad.map(k => { const a = clamp(before[k] == null ? 0 : before[k], 0, 1), b = clamp(METER[k], 0, 1); return `<div class="aft"><b>${NAME[k]}</b><div class="bar2"><i style="--a:${(a * 100).toFixed(0)}%;--b:${(b * 100).toFixed(0)}%;background:${meterCol(b)}"></i><u style="width:${(a * 100).toFixed(0)}%"></u></div><span>${b > a + 0.005 ? '+' + Math.round((b - a) * 100) + '%' : '—'}</span></div>`; }).join('');
    show(`<div class="mid" style="gap:14px"><div class="big">All clean!</div><div class="tip" style="font-size:17px">Clean squishies are happy squishies. No more stink!</div><div class="afts">${rows}</div></div>
      <div class="row"><button class="b" data-home>DONE</button></div>`);
    for (let i = 0; i < 3; i++) setTimeout(() => snd.star(i), 200 + i * 220);
  }
  card.addEventListener('click', e => {
    const b = e.target.closest('button'); if (!b || b.disabled) return; snd.on(); snd.tap(); const D = b.dataset;
    if (D.k) { picks.has(D.k) ? picks.delete(D.k) : picks.add(D.k); drawHome(); return; }
    if (D.tier) { setTier(+D.tier); drawHome(); return; }
    if (D.muddy != null) { KEYS.forEach(k => { METER[k] = Math.round((0.06 + Math.random() * 0.5) * 100) / 100; }); saveMeters(); picks = null; home(); return; }
    if (D.tips != null) { SEEN = {}; saveSeen(); b.textContent = 'Tips are back'; return; }
    if (D.bath != null) { begin('bath', [...picks]); return; }
    if (D.blitz != null) { intro(); return; }
    if (D.goBlitz != null) { begin('blitz'); return; }
    home();
  });
  card.addEventListener('pointerdown', e => e.stopPropagation());

  // ---- every frame -----------------------------------------------------------------------------------------------------------
  let last = 0, wobble = 0, frameNo = 0;
  function frame(now) {
    requestAnimationFrame(frame);
    const dt = Math.min(0.05, (now - last) / 1000 || 0.016); last = now;
    if (mode === 'play') {
      T += dt;
      if (endAt && T >= endAt && mode === 'play') { result(); }
      if (L && L.temp && !endAt) {
        temp = Math.max(0, temp - dt * 2.6 * L.temp);
        if (cur && temp < 55) tipOnce('cold');
        if (cur && temp < 35 && T > shiverAt) { shiverAt = T + 2.2; snd.shiver(); ext(cur, { wide: 0.6, frown: 0.4 }); pop('Brrr!', cur.x + 130, 200, 24, '#bfe9fa'); }
        // Blitz: left cold too long costs a heart (every 6 s of it)
        if (L.blitz && cur && temp < 35) { coldT += dt; if (coldT > 6) { coldT = 0; oops('cold'); pop('Too cold!', cur.x - 130, 200, 26, '#9fe0f8'); } } else coldT = 0;
      }
      // Blitz: another dirty one arrives (faster as it goes); the mat full when one's due: over
      if (L && L.blitz && !endAt && T >= arriveT) {
        if (queue.length >= LINE) end('line');
        else if (away.length) { arrive(); gap = Math.max(4.5, 11 - 0.5 * cleaned); arriveT = T + gap; }
        else arriveT = T + 0.5;
      }
      if (L && L.blitz && !endAt && !cur && !finishing && queue.length && !Object.values(CR).some(c => c.hop && c.hop.to === SEAT)) next();
      heartPop = Math.max(0, heartPop - dt * 1.5);
      rub(dt); stepTip();
      if (tool + '|' + hintTool() !== trayKey) drawTray();
    }
    // hops (an arc, growing or shrinking on the way)
    for (const k in CR) {
      const c = CR[k], h = c.hop; if (!h) continue;
      h.t += dt * 1000; const u = clamp(h.t / h.ms, 0, 1), e = ease(u);
      c.x = lerp(h.fx, h.to.x, e); c.y = lerp(h.fy, h.to.y, e) - Math.sin(Math.PI * u) * (h.ms > 500 ? 170 : 40); c.s = lerp(h.fs, h.to.s, e);
      if (h.parent && u > 0.5 && c.el.parentNode !== h.parent) h.parent.appendChild(c.el);
      if (u >= 1) { c.hop = null; c.x = h.to.x; c.y = h.to.y; c.s = h.to.s; if (h.done) h.done(); }
    }
    // the one in the tub: a little jiggle while scrubbed, shivering when cold, wobbling when cross
    wobble = Math.max(0, wobble - dt);
    for (const k in CR) {
      const c = CR[k]; if (c.el.style.visibility === 'hidden') continue;
      let dx = 0, dy = 0;
      if (c === cur || c === demoC) { if (down && mode === 'play') dy = Math.sin(T * 26) * 1.2; if (L && L.temp && temp < 35 && c === cur) dx = Math.sin(T * 70) * 2; if (wobble > 0 && c === cur) dx += Math.sin(T * 40) * 6 * wobble; }
      draw(c, dx, dy);
      // the mud on those waiting
      if (c.mud.childNodes.length) { const [hx, hy] = pt(c, 'nose', FB.nose), key = hx.toFixed(1) + hy.toFixed(1) + c.s; if (key !== c.mudKey) { c.mudKey = key; c.mud.childNodes.forEach((m, i) => m.setAttribute('transform', `translate(${(hx + (i - 1) * c.s * 0.16).toFixed(1)} ${(hy - (i % 2) * c.s * 0.12).toFixed(1)})`)); } }
    }
    // the one in the tub (or on the home card): its face as drawn this frame, the face's layers moved onto it
    const sc = cur || demoC; if (sc) { sc.fr = framesOf(sc); placeFace(sc); }
    if (sc && sc.spots && sc.fr && sc.fr.face) for (const s of sc.spots) {
      if (!s.el) continue;
      if (!s.placed) {
        // where it goes, once: earwax in the middle of the ear as drawn (a little low); the rest on the face, from the rig's
        // rest points, drawn in the face's layer at its size in px now
        s.placed = true; s.la = -1; s.fk = s.kind === 'ear' && sc.fr[s.anchor] ? s.anchor : 'face';
        if (s.fk === 'face') {
          const W = sc.rig && sc.rig._I && sc.rig._I.W, P = W && W[s.anchor] && isFinite(W[s.anchor][0]) ? W[s.anchor] : FB[s.anchor];
          const [u, v] = locB(sc, 'face', P[0] + s.dx, P[1] + (s.rel ? s.dy * (sc.D || 40) : s.dy)), at = `translate(${(u * 100).toFixed(1)} ${(v * 100).toFixed(1)}) scale(${(1 / faceScale(sc)).toFixed(4)})`;
          s.X = u * 100; s.Y = v * 100; if (s.el.parentNode !== spotG) spotG.appendChild(s.el);
          s.el.setAttribute('transform', at); if (s.st) s.st.setAttribute('transform', at); if (s.tk) s.tk.setAttribute('transform', at);
        }
      }
      if (s.fk === 'face') [s.x, s.y] = fromFace(sc, s.X, s.Y);
      else { [s.x, s.y] = glob(sc, s.fk, 0, 0.12); if (s.hp > 0) s.el.setAttribute('transform', `translate(${s.x.toFixed(1)} ${s.y.toFixed(1)})`); }
      const a = s.hp / 100;
      if (a !== s.la) {   // (only when it's being scrubbed)
        s.la = a; s.d.setAttribute('opacity', a.toFixed(2)); s.d.setAttribute('transform', `scale(${(0.7 + 0.3 * a).toFixed(2)})`);
        if (s.st) { s.st.style.display = s.hp > 0 ? '' : 'none'; s.st.setAttribute('opacity', a.toFixed(2)); }
        if (s.tk && s.hp <= 0) s.tk.style.display = 'none';
      }
      if (s.tk && s.hp > 0) s.tk.firstChild.setAttribute('transform', `rotate(${(Math.sin(T * 5) * 10).toFixed(1)}) scale(${(1 + 0.07 * Math.sin(T * 9)).toFixed(3)})`);
    }
    // the suds: they swell in, and fade when rinsed
    const fc = sc && sc.fr && sc.fr.face ? sc : null;
    for (let i = foam.length - 1; i >= 0; i--) {
      const f = foam[i];
      if (f.c !== sc) { f.el.remove(); foam.splice(i, 1); continue; }   // (its squishy's gone)
      if (f.X == null) { if (!fc) continue; [f.X, f.Y] = toFace(fc, f.x, f.y); f.s0 = faceScale(fc); }
      let sc2 = mode !== 'play' ? 1 : Math.min(1, (T - f.born) * 6 + 0.2), op = 1, dy = 0;
      if (f.gone) { const u = (T - f.gone) / 0.35; if (u >= 1) { f.el.remove(); foam.splice(i, 1); continue; } op = 1 - u; sc2 *= 1 - 0.4 * u; dy = (T - f.gone) * 40 / f.s0; }
      else if (f.still) continue;   // (drawn and riding with the face's layer: nothing to do until it's rinsed)
      f.el.setAttribute('transform', `translate(${f.X.toFixed(1)} ${(f.Y + dy).toFixed(1)}) scale(${(sc2 / f.s0).toFixed(3)})`); if (op < 1) f.el.setAttribute('opacity', op.toFixed(2));
      if (!f.gone && sc2 >= 1) f.still = true;
    }
    stepGel(dt, sc); stepParts(dt); stepPops(dt); drawHud(); drawHand();
    // the rigs' cost (a phone's speed): those out of sight don't animate; in a bath, those waiting in line every other frame
    // (their clocks keep the right time); the one in the tub every frame
    frameNo++;
    for (const k in CR) { const c = CR[k], I = c.rig && c.rig._I; if (!I) continue; I.sqHold = mode === 'play' && (c.el.style.visibility === 'hidden' || (c !== cur && !c.hop && (frameNo & 1) === 1)); }
  }

  // ---- fit the window ------------------------------------------------------------------------------------------------------
  function fit() { const w = innerWidth - 22, h = innerHeight - 22, k = Math.min(w / 1170, h / 540); BOX.style.width = 1170 * k + 'px'; BOX.style.height = 540 * k + 'px'; S.style.transform = `scale(${k})`; }
  addEventListener('resize', fit); fit();
  const boot = () => { if (!window.RiveRig || !window.RiveRig.REST) { setTimeout(boot, 30); return; } setTier(tier); home(); requestAnimationFrame(frame); };
  boot();
  window.__bs = {
    begin, home, intro, pick, setTier, get cur() { return cur; }, get creatures() { return CR; }, get L() { return L; }, get foam() { return foam; },
    get state() { return { mode, hearts, score, cleaned, mistakes, rinseNeed, temp, tool, tier, meter: cur ? meterOf(cur) : null, queue: queue.slice(), away: away.slice(), tip: tip && tip.k, hint: hintTool(), meters: Object.assign({}, METER) }; },
    set: (x, y, d) => { if (d && !down) { touchWrong = false; touchCleaned = false; wrongRub = 0; touchT0 = T; } px = x; py = y; down = d; over = true; },
    meters: m => { Object.assign(METER, m); saveMeters(); picks = null; }, tips: () => { SEEN = {}; saveSeen(); },
    setTemp: v => { temp = v; }, get oops() { return OOPS; }, get pops() { return POPS.map(p => p.text + "@" + Math.round(p.x) + "," + Math.round(p.y) + " t" + p.t.toFixed(2)); }, get popHtml() { return popG.innerHTML.length; },
  };
})();
