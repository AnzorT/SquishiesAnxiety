// Drop the Beat: the Dance Room's game (a playable sketch; not in the app). You build a song from mini songs (10 clips,
// 5 related pairs), put sound effects on its beats, then press PLAY: the squad dances and the lights come on with the song,
// and live effect pads let you hype the crowd. Pick who's dancing (their fun meters: the house's `f`, the need no game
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
  // the song being built: 8 slots, each null or { t: clip, fx: [4 effects] } (kept in the browser)
  let slots = R.clean(load('dropbeat.song', null)), PLAN = R.plan(slots);

  // ---- the DJ table (the user, 2026-12-02: "it needs to look like it's a table", then "make the room bigger"): a low, slim
  // table across the bottom, its top seen in perspective, its lip and a thin front panel. On it, the build's timeline: PLAY
  // at the left, then the 8 slots; once the song plays the same 8 places are the live effect pads. Every control is hit in
  // a box of 56 stage px or more each way (about 40 px on a phone held sideways, 852 x 393).
  const TB = { y0: 436, k: 0.6, back: 0.92, z1: 130, lip: 12 };
  const SC = z => TB.back + (1 - TB.back) * z / TB.z1;
  const PJ = (x, z) => [585 + (x - 585) * SC(z), TB.y0 + z * TB.k];
  const TOPY = PJ(0, TB.z1)[1];   // the top's front edge (stage y)
  const SL = { x0: 176, w: 118, gap: 4, y: 443, h: 66 }, NSL = R.SLOTS, NSP = R.SPOTS, FX = R.EFFECTS;
  const slotX = i => SL.x0 + i * (SL.w + SL.gap), spotX = (i, k) => slotX(i) + (k + 0.5) * SL.w / NSP;
  const PLAYBOX = { x: 16, y: SL.y, w: 148, h: SL.h };
  const CODE = { horn: 'HN', clap: 'CL', scratch: 'SC', siren: 'SI', woo: 'WO', zap: 'ZP', riser: 'RS', roll: 'DR' };
  const fxOf = id => FX.find(e => e.id === id);

  // ---- the stage's layers ------------------------------------------------------------------------------------------------------
  const CAM = $('div', 'layer', S); CAM.style.cssText = 'z-index:1;transition:transform .55s cubic-bezier(.3,.7,.3,1)';
  const svgEl = (z, parent, blend) => { const d = $('div', 'layer', parent || CAM); d.style.cssText = `position:absolute;left:0;top:0;z-index:${z}` + (blend ? `;mix-blend-mode:${blend}` : ''); d.innerHTML = `<svg xmlns="${NS}" viewBox="0 0 1170 540" width="1170" height="540" style="overflow:visible">`; return d.firstChild; };
  const roomImg = $('img', 'layer', CAM); roomImg.alt = ''; roomImg.style.cssText = 'z-index:0;position:absolute;left:0;top:0;width:1170px;height:540px';
  const dimL = svgEl(1, CAM, 'multiply');        // the club's dark, by the energy (the glass dome kept light)
  const edgeL = svgEl(2, CAM, 'screen');         // the floor's glowing back edge
  const crowdL = $('div', 'layer', CAM); crowdL.style.cssText = 'z-index:3;position:absolute;left:0;top:0';   // the crowd
  const washL = svgEl(4, CAM, 'screen');         // the lights' pools and beams, over the walls, the floor and the crowd
  const ringL = svgEl(5);                        // the dancers' rings and footprints
  const crl = $('div', 'layer', CAM); crl.style.cssText = 'z-index:6;position:absolute;left:0;top:0';   // the squad
  const spkL = $('div', 'layer', CAM); spkL.style.cssText = 'z-index:7;position:absolute;left:0;top:0';  // the speaker stacks
  const laserL = svgEl(8, CAM, 'screen');        // lasers, the strobe
  const fxL = svgEl(9);                          // sparks, confetti, words
  const g = (p, html, attrs) => { const e = document.createElementNS(NS, 'g'); if (html) e.innerHTML = html; if (attrs) for (const k in attrs) e.setAttribute(k, attrs[k]); p.appendChild(e); return e; };
  // (the round room's wall band's top, RoomModel's "M-174 270 A600 300 0 0 1 1026 270", on the stage: above it, the dome)
  const ARC = `M${f1(RX(-174))} ${f1(RY(270))} A${f1(FRX)} ${f1(FRY)} 0 0 1 ${f1(RX(1026))} ${f1(RY(270))}`;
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

  // ---- the booth: a DJ table ----------------------------------------------------------------------------------------------------
  const booth = $('div', '', S); booth.id = 'booth'; booth.className = 'away';
  const BOOTH_TRIM = { 1: '#9aa3b5', 2: '#d9dde6', 3: '#ff6fa8', 4: '#ffd24a', 5: '#c9a6ff' };
  const pts = a => a.map(p => f1(p[0]) + ' ' + f1(p[1])).join(' ');
  const rr = (x, y, w, h, r) => `M${f1(x + r)} ${f1(y)}H${f1(x + w - r)}Q${f1(x + w)} ${f1(y)} ${f1(x + w)} ${f1(y + r)}V${f1(y + h - r)}Q${f1(x + w)} ${f1(y + h)} ${f1(x + w - r)} ${f1(y + h)}H${f1(x + r)}Q${f1(x)} ${f1(y + h)} ${f1(x)} ${f1(y + h - r)}V${f1(y + r)}Q${f1(x)} ${f1(y)} ${f1(x + r)} ${f1(y)}Z`;
  const neon = (d, c, w) => `<path d="${d}" fill="none" stroke="${c}" stroke-width="${w * 4}" stroke-opacity=".18" stroke-linejoin="round"/><path d="${d}" fill="none" stroke="${c}" stroke-width="${w}" stroke-linejoin="round"/>`;
  const BT = {};
  let boothKey = '';
  function drawBooth() {
    const trim = BOOTH_TRIM[tier] || '#d9dde6';
    if (boothKey === trim) return; boothKey = trim;
    let s = `<defs><linearGradient id="dbTop" x1="0" y1="0" x2="0" y2="1"><stop offset="0" stop-color="#1c1236"/><stop offset="1" stop-color="#3a2768"/></linearGradient>
      <linearGradient id="dbLip" x1="0" y1="0" x2="0" y2="1"><stop offset="0" stop-color="#5a4596"/><stop offset=".5" stop-color="#3a2a6a"/><stop offset="1" stop-color="#22184a"/></linearGradient>
      <linearGradient id="dbApron" x1="0" y1="0" x2="0" y2="1"><stop offset="0" stop-color="#0d0820"/><stop offset="1" stop-color="#1b1236"/></linearGradient></defs>`;
    // the table: its top in perspective (the grain running to the back), its back edge, its lip, a thin front panel
    const T = [PJ(-70, -6), PJ(1240, -6), PJ(1240, TB.z1), PJ(-70, TB.z1)];
    s += `<polygon points="${pts(T)}" fill="url(#dbTop)"/>`;
    for (let i = 0; i <= 14; i++) { const x = -70 + i * 93.6, a = PJ(x, -6), b = PJ(x, TB.z1); s += `<path d="M${f1(a[0])} ${f1(a[1])}L${f1(b[0])} ${f1(b[1])}" stroke="#fff" stroke-opacity=".035" stroke-width="2"/>`; }
    s += `<path d="M${pts([T[0], T[1]])}" stroke="${trim}" stroke-opacity=".7" stroke-width="2"/>`;
    const ly = TOPY, ay = TOPY + TB.lip;
    s += `<rect x="-10" y="${f1(ly)}" width="1190" height="${TB.lip}" fill="url(#dbLip)"/><path d="M-10 ${f1(ly + 0.5)}H1180" stroke="${trim}" stroke-width="2.4"/>`;
    s += `<rect x="-10" y="${f1(ay)}" width="1190" height="${f1(560 - ay)}" fill="url(#dbApron)"/>` + neon(`M-10 ${f1(ay + 1)}H1180`, '#ff5fd0', 1.6);
    s += `<g id="dbLinks"></g><g id="dbSlots"></g><g id="dbKeys"></g>`;
    booth.innerHTML = `<svg xmlns="${NS}" viewBox="0 0 1170 540">${s}</svg>`;
    BT.slots = booth.querySelector('#dbSlots'); BT.links = booth.querySelector('#dbLinks'); BT.keys = booth.querySelector('#dbKeys');
    BT.k = ''; buildButtons(); drawSlots(); drawKeys();
  }
  // the real controls over the table: PLAY (a button), and one box over each slot (the build's drags, the song's pads)
  const bks = {}, slotEls = [];
  function buildButtons() {
    if (bks.play) return;
    const b = $('button', 'bk', booth); b.style.cssText = `left:${PLAYBOX.x}px;top:${PLAYBOX.y}px;width:${PLAYBOX.w}px;height:${PLAYBOX.h}px`; b.setAttribute('aria-label', 'Play the song'); b.onclick = e => { e.stopPropagation(); M.on(); playPressed(); }; bks.play = b;
    for (let i = 0; i < NSL; i++) { const d = $('div', 'ctl', booth); d.style.cssText += `left:${slotX(i)}px;top:${SL.y}px;width:${SL.w}px;height:${SL.h}px`; d.dataset.slot = i; d.setAttribute('role', 'button'); d.tabIndex = 0; slotEls.push(d); }
    labelSlots();
  }
  function labelSlots() {
    slotEls.forEach((d, i) => {
      if (mode === 'play') d.setAttribute('aria-label', 'Effect pad ' + (i + 1) + ', ' + FX[i].name);
      else { const s = slots[i]; d.setAttribute('aria-label', 'Slot ' + (i + 1) + (s ? ', clip ' + R.TRACKS[s.t].id : ', empty')); }
    });
  }
  // the slots (the build) or the pads (the song)
  let HI = null;   // what a drag is over: { slot, spot, bad }
  const star = (x, y, r, col) => `<path transform="translate(${f1(x)} ${f1(y)}) scale(${r / 11})" d="M0 -11L3.2 -3.6L11 -3.4L4.9 1.6L7 9.4L0 4.9L-7 9.4L-4.9 1.6L-11 -3.4L-3.2 -3.6Z" fill="${col}"/>`;
  function drawSlots() {
    if (!BT.slots) return;
    labelSlots(); let h = '', lk = '';
    if (mode === 'play') {
      BT.pads = [];
      FX.forEach((e, i) => { const x = slotX(i), y = SL.y; h += `<g id="dbPad${i}"><path d="${rr(x, y + 5, SL.w, SL.h, 12)}" fill="#05030c"/><path d="${rr(x, y, SL.w, SL.h, 12)}" fill="${e.col}" fill-opacity=".16" stroke="${e.col}" stroke-width="2.6"/><text x="${f1(x + SL.w / 2)}" y="${f1(y + 36)}" text-anchor="middle" font-family="Fr" font-size="25" fill="${e.col}" letter-spacing="1">${CODE[e.id]}</text><text x="${f1(x + SL.w / 2)}" y="${f1(y + 55)}" text-anchor="middle" font-family="Fr" font-size="11.5" fill="#fff" letter-spacing=".8">${e.name}</text><text x="${f1(x + 10)}" y="${f1(y + 16)}" font-family="Fr" font-size="11" fill="#fff" fill-opacity=".6">${i + 1}</text></g>`; });
      BT.slots.innerHTML = h; BT.links.innerHTML = '';
      BT.pads = FX.map((_, i) => BT.slots.querySelector('#dbPad' + i).children[1]);
      return;
    }
    BT.pads = null;
    slots.forEach((s, i) => {
      const x = slotX(i), y = SL.y, w = SL.w, hi = HI && HI.slot === i, c = s ? R.TRACKS[s.t].color : '#6f6496';
      if (!s) { h += `<path d="${rr(x, y, w, SL.h, 12)}" fill="#05030c" fill-opacity="${hi ? 0.9 : 0.55}" stroke="${hi ? '#fff' : '#6f6496'}" stroke-width="${hi ? 3.4 : 2}" stroke-dasharray="${hi ? '' : '6 5'}"/><text x="${f1(x + w / 2)}" y="${f1(y + 37)}" text-anchor="middle" font-family="Fr" font-size="23" fill="#6f6496">${i + 1}</text>`; return; }
      const T = R.TRACKS[s.t];
      h += `<path d="${rr(x, y + 4, w, SL.h, 12)}" fill="#05030c"/><path d="${rr(x, y, w, SL.h, 12)}" fill="${c}" fill-opacity="${hi ? 0.4 : 0.2}" stroke="${hi ? '#fff' : c}" stroke-width="${hi ? 4 : 2.6}"/>` +
        `<text x="${f1(x + 10)}" y="${f1(y + 25)}" font-family="Fr" font-size="24" fill="#fff" letter-spacing="1">${T.id}</text><text x="${f1(x + 10)}" y="${f1(y + 38)}" font-family="Nu" font-weight="800" font-size="10.5" fill="${c}">${T.name}</text>` +
        `<text x="${f1(x + w - 9)}" y="${f1(y + 15)}" text-anchor="end" font-family="Fr" font-size="11" fill="#fff" fill-opacity=".5">${i + 1}</text>` +
        `<path d="${rr(x + 5, y + 42, w - 10, 20, 10)}" fill="#05030c" fill-opacity=".55"/>`;
      for (let k = 0; k < NSP; k++) {
        const cx = spotX(i, k), cy = y + 52, e = s.fx[k] && fxOf(s.fx[k]), on = hi && HI.spot === k;
        if (e) h += `<circle cx="${f1(cx)}" cy="${cy}" r="${on ? 12 : 10}" fill="${e.col}" stroke="${on ? '#fff' : '#05030c'}" stroke-width="2"/><text x="${f1(cx)}" y="${cy + 3.4}" text-anchor="middle" font-family="Fr" font-size="9.5" fill="#1a0b33">${CODE[e.id]}</text>`;
        else h += `<circle cx="${f1(cx)}" cy="${cy}" r="${on ? 9 : 4.5}" fill="${on ? (HI.bad ? '#ff5f5f' : '#fff') : 'none'}" stroke="${on ? '#fff' : '#fff'}" stroke-opacity="${on ? 1 : 0.55}" stroke-width="2"/>`;
      }
    });
    // the links: a glowing bar above the two slots of a pair that join smoothly; a red zigzag where unrelated ones clash
    PLAN.clips.forEach((cl, j) => {
      const n = PLAN.clips[j + 1]; if (!n || n.join === 'same') return;
      const a = slotX(cl.slot) + SL.w / 2, b = slotX(n.slot) + SL.w / 2, y = SL.y - 7;
      if (n.join === 'joined') lk += `<path d="M${f1(a)} ${y}H${f1(b)}" stroke="${cl.T.color}" stroke-width="14" stroke-opacity=".25" stroke-linecap="round"/><path d="M${f1(a)} ${y}H${f1(b)}" stroke="#fff" stroke-width="5" stroke-linecap="round"/><path d="M${f1(a)} ${y}H${f1(b)}" stroke="${cl.T.color}" stroke-width="2.4" stroke-linecap="round"/><circle cx="${f1((a + b) / 2)}" cy="${y}" r="7" fill="#fff" stroke="${cl.T.color}" stroke-width="2.4"/><text x="${f1((a + b) / 2)}" y="${y + 3.6}" text-anchor="middle" font-family="Fr" font-size="9" fill="#5a3320">+</text>`;
      else { const m = (slotX(cl.slot) + SL.w + slotX(n.slot)) / 2; lk += `<path d="M${f1(m - 9)} ${y - 4}l4.5 8 4.5-8 4.5 8 4.5-8" stroke="#ff5f5f" stroke-width="3" fill="none" stroke-linecap="round" stroke-linejoin="round"/>`; }
    });
    BT.slots.innerHTML = h; BT.links.innerHTML = lk;
  }
  // PLAY (or the song's progress) at the left of the table
  function drawKeys() {
    if (!BT.keys) return;
    const P = PLAYBOX, cx = P.x + P.w / 2, n = PLAN.clips.length, playing = mode === 'play', live = mode === 'build' && n > 0, pc = playing ? '#ff5fd0' : live ? '#5dff8a' : '#6f6496';
    const key = (b, col, op) => `<path d="${rr(b.x, b.y + 4, b.w, b.h, 12)}" fill="#05030c"/><path d="${rr(b.x, b.y, b.w, b.h, 12)}" fill="${col}" fill-opacity="${op}" stroke="${col}" stroke-width="2.6"/>`;
    BT.keys.innerHTML = key(P, pc, live ? 0.24 : 0.1) + (playing
      ? `<text x="${f1(cx)}" y="${f1(P.y + 28)}" text-anchor="middle" font-family="Fr" font-size="18" fill="#fff" letter-spacing="1">ON AIR</text><rect x="${f1(P.x + 14)}" y="${f1(P.y + 40)}" width="${f1(P.w - 28)}" height="9" rx="4.5" fill="#05030c"/><rect id="dbProg" x="${f1(P.x + 14)}" y="${f1(P.y + 40)}" width="0" height="9" rx="4.5" fill="${pc}"/>`
      : live ? `<path id="dbTri" d="M${f1(cx - 44)} ${f1(P.y + P.h / 2 - 13)}L${f1(cx - 20)} ${f1(P.y + P.h / 2)}L${f1(cx - 44)} ${f1(P.y + P.h / 2 + 13)}Z" fill="${pc}"/><text x="${f1(cx + 10)}" y="${f1(P.y + P.h / 2 + 8)}" text-anchor="middle" font-family="Fr" font-size="24" fill="#fff" letter-spacing="1.5">PLAY</text>`
        : `<text x="${f1(cx)}" y="${f1(P.y + 30)}" text-anchor="middle" font-family="Fr" font-size="15" fill="#9b8fc8" letter-spacing="1">ADD A CLIP</text><text x="${f1(cx)}" y="${f1(P.y + 48)}" text-anchor="middle" font-family="Nu" font-weight="800" font-size="11" fill="#9b8fc8">then press PLAY</text>`);
    bks.play.disabled = !live; bks.play.style.display = playing || mode === 'result' ? 'none' : '';
    BT.prog = booth.querySelector('#dbProg');
  }

  // ---- the squishies: still photos ---------------------------------------------------------------------------------------------
  // Each squishy is drawn once from its own rig into a sheet of cells in a row: cell 0 its rest pose (the only one shown until
  // the song starts), then the frames the song flips through, in order. A dancer's: 10 moments of its own `dance`, evenly spaced
  // over 15 s. A crowd member's: 6 moments of its arms-up `happy`, taken from its first 5 s. No tweening: one cell at a time.
  const CELL = 130;   // (a cell is 130 rig units square: the rig's box with a margin, viewBox -15 -20 130 130)
  const DANCE_N = 10, DANCE_MS = 15000, DFR = 220;
  const CHEER_T = [380, 500, 1080, 1200, 2780, 3500], CHEER_N = CHEER_T.length, CFR = 160;   // (ms into happy: the jumps' arms-up moments, in order)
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
    if (url && c.sheet !== url) { c.sheet = url; c.el.style.backgroundImage = `url("${url}")`; c.el.style.backgroundSize = `${CELL * CELLS[c.kind]}px ${CELL}px`; c.cur = -1; c.tf = ''; }
    else if (!url && !c.sheet && !c.rest) { c.rest = true; c.el.style.backgroundImage = `url("${st.rest}")`; c.el.style.backgroundSize = `${CELL}px ${CELL}px`; c.el.style.backgroundPosition = '0 0'; }
    if (c.foot !== st.foot) { c.foot = st.foot || 113 / 130; c.el.style.transformOrigin = `65px ${px(c.foot * CELL)}`; c.tf = ''; }
    return true;
  }
  const cell = (c, i) => { if (c.sheet && i !== c.cur) { c.cur = i; c.el.style.backgroundPosition = `${-i * CELL}px 0`; } };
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
  const VP = { x: 585, y: 424, dx: 152, dy: 36, s: 172 };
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
  const CROWD_MAX = 20, CROWD_X = [170, 1000];   // (between the speaker stacks)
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
    const cv = document.createElement('canvas'); cv.width = size * (poses.length + 1); cv.height = size; const x = cv.getContext('2d');
    try { rig.ext({ smile: 0.3 }); rig._pose('idle', 0); } catch (e) { /* none */ }
    x.drawImage(await snap(svg, size), 0, 0);
    try { rig.ext(ext); } catch (e) { /* none */ }
    for (let i = 0; i < poses.length; i++) { try { rig._pose(poses[i][0], poses[i][1]); } catch (e) { /* none */ } x.drawImage(await snap(svg, size), (i + 1) * size, 0); }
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
          if (job.kinds.has('cheer') && !s.cheer) s.cheer = await sheet(rig, svg, CHEER_T.map(t => ['happy', t]), CFR, { smile: 0.65 });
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
  let HY = null, BLD = null, t0 = 0, gt = 0, clock = null, endAt = 0, over = false, before = {}, fxI = 0, clipI = -1, beatN = -9, previewing = -1, wordX = 0;
  tier = clamp(load('dropbeat.tier', 3) | 0, 1, 5);
  // the speaker stacks (the user: "make the speakers bigger than the characters", each turned to its corner): their back
  // to the corner, their front in toward the floor and the middle; 1.4x the front dancer's height; a little pulse on the
  // beat
  const SPK = { h: 215, base: 388, inL: 144, inR: 1026, hT: { 1: 258 } };   // (tier 1's is a PA on a tall tripod)
  let speakers = [];
  function setSpeakers() {
    spkL.innerHTML = ''; const A = (window.DROP_SPEAKERS || {})[tier]; speakers = [];
    if (!A) return;
    for (const side of ['L', 'R']) {
      const a = A[side], h = SPK.hT[tier] || SPK.h, w = h * a.box[2] / a.box[3], el = $('img', 'spk', spkL);
      el.alt = ''; el.src = a.src; el.style.cssText = `position:absolute;left:${f1(side === 'L' ? SPK.inL - w : SPK.inR)}px;top:${SPK.base - h}px;width:${f1(w)}px;height:${h}px;transform-origin:50% 100%;filter:drop-shadow(0 6px 6px rgba(0,0,0,.55))`;
      speakers.push(el);
    }
  }
  function setTier(t) {
    const have = Object.keys(window.DROP_ROOMS || {}).map(Number); tier = clamp(t | 0, 1, 5); if (have.length && have.indexOf(tier) < 0) tier = have[have.length - 1];
    store('dropbeat.tier', tier); roomImg.src = (window.DROP_ROOMS || {})[tier] || ''; drawBooth(); setSpeakers();
  }
  // the song's clock: the music's (what's heard), else the page's
  function nowSet() { return clock.audio ? M.heard() - t0 : (performance.now() - clock.base) / 1000; }
  // ---- buttons in the room: back, sound -----------------------------------------------------------------------------------------
  const orb = (x, y, html, label) => { const b = $('button', 'orb', S); b.style.left = x + 'px'; b.style.top = y + 'px'; b.setAttribute('aria-label', label); b.innerHTML = `<svg viewBox="0 0 62 66" width="62" height="66"><circle cx="31" cy="35" r="31" fill="#2a1250"/><circle cx="31" cy="31" r="31" fill="#4a2380"/><circle cx="31" cy="31" r="27.5" fill="#fff"/><circle cx="31" cy="31" r="24.5" fill="#d63fb4"/>${html}</svg>`; return b; };
  const bBack = orb(16, 14, '<path d="M36 20L25 31l11 11" stroke="#fff" stroke-width="5" fill="none" stroke-linecap="round" stroke-linejoin="round"/>', 'Back');
  const bSnd = orb(84, 14, '<path d="M19 26h6l8-7v24l-8-7h-6z" fill="#fff"/><path id="sw" d="M38 24a10 10 0 0 1 0 14M42 19a17 17 0 0 1 0 24" stroke="#fff" stroke-width="3.4" fill="none" stroke-linecap="round"/><path id="sx" d="M38 26l9 10M47 26l-9 10" stroke="#fff" stroke-width="3.4" stroke-linecap="round" style="display:none"/>', 'Sound on or off');
  bSnd.style.transform = 'scale(.8)'; bSnd.style.transformOrigin = '0 0';
  bSnd.onclick = () => { M.on(); M.mute(!M.muted); bSnd.querySelector('#sw').style.display = M.muted ? 'none' : ''; bSnd.querySelector('#sx').style.display = M.muted ? '' : 'none'; };
  bBack.onclick = () => { M.on(); M.tap(); back(); };
  function back() {
    if (mode === 'play') { stopSong(); buildCard(); return; }
    if (mode === 'build') { M.stopPreview(); pickCard(); return; }
    if (mode === 'rules') { if (rulesFrom === 'build') buildCard(); else pickCard(); return; }
    if (mode === 'result') buildCard();
  }
  // the song stops: the music fades, the lights go off, everyone is still again
  function stopSong() { M.fadeOut(0.3); HY = null; over = false; endAt = 0; hud.innerHTML = ''; clearFx(); stillAll(); }
  // the song's HUD, top: its timeline (the clips, a playhead) and the crowd's hype
  const hud = svgEl(30, S);

  // ---- the cards ----------------------------------------------------------------------------------------------------------------------
  const veil = $('div', 'veil', S), ttl = $('h1', '', S); ttl.id = 'ttl'; ttl.innerHTML = 'Drop the <em>Beat!</em><small>Build a song, add effects, hit PLAY: the squad dances and the crowd goes wild!</small>';
  const card = $('div', 'card', S);
  function show(html, opts) {
    const o = opts || {}; card.hidden = veil.hidden = !html; if (html) card.innerHTML = html;
    card.classList.toggle('wide', !!o.wide); card.classList.toggle('build', !!o.build); veil.classList.toggle('full', !!o.wide); veil.classList.toggle('lo', !!o.build);
    CAM.style.transform = html && !o.wide ? 'translateX(-300px)' : '';
    ttl.hidden = !(html && o.title); booth.classList.toggle('away', !!html && !o.build);
    bBack.style.display = mode === 'pick' ? 'none' : '';
  }
  // who's dancing: the squad with their fun meters (the least fun picked for you, at most six)
  function pickCard() {
    if (mode === 'play') stopSong(); mode = 'pick'; M.stopPreview();
    const own = ownedKeys(); own.forEach(k => wantStill(k, 'rest'));
    if (picks) for (const k of [...picks]) if (own.indexOf(k) < 0) picks.delete(k);
    if (!picks || !picks.size) { const last = (SAVE.squad || []).filter(k => own.indexOf(k) >= 0); picks = new Set(last.length ? last : own.slice().sort((a, b) => FUN[a] - FUN[b]).slice(0, 6)); }
    lineUp([...picks].slice(0, 6)); drawBooth(); drawSlots(); drawKeys();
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
      <div class="note tiers" style="margin-top:4px">Dance Room: ${Object.keys(window.DROP_ROOMS || {}).map(Number).map(t => `<button class="tr${t === tier ? ' on' : ''}" data-tier="${t}" aria-label="Tier ${t}">Tier ${t}</button>`).join('')}</div>
      <div class="note" style="margin-top:4px">A sketch: in the app, your own room, squad and fun meters. <button class="lnk" data-bored>Bore them</button> · <button class="lnk" data-rules>How to play</button></div>`, { title: true });
    const sq = card.querySelector('.squad'); if (sq) sq.scrollTop = top;
  }
  function rulesCard() {
    rulesFrom = mode === 'build' ? 'build' : 'pick'; mode = 'rules'; M.stopPreview();
    const it = (svg, t) => `<div style="display:flex;gap:12px;align-items:center;text-align:left"><svg viewBox="-24 -24 48 48" width="46" height="46" style="flex:none">${svg}</svg><div style="font-size:15px;line-height:1.3">${t}</div></div>`;
    show(`<h2>HOW TO PLAY</h2><div class="mid" style="gap:9px;align-items:stretch;justify-content:center;padding:0 10px">
      ${it(`<rect x="-20" y="-14" width="40" height="28" rx="7" fill="#ff5fa844" stroke="#ff5fa8" stroke-width="3"/><text y="6" text-anchor="middle" font-family="Fr" font-size="16" fill="#fff">1A</text>`, '<b>Build a song</b> from the 10 clips: tap one to listen, drag it into a slot. Drag a slot to move it, drag it out to remove it.')}
      ${it(`<rect x="-21" y="-9" width="19" height="18" rx="5" fill="#ff5fa855" stroke="#ff5fa8" stroke-width="2.4"/><rect x="2" y="-9" width="19" height="18" rx="5" fill="#ff5fa855" stroke="#ff5fa8" stroke-width="2.4"/><path d="M-4 0H4" stroke="#fff" stroke-width="4" stroke-linecap="round"/>`, '<b>Pairs:</b> a clip followed by its partner (1A, then 1B) joins smoothly and scores. Unrelated clips still play, but they clash a little.')}
      ${it(`<circle r="16" fill="#ffd23f"/><text y="5" text-anchor="middle" font-family="Fr" font-size="14" fill="#1a0b33">HN</text>`, '<b>Effects:</b> drag one onto a beat dot of a slot (4 a slot). Tap a placed one to take it off.')}
      ${it(`<path d="M-16 12L-6 -4L2 6L16 -14" stroke="#5dff8a" stroke-width="4.5" fill="none" stroke-linecap="round" stroke-linejoin="round"/>`, '<b>PLAY:</b> the squad dances and the lights come on. Tap the effect pads on the beat to hype the crowd!')}
      <div style="font-size:14px;color:#9a6a44;text-align:center">A good build (pairs joined, different effects, no empty song) and a hyped crowd earn the stars and the squad’s fun.</div></div>
      <div class="row"><button class="b" data-back>GOT IT</button></div>`);
  }
  // the build: the clips, the effects, the score; the slots are on the table below
  function buildCard() {
    if (mode === 'play') stopSong();
    mode = 'build'; M.stopPreview(); previewing = -1; HI = null; PLAN = R.plan(slots); stillAll();
    const lib = R.PAIRS.map((P, p) => `<div class="pcol" style="--c:${P.cols[0]}">${[0, 1].map(s => { const T = R.TRACKS[p * 2 + s]; return `<div class="tk" role="button" tabindex="0" data-clip="${p * 2 + s}" aria-label="Clip ${T.id}: ${T.name}, ${T.part}"><b>${T.id}</b><small>${T.name}</small></div>`; }).join('')}</div>`).join('');
    const fx = FX.map(e => `<div class="fx" role="button" tabindex="0" data-fx="${e.id}" style="--c:${e.col}" aria-label="${e.name}"><b>${CODE[e.id]}</b><small>${e.name}</small></div>`).join('');
    show(`<h2>BUILD YOUR SONG</h2><div class="lab">CLIPS<span>tap to listen, drag down into a slot</span></div><div class="lib">${lib}</div>
      <div class="lab">EFFECTS<span>drag onto a slot’s beat dots</span></div><div class="fxs">${fx}</div>
      <div class="bmeter" id="bmeter"></div>`, { build: true });
    drawBooth(); drawSlots(); drawKeys(); updateBuildCard(); markPreview();
  }
  function updateBuildCard() {
    const el = card.querySelector('#bmeter'); if (!el) return;
    const b = R.buildScore(PLAN), pl = (n, w) => n + ' ' + w + (n === 1 ? '' : 's');
    const hint = !b.fill ? 'Drag a clip into a slot to start!' : b.clashes ? 'Clash! Put a clip’s partner right after it (1A, then 1B).' : b.joins < Math.floor(b.fill / 2) ? 'Follow an A clip with its B: they join smoothly.' : b.kinds < 3 ? 'Add different effects on the beat dots.' : b.fill < R.SLOTS ? 'Fill the empty slots for a longer song.' : 'Nice build! Press PLAY.';
    el.innerHTML = `<div class="bm"><b>SONG SCORE</b><div class="bbar"><i style="width:${b.total}%"></i></div><b class="bn">${b.total}</b></div>
      <div class="bh">${b.fill ? pl(b.joins, 'pair') + ' joined · ' + pl(b.kinds, 'kind') + ' of effects · ' + pl(b.clashes, 'clash') + '<br>' : ''}${hint}</div>
      <div class="bl"><button class="lnk" data-clear>Clear the song</button> · <button class="lnk" data-rules>How to play</button></div>`;
  }
  // the result: stars from the build and the hype, each dancer's fun meter before and after
  function result() {
    mode = 'result'; M.fadeOut(0.6); stillAll(); hud.innerHTML = '';
    const st = R.stars(BLD.total, HY.avg), gain = R.REWARDS.funGain(st), coins = R.REWARDS.coins(st), score = Math.round(R.final(BLD.total, HY.avg));
    SAVE.coins += coins; SAVE.best = Math.max(SAVE.best, score);
    for (const c of DANCERS) FUN[c.key] = R.REWARDS.funAfter(FUN[c.key], st);
    store('dropbeat.fun', FUN); save();
    const star = (on, i) => `<svg viewBox="-24 -24 48 48" class="${on ? 'on' : ''}" style="width:46px;height:46px;animation-delay:${0.2 + i * 0.25}s"><path d="M0 -21L6.2 -7L21 -6.6L9.4 3.1L13.5 18.2L0 9.5L-13.5 18.2L-9.4 3.1L-21 -6.6L-6.2 -7Z" fill="${on ? '#ffd23f' : '#e9d9bf'}" stroke="${on ? '#a5540c' : '#d9bf96'}" stroke-width="3" stroke-linejoin="round"/></svg>`;
    const rows = DANCERS.map(c => { const a = clamp(before[c.key] == null ? 0 : before[c.key], 0, 100), b = clamp(FUN[c.key], 0, 100); return `<div class="aft"><b>${NAME[c.key]}</b><div class="bar2"><i style="--a:${a.toFixed(0)}%;--b:${b.toFixed(0)}%;background:${meterCol(b)}"></i><u style="width:${a.toFixed(0)}%"></u></div><span>${b > a + 0.5 ? '+' + Math.round(b - a) : '—'}</span></div>`; }).join('');
    show(`<div class="mid" style="gap:6px"><div><span class="pill" style="background:#7a4ad6">${PLAN.clips.length} CLIPS · ${Math.round(PLAN.length)} S</span></div>
      <div class="big" style="font-size:32px">${st === 3 ? 'Legendary song!' : st === 2 ? 'Great song!' : 'Nice song!'}</div>
      <div class="stars">${[0, 1, 2].map(i => star(i < st, i)).join('')}</div>
      <div class="stats" style="grid-template-columns:repeat(3,1fr);gap:8px"><div><b>${BLD.total}</b>build</div><div><b>${Math.round(HY.avg)}</b>hype</div><div><b>${HY.on}</b>on the beat</div></div>
      <div class="tip" style="font-size:15px">${BLD.joins} pair${BLD.joins === 1 ? '' : 's'} joined · ${BLD.kinds} kind${BLD.kinds === 1 ? '' : 's'} of effects${coins ? ` · <b style="color:#c26a0a">+${coins} coins!</b>` : ''}</div>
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
  const FLASH = {};   // (a pad's flash, 0..1, by its number)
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
  const putFx = (i, k, id) => edit(() => { slots[i].fx[k] = id; });
  const clearFxAt = (i, k) => edit(() => { slots[i].fx[k] = null; });
  const clearSlot = i => edit(() => { slots[i] = null; });
  const moveSlot = (a, b) => edit(() => { const t = slots[b]; slots[b] = slots[a]; slots[a] = t; });
  function previewClip(t) {
    M.on(); M.preview(t); previewing = t; clearTimeout(previewClip.to); previewClip.to = setTimeout(() => { previewing = -1; markPreview(); }, 9000); markPreview();
  }
  function markPreview() { card.querySelectorAll('.tk').forEach(e => e.classList.toggle('pl', +e.dataset.clip === previewing)); }

  // dragging (pointer events: the mouse and fingers alike): a clip or an effect from the cards into a slot, a slot to another
  // slot (they swap) or out (it's removed), a placed effect to another beat dot or out. A press that doesn't move is a tap:
  // a clip plays a short loop, an effect sounds, a placed effect is taken off.
  const ghost = $('div', 'ghost', S); ghost.hidden = true;
  let DRAG = null;
  function slotHit(x, y) {
    if (y < SL.y - 34 || y > SL.y + SL.h + 16) return null;
    for (let i = 0; i < NSL; i++) { const sx = slotX(i); if (x >= sx - 2 && x <= sx + SL.w + 2) return { slot: i, spot: clamp(Math.floor((x - sx) / SL.w * NSP), 0, NSP - 1) }; }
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
      if (Math.hypot(e.clientX - DRAG.cx, e.clientY - DRAG.cy) < 8) return;
      DRAG.moved = true; M.stopPreview(); previewing = -1; markPreview();
      const d = DRAG, T = d.kind === 'clip' ? R.TRACKS[d.id] : d.kind === 'slot' ? R.TRACKS[slots[d.from].t] : null, E = d.kind === 'fx' || d.kind === 'fxmove' ? fxOf(d.id) : null;
      ghost.style.setProperty('--c', T ? T.color : E.col); ghost.textContent = T ? T.id : CODE[E.id]; ghost.className = 'ghost' + (E ? ' fxg' : ''); ghost.hidden = false;
    }
    const [x, y] = toStage(e); ghost.style.transform = `translate(${f1(x - 34)}px,${f1(y - 62)}px)`;
    const h = slotHit(x, y); let hi = null;
    if (h) { hi = { slot: h.slot }; if (DRAG.kind === 'fx' || DRAG.kind === 'fxmove') { hi.spot = h.spot; hi.bad = !slots[h.slot]; } }
    ghost.classList.toggle('del', (DRAG.kind === 'slot' || DRAG.kind === 'fxmove') && !h);
    const k = hi ? hi.slot + '/' + hi.spot + '/' + hi.bad : '';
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
      else if (d.kind === 'fx') M.fx(d.id);
      else if (d.kind === 'fxmove') clearFxAt(d.from, d.spot);
      return;
    }
    const [x, y] = toStage(e), h = e.type === 'pointercancel' ? null : slotHit(x, y);
    if (d.kind === 'clip') { if (h) putClip(h.slot, d.id); else drawSlots(); }
    else if (d.kind === 'fx') { if (h && slots[h.slot]) putFx(h.slot, h.spot, d.id); else { drawSlots(); if (h) nudge(h.slot); } }
    else if (d.kind === 'slot') { if (h) { if (h.slot !== d.from) moveSlot(d.from, h.slot); else drawSlots(); } else clearSlot(d.from); }
    else if (d.kind === 'fxmove') {
      if (h && slots[h.slot]) { if (h.slot !== d.from || h.spot !== d.spot) edit(() => { slots[d.from].fx[d.spot] = null; slots[h.slot].fx[h.spot] = d.id; }); else drawSlots(); } else if (h) { drawSlots(); nudge(h.slot); } else clearFxAt(d.from, d.spot);
    }
  }
  // an effect dropped on an empty slot: it needs a clip first
  function nudge(i) { M.clash(); word('CLIP FIRST!', slotX(i) + SL.w / 2, SL.y - 36, '#ff8a9a', 22); }
  // the slots' boxes on the table (in the build: a clip's slot, or a placed effect's column in the lane; in the song: a pad)
  booth.addEventListener('pointerdown', e => {
    const el = e.target.closest('.ctl'); if (!el) return;
    const i = +el.dataset.slot;
    if (mode === 'play') { e.preventDefault(); padHit(i, e); return; }
    if (mode !== 'build') return;
    const s = slots[i], [x, y] = toStage(e);
    if (!s) return;
    const k = clamp(Math.floor((x - slotX(i)) / SL.w * NSP), 0, NSP - 1);
    if (y >= SL.y + 34 && s.fx[k]) dragStart(e, { kind: 'fxmove', from: i, spot: k, id: s.fx[k] });
    else dragStart(e, { kind: 'slot', from: i });
  });
  // the cards' clips and effects
  card.addEventListener('pointerdown', e => {
    e.stopPropagation();
    const t = mode === 'build' && e.target.closest('.tk,.fx'); if (!t) return;
    dragStart(e, t.dataset.clip != null ? { kind: 'clip', id: +t.dataset.clip } : { kind: 'fx', id: t.dataset.fx });
  });

  // ---- PLAY: the song, its pads, its ends ----------------------------------------------------------------------------------------------
  function playPressed() { if (mode !== 'build' || !PLAN.clips.length) return; M.tap(); begin(); }
  function begin() {
    M.stopPreview(); clearTimeout(previewClip.to); PLAN = R.plan(slots); BLD = R.buildScore(PLAN); HY = new R.Hype(PLAN, BLD.total);
    mode = 'play'; over = false; endAt = 0; fxI = 0; clipI = -1; beatN = -9; crowdN = -9; gt = -1; clearFx(); for (const k in FLASH) delete FLASH[k];
    const A = M.on(); clock = { audio: !!A, base: performance.now() + 350 };
    if (A) { t0 = A.currentTime + 0.35; M.start(PLAN, t0); }
    before = {}; for (const c of DANCERS) before[c.key] = FUN[c.key];
    show(null); drawSlots(); drawKeys(); buildHud();
    banner('DROP THE BEAT!', 'Tap the pads on the beat to hype the crowd', 2.2);
  }
  // a live pad (a touch, or the keys 1-8): the effect now; on the beat it lifts the hype
  const touchT = e => nowSet() - Math.max(0, Math.min(0.1, (performance.now() - (e && e.timeStamp || performance.now())) / 1000));
  function padHit(i, e) {
    if (mode !== 'play' || over || !HY) return;
    const E = FX[i], x = slotX(i) + SL.w / 2; M.on(); M.fx(E.id); FLASH[i] = 1;
    const r = clock && nowSet() >= 0 ? HY.tap(touchT(e)) : null;
    sparks(x, SL.y, r === 'on' ? 10 : 4, E.col);
    if (r === 'on') word(HY.combo >= 4 ? 'ON BEAT ×' + HY.combo : 'ON BEAT!', x, SL.y - 44, '#ffd84a', 26); else if (r === 'off') word('YEAH!', x, SL.y - 44, '#ffffff', 21);
  }
  // a placed effect's spot came: its pad lights, the crowd's hype jumps
  function fireFx(e) {
    const i = FX.findIndex(f => f.id === e.id), E = FX[i], x = slotX(i) + SL.w / 2;
    HY.effect(); FLASH[i] = 1; sparks(x, SL.y, 8, E.col); word(E.name, x, SL.y - 44, E.col, 24);
  }
  // a new clip began: a bass drop when its partner led into it; a clash when it didn't fit
  function onClip(c) {
    if (c.join === 'joined') { banner('BASS DROP!', '', 1.2); M.cheer(1.2); strobeT = 1; for (let i = 0; i < 40; i++) confetto(); }
    else if (c.join === 'clash') word('CLASH!', 585, 190, '#ff8a9a', 38);
  }
  function endSong() {
    over = true; const st = R.stars(BLD.total, HY.avg); M.cheer(1.6); endAt = performance.now() + 2600;
    banner(st === 3 ? 'WHAT A SONG!' : 'NICE SONG!', '', 2); for (let i = 0; i < 40; i++) confetto();
  }
  // the song's HUD: the timeline of the clips with a playhead, and the hype
  const HX = { x0: 190, w: 690, y: 16, h: 28 };
  function buildHud() {
    let x = HX.x0, s = '';
    PLAN.clips.forEach(c => {
      const w = HX.w * c.dur / PLAN.length;
      s += `<path d="${rr(x, HX.y, w - 3, HX.h, 7)}" fill="${c.T.color}" fill-opacity=".32" stroke="${c.T.color}" stroke-width="2"/><text x="${f1(x + (w - 3) / 2)}" y="${HX.y + 19}" text-anchor="middle" font-family="Fr" font-size="14" fill="#fff">${w > 34 ? c.T.id : ''}</text>`; x += w;
    });
    s += `<path id="hPlay" d="M0 ${HX.y - 5}v${HX.h + 10}" stroke="#fff" stroke-width="4" stroke-linecap="round" transform="translate(${HX.x0} 0)"/>`;
    s += `<g transform="translate(906 16)"><path d="${rr(0, 0, 244, 28, 14)}" fill="#160a2e" fill-opacity=".85" stroke="#ff5fd0" stroke-width="2.4"/><text x="14" y="19.5" font-family="Fr" font-size="14" fill="#ffb8ec" letter-spacing="1">HYPE</text><rect x="62" y="8" width="130" height="12" rx="6" fill="#05030c"/><rect id="hBar" x="62" y="8" width="0" height="12" rx="6" fill="#5dff8a"/><text id="hBand" x="232" y="19.5" text-anchor="end" font-family="Fr" font-size="13" fill="#fff" letter-spacing=".5"></text></g>`;
    hud.innerHTML = s; HX.play = hud.querySelector('#hPlay'); HX.bar = hud.querySelector('#hBar'); HX.band = hud.querySelector('#hBand');
  }
  const BAND_COL = { low: '#7ad8ff', groove: '#5dff8a', hype: '#ffd23f', wild: '#ff5fd0' }, BAND_TXT = { low: 'LOW', groove: 'GROOVY', hype: 'HYPED!', wild: 'WILD!!' };
  function drawHud(playing) {
    if (!playing || !HX.play) return;
    HX.play.setAttribute('transform', `translate(${f1(HX.x0 + HX.w * clamp(gt / PLAN.length, 0, 1))} 0)`);
    HX.bar.setAttribute('width', f1(130 * HY.h / 100)); HX.bar.setAttribute('fill', BAND_COL[HY.band]);
    const t = BAND_TXT[HY.band]; if (HX.band.textContent !== t) HX.band.textContent = t;
  }
  // the keyboard: the digits 1-8 are the pads in the song; in the build, a focused clip or effect goes into the slot with that
  // number, a focused slot is emptied with Delete, Enter plays a clip or an effect
  addEventListener('keydown', e => {
    if (e.repeat || e.ctrlKey || e.metaKey || e.altKey) return;
    const k = e.key;
    if (mode === 'play') { if (/^[1-8]$/.test(k)) { e.preventDefault(); padHit(+k - 1, null); } return; }
    if (mode !== 'build') return;
    const f = document.activeElement, d = f && f.dataset || {};
    if (/^[1-8]$/.test(k) && (d.clip != null || d.fx != null)) {
      e.preventDefault(); const i = +k - 1;
      if (d.clip != null) putClip(i, +d.clip);
      else if (slots[i]) { const sp = slots[i].fx.indexOf(null); putFx(i, sp < 0 ? 0 : sp, d.fx); } else nudge(i);
    } else if ((k === 'Delete' || k === 'Backspace') && d.slot != null && slots[+d.slot]) { e.preventDefault(); clearSlot(+d.slot); }
    else if (k === 'Enter' || k === ' ') {
      if (d.clip != null) { e.preventDefault(); previewClip(+d.clip); } else if (d.fx != null) { e.preventDefault(); M.on(); M.fx(d.fx); } else if (d.slot != null && slots[+d.slot]) { e.preventDefault(); previewClip(slots[+d.slot].t); }
    }
  });

  // ---- every frame ---------------------------------------------------------------------------------------------------------------------
  // Before PLAY nothing moves: no lights, no frames flipping, no particles. The song brings the lights (they follow the crowd's
  // hype), flips the dancers' frames on the beat (every half beat when hyped) and the crowd's arms-up frames on the beat.
  const IDLE_DIM = 0.8;
  let last = 0, energyShown = 0, lightsOn = true, crowdN = -9;
  function lightsOff() {
    dimR.setAttribute('opacity', IDLE_DIM); dimDome.setAttribute('opacity', '0.22'); edgeG.setAttribute('opacity', '0');
    POOLS.forEach(p => p.setAttribute('opacity', '0')); BEAMS.forEach(b => { b.el.style.display = 'none'; }); LASERS.forEach(L => { L.el.style.display = 'none'; });
    strobe.setAttribute('opacity', '0'); for (const el of speakers) el.style.transform = '';
    for (const c of DANCERS) if (c.ring) { c.ring.setAttribute('opacity', '.5'); c.rg.removeAttribute('transform'); }
  }
  function frame(now) {
    requestAnimationFrame(frame);
    const dt = Math.min(0.05, (now - last) / 1000 || 0.016); last = now;
    const song = mode === 'play' && !!PLAN && !!HY;
    let beat = 0, E = 0, band = 'low', cols = R.PAIRS[0].cols, started = false;
    if (song) {
      gt = nowSet();
      // (no running audio, e.g. the browser held the sound back: the page's own clock)
      if (clock.audio && M.state !== 'running' && now > clock.base + 500) clock = { audio: false, base: now + 350 };
      started = gt >= 0;
      if (started) {
        const tg = Math.min(gt, PLAN.length);
        if (!over) {
          HY.step(tg);
          while (fxI < PLAN.effects.length && PLAN.effects[fxI].t <= gt) fireFx(PLAN.effects[fxI++]);
          const cl = R.clipAt(PLAN, tg), ci = PLAN.clips.indexOf(cl); if (ci !== clipI) { clipI = ci; onClip(cl); }
          if (gt >= PLAN.length + 0.4) endSong();
        }
        const cl = R.clipAt(PLAN, Math.min(gt, PLAN.length - 1e-3)), lc = PLAN.clips[PLAN.clips.length - 1];
        beat = gt <= PLAN.length ? R.beatAt(PLAN, gt) : PLAN.beats + (gt - PLAN.length) / lc.spb;
        cols = cl.T.cols; E = HY.h; band = HY.band;
      }
      if (endAt && now >= endAt) { endAt = 0; result(); }
      if (BT.prog) BT.prog.setAttribute('width', f1((PLAYBOX.w - 28) * clamp(gt / PLAN.length, 0, 1)));
    }
    energyShown = lerp(energyShown, E, Math.min(1, dt * 6));
    const ph = beat - Math.floor(beat), pulse = started ? Math.pow(1 - ph, 3) : 0, lvl = clamp(energyShown / 100, 0, 1), T = now / 1000;
    // the lights: off until the song starts, then following its hype
    if (started || energyShown > 0.3) {
      lightsOn = true;
      dimR.setAttribute('opacity', (IDLE_DIM - 0.2 * lvl - (band === 'wild' ? 0.03 * pulse : 0)).toFixed(3));
      for (const el of speakers) el.style.transform = `scale(${(1 + 0.022 * pulse * (0.4 + lvl)).toFixed(4)})`;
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
      const unit = band === 'hype' || band === 'wild' ? 0.5 : 1, nd = Math.floor(beat / unit), nc = Math.floor(beat), flip = nd !== beatN;
      if (nc !== crowdN) { crowdN = nc; for (const c of CROWD) if (dress(c)) { c.fi = c.fi < 0 ? c.off : (c.fi + 1) % CHEER_N; cell(c, 1 + c.fi); } }
      if (flip) { beatN = nd; onBeat(nd); }
      const bounce = 1 + 0.05 * Math.pow(1 - ((beat / unit) % 1), 3);
      for (const c of DANCERS) {
        if (!dress(c)) continue;
        if (flip) { c.fi = (c.fi + 1) % DANCE_N; cell(c, 1 + c.fi); }
        stand(c, bounce);
        if (c.ring) { c.ring.setAttribute('opacity', (0.38 + 0.32 * lvl).toFixed(2)); c.rg.setAttribute('transform', `scale(${(1 + 0.12 * pulse * lvl).toFixed(3)})`); }
      }
    } else for (const c of DANCERS) { dress(c); if (!c.tf) stand(c, 1); }
    // the booth: the pads' flashes
    if (BT.pads) { BT.pads.forEach((p, i) => { const f = FLASH[i] || 0; p.setAttribute('fill-opacity', (0.16 + f * 0.7).toFixed(2)); if (f) FLASH[i] = Math.max(0, f - dt * 4); }); for (const k in FLASH) if (!FLASH[k]) delete FLASH[k]; }
    stepFx(dt); drawHud(started);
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
  const boot = () => { if (!window.RiveRig || !window.RiveRig.REST) { setTimeout(boot, 30); return; } setTier(tier); pickCard(); M.load(); requestAnimationFrame(frame); };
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
