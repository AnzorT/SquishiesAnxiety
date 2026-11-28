// Unity's side of the mini-games' rig stages: tools/rig/sort.html and hop.html, each page's own script compiled into
// the rig's realm by tools/unity/rig/jsc.mjs (stagePage: in a window of its own, G.__stages[page]). Creatures/RigStage.cs
// calls these; the page itself is unchanged, and RigStage.js's postMessage calls become call():
//   size(page, w, h)      the play area, dp (the page's window.innerWidth / innerHeight)
//   ready(page)           whether the page has booted (window.<page>Stage is up)
//   call(page, fn, json)  one of the stage's calls (sortStage.cast, hold, correct...; hopStage.hop, bump...), its
//                         arguments as a JSON array
//   out(page)             what the page posted since the last call (ready, cast, error), as a JSON array
//   read(page, holds)     each squishy as the page placed it now, bottom to top as the page stacks them (z-index, then
//                         the order they were added): [id, key, host, a, b, c, d, e, f, opacity, z, drawn, shadow...]
//                         with (a..f) the .ch box's CSS transform (its 0-100 box onto the play area), `drawn` flags:
//                         1 its rig drew in the last step (it ticked, and the page lets it draw: sort.html lets only
//                         the moving ones, rive-generic's I.ready), 2 it only idles (no move of the page's, its rig in
//                         its plain idle), 4 it was held in the last step, 8 it's held in the next one (an idling
//                         squishy ticks every other step, the idle ones taking turns: rive-rig's sqHold; a call to
//                         the page lets them all tick in the next step; `holds` false: none held)
//                         (Creatures/StageView.cs draws what drew),
//                         then for sort.html's floor shadow (.sh) its transform (a..f), opacity and z (else nothing)
//   clip(page)            the board's clip-path (sort.html's doors shutting): [left, right] px of the play area kept,
//                         or null
// Plain ES2017.
(function (G) {
  'use strict';
  var S = G.__stages || (G.__stages = {});
  function api(page) { var s = S[page]; return (s && s.win[page + 'Stage']) || null; }
  // a CSS transform list (translate / scale / rotate, px and deg) as a matrix [a, b, c, d, e, f]
  var RE = /(translate|scale|rotate)\(([^)]*)\)/g;
  function matrix(tf) {
    var m = [1, 0, 0, 1, 0, 0], r;
    RE.lastIndex = 0;
    while ((r = RE.exec(tf || ''))) {
      var a = r[2].split(','), t;
      for (var i = 0; i < a.length; i++) a[i] = parseFloat(a[i]);
      if (r[1] === 'translate') t = [1, 0, 0, 1, a[0], a.length > 1 ? a[1] : 0];
      else if (r[1] === 'scale') t = [a[0], 0, 0, a.length > 1 ? a[1] : a[0], 0, 0];
      else { var q = a[0] * Math.PI / 180, c = Math.cos(q), s = Math.sin(q); t = [c, s, -s, c, 0, 0]; }
      m = [m[0] * t[0] + m[2] * t[1], m[1] * t[0] + m[3] * t[1], m[0] * t[2] + m[2] * t[3], m[1] * t[2] + m[3] * t[3], m[0] * t[4] + m[2] * t[5] + m[4], m[1] * t[4] + m[3] * t[5] + m[5]];
    }
    return m;
  }
  function num(v, d) { var n = parseFloat(v); return isNaN(n) ? d : n; }
  // an element's transform as a matrix, parsed again only when its text changed (a standing squishy's stays the same:
  // the A15's profile, 2026-11-27, had matrix() at 0.26 ms a frame for Squish Hop's three; made the first time even when
  // there's no transform yet: an unset one is undefined, as the cache is)
  function tm(el) { var t = el.style.transform; if (!el.__tmM || el.__tmS !== t) { el.__tmS = t; el.__tmM = matrix(t); } return el.__tmM; }

  G.__stage = {
    size: function (page, w, h) { var s = S[page]; if (s) { s.win.innerWidth = w; s.win.innerHeight = h; } },
    ready: function (page) { return !!api(page); },
    call: function (page, fn, json) {
      var a = api(page); if (!a || typeof a[fn] !== 'function') return false;
      a[fn].apply(a, json ? JSON.parse(json) : []);
      // (a move may start: every squishy ticks in the next step)
      if (a._C) a._C.forEach(function (c) { if (c.I) c.I.sqHold = false; });
      return true;
    },
    out: function (page) {
      var s = S[page]; if (!s) return '[]';
      var k = '__' + page + 'Out', o = s.win[k];
      if (!o || !o.length) return '[]';
      s.win[k] = [];
      return JSON.stringify(o);
    },
    read: function (page, holds) {
      var a = api(page), out = []; if (!a || !a._C) return out;
      // (2026-11-27: Squish Hop's three squishies took 13 ms of the A15's rig step a frame, two of them only standing;
      // idling, a squishy now ticks every other step, the idle ones taking turns, so a step ticks about half of them)
      // (each squishy its own turn, given as it comes: never held two steps running when another starts or stops moving)
      var now = G.performance.now(), s = S[page];
      s.turn = (s.turn || 0) ^ 1;
      a._C.forEach(function (c) {
        if (!c.el) return;
        var st = c.el.style, m = tm(c.el), I = c.I;
        var ticked = !I || I.sqT === now, held = !!(I && I.sqHold);
        var drawn = ticked && (!I || !I.generic || I.ready) ? 1 : 0;
        var idle = !!(I && c.moves && c.moves.length === 0 && I.cur && I.cur.name === 'idle' && !I.prev && !I.press && !I.down);
        if (c.holdTurn == null) c.holdTurn = (s.turns = (s.turns || 0) + 1) & 1;
        var next = holds !== false && idle && ((s.turn + c.holdTurn) & 1) === 1;
        if (I) I.sqHold = next;
        drawn |= (idle ? 2 : 0) | (held ? 4 : 0) | (next ? 8 : 0);
        var row = [c.id, c.key, c.inner, m[0], m[1], m[2], m[3], m[4], m[5], num(st.opacity, 1), num(st.zIndex, 0), drawn];
        if (c.sh) { var ss = c.sh.style, sm = tm(c.sh); row.push(sm[0], sm[1], sm[2], sm[3], sm[4], sm[5], num(ss.opacity, 1), num(ss.zIndex, 0)); }
        out.push(row);
      });
      return out;
    },
    host: function (page, id) { var a = api(page), c = a && a._C && a._C.get(id); return c ? c.inner : null; },
    clip: function (page) {
      var s = S[page]; if (!s) return null;
      var cp = s.board.style.clipPath; if (!cp) return null;
      var r = /inset\(([^)]*)\)/.exec(cp); if (!r) return null;
      var v = r[1].trim().split(/\s+/), W = s.win.innerWidth;
      // inset(top right bottom left): px, or a % of the width
      var px = function (x) { return /%$/.test(x) ? parseFloat(x) / 100 * W : parseFloat(x); };
      var right = px(v[1] || v[0]), left = px(v[3] || v[1] || v[0]);
      return [left, W - right];
    },
  };
})(typeof globalThis !== 'undefined' ? globalThis : this);
