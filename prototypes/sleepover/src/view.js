// Shh! Sleepover: the drawing, the sounds and the cards (the rules are engine.js).
(() => {
  const { Game, LEVELS, BLITZ } = window.Sleepover;
  const $ = (t, c, p) => { const e = document.createElement(t); if (c) e.className = c; if (p) p.appendChild(e); return e; };
  const S = document.getElementById('s'), BOX = document.getElementById('box');
  const CAM = $('div', 'cam', S); let PAR = CAM;
  const clamp = (v, a, b) => Math.max(a, Math.min(b, v)), lerp = (a, b, t) => a + (b - a) * t, sm = (a, b, v) => { const x = clamp((v - a) / (b - a), 0, 1); return x * x * (3 - 2 * x); };
  const BR = '#4a2a18', NS = 'http://www.w3.org/2000/svg';
  const svg = (html, z, style) => { const d = $('div'); d.innerHTML = `<svg xmlns="${NS}" viewBox="0 0 1170 540" width="1170" height="540" style="z-index:${z};${style || ''}">${html}</svg>`; const e = d.firstChild; PAR.appendChild(e); return e; };
  window.SquishPerf = { rigCost: () => pillows(), rigStride: () => (Object.values(CR).filter(c => c.on).length > 3 ? 2 : 1) };
  const calm = matchMedia('(prefers-reduced-motion: reduce)').matches;

  // ---- the room (the house's own bedroom), window, string lights -----------------------------------------------------
  const im = $('img', 'full', CAM); im.src = window.BG; im.alt = ''; im.style.cssText = 'z-index:0;width:1170px;height:540px';
  const bulbs = []; for (let i = 0; i <= 22; i++) { const t = i / 22, seg = (t * 3) % 1; bulbs.push([372 + t * 560, 44 + Math.sin(seg * Math.PI) * 26]); }
  const room = svg(`<defs><linearGradient id="ns" x1="0" y1="0" x2="0" y2="1"><stop offset="0" stop-color="#1b2258"/><stop offset="1" stop-color="#4a4f9c"/></linearGradient>
    <radialGradient id="bg1"><stop offset="0" stop-color="#fff3b0" stop-opacity=".85"/><stop offset="1" stop-color="#ffe27a" stop-opacity="0"/></radialGradient>
    <radialGradient id="lg"><stop offset="0" stop-color="#fff3b8" stop-opacity=".8"/><stop offset="1" stop-color="#ffe9a0" stop-opacity="0"/></radialGradient></defs>
    <rect x="202.5" y="165.5" width="49" height="86" fill="url(#ns)"/><rect x="255" y="165.5" width="48" height="86" fill="url(#ns)"/>
    <circle cx="226" cy="190" r="13" fill="#fff6cf"/><circle cx="232" cy="186" r="11" fill="#232a63"/>${[[243, 175], [212, 214], [268, 180], [290, 196], [278, 222], [240, 230], [262, 240]].map(p => `<circle cx="${p[0]}" cy="${p[1]}" r="1.3" fill="#fff"/>`).join('')}
    <rect x="200" y="206" width="104" height="3.6" fill="#f4efe4"/>
    <path d="M${bulbs.map(b => b.map(v => v.toFixed(1)).join(' ')).join(' L')}" fill="none" stroke="#5b4a6e" stroke-width="1.6"/>
    <g id="glow">${bulbs.map(b => `<circle cx="${b[0]}" cy="${b[1] + 6}" r="17" fill="url(#bg1)"/>`).join('')}</g>${bulbs.map((b, i) => `<ellipse cx="${b[0]}" cy="${b[1] + 6}" rx="3.6" ry="5" fill="${['#ffd66b', '#ff9ec4', '#8fd9ff', '#b6f0a0'][i % 4]}" stroke="${BR}" stroke-width="1"/>`).join('')}`, 1);

  // the nightstand, the lamp (tap it) and the alarm clock (tap it)
  svg(`<ellipse cx="322" cy="366" rx="52" ry="11" fill="#3a1f10" opacity=".3"/><path d="M280 296h84v66h-84z" fill="#b9794a" stroke="${BR}" stroke-width="3" stroke-linejoin="round"/><rect x="274" y="287" width="96" height="13" rx="4" fill="#cf9160" stroke="${BR}" stroke-width="3"/>
    <rect x="288" y="306" width="68" height="23" rx="4" fill="#a96a3d" stroke="#7d4824" stroke-width="2"/><rect x="288" y="333" width="68" height="23" rx="4" fill="#a96a3d" stroke="#7d4824" stroke-width="2"/><circle cx="322" cy="317" r="4" fill="#ffd66b" stroke="${BR}" stroke-width="1.5"/><circle cx="322" cy="345" r="4" fill="#ffd66b" stroke="${BR}" stroke-width="1.5"/>
    <path d="M300 287c-3-18 4-22 4-30h14c0 8 7 12 4 30z" fill="#8fd0d6" stroke="${BR}" stroke-width="2.6"/><path id="shade" d="M293 257l8-34h20l8 34z" fill="#e9d6ae" stroke="${BR}" stroke-width="2.6" stroke-linejoin="round"/>`, 2);
  const clock = svg(`<g id="clk"><circle cx="347" cy="274" r="13" fill="#ff7f6b" stroke="${BR}" stroke-width="2.4"/><circle cx="347" cy="274" r="9" fill="#fffaf0"/><path d="M347 274v-6M347 274l4 3" stroke="${BR}" stroke-width="1.8" stroke-linecap="round"/><circle cx="338" cy="260" r="4.4" fill="#ffd66b" stroke="${BR}" stroke-width="1.6"/><circle cx="356" cy="260" r="4.4" fill="#ffd66b" stroke="${BR}" stroke-width="1.6"/></g>`, 24);
  const clk = clock.querySelector('#clk'), shade = S.querySelector('#shade'), glow = room.querySelector('#glow');

  // ---- the bed -------------------------------------------------------------------------------------------------------
  const pilD = (w, h) => `M${-w / 2} ${-h / 2} Q0 ${-h / 2 - 5} ${w / 2} ${-h / 2} Q${w / 2 + 6} 0 ${w / 2} ${h / 2} Q0 ${h / 2 + 6} ${-w / 2} ${h / 2} Q${-w / 2 - 6} 0 ${-w / 2} ${-h / 2}Z`;
  const pil = (x, y, w, h, r, c, c2, sw) => `<g transform="translate(${x} ${y}) rotate(${r})"><path d="${pilD(w, h)}" fill="${c}" stroke="${BR}" stroke-width="${sw || 2.6}" stroke-linejoin="round"/><path d="M${-w / 2 + w * .07} ${h / 2 - h * .11} Q0 ${h / 2} ${w / 2 - w * .07} ${h / 2 - h * .11} Q${w / 2} 2 ${w / 2 - w * .05} ${-h / 2 + h * .15} Q${w / 2 - w * .08} ${h / 4} ${-w / 2 + w * .07} ${h / 2 - h * .11}" fill="${c2}" opacity=".9"/></g>`;
  const PC = [['#fffaf2', '#e9def5'], ['#ffe6f1', '#f6c9de'], ['#fff3c9', '#f2dd9a'], ['#e4f4ff', '#b9dcf5'], ['#e8f7dc', '#c5e3ae']];
  const bedB = svg(`<defs><linearGradient id="hb" x1="0" y1="0" x2="0" y2="1"><stop offset="0" stop-color="#f2a6c3"/><stop offset="1" stop-color="#d97fa6"/></linearGradient><linearGradient id="mt" x1="0" y1="0" x2="0" y2="1"><stop offset="0" stop-color="#e6dcf0"/><stop offset="1" stop-color="#fffdfa"/></linearGradient></defs>
    <ellipse cx="640" cy="496" rx="330" ry="22" fill="#2c170b" opacity=".35"/><path d="M398 400 V232 Q398 190 440 186 Q530 150 640 150 Q750 150 840 186 Q882 190 882 232 V400Z" fill="url(#hb)" stroke="${BR}" stroke-width="4" stroke-linejoin="round"/>
    <path d="M414 396 V238 Q416 205 448 202 Q540 168 640 168 Q740 168 832 202 Q864 205 866 238 V396Z" fill="#f7bcd2" stroke="#c96c95" stroke-width="2.5"/>
    ${[[470, 236], [555, 214], [640, 206], [725, 214], [810, 236], [512, 270], [598, 256], [682, 256], [768, 270]].map(p => `<circle cx="${p[0]}" cy="${p[1]}" r="6" fill="#e58bb0" stroke="#c96c95" stroke-width="2"/><path d="M${p[0] - 16} ${p[1] + 12}L${p[0]} ${p[1]}L${p[0] + 16} ${p[1] + 12}" stroke="#e58bb0" stroke-width="2" fill="none"/>`).join('')}
    <path d="M412 300 H868 L926 426 H354 Z" fill="url(#mt)" stroke="${BR}" stroke-width="4" stroke-linejoin="round"/><path d="M354 426 H926 V462 Q640 474 354 462 Z" fill="#f4ecf8" stroke="${BR}" stroke-width="4" stroke-linejoin="round"/><path d="M372 446 H908" stroke="#d9cbe6" stroke-width="3" stroke-dasharray="10 8"/>
    <path d="M344 452 Q640 470 936 452 V490 Q640 506 344 490Z" fill="#e490b3" stroke="${BR}" stroke-width="4" stroke-linejoin="round"/><path d="M356 466 Q640 482 924 466" stroke="#f7bcd2" stroke-width="5" fill="none" stroke-linecap="round"/>
    <rect x="352" y="486" width="30" height="28" rx="8" fill="#b9794a" stroke="${BR}" stroke-width="3.4"/><rect x="898" y="486" width="30" height="28" rx="8" fill="#b9794a" stroke="${BR}" stroke-width="3.4"/>`, 3);
  const bedPil = svg([482, 564, 644, 724, 800].map((x, i) => pil(x, 298, 98, 52, [-4, 3, -2, 4, -3][i], ...PC[i])).join(''), 4);
  // ---- the night, the light from the hall, the door, Mama Paws ---------------------------------------------------------
  const night = $('div', 'full', CAM); night.style.cssText = 'z-index:20;background:#777cbd;mix-blend-mode:multiply;opacity:0';
  const DX = 952, DY = 86, DW = 146, DH = 209;
  const beams = svg(`<defs><linearGradient id="cone" x1="1" y1="0" x2="0" y2=".7"><stop offset="0" stop-color="#ffd97a" stop-opacity=".95"/><stop offset=".55" stop-color="#ffc861" stop-opacity=".35"/><stop offset="1" stop-color="#ffc861" stop-opacity="0"/></linearGradient><radialGradient id="dg"><stop offset="0" stop-color="#ffe9a8" stop-opacity=".8"/><stop offset="1" stop-color="#ffd26a" stop-opacity="0"/></radialGradient><filter id="bl" x="-20%" y="-20%" width="140%" height="140%"><feGaussianBlur stdDeviation="9"/></filter></defs>
    <g id="moon"><path d="M196 318 H300 L276 420 H140 Z" fill="#9db4ff" opacity=".26" filter="url(#bl)"/></g><circle id="lampG" cx="311" cy="246" r="130" fill="url(#lg)"/>
    <g id="hallG"><path d="M${DX} ${DY + DH} H${DX + DW} L${DX + DW + 40} 560 H${DX - 210} Z" fill="url(#cone)" opacity=".7" filter="url(#bl)"/><path d="M${DX} ${DY + 30} V${DY + DH} L640 470 L650 220 Z" fill="url(#cone)" opacity=".55" filter="url(#bl)"/><circle cx="${DX + DW / 2}" cy="${DY + 120}" r="200" fill="url(#dg)"/></g>`, 21, 'mix-blend-mode:screen');
  const moon = beams.querySelector('#moon'), lampG = beams.querySelector('#lampG'), hallG = beams.querySelector('#hallG');
  const frame = svg(`<rect x="${DX - 13}" y="${DY - 13}" width="${DW + 26}" height="${DH + 13}" rx="5" fill="#fbf6ea" stroke="${BR}" stroke-width="3"/>`, 22);
  const hall = svg(`<defs><linearGradient id="hl" x1="0" y1="0" x2="0" y2="1"><stop offset="0" stop-color="#ffe9a8"/><stop offset="1" stop-color="#ffc861"/></linearGradient></defs><rect x="${DX}" y="${DY}" width="${DW}" height="${DH}" fill="url(#hl)"/><rect x="${DX}" y="${DY + DH - 46}" width="${DW}" height="46" fill="#e0a14e"/><rect x="${DX}" y="${DY + DH - 50}" width="${DW}" height="5" fill="#fff4d2"/><rect x="${DX + 16}" y="${DY + 22}" width="34" height="40" rx="2" fill="#f9dfa0" stroke="#b8812f" stroke-width="3"/><path d="M${DX + 33} ${DY + 51}l-9 -9a6 6 0 0 1 9 -7a6 6 0 0 1 9 7z" fill="#ef7d8f"/><rect x="${DX}" y="${DY}" width="${DW}" height="${DH}" fill="none" stroke="${BR}" stroke-width="3"/>`, 22);
  const mamaBox = $('div', '', CAM); mamaBox.style.cssText = `z-index:23;left:${DX - 30}px;top:${DY - 34}px;width:${DW + 60}px;height:${DH + 60}px;overflow:hidden;pointer-events:none;visibility:hidden`;
  const mama = $('div', '', mamaBox); mama.style.cssText = `position:absolute;left:11px;top:53px;width:192px;height:192px`;
  const mamaRig = $('div', '', mama); mamaRig.style.cssText = 'position:absolute;inset:0';
  const cap = $('div', '', mama); cap.innerHTML = `<svg viewBox="-60 -60 140 100" width="140" height="100" style="position:absolute;left:26px;top:-42px;overflow:visible"><g transform="rotate(-6) scale(.92)"><path d="M-44 16 Q-34 -36 14 -46 Q62 -44 70 2 Q60 -14 42 -10 Q46 6 44 16Z" fill="#8fb4f2" stroke="${BR}" stroke-width="3.2" stroke-linejoin="round"/><path d="M-30 -8q30-14 70-6M-12 -30q24-8 46 0" stroke="#fff" stroke-width="5" fill="none" opacity=".8"/><rect x="-50" y="8" width="100" height="18" rx="9" fill="#fffaf2" stroke="${BR}" stroke-width="3.2"/><circle cx="70" cy="8" r="11" fill="#fffaf2" stroke="${BR}" stroke-width="3"/></g></svg>`;
  const candle = $('div', '', mama); candle.style.cssText = 'position:absolute;inset:0;pointer-events:none'; candle.innerHTML = `<svg viewBox="0 0 100 100" width="192" height="192" style="overflow:visible"><defs><radialGradient id="cg"><stop offset="0" stop-color="#fff2b0" stop-opacity=".9"/><stop offset="1" stop-color="#ffd86a" stop-opacity="0"/></radialGradient></defs><g id="cn"><circle id="cgl" cx="0" cy="-17" r="20" fill="url(#cg)"/><path d="M-9 1Q0 6 9 1L7 -2H-7Z" fill="#e8b23a" stroke="${BR}" stroke-width="1.3"/><circle cx="10.5" cy="-1" r="2.6" fill="none" stroke="${BR}" stroke-width="1.4"/><rect x="-3" y="-12" width="6" height="11" rx="1.4" fill="#fff6e4" stroke="${BR}" stroke-width="1.2"/><path id="cf" d="M0 -22C4 -17 3.4 -13 0 -12.6C-3.4 -13 -4 -17 0 -22Z" fill="#ffb32e" stroke="#d9701a" stroke-width=".9"/></g></svg>`; const cn = candle.querySelector('#cn'), cf = candle.querySelector('#cf'), cgl = candle.querySelector('#cgl');
  const doorBox = $('div', '', CAM); doorBox.style.cssText = `z-index:24;left:${DX}px;top:${DY}px;width:${DW}px;height:${DH}px;perspective:900px;perspective-origin:50% 50%;pointer-events:none`;
  const door = $('div', '', doorBox); door.style.cssText = 'width:100%;height:100%;transform-origin:100% 50%;will-change:transform';
  door.innerHTML = `<svg viewBox="0 0 ${DW} ${DH}" width="${DW}" height="${DH}" style="overflow:visible;display:block"><defs><linearGradient id="dr"><stop offset="0" stop-color="#c98850"/><stop offset="1" stop-color="#b87643"/></linearGradient></defs><rect width="${DW}" height="${DH}" fill="url(#dr)" stroke="${BR}" stroke-width="3"/>
    ${[[16, 14], [78, 14], [16, 112], [78, 112]].map(p => `<rect x="${p[0]}" y="${p[1]}" width="52" height="80" rx="4" fill="#b06f3e" stroke="#8a5029" stroke-width="2.5"/><rect x="${p[0] + 5}" y="${p[1] + 5}" width="42" height="70" rx="3" fill="none" stroke="#d79a63" stroke-width="2"/>`).join('')}
    <g id="knob" style="transform-origin:16px 106px"><rect x="10" y="102" width="34" height="9" rx="4.5" fill="#ffd66b" stroke="${BR}" stroke-width="2.2"/><circle cx="16" cy="106" r="8" fill="#ffc43d" stroke="${BR}" stroke-width="2.2"/></g>
    <g id="sign" transform="rotate(-5 73 56)"><rect x="38" y="36" width="70" height="38" rx="6" fill="#fff6df" stroke="${BR}" stroke-width="2.4"/><text x="73" y="52" font-family="Fr" font-size="12" text-anchor="middle" fill="#8b5bd6">LIGHTS</text><text x="73" y="67" font-family="Fr" font-size="12" text-anchor="middle" fill="#8b5bd6">OUT AT 9!</text></g></svg>`;
  const knob = door.querySelector('#knob'), sign = door.querySelector('#sign');
  // the light under the door, and what walks in it
  const under = svg(`<defs><linearGradient id="ul" x1="0" y1="0" x2="0" y2="1"><stop offset="0" stop-color="#fff0a0" stop-opacity=".95"/><stop offset="1" stop-color="#ffd95e" stop-opacity="0"/></linearGradient><clipPath id="uc"><path d="M${DX} ${DY + DH} H${DX + DW} L${DX + DW + 30} ${DY + DH + 66} H${DX - 30} Z"/></clipPath></defs>
    <rect x="${DX + 2}" y="${DY + DH - 6}" width="${DW - 4}" height="7" fill="#ffe27a"/><path d="M${DX} ${DY + DH} H${DX + DW} L${DX + DW + 30} ${DY + DH + 66} H${DX - 30} Z" fill="url(#ul)"/><g clip-path="url(#uc)"><path id="ft" fill="#5a3216" opacity=".62"/></g><g id="ftb" fill="#4a2a18"></g>`, 25);
  const feet = under.querySelector('#ft'), feetB = under.querySelector('#ftb');

  // ---- particles, pops --------------------------------------------------------------------------------------------------
  const cv = $('canvas', '', CAM); cv.style.zIndex = 30; const DPR = Math.min(2, window.devicePixelRatio || 1); cv.width = 1170 * DPR; cv.height = 540 * DPR; const cx = cv.getContext('2d'); cx.lineJoin = cx.lineCap = 'round';
  const cv2 = $('canvas', '', CAM); cv2.style.zIndex = 11; cv2.width = cv.width; cv2.height = cv.height; const cb = cv2.getContext('2d'); cb.lineJoin = cb.lineCap = 'round';
  const vig = $('div', 'full', CAM); vig.style.cssText = 'z-index:21;opacity:0;background:radial-gradient(ellipse at 50% 52%,#0000 42%,#14082c 108%)';
  const FE = [], POP = []; // feathers, words
  const FP = new Path2D('M0 14C-9 6-8-9 0-16C8-9 9 6 0 14Z'), FQ = new Path2D('M0 18V-10M0 4l-4-4M0 0l4-4M0-4l-3-3'), STARP = new Path2D('M0-50l12 24 24-18-4 30 32-2-24 20 26 18-32 2 6 30-24-18-14 26-12-28-26 16 6-30-32-4 26-18-24-22 32 2-4-30 24 18z');
  function feather(x, y, n, dir) { for (let i = 0; i < n && FE.length < 44; i++) FE.push({ x, y, vx: (Math.random() - 0.5) * 260 + (dir || 0) * 120, vy: -60 - Math.random() * 190, r: Math.random() * 6, w: (Math.random() - 0.5) * 8, s: 0.56 + Math.random() * 0.42, sw: Math.random() * 6, life: 0, fr: Math.random() < 0.28 }); }
  function pop(text, x, y, o) { POP.push(Object.assign({ text, x, y, t: 0, dur: 1.1, size: 30, col: '#fff', rot: (Math.random() - 0.5) * 0.2 }, o)); }
  function drawFx(dt, hold, hurry) {
    cx.setTransform(DPR, 0, 0, DPR, 0, 0); cx.clearRect(0, 0, 1170, 540); cb.setTransform(DPR, 0, 0, DPR, 0, 0); cb.clearRect(0, 0, 1170, 540); drawSwoosh(cx, dt); drawHits(cx, dt);
    for (let i = FE.length - 1; i >= 0; i--) {
      const f = FE[i]; f.life += dt; f.sw += dt * 3; f.vx *= 1 - 1.6 * dt; f.vy = Math.min(hold ? 46 : 46 + hurry, f.vy + (hold ? 240 : 240 + hurry * 8) * dt);
      f.x += (f.vx + Math.sin(f.sw) * 34) * dt; f.y += f.vy * dt; f.r += f.w * dt * 0.4;
      const floor = 420 + (i % 7) * 14; let a = 1; if (f.y > floor) { f.y = floor; f.ld = (f.ld || 0) + dt; a = 1 - f.ld * 2; } if (a <= 0 || f.life > 6) { FE.splice(i, 1); continue; }
      const c = f.fr ? cx : cb; c.save(); c.globalAlpha = a; c.translate(f.x, f.y); c.rotate(f.r + Math.sin(f.sw) * 0.4); c.scale(f.s * (0.55 + 0.45 * Math.abs(Math.cos(f.sw * 0.8))), f.s); c.fillStyle = '#fff'; c.strokeStyle = '#b9a6c9'; c.lineWidth = 1.6; c.fill(FP); c.stroke(FP); c.lineWidth = 1.3; c.stroke(FQ); c.restore();
    }
    for (let i = POP.length - 1; i >= 0; i--) {
      const p = POP[i]; p.t += dt; if (p.t > p.dur) { POP.splice(i, 1); continue; }
      const k = p.t / p.dur, sc = p.t < 0.1 ? lerp(0.4, 1.15, p.t / 0.1) : p.t < 0.18 ? lerp(1.15, 1, (p.t - 0.1) / 0.08) : 1;
      cx.save(); cx.globalAlpha = k > 0.75 ? (1 - k) * 4 : 1; cx.translate(p.x, p.y - (p.rise == null ? 26 : p.rise) * k); cx.rotate(p.rot); cx.scale(sc, sc);
      if (p.burst) { cx.save(); cx.scale(0.66, 0.66); cx.fillStyle = '#ffd23d'; cx.strokeStyle = BR; cx.lineWidth = 3.4; cx.fill(STARP); cx.stroke(STARP); cx.scale(0.66, 0.66); cx.fillStyle = '#fff3b0'; cx.fill(STARP); cx.restore(); }
      if (p.puff) { cx.globalAlpha *= 0.85; cx.fillStyle = '#fff'; cx.strokeStyle = '#8a7a9a'; cx.lineWidth = 1.6; const R = 5 + 9 * k; cx.beginPath(); cx.arc(0, 0, R, 0, 7); cx.fill(); cx.stroke(); cx.restore(); continue; }
      cx.font = `${p.size}px Fr, Fredoka, sans-serif`; cx.textAlign = 'center'; cx.textBaseline = 'middle'; cx.lineWidth = p.size * 0.3; cx.strokeStyle = p.edge || BR; cx.strokeText(p.text, 0, 0); cx.fillStyle = p.col; cx.fillText(p.text, 0, 0); cx.restore();
    }
  }

  // ---- the squishies: squad.js -------------------------------------------------------------------------------------------
  %%SQUAD%%
  const M = window.RiveRig.mount(mamaRig, 'mamapaws', { fidgets: false, look: 3 });
  const doorS = SPR(230, 19), mamaS = SPR(130, 17), camX = SPR(120, 20), camKS = SPR(150, 20, 1), camFx = SPR(120, 18, 585), camFy = SPR(120, 18, 270), vigS = SPR(90, 18);

  // ---- sounds (made here; nothing loads) --------------------------------------------------------------------------------
  const snd = (() => {
    let A = null, out, noise, muted = false, amb, ring = null;
    const on = () => {
      if (!A) { const C = window.AudioContext || window.webkitAudioContext; if (!C) return; A = new C(); out = A.createGain(); out.gain.value = muted ? 0 : 0.9; out.connect(A.destination); noise = A.createBuffer(1, A.sampleRate, A.sampleRate); const d = noise.getChannelData(0); for (let i = 0; i < d.length; i++) d[i] = Math.random() * 2 - 1; }
      if (A.state === 'suspended') A.resume().catch(() => {});
    };
    const pan = x => { const p = A.createStereoPanner ? A.createStereoPanner() : A.createGain(); if (p.pan) p.pan.value = clamp(x || 0, -1, 1); p.connect(out); return p; };
    const env = (g, t, a, v, d) => { g.gain.setValueAtTime(0.0001, t); g.gain.linearRampToValueAtTime(v, t + a); g.gain.exponentialRampToValueAtTime(0.0001, t + a + d); };
    const tone = (f, t, d, v, type, f2, px) => { if (!A) return; const o = A.createOscillator(), g = A.createGain(); o.type = type || 'sine'; o.frequency.setValueAtTime(f, t); if (f2) o.frequency.exponentialRampToValueAtTime(f2, t + d); env(g, t, 0.006, v, d); o.connect(g); g.connect(pan(px)); o.start(t); o.stop(t + d + 0.1); };
    const puff = (t, d, v, freq, type, px, qv) => { if (!A) return; const s = A.createBufferSource(), f = A.createBiquadFilter(), g = A.createGain(); s.buffer = noise; s.loop = true; f.type = type || 'lowpass'; f.frequency.value = freq; f.Q.value = qv || 0.7; env(g, t, 0.004, v, d); s.connect(f); f.connect(g); g.connect(pan(px)); s.start(t, Math.random() * 0.8); s.stop(t + d + 0.1); };
    const now = () => A.currentTime, ok = () => A && !muted;
    return {
      on, get muted() { return muted; }, mute(m) { muted = m; if (out) out.gain.value = m ? 0 : 0.9; },
      thump(v, x) { if (!ok()) return; puff(now(), 0.13, 0.34 * v, 620, 'lowpass', x); tone(150, now(), 0.1, 0.16 * v, 'sine', 70, x); },
      whoosh(x) { if (!ok()) return; const t = now(), s = A.createBufferSource(), f = A.createBiquadFilter(), g = A.createGain(); s.buffer = noise; s.loop = true; f.type = 'bandpass'; f.Q.value = 1.2; f.frequency.setValueAtTime(500, t); f.frequency.exponentialRampToValueAtTime(1700, t + 0.12); env(g, t, 0.05, 0.09, 0.12); s.connect(f); f.connect(g); g.connect(pan(x)); s.start(t, Math.random() * 0.8); s.stop(t + 0.3); },
      heart() { if (!ok()) return; tone(62, now(), 0.12, 0.3, 'sine', 44); tone(58, now() + 0.15, 0.12, 0.22, 'sine', 40); },
      rustle() { if (!ok()) return; for (let i = 0; i < 3; i++) puff(now() + i * 0.06, 0.07, 0.07, 2600, 'bandpass', 0, 0.8); },
      giggle(x) { if (!ok()) return; const b = 620 + Math.random() * 500; for (let i = 0; i < 3; i++) tone(b * (1 + i * 0.09), now() + i * 0.07, 0.06, 0.05, 'triangle', b * 1.3, x); },
      step(near, soft, x) { if (!ok()) return; const v = (soft ? 0.02 : 0.12 + 0.3 * near); tone(84, now(), 0.16, v * 1.3, 'sine', 48, 0.5 + x * 0.3); puff(now(), 0.1, v, 260, 'lowpass', 0.5 + x * 0.3); if (!soft && Math.random() < 0.35) { const f = 420 + Math.random() * 200; tone(f, now() + 0.05, 0.18, 0.025, 'sawtooth', f * 0.8, 0.6); } },
      paw(x) { if (!ok()) return; puff(now(), 0.035, 0.09, 1500, 'bandpass', 0.5 + x * 0.3, 1.5); },
      meow() { if (!ok()) return; const t = now(), o = A.createOscillator(), g = A.createGain(), f = A.createBiquadFilter(); o.type = 'sawtooth'; o.frequency.setValueAtTime(520, t); o.frequency.linearRampToValueAtTime(760, t + 0.12); o.frequency.linearRampToValueAtTime(430, t + 0.42); f.type = 'bandpass'; f.Q.value = 2.5; f.frequency.setValueAtTime(800, t); f.frequency.linearRampToValueAtTime(1500, t + 0.14); f.frequency.linearRampToValueAtTime(700, t + 0.42); env(g, t, 0.04, 0.12, 0.42); o.connect(f); f.connect(g); g.connect(pan(0.6)); o.start(t); o.stop(t + 0.6); },
      handle() { if (!ok()) return; const t = now(); for (let i = 0; i < 2; i++) puff(t + i * 0.09, 0.04, 0.3, 2400, 'bandpass', 0.6, 3); const o = A.createOscillator(), g = A.createGain(), f = A.createBiquadFilter(); o.type = 'sawtooth'; o.frequency.setValueAtTime(190, t); o.frequency.linearRampToValueAtTime(330, t + 0.34); f.type = 'bandpass'; f.frequency.value = 900; f.Q.value = 4; env(g, t + 0.06, 0.05, 0.16, 0.34); o.connect(f); f.connect(g); g.connect(pan(0.6)); o.start(t); o.stop(t + 0.6); },
      open() { if (!ok()) return; puff(now(), 0.22, 0.2, 700, 'lowpass', 0.6); tone(240, now(), 0.3, 0.06, 'sawtooth', 340, 0.6); },
      shut() { if (!ok()) return; puff(now(), 0.12, 0.35, 420, 'lowpass', 0.6); tone(110, now(), 0.16, 0.2, 'sine', 60, 0.6); },
      chime() { if (!ok()) return; for (let i = 0; i < 3; i++) { tone(330, now() + i * 0.62, 1.1, 0.13, 'sine', 0, -0.3); tone(826, now() + i * 0.62, 0.7, 0.04, 'sine', 0, -0.3); } },
      alarm(onoff) { if (onoff && !ring) ring = setInterval(() => { if (!ok()) return; for (let i = 0; i < 4; i++) tone(i % 2 ? 1860 : 1580, now() + i * 0.055, 0.05, 0.07, 'square', 0, -0.4); }, 260); if (!onoff && ring) { clearInterval(ring); ring = null; } },
      click() { if (!ok()) return; puff(now(), 0.03, 0.3, 3200, 'bandpass', -0.4, 2); },
      tick(n) { if (!ok()) return; tone(520 * Math.pow(2, n / 6), now(), 0.1, 0.07, 'triangle'); },
      good(n) { if (!ok()) return; [0, 4, 7, 12].slice(0, n).forEach((s, i) => tone(660 * Math.pow(2, s / 12), now() + i * 0.07, 0.22, 0.12, 'triangle')); },
      safe() { if (!ok()) return; tone(520, now(), 0.16, 0.07, 'triangle', 480); },
      bad() { if (!ok()) return; [0, -3, -8].forEach((s, i) => tone(392 * Math.pow(2, s / 12), now() + i * 0.16, 0.3, 0.16, 'sawtooth')); },
      lights(up) { if (!ok()) return; puff(now(), 0.025, 0.22, up ? 2800 : 1800, 'bandpass', 0, 2); },
      tap() { if (!ok()) return; tone(720, now(), 0.06, 0.1, 'triangle', 980); },
      star(i) { if (!ok()) return; tone(784 * Math.pow(2, i * 4 / 12), now(), 0.35, 0.14, 'triangle'); },
      quiet() { this.alarm(false); },
    };
  })();

  // ---- the score bar, hearts, clock, the hold ring --------------------------------------------------------------------------
  const out = (id, x, y, size, f, anchor, extra) => `<g id="${id}"><text x="${x}" y="${y}" font-family="Fr" font-size="${size}" text-anchor="${anchor || 'start'}" fill="${f}" stroke="${BR}" stroke-width="${(size * 0.28).toFixed(1)}" stroke-linejoin="round" paint-order="stroke" ${extra || ''}></text></g>`;
  const star = (id, x, y) => `<path id="${id}" transform="translate(${x} ${y}) scale(1.15)" d="M0-12l3.7 7.6 8.3 1.2-6 5.9 1.4 8.3L0 7.1l-7.4 3.9 1.4-8.3-6-5.9 8.3-1.2z" stroke-width="2.4" stroke-linejoin="round"/>`;
  const MX = 420, MW = 360, MY = 22, HX = 158, HY = 446;
  PAR = S;
  const hud = svg(`<defs><linearGradient id="fm" x1="0" y1="0" x2="0" y2="1"><stop offset="0" stop-color="#ffd86b"/><stop offset=".5" stop-color="#ff8fb4"/><stop offset="1" stop-color="#ef5f95"/></linearGradient><linearGradient id="wd" x1="0" y1="0" x2="0" y2="1"><stop offset="0" stop-color="#a9693c"/><stop offset="1" stop-color="#7a4522"/></linearGradient></defs>
    ${out('hT', 98, 50, 31, '#fff0c4')}<g id="hP"><rect x="98" y="62" width="92" height="22" rx="11" fill="#fff"/><rect x="100" y="64" width="88" height="18" rx="9" fill="#ff8a3d"/><text id="hL" x="144" y="78" font-family="Fr" font-size="12.5" text-anchor="middle" fill="#fff" letter-spacing=".6"></text><rect x="196" y="62" width="84" height="22" rx="11" fill="#fff"/><rect id="hTr" x="198" y="64" width="80" height="18" rx="9" fill="#e0533d"/><text id="hTi" x="238" y="78" font-family="Fr" font-size="12.5" text-anchor="middle" fill="#fff" letter-spacing=".6"></text></g>
    <g id="hBar"><rect x="${MX - 12}" y="${MY}" width="${MW + 24}" height="40" rx="20" fill="${BR}"/><rect x="${MX - 9}" y="${MY + 3}" width="${MW + 18}" height="31" rx="15.5" fill="url(#wd)"/><rect x="${MX}" y="${MY + 8}" width="${MW}" height="20" rx="10" fill="#4a2a18"/><rect id="hF" x="${MX + 2}" y="${MY + 10}" width="0" height="16" rx="8" fill="url(#fm)"/><rect id="hF2" x="${MX + 9}" y="${MY + 12}" width="0" height="4" rx="2" fill="#fff" opacity=".6"/>${out('hPL', MX + 12, MY + 24, 15, '#fff')}${star('s1', MX + MW * 0.4, MY + 18)}${star('s2', MX + MW * 0.7, MY + 18)}${star('s3', MX + MW - 14, MY + 18)}</g>${out('hParty', MX - 22, MY + 29, 22, '#ffd8e6', 'end')}
    <g id="hM" transform="translate(${MX + MW + 46} ${MY + 20})"><g id="hM2"><circle r="27" fill="${BR}"/><circle id="hMc" r="23.5" fill="#ff6a3d"/><circle r="23.5" fill="none" stroke="#8a3a12" stroke-width="4"/><circle id="hMr" r="23.5" fill="none" stroke="#ffd23d" stroke-width="4" stroke-dasharray="148" transform="rotate(-90)"/><text id="hMt" y="9" font-family="Fr" font-size="25" text-anchor="middle" fill="#fff"></text></g></g>
    <rect x="1036" y="16" width="116" height="46" rx="23" fill="${BR}"/><rect x="1039" y="19" width="110" height="38" rx="19" fill="#fff6e4"/><g id="hH"></g>
    <g id="hC"><rect x="1042" y="488" width="112" height="38" rx="19" fill="${BR}"/><rect x="1045" y="491" width="106" height="31" rx="15.5" fill="#fff6e4"/><circle cx="1064" cy="506.5" r="9.5" fill="#8fd0f2" stroke="${BR}" stroke-width="2.6"/><path d="M1064 506.5v-5.5M1064 506.5l4 2" stroke="${BR}" stroke-width="2.2" stroke-linecap="round"/><text id="hCt" x="1110" y="514" font-family="Fr" font-size="21" text-anchor="middle" fill="#5a3320"></text></g>
    <g id="hHold"><circle cx="${HX}" cy="${HY}" r="64" fill="none" stroke="#fff" stroke-width="5" opacity=".55" id="hR"/><circle id="hRf" cx="${HX}" cy="${HY}" r="46" fill="#ff8fb4" opacity=".6"/><circle cx="${HX}" cy="${HY}" r="46" fill="none" stroke="#fff" stroke-width="4"/>${out('hh1', HX, HY - 2, 25, '#fff', 'middle')}${out('hh2', HX, HY + 22, 16, '#fff', 'middle')}</g>
    <g id="hFe"><rect x="250" y="488" width="122" height="38" rx="19" fill="${BR}"/><rect x="253" y="491" width="116" height="31" rx="15.5" fill="#fff6e4"/><g transform="translate(273 506) rotate(24) scale(.72)"><path d="M0 14C-9 6-8-9 0-16C8-9 9 6 0 14Z" fill="#fff" stroke="#8a6fb0" stroke-width="2.4"/><path d="M0 18V-10" stroke="#8a6fb0" stroke-width="2"/></g><rect x="290" y="500" width="68" height="12" rx="6" fill="#e2d3c0"/><rect id="hFb" x="290" y="500" width="0" height="12" rx="6" fill="#8f63ea"/></g>
    ${out('hBig', 640, 118, 46, '#fff', 'middle')}${out('hTip', 640, 148, 21, '#fff', 'middle')}`, 40);
  const H = id => hud.querySelector('#' + id), T = (id, s) => { const e = H(id), t = e.tagName === 'text' ? e : e.querySelector('text'); if (t.textContent !== s) t.textContent = s; return t; };
  H('hH').innerHTML = [0, 1, 2].map(i => `<path transform="translate(${1066 + i * 28} 38)" d="M0 11l-10.5-10a6.6 6.6 0 0 1 10.5-8a6.6 6.6 0 0 1 10.5 8z" stroke="${BR}" stroke-width="2.6" stroke-linejoin="round"/>`).join('');
  const hearts = [...H('hH').children];
  T('hParty', ''); T('hPL', 'PARTY');   // (the bar's label sits inside it: a long night's name runs up to the bar)

  // buttons in the room: the lamp, the alarm clock; the back orb and the sound
  const hit = (label, x, y, w, h) => { const b = $('button', 'hit', S); b.setAttribute('aria-label', label); b.style.cssText = `left:${x}px;top:${y}px;width:${w}px;height:${h}px;touch-action:none`; return b; };
  const bLamp = hit('Lamp', 284, 208, 52, 82), bClk = hit('Alarm clock', 326, 246, 52, 50);
  const orb = (x, html, label) => { const b = $('button', 'orb', S); b.style.left = x + 'px'; b.style.top = '17px'; b.setAttribute('aria-label', label); b.innerHTML = `<svg viewBox="0 0 62 66" width="62" height="66"><circle cx="31" cy="35" r="31" fill="${BR}"/><circle cx="31" cy="31" r="31" fill="#6e3c1b"/><circle cx="31" cy="31" r="27.5" fill="#fff"/><circle cx="31" cy="31" r="24.5" fill="#f98a37"/>${html}</svg>`; return b; };
  const bBack = orb(19, '<path d="M36 20L25 31l11 11" stroke="#fff" stroke-width="5" fill="none" stroke-linecap="round" stroke-linejoin="round"/>', 'Back to the levels');
  const bSnd = orb(19, '<path d="M19 26h6l8-7v24l-8-7h-6z" fill="#fff"/><path id="sw" d="M38 24a10 10 0 0 1 0 14M42 19a17 17 0 0 1 0 24" stroke="#fff" stroke-width="3.4" fill="none" stroke-linecap="round"/><path id="sx" d="M38 26l9 10M47 26l-9 10" stroke="#fff" stroke-width="3.4" stroke-linecap="round" style="display:none"/>', 'Sound on or off');
  bSnd.style.top = '452px'; bSnd.style.left = '1150px'; bSnd.style.transform = 'scale(.7)';
  bSnd.style.left = '10px'; bSnd.style.top = '466px'; bSnd.style.transformOrigin = '50% 50%';
  bSnd.onclick = () => { snd.mute(!snd.muted); bSnd.querySelector('#sw').style.display = snd.muted ? 'none' : ''; bSnd.querySelector('#sx').style.display = snd.muted ? '' : 'none'; bSnd.blur(); };

  // ---- the game ------------------------------------------------------------------------------------------------------------
  let G = null, level = -1, hold = false, mode = 'home', bub = null, bigT = 0, tips = {}, doorA = 0, hallA = 0, nightA = 1, underA = 0, caughtBy = null, shake = 0, multShow = 1, demo = 0, hintT = 0;
  const TIER = { EASY: '#4cae5c', MEDIUM: '#e59a1f', HARD: '#f0702c', EXPERT: '#d8402f', ENDLESS: '#8f63ea' };
  let camTo = 0, relief = 0, multPop = 0, lastMult = 1, barShake = 0, beat = 0, steam = 0, lastHearts = 3, lastStars = 0; const heartPop = [0, 0, 0], starPop = [0, 0, 0];
  let SAVE = {}; try { SAVE = JSON.parse(localStorage.getItem('sleepover.v1') || '{}'); } catch (e) {}
  const save = () => { try { localStorage.setItem('sleepover.v1', JSON.stringify(SAVE)); } catch (e) {} };
  function cast(list, qs) { for (const k in CR) { const c = CR[k]; c.on = list.includes(k); c.q = qs ? qs.find(q => q.key === k) : null; c.el.style.visibility = c.on ? '' : 'hidden'; } }
  function begin(i) {
    level = i; const L = i === 10 ? BLITZ : LEVELS[i]; G = new Game(L, (Math.random() * 1e9) | 0); mode = 'play'; hold = false; caughtBy = null; FE.length = 0; POP.length = 0; relief = 0; lastMult = 1; lastHearts = L.blitz ? 1 : 3; lastStars = 0; doorS.x = doorS.v = mamaS.x = mamaS.v = 0; for (const c of Object.values(CR)) { c.m = null; c.culprit = false; } tips = {}; hintT = 0;
    cast(L.squad, G.sq); T('hT', L.blitz ? 'Sleepover Blitz' : L.name); T('hL', L.blitz ? 'BLITZ' : 'LEVEL ' + (i + 1)); T('hTi', L.tier); H('hTr').setAttribute('fill', TIER[L.tier]);
    H('hBar').style.display = L.blitz ? 'none' : ''; H('hC').style.display = L.blitz ? 'none' : '';
    bLamp.style.display = L.lamp || L.blitz ? '' : 'none'; bClk.style.display = L.alarm || L.blitz ? '' : 'none';
    T('hBig', '').setAttribute('x', 640); show(null); big(L.blitz ? 'BLITZ!' : 'LIGHTS OUT', 1.3);
  }
  function big(s, d, col) { const t = T('hBig', s); t.setAttribute('x', s === 'CAUGHT!' ? 560 : 640); t.setAttribute('fill', col || '#fff'); bigT = d; }
  const down = e => { if (mode !== 'play' || (e.button && e.button !== 0)) return; snd.on(); hold = true; };
  S.addEventListener('pointerdown', e => { if (e.target.closest('button,.card')) return; e.preventDefault(); try { S.setPointerCapture(e.pointerId); } catch (x) {} S.__pid = e.pointerId; down(e); });
  const upF = e => { if (e.pointerId === S.__pid) hold = false; }; S.addEventListener('pointerup', upF); S.addEventListener('pointercancel', upF); S.addEventListener('lostpointercapture', upF);
  S.addEventListener('contextmenu', e => e.preventDefault());
  bLamp.addEventListener('pointerdown', e => { e.stopPropagation(); snd.on(); if (G && G.tapLamp()) bLamp.blur(); }); bClk.addEventListener('pointerdown', e => { e.stopPropagation(); snd.on(); if (G && G.tapAlarm()) bClk.blur(); });
  addEventListener('keydown', e => { if (e.repeat) { if (e.code === 'Space' && mode === 'play') e.preventDefault(); return; } if (mode === 'play') { if (e.code === 'Space') { e.preventDefault(); snd.on(); hold = true; } else if (e.key === 'l' || e.key === 'L') G.tapLamp(); else if (e.key === 'a' || e.key === 'A') G.tapAlarm(); else if (e.key === 'Escape') home(); } });
  addEventListener('keyup', e => { if (e.code === 'Space') hold = false; });
  addEventListener('blur', () => { hold = false; }); let away = false; document.addEventListener('visibilitychange', () => { away = document.hidden; hold = false; if (away) snd.quiet(); });

  function handle(e) {
    const k = { step: () => snd.step(e.near, e.soft, e.x), catIn: () => {}, paw: () => snd.paw(e.x), meow: () => snd.meow(), chime: () => { snd.chime(); pop('bong…', 250, 130, { size: 22, col: '#cfd6ff', dur: 1.9 }); }, stop: () => {}, handle: () => { snd.handle(); },
      open: () => snd.open(), shut: () => { snd.shut(); if (!caughtBy) relief = 1; doorS.v -= 4; }, alarm: () => snd.alarm(true), alarmOff: () => { snd.alarm(false); snd.click(); }, alarmFail: () => { snd.alarm(false); pop('Who’s awake?!', 900, 70, { size: 24, col: '#ffb3a8' }); },
      lampOn: () => { snd.click(); pop('click', 312, 196, { size: 18, col: '#ffe9a8', dur: 0.8 }); }, lampOff: () => snd.click(), hold: () => { snd.lights(true); snd.rustle(); for (const p of POP) if (p.text === 'z') p.dur = 0; }, letgo: () => { snd.lights(false); snd.rustle(); for (const p of POP) if (p.burst) p.dur = Math.min(p.dur, p.t + 0.08); },
      perfect: () => { snd.good(4); big('PERFECT!', 1.1, '#ffe27a'); pop('×' + Math.floor(G.mult) + '  +5', 640, 150, { size: 28, col: '#ffe27a' }); }, close: () => { snd.good(2); pop('CLOSE!  ×' + Math.floor(G.mult) + ' kept', 640, 134, { size: 30, col: '#b6f0a0' }); },
      safe: () => { snd.safe(); pop('safe, but early', 640, 126, { size: 22, col: '#cfd6ff' }); }, again: () => pop('phew', 640, 126, { size: 22, col: '#cfd6ff' }),
      fooled: () => pop({ cat: 'Only the cat!', walker: 'Just walking by', tease: 'She changed her mind', chime: 'Only the clock!' }[e.kind] || '', 640, 126, { size: 22, col: '#ffd8e6' }),
      caught: () => { snd.alarm(false); snd.bad(); caughtBy = e; shake = calm ? 0 : 0.35; for (const c of Object.values(CR)) c.culprit = c.on && e.why === 'up' && c.c < 1; barShake = 1; for (const p of POP) if (p.burst) p.dur = 0; big('CAUGHT!', 1.9, '#ff8a7a'); },
      over: () => { hold = false; snd.quiet(); setTimeout(result, e.how === 'full' ? 900 : 500); mode = 'done'; if (e.how === 'full') { snd.good(4); big('WHAT A PARTY!', 1.4, '#ffe27a'); feather(640, 200, 30); } else if (e.how === 'time') big('SUNRISE!', 1.2, '#ffe9a8'); } }[e.type];
    if (k) k();
  }

  // ---- the cards -------------------------------------------------------------------------------------------------------------
  const veil = $('div', 'veil', S), ttl = $('h1', '', S); ttl.id = 'ttl'; ttl.innerHTML = 'Shh! <em>Sleepover</em><small>A pillow fight nobody is supposed to hear.</small>';
  const card = $('div', 'card', S); const stars = n => [0, 1, 2].map(i => (i < n ? '★' : '☆')).join('');
  function show(html) { card.hidden = veil.hidden = !html; if (html) card.innerHTML = html; ttl.hidden = mode !== 'home'; bBack.style.display = mode === 'home' ? 'none' : ''; hud.style.display = html ? 'none' : ''; camTo = html ? -352 : 0; bLamp.tabIndex = bClk.tabIndex = -1; }
  function home() {
    mode = 'home'; G = null; hold = false; snd.quiet(); caughtBy = null; cast(Object.keys(CR), null); bLamp.style.display = bClk.style.display = 'none';
    show(`<h2>HOW TO PLAY</h2><ul class="rules"><li><i>1</i>Hold the screen (or Space): pillow fight. The longer you hold, the bigger your multiplier.</li><li><i>2</i>Let go: everyone dives under the quilt. Be hidden when the door opens.</li><li><i>3</i>Cut it close to keep your multiplier. Hide too early and you lose it.</li></ul>
      <div class="lvs">${LEVELS.map((L, i) => `<button class="lv" data-t="${L.tier}" data-l="${i}" aria-label="Level ${i + 1}, ${L.name}, ${L.tier}">${i + 1}<span>${stars(SAVE[i] || 0)}</span></button>`).join('')}</div>
      <div class="row"><button class="b" data-l="${next()}">PLAY</button><button class="b hot" data-l="10">BLITZ</button></div><div class="note">Prototype: every level is open. Best Blitz: ${SAVE.blitz || 0}. Turn the sound on, you play by ear.</div>`);
  }
  const next = () => { for (let i = 0; i < 10; i++) if (!SAVE[i]) return i; return 9; };
  function intro(i) {
    const L = i === 10 ? BLITZ : LEVELS[i]; mode = 'intro'; G = null; level = i; cast(L.squad, null); bLamp.style.display = bClk.style.display = 'none';
    show(`<div class="mid"><div><span class="pill">${L.blitz ? 'BLITZ' : 'LEVEL ' + (i + 1)}</span> &nbsp;<span class="pill" style="background:${TIER[L.tier]}">${L.tier}</span></div><div class="big">${L.name}</div><div class="tip">${L.tip}</div></div><div class="row"><button class="b alt" data-home>LEVELS</button><button class="b" data-go="${i}">START</button></div>`);
  }
  function result() {
    if (!G) return; const L = G.L, st = G.st, n = G.over === 'hearts' ? 0 : G.stars(), bz = !!L.blitz;
    if (bz) { SAVE.blitz = Math.max(SAVE.blitz || 0, G.score()); } else if (n > (SAVE[level] || 0)) SAVE[level] = n; save();
    const head = bz ? G.score() + ' points' : G.over === 'hearts' ? 'Grounded!' : n ? ['', 'Good night!', 'Great night!', 'Best night ever!'][n] : 'Too quiet…';
    show(`<div class="mid" style="gap:12px"><div><span class="pill">${bz ? 'BLITZ' : 'LEVEL ' + (level + 1)}</span></div><div class="big">${head}</div>${bz ? `<div class="tip">You lasted ${Math.floor(G.t / 1000)} s. Best: ${SAVE.blitz}</div>` : `<svg viewBox="0 0 240 70" width="240" height="70">${[0, 1, 2].map(i => `<path transform="translate(${46 + i * 74} ${i === 1 ? 34 : 40}) scale(${i === 1 ? 2.7 : 2.2})" d="M0-12l3.7 7.6 8.3 1.2-6 5.9 1.4 8.3L0 7.1l-7.4 3.9 1.4-8.3-6-5.9 8.3-1.2z" fill="${i < n ? '#ffd23d' : '#e7d6bd'}" stroke="${i < n ? '#b8690a' : '#c3aa86'}" stroke-width="2"/>`).join('')}</svg><div class="tip" style="font-size:17px">Party ${Math.floor(G.party)}%${G.over === 'hearts' ? ', but no hearts left' : n < 3 ? `, next star at ${[40, 70, 100][n]}%` : ''}</div>`}
      <div class="stats"><div><b>${st.perfect}</b>perfect</div><div><b>${st.close}</b>close</div><div><b>${st.caught}</b>caught</div><div><b>×${st.best}</b>best</div></div></div>
      <div class="row"><button class="b alt" data-home>LEVELS</button><button class="b ${n || bz ? 'alt' : ''}" data-go="${level}">AGAIN</button>${!bz && n && level < 9 ? `<button class="b" data-l="${level + 1}">NEXT</button>` : ''}</div>`);
    for (let i = 0; i < n; i++) setTimeout(() => snd.star(i), 200 + i * 220);
  }
  card.addEventListener('click', e => { const b = e.target.closest('button'); if (!b) return; snd.on(); snd.tap(); if (b.dataset.go != null) begin(+b.dataset.go); else if (b.dataset.l != null) intro(+b.dataset.l); else home(); });
  card.addEventListener('pointerdown', e => e.stopPropagation());
  bBack.onclick = () => { snd.tap(); bBack.blur(); home(); };

  // Mama's words when she catches someone
  const NAME = { mittens: 'Mittens', nibbles: 'Nibbles', biscuit: 'Biscuit', duchess: 'Duchess', bao: 'Bao' };
  const bubble = svg(`<g transform="translate(836 132)"><path d="M-74-38H58a20 20 0 0 1 20 20V14a20 20 0 0 1-20 20H48l22 22-52-22H-74a20 20 0 0 1-20-20V-18a20 20 0 0 1 20-20Z" fill="#fffaf2" stroke="${BR}" stroke-width="3.4" stroke-linejoin="round"/><text id="b1" x="-8" y="-6" font-family="Fr" font-size="20" text-anchor="middle" fill="#5a3320"></text><text id="b2" x="-8" y="18" font-family="Fr" font-size="17" text-anchor="middle" fill="#e0533d"></text></g>`, 41);
  const b1 = bubble.querySelector('#b1'), b2 = bubble.querySelector('#b2');

  // ---- every frame -------------------------------------------------------------------------------------------------------------
  let last = 0, fps = 60; const hs = [0, 0, 0, 0, 0];
  function frameF(now) {
    requestAnimationFrame(frameF); if (away) { last = now; return; }
    const dt = Math.min(0.05, (now - last) / 1000 || 0.016); last = now; fps = fps * 0.95 + 0.05 / Math.max(dt, 0.001);
    const t = now / 1000;
    // the rules, in small steps
    if (G && mode === 'play') { let ms = dt * 1000; while (ms > 0 && !G.over) { const d = Math.min(8, ms); G.step(d, hold); ms -= d; } const ev = G.events; G.events = []; ev.forEach(handle); }
    // the cards' room: everyone's fighting
    demo += dt;
    const V = G && G.V, ph = V ? V.ph : '', frozen = !!(G && G.freeze), opening = ph === 'open' || frozen, fight = G ? G.hold && !frozen : true;
    const scared = fight && G && (ph === 'stop' && (V.kind === 'mama' || V.kind === 'tease') || ph === 'handle');
    const speed = 1 + 0.07 * ((G ? G.mult : 2) - 1), fz = G ? G.freeze : 0, slinkT = frozen ? 1 - fz / 2100 : 0, so = { scared, frozen, open: opening, speed, relief, slinkT, slink: frozen ? clamp(1 - fz / 620, 0, 1) : 0, fightNow: () => (G ? G.hold && !G.freeze : true) };
    if (fight && !frozen && !scared) direct(dt, speed);
    relief = Math.max(0, relief - dt * 1.15); if (G && G.hold) relief = 0;
    BED.v += (-BED.x * 560 - BED.v * 15) * dt; BED.x += BED.v * dt; const by = `translateY(${(BED.x * 0.6).toFixed(2)}px)`; bedB.style.transform = bedPil.style.transform = by;
    for (const k in CR) { const c = CR[k]; c.I.sqHold = !c.on && !!c.I.olEls; c.sh.style.display = c.on ? '' : 'none'; if (!c.on) { c.c = 1; continue; } if (!G) { c.demo = c.demo || { c: 0 }; c.q = c.demo; c.demo.c = 0; } drawSquish(c, t, dt, so); }
    stepPillows(dt); const mn = drawQuilt(dt, t, opening && !frozen); bedPil.style.opacity = mn.toFixed(2);
    // night and lamps
    const lampOn = G && G.lamp, nT = fight ? 0 : frozen ? 0.45 : lampOn ? 0.62 : 1; nightA += clamp(nT - nightA, -dt * 9, dt * 9); night.style.opacity = nightA.toFixed(3);
    moon.style.opacity = nightA.toFixed(2); if (glow.__n !== nightA) { glow.__n = nightA; [...glow.children].forEach((g, i) => (g.style.opacity = clamp((1 - nightA) * 1.7 - (i / 22) * 0.7, 0, 1).toFixed(2))); } lampG.style.opacity = lampOn ? (0.85 + 0.15 * Math.sin(t * 9)).toFixed(2) : (1 - nightA).toFixed(2) * 0.8; shade.setAttribute('fill', lampOn || nightA < 0.5 ? '#fff0bd' : '#e9d6ae');
    const dim = `brightness(${(1 - 0.42 * nightA).toFixed(2)}) saturate(${(1 - 0.2 * nightA).toFixed(2)})`; frame.style.filter = dim; door.style.filter = dim; clock.style.filter = dim;
    // the door
    doorA = doorS.step(opening ? 1 : 0, opening ? dt : dt * 1.35); if (doorA < 0) { doorS.x = doorA = 0; doorS.v = Math.abs(doorS.v) * 0.22; } const dA = doorA; door.style.transform = `rotateY(${(dA * 108).toFixed(1)}deg)`; hall.style.visibility = mamaBox.style.visibility = dA > 0.03 ? 'visible' : 'hidden'; M._I.sqHold = dA <= 0.03 && !!M._I.olEls; sign.style.visibility = dA > 0.8 ? 'hidden' : 'visible';
    hallA += clamp((opening ? 1 : 0) - hallA, -dt * 6, dt * 9); hallG.style.opacity = (hallA * (0.35 + 0.65 * nightA) * (0.96 + 0.04 * Math.sin(t * 13))).toFixed(2);
    const mA = clamp(mamaS.step(opening ? 1 : 0, opening ? dt : dt * 1.8), 0, 1.15);
    knob.style.transform = ph === 'handle' ? `rotate(${(22 + 15 * Math.sin(t * 24)).toFixed(1)}deg)` : 'rotate(0deg)'; if (ph === 'handle') doorBox.style.transform = `translateX(${(Math.sin(t * 70) * 0.8).toFixed(1)}px)`; else doorBox.style.transform = '';
    if (dA > 0.03) {
      const mad = frozen && caughtBy, u = V && ph === 'open' ? clamp(V.u / V.dur, 0, 1) : 1, m = {}; let mx = lerp(30, -3, mA), my = 0, ms = lerp(0.86, 1, mA), mr = 0;
      if (mad) {
        const f = slinkT * 2.1; my = f < 0.3 ? -16 * Math.sin((f / 0.3) * Math.PI) : 0; const tap = f > 0.45; Object.assign(m, { turn: -0.32 + (tap ? 0.13 * Math.sin(f * 11) * (f < 1.3 ? 1 : 0) : 0), lx: -1, ly: 0.35, wide: f < 0.35 ? 1 : 0, open: f < 0.35 ? 0.7 : f < 1.2 ? 0.35 + 0.3 * Math.sin(f * 24) : 0, frown: f > 0.3 ? 1 : 0, smile: -0.6, sq: f < 0.3 ? -0.16 : 0.03, footR: tap ? 5 * Math.max(0, Math.sin(f * 17)) : 0, hLx: 6, hRx: -6, hLy: -2, hRy: -2, armL: 26, armR: 26, earL: f < 0.35 ? 14 : -4, earR: f < 0.35 ? 14 : -4 }); ms *= 1 + 0.05 * sm(0, 0.4, f); mx -= 8 * sm(0, 0.4, f);
        steam -= dt; if (tap && steam <= 0) { steam = 0.28; for (const sd of [-1, 1]) pop('', DX + DW / 2 + sd * 52, DY + 40, { puff: 1, dur: 0.42, rise: 34, rot: 0 }); }
      } else {
        const L = (a, e) => K(a, u); Object.assign(m, { turn: L([[0, -0.1], [0.18, -0.5, 'io'], [0.4, -0.5], [0.56, 0.16, 'io'], [0.68, 0.16], [0.82, -0.42, 'io'], [0.9, -0.36], [1, 0]]), lx: L([[0, 0], [0.16, -1, 'io'], [0.4, -1], [0.54, 0.8, 'io'], [0.68, 0.8], [0.8, -1, 'io'], [0.9, -0.6], [1, 0]]), ly: 0.4, htilt: L([[0, 0], [0.2, -7, 'io'], [0.4, -5], [0.58, 6, 'io'], [0.82, -5, 'io'], [1, 0]]), close: L([[0, 0], [0.2, 0.4, 'io'], [0.5, 0.35], [0.64, 0.1], [0.82, 0.4], [0.9, 0]]), smile: u > 0.86 ? 1 : 0.1, hap: u > 0.88 ? 1 : 0, pitch: L([[0, 0], [0.86, 0], [0.93, -0.5, 'io'], [1, 0.1]]), earL: L([[0, 0], [0.3, 9, 'o'], [0.7, 4], [1, 0]]), earR: L([[0, 0], [0.6, 9, 'o'], [0.8, 2], [1, 0]]), hLx: -4, hLy: -11, sq: 0.015 * Math.sin(t * 5) });
        mr = L([[0, 0], [0.2, -7, 'io'], [0.42, -6], [0.6, 2, 'io'], [0.82, -5, 'io'], [1, 0]]); mx += L([[0, 0], [0.2, -12, 'io'], [0.42, -10], [0.6, 3, 'io'], [0.82, -8, 'io'], [1, 6]]); my = -3 * Math.abs(Math.sin(t * 5)) * (u < 0.15 || u > 0.9 ? 1 : 0.2);
      }
      M.ext(m); mama.style.transformOrigin = '50% 92%'; mama.style.transform = `translate(${mx.toFixed(1)}px,${my.toFixed(1)}px) rotate(${mr.toFixed(1)}deg) scale(${ms.toFixed(3)})`;
      const out2 = sm(0.55, 1, mA); mamaBox.style.clipPath = `inset(${lerp(34, 0, out2).toFixed(0)}px ${lerp(30, 4, out2).toFixed(0)}px ${lerp(26, 0, out2).toFixed(0)}px ${lerp(30, 0, out2).toFixed(0)}px)`;
      const pw = M._I.W && M._I.W.pawL; candle.style.display = pw && !mad ? '' : 'none'; if (pw) { cn.setAttribute('transform', `translate(${(pw[0] - 1).toFixed(1)} ${(pw[1] - 2).toFixed(1)}) rotate(${(-mr).toFixed(1)})`); const fl = 1 + 0.12 * Math.sin(t * 17) + 0.07 * Math.sin(t * 29); cf.setAttribute('transform', `translate(0 -12.6) scale(${(2 - fl).toFixed(2)} ${fl.toFixed(2)}) translate(0 12.6)`); cgl.setAttribute('r', (19 * fl).toFixed(1)); }
    }
    // the camera and the dark at the edges: closer the nearer she is
    const ten = frozen ? 0.55 : ph === 'handle' ? 0.95 : ph === 'stop' || ph === 'linger' ? 0.6 : ph === 'open' ? 0.7 : V && ph === 'walk' && /mama|tease|walker/.test(V.kind) ? 0.3 : 0; vig.style.opacity = clamp(vigS.step(ten, dt), 0, 1).toFixed(2);
    if (ten >= 0.6 && !frozen) { beat -= dt; if (beat <= 0) { beat = ph === 'handle' ? 0.42 : 0.7; snd.heart(); } } else beat = 0;
    const fk = calm ? 0 : 1, ck = camKS.step(1 + fk * (frozen ? 0.1 : ph === 'handle' ? 0.035 : ph === 'stop' ? 0.018 : 0), dt), fx0 = camFx.step(frozen ? 800 : ten ? 760 : 585, dt), fy0 = camFy.step(frozen ? 250 : 270, dt); CAM.style.transform = `translate(${(camX.step(camTo, dt) + (1 - ck) * fx0).toFixed(2)}px,${((1 - ck) * fy0).toFixed(2)}px) scale(${ck.toFixed(4)})`;
    // the hall's light and whoever is in it
    const seen = V && V.kind !== 'chime' && ph !== 'open'; underA += clamp((seen && !frozen ? 1 : 0) - underA, -dt * 5, dt * 6); under.style.opacity = underA.toFixed(2); under.style.visibility = underA > 0.01 && doorA < 0.3 ? 'visible' : 'hidden';
    if (seen) {
      const y0 = DY + DH, X = DX + DW / 2 + V.p * 112; let d = '', b = '';
      const foot = (x, w, lift) => { if (x + w > DX && x < DX + DW) { const k = (x + w / 2 - DX - DW / 2) / DW; d += `M${x} ${y0}h${w}l${(k * 30 + 5).toFixed(1)} 66h${-w - 10}z`; b += `<rect x="${Math.max(DX + 2, x).toFixed(1)}" y="${y0 - 6 - lift}" width="${Math.max(0, Math.min(DX + DW - 2, x + w) - Math.max(DX + 2, x)).toFixed(1)}" height="7"/>`; } };
      if (V.kind === 'cat') [-21, -9, 7, 19].forEach((o, i) => foot(X + o + Math.sin(t * 26 + i * 1.7) * 3, 6, 0));
      else { const st = ph === 'walk' || ph === 'leave', w = Math.sin(t * 11); foot(X - 33 + (st ? w * 6 : 0), 21, 0); foot(X + 12 - (st ? w * 6 : 0), 21, 0); }
      feet.setAttribute('d', d || 'M0 0'); if (feetB.__b !== b) { feetB.innerHTML = b; feetB.__b = b; }
    }
    // the alarm clock
    clk.style.transformOrigin = '347px 280px'; clk.style.transform = G && G.ring ? `rotate(${(Math.sin(t * 60) * 13).toFixed(1)}deg) scale(1.35)` : '';
    // feathers and words (on feather levels they're on the ground when the rules say so)
    const hurry = G && G.L.feathers && !G.hold ? 520 : 120; drawFx(dt, fight, hurry);
    if (G && G.L.feathers && !G.hold && G.feathers < 0.02 && !frozen) for (const f of FE) if (f.y < 400) f.life = Math.max(f.life, 5.75);
    if (!fight && Math.random() < dt * 1.2 && !frozen && !opening && relief <= 0 && mn > 0.9) pop('z', 520 + Math.random() * 300, 300, { size: 16 + Math.random() * 12, col: '#fff', edge: '#3a2a6a', dur: 1.4, rise: 60 });
    const bo = CR.bao; if (bo.on && bo.c >= 1 && !opening && relief <= 0) { const bb = Math.sin(t * (1.5 + bo.slot * 0.12) + bo.slot), R = 6 + 9 * Math.max(0, bb), pn = [bo.b[0] + 24 + R * 0.8, bo.b[1] - 34 - R * 0.8]; cx.save(); cx.globalAlpha = 0.9; cx.fillStyle = '#dff1ffb0'; cx.strokeStyle = '#8fb8e0'; cx.lineWidth = 1.6; cx.beginPath(); cx.arc(pn[0], pn[1], R, 0, 7); cx.fill(); cx.stroke(); cx.fillStyle = '#fff'; cx.beginPath(); cx.arc(pn[0] - R * 0.35, pn[1] - R * 0.35, R * 0.22, 0, 7); cx.fill(); cx.restore(); }
    // caught
    bubble.style.display = frozen && caughtBy ? '' : 'none';
    if (frozen && caughtBy) { b1.textContent = caughtBy.why === 'up' ? (Object.values(CR).filter(c => c.culprit).length > 1 ? 'Everybody!' : NAME[caughtBy.key] + '!') : caughtBy.why === 'lamp' ? 'The lamp!' : 'Feathers?!'; b2.textContent = caughtBy.why === 'up' ? 'Bed. Now.' : 'I knew it.'; } else if (!frozen) caughtBy = null;
    shake = Math.max(0, shake - dt); const sx = shake ? (Math.random() - 0.5) * 16 * shake : 0; im.style.transform = sx ? `translateX(${sx.toFixed(1)}px)` : '';
    // the HUD
    if (G) {
      const L = G.L, f = clamp(G.party / 100, 0, 1); H('hF').setAttribute('width', Math.max(0, (MW - 4) * f).toFixed(1)); H('hF2').setAttribute('width', Math.max(0, (MW - 4) * f - 16).toFixed(1));
      ['s1', 's2', 's3'].forEach((s, i) => { starPop[i] = Math.max(0, starPop[i] - dt * 2); const sx = [MX + MW * 0.4, MX + MW * 0.7, MX + MW - 14][i]; H(s).setAttribute('transform', `translate(${sx} ${MY + 18}) rotate(${(starPop[i] * 180).toFixed(0)}) scale(${(1.15 + 1.1 * starPop[i]).toFixed(2)})`); const on = G.party >= [40, 70, 100][i]; H(s).setAttribute('fill', on ? '#ffd23d' : '#b9a9c9'); H(s).setAttribute('stroke', on ? '#b8690a' : '#7d6c90'); });
      T('hParty', L.blitz ? G.score() + '' : ''); H('hParty').setAttribute('transform', L.blitz ? 'translate(250 6) scale(1)' : '');
      multShow = Math.floor(G.mult); if (multShow > lastMult) { multPop = 1; if (G.hold) snd.tick(multShow); } lastMult = multShow; multPop = Math.max(0, multPop - dt * 4.5); barShake = Math.max(0, barShake - dt * 2.2); if (G.hearts < lastHearts) { heartPop[G.hearts] = 1; } lastHearts = G.hearts; const sn = [40, 70, 100].filter(v => G.party >= v).length; if (sn > lastStars && !L.blitz) { starPop[sn - 1] = 1; snd.star(sn - 1); } lastStars = sn; H('hBar').setAttribute('transform', barShake ? `translate(${(Math.sin(t * 70) * 7 * barShake).toFixed(1)} 0)` : ''); T('hMt', '×' + multShow); H('hMr').setAttribute('stroke-dashoffset', (148 * (1 - (G.mult >= L.cap ? 1 : G.mult % 1))).toFixed(1)); H('hMc').setAttribute('fill', G.hold ? ['#c98a5a', '#e58a3c', '#ff7a3d', '#ff5a4a', '#f0427c', '#b04ae0', '#7a4af0', '#4a6af0'][Math.min(7, multShow - 1)] : '#7c78a8');
      H('hM2').setAttribute('transform', `rotate(${(-8 + 16 * multPop * Math.sin(t * 40)).toFixed(1)}) scale(${(1 + 0.4 * multPop + (G.hold && !calm ? 0.05 * Math.sin(t * 10) * (multShow > 2 ? 1 : 0) : 0)).toFixed(3)})`);
      hearts.forEach((h, i) => { heartPop[i] = Math.max(0, heartPop[i] - dt * 1.6); const hp = heartPop[i]; h.setAttribute('transform', `translate(${1066 + i * 28 + (hp ? Math.sin(t * 60) * 4 * hp : 0)} ${38 + 4 * hp}) scale(${(1 + 0.9 * hp).toFixed(2)})`); h.style.display = L.blitz && i !== 1 ? 'none' : ''; h.setAttribute('fill', (L.blitz ? G.hearts > 0 : i < G.hearts) ? '#ff5f7a' : '#a08ca6'); });
      const s = Math.ceil(G.left / 1000); T('hCt', '0:' + String(Math.max(0, s)).padStart(2, '0')); H('hCt').setAttribute('fill', s <= 10 ? '#e0533d' : '#5a3320'); H('hCt').setAttribute('font-size', s <= 10 && mode === 'play' ? (21 + 3 * Math.max(0, 1 - (G.left / 1000 % 1 === 0 ? 1 : 1 - (G.left / 1000) % 1) * 3)).toFixed(1) : 21);
      H('hFe').style.display = L.feathers ? '' : 'none'; H('hFb').setAttribute('width', (68 * G.feathers / 5).toFixed(1));
      const st = frozen ? ['TOO', 'LATE', '#8a3a4a'] : G.mustRelease ? ['LET GO', 'first', '#5a62b8'] : G.hold ? ['HOLDING', 'let go to hide', '#ff8fb4'] : opening ? ['HIDING', 'hands off!', '#5a62b8'] : ['HOLD', 'anywhere', '#5a62b8'];
      T('hh1', st[0]).setAttribute('font-size', st[0].length > 5 ? 19 : 25); T('hh2', st[1]).setAttribute('font-size', st[1].length > 9 ? 12 : 16); H('hRf').setAttribute('fill', st[2]); H('hR').setAttribute('r', G.hold ? 64 + (calm ? 0 : Math.sin(t * 8) * 3) : 64); H('hR').setAttribute('stroke-dasharray', G.hold ? '' : '12 10');
      // the first level talks you through it
      hintT = 0; let tip = '';
      if (level === 0 && mode === 'play' && !frozen) { if (G.st.checks < 2) tip = !V && !G.hold ? 'Hold anywhere to start the pillow fight' : ph === 'walk' && G.hold ? 'Footsteps… keep going' : ph === 'stop' && G.hold ? 'She’s at the door… wait for the handle' : ph === 'handle' && G.hold ? 'Let go!' : ph === 'open' ? 'Shh… don’t touch' : ''; }
      else if (ph === 'linger') tip = level === 4 ? 'She’s still there…' : '';
      T('hTip', bigT > 0 ? '' : tip); bigT = Math.max(0, bigT - dt); H('hBig').style.opacity = bigT > 0 ? clamp(bigT * 4, 0, 1) : ph === 'open' && !G.hold && !frozen ? 0 : 0;
    }
    S.style.cursor = mode === 'play' ? 'pointer' : 'default';
  }
  // ---- fit the window -----------------------------------------------------------------------------------------------------------
  function fit() { const w = innerWidth - 22, h = innerHeight - 22, k = Math.min(w / 1170, h / 540); BOX.style.width = 1170 * k + 'px'; BOX.style.height = 540 * k + 'px'; S.style.transform = `scale(${k})`; }
  addEventListener('resize', fit); fit(); home();
  window.__sl = { CR, start, dir: v => { DIR.t = v; }, get G() { return G; }, set hold(v) { hold = v; }, begin, home, intro, get fps() { return fps; }, FE };
  requestAnimationFrame(frameF);
})();
