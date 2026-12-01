// Bubble Scrub: the bathroom's game (2026-12-01, a playable sketch; not in the app). One squishy at a time in the tub,
// muddy, waxy-eared, messy-headed: pick the right tool and rub each spot clean, rinse the suds off with the shower, and
// the next one hops in. The wrong tool makes them grumpy; a ticklish spot rubbed too fast makes them splash; the water
// cools (tap the hot tap). No clock (the user, 2026-12-01: "there is no need for a timer"): Regular has six baths, stars
// by the oopses; Blitz is endless with three hearts, an oops or cold water costs one, the score pays coins.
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

  // ---- the levels ------------------------------------------------------------------------------------------------------
  const ALL = ['mud', 'ear', 'head'];
  const LEVELS = [
    { name: 'First Bath', tier: 'EASY', squad: ['mittens', 'biscuit'], kinds: ['mud'], spots: [2, 3], tip: 'Rub the mud away with the sponge, then rinse the suds off with the shower.' },
    { name: 'Waxy Ears', tier: 'EASY', squad: ['nibbles', 'mittens', 'biscuit'], kinds: ['mud', 'ear'], spots: [3, 3], tip: 'Ears need the ear swab. The wrong tool makes them grumpy.' },
    { name: 'Shampoo Day', tier: 'MEDIUM', squad: ['duchess', 'biscuit', 'nibbles'], kinds: ALL, spots: [3, 4], tip: 'A messy head needs shampoo. Look at what each spot asks for.' },
    { name: 'Ticklish!', tier: 'MEDIUM', squad: ['bao', 'mittens', 'nibbles', 'duchess'], kinds: ALL, spots: [3, 4], tickle: 1, tip: 'Somebody is ticklish. Rub that spot slowly, or splash!' },
    { name: 'Getting Cold', tier: 'HARD', squad: ['biscuit', 'duchess', 'bao', 'mittens'], kinds: ALL, spots: [3, 5], tickle: 1, temp: 1, tip: 'The water cools down. Tap the hot tap before they shiver.' },
    { name: 'Squad Bath', tier: 'EXPERT', squad: ['mittens', 'nibbles', 'biscuit', 'duchess', 'bao'], kinds: ALL, spots: [4, 5], tickle: 1, temp: 1.3, tip: 'All five, all of it. Don’t let the water go cold.' },
  ];
  const BLITZ = { name: 'Bath Blitz', tier: 'ENDLESS', blitz: 1, squad: ['mittens', 'nibbles', 'biscuit', 'duchess', 'bao'], kinds: ALL, spots: [2, 4], bonus: 7, tickle: 1, temp: 1, tip: 'They keep coming! Three hearts: a wrong tool, a splash or cold water costs one. Coins for your score!' };
  const TIER = { EASY: '#4cae5c', MEDIUM: '#e59a1f', HARD: '#f0702c', EXPERT: '#d8402f', ENDLESS: '#3fa9dc' };
  const NAME = { mittens: 'Mittens', nibbles: 'Nibbles', biscuit: 'Biscuit', duchess: 'Duchess', bao: 'Bao' };
  // the tools, and what each cleans
  const TOOLS = [{ id: 'sponge', name: 'SPONGE', kind: 'mud' }, { id: 'shampoo', name: 'SHAMPOO', kind: 'head' }, { id: 'swab', name: 'EARS', kind: 'ear' }, { id: 'rinse', name: 'RINSE', kind: 'foam' }];
  const TOOL_OF = { mud: 'sponge', head: 'shampoo', ear: 'swab' };
  const ICON = {
    sponge: `<rect x="-15" y="-10" width="30" height="20" rx="6" fill="#ffe36e" stroke="${BR}" stroke-width="2.4"/><rect x="-15" y="4" width="30" height="6" rx="3" fill="#7fcf7a" stroke="${BR}" stroke-width="2"/><circle cx="-6" cy="-3" r="1.8" fill="#e0b53a"/><circle cx="3" cy="-5" r="1.8" fill="#e0b53a"/><circle cx="8" cy="0" r="1.6" fill="#e0b53a"/>`,
    shampoo: `<rect x="-9" y="-12" width="18" height="24" rx="5" fill="#ff9ec4" stroke="${BR}" stroke-width="2.4"/><rect x="-4" y="-18" width="8" height="7" fill="#fff" stroke="${BR}" stroke-width="2"/><circle cx="8" cy="-16" r="4" fill="#fff" stroke="#9fd8f0" stroke-width="1.5"/>`,
    swab: `<path d="M-12 10L12 -10" stroke="#fff" stroke-width="5" stroke-linecap="round"/><path d="M-12 10L12 -10" stroke="${BR}" stroke-width="1.4"/><ellipse cx="-12" cy="10" rx="6" ry="5" fill="#fff" stroke="${BR}" stroke-width="2"/><ellipse cx="12" cy="-10" rx="6" ry="5" fill="#fff" stroke="${BR}" stroke-width="2"/>`,
    rinse: `<g transform="rotate(-30)"><rect x="-4" y="0" width="8" height="18" rx="3" fill="#dfe8ec" stroke="${BR}" stroke-width="2"/><ellipse cy="-2" rx="14" ry="7" fill="#dfe8ec" stroke="${BR}" stroke-width="2.2"/></g><path d="M4 10v6M10 8v6M-2 12v6" stroke="#5ab0d8" stroke-width="2.6" stroke-linecap="round"/>`,
  };

  // ---- the room's layers -------------------------------------------------------------------------------------------------
  const roomImg = $('img', 'layer', CAM); roomImg.alt = ''; roomImg.style.cssText = 'z-index:0;position:absolute;left:0;top:0;width:1170px;height:540px';
  layer(ART.shower, 1); layer(ART.tubBack, 2);
  const crl = $('div', 'layer', CAM); crl.style.cssText = 'z-index:3;position:absolute;left:0;top:0';               // the squishies (in the tub, on the mat, done)
  const dirt = svgLayer(4);                                             // the spots on the one in the tub, its suds
  const front = layer(ART.tubFront, 5); layer(ART.taps, 6);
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
  const mudL = svgLayer(8);                                             // a little mud on the ones waiting on the mat
  const fx = svgLayer(9);                                               // sparkles, drops, words, the tool in your hand
  const hud = svgLayer(40, '', true);
  const tray = $('div', '', S); tray.id = 'tray';
  const g = (p, html) => { const e = document.createElementNS(NS, 'g'); if (html) e.innerHTML = html; p.appendChild(e); return e; };
  const sv = dirt.firstElementChild || dirt, fxs = fx.firstElementChild || fx, hs = hud.firstElementChild || hud;
  const spotG = g(sv), foamG = g(sv), sparkG = g(fxs), dropG = g(fxs), popG = g(fxs), handG = g(fxs);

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
  // where they stand (their feet): in the tub, waiting on the floor (right), done (left)
  const SEAT = { x: 585, y: 394, s: 300 }, MAT = i => ({ x: 922 + i * 50, y: 486 + (i % 2) * 8, s: 82 }), DONE = i => ({ x: 110 + (i % 5) * 52, y: 516 - (i % 2) * 6, s: 72 });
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
  function draw(c, dx, dy) { c.el.style.transform = `translate(${(c.x - c.s / 2 + (dx || 0)).toFixed(1)}px,${(c.y - 0.93 * c.s + (dy || 0)).toFixed(1)}px) scale(${(c.s / 100).toFixed(4)})`; }
  function hop(c, to, ms, done, parent) { c.hop = { fx: c.x, fy: c.y, fs: c.s, to, t: 0, ms, done, parent }; }
  // a point of the rig's own (its W: head, nose...) in stage px, else a fallback on its 0-100 box
  function pt(c, name, fb) {
    const W = c.rig && c.rig._I && c.rig._I.W; const p = W && W[name];
    const bx = p && isFinite(p[0]) ? p[0] : fb[0], by = p && isFinite(p[1]) ? p[1] : fb[1];
    return [c.x - c.s / 2 + bx * c.s / 100, c.y - 0.93 * c.s + by * c.s / 100];
  }

  // ---- the spots ----------------------------------------------------------------------------------------------------------
  // each one where it sits on the squishy (relative to its head top or its nose, in its box's units), how it looks
  // (head and ears: up from the nose by that share of the squishy's own nose-to-top height, its D)
  const PLACES = {
    head: [['nose', 0, -0.68, 1]],
    ear: [['nose', -21, -0.86, 1], ['nose', 21, -0.86, 1]],
    mud: [['nose', -19, -3], ['nose', 19, -3], ['nose', 0, -15], ['nose', -11, 10], ['nose', 12, 10]],
  };
  const FB = { head: [50, 14], nose: [50, 50] };
  const mudSvg = (r, seed) => { let a = seed, rn = () => (a = (a * 16807) % 2147483647) / 2147483647, d = ''; for (let i = 0; i <= 10; i++) { const t = i / 10 * Math.PI * 2, rr = r * (0.72 + 0.5 * rn()); d += (i ? 'L' : 'M') + (Math.cos(t) * rr).toFixed(1) + ' ' + (Math.sin(t) * rr * 0.8).toFixed(1); } return `<path d="${d}Z" fill="#8b5a2b" stroke="#6b3f18" stroke-width="1.5" stroke-linejoin="round" opacity=".92"/><circle cx="${(-r * 0.3).toFixed(1)}" cy="${(-r * 0.2).toFixed(1)}" r="${(r * 0.22).toFixed(1)}" fill="#a8743f"/><circle cx="${(r * 0.35).toFixed(1)}" cy="${(r * 0.25).toFixed(1)}" r="${(r * 0.15).toFixed(1)}" fill="#6b3f18"/>`; };
  const SPOT_SVG = {
    mud: (r, s) => mudSvg(r, s),
    ear: r => `<circle r="${r}" fill="#c98f2e" stroke="#7a4a12" stroke-width="1.6" opacity=".95"/><circle cx="${-r * 0.3}" cy="${-r * 0.3}" r="${r * 0.35}" fill="#f0c35a"/><circle cx="${r * 0.35}" cy="${r * 0.2}" r="${r * 0.22}" fill="#8a5a1a"/>`,
    head: (r, s) => { let p = ''; for (let i = 0; i < 7; i++) { const a = -Math.PI * (0.1 + 0.8 * i / 6), x = Math.cos(a) * r * 0.8, y = Math.sin(a) * r * 0.5; p += `<path d="M${x.toFixed(1)} ${(y + 4).toFixed(1)}q${(-4 + (i % 2) * 8)} -10 ${(x * 0.2).toFixed(1)} -16" stroke="#7a5a3a" stroke-width="3.4" fill="none" stroke-linecap="round"/>`; } return mudSvg(r * 0.9, s) + p + `<path d="M${-r * 0.4} ${-r * 1.4}q-5-7 0-14q5-7 0-14M${r * 0.3} ${-r * 1.5}q-5-7 0-14q5-7 0-14" stroke="#8bc34a" stroke-width="2.6" fill="none" stroke-linecap="round" opacity=".85"/>`; },
  };
  // the little sign by each spot: the tool it wants
  const sign = (tool, x, y) => `<g transform="translate(${x} ${y})"><circle r="15" fill="#fff" stroke="${BR}" stroke-width="2.2"/><g transform="scale(.68)">${ICON[tool]}</g></g>`;

  // ---- the game ---------------------------------------------------------------------------------------------------------------
  let L = null, level = -1, mode = 'home', tool = 'sponge', cur = null, queue = [], done = [], T = 0, hearts = 0, coldT = 0, temp = 80, score = 0, mistakes = 0, cleaned = 0, spotsDone = 0, combo = 0, bestCombo = 0;
  let foam = [], rinseNeed = false, finishing = 0, grumpAt = 0, tickleAt = 0, shiverAt = 0, hintT = 0, endAt = 0, endHow = '';
  let SAVE = {}; try { SAVE = JSON.parse(localStorage.getItem('bubblescrub.v1') || '{}'); } catch (e) { /* none */ }
  const save = () => { try { localStorage.setItem('bubblescrub.v1', JSON.stringify(SAVE)); } catch (e) { /* full */ } };
  let seed = 1; const rnd = () => (seed = (seed * 16807) % 2147483647) / 2147483647;

  function newSpots(c) {
    const n = Math.round(lerp(L.spots[0], L.spots[1], rnd())), kinds = L.kinds, out = [], used = {};
    // at least one of each kind the level has (so every tool gets used), then any
    const ks = c.key === 'bao' ? kinds.filter(k => k !== 'ear') : kinds;   // (Bao is a bun: no ears)
    const want = ks.slice(); while (want.length < n) want.push(ks[Math.floor(rnd() * ks.length)]);
    for (const k of want.slice(0, n)) {
      const free = PLACES[k].filter((p, i) => !used[k + i]); if (!free.length) continue;
      const i = PLACES[k].indexOf(free[Math.floor(rnd() * free.length)]); used[k + i] = 1;
      const [anchor, dx, dy, rel] = PLACES[k][i];
      out.push({ kind: k, anchor, dx, dy, rel, r: k === 'ear' ? 8 : k === 'head' ? 13 : 10 + rnd() * 3, hp: 100, seed: 1 + Math.floor(rnd() * 9999), x: 0, y: 0, el: null, tickle: false });
    }
    if (L.tickle && out.length) out[Math.floor(rnd() * out.length)].tickle = true;
    return out;
  }
  function begin(i) {
    level = i; L = i === LEVELS.length ? BLITZ : LEVELS[i]; mode = 'play'; seed = 7 + (Date.now() % 100000);
    T = 0; hearts = L.blitz ? 3 : 0; coldT = 0; temp = 82; score = 0; mistakes = 0; cleaned = 0; spotsDone = 0; combo = 0; bestCombo = 0; endAt = 0; tool = 'sponge'; drawTray();
    for (const k in CR) { CR[k].el.style.visibility = 'hidden'; CR[k].mud.innerHTML = ''; CR[k].hop = null; }
    demoC = null; queue = L.squad.slice(); done = []; cur = null; foam.forEach(f => f.el.remove()); foam = []; spotG.innerHTML = ''; sparkG.innerHTML = ''; popG.innerHTML = '';
    queue.forEach((k, j) => { const c = creature(k); c.el.style.visibility = ''; c.spots = newSpots(c); put(c, MAT(j), crl2); ext(c, { frown: 0.25, smile: -0.2 }); dressMud(c); });
    show(null); big(L.blitz ? 'BATH BLITZ!' : 'BATH TIME!', 1.2); next();
  }
  // the next one hops in from the mat
  function next() {
    cur = null; rinseNeed = false; finishing = 0;
    if (!queue.length) { if (L.blitz) refill(); else return end('clean'); }
    const k = queue.shift(), c = creature(k); c.mud.innerHTML = '';
    queue.forEach((q, j) => hop(CR[q], MAT(j), 380, null));
    hop(c, SEAT, 700, () => { cur = c; snd.plop(); splash(585, 330, 10); ext(c, { frown: 0.3, smile: -0.25 }); buildSpots(c); }, crl);
  }
  // Blitz: the clean ones by the sink get muddy again and go back to the mat
  function refill() { const k = done.shift() || L.squad[Math.floor(rnd() * L.squad.length)]; const c = creature(k); c.spots = newSpots(c); put(c, MAT(queue.length), crl2); dressMud(c); queue.push(k); }
  function dressMud(c) { // a little mud on the ones waiting
    c.mud.innerHTML = c.spots.slice(0, 3).map((s, i) => `<g data-i="${i}">${mudSvg(5 + (i % 2) * 2, s.seed)}</g>`).join('');
  }
  // its height from the nose to the top of its head (ears included), measured on its drawing once
  function height(c) {
    if (c.D) return c.D;
    let top = 14; try { const svg = c.el.querySelector('svg'); const bb = svg && svg.getBBox(); if (bb && bb.height > 10) top = bb.y; } catch (e) { /* none */ }
    const W = c.rig && c.rig._I && c.rig._I.W, ny = W && W.nose ? W.nose[1] : 54;
    return (c.D = clamp(ny - top, 24, 56));
  }
  function buildSpots(c) {
    height(c); spotG.innerHTML = '';
    c.spots.forEach(s => { s.el = g(spotG, `<g class="d">${SPOT_SVG[s.kind](s.r, s.seed)}</g>${sign(TOOL_OF[s.kind], 0, 0)}`); s.d = s.el.firstChild; s.sg = s.el.lastChild; });
  }
  function end(how) {
    if (endAt) return; endAt = T + (how === 'clean' ? 0.9 : 0.4); endHow = how;
    if (how === 'clean') { big('ALL CLEAN!', 1.4, '#9fe0f8'); snd.clean(); } else if (how === 'hearts') { big('BATH’S OVER!', 1.4, '#ffb3a8'); snd.bad(); }
  }
  function stars() { if (L.blitz || endHow !== 'clean') return 0; return mistakes <= 1 ? 3 : mistakes <= 3 ? 2 : 1; }
  // an oops: a wrong tool, a splash, cold water (Blitz: a heart)
  function oops() { mistakes++; combo = 0; if (L.blitz && hearts > 0) { hearts--; heartPop = 1; if (hearts <= 0) end('hearts'); } }
  let heartPop = 0;

  // ---- your finger ---------------------------------------------------------------------------------------------------------
  let down = false, px = 0, py = 0, lx = 0, ly = 0, rubbed = 0, speed = 0, over = false;
  function toStage(e) { const r = S.getBoundingClientRect(), k = r.width / 1170; return [(e.clientX - r.left) / k, (e.clientY - r.top) / k]; }
  S.addEventListener('pointerdown', e => {
    if (mode !== 'play' || e.target.closest('button,.card')) return;
    e.preventDefault(); snd.on(); try { S.setPointerCapture(e.pointerId); } catch (x) { /* none */ }
    [px, py] = toStage(e); lx = px; ly = py; down = true; over = true;
    // the hot tap warms the water
    if (L.temp && Math.hypot(px - 320, py - 314) < 34) { temp = Math.min(100, temp + 38); snd.warm(); pop('warmer!', 320, 270, 20, '#ffb08a'); steam(320, 300); down = false; }
  });
  S.addEventListener('pointermove', e => { [px, py] = toStage(e); over = true; });
  const up = () => { down = false; }; S.addEventListener('pointerup', up); S.addEventListener('pointercancel', up); S.addEventListener('pointerleave', () => { over = false; });
  addEventListener('keydown', e => { const i = '1234'.indexOf(e.key); if (i >= 0 && mode === 'play') pick(TOOLS[i].id); });

  function rub(dt) {
    const d = Math.hypot(px - lx, py - ly); lx = px; ly = py; speed = lerp(speed, d / Math.max(dt, 0.001), 0.3);
    if (!down || !cur || finishing || endAt) return;
    const c = cur, onBody = Math.hypot(px - c.x, (py - (c.y - 0.55 * c.s)) * 1.25) < c.s * 0.42;
    if (tool === 'rinse') { rinse(d); return; }
    if (!onBody || d <= 0) return;
    const cold = L.temp && temp < 35;
    let hit = null; for (const s of c.spots) if (s.hp > 0 && Math.hypot(px - s.x, py - s.y) < s.r * 1.7 + 8) { hit = s; break; }
    if (hit && TOOL_OF[hit.kind] !== tool) {   // the wrong tool on a spot
      if (T > grumpAt) { grumpAt = T + 1.2; oops(); snd.grump(); ext(c, { frown: 0.9, smile: -0.8 }); pop(`Not the ${TOOLS.find(t => t.id === tool).name.toLowerCase()}!`, hit.x, hit.y - 40, 20, '#ffb3a8'); wobble = 0.5; setTimeout(() => cur === c && ext(c, { close: 0.6, smile: 0.5 }), 900); }
      return;
    }
    if (hit && hit.tickle && speed > 520) {   // a ticklish spot rubbed too fast: a splash
      if (T > tickleAt) { tickleAt = T + 1.6; oops(); snd.giggle(); setTimeout(() => snd.splash(), 120); play(c, 'bath_splash'); splash(c.x, 320, 16); hit.hp = Math.min(100, hit.hp + 25); pop('Ticklish! Slower…', hit.x, hit.y - 44, 21, '#ffd6e4'); setTimeout(() => cur === c && play(c, 'idle'), 1400); }
      return;
    }
    if (tool !== 'rinse') { rubbed += d; addFoam(px, py, d); }
    if (rubbed > 46) { rubbed = 0; Math.random() < 0.5 ? snd.squeak() : snd.scrub(); }
    if (!hit) return;
    if (hit.tickle && T > tickleAt - 1) { if (Math.random() < 0.04) snd.giggle(); wobble = Math.max(wobble, 0.12); }
    hit.hp -= d * (cold ? 0.14 : 0.36);
    ext(c, { close: 0.65, smile: 0.55, hap: 0.3 });
    if (hit.hp <= 0) {
      hit.hp = 0; spotsDone++; combo++; bestCombo = Math.max(bestCombo, combo); score += 100 * Math.min(5, combo);
      snd.clean(); sparkle(hit.x, hit.y, 6); pop('+' + 100 * Math.min(5, combo), hit.x, hit.y - 30, 22, '#ffe27a');
      if (c.spots.every(s => s.hp <= 0)) { rinseNeed = true; hintT = 4; pop('Now rinse!', c.x, 120, 28, '#9fe0f8'); }
    }
  }
  function rinse(d) {
    // the shower's spray where the finger is: suds near it wash away
    if (Math.random() < 0.6) drop(px + (Math.random() - 0.5) * 30, py - 20, 1);
    if (Math.random() < 0.15) snd.rinse();
    let n = 0; for (const f of foam) if (!f.gone && Math.hypot(f.x - px, f.y - py) < 58) { f.gone = T; n++; }
    if (cur && rinseNeed && foam.filter(f => !f.gone).length < 10 && !finishing) finish();
  }
  function finish() {
    const c = cur; finishing = 1; rinseNeed = false; cleaned++;
    foam.forEach(f => { if (!f.gone) f.gone = T; });
    play(c, 'bath_shake'); ext(c, { smile: 0.8, hap: 0.6 }); snd.splash(); splash(c.x, 300, 12); sparkle(c.x, c.y - 0.6 * c.s, 10);
    score += 250; pop('SQUEAKY CLEAN!', c.x, 110, 30, '#9fe0f8');
    if (L.blitz && cleaned % 5 === 0 && hearts < 3) { hearts++; pop('+1 heart', 1090, 90, 22, '#ff9ec4'); }   // (every five clean: a heart back)
    setTimeout(() => {
      if (cur !== c) return; play(c, 'happy'); spotG.innerHTML = '';
      hop(c, DONE(done.length % 6), 700, () => { done.push(c.key); setTimeout(() => play(c, 'idle'), 800); next(); }, crl2);
      cur = null;
    }, 1300);
  }

  // ---- particles: suds, sparkles, drops, words ------------------------------------------------------------------------------
  function addFoam(x, y, d) {
    if (foam.length > 170 || Math.random() > Math.min(1, d / 14)) return;
    const r = 5 + Math.random() * 9, f = { x: x + (Math.random() - 0.5) * 30, y: y + (Math.random() - 0.5) * 20, r, born: T, gone: 0 };
    f.el = g(foamG, `<circle r="${r.toFixed(1)}" fill="#fff" stroke="#bfe3f2" stroke-width="1.6"/><circle cx="${(-r * 0.3).toFixed(1)}" cy="${(-r * 0.3).toFixed(1)}" r="${(r * 0.25).toFixed(1)}" fill="#e8f7ff"/>`);
    f.el.setAttribute('transform', `translate(${f.x.toFixed(1)} ${f.y.toFixed(1)}) scale(0.2)`);
    foam.push(f); if (Math.random() < 0.25) snd.fizz();
  }
  const PARTS = [];
  function sparkle(x, y, n) { for (let i = 0; i < n; i++) PARTS.push({ kind: 'spark', x, y, vx: (Math.random() - 0.5) * 260, vy: -80 - Math.random() * 200, t: 0, life: 0.7 + Math.random() * 0.4, r: 6 + Math.random() * 8 }); }
  function drop(x, y, n) { for (let i = 0; i < n; i++) PARTS.push({ kind: 'drop', x, y, vx: (Math.random() - 0.5) * 60, vy: 120 + Math.random() * 160, t: 0, life: 0.5, r: 4 }); }
  function splash(x, y, n) { for (let i = 0; i < n; i++) PARTS.push({ kind: 'drop', x: x + (Math.random() - 0.5) * 160, y, vx: (Math.random() - 0.5) * 320, vy: -220 - Math.random() * 260, t: 0, life: 1, r: 5, g: 1 }); }
  function steam(x, y) { for (let i = 0; i < 5; i++) PARTS.push({ kind: 'steam', x: x + (Math.random() - 0.5) * 30, y, vx: (Math.random() - 0.5) * 20, vy: -50 - Math.random() * 30, t: 0, life: 1.4, r: 14 + Math.random() * 10 }); }
  const SPARK = r => `<path d="M0 ${-r}Q${r * 0.18} ${-r * 0.18} ${r} 0Q${r * 0.18} ${r * 0.18} 0 ${r}Q${-r * 0.18} ${r * 0.18} ${-r} 0Q${-r * 0.18} ${-r * 0.18} 0 ${-r}Z" fill="#fff6b0" stroke="${BR}" stroke-width="1.4"/>`;
  function stepParts(dt) {
    let sp = '', dp = '';
    for (let i = PARTS.length - 1; i >= 0; i--) {
      const p = PARTS[i]; p.t += dt; if (p.t > p.life) { PARTS.splice(i, 1); continue; }
      p.vy += (p.kind === 'drop' ? (p.g ? 900 : 500) : p.kind === 'spark' ? 300 : -10) * dt; p.x += p.vx * dt; p.y += p.vy * dt;
      const a = clamp(1 - p.t / p.life, 0, 1).toFixed(2);
      if (p.kind === 'spark') sp += `<g transform="translate(${p.x.toFixed(1)} ${p.y.toFixed(1)}) rotate(${(p.t * 200).toFixed(0)})" opacity="${a}">${SPARK(p.r)}</g>`;
      else if (p.kind === 'drop') dp += `<path transform="translate(${p.x.toFixed(1)} ${p.y.toFixed(1)}) rotate(${(Math.atan2(p.vy, p.vx) * 180 / Math.PI - 90).toFixed(0)})" d="M0-7q6 8 0 12q-6-4 0-12z" fill="#bfe9fa" stroke="#4aa3d0" stroke-width="1.4" opacity="${a}"/>`;
      else dp += `<circle cx="${p.x.toFixed(1)}" cy="${p.y.toFixed(1)}" r="${(p.r * (1 + p.t)).toFixed(1)}" fill="#fff" opacity="${(a * 0.5).toFixed(2)}"/>`;
    }
    sparkG.innerHTML = sp; dropG.innerHTML = dp;
  }
  const POPS = [];
  const outText = (t, x, y, size, fill, edge) => `<text x="${x}" y="${y}" font-family="Fredoka,sans-serif" font-weight="700" font-size="${size}" text-anchor="middle" fill="${fill}" stroke="${edge || BR}" stroke-width="${(size * 0.28).toFixed(1)}" stroke-linejoin="round" paint-order="stroke">${t}</text>`;
  function pop(text, x, y, size, col) { POPS.push({ text, x: clamp(x, 120, 1050), y, size, col, t: 0, dur: 1.2 }); if (POPS.length > 8) POPS.shift(); }
  let bigText = '', bigCol = '#fff', bigT = 0;
  function big(t, d, col) { bigText = t; bigT = d; bigCol = col || '#fff'; }
  function stepPops(dt) {
    let h = '';
    for (let i = POPS.length - 1; i >= 0; i--) { const p = POPS[i]; p.t += dt; if (p.t > p.dur) { POPS.splice(i, 1); continue; } const k = p.t / p.dur, sc = p.t < 0.1 ? lerp(0.4, 1.15, p.t / 0.1) : p.t < 0.18 ? lerp(1.15, 1, (p.t - 0.1) / 0.08) : 1; h += `<g transform="translate(${p.x.toFixed(1)} ${(p.y - 30 * k).toFixed(1)}) scale(${sc.toFixed(3)})" opacity="${(k > 0.75 ? (1 - k) * 4 : 1).toFixed(2)}">${outText(p.text, 0, 0, p.size, p.col)}</g>`; }
    if (bigT > 0) { bigT -= dt; h += `<g opacity="${clamp(bigT * 4, 0, 1).toFixed(2)}">${outText(bigText, 585, 112, 50, bigCol)}</g>`; }
    popG.innerHTML = h;
  }

  // ---- the HUD -----------------------------------------------------------------------------------------------------------
  const pillTxt = (x, y, w, txt, icon, col) => `<rect x="${x}" y="${y}" width="${w}" height="38" rx="19" fill="${BR}"/><rect x="${x + 3}" y="${y + 3}" width="${w - 6}" height="31" rx="15.5" fill="#fff6e4"/>${icon ? `<g transform="translate(${x + 20} ${y + 18})">${icon}</g>` : ''}<text x="${x + w / 2 + 12}" y="${y + 26}" font-family="Fredoka,sans-serif" font-weight="700" font-size="20" text-anchor="middle" fill="${col || '#5a3320'}">${txt}</text>`;
  const STAR = `<path transform="scale(.85)" d="M0-12l3.7 7.6 8.3 1.2-6 5.9 1.4 8.3L0 7.1l-7.4 3.9 1.4-8.3-6-5.9 8.3-1.2z" fill="#ffd23d" stroke="${BR}" stroke-width="2.4" stroke-linejoin="round"/>`;
  const TUB = `<path d="M-11 -2h22q0 9-11 9t-11-9z" fill="#fff" stroke="${BR}" stroke-width="2"/><circle cx="-4" cy="-6" r="3" fill="#bfe9fa" stroke="${BR}" stroke-width="1.2"/><circle cx="3" cy="-7" r="2.4" fill="#bfe9fa" stroke="${BR}" stroke-width="1.2"/>`;
  let hudKey = '';
  function drawHud() {
    if (mode !== 'play' || !L) { hs.innerHTML = ''; hudKey = ''; return; }
    const c = cur, prog = c ? c.spots.reduce((a, s) => a + (100 - s.hp), 0) / (c.spots.length * 100) : 0;
    const f = clamp(rinseNeed ? 0.85 + 0.15 * (1 - foam.filter(x => !x.gone).length / Math.max(1, foam.length)) : prog * 0.85, 0, 1);
    const key = [level, hearts, mistakes, Math.round(heartPop * 8), Math.round(f * 50), score, cleaned, queue.length, Math.round(temp / 4), !!(c), rinseNeed, Math.round(T * 4) % 2].join('|');
    if (key === hudKey) return; hudKey = key;
    let h = '';
    h += `<g transform="translate(92 22)">${outText(L.name, 0, 30, 30, '#fff0c4').replace('text-anchor="middle"', 'text-anchor="start"')}<rect x="0" y="44" width="${L.blitz ? 70 : 88}" height="22" rx="11" fill="#fff"/><rect x="2" y="46" width="${L.blitz ? 66 : 84}" height="18" rx="9" fill="#ff8a3d"/><text x="${L.blitz ? 35 : 44}" y="60" font-family="Fredoka,sans-serif" font-weight="700" font-size="12.5" text-anchor="middle" fill="#fff" letter-spacing=".6">${L.blitz ? 'BLITZ' : 'BATH ' + (level + 1)}</text><rect x="${L.blitz ? 76 : 94}" y="44" width="84" height="22" rx="11" fill="#fff"/><rect x="${L.blitz ? 78 : 96}" y="46" width="80" height="18" rx="9" fill="${TIER[L.tier]}"/><text x="${L.blitz ? 118 : 136}" y="60" font-family="Fredoka,sans-serif" font-weight="700" font-size="12.5" text-anchor="middle" fill="#fff" letter-spacing=".6">${L.tier}</text></g>`;
    // CLEAN: the one in the tub; its stars at the spots' end and the rinse
    const MX = 440, MW = 262;
    h += outText('CLEAN', MX - 46, 44, 20, '#ffe27a') + `<rect x="${MX}" y="20" width="${MW}" height="30" rx="15" fill="${BR}"/><rect x="${MX + 2.5}" y="22.5" width="${MW - 5}" height="24" rx="12" fill="#8a5530"/><rect x="${MX + 10}" y="27" width="${MW - 20}" height="15" rx="7.5" fill="${BR}"/>`;
    h += `<rect x="${MX + 11.5}" y="28.5" width="${Math.max(0, (MW - 23) * f).toFixed(1)}" height="12" rx="6" fill="url(#cleanG)"/>`;
    h += `<defs><linearGradient id="cleanG" x1="0" y1="0" x2="0" y2="1"><stop offset="0" stop-color="#c9f3ff"/><stop offset="1" stop-color="#3fb4e8"/></linearGradient></defs>`;
    if (rinseNeed && Math.round(T * 4) % 2) h += `<rect x="${MX}" y="20" width="${MW}" height="30" rx="15" fill="none" stroke="#9fe0f8" stroke-width="4"/>`;
    // the squad: how many done of how many (Blitz: the score)
    if (L.blitz) h += `<g>${pillTxt(716, 16, 140, score.toLocaleString('en-US'), STAR)}</g>`;
    else h += `<g>${pillTxt(716, 16, 112, cleaned + ' / ' + L.squad.length, TUB)}</g>`;
    if (L.blitz) {
      h += `<rect x="1036" y="16" width="116" height="46" rx="23" fill="${BR}"/><rect x="1039" y="19" width="110" height="38" rx="19" fill="#fff6e4"/>`;
      for (let i = 0; i < 3; i++) { const hp = i === hearts ? heartPop : 0; h += `<path transform="translate(${1066 + i * 28} ${38 + 3 * hp}) scale(${(1 + 0.6 * hp).toFixed(2)})" d="M0 11l-10.5-10a6.6 6.6 0 0 1 10.5-8a6.6 6.6 0 0 1 10.5 8z" fill="${i < hearts ? '#ff4f6d' : '#d9c9bb'}" stroke="${BR}" stroke-width="2.6" stroke-linejoin="round"/>`; }
    } else h += `<g>${pillTxt(1046, 16, 112, mistakes + ' oops', '', mistakes > 3 ? '#e0533d' : '#5a3320')}</g>`;
    // the water's warmth (levels with it)
    if (L.temp) {
      const t = clamp(temp / 100, 0, 1), cold = temp < 35;
      h += `<g transform="translate(36 268)"><rect x="-14" y="-70" width="28" height="118" rx="14" fill="${BR}"/><rect x="-10" y="-66" width="20" height="110" rx="10" fill="#fff6e4"/><rect x="-10" y="${(-66 + 110 * 0.62).toFixed(1)}" width="20" height="2" fill="#5aa9ff"/><rect x="-5" y="${(36 - 96 * t).toFixed(1)}" width="10" height="${(96 * t).toFixed(1)}" rx="5" fill="${cold ? '#5aa9ff' : '#ff8a3d'}"/><circle cy="40" r="16" fill="${cold ? '#5aa9ff' : '#ff8a3d'}" stroke="${BR}" stroke-width="3"/></g>` + outText(cold ? 'COLD!' : 'WARM', 36, 342, 15, cold ? '#bfe9fa' : '#ffd2a8');
      if (cold) h += outText('tap the hot tap', 320, 268, 15, '#ffd2a8');
    }
    hs.innerHTML = h;
  }
  // the tray of tools
  function drawTray() {
    tray.innerHTML = TOOLS.map((t, i) => { const sel = t.id === tool, x = 64 + i * 128; return `<button class="tool" data-t="${t.id}" aria-label="${t.name}" style="left:${x - 32}px"><svg width="64" height="90" viewBox="-32 -32 64 90"><circle r="${sel ? 33 : 28}" fill="${sel ? '#ffd23d' : BR}"/><circle r="${sel ? 28 : 25}" fill="#fff6e4"/><g transform="scale(${sel ? 1.35 : 1.12})">${ICON[t.id]}</g>${outText(t.name, 0, sel ? 47 : 44, sel ? 13 : 11.5, sel ? '#ffe27a' : '#fff6e4')}</svg></button>`; }).join('');
    tray.style.visibility = mode === 'play' ? '' : 'hidden';
  }
  function pick(id) { if (tool === id) return; tool = id; snd.tap(); drawTray(); }
  tray.addEventListener('pointerdown', e => { const b = e.target.closest('.tool'); if (!b) return; e.stopPropagation(); snd.on(); pick(b.dataset.t); });
  // the tool in your hand
  function drawHand() {
    if (mode !== 'play' || !over || (!down && matchMedia('(pointer: coarse)').matches)) { handG.innerHTML = ''; return; }
    const w = down ? Math.sin(T * 30) * 8 : 0;
    handG.innerHTML = `<g transform="translate(${px.toFixed(1)} ${py.toFixed(1)}) rotate(${(-12 + w).toFixed(1)}) scale(1.6)">${ICON[tool]}</g>` + (tool === 'rinse' && down ? `<g transform="translate(${px.toFixed(1)} ${py.toFixed(1)})"><path d="M-14 -4l-6 24M0 0v26M14 -4l6 24" stroke="#9fd8f0" stroke-width="3" stroke-linecap="round" stroke-dasharray="4 6"/></g>` : '');
  }

  // ---- buttons in the room: back, sound --------------------------------------------------------------------------------------
  const orb = (x, y, html, label) => { const b = $('button', 'orb', S); b.style.left = x + 'px'; b.style.top = y + 'px'; b.setAttribute('aria-label', label); b.innerHTML = `<svg viewBox="0 0 62 66" width="62" height="66"><circle cx="31" cy="35" r="31" fill="${BR}"/><circle cx="31" cy="31" r="31" fill="#6e3c1b"/><circle cx="31" cy="31" r="27.5" fill="#fff"/><circle cx="31" cy="31" r="24.5" fill="#f98a37"/>${html}</svg>`; return b; };
  const bBack = orb(19, 17, '<path d="M36 20L25 31l11 11" stroke="#fff" stroke-width="5" fill="none" stroke-linecap="round" stroke-linejoin="round"/>', 'Back to the baths');
  const bSnd = orb(10, 466, '<path d="M19 26h6l8-7v24l-8-7h-6z" fill="#fff"/><path id="sw" d="M38 24a10 10 0 0 1 0 14M42 19a17 17 0 0 1 0 24" stroke="#fff" stroke-width="3.4" fill="none" stroke-linecap="round"/><path id="sx" d="M38 26l9 10M47 26l-9 10" stroke="#fff" stroke-width="3.4" stroke-linecap="round" style="display:none"/>', 'Sound on or off');
  bSnd.style.transform = 'scale(.7)'; bSnd.style.transformOrigin = '0 100%';
  bSnd.onclick = () => { snd.on(); snd.mute(!snd.muted); bSnd.querySelector('#sw').style.display = snd.muted ? 'none' : ''; bSnd.querySelector('#sx').style.display = snd.muted ? '' : 'none'; };
  bBack.onclick = () => { snd.tap(); home(); };

  // ---- the cards -------------------------------------------------------------------------------------------------------------
  const veil = $('div', 'veil', S), ttl = $('h1', '', S); ttl.id = 'ttl'; ttl.innerHTML = 'Bubble <em>Scrub</em><small>Rub the mud off, rinse the suds, next!</small>';
  const card = $('div', 'card', S); const stars3 = n => [0, 1, 2].map(i => (i < n ? '★' : '☆')).join('');
  function show(html) { CAM.style.transform = html ? 'translateX(-300px)' : ''; card.hidden = veil.hidden = !html; if (html) card.innerHTML = html; ttl.hidden = mode !== 'home'; bBack.style.display = mode === 'home' ? 'none' : ''; tray.style.visibility = html || mode !== 'play' ? 'hidden' : ''; if (html) hs.innerHTML = ''; hudKey = ''; }
  const nextLv = () => { for (let i = 0; i < LEVELS.length; i++) if (!SAVE[i]) return i; return LEVELS.length - 1; };
  function home() {
    mode = 'home'; L = null; cur = null; endAt = 0; spotG.innerHTML = ''; foam.forEach(f => f.el.remove()); foam = []; handG.innerHTML = '';
    demo();
    show(`<h2>HOW TO PLAY</h2><ul class="rules"><li><i>1</i>Pick the tool each spot asks for: sponge for mud, shampoo for a messy head, the swab for ears.</li><li><i>2</i>Rub it with your finger until it sparkles. The wrong tool makes them grumpy.</li><li><i>3</i>All clean? Pick the shower and rinse the suds off. Next squishy!</li></ul>
      <div class="lvs">${LEVELS.map((l, i) => `<button class="lv" data-t="${l.tier}" data-l="${i}" aria-label="Bath ${i + 1}, ${l.name}">${i + 1}<span>${stars3(SAVE[i] || 0)}</span></button>`).join('')}</div>
      <div class="row"><button class="b" data-l="${nextLv()}">PLAY</button><button class="b hot" data-l="${LEVELS.length}">BLITZ</button></div>
      <div class="note tiers">Your bathroom's renovation: ${Object.keys(window.BATH_ROOMS || {}).map(Number).map(t => `<button class="tr${t === tier ? ' on' : ''}" data-tier="${t}" aria-label="Tier ${t}">Tier ${t}</button>`).join('')}</div><div class="note" style="margin-top:6px">A sketch: in the app it's your own bathroom. Best Blitz: ${(SAVE.blitz || 0).toLocaleString('en-US')}. Sound on for the squeaks.</div>`);
  }
  // the room at rest: the squad waiting on the mat, one in the tub mid-scrub
  function demo() {
    L = LEVELS[2]; seed = 42;
    for (const k in CR) { CR[k].el.style.visibility = 'hidden'; CR[k].hop = null; CR[k].mud.innerHTML = ''; }
    const keys = ['mittens', 'biscuit', 'nibbles', 'duchess'];
    keys.forEach((k, j) => { const c = creature(k); c.el.style.visibility = ''; c.spots = newSpots(c); c.mud.innerHTML = ''; if (j === 0) { put(c, SEAT, crl); cur = null; } else { put(c, MAT(j - 1), crl2); dressMud(c); } });
    const c = CR.mittens; buildSpots(c); demoC = c; ext(c, { close: 0.65, smile: 0.55 });
    for (let i = 0; i < 26; i++) { const a = i / 26 * Math.PI * 2; addFoam(c.x + 40 + Math.cos(a) * 34, c.y - 0.62 * c.s + Math.sin(a) * 20, 30); }
  }
  let demoC = null;
  function intro(i) {
    const l = i === LEVELS.length ? BLITZ : LEVELS[i]; mode = 'intro'; level = i;
    show(`<div class="mid"><div><span class="pill">${l.blitz ? 'BLITZ' : 'BATH ' + (i + 1)}</span> &nbsp;<span class="pill" style="background:${TIER[l.tier]}">${l.tier}</span></div><div class="big">${l.name}</div><div class="tip">${l.tip}</div><div class="tip" style="font-size:15px;color:#9a6a44">${l.squad.map(k => NAME[k]).join(' · ')} ${l.blitz ? ' · 3 hearts' : ' · no rush: fewer oopses, more stars'}</div></div><div class="row"><button class="b alt" data-home>BACK</button><button class="b ${l.blitz ? 'hot' : ''}" data-go="${i}">PLAY</button></div>`);
  }
  function result() {
    mode = 'done'; const n = stars(), bz = !!L.blitz, coins = bz ? (score > 0 ? Math.max(5, Math.min(500, Math.floor(score / 20))) : 0) : 0;
    if (bz) SAVE.blitz = Math.max(SAVE.blitz || 0, score); else if (n > (SAVE[level] || 0)) SAVE[level] = n; save();
    const head = bz ? score.toLocaleString('en-US') + ' points' : ['', 'Clean enough!', 'Squeaky clean!', 'Sparkling!'][n];
    show(`<div class="mid" style="gap:12px"><div><span class="pill">${bz ? 'BLITZ' : 'BATH ' + (level + 1)}</span></div><div class="big">${head}</div>${bz ? `<div class="tip"><b style="color:#c26a0a">+${coins} coins!</b> ${cleaned} squishies scrubbed. Best: ${(SAVE.blitz || 0).toLocaleString('en-US')}</div>` : `<div style="font:700 44px/1 Fredoka,sans-serif;color:#ffd23d;-webkit-text-stroke:6px #6e3c1b;paint-order:stroke fill;letter-spacing:6px">${stars3(n)}</div><div class="tip" style="font-size:16px;color:#3c9a4c">${endHow === 'clean' ? 'Your squad is clean: no more stink!' : cleaned + ' of ' + L.squad.length + ' got clean'}</div>`}
      <div class="stats"><div><b>${spotsDone}</b>spots</div><div><b>${cleaned}</b>squishies</div><div><b>${mistakes}</b>oops</div><div><b>×${bestCombo}</b>combo</div></div></div>
      <div class="row"><button class="b alt" data-home>BATHS</button><button class="b ${n || bz ? 'alt' : ''}" data-go="${level}">AGAIN</button>${!bz && n && level < LEVELS.length - 1 ? `<button class="b" data-l="${level + 1}">NEXT</button>` : ''}</div>`);
    for (let i = 0; i < n; i++) setTimeout(() => snd.star(i), 200 + i * 220);
    if (coins) setTimeout(() => snd.coins(), 300);
  }
  card.addEventListener('click', e => { const b = e.target.closest('button'); if (!b) return; snd.on(); snd.tap(); if (b.dataset.tier) { setTier(+b.dataset.tier); home(); return; } if (b.dataset.go != null) begin(+b.dataset.go); else if (b.dataset.l != null) intro(+b.dataset.l); else home(); });
  card.addEventListener('pointerdown', e => e.stopPropagation());

  // ---- every frame -----------------------------------------------------------------------------------------------------------
  let last = 0, wobble = 0;
  function frame(now) {
    requestAnimationFrame(frame);
    const dt = Math.min(0.05, (now - last) / 1000 || 0.016); last = now;
    if (mode === 'play') {
      T += dt;
      if (endAt && T >= endAt && mode === 'play') { result(); }
      if (L && L.temp && !endAt) {
        temp = Math.max(0, temp - dt * 2.6 * L.temp);
        if (cur && temp < 35 && T > shiverAt) { shiverAt = T + 2.2; snd.shiver(); ext(cur, { wide: 0.6, frown: 0.4 }); pop('Brrr!', cur.x + 120, 200, 22, '#bfe9fa'); }
        // left cold too long: an oops (every 6 s of it)
        if (cur && temp < 35) { coldT += dt; if (coldT > 6) { coldT = 0; oops(); pop('Too cold!', cur.x - 120, 200, 24, '#9fe0f8'); } } else coldT = 0;
      }
      heartPop = Math.max(0, heartPop - dt * 1.5);
      rub(dt);
      if (hintT > 0) hintT -= dt;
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
      if (c.mud.childNodes.length) { const [hx, hy] = pt(c, 'nose', FB.nose); c.mud.childNodes.forEach((m, i) => m.setAttribute('transform', `translate(${(hx + (i - 1) * c.s * 0.16).toFixed(1)} ${(hy - (i % 2) * c.s * 0.12).toFixed(1)})`)); }
    }
    // the spots, stuck to the squishy's own head and nose
    const sc = cur || demoC;
    if (sc && sc.spots) for (const s of sc.spots) {
      if (!s.el) continue;
      const [ax, ay] = pt(sc, s.anchor, FB[s.anchor]); s.x = ax + s.dx * sc.s / 100; s.y = ay + (s.rel ? s.dy * (sc.D || 40) : s.dy) * sc.s / 100;
      const a = s.hp / 100;
      s.el.setAttribute('transform', `translate(${s.x.toFixed(1)} ${s.y.toFixed(1)})`);
      s.d.setAttribute('opacity', a.toFixed(2)); s.d.setAttribute('transform', `scale(${(0.7 + 0.3 * a).toFixed(2)})`);
      s.sg.setAttribute('transform', `translate(${(s.r + 16) * (s.dx < 0 ? -1 : 1)} ${-s.r - 12})`); s.sg.style.display = s.hp > 0 && mode === 'play' && tool !== TOOL_OF[s.kind] ? '' : 'none';
    }
    // the suds: they swell in, and fade when rinsed
    for (let i = foam.length - 1; i >= 0; i--) {
      const f = foam[i]; let sc2 = Math.min(1, (T - f.born) * 6 + 0.2), op = 1;
      if (mode !== 'play') sc2 = 1;
      if (f.gone) { const u = (T - f.gone) / 0.35; if (u >= 1) { f.el.remove(); foam.splice(i, 1); continue; } op = 1 - u; sc2 *= 1 - 0.4 * u; }
      f.el.setAttribute('transform', `translate(${f.x.toFixed(1)} ${(f.y + (f.gone ? (T - f.gone) * 40 : 0)).toFixed(1)}) scale(${sc2.toFixed(2)})`); if (op < 1) f.el.setAttribute('opacity', op.toFixed(2));
    }
    stepParts(dt); stepPops(dt); drawHud(); drawHand();
    if (mode === 'play' && rinseNeed && hintT <= 0 && tool !== 'rinse' && Math.round(T * 2) % 4 === 0 && !POPS.length) pop('pick RINSE', 714, 420, 18, '#9fe0f8');
  }

  // ---- fit the window ------------------------------------------------------------------------------------------------------
  function fit() { const w = innerWidth - 22, h = innerHeight - 22, k = Math.min(w / 1170, h / 540); BOX.style.width = 1170 * k + 'px'; BOX.style.height = 540 * k + 'px'; S.style.transform = `scale(${k})`; }
  addEventListener('resize', fit); fit();
  const boot = () => { if (!window.RiveRig || !window.RiveRig.REST) { setTimeout(boot, 30); return; } setTier(tier); home(); requestAnimationFrame(frame); };
  boot();
  window.__bs = { begin, home, intro, get cur() { return cur; }, get L() { return L; }, pick, get foam() { return foam; }, get state() { return { mode, hearts, score, cleaned, mistakes, rinseNeed, temp, tool, tier }; }, setTier, set: (x, y, d) => { px = x; py = y; down = d; over = true; } };
})();
