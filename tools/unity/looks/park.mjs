// the park's drawing (webgame/app/menu.js parkArt) with a look's own parts (K.park, common.js) in it
export default function (m) {
  const rep = (a, b) => { if (!m.includes(a)) throw new Error('park: no ' + a.slice(0, 70)); m = m.replace(a, () => b); };
  const block = (a, z, b) => { const i = m.indexOf(a), j = m.indexOf(z, i); if (i < 0 || j < 0) throw new Error('park: no block ' + a.slice(0, 60)); m = m.slice(0, i) + b + m.slice(j); };
  rep('const stone = (X, k, c0, c1, mix) => {', 'const stone = (X, k, c0, c1, mix) => { return M.stone(X, 424 + (k % 2 ? 3 : -3), 23 + (k % 3) * 1.5, 5.8, k, c1);');
  rep("const c0 = snow ? '#e8ecef' : mix(st.P.sand, '#cdbb98', 0.4), c1 = mix(c0, '#7a6a52', 0.25);\n    g += '<path d=\"M-60 ' + ROAD_T", "const c0 = snow ? '#ebe6e0' : P.dimT(st, P.K.road), c1 = mix(c0, '#4a2a10', 0.35);\n    g += '<path d=\"M-60 ' + ROAD_T");
  block("    let wh = '<g transform=\"translate('", '    // trees behind', String.raw`
    const Q = P.K.park, legs = c => ['M-8 4 L-58 ' + (238 - wy), 'M8 4 L58 ' + (238 - wy)].map(a => P.LN(a, OL, 8) + P.LN(a, '#fffaf0', 5.6) + P.LN(a, dim(c), 5.6, ' stroke-dasharray="7 9" stroke-linecap="butt"')).join('');
    g += '<g transform="translate(' + wx + ' ' + wy + ')">' + Q.wheel(dim, legs) + '</g>';
`);
  rep('stroke="#c98a50" stroke-width="3" stroke-linecap="round"/><circle', 'stroke="#fffaf0" stroke-width="3" stroke-linecap="round"/><path d="M\' + x + \' \' + y0 + \' V\' + y1 + \'" stroke="\' + Q.pole + \'" stroke-width="3" stroke-dasharray="6 6"/><circle');
  block("    g += '<g transform=\"translate(' + kx + ' ' + ky + ')\">", '    // the balloon cart', "    g += '<g transform=\"translate(' + kx + ' ' + ky + ')\"><ellipse cx=\"2\" cy=\"1\" rx=\"46\" ry=\"5\" fill=\"#1d2a16\" opacity=\".2\"/>' + Q.kiosk(dim) + '</g>';\n");
  block('    const BB = [[', "    g += bl + '</g>';", "    const BB = Q.balloons(dim);\n    BB.forEach(([k, x, y]) => { bl += P.LN('M0 -24 Q' + r1(x * 0.5) + ' ' + r1((y - 24) / 2) + ' ' + x + ' ' + (y + 13), '#5a4a5a', 1); });\n    BB.forEach(([k, x, y]) => { bl += Q.balloon(st, k, x, y); });\n");
  rep("fill=\"' + dim('#8f7bff') + '\" stroke=\"' + OL + '\" stroke-width=\"1.5\"/><circle cx=\"-13\"", "fill=\"' + dim(Q.kart) + '\" stroke=\"' + OL + '\" stroke-width=\"1.5\"/><path d=\"M-21.4 -16 H21.4 V-11 H-21.4Z\" fill=\"#fffaf0\"/><circle cx=\"-13\"");
  rep("dim(i % 2 ? '#fff4e6' : '#f2553a')", "dim(i % 2 ? '#fffaf0' : Q.wallA)");
  block('    // canopy: alternating stripes', '    // flag on top', '    tent += Q.canopy(dim, tx, tt, tv, tx - tw - 8, tx + tw + 8);\n');
  rep("tent += '<rect x=\"' + (mx - 2) + '\"", "if (Q.signBone) tent += P.bone(tx, my + mh / 2 + 1, mw + 14, mh - 2, 0, '#fffaf0', 2, 0.5);\n    else tent += '<rect x=\"' + (mx - 2) + '\"");
  rep('for (let i = 0; i < 14; i++) {\n      const t = i / 14', 'if (!Q.signBone) for (let i = 0; i < 14; i++) {\n      const t = i / 14');
  rep('fill="#6b4426" stroke="#6b4426" stroke-width="4"', 'fill="#6b2a16" stroke="#6b2a16" stroke-width="4"');
  rep('fill="#5a1cb8"', 'fill="\' + Q.sign + \'"'); rep('fill="#2a0a4e"', 'fill="\' + Q.signD + \'"');
  rep("dim('#d93a86')", 'dim(Q.curtain)'); rep("['#ff6fb5', '#ffd24a', '#5fd0ff', '#5fe0a0'][i % 4]", 'Q.flags[i % 4]');
  return m;
}
