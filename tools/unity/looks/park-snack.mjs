// the park's drawing (webgame/app/menu.js parkArt), turned into Snack Shack
export default function (m) {
  const rep = (a, b) => { if (!m.includes(a)) throw new Error('park: no ' + a.slice(0, 70)); m = m.replace(a, () => b); };
  const block = (a, z, b) => { const i = m.indexOf(a), j = m.indexOf(z, i); if (i < 0 || j < 0) throw new Error('park: no block ' + a.slice(0, 60)); m = m.slice(0, i) + b + m.slice(j); };
  // stepping stones: cookies
  rep("const stone = (X, k, c0, c1, mix) => {", "const stone = (X, k, c0, c1, mix) => { { const y = 424 + (k % 2 ? 3 : -3), a = 23 + (k % 3) * 1.5; let g = '<ellipse cx=\"' + r1(X) + '\" cy=\"' + r1(y + 1.8) + '\" rx=\"' + a + '\" ry=\"5.9\" fill=\"' + c1 + '\"/><ellipse cx=\"' + r1(X) + '\" cy=\"' + y + '\" rx=\"' + a + '\" ry=\"5.8\" fill=\"#f0c27c\" stroke=\"' + c1 + '\" stroke-width=\"0.9\"/>'; [[-0.55, -0.1], [-0.15, 0.42], [0.1, -0.45], [0.48, 0.22], [0.68, -0.25], [-0.3, -0.55]].forEach(([u, w], i) => { g += '<ellipse cx=\"' + r1(X + a * u + (k * 7 + i * 5) % 3 - 1) + '\" cy=\"' + r1(y + 5.8 * w) + '\" rx=\"2.4\" ry=\"0.95\" fill=\"#6b3a22\"/>'; }); return g; }");
  rep("const c0 = snow ? '#e8ecef' : mix(st.P.sand, '#cdbb98', 0.4), c1 = mix(c0, '#7a6a52', 0.25);\n    g += '<path d=\"M-60 ' + ROAD_T", "const c0 = snow ? '#e9dccf' : P.dimT(st, '#c98b52'), c1 = mix(c0, '#4a2410', 0.4);\n    g += '<path d=\"M-60 ' + ROAD_T");
  // the wheel: a giant pink donut, its cabins soda cups
  block("    let wh = '<g transform=\"translate('", "    // trees behind", String.raw`
    let wh = '<g transform="translate(' + wx + ' ' + wy + ')">';
    [['M-8 4 L-58 '], ['M8 4 L58 ']].forEach(([a]) => { wh += '<path d="' + a + (238 - wy) + '" stroke="' + OL + '" stroke-width="8" stroke-linecap="round"/><path d="' + a + (238 - wy) + '" stroke="#fff6e4" stroke-width="5.6" stroke-linecap="round"/><path d="' + a + (238 - wy) + '" stroke="' + dim(P.SK.red) + '" stroke-width="5.6" stroke-dasharray="7 7"/>'; });
    const ring = (r, w, c) => '<circle r="' + r + '" fill="none" stroke="' + c + '" stroke-width="' + w + '"/>';
    let rot = '';
    for (let i = 0; i < 5; i++) { const a = i * Math.PI / 5 + 0.31; rot += '<path d="M' + r1(-Math.cos(a) * 50) + ' ' + r1(-Math.sin(a) * 50) + ' L' + r1(Math.cos(a) * 50) + ' ' + r1(Math.sin(a) * 50) + '" stroke="' + OL + '" stroke-width="4"/><path d="M' + r1(-Math.cos(a) * 50) + ' ' + r1(-Math.sin(a) * 50) + ' L' + r1(Math.cos(a) * 50) + ' ' + r1(Math.sin(a) * 50) + '" stroke="#fff6e4" stroke-width="2.2"/>'; }
    rot += ring(68, 41, OL) + ring(68, 38, dim(P.SK.dough));
    let ice = ''; for (let i = 0; i <= 72; i++) { const a = i * Math.PI / 36, q = 84 + Math.sin(i * 1.05) * 1.8; ice += (i ? 'L' : 'M') + r1(Math.cos(a) * q) + ' ' + r1(Math.sin(a) * q); } ice += 'Z'; for (let i = 72; i >= 0; i--) { const a = i * Math.PI / 36, q = 53 + Math.sin(i * 1.4) * 1.6; ice += (i < 72 ? 'L' : 'M') + r1(Math.cos(a) * q) + ' ' + r1(Math.sin(a) * q); } ice += 'Z';
    rot += '<path d="' + ice + '" fill="' + dim(P.SK.pink) + '" fill-rule="evenodd"/><path d="M-69 -35 A77 77 0 0 1 -18 -75" stroke="#ffe0ee" stroke-width="5" fill="none" stroke-linecap="round" opacity=".85"/>';
    for (let i = 0; i < 46; i++) { const a = i * 2.399, q = 59 + rnd(i, 8) * 19; rot += P.sprinkle(Math.cos(a) * q, Math.sin(a) * q, rnd(i, 9) * 3, dim(P.SPR[i % 6]), 1.15); }
    const GC = [P.SK.red, P.SK.must, '#4fc3ff', '#5fd08a', '#ff8a2e'];
    for (let i = 0; i < 10; i++) { const a = i * Math.PI / 5, cx = Math.cos(a) * 87, cy = Math.sin(a) * 87;
      rot += '<g transform="translate(' + r1(cx) + ' ' + r1(cy) + ')"><path d="M3 -3 L6.5 -12" stroke="' + OL + '" stroke-width="3"/><path d="M3 -3 L6.5 -12" stroke="#fff6e4" stroke-width="1.5"/><path d="M-8.5 0 H8.5 L6 17 H-6Z" fill="' + dim(GC[i % 5]) + '" stroke="' + OL + '" stroke-width="1.4" stroke-linejoin="round"/><path d="M-7.6 6 H7.6 L6.9 11 H-6.9Z" fill="#fff6e4"/><rect x="-10" y="-3.4" width="20" height="4.4" rx="2" fill="#fff6e4" stroke="' + OL + '" stroke-width="1.2"/></g>'; }
    rot += '<circle r="12" fill="url(#mmPkGold)" stroke="' + OL + '" stroke-width="1.8"/>';
    g += wh + rot + '</g>';
`);
  // the poles: striped sticks
  rep('stroke="#c98a50" stroke-width="3" stroke-linecap="round"/><circle', 'stroke="#fff6e4" stroke-width="3" stroke-linecap="round"/><path d="M\' + x + \' \' + y0 + \' V\' + y1 + \'" stroke="#e8402f" stroke-width="3" stroke-dasharray="6 6"/><circle');
  // the kiosk: hot dogs
  block("    g += '<g transform=\"translate(' + kx + ' ' + ky + ')\">", "    // the balloon cart", String.raw`
    g += '<g transform="translate(' + kx + ' ' + ky + ')"><ellipse cx="2" cy="1" rx="46" ry="5" fill="#1d2a16" opacity=".2"/><rect x="-36" y="-50" width="72" height="50" fill="' + dim('#fff6e4') + '" stroke="' + OL + '" stroke-width="1.6"/><rect x="-31" y="-44" width="62" height="22" fill="#6b3a22" stroke="' + OL + '" stroke-width="1.2"/><circle cx="0" cy="-30" r="20" fill="#ffe08a" opacity=".25"/><rect x="-39" y="-24" width="78" height="24" rx="2" fill="' + dim(P.SK.red) + '" stroke="' + OL + '" stroke-width="1.4"/><path d="M-39 -15 H39 V-9 H-39Z" fill="#fff6e4"/>'
      + '<path d="M-24 -24 l1.5 -11 h8 l1.5 11Z" fill="' + dim(P.SK.must) + '" stroke="' + OL + '" stroke-width="1"/><path d="M12 -24 l1.5 -11 h8 l1.5 11Z" fill="#4fc3ff" stroke="' + OL + '" stroke-width="1"/><path d="M-18 -35 l3 -8 M18 -35 l3 -8" stroke="#ffffff" stroke-width="1.6"/>'
      + [0, 1, 2, 3, 4, 5].map(i => '<path d="M' + (-42 + i * 14) + ' -52 h14 v9 q-7 8 -14 0Z" fill="' + dim(i % 2 ? '#fff6e4' : P.SK.must) + '" stroke="' + OL + '" stroke-width="1.2"/>').join('')
      + '<path d="M-44 -58 Q-46 -70 -32 -70 H32 Q46 -70 44 -58 Q44 -50 34 -50 H-34 Q-44 -50 -44 -58Z" fill="' + dim('#eaa147') + '" stroke="' + OL + '" stroke-width="1.6"/><rect x="-52" y="-79" width="104" height="17" rx="8.5" fill="' + dim('#d9532f') + '" stroke="' + OL + '" stroke-width="1.6"/><path d="M-44 -74 q5.5 -6 11 0 t11 0 t11 0 t11 0 t11 0 t11 0 t11 0 t11 0" stroke="' + P.SK.must + '" stroke-width="3" fill="none" stroke-linecap="round"/><path d="M-46 -60 Q-44 -66 -34 -65 H34 Q44 -66 46 -60 Q42 -50 32 -50 H-32 Q-42 -50 -46 -60Z" fill="' + dim('#ffcf86') + '" stroke="' + OL + '" stroke-width="1.6"/><path d="M-36 -60 H20" stroke="#fff0c8" stroke-width="2.6" stroke-linecap="round" opacity=".8"/></g>';
`);
  // the balloon cart: lollipops for balloons
  block("    const BB = [[", "    g += bl + '</g>';", String.raw`
    const BB = [['#ff5f9e', -22, -84], ['#ffc93a', -4, -98], ['#4fc3ff', 16, -86], ['#5fd08a', 5, -68], ['#ff8a2e', -13, -62]];
    BB.forEach(([c, x, y]) => { bl += '<path d="M' + r1(x * 0.4) + ' -24 L' + x + ' ' + y + '" stroke="' + OL + '" stroke-width="3.2"/><path d="M' + r1(x * 0.4) + ' -24 L' + x + ' ' + y + '" stroke="#ffffff" stroke-width="1.8"/>'; });
    BB.forEach(([c, x, y]) => { let sw = 'M' + x + ' ' + y; for (let i = 1; i < 46; i++) { const a = i * 0.36, q = i * 0.235; sw += ' L' + r1(x + Math.cos(a) * q) + ' ' + r1(y + Math.sin(a) * q); } bl += '<circle cx="' + x + '" cy="' + y + '" r="12.6" fill="' + dim(c) + '" stroke="' + OL + '" stroke-width="1.5"/><path d="' + sw + '" stroke="#ffffff" stroke-width="2.2" fill="none" stroke-linecap="round" opacity=".9"/>'; });
`);
  rep("fill=\"' + dim('#8f7bff') + '\" stroke=\"' + OL + '\" stroke-width=\"1.5\"/><circle cx=\"-13\"", "fill=\"' + dim(P.SK.red) + '\" stroke=\"' + OL + '\" stroke-width=\"1.5\"/><path d=\"M-21.4 -16 H21.4 V-11 H-21.4Z\" fill=\"#fff6e4\"/><circle cx=\"-13\"");
  // the big top: a slice of pizza on a striped box
  block("    // canopy: alternating stripes", "    // flag on top", String.raw`
    const cL = tx - tw - 8, cR = tx + tw + 8;
    tent += '<path d="M' + tx + ' ' + (tt - 2) + ' L' + cL + ' ' + tv + ' H' + cR + 'Z" fill="' + dim('#ffc53d') + '" stroke="' + OL + '" stroke-width="2" stroke-linejoin="round"/><path d="M' + (tx - 4) + ' ' + (tt + 8) + ' L' + (cL + 22) + ' ' + (tv - 8) + '" stroke="#ffe28a" stroke-width="4" stroke-linecap="round" fill="none"/>';
    [[150, 138, 7], [66, 192, 9.5], [104, 172, 8], [198, 170, 8], [232, 193, 9.5], [118, 196, 9], [184, 196, 9]].forEach(([x, y, r], i) => { tent += '<circle cx="' + x + '" cy="' + y + '" r="' + r + '" fill="' + dim('#dd3b28') + '" stroke="#8a1e12" stroke-width="1.2"/><circle cx="' + (x - r * 0.3) + '" cy="' + (y - r * 0.3) + '" r="' + r1(r * 0.22) + '" fill="#ff8a6e"/><circle cx="' + (x + r * 0.35) + '" cy="' + (y + r * 0.2) + '" r="' + r1(r * 0.15) + '" fill="#a82416"/>'; });
    [[82, 180, -20], [214, 178, 30], [150, 194, 5], [172, 146, 60]].forEach(([x, y, a]) => { tent += '<ellipse cx="' + x + '" cy="' + y + '" rx="5.4" ry="2.8" transform="rotate(' + a + ' ' + x + ' ' + y + ')" fill="' + dim('#5fa838') + '" stroke="#2f6a1e" stroke-width="0.9"/>'; });
    // the melted cheese runs down over the wall, the crust lies along the edge
    { const L = [10, 19, 8, 24, 11, 15, 22, 9, 18, 12, 21, 9]; let c = 'M' + cL + ' ' + (tv + 4), w = (cR - cL) / 12; L.forEach((h, i) => { const x = cL + i * w; c += ' C' + r1(x + 1) + ' ' + (tv + 6 + h * 1.25) + ' ' + r1(x + w - 5) + ' ' + (tv + 6 + h * 1.25) + ' ' + r1(x + w) + ' ' + (tv + 5); }); tent += '<path d="' + c + 'Z" fill="' + dim('#ffc53d') + '" stroke="' + OL + '" stroke-width="1.6" stroke-linejoin="round"/>'; }
    tent += '<rect x="' + (cL - 7) + '" y="' + (tv - 6) + '" width="' + (cR - cL + 14) + '" height="14" rx="7" fill="' + dim('#dd9440') + '" stroke="' + OL + '" stroke-width="2"/><path d="M' + (cL + 2) + ' ' + (tv - 2) + ' H' + (cR - 4) + '" stroke="#ffd08a" stroke-width="3" stroke-linecap="round" stroke-dasharray="34 9 16 9"/>';
`);
  rep("fill=\"#5a1cb8\"", "fill=\"#c4261c\""); rep("fill=\"#2a0a4e\"", "fill=\"#4a1008\"");
  rep("dim('#d93a86')", "dim('#ffc93a')");
  rep("['#ff6fb5', '#ffd24a', '#5fd0ff', '#5fe0a0'][i % 4]", "['#e8402f', '#ffc93a', '#fff6e4', '#ff9ec4'][i % 4]");
  return m;
}
