// Drop the Beat: the Dance Room's game (a playable sketch; not in the app). You build a song from mini songs (10 clips,
// 5 related pairs), then press PLAY: the squad dances and the lights come on with the song,
// and the crowd's hype follows the song. Pick who's dancing (their fun meters: the house's `f`, the need no game
// raised yet), BUILD, PLAY, the result (stars from the build and the hype; the fun meters fill). The rules are engine.js's,
// the music music.js's; this file draws, listens and runs the cards.
// The room is the house's own Dance Room at the player's renovation tier (the round room with the curved floor: src/rooms,
// drawn by the house: house-test kitchenbg), every piece facing front; the club (the dimming, the lights, the lasers, the
// floor's glow) is laid over it here, and is OFF until the song starts. The booth is a DJ table seen in perspective with the
// build's timeline slots on it. The dancers and the crowd are photos: each squishy's own rig is drawn once into a sheet of
// stills (the squad: its dance sampled over 15 s; the crowd: its arms-up happy), and the sheet is flipped through on the
// beat while the song plays; before PLAY every one of them is a single still rest frame.
(() => {
  const S = document.getElementById('s'), BOX = document.getElementById('box');
  const NS = 'http://www.w3.org/2000/svg', R = window.DropBeat, M = window.DropMusic;
  const $ = (t, c, p) => { const e = document.createElement(t); if (c) e.className = c; if (p) p.appendChild(e); return e; };
  const clamp = (v, a, b) => Math.max(a, Math.min(b, v)), lerp = (a, b, t) => a + (b - a) * t, ease = t => t * t * (3 - 2 * t);
  const calm = matchMedia('(prefers-reduced-motion: reduce)').matches;
  const f1 = v => v.toFixed(1);
  // the room picture's framing (src/rooms' "view": [x0, y0, w] of the house's 852 x 393 room box): the whole round room,
  // from the house frame's own top (box y -50: the glass dome's ellipse with its peak) to the floor's front edge (y 400)
  // at the DJ table's back edge (the user: "make the room bigger", "the mirror glass is not in its elliptical shape")
  // (kitchenbg's view is in the house frame's px, where the room box sits 50 px down: HouseFrame.BoxTop, the template's
  // top:50px; so its y0 -50 is the box's -100)
  const RV = { x0: -177.8, y0: -100, k: 1170 / 1207.6 };
  const RX = x => (x - RV.x0) * RV.k, RY = y => (y - RV.y0) * RV.k;
  // the round room's floor (RoomModel rs.floor: an ellipse at (426, 400), 600 x 300) on the stage
  const FC = [RX(426), RY(400)], FRX = 600 * RV.k, FRY = 300 * RV.k;
  const floorY = x => FC[1] - FRY * Math.sqrt(Math.max(0, 1 - ((x - FC[0]) / FRX) ** 2));
  const EDGE = `M${f1(RX(-174))} ${f1(RY(400))} A${f1(FRX)} ${f1(FRY)} 0 0 1 ${f1(RX(1026))} ${f1(RY(400))}`;


  // ---- the squad and their fun meters --------------------------------------------------------------------------------------
  // (in the app: the house's "f" need; here a stand-in kept in the browser)
  // the player's squishies: the sketch's roster (tools/build.mjs: the other house games' squad, then more of the house's
  // roster, their drawings in the page) and how many of it they own ("own N" on the first card: the first N)
  const ROSTER = window.DROP_ROSTER || [{ key: 'mittens', name: 'Mittens' }, { key: 'nibbles', name: 'Nibbles' }, { key: 'biscuit', name: 'Biscuit' }, { key: 'duchess', name: 'Duchess' }, { key: 'bao', name: 'Bao' }];
  const NAME = {}; ROSTER.forEach(r => { NAME[r.key] = r.name; });
  const OWN_OPTS = [4, 7, 12, 30, ROSTER.length].filter((n, i, a) => n <= ROSTER.length && a.indexOf(n) === i);
  let owned = 0;
  const ownedKeys = () => ROSTER.slice(0, owned).map(r => r.key);
  const FUN0 = { mittens: 34, nibbles: 71, biscuit: 18, duchess: 52, bao: 26, truffle: 88, quill: 45, ribbit: 60 };
  ROSTER.forEach(r => { if (FUN0[r.key] == null) { let h = 7; for (const ch of r.key) h = (h * 31 + ch.charCodeAt(0)) % 9973; FUN0[r.key] = 15 + h % 76; } });
  const store = (k, v) => { try { localStorage.setItem(k, JSON.stringify(v)); } catch (e) { /* full */ } };
  const load = (k, d) => { try { const v = JSON.parse(localStorage.getItem(k) || 'null'); return v == null ? d : v; } catch (e) { return d; } };
  let FUN = Object.assign({}, FUN0, load('dropbeat.fun', {}));
  const meterCol = m => (m < 30 ? '#e0533d' : m < 60 ? '#f0a020' : '#4cae5c');
  // each dancer's floor ring and footprints (the colour of its pick badge on the WHO'S DANCING card; the user took the
  // mock-up's P1-P6 tags over their heads away, 2026-12-02)
  const PCOL = ['#ff5f7e', '#3fe0ff', '#ffa53d', '#5dff8a', '#d8ff4a', '#b06bff'];
  const SAVE = Object.assign({ squad: null, coins: 0, best: 0 }, load('dropbeat.v2', {}));
  const save = () => store('dropbeat.v2', SAVE);
  owned = clamp(load('dropbeat.own', Math.min(12, ROSTER.length)) | 0, 1, ROSTER.length);
  // the song being built: 8 slots (2 rows of 4, played 1..8), each null or { t: clip } (kept in the browser)
  let slots = R.clean(load('dropbeat.song', null)), PLAN = R.plan(slots);

  // ---- the DJ booth (the owner's sketch, 2026-12-10): about a quarter of the stage high across the bottom in three parts: the LEFT wing
  // (the list of songs: a row of cards you swipe sideways), the MIDDLE (the table's top, a trapezoid whose sides angle out, with 8
  // slots in 2 rows of 4, played 1..8), the RIGHT wing (the song score / hype bar, PLAY and STOP). The slanted joins are at x 250 -> 222
  // (left) and 920 -> 948 (right) from the table's back edge to the bottom of the stage. The booth is 148 stage px high (it was 138 and
  // had 4 slots); slots and song cards are 56 stage px or more tall (about 41 px on a phone held sideways, 852 x 393).
  const BO = { top: 392, wing: 400, xl0: 250, xl1: 222, xr0: 920, xr1: 948 };
  const SL = { x0: 253, w: 154, gap: 16, y: 402, h: 58, rg: 12 }, NSL = R.SLOTS, PER = 4;
  const slotX = i => SL.x0 + (i % PER) * (SL.w + SL.gap), slotY = i => SL.y + Math.floor(i / PER) * (SL.h + SL.rg);
  const PLAYBOX = { x: 958, y: 448, w: 96, h: 74 }, STOPBOX = { x: 1062, y: 448, w: 96, h: 74 };
  const CARDP = 104, LST_W = 212;   // the list's card pitch (a 100 px card and a 4 px gap) and its window
  const pts = a => a.map(p => f1(p[0]) + ' ' + f1(p[1])).join(' ');
  const rr = (x, y, w, h, r) => `M${f1(x + r)} ${f1(y)}H${f1(x + w - r)}Q${f1(x + w)} ${f1(y)} ${f1(x + w)} ${f1(y + r)}V${f1(y + h - r)}Q${f1(x + w)} ${f1(y + h)} ${f1(x + w - r)} ${f1(y + h)}H${f1(x + r)}Q${f1(x)} ${f1(y + h)} ${f1(x)} ${f1(y + h - r)}V${f1(y + r)}Q${f1(x)} ${f1(y)} ${f1(x + r)} ${f1(y)}Z`;
  const neon = (d, c, w) => `<path d="${d}" fill="none" stroke="${c}" stroke-width="${w * 4}" stroke-opacity=".18" stroke-linejoin="round"/><path d="${d}" fill="none" stroke="${c}" stroke-width="${w}" stroke-linejoin="round"/>`;

  // ---- the stage's layers ------------------------------------------------------------------------------------------------------
  // (the owner, 2026-12-10: "zoom in a bit, the window ends and we see outside at the corners")
  const ZOOM = 'scale(1.22)';
  const CAM = $('div', 'layer', S); CAM.style.cssText = 'z-index:1;transition:transform .55s cubic-bezier(.3,.7,.3,1);transform-origin:585px 330px;transform:' + ZOOM;
  const svgEl = (z, parent, blend) => { const d = $('div', 'layer', parent || CAM); d.style.cssText = `position:absolute;left:0;top:0;z-index:${z}` + (blend ? `;mix-blend-mode:${blend}` : ''); d.innerHTML = `<svg xmlns="${NS}" viewBox="0 0 1170 540" width="1170" height="540" style="overflow:visible">`; return d.firstChild; };
  const roomImg = $('img', 'layer', CAM); roomImg.alt = ''; roomImg.style.cssText = 'z-index:0;position:absolute;left:0;top:0;width:1170px;height:540px';
  const floorL = svgEl(0, CAM);                  // the black floor
  const dimL = svgEl(1, CAM, 'multiply');        // the club's dark, by the energy (the glass dome kept light)
  const edgeL = svgEl(2, CAM, 'screen');         // the floor's glowing back edge
  const tileL = svgEl(2, CAM);                   // the dance floor's tiles
  const ballL = svgEl(2, CAM);                   // the disco ball (bigger than the room's own, drawn over it)
  const crowdL = $('div', 'layer', CAM); crowdL.style.cssText = 'z-index:3;position:absolute;left:0;top:0';   // the crowd
  const washL = svgEl(4, CAM, 'screen');         // the lights' pools and beams, over the walls, the floor and the crowd
  const ringL = svgEl(5);                        // the dancers' rings and footprints
  const crl = $('div', 'layer', CAM); crl.style.cssText = 'z-index:6;position:absolute;left:0;top:0';   // the squad
  const spkL = $('div', 'layer', CAM); spkL.style.cssText = 'z-index:4;position:absolute;left:0;top:0';  // the speaker stacks (behind the squad, in front of the crowd)
  const laserL = svgEl(8, CAM, 'screen');        // lasers, the strobe
  const fxL = svgEl(9);                          // sparks, confetti, words
  const g = (p, html, attrs) => { const e = document.createElementNS(NS, 'g'); if (html) e.innerHTML = html; if (attrs) for (const k in attrs) e.setAttribute(k, attrs[k]); p.appendChild(e); return e; };
  // (the round room's wall band's top, RoomModel's "M-174 270 A600 300 0 0 1 1026 270", on the stage: above it, the dome)
  // (the owner, 2026-12-10: "the walls need to be higher": the room picture's wall band is stretched WALL_UP stage px up into the dome)
  const WALL_UP = 40, ARC = `M${f1(RX(-174))} ${f1(RY(270) - WALL_UP)} A${f1(FRX)} ${f1(FRY)} 0 0 1 ${f1(RX(1026))} ${f1(RY(270) - WALL_UP)}`;
  dimL.innerHTML = `<defs><radialGradient id="dbVig" cx="50%" cy="42%" r="70%"><stop offset="55%" stop-color="#fff"/><stop offset="100%" stop-color="#3a2a60"/></radialGradient>
    <clipPath id="dbRoomClip"><path d="${ARC} L1420 600 L-250 600 Z"/></clipPath><clipPath id="dbDomeClip"><path d="${ARC} L1420 -120 L-250 -120 Z"/></clipPath></defs>
    <rect id="dbDim" width="1170" height="540" fill="#2a1450" clip-path="url(#dbRoomClip)"/><rect id="dbDimDome" width="1170" height="540" fill="#2a1450" clip-path="url(#dbDomeClip)"/><rect width="1170" height="540" fill="url(#dbVig)" clip-path="url(#dbRoomClip)"/>`;
  const dimR = dimL.querySelector('#dbDim'), dimDome = dimL.querySelector('#dbDimDome');
  washL.innerHTML = `<defs>${[0, 1, 2, 3, 4].map(i => `<radialGradient id="dbPool${i}"><stop offset="0" stop-color="#fff" stop-opacity=".85"/><stop offset="1" stop-color="#fff" stop-opacity="0"/></radialGradient><linearGradient id="dbBeam${i}" x1="0" y1="0" x2="0" y2="1"><stop offset="0" stop-color="#fff" stop-opacity=".7"/><stop offset=".85" stop-color="#fff" stop-opacity="0"/></linearGradient>`).join('')}</defs>`;
  const GSTOP = [0, 1, 2, 3, 4].map(i => ({ pool: [...washL.querySelectorAll(`#dbPool${i} stop`)], beam: [...washL.querySelectorAll(`#dbBeam${i} stop`)], c: '' }));
  const tint = (i, c) => { const T = GSTOP[i]; if (T.c === c) return; T.c = c; T.pool.concat(T.beam).forEach(st => st.setAttribute('stop-color', c)); };
  const poolG = g(washL), beamG = g(washL), edgeG = g(edgeL);
  edgeG.innerHTML = `<path d="${EDGE}" fill="none" stroke-width="22" stroke-opacity=".22"/><path d="${EDGE}" fill="none" stroke-width="7" stroke-opacity=".55"/><path d="${EDGE}" fill="none" stroke-width="2.4"/>`;
  const POOLS = [0, 1, 2, 3, 4].map(i => g(poolG, `<ellipse rx="150" ry="46" fill="url(#dbPool${i})"/>`));
  const BEAMS = [130, 360, 585, 810, 1040].map((x, i) => ({ x, ph: i * 1.7, el: g(beamG, `<path d="M-14 0L14 0L190 560L-190 560Z" fill="url(#dbBeam${i})"/><circle r="9" fill="#fff" opacity=".55"/>`) }));
  laserL.innerHTML = `<rect id="dbStrobe" width="1170" height="540" fill="#fff" opacity="0"/>`;
  const strobe = laserL.querySelector('#dbStrobe'), laserG = g(laserL);
  const LASERS = []; for (let i = 0; i < 12; i++) LASERS.push({ side: i % 2, k: Math.floor(i / 2), el: g(laserG, `<line x2="1500" stroke-width="8" stroke-opacity=".14" stroke-linecap="round"/><line x2="1500" stroke-width="2.2" stroke-linecap="round"/>`) });
  const sparkG = g(fxL), wordG = g(fxL), bannerG = g(fxL);

  // ---- the floor (the owner, 2026-12-10: "the black floor with a dance floor at the middle of it"): the room picture is the house's
  // black-walled Dance Room (tier 2); its checkered floor is painted over with a black one, and a dance floor of light-up tiles lies in
  // the middle of it, in the floor's perspective, under the V of dancers, with a metal trim. The tiles are dim before PLAY and light up
  // with the song.
  const DF = { rows: [292, 306, 322, 342, 366, 396, 432], cols: 8 }, dfHW = y => 400 + (y - 292) * 0.8;
  const dfPt = (c, r) => { const y = DF.rows[r]; return [585 + dfHW(y) * (2 * c / DF.cols - 1), y]; };
  const NTR = DF.rows.length - 1, TILE_A = '#272150', TILE_B = '#332a66';
  let TILES = [], dfTrim = null;
  (function buildFloor() {
    const x0 = RX(-174) + 3, x1 = RX(1026) - 3, yb = RY(400), arc = `M${f1(x0)} ${f1(yb)} A${f1(FRX - 3)} ${f1(FRY - 3)} 0 0 1 ${f1(x1)} ${f1(yb)}`;
    floorL.innerHTML = `<defs><radialGradient id="dbFl" gradientUnits="userSpaceOnUse" cx="585" cy="420" r="600"><stop offset="0" stop-color="#1e1938"/><stop offset=".5" stop-color="#0e0b1d"/><stop offset="1" stop-color="#040308"/></radialGradient>
      <linearGradient id="dbFg" x1="0" y1="0" x2="0" y2="1"><stop offset="0" stop-color="#fff" stop-opacity=".07"/><stop offset=".5" stop-color="#fff" stop-opacity="0"/></linearGradient></defs>
      <path d="${arc} L${f1(x1)} 560 L${f1(x0)} 560Z" fill="url(#dbFl)"/><path d="${arc} L${f1(x1)} 560 L${f1(x0)} 560Z" fill="url(#dbFg)"/><path d="${arc}" fill="none" stroke="#000" stroke-opacity=".55" stroke-width="3"/>`;
    const hw0 = dfHW(DF.rows[0]), hw1 = dfHW(DF.rows[NTR]), ya = DF.rows[0] - 5, yz = DF.rows[NTR] + 5;
    const out = [[585 - hw0 - 11, ya], [585 + hw0 + 11, ya], [585 + hw1 + 16, yz], [585 - hw1 - 16, yz]];
    const inn = [[585 - hw0 - 3, ya + 7], [585 + hw0 + 3, ya + 7], [585 + hw1 + 5, yz], [585 - hw1 - 5, yz]];
    let h = `<polygon points="${pts(out.map(p => [p[0], p[1] + 4]))}" fill="#000" fill-opacity=".55"/><polygon points="${pts(out)}" fill="#0a0716" stroke="#8a85b4" stroke-width="2.6" stroke-linejoin="round" stroke-opacity=".85"/><polygon id="dbTrim" points="${pts(inn)}" fill="none" stroke="#8c86c0" stroke-width="1.6" stroke-linejoin="round" stroke-opacity=".45"/>`;
    for (let r = 0; r < NTR; r++) for (let c = 0; c < DF.cols; c++) h += `<polygon class="tl" points="${pts([dfPt(c, r), dfPt(c + 1, r), dfPt(c + 1, r + 1), dfPt(c, r + 1)])}" fill="${(r + c) % 2 ? TILE_A : TILE_B}" stroke="#06040d" stroke-width="2" stroke-linejoin="round"/>`;
    tileL.innerHTML = h; TILES = [...tileL.querySelectorAll('.tl')]; dfTrim = tileL.querySelector('#dbTrim');
    TILES.forEach((t, i) => { t._k = ''; t._a = (Math.floor(i / DF.cols) + i) % 2 ? TILE_A : TILE_B; });
  })();
  // before PLAY: every tile dim; in the song: they light in the club's colours, a wave per beat, brighter with the hype
  let tilesLit = false;
  function tilesIdle() {
    if (!tilesLit) return; tilesLit = false;
    TILES.forEach(t => { t._k = ''; t.setAttribute('fill', t._a); t.setAttribute('fill-opacity', '1'); });
    dfTrim.setAttribute('stroke', '#8c86c0'); dfTrim.setAttribute('stroke-opacity', '.45');
  }
  function tilesPlay(beat, cols, lvl, pulse) {
    tilesLit = true; const b = Math.floor(beat);
    TILES.forEach((t, i) => {
      const r = Math.floor(i / DF.cols), c = i % DF.cols, col = cols[(c + r + b) % 3];
      const a = ((c * 2 + r * 3 + b) % 5 === 0 ? 1 : (c + r + b) % 2 ? 0.5 : 0.28) * (0.3 + 0.7 * lvl) + 0.22 * pulse * lvl, op = clamp(0.2 + 0.8 * a, 0.2, 1).toFixed(2), k = col + op;
      if (t._k !== k) { t._k = k; t.setAttribute('fill', col); t.setAttribute('fill-opacity', op); }
    });
    dfTrim.setAttribute('stroke', cols[b % 3]); dfTrim.setAttribute('stroke-opacity', (0.5 + 0.4 * lvl).toFixed(2));
  }

  // ---- the booth: drawn in one SVG (the table, the wings, the slots, the right wing's buttons); the lists, the slots' boxes and the
  // buttons are real elements over it
  const booth = $('div', '', S); booth.id = 'booth'; booth.className = 'away';
  const BT = {}, bks = {}, slotEls = [];
  let wingEl, lstEl, inn, sbarEl, fdL, fdR;
  const WG = { x: 0, v: 0, mode: 'idle', tgt: null, max: 0, wh: 0 };   // the left wing's list: its sideways scroll
  function drawBooth() {
    if (BT.ready) return; BT.ready = true;
    const TR = '#9aa3d5', NEO = '#ff5fd0';
    let s = `<defs><linearGradient id="dbTop" x1="0" y1="0" x2="0" y2="1"><stop offset="0" stop-color="#1d1338"/><stop offset="1" stop-color="#2e2058"/></linearGradient>
      <linearGradient id="dbWing" x1="0" y1="0" x2="0" y2="1"><stop offset="0" stop-color="#2c1f56"/><stop offset="1" stop-color="#150d2e"/></linearGradient></defs>`;
    // the table's top: a trapezoid (its sides angle out toward the player), a slightly arched back edge, the grain running back
    s += `<path d="M${BO.xl0} ${BO.top} Q585 ${BO.top - 7} ${BO.xr0} ${BO.top} L${BO.xr1} 540 L${BO.xl1} 540Z" fill="url(#dbTop)"/>`;
    for (let i = 0; i < 12; i++) { const x = BO.xl0 + 12 + i * 58; s += `<path d="M${x} ${BO.top + 2}L${f1(x + (x - 585) * 0.07)} 540" stroke="#fff" stroke-opacity=".03" stroke-width="2"/>`; }
    s += `<path d="M${BO.xl0} ${BO.top} Q585 ${BO.top - 7} ${BO.xr0} ${BO.top}" fill="none" stroke="${TR}" stroke-opacity=".8" stroke-width="2.4"/>`;
    s += neon(`M${BO.xl1 - 1} 538H${BO.xr1 + 1}`, NEO, 1.6);
    // the wings
    const wl = `M0 ${BO.wing}H${BO.xl0 - 1}L${BO.xl1} 540H0Z`, wr = `M1170 ${BO.wing}H${BO.xr0 + 1}L${BO.xr1} 540H1170Z`;
    s += `<path d="${wl}" fill="url(#dbWing)"/><path d="${wr}" fill="url(#dbWing)"/>`;
    s += `<path d="M0 ${BO.wing}H${BO.xl0 - 1}M1170 ${BO.wing}H${BO.xr0 + 1}" stroke="${TR}" stroke-width="2.4" stroke-opacity=".8"/>`;
    s += neon(`M${BO.xl0 - 1} ${BO.wing}L${BO.xl1} 540`, NEO, 1.8) + neon(`M${BO.xr0 + 1} ${BO.wing}L${BO.xr1} 540`, NEO, 1.8);
    s += `<g id="dbLinks"></g><g id="dbSlots"></g><g id="dbKeys"></g>`;
    booth.innerHTML = `<svg xmlns="${NS}" viewBox="0 0 1170 540">${s}</svg>`;
    BT.slots = booth.querySelector('#dbSlots'); BT.links = booth.querySelector('#dbLinks'); BT.keys = booth.querySelector('#dbKeys');
    buildButtons(); drawSlots(); drawKeys(); drawWing();
  }
  function buildButtons() {
    wingEl = $('div', 'wing', booth);
    wingEl.innerHTML = `<div class="lst"><div class="in"></div></div><i class="sbar"></i><i class="fd l">‹</i><i class="fd r">›</i>`;
    lstEl = wingEl.querySelector('.lst'); inn = wingEl.querySelector('.in'); sbarEl = wingEl.querySelector('.sbar'); fdL = wingEl.querySelector('.fd.l'); fdR = wingEl.querySelector('.fd.r');
    const mk = (b, label, fn) => { const e = $('button', 'bk', booth); e.style.cssText = `left:${b.x}px;top:${b.y}px;width:${b.w}px;height:${b.h}px`; e.setAttribute('aria-label', label); e.onclick = ev => { ev.stopPropagation(); M.on(); fn(); }; return e; };
    bks.play = mk(PLAYBOX, 'Play the song', playPressed); bks.stop = mk(STOPBOX, 'Stop the song', stopPressed);
    for (let i = 0; i < NSL; i++) { const d = $('div', 'ctl', booth); d.style.cssText += `left:${slotX(i)}px;top:${slotY(i)}px;width:${SL.w}px;height:${SL.h}px`; d.dataset.slot = i; d.setAttribute('role', 'button'); d.tabIndex = 0; slotEls.push(d); }
    labelSlots();
  }
  function labelSlots() {
    slotEls.forEach((d, i) => { const s = slots[i]; d.setAttribute('aria-label', 'Slot ' + (i + 1) + (s ? ', song ' + R.TRACKS[s.t].id : ', empty')); d.style.pointerEvents = mode === 'build' ? '' : 'none'; });
  }
  // ---- the left wing: the 10 songs, a row of cards (pairs colour-coded, side by side) you swipe; in the song, the one playing
  function drawWing() {
    if (!wingEl) return;
    const play = mode === 'play';
    wingEl.classList.toggle('play', play);
    inn.innerHTML = play ? '<div class="np"><b></b><em></em><small>NOW PLAYING</small></div>'
      : R.TRACKS.map((T, i) => `<div class="it" role="button" tabindex="0" data-clip="${i}" style="--c:${T.color};left:${i * CARDP + 4}px" aria-label="Song ${T.id}: ${T.name}, ${T.part}"><b>${T.id}</b><em>${T.name}</em><small>${T.part}</small></div>`).join('');
    WG.max = play ? 0 : Math.max(0, R.TRACKS.length * CARDP + 4 - LST_W); WG.x = clamp(play ? 0 : WG.x, 0, WG.max); WG.mode = 'idle'; WG.tgt = null;
    applyScroll(); markPreview();
  }
  function applyScroll() {
    inn.style.transform = `translateX(${f1(-WG.x)}px)`;
    const tw = WG.max ? (LST_W - 12) * LST_W / (LST_W + WG.max) : 0; sbarEl.style.display = WG.max ? '' : 'none';
    if (WG.max) { sbarEl.style.width = tw + 'px'; sbarEl.style.transform = `translateX(${f1(clamp(WG.x / WG.max, 0, 1) * (LST_W - 12 - tw))}px)`; }
    fdL.style.opacity = WG.max && WG.x > 3 ? 1 : 0; fdR.style.opacity = WG.max && WG.x < WG.max - 3 ? 1 : 0;
  }
  // (momentum, then it settles on a card; over the ends it springs back)
  function stepScroll(dt) {
    if (WG.mode === 'idle' || WG.mode === 'hold') return;
    if (WG.mode === 'fling') {
      WG.x += WG.v * dt; WG.v *= Math.exp(-3.4 * dt);
      if (WG.x < 0 || WG.x > WG.max) WG.v *= Math.exp(-16 * dt);
      if (Math.abs(WG.v) < 45) WG.mode = 'snap';
    } else {
      const t = WG.tgt != null ? WG.tgt : clamp(Math.round(WG.x / CARDP) * CARDP, 0, WG.max), d = t - WG.x;
      WG.x += d * Math.min(1, dt * 12);
      if (Math.abs(d) < 0.4) { WG.x = t; WG.mode = 'idle'; WG.tgt = null; }
    }
    applyScroll();
  }
  // the slots (the build; in the song the same, with the playing one's progress)
  let HI = null;   // what a drag is over: { slot, spot, bad }
  function drawSlots() {
    if (!BT.slots) return;
    labelSlots(); let h = '', lk = '';
    const play = mode === 'play';
    slots.forEach((s, i) => {
      const x = slotX(i), y = slotY(i), w = SL.w, hh = SL.h, hi = !play && HI && HI.slot === i, c = s ? R.TRACKS[s.t].color : '#6f6496';
      if (!s) { h += `<path d="${rr(x, y, w, hh, 12)}" fill="#05030c" fill-opacity="${hi ? 0.9 : 0.55}" stroke="${hi ? '#fff' : '#6f6496'}" stroke-width="${hi ? 3.4 : 2}" stroke-dasharray="${hi ? '' : '7 6'}"/><text x="${f1(x + w / 2)}" y="${f1(y + 33)}" text-anchor="middle" font-family="Fr" font-size="28" fill="#6f6496">${i + 1}</text><text x="${f1(x + w / 2)}" y="${f1(y + 49)}" text-anchor="middle" font-family="Nu" font-weight="800" font-size="10.5" fill="#6f6496">drop a song here</text>`; return; }
      const T = R.TRACKS[s.t];
      h += `<path d="${rr(x, y + 3, w, hh, 12)}" fill="#05030c"/><path d="${rr(x, y, w, hh, 12)}" fill="${c}" fill-opacity="${hi ? 0.45 : 0.24}" stroke="${hi ? '#fff' : c}" stroke-width="${hi ? 4 : 2.6}"/>` +
        `<text x="${f1(x + 10)}" y="${f1(y + 36)}" font-family="Fr" font-size="28" fill="#fff" letter-spacing="1">${T.id}</text><text x="${f1(x + 50)}" y="${f1(y + 25)}" font-family="Nu" font-weight="800" font-size="10" fill="${c}">${T.name}</text>` +
        `<text x="${f1(x + 50)}" y="${f1(y + 40)}" font-family="Nu" font-weight="800" font-size="10.5" fill="#fff" fill-opacity=".65">${T.part} · ${i + 1}</text>`;
      if (play) h += `<rect class="sp" data-i="${i}" x="${x + 6}" y="${y + hh - 9}" width="0" height="4" rx="2" fill="#fff"/>`;
    });
    // the links between songs that play one after the other: a glowing bar where a pair joins smoothly (A then B); a red zigzag where
    // unrelated ones clash. The bar runs above the slot (in the gap between the rows for the bottom row, and for 4 -> 5 from the
    // top row's bottom down into it).
    PLAN.clips.forEach((cl, j) => {
      const n = PLAN.clips[j + 1]; if (!n || n.join === 'same') return;
      const a = slotX(cl.slot) + SL.w / 2, b = slotX(n.slot) + SL.w / 2, rb = Math.floor(n.slot / PER), ra = Math.floor(cl.slot / PER), y = slotY(n.slot) - 6;
      const d = ra === rb ? `M${f1(a)} ${y}H${f1(b)}` : `M${f1(a)} ${slotY(cl.slot) + SL.h}V${y}H${f1(b)}`;
      if (n.join === 'joined') lk += `<path d="${d}" stroke="${cl.T.color}" stroke-width="14" stroke-opacity=".28" stroke-linecap="round" stroke-linejoin="round" fill="none"/><path d="${d}" stroke="#fff" stroke-width="5" stroke-linecap="round" stroke-linejoin="round" fill="none"/><path d="${d}" stroke="${cl.T.color}" stroke-width="2.4" stroke-linecap="round" stroke-linejoin="round" fill="none"/>`;
      else { const m = (a + b) / 2; lk += `<path d="M${f1(m - 9)} ${y - 4}l4.5 8 4.5-8 4.5 8 4.5-8" stroke="#ff5f5f" stroke-width="3" fill="none" stroke-linecap="round" stroke-linejoin="round"/>`; }
    });
    BT.slots.innerHTML = h; BT.links.innerHTML = lk; BT.sp = [...BT.slots.querySelectorAll('.sp')];
  }
  // the right wing: the score (the hype in the song), PLAY and STOP
  function drawKeys() {
    if (!BT.keys) return;
    const n = PLAN.clips.length, playing = mode === 'play', canPlay = mode === 'build' && n > 0;
    const btn = (b, col, on, inner) => `<path d="${rr(b.x, b.y + 5, b.w, b.h, 16)}" fill="#05030c"/><path d="${rr(b.x, b.y, b.w, b.h, 16)}" fill="${col}" fill-opacity="${on ? 0.26 : 0.07}" stroke="${on ? col : '#5b5280'}" stroke-width="3"/>${inner}`;
    const P = PLAYBOX, S2 = STOPBOX, pc = canPlay ? '#5dff8a' : playing ? '#ff5fd0' : '#6f6496', sc = playing ? '#ff6a6a' : '#6f6496';
    const tx = (b, y, t, sz, col) => `<text x="${f1(b.x + b.w / 2)}" y="${f1(b.y + y)}" text-anchor="middle" font-family="Fr" font-size="${sz}" fill="${col}" letter-spacing="1.2">${t}</text>`;
    BT.keys.innerHTML = `<text id="dbLab" x="962" y="436" font-family="Fr" font-size="12" fill="#ffb8ec" letter-spacing="1">${playing ? 'HYPE' : 'SCORE'}</text><rect x="1018" y="427" width="104" height="11" rx="5.5" fill="#05030c"/><rect id="dbBar" x="1018" y="427" width="0" height="11" rx="5.5" fill="#ff9fe4"/><text id="dbBarN" x="1160" y="437" text-anchor="end" font-family="Fr" font-size="14" fill="#fff"></text>` +
      btn(P, pc, canPlay || playing, `<path d="M${f1(P.x + 36)} ${f1(P.y + 12)}L${f1(P.x + 62)} ${f1(P.y + 28)}L${f1(P.x + 36)} ${f1(P.y + 44)}Z" fill="${pc}"/>` + tx(P, 66, playing ? 'PLAYING' : 'PLAY', playing ? 15 : 20, playing || canPlay ? '#fff' : '#9b8fc8')) +
      btn(S2, sc, playing, `<rect x="${f1(S2.x + 34)}" y="${f1(S2.y + 13)}" width="28" height="28" rx="5" fill="${sc}"/>` + tx(S2, 66, 'STOP', 20, playing ? '#fff' : '#9b8fc8'));
    bks.play.disabled = !canPlay; bks.stop.disabled = !playing;
    BT.bar = BT.keys.querySelector('#dbBar'); BT.barN = BT.keys.querySelector('#dbBarN'); BT.bw = BT.bc = '';
  }
  function setBar(f, txt, col) {
    if (!BT.bar) return; const w = f1(104 * clamp(f, 0, 1));
    if (BT.bw !== w) { BT.bw = w; BT.bar.setAttribute('width', w); } if (BT.bc !== col) { BT.bc = col; BT.bar.setAttribute('fill', col); } if (BT.barN.textContent !== txt) BT.barN.textContent = txt;
  }

  // ---- the squishies: still photos ---------------------------------------------------------------------------------------------
  // Each squishy is drawn once from its own rig into a sheet of cells in a row: cell 0 its rest pose (the only one shown until
  // the song starts), then the frames the song flips through, in order. A dancer's: 10 moments of its own `dance`, evenly spaced
  // over 15 s. A crowd member's: 6 moments of its arms-up `happy`, taken from its first 5 s. No tweening: one cell at a time.
  const CELL = 130;   // (a cell is 130 rig units square: the rig's box with a margin, viewBox -15 -20 130 130)
  // (the owner, 2026-12-10: "show each second of the dance, less time between frames"): the squad's whole dance loop (~10 s),
  // a still every 1/20 s, played at the dance's own speed (20 a second) off the song's clock
  const DANCE_FPS = 20, DANCE_MS = 10000, DANCE_N = DANCE_MS / 1000 * DANCE_FPS, DFR = 150;
  // (the crowd: hands up in the air, waving a little between 128 and 158 degrees, small steps; a happy face; nothing else moves)
  const CHEER_A = [128, 133, 138, 143, 148, 153, 158, 153, 148, 143, 138, 133], CHEER_N = CHEER_A.length, CFR = 160;
  const COLS = 20, rowsOf = n => Math.ceil(n / COLS);   // (a sheet is a grid of cells, COLS a row)
  const CELLS = { dance: DANCE_N + 1, cheer: CHEER_N + 1 };
  const px = v => (v).toFixed(1) + 'px';
  // a standing photo: x, y its feet on the floor, s its size (a rig's 100 units), key its squishy, kind the sheet it flips through
  function photo(host, key, x, y, s, kind) {
    const el = $('div', 'cw', host); return { key, el, x, y, s, kind, sheet: '', foot: 0, cur: -1, fi: -1, n: -2, tf: '', rest: false };
  }
  // dress it as far as its stills are drawn: the sheet if it has one, else its rest still
  function dress(c) {
    const st = STILL[c.key]; if (!st || !st.rest) return false;
    const url = st[c.kind];
    if (url && c.sheet !== url) { c.sheet = url; c.el.style.backgroundImage = `url("${url}")`; c.el.style.backgroundSize = `${CELL * Math.min(COLS, CELLS[c.kind])}px ${CELL * rowsOf(CELLS[c.kind])}px`; c.cur = -1; c.tf = ''; }
    else if (!url && !c.sheet && !c.rest) { c.rest = true; c.el.style.backgroundImage = `url("${st.rest}")`; c.el.style.backgroundSize = `${CELL}px ${CELL}px`; c.el.style.backgroundPosition = '0 0'; }
    if (c.foot !== st.foot) { c.foot = st.foot || 113 / 130; c.el.style.transformOrigin = `65px ${px(c.foot * CELL)}`; c.tf = ''; }
    return true;
  }
  const cell = (c, i) => { if (c.sheet && i !== c.cur) { c.cur = i; c.el.style.backgroundPosition = `${-(i % COLS) * CELL}px ${-Math.floor(i / COLS) * CELL}px`; } };
  // standing on its feet, scaled about them (b: a little extra for the beat's bounce)
  function stand(c, b) {
    const k = c.s / 100 * (b || 1), t = `translate(${px(c.x - 65)},${px(c.y - c.foot * CELL)}) scale(${k.toFixed(4)})`;
    if (t !== c.tf) { c.tf = t; c.el.style.transform = t; }
  }
  // nobody moves: every one back on its rest frame
  function stillAll() { for (const c of DANCERS.concat(CROWD)) { c.fi = -1; c.n = -2; cell(c, 0); stand(c, 1); if (c.fp) c.fp.innerHTML = ''; } }

  // the dancers on the floor: a V (the user, 2026-12-02: "ordered in a triangle shape ... the 2 legs of the triangle, not
  // the hypotenuse"): its point at the front by the table, its sides going back-left and back-right, nobody across the
  // back. An odd count has one at the point, an even count two side by side there. Further back is higher on the screen
  // and smaller (the floor's perspective). The first picked is the front one (or the front left), then left, right...
  const VP = { x: 585, y: 396, dx: 150, dy: 30, s: 120 };   // (s: 15% smaller twice, the owner 2026-12-10)
  const persp = y => clamp(0.3 + 0.7 * (y - RY(100)) / (VP.y - RY(100)), 0.25, 1.05);   // the size at a floor y (1 at the point)
  function vSlots(n) {
    const ks = [];
    if (n % 2) { ks.push(0); for (let k = 1; k <= (n - 1) / 2; k++) ks.push(-k, k); }
    else for (let k = 0.5; k < n / 2; k += 1) ks.push(-k, k);
    return ks.map(k => { const y = VP.y - Math.abs(k) * VP.dy; return { x: VP.x + k * VP.dx, y, s: VP.s * persp(y) }; });
  }
  // the V's front line at x (the crowd stays behind it)
  let vReach = 0;
  const vLineY = x => { const d = Math.abs(x - VP.x); return d <= vReach + 70 ? VP.y - d / VP.dx * VP.dy : VP.y; };
  let DANCERS = [];
  function lineUp(keys) {
    for (const c of DANCERS) c.el.remove();
    const sl = vSlots(keys.length); vReach = sl.reduce((a, p) => Math.max(a, Math.abs(p.x - VP.x)), 0);
    DANCERS = keys.map((k, i) => { wantStill(k, 'dance'); const c = photo(crl, k, sl[i].x, sl[i].y, sl[i].s, 'dance'); c.slot = i; return c; });
    // (the back ones behind the front ones)
    DANCERS.slice().sort((a, b) => a.y - b.y).forEach(c => crl.appendChild(c.el));
    // the rings
    ringL.innerHTML = `<defs>${PCOL.map((c, i) => `<radialGradient id="dbRg${i}"><stop offset=".55" stop-color="${c}" stop-opacity="0"/><stop offset=".9" stop-color="${c}" stop-opacity=".55"/><stop offset="1" stop-color="${c}" stop-opacity="0"/></radialGradient>`).join('')}</defs>` +
      DANCERS.map((c, i) => `<g data-i="${i}" transform="translate(${f1(c.x)} ${f1(c.y + 2)})" opacity=".5"><ellipse rx="${f1(c.s * 0.46)}" ry="${f1(c.s * 0.13)}" fill="url(#dbRg${i})"/><ellipse class="rg" rx="${f1(c.s * 0.38)}" ry="${f1(c.s * 0.1)}" fill="none" stroke="${PCOL[i]}" stroke-width="3"/><g class="fp"></g></g>`).join('');
    DANCERS.forEach((c, i) => { c.ring = ringL.children[i + 1]; c.rg = c.ring.querySelector('.rg'); c.fp = c.ring.querySelector('.fp'); });
    setCrowd();
  }

  // ---- the crowd: the player's other squishies (the user, 2026-12-02: owned and not dancing, at most 20, picked at random
  // when there are more). They stand on the floor behind the V in rows of one depth each (a row is level on the screen: the
  // floor's lines of equal depth are), the front row filled first, packed so a row hides the legs of the one behind; each with
  // a soft contact shadow. They don't dance: before PLAY each is one still rest frame; once the song plays they throw their hands
  // in the air, a frame of their arms-up sheet on every beat, in order (each starting at its own frame).
  const CROWD_MAX = 20, CROWD_X = [270, 900];   // (between the speaker stacks)
  const ROW_GAP = 15, ROW_LIGHT = [0.66, 0.73, 0.8];   // (by row, from the back wall forward)
  let CROWD = [], crowdShadow = null;
  function setCrowd() {
    crowdL.innerHTML = `<svg xmlns="${NS}" viewBox="0 0 1170 540" width="1170" height="540" style="position:absolute;left:0;top:0;overflow:visible"><defs><radialGradient id="dbCs"><stop offset="0" stop-color="#05020c" stop-opacity=".72"/><stop offset=".45" stop-color="#05020c" stop-opacity=".42"/><stop offset="1" stop-color="#05020c" stop-opacity="0"/></radialGradient></defs><g></g></svg>`;
    crowdShadow = crowdL.firstChild.lastChild;
    const dancing = new Set(DANCERS.map(c => c.key)), others = ownedKeys().filter(k => !dancing.has(k));
    for (let i = others.length - 1; i > 0; i--) { const j = Math.floor(Math.random() * (i + 1)); [others[i], others[j]] = [others[j], others[i]]; }
    const keys = others.slice(0, CROWD_MAX);
    // the rows: on the floor tiles at the back of the floor (the user: "they need to be on the floor"), following its
    // curved back edge 30 px in front of it and more (the tiles show behind their feet), the back row filled first, the
    // next ones ROW_GAP further forward; never nearer than 70 px behind the V's back-most dancers; a row only reaches as
    // far to the sides as the floor is that deep
    const back = DANCERS.length ? Math.min(...DANCERS.map(c => c.y)) : VP.y, yMax = back - 70, spots = [];
    let left = keys.length;
    for (let r = 0; left > 0 && r < 3; r++) {
      const d = 34 + r * ROW_GAP, yAt = x => Math.min(floorY(x) + d, yMax), sAt = x => Math.max(54, VP.s * persp(yAt(x)));
      let x0 = 585, x1 = 585; while (x0 > CROWD_X[0] && floorY(x0 - 4) + 34 <= yMax) x0 -= 4; while (x1 < CROWD_X[1] && floorY(x1 + 4) + 34 <= yMax) x1 += 4;
      const room = x1 - x0, s0 = sAt(585), cap = Math.max(1, Math.floor(room / (0.62 * s0)) + 1), m = r === 2 ? left : Math.min(left, cap);
      const step = m > 1 ? clamp(room / (m - 1), 0.62 * s0, 0.95 * s0) : 0, w = step * (m - 1), off = r % 2 ? step / 2 : 0;
      for (let i = 0; i < m; i++) { const x = clamp(585 - w / 2 + i * step + off * (m < cap ? 0.5 : 0) + (Math.random() - 0.5) * 8, x0, x1), y = Math.min(yMax, yAt(x) + (Math.random() - 0.5) * 3); spots.push({ x, y, s: sAt(x), r }); }
      left -= m;
    }
    CROWD = keys.map((k, i) => {
      const p = spots[i], c = photo(crowdL, k, p.x, p.y, p.s, 'cheer'), sh = document.createElementNS(NS, 'ellipse');
      sh.setAttribute('rx', f1(p.s * 0.37)); sh.setAttribute('ry', f1(p.s * 0.09)); sh.setAttribute('fill', 'url(#dbCs)'); crowdShadow.appendChild(sh); sh.setAttribute('transform', `translate(${f1(p.x)} ${f1(p.y + 1)})`);
      // (lit as the scene: their own colours, a little darker each row back; the stage lights wash over them from above)
      c.el.style.filter = ROW_LIGHT[p.r] < 1 ? `brightness(${ROW_LIGHT[p.r]})` : '';
      wantStill(k, 'cheer');
      return Object.assign(c, { row: p.r, sh, off: Math.floor(Math.random() * CHEER_N) });
    });
    CROWD.slice().sort((a, b) => a.y - b.y).forEach(c => crowdL.appendChild(c.el));
  }


  // ---- the stills: each squishy drawn from its own rig, off-screen (the pick card's portraits, the dancers' and the crowd's sheets) ---
  // The rig is posed at exact moments (`_pose(state, ms)`) and each pose is drawn at once: nothing is played in real time, so a
  // sheet of 11 or 7 cells takes a fraction of a second.
  const STILL = {}, stillQ = [];
  let stillWorkers = 0;
  function wantStill(key, kind) {
    const s = STILL[key] || (STILL[key] = {});
    if (s.rest && (kind === 'rest' || s[kind])) return;
    const q = stillQ.find(j => j.key === key);
    if (q) { q.kinds.add(kind); if (kind !== 'rest') { stillQ.splice(stillQ.indexOf(q), 1); stillQ.unshift(q); } return; }
    if (s.busy) { (s.again = s.again || new Set()).add(kind); return; }
    const job = { key, kinds: new Set([kind]) }; if (kind === 'rest') stillQ.push(job); else stillQ.unshift(job);
    // (up to three at once; each takes its job before its first wait)
    for (let i = 0; i < 3 && stillWorkers < 3 && stillQ.length; i++) { stillWorkers++; studio(); }
  }
  const frames = n => new Promise(r => { const f = () => (--n <= 0 ? r() : requestAnimationFrame(f)); requestAnimationFrame(f); });
  // the rig as drawn now, into a canvas (size px; its 0-100 box with a margin: viewBox -15 -20 130 130). The drawing is read at
  // once (before the first wait), so a pose is not changed under it.
  async function snap(svg, size) {
    const c = svg.cloneNode(true); c.querySelectorAll('ellipse[fill="#6a1b9a"]').forEach(e => e.remove());
    c.setAttribute('viewBox', '-15 -20 130 130'); c.setAttribute('width', size); c.setAttribute('height', size); c.setAttribute('xmlns', NS);
    const img = new Image(); img.src = 'data:image/svg+xml;charset=utf-8,' + encodeURIComponent(new XMLSerializer().serializeToString(c)); await img.decode();
    const cv = document.createElement('canvas'); cv.width = cv.height = size; cv.getContext('2d').drawImage(img, 0, 0, size, size);
    return cv;
  }
  // where its feet are (0-1 down the picture): the lowest row with paint near the middle
  function footOf(cv) {
    const n = cv.width, d = cv.getContext('2d').getImageData(Math.round(n * 0.25), 0, Math.round(n * 0.5), n).data, w = Math.round(n * 0.5);
    for (let y = n - 1; y > 0; y--) for (let x = 0; x < w; x += 2) if (d[(y * w + x) * 4 + 3] > 110) return (y + 1) / n;
    return 113 / 130;
  }
  const toURL = cv => new Promise(r => { try { cv.toBlob(b => r(b ? URL.createObjectURL(b) : cv.toDataURL()), 'image/png'); } catch (e) { r(cv.toDataURL()); } });
  // a sheet: cell 0 the rest pose, then one cell per [state, ms] pose
  async function sheet(rig, svg, poses, size, ext) {
    const n = poses.length + 1, cv = document.createElement('canvas'); cv.width = size * Math.min(COLS, n); cv.height = size * rowsOf(n); const x = cv.getContext('2d');
    try { rig.ext({ smile: 0.3 }); rig._pose('idle', 0); } catch (e) { /* none */ }
    x.drawImage(await snap(svg, size), 0, 0);
    try { rig.ext(ext); } catch (e) { /* none */ }
    for (let i = 0; i < poses.length; i++) { try { rig._pose(poses[i][0], poses[i][1]); } catch (e) { /* none */ } x.drawImage(await snap(svg, size), ((i + 1) % COLS) * size, Math.floor((i + 1) / COLS) * size); }
    return toURL(cv);
  }
  // the crowd's sheet: cell 0 the rest pose, then the arms at each height of `arms` and nothing else (the rig held on its rest pose
  // at t = 0 with the arms' angle added: the body, the head and the feet are the same pixels in every cell; the gaze and the blink held)
  async function armSheet(rig, svg, arms, size) {
    const n = arms.length + 1, cv = document.createElement('canvas'); cv.width = size * Math.min(COLS, n); cv.height = size * rowsOf(n); const x = cv.getContext('2d'), I = rig._I;
    const hold = () => { try { I.ptr = { x: 0, y: 0 }; I.blinkAt = 1e15; I.blinkT = -1e9; I.dbl = false; } catch (e) { /* none */ } };
    hold(); try { rig.ext({ smile: 0.3 }); for (let i = 0; i < 30; i++) rig._pose('idle', 0); } catch (e) { /* none */ }
    x.drawImage(await snap(svg, size), 0, 0);
    for (let i = 0; i < arms.length; i++) { hold(); try { rig.ext({ smile: 1, hap: 1, armL: arms[i], armR: arms[i] }); rig._pose('idle', 0); } catch (e) { /* none */ } x.drawImage(await snap(svg, size), ((i + 1) % COLS) * size, Math.floor((i + 1) / COLS) * size); }
    return toURL(cv);
  }
  async function studio() {
    while (stillQ.length) {
      const job = stillQ.shift(), s = STILL[job.key]; s.busy = true;
      const host = $('div', '', document.body); host.style.cssText = 'position:fixed;left:-300px;top:0;width:100px;height:100px;pointer-events:none';
      try {
        const rig = window.RiveRig.mount(host, job.key, { fidgets: false, look: 3 });
        let svg = null; for (let i = 0; i < 90 && !(svg = host.querySelector('svg')); i++) await frames(1);
        if (svg) {
          await frames(3);
          if (!s.rest) { const cv = await snap(svg, 156); s.foot = footOf(cv); s.rest = cv.toDataURL('image/png'); }
          if (job.kinds.has('dance') && !s.dance) s.dance = await sheet(rig, svg, Array.from({ length: DANCE_N }, (_, i) => ['dance', i * DANCE_MS / DANCE_N]), DFR, { smile: 0.45 });
          if (job.kinds.has('cheer') && !s.cheer) s.cheer = await armSheet(rig, svg, CHEER_A, CFR);
        }
        try { rig.destroy(); } catch (e) { /* none */ }
      } catch (e) { console.warn('still', job.key, e); }
      host.remove(); s.busy = false;
      if (s.again) { stillQ.unshift({ key: job.key, kinds: s.again }); s.again = null; }
      stillDone();
    }
    stillWorkers--;
  }
  // (the pick card shows the portraits as they come)
  let stillRedraw = 0;
  function stillDone() { if (mode === 'pick' && !stillRedraw) stillRedraw = setTimeout(() => { stillRedraw = 0; if (mode === 'pick') drawPick(); }, 250); }

  // ---- the game ------------------------------------------------------------------------------------------------------------------
  let mode = 'pick', tier = 3, picks = null, rulesFrom = 'pick';
  let HY = null, BLD = null, t0 = 0, gt = 0, clock = null, endAt = 0, over = false, before = {}, clipI = -1, beatN = -9, previewing = -1, wordX = 0;
  tier = clamp(load('dropbeat.tier', 3) | 0, 1, 5);
  // the disco ball (the owner, 2026-12-10: "make the disco ball bigger"): the room picture's own is ~11 px across at (585, 57);
  // this one hangs on its rod from the dome, 2.5x the size. Still before PLAY; in the song its mirror tiles turn and glint.
  const BALL = { x: 585, y: 86, r: 28, t: 9 };
  let ballRow = null, ballGl = [];
  (() => {
    const { x, y, r, t } = BALL, cols = Math.ceil(4 * r / t) + 2, rows = Math.ceil(2 * r / t);
    let tiles = '';
    for (let j = 0; j < rows; j++) for (let i = 0; i < cols; i++) {
      const v = 0.35 + 0.65 * ((i * 7 + j * 13) % 11) / 10, c = Math.round(120 + 120 * v);
      tiles += `<rect x="${f1(x - r - t + i * t)}" y="${f1(y - r + j * t)}" width="${t - 1}" height="${t - 1}" fill="rgb(${c},${c},${Math.min(255, c + 25)})"/>`;
    }
    const gl = [[-0.45, -0.5], [0.3, -0.15], [-0.1, 0.4], [0.55, 0.35]];
    ballL.innerHTML = `<defs><clipPath id="dbBallC"><circle cx="${x}" cy="${y}" r="${r}"/></clipPath>
      <radialGradient id="dbBallS" cx=".38" cy=".32" r=".75"><stop offset="0" stop-color="#fff" stop-opacity=".15"/><stop offset=".6" stop-color="#000" stop-opacity=".1"/><stop offset="1" stop-color="#000" stop-opacity=".65"/></radialGradient>
      <radialGradient id="dbBallG"><stop offset="0" stop-color="#fff"/><stop offset=".25" stop-color="#fff" stop-opacity=".8"/><stop offset="1" stop-color="#fff" stop-opacity="0"/></radialGradient></defs>
      <rect x="${x - 1.5}" y="-20" width="3" height="${y - r + 22}" fill="#8a8794"/><rect x="${x - 4}" y="${y - r - 5}" width="8" height="6" rx="1.5" fill="#55525e"/>
      <circle cx="${x}" cy="${y}" r="${r + 0.8}" fill="#3a3844"/>
      <g clip-path="url(#dbBallC)"><g class="row">${tiles}</g></g>
      <circle cx="${x}" cy="${y}" r="${r}" fill="url(#dbBallS)"/>
      ${gl.map(([u, v]) => `<g class="gl" opacity="0" transform="translate(${f1(x + u * r)} ${f1(y + v * r)})"><circle r="9" fill="url(#dbBallG)"/><path d="M-11 0H11M0 -11V11" stroke="#fff" stroke-width="1.3" stroke-linecap="round"/></g>`).join('')}`;
    ballRow = ballL.querySelector('.row'); ballGl = [...ballL.querySelectorAll('.gl')];
  })();
  function ballSpin(on, T, pulse, lvl) {
    if (!on) { ballRow.setAttribute('transform', ''); ballGl.forEach(g => g.setAttribute('opacity', '0')); return; }
    ballRow.setAttribute('transform', `translate(${f1((T * 14) % BALL.t)} 0)`);
    ballGl.forEach((g, i) => g.setAttribute('opacity', Math.max(0, Math.sin(T * 3.1 + i * 1.7) * (0.5 + 0.5 * lvl) + 0.35 * pulse).toFixed(2)));
  }
  // the speaker stacks, redrawn in the room's own rendered look (the owner, 2026-12-10: "they don't look like part of the picture"):
  // black wood cabinets, soft gradients, the light from above and the middle of the room (the top faces lightest, the side faces away
  // from the floor darkest), a soft contact shadow, woofers with glowing rims. Each stack is turned 30 degrees toward the floor (the
  // front face and one side face show; the two mirrored). In the song the stage lights wash them in the club's colours.
  // (the owner, 2026-12-10: "they look like they're floating, not on the floor; put them behind the characters, closer to the
  // crowd"): at the back of the floor on either side of the crowd, feet on the floor, sized by the floor's perspective
  const SPK = { h: 215, x: [190, 980], d: 16 };   // (on the black floor behind the LED floor's corners)
  let speakers = [];
  function speakerSVG(sd) {
    const FM = yt => `matrix(.87 -.1087 0 1 50 ${yt})`, SM = yt => `matrix(-.5 -.0909 0 1 50 ${yt})`;
    const grain = (w, hc) => [0.18, 0.37, 0.52, 0.71, 0.88].map((u, i) => `<path d="M0 ${f1(hc * u)}Q${w / 2} ${f1(hc * u + (i % 2 ? 3 : -3))} ${w} ${f1(hc * u - 1)}" fill="none" stroke="#fff" stroke-opacity=".035" stroke-width="1.2"/>`).join('');
    const drv = (cx, cy, r) => `<circle cx="${cx}" cy="${cy + 1.5}" r="${r + 3}" fill="#000" fill-opacity=".5"/><circle cx="${cx}" cy="${cy}" r="${r + 2}" fill="#0a090c" stroke="#2c2931" stroke-width="2.4"/>` +
      `<circle class="halo" cx="${cx}" cy="${cy}" r="${r}" fill="none" stroke="#ff3fb0" stroke-width="6" stroke-opacity=".08" style="filter:blur(2px)"/><circle class="rim" cx="${cx}" cy="${cy}" r="${r - 0.5}" fill="none" stroke="#ff3fb0" stroke-width="2" stroke-opacity=".25"/>` +
      `<g class="cone" style="transform-box:fill-box;transform-origin:center"><circle cx="${cx}" cy="${cy}" r="${r - 4}" fill="url(#cn${sd})"/><circle cx="${cx}" cy="${cy}" r="${f1(r * 0.7)}" fill="none" stroke="#000" stroke-opacity=".4" stroke-width="1.6"/><circle cx="${cx}" cy="${cy}" r="${f1(r * 0.48)}" fill="none" stroke="#fff" stroke-opacity=".05" stroke-width="1.4"/>` +
      `<circle cx="${cx}" cy="${cy}" r="${f1(r * 0.27)}" fill="url(#dc${sd})"/></g><ellipse cx="${f1(cx - r * 0.3)}" cy="${f1(cy - r * 0.42)}" rx="${f1(r * 0.42)}" ry="${f1(r * 0.17)}" fill="#fff" fill-opacity=".07" transform="rotate(-30 ${f1(cx - r * 0.3)} ${f1(cy - r * 0.42)})"/>`;
    const caps = (w, hc) => [[0, 0], [w - 7, 0], [0, hc - 7], [w - 7, hc - 7]].map(p => `<rect x="${p[0]}" y="${p[1]}" width="7" height="7" rx="1.5" fill="#46434c" fill-opacity=".7"/>`).join('');
    const front = (yt, hc, sub) => `<g transform="${FM(yt)}"><rect width="92" height="${hc}" rx="3" fill="url(#wf${sd})"/>${grain(92, hc)}<rect x="3" y="3" width="86" height="${hc - 6}" rx="3" fill="none" stroke="#fff" stroke-opacity=".07"/>` +
      (sub ? drv(46, hc / 2 - 2, 35) : `<rect x="27" y="6" width="38" height="17" rx="4" fill="#0b0a0d" stroke="#2b2830" stroke-width="1.6"/><ellipse cx="46" cy="14.5" rx="13" ry="6" fill="#050406"/><ellipse class="rim" cx="46" cy="14.5" rx="13" ry="6" fill="none" stroke="#ff3fb0" stroke-width="1.4" stroke-opacity=".25"/>` + drv(46, 58, 26)) +
      `<rect x="34" y="${hc - 9}" width="24" height="3.6" rx="1.8" fill="#8a8794" fill-opacity=".32"/>${caps(92, hc)}<rect class="lite" width="92" height="${hc}" rx="3" fill="#f0f" fill-opacity="0" style="mix-blend-mode:screen"/></g>`;
    const side = (yt, hc) => `<g transform="${SM(yt)}"><rect width="88" height="${hc}" rx="3" fill="url(#ws${sd})"/>${grain(88, hc)}<rect x="30" y="${f1(hc / 2 - 9)}" width="28" height="17" rx="5" fill="#030203" stroke="#34313a" stroke-width="1.4"/><rect x="31" y="${f1(hc / 2 - 8)}" width="26" height="3" rx="1.5" fill="#fff" fill-opacity=".08"/>${caps(88, hc)}</g>`;
    const g = `<defs><linearGradient id="wf${sd}" x1="0" y1="0" x2="0" y2="1"><stop offset="0" stop-color="#2e2629"/><stop offset=".5" stop-color="#1a1417"/><stop offset="1" stop-color="#0f0b0d"/></linearGradient>
      <linearGradient id="ws${sd}" x1="0" y1="0" x2="0" y2="1"><stop offset="0" stop-color="#1b1518"/><stop offset="1" stop-color="#070507"/></linearGradient>
      <linearGradient id="wt${sd}" x1="0" y1="1" x2="1" y2="0"><stop offset="0" stop-color="#4a4046"/><stop offset="1" stop-color="#2a2328"/></linearGradient>
      <radialGradient id="cn${sd}" cx=".42" cy=".36" r=".75"><stop offset="0" stop-color="#3b3942"/><stop offset=".55" stop-color="#16151a"/><stop offset="1" stop-color="#070709"/></radialGradient>
      <radialGradient id="dc${sd}" cx=".4" cy=".35" r=".8"><stop offset="0" stop-color="#55525e"/><stop offset="1" stop-color="#0d0c10"/></radialGradient>
      <radialGradient id="sh${sd}"><stop offset="0" stop-color="#000" stop-opacity=".85"/><stop offset=".6" stop-color="#000" stop-opacity=".4"/><stop offset="1" stop-color="#000" stop-opacity="0"/></radialGradient></defs>`;
    const body = `<ellipse cx="58" cy="216" rx="104" ry="19" fill="url(#sh${sd})" fill-opacity=".7"/><ellipse class="fgl" cx="74" cy="218" rx="74" ry="11" fill="#ff3fb0" fill-opacity="0" style="filter:blur(5px)"/><ellipse cx="68" cy="213" rx="66" ry="8" fill="url(#sh${sd})"/>` +
      side(104, 108) + front(104, 108, true) + `<path d="M50 212V104" stroke="#fff" stroke-opacity=".1" stroke-width="1.2"/>` +
      side(14, 90) + front(14, 90, false) +
      `<polygon points="50 14 6 6 86 -4 130 4" fill="url(#wt${sd})"/><path d="M6 6L86 -4L130 4L50 14Z" fill="none" stroke="#fff" stroke-opacity=".14" stroke-width="1"/><path d="M50 14L130 4" stroke="#fff" stroke-opacity=".3" stroke-width="1.3"/><path d="M50 14V104" stroke="#fff" stroke-opacity=".14" stroke-width="1.2"/>` +
      `<path d="M6 110L50 118L130 108" fill="none" stroke="#000" stroke-opacity=".5" stroke-width="1.5"/>`;
    return `<svg xmlns="${NS}" viewBox="0 -16 150 256" width="100%" height="100%" style="overflow:visible;display:block">${g}<g${sd === 'R' ? ' transform="translate(150 0) scale(-1 1)"' : ''}>${body}</g></svg>`;
  }
  function setSpeakers() {
    spkL.innerHTML = ''; speakers = []; const k = SPK.h / 218;
    for (const sd of ['L', 'R']) {
      const el = $('div', 'spk', spkL); el.innerHTML = speakerSVG(sd);
      const i = sd === 'L' ? 0 : 1, x = SPK.x[i], y = floorY(x) + SPK.d, kk = Math.min(k * Math.max(0.55, persp(y) * 1.15), (SPK.d + 126 + WALL_UP) * 0.8 / 220);   // (never above the wall's top: the owner, 2026-12-10)
      el.style.cssText = `position:absolute;left:${f1(x - (sd === 'L' ? 68 : 82) * kk)}px;top:${f1(y - 232 * kk)}px;width:${f1(150 * kk)}px;height:${f1(256 * kk)}px;transform-origin:50% 90%`;
      const q = s => [...el.querySelectorAll(s)];
      speakers.push({ el, rims: q('.rim'), halos: q('.halo'), lites: q('.lite'), cones: q('.cone'), fgl: q('.fgl')[0], k: '' });
    }
    spkLight(null, 0, 0);
  }
  // the stage lights on a stack: off (idle: the rims barely glow, the room's dark on it) or the club's colour, by the hype
  function spkLight(col, lvl, pulse) {
    speakers.forEach((s, i) => {
      const c = col ? col[(i + 1) % 3] : '#ff3fb0', a = col ? 0.35 + 0.55 * lvl + 0.1 * pulse : 0.22, key = c + a.toFixed(2) + lvl.toFixed(2);
      if (s.k === key) return; s.k = key;
      s.rims.forEach(e => { e.setAttribute('stroke', c); e.setAttribute('stroke-opacity', a.toFixed(2)); });
      s.halos.forEach(e => { e.setAttribute('stroke', c); e.setAttribute('stroke-opacity', (col ? 0.12 + 0.4 * lvl + 0.1 * pulse : 0.07).toFixed(2)); });
      s.lites.forEach(e => { e.setAttribute('fill', c); e.setAttribute('fill-opacity', col ? (0.04 + 0.16 * lvl + 0.05 * pulse).toFixed(3) : '0'); });
      s.fgl.setAttribute('fill', c); s.fgl.setAttribute('fill-opacity', col ? (0.1 + 0.4 * lvl).toFixed(2) : '0');
      s.el.style.filter = `brightness(${(col ? 0.86 + 0.32 * lvl : 0.8).toFixed(2)})`;
    });
  }
  function setTier(t) {
    // (the house's black-walled Dance Room, tier 2, is the club's room; only it is packed)
    const have = Object.keys(window.DROP_ROOMS || {}).map(Number); tier = clamp(t | 0, 1, 5); if (have.length && have.indexOf(tier) < 0) tier = have[have.length - 1];
    store('dropbeat.tier', tier); roomImg.src = (window.DROP_ROOMS || {})[tier] || ''; drawBooth();
  }
  // the song's clock: the music's (what's heard), else the page's
  function nowSet() { return clock.audio ? M.heard() - t0 : (performance.now() - clock.base) / 1000; }
  // ---- buttons in the room: back, sound -----------------------------------------------------------------------------------------
  const orb = (x, y, html, label) => { const b = $('button', 'orb', S); b.style.left = x + 'px'; b.style.top = y + 'px'; b.setAttribute('aria-label', label); b.innerHTML = `<svg viewBox="0 0 62 66" width="62" height="66"><circle cx="31" cy="35" r="31" fill="#2a1250"/><circle cx="31" cy="31" r="31" fill="#4a2380"/><circle cx="31" cy="31" r="27.5" fill="#fff"/><circle cx="31" cy="31" r="24.5" fill="#d63fb4"/>${html}</svg>`; return b; };
  const bBack = orb(16, 14, '<path d="M36 20L25 31l11 11" stroke="#fff" stroke-width="5" fill="none" stroke-linecap="round" stroke-linejoin="round"/>', 'Back');
  const bSnd = orb(84, 14, '<path d="M19 26h6l8-7v24l-8-7h-6z" fill="#fff"/><path id="sw" d="M38 24a10 10 0 0 1 0 14M42 19a17 17 0 0 1 0 24" stroke="#fff" stroke-width="3.4" fill="none" stroke-linecap="round"/><path id="sx" d="M38 26l9 10M47 26l-9 10" stroke="#fff" stroke-width="3.4" stroke-linecap="round" style="display:none"/>', 'Sound on or off');
  bSnd.style.transform = 'scale(.8)'; bSnd.style.transformOrigin = '0 0';
  bSnd.onclick = () => { M.on(); M.mute(!M.muted); bSnd.querySelector('#sw').style.display = M.muted ? 'none' : ''; bSnd.querySelector('#sx').style.display = M.muted ? '' : 'none'; };
  const bClr = orb(146, 14, '<path d="M22 24h18M27 24v-3h8v3M24 28l1 13h12l1-13" stroke="#fff" stroke-width="3.4" fill="none" stroke-linecap="round" stroke-linejoin="round"/>', 'Clear the song'), bHelp = orb(204, 14, '<text x="31" y="41" text-anchor="middle" font-family="Fr" font-size="30" fill="#fff">?</text>', 'How to play');
  for (const b of [bClr, bHelp]) { b.style.transform = 'scale(.8)'; b.style.transformOrigin = '0 0'; }
  bClr.onclick = () => { M.on(); M.tap(); if (mode === 'build') edit(() => { slots = R.emptySong(); }); };
  bHelp.onclick = () => { M.on(); M.tap(); if (mode === 'build') rulesCard(); };
  const hintEl = $('div', '', S); hintEl.id = 'hint';
  bBack.onclick = () => { M.on(); M.tap(); back(); };
  function back() {
    if (mode === 'play') { stopSong(); buildCard(); return; }
    if (mode === 'build') { M.stopPreview(); pickCard(); return; }
    if (mode === 'rules') { if (rulesFrom === 'build') buildCard(); else pickCard(); return; }
    if (mode === 'result') buildCard();
  }
  // the song stops: the music fades, the lights go off, everyone is still again
  function stopSong() { M.fadeOut(0.3); HY = null; over = false; endAt = 0; energyShown = 0; clearFx(); stillAll(); }

  // ---- the cards ----------------------------------------------------------------------------------------------------------------------
  const veil = $('div', 'veil', S), ttl = $('h1', '', S); ttl.id = 'ttl'; ttl.innerHTML = 'Drop the <em>Beat!</em><small>Build a song, add effects, hit PLAY: the squad dances and the crowd goes wild!</small>';
  const card = $('div', 'card', S);
  function show(html, opts) {
    const o = opts || {}; card.hidden = veil.hidden = !html; if (html) card.innerHTML = html;
    card.classList.toggle('wide', !!o.wide); card.classList.toggle('build', !!o.build); veil.classList.toggle('full', !!o.wide); veil.classList.toggle('lo', !!o.build);
    CAM.style.transform = (html && !o.wide ? 'translateX(-300px) ' : '') + ZOOM;
    ttl.hidden = !(html && o.title); booth.classList.toggle('away', !!html && !o.build);
    bBack.style.display = mode === 'pick' ? 'none' : ''; bClr.style.display = bHelp.style.display = hintEl.style.display = mode === 'build' ? '' : 'none';
  }
  // who's dancing: the squad with their fun meters (the least fun picked for you, at most six)
  function pickCard() {
    if (mode === 'play') stopSong(); mode = 'pick'; M.stopPreview();
    const own = ownedKeys(); own.forEach(k => wantStill(k, 'rest'));
    if (picks) for (const k of [...picks]) if (own.indexOf(k) < 0) picks.delete(k);
    if (!picks || !picks.size) { const last = (SAVE.squad || []).filter(k => own.indexOf(k) >= 0); picks = new Set(last.length ? last : own.slice().sort((a, b) => FUN[a] - FUN[b]).slice(0, 6)); }
    lineUp([...picks].slice(0, 6)); drawBooth();
    drawPick(); setTimeout(() => { if (mode === 'pick') drawPick(); }, 500);   // (again once every rig has drawn: the portraits)
  }
  function tile(k) {
    const m = clamp(FUN[k], 0, 100), on = picks.has(k), st = STILL[k] || {}, i = [...picks].indexOf(k);
    return `<button class="sq${on ? ' on' : ''}" data-k="${k}" aria-pressed="${on}" aria-label="${NAME[k]}, ${Math.round(m)} percent fun"><div class="pic">${st.rest ? `<img src="${st.rest}" alt="">` : ''}</div><b>${NAME[k]}</b><div class="bar"><i style="width:${m.toFixed(0)}%;background:${meterCol(m)}"></i></div><span class="pc">${m >= 99.5 ? 'Full of fun!' : Math.round(m) + '% fun'}</span>${on ? `<span class="ck" style="background:${PCOL[i] || '#999'};color:#1a0b33">P${i + 1}</span>` : ''}</button>`;
  }
  function drawPick() {
    const n = picks.size, own = ownedKeys(), many = own.length > 8, old = card.querySelector('.squad'), top = old ? old.scrollTop : 0;
    show(`<h2>WHO’S DANCING?</h2><div class="sub">Up to six on the floor; the ones who need fun are picked for you. The rest of your squishies are the crowd.</div>
      <div class="squad${many ? ' many' : ''}${own.length > 12 ? ' scroll' : ''}">${own.map(tile).join('')}</div>
      <div class="row"><button class="b" data-next${n ? '' : ' disabled'}>${n ? 'LET’S DANCE' : 'PICK SOMEONE'}</button></div>
      <div class="note tiers">Squishies you own: ${OWN_OPTS.map(o => `<button class="tr${o === owned ? ' on' : ''}" data-own="${o}" aria-label="Own ${o}">${o === ROSTER.length ? 'All ' + o : o}</button>`).join('')}</div>
      <div class="note" style="margin-top:4px">A sketch: in the app, your own room, squad and fun meters. <button class="lnk" data-bored>Bore them</button> · <button class="lnk" data-rules>How to play</button></div>`, { title: true });
    const sq = card.querySelector('.squad'); if (sq) sq.scrollTop = top;
  }
  function rulesCard() {
    rulesFrom = mode === 'build' ? 'build' : 'pick'; mode = 'rules'; M.stopPreview();
    // four pictures, a few words each (the booth's own look: pair-coloured song cards, dashed slots, the green PLAY)
    const card = (x, y, c, t, w) => `<rect x="${x}" y="${y + 3}" width="${w || 40}" height="46" rx="8" fill="#05030c"/><rect x="${x}" y="${y}" width="${w || 40}" height="46" rx="8" fill="${c}" stroke="#fff" stroke-opacity=".5" stroke-width="2"/><text x="${x + (w || 40) / 2}" y="${y + 31}" text-anchor="middle" font-family="Fr" font-size="21" fill="#fff" stroke="#3a1f10" stroke-width="4" paint-order="stroke">${t}</text>`;
    const hand = (cls, st) => `<g class="${cls}" style="${st || ''}"><rect x="-6" y="-4" width="12" height="30" rx="6" fill="#ffe3c2" stroke="#7a4a2a" stroke-width="2.4"/><rect x="-11" y="14" width="22" height="20" rx="9" fill="#ffe3c2" stroke="#7a4a2a" stroke-width="2.4"/></g>`;
    const svg = (inner, x) => `<svg viewBox="0 0 160 130" aria-hidden="true">${inner}</svg>`;
    const slotsG = (hl) => [0, 1, 2, 3, 4, 5, 6, 7].map(i => `<rect x="${12 + (i % 4) * 36}" y="${14 + Math.floor(i / 4) * 30}" width="32" height="26" rx="6" fill="${i === hl ? '#ff5fa855' : '#05030c'}" stroke="${i === hl ? '#fff' : '#6f6496'}" stroke-width="2" ${i === hl ? '' : 'stroke-dasharray="4 3"'}/>`).join('');
    const sq = (x, y, c, dl) => `<g transform="translate(${x} ${y})"><g class="bob" style="animation-delay:${dl}s"><ellipse cx="0" cy="0" rx="13" ry="12" fill="${c}"/><circle cx="-4.5" cy="-2" r="2" fill="#2a1250"/><circle cx="4.5" cy="-2" r="2" fill="#2a1250"/><path d="M-4 4q4 4 8 0" stroke="#2a1250" stroke-width="1.8" fill="none" stroke-linecap="round"/><path d="M-12 -2l-6-9M12 -2l6-9" stroke="${c}" stroke-width="4" stroke-linecap="round"/></g></g>`;
    const p1 = svg(`<g style="--dx:-46px">${card(10, 56, '#ff5fa8', '1A')}${card(56, 56, '#3fe0ff', '2A')}${card(102, 56, '#ffa53d', '3A')}</g>` +
      `<path d="M40 30l-12 8 12 8M120 30l12 8-12 8" stroke="#fff" stroke-width="5" fill="none" stroke-linecap="round" stroke-linejoin="round"/><path d="M63 38h34" stroke="#ff9fe4" stroke-width="4" stroke-linecap="round" stroke-dasharray="1 8"/>` +
      `<g transform="translate(130 22)"><path d="M-9 -5h6l8-7v24l-8-7h-6z" fill="#5dff8a"/><path d="M9 -4a6 6 0 0 1 0 10M13 -9a12 12 0 0 1 0 20" stroke="#5dff8a" stroke-width="2.6" fill="none" stroke-linecap="round" class="pulse"/></g>` +
      `<g transform="translate(86 78)">${hand('fing', '--dx:-40px')}</g>`);
    const p2 = svg(slotsG(5) + `<g transform="translate(0 0)"><g class="fing" style="--dx:70px;--dy:-36px">${card(10, 70, '#ff5fa8', '1A', 36).replace(/<rect/g, '<rect')}</g></g><g transform="translate(34 92)">${hand('fing', '--dx:70px;--dy:-36px')}</g>`);
    const p3 = svg(`<path d="M44 40H116" stroke="#ff5fa8" stroke-width="16" stroke-opacity=".3" stroke-linecap="round"/><path d="M44 40H116" stroke="#fff" stroke-width="5" stroke-linecap="round"/><path d="M44 40H116" stroke="#ff5fa8" stroke-width="2.4" stroke-linecap="round"/>` +
      card(18, 52, '#ff5fa8', '1A', 56) + card(86, 52, '#ff5fa8', '1B', 56) + `<g class="pulse"><path d="M80 24l4 8 9 1-7 6 2 9-8-5-8 5 2-9-7-6 9-1z" fill="#ffd23f" stroke="#a5540c" stroke-width="1.6"/></g>` +
      `<path d="M16 112l6 6 12-12" stroke="#5dff8a" stroke-width="5" fill="none" stroke-linecap="round" stroke-linejoin="round"/><path d="M104 108l22 14M126 108l-22 14" stroke="#ff5f5f" stroke-width="4" stroke-linecap="round" opacity="0"/>`);
    const p4 = svg(`<path d="M30 0L10 90M80 0L80 90M130 0L150 90" stroke="#ff5fd0" stroke-opacity=".18" stroke-width="22"/>` + sq(40, 92, '#ff8fcf', 0) + sq(80, 84, '#7ad8ff', .15) + sq(120, 92, '#ffd23f', .3) +
      `<g class="pulse"><rect x="52" y="8" width="56" height="34" rx="12" fill="#5dff8a" fill-opacity=".25" stroke="#5dff8a" stroke-width="3"/><path d="M69 16l16 9-16 9z" fill="#5dff8a"/><text x="92" y="31" font-family="Fr" font-size="9" fill="#fff" text-anchor="middle" opacity="0"></text></g>`);
    const W = (v, t) => `<div class="hw">${v}<b>${t}</b></div>`;
    show(`<h2>HOW TO PLAY</h2><div class="how">${W(p1, 'Swipe, tap to hear')}${W(p2, 'Drag into a slot')}${W(p3, 'Pairs = bonus')}${W(p4, 'Press PLAY!')}</div>
      <div class="row"><button class="b" data-back>GOT IT</button></div>`, { wide: true });
  }
  // the build: no card any more (the owner, 2026-12-10): the booth is the build; the room stays whole above it
  function buildCard() {
    if (mode === 'play') stopSong();
    mode = 'build'; M.stopPreview(); previewing = -1; HI = null; PLAN = R.plan(slots); stillAll();
    show(null, { build: true }); drawBooth(); drawWing(); drawSlots(); drawKeys(); updateBuildCard();
  }
  function updateBuildCard() {
    if (mode !== 'build') return;
    const b = R.buildScore(PLAN);
    const hint = !b.fill ? 'Drag a song from the list into a slot to start!' : b.clashes ? 'Clash! Put a song’s partner right after it (1A, then 1B).' : b.joins < Math.floor(b.fill / 2) ? 'Follow an A song with its B: they join smoothly.' : b.fill < R.SLOTS ? 'Fill the empty slots for a longer song.' : 'Nice song! Press PLAY.';
    setBar(b.total / 100, String(b.total), '#ff9fe4'); hintEl.textContent = hint;
  }
  // the result: stars from the build and the hype, each dancer's fun meter before and after
  function result() {
    mode = 'result'; M.fadeOut(0.6); stillAll();
    const st = R.stars(BLD.total, HY.avg), gain = R.REWARDS.funGain(st), coins = R.REWARDS.coins(st), score = Math.round(R.final(BLD.total, HY.avg));
    SAVE.coins += coins; SAVE.best = Math.max(SAVE.best, score);
    for (const c of DANCERS) FUN[c.key] = R.REWARDS.funAfter(FUN[c.key], st);
    store('dropbeat.fun', FUN); save();
    const star = (on, i) => `<svg viewBox="-24 -24 48 48" class="${on ? 'on' : ''}" style="width:46px;height:46px;animation-delay:${0.2 + i * 0.25}s"><path d="M0 -21L6.2 -7L21 -6.6L9.4 3.1L13.5 18.2L0 9.5L-13.5 18.2L-9.4 3.1L-21 -6.6L-6.2 -7Z" fill="${on ? '#ffd23f' : '#e9d9bf'}" stroke="${on ? '#a5540c' : '#d9bf96'}" stroke-width="3" stroke-linejoin="round"/></svg>`;
    const rows = DANCERS.map(c => { const a = clamp(before[c.key] == null ? 0 : before[c.key], 0, 100), b = clamp(FUN[c.key], 0, 100); return `<div class="aft"><b>${NAME[c.key]}</b><div class="bar2"><i style="--a:${a.toFixed(0)}%;--b:${b.toFixed(0)}%;background:${meterCol(b)}"></i><u style="width:${a.toFixed(0)}%"></u></div><span>${b > a + 0.5 ? '+' + Math.round(b - a) : '—'}</span></div>`; }).join('');
    show(`<div class="mid" style="gap:6px"><div><span class="pill" style="background:#7a4ad6">${PLAN.clips.length} CLIPS · ${Math.round(PLAN.length)} S</span></div>
      <div class="big" style="font-size:32px">${st === 3 ? 'Legendary song!' : st === 2 ? 'Great song!' : 'Nice song!'}</div>
      <div class="stars">${[0, 1, 2].map(i => star(i < st, i)).join('')}</div>
      <div class="stats" style="grid-template-columns:repeat(3,1fr);gap:8px"><div><b>${BLD.total}</b>song</div><div><b>${Math.round(HY.avg)}</b>hype</div><div><b>${PLAN.clips.length}</b>clips</div></div>
      <div class="tip" style="font-size:15px">${BLD.joins} pair${BLD.joins === 1 ? '' : 's'} joined · ${BLD.clashes} clash${BLD.clashes === 1 ? '' : 'es'}${coins ? ` · <b style="color:#c26a0a">+${coins} coins!</b>` : ''}</div>
      <div class="afts" style="gap:5px">${rows}</div></div>
      <div class="row"><button class="b alt" data-edit>EDIT SONG</button><button class="b" data-again>PLAY AGAIN</button></div>`);
    for (let i = 0; i < st; i++) setTimeout(() => M.star(i), 300 + i * 250);
    if (coins) setTimeout(() => M.coins(), 1100);
  }
  card.addEventListener('click', e => {
    const b = e.target.closest('button'); if (!b || b.disabled) return; M.on(); M.tap(); const D = b.dataset;
    if (D.k) { if (picks.has(D.k)) picks.delete(D.k); else if (picks.size < 6) picks.add(D.k); else return; lineUp([...picks]); drawPick(); return; }
    if (D.tier) { setTier(+D.tier); drawPick(); return; }
    if (D.own) { owned = +D.own; store('dropbeat.own', owned); picks = null; SAVE.squad = null; save(); pickCard(); return; }
    if (D.bored != null) { const own = ownedKeys(); own.forEach(k => { FUN[k] = Math.round(5 + Math.random() * 55); }); store('dropbeat.fun', FUN); picks = new Set(own.slice().sort((a, b) => FUN[a] - FUN[b]).slice(0, 6)); SAVE.squad = null; save(); pickCard(); return; }
    if (D.next != null) { SAVE.squad = [...picks]; save(); buildCard(); return; }
    if (D.rules != null) { rulesCard(); return; }
    if (D.back != null) { back(); return; }
    if (D.clear != null) { edit(() => { slots = R.emptySong(); }); return; }
    if (D.edit != null) { buildCard(); return; }
    if (D.again != null) { buildCard(); playPressed(); return; }
  });

  // ---- particles, words, banners -----------------------------------------------------------------------------------------------
  const PARTS = [], WORDS = []; let BAN = null, strobeT = 0;
  function clearFx() { PARTS.length = 0; WORDS.length = 0; sparkG.innerHTML = ''; wordG.innerHTML = ''; bannerG.innerHTML = ''; BAN = null; }
  function sparks(x, y, n, col) { for (let i = 0; i < n && PARTS.length < 160; i++) PARTS.push({ kind: 'spark', x, y, vx: (Math.random() - 0.5) * 320, vy: -120 - Math.random() * 220, t: 0, life: 0.6 + Math.random() * 0.3, r: 3 + Math.random() * 4, col }); }
  function confetto() { if (PARTS.length > 220) return; const C = curCols(); PARTS.push({ kind: 'conf', x: Math.random() * 1170, y: -20 - Math.random() * 120, vx: (Math.random() - 0.5) * 60, vy: 90 + Math.random() * 90, t: 0, life: 4, r: 5 + Math.random() * 4, rot: Math.random() * 360, vr: (Math.random() - 0.5) * 600, col: C[Math.floor(Math.random() * 3)] }); }
  function word(text, x, y, col, size) { const X = clamp(x, 80, 1090); for (let i = WORDS.length - 1; i >= 0; i--) if (Math.abs(WORDS[i].x - X) < 190 && Math.abs(WORDS[i].y - y) < 40) WORDS.splice(i, 1); WORDS.push({ text, x: X, y, col, size, t: 0 }); if (WORDS.length > 6) WORDS.shift(); }
  function banner(text, sub, dur) { BAN = { text, sub, t: 0, dur }; }
  const curCols = () => { const c = PLAN && PLAN.clips.length ? R.clipAt(PLAN, Math.max(0, Math.min(gt, PLAN.length - 0.01))) : null; return c ? c.T.cols : R.PAIRS[0].cols; };
  function stepFx(dt) {
    let h = '';
    for (let i = PARTS.length - 1; i >= 0; i--) {
      const p = PARTS[i]; p.t += dt; if (p.t >= p.life || p.y > 560) { PARTS.splice(i, 1); continue; }
      p.x += p.vx * dt; p.y += p.vy * dt; const a = 1 - p.t / p.life;
      if (p.kind === 'spark') { p.vy += 500 * dt; h += `<circle cx="${f1(p.x)}" cy="${f1(p.y)}" r="${f1(p.r * a + 1)}" fill="${p.col}" opacity="${a.toFixed(2)}"/>`; }
      else { p.rot += p.vr * dt; p.x += Math.sin(p.t * 3 + p.r) * 30 * dt; h += `<rect x="${f1(p.x - p.r / 2)}" y="${f1(p.y - p.r / 4)}" width="${f1(p.r)}" height="${f1(p.r / 2)}" fill="${p.col}" transform="rotate(${p.rot.toFixed(0)} ${f1(p.x)} ${f1(p.y)})" opacity="${Math.min(1, a * 3).toFixed(2)}"/>`; }
    }
    if (h || sparkG.firstChild) sparkG.innerHTML = h;
    let w = '';
    for (let i = WORDS.length - 1; i >= 0; i--) { const o = WORDS[i]; o.t += dt; if (o.t > 0.75) { WORDS.splice(i, 1); continue; } const u = o.t / 0.75, sc = o.t < 0.1 ? 0.6 + 4 * o.t : 1; w += `<text x="${f1(o.x)}" y="${f1(o.y - 30 * u)}" text-anchor="middle" font-family="Fr" font-size="${f1(o.size * sc)}" fill="${o.col}" stroke="#1a0b33" stroke-width="6" paint-order="stroke" opacity="${(1 - u * u).toFixed(2)}">${o.text}</text>`; }
    if (w || wordG.firstChild) wordG.innerHTML = w;
    if (BAN) {
      BAN.t += dt; if (BAN.t > BAN.dur) { BAN = null; bannerG.innerHTML = ''; }
      else { const u = BAN.t / BAN.dur, sc = BAN.t < 0.15 ? 0.7 + 2 * BAN.t : 1, op = u > 0.8 ? (1 - u) * 5 : 1; bannerG.innerHTML = `<g transform="translate(585 92) scale(${sc.toFixed(3)})" opacity="${op.toFixed(2)}"><text text-anchor="middle" font-family="Fr" font-size="46" fill="#fff" stroke="#2a1250" stroke-width="12" paint-order="stroke" style="filter:drop-shadow(0 0 12px #ff5fd0)">${BAN.text}</text>${BAN.sub ? `<text y="34" text-anchor="middle" font-family="Nu" font-weight="800" font-size="19" fill="#fff" stroke="#2a1250" stroke-width="7" paint-order="stroke">${BAN.sub}</text>` : ''}</g>`; }
    }
  }


  // ---- the build: the slots are edited here ------------------------------------------------------------------------------------------
  const toStage = e => { const r = S.getBoundingClientRect(), k = r.width / 1170; return [(e.clientX - r.left) / k, (e.clientY - r.top) / k]; };
  function changed(was) {
    PLAN = R.plan(slots); store('dropbeat.song', slots); drawSlots(); drawKeys(); updateBuildCard();
    const now = R.buildScore(PLAN);
    if (now.joins > was.joins) M.link(); else if (now.clashes > was.clashes) M.clash(); else M.place();
  }
  const edit = fn => { const was = R.buildScore(PLAN); fn(); changed(was); };
  const putClip = (i, t) => edit(() => { slots[i] = slots[i] ? Object.assign(slots[i], { t }) : R.newSlot(t); });
  const clearSlot = i => edit(() => { slots[i] = null; });
  const moveSlot = (a, b) => edit(() => { const t = slots[b]; slots[b] = slots[a]; slots[a] = t; });
  // a tap on a song: it plays a sample; tap it again (or another) to stop / switch
  function previewClip(t) {
    M.on(); clearTimeout(previewClip.to);
    if (previewing === t) { M.stopPreview(); previewing = -1; markPreview(); return; }
    M.preview(t); previewing = t; previewClip.to = setTimeout(() => { previewing = -1; markPreview(); }, 9000); markPreview();
  }
  function markPreview() { if (inn) inn.querySelectorAll('.it[data-clip]').forEach(e => e.classList.toggle('pl', +e.dataset.clip === previewing)); }

  // dragging (pointer events: the mouse and fingers alike): a song from the list into a slot, a slot to another slot (they swap) or
  // out (it's removed). A press that doesn't move is a tap: a song plays a short sample.
  const ghost = $('div', 'ghost', S); ghost.hidden = true;
  let DRAG = null;
  function slotHit(x, y) {
    for (let i = 0; i < NSL; i++) {
      const sx = slotX(i), sy = slotY(i), top = i < PER ? 26 : 5, bot = i >= PER ? 10 : 5;
      if (x >= sx - 7 && x <= sx + SL.w + 7 && y >= sy - top && y <= sy + SL.h + bot) return { slot: i };
    }
    return null;
  }
  function dragStart(e, what) {
    e.preventDefault(); M.on();
    DRAG = Object.assign({ pid: e.pointerId, cx: e.clientX, cy: e.clientY, moved: false }, what);
    addEventListener('pointermove', dragMove); addEventListener('pointerup', dragEnd); addEventListener('pointercancel', dragEnd);
  }
  function dragMove(e) {
    if (!DRAG || e.pointerId !== DRAG.pid) return;
    if (!DRAG.moved) {
      if (!DRAG.force && Math.hypot(e.clientX - DRAG.cx, e.clientY - DRAG.cy) < 8) return;
      DRAG.moved = true; M.stopPreview(); previewing = -1; markPreview();
      const d = DRAG, T = d.kind === 'clip' ? R.TRACKS[d.id] : R.TRACKS[slots[d.from].t];
      ghost.style.setProperty('--c', T.color); ghost.textContent = T.id; ghost.className = 'ghost'; ghost.hidden = false;
    }
    const [x, y] = toStage(e); ghost.style.transform = `translate(${f1(x - 34)}px,${f1(y - 62)}px)`;
    const h = slotHit(x, y), hi = h ? { slot: h.slot } : null;
    ghost.classList.toggle('del', DRAG.kind === 'slot' && !h);
    const k = hi ? String(hi.slot) : '';
    if (k !== (HI ? HI.k : '')) { HI = hi && Object.assign(hi, { k }); drawSlots(); }
  }
  function dragEnd(e) {
    if (!DRAG || e.pointerId !== DRAG.pid) return;
    removeEventListener('pointermove', dragMove); removeEventListener('pointerup', dragEnd); removeEventListener('pointercancel', dragEnd);
    const d = DRAG; DRAG = null; ghost.hidden = true; const had = HI; HI = null;
    if (mode !== 'build') return;
    if (!d.moved) {
      if (e.type === 'pointercancel') return;
      if (d.kind === 'clip') previewClip(d.id);
      else if (d.kind === 'slot') previewClip(slots[d.from].t);
      return;
    }
    const [x, y] = toStage(e), h = e.type === 'pointercancel' ? null : slotHit(x, y);
    if (d.kind === 'clip') { if (h) putClip(h.slot, d.id); else drawSlots(); }
    else if (d.kind === 'slot') { if (h) { if (h.slot !== d.from) moveSlot(d.from, h.slot); else drawSlots(); } else clearSlot(d.from); }
  }
  // the slots' boxes on the table (in the build: a clip's slot, or a placed effect's column in the lane; in the song: a pad)
  booth.addEventListener('pointerdown', e => {
    const el = e.target.closest('.ctl'); if (!el || mode !== 'build') return;
    const i = +el.dataset.slot; if (slots[i]) dragStart(e, { kind: 'slot', from: i });
  });
  // ---- the left wing's touches: a slide sideways scrolls the song row (momentum, then it settles on a card; the mouse wheel / shift-wheel
  // moves a card), a pull that is steeper than 35 degrees (up, down or diagonal), or a press held about 0.35 s, picks the song up to drag
  // it into a slot, a tap plays a sample (again to stop)
  let GST = null;
  const stageK = () => S.getBoundingClientRect().width / 1170;
  function gEnd() { clearTimeout(GST && GST.lp); removeEventListener('pointermove', gMove); removeEventListener('pointerup', gUp); removeEventListener('pointercancel', gUp); }
  function pickUp(g, e, force) {
    const what = { kind: 'clip', id: +g.it.dataset.clip }; GST = null; gEnd(); WG.mode = 'snap';
    dragStart({ pointerId: g.pid, clientX: g.sx, clientY: g.sy, preventDefault() {} }, Object.assign(what, force ? { force: true } : {}));
    dragMove(e);
  }
  function gMove(e) {
    if (!GST || e.pointerId !== GST.pid) return;
    GST.last = { pointerId: e.pointerId, clientX: e.clientX, clientY: e.clientY };
    const dx = e.clientX - GST.sx, dy = e.clientY - GST.sy;
    if (!GST.mode) {
      if (Math.hypot(dx, dy) < 8) return;
      if (GST.it && Math.abs(dy) > Math.abs(dx) * 0.7) { pickUp(GST, e); return; }
      GST.mode = 'scroll'; WG.mode = 'hold'; GST.lx = e.clientX; GST.lt = e.timeStamp; clearTimeout(GST.lp);
    }
    const k = stageK(), d = (GST.lx - e.clientX) / k, dtS = Math.max(0.004, (e.timeStamp - GST.lt) / 1000);
    const over = WG.x < 0 || WG.x > WG.max; WG.x += d * (over ? 0.35 : 1); WG.v = 0.65 * WG.v + 0.35 * (d / dtS);
    GST.lx = e.clientX; GST.lt = e.timeStamp; applyScroll();
  }
  function gUp(e) {
    if (!GST || e.pointerId !== GST.pid) return;
    const g = GST; GST = null; gEnd();
    if (g.mode === 'scroll') { WG.mode = Math.abs(WG.v) > 120 && e.type === 'pointerup' ? 'fling' : 'snap'; WG.tgt = null; return; }
    WG.mode = 'snap'; if (!g.it || e.type === 'pointercancel') return;
    previewClip(+g.it.dataset.clip);
  }
  booth.addEventListener('pointerdown', e => {
    if (mode !== 'build' || !e.target.closest('.lst')) return;
    e.preventDefault(); M.on(); WG.mode = 'hold'; WG.v = 0; WG.tgt = null;
    const it = e.target.closest('.it');
    GST = { pid: e.pointerId, sx: e.clientX, sy: e.clientY, it, mode: null, lx: e.clientX, lt: e.timeStamp, last: e };
    if (it) { const g = GST; g.lp = setTimeout(() => { if (GST === g && !g.mode) pickUp(g, g.last, true); }, 350); }
    addEventListener('pointermove', gMove); addEventListener('pointerup', gUp); addEventListener('pointercancel', gUp);
  });
  booth.addEventListener('wheel', e => {
    if (!e.target.closest('.lst') || mode !== 'build') return; e.preventDefault();
    WG.wh += Math.abs(e.deltaX) > Math.abs(e.deltaY) ? e.deltaX : e.deltaY; if (Math.abs(WG.wh) < 30) return;
    const dir = WG.wh > 0 ? 1 : -1; WG.wh = 0; const base = WG.tgt != null ? WG.tgt : clamp(Math.round(WG.x / CARDP) * CARDP, 0, WG.max);
    WG.tgt = clamp(base + dir * CARDP, 0, WG.max); WG.mode = 'snap'; WG.v = 0;
  }, { passive: false });

  // ---- PLAY: the song, its pads, its ends ----------------------------------------------------------------------------------------------
  function playPressed() { if (mode !== 'build' || !PLAN.clips.length) return; M.tap(); begin(); }
  // STOP: the song ends at once, the lights go off, the squad and the crowd are still again (back to the build)
  function stopPressed() { if (mode !== 'play') return; M.tap(); buildCard(); }
  function begin() {
    M.stopPreview(); clearTimeout(previewClip.to); previewing = -1; PLAN = R.plan(slots); BLD = R.buildScore(PLAN); HY = new R.Hype(PLAN, BLD.total);
    mode = 'play'; over = false; endAt = 0; clipI = -1; beatN = -9; crowdN = -9; beatI = -9; gt = -1; clearFx();
    const A = M.on(); clock = { audio: !!A, base: performance.now() + 350 };
    if (A) { t0 = A.currentTime + 0.35; M.start(PLAN, t0); }
    before = {}; for (const c of DANCERS) before[c.key] = FUN[c.key];
    show(null); drawWing(); drawSlots(); drawKeys();
    banner('DROP THE BEAT!', 'Watch the squad dance', 2.2);
  }
  // a new clip began: a bass drop when its partner led into it; a clash when it didn't fit
  function onClip(c) {
    HY.clip(c.join); const np = inn.querySelector('.np'); if (np) { np.style.setProperty('--c', c.T.color); np.firstChild.textContent = c.T.id; np.children[1].textContent = c.T.name + ' · ' + c.T.part; }
    if (c.join === 'joined') { banner('BASS DROP!', '', 1.2); M.cheer(1.2); strobeT = 1; for (let i = 0; i < 40; i++) confetto(); }
    else if (c.join === 'clash') word('CLASH!', 585, 190, '#ff8a9a', 38);
  }
  function endSong() {
    over = true; const st = R.stars(BLD.total, HY.avg); M.cheer(1.6); endAt = performance.now() + 2600;
    banner(st === 3 ? 'WHAT A SONG!' : 'NICE SONG!', '', 2); for (let i = 0; i < 40; i++) confetto();
  }
  const BAND_COL = { low: '#7ad8ff', groove: '#5dff8a', hype: '#ffd23f', wild: '#ff5fd0' }, BAND_TXT = { low: 'LOW', groove: 'GROOVY', hype: 'HYPED!', wild: 'WILD!!' };
  // the keyboard: in the build, a focused song goes into the slot with the digit 1-8, a focused slot is emptied with Delete, Enter
  // plays a sample of a song
  addEventListener('keydown', e => {
    if (e.repeat || e.ctrlKey || e.metaKey || e.altKey || mode !== 'build') return;
    const k = e.key, f = document.activeElement, d = f && f.dataset || {};
    if (/^[1-8]$/.test(k) && d.clip != null) { e.preventDefault(); putClip(+k - 1, +d.clip); }
    else if ((k === 'Delete' || k === 'Backspace') && d.slot != null && slots[+d.slot]) { e.preventDefault(); clearSlot(+d.slot); }
    else if (k === 'Enter' || k === ' ') {
      if (d.clip != null) { e.preventDefault(); previewClip(+d.clip); } else if (d.slot != null && slots[+d.slot]) { e.preventDefault(); previewClip(slots[+d.slot].t); }
    }
  });

  // ---- every frame ---------------------------------------------------------------------------------------------------------------------
  // Before PLAY nothing moves: no lights, no frames flipping, no particles. The song brings the lights (they follow the crowd's
  // hype), flips the dancers' frames on the beat (every half beat when hyped) and the crowd's arms-up frames on the beat.
  const IDLE_DIM = 0.8;
  let last = 0, energyShown = 0, lightsOn = true, crowdN = -9, beatI = -9;
  function lightsOff() {
    dimR.setAttribute('opacity', IDLE_DIM); dimDome.setAttribute('opacity', '0.22'); edgeG.setAttribute('opacity', '0');
    POOLS.forEach(p => p.setAttribute('opacity', '0')); BEAMS.forEach(b => { b.el.style.display = 'none'; }); LASERS.forEach(L => { L.el.style.display = 'none'; });
    strobe.setAttribute('opacity', '0'); for (const sp of speakers) { sp.el.style.transform = ''; sp.cones.forEach(e => { e.style.transform = ''; }); } spkLight(null, 0, 0); ballSpin(false); tilesIdle(); setBar(0, '', '#ff9fe4');
    for (const c of DANCERS) if (c.ring) { c.ring.setAttribute('opacity', '.5'); c.rg.removeAttribute('transform'); }
  }
  function frame(now) {
    requestAnimationFrame(frame);
    const dt = Math.min(0.05, (now - last) / 1000 || 0.016); last = now;
    const song = mode === 'play' && !!PLAN && !!HY;
    let songT = 0, beat = 0, E = 0, band = 'low', cols = R.PAIRS[0].cols, started = false;
    if (song) {
      gt = nowSet();
      // (no running audio, e.g. the browser held the sound back: the page's own clock)
      if (clock.audio && M.state !== 'running' && now > clock.base + 500) clock = { audio: false, base: now + 350 };
      started = gt >= 0; songT = Math.max(0, gt);
      if (started) {
        const tg = Math.min(gt, PLAN.length);
        if (!over) {
          HY.step(tg);
          const cl = R.clipAt(PLAN, tg), ci = PLAN.clips.indexOf(cl); if (ci !== clipI) { clipI = ci; onClip(cl); }
          if (gt >= PLAN.length + 0.4) endSong();
        }
        const cl = R.clipAt(PLAN, Math.min(gt, PLAN.length - 1e-3)), lc = PLAN.clips[PLAN.clips.length - 1];
        beat = gt <= PLAN.length ? R.beatAt(PLAN, gt) : PLAN.beats + (gt - PLAN.length) / lc.spb;
        cols = cl.T.cols; E = HY.h; band = HY.band;
      }
      if (endAt && now >= endAt) { endAt = 0; result(); }
      if (started && BT.sp) { const cl = R.clipAt(PLAN, Math.min(gt, PLAN.length - 1e-3)); BT.sp.forEach(el => { const i = +el.dataset.i, c = PLAN.clips.find(q => q.slot === i), f = !c ? 0 : c === cl ? clamp((gt - c.start) / c.dur, 0, 1) : c.start < cl.start ? 1 : 0, w = f1((SL.w - 12) * f); if (el._w !== w) { el._w = w; el.setAttribute('width', w); } el.setAttribute('fill-opacity', c === cl ? 1 : 0.4); }); }
      if (started) setBar(HY.h / 100, BAND_TXT[HY.band], BAND_COL[HY.band]);
    }
    energyShown = lerp(energyShown, E, Math.min(1, dt * 6));
    const ph = beat - Math.floor(beat), pulse = started ? Math.pow(1 - ph, 3) : 0, lvl = clamp(energyShown / 100, 0, 1), T = now / 1000;
    // the lights: off until the song starts, then following its hype
    if (started || energyShown > 0.3) {
      lightsOn = true;
      dimR.setAttribute('opacity', (IDLE_DIM - 0.2 * lvl - (band === 'wild' ? 0.03 * pulse : 0)).toFixed(3));
      for (const sp of speakers) { sp.el.style.transform = `scale(${(1 + 0.035 * pulse * (0.5 + lvl)).toFixed(4)})`; const cs = `scale(${(1 + 0.14 * pulse * (0.6 + 0.4 * lvl)).toFixed(3)})`; sp.cones.forEach(e => { e.style.transform = cs; }); }
      spkLight(cols, lvl, pulse); tilesPlay(beat, cols, lvl, pulse); ballSpin(true, T, pulse, lvl);
      const ec = cols[Math.floor(beat / 4) % 3];
      edgeG.setAttribute('stroke', ec); edgeG.setAttribute('opacity', (0.1 + 0.35 * lvl + 0.12 * pulse * lvl).toFixed(2));
      POOLS.forEach((p, i) => { tint(i, cols[(i + Math.floor(beat / 8)) % 3]); const x = 585 + Math.sin(T * 0.5 + i * 1.9 + Math.floor(beat / 2) * 0.7) * 420, y = floorY(x) + 110 + Math.cos(T * 0.7 + i) * 50; p.setAttribute('transform', `translate(${f1(x)} ${f1(Math.min(410, y))})`); p.setAttribute('opacity', (0.04 + 0.2 * lvl * (0.5 + 0.5 * pulse)).toFixed(2)); });
      const nb = band === 'low' ? 1 : band === 'groove' ? 3 : 5;
      BEAMS.forEach((b, i) => { const on = [2, 0, 4, 1, 3].indexOf(i) < nb, a = Math.sin(T * (0.5 + lvl * 1.2) + b.ph) * (18 + 14 * lvl); b.el.style.display = on ? '' : 'none'; if (!on) return; b.el.setAttribute('transform', `translate(${b.x} -12) rotate(${f1(a)})`); b.el.setAttribute('opacity', (0.08 + 0.2 * lvl).toFixed(2)); b.el.lastChild.setAttribute('fill', GSTOP[i].c || '#fff'); });
      const nl = band === 'wild' ? 6 : band === 'hype' ? 3 : 0;
      LASERS.forEach(L => { const on = L.k < nl && !calm; L.el.style.display = on ? '' : 'none'; if (!on) return; const x = L.side ? 1150 : 20, base = L.side ? 180 - 35 : 35, a = base + (L.side ? -1 : 1) * (L.k * 9 + Math.sin(T * (1.1 + L.k * 0.3) + L.k) * 16 * (band === 'wild' ? 1.4 : 1)); const c = cols[(L.k + L.side) % 3]; L.el.setAttribute('transform', `translate(${x} 18) rotate(${f1(a)})`); L.el.setAttribute('stroke', c); L.el.setAttribute('opacity', ((band === 'wild' ? 0.36 : 0.28) + 0.2 * pulse).toFixed(2)); });
      strobeT = Math.max(0, strobeT - dt * 3); strobe.setAttribute('opacity', calm ? '0' : (strobeT * 0.16 + (band === 'wild' ? pulse * 0.02 : 0)).toFixed(3));
    } else if (lightsOn) { lightsOn = false; lightsOff(); }
    // the photos: the crowd's arms-up frame on each beat, the squad's dance frame on each beat (each half beat when hyped), in
    // order; the squad's tiny bounce on the switch. Otherwise each is on its still rest frame.
    for (const c of CROWD) { dress(c); if (!c.tf) stand(c, 1); }
    if (started) {
      // every change is a hard cut, locked to the song's beat clock: the squad's frame changes 20 times a second (its dance at its own speed), the
      // crowd's arms 4 times a beat (about 7-8 a second); no easing, no scale bounce
      const nd = Math.floor(songT * DANCE_FPS), nq = Math.floor(beat * 4), nb = Math.floor(beat);
      if (nq !== crowdN) { crowdN = nq; for (const c of CROWD) if (dress(c)) { c.fi = (nq + c.off) % CHEER_N; cell(c, 1 + c.fi); } }
      const flip = nd !== beatN; if (flip) beatN = nd;
      if (nb !== beatI) { beatI = nb; onBeat(nb); }
      for (const c of DANCERS) {
        if (!dress(c)) continue;
        if (flip || c.fi < 0) { c.fi = nd % DANCE_N; cell(c, 1 + c.fi); }
        stand(c, 1);
        if (c.ring) { c.ring.setAttribute('opacity', (0.38 + 0.32 * lvl).toFixed(2)); c.rg.setAttribute('transform', `scale(${(1 + 0.12 * pulse * lvl).toFixed(3)})`); }
      }
    } else for (const c of DANCERS) { dress(c); if (!c.tf) stand(c, 1); }
    stepFx(dt); stepScroll(dt);
  }
  // each beat (each half beat when hyped): the squad's footprints; in the wild, confetti
  function onBeat(b) {
    const band = HY.band;
    for (const c of DANCERS) { if (band === 'low' || !c.fp) continue; const side = b % 2 ? 1 : -1; c.fp.innerHTML = `<ellipse cx="${f1(side * c.s * 0.16)}" cy="1" rx="${f1(c.s * 0.07)}" ry="${f1(c.s * 0.03)}" fill="${PCOL[c.slot]}" opacity=".55"/>`; }
    if (band === 'wild' && b % 4 === 0) for (let i = 0; i < 4; i++) confetto();
  }

  // ---- fit the window --------------------------------------------------------------------------------------------------------------------
  function fit() { const m = innerWidth < 1000 || innerHeight < 500 ? 6 : 22, w = innerWidth - m, h = innerHeight - m, k = Math.min(w / 1170, h / 540); BOX.style.width = 1170 * k + 'px'; BOX.style.height = 540 * k + 'px'; S.style.transform = `scale(${k})`; }
  addEventListener('resize', fit); fit();
  const boot = () => { if (!window.RiveRig || !window.RiveRig.REST) { setTimeout(boot, 30); return; } setSpeakers(); setTier(tier); pickCard(); M.load(); requestAnimationFrame(frame); };
  boot();
  // for the checks (tools/shots.cjs): the state, and the build set from outside
  window.__db = {
    get mode() { return mode; }, get gt() { return gt; }, get hype() { return HY; }, get plan() { return PLAN; }, get slots() { return slots; }, get dancers() { return DANCERS.map(c => c.key); },
    pickCard, buildCard, rulesCard, begin, result, setTier, back,
    picks: ks => { picks = new Set(ks); lineUp(ks); },
    own: n => { owned = clamp(n | 0, 1, ROSTER.length); store('dropbeat.own', owned); picks = null; SAVE.squad = null; },
    setSong: s => { slots = R.clean(s); PLAN = R.plan(slots); store('dropbeat.song', slots); if (mode === 'build') buildCard(); },
    get crowd() { return CROWD.map(c => c.key); }, get stillsLeft() { return stillQ.length + stillWorkers; },
    // (for the checks: each photo's state)
    get photos() { return DANCERS.concat(CROWD).map(c => ({ key: c.key, kind: c.kind, cell: c.cur, sheet: !!c.sheet })); },
    fun: f => { Object.assign(FUN, f); store('dropbeat.fun', FUN); },
  };
})();
