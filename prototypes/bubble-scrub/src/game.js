// Bubble Scrub: the bathroom's game (2026-12-01, a playable sketch; not in the app). The point is each squishy's clean
// meter (the user: "the whole point of the game is to fill up the character clean meter"), so there are no levels and
// no stars: you pick who needs a bath (their meters shown, the dirty ones picked for you), and how dirty each one is
// comes from its meter (a little mud at 80 %; mud, earwax and a messy head near 0). Scrubbing each spot with the right
// tool fills the meter, the rinse with the shower tops it up to full; the wrong tool just makes them grumpy for a moment.
// What to use is always on screen (2026-12-08, the user: "it needs to be more clear" which to use): the next step under
// the tub, beside each tool what it cleans and how much of it is left, the tool to use pulsing, the others dimmed while
// they have nothing to do. The shower comes off its hook as soon as you pick it and follows your finger or mouse on its
// hose (the user: "the water thing should already be at where our mouse is"); it sprays while you press. Duchess is
// ticklish (her pink spot: slowly). On a bath of three or more the water cools (the hot tap glows), and once it's cold
// nothing washes till you warm it up (the user: "do not allow us to continue bathing them until we get it heated up
// again"). Up to three sit in the tub at once (the user: "put them in the bath (total of 3)"): the one being washed in
// the middle, the others soaking either side till it's their turn (tap one to wash it now); the rest wait on the mat.
// No clock (the user: "there is no need for a timer"), and nothing to fail and no Blitz (2026-12-08: "blitz mode is
// irrelevant and there shouldn't be anything related to fails").
// The bathroom is the player's own at its renovation tier (the user: "the bathroom needs to match the room's texture
// level"): its walls, floor, ceiling and pieces drawn by the house (src/rooms: house-test kitchenbg, one per tier; in the
// app, the player's own bathroom), the tub's look by the tier too; the tub and shower are drawn here (art/*.svg,
// tools/unity/bedroom-test bathart). The squishies are the house's own rigs (RiveRig), the dirt sticks to each one's
// live nose (its rig's W points).
// How it moves (2026-12-03, the user: "its animations are not good"): it sits in the water (drawWater: the far and near
// halves of the rings, the tint and waterline over its middle, a foam ring), plays its rig's own bath moves between
// scrubs and after the last of a kind of dirt (stepMoves), leans into the scrub (scrubPose), jumps for real (hop /
// stepHop: crouch, stretch, tuck, splash or squash), shakes and shines when clean, and jumps out onto the towel.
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
  // never nobody to bathe (the user, 2026-12-08: "i can't play coz everyone is done, make it so i always have players"):
  // back home with fewer than three who need a bath, the ones bathed longest ago go out to play and come back muddy
  const DIRTY = 0.6, ALWAYS = 3;
  let news = '';   // (who came back muddy, said on the home card)
  let WASHED = {}; try { WASHED = JSON.parse(localStorage.getItem('bubblescrub.washed') || '{}'); } catch (e) { /* none */ }
  const saveWashed = () => { try { localStorage.setItem('bubblescrub.washed', JSON.stringify(WASHED)); } catch (e) { /* full */ } };
  function muddyUp() {
    const need = ALWAYS - KEYS.filter(k => METER[k] < DIRTY).length; if (need <= 0) return [];
    const out = KEYS.filter(k => METER[k] >= DIRTY).sort((a, b) => (WASHED[a] || 0) - (WASHED[b] || 0) || METER[a] - METER[b]).slice(0, need);
    out.forEach(k => { METER[k] = Math.round((0.12 + Math.random() * 0.38) * 100) / 100; }); saveMeters(); return out;
  }
  const andList = a => (a.length < 2 ? a.join('') : a.slice(0, -1).join(', ') + ' and ' + a[a.length - 1]);
  // a tip shown the first time its moment comes (what each tool is for is always on screen: GUIDE, under the tub)
  const TIP = {
    tickle: [null, 'Duchess is ticklish! Scrub her pink spot slowly.'],
  };
  // the next step, under the tub: [with the right tool in your hand, without it]
  const GUIDE = {
    mud: ['Scrub the MUD off with the SPONGE.', 'Mud! Pick the SPONGE to scrub it off.'],
    ear: ['Clean the EARS with the EAR PICK.', 'Dirty ears! Pick the EAR PICK.'],
    head: ['Wash the stinky HAIR with SHAMPOO.', 'Stinky hair! Pick the SHAMPOO.'],
    foam: ['Rinse off the SUDS with the WATER.', 'All scrubbed! Pick the WATER to rinse.'],
  };
  const COLD_SAY = 'Brrr! The water is too cold. Tap the HOT tap to warm it up!';
  const WHAT = { mud: 'MUD', ear: 'EARS', head: 'HAIR', foam: 'SUDS' };
  let SEEN = {}; try { SEEN = JSON.parse(localStorage.getItem('bubblescrub.tips') || '{}'); } catch (e) { /* none */ }
  const saveSeen = () => { try { localStorage.setItem('bubblescrub.tips', JSON.stringify(SEEN)); } catch (e) { /* full */ } };
  // the tools, and what each cleans
  const TOOLS = [{ id: 'sponge', name: 'SPONGE', kind: 'mud' }, { id: 'shampoo', name: 'SHAMPOO', kind: 'head' }, { id: 'swab', name: 'EAR PICK', kind: 'ear' }, { id: 'rinse', name: 'WATER', kind: 'foam' }];
  const TOOL_OF = { mud: 'sponge', head: 'shampoo', ear: 'swab' }, WORD = { sponge: 'sponge', shampoo: 'shampoo', swab: 'ear pick', rinse: 'water' };
  const ICON = {
    sponge: `<rect x="-15" y="-10" width="30" height="20" rx="6" fill="#ffe36e" stroke="${BR}" stroke-width="2.4"/><rect x="-15" y="4" width="30" height="6" rx="3" fill="#7fcf7a" stroke="${BR}" stroke-width="2"/><circle cx="-6" cy="-3" r="1.8" fill="#e0b53a"/><circle cx="3" cy="-5" r="1.8" fill="#e0b53a"/><circle cx="8" cy="0" r="1.6" fill="#e0b53a"/>`,
    shampoo: `<rect x="-9" y="-12" width="18" height="24" rx="5" fill="#ff9ec4" stroke="${BR}" stroke-width="2.4"/><rect x="-4" y="-18" width="8" height="7" fill="#fff" stroke="${BR}" stroke-width="2"/><circle cx="8" cy="-16" r="4" fill="#fff" stroke="#9fd8f0" stroke-width="1.5"/>`,
    swab: `<path d="M-12 10L12 -10" stroke="#fff" stroke-width="5" stroke-linecap="round"/><path d="M-12 10L12 -10" stroke="${BR}" stroke-width="1.4"/><ellipse cx="-12" cy="10" rx="6" ry="5" fill="#fff" stroke="${BR}" stroke-width="2"/><ellipse cx="12" cy="-10" rx="6" ry="5" fill="#fff" stroke="${BR}" stroke-width="2"/>`,
    rinse: `<g transform="rotate(-30)"><rect x="-4" y="0" width="8" height="18" rx="3" fill="#dfe8ec" stroke="${BR}" stroke-width="2"/><ellipse cy="-2" rx="14" ry="7" fill="#dfe8ec" stroke="${BR}" stroke-width="2.2"/></g><path d="M4 10v6M10 8v6M-2 12v6" stroke="#5ab0d8" stroke-width="2.6" stroke-linecap="round"/>`,
  };

  // ---- the room's layers -------------------------------------------------------------------------------------------------
  const roomImg = $('img', 'layer', CAM); roomImg.alt = ''; roomImg.style.cssText = 'z-index:0;position:absolute;left:0;top:0;width:1170px;height:540px';
  const showerHead = layer(ART.shower, 1).querySelector('#showerHead'); layer(ART.tubBack, 2);
  // the bubbles' shading, the shower's spray, the water over the squishy's middle, the shine once it's clean
  const BUB_DEFS = '<radialGradient id="bsBub" cx=".36" cy=".32" r=".75"><stop offset="0" stop-color="#ffffff"/><stop offset=".62" stop-color="#f3fbff"/><stop offset="1" stop-color="#bfe3f5"/></radialGradient>'
    + '<radialGradient id="bsBubP" cx=".36" cy=".32" r=".75"><stop offset="0" stop-color="#ffffff"/><stop offset=".62" stop-color="#fff0f7"/><stop offset="1" stop-color="#f5b8d4"/></radialGradient>'
    + '<radialGradient id="bsWaist"><stop offset="0" stop-color="#6fc0e8" stop-opacity=".62"/><stop offset=".7" stop-color="#8fd2f0" stop-opacity=".45"/><stop offset="1" stop-color="#8fd2f0" stop-opacity="0"/></radialGradient>'
    + '<linearGradient id="bsSpray" x1="0" y1="0" x2="0" y2="1"><stop offset="0" stop-color="#e2f6ff" stop-opacity=".9"/><stop offset="1" stop-color="#9fdcf5" stop-opacity="0"/></linearGradient>'
    + '<linearGradient id="bsGloss" x1="0" y1="0" x2="1" y2="0"><stop offset="0" stop-color="#fff" stop-opacity="0"/><stop offset=".5" stop-color="#fff" stop-opacity=".8"/><stop offset="1" stop-color="#fff" stop-opacity="0"/></linearGradient>';
  // on the water behind the squishy: the far half of the rings on the water, and the hose of the shower in your hand
  // (it hangs behind the squishy into the water, so it never crosses a face)
  const backL = svgLayer(2, '<defs><clipPath id="bsFar"><path d="M314 338A271 16 0 0 1 856 338Z"/></clipPath></defs>');
  const crl = $('div', 'layer', CAM); crl.style.cssText = 'z-index:3;position:absolute;left:0;top:0';               // the squishies (in the tub, on the mat, done)
  const spotL = svgLayer(4);                                            // the dirt on the one in the tub, multiplied into its fur
  spotL.style.mixBlendMode = 'multiply';
  // (its mask: the squishy's own body drawn white, less its paws and what it holds while they're in front of its head, so
  // the dirt stays in its fur and never sits on a paw; under each spot its own mask: where it's been wiped)
  // (the dirt's and the wipes' soft edges are gradients: a blur filter, redrawn every frame of a scrub, was too slow for a phone)
  const SOFT = ['#9a6a3c', '#6e4422', '#d08a1a', '#8a5410', '#8a6440'];
  spotL.innerHTML = '<defs>' + SOFT.map(c => `<radialGradient id="bsS${c.slice(1)}"><stop offset="0" stop-color="${c}"/><stop offset=".5" stop-color="${c}" stop-opacity=".85"/><stop offset="1" stop-color="${c}" stop-opacity="0"/></radialGradient>`).join('') + '<radialGradient id="bsWipeG"><stop offset="0" stop-color="#000"/><stop offset=".55" stop-color="#000"/><stop offset="1" stop-color="#000" stop-opacity="0"/></radialGradient>' + '<filter id="bsWipe" x="-50%" y="-50%" width="200%" height="200%"><feGaussianBlur stdDeviation="2.4"/></filter><filter id="bsWhite"><feColorMatrix type="matrix" values="0 0 0 0 1  0 0 0 0 1  0 0 0 0 1  0 0 0 1 0"/></filter><filter id="bsBlack"><feColorMatrix type="matrix" values="0 0 0 0 0  0 0 0 0 0  0 0 0 0 0  0 0 0 1 0"/></filter><mask id="bsMask" maskUnits="userSpaceOnUse" x="-300" y="-300" width="1800" height="1200"><g id="bsMaskT"><use id="bsMaskUse" filter="url(#bsWhite)"/><g filter="url(#bsBlack)"><use/><use/><use/><use/><use/><use/></g></g></mask><mask id="bsPaws" maskUnits="userSpaceOnUse" x="-300" y="-300" width="1800" height="1200"><rect x="-300" y="-300" width="1800" height="1200" fill="#fff"/><g id="bsPawT" filter="url(#bsBlack)"><use/><use/><use/><use/><use/><use/></g></mask>'
    // (the same two, for the face's own layers below: in the face's units)
    + '<mask id="bsMaskF" maskUnits="userSpaceOnUse" x="-4000" y="-4000" width="8000" height="8000"><g id="bsMaskTF"><use id="bsMaskUseF" filter="url(#bsWhite)"/><g filter="url(#bsBlack)"><use/><use/><use/><use/><use/><use/></g></g></mask><mask id="bsPawsF" maskUnits="userSpaceOnUse" x="-4000" y="-4000" width="8000" height="8000"><rect x="-4000" y="-4000" width="8000" height="8000" fill="#fff"/><g id="bsPawTF" filter="url(#bsBlack)"><use/><use/><use/><use/><use/><use/></g></mask>'
    + '<g id="bsWipes"></g></defs>';
  const maskT = spotL.querySelector('#bsMaskT'), maskUse = spotL.querySelector('#bsMaskUse'), maskCut = [...maskT.querySelectorAll(':scope > g use')], pawT = spotL.querySelector('#bsPawT'), pawCut = [...pawT.querySelectorAll('use')], wipeDefs = spotL.querySelector('#bsWipes');
  const maskTF = spotL.querySelector('#bsMaskTF'), maskUseF = spotL.querySelector('#bsMaskUseF'), maskCutF = [...maskTF.querySelectorAll(':scope > g use')], pawTF = spotL.querySelector('#bsPawTF'), pawCutF = [...pawTF.querySelectorAll('use')];
  // the face's own layers (the user's phone: the dirt and the suds were redrawn every frame, about 10 fps on a mid phone):
  // the dirt, the suds, the shampoo and the marks are drawn once, in the face's units (100 = the space between its eyes,
  // from their middle), and each layer is moved as a whole every frame by a CSS matrix, which the GPU does without
  // redrawing it (the earwax stays in spotL, riding each ear)
  const faceLayer = blend => { const d = $('div', '', CAM); d.style.cssText = `position:absolute;left:0;top:0;width:1px;height:1px;z-index:4;transform-origin:0 0;will-change:transform;pointer-events:none;${blend ? 'mix-blend-mode:multiply;' : ''}`; d.innerHTML = `<svg xmlns="${NS}" width="1" height="1" style="position:absolute;left:0;top:0;overflow:visible"></svg>`; return d; };
  const faceDirtL = faceLayer(true), faceTopL = faceLayer(false);   // the dirt (multiplied into the fur); the shampoo, suds and marks
  const dirt = svgLayer(4);                                             // its shine once clean
  const front = layer(ART.tubFront, 5);
  // the water in front of the squishy, over the tub's water and under its near rim: the near half of the rings, the
  // water over its middle and its waterline (a glinting lip and a ring of foam that hug it), the splashes
  const waterL = svgLayer(5, '<defs><clipPath id="bsNear"><path d="M314 338A271 16 0 0 0 856 338Z"/></clipPath><clipPath id="bsRim"><path d="M292 330A293 30 0 0 0 878 330V0H292Z"/></clipPath>' + BUB_DEFS + '</defs>');
  layer(ART.taps, 6);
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
  const sv = dirt.firstElementChild || dirt, fxs = fx.firstElementChild || fx, hs = hud.firstElementChild || hud;
  fxs.insertAdjacentHTML('afterbegin', '<defs><linearGradient id="bsSprayF" x1="0" y1="0" x2="0" y2="1"><stop offset="0" stop-color="#e2f6ff" stop-opacity=".85"/><stop offset="1" stop-color="#9fdcf5" stop-opacity="0"/></linearGradient></defs>');
  const ft = faceTopL.firstChild, spotG = g(faceDirtL.firstChild), earG = g(spotL), gelG = g(ft), foamG = g(ft), tkG = g(ft), glossG = g(sv), sparkG = g(fxs), dropG = g(fxs), popG = g(fxs), handG = g(fxs);
  const ripBG = g(backL), hoseG = g(backL), ripFG = g(waterL), waistG = g(waterL), splG = g(waterL);
  ripBG.setAttribute('clip-path', 'url(#bsFar)'); ripFG.setAttribute('clip-path', 'url(#bsNear)'); waistG.setAttribute('clip-path', 'url(#bsRim)'); splG.setAttribute('clip-path', 'url(#bsRim)');   // (the masks on the dirt, the suds and the shine: set each frame, only while needed)   // (its paws in front of the suds when it rubs its head)
  let NOW = 0;   // (seconds, always running: the squishies' own moves; T runs only while a bath plays)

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
      boing() { if (!ok()) return; tone(240, now(), 0.16, 0.07, 'sine', 520); },
      plop() { if (!ok()) return; tone(420, now(), 0.12, 0.12, 'sine', 160); puff(now(), 0.2, 0.15, 700, 'lowpass', 0.7, 250); },
      tap() { if (!ok()) return; tone(720, now(), 0.06, 0.1, 'triangle', 980); },
      warm() { if (!ok()) return; puff(now(), 0.8, 0.12, 600, 'lowpass', 0.6, 1200); },
      shiver() { if (!ok()) return; for (let i = 0; i < 5; i++) tone(260 + (i % 2) * 40, now() + i * 0.05, 0.04, 0.04, 'square'); },
      star(i) { if (!ok()) return; tone(784 * Math.pow(2, i * 4 / 12), now(), 0.35, 0.14, 'triangle'); },
    };
  })();

  // ---- the squishies ------------------------------------------------------------------------------------------------------
  // where they stand (their feet): in the tub, waiting in line on the mat (left, the front one by the tub), done (right)
  // (out of the tub they all stand at one size: the line on the mat, the towel they dry on, the way out on the right)
  // (Bao, all head, sits a little higher: its mouth stays above the foam at the waterline)
  // in the tub they're all one size (2026-12-08, the user: "they all need to be the same size in the bath"): the one being
  // washed in the middle, two soaking either side, side by side in the water, a little behind the middle one
  const TUB_S = 220, TUB_K = TUB_S / 300, TUB_Y = 384, TUB_X = [460, 600, 750];   // (x: left, middle, right)
  const SEAT_UP = { bao: 18 }, SEATS = {}, seatOf = k => SEATS[k] || (SEATS[k] = { x: TUB_X[1], y: TUB_Y - (SEAT_UP[k] || 0) * TUB_K, s: TUB_S });
  const MAT = i => ({ x: 258 - i * 58, y: 500 - (i % 2) * 6, s: 100 }), TOWEL = { x: 968, y: 510, s: 116 }, OFF = { x: 1300, y: 506, s: 116 };
  // the two soaking either side of the one being washed (the left one's face clear of the taps' spout, x 354-408)
  const sideOf = (k, i) => ({ x: TUB_X[i ? 2 : 0], y: TUB_Y - (SEAT_UP[k] || 0) * TUB_K, s: TUB_S });
  const CR = {};
  function creature(key) {
    if (CR[key]) return CR[key];
    const el = $('div', 'cr', crl); el.innerHTML = '<div></div>';
    let rig = null; try { rig = window.RiveRig.mount(el.lastChild, key, { fidgets: false, look: 3 }); } catch (e) { console.warn('rig', key, e); }
    const c = CR[key] = { key, el, rig, x: 0, y: 0, s: 80, sx: 1, sy: 1, hop: null, mud: g(mudL), F: {}, B: {}, X: {}, mv: null, mvEnd: 0, keep: false, wet: false };
    try { rig && rig.ext(c.X); } catch (e) { /* none */ }
    return c;
  }
  // its pose on top of the move it plays (the rig adds c.X in every frame): the face (c.F: each ext() call in place of the
  // last) and the body (c.B, set every frame: the jump, leaning into the scrub, a landing's squash)
  const ext = (c, o) => { c.F = Object.assign({}, o); };
  function pose(c) { const X = c.X; for (const k in X) X[k] = 0; for (const k in c.F) X[k] = (X[k] || 0) + c.F[k]; for (const k in c.B) X[k] = (X[k] || 0) + c.B[k]; }
  // one of its own moves (the rig's: the bath moves, a wave); one in the tub stops at a touch, unless kept (a tickled splash)
  function play(c, m, keep) {
    try { c.rig && c.rig.play(m); } catch (e) { /* none */ }
    const st = window.RiveRig && window.RiveRig.STATES[m];
    c.mv = m === 'idle' ? null : m; c.mvEnd = NOW + (st && st.dur ? st.dur / 1000 : 1e9); c.keep = !!keep;
  }
  // put away: hidden, no mud, no jump, no pose, dry
  function rest(c) { c.el.style.visibility = 'hidden'; c.mud.innerHTML = ''; c.hop = null; c.B = {}; c.sx = c.sy = 1; c.wet = false; play(c, 'idle'); pose(c); c.ww = 0; }
  function put(c, p, parent) { c.x = p.x; c.y = p.y; c.s = p.s; c.sx = c.sy = 1; if (parent && c.el.parentNode !== parent) parent.appendChild(c.el); draw(c); }
  // drawn standing at (x, y), s px tall, squashed or stretched about its feet in a jump (sx, sy); the spots and the suds
  // ride its plain box (ox, oy, s)
  function draw(c, dx, dy) {
    dx = dx || 0; dy = dy || 0; const k = c.s / 100, sx = c.sx || 1, sy = c.sy || 1;
    c.ox = c.x - c.s / 2 + dx; c.oy = c.y - 0.93 * c.s + dy;
    c.tf = `translate(${(c.x + dx - 50 * k * sx).toFixed(1)} ${(c.y + dy - 93 * k * sy).toFixed(1)}) scale(${(k * sx).toFixed(4)} ${(k * sy).toFixed(4)})`; c.tfn = [k * sx, k * sy, c.x + dx - 50 * k * sx, c.y + dy - 93 * k * sy];
    c.el.style.transform = `translate(${(c.x + dx - 50 * k * sx).toFixed(1)}px,${(c.y + dy - 93 * k * sy).toFixed(1)}px) scale(${(k * sx).toFixed(4)},${(k * sy).toFixed(4)})`;
  }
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
    const svg = c.el.querySelector('svg'), fr = Object.assign({}, c.fr), hb = c.hb; if (!svg) return fr;
    if (!c.eyeEls || c.eyeEls.length < 2 || !c.eyeEls.every(e => e.isConnected)) c.eyeEls = [...svg.querySelectorAll('[fill^="url(#ey"]')];
    if (c.eyeEls.length >= 2) {
      const P = c.eyeEls.map(e => { const b = e.getBBox(); return [b.x + b.width / 2, b.y + b.height / 2]; }).sort((a, b) => a[0] - b[0]), A = P[0], B = P[P.length - 1];
      const ax = [B[0] - A[0], B[1] - A[1]], n = Math.hypot(ax[0], ax[1]);
      if (n > 2) fr.face = { o: [(A[0] + B[0]) / 2, (A[1] + B[1]) / 2], ax, ay: [-ax[1], ax[0]] };   // (square: the same scale both ways)
    }
    if (!fr.face && hb) fr.face = { o: [hb.x + hb.w / 2, hb.y + hb.h * 0.55], ax: [hb.w * 0.35, 0], ay: [0, hb.w * 0.35] };
    if (c.spots && c.spots.some(q => q.kind === 'ear' && q.hp > 0)) for (const side of ['L', 'R']) {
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
  // the face's units (X, Y) and the stage; the stage px in one face unit
  const toFace = (c, x, y) => { const [u, v] = loc(c, 'face', x, y); return [u * 100, v * 100]; };
  const fromFace = (c, X, Y) => glob(c, 'face', X / 100, Y / 100);
  const faceScale = c => Math.hypot(c.fr.face.ax[0], c.fr.face.ax[1]) * c.s / 10000;
  // the face's layers onto the face as drawn this frame (one matrix for both: the GPU moves them); it's kept as numbers
  // too, M (face units to the stage), for the masks' copies in face units
  let M = [1, 0, 0, 1, 0, 0];
  function placeFace(c) {
    const F = c.fr && c.fr.face; if (!F) return; const k = c.s / 10000;
    M = [F.ax[0] * k, F.ax[1] * k, F.ay[0] * k, F.ay[1] * k, c.ox + F.o[0] * c.s / 100, c.oy + F.o[1] * c.s / 100];
    const m = `matrix(${M.map((v, i) => v.toFixed(i < 4 ? 5 : 1)).join(',')})`;
    if (m !== placeFace.m) faceDirtL.style.transform = faceTopL.style.transform = placeFace.m = m;
  }
  // its drawn box (c.tfn) seen from the face's units: for the masks' copies there
  function tfInFace(c) {
    const [a, b, cc, d, e, f] = M, det = a * d - b * cc, [sx, sy, tx, ty] = c.tfn;
    const ia = d / det, ib = -b / det, ic = -cc / det, id = a / det, ie = (cc * f - d * e) / det, iff = (b * e - a * f) / det;
    return `matrix(${(ia * sx).toFixed(5)},${(ib * sx).toFixed(5)},${(ic * sy).toFixed(5)},${(id * sy).toFixed(5)},${(ia * tx + ic * ty + ie).toFixed(2)},${(ib * tx + id * ty + iff).toFixed(2)})`;
  }
  // its body: the rig's biggest group (named once, named again if the rig ever rebuilds it)
  function bodyOf(c) {
    if (c.body && c.body.isConnected) return c.body;
    const svg = c.el.querySelector('svg'); if (!svg) return null;
    let best = null; for (const e of svg.children) if (e.tagName === 'g' && (!best || e.children.length > best.children.length)) best = e;
    if (best) { best.id = best.id || 'bsBody-' + c.key; c.body = best; }
    return best;
  }
  // a jump (the user: the hops were a still picture sliding on an arc): a crouch, the take-off stretched with its arms up
  // and its feet tucked, round at the top, stretched again coming down, and a squash on landing that springs back. Into
  // the tub (o.water) it lands in the water: it sinks in and bobs up; out of it (o.from 'water') it drips as it goes.
  // o.land runs at the touchdown, done once it has settled.
  function hop(c, to, ms, done, parent, o) {
    o = o || {}; const big = ms > 500;
    c.hop = { fx: c.x, fy: c.y, fs: c.s, to, t: 0, cd: o.crouch != null ? o.crouch : big ? 0.17 : 0.09, air: ms / 1000, ld: o.water ? 0.8 : big ? 0.34 : 0.22,
      h: o.h != null ? o.h : big ? 170 : 34, done, parent, water: !!o.water, from: o.from, land: o.land, up: false, landed: false };
  }
  function stepHop(c, dt) {
    const h = c.hop, B = c.B; h.t += dt;
    const t = h.t, A = h.cd, Z = h.cd + h.air;
    if (t < A) {   // the crouch
      const e = Math.sin(t / A * Math.PI / 2); c.sx = 1 + 0.1 * e; c.sy = 1 - 0.13 * e; B.armL = B.armR = -6 * e; B.sq = 0.07 * e; B.open = 0; B.wide = 0.2 * e;
      return;
    }
    if (t < Z) {   // in the air
      if (!h.up) { h.up = true; snd.boing(); if (h.from === 'water') { c.wet = false; splash(c.x, 334, 10); ripple(c.x, 0.9, true); snd.plop(); } }
      const u = (t - A) / h.air, e = ease(u), st = 0.12 * Math.abs(Math.cos(Math.PI * u)) * Math.min(1, u * 5, (1 - u) * 5 + 0.3);
      c.x = lerp(h.fx, h.to.x, e); c.y = lerp(h.fy, h.to.y, e) - Math.sin(Math.PI * u) * h.h; c.s = lerp(h.fs, h.to.s, e);
      c.sx = 1 - 0.55 * st; c.sy = 1 + st;
      const up = Math.sin(Math.PI * Math.min(1, u * 1.3));
      B.armL = B.armR = 34 * up; B.footL = B.footR = 6 * Math.sin(Math.PI * u); B.sq = -0.04 * up; B.open = 0.3 * up; B.wide = 0.35 * up;
      if (h.from === 'water' && Math.random() < 0.7) drip(c.x + (Math.random() - 0.5) * c.s * 0.5, c.y - Math.random() * 0.45 * c.s);
      if (h.parent && u > 0.5 && c.el.parentNode !== h.parent) h.parent.appendChild(c.el);
      return;
    }
    // landed: a squash that springs back (in the water: it sinks in and bobs up)
    if (!h.landed) { h.landed = true; c.x = h.to.x; c.s = h.to.s; if (h.parent && c.el.parentNode !== h.parent) h.parent.appendChild(c.el); if (h.water) c.wet = true; if (h.land) h.land(); }
    const u = Math.min(1, (t - Z) / h.ld), a = Math.exp(-u * 5) * Math.cos(u * 11);
    B.armL = B.armR = 12 * (1 - u); B.footL = B.footR = 0; B.open = 0; B.wide = 0;
    if (h.water) { c.y = h.to.y + 30 * Math.exp(-u * 3.2) * Math.cos(u * 8); c.sx = c.sy = 1; B.sq = 0.2 * a; }
    else { c.y = h.to.y; c.sx = 1 + 0.14 * a; c.sy = 1 - 0.16 * a; B.sq = 0.08 * a; }
    if (u >= 1) { c.hop = null; c.sx = c.sy = 1; c.y = h.to.y; for (const k of ['armL', 'armR', 'footL', 'footR', 'sq', 'open', 'wide']) B[k] = 0; if (h.done) h.done(); }
  }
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
  // the stink over a messy head (in the air above it, so not inside the fur's mask)
  const STINK_SVG = r => `<path d="M${-r * 0.35} ${-r * 1.3}q-5-7 0-14q5-7 0-14M${r * 0.3} ${-r * 1.4}q-5-7 0-14q5-7 0-14" stroke="#7fae3c" stroke-width="2.6" fill="none" stroke-linecap="round" opacity=".85"/>`;
  // Duchess's ticklish spot: pink wiggles round it
  const TICKLE_SVG = r => `<g><circle r="${r + 10}" fill="none" stroke="#ff7eb3" stroke-width="3" stroke-dasharray="5 6"/><path d="M${-r - 24} ${-r}q4-7 8 0t8 0M${r + 8} ${-r - 8}q4-7 8 0t8 0M${r + 6} ${r + 12}q4-7 8 0t8 0" stroke="#ff5ea0" stroke-width="3" fill="none" stroke-linecap="round"/></g>`;

  // ---- the game ---------------------------------------------------------------------------------------------------------------
  let L = null, mode = 'home', tool = 'sponge', cur = null, queue = [], done = [], soak = [null, null], T = 0, temp = 80, cleaned = 0;
  let foam = [], rinseNeed = false, rinse0 = 1, finishing = 0, tickleAt = 0, shiverAt = 0, coldSay = 0, endAt = 0, run = 0;
  let before = {}, hint = null, hintUntil = 0, tip = null, tipQ = [], picks = null;
  let seed = 1; const rnd = () => (seed = (seed * 16807) % 2147483647) / 2147483647;

  // how dirty one is (0 clean ... 1 filthy): from its clean meter
  function dirtOf(k) { return clamp(1 - (METER[k] == null ? 0.5 : METER[k]), 0.05, 1); }
  // its spots: mud always, earwax when it's grubby, a messy head when it's filthy; more the dirtier
  // a face low on its body (Bao, the bun): no chin spots and the cheek ones in and up, else they'd sit on its paws
  const lowFace = c => { const W = c.rig && c.rig._I && c.rig._I.W; return !!(W && W.nose && W.nose[1] > 62); };
  function newSpots(c) {
    const dirt = c.dirt = dirtOf(c.key), kinds = ['mud'];
    if (dirt >= 0.4 && !NO_EARS[c.key]) kinds.push('ear');
    if (dirt >= 0.62) kinds.push('head');
    const n = clamp(Math.round(dirt * 6), kinds.length, 6), places = { head: PLACES.head, mud: lowFace(c) ? PLACES.mud.filter(q => q[2] <= 0).map(q => [q[0], q[1] * 0.62, q[2] - (Math.abs(q[1]) > 15 ? 7 : 0)]) : PLACES.mud, ear: earPlaces(c.key) }, out = [], used = {};
    const want = kinds.slice(); while (want.length < n) want.push(kinds[Math.floor(rnd() * kinds.length)]);
    const W = c.rig && c.rig._I && c.rig._I.W, nz = (W && W.nose) || [50, 52], eyes = ['eyeL', 'eyeR'].map(e => (W && W[e] ? [W[e][0] - nz[0], W[e][1] - nz[1]] : [e === 'eyeL' ? -12 : 12, -7]));
    for (let k of want) {
      if (!places[k].some((p, i) => !used[k + i])) k = 'mud';   // (no room left for that kind: mud)
      const P = places[k], free = P.filter((p, i) => !used[k + i]); if (!free.length) continue;
      const i = P.indexOf(free[Math.floor(rnd() * free.length)]); used[k + i] = 1;
      let [anchor, dx, dy, rel] = P[i];
      // (not over an eye: pushed out from the rig's own eye points)
      if (anchor === 'nose' && !rel) for (const e of eyes) { const vx = dx - e[0], vy = dy - e[1], d = Math.hypot(vx, vy); if (d < 12) { const q = 12 / Math.max(d, 0.5); dx = e[0] + vx * q; dy = e[1] + vy * q; } }
      out.push({ kind: k, anchor, dx, dy, rel, r: TUB_K * (k === 'ear' ? 12 : k === 'head' ? 19 : 14 + dirt * 6 + rnd() * 3), hp: 100, seed: 1 + Math.floor(rnd() * 9999), x: 0, y: 0, el: null, tickle: false });
    }
    if (TICKLISH[c.key]) { const m = out.find(s => s.kind === 'mud') || out[0]; if (m) m.tickle = true; }
    return out;
  }
  // a bath: the picked ones, dirtiest first; up to three of them into the tub, the rest on the mat
  function begin(keys) {
    run++; const r = run;
    L = { name: 'Bath Time', temp: keys.length >= 3 ? 0.18 + 0.15 * (keys.length - 3) : 0, squad: keys.slice() };
    mode = 'play'; seed = 7 + (Date.now() % 100000);
    T = 0; temp = 82; cleaned = 0; endAt = 0; coldSay = 0; tool = 'sponge'; hint = null; tip = null; tipQ = [];
    for (const k in CR) rest(CR[k]);
    demoC = null; seated = null; done = []; soak = [null, null]; cur = null; towel = null; react = null; foam.forEach(f => f.el.remove()); foam = []; clearGel(); spotG.innerHTML = ''; earG.innerHTML = ''; tkG.innerHTML = ''; wipeDefs.innerHTML = ''; sparkG.innerHTML = ''; popG.innerHTML = ''; glossG.innerHTML = ''; RIPS.length = 0; PARTS.length = 0; before = {};
    queue = keys.slice().sort((a, b) => METER[a] - METER[b]); queue.forEach(k => { before[k] = METER[k]; });
    queue.forEach((k, j) => { const c = creature(k); c.el.style.visibility = ''; c.spots = newSpots(c); put(c, MAT(j), crl2); ext(c, { frown: 0.25, smile: -0.2, close: 0 }); dressMud(c); });
    show(null); drawTray(); drawMat(); big('BATH TIME!', 1.2); next(); setTimeout(() => r === run && fillSides(), 700);
  }
  // the next one to wash: one soaking at the side moves over to the middle (its seat filled from the mat), else one hops
  // in from the mat
  function next() {
    cur = null; rinseNeed = false; finishing = 0; hint = null; swabDirt = 0; react = null;
    if (tool === 'rinse') { tool = 'sponge'; drawTray(); }   // (the user: the shower stayed in your hand; mud is on every one)
    const r = run, i = soak[0] ? 0 : soak[1] ? 1 : -1;
    if (i >= 0) { const c = soak[i]; soak[i] = null; toMiddle(c, true); setTimeout(() => r === run && fillSides(), 520); return; }
    if (!queue.length) return;   // (the bath ends once the last one's on the towel)
    toMiddle(creature(queue.shift()), false); restack(); drawMat();
  }
  // into the middle of the tub (from the mat: up over the rim and into the water with a splash; from the side: a little
  // hop across), then it bobs up and looks at you; its dirt goes on at the splash, not once it has stopped bobbing
  function toMiddle(c, fromSide) {
    const r = run; play(c, 'idle');   // (its mud jumps in with it)
    hop(c, seatOf(c.key), fromSide ? 520 : 640, () => {
      if (r !== run) return; cur = c; seated = null; quietAt = NOW; ext(c, { frown: 0.3, smile: -0.25 }); tipsFor(c);
      if (c.spots.every(s => s.hp <= 0)) { rinseNeed = true; rinse0 = 1; }   // (all scrubbed before it moved aside: the rinse)
    }, crl, { water: true, h: fromSide ? 100 : 190, crouch: fromSide ? 0.14 : 0.2, land: () => {
      if (r !== run) return; crl.appendChild(c.el); c.mud.innerHTML = ''; seated = c; buildSpots(c); snd.plop(); snd.splash(); splash(c.x, 334, fromSide ? 10 : 18); crown(c); ripple(c.x, 1, true); setTimeout(() => r === run && ripple(c.x, 0.7, true), 220); ext(c, { wide: 0.7, open: 0.4 });
    } });
  }
  // the empty seats either side filled from the mat: they jump in and soak till it's their turn (behind the middle one)
  function fillSides() {
    const r = run; let n = 0;
    for (let i = 0; i < 2; i++) if (!soak[i] && queue.length) {
      const c = creature(queue.shift()); soak[i] = c; play(c, 'idle'); c.nextMv = NOW + 2 + Math.random() * 3;
      setTimeout(() => r === run && hop(c, sideOf(c.key, i), 640, null, crl, { water: true, h: 170, crouch: 0.2, land: () => { if (r !== run) return; crl.insertBefore(c.el, crl.firstChild); snd.plop(); splash(c.x, 334, 10); ripple(c.x, 0.8, true); ext(c, { wide: 0.5, open: 0.3 }); } }), n++ * 380);
    }
    restack(); drawMat();
  }
  // the line on the mat closes up
  function restack() { const r = run; queue.forEach((q, j) => setTimeout(() => r === run && CR[q] && !CR[q].hop && hop(CR[q], MAT(j), 340, null), 140 + j * 90)); }
  // a tap on one soaking at the side: it's washed now (the one in the middle takes its seat; what's scrubbed stays scrubbed)
  function swapIn(i) {
    const a = cur, b = soak[i], r = run; if (!a || !b || finishing || endAt || a.hop || b.hop) return;
    cur = null; seated = null; hint = null; react = null; rinseNeed = false; tip = null;
    spotG.innerHTML = ''; earG.innerHTML = ''; tkG.innerHTML = ''; wipeDefs.innerHTML = ''; clearGel();
    soak[i] = a; dressMud(a); play(a, 'idle'); ext(a, { frown: 0, smile: 0.3 }); a.nextMv = NOW + 3;
    hop(a, sideOf(a.key, i), 560, null, crl, { water: true, h: 120, crouch: 0.14, land: () => { if (r !== run) return; crl.insertBefore(a.el, crl.firstChild); ripple(a.x, 0.8, true); } });
    toMiddle(b, true); snd.tap();
  }
  function dressMud(c) { // a little mud on the ones waiting (what's left of it)
    c.mud.innerHTML = c.spots.filter(s => s.hp > 0).slice(0, 3).map((s, i) => `<g data-i="${i}">${mudSvg(6 + (i % 2) * 2, s.seed)}</g>`).join('');
  }
  // its height from the nose to the top of its head (ears included), measured on its drawing once
  function height(c) {
    if (c.D) return c.D;
    let top = 14; try { const svg = c.el.querySelector('svg'); const bb = svg && svg.getBBox(); if (bb && bb.height > 10) top = bb.y; } catch (e) { /* none */ }
    const W = c.rig && c.rig._I && c.rig._I.W, ny = W && W.nose ? W.nose[1] : 54;
    return (c.D = clamp(ny - top, 24, 56));
  }
  function buildSpots(c) {
    height(c); spotG.innerHTML = ''; earG.innerHTML = ''; tkG.innerHTML = ''; wipeDefs.innerHTML = ''; capN = 0;
    c.spots.forEach((s, i) => {
      // (its mask: white, and a soft black dab wherever the tool has wiped it: the dirt comes off where you scrub)
      const id = 'bsW' + run + '-' + i, R = Math.ceil(s.r * 2.4);
      wipeDefs.insertAdjacentHTML('beforeend', `<mask id="${id}" maskUnits="userSpaceOnUse" x="${-R}" y="${-R}" width="${2 * R}" height="${2 * R}"><rect x="${-R}" y="${-R}" width="${2 * R}" height="${2 * R}" fill="#fff"/><g></g></mask>`);
      s.wipe = wipeDefs.lastElementChild.lastElementChild; s.wl = []; s.doneT = 0;
      s.placed = false; s.el = g(s.kind === 'ear' ? earG : spotG, `<g class="d" mask="url(#${id})">${SPOT_SVG[s.kind](s.r, s.seed)}</g>`); s.el.setAttribute('transform', 'scale(0)'); s.d = s.el.firstChild; s.tk = s.tickle ? g(tkG, TICKLE_SVG(s.r)) : null; s.st = s.kind === 'head' ? g(tkG, STINK_SVG(s.r)) : null;
    });
  }
  // everyone bathed
  function end() {
    if (endAt) return; endAt = T + 0.9; tip = null; tipQ = [];
    big('ALL CLEAN!', 1.4, '#9fe0f8'); snd.clean();
  }
  // a wrong tool, a ticklish splash: it's grumpy for a moment, nothing more (kept here for the sketch's own checks)
  const OOPS = []; function oops(why) { OOPS.push(why + '@' + T.toFixed(1)); }
  // the one in the tub: its clean meter now (from where it started to 90 % as the spots go, the rinse the rest)
  function meterOf(c) {
    if (!c || !c.spots) return 0;
    if (finishing) return 1;
    if (rinseNeed) return lerp(0.9, 1, clamp(1 - foam.filter(x => !x.gone).length / rinse0, 0, 1));
    const prog = c.spots.length ? c.spots.reduce((a, s) => a + (100 - s.hp), 0) / (c.spots.length * 100) : 1;
    return lerp(1 - c.dirt, 0.9, prog);
  }

  // ---- the tips: each the first time its moment comes, one at a time, its tool pulsing ---------------------------------------
  function tipOnce(k) { if (!TIP[k] || SEEN[k] || (tip && tip.k === k) || tipQ.indexOf(k) >= 0) return; tipQ.push(k); }
  function tipsFor(c) { if (TICKLISH[c.key]) tipOnce('tickle'); }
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
    const j = job(); return j && j.tool !== tool ? j.tool : null;
  }
  // the step to do now: the dirt the tool in your hand cleans, while there's any of it left, else the first kind left (the
  // mud, the ears, the head); then the rinse
  function job() {
    const c = cur || seated; if (mode !== 'play' || !c || !c.spots || finishing || endAt) return null;
    if (rinseNeed) return { kind: 'foam', tool: 'rinse' };
    const left = k => c.spots.some(s => s.kind === k && s.hp > 0), mine = TOOLS.find(t => t.id === tool);
    if (mine && mine.kind !== 'foam' && left(mine.kind)) return { kind: mine.kind, tool };
    for (const k of ['mud', 'ear', 'head']) if (left(k)) return { kind: k, tool: TOOL_OF[k] };
    return null;
  }
  // a tool with nothing to do on this one right now (dimmed): no dirt of its kind, or the water before the rinse
  function idleTool(t) {
    const c = cur || seated; if (!c || !c.spots || finishing) return false;
    if (t.kind === 'foam') return !rinseNeed;
    return !c.spots.some(s => s.kind === t.kind && s.hp > 0);
  }

  // ---- your finger ---------------------------------------------------------------------------------------------------------
  let down = false, px = 0, py = 0, lx = 0, ly = 0, rubbed = 0, speed = 0, over = false, touchWrong = false, touchCleaned = false, wrongRub = 0, touchT0 = 0, ptrType = 'mouse';
  const TAP = { x: 328, y: 312 }, HOOK = { x: 866, y: 150 };
  function toStage(e) { const r = S.getBoundingClientRect(), k = r.width / 1170; return [(e.clientX - r.left) / k, (e.clientY - r.top) / k]; }
  S.addEventListener('pointerdown', e => {
    ptrType = e.pointerType || 'mouse';
    if (mode !== 'play' || e.target.closest('button,.card')) return;
    e.preventDefault(); snd.on(); try { S.setPointerCapture(e.pointerId); } catch (x) { /* none */ }
    [px, py] = toStage(e); lx = px; ly = py; speed = 0; down = true; over = true; touchWrong = false; touchCleaned = false; wrongRub = 0; touchT0 = T;
    // the hot tap (or its thermometer) warms the water
    if (L.temp && (Math.hypot(px - TAP.x, py - TAP.y) < 46 || (Math.abs(px - 268) < 24 && py > 172 && py < 340))) { temp = Math.min(100, temp + 38); snd.warm(); pop('warmer!', TAP.x, 262, 22, '#ffb08a'); steam(TAP.x, 296); down = false; return; }
    // one soaking at the side: washed now (not through the one in the middle, who's in front)
    const onMid = cur && Math.hypot(px - cur.x, (py - (cur.y - 0.55 * cur.s)) * 1.25) < cur.s * 0.42;
    if (!onMid) for (let i = 0; i < 2; i++) { const c = soak[i]; if (c && !c.hop && Math.hypot(px - c.x, (py - (c.y - 0.55 * c.s)) * 1.2) < c.s * 0.45) { swapIn(i); down = false; return; } }
    // the shower on its hook: take it
    if (tool !== 'rinse' && (Math.hypot(px - HOOK.x, py - HOOK.y) < 50 || (px > 828 && px < 902 && py > 150 && py < 300))) pick('rinse');
  });
  S.addEventListener('pointermove', e => { ptrType = e.pointerType || ptrType; [px, py] = toStage(e); over = true; });
  const up = () => { down = false; }; S.addEventListener('pointerup', up); S.addEventListener('pointercancel', up); S.addEventListener('pointerleave', () => { over = false; });
  addEventListener('keydown', e => { const i = '1234'.indexOf(e.key); if (i >= 0 && mode === 'play') pick(TOOLS[i].id); });

  let onBody = false, strokeX = 0, strokePh = 0, scrubbing = 0, capN = 0;
  function rub(dt) {
    const vx = px - lx, d = Math.hypot(px - lx, py - ly); lx = px; ly = py; speed = lerp(speed, d / Math.max(dt, 0.001), 0.3); squeezing = false;
    strokeX = lerp(strokeX, down ? clamp(vx / Math.max(dt, 0.001) / 700, -1, 1) : 0, 0.2);
    onBody = !!cur && Math.hypot(px - cur.x, (py - (cur.y - 0.55 * cur.s)) * 1.25) < cur.s * 0.42;
    if (!down || !cur || finishing || endAt) return;
    const c = cur;
    // cold water: no washing at all till it's warmed up at the hot tap
    if (L.temp && temp < 35) { if (T > coldSay && (onBody || tool === 'rinse')) { coldSay = T + 2; snd.shiver(); ext(c, { wide: 0.6, frown: 0.5 }); pop('Too cold! Warm it up first!', c.x, 150, 26, '#bfe9fa'); } return; }
    if (tool === 'rinse') { rinse(d); return; }
    // the shampoo: the first moment of each touch squeezes some out; holding still keeps squeezing, slower
    squeezing = tool === 'shampoo' && onBody && (T - touchT0 < 0.5 || d < 1.5);
    if (squeezing && T - lastSqueeze > (T - touchT0 < 0.5 ? 0.1 : 0.3)) squeeze();
    // (rubbed in, a drop of it lathers into pink suds)
    if (tool === 'shampoo' && d > 0) for (const q of GEL) if (q.landed && !q.gone && (([gx, gy]) => Math.hypot(gx - px, gy - py))(gelPos(q)) < 28 + q.r) { q.hp -= d * 2.2; if (q.hp <= 0) lather(q); }
    if (!onBody || d <= 0) return;
    // it leans into the scrub: the head toward your finger, swaying with your strokes, a little squish with each one
    scrubbing = 0.18; strokePh += d * 0.07; if (T - lastRip > 0.5) { lastRip = T; ripple(c.x + (px - c.x) * 0.4, 0.45); }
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
      if (T > tickleAt) { tickleAt = T + 1.6; oops('tickle'); snd.giggle(); setTimeout(() => snd.splash(), 120); play(c, 'bath_splash', true); splash(c.x, 330, 16); crown(c); ripple(c.x, 1, true); hit.hp = Math.min(100, hit.hp + 25); pop('Ticklish! Slower…', hit.x, hit.y - 46, 24, '#ffd6e4'); setTimeout(() => cur === c && c.mv === 'bath_splash' && play(c, 'idle'), 1400); }
      return;
    }
    rubbed += d; if (tool !== 'swab') addFoam(px, py, d, tool === 'shampoo');   // (the swab isn't soap: no suds)
    if (rubbed > 46) { rubbed = 0; Math.random() < 0.5 ? snd.squeak() : snd.scrub(); }
    if (!hit) return;
    if (hit.tickle && T > tickleAt - 1) { if (Math.random() < 0.04) snd.giggle(); wobble = Math.max(wobble, 0.12); }
    hit.hp -= d * 0.36;
    // the dirt comes off where the tool goes; the shampoo's lather piles up into a foam cap on the head
    wipeAt(hit, px, py, tool === 'swab' ? 6 : tool === 'shampoo' ? 9 : 11);
    if (hit.kind === 'head') { const want = Math.round((1 - Math.max(0, hit.hp) / 100) * 15); while (capN < want) capBubble(hit, capN++); }
    // the ear swab: its cotton tip picks up the wax, flecks of it flick out of the ear
    if (hit.kind === 'ear') { swabDirt = Math.min(1, swabDirt + d * 0.006); if (Math.random() < Math.min(0.5, d / 30)) wax(hit.x, hit.y, Math.sign(hit.x - c.x) || 1); }
    ext(c, { frown: 0, close: 0.65, smile: 0.55, hap: 0.3 });
    if (hit.hp <= 0) {
      hit.hp = 0; touchCleaned = true;
      snd.clean(); sparkle(hit.x, hit.y, 6);
      tipDone(hit.kind); if (hit.tickle) tipDone('tickle'); if (hit.kind === 'ear') setTimeout(() => snd.giggle(), 150);
      hit.doneT = T; if (hit.kind === 'head') GEL.forEach(q => { if (!q.gone && q.landed) lather(q); });
      // the last of a kind gone: its own move once you let go (its ears rubbed after the swab, its head after the shampoo)
      if (!c.spots.some(s => s.kind === hit.kind && s.hp > 0)) react = REACT[hit.kind];
      if (c.spots.every(s => s.hp <= 0)) { rinseNeed = true; rinse0 = Math.max(1, foam.filter(f => !f.gone).length); pop('Now rinse!', c.x, 120, 32, '#9fe0f8'); }
    }
  }
  // the shower in your hand: its spray (a cone under the head) washes the suds it reaches down the fur; where it hits the
  // squishy the water splashes off, where it hits the water it rings
  const inSpray = (x, y) => { const dy = y - py; return dy > -12 && dy < 130 && Math.abs(x - px) < 22 + dy * 0.42; };
  let lastRip = -9, lastSpray = -9;
  function rinse(d) {
    if (Math.random() < 0.15) snd.rinse();
    for (const f of foam) if (!f.gone && f.X != null && inSpray(...fromFace(cur, f.X, f.Y))) f.gone = T;
    for (const q of GEL) if (!q.gone && inSpray(...gelPos(q))) q.gone = T;
    if (cur && onBody && T - lastSpray > 0.05) { lastSpray = T; const hx = px + (Math.random() - 0.5) * 50, hy = py + 70 + Math.random() * 30; PARTS.push({ kind: 'drop', x: hx, y: hy, vx: (hx - px) * 4 + (Math.random() - 0.5) * 80, vy: -140 - Math.random() * 120, t: 0, life: 0.55, r: 3.5 }); }
    if (py + 110 > 334 && Math.abs(px - 585) < 250 && T - lastRip > 0.3) { lastRip = T; ripple(px, 0.6); }
    if (cur && rinseNeed && foam.filter(f => !f.gone).length < 10 && !finishing) finish();
  }
  // squeaky clean: the last suds slide off, a wet-dog shake that throws the water off it, a shine across its fur; then
  // out of the tub
  let shakeUntil = 0, gleamAt = 0, towel = null;
  function finish() {
    const c = cur, r = run; finishing = 1; rinseNeed = false; cleaned++; hint = null; react = null;
    foam.forEach(f => { if (!f.gone) f.gone = T; }); GEL.forEach(q => { if (!q.gone) q.gone = T; });
    play(c, 'bath_shake', true); ext(c, { frown: 0, smile: 0.8, hap: 0.6 }); snd.splash(); shakeUntil = T + 1.5; gleamAt = T + 1.45; sparkle(c.x, c.y - 0.6 * c.s, 10);
    pop('SQUEAKY CLEAN!', c.x, 110, 32, '#9fe0f8');
    METER[c.key] = 1; saveMeters(); WASHED[c.key] = Date.now(); saveWashed();
    setTimeout(() => { if (r === run && cur === c) leave(c); }, 2150);
  }
  // out of the tub (the user: it shrank to a dot by the plant): a jump out of the water, dripping, onto the towel by the
  // tub, a wave goodbye, and off to the right; the next one moves into the middle meanwhile
  function leave(c) {
    const r = run; spotG.innerHTML = ''; earG.innerHTML = ''; tkG.innerHTML = ''; wipeDefs.innerHTML = ''; glossG.innerHTML = ''; cur = null; seated = null; done.push(c.key);
    play(c, 'idle'); ext(c, { smile: 0.8, hap: 0.5 });
    if (towel && towel !== c) goOff(towel);
    towel = c;
    hop(c, TOWEL, 700, () => {
      if (r !== run) return; play(c, 'idle_waveR'); sparkle(c.x, c.y - 0.62 * c.s, 7);
      if (done.length >= L.squad.length) setTimeout(() => r === run && end(), 1000);   // (all of them bathed: not just an empty tub, the next one may be mid-jump)
      setTimeout(() => { if (r === run && towel === c) goOff(c); }, 2700);
    }, crl2, { h: 210, crouch: 0.24, from: 'water', land: () => { snd.plop(); } });
    setTimeout(() => { if (r === run && !cur) next(); }, 520);
  }
  function goOff(c) {
    const r = run; if (towel === c) towel = null; play(c, 'idle');
    hop(c, OFF, 620, () => { if (r !== run) return; c.el.style.visibility = 'hidden'; }, crl2, { h: 80 });
  }

  // ---- particles: suds, sparkles, drops, words ------------------------------------------------------------------------------
  // suds (the user: flat circles that popped in like stickers): a clump of shaded bubbles, a big one and two smaller,
  // with a glint; each swells in with a little overshoot and wobbles; rinsed, they slide down the fur and away
  function foamSvg(r, pink) {
    const B = pink ? 'url(#bsBubP)' : 'url(#bsBub)', E = pink ? '#eea3c6' : '#a9d6ec', t = Math.random() * 6.28, F = v => v.toFixed(1);
    const a = r * (0.5 + 0.18 * Math.random()), b = r * (0.38 + 0.16 * Math.random()), ax = Math.cos(t) * r * 0.8, ay = Math.sin(t) * r * 0.55, bx = Math.cos(t + 2.3) * r * 0.75, by = Math.sin(t + 2.3) * r * 0.55;
    return `<circle cx="${F(ax)}" cy="${F(ay)}" r="${F(a)}" fill="${B}" stroke="${E}" stroke-width="1.1"/><circle cx="${F(bx)}" cy="${F(by)}" r="${F(b)}" fill="${B}" stroke="${E}" stroke-width="1.1"/>`
      + `<circle r="${F(r)}" fill="${B}" stroke="${E}" stroke-width="1.3"/><ellipse cx="${F(-r * 0.36)}" cy="${F(-r * 0.4)}" rx="${F(r * 0.3)}" ry="${F(r * 0.19)}" fill="#fff" transform="rotate(-25 ${F(-r * 0.36)} ${F(-r * 0.4)})"/><circle cx="${F(r * 0.34)}" cy="${F(r * 0.3)}" r="${F(Math.max(0.8, r * 0.09))}" fill="#fff" opacity=".85"/>`;
  }
  function foamAt(x, y, r, pink) {
    if (foam.length > 190) return null;
    const f = { x, y, r, born: T, gone: 0, c: cur || demoC, X: null, Y: null, s0: 1, still: false, ph: Math.random() * 6.28 };
    f.el = g(foamG, foamSvg(r, pink)); f.el.setAttribute('transform', 'scale(0)');   // (onto the face on the next frame)
    foam.push(f); if (Math.random() < 0.25) snd.fizz(); return f;
  }
  function addFoam(x, y, d, pink) {
    if (Math.random() > Math.min(1, d / 14)) return;
    foamAt(x + (Math.random() - 0.5) * 30, y + (Math.random() - 0.5) * 20, 5 + Math.random() * 8, pink);
  }
  // the shampoo's foam cap: pink lather piling up over the head, a row round its top, then a second on top of it
  function capBubble(s, i) {
    const row = i < 9 ? 0 : 1, j = row ? i - 9 : i, n = row ? 6 : 9, a = (j / (n - 1) - 0.5) * (row ? 1.7 : 2.5) + (Math.random() - 0.5) * 0.15;
    const R = s.r * (row ? 1.15 : 0.95);
    foamAt(s.x + Math.sin(a) * R * 1.25, s.y - Math.cos(a) * R * 0.85 - (row ? 12 : 2), (row ? 7 : 8.5) + Math.random() * 4, true);
  }
  // a drop of shampoo rubbed in (or left a while): pink lather where it was
  function lather(q) { if (q.gone) return; q.gone = T; const [x, y] = gelPos(q); for (let j = 0; j < 4; j++) foamAt(x + (Math.random() - 0.5) * 18, y + (Math.random() - 0.5) * 12, 5 + Math.random() * 5, true); }
  // the dirt wiped where the tool went: a soft dab in its mask (in the spot's own units, so it rides along with it)
  function wipeAt(s, x, y, r) {
    if (!s.wipe || s.wl.length > 70) return; const k = 0.7 + 0.3 * Math.max(0, s.hp) / 100;
    let lx = (x - s.x) / k, ly = (y - s.y) / k;
    if (s.fk === 'face' && cur && cur.fr && cur.fr.face) { const [X, Y] = toFace(cur, x, y); lx = (X - s.X) * s.fs0 / k; ly = (Y - s.Y) * s.fs0 / k; }
    if (Math.hypot(lx, ly) > s.r * 2.2) return;
    for (const w of s.wl) if (Math.hypot(w[0] - lx, w[1] - ly) < r * 0.45) return;
    s.wl.push([lx, ly]); s.wipe.insertAdjacentHTML('beforeend', `<circle cx="${lx.toFixed(1)}" cy="${ly.toFixed(1)}" r="${(r * 1.35 / k).toFixed(1)}" fill="url(#bsWipeG)"/>`);   // (a soft dab: a gradient, not a blur)
  }
  // shampoo: drops squeezed from the upturned bottle fall onto the fur, slide down a little (a drip), and lather into pink
  // suds as you rub them in
  const GEL = []; let lastSqueeze = -9, squeezeN = 0, squeezing = false;
  function squeeze() {
    if (GEL.filter(q => !q.gone).length > 16) return;
    const r = 7 + Math.random() * 3.5, x = px + (Math.random() - 0.5) * 14;
    const q = { x, y: py - 40, x0: x, y0: py - 40, y1: py + (Math.random() - 0.5) * 10, t: 0, fall: 0.2, r, hp: 100, landed: false, lt: 0, slide: 0, drip: 10 + Math.random() * 16, gone: 0, c: cur, X: null, Y: null, s0: 1, lastHp: -1 };
    // (a glossy, see-through drop of gel, not a candy: a teardrop as it falls, a soft puddle on the fur, a wet trail as it slides)
    const F = v => v.toFixed(1);
    q.el = g(gelG, `<path d="M0 0V0" stroke="#ff8cc0" stroke-opacity=".55" stroke-width="${F(r * 1.05)}" stroke-linecap="round"/><g><path d="M0 ${F(-r * 1.2)}C${F(r * 0.7)} ${F(-r * 0.4)} ${F(r)} ${F(r * 0.15)} ${F(r * 0.95)} ${F(r * 0.45)}C${F(r * 0.85)} ${F(r * 1.05)} ${F(-r * 0.85)} ${F(r * 1.05)} ${F(-r * 0.95)} ${F(r * 0.45)}C${F(-r)} ${F(r * 0.15)} ${F(-r * 0.7)} ${F(-r * 0.4)} 0 ${F(-r * 1.2)}Z" fill="#ff8cc0" fill-opacity=".72" stroke="#e0609c" stroke-opacity=".6" stroke-width="1.1"/>`
      + `<path d="M${F(-r * 0.52)} ${F(r * 0.05)}q${F(r * 0.1)} ${F(-r * 0.5)} ${F(r * 0.45)} ${F(-r * 0.68)}" stroke="#fff" stroke-width="${F(r * 0.2)}" stroke-linecap="round" fill="none" opacity=".85"/><circle cx="${F(r * 0.4)}" cy="${F(r * 0.42)}" r="${F(r * 0.11)}" fill="#fff" opacity=".75"/></g>`);
    q.tail = q.el.firstChild; q.blob = q.el.lastChild; GEL.push(q); lastSqueeze = T;
    if (squeezeN++ % 2 === 0) snd.squirt();
  }
  // (a drop's place on the stage now: falling, where it is; on the fur, from the face's units)
  const gelPos = q => (q.X == null || !cur || !cur.fr || !cur.fr.face ? [q.x, q.y] : fromFace(cur, q.X, q.Y + q.slide / q.s0));
  function stepGel(dt, sc) {
    const ok = sc && sc.fr && sc.fr.face;
    for (let i = GEL.length - 1; i >= 0; i--) {
      const q = GEL[i]; q.t += dt;
      if (q.c !== sc) { q.el.remove(); GEL.splice(i, 1); continue; }
      if (!ok) continue;
      let X, Y, s0;
      if (!q.landed) { const u = clamp(q.t / q.fall, 0, 1); q.y = lerp(q.y0, q.y1, u * u); [X, Y] = toFace(sc, q.x, q.y); s0 = faceScale(sc); if (u >= 1) { q.landed = true; q.lt = T; q.X = X; q.Y = Y; q.s0 = s0; } }
      else { q.slide = q.drip * ease(clamp((T - q.lt) / 1.8, 0, 1)); X = q.X; Y = q.Y + q.slide / q.s0; s0 = q.s0; }
      if (q.landed && !q.gone && T - q.lt > 4.5) lather(q);   // (left a while, it lathers by itself: no drop stays on the fur)
      if (q.landed && !q.gone && T - q.lt > 1.9 && q.hp === q.lastHp) continue;   // (it has dripped and nobody's rubbing it: nothing to redraw)
      q.lastHp = q.hp;
      let op = 1; if (q.gone) { const u = (T - q.gone) / 0.3; if (u >= 1) { q.el.remove(); GEL.splice(i, 1); continue; } op = 1 - u; }
      const spread = q.landed ? 0.75 + 0.25 * ease(clamp((T - q.lt) / 0.2, 0, 1)) + 0.12 * Math.max(0, 1 - (T - q.lt) / 0.25) : 1, k = (0.45 + 0.55 * q.hp / 100) * spread, sy = q.landed ? k * 0.84 * (1 - 0.12 * Math.min(1, q.slide / 10)) : 1.35;
      q.el.setAttribute('transform', `translate(${X.toFixed(1)} ${Y.toFixed(1)}) scale(${(1 / s0).toFixed(4)})`); if (op < 1) q.el.setAttribute('opacity', op.toFixed(2));
      q.blob.setAttribute('transform', `scale(${(q.landed ? k * 1.12 : 0.8).toFixed(2)} ${sy.toFixed(2)})`);
      q.tail.setAttribute('d', `M0 ${(-q.slide).toFixed(1)}V0`); q.tail.setAttribute('stroke-width', (q.r * 1.05 * k).toFixed(1));
    }
  }
  function clearGel() { GEL.forEach(q => q.el.remove()); GEL.length = 0; }
  const PARTS = []; let swabDirt = 0;
  function wax(x, y, dir) { for (let i = 0; i < 2; i++) PARTS.push({ kind: 'wax', x: x + (Math.random() - 0.5) * 8, y: y + (Math.random() - 0.5) * 6, vx: dir * (50 + Math.random() * 90), vy: -70 - Math.random() * 90, t: 0, life: 0.8, r: 2.6 + Math.random() * 2 }); }
  function sparkle(x, y, n) { for (let i = 0; i < n; i++) PARTS.push({ kind: 'spark', x, y, vx: (Math.random() - 0.5) * 260, vy: -80 - Math.random() * 200, t: 0, life: 0.7 + Math.random() * 0.4, r: 6 + Math.random() * 8 }); }
  function drop(x, y, n) { for (let i = 0; i < n; i++) PARTS.push({ kind: 'drop', x, y, vx: (Math.random() - 0.5) * 60, vy: 120 + Math.random() * 160, t: 0, life: 0.5, r: 4 }); }
  function splash(x, y, n) { for (let i = 0; i < n; i++) PARTS.push({ kind: 'drop', x: x + (Math.random() - 0.5) * 160, y, vx: (Math.random() - 0.5) * 320, vy: -220 - Math.random() * 260, t: 0, life: 1, r: 5, g: 1 }); }
  function drip(x, y) { PARTS.push({ kind: 'drop', x, y, vx: (Math.random() - 0.5) * 30, vy: 30 + Math.random() * 70, t: 0, life: 0.6, r: 2.6 + Math.random() * 1.4 }); }
  // the shake: water thrown off it, every way, mostly out and up
  function fling(c) { const hx = c.x, hy = c.y - 0.55 * c.s; for (let i = 0; i < 3; i++) { const a = -Math.PI / 2 + (Math.random() - 0.5) * 2.9, v = 260 + Math.random() * 260; PARTS.push({ kind: 'drop', x: hx + Math.cos(a) * c.s * 0.3, y: hy + Math.sin(a) * c.s * 0.25, vx: Math.cos(a) * v, vy: Math.sin(a) * v * 0.8 - 60, t: 0, life: 0.9, r: 3 + Math.random() * 2.5, g: 1 }); } }
  // landing in the water: two sheets of water thrown up either side of it
  function crown(c) { PARTS.push({ kind: 'crown', x: c.x, y: 0, vx: 0, vy: 0, w: waistW(c), t: 0, life: 0.6 }); }
  function steam(x, y) { for (let i = 0; i < 5; i++) PARTS.push({ kind: 'steam', x: x + (Math.random() - 0.5) * 30, y, vx: (Math.random() - 0.5) * 20, vy: -50 - Math.random() * 30, t: 0, life: 1.4, r: 14 + Math.random() * 10 }); }
  const SPARK = r => `<path d="M0 ${-r}Q${r * 0.18} ${-r * 0.18} ${r} 0Q${r * 0.18} ${r * 0.18} 0 ${r}Q${-r * 0.18} ${r * 0.18} ${-r} 0Q${-r * 0.18} ${-r * 0.18} 0 ${-r}Z" fill="#fff6b0" stroke="${BR}" stroke-width="1.4"/>`;
  function stepParts(dt) {
    let sp = '', dp = '', wp = '';
    for (let i = PARTS.length - 1; i >= 0; i--) {
      const p = PARTS[i]; p.t += dt; if (p.t > p.life) { PARTS.splice(i, 1); continue; }
      p.vy += (p.kind === 'drop' ? (p.g ? 900 : 500) : p.kind === 'wax' ? 650 : p.kind === 'spark' ? 300 : p.kind === 'steam' ? -10 : 0) * dt; p.x += p.vx * dt; p.y += p.vy * dt;
      // (a drop falling back into the bath goes into the water, not down the front of the tub)
      if (p.kind === 'drop' && p.vy > 0 && p.y > WL - 4 && p.y < WL + 30 && p.x > 330 && p.x < 840) { PARTS.splice(i, 1); if (Math.random() < 0.15) ripple(p.x, 0.25); continue; }
      const a = clamp(1 - p.t / p.life, 0, 1).toFixed(2);
      if (p.kind === 'crown') {
        const u = p.t / p.life, h = 90 * Math.sin(Math.PI * Math.min(1, u * 1.15)), L0 = p.x - p.w, R0 = p.x + p.w, Y = 344, F = v => v.toFixed(1);
        wp += `<g opacity="${a}" fill="#e2f6ff" stroke="#5ab0d8" stroke-width="2" stroke-linejoin="round"><path d="M${F(L0 + 16)} ${Y}Q${F(L0 - 8)} ${F(Y - h * 0.55)} ${F(L0 - 44)} ${F(Y - h)}Q${F(L0 - 22)} ${F(Y - h * 0.42)} ${F(L0 - 6)} ${Y + 3}Z"/><path d="M${F(R0 - 16)} ${Y}Q${F(R0 + 8)} ${F(Y - h * 0.55)} ${F(R0 + 44)} ${F(Y - h)}Q${F(R0 + 22)} ${F(Y - h * 0.42)} ${F(R0 + 6)} ${Y + 3}Z"/>`
          + `<circle cx="${F(L0 - 44)}" cy="${F(Y - h - 8)}" r="4"/><circle cx="${F(R0 + 44)}" cy="${F(Y - h - 8)}" r="4"/></g>`;
        continue;
      }
      if (p.kind === 'pop') { const u = p.t / p.life; dp += `<circle cx="${p.x.toFixed(1)}" cy="${p.y.toFixed(1)}" r="${(p.r * (1 + 1.6 * u)).toFixed(1)}" fill="none" stroke="#a9d6ec" stroke-width="${(1.6 * (1 - u) + 0.4).toFixed(2)}" opacity="${a}"/>`; continue; }
      if (p.kind === 'spark') sp += `<g transform="translate(${p.x.toFixed(1)} ${p.y.toFixed(1)}) rotate(${(p.t * 200).toFixed(0)})" opacity="${a}">${SPARK(p.r)}</g>`;
      else if (p.kind === 'drop') dp += `<path transform="translate(${p.x.toFixed(1)} ${p.y.toFixed(1)}) rotate(${(Math.atan2(p.vy, p.vx) * 180 / Math.PI - 90).toFixed(0)}) scale(${(p.r / 4).toFixed(2)})" d="M0-7q6 8 0 12q-6-4 0-12z" fill="#bfe9fa" stroke="#4aa3d0" stroke-width="1.4" opacity="${a}"/>`;
      else if (p.kind === 'wax') dp += `<circle cx="${p.x.toFixed(1)}" cy="${p.y.toFixed(1)}" r="${p.r.toFixed(1)}" fill="#d6a034" stroke="#8a5a12" stroke-width=".9" opacity="${a}"/>`;
      else dp += `<circle cx="${p.x.toFixed(1)}" cy="${p.y.toFixed(1)}" r="${(p.r * (1 + p.t)).toFixed(1)}" fill="#fff" opacity="${(a * 0.5).toFixed(2)}"/>`;
    }
    if (sp !== stepParts.sp) sparkG.innerHTML = stepParts.sp = sp; if (dp !== stepParts.dp) dropG.innerHTML = stepParts.dp = dp; if (wp !== stepParts.wp) splG.innerHTML = stepParts.wp = wp;   // (nothing written when nothing changed: a phone's speed)
  }

  // ---- the water -------------------------------------------------------------------------------------------------------------
  // (the user: the squishy stood behind the water, not in it) rings on the water, their far half behind it and the near
  // half in front; over its middle the water's tint and its waterline, a glinting lip and a ring of foam hugging it,
  // which it bobs through
  const RIPS = [];
  function ripple(x, w, big) { RIPS.push({ x, t: 0, life: big ? 1.4 : 1.05, r0: big ? 60 : 34, r1: big ? 260 : 150, w }); if (RIPS.length > 16) RIPS.shift(); }
  // its half width at the waterline (its body, measured on its drawing once)
  function waistW(c) {
    if (!c.ww) { let w = 34; try { const svg = c.el.querySelector('svg'), b = (svg.querySelector('[id^=pgbody]') || bodyOf(c)).getBBox(); if (b.width > 5) w = b.width / 2 * (svg.querySelector('[id^=pgbody]') ? 1.02 : 0.86); } catch (e) { /* not drawn yet */ } c.ww = clamp(w, 22, 46); }
    return c.ww * c.s / 100;
  }
  const WL = 343;   // the water's surface across the middle of the tub (its far rim 330, its near 354)
  function drawWater(dt) {
    let rp = '';
    for (let i = RIPS.length - 1; i >= 0; i--) {
      const r = RIPS[i]; r.t += dt; const u = r.t / r.life; if (u >= 1) { RIPS.splice(i, 1); continue; }
      const rx = lerp(r.r0, r.r1, 1 - Math.pow(1 - u, 2));
      rp += `<ellipse cx="${r.x.toFixed(1)}" cy="${WL - 3}" rx="${rx.toFixed(1)}" ry="${(rx * 0.07 + 2).toFixed(1)}" fill="none" stroke="#fff" stroke-width="${(1 + 2.4 * (1 - u)).toFixed(2)}" opacity="${((1 - u) * r.w).toFixed(2)}"/>`;
    }
    if (rp !== drawWater.rp) ripBG.innerHTML = ripFG.innerHTML = drawWater.rp = rp;
    let w = '';
    for (const k in CR) {
      const c = CR[k]; if (!c.wet || c.el.style.visibility === 'hidden') continue;
      const x = c.x, hw = waistW(c), F = v => v.toFixed(1), soap = Math.min(1, foam.filter(f => !f.gone).length / 50);
      // the water over its middle, and the lip: a wavy glint where it meets the water
      w += `<ellipse cx="${F(x)}" cy="${WL + 13}" rx="${F(hw * 1.22)}" ry="17" fill="url(#bsWaist)"/>`;
      let d = `M${F(x - hw * 1.08)} ${WL}`; for (let i = 1; i <= 8; i++) { const xx = x - hw * 1.08 + i * hw * 0.27, yy = WL + 3.2 * Math.sin(i / 8 * Math.PI) + 1.3 * Math.sin(NOW * 3.2 + i * 1.7); d += `L${F(xx)} ${F(yy)}`; }
      w += `<path d="${d}" fill="none" stroke="#e8f8ff" stroke-width="3.2" stroke-linecap="round" opacity=".9"/><path d="${d}" fill="none" stroke="#7cc8ec" stroke-width="1.4" opacity=".7" transform="translate(0 3.5)"/>`;
      // the ring of foam round it (more of it the soapier the bath)
      const n = 7 + Math.round(soap * 7);
      for (let i = 0; i < n; i++) {
        const t = i / (n - 1), side = Math.abs(t - 0.5) * 2, xx = x - hw * 1.12 + t * hw * 2.24, r = (4.5 + 3.5 * side + 3 * soap) * (0.8 + 0.4 * ((i * 37 % 10) / 10)), yy = WL + 1.5 + 3 * Math.sin(t * Math.PI) - r * 0.35 + Math.sin(NOW * 2.1 + i * 2.3) * 1.1;
        w += `<circle cx="${F(xx)}" cy="${F(yy)}" r="${F(r)}" fill="url(#bsBub)" stroke="#a9d6ec" stroke-width="1.1"/><circle cx="${F(xx - r * 0.35)}" cy="${F(yy - r * 0.38)}" r="${F(r * 0.22)}" fill="#fff"/>`;
      }
    }
    if (w !== drawWater.w) waistG.innerHTML = drawWater.w = w;
  }

  // ---- its own moves in the tub --------------------------------------------------------------------------------------------
  // (the user: it just stood there) between your scrubs it plays with the rig's own bath moves (it soaks, splashes, blows
  // bubbles, plays with its duck); the last of a kind of dirt gone gets its own once you let go (its ears rubbed after
  // the swab, its head after the shampoo, its face after the mud); a touch stops one at once, unless it's kept
  const IDLE_MOVES = ['bath_soak', 'bath_splash', 'bath_bubbles', 'bath_duck'], REACT = { ear: 'bath_ears', head: 'bath_shampoo', mud: 'bath_face' };
  let quietAt = 0, react = null, lastIdle = '', splashRip = 0;
  function stepMoves(c) {
    if (c.mv && NOW >= c.mvEnd) { c.mv = null; quietAt = NOW; }
    if (c.hop || (finishing && c === cur)) return;
    if (down && mode === 'play') { if (c.mv && !c.keep) play(c, 'idle'); quietAt = NOW; return; }
    if (c.mv) { if (c.mv === 'bath_splash' && NOW > splashRip) { splashRip = NOW + 0.5; ripple(c.x, 0.7); splash(c.x, 336, 4); } return; }
    if (react && NOW - quietAt > 0.35) { play(c, react); react = null; return; }
    if (NOW - quietAt > (mode === 'play' ? 2.6 : 1.4)) { let m; do { m = IDLE_MOVES[Math.floor(Math.random() * IDLE_MOVES.length)]; } while (m === lastIdle); lastIdle = m; play(c, m); }
  }
  // leaning into the scrub: the head tilts toward your finger and sways with your strokes, the body squishes a little with
  // each one, and all of it springs back when you let go
  function scrubPose(c, dt) {
    const on = scrubbing > 0 && c === cur, k = 1 - Math.exp(-dt * (on ? 10 : 5)), B = c.B, side = on ? clamp((px - c.x) / (c.s * 0.3), -1, 1) : 0;
    B.htilt = lerp(B.htilt || 0, on ? side * 6 + strokeX * 4 : 0, k);
    B.lean = lerp(B.lean || 0, on ? strokeX * 1.6 : 0, k);
    B.sq = lerp(B.sq || 0, on ? 0.03 + 0.04 * Math.abs(Math.sin(strokePh)) : 0, k);
    scrubbing = Math.max(0, scrubbing - dt);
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
    // the next step (under the tub) and, beside each tool, what it cleans on this one and how much of it is left
    const j = job(), w = cur || seated, guide = !w || finishing || endAt ? null : cold ? { text: COLD_SAY, ic: THERMO } : j ? { text: GUIDE[j.kind][j.tool === tool ? 0 : 1], ic: ICON[j.tool] } : null;
    let ph = '';
    if (w && w.spots && !finishing && !endAt) TOOLS.forEach((t, i) => {
      let n2 = 0, txt;
      if (t.kind === 'foam') { if (!rinseNeed) return; txt = WHAT.foam; n2 = 1; }
      else { const all = w.spots.filter(s => s.kind === t.kind); if (!all.length) return; n2 = all.filter(s => s.hp > 0).length; txt = WHAT[t.kind] + (n2 ? ' ×' + n2 : ''); }
      const now = j && j.tool === t.id, y = 132 + i * 86, pw = n2 ? (t.kind === 'foam' ? 64 : 82) : 76, x1 = 1064, x0 = x1 - pw;
      ph += `<g opacity="${n2 ? 1 : 0.9}"><rect x="${x0}" y="${y - 15}" width="${pw}" height="30" rx="15" fill="${n2 ? (now ? '#e0702c' : BR) : '#2f7a3a'}"/><rect x="${x0 + 2.5}" y="${y - 12.5}" width="${pw - 5}" height="25" rx="12.5" fill="${n2 ? (now ? '#fff1d6' : '#fff6e4') : '#5cc06a'}"/>`
        + (n2 ? `<text x="${x0 + pw / 2}" y="${y + 6}" font-family="Fredoka,sans-serif" font-weight="700" font-size="15" text-anchor="middle" fill="${now ? '#c2561a' : '#5a3320'}">${txt}</text>`
          : `<path d="M${x0 + 12} ${y}l5 5 9-10" stroke="#fff" stroke-width="3.6" fill="none" stroke-linecap="round" stroke-linejoin="round"/><text x="${x0 + 45}" y="${y + 6}" font-family="Fredoka,sans-serif" font-weight="700" font-size="15" text-anchor="middle" fill="#fff">${txt}</text>`) + '</g>';
    });
    const key = [L.name, c ? c.key : '', Math.round(f * 200), cleaned, queue.length, guide ? guide.text : '', ph, Math.round(temp / 4), grab ? Math.round(T * 15) : 0, cool ? Math.round(T * 15) : 0, tip ? tip.k + Math.round(tipU * 10) : '', Math.round(T * 4) % 2].join('|');
    if (key === hudKey) return; hudKey = key;
    const pul = 0.5 + 0.5 * Math.sin(T * 7);
    let h = '';
    // who's in the tub
    const name = c ? NAME[c.key] : 'Bath Time';
    h += `<g transform="translate(92 22)">${outText(name, 0, 30, 30, '#fff0c4').replace('text-anchor="middle"', 'text-anchor="start"')}`;
    h += tag(0, 44, 112, 'BATH ' + Math.min(cleaned + 1, n) + ' OF ' + n, '#ff8a3d');
    h += '</g>';
    // CLEAN: the one in the tub's own meter (where it started marked), filling as it's scrubbed and rinsed
    const MX = 440, MW = 262, bw = MW - 23;
    h += outText('CLEAN', MX - 46, 44, 20, '#ffe27a') + `<rect x="${MX}" y="20" width="${MW}" height="30" rx="15" fill="${BR}"/><rect x="${MX + 2.5}" y="22.5" width="${MW - 5}" height="24" rx="12" fill="#8a5530"/><rect x="${MX + 10}" y="27" width="${MW - 20}" height="15" rx="7.5" fill="${BR}"/>`;
    h += `<rect x="${MX + 11.5}" y="28.5" width="${Math.max(0, bw * f).toFixed(1)}" height="12" rx="6" fill="url(#cleanG)"/>`;
    if (c) h += `<rect x="${(MX + 11.5 + bw * (1 - c.dirt) - 1.5).toFixed(1)}" y="25" width="3" height="19" rx="1.5" fill="#fff" opacity=".85"/>`;
    if (c) h += outText(Math.round(f * 100) + '%', MX + MW - 34, 41, 14, '#fff');
    h += `<defs><linearGradient id="cleanG" x1="0" y1="0" x2="0" y2="1"><stop offset="0" stop-color="#c9f3ff"/><stop offset="1" stop-color="#3fb4e8"/></linearGradient></defs>`;
    // how many bathed of how many
    h += `<g>${pillTxt(716, 16, 112, cleaned + ' / ' + n, TUB)}</g>`;
    // the water's warmth, by the hot tap; cooling: the tap glows and says so
    if (L.temp) {
      const t = clamp(temp / 100, 0, 1), col = cold ? '#5aa9ff' : cool ? '#f0a020' : '#ff8a3d';
      h += `<g transform="translate(268 246)"><rect x="-14" y="-70" width="28" height="118" rx="14" fill="${BR}"/><rect x="-10" y="-66" width="20" height="110" rx="10" fill="#fff6e4"/><rect x="-10" y="${(-66 + 110 * 0.62).toFixed(1)}" width="20" height="2" fill="#5aa9ff"/><rect x="-5" y="${(36 - 96 * t).toFixed(1)}" width="10" height="${(96 * t).toFixed(1)}" rx="5" fill="${col}"/><circle cy="40" r="16" fill="${col}" stroke="${BR}" stroke-width="3"/></g>` + outText(cold ? 'COLD!' : cool ? 'COOL' : 'WARM', 268, 322, 15, cold ? '#bfe9fa' : '#ffd2a8');
      if (cool) h += `<circle cx="${TAP.x}" cy="${TAP.y}" r="${(24 + 7 * pul).toFixed(1)}" fill="#ffb08a" fill-opacity="${(0.2 + 0.25 * pul).toFixed(2)}" stroke="#ff8a3d" stroke-width="3.5"/><g transform="translate(${TAP.x} ${(TAP.y - 50 - 7 * pul).toFixed(1)})"><path d="M-8 -16h16v13h9l-17 17-17-17h9z" fill="#ff8a3d" stroke="${BR}" stroke-width="2.6" stroke-linejoin="round"/></g>` + outText('TAP!', TAP.x, TAP.y - 76 - 7 * pul, 17, '#ffe3cc');
    }
    // all scrubbed: the shower on its hook glows
    if (grab) h += `<circle cx="${HOOK.x}" cy="${HOOK.y - 6}" r="${(30 + 7 * pul).toFixed(1)}" fill="#9fe0f8" fill-opacity="${(0.2 + 0.25 * pul).toFixed(2)}" stroke="#3fa9dc" stroke-width="3.5"/>` + outText('GRAB IT!', HOOK.x, HOOK.y - 52 - 5 * pul, 17, '#c9f3ff');
    // beside the tools, what each cleans
    h += ph;
    // under the tub: a tip the first time (Duchess is ticklish), else the next step and its tool
    const bar = tip ? { text: TIP[tip.k][1], ic: TIP[tip.k][0] ? ICON[TIP[tip.k][0]] : FEATHER, u: tipU } : guide ? { text: guide.text, ic: guide.ic, u: 1 } : null;
    if (bar) {
      const lines = wrap(bar.text, 38), W = 470, Hh = lines.length > 1 ? 64 : 48, x0 = 585 - W / 2, y0 = 534 - Hh, ic = bar.ic, tipU = bar.u;
      h += `<g transform="translate(0 ${((1 - tipU) * 30).toFixed(1)})" opacity="${tipU.toFixed(2)}"><rect x="${x0}" y="${y0}" width="${W}" height="${Hh}" rx="22" fill="${BR}"/><rect x="${x0 + 3}" y="${y0 + 3}" width="${W - 6}" height="${Hh - 6}" rx="19" fill="#fffaf0"/><circle cx="${x0 + 34}" cy="${y0 + Hh / 2}" r="20" fill="#ffe9b0"/><g transform="translate(${x0 + 34} ${y0 + Hh / 2})">${ic}</g>`;
      h += lines.map((l, i) => `<text x="${x0 + 64}" y="${y0 + (lines.length > 1 ? 27 + i * 22 : 31)}" font-family="Nunito,sans-serif" font-weight="800" font-size="18" fill="#5a3320">${l.replace(/\b([A-Z]{3,})\b/g, '<tspan fill="#e0702c">$1</tspan>')}</text>`).join('') + '</g>';
    }
    hs.innerHTML = h;
  }
  // the bath mat the line waits on
  function drawMat() {
    if (mode !== 'play' || !L) { matL.innerHTML = ''; return; }
    // a rug on the floor: its back edge (y0, x from a0 to a1), its front edge (y1, b0 to b1), rounded corners r, a front edge t thick
    const F = v => v.toFixed(1), lerp2 = (p, q, u) => [p[0] + (q[0] - p[0]) * u, p[1] + (q[1] - p[1]) * u];
    const rug = (a0, a1, y0, b0, b1, y1, r) => { const P = [[a0, y0], [a1, y0], [b1, y1], [b0, y1]]; let d = ''; for (let i = 0; i < 4; i++) { const A = P[(i + 3) % 4], B = P[i], C = P[(i + 1) % 4], la = Math.hypot(B[0] - A[0], B[1] - A[1]), lc = Math.hypot(C[0] - B[0], C[1] - B[1]), p = lerp2(B, A, r / la), q = lerp2(B, C, r / lc); d += (i ? 'L' : 'M') + F(p[0]) + ' ' + F(p[1]) + 'Q' + F(B[0]) + ' ' + F(B[1]) + ' ' + F(q[0]) + ' ' + F(q[1]); } return d + 'Z'; };
    const lay = (a0, a1, y0, b0, b1, y1, t, top, side, inner) => `<ellipse cx="${F((b0 + b1) / 2)}" cy="${F(y1 + t + 2)}" rx="${F((b1 - b0) / 2 + 6)}" ry="7" fill="#000" opacity=".13"/>`
      + `<path d="${rug(b0 + 6, b1 - 6, y1 - 8, b0, b1, y1 + t, 8)}" fill="${side}" stroke="${BR}" stroke-width="3" stroke-linejoin="round"/><path d="${rug(a0, a1, y0, b0, b1, y1, 12)}" fill="${top}" stroke="${BR}" stroke-width="3" stroke-linejoin="round"/>${inner || ''}`;
    const mat = ['#7cc0e4', '#4f97c0'];
    matL.innerHTML = lay(66, 276, 474, 40, 304, 512, 6, mat[0], mat[1], `<path d="${rug(80, 262, 480, 58, 286, 505, 8)}" fill="none" stroke="#fff" stroke-width="2.5" stroke-dasharray="7 7" opacity=".85"/>`)
      // the fluffy towel by the tub, where the clean ones jump out to: a pink bath towel laid out, two white stripes near
      // each end, a fringe along them
      + lay(918, 1022, 482, 898, 1044, 520, 5, '#ffc2d6', '#e98fb0',
        `<path d="${[0.13, 0.21, 0.79, 0.87].map(u => `M${F(918 + u * 104)} 485L${F(898 + u * 146)} 517`).join('')}" stroke="#fff" stroke-width="3.2" stroke-linecap="round" opacity=".9"/>`
        + `<path d="${[487, 495, 503, 511].map(y => { const v = (y - 482) / 38, l = 918 - 20 * v, r = 1022 + 22 * v; return `M${F(l)} ${y}l-6 0M${F(r)} ${y}l6 0`; }).join('')}" stroke="${BR}" stroke-width="2.2" stroke-linecap="round"/>`);
  }
  // the tools, down the right
  let trayKey = '';
  function drawTray() {
    const ht = hintTool();
    tray.innerHTML = TOOLS.map((t, i) => { const sel = t.id === tool, hot = t.id === ht, dim = !sel && !hot && idleTool(t); return `<button class="tool${hot ? ' pulse' : ''}${dim ? ' dim' : ''}" data-t="${t.id}" aria-label="${t.name}" style="top:${i * 86}px"><svg width="64" height="90" viewBox="-32 -32 64 90">${hot ? '<circle r="37" fill="#9fe0f8" opacity=".6"/>' : ''}<circle r="${sel ? 33 : 28}" fill="${sel ? '#ffd23d' : BR}"/><circle r="${sel ? 28 : 25}" fill="#fff6e4"/><g transform="scale(${sel ? 1.35 : 1.12})">${ICON[t.id]}</g>${outText(t.name, 0, sel ? 47 : 44, sel ? 13 : 11.5, sel ? '#ffe27a' : '#fff6e4')}</svg></button>`; }).join('');
    tray.style.visibility = mode === 'play' ? '' : 'hidden'; trayKey = trayState();
  }
  const trayState = () => tool + '|' + hintTool() + '|' + TOOLS.map(t => (idleTool(t) ? 1 : 0)).join('');
  function pick(id) {
    if (tool === id) return; tool = id; snd.tap(); drawTray();
    // (the water on a touch screen: in your hand over the one in the tub at once, not back at the last place you touched)
    const c = cur || seated; if (id === 'rinse' && ptrType !== 'mouse' && c) { px = c.x + 10; py = c.y - c.s * 1.05; }   // (its hose behind the head)
  }
  tray.addEventListener('pointerdown', e => { const b = e.target.closest('.tool'); if (!b) return; e.stopPropagation(); ptrType = e.pointerType || ptrType; snd.on(); pick(b.dataset.t); });
  // the tool in your hand (only while you touch; a mouse shows it as you hover); the shower comes off its hook on its hose
  // as soon as you pick it and stays in your hand (the user: "when we select it the water thing should already be at
  // where our mouse is"), spraying while you press (not in cold water: nothing washes then)
  function drawHand() {
    const held = mode === 'play' && tool === 'rinse' && (down || over || ptrType !== 'mouse');
    showerHead.style.visibility = held ? 'hidden' : '';
    if (!held && hoseG.firstChild) hoseG.innerHTML = '';
    if (!held && (mode !== 'play' || !over || (!down && ptrType !== 'mouse'))) { handG.innerHTML = ''; return; }
    const w = down ? Math.sin(T * 30) * 8 : 0, X = px.toFixed(1), Y = py.toFixed(1), F = v => v.toFixed(1);
    if (held) {
      const flow = down && !(L && L.temp && temp < 35);
      // (the user: the hose cut across its face) the hose drops from the hook behind the squishy, into the water, and comes
      // up to your hand from there; the head sprays a full cone of water, streaks running down it
      const ex = px, ey = py - 28, hose = `M${HOOK.x} ${HOOK.y + 8}C${HOOK.x + 4} 300 ${F(ex + 70)} 410 ${F(ex + 22)} 352L${F(ex)} ${F(ey)}`;
      hoseG.innerHTML = `<path d="${hose}" stroke="${BR}" stroke-width="9" fill="none" stroke-linecap="round" stroke-linejoin="round"/><path d="${hose}" stroke="#dfe8ec" stroke-width="5" fill="none" stroke-linecap="round" stroke-linejoin="round"/>`;
      let st = ''; if (flow) for (let i = 0; i < 7; i++) { const a = (i / 6 - 0.5), x0 = a * 26, x1 = a * 26 + a * 110, o = ((T * 380 + i * 37) % 60); st += `<path d="M${F(x0)} 10L${F(x1)} 128" stroke="#fff" stroke-width="2.4" stroke-linecap="round" stroke-dasharray="10 50" stroke-dashoffset="${F(-o)}" opacity=".9"/>`; }
      // (not pressed: a few drops falling from the head)
      const drips = [0, 1, 2].map(i => { const o = (NOW * 1.3 + i * 0.37) % 1; return `<circle cx="${(i - 1) * 7}" cy="${F(8 + o * 44)}" r="2.6" fill="#7cc8ec" opacity="${F(1 - o)}"/>`; }).join('');
      handG.innerHTML = `<g transform="translate(${X} ${Y})">${flow ? `<path d="M-14 8L-70 130Q0 142 70 130L14 8Z" fill="url(#bsSprayF)"/>${st}` : drips}</g>`
        + `<path d="M${F(ex)} ${F(ey)}L${F(ex)} ${F(ey + 8)}" stroke="${BR}" stroke-width="9" stroke-linecap="round"/><path d="M${F(ex)} ${F(ey)}L${F(ex)} ${F(ey + 8)}" stroke="#dfe8ec" stroke-width="5" stroke-linecap="round"/>`
        + `<g transform="translate(${X} ${Y}) rotate(${(w * 0.3).toFixed(1)})"><rect x="-6" y="-30" width="12" height="28" rx="5" fill="#dfe8ec" stroke="${BR}" stroke-width="2.4"/><ellipse cy="0" rx="20" ry="9" fill="#dfe8ec" stroke="${BR}" stroke-width="2.6"/><ellipse cy="3" rx="14" ry="4" fill="#9fb2bc"/><circle cx="-7" cy="3" r="1.4" fill="#5ab0d8"/><circle cy="4" r="1.4" fill="#5ab0d8"/><circle cx="7" cy="3" r="1.4" fill="#5ab0d8"/></g>`;
      return;
    }
    if (tool === 'sponge' && down) {
      // the sponge squashes flat against the fur and leans into each stroke (a still sponge on the fur stays squashed)
      const on = onBody && cur, sp = clamp(speed / 900, 0, 1), sq = on ? 0.2 + 0.18 * sp : 0, rot = -12 + strokeX * 26 + w * 0.4;
      handG.innerHTML = `<g transform="translate(${X} ${Y}) rotate(${rot.toFixed(1)}) scale(${(1.6 * (1 + sq)).toFixed(2)} ${(1.6 * (1 - sq)).toFixed(2)})">${ICON.sponge}</g>`;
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
  // home: who needs a bath (their meters; the dirty ones picked)
  function home() {
    if (mode === 'play' && L && cur && !finishing) { METER[cur.key] = Math.max(METER[cur.key] || 0, meterOf(cur)); saveMeters(); }   // (a bath left midway keeps what was scrubbed)
    run++; mode = 'home'; L = null; cur = null; seated = null; soak = [null, null]; queue = []; endAt = 0; tip = null; tipQ = []; spotG.innerHTML = ''; earG.innerHTML = ''; tkG.innerHTML = ''; wipeDefs.innerHTML = ''; glossG.innerHTML = ''; hoseG.innerHTML = ''; foam.forEach(f => f.el.remove()); foam = []; clearGel(); handG.innerHTML = ''; matL.innerHTML = ''; showerHead.style.visibility = '';
    towel = null; react = null; finishing = 0; shakeUntil = 0; gleamAt = 0; RIPS.length = 0; PARTS.length = 0;
    const muddied = muddyUp(); if (muddied.length) picks = null;
    news = muddied.length ? `Uh-oh! ${andList(muddied.map(k => NAME[k]))} went out to play and came back muddy!` : '';
    if (!picks) picks = new Set(KEYS.filter(k => METER[k] < DIRTY));
    for (const k of [...picks]) if (METER[k] >= 0.95) picks.delete(k);
    demo();
    for (const k of KEYS) if (CR[k] && CR[k] !== demoC) { ext(CR[k], { frown: 0, close: 0, smile: 0.35, hap: 0 }); pose(CR[k]); }   // (posed here: a hidden one isn't posed each frame, and its portrait is its drawing)
    drawHome(); setTimeout(() => { if (mode === 'home') drawHome(); }, 450);   // (again once every rig has drawn: the portraits)
  }
  // its portrait: a copy of its drawing, with ids of its own (the copy's face clip and gradients otherwise point back at
  // the rig's own, and a hidden rig's clip clips everything away: the faces went missing after a bath)
  function portrait(c) {
    const h = c.el.lastChild ? c.el.lastChild.innerHTML : '', ids = new Set(); h.replace(/\sid="([^"]+)"/g, (m, id) => ids.add(id));
    return h.replace(/(\sid="|url\(#|href="#)([^")]+)/g, (m, pre, id) => (ids.has(id) ? pre + id + '-p' : m));
  }
  function tile(k) {
    const m = clamp(METER[k], 0, 1), on = picks.has(k), clean = m >= 0.95, c = creature(k), pic = portrait(c);
    const W = c.rig && c.rig._I && c.rig._I.W, nose = (W && W.nose) || [50, 52], head = (W && W.head) || [50, 15];
    const nm = clean ? 0 : Math.max(1, Math.round((1 - m) * 5));
    let mud = PLACES.mud.slice(0, nm).map(([, dx, dy], i) => `<g transform="translate(${nose[0] + dx * 0.8} ${nose[1] + dy * 0.8})">${mudSvg(6, 11 + i * 7)}</g>`).join('');
    if (m < 0.3) mud += `<path d="M${head[0] - 9} ${head[1] - 2}q-4-5 0-10t0-10M${head[0] + 9} ${head[1] - 4}q-4-5 0-10t0-10" stroke="#8bc34a" stroke-width="2.6" fill="none" stroke-linecap="round"/>`;
    return `<button class="sq${on ? ' on' : ''}" data-k="${k}"${clean ? ' disabled' : ''} aria-pressed="${on}" aria-label="${NAME[k]}, ${Math.round(m * 100)} percent clean"><div class="pic">${pic}<svg class="dirt" viewBox="0 0 100 100">${mud}</svg></div><b>${NAME[k]}</b><div class="bar"><i style="width:${(m * 100).toFixed(0)}%;background:${meterCol(m)}"></i></div><span class="pc">${clean ? 'Clean!' : Math.round(m * 100) + '% clean'}</span>${on ? '<span class="ck">✓</span>' : ''}</button>`;
  }
  function drawHome() {
    const n = picks.size;
    show(`<h2>WHO NEEDS A BATH?</h2><div class="sub${news ? ' news' : ''}">${news || 'The dirty ones are picked for you, three in the tub at a time. Scrub each spot with the right tool, rinse, and their clean meter fills up!'}</div>
      <div class="squad">${KEYS.map(tile).join('')}</div>
      <div class="row"><button class="b" data-bath${n ? '' : ' disabled'}>${n ? 'BATH TIME' : 'PICK SOMEONE'}</button></div>
      <div class="note tiers">Your bathroom's renovation: ${Object.keys(window.BATH_ROOMS || {}).map(Number).map(t => `<button class="tr${t === tier ? ' on' : ''}" data-tier="${t}" aria-label="Tier ${t}">Tier ${t}</button>`).join('')}</div>
      <div class="note" style="margin-top:6px">A sketch: in the app it's your own bathroom and your squad's real clean meters. <button class="lnk" data-muddy>Muddy them up</button> · <button class="lnk" data-tips>Show the tips again</button></div>`);
  }
  // the room at rest: the dirtiest one in the tub mid-scrub
  function demo() {
    L = { name: '', squad: [] }; seed = 42;
    for (const k in CR) rest(CR[k]);
    const k = KEYS.slice().sort((a, b) => METER[a] - METER[b])[0], c = creature(k);
    c.el.style.visibility = ''; c.spots = METER[k] >= 0.95 ? [] : newSpots(c); put(c, seatOf(c.key), crl); c.wet = true; cur = null; quietAt = NOW;   // (everyone clean: a clean one has a soak)
    buildSpots(c); demoC = c; ext(c, { frown: 0, close: 0.65, smile: 0.55 });
    // (a foam cap on its head, over its eyes no more)
    const [nx, ny] = pt(c, 'nose', FB.nose), up = height(c) * c.s / 100;
    for (let i = 0; i < 24; i++) { const a = i / 24 * Math.PI * 2; addFoam(nx + 12 * TUB_K + Math.cos(a) * 40 * TUB_K, ny - 0.82 * up + Math.sin(a) * 14 * TUB_K, 30); }
  }
  let demoC = null, seated = null;   // (seated: the one just landed in the tub, still bobbing, not yet yours to scrub)
  function result() {
    mode = 'done';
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
    if (D.bath != null) { begin([...picks]); return; }
    home();
  });
  card.addEventListener('pointerdown', e => e.stopPropagation());

  const SOAK_MOVES = ['bath_soak', 'bath_duck', 'bath_bubbles', 'bath_soak'];
  // ---- every frame -----------------------------------------------------------------------------------------------------------
  let last = 0, wobble = 0, lastFling = 0, idleRip = 0, frameNo = 0;
  const backOut = u => 1 + 2.70158 * Math.pow(u - 1, 3) + 1.70158 * Math.pow(u - 1, 2);
  // (the dirt's mask leaves out its paws and what it holds while they're in front of its head: from the rig's own
  // drawing order, its parts and the outline drawn after each)
  function cutParts(c) {
    const I = c && c.rig && c.rig._I, ord = I && I.order, ids = [];
    if (ord && I.pg) {
      // (and only while it's raised over the face: a paw resting on the rim is below all the dirt, and cutting it there
      // meant redrawing live copies of it every frame for nothing, too slow for a phone)
      const h = ord.indexOf('head'), F = c.fr && c.fr.face, line = F ? F.o[1] + 0.9 * Math.hypot(F.ax[0], F.ax[1]) : 60;
      for (const part of ['armL', 'armR', 'prop']) {
        const el = I.pg[part]; if (!el || !el.id || !el.isConnected || ord.indexOf(part) < h) continue;
        let top = 999; try { const b = el.getBBox(); if (b.height > 0) top = b.y; } catch (e) { /* none */ }
        if (top >= line) continue;
        ids.push(el.id);
        const ol = el.nextElementSibling; if (ol && !ol.id) ol.id = 'bsOl-' + c.key + '-' + part; if (ol && ol.id.indexOf('bsOl-') === 0) ids.push(ol.id);
      }
    }
    for (const set of [maskCut, pawCut, maskCutF, pawCutF]) set.forEach((u, i) => { const want = ids[i] ? '#' + ids[i] : null; if (u.getAttribute('href') !== want) want ? u.setAttribute('href', want) : u.removeAttribute('href'); });
    return ids.length > 0;
  }
  // a mask on a group only when it's needed (set or taken off only when that changes)
  const maskOn = (e, m) => { const want = m ? `url(#${m})` : null; if (e.getAttribute('mask') !== want) want ? e.setAttribute('mask', want) : e.removeAttribute('mask'); };
  function frame(now) {
    requestAnimationFrame(frame);
    const dt = Math.min(0.05, (now - last) / 1000 || 0.016); last = now; NOW += dt;
    if (mode === 'play') {
      T += dt;
      if (endAt && T >= endAt && mode === 'play') { result(); }
      if (L && L.temp && !endAt) {
        temp = Math.max(0, temp - dt * 2.6 * L.temp);
        if (cur && temp < 35 && T > shiverAt) { shiverAt = T + 4; snd.shiver(); ext(cur, { wide: 0.6, frown: 0.4 }); pop('Brrr!', cur.x + 130, 200, 24, '#bfe9fa'); }
      }
      rub(dt); stepTip();
      if (trayState() !== trayKey) drawTray();
      // the ones soaking at the side play now and then (their rig's own bath moves)
      for (const c of soak) if (c && !c.hop) { if (c.mv && NOW >= c.mvEnd) c.mv = null; if (!c.mv && NOW > (c.nextMv || 0)) { play(c, SOAK_MOVES[Math.floor(Math.random() * SOAK_MOVES.length)]); c.nextMv = NOW + 7 + Math.random() * 5; } }
    }
    // the jumps
    for (const k in CR) if (CR[k].hop) stepHop(CR[k], dt);
    // the one in the tub (or at rest in the room) plays with its own bath moves between your scrubs
    const sc = cur || seated || demoC;
    if (sc && !sc.hop && sc.el.style.visibility !== 'hidden') stepMoves(sc);
    // each one drawn: bobbing in the water, leaning into your scrub, shivering when cold, wobbling when cross
    wobble = Math.max(0, wobble - dt);
    for (const k in CR) {
      const c = CR[k]; if (c.el.style.visibility === 'hidden') continue;
      let dx = 0, dy = 0;
      if (c.wet && !c.hop) dy = Math.sin(NOW * 1.7 + (c === sc ? 0 : c.x * 0.01)) * 2.4;
      if (c !== sc && mode === 'play' && L && L.temp && temp < 35 && c.wet && !c.hop) dx = Math.sin(T * 70 + c.x) * 1.5;   // (the soaking ones shiver too)
      if (c === sc) { if (!c.hop) scrubPose(c, dt); if (L && L.temp && temp < 35 && c === cur) dx = Math.sin(T * 70) * 2; if (wobble > 0 && c === cur) dx += Math.sin(T * 40) * 6 * wobble; }
      pose(c); draw(c, dx, dy);
      // the mud on those waiting
      if (c.mud.childNodes.length) { const [hx, hy] = pt(c, 'nose', FB.nose), mk = hx.toFixed(1) + hy.toFixed(1) + c.s; if (mk !== c.mudKey) { c.mudKey = mk; c.mud.childNodes.forEach((m, i) => m.setAttribute('transform', `translate(${(hx + (i - 1) * c.s * 0.16).toFixed(1)} ${(hy - (i % 2) * c.s * 0.12).toFixed(1)})`)); } }
    }
    // squeaky clean: the shake throws the water off it, then a shine sweeps across its fur
    if (cur && finishing && mode === 'play') {
      if (T < shakeUntil && T - lastFling > 0.06) { lastFling = T; fling(cur); if (Math.random() < 0.3) ripple(cur.x + (Math.random() - 0.5) * 80, 0.6); }
      const u = (T - gleamAt) / 0.6;
      if (u >= 0 && u <= 1) { const c = cur, x = c.x - c.s * 0.55 + u * c.s * 1.1, y0 = c.y - c.s, y1 = c.y - c.s * 0.2, F = v => v.toFixed(1); glossG.innerHTML = `<path d="M${F(x + 20)} ${F(y0)}h50l-60 ${F(y1 - y0)}h-50z" fill="url(#bsGloss)"/>`; if (u > 0.3 && u < 0.36) sparkle(x, c.y - c.s * 0.75, 3); }
      else if (u > 1 && glossG.firstChild) glossG.innerHTML = '';
    }
    // little rings round the ones in the water now and then
    if (NOW > idleRip) { idleRip = NOW + 2.6; for (const k in CR) { const c = CR[k]; if (c.wet && !c.hop && c.el.style.visibility !== 'hidden') ripple(c.x, 0.3); } }
    // the spots, stuck to the squishy's own nose and ears, masked by its body
    if (sc) { sc.hb = sc.hb || headOf(sc); sc.fr = framesOf(sc); placeFace(sc); }
    // (its paws cut out of the suds and the waterline: the one in the tub, or the one just landed in it and still bobbing)
    // (only while a paw or what it holds is in front of its head: the masks redraw live copies of the squishy every frame)
    const mk = sc || Object.values(CR).find(c => c.wet && c.el.style.visibility !== 'hidden'), cutting = !!(mk && mk.tf) && cutParts(mk);
    if (!(mk && mk.tf)) cutParts(null);
    if (cutting) { pawT.setAttribute('transform', mk.tf); if (mk === sc && sc.tfn) pawTF.setAttribute('transform', tfInFace(sc)); }
    maskOn(waistG, cutting ? 'bsPaws' : null); for (const e of [tkG, gelG, foamG]) maskOn(e, cutting && mk === sc ? 'bsPawsF' : null);
    { const bd = sc && bodyOf(sc), body = bd && (cutting || glossG.firstChild); if (body) { maskUse.setAttribute('href', '#' + bd.id); maskT.setAttribute('transform', sc.tf); } if (bd && cutting && sc.tfn) { maskUseF.setAttribute('href', '#' + bd.id); maskTF.setAttribute('transform', tfInFace(sc)); } maskOn(spotG, bd && cutting ? 'bsMaskF' : null); maskOn(glossG, body && glossG.firstChild ? 'bsMask' : null); }
    if (sc && sc.spots) for (const s of sc.spots) {
      if (!s.el || !sc.fr || !sc.fr.face) continue;
      if (!s.placed) {
        // where it goes, once: earwax in the middle of the ear as drawn (a little low); the rest on the face, from the rig's
        // rest points, drawn in the face's layer at its size in px now
        s.placed = true; s.la = -1; s.fk = s.kind === 'ear' && sc.fr[s.anchor] ? s.anchor : 'face';
        if (s.fk === 'face') {
          const W = sc.rig && sc.rig._I && sc.rig._I.W, P = W && W[s.anchor] && isFinite(W[s.anchor][0]) ? W[s.anchor] : FB[s.anchor];
          let bx = P[0] + s.dx, by = P[1] + (s.rel ? s.dy * (sc.D || 40) : s.dy);
          // (inside the head's outline: a smudge that would reach past it, on a face turned aside, is pulled in; no mask
          // needed to keep it in the fur, which was too slow for a phone)
          const hb = sc.hb; if (hb && s.kind !== 'head') { const cx = hb.x + hb.w / 2, cy = hb.y + hb.h / 2, rr = s.r * 1.15 / (sc.s / 100), ex = hb.w / 2 - rr, ey = hb.h / 2 - rr; if (ex > 2 && ey > 2) { const e = Math.hypot((bx - cx) / ex, (by - cy) / ey); if (e > 1) { bx = cx + (bx - cx) / e; by = cy + (by - cy) / e; } } }
          const [u, v] = locB(sc, 'face', bx, by); s.X = u * 100; s.Y = v * 100; s.fs0 = faceScale(sc);
          const at = `translate(${s.X.toFixed(1)} ${s.Y.toFixed(1)}) scale(${(1 / s.fs0).toFixed(4)})`;
          if (s.el.parentNode !== spotG) spotG.appendChild(s.el);
          s.el.setAttribute('transform', at); if (s.st) s.st.setAttribute('transform', at); if (s.tk) s.tk.setAttribute('transform', at);
        }
      }
      if (s.fk === 'face') [s.x, s.y] = fromFace(sc, s.X, s.Y);
      else { [s.x, s.y] = glob(sc, s.fk, 0, 0.12); s.el.setAttribute('transform', `translate(${s.x.toFixed(1)} ${s.y.toFixed(1)})`); }
      const a = s.hp / 100;
      if (a !== s.la) {   // (only while it's being scrubbed)
        s.la = a; s.d.setAttribute('opacity', a.toFixed(2)); s.d.setAttribute('transform', `scale(${(0.7 + 0.3 * a).toFixed(2)})`);
        if (s.st) { s.st.style.display = s.hp > 0 ? '' : 'none'; s.st.setAttribute('opacity', a.toFixed(2)); }
        if (s.tk && s.hp <= 0) s.tk.style.display = 'none';
      }
      if (s.tk && s.hp > 0) s.tk.firstChild.setAttribute('transform', `rotate(${(Math.sin(T * 5) * 10).toFixed(1)}) scale(${(1 + 0.07 * Math.sin(T * 9)).toFixed(3)})`);
    }
    // the suds: each swells in with a little overshoot and wobbles; rinsed, it slides down the fur, shrinks and pops
    const fc = sc && sc.fr && sc.fr.face ? sc : null;
    for (let i = foam.length - 1; i >= 0; i--) {
      const f = foam[i];
      if (f.c !== sc) { f.el.remove(); foam.splice(i, 1); continue; }   // (its squishy's gone)
      if (f.X == null) { if (!fc) continue; [f.X, f.Y] = toFace(fc, f.x, f.y); f.s0 = faceScale(fc); }   // (riding on the face, in its layer)
      const age = T - f.born; let k = mode === 'play' ? 0.1 + 0.9 * backOut(clamp(age / 0.22, 0, 1)) : 1, op = 1, yo = 0;
      if (f.gone) {
        const t = T - f.gone, u = t / 0.6; if (u >= 1) { f.el.remove(); foam.splice(i, 1); continue; }
        if (!f.pp) { f.pp = 1; if (Math.random() < 0.35) { const [x, y] = fc ? fromFace(fc, f.X, f.Y) : [f.x, f.y]; PARTS.push({ kind: 'pop', x, y, vx: 0, vy: 0, t: 0, life: 0.3, r: f.r * 0.8 }); } }
        yo = 30 * t + 260 * t * t; op = 1 - u * u; k *= 1 - 0.5 * u; f.still = false;
      } else if (f.still) continue;   // (settled: nothing to redraw until it's rinsed)
      // (it wobbles as it swells in and for a moment after, then settles: a settled bubble isn't redrawn, a phone's speed)
      const w = 0.035 * Math.sin(NOW * 4 + f.ph) * clamp((1.4 - age) / 0.6, 0, 1);
      f.el.setAttribute('transform', `translate(${f.X.toFixed(1)} ${(f.Y + yo / f.s0).toFixed(1)}) scale(${(k * (1 + w) / f.s0).toFixed(4)} ${(k * (1 - w) / f.s0).toFixed(4)})`); if (op < 1) f.el.setAttribute('opacity', op.toFixed(2));
      if (!f.gone && age > 1.4 && mode === 'play') f.still = true;
    }
    stepGel(dt, sc); stepParts(dt); drawWater(dt); stepPops(dt); drawHud(); drawHand();
    // the rigs' cost (a phone's speed): those out of sight don't animate; in a bath, all but the one being washed and
    // those jumping (the ones soaking at the side, the line, the towel) every other frame (their clocks keep the right
    // time); the one being washed every frame
    frameNo++;
    for (const k in CR) { const c = CR[k], I = c.rig && c.rig._I; if (!I) continue; I.sqHold = mode === 'play' && (c.el.style.visibility === 'hidden' || (c !== sc && !c.hop && (frameNo & 1) === 1)); }
  }

  // ---- fit the window ------------------------------------------------------------------------------------------------------
  function fit() { const w = innerWidth - 22, h = innerHeight - 22, k = Math.min(w / 1170, h / 540); BOX.style.width = 1170 * k + 'px'; BOX.style.height = 540 * k + 'px'; S.style.transform = `scale(${k})`; }
  addEventListener('resize', fit); fit();
  const boot = () => { if (!window.RiveRig || !window.RiveRig.REST) { setTimeout(boot, 30); return; } setTier(tier); home(); requestAnimationFrame(frame); };
  boot();
  window.__bs = {
    begin, home, pick, swapIn, setTier, get cur() { return cur; }, get creatures() { return CR; }, get L() { return L; }, get foam() { return foam; },
    get state() { return { mode, cleaned, rinseNeed, temp, tool, tier, meter: cur ? meterOf(cur) : null, queue: queue.slice(), soak: soak.map(c => c && c.key), job: job(), tip: tip && tip.k, hint: hintTool(), meters: Object.assign({}, METER) }; },
    set: (x, y, d) => { if (d && !down) { touchWrong = false; touchCleaned = false; wrongRub = 0; touchT0 = T; speed = 0; lx = x; ly = y; } px = x; py = y; down = d; over = true; },
    meters: m => { Object.assign(METER, m); saveMeters(); picks = null; }, tips: () => { SEEN = {}; saveSeen(); },
    setTemp: v => { temp = v; }, get oops() { return OOPS; }, get pops() { return POPS.map(p => p.text + "@" + Math.round(p.x) + "," + Math.round(p.y) + " t" + p.t.toFixed(2)); }, get popHtml() { return popG.innerHTML.length; },
  };
})();
