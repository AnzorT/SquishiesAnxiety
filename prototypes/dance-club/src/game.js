// Drop the Beat: the Dance Room's game (2026-12-02, a playable sketch; not in the app). You're the DJ (the user's mock-up:
// a booth at the bottom with the SOUNDTRACK, PLAY, the mixer, a turntable, the ENERGY meter and the BASS knob; the squad
// dancing above it, a crowd and lights behind them). Pick who's dancing (their fun meters: the house's `f`, the need no
// game raised yet), then REGULAR (EASY / MEDIUM / HARD: pick a track, PLAY, and keep the crowd's energy up with the
// booth, in time with the music) or BLITZ (the mix never stops, faster each track: the coin mode). The rules are
// engine.js's, the music music.js's; this file draws, listens and runs the cards.
// The room is the house's own Dance Room at the player's renovation tier (the round room with the curved floor: src/rooms,
// drawn by the house: house-test kitchenbg), every piece facing front; the club (the dimming, the lights, the lasers, the
// floor's glow) is laid over it here. The booth is a DJ table seen in perspective, the gear standing on it. The dancers are
// the squad on their live rigs (RiveRig), each on its own dance, in a V; the crowd behind them is the player's other
// squishies, each a still of its own rig drawn once.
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
  let SAVE = Object.assign({ stars: [[0, 0, 0, 0], [0, 0, 0, 0], [0, 0, 0, 0]], blitz: 0, squad: null, diff: 1, track: 0, coins: 0 }, load('dropbeat.v1', {}));
  const save = () => store('dropbeat.v1', SAVE);
  owned = clamp(load('dropbeat.own', Math.min(12, ROSTER.length)) | 0, 1, ROSTER.length);
  let SEEN = load('dropbeat.tips', {});
  // the DJ table (the user, 2026-12-02: "it needs to look like it's a table", then "make the room bigger ... minimize the
  // DJ booth"): a low, slim table across the bottom. The gear is laid out on a plan (x across the stage, z from the top's
  // back, 0, to its front, 130) seen in perspective: the back edge higher and narrower, depth squashed by TB.k; below the
  // top's front edge, its lip and a thin front panel. Two screens stand at its back ends (the soundtrack, the energy).
  // Every control is hit in a box of about 56 stage px or more each way (about 40 px on a phone held sideways).
  const TB = { y0: 436, k: 0.6, back: 0.92, z1: 130, lip: 12 };
  const SC = z => TB.back + (1 - TB.back) * z / TB.z1;
  const PJ = (x, z) => [585 + (x - 585) * SC(z), TB.y0 + z * TB.k];
  const TOPY = PJ(0, TB.z1)[1];   // the top's front edge (stage y)
  // a plan rectangle on the stage: its box, as wide as it is at its middle depth (the gear stays upright: a control is
  // drawn and hit in this box)
  const BX = (x, z, w, h) => { const m = z + h / 2, x0 = PJ(x, m)[0], x1 = PJ(x + w, m)[0]; return { x: x0, y: PJ(0, z)[1], w: x1 - x0, h: h * TB.k }; };
  // a screen standing at the back of a box (plan x0..x1), h px tall
  const SCREEN = (x0, x1, h) => { const a = PJ(x0, 4), b = PJ(x1, 4); return { x: a[0], y: a[1] - h, w: b[0] - a[0], h }; };
  // the soundtrack: its screen (the track, its stars, the difficulty: a tap changes the difficulty), the track's arrows, PLAY
  const TRACKSCR = SCREEN(22, 324, 44), PREVBOX = BX(18, 14, 64, 104), PLAYBOX = BX(88, 14, 160, 104), NEXTBOX = BX(254, 14, 64, 104);
  // the mixer: the ARP fader, the four pads, the MELODY fader, the crossfader
  const PADCOL = ['#ff4fa3', '#36e0ff', '#ffd23f', '#5dff8a'];
  const PADS = [0, 1, 2, 3].map(i => Object.assign({ id: 'pad' + i, col: PADCOL[i], hit: BX(406 + i * 58, 4, 58, 122) }, BX(409 + i * 58, 16, 52, 76)));
  const fad = (x, col) => { const a = PJ(x, 18), b = PJ(x, 108); return { x: a[0], y0: a[1], y1: b[1], col }; };
  const FAD = { faderL: Object.assign(fad(375, '#36e0ff'), { hit: BX(346, 4, 58, 122) }), faderR: Object.assign(fad(670, '#ff4fa3'), { hit: BX(641, 4, 58, 122) }) };
  const XF = (() => { const a = PJ(718, 66), b = PJ(790, 66); return { x0: a[0], x1: b[0], y: a[1], col: '#ffd23f', hit: BX(704, 4, 100, 122) }; })();
  const DECK = (() => { const c = PJ(902, 66); return { x: c[0], y: c[1], rx: 60 * SC(66), ry: 60 * TB.k, col: '#b06bff' }; })();
  const KNOB = (() => { const c = PJ(1114, 70); return { x: c[0], y: c[1], rx: 27 * SC(70), ry: 27 * TB.k, side: 9, col: '#5dff8a', hit: BX(1066, 4, 94, 122) }; })();
  const METERSCR = SCREEN(1004, 1154, 44);
  const CTL_COL = { pad0: PADCOL[0], pad1: PADCOL[1], pad2: PADCOL[2], pad3: PADCOL[3], faderL: FAD.faderL.col, faderR: FAD.faderR.col, xf: XF.col, deck: DECK.col, bass: KNOB.col };
  const ctlAt = ctl => ctl.startsWith('pad') ? { x: PADS[+ctl[3]].x + PADS[+ctl[3]].w / 2, y: PADS[+ctl[3]].y + PADS[+ctl[3]].h / 2 } : ctl === 'faderL' || ctl === 'faderR' ? { x: FAD[ctl].x, y: lerp(FAD[ctl].y1, FAD[ctl].y0, fader[ctl]) } : ctl === 'xf' ? { x: lerp(XF.x0, XF.x1, xfPos), y: XF.y } : ctl === 'deck' ? { x: DECK.x, y: DECK.y } : { x: KNOB.x, y: KNOB.y };
  const TIP = {
    pad: 'Tap the glowing pad when its ring closes!',
    fader: 'Slide the fader the way the arrow points!',
    xf: 'Swipe the crossfader across!',
    scratch: 'Rub the record to SCRATCH!',
    drop: 'Here comes the DROP! Turn the BASS knob when the ring closes!',
  };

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
  const glyph = i => [
    '<path d="M0 -11L3.2 -3.6L11 -3.4L4.9 1.6L7 9.4L0 4.9L-7 9.4L-4.9 1.6L-11 -3.4L-3.2 -3.6Z"/>',
    '<path d="M3 -12L-7 2H-1L-3 12L7 -2H1Z"/>',
    '<path d="M-3 -10V5.5A4.5 4 0 1 1 -6 2.2V-12L8 -9V3.5A4.5 4 0 1 1 5 0.2V-6.5Z"/>',
    '<path d="M0 10C-14 1 -11 -10 -4.5 -9C-2 -8.6 -0.6 -7 0 -5.4C0.6 -7 2 -8.6 4.5 -9C11 -10 14 1 0 10Z"/>',
  ][i];
  const pts = a => a.map(p => f1(p[0]) + ' ' + f1(p[1])).join(' ');
  const quad = (x, z, w, d) => [PJ(x, z), PJ(x + w, z), PJ(x + w, z + d), PJ(x, z + d)];
  const rr = (x, y, w, h, r) => `M${f1(x + r)} ${f1(y)}H${f1(x + w - r)}Q${f1(x + w)} ${f1(y)} ${f1(x + w)} ${f1(y + r)}V${f1(y + h - r)}Q${f1(x + w)} ${f1(y + h)} ${f1(x + w - r)} ${f1(y + h)}H${f1(x + r)}Q${f1(x)} ${f1(y + h)} ${f1(x)} ${f1(y + h - r)}V${f1(y + r)}Q${f1(x)} ${f1(y)} ${f1(x + r)} ${f1(y)}Z`;
  const neon = (d, c, w) => `<path d="${d}" fill="none" stroke="${c}" stroke-width="${w * 4}" stroke-opacity=".18" stroke-linejoin="round"/><path d="${d}" fill="none" stroke="${c}" stroke-width="${w}" stroke-linejoin="round"/>`;
  // a box standing on the table (a plan rectangle): its top in perspective, its front face h px tall, its shadow on the table
  function boxOn(x, z, w, d, h, col) {
    const q = quad(x, z, w, d), f = [q[3], q[2], [q[2][0], q[2][1] + h], [q[3][0], q[3][1] + h]];
    const sh = [[q[0][0] + 3, q[0][1] + 4], [q[1][0] + 9, q[1][1] + 4], [q[2][0] + 9, q[2][1] + h + 5], [q[3][0] + 3, q[3][1] + h + 5]];
    const qi = quad(x + 5, z + 6, w - 10, d - 12);
    return `<polygon points="${pts(sh)}" fill="#000" opacity=".5"/><polygon points="${pts(f)}" fill="url(#dbUnitF)"/><path d="M${pts([f[0], f[1]])}" stroke="${col}" stroke-opacity=".5" stroke-width="1.5"/>` +
      `<polygon points="${pts(q)}" fill="url(#dbUnit)" stroke="#000" stroke-opacity=".6" stroke-width="1.5" stroke-linejoin="round"/>` + neon('M' + pts(qi) + 'Z', col, 1.1);
  }
  // a screen standing at a box's back (its top's thickness, its bezel)
  const screenAt = (r, col) => `<polygon points="${pts([[r.x + 4, r.y - 5], [r.x + r.w - 4, r.y - 5], [r.x + r.w, r.y], [r.x, r.y]])}" fill="#3a2a6a"/><rect x="${f1(r.x + 6)}" y="${f1(r.y + r.h)}" width="${f1(r.w - 12)}" height="5" fill="#000" opacity=".5"/><path d="${rr(r.x, r.y, r.w, r.h, 6)}" fill="#05030c" stroke="${col}" stroke-opacity=".6" stroke-width="2"/>`;
  const key = (b, col, fillOp) => `<path d="${rr(b.x, b.y + 4, b.w, b.h, 8)}" fill="#05030c"/><path d="${rr(b.x, b.y, b.w, b.h, 8)}" fill="${col}" fill-opacity="${fillOp}" stroke="${col}" stroke-width="2.4"/>`;
  let boothKey = '';
  function drawBooth() {
    const trim = BOOTH_TRIM[tier] || '#d9dde6';
    if (boothKey === trim) return; boothKey = trim;
    let s = `<defs><linearGradient id="dbTop" x1="0" y1="0" x2="0" y2="1"><stop offset="0" stop-color="#1c1236"/><stop offset="1" stop-color="#3a2768"/></linearGradient>
      <linearGradient id="dbLip" x1="0" y1="0" x2="0" y2="1"><stop offset="0" stop-color="#5a4596"/><stop offset=".5" stop-color="#3a2a6a"/><stop offset="1" stop-color="#22184a"/></linearGradient>
      <linearGradient id="dbApron" x1="0" y1="0" x2="0" y2="1"><stop offset="0" stop-color="#0d0820"/><stop offset="1" stop-color="#1b1236"/></linearGradient>
      <linearGradient id="dbUnit" x1="0" y1="0" x2="0" y2="1"><stop offset="0" stop-color="#150f2c"/><stop offset="1" stop-color="#231a44"/></linearGradient>
      <linearGradient id="dbUnitF" x1="0" y1="0" x2="0" y2="1"><stop offset="0" stop-color="#2c2152"/><stop offset="1" stop-color="#0a0716"/></linearGradient>
      <linearGradient id="dbCap" x1="0" y1="0" x2="0" y2="1"><stop offset="0" stop-color="#e9ebf2"/><stop offset="1" stop-color="#a9adbd"/></linearGradient>
      <radialGradient id="dbVinyl"><stop offset=".3" stop-color="#2a2a33"/><stop offset=".95" stop-color="#0c0c12"/><stop offset="1" stop-color="#3a3a48"/></radialGradient>
      <radialGradient id="dbKnob" cx="40%" cy="35%"><stop offset="0" stop-color="#7d7a92"/><stop offset="1" stop-color="#1d1b2a"/></radialGradient></defs>`;
    // the table: its top in perspective (the grain running to the back), its back edge, its lip, a thin front panel
    const T = [PJ(-70, -6), PJ(1240, -6), PJ(1240, TB.z1), PJ(-70, TB.z1)];
    s += `<polygon points="${pts(T)}" fill="url(#dbTop)"/>`;
    for (let i = 0; i <= 14; i++) { const x = -70 + i * 93.6, a = PJ(x, -6), b = PJ(x, TB.z1); s += `<path d="M${f1(a[0])} ${f1(a[1])}L${f1(b[0])} ${f1(b[1])}" stroke="#fff" stroke-opacity=".035" stroke-width="2"/>`; }
    s += `<path d="M${pts([T[0], T[1]])}" stroke="${trim}" stroke-opacity=".7" stroke-width="2"/>`;
    const ly = TOPY, ay = TOPY + TB.lip;
    s += `<rect x="-10" y="${f1(ly)}" width="1190" height="${TB.lip}" fill="url(#dbLip)"/><path d="M-10 ${f1(ly + 0.5)}H1180" stroke="${trim}" stroke-width="2.4"/>`;
    s += `<rect x="-10" y="${f1(ay)}" width="1190" height="${f1(560 - ay)}" fill="url(#dbApron)"/>` + neon(`M-10 ${f1(ay + 1)}H1180`, '#ff5fd0', 1.6);
    s += `<g id="dbLeds"></g>`;
    // the gear on the table: four boxes
    s += boxOn(10, 2, 320, 126, 7, '#3fe0ff') + boxOn(340, 2, 468, 126, 7, '#ff5fd0') + boxOn(816, 2, 172, 126, 7, '#b06bff') + boxOn(996, 2, 164, 126, 7, '#5dff8a');
    // the front panel's labels, under the controls that have none on their box
    const lab = (x, t, c) => `<text x="${f1(x)}" y="${f1(ay + 11)}" text-anchor="middle" font-family="Fr" font-size="11" fill="${c}" letter-spacing="1.4">${t}</text>`;
    s += lab(FAD.faderL.x, 'ARP', FAD.faderL.col) + lab(PJ(522, TB.z1)[0], 'PADS', '#ff9fd8') + lab(FAD.faderR.x, 'MELODY', FAD.faderR.col) + lab(PJ(754, TB.z1)[0], 'A ◂ ▸ B', XF.col) + lab(DECK.x, 'SCRATCH', '#c9a6ff');
    // the soundtrack: its screen and keys (drawList draws what's on them)
    s += screenAt(TRACKSCR, '#3fe0ff') + `<g id="dbScreen"></g><g id="dbKeys"></g>`;
    // the mixer: the faders, the pads as keys, the crossfader
    for (const k of ['faderL', 'faderR']) {
      const F = FAD[k];
      s += `<rect x="${f1(F.x - 4)}" y="${f1(F.y0 - 4)}" width="8" height="${f1(F.y1 - F.y0 + 8)}" rx="4" fill="#05030c" stroke="${F.col}" stroke-opacity=".5"/>`;
      for (let i = 0; i <= 4; i++) s += `<path d="M${f1(F.x - 14)} ${f1(lerp(F.y0, F.y1, i / 4))}h6M${f1(F.x + 8)} ${f1(lerp(F.y0, F.y1, i / 4))}h6" stroke="#6f6496" stroke-width="1.5"/>`;
      s += `<g id="db${k}"><rect x="-17" y="-5" width="34" height="14" rx="4" fill="#4a4d5c"/><rect x="-17" y="-9" width="34" height="14" rx="4" fill="url(#dbCap)" stroke="#111" stroke-width="1.3"/><path d="M-12 -2H12" stroke="${F.col}" stroke-width="3"/></g>`;
    }
    for (const p of PADS) s += `<g id="dbPad${p.id[3]}"><path d="${rr(p.x, p.y + 5, p.w, p.h, 9)}" fill="#05030c"/><path d="${rr(p.x, p.y, p.w, p.h, 9)}" fill="${p.col}" fill-opacity=".16" stroke="${p.col}" stroke-width="2.4"/><g transform="translate(${f1(p.x + p.w / 2)} ${f1(p.y + p.h / 2)}) scale(1 .85)" fill="${p.col}">${glyph(+p.id[3])}</g></g>`;
    s += `<rect x="${f1(XF.x0 - 4)}" y="${f1(XF.y - 4)}" width="${f1(XF.x1 - XF.x0 + 8)}" height="8" rx="4" fill="#05030c" stroke="${XF.col}" stroke-opacity=".5"/>`;
    s += `<g id="dbxf"><rect x="-10" y="-11" width="20" height="24" rx="4" fill="#4a4d5c"/><rect x="-10" y="-15" width="20" height="24" rx="4" fill="url(#dbCap)" stroke="#111" stroke-width="1.3"/><path d="M0 -11V5" stroke="${XF.col}" stroke-width="3"/></g>`;
    // the turntable: the plinth's well, the platter's edge, the record (a circle seen at the table's slant), the tonearm
    s += `<ellipse cx="${f1(DECK.x)}" cy="${f1(DECK.y + 1)}" rx="${f1(DECK.rx + 8)}" ry="${f1(DECK.ry + 6)}" fill="#07050f" stroke="${trim}" stroke-opacity=".55" stroke-width="2"/>`;
    s += `<ellipse cx="${f1(DECK.x)}" cy="${f1(DECK.y + 5)}" rx="${f1(DECK.rx + 2)}" ry="${f1(DECK.ry + 1.5)}" fill="#3a3a48"/>`;
    s += `<g transform="translate(${f1(DECK.x)} ${f1(DECK.y)}) scale(${(DECK.rx / 70).toFixed(4)} ${(DECK.ry / 70).toFixed(4)})"><g id="dbRec"><circle r="70" fill="url(#dbVinyl)"/>`;
    for (let i = 0; i < 6; i++) s += `<circle r="${62 - i * 7}" fill="none" stroke="#fff" stroke-opacity=".06"/>`;
    s += `<circle r="23" id="dbLabel" fill="#ff4fa3"/><circle r="3" fill="#ddd"/><path d="M-16 -8A18 18 0 0 1 8 -16" fill="none" stroke="#fff" stroke-opacity=".7" stroke-width="3" stroke-linecap="round"/></g></g>`;
    { const b = PJ(976, 14), e = PJ(950, 98); s += `<g><ellipse cx="${f1(b[0])}" cy="${f1(b[1] + 3)}" rx="9" ry="6" fill="#05030c"/><ellipse cx="${f1(b[0])}" cy="${f1(b[1])}" rx="8" ry="5.5" fill="url(#dbKnob)" stroke="#111"/><path d="M${f1(b[0])} ${f1(b[1])}L${f1(e[0] + 4)} ${f1(e[1] - 8)}L${f1(e[0])} ${f1(e[1])}" fill="none" stroke="#c8c8d6" stroke-width="3.5" stroke-linecap="round" stroke-linejoin="round"/><rect x="${f1(e[0] - 7)}" y="${f1(e[1] - 3)}" width="14" height="8" rx="2.5" fill="#c8c8d6" transform="rotate(28 ${f1(e[0])} ${f1(e[1])})"/></g>`; }
    // the energy meter: a screen standing at the back of its box, the bars and the words in it
    { const r = METERSCR; s += screenAt(r, '#5dff8a') + `<g id="dbMeter"></g><text x="${f1(r.x + 9)}" y="${f1(r.y + 13)}" font-family="Fr" font-size="11" fill="#5dff8a" letter-spacing="1.6">ENERGY</text><text id="dbBand" x="${f1(r.x + r.w - 9)}" y="${f1(r.y + 13)}" text-anchor="end" font-family="Fr" font-size="11" fill="#fff" letter-spacing="1"></text>`;
      BT.mx = r.x + 9; BT.mw = (r.w - 18) / 16; BT.my = r.y + r.h - 5; }
    { const t = PJ(1040, 58), l = PJ(1040, 100); s += `<text x="${f1(t[0])}" y="${f1(t[1] + 6)}" text-anchor="middle" font-family="Fr" font-size="17" fill="#5dff8a" letter-spacing="1.5">BASS</text><ellipse id="dbDropLed" cx="${f1(l[0])}" cy="${f1(l[1])}" rx="5" ry="3.5" fill="#2a3a2a"/>`; }
    // the BASS knob: a cylinder (its side, then its face seen at the slant)
    s += `<g id="dbTicks"></g><path d="M${f1(KNOB.x - KNOB.rx)} ${f1(KNOB.y)}V${f1(KNOB.y + KNOB.side)}A${f1(KNOB.rx)} ${f1(KNOB.ry)} 0 0 0 ${f1(KNOB.x + KNOB.rx)} ${f1(KNOB.y + KNOB.side)}V${f1(KNOB.y)}Z" fill="#14121e" stroke="#000" stroke-width="1.5"/>`;
    s += `<g transform="translate(${f1(KNOB.x)} ${f1(KNOB.y)}) scale(${(KNOB.rx / 27).toFixed(4)} ${(KNOB.ry / 27).toFixed(4)})"><g id="dbKnob"><circle r="27" fill="url(#dbKnob)" stroke="#000" stroke-width="2"/>`;
    for (let i = 0; i < 12; i++) s += `<path d="M0 -25V-20" stroke="#000" stroke-opacity=".5" stroke-width="2" transform="rotate(${i * 30})"/>`;
    s += `<path d="M0 -6V-21" stroke="#5dff8a" stroke-width="4" stroke-linecap="round"/></g></g>`;
    // the prompts' rings, the tips' hand
    s += `<g id="dbRings"></g><g id="dbFlash"></g>`;
    booth.innerHTML = `<svg xmlns="${NS}" viewBox="0 0 1170 540">${s}</svg>`;
    BT.scr = booth.querySelector('#dbScreen'); BT.keys = booth.querySelector('#dbKeys');
    BT.pads = PADS.map((p, i) => booth.querySelector('#dbPad' + i).children[1]); BT.fL = booth.querySelector('#dbfaderL'); BT.fR = booth.querySelector('#dbfaderR'); BT.xf = booth.querySelector('#dbxf');
    BT.rec = booth.querySelector('#dbRec'); BT.label = booth.querySelector('#dbLabel'); BT.meter = booth.querySelector('#dbMeter'); BT.knob = booth.querySelector('#dbKnob'); BT.ticks = booth.querySelector('#dbTicks');
    BT.rings = booth.querySelector('#dbRings'); BT.flash = booth.querySelector('#dbFlash'); BT.led = booth.querySelector('#dbDropLed'); BT.eq = [];
    BT.leds = [...booth.querySelector('#dbLeds').children]; BT.band = booth.querySelector('#dbBand');
    for (let i = 0; i < 16; i++) { const x = BT.mx + i * BT.mw, h = 4 + i * 1.15; BT.meter.insertAdjacentHTML('beforeend', `<rect x="${f1(x)}" y="${f1(BT.my - h)}" width="${f1(BT.mw - 2.4)}" height="${f1(h)}" rx="1.5" fill="hsl(${130 - i * 14} 95% 58%)" opacity=".15"/>`); }
    BT.bars = [...BT.meter.children];
    for (let i = 0; i < 11; i++) { const a = (-135 + i * 27) * Math.PI / 180; BT.ticks.insertAdjacentHTML('beforeend', `<ellipse cx="${f1(KNOB.x + Math.sin(a) * (KNOB.rx + 9))}" cy="${f1(KNOB.y - Math.cos(a) * (KNOB.ry + 6))}" rx="2.6" ry="2" fill="#5dff8a" opacity=".2"/>`); }
    BT.tick = [...BT.ticks.children];
    BT.k = ''; buildButtons(); drawList();
  }
  const BT = {};
  // the soundtrack's buttons (the arrows, PLAY, the screen: the difficulty): real buttons over the table
  const bks = {};
  function buildButtons() {
    if (bks.play) return;
    const mk = (id, r, pad, label, fn) => { const b = $('button', 'bk', booth); b.style.cssText = `left:${f1(r.x - pad)}px;top:${f1(r.y - pad)}px;width:${f1(r.w + 2 * pad)}px;height:${f1(r.h + 2 * pad)}px`; b.setAttribute('aria-label', label); b.onclick = e => { e.stopPropagation(); M.on(); fn(); }; bks[id] = b; return b; };
    mk('prev', PREVBOX, 2, 'Previous track', () => pickTrack((track + 3) % 4));
    mk('next', NEXTBOX, 2, 'Next track', () => pickTrack((track + 1) % 4));
    mk('play', PLAYBOX, 2, 'Play', () => playPressed());
    mk('diff', { x: TRACKSCR.x, y: TRACKSCR.y - 10, w: TRACKSCR.w, h: PREVBOX.y - 3 - (TRACKSCR.y - 10) }, 0, 'How hard', () => { if (mode === 'booth' && !blitz) { M.tap(); diffCard(); } });
    // the performance controls: pointers on the table (see "your fingers"), each in its hit box
    const ctlEl = (id, r, label) => { const d = $('div', 'ctl', booth); d.style.cssText += `left:${f1(r.x)}px;top:${f1(r.y)}px;width:${f1(r.w)}px;height:${f1(r.h)}px`; d.dataset.ctl = id; d.setAttribute('role', 'button'); d.setAttribute('aria-label', label); return d; };
    PADS.forEach((p, i) => ctlEl(p.id, p.hit, 'Pad ' + (i + 1)));
    ctlEl('faderL', FAD.faderL.hit, 'Arpeggio fader'); ctlEl('faderR', FAD.faderR.hit, 'Melody fader');
    ctlEl('xf', XF.hit, 'Crossfader');
    ctlEl('deck', { x: DECK.x - DECK.rx - 12, y: DECK.y - DECK.ry - 14, w: 2 * DECK.rx + 24, h: 2 * DECK.ry + 26 }, 'Turntable');
    ctlEl('bass', KNOB.hit, 'Bass knob');
  }
  // the soundtrack: its screen (the track and its stars, which of the four, the difficulty; in Blitz the mix's track),
  // the arrows, PLAY (ON AIR and the set's progress once playing)
  function drawList() {
    if (!BT.scr) return;
    const on = blitz && G ? G.segAt(Math.max(0, gt)).track : track, playing = (mode === 'play' || mode === 'tip') && G && !G.over, k = [on, diff, blitz, playing, mode === 'booth', tier, SAVE.stars[diff].join(), G ? G.round : 0].join('|');
    if (k === BT.k) return; BT.k = k;
    const T = R.TRACKS[on], c = T.col[0], r = TRACKSCR, st = SAVE.stars[diff][on] || 0, dc = blitz ? '#d63fb4' : ['#4cae5c', '#e7a21a', '#e0533d'][diff];
    const star = (x, y, f) => `<path transform="translate(${f1(x)} ${f1(y)}) scale(.5)" d="M0 -11L3.2 -3.6L11 -3.4L4.9 1.6L7 9.4L0 4.9L-7 9.4L-4.9 1.6L-11 -3.4L-3.2 -3.6Z" fill="${f ? '#ffd23f' : '#4a3d6e'}"/>`;
    const pw = blitz ? 52 : mode === 'booth' ? 78 : 66, px = r.x + r.w - pw - 6;
    BT.scr.innerHTML = `<text x="${f1(r.x + 9)}" y="${f1(r.y + 13)}" font-family="Fr" font-size="11" fill="#5ff0ff" letter-spacing="1.6">${blitz ? 'DJ BLITZ · TRACK ' + ((G ? G.round : 0) + 1) : 'SOUNDTRACK'}</text>` +
      `<path d="${rr(px, r.y + 4, pw, 13, 6.5)}" fill="${dc}"/><text x="${f1(px + pw / 2 - (mode === 'booth' && !blitz ? 5 : 0))}" y="${f1(r.y + 14)}" text-anchor="middle" font-family="Fr" font-size="10" fill="#fff" letter-spacing=".8">${blitz ? 'BLITZ' : R.DIFF_NAME[diff]}</text>${mode === 'booth' && !blitz ? `<path d="M${f1(px + pw - 13)} ${f1(r.y + 8.5)}l3.5 4 3.5-4" stroke="#fff" stroke-width="1.8" fill="none"/>` : ''}` +
      `<text x="${f1(r.x + 9)}" y="${f1(r.y + 33)}" font-family="Fr" font-size="16" fill="${c}" letter-spacing=".8">${T.name.toUpperCase()}</text>` +
      (playing ? `<g transform="translate(${f1(r.x + r.w - 52)} ${f1(r.y + 34)})" fill="${c}"><rect x="0" width="3" height="8" y="-8"/><rect x="4.5" width="3" height="12" y="-12"/><rect x="9" width="3" height="6" y="-6"/></g>` : '') +
      (blitz ? '' : [0, 1, 2].map(j => star(r.x + r.w - 34 + j * 11, r.y + 29, j < st)).join('')) +
      R.TRACKS.map((_, i) => `<circle cx="${f1(r.x + r.w / 2 - 15 + i * 10)}" cy="${f1(r.y + r.h - 3.5)}" r="2" fill="${i === on ? c : '#4a3d6e'}"/>`).join('');
    const live = mode === 'booth', pc = live ? '#5dff8a' : '#ff5fd0', P = PLAYBOX, cx = P.x + P.w / 2, ak = (b, dir) => key(b, '#3fe0ff', live ? 0.18 : 0.06) + `<path d="M${f1(b.x + b.w / 2 + 7 * dir)} ${f1(b.y + b.h / 2 - 11)}L${f1(b.x + b.w / 2 - 8 * dir)} ${f1(b.y + b.h / 2)}L${f1(b.x + b.w / 2 + 7 * dir)} ${f1(b.y + b.h / 2 + 11)}Z" fill="#3fe0ff" opacity="${live ? 1 : 0.35}"/>`;
    BT.keys.innerHTML = ak(PREVBOX, 1) + ak(NEXTBOX, -1) + key(P, pc, live ? 0.22 : 0.12) +
      (live ? `<path id="dbTri" d="M${f1(cx - 40)} ${f1(P.y + P.h / 2 - 12)}L${f1(cx - 18)} ${f1(P.y + P.h / 2)}L${f1(cx - 40)} ${f1(P.y + P.h / 2 + 12)}Z" fill="${pc}"/><text x="${f1(cx + 12)}" y="${f1(P.y + P.h / 2 + 7)}" text-anchor="middle" font-family="Fr" font-size="21" fill="#fff" letter-spacing="1.5">PLAY</text>`
        : `<text x="${f1(cx)}" y="${f1(P.y + 22)}" text-anchor="middle" font-family="Fr" font-size="14" fill="#fff" letter-spacing="1">${blitz ? 'TRACK ' + ((G ? G.round : 0) + 1) : 'ON AIR'}</text><rect x="${f1(P.x + 12)}" y="${f1(P.y + P.h - 18)}" width="${f1(P.w - 24)}" height="8" rx="4" fill="#05030c"/><rect id="dbProg" x="${f1(P.x + 12)}" y="${f1(P.y + P.h - 18)}" width="0" height="8" rx="4" fill="${pc}"/>`);
    bks.prev.disabled = bks.next.disabled = bks.play.disabled = !live; bks.diff.disabled = !live || blitz;
    BT.label.setAttribute('fill', c);
  }

  // ---- the squishies ---------------------------------------------------------------------------------------------------------
  const CR = {};
  function creature(key) {
    if (CR[key]) return CR[key];
    const el = $('div', 'cr', crl); el.innerHTML = '<div></div>'; el.style.visibility = 'hidden'; el.dataset.key = key;
    let rig = null; try { rig = window.RiveRig.mount(el.lastChild, key, { fidgets: false, look: 3 }); } catch (e) { console.warn('rig', key, e); }
    return (CR[key] = { key, el, rig, x: 0, y: 0, s: 120, st: '', pop: 0, trip: 0, until: 0, slot: 0 });
  }
  const ext = (c, o) => { try { c.rig && c.rig.ext(o); } catch (e) { /* none */ } };
  const playMove = (c, m) => { if (c.st === m) return; c.st = m; try { c.rig && c.rig.play(m); } catch (e) { /* none */ } };
  function drawC(c, dx, dy, k) { const s = c.s * (k || 1), ox = c.x - s / 2 + (dx || 0), oy = c.y - 0.93 * s + (dy || 0); c.el.style.transform = `translate(${f1(ox)}px,${f1(oy)}px) scale(${(s / 100).toFixed(4)})`; }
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
    for (const k in CR) CR[k].el.style.visibility = 'hidden';
    const sl = vSlots(keys.length); vReach = sl.reduce((a, p) => Math.max(a, Math.abs(p.x - VP.x)), 0);
    DANCERS = keys.map((k, i) => { const c = creature(k); c.x = sl[i].x; c.y = sl[i].y; c.s = sl[i].s; c.slot = i; c.el.style.visibility = ''; c.st = ''; return c; });
    // (the back ones behind the front ones)
    DANCERS.slice().sort((a, b) => a.y - b.y).forEach(c => crl.appendChild(c.el));
    // the rings
    ringL.innerHTML = `<defs>${PCOL.map((c, i) => `<radialGradient id="dbRg${i}"><stop offset=".55" stop-color="${c}" stop-opacity="0"/><stop offset=".9" stop-color="${c}" stop-opacity=".55"/><stop offset="1" stop-color="${c}" stop-opacity="0"/></radialGradient>`).join('')}</defs>` +
      DANCERS.map((c, i) => `<g data-i="${i}"><ellipse rx="${f1(c.s * 0.46)}" ry="${f1(c.s * 0.13)}" fill="url(#dbRg${i})"/><ellipse class="rg" rx="${f1(c.s * 0.38)}" ry="${f1(c.s * 0.1)}" fill="none" stroke="${PCOL[i]}" stroke-width="3"/><g class="fp"></g></g>`).join('');
    DANCERS.forEach((c, i) => { c.ring = ringL.children[i + 1]; c.rg = c.ring.querySelector('.rg'); c.fp = c.ring.querySelector('.fp'); });
    setCrowd();
  }

  // ---- the crowd: the player's other squishies (the user, 2026-12-02: owned and not dancing, at most 20, picked at random
  // when there are more; then "the crowd looks like they are hovering, and they look like simple PNG pictures"). They
  // stand on the floor behind the V in rows of one depth each (a row is level on the screen: the floor's lines of equal
  // depth are), the front row filled first, packed so a row hides the legs of the one behind; each with a soft contact
  // shadow. No live rigs: each is drawn from its own rig once, as a sheet of frames (8 of its dance, 4 of its arms-up
  // "happy"), and the sheet is played, each at its own speed and offset, with a jump on the beat that lands on the same
  // spot, squash and stretch, a sway, arms up at WILD.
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
      const p = spots[i], el = $('div', 'cw', crowdL), sh = document.createElementNS(NS, 'ellipse');
      sh.setAttribute('rx', f1(p.s * 0.37)); sh.setAttribute('ry', f1(p.s * 0.09)); sh.setAttribute('fill', 'url(#dbCs)'); crowdShadow.appendChild(sh);
      // (lit as the scene: their own colours, a little darker each row back; the stage lights wash over them from above)
      el.style.filter = ROW_LIGHT[p.r] < 1 ? `brightness(${ROW_LIGHT[p.r]})` : '';
      wantStill(k, true);
      return { key: k, x: p.x, y: p.y, s: p.s, row: p.r, el, sh, sheet: '', foot: 0, fr: -1, ph: Math.random(), sp: 0.8 + Math.random() * 0.45, lag: Math.random() * 0.22, sway: Math.random() * 6.28, hop: Math.random() < 0.5 ? 0 : 1 };
    });
    CROWD.slice().sort((a, b) => a.y - b.y).forEach(c => crowdL.appendChild(c.el));
  }

  // ---- stills and sheets: each squishy drawn once from its own rig (the pick card's portraits; the crowd's frames) ---------------
  const STILL = {}, stillQ = [], SHEET_N = 12, SHEET_DANCE = 8, FRAME = 180;
  let stillWorkers = 0;
  function wantStill(key, up) {
    const s = STILL[key] || (STILL[key] = {});
    if (s.rest && (!up || s.sheet)) return;
    const q = stillQ.find(j => j.key === key);
    if (q) { q.up = q.up || up; if (up) { stillQ.splice(stillQ.indexOf(q), 1); stillQ.unshift(q); } return; }
    if (s.busy) { s.wantUp = s.wantUp || up; return; }
    (up ? stillQ.unshift.bind(stillQ) : stillQ.push.bind(stillQ))({ key, up });
    // (up to four at once; each takes its job before its first wait)
    for (let i = 0; i < 4 && stillWorkers < 4 && stillQ.length; i++) { stillWorkers++; studio(); }
  }
  const frames = n => new Promise(r => { const f = () => (--n <= 0 ? r() : requestAnimationFrame(f)); requestAnimationFrame(f); });
  const wait = ms => new Promise(r => setTimeout(r, ms));
  // the rig as drawn now, into a canvas (size px; its 0-100 box with a margin: viewBox -15 -20 130 130)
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
          if (job.up || s.wantUp) {
            // the sheet: 8 frames of its dance (from 0.35 s in, 0.14 s apart), then 4 of "happy" (arms up)
            const sheet = document.createElement('canvas'); sheet.width = FRAME * SHEET_N; sheet.height = FRAME; const sx = sheet.getContext('2d');
            try { rig.ext({ smile: 0.45 }); rig.play('dance'); } catch (e) { /* none */ }
            await wait(350);
            for (let i = 0; i < SHEET_DANCE; i++) { const t0 = performance.now(); sx.drawImage(await snap(svg, FRAME), i * FRAME, 0); await wait(Math.max(0, 140 - (performance.now() - t0))); }
            try { rig.ext({ smile: 0.65 }); rig.play('happy'); } catch (e) { /* none */ }
            await wait(160);
            for (let i = SHEET_DANCE; i < SHEET_N; i++) { const t0 = performance.now(); sx.drawImage(await snap(svg, FRAME), i * FRAME, 0); await wait(Math.max(0, 110 - (performance.now() - t0))); }
            s.sheet = await toURL(sheet);
          }
        }
        try { rig.destroy(); } catch (e) { /* none */ }
      } catch (e) { console.warn('still', job.key, e); }
      host.remove(); s.busy = false;
      if (s.wantUp && !s.sheet) { s.wantUp = false; stillQ.unshift({ key: job.key, up: true }); }
      stillDone();
    }
    stillWorkers--;
  }
  // (the pick card shows the portraits as they come)
  let stillRedraw = 0;
  function stillDone() { if (mode === 'pick' && !stillRedraw) stillRedraw = setTimeout(() => { stillRedraw = 0; if (mode === 'pick') drawPick(); }, 250); }

  // ---- the game ------------------------------------------------------------------------------------------------------------------
  let mode = 'pick', tier = 3, picks = null, diff = clamp(SAVE.diff | 0, 0, 2), track = clamp(SAVE.track | 0, 0, 3), blitz = false;
  let G = null, t0 = 0, gt = 0, clock = null, endAt = 0, run = 0, before = {}, result0 = null, popN = 0, beatPrev = -1, hold = null, tipNow = null, xfPos = 0, wildSince = 0;
  const fader = { faderL: 0, faderR: 0 };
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
  // the set's clock: the music's (what's heard), else the page's
  function nowSet() {
    if (clock.audio) return M.heard() - t0;
    return clock.paused != null ? clock.paused : (performance.now() - clock.base) / 1000;
  }
  function begin(opts) {
    run++; blitz = !!opts.blitz; if (!blitz) { track = opts.track == null ? track : opts.track; diff = opts.diff == null ? diff : opts.diff; SAVE.track = track; SAVE.diff = diff; save(); }
    G = new R.Game(blitz ? { blitz: true, seed: Date.now() % 100000 } : { track, diff, seed: 1 + track * 10 + diff });
    mode = 'play'; endAt = 0; popN = 0; beatPrev = -1; hold = null; tipNow = null; xfPos = 0; fader.faderL = fader.faderR = 0; wildSince = 0; clearFx();
    const A = M.on(); clock = { audio: !!A, base: performance.now() + 250, paused: null };
    if (A) { t0 = A.currentTime + 0.3 - (opts.at || 0); M.start(G, t0); } else { clock.audio = false; clock.base = performance.now() + 300 - (opts.at || 0) * 1000; }
    before = {}; for (const c of DANCERS) before[c.key] = FUN[c.key];
    setCrowd(); show(null); drawList();
    banner(blitz ? 'DJ BLITZ!' : R.TRACKS[track].name.toUpperCase(), blitz ? 'The mix never stops!' : 'Get ready...', 1.8);
  }
  function playPressed() { if (mode !== 'booth') return; M.tap(); begin({ track, diff }); }
  function pickTrack(i) { if (mode !== 'booth') return; track = i; SAVE.track = i; save(); M.preview(M.ORDER[i]); drawList(); }
  // what just happened in the set: the sounds, the booth, the squad, the crowd
  function onEvents(evs) {
    for (const e of evs) {
      if (e.type === 'hit') {
        const p = e.p, at = ctlAt(p.ctl);
        if (p.kind === 'pad') M.pad(+p.ctl[3]);
        if (p.kind === 'fader') { M.fader(p.ctl, p.dir === 'up'); fader[p.ctl] = p.dir === 'up' ? 1 : 0; }
        if (p.kind === 'xf') { M.cross(p.dir === 'right'); xfPos = p.dir === 'right' ? 1 : 0; }
        if (p.kind === 'drop') { M.drop(true, t0 + p.t, G.segs[p.seg].spb); dropHit(); }
        word(e.j === 'perfect' ? 'PERFECT!' : e.j === 'great' ? 'GREAT!' : 'OK', at.x, at.y - 46, e.j === 'perfect' ? '#ffd84a' : e.j === 'great' ? '#5ff0ff' : '#ffffff', e.j === 'perfect' ? 30 : 26);
        flashCtl(p.ctl, 1); sparks(at.x, at.y, e.j === 'perfect' ? 10 : 5, CTL_COL[p.ctl]);
        // a dancer answers each good one, in turn
        if (DANCERS.length && e.j !== 'ok') { const c = DANCERS[popN++ % DANCERS.length]; c.pop = 1; footSplash(c); }
        if (G.combo && G.combo % 10 === 0) { M.cheer(0.7); banner('×' + G.combo + ' COMBO!', '', 1); }
      } else if (e.type === 'miss') {
        const p = e.p, at = ctlAt(p.ctl);
        word(e.why === 'wrong' ? 'WRONG WAY' : e.why === 'tap' ? (p.kind === 'scratch' ? 'RUB IT!' : p.kind === 'drop' ? 'TURN IT!' : 'SLIDE IT!') : 'MISS', at.x, at.y - 46, '#ff8a9a', 24);
        M.miss(); flashCtl(p.ctl, -1);
        if (p.kind === 'fader') { fader[p.ctl] = p.dir === 'up' ? 1 : 0; M.fader(p.ctl, p.dir === 'up'); }   // (the fader goes anyway: the music doesn't stall on a miss)
        if (p.kind === 'xf') { xfPos = p.dir === 'right' ? 1 : 0; M.cross(p.dir === 'right'); }
        if (p.kind === 'drop') { M.drop(false, t0 + p.t, G.segs[p.seg].spb); banner('THE DROP FIZZLED', 'Turn the BASS knob on the drop!', 1.4); }
        if (DANCERS.length) { const c = DANCERS[Math.floor(Math.random() * DANCERS.length)]; c.trip = 1; ext(c, { frown: 0.5, smile: 0 }); setTimeout(() => ext(c, { frown: 0, smile: 0.4 }), 700); }
      } else if (e.type === 'stray') { M.stray(); }
      else if (e.type === 'band') {
        const up = ['low', 'groove', 'hype', 'wild'].indexOf(e.to) > ['low', 'groove', 'hype', 'wild'].indexOf(e.from);
        if (up && e.to === 'wild') { banner('THE CROWD GOES WILD!', '', 1.3); M.cheer(1.2); wildSince = gt; }
        else if (up && e.to === 'hype') banner('HYPED!', '', 0.9);
        else if (!up && e.to === 'low') banner('KEEP THE ENERGY UP!', 'Hit the glowing controls on the beat', 1.4);
      } else if (e.type === 'seg') { drawList(); }
      else if (e.type === 'fizzle') { M.windDown(); M.sad(); banner('THE PARTY FIZZLED...', blitz ? '' : 'The crowd ran out of energy', 2); endAt = performance.now() + 2200; for (const c of DANCERS) { playMove(c, 'idle'); ext(c, { frown: 0.6, smile: 0 }); } }
      else if (e.type === 'end') { M.cheer(1.6); endAt = performance.now() + 2600; banner(G.stars() === 3 ? 'WHAT A SET!' : 'NICE SET!', '', 2); for (const c of DANCERS) { c.st = ''; playMove(c, 'happy'); } }
    }
  }
  function dropHit() {
    banner('BASS DROP!', '', 1.2); M.cheer(1.4); strobeT = 1;
    for (const c of DANCERS) { c.pop = 1; c.until = 0; playMove(c, 'hop'); }
    for (let i = 0; i < 40; i++) confetto();
  }

  // ---- your fingers: the pads, the faders, the crossfader, the record, the knob ---------------------------------------------------
  const toStage = e => { const r = S.getBoundingClientRect(), k = r.width / 1170; return [(e.clientX - r.left) / k, (e.clientY - r.top) / k]; };
  // the set's time a touch happened (its event's stamp: a busy frame doesn't make it late)
  const touchT = e => nowSet() - Math.max(0, Math.min(0.1, (performance.now() - (e.timeStamp || performance.now())) / 1000));
  const TOUCH = new Map();
  booth.addEventListener('pointerdown', e => {
    const el = e.target.closest('.ctl'); if (!el) return;
    e.preventDefault(); M.on(); const ctl = el.dataset.ctl, [x, y] = toStage(e);
    if (mode === 'tip') { resumeTip(); return; }
    if (mode !== 'play' || !G || G.over) { idleTouch(ctl); return; }
    const t = touchT(e);
    try { el.setPointerCapture(e.pointerId); } catch (er) { /* none */ }
    if (ctl.startsWith('pad')) { const ev = G.input(ctl, t, null); onEvents(G.events); if (ev && ev.type === 'stray') { M.pad(+ctl[3]); flashCtl(ctl, 0.4); } return; }
    TOUCH.set(e.pointerId, { ctl, x0: x, y0: y, x, y, t, path: 0, done: false, ang: Math.atan2(y - KNOB.y, x - KNOB.x), turn: 0, lt: performance.now() });
    if (ctl === 'deck') M.scratchStart();
  });
  booth.addEventListener('pointermove', e => {
    const T = TOUCH.get(e.pointerId); if (!T) return;
    const [x, y] = toStage(e), dx = x - T.x, dy = y - T.y, now = performance.now(), dt = Math.max(1, now - T.lt) / 1000;
    T.path += Math.hypot(dx, dy); T.x = x; T.y = y; T.lt = now;
    if (T.ctl === 'deck') { const a0 = Math.atan2(y - dy - DECK.y, x - dx - DECK.x), a1 = Math.atan2(y - DECK.y, x - DECK.x); let da = a1 - a0; if (da > Math.PI) da -= 2 * Math.PI; if (da < -Math.PI) da += 2 * Math.PI; recSpin += da; M.scratch(da / dt * 180); }
    if (T.ctl === 'bass') { const a = Math.atan2(y - KNOB.y, x - KNOB.x); let da = a - T.ang; if (da > Math.PI) da -= 2 * Math.PI; if (da < -Math.PI) da += 2 * Math.PI; T.ang = a; T.turn += da; knobTurn = clamp(knobTurn + da, -0.2, 2.4); }
    if (T.ctl === 'faderL' || T.ctl === 'faderR') { const F = FAD[T.ctl]; fader[T.ctl] = clamp((F.y1 - y) / (F.y1 - F.y0), 0, 1); }
    if (T.ctl === 'xf') xfPos = clamp((x - XF.x0) / (XF.x1 - XF.x0), 0, 1);
    if (T.done || mode !== 'play' || !G || G.over) return;
    let how = null;
    if ((T.ctl === 'faderL' || T.ctl === 'faderR') && Math.abs(y - T.y0) >= 14) how = y < T.y0 ? 'up' : 'down';
    if (T.ctl === 'xf' && Math.abs(x - T.x0) >= 16) how = x > T.x0 ? 'right' : 'left';
    if (T.ctl === 'deck' && T.path >= 24) how = 'scratch';
    if (T.ctl === 'bass' && (Math.abs(T.turn) >= 0.5 || T.path >= 26)) { how = 'twist'; M.knob(); }
    if (how) { T.done = true; const ev = G.input(T.ctl, T.t, how); onEvents(G.events); if (ev && ev.type === 'stray') { if (T.ctl.startsWith('fader')) M.swoosh(how === 'up'); else if (T.ctl === 'xf') M.swish(how === 'right'); } else if (ev && ev.type === 'hit') { if (T.ctl.startsWith('fader')) M.swoosh(how === 'up'); if (T.ctl === 'xf') M.swish(how === 'right'); } }
  });
  const up = e => {
    const T = TOUCH.get(e.pointerId); if (!T) return; TOUCH.delete(e.pointerId);
    if (T.ctl === 'deck') M.scratchEnd();
    if (!T.done && mode === 'play' && G && !G.over && T.path < 6) { G.input(T.ctl, T.t, null); onEvents(G.events); }
  };
  booth.addEventListener('pointerup', up); booth.addEventListener('pointercancel', up);
  // (at the booth before PLAY the controls just make their sounds)
  function idleTouch(ctl) { if (ctl.startsWith('pad')) { M.pad(+ctl[3]); flashCtl(ctl, 0.6); } else if (ctl === 'deck') { M.scratchStart(); setTimeout(() => M.scratchEnd(), 160); M.scratch(600); } else if (ctl === 'bass') M.knob(); if (mode === 'booth') pulsePlay = 1; }
  // the keyboard: 1-4 the pads, Q / A the arpeggio fader, P / L the melody fader, the arrows the crossfader, space the record,
  // enter the BASS knob
  addEventListener('keydown', e => {
    if (e.repeat) return;
    if (mode === 'tip' && (e.key === ' ' || e.key === 'Enter')) { resumeTip(); e.preventDefault(); return; }
    if (mode !== 'play' || !G || G.over) return;
    const k = e.key.toLowerCase(), map = { 1: ['pad0'], 2: ['pad1'], 3: ['pad2'], 4: ['pad3'], q: ['faderL', 'up'], a: ['faderL', 'down'], p: ['faderR', 'up'], l: ['faderR', 'down'], arrowleft: ['xf', 'left'], arrowright: ['xf', 'right'], ' ': ['deck', 'scratch'], enter: ['bass', 'twist'] }[k];
    if (!map) return; e.preventDefault();
    const [ctl, how] = map; G.input(ctl, nowSet(), how || null); onEvents(G.events);
    if (ctl.startsWith('pad') && G.events[0] && G.events[0].type === 'stray') M.pad(+ctl[3]);
    if (ctl === 'deck') { M.scratchStart(); M.scratch(700); setTimeout(() => M.scratchEnd(), 180); recSpin += 1.2; }
    if (ctl === 'bass') { M.knob(); knobTurn = 1.6; }
  });

  // ---- first-time tips: the set waits, the control glows, a hand shows the move ----------------------------------------------------
  const tipb = $('div', '', S); tipb.id = 'tipb';
  function checkTips() {
    if (!G || G.over || tipNow) return;
    for (const p of G.live(gt)) {
      const k = p.kind; if (SEEN[k]) continue;
      if (p.t - gt > p.lead * 0.8) continue;
      tipNow = { k, p }; SEEN[k] = 1; store('dropbeat.tips', SEEN);
      pauseSet(); mode = 'tip'; showTip(k, p); return;
    }
  }
  function pauseSet() { if (clock.audio) { try { M.on().suspend(); } catch (e) { /* none */ } } else clock.paused = nowSet(); }
  function resumeSet() { if (clock.audio) { try { M.on().resume(); } catch (e) { /* none */ } } else if (clock.paused != null) { clock.base = performance.now() - clock.paused * 1000; clock.paused = null; } }
  function showTip(k, p) {
    const at = ctlAt(p.ctl), w = 330, x = clamp(at.x - w / 2, 14, 1170 - w - 14), y = (p.ctl === 'deck' ? DECK.y - DECK.ry - 30 : p.ctl === 'bass' ? KNOB.y - 40 : at.y - 34) - 112;
    const hand = { pad: 'tap', fader: p.dir === 'up' ? 'up' : 'down', xf: p.dir === 'right' ? 'right' : 'left', scratch: 'rub', drop: 'twist' }[k];
    tipb.className = 'on'; tipb.style.cssText = `left:${x}px;top:${y}px;width:${w}px`;
    tipb.innerHTML = `<div style="position:relative;background:#fffaf0;border:4px solid #6e3c1b;border-radius:22px;box-shadow:inset 0 0 0 3px #fff,0 8px 0 #6e3c1b,0 0 30px ${CTL_COL[p.ctl]};padding:12px 16px 12px;text-align:center;font:800 17px/1.3 Nu,sans-serif;color:#5a3320">
      ${TIP[k]}<div style="margin-top:8px;font:700 14px/1 Fr,sans-serif;color:#b0369a;letter-spacing:.5px">TAP TO PLAY ON</div>
      <svg width="30" height="18" style="position:absolute;left:${f1(clamp(at.x - x - 15, 20, w - 50))}px;bottom:-18px"><path d="M0 0L15 16L30 0Z" fill="#6e3c1b"/><path d="M5 0L15 11L25 0Z" fill="#fffaf0"/></svg></div>`;
    hand0 = { kind: hand, ctl: p.ctl, t: 0 };
  }
  let hand0 = null;
  function resumeTip() { if (mode !== 'tip') return; tipb.className = ''; tipb.innerHTML = ''; hand0 = null; mode = 'play'; tipNow = null; resumeSet(); }
  tipb.addEventListener('pointerdown', e => { e.preventDefault(); e.stopPropagation(); resumeTip(); });
  S.addEventListener('pointerdown', e => { if (mode === 'tip' && !e.target.closest('button')) { e.preventDefault(); resumeTip(); } });
  // the page hidden mid-set (a call, another app): the set waits, as on a tip
  document.addEventListener('visibilitychange', () => {
    if (!document.hidden || mode !== 'play' || !G || G.over) return;
    pauseSet(); mode = 'tip'; tipNow = { k: 'pause' }; tipb.className = 'on'; tipb.style.cssText = 'left:420px;top:170px;width:330px';
    tipb.innerHTML = `<div style="background:#fffaf0;border:4px solid #6e3c1b;border-radius:22px;box-shadow:inset 0 0 0 3px #fff,0 8px 0 #6e3c1b;padding:14px 16px;text-align:center;font:700 26px/1.2 Fr,sans-serif;color:#6e3c1b">Paused<div style="margin-top:8px;font:700 14px/1 Fr,sans-serif;color:#b0369a;letter-spacing:.5px">TAP TO PLAY ON</div></div>`;
  });

  // ---- particles, words, banners -----------------------------------------------------------------------------------------------
  const PARTS = [], WORDS = []; let BAN = null, strobeT = 0, recSpin = 0, knobTurn = 0, pulsePlay = 0;
  function clearFx() { PARTS.length = 0; WORDS.length = 0; sparkG.innerHTML = ''; wordG.innerHTML = ''; bannerG.innerHTML = ''; BAN = null; for (const k in FLASH) delete FLASH[k]; }
  function sparks(x, y, n, col) { for (let i = 0; i < n && PARTS.length < 160; i++) PARTS.push({ kind: 'spark', x, y, vx: (Math.random() - 0.5) * 320, vy: -120 - Math.random() * 220, t: 0, life: 0.6 + Math.random() * 0.3, r: 3 + Math.random() * 4, col }); }
  function confetto() { if (PARTS.length > 220) return; const C = R.TRACKS[G ? G.segAt(Math.max(0, gt)).track : track].col; PARTS.push({ kind: 'conf', x: Math.random() * 1170, y: -20 - Math.random() * 120, vx: (Math.random() - 0.5) * 60, vy: 90 + Math.random() * 90, t: 0, life: 4, r: 5 + Math.random() * 4, rot: Math.random() * 360, vr: (Math.random() - 0.5) * 600, col: C[Math.floor(Math.random() * 3)] }); }
  function footSplash(c) { for (let i = 0; i < 6 && PARTS.length < 200; i++) { const a = Math.PI + Math.random() * Math.PI; PARTS.push({ kind: 'flame', x: c.x + Math.cos(a) * c.s * 0.3, y: c.y + 4, vx: Math.cos(a) * 60, vy: -60 - Math.random() * 80, t: 0, life: 0.5, r: 6, col: PCOL[c.slot] }); } }
  function word(text, x, y, col, size) { const X = clamp(x, 80, 1090); for (let i = WORDS.length - 1; i >= 0; i--) if (Math.abs(WORDS[i].x - X) < 190 && Math.abs(WORDS[i].y - y) < 40) WORDS.splice(i, 1); WORDS.push({ text, x: X, y, col, size, t: 0 }); if (WORDS.length > 6) WORDS.shift(); }
  function banner(text, sub, dur) { BAN = { text, sub, t: 0, dur }; }
  const FLASH = {};
  function flashCtl(ctl, v) { FLASH[ctl] = v; }
  function stepFx(dt) {
    let h = '';
    for (let i = PARTS.length - 1; i >= 0; i--) {
      const p = PARTS[i]; p.t += dt; if (p.t >= p.life || p.y > 560) { PARTS.splice(i, 1); continue; }
      p.x += p.vx * dt; p.y += p.vy * dt; const a = 1 - p.t / p.life;
      if (p.kind === 'spark') { p.vy += 500 * dt; h += `<circle cx="${f1(p.x)}" cy="${f1(p.y)}" r="${f1(p.r * a + 1)}" fill="${p.col}" opacity="${a.toFixed(2)}"/>`; }
      else if (p.kind === 'flame') { p.vy += 120 * dt; h += `<ellipse cx="${f1(p.x)}" cy="${f1(p.y)}" rx="${f1(p.r * a + 1)}" ry="${f1(p.r * 1.8 * a + 1)}" fill="${p.col}" opacity="${(a * 0.9).toFixed(2)}"/>`; }
      else { p.rot += p.vr * dt; p.x += Math.sin(p.t * 3 + p.r) * 30 * dt; h += `<rect x="${f1(p.x - p.r / 2)}" y="${f1(p.y - p.r / 4)}" width="${f1(p.r)}" height="${f1(p.r / 2)}" fill="${p.col}" transform="rotate(${p.rot.toFixed(0)} ${f1(p.x)} ${f1(p.y)})" opacity="${Math.min(1, a * 3).toFixed(2)}"/>`; }
    }
    sparkG.innerHTML = h;
    let w = '';
    for (let i = WORDS.length - 1; i >= 0; i--) { const o = WORDS[i]; o.t += dt; if (o.t > 0.75) { WORDS.splice(i, 1); continue; } const u = o.t / 0.75, sc = o.t < 0.1 ? 0.6 + 4 * o.t : 1; w += `<text x="${f1(o.x)}" y="${f1(o.y - 30 * u)}" text-anchor="middle" font-family="Fr" font-size="${f1(o.size * sc)}" fill="${o.col}" stroke="#1a0b33" stroke-width="6" paint-order="stroke" opacity="${(1 - u * u).toFixed(2)}">${o.text}</text>`; }
    wordG.innerHTML = w;
    if (BAN) {
      BAN.t += dt; if (BAN.t > BAN.dur) { BAN = null; bannerG.innerHTML = ''; }
      else { const u = BAN.t / BAN.dur, sc = BAN.t < 0.15 ? 0.7 + 2 * BAN.t : 1, op = u > 0.8 ? (1 - u) * 5 : 1; bannerG.innerHTML = `<g transform="translate(585 92) scale(${sc.toFixed(3)})" opacity="${op.toFixed(2)}"><text text-anchor="middle" font-family="Fr" font-size="46" fill="#fff" stroke="#2a1250" stroke-width="12" paint-order="stroke" style="filter:drop-shadow(0 0 12px #ff5fd0)">${BAN.text}</text>${BAN.sub ? `<text y="34" text-anchor="middle" font-family="Nu" font-weight="800" font-size="19" fill="#fff" stroke="#2a1250" stroke-width="7" paint-order="stroke">${BAN.sub}</text>` : ''}</g>`; }
    }
  }

  // ---- buttons in the room: back, sound -----------------------------------------------------------------------------------------
  const orb = (x, y, html, label) => { const b = $('button', 'orb', S); b.style.left = x + 'px'; b.style.top = y + 'px'; b.setAttribute('aria-label', label); b.innerHTML = `<svg viewBox="0 0 62 66" width="62" height="66"><circle cx="31" cy="35" r="31" fill="#2a1250"/><circle cx="31" cy="31" r="31" fill="#4a2380"/><circle cx="31" cy="31" r="27.5" fill="#fff"/><circle cx="31" cy="31" r="24.5" fill="#d63fb4"/>${html}</svg>`; return b; };
  const bBack = orb(16, 14, '<path d="M36 20L25 31l11 11" stroke="#fff" stroke-width="5" fill="none" stroke-linecap="round" stroke-linejoin="round"/>', 'Back');
  const bSnd = orb(84, 14, '<path d="M19 26h6l8-7v24l-8-7h-6z" fill="#fff"/><path id="sw" d="M38 24a10 10 0 0 1 0 14M42 19a17 17 0 0 1 0 24" stroke="#fff" stroke-width="3.4" fill="none" stroke-linecap="round"/><path id="sx" d="M38 26l9 10M47 26l-9 10" stroke="#fff" stroke-width="3.4" stroke-linecap="round" style="display:none"/>', 'Sound on or off');
  bSnd.style.transform = 'scale(.8)'; bSnd.style.transformOrigin = '0 0';
  bSnd.onclick = () => { M.on(); M.mute(!M.muted); bSnd.querySelector('#sw').style.display = M.muted ? 'none' : ''; bSnd.querySelector('#sx').style.display = M.muted ? '' : 'none'; };
  bBack.onclick = () => { M.on(); M.tap(); back(); };
  function back() {
    if (mode === 'tip') resumeTip();
    if (mode === 'play' || mode === 'booth') { stopSet(); if (mode === 'play' || mode === 'booth') hub(); return; }
    if (mode === 'hub') { pickCard(); return; }
    if (mode === 'diff' || mode === 'blitzIntro' || mode === 'rules' || mode === 'result') { hub(); return; }
  }
  function stopSet() { run++; M.fadeOut(0.3); G = null; endAt = 0; TOUCH.clear(); M.scratchEnd(); }
  // the score and the combo, top right
  const hud = svgEl(30, S);

  // ---- the cards ----------------------------------------------------------------------------------------------------------------------
  const veil = $('div', 'veil', S), ttl = $('h1', '', S); ttl.id = 'ttl'; ttl.innerHTML = 'Drop the <em>Beat!</em><small>You’re the DJ! Keep the dance floor’s energy up and fill up the squad’s fun meter.</small>';
  const card = $('div', 'card', S);
  function show(html, opts) {
    const o = opts || {}; card.hidden = veil.hidden = !html; if (html) card.innerHTML = html;
    card.classList.toggle('wide', !!o.wide); veil.classList.toggle('full', !!o.wide);
    CAM.style.transform = html && !o.wide ? 'translateX(-300px)' : '';
    ttl.hidden = !(html && o.title); booth.classList.toggle('away', !!html);
    bBack.style.display = mode === 'pick' ? 'none' : '';
    hudKey = '';
  }
  // who's dancing: the squad with their fun meters (the least fun picked for you, at most six)
  function pickCard() {
    if (G) stopSet(); mode = 'pick'; blitz = false;
    const own = ownedKeys(); own.forEach(k => wantStill(k, false));
    if (picks) for (const k of [...picks]) if (own.indexOf(k) < 0) picks.delete(k);
    if (!picks || !picks.size) { const last = (SAVE.squad || []).filter(k => own.indexOf(k) >= 0); picks = new Set(last.length ? last : own.slice().sort((a, b) => FUN[a] - FUN[b]).slice(0, 6)); }
    lineUp([...picks].slice(0, 6)); idleDance();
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
      <div class="note" style="margin-top:4px">A sketch: in the app, your own room, squad and fun meters. <button class="lnk" data-bored>Bore them</button> · <button class="lnk" data-tips>Tips again</button></div>`, { title: true });
    const sq = card.querySelector('.squad'); if (sq) sq.scrollTop = top;
  }
  // the hub: REGULAR MODE and BLITZ MODE (Games/Shared/ModeHub)
  function hub() {
    if (G) stopSet(); mode = 'hub'; blitz = false; idleDance();
    const stars = SAVE.stars.reduce((a, r) => a + r.reduce((x, y) => x + y, 0), 0);
    const room = `background-image:url('${(window.DROP_ROOMS || {})[tier] || ''}')`;
    const mini = (n, col) => DANCERS.slice(0, n).map((c, i) => { const s = 64, x = 160 + (i - (n - 1) / 2) * 62; return `<svg viewBox="0 0 100 100" width="${s}" height="${s}" style="position:absolute;left:${x - s / 2}px;top:${118 - s * 0.93}px;width:${s}px;height:${s}px;overflow:visible">${(c.el.lastChild.querySelector('svg') || {}).innerHTML || ''}</svg>`; }).join('');
    const lasers = cols => `<svg viewBox="0 0 320 150"><rect width="320" height="150" fill="#1a0b33" opacity=".45"/>${[0, 1, 2, 3].map(i => `<path d="M${i % 2 ? 330 : -10} -10L${60 + i * 70} 150" stroke="${cols[i % 3]}" stroke-width="2.5" opacity=".45"/>`).join('')}<path d="M-10 132Q160 98 330 132" stroke="${cols[1]}" stroke-width="4" fill="none"/></svg>`;
    show(`<div class="hub"><h2 style="font-size:40px">DROP THE BEAT!</h2>
      <div class="plqs">
        <button class="plq" data-regular aria-label="Regular mode"><b>REGULAR MODE</b><div class="win"><i style="${room}"></i>${lasers(['#ff5fd0', '#3fe0ff', '#b06bff'])}${mini(Math.min(4, DANCERS.length), 0)}</div><span class="ln">★ ${stars} / 36 stars · fills the fun meter</span></button>
        <button class="plq" data-blitz aria-label="Blitz mode"><b>BLITZ MODE</b><div class="win"><i style="${room};filter:hue-rotate(40deg) saturate(1.3)"></i>${lasers(['#ffd23f', '#5dff8a', '#ff5f7e'])}<svg viewBox="0 0 320 150"><path d="M176 18L132 82H160L146 134L196 62H168Z" fill="#ffd23f" stroke="#7a4a00" stroke-width="4"/></svg>${mini(Math.min(3, DANCERS.length), 1)}</div><span class="ln">BEST ${SAVE.blitz.toLocaleString('en-US')} · coins</span></button>
      </div>
      <button class="rules" data-rules>? HOW TO PLAY</button></div>`, { wide: true });
  }
  // how hard: three choices, what each pays (SleepRewards' numbers, here fun)
  function diffCard() {
    mode = 'diff';
    const C = [['#7fd88a', '#4cae5c', '#2f6e38'], ['#ffd46e', '#e7a21a', '#8a5a00'], ['#ff9a8a', '#e0533d', '#7a2418']];
    show(`<h2>HOW HARD?</h2><div class="sub">Harder sets give the squad a little more fun. Medium and hard pay coins too.</div>
      <div class="mid" style="justify-content:center"><div class="difs">${[0, 1, 2].map(d => { const st = SAVE.stars[d].reduce((a, b) => a + b, 0), RW = R.REWARDS; return `<button class="dif${d === diff ? ' on' : ''}" data-d="${d}" style="--c0:${C[d][1]};--c1:${C[d][0]};--c2:${C[d][2]}">${R.DIFF_NAME[d]}<small>fun +${RW.funGain(1, d)} to +${RW.funGain(3, d)}<br>${d ? 'up to ' + RW.setCoins(3, d) + ' coins' : 'no coins'}</small><span class="st">★ ${st}/12</span></button>`; }).join('')}</div></div>
      <div class="row"><button class="b alt" data-hub>BACK</button></div>`, {});
  }
  function blitzIntro() {
    mode = 'blitzIntro';
    show(`<div class="mid"><div><span class="pill" style="background:#d63fb4">BLITZ</span></div><div class="big">DJ Blitz</div><div class="tip">The mix never stops: every track a little faster and harder. Keep the crowd’s energy up as long as you can!</div><div class="tip" style="font-size:15px;color:#9a6a44">Just for coins (a coin for every 20 points): it doesn’t change anyone’s fun meter. Best: ${SAVE.blitz.toLocaleString('en-US')}</div></div><div class="row"><button class="b alt" data-hub>BACK</button><button class="b hot" data-go-blitz>PLAY</button></div>`);
  }
  function rulesCard() {
    mode = 'rules';
    const it = (svg, t) => `<div style="display:flex;gap:12px;align-items:center;text-align:left"><svg viewBox="-24 -24 48 48" width="46" height="46" style="flex:none">${svg}</svg><div style="font-size:15px;line-height:1.3">${t}</div></div>`;
    show(`<h2>HOW TO PLAY</h2><div class="mid" style="gap:9px;align-items:stretch;justify-content:center;padding:0 10px">
      ${it(`<rect x="-18" y="-15" width="36" height="30" rx="7" fill="#ff4fa344" stroke="#ff4fa3" stroke-width="3"/><rect x="-23" y="-20" width="46" height="40" rx="10" fill="none" stroke="#ff4fa3" stroke-width="2" opacity=".5"/>`, '<b>Pads:</b> tap the glowing pad when its ring closes, on the beat.')}
      ${it(`<rect x="-3" y="-20" width="6" height="40" rx="3" fill="#333"/><rect x="-12" y="-2" width="24" height="12" rx="3" fill="#ddd"/><path d="M-8 -12L0 -20L8 -12" stroke="#36e0ff" stroke-width="3" fill="none"/>`, '<b>Faders:</b> slide them the way the arrow points: the arpeggio and the melody come in and out.')}
      ${it(`<rect x="-20" y="-3" width="40" height="6" rx="3" fill="#333"/><rect x="-4" y="-11" width="8" height="22" rx="3" fill="#ddd"/><path d="M10 -14L18 -8L10 -2" stroke="#ffd23f" stroke-width="3" fill="none"/>`, '<b>Crossfader:</b> swipe it across to switch decks.')}
      ${it(`<circle r="19" fill="#222"/><circle r="7" fill="#b06bff"/><path d="M-14 -14Q0 -24 14 -14" stroke="#fff" stroke-width="3" fill="none"/>`, '<b>Record:</b> rub it to scratch when its ring closes.')}
      ${it(`<circle r="16" fill="#444"/><path d="M0 -4V-14" stroke="#5dff8a" stroke-width="4"/><path d="M-20 4A20 20 0 0 1 14 -15" stroke="#5dff8a" stroke-width="2.4" fill="none"/>`, '<b>BASS:</b> on the DROP, turn the knob: the bass slams in!')}
      <div style="font-size:14px;color:#9a6a44;text-align:center">Good timing fills the ENERGY meter: the squad dances bigger and the crowd goes wild. Misses drain it.</div></div>
      <div class="row"><button class="b" data-hub>GOT IT</button></div>`);
  }
  // the booth, before PLAY: pick a track
  function toBooth(isBlitz) {
    mode = 'booth'; blitz = !!isBlitz; show(null); drawList(); idleDance();
    if (!blitz) banner('PICK A TRACK', 'then press PLAY', 1.8);
  }
  function result() {
    mode = 'result'; const g0 = G; M.fadeOut(0.6);
    if (g0.blitz) {
      const coins = R.REWARDS.blitzCoins(g0.score); SAVE.blitz = Math.max(SAVE.blitz, g0.score); SAVE.coins += coins; save();
      show(`<div class="mid" style="gap:12px"><div><span class="pill" style="background:#d63fb4">BLITZ</span></div><div class="big">${g0.score.toLocaleString('en-US')} points</div><div class="tip"><b style="color:#c26a0a">+${coins} coins!</b> ${g0.round + 1} track${g0.round ? 's' : ''} in the mix. Best: ${SAVE.blitz.toLocaleString('en-US')}</div>
        <div class="stats"><div><b>${g0.n.perfect}</b>perfect</div><div><b>${g0.n.great + g0.n.ok}</b>good</div><div><b>${g0.n.miss}</b>missed</div><div><b>×${g0.best}</b>combo</div></div></div>
        <div class="row"><button class="b alt" data-hub>DONE</button><button class="b hot" data-go-blitz>AGAIN</button></div>`);
      if (coins) setTimeout(() => M.coins(), 300);
      return;
    }
    const st = g0.stars(), gain = R.REWARDS.funGain(st, diff), coins = R.REWARDS.setCoins(st, diff);
    SAVE.stars[diff][track] = Math.max(SAVE.stars[diff][track] || 0, st); SAVE.coins += coins;
    for (const c of DANCERS) FUN[c.key] = R.REWARDS.funAfter(FUN[c.key], st, diff);
    store('dropbeat.fun', FUN); save();
    const star = (on, i) => `<svg viewBox="-24 -24 48 48" class="${on ? 'on' : ''}" style="animation-delay:${0.2 + i * 0.25}s"><path d="M0 -21L6.2 -7L21 -6.6L9.4 3.1L13.5 18.2L0 9.5L-13.5 18.2L-9.4 3.1L-21 -6.6L-6.2 -7Z" fill="${on ? '#ffd23f' : '#e9d9bf'}" stroke="${on ? '#a5540c' : '#d9bf96'}" stroke-width="3" stroke-linejoin="round"/></svg>`;
    const rows = DANCERS.map(c => { const a = clamp(before[c.key] == null ? 0 : before[c.key], 0, 100), b = clamp(FUN[c.key], 0, 100); return `<div class="aft"><b>${NAME[c.key]}</b><div class="bar2"><i style="--a:${a.toFixed(0)}%;--b:${b.toFixed(0)}%;background:${meterCol(b)}"></i><u style="width:${a.toFixed(0)}%"></u></div><span>${b > a + 0.5 ? '+' + Math.round(b - a) : '—'}</span></div>`; }).join('');
    const fz = g0.over === 'fizzle';
    show(`<div class="mid" style="gap:10px"><div><span class="pill" style="background:${['#4cae5c', '#e7a21a', '#e0533d'][diff]}">${R.DIFF_NAME[diff]}</span> <span class="pill" style="background:#7a4ad6">${R.TRACKS[track].name.toUpperCase()}</span></div>
      <div class="big" style="font-size:38px">${fz ? 'The party fizzled!' : st === 3 ? 'Legendary set!' : st === 2 ? 'Great set!' : 'Nice set!'}</div>
      <div class="stars">${[0, 1, 2].map(i => star(i < st, i)).join('')}</div>
      <div class="tip" style="font-size:15px">${fz ? 'The crowd ran out of energy. Keep hitting the glowing controls on the beat!' : `${g0.n.perfect} perfect, ${g0.n.great + g0.n.ok} good, ${g0.n.miss} missed · best combo ×${g0.best}`}${coins ? ` · <b style="color:#c26a0a">+${coins} coins!</b>` : ''}</div>
      <div class="afts">${rows}</div></div>
      <div class="row"><button class="b alt" data-hub>DONE</button><button class="b" data-again>${fz ? 'TRY AGAIN' : 'AGAIN'}</button></div>`);
    for (let i = 0; i < st; i++) setTimeout(() => M.star(i), 300 + i * 250);
    if (coins) setTimeout(() => M.coins(), 1100);
  }
  card.addEventListener('click', e => {
    const b = e.target.closest('button'); if (!b || b.disabled) return; M.on(); M.tap(); const D = b.dataset;
    if (D.k) { if (picks.has(D.k)) picks.delete(D.k); else if (picks.size < 6) picks.add(D.k); else return; lineUp([...picks]); idleDance(); drawPick(); return; }
    if (D.tier) { setTier(+D.tier); drawPick(); return; }
    if (D.own) { owned = +D.own; store('dropbeat.own', owned); picks = null; SAVE.squad = null; save(); pickCard(); return; }
    if (D.bored != null) { const own = ownedKeys(); own.forEach(k => { FUN[k] = Math.round(5 + Math.random() * 55); }); store('dropbeat.fun', FUN); picks = new Set(own.slice().sort((a, b) => FUN[a] - FUN[b]).slice(0, 6)); SAVE.squad = null; save(); pickCard(); return; }
    if (D.tips != null) { SEEN = {}; store('dropbeat.tips', SEEN); b.textContent = 'Tips are back'; return; }
    if (D.next != null) { SAVE.squad = [...picks]; save(); hub(); return; }
    if (D.regular != null) { diffCard(); return; }
    if (D.blitz != null) { blitzIntro(); return; }
    if (D.rules != null) { rulesCard(); return; }
    if (D.d != null) { diff = +D.d; SAVE.diff = diff; save(); BT.k = ''; toBooth(false); return; }
    if (D.goBlitz != null) { toBooth(true); begin({ blitz: true }); return; }
    if (D.again != null) { toBooth(false); begin({ track, diff }); return; }
    if (D.hub != null) { hub(); return; }
  });
  card.addEventListener('pointerdown', e => e.stopPropagation());
  // the squad between sets: dancing easy, smiling
  function idleDance() { for (const c of DANCERS) { c.st = ''; playMove(c, 'dance'); ext(c, { frown: 0, smile: 0.35, close: 0 }); } }

  // ---- every frame ---------------------------------------------------------------------------------------------------------------------
  let last = 0, hudKey = '', idleBeat = 0, energyShown = 50, AUTO = false;
  function frame(now) {
    requestAnimationFrame(frame);
    const dt = Math.min(0.05, (now - last) / 1000 || 0.016); last = now;
    let beat, spb, band = 'groove', E = 50, cols = R.TRACKS[track].col, playing = false;
    if ((mode === 'play' || mode === 'tip') && G) {
      gt = nowSet(); playing = true;
      if (mode === 'play') {
        // (the checks' autoplayer: every prompt hit on its beat)
        if (AUTO && !G.over) for (const p of G.live(gt)) if (gt >= p.t) { G.input(p.ctl, p.t, p.kind === 'pad' ? null : p.kind === 'scratch' ? 'scratch' : p.kind === 'drop' ? 'twist' : p.dir); onEvents(G.events); if (p.kind === 'pad') flashCtl(p.ctl, 1); }
        if (!G.over) onEvents(G.step(gt)); checkTips();
      }
      const sg = G.segAt(Math.max(0, gt)); spb = sg.spb; beat = G.beatAt(Math.max(0, gt)); cols = R.TRACKS[sg.track].col;
      E = G.energy; band = G.band;
      if (beat > beatPrev + 1 || Math.floor(beat) !== Math.floor(beatPrev)) onBeat(Math.floor(beat), band);
      beatPrev = beat;
      if (endAt && now >= endAt && mode === 'play') { endAt = 0; result(); }
      const bar = BT.keys && booth.querySelector('#dbProg'); if (bar && !blitz) bar.setAttribute('width', f1((PLAYBOX.w - 24) * clamp(gt / G.end, 0, 1)));
    } else {
      // between sets: a slow groove for the room, lights low
      spb = 60 / 96; idleBeat += dt / spb; beat = idleBeat; E = mode === 'booth' ? 40 : 34; band = 'groove';
    }
    energyShown = lerp(energyShown, E, Math.min(1, dt * 6));
    const ph = beat - Math.floor(beat), pulse = Math.pow(1 - ph, 3), lvl = clamp(energyShown / 100, 0, 1), T = now / 1000;
    // the club's dark: lifts with the energy
    dimR.setAttribute('opacity', (0.84 - 0.24 * lvl - (band === 'wild' ? 0.03 * pulse : 0)).toFixed(3)); dimDome.setAttribute('opacity', '0.22');
    { const k = 1 + (playing ? 0.022 * pulse * (0.4 + lvl) : 0.008 * pulse); for (const el of speakers) el.style.transform = `scale(${k.toFixed(4)})`; }
    // the floor's glowing edge, the pools of light
    const ec = cols[Math.floor(beat / 4) % 3];
    edgeG.setAttribute('stroke', ec); edgeG.setAttribute('opacity', (0.18 + 0.27 * lvl + 0.12 * pulse * lvl).toFixed(2));
    POOLS.forEach((p, i) => { tint(i, cols[(i + Math.floor(beat / 8)) % 3]); const x = 585 + Math.sin(T * 0.5 + i * 1.9 + Math.floor(beat / 2) * 0.7) * 420, y = floorY(x) + 70 + Math.cos(T * 0.7 + i) * 50 + 40; p.setAttribute('transform', `translate(${f1(x)} ${f1(Math.min(410, y))})`); p.setAttribute('opacity', (0.06 + 0.18 * lvl * (0.5 + 0.5 * pulse)).toFixed(2)); });
    // the beams from the ceiling: more and faster the wilder
    const nb = band === 'low' ? 1 : band === 'groove' ? 3 : 5;
    BEAMS.forEach((b, i) => { const on = [2, 0, 4, 1, 3].indexOf(i) < nb, a = Math.sin(T * (0.5 + lvl * 1.2) + b.ph) * (18 + 14 * lvl); b.el.style.display = on ? '' : 'none'; if (!on) return; b.el.setAttribute('transform', `translate(${b.x} -12) rotate(${f1(a)})`); b.el.setAttribute('opacity', (0.1 + 0.2 * lvl).toFixed(2)); b.el.lastChild.setAttribute('fill', GSTOP[i].c || '#fff'); });
    // the lasers: from the top corners, fanning, from HYPED up
    const nl = band === 'wild' ? 6 : band === 'hype' ? 3 : 0;
    LASERS.forEach(L => { const on = L.k < nl && !calm; L.el.style.display = on ? '' : 'none'; if (!on) return; const x = L.side ? 1150 : 20, base = L.side ? 180 - 35 : 35, a = base + (L.side ? -1 : 1) * (L.k * 9 + Math.sin(T * (1.1 + L.k * 0.3) + L.k) * 16 * (band === 'wild' ? 1.4 : 1)); const c = cols[(L.k + L.side) % 3]; L.el.setAttribute('transform', `translate(${x} 18) rotate(${f1(a)})`); L.el.setAttribute('stroke', c); L.el.setAttribute('opacity', ((band === 'wild' ? 0.36 : 0.28) + 0.2 * pulse).toFixed(2)); });
    strobeT = Math.max(0, strobeT - dt * 3); strobe.setAttribute('opacity', calm ? '0' : (strobeT * 0.16 + (band === 'wild' && playing ? pulse * 0.02 : 0)).toFixed(3));
    // the crowd (the player's other squishies): their sheets played (each at its own speed and offset; the arms-up frames
    // at WILD), a jump on the beat that lands on the same spot (higher the wilder; the shadow shrinks in the air), squash
    // on landing, stretch in the air, a sway
    const J = band === 'low' ? 0 : band === 'groove' ? 4 : band === 'hype' ? 9 : 16, cheer = band === 'wild';
    for (const c of CROWD) {
      const st = STILL[c.key];
      if (!st || !st.rest) continue;
      const box = 130, k = c.s / 100;
      if (st.sheet && c.sheet !== st.sheet) { c.sheet = st.sheet; c.el.style.backgroundImage = `url("${st.sheet}")`; c.el.style.backgroundSize = `${box * SHEET_N}px ${box}px`; c.fr = -1; }
      else if (!st.sheet && !c.sheet && c.el.style.backgroundImage === '') { c.el.style.backgroundImage = `url("${st.rest}")`; c.el.style.backgroundSize = `${box}px ${box}px`; }
      if (c.foot !== st.foot) { c.foot = st.foot || 113 / 130; c.el.style.transformOrigin = `65px ${f1(c.foot * box)}px`; }
      if (c.sheet) {
        const f = Math.floor(T * 7 * c.sp + c.ph * 50), fr = cheer ? [8, 9, 10, 11, 10, 9][f % 6] : [0, 1, 2, 3, 4, 5, 6, 7, 6, 5, 4, 3, 2, 1][f % 14];
        if (fr !== c.fr) { c.fr = fr; c.el.style.backgroundPosition = `${-fr * box}px 0`; }
      }
      const p2 = ((beat + c.lag) % 1 + 1) % 1, jumps = J && (cheer || band === 'hype' || (Math.floor(beat) + c.hop) % 2 === 0);
      const air = jumps && p2 < 0.55 ? Math.sin(Math.PI * p2 / 0.55) : 0, land = jumps && p2 >= 0.55 && p2 < 0.8 ? Math.sin(Math.PI * (p2 - 0.55) / 0.25) : 0;
      const h = J * air * k * (cheer && (Math.floor(beat) + c.hop) % 2 ? 1.25 : 1), sq = 0.05 * land - 0.035 * air * (J / 16);
      const sx = 1 + sq, sy = 1 - sq, rot = Math.sin(T * c.sp * 1.6 + c.sway) * (band === 'low' ? 1.2 : 3.2);
      c.el.style.transform = `translate(${f1(c.x - 65)}px,${f1(c.y - c.foot * box - h)}px) rotate(${rot.toFixed(1)}deg) scale(${(k * sx).toFixed(4)},${(k * sy).toFixed(4)})`;
      const lift = Math.min(1, h / (20 * k + 1e-6));
      c.sh.setAttribute('transform', `translate(${f1(c.x)} ${f1(c.y + 1)}) scale(${(1 - 0.38 * lift).toFixed(3)})`); c.sh.setAttribute('opacity', (1 - 0.55 * lift).toFixed(2));
    }
    // the squad: their own dances, bouncing on the beat, bigger the wilder; a pop on a good hit, a stumble on a miss
    const big = band === 'low' ? 3 : band === 'groove' ? 6 : band === 'hype' ? 10 : 15;
    DANCERS.forEach((c, i) => {
      c.pop = Math.max(0, c.pop - dt * 2.4); c.trip = Math.max(0, c.trip - dt * 1.6);
      if (playing && mode === 'play' && !G.over) { const want = band === 'low' ? 'idle' : 'dance'; if (c.st !== 'hop' && c.st !== 'spin') playMove(c, want); else if (c.until && now > c.until) { c.until = 0; playMove(c, want); } }
      if (c.st === 'hop' && !c.until) c.until = now + 900;
      const p2 = ((beat + i * 0.08) % 1 + 1) % 1, b2 = Math.sin(Math.PI * p2), dy = -big * b2 - 26 * Math.sin(Math.PI * clamp(1 - c.pop, 0, 1)) * (c.pop > 0 ? 1 : 0), side = band === 'hype' || band === 'wild' ? Math.sin(beat * Math.PI / 2 + i) * 6 : 0;
      const sq = 1 + (band === 'wild' ? 0.05 : 0.025) * (1 - b2) - 0.03 * c.trip, tilt = c.trip ? Math.sin(T * 30) * 3 * c.trip : 0;
      drawC(c, side + tilt, dy, sq);
      if (c.ring) { const ringPulse = 1 + 0.12 * pulse * lvl + 0.35 * c.pop; c.ring.setAttribute('transform', `translate(${f1(c.x + side * 0.5)} ${f1(c.y + 2)})`); c.rg.setAttribute('transform', `scale(${ringPulse.toFixed(3)})`); c.ring.setAttribute('opacity', (0.38 + 0.32 * lvl).toFixed(2)); }
    });
    // the booth: faders, crossfader, the record spinning, the knob, the pads, the meter, the rings
    if (BT.fL) {
      for (const k of ['faderL', 'faderR']) { const F = FAD[k]; (k === 'faderL' ? BT.fL : BT.fR).setAttribute('transform', `translate(${F.x} ${f1(lerp(F.y1, F.y0, fader[k]))})`); }
      BT.xf.setAttribute('transform', `translate(${f1(lerp(XF.x0, XF.x1, xfPos))} ${XF.y})`);
      if (playing && mode === 'play' && !(TOUCH.size && [...TOUCH.values()].some(t => t.ctl === 'deck'))) recSpin += dt * 2 * Math.PI * 0.55;
      BT.rec.setAttribute('transform', `rotate(${(recSpin * 180 / Math.PI % 360).toFixed(1)})`);
      if (!TOUCH.size || ![...TOUCH.values()].some(t => t.ctl === 'bass')) knobTurn = lerp(knobTurn, 0, Math.min(1, dt * 2.5));
      BT.knob.setAttribute('transform', `rotate(${f1(-120 + knobTurn * 100)})`);
      BT.eq.forEach((e, i) => e.setAttribute('transform', `rotate(${f1(Math.sin(T * (1.3 + i * 0.4) + i) * 40 * (playing ? 1 : 0.3))})`));
      const lit = Math.round(energyShown / 100 * 16); if (BT.band) { const w = playing ? { low: 'LOW', groove: 'GROOVY', hype: 'HYPED!', wild: 'WILD!!' }[band] : ''; if (BT.band.textContent !== w) BT.band.textContent = w; }
      BT.bars.forEach((r, i) => r.setAttribute('opacity', i < lit ? (i >= lit - 3 ? 0.6 + 0.4 * pulse : 0.95).toFixed(2) : '0.13'));
      { const nl = Math.round(energyShown / 100 * BT.leds.length); BT.leds.forEach((r, i) => r.setAttribute('opacity', i < nl ? (playing ? 0.55 + 0.45 * pulse : 0.6).toFixed(2) : '0.15')); }
      PADS.forEach((p, i) => { const f = FLASH[p.id] || 0; BT.pads[i].setAttribute('fill-opacity', (0.16 + Math.max(0, f) * 0.7).toFixed(2)); BT.pads[i].setAttribute('stroke', f < 0 ? '#ff5f5f' : p.col); });
      for (const k in FLASH) { const v = FLASH[k]; FLASH[k] = v > 0 ? Math.max(0, v - dt * 4) : Math.min(0, v + dt * 3); if (!FLASH[k]) delete FLASH[k]; }
      pulsePlay = Math.max(0, pulsePlay - dt);
      const tri = booth.querySelector('#dbTri'); if (tri) { const tx = PLAYBOX.x + PLAYBOX.w / 2 - 29, ty = PLAYBOX.y + PLAYBOX.h / 2; tri.setAttribute('transform', `translate(${f1(tx)} ${f1(ty)}) scale(${(1 + 0.12 * pulse).toFixed(3)}) translate(${f1(-tx)} ${f1(-ty)})`); }
      drawRings(playing);
      if (playing) drawList();
    }
    stepFx(dt); drawHud(); drawHand(dt);
  }
  // each beat: footprints, the crowd's cheer in the wild, a spin now and then
  function onBeat(b, band) {
    for (const c of DANCERS) {
      if (band === 'low') continue;
      const side = b % 2 ? 1 : -1, x = c.x + side * c.s * 0.16, y = c.y + 3;
      c.fp.innerHTML = `<ellipse cx="${f1(x - c.x)}" cy="${f1(y - c.y)}" rx="${f1(c.s * 0.07)}" ry="${f1(c.s * 0.03)}" fill="${PCOL[c.slot]}" opacity=".55"/>`;
    }
    if (band === 'wild' && b % 8 === 0 && DANCERS.length && mode === 'play') { const c = DANCERS[(b / 8) % DANCERS.length | 0]; if (c && c.st === 'dance') { c.st = ''; playMove(c, 'spin'); c.st = 'spin'; c.until = performance.now() + 1300; } }
    if (band === 'wild' && b % 2 === 0) for (let i = 0; i < 4; i++) confetto();
  }
  // the prompts on the booth: a ring closing on its control, the move's arrows, the drop's countdown
  function drawRings(playing) {
    let h = '';
    if (playing && G && !G.over) {
      for (const p of G.live(gt)) {
        const u = clamp((p.t - gt) / p.lead, 0, 1), op = clamp((1 - u) * 3, 0, 1), col = CTL_COL[p.ctl], at = ctlAt(p.ctl), late = gt > p.t ? clamp((gt - p.t) / p.win[2], 0, 1) : 0, o = (op * (1 - late)).toFixed(2);
        if (p.kind === 'pad') { const P = PADS[+p.ctl[3]], k = 1 + 1.3 * u, w = P.w * k, hh = P.h * k; h += `<rect x="${f1(at.x - w / 2)}" y="${f1(at.y - hh / 2)}" width="${f1(w)}" height="${f1(hh)}" rx="${f1(10 * k)}" fill="${col}" fill-opacity="${(0.25 * op).toFixed(2)}" stroke="${col}" stroke-width="4" opacity="${o}"/><rect x="${P.x - 3}" y="${P.y - 3}" width="${P.w + 6}" height="${P.h + 6}" rx="12" fill="none" stroke="#fff" stroke-width="2.5" opacity="${(op * 0.8).toFixed(2)}"/>`; }
        else if (p.kind === 'fader' || p.kind === 'xf') {
          const k = 1 + 1.4 * u, vert = p.kind === 'fader', w = (vert ? 40 : 26) * k, hh = (vert ? 24 : 36) * k;
          h += `<rect x="${f1(at.x - w / 2)}" y="${f1(at.y - hh / 2)}" width="${f1(w)}" height="${f1(hh)}" rx="${f1(7 * k)}" fill="none" stroke="${col}" stroke-width="4" opacity="${o}"/>`;
          const d = p.dir === 'up' ? [0, -1] : p.dir === 'down' ? [0, 1] : p.dir === 'left' ? [-1, 0] : [1, 0], wob = Math.sin(gt * 12) * 3;
          for (let j = 0; j < 2; j++) { const cx = at.x + d[0] * (26 + j * 12 + wob), cy = at.y + d[1] * (22 + j * 10 + wob), rot = Math.atan2(d[1], d[0]) * 180 / Math.PI; h += `<path d="M-6 -8L4 0L-6 8" transform="translate(${f1(cx)} ${f1(cy)}) rotate(${f1(rot)})" fill="none" stroke="${col}" stroke-width="4" stroke-linecap="round" stroke-linejoin="round" opacity="${o}"/>`; }
        } else if (p.kind === 'scratch') {
          const k = 1 + 0.7 * u, ty = DECK.y - DECK.ry - 22; h += `<ellipse cx="${f1(DECK.x)}" cy="${f1(DECK.y)}" rx="${f1(DECK.rx * k + 5)}" ry="${f1(DECK.ry * k + 4)}" fill="none" stroke="${col}" stroke-width="5" opacity="${o}"/><path d="M${f1(DECK.x - 40)} ${f1(ty)}l-10 8 10 8M${f1(DECK.x + 40)} ${f1(ty)}l10 8 -10 8M${f1(DECK.x - 48)} ${f1(ty + 8)}H${f1(DECK.x + 48)}" fill="none" stroke="${col}" stroke-width="4" stroke-linecap="round" opacity="${o}" transform="translate(${f1(Math.sin(gt * 14) * 8)} 0)"/><text x="${f1(DECK.x)}" y="${f1(ty - 6)}" text-anchor="middle" font-family="Fr" font-size="15" fill="#fff" stroke="#0b0618" stroke-width="4" paint-order="stroke" opacity="${o}">SCRATCH!</text>`;
        } else if (p.kind === 'drop') {
          const kk = 1 + 1.6 * u, left = (p.t - gt) / G.segs[p.seg].spb, n = Math.ceil(left), X = KNOB.x, Y = KNOB.y;
          h += `<ellipse cx="${f1(X)}" cy="${f1(Y + 3)}" rx="${f1(KNOB.rx * kk + 7)}" ry="${f1(KNOB.ry * kk + 6)}" fill="${col}" fill-opacity="${(0.12 * op).toFixed(2)}" stroke="${col}" stroke-width="5" opacity="${o}"/><path d="M${f1(X - 40)} ${f1(Y + 6)}A40 31 0 0 1 ${f1(X + 28)} ${f1(Y - 24)}" fill="none" stroke="#fff" stroke-width="3.5" opacity="${o}"/><path d="M${f1(X + 20)} ${f1(Y - 31)}l10 7 -12 4" fill="none" stroke="#fff" stroke-width="3.5" stroke-linejoin="round" opacity="${o}"/>`;
          if (left <= 4.2) { const big = n <= 0 ? 'DROP!' : n <= 3 ? String(n) : 'GET READY...', k = 1 + 0.25 * Math.pow(1 - (left - Math.floor(left)), 3); BAN = null; bannerG.innerHTML = '';
            h += `<g transform="translate(585 96) scale(${k.toFixed(3)})"><text text-anchor="middle" font-family="Fr" font-size="${n <= 3 ? 64 : 40}" fill="${n <= 0 ? '#fff' : col}" stroke="#2a1250" stroke-width="13" paint-order="stroke">${big}</text><text y="${n <= 3 ? 36 : 30}" text-anchor="middle" font-family="Nu" font-weight="800" font-size="19" fill="#fff" stroke="#2a1250" stroke-width="7" paint-order="stroke">Turn the BASS knob on the drop!</text></g>`; }
          BT.tick.forEach((t, i) => t.setAttribute('opacity', i < Math.round((1 - clamp(left / 4, 0, 1)) * 11) ? '1' : '0.2'));
          BT.led.setAttribute('fill', n <= 1 && Math.sin(gt * 30) > 0 ? '#5dff8a' : '#2a3a2a');
        }
      }
    }
    for (const k in FLASH) { if (k.startsWith('pad')) continue; const v = FLASH[k], at = ctlAt(k), c = v < 0 ? '#ff5f5f' : CTL_COL[k]; const rx = (k === 'deck' ? DECK.rx : k === 'bass' ? KNOB.rx : 18) + 10 * (1 - Math.abs(v)), ry = k === 'deck' || k === 'bass' ? rx * TB.k : rx; h += `<ellipse cx="${f1(at.x)}" cy="${f1(at.y)}" rx="${f1(rx)}" ry="${f1(ry)}" fill="none" stroke="${c}" stroke-width="5" opacity="${Math.abs(v).toFixed(2)}"/>`; }
    if (!(playing && G && G.live(gt).some(p => p.kind === 'drop'))) { BT.tick.forEach(t => t.setAttribute('opacity', '0.2')); BT.led.setAttribute('fill', '#2a3a2a'); }
    BT.rings.innerHTML = h;
  }
  // the tip's hand, showing the move on its control
  function drawHand(dt) {
    if (!hand0) { if (BT.flash) BT.flash.innerHTML = ''; return; }
    hand0.t += dt; const at = ctlAt(hand0.ctl), u = (hand0.t % 1.1) / 1.1, e = ease(clamp(u * 1.6, 0, 1));
    let x = at.x + 14, y = at.y + 18, r = 0, sc = 1;
    if (hand0.kind === 'tap') sc = 1 - 0.18 * Math.sin(Math.PI * clamp(u * 2, 0, 1));
    if (hand0.kind === 'up') y -= 40 * e; if (hand0.kind === 'down') y += 40 * e - 20;
    if (hand0.kind === 'left') x -= 70 * e; if (hand0.kind === 'right') x += 70 * e - 35;
    if (hand0.kind === 'rub') x += Math.sin(u * Math.PI * 4) * 30;
    if (hand0.kind === 'twist') r = 70 * e;
    BT.flash.innerHTML = `<g transform="translate(${f1(x)} ${f1(y)}) rotate(${f1(r)}) scale(${sc.toFixed(3)})"><path d="M-2 -26C-2 -32 6 -32 6 -26V-6C6 -10 14 -10 14 -5V-2C14 -6 22 -6 22 -1V2C22 -2 30 -2 30 3V18C30 30 22 38 10 38H4C-6 38 -12 32 -16 24L-24 8C-27 3 -20 -1 -16 4L-10 11V-26C-10 -32 -2 -32 -2 -26Z" transform="translate(-4 0)" fill="#fff" stroke="#2a1250" stroke-width="3" stroke-linejoin="round"/></g>`;
  }
  function drawHud() {
    const k = mode === 'play' && G ? [G.score, G.combo].join('|') : mode;
    if (k === hudKey) return; hudKey = k;
    const svg = hud;
    if (!(mode === 'play' || mode === 'tip') || !G) { svg.innerHTML = ''; return; }
    svg.innerHTML = `<g transform="translate(1150 22)"><path d="M-150 0H-14Q0 0 0 14V22Q0 36 -14 36H-150Q-164 36 -164 22V14Q-164 0 -150 0Z" fill="#160a2e" fill-opacity=".85" stroke="#ff5fd0" stroke-width="2.4"/><text x="-82" y="26" text-anchor="middle" font-family="Fr" font-size="21" fill="#fff">${G.score.toLocaleString('en-US')}</text></g>` +
      (G.combo >= 4 ? `<g transform="translate(1068 80)"><text text-anchor="middle" font-family="Fr" font-size="22" fill="#ffd84a" stroke="#2a1250" stroke-width="6" paint-order="stroke">COMBO ×${G.combo}</text></g>` : '');
  }

  // ---- fit the window --------------------------------------------------------------------------------------------------------------------
  function fit() { const m = innerWidth < 1000 || innerHeight < 500 ? 6 : 22, w = innerWidth - m, h = innerHeight - m, k = Math.min(w / 1170, h / 540); BOX.style.width = 1170 * k + 'px'; BOX.style.height = 540 * k + 'px'; S.style.transform = `scale(${k})`; }
  addEventListener('resize', fit); fit();
  const boot = () => { if (!window.RiveRig || !window.RiveRig.REST) { setTimeout(boot, 30); return; } setTier(tier); pickCard(); requestAnimationFrame(frame); };
  boot();
  // for the checks (tools/shots.mjs): the state, and a set started part way through
  window.__db = {
    get mode() { return mode; }, get G() { return G; }, get gt() { return gt; }, get dancers() { return DANCERS.map(c => c.key); },
    pickCard, hub, diffCard, blitzIntro, rulesCard, toBooth, begin, result, setTier, back, resumeTip,
    picks: ks => { picks = new Set(ks); lineUp(ks); idleDance(); },
    own: n => { owned = clamp(n | 0, 1, ROSTER.length); store('dropbeat.own', owned); picks = null; SAVE.squad = null; },
    get crowd() { return CROWD.map(c => c.key); },
    // (for the checks: each crowd member's feet, the floor's back edge above them, the V's back dancers' feet)
    get feet() { return { crowd: CROWD.map(c => ({ key: c.key, x: +c.x.toFixed(1), y: +c.y.toFixed(1), edge: +floorY(c.x).toFixed(1) })), back: DANCERS.length ? Math.min(...DANCERS.map(c => c.y)) : null }; }, get stillsLeft() { return stillQ.length + stillWorkers; },
    // a set from `at` s with the prompts before it hit (`energy`: where the crowd is)
    warp(opts) { toBooth(!!opts.blitz); begin(opts); for (const p of G.prompts) if (p.t < (opts.at || 0)) { p.st = 'hit'; p.j = 'perfect'; G.n.perfect++; G.val++; G.cnt++; G.combo++; G.score += Math.round(7 * G.mult()); } G.best = G.combo; if (opts.energy != null) { G.energy = opts.energy; G.band = R.bandOf(G.energy); } G.t = opts.at || 0; if (opts.score != null) G.score = opts.score; },
    input(ctl, how) { G.input(ctl, nowSet(), how || null); onEvents(G.events); },
    auto(v) { AUTO = !!v; },
    seen: v => { SEEN = v ? { pad: 1, fader: 1, xf: 1, scratch: 1, drop: 1 } : {}; store('dropbeat.tips', SEEN); },
    fun: f => { Object.assign(FUN, f); store('dropbeat.fun', FUN); },
  };
})();
