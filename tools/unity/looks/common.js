  // ===================== shared by the groups' looks (fruit.js, pet.js): the house, garden and tree frames =====================
  // A look gives K (its parts); the rooms' windows, the door and every size stay where the game's own house has them.
  const SPR = ['#ff4f7b', '#ffd23a', '#4fc3ff', '#ffffff', '#9a6bff', '#ff8a2e'], SK = { red: '#e8402f', pink: '#ff9ec4' };
  const dimT = (st, c) => st.tier === 0 ? mix(c, '#a99a86', 0.45) : c;
  const E = (x, y, rx, ry, f, ex) => '<ellipse cx="' + r1(x) + '" cy="' + r1(y) + '" rx="' + r1(rx) + '" ry="' + r1(ry) + '" fill="' + f + '"' + (ex || '') + '/>';
  const C = (x, y, r, f, ex) => '<circle cx="' + r1(x) + '" cy="' + r1(y) + '" r="' + r1(r) + '" fill="' + f + '"' + (ex || '') + '/>';
  const A = (d, f, ex) => '<path d="' + d + '" fill="' + f + '"' + (ex || '') + '/>';
  const RR = (x, y, w, h, r, f, ex) => '<rect x="' + r1(x) + '" y="' + r1(y) + '" width="' + r1(w) + '" height="' + r1(h) + '" rx="' + r + '" fill="' + f + '"' + (ex || '') + '/>';
  const O1 = w => ' stroke="' + OL + '" stroke-width="' + (w || 1.4) + '" stroke-linejoin="round" stroke-linecap="round"';
  const LN = (d, c, w, ex) => '<path d="' + d + '" stroke="' + c + '" stroke-width="' + w + '" fill="none" stroke-linecap="round" stroke-linejoin="round"' + (ex || '') + '/>';
  const paw = (x, y, s, c, ky, ex) => '<g transform="translate(' + r1(x) + ' ' + r1(y) + ') scale(' + r1(s * 10) / 10 + ' ' + r1(s * (ky || 1) * 10) / 10 + ')"' + (ex || '') + ' fill="' + c + '"><path d="M0 -1 C3 -1 6 2.4 5.4 5 C4.8 7.4 2.2 6.4 0 6.4 C-2.2 6.4 -4.8 7.4 -5.4 5 C-6 2.4 -3 -1 0 -1Z"/><ellipse cx="-6.2" cy="-1.4" rx="2" ry="2.7"/><ellipse cx="-2.4" cy="-5" rx="2.1" ry="2.9"/><ellipse cx="2.4" cy="-5" rx="2.1" ry="2.9"/><ellipse cx="6.2" cy="-1.4" rx="2" ry="2.7"/></g>';
  const sprinkle = (x, y, a, c, s) => LN('M' + r1(x - 2.6 * s * Math.cos(a)) + ' ' + r1(y - 2.6 * s * Math.sin(a)) + ' L' + r1(x + 2.6 * s * Math.cos(a)) + ' ' + r1(y + 2.6 * s * Math.sin(a)), c, r1(1.9 * s));

  function lookState(st) {
    const P = st.P, t = st.tier, sn = st.season === 'snowy', ra = st.season === 'rainy', g = (dead, live) => mix(dead, live, st.v);
    P.grass = sn ? '#f1f7fb' : g('#8f9a72', ra ? K.grassRain : K.grass); P.sand = g('#b9a58a', K.rim);
    P.tr0 = sn ? '#ffffff' : g('#b2b58a', '#b4f27c'); P.tr1 = g('#6f7a52', '#3f9c32');
    P.wall0 = dimT(st, K.wall[0]); P.wall1 = dimT(st, K.wall[1]);
    P.trim = t >= 3 ? '#ffd66b' : dimT(st, '#fffaf1'); P.trimD = t >= 3 ? '#c9952a' : '#d9cbb4';
    P.shutter = dimT(st, K.shutter); P.door = dimT(st, K.door); P.roof0 = dimT(st, K.box); P.roof1 = dimT(st, mix(K.box, '#000000', 0.25));
    if (st.season === 'sunny') { P.sky0 = g(P.sky0, K.sky[0]); P.sky1 = g(P.sky1, K.sky[1]); }
    return st;
  }

  ground = function (st) {
    const P = st.P, snow = st.season === 'snowy', D = 'M-60 240 Q120 232 300 236 Q500 240 700 234 Q860 230 1060 238';
    let g = A(D + ' V480 H-60Z', P.sand) + LN(D, mix(P.sand, '#3a2410', 0.4), 1.4);
    g += K.shore(st);
    g += A('M-60 300 Q200 284 420 300 T1060 292 V330 Q700 312 420 326 T-60 330Z', '#ffffff', ' opacity="' + (snow ? 0.6 : 0.13) + '"');
    const inP = (x, y) => y > 300 && Math.abs(x - 500) < 46 + (y - 300) * 0.9, n = Math.round(K.specks * (0.25 + 0.75 * st.v));
    for (let i = 0; i < n; i++) { const y = 258 + Math.pow(rnd(i, 1), 0.8) * 198, x = -30 + rnd(i, 2) * 1060; if (inP(x, y)) continue; g += K.speck(st, x, y, 0.55 + (y - 256) / 200 * 1.1, i); }
    return g;
  };
  path = function (st) {
    const snow = st.season === 'snowy', c0 = snow ? '#ebe6e0' : dimT(st, K.road), c1 = mix(c0, '#4a2a10', 0.35);
    let g = A('M478 309 C470 340 440 372 404 470 H596 C560 372 530 340 522 309Z', c0) + LN('M478 309 C470 340 440 372 404 470 M522 309 C530 340 560 372 596 470', c1, 1.8);
    [[500, 322, 13, 3.6], [494, 342, 17, 4.6], [506, 366, 21, 5.6], [496, 394, 26, 6.4]].forEach(([x, y, a, b], i) => { g += K.stone(x, y, a, b, i, c1); });
    return g + M.houseRoad(st, c0, c1, mix);
  };
  tree = function (x, y, s, st, seed, o) {
    const k = SS(0.04, 0.8, st.v), sc = 0.66 + 0.34 * k, live = c => mix('#a39a90', c, SS(0, 0.55, st.v));
    return '<g transform="translate(' + r1(x) + ' ' + r1(y) + ') scale(' + s + ')"><ellipse cx="6" cy="1" rx="' + r1(26 + 18 * k) + '" ry="7" fill="#1d2a16" opacity="0.22" filter="url(#mmB2)"/>'
      + K.trunk(st, seed) + '<g transform="translate(0 ' + r1(-60) + ') scale(' + r1(sc * 100) / 100 + ')">' + K.crown(st, (o && o.hue) != null ? o.hue : K.hues[seed % K.hues.length], live, seed) + '</g></g>';
  };
  const greenBush = (st, seed) => { const P = st.P, k = SS(0.02, 0.6, st.v), mid = mix(P.tr1, P.tr0, 0.5), B = [[-11, -7, 9], [10, -7, 9.5], [0, -13, 10.5], [-4, -4, 9], [6, -3, 8.5]].map(([a, b, r]) => [a, b, r * (0.6 + 0.4 * k)]);
    return B.map(([a, b, r]) => C(a, b, r + 1, P.tr1, ' stroke="' + OL + '" stroke-width="2"')).join('') + B.map(([a, b, r]) => C(a, b, r, P.tr1)).join('') + B.map(([a, b, r]) => C(a - r * 0.2, b - r * 0.22, r * 0.74, mid)).join('') + B.slice(0, 3).map(([a, b, r]) => C(a - r * 0.35, b - r * 0.4, r * 0.36, P.tr0)).join(''); };
  bush = function (x, y, s, st, seed) {
    return '<g transform="translate(' + r1(x) + ' ' + r1(y) + ') scale(' + s + ')"><ellipse cx="2" cy="1" rx="23" ry="4" fill="#1d2a16" opacity="0.2" filter="url(#mmB1)"/>' + K.bush(st, seed) + '</g>';
  };

  backyard = function (st) {
    const O = st.open.backyard, snow = st.season === 'snowy', d = c => dimT(st, c); let g = '';
    if (O) {
      g += LN('M790 300 V214', OL, 5) + LN('M790 300 V214', d(K.box), 3) + RR(771, 198, 38, 26, 4, '#ffffff', O1()) + '<rect x="783" y="206" width="14" height="11" fill="none" stroke="' + d(K.box) + '" stroke-width="1.8"/>'
        + LN('M782 227 L785 238 L795 238 L798 227 M786 227 L788 238 M794 227 L792 238', '#ffffff', 0.9) + '<ellipse cx="790" cy="226" rx="8.6" ry="2.4" fill="none" stroke="' + OL + '" stroke-width="3.4"/><ellipse cx="790" cy="226" rx="8.6" ry="2.4" fill="none" stroke="#ff8a2e" stroke-width="2"/>';
      g += LN('M866 300 V230 M884 300 V230', OL, 3.4) + LN('M866 300 V230 M884 300 V230', '#fff6e4', 1.8) + [240, 252, 264].map(y => LN('M866 ' + y + ' H884', OL, 1.6)).join('') + K.slide(st) + RR(861, 223, 27, 8, 3, d(K.box), O1(1.1));
    }
    g += K.fence(st);
    if (!O) g += plank(790, 268, 870, 298, 7, 1) + plank(790, 298, 870, 268, 7, 2);
    return g;
  };
  beach = function (st) {
    const P = st.P; let g = A('M900 300 Q940 268 1010 262 L1070 262 V332 Q960 322 900 318Z', dimT(st, '#ffe6a8'), ' stroke="#c99a52" stroke-width="1.2"') + palm(948, 288, 1.1, st, 7) + palm(985, 298, 0.86, st, 8), [a, b] = K.brolly;
    if (st.open.beach) g += LN('M926 306 L932 272', OL, 1.8) + A('M910 276 Q932 252 954 276 Q948 272 943 276 Q937 272 932 276 Q926 272 921 276 Q916 272 910 276Z', a, O1(1.1)) + A('M921 276 Q922 263 932 263 Q942 263 943 276 Q937 272 932 276 Q926 272 921 276Z', b);
    else g += plank(908, 300, 962, 306, 6, 1) + LN('M914 312 V288 M956 314 V292', '#7a5a3a', 2.4);
    return g;
  };

  // the rooms' own things in their windows (as base-scene.js draws them)
  const inKit = '<rect x="290" y="268" width="46" height="5" fill="#d9a06a"/><circle cx="302" cy="266" r="3.4" fill="#ffffff" stroke="#b07a4a" stroke-width="0.6"/><path d="M318 268 q5 -8 10 0Z" fill="#e8a24a"/>';
  const inBed = '<path d="M316 182 a7 7 0 1 0 8 9 a5.5 5.5 0 1 1 -8 -9Z" fill="#fff3b0"/><circle cx="330" cy="178" r="1.2" fill="#fff8d0"/>';
  const inMov = '<rect x="612" y="248" width="76" height="26" rx="2" fill="#20263a"/><rect x="615" y="251" width="70" height="20" fill="#7fd2ff" opacity="0.85"/><path d="M626 266 q8 -10 16 0 q8 -8 16 0" fill="none" stroke="#ffffff" stroke-width="1.4" opacity="0.8"/><path d="M612 276 H688" stroke="#3a2a30" stroke-width="5"/>';
  const inBat = '<path d="M624 190 q-1 -6 4 -7 q5 -1 6 3 l4 -1 l-2 3 q4 1 4 4 q0 4 -8 4 q-8 0 -8 -6Z" fill="#ffd54a" stroke="#a8781a" stroke-width="0.6"/><circle cx="630" cy="184" r="0.9" fill="#3a2a2a"/>';
  const inWav = '<path d="M672 196 q5 -3 10 0 t10 0 t10 0 t10 0" stroke="#ffffff" stroke-width="1.4" fill="none" opacity="0.8"/>';
  // a small round window in a roof (the night lights it: it stays where the house has it)
  const attic = (st, x, y, r, c, on) => C(x, y, r + 3, st.P.trim, O1(1.2)) + C(x, y, r, on ? mix(c, '#fff4d8', 0.3) : '#352f3e') + LN('M' + x + ' ' + (y - r) + ' V' + (y + r) + ' M' + (x - r) + ' ' + y + ' H' + (x + r), st.P.trim, 1.2);

  house = function (st) {
    const P = st.P, O = st.open, t = st.tier, d = c => dimT(st, c), DK = '#2a2030', kit = O.kitchen, bed = O.bedroom, mov = O.movie, bat = O.bathroom, dan = O.dance;
    let g = K.defs(st) + '<ellipse cx="500" cy="302" rx="270" ry="12" fill="#1d2a16" opacity="0.24" filter="url(#mmB3)"/>';
    g += K.backL(st) + K.wallL(st, 262, 150, 156, 150) + K.bandL(st, 256, 219, 168);
    g += win(282, 246, 62, 36, { open: kit, room: RDOT.kitchen, curtain: kit ? '#fff3d8' : null, tape: true, box: true, inside: inKit }, st);
    if (kit) { const aw = [d(K.awn), '#fffaf1']; for (let i = 0; i < 8; i++) g += '<path d="M' + (276 + i * 9.25) + ' 232 h9.25 l' + (i < 4 ? -0.6 : 0.6) + ' 12 h-9.25Z" fill="' + aw[i % 2] + '"/>';
      g += '<path d="M276 232 H350 L350.6 244 H275.4Z" fill="none" stroke="' + OL + '" stroke-width="1.2"/>' + Array.from({ length: 8 }, (_, i) => '<path d="M' + (276 + i * 9.25) + ' 244 q4.6 5 9.25 0" fill="' + aw[i % 2] + '" stroke="' + OL + '" stroke-width="0.9"/>').join(''); }
    g += win(372, 252, 26, 26, { open: kit, room: RDOT.kitchen, shape: 'round' }, st);
    g += win(298, 164, 42, 48, { open: bed, room: RDOT.bedroom, shape: 'arch', curtain: bed ? '#e8e2f6' : null, inside: bed ? inBed : '' }, st) + win(366, 176, 30, 30, { open: bed, room: RDOT.bedroom, tape: true }, st);
    if (!kit) g += RR(262, 230, 156, 70, 0, DK, ' opacity="0.18"'); if (!bed) g += RR(262, 150, 156, 68, 0, DK, ' opacity="0.18"');
    g += K.roofL(st, bed) + K.footL(st, 256, 291, 168);
    g += K.backR(st) + K.wallR(st, 582, 150, 156, 150) + K.bandR(st, 578, 219, 164);
    g += win(604, 242, 92, 40, { open: mov, room: RDOT.movie, noBars: true, inside: mov ? inMov : '' }, st);
    if (mov) for (let i = 0; i < 13; i++) g += C(601 + i * 8.2, 238, 2.2, '#ffe27a', ' stroke="#8a5a10" stroke-width="0.7"');
    g += win(712, 248, 16, 34, { open: mov, room: RDOT.movie, tape: true, noBars: true }, st) + win(612, 168, 34, 34, { open: bat, room: RDOT.bathroom, shape: 'round', inside: bat ? inBat : '' }, st)
      + win(668, 164, 46, 44, { open: bat, room: RDOT.bathroom, curtain: bat ? '#eaf8ff' : null, box: true, tape: true, inside: bat ? inWav : '' }, st);
    if (!mov) g += RR(582, 230, 156, 70, 0, DK, ' opacity="0.18"'); if (!bat) g += RR(582, 160, 156, 58, 0, DK, ' opacity="0.18"');
    g += K.roofR(st, bat) + K.footR(st, 578, 291, 164);
    g += K.dome(st, dan);
    if (!dan) g += A('M451 170 C446 140 466 118 500 118 C534 118 554 140 549 170Z', DK, ' opacity="0.28"') + plank(462, 156, 538, 138, 6.5, 2) + plank(466, 138, 534, 160, 6.5, 3);
    g += K.ledge(st, 414, 186, 172) + '<rect x="418" y="198" width="164" height="102" fill="url(#mmWallC)" stroke="' + OL + '" stroke-width="1.4"/>' + RR(418, 198, 8, 102, 0, DK, ' opacity="0.12"') + RR(574, 198, 8, 102, 0, DK, ' opacity="0.08"');
    g += win(434, 218, 36, 40, { open: true, room: RDOT.living, shutters: true, curtain: '#fff3d8', box: true, tape: true }, st) + win(530, 218, 36, 40, { open: true, room: RDOT.living, shutters: true, curtain: '#fff3d8', box: true }, st);
    g += K.porch(st, 500, 238) + A('M484 300 V258 A16 16 0 0 1 516 258 V300Z', P.trim, O1(1.3)) + (M.doorLeaf = K.doorArt(st, 500, 300));
    [476, 524].forEach(x => { g += RR(x - 2.5, 246, 5, 9, 1.5, '#fff0b0', O1(0.9)) + '<circle cx="' + x + '" cy="250" r="7" fill="#fff0b0" opacity="' + (t === 0 ? 0.15 : 0.35) + '" filter="url(#mmB2)"/>'; });
    g += M.doorFront = K.footC(st, 418, 292, 164) + RR(478, 300, 44, 5, 1.5, d(K.step[0]), O1(1)) + RR(472, 304, 56, 5.5, 1.5, d(K.step[1]), O1(1));
    if (t >= 2) { g += LN('M418 202 Q500 214 582 202', '#7a5a3a', 0.8); for (let i = 0; i < 12; i++) { const u = (i + 0.5) / 12, x = 418 + 164 * u, y = 202 + 24 * u * (1 - u); g += A('M' + r1(x - 4.5) + ' ' + r1(y) + ' L' + r1(x + 4.5) + ' ' + r1(y) + ' L' + r1(x) + ' ' + r1(y + 8) + 'Z', K.flags[i % 3], ' stroke="' + OL + '" stroke-width="0.6"'); } }
    return g;
  };
