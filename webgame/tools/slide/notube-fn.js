window.NOTUBE = (I => { const D = I && I.D; if (!D || !D.arms || D.wing) return null;
  const SMf = x => { x = Math.max(0, Math.min(1, x)); return x * x * (3 - 2 * x); }, RT = 7.2, kx = I.mapHand ? Math.max(0.5, Math.abs(50 - D.arms[0].e[0]) / 18) : (I.hkx || 1), pawY = (D.arms[0].e[1] + D.arms[1].e[1]) / 2;
  let last = {};
  return p => { if (I.E && I.E.armT) I.E.armT.forEach(e => { if (e.style.display !== 'none') e.style.display = 'none'; });
    p = Object.assign({}, p || {}); const LP = I.lastP || {};
    D.arms.forEach(a => { const Lf = a.side < 0, kA = Lf ? 'armL' : 'armR', kX = Lf ? 'hLx' : 'hRx', kY = Lf ? 'hLy' : 'hRy'; if (p[kX] || p[kY]) return;
      const av = (p[kA] || 0) + (LP[kA] || 0) - (last[kA] || 0), wr = SMf(Math.abs(av) / 45), ang = ((Lf ? av : -av) + ((Lf ? 20 : -20) - a.e[4]) * wr) * Math.PI / 180,
        cs = Math.cos(ang), sn = Math.sin(ang), px = a.pivot[0], py = a.pivot[1], vx = a.e[0] - px, vy = a.e[1] - py,
        cx = px + vx * cs - vy * sn + (I.ed || 0) * 0.35 + (I.mapHand ? a.side * 7 * wr : 0), cy = py + vx * sn + vy * cs,
        sx = px - a.side * 1.2, sy = py + 1.5, dx = cx - sx, dy = cy - sy, L = Math.hypot(dx, dy);
      if (L > RT) { const f = RT / L, ox = sx + dx * f - cx, oy = sy + dy * f - cy; p[kX] = ox / kx; p[kY] = I.mapHand && I.toM ? I.toM(0, pawY + oy)[1] - 76 : oy; } });
    last = { armL: p.armL || 0, armR: p.armR || 0 }; return p; }; })
