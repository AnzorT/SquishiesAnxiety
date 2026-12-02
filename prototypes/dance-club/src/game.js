// Drop the Beat: the Dance Room's game (2026-12-02, a playable sketch; not in the app). You're the DJ (the user's mock-up:
// a booth at the bottom with the SOUNDTRACK, PLAY, the mixer, a turntable, the ENERGY meter and the BASS knob; the squad
// dancing above it, a crowd and lights behind them). Pick who's dancing (their fun meters: the house's `f`, the need no
// game raised yet), then REGULAR (EASY / MEDIUM / HARD: pick a track, PLAY, and keep the crowd's energy up with the
// booth, in time with the music) or BLITZ (the mix never stops, faster each track: the coin mode). The rules are
// engine.js's, the music music.js's; this file draws, listens and runs the cards.
// The room is the house's own Dance Room at the player's renovation tier (the round room with the curved floor: src/rooms,
// drawn by the house: house-test kitchenbg), every piece facing front; the club (the dimming, the lights, the lasers, the
// crowd, the floor's glow) is laid over it here. The dancers are the squad on their live rigs (RiveRig), each on its own
// dance.
(() => {
  const S = document.getElementById('s'), BOX = document.getElementById('box');
  const NS = 'http://www.w3.org/2000/svg', R = window.DropBeat, M = window.DropMusic;
  const $ = (t, c, p) => { const e = document.createElement(t); if (c) e.className = c; if (p) p.appendChild(e); return e; };
  const clamp = (v, a, b) => Math.max(a, Math.min(b, v)), lerp = (a, b, t) => a + (b - a) * t, ease = t => t * t * (3 - 2 * t);
  const calm = matchMedia('(prefers-reduced-motion: reduce)').matches;
  const f1 = v => v.toFixed(1);
  const KR = 1170 / 852;   // the room's px (the house's 852 x 393 box) to the stage's
  // the round room's floor (RoomModel rs.floor: an ellipse at (426, 400), 600 x 300) on the stage
  const FC = [426 * KR, 400 * KR], FRX = 600 * KR, FRY = 300 * KR;
  const floorY = x => FC[1] - FRY * Math.sqrt(Math.max(0, 1 - ((x - FC[0]) / FRX) ** 2));
  const EDGE = `M${f1(-174 * KR)} ${f1(400 * KR)} A${f1(FRX)} ${f1(FRY)} 0 0 1 ${f1(1026 * KR)} ${f1(400 * KR)}`;

  // ---- the squad and their fun meters --------------------------------------------------------------------------------------
  // (in the app: the house's "f" need; here a stand-in kept in the browser)
  // (the squad of the other house games and three more from the house's roster; all with the rigs that draw offline)
  const KEYS = ['mittens', 'nibbles', 'biscuit', 'duchess', 'bao', 'truffle', 'quill', 'ribbit'];
  const NAME = { mittens: 'Mittens', nibbles: 'Nibbles', biscuit: 'Biscuit', duchess: 'Duchess', bao: 'Bao', truffle: 'Truffle', quill: 'Quill', ribbit: 'Ribbit' };
  const FUN0 = { mittens: 34, nibbles: 71, biscuit: 18, duchess: 52, bao: 26, truffle: 88, quill: 45, ribbit: 60 };
  const store = (k, v) => { try { localStorage.setItem(k, JSON.stringify(v)); } catch (e) { /* full */ } };
  const load = (k, d) => { try { const v = JSON.parse(localStorage.getItem(k) || 'null'); return v == null ? d : v; } catch (e) { return d; } };
  let FUN = Object.assign({}, FUN0, load('dropbeat.fun', {}));
  const meterCol = m => (m < 30 ? '#e0533d' : m < 60 ? '#f0a020' : '#4cae5c');
  // each dancer's tag and floor ring (P1-P6, as the mock-up)
  const PCOL = ['#ff5f7e', '#3fe0ff', '#ffa53d', '#5dff8a', '#d8ff4a', '#b06bff'];
  let SAVE = Object.assign({ stars: [[0, 0, 0, 0], [0, 0, 0, 0], [0, 0, 0, 0]], blitz: 0, squad: null, diff: 1, track: 0, coins: 0 }, load('dropbeat.v1', {}));
  const save = () => store('dropbeat.v1', SAVE);
  let SEEN = load('dropbeat.tips', {});
  // the booth's controls (stage px) and their colours
  const PADCOL = ['#ff4fa3', '#36e0ff', '#ffd23f', '#5dff8a'];
  const PADS = [0, 1, 2, 3].map(i => ({ id: 'pad' + i, x: 362 + i * 74, y: 389, w: 62, h: 52, col: PADCOL[i] }));
  const FAD = { faderL: { x: 380, y0: 458, y1: 522, col: '#36e0ff' }, faderR: { x: 630, y0: 458, y1: 522, col: '#ff4fa3' } };
  const XF = { x0: 446, x1: 564, y: 512, col: '#ffd23f' };
  const DECK = { x: 802, y: 457, r: 72, col: '#b06bff' };
  const KNOB = { x: 1094, y: 496, r: 28, col: '#5dff8a' };
  const CTL_COL = { pad0: PADCOL[0], pad1: PADCOL[1], pad2: PADCOL[2], pad3: PADCOL[3], faderL: FAD.faderL.col, faderR: FAD.faderR.col, xf: XF.col, deck: DECK.col, bass: KNOB.col };
  const ctlAt = ctl => ctl.startsWith('pad') ? { x: PADS[+ctl[3]].x + 31, y: PADS[+ctl[3]].y + 26 } : ctl === 'faderL' || ctl === 'faderR' ? { x: FAD[ctl].x, y: lerp(FAD[ctl].y1, FAD[ctl].y0, fader[ctl]) } : ctl === 'xf' ? { x: lerp(XF.x0, XF.x1, xfPos), y: XF.y } : ctl === 'deck' ? { x: DECK.x, y: DECK.y } : { x: KNOB.x, y: KNOB.y };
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
  const dimL = svgEl(1, CAM, 'multiply');        // the club's dark, by the energy
  const washL = svgEl(2, CAM, 'screen');         // the lights' pools and beams on the walls and the floor
  const crowdL = svgEl(3);                       // the crowd
  const ringL = svgEl(4);                        // the dancers' rings and footprints
  const crl = $('div', 'layer', CAM); crl.style.cssText = 'z-index:5;position:absolute;left:0;top:0';   // the squad
  const tagL = svgEl(6);                         // P1-P6
  const laserL = svgEl(7, CAM, 'screen');        // lasers, the strobe
  const fxL = svgEl(8);                          // sparks, confetti, words
  const g = (p, html, attrs) => { const e = document.createElementNS(NS, 'g'); if (html) e.innerHTML = html; if (attrs) for (const k in attrs) e.setAttribute(k, attrs[k]); p.appendChild(e); return e; };
  dimL.innerHTML = `<defs><radialGradient id="dbVig" cx="50%" cy="42%" r="70%"><stop offset="55%" stop-color="#fff"/><stop offset="100%" stop-color="#3a2a60"/></radialGradient></defs><rect id="dbDim" width="1170" height="540" fill="#2a1450"/><rect width="1170" height="540" fill="url(#dbVig)"/>`;
  const dimR = dimL.querySelector('#dbDim');
  washL.innerHTML = `<defs>${[0, 1, 2, 3, 4].map(i => `<radialGradient id="dbPool${i}"><stop offset="0" stop-color="#fff" stop-opacity=".85"/><stop offset="1" stop-color="#fff" stop-opacity="0"/></radialGradient><linearGradient id="dbBeam${i}" x1="0" y1="0" x2="0" y2="1"><stop offset="0" stop-color="#fff" stop-opacity=".7"/><stop offset=".85" stop-color="#fff" stop-opacity="0"/></linearGradient>`).join('')}</defs>`;
  const GSTOP = [0, 1, 2, 3, 4].map(i => ({ pool: [...washL.querySelectorAll(`#dbPool${i} stop`)], beam: [...washL.querySelectorAll(`#dbBeam${i} stop`)], c: '' }));
  const tint = (i, c) => { const T = GSTOP[i]; if (T.c === c) return; T.c = c; T.pool.concat(T.beam).forEach(st => st.setAttribute('stop-color', c)); };
  const poolG = g(washL), beamG = g(washL), edgeG = g(washL);
  edgeG.innerHTML = `<path d="${EDGE}" fill="none" stroke-width="22" stroke-opacity=".22"/><path d="${EDGE}" fill="none" stroke-width="7" stroke-opacity=".55"/><path d="${EDGE}" fill="none" stroke-width="2.4"/>`;
  const POOLS = [0, 1, 2, 3, 4].map(i => g(poolG, `<ellipse rx="150" ry="46" fill="url(#dbPool${i})"/>`));
  const BEAMS = [130, 360, 585, 810, 1040].map((x, i) => ({ x, ph: i * 1.7, el: g(beamG, `<path d="M-14 0L14 0L190 560L-190 560Z" fill="url(#dbBeam${i})"/><circle r="11" fill="#fff" opacity=".9"/>`) }));
  laserL.innerHTML = `<rect id="dbStrobe" width="1170" height="540" fill="#fff" opacity="0"/>`;
  const strobe = laserL.querySelector('#dbStrobe'), laserG = g(laserL);
  const LASERS = []; for (let i = 0; i < 12; i++) LASERS.push({ side: i % 2, k: Math.floor(i / 2), el: g(laserG, `<line x2="1500" stroke-width="10" stroke-opacity=".22" stroke-linecap="round"/><line x2="1500" stroke-width="2.6" stroke-linecap="round"/>`) });
  const sparkG = g(fxL), wordG = g(fxL), bannerG = g(fxL);

  // ---- the crowd: squishy silhouettes on the back of the floor, rim-lit ------------------------------------------------------
  const EARS = [
    '<path d="M26 50L20 20L44 40Z M74 50L80 20L56 40Z"/>',                                    // cat
    '<ellipse cx="38" cy="22" rx="8" ry="22"/><ellipse cx="62" cy="22" rx="8" ry="22"/>',   // bunny
    '<circle cx="26" cy="42" r="11"/><circle cx="74" cy="42" r="11"/>',                       // bear
    '<path d="M50 38V14" stroke-width="4"/><circle cx="50" cy="12" r="6"/>',                 // antenna
    '<path d="M30 46Q22 70 26 86L36 60Z M70 46Q78 70 74 86L64 60Z"/>',                       // floppy
  ];
  const CROWD = [];
  {
    const rnd = R.rngOf(9);
    for (let row = 0; row < 2; row++) {
      const n = row ? 13 : 16;
      for (let i = 0; i < n; i++) {
        const x = (i + 0.5 + (rnd() - 0.5) * 0.6) * (1170 / n) + (row ? 24 : 0), base = Math.min(330, floorY(x) + (row ? 122 : 74)), sc = (row ? 0.56 : 0.43) * (0.9 + rnd() * 0.2);
        const col = row ? '#ff5fd0' : '#3fe0ff', ear = EARS[Math.floor(rnd() * EARS.length)];
        const el = g(crowdL, `<g fill="#140a2a" fill-opacity=".9" stroke="${col}" stroke-width="${f1(2.2 / sc)}" stroke-linejoin="round" stroke-opacity=".7">
            <g class="aL" transform="translate(30 104)"><rect x="-6" y="-2" width="12" height="46" rx="6"/></g><g class="aR" transform="translate(70 104)"><rect x="-6" y="-2" width="12" height="46" rx="6"/></g>
            ${ear}<path d="M24 160C20 120 26 98 50 96C74 98 80 120 76 160Z"/><circle cx="50" cy="66" r="31"/></g>`);
        CROWD.push({ x, base, sc, row, el, aL: el.querySelector('.aL'), aR: el.querySelector('.aR'), ph: rnd() * 6.28, sp: 0.8 + rnd() * 0.5, lag: rnd() * 0.2 });
      }
    }
  }

  // ---- the booth -------------------------------------------------------------------------------------------------------------
  const booth = $('div', '', S); booth.id = 'booth'; booth.className = 'away';
  const BOOTH_TRIM = { 1: '#9aa3b5', 2: '#d9dde6', 3: '#ff6fa8', 4: '#ffd24a', 5: '#c9a6ff' };
  const glyph = i => [
    '<path d="M0 -11L3.2 -3.6L11 -3.4L4.9 1.6L7 9.4L0 4.9L-7 9.4L-4.9 1.6L-11 -3.4L-3.2 -3.6Z"/>',
    '<path d="M3 -12L-7 2H-1L-3 12L7 -2H1Z"/>',
    '<path d="M-3 -10V5.5A4.5 4 0 1 1 -6 2.2V-12L8 -9V3.5A4.5 4 0 1 1 5 0.2V-6.5Z"/>',
    '<path d="M0 10C-14 1 -11 -10 -4.5 -9C-2 -8.6 -0.6 -7 0 -5.4C0.6 -7 2 -8.6 4.5 -9C11 -10 14 1 0 10Z"/>',
  ][i];
  let boothKey = '';
  function drawBooth() {
    const trim = BOOTH_TRIM[tier] || '#d9dde6';
    if (boothKey === trim) return; boothKey = trim;
    const neon = (d, c, w) => `<path d="${d}" fill="none" stroke="${c}" stroke-width="${w * 4}" stroke-opacity=".18"/><path d="${d}" fill="none" stroke="${c}" stroke-width="${w}"/>`;
    const rr = (x, y, w, h, r) => `M${x + r} ${y}H${x + w - r}Q${x + w} ${y} ${x + w} ${y + r}V${y + h - r}Q${x + w} ${y + h} ${x + w - r} ${y + h}H${x + r}Q${x} ${y + h} ${x} ${y + h - r}V${y + r}Q${x} ${y} ${x + r} ${y}Z`;
    let s = `<defs><linearGradient id="dbDesk" x1="0" y1="0" x2="0" y2="1"><stop offset="0" stop-color="#2a1d4a"/><stop offset="1" stop-color="#120b24"/></linearGradient>
      <linearGradient id="dbPanel" x1="0" y1="0" x2="0" y2="1"><stop offset="0" stop-color="#1b1336"/><stop offset="1" stop-color="#0d0820"/></linearGradient>
      <radialGradient id="dbVinyl"><stop offset=".3" stop-color="#2a2a33"/><stop offset=".95" stop-color="#0c0c12"/><stop offset="1" stop-color="#3a3a48"/></radialGradient>
      <radialGradient id="dbKnob" cx="40%" cy="35%"><stop offset="0" stop-color="#6d6a80"/><stop offset="1" stop-color="#1d1b2a"/></radialGradient></defs>`;
    // the desk
    s += `<path d="M-10 376Q585 360 1180 376V560H-10Z" fill="url(#dbDesk)"/><path d="M-10 376Q585 360 1180 376" fill="none" stroke="${trim}" stroke-width="3"/>`;
    s += neon('M-10 371Q585 355 1180 371', '#ff5fd0', 2.2);
    // the four panels
    for (const [x, w, c] of [[14, 322, '#3fe0ff'], [346, 318, '#ff5fd0'], [674, 260, '#b06bff'], [944, 214, '#5dff8a']]) s += `<path d="${rr(x, 380, w, 154, 14)}" fill="url(#dbPanel)" stroke="${trim}" stroke-opacity=".35" stroke-width="2"/>` + neon(rr(x + 3, 383, w - 6, 148, 12), c, 1.2);
    // SOUNDTRACK
    s += `<text x="30" y="403" font-family="Fr" font-size="16" fill="#5ff0ff" letter-spacing="1.5" style="paint-order:stroke" stroke="#3fe0ff" stroke-opacity=".3" stroke-width="4">SOUNDTRACK</text>`;
    s += `<g id="dbDiff"></g><g id="dbList"></g><g id="dbPlay"></g>`;
    // the mixer: the pads, the EQ knobs, the faders, the crossfader
    for (const p of PADS) s += `<g id="dbPad${p.id[3]}"><path d="${rr(p.x, p.y, p.w, p.h, 10)}" fill="${p.col}" fill-opacity=".16" stroke="${p.col}" stroke-width="2.4"/><g transform="translate(${p.x + p.w / 2} ${p.y + p.h / 2})" fill="${p.col}">${glyph(+p.id[3])}</g></g>`;
    for (let i = 0; i < 3; i++) s += `<g transform="translate(${470 + i * 35} 468)"><circle r="11" fill="url(#dbKnob)" stroke="#000" stroke-width="1.5"/><path class="eq" d="M0 -9V-3" stroke="#fff" stroke-width="2.4" stroke-linecap="round"/><text y="22" text-anchor="middle" font-family="Nu" font-size="8.5" fill="#a99bd6">${['HI', 'MID', 'LOW'][i]}</text></g>`;
    for (const k of ['faderL', 'faderR']) { const F = FAD[k]; s += `<rect x="${F.x - 4}" y="${F.y0 - 4}" width="8" height="${F.y1 - F.y0 + 8}" rx="4" fill="#05030c" stroke="${F.col}" stroke-opacity=".5"/>`; for (let i = 0; i <= 4; i++) s += `<path d="M${F.x - 14} ${f1(lerp(F.y0, F.y1, i / 4))}h6M${F.x + 8} ${f1(lerp(F.y0, F.y1, i / 4))}h6" stroke="#6f6496" stroke-width="1.5"/>`; s += `<text x="${k === 'faderL' ? F.x + 18 : F.x - 18}" y="${F.y0 + 4}" text-anchor="${k === 'faderL' ? 'start' : 'end'}" font-family="Fr" font-size="10" fill="${F.col}">${k === 'faderL' ? 'ARP' : 'MELODY'}</text><g id="db${k}"><rect x="-17" y="-9" width="34" height="18" rx="5" fill="#d9dde6" stroke="#111" stroke-width="1.5"/><path d="M-12 0H12" stroke="${F.col}" stroke-width="3"/></g>`; }
    s += `<rect x="${XF.x0 - 4}" y="${XF.y - 4}" width="${XF.x1 - XF.x0 + 8}" height="8" rx="4" fill="#05030c" stroke="${XF.col}" stroke-opacity=".5"/><text x="${XF.x0 - 14}" y="${XF.y + 4}" text-anchor="middle" font-family="Fr" font-size="12" fill="${XF.col}">A</text><text x="${XF.x1 + 14}" y="${XF.y + 4}" text-anchor="middle" font-family="Fr" font-size="12" fill="${XF.col}">B</text>`;
    s += `<g id="dbxf"><rect x="-10" y="-15" width="20" height="30" rx="5" fill="#d9dde6" stroke="#111" stroke-width="1.5"/><path d="M0 -10V10" stroke="${XF.col}" stroke-width="3"/></g>`;
    // the turntable
    s += `<circle cx="${DECK.x}" cy="${DECK.y}" r="${DECK.r + 6}" fill="#0a0814" stroke="${trim}" stroke-opacity=".6" stroke-width="2"/><g id="dbRec"><circle cx="0" cy="0" r="${DECK.r}" fill="url(#dbVinyl)"/>`;
    for (let i = 0; i < 6; i++) s += `<circle r="${DECK.r - 8 - i * 7}" fill="none" stroke="#fff" stroke-opacity=".06"/>`;
    s += `<circle r="24" id="dbLabel" fill="#ff4fa3"/><circle r="3" fill="#ddd"/><path d="M-16 -8A18 18 0 0 1 8 -16" fill="none" stroke="#fff" stroke-opacity=".7" stroke-width="3" stroke-linecap="round"/></g>`;
    s += `<g transform="translate(905 398)"><circle r="9" fill="url(#dbKnob)" stroke="#111"/><path d="M0 0L-26 92L-36 100" fill="none" stroke="#c8c8d6" stroke-width="4" stroke-linecap="round"/><rect x="-46" y="94" width="18" height="12" rx="3" fill="#c8c8d6" transform="rotate(30 -37 100)"/></g>`;
    // the energy meter and the BASS knob
    s += `<path d="${rr(954, 388, 194, 54, 8)}" fill="#05030c" stroke="#5dff8a" stroke-opacity=".45" stroke-width="1.5"/><g id="dbMeter"></g><text x="960" y="460" font-family="Fr" font-size="13" fill="#5dff8a" letter-spacing="2">ENERGY</text><text id="dbBand" x="1144" y="460" text-anchor="end" font-family="Fr" font-size="13" fill="#fff" letter-spacing="1"></text>`;
    s += `<text x="1006" y="506" text-anchor="middle" font-family="Fr" font-size="19" fill="#5dff8a" letter-spacing="2">BASS</text><circle id="dbDropLed" cx="1006" cy="522" r="5" fill="#2a3a2a"/>`;
    s += `<g id="dbTicks"></g><g transform="translate(${KNOB.x} ${KNOB.y})"><circle r="${KNOB.r + 5}" fill="#05030c"/><g id="dbKnob"><circle r="${KNOB.r}" fill="url(#dbKnob)" stroke="#000" stroke-width="2"/>`;
    for (let i = 0; i < 12; i++) s += `<path d="M0 ${-KNOB.r + 2}V${-KNOB.r + 7}" stroke="#000" stroke-opacity=".5" stroke-width="2" transform="rotate(${i * 30})"/>`;
    s += `<path d="M0 -6V${-KNOB.r + 6}" stroke="#5dff8a" stroke-width="4" stroke-linecap="round"/></g></g>`;
    // the prompts' rings, the hands' marks
    s += `<g id="dbRings"></g><g id="dbFlash"></g>`;
    booth.innerHTML = `<svg xmlns="${NS}" viewBox="0 0 1170 540">${s}</svg>`;
    BT.diff = booth.querySelector('#dbDiff'); BT.list = booth.querySelector('#dbList'); BT.play = booth.querySelector('#dbPlay');
    BT.pads = PADS.map((p, i) => booth.querySelector('#dbPad' + i)); BT.fL = booth.querySelector('#dbfaderL'); BT.fR = booth.querySelector('#dbfaderR'); BT.xf = booth.querySelector('#dbxf');
    BT.rec = booth.querySelector('#dbRec'); BT.label = booth.querySelector('#dbLabel'); BT.meter = booth.querySelector('#dbMeter'); BT.knob = booth.querySelector('#dbKnob'); BT.ticks = booth.querySelector('#dbTicks');
    BT.rings = booth.querySelector('#dbRings'); BT.flash = booth.querySelector('#dbFlash'); BT.led = booth.querySelector('#dbDropLed'); BT.eq = [...booth.querySelectorAll('.eq')];
    for (let i = 0; i < 16; i++) { const x = 962 + i * 11.6, h = 8 + i * 2; BT.meter.insertAdjacentHTML('beforeend', `<rect x="${f1(x)}" y="${f1(437 - h)}" width="8.6" height="${f1(h)}" rx="2" fill="hsl(${130 - i * 14} 95% 58%)" opacity=".15"/>`); }
    BT.band = booth.querySelector('#dbBand');
    BT.bars = [...BT.meter.children];
    for (let i = 0; i < 11; i++) { const a = (-135 + i * 27) * Math.PI / 180; BT.ticks.insertAdjacentHTML('beforeend', `<circle cx="${f1(KNOB.x + Math.sin(a) * (KNOB.r + 11))}" cy="${f1(KNOB.y - Math.cos(a) * (KNOB.r + 11))}" r="3" fill="#5dff8a" opacity=".2"/>`); }
    BT.tick = [...BT.ticks.children];
    BT.k = ''; buildButtons(); drawList();
  }
  const BT = {};
  // the soundtrack's buttons, the difficulty, PLAY: real buttons over the booth
  const bks = {};
  function buildButtons() {
    if (bks.play) return;
    const mk = (id, x, y, w, h, label, fn) => { const b = $('button', 'bk', booth); b.style.cssText = `left:${x}px;top:${y}px;width:${w}px;height:${h}px`; b.setAttribute('aria-label', label); b.onclick = e => { e.stopPropagation(); M.on(); fn(); }; bks[id] = b; return b; };
    R.TRACKS.forEach((T, i) => mk('t' + i, 24, 412 + i * 29.5, 212, 27, T.name, () => pickTrack(i)));
    mk('play', 244, 412, 84, 118, 'Play', () => playPressed());
    mk('diff', 214, 384, 114, 24, 'How hard', () => { if (mode === 'booth' && !blitz) { M.tap(); diffCard(); } });
    // the performance controls: pointers on the booth (see "your fingers")
    const ctlEl = (id, x, y, w, h, label) => { const d = $('div', 'ctl', booth); d.style.cssText += `left:${x}px;top:${y}px;width:${w}px;height:${h}px`; d.dataset.ctl = id; d.setAttribute('role', 'button'); d.setAttribute('aria-label', label); return d; };
    PADS.forEach((p, i) => ctlEl(p.id, p.x - 5, p.y - 5, p.w + 10, p.h + 10, 'Pad ' + (i + 1)));
    ctlEl('faderL', 350, 444, 60, 92, 'Arpeggio fader'); ctlEl('faderR', 600, 444, 60, 92, 'Melody fader');
    ctlEl('xf', 420, 488, 172, 48, 'Crossfader');
    ctlEl('deck', DECK.x - 84, DECK.y - 80, 168, 160, 'Turntable');
    ctlEl('bass', KNOB.x - 60, KNOB.y - 44, 120, 90, 'Bass knob');
  }
  // the list: the four tracks, each with its stars on the difficulty picked; the one picked lit, the one playing bouncing
  function drawList() {
    if (!BT.list) return;
    const on = blitz && G ? G.segAt(Math.max(0, gt)).track : track, playing = (mode === 'play' || mode === 'tip') && G && !G.over, k = [on, diff, blitz, playing, mode === 'booth', tier, SAVE.stars[diff].join(), G ? G.round : 0].join('|');
    if (k === BT.k) return; BT.k = k;
    BT.list.innerHTML = R.TRACKS.map((T, i) => {
      const y = 412 + i * 29.5, sel = i === on, c = T.col[0], st = SAVE.stars[diff][i] || 0;
      const stars = blitz ? '' : [0, 1, 2].map(j => `<path transform="translate(${206 + j * 11} ${y + 13.5}) scale(.42)" d="M0 -11L3.2 -3.6L11 -3.4L4.9 1.6L7 9.4L0 4.9L-7 9.4L-4.9 1.6L-11 -3.4L-3.2 -3.6Z" fill="${j < st ? '#ffd23f' : '#4a3d6e'}"/>`).join('');
      return `<path d="M${30} ${y}H${230}Q${236} ${y} ${236} ${y + 6}V${y + 21}Q${236} ${y + 27} ${230} ${y + 27}H${30}Q${24} ${y + 27} ${24} ${y + 21}V${y + 6}Q${24} ${y} ${30} ${y}Z" fill="${sel ? c : '#1d1440'}" fill-opacity="${sel ? 0.3 : 1}" stroke="${sel ? c : '#5a4a8a'}" stroke-width="${sel ? 2.4 : 1.4}"/>
        <text x="36" y="${y + 18.5}" font-family="Fr" font-size="13.5" fill="${sel ? '#fff' : '#cbbcf2'}" letter-spacing=".6">${T.name.toUpperCase()}</text>${sel && playing ? `<g class="eqi" transform="translate(${blitz ? 214 : 186} ${y + 19})" fill="${c}"><rect x="0" width="3" height="8" y="-8"/><rect x="4.5" width="3" height="12" y="-12"/><rect x="9" width="3" height="6" y="-6"/></g>` : ''}${stars}`;
    }).join('');
    const dc = ['#4cae5c', '#e7a21a', '#e0533d'][diff];
    BT.diff.innerHTML = blitz ? `<path d="M222 386H320Q326 386 326 392V400Q326 406 320 406H222Q216 406 216 400V392Q216 386 222 386Z" fill="#d63fb4"/><text x="271" y="401" text-anchor="middle" font-family="Fr" font-size="12.5" fill="#fff" letter-spacing="1">BLITZ</text>`
      : `<path d="M222 386H320Q326 386 326 392V400Q326 406 320 406H222Q216 406 216 400V392Q216 386 222 386Z" fill="${dc}"/><text x="${mode === 'booth' ? 265 : 271}" y="401" text-anchor="middle" font-family="Fr" font-size="12.5" fill="#fff" letter-spacing="1">${R.DIFF_NAME[diff]}</text>${mode === 'booth' ? '<path d="M308 393l4 5 4-5" stroke="#fff" stroke-width="2" fill="none"/>' : ''}`;
    const pc = mode === 'booth' ? '#5dff8a' : '#ff5fd0';
    BT.play.innerHTML = `<path d="M256 412H318Q328 412 328 422V520Q328 530 318 530H256Q246 530 246 520V422Q246 412 256 412Z" fill="${pc}" fill-opacity="${mode === 'booth' ? 0.22 : 0.12}" stroke="${pc}" stroke-width="2.6"/>` +
      (mode === 'booth' ? `<path id="dbTri" d="M276 446L306 466L276 486Z" fill="${pc}"/><text x="287" y="514" text-anchor="middle" font-family="Fr" font-size="18" fill="#fff" letter-spacing="1.5">PLAY</text>`
        : `<text x="287" y="452" text-anchor="middle" font-family="Fr" font-size="13" fill="#fff" letter-spacing="1">${blitz ? 'TRACK' : 'ON AIR'}</text><text x="287" y="482" text-anchor="middle" font-family="Fr" font-size="${blitz ? 26 : 15}" fill="${pc}">${blitz ? (G ? G.round + 1 : 1) : '●'}</text><rect x="256" y="500" width="62" height="8" rx="4" fill="#05030c"/><rect id="dbProg" x="256" y="500" width="0" height="8" rx="4" fill="${pc}"/>`);
    for (let i = 0; i < 4; i++) { const b = bks['t' + i]; b.disabled = mode !== 'booth'; b.setAttribute('aria-pressed', String(i === on)); }
    bks.play.disabled = mode !== 'booth'; bks.diff.disabled = mode !== 'booth' || blitz;
    BT.label.setAttribute('fill', R.TRACKS[on].col[0]);
  }

  // ---- the squishies ---------------------------------------------------------------------------------------------------------
  const CR = {};
  function creature(key) {
    if (CR[key]) return CR[key];
    const el = $('div', 'cr', crl); el.innerHTML = '<div></div>'; el.style.visibility = 'hidden';
    let rig = null; try { rig = window.RiveRig.mount(el.lastChild, key, { fidgets: false, look: 3 }); } catch (e) { console.warn('rig', key, e); }
    return (CR[key] = { key, el, rig, x: 0, y: 0, s: 120, st: '', pop: 0, trip: 0, until: 0, slot: 0 });
  }
  const ext = (c, o) => { try { c.rig && c.rig.ext(o); } catch (e) { /* none */ } };
  const playMove = (c, m) => { if (c.st === m) return; c.st = m; try { c.rig && c.rig.play(m); } catch (e) { /* none */ } };
  function drawC(c, dx, dy, k) { const s = c.s * (k || 1), ox = c.x - s / 2 + (dx || 0), oy = c.y - 0.93 * s + (dy || 0); c.el.style.transform = `translate(${f1(ox)}px,${f1(oy)}px) scale(${(s / 100).toFixed(4)})`; }
  // the dancers on the floor: up to six in a gentle arc, the middle ones a step further back
  let DANCERS = [];
  function lineUp(keys) {
    for (const k in CR) CR[k].el.style.visibility = 'hidden';
    const n = keys.length, step = n > 1 ? Math.min(150, 760 / (n - 1)) : 0, s = n <= 3 ? 150 : n <= 5 ? 138 : 126;
    DANCERS = keys.map((k, i) => { const c = creature(k), u = n > 1 ? i / (n - 1) - 0.5 : 0; c.x = 585 + (i - (n - 1) / 2) * step; c.y = 352 - 16 * (1 - 4 * u * u); c.s = s; c.slot = i; c.el.style.visibility = ''; c.st = ''; return c; });
    // the tags and rings
    tagL.innerHTML = DANCERS.map((c, i) => `<g data-i="${i}"><path d="M-23 -15H23Q29 -15 29 -9V7Q29 13 23 13H7L0 21L-7 13H-23Q-29 13 -29 7V-9Q-29 -15 -23 -15Z" fill="#160a2e" fill-opacity=".86" stroke="${PCOL[i]}" stroke-width="2.6"/><text y="6" text-anchor="middle" font-family="Fr" font-size="18" fill="${PCOL[i]}">P${i + 1}</text></g>`).join('');
    ringL.innerHTML = `<defs>${PCOL.map((c, i) => `<radialGradient id="dbRg${i}"><stop offset=".55" stop-color="${c}" stop-opacity="0"/><stop offset=".9" stop-color="${c}" stop-opacity=".55"/><stop offset="1" stop-color="${c}" stop-opacity="0"/></radialGradient>`).join('')}</defs>` +
      DANCERS.map((c, i) => `<g data-i="${i}"><ellipse rx="${f1(c.s * 0.46)}" ry="${f1(c.s * 0.13)}" fill="url(#dbRg${i})"/><ellipse class="rg" rx="${f1(c.s * 0.38)}" ry="${f1(c.s * 0.1)}" fill="none" stroke="${PCOL[i]}" stroke-width="3"/><g class="fp"></g></g>`).join('');
    DANCERS.forEach((c, i) => { c.tag = tagL.children[i]; c.ring = ringL.children[i + 1]; c.rg = c.ring.querySelector('.rg'); c.fp = c.ring.querySelector('.fp'); });
  }

  // ---- the game ------------------------------------------------------------------------------------------------------------------
  let mode = 'pick', tier = 3, picks = null, diff = clamp(SAVE.diff | 0, 0, 2), track = clamp(SAVE.track | 0, 0, 3), blitz = false;
  let G = null, t0 = 0, gt = 0, clock = null, endAt = 0, run = 0, before = {}, result0 = null, popN = 0, beatPrev = -1, hold = null, tipNow = null, xfPos = 0, wildSince = 0;
  const fader = { faderL: 0, faderR: 0 };
  tier = clamp(load('dropbeat.tier', 3) | 0, 1, 5);
  function setTier(t) {
    const have = Object.keys(window.DROP_ROOMS || {}).map(Number); tier = clamp(t | 0, 1, 5); if (have.length && have.indexOf(tier) < 0) tier = have[have.length - 1];
    store('dropbeat.tier', tier); roomImg.src = (window.DROP_ROOMS || {})[tier] || ''; drawBooth();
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
    show(null); drawList();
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
        if (DANCERS.length) { const c = DANCERS[Math.floor(Math.random() * DANCERS.length)]; c.trip = 1; ext(c, { frown: 0.5, smile: -0.3 }); setTimeout(() => ext(c, { frown: 0, smile: 0.4 }), 700); }
      } else if (e.type === 'stray') { M.stray(); }
      else if (e.type === 'band') {
        const up = ['low', 'groove', 'hype', 'wild'].indexOf(e.to) > ['low', 'groove', 'hype', 'wild'].indexOf(e.from);
        if (up && e.to === 'wild') { banner('THE CROWD GOES WILD!', '', 1.3); M.cheer(1.2); wildSince = gt; }
        else if (up && e.to === 'hype') banner('HYPED!', '', 0.9);
        else if (!up && e.to === 'low') banner('KEEP THE ENERGY UP!', 'Hit the glowing controls on the beat', 1.4);
      } else if (e.type === 'seg') { drawList(); }
      else if (e.type === 'fizzle') { M.windDown(); M.sad(); banner('THE PARTY FIZZLED...', blitz ? '' : 'The crowd ran out of energy', 2); endAt = performance.now() + 2200; for (const c of DANCERS) { playMove(c, 'idle'); ext(c, { frown: 0.5, smile: -0.4 }); } }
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
    const at = ctlAt(p.ctl), w = 330, x = clamp(at.x - w / 2, 14, 1170 - w - 14), y = (p.ctl === 'deck' ? 300 : p.ctl === 'bass' ? 330 : 318) - 118;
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
  function word(text, x, y, col, size) { const X = clamp(x, 80, 1090); for (let i = WORDS.length - 1; i >= 0; i--) if (Math.abs(WORDS[i].x - X) < 120 && Math.abs(WORDS[i].y - y) < 40) WORDS.splice(i, 1); WORDS.push({ text, x: X, y, col, size, t: 0 }); if (WORDS.length > 6) WORDS.shift(); }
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
    if (!picks) { const last = (SAVE.squad || []).filter(k => KEYS.indexOf(k) >= 0); picks = new Set(last.length ? last : KEYS.slice().sort((a, b) => FUN[a] - FUN[b]).slice(0, 6)); }
    lineUp([...picks].slice(0, 6)); idleDance();
    drawPick(); setTimeout(() => { if (mode === 'pick') drawPick(); }, 500);   // (again once every rig has drawn: the portraits)
  }
  function tile(k) {
    const m = clamp(FUN[k], 0, 100), on = picks.has(k), c = creature(k), pic = c.el.lastChild ? c.el.lastChild.innerHTML : '', i = [...picks].indexOf(k);
    return `<button class="sq${on ? ' on' : ''}" data-k="${k}" aria-pressed="${on}" aria-label="${NAME[k]}, ${Math.round(m)} percent fun"><div class="pic">${pic}</div><b>${NAME[k]}</b><div class="bar"><i style="width:${m.toFixed(0)}%;background:${meterCol(m)}"></i></div><span class="pc">${m >= 99.5 ? 'Full of fun!' : Math.round(m) + '% fun'}</span>${on ? `<span class="ck" style="background:${PCOL[i] || '#999'};color:#1a0b33">P${i + 1}</span>` : ''}</button>`;
  }
  function drawPick() {
    const n = picks.size;
    show(`<h2>WHO’S DANCING?</h2><div class="sub">Up to six on the floor; the ones who need fun are picked for you.</div>
      <div class="squad">${KEYS.map(tile).join('')}</div>
      <div class="row"><button class="b" data-next${n ? '' : ' disabled'}>${n ? 'LET’S DANCE' : 'PICK SOMEONE'}</button></div>
      <div class="note tiers">Your Dance Room’s renovation: ${Object.keys(window.DROP_ROOMS || {}).map(Number).map(t => `<button class="tr${t === tier ? ' on' : ''}" data-tier="${t}" aria-label="Tier ${t}">Tier ${t}</button>`).join('')}</div>
      <div class="note" style="margin-top:5px">A sketch: in the app, your own room and fun meters. <button class="lnk" data-bored>Bore them</button> · <button class="lnk" data-tips>Tips again</button></div>`, { title: true });
  }
  // the hub: REGULAR MODE and BLITZ MODE (Games/Shared/ModeHub)
  function hub() {
    if (G) stopSet(); mode = 'hub'; blitz = false; idleDance();
    const stars = SAVE.stars.reduce((a, r) => a + r.reduce((x, y) => x + y, 0), 0);
    const room = `background-image:url('${(window.DROP_ROOMS || {})[tier] || ''}')`;
    const mini = (n, col) => DANCERS.slice(0, n).map((c, i) => { const s = 64, x = 160 + (i - (n - 1) / 2) * 62; return `<svg viewBox="0 0 100 100" width="${s}" height="${s}" style="position:absolute;left:${x - s / 2}px;top:${118 - s * 0.93}px;width:${s}px;height:${s}px;overflow:visible">${(c.el.lastChild.querySelector('svg') || {}).innerHTML || ''}</svg>`; }).join('');
    const lasers = cols => `<svg viewBox="0 0 320 150"><rect width="320" height="150" fill="#1a0b33" opacity=".45"/>${[0, 1, 2, 3].map(i => `<path d="M${i % 2 ? 330 : -10} -10L${60 + i * 70} 150" stroke="${cols[i % 3]}" stroke-width="3" opacity=".8"/>`).join('')}<path d="M-10 132Q160 98 330 132" stroke="${cols[1]}" stroke-width="4" fill="none"/></svg>`;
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
    if (D.bored != null) { KEYS.forEach(k => { FUN[k] = Math.round(5 + Math.random() * 55); }); store('dropbeat.fun', FUN); picks = new Set(KEYS.slice().sort((a, b) => FUN[a] - FUN[b]).slice(0, 6)); SAVE.squad = null; save(); pickCard(); return; }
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
      const bar = BT.play && booth.querySelector('#dbProg'); if (bar && !blitz) bar.setAttribute('width', f1(62 * clamp(gt / G.end, 0, 1)));
    } else {
      // between sets: a slow groove for the room, lights low
      spb = 60 / 96; idleBeat += dt / spb; beat = idleBeat; E = mode === 'booth' ? 40 : 34; band = 'groove';
    }
    energyShown = lerp(energyShown, E, Math.min(1, dt * 6));
    const ph = beat - Math.floor(beat), pulse = Math.pow(1 - ph, 3), lvl = clamp(energyShown / 100, 0, 1), T = now / 1000;
    // the club's dark: lifts with the energy
    dimR.setAttribute('opacity', (0.9 - 0.32 * lvl - (band === 'wild' ? 0.06 * pulse : 0)).toFixed(3));
    // the floor's glowing edge, the pools of light
    const ec = cols[Math.floor(beat / 4) % 3];
    edgeG.setAttribute('stroke', ec); edgeG.setAttribute('opacity', (0.35 + 0.45 * lvl + 0.25 * pulse * lvl).toFixed(2));
    POOLS.forEach((p, i) => { tint(i, cols[(i + Math.floor(beat / 8)) % 3]); const x = 585 + Math.sin(T * 0.5 + i * 1.9 + Math.floor(beat / 2) * 0.7) * 420, y = floorY(x) + 70 + Math.cos(T * 0.7 + i) * 50 + 40; p.setAttribute('transform', `translate(${f1(x)} ${f1(Math.min(330, y))})`); p.setAttribute('opacity', (0.12 + 0.35 * lvl * (0.5 + 0.5 * pulse)).toFixed(2)); });
    // the beams from the ceiling: more and faster the wilder
    const nb = band === 'low' ? 1 : band === 'groove' ? 3 : 5;
    BEAMS.forEach((b, i) => { const on = [2, 0, 4, 1, 3].indexOf(i) < nb, a = Math.sin(T * (0.5 + lvl * 1.2) + b.ph) * (18 + 14 * lvl); b.el.style.display = on ? '' : 'none'; if (!on) return; b.el.setAttribute('transform', `translate(${b.x} -12) rotate(${f1(a)})`); b.el.setAttribute('opacity', (0.22 + 0.35 * lvl).toFixed(2)); b.el.lastChild.setAttribute('fill', GSTOP[i].c || '#fff'); });
    // the lasers: from the top corners, fanning, from HYPED up
    const nl = band === 'wild' ? 6 : band === 'hype' ? 3 : 0;
    LASERS.forEach(L => { const on = L.k < nl && !calm; L.el.style.display = on ? '' : 'none'; if (!on) return; const x = L.side ? 1150 : 20, base = L.side ? 180 - 35 : 35, a = base + (L.side ? -1 : 1) * (L.k * 9 + Math.sin(T * (1.1 + L.k * 0.3) + L.k) * 16 * (band === 'wild' ? 1.4 : 1)); const c = cols[(L.k + L.side) % 3]; L.el.setAttribute('transform', `translate(${x} 18) rotate(${f1(a)})`); L.el.setAttribute('stroke', c); L.el.setAttribute('opacity', (0.55 + 0.45 * pulse).toFixed(2)); });
    strobeT = Math.max(0, strobeT - dt * 3); strobe.setAttribute('opacity', calm ? '0' : (strobeT * 0.35 + (band === 'wild' && playing ? pulse * 0.05 : 0)).toFixed(3));
    // the crowd: bobbing on the beat, arms up the wilder it is
    const bob = band === 'low' ? 2 : band === 'groove' ? 5 : band === 'hype' ? 9 : 14, armsUp = band === 'low' ? 0 : band === 'groove' ? 0.25 : band === 'hype' ? 0.6 : 1;
    for (const c of CROWD) {
      const p2 = ((beat + c.lag) % 1 + 1) % 1, b2 = Math.pow(Math.sin(Math.PI * p2), 2), jump = band === 'wild' && Math.floor(beat + c.ph) % 4 === 0 ? 10 * b2 : 0;
      c.el.setAttribute('transform', `translate(${f1(c.x - 50 * c.sc)} ${f1(c.base - 160 * c.sc - bob * b2 * c.sc - jump)}) scale(${c.sc.toFixed(3)})`);
      const up = clamp(armsUp + Math.sin(T * c.sp + c.ph) * 0.25, 0, 1), aL = lerp(18, 150, up) + Math.sin(beat * Math.PI + c.ph) * 14 * up, aR = lerp(18, 150, up) + Math.sin(beat * Math.PI + c.ph + 1) * 14 * up;
      c.aL.setAttribute('transform', `translate(30 104) rotate(${f1(aL)})`); c.aR.setAttribute('transform', `translate(70 104) rotate(${f1(-aR)})`);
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
      if (c.tag) c.tag.setAttribute('transform', `translate(${f1(c.x + side)} ${f1(c.y - 0.93 * c.s + dy - 12)})`);
      if (c.ring) { const ringPulse = 1 + 0.12 * pulse * lvl + 0.35 * c.pop; c.ring.setAttribute('transform', `translate(${f1(c.x + side * 0.5)} ${f1(c.y + 2)})`); c.rg.setAttribute('transform', `scale(${ringPulse.toFixed(3)})`); c.ring.setAttribute('opacity', (0.45 + 0.55 * lvl).toFixed(2)); }
    });
    // the booth: faders, crossfader, the record spinning, the knob, the pads, the meter, the rings
    if (BT.fL) {
      for (const k of ['faderL', 'faderR']) { const F = FAD[k]; (k === 'faderL' ? BT.fL : BT.fR).setAttribute('transform', `translate(${F.x} ${f1(lerp(F.y1, F.y0, fader[k]))})`); }
      BT.xf.setAttribute('transform', `translate(${f1(lerp(XF.x0, XF.x1, xfPos))} ${XF.y})`);
      if (playing && mode === 'play' && !(TOUCH.size && [...TOUCH.values()].some(t => t.ctl === 'deck'))) recSpin += dt * 2 * Math.PI * 0.55;
      BT.rec.setAttribute('transform', `translate(${DECK.x} ${DECK.y}) rotate(${(recSpin * 180 / Math.PI % 360).toFixed(1)})`);
      if (!TOUCH.size || ![...TOUCH.values()].some(t => t.ctl === 'bass')) knobTurn = lerp(knobTurn, 0, Math.min(1, dt * 2.5));
      BT.knob.setAttribute('transform', `rotate(${f1(-120 + knobTurn * 100)})`);
      BT.eq.forEach((e, i) => e.setAttribute('transform', `rotate(${f1(Math.sin(T * (1.3 + i * 0.4) + i) * 40 * (playing ? 1 : 0.3))})`));
      const lit = Math.round(energyShown / 100 * 16); if (BT.band) { const w = playing ? { low: 'LOW', groove: 'GROOVY', hype: 'HYPED!', wild: 'WILD!!' }[band] : ''; if (BT.band.textContent !== w) BT.band.textContent = w; }
      BT.bars.forEach((r, i) => r.setAttribute('opacity', i < lit ? (i >= lit - 3 ? 0.6 + 0.4 * pulse : 0.95).toFixed(2) : '0.13'));
      PADS.forEach((p, i) => { const f = FLASH[p.id] || 0; BT.pads[i].firstChild.setAttribute('fill-opacity', (0.16 + Math.max(0, f) * 0.7).toFixed(2)); BT.pads[i].firstChild.setAttribute('stroke', f < 0 ? '#ff5f5f' : p.col); });
      for (const k in FLASH) { const v = FLASH[k]; FLASH[k] = v > 0 ? Math.max(0, v - dt * 4) : Math.min(0, v + dt * 3); if (!FLASH[k]) delete FLASH[k]; }
      pulsePlay = Math.max(0, pulsePlay - dt);
      const tri = booth.querySelector('#dbTri'); if (tri) tri.setAttribute('transform', `translate(287 466) scale(${(1 + 0.12 * pulse).toFixed(3)}) translate(-287 -466)`);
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
      c.fp.innerHTML = `<ellipse cx="${f1(x - c.x)}" cy="${f1(y - c.y)}" rx="${f1(c.s * 0.07)}" ry="${f1(c.s * 0.03)}" fill="${PCOL[c.slot]}" opacity=".9"/>`;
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
          const r = DECK.r * (1 + 0.7 * u) + 4; h += `<circle cx="${DECK.x}" cy="${DECK.y}" r="${f1(r)}" fill="none" stroke="${col}" stroke-width="5" opacity="${o}"/><path d="M${DECK.x - 40} ${DECK.y - 92}l-10 8 10 8M${DECK.x + 40} ${DECK.y - 92}l10 8 -10 8M${DECK.x - 48} ${DECK.y - 84}H${DECK.x + 48}" fill="none" stroke="${col}" stroke-width="4" stroke-linecap="round" opacity="${o}" transform="translate(${f1(Math.sin(gt * 14) * 8)} 0)"/><text x="${DECK.x}" y="${DECK.y - 98}" text-anchor="middle" font-family="Fr" font-size="15" fill="#fff" opacity="${o}">SCRATCH!</text>`;
        } else if (p.kind === 'drop') {
          const r = KNOB.r * (1 + 1.6 * u) + 6, left = (p.t - gt) / G.segs[p.seg].spb, n = Math.ceil(left);
          h += `<circle cx="${KNOB.x}" cy="${KNOB.y}" r="${f1(r)}" fill="${col}" fill-opacity="${(0.12 * op).toFixed(2)}" stroke="${col}" stroke-width="5" opacity="${o}"/><path d="M${KNOB.x - 40} ${KNOB.y + 6}A40 40 0 0 1 ${KNOB.x + 28} ${KNOB.y - 30}" fill="none" stroke="#fff" stroke-width="3.5" opacity="${o}"/><path d="M${KNOB.x + 20} ${KNOB.y - 38}l10 8 -12 4" fill="none" stroke="#fff" stroke-width="3.5" stroke-linejoin="round" opacity="${o}"/>`;
          if (left <= 4.2) { const big = n <= 0 ? 'DROP!' : n <= 3 ? String(n) : 'GET READY...', k = 1 + 0.25 * Math.pow(1 - (left - Math.floor(left)), 3); BAN = null; bannerG.innerHTML = '';
            h += `<g transform="translate(585 96) scale(${k.toFixed(3)})"><text text-anchor="middle" font-family="Fr" font-size="${n <= 3 ? 64 : 40}" fill="${n <= 0 ? '#fff' : col}" stroke="#2a1250" stroke-width="13" paint-order="stroke">${big}</text><text y="${n <= 3 ? 36 : 30}" text-anchor="middle" font-family="Nu" font-weight="800" font-size="19" fill="#fff" stroke="#2a1250" stroke-width="7" paint-order="stroke">Turn the BASS knob on the drop!</text></g>`; }
          BT.tick.forEach((t, i) => t.setAttribute('opacity', i < Math.round((1 - clamp(left / 4, 0, 1)) * 11) ? '1' : '0.2'));
          BT.led.setAttribute('fill', n <= 1 && Math.sin(gt * 30) > 0 ? '#5dff8a' : '#2a3a2a');
        }
      }
    }
    for (const k in FLASH) { if (k.startsWith('pad')) continue; const v = FLASH[k], at = ctlAt(k), c = v < 0 ? '#ff5f5f' : CTL_COL[k]; h += `<circle cx="${f1(at.x)}" cy="${f1(at.y)}" r="${f1((k === 'deck' ? DECK.r : k === 'bass' ? KNOB.r : 18) + 10 * (1 - Math.abs(v)))}" fill="none" stroke="${c}" stroke-width="5" opacity="${Math.abs(v).toFixed(2)}"/>`; }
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
  function fit() { const w = innerWidth - 22, h = innerHeight - 22, k = Math.min(w / 1170, h / 540); BOX.style.width = 1170 * k + 'px'; BOX.style.height = 540 * k + 'px'; S.style.transform = `scale(${k})`; }
  addEventListener('resize', fit); fit();
  const boot = () => { if (!window.RiveRig || !window.RiveRig.REST) { setTimeout(boot, 30); return; } setTier(tier); pickCard(); requestAnimationFrame(frame); };
  boot();
  // for the checks (tools/shots.mjs): the state, and a set started part way through
  window.__db = {
    get mode() { return mode; }, get G() { return G; }, get gt() { return gt; }, get dancers() { return DANCERS.map(c => c.key); },
    pickCard, hub, diffCard, blitzIntro, rulesCard, toBooth, begin, result, setTier, back, resumeTip,
    picks: ks => { picks = new Set(ks); lineUp(ks); idleDance(); },
    // a set from `at` s with the prompts before it hit (`energy`: where the crowd is)
    warp(opts) { toBooth(!!opts.blitz); begin(opts); for (const p of G.prompts) if (p.t < (opts.at || 0)) { p.st = 'hit'; p.j = 'perfect'; G.n.perfect++; G.val++; G.cnt++; G.combo++; G.score += Math.round(7 * G.mult()); } G.best = G.combo; if (opts.energy != null) { G.energy = opts.energy; G.band = R.bandOf(G.energy); } G.t = opts.at || 0; if (opts.score != null) G.score = opts.score; },
    input(ctl, how) { G.input(ctl, nowSet(), how || null); onEvents(G.events); },
    auto(v) { AUTO = !!v; },
    seen: v => { SEEN = v ? { pad: 1, fader: 1, xf: 1, scratch: 1, drop: 1 } : {}; store('dropbeat.tips', SEEN); },
    fun: f => { Object.assign(FUN, f); store('dropbeat.fun', FUN); },
  };
})();
