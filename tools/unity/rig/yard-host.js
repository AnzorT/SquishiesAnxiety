// The yard games' host side, compiled with the rig (tools/unity/rig/jsc.mjs) so the app's own yard games (yard-games.js
// v6, yg-intros.js, yg-*.js, as webgame/build.mjs builds them with webgame/patches.mjs) run in Unity on the browser
// stand-in: Games/Yard/YardJs.cs calls __yard, Games/Yard/View/YardScreen.cs draws what it reads back. A game is opened
// as the app's menu page opens one (main-menu.js playGame: YardGames.mount, the menu's creature picked on the strip,
// app.play), and runs on the one virtual clock (requestAnimationFrame) with the creatures.
//   open(id, key, lite) the game with the creature `key` (when it's one the yard games take); false if there's no such game.
//                      lite (default true): YardGames.camLite, a game's world drawn again every frame while its camera moves
//                      is its lighter one (Hoop Shot's walk to a new spot, yg-hoop.js drawCourt lo)
//   stage()            the stage's layers bottom to top (the <svg>s, the creature layers, the HUD, the cards: elements)
//   ui()               the words and states Unity draws itself, as JSON: the top bar, the hint, the games' own pills and
//                      buttons, the toasts (each with an id of its own), the intro's sheet, the results card
//   pointer(t, x, y)   a finger on the stage (stage units): the game's input layer gets pointerdown / move / up
//   click(el) / press(el)   a card's button (the intro's PLAY and options, the results' buttons, the back orbs) / one of
//                      a game's own buttons (Hopscotch's, Slide & Splash's lane arrows: on pointerdown)
//   sfx()              the synth sounds asked for since the last call (YardGames.SFX names: Unity plays its own clips)
//   closed()           whether the game went back to the hub (its back orb, YARD GAMES): Unity closes it
//   saved()            the bests and plays (localStorage yardgames.v1), to keep on the device
//   locks(json)        (2026-12-13) the games' styles the player doesn't own: { game: { option id: what its tap says,
//                      or null when owned } }, best first. open() then picks the first owned one,
//                      and ui() marks the others locked (Unity greys them and says what to buy instead of picking them)
//   lens(json)         (2026-12-13) a game's run lengths, picked apart from its style: { game: [{ label, len, lock }] },
//                      shortest first (lock: what its tap says, or null when open). open() picks the longest open one
//                      into G._len (Slide & Splash reads it at its reset), ui() gives intro.lens, len(i) picks one
//   YardGames.combo    (2026-12-22, the user: "a separate counter for [the combos] next to the regular counter" that "gives
//                      player extra coins") a game's streak: start(ctx, steps) at its reset, hit(x, y) for each success (at stage
//                      x, y: the coins fly from there), miss() ends the streak. steps: [[3, 2], [6, 4], [10, 8]] = 2 coins at 3
//                      in a row, 4 more at 6, 8 more at 10, then the last step's again every 5. The coins won stay won after a
//                      miss; all together never more than the round's own coins. ui() gives it as o.combo (Unity draws the
//                      counter: YardGameArt.Combo, and pays the coins: YardScreen.ResultCoins). A game that never starts one has none
//   YardGames.count    (2026-12-23, the user: the card's big number was the points, which no game shows) what a round did, out of
//                      the game's own line for the card: count(id, sub) = { n, text: "12 baskets", sub: the rest of the line }, or
//                      null for a game whose number is its coins (Bounce Dunk). yard-games.js's results show it and keep its best
//                      in the save's `counts` (`best` stays the points': the achievements read it). countBest(save, id): that best
//   YardGames.pay      (2026-12-23, the user: "2 coins for each game", the card "very simple to understand") a round's coins, apart from
//                      its points: start(ctx, kinds) at a game's reset, kinds: [[one, many, coins each], ...]; hit(i, x, y) one more of
//                      kind i, with "+2 coins" over (x, y) (left out: no words); set(i, n) its number as it is now (Cornhole's bags can
//                      still move). A plain success pays 2, a special one 4. earned(id): the round's coins (null: a game without kinds,
//                      Slide & Splash: its points x coinK, as before). ui()'s result.lines: the card's lines, [["12 baskets \u00d7 2", 24], ...]
// The saved bests come in before yard-games.js reads them: Unity hands them over as the file 'local/yardgames.v1'.
// Plain ES2017.
(function (G) {
  'use strict';
  try { var s0 = G.__readFile && G.__readFile('local/yardgames.v1'); if (s0) G.localStorage.setItem('yardgames.v1', s0); } catch (e) { /* none yet */ }
  var root = null, app = null, closed = true, sfx = [], hooked = false, tid = 0, LOCKS = {}, cur = null, LENS = {}, lenI = -1, cb = null, pd = null;
  var f0 = function () {};
  function Y() { return G.YardGames; }
  // (2026-11-28) an element found by a single class is kept and given again while it's still under the root and still has
  // that class (the HUD's: the overlay, title, score, time, hint, HUD, toasts are each one element for the game's
  // life). ui() asks for them every frame, and each querySelector walked the whole stage: the game's SVG layers, a few
  // thousand elements, ~7 walks a frame: 60 ms of the A15's main thread a frame (the yard games ran at 6-14 fps).
  // Any other selector, or a class not found (it may come later), is looked for as before.
  // (2026-12-19, round 6: whether a selector is one class, and that class, worked out once a selector: the regex test and
  //  the slice were made for each of ~10 calls a frame)
  var qc = {}, qone = {}, qcls = {}, HOP = Object.prototype.hasOwnProperty;
  function under(e) { for (var p = e; p; p = p.parentNode) if (p === root) return true; return false; }
  function q(sel) {
    if (!root) return null;
    if (!HOP.call(qone, sel)) { qone[sel] = /^\.[\w-]+$/.test(sel); qcls[sel] = sel.slice(1); }
    var one = qone[sel], e = one ? qc[sel] : null;
    if (e && under(e) && e.classList.contains(qcls[sel])) return e;
    e = root.querySelector(sel);
    if (one) qc[sel] = e;
    return e;
  }
  // (2026-12-20) a part of the results card: looked for inside the overlay that holds it. q() walks the whole stage, and on
  // the card's first frame none of its six parts is known yet: 44-73 ms of the A16's main thread through Slide & Splash's pool
  function qo(sel) {
    var e = qc[sel]; if (e && under(e) && e.classList.contains(sel.slice(1))) return e;
    var ov = q('.yg-ov'); e = ov ? ov.querySelector(sel) : null;
    qc[sel] = e; return e;
  }
  // the streak length that pays next after n, and the one before it (the counter's bar fills between them)
  function comboNext(n) { var s = cb.steps, l = s[s.length - 1][0]; for (var i = 0; i < s.length; i++) if (n < s[i][0]) return s[i][0]; return l + 5 * (Math.floor((n - l) / 5) + 1); }
  function comboPrev(n) { var s = cb.steps, l = s[s.length - 1][0], p = 0; if (n >= l) return l + 5 * Math.floor((n - l) / 5); for (var i = 0; i < s.length; i++) if (n >= s[i][0]) p = s[i][0]; return p; }
  function comboPays(n) { var s = cb.steps, l = s[s.length - 1]; for (var i = 0; i < s.length; i++) if (n === s[i][0]) return s[i][1]; return n > l[0] && (n - l[0]) % 5 === 0 ? l[1] : 0; }
  var COMBO = {
    start: function (ctx, steps) { cb = { ctx: ctx, steps: steps, n: 0, best: 0, coins: 0, id: 0, won: 0, x: 0, y: 0 }; },
    hit: function (x, y) {
      if (!cb || !cb.ctx.playing) return 0;
      cb.n++; if (cb.n > cb.best) cb.best = cb.n;
      var c = cb.ctx, own = pd && pd.ctx === c ? paid() : Math.round(c.score * (c.G.coinK || 1)), won = Math.max(0, Math.min(comboPays(cb.n), own - cb.coins));
      if (won > 0) { cb.coins += won; cb.won = won; cb.id++; cb.x = x; cb.y = y; }
      return won;
    },
    miss: function () { if (cb) cb.n = 0; },
  };
  function paid() { var s = 0; for (var i = 0; i < pd.kinds.length; i++) s += pd.n[i] * pd.kinds[i][2]; return s; }
  var PAY = {
    start: function (ctx, kinds) { pd = { ctx: ctx, kinds: kinds, n: kinds.map(function () { return 0; }) }; },
    hit: function (i, x, y) { if (!pd || !pd.ctx.playing) return; pd.n[i]++; if (x != null) pd.ctx.toast('+' + pd.kinds[i][2] + ' coins', x, y, '#ffd84a'); },
    set: function (i, n) { if (!pd || pd.n[i] === n) return false; pd.n[i] = n; return true; },
  };
  function earned(id) { return pd && pd.ctx.G.id === id ? paid() : null; }
  function lines(id, coins) {
    if (!pd || pd.ctx.G.id !== id) return [[id === 'slide' ? 'Big splash' : 'Coins', coins]];
    var o = [];
    for (var i = 0; i < pd.kinds.length; i++) { var n = pd.n[i], k = pd.kinds[i]; if (n > 0) o.push([n + ' ' + (n === 1 ? k[0] : k[1]) + ' \u00d7 ' + k[2], n * k[2]]); }
    if (!o.length) o.push(['0 ' + pd.kinds[0][1] + ' \u00d7 ' + pd.kinds[0][2], 0]);
    return o;
  }
  // each game's line for the card (its finish's sub) and the count in it: [what to find, one, many]; Ping-Pong's is its best rally,
  // with the match's points as the number shown
  var COUNTS = {
    hoop: [/(\d+) baskets?/, ' basket', ' baskets'], climb: [/(\d+) hoops?/, ' hoop', ' hoops'], soccer: [/(\d+) goals?/, ' goal', ' goals'],
    hop: [/(\d+) laps?/, ' lap', ' laps'], tramp: [/(\d+) bounces?/, ' bounce', ' bounces'], corn: [/(\d+) in the hole/, ' in the hole', ' in the hole'],
    slide: [/Hit the pool at (\d+) km\/h/, ' km/h', ' km/h'], pong: [/best rally (\d+)/, '', ''],
  };
  function count(id, sub) {
    var c = HOP.call(COUNTS, id) ? COUNTS[id] : null, m = c && c[0].exec(sub || ''); if (!m) return null;
    var n = +m[1], rest = sub.replace(m[0], '').replace(/^ · /, '').replace(/ ·  · /, ' · ').replace(/ · $/, '').trim(), text = n + (n === 1 ? c[1] : c[2]);
    if (id === 'pong') { var p = /You (\d+) – (\d+)/.exec(sub); text = p ? p[1] + ' – ' + p[2] : ''; rest = 'Longest rally ' + n; }
    if (id === 'slide') rest = rest.replace(/^top /, 'Top speed ');
    // (what the card's lines count isn't said twice: 2026-12-23)
    if (id === 'tramp') rest = rest.replace(/ · \d+ twirls$/, '');
    if (id === 'corn' || id === 'hop') rest = '';
    return { n: n, text: text, sub: rest };
  }
  // (Hoop Climb's old best was its coins, 2 a hoop: so its hoops are known)
  function countBest(save, id) { var n = save.counts && save.counts[id]; return n || (id === 'climb' && save.best && save.best.climb ? Math.floor(save.best.climb / 2) : 0); }
  function ev(type, x, y) { return { type: type, clientX: x || 0, clientY: y || 0, pointerId: 1, button: 0, preventDefault: f0, stopPropagation: f0 }; }
  function txt(el) { return el ? el.textContent : ''; }
  // Slide & Splash's lane pad (yg-slide.js: a .ygs-pad on the stage, its two .ygs-btn arrows, 2026-12-07), looked for among
  // the stage's own children (a dozen) and never with q(): a class the other games don't have would walk their whole
  // stage every frame
  function padBtns() {
    var st = q('.yg-stage'), k = st ? st.childNodes : [], o = [];
    for (var i = 0; i < k.length; i++) if (cls(k[i], 'ygs-pad')) {
      if (k[i].style.display === 'none') return o;
      for (var j = 0; j < k[i].childNodes.length; j++) if (cls(k[i].childNodes[j], 'ygs-btn')) o.push(k[i].childNodes[j]);
      return o;
    }
    return o;
  }
  function cls(el, c) { return !!(el && el.classList && el.classList.contains(c)); }
  // the synth sounds as names (the stand-in has no AudioContext: the page's would be silent)
  function hook() {
    var y = Y(); if (!y || hooked) return; hooked = true;
    y.combo = COMBO; y.count = count; y.countBest = countBest; y.pay = PAY; y.earned = earned;
    Object.keys(y.SFX).forEach(function (k) { y.SFX[k] = function () { sfx.push(k); }; });
    // (2026-12-19) the page's own hub (its picker and cards) is never on screen here, but it was drawn at each game's
    // opening and closing with the player's live creature on it, and the next opening's mount forgot that one, still
    // ticking: one more unseen rig for every game opened, in every screen after. The hub's creature is a stand-in
    var mkC = y.creature;
    y.creature = function (layer, key, o) {
      if (layer && layer.classList && layer.classList.contains('yg-me-st')) return { key: key, host: { style: { cssText: '' } }, play: function () { return this; }, destroy: function () {} };
      var c = mkC.call(y, layer, key, o);
      if (c && c.host && c.I) c.host.__sqI = c.I;   // (YardScreen's HostRig asks its sqT: did it tick since it was last read)
      return c;
    };
  }
  // a style length in % of the stage (the creatures' boxes, the toasts' places)
  function pc(v) { var n = parseFloat(v); return isNaN(n) ? 0 : n; }

  G.__yard = {
    open: function (id, key, lite) {
      hook();
      var y = Y(); if (!y || !y.mount) return false;
      y.camLite = lite !== false;
      var g = y.GAMES.filter(function (x) { return x.id === id; })[0]; if (!g) return false;
      // (2026-12-13, the user: "the best slide you own is picked by default") the style: the first option the player owns,
      // in the locks' order (Unity lists them best first), each time the game opens
      cur = g; var lk = LOCKS[id];
      if (g.options && lk) {
        var own = Object.keys(lk).filter(function (k) { return !lk[k] && g.options.some(function (o) { return o.id === k; }); });
        if (own.length) g._opt = own[0];
      }
      // (2026-12-13, the user: "in the game we will have an option to choose how long we want the sled run to be") the
      // run's length: the longest one open, each time the game opens
      var ln = LENS[id]; lenI = -1; g._len = null;
      if (ln) { for (var j = ln.length - 1; j >= 0; j--) if (!ln[j].lock) { lenI = j; g._len = ln[j].len; break; } }
      if (!root) { root = document.createElement('div'); root.className = 'sq-yard-host'; document.body.appendChild(root); }
      sfx = []; cb = null; pd = null;
      app = y.mount(root);
      // the player: the menu's creature, picked on the hub's strip as main-menu.js does (when it's one the yard takes)
      var SQ = G.SquishSquad, c = SQ && SQ.ROSTER ? SQ.ROSTER.filter(function (x) { return x && x.key === key; })[0] : null;
      if (c) { var picks = root.querySelectorAll('.yg-pick'); for (var i = 0; i < picks.length; i++) if (picks[i].title === c.name) { picks[i].dispatchEvent(ev('click')); break; } }
      var hub0 = app.hub; app.hub = function () { hub0(); closed = true; };
      closed = false;
      app.play(g);
      return true;
    },
    close: function () { if (app && !closed) { try { app.hub(); } catch (e) { /* as the page */ } } closed = true; },
    closed: function () { return closed; },
    stage: function () { var st = q('.yg-stage'); return st ? st.childNodes : []; },
    // a creature's host: its box (% of the stage), its turn about (ox, oy) % of its box, its depth, hidden
    box: function (h) {
      var s = h.style, m = /rotate\(([-\d.e]+)deg\)/.exec(s.transform || ''), o = (s.transformOrigin || '50% 93%').split(' ');
      return [pc(s.left), pc(s.top), pc(s.width), pc(s.height), m ? +m[1] : 0, pc(o[0]), pc(o[1]), +s.zIndex || 0, s.visibility === 'hidden' ? 1 : 0, s.display === 'none' ? 1 : 0];
    },
    // a stage layer's own CSS transform and opacity (Hoop Shot v4's walk slid and faded two courts; since v5 a layer whose
    // whole picture changes every frame has the class yg-cam instead): [translateX %, translateY %, scale, origin x %,
    // origin y %, opacity], or 0 when it has none
    layer: function (el) {
      var s = el.style, t = s.transform || '', op = s.opacity, no = op === '' || op == null;
      if (!t && no) return 0;
      var tx = /translateX\(([-\d.e]+)%\)/.exec(t), ty = /translateY\(([-\d.e]+)%\)/.exec(t), sc = /scale\(([-\d.e]+)\)/.exec(t), o = (s.transformOrigin || '50% 50%').split(' ');
      return [tx ? +tx[1] : 0, ty ? +ty[1] : 0, sc ? +sc[1] : 1, pc(o[0]), pc(o[1] || '50%'), no ? 1 : +op];
    },
    ui: function () {
      var y = Y(), o = { W: y.W, H: y.H };
      var ov = q('.yg-ov'), oc = ov ? ov.className : '';
      // (the cards' parts are looked for inside the overlay / the sheet / the result card that hold them, not over the
      // whole stage: the same elements, without walking the game's SVG layers each frame)
      o.phase = oc.indexOf('yg-show') >= 0 ? (oc.indexOf('yg-intro') >= 0 ? 'intro' : ov.querySelector('.yg-res') ? 'result' : 'card') : 'play';
      var tm = q('.yg-time');
      var scE = q('.yg-score'); o.ttl = txt(q('.yg-ttl')); o.score = scE && scE.style.display === 'none' ? '' : txt(scE); o.time = tm && tm.style.display !== 'none' ? txt(tm) : ''; o.hurry = cls(tm, 'yg-hurry');
      o.hint = txt(q('.yg-hint'));
      // 3 hearts (ctx.hearts: -1 none) and the time pill's icon (ctx.timer(text, icon): a counter's)
      var hh = q('.yg-hud'), ha = hh ? hh.getAttribute('data-hearts') : null; o.hearts = ha == null || ha === '' ? -1 : +ha; o.icon = tm ? tm.getAttribute('data-icon') || '' : '';
      if (cb) o.combo = { n: cb.n, best: cb.best, coins: cb.coins, id: cb.id, won: cb.won, x: cb.x, y: cb.y, from: comboPrev(cb.n), to: comboNext(cb.n) };
      // the games' own: pills (Penalty Kick's marks, Cornhole's wind, Ping-Pong's score) and buttons (Hopscotch)
      o.extra = [];
      var hud = q('.yg-hud');
      if (hud) for (var i = 0; i < hud.childNodes.length; i++) {
        var e = hud.childNodes[i]; if (!e.classList || cls(e, 'yg-top') || cls(e, 'yg-hint')) continue;
        if (cls(e, 'yg-pill')) {
          var spans = [], kids = e.childNodes;
          for (var j = 0; j < kids.length; j++) if (kids[j].nodeType === 1) spans.push([kids[j].textContent, kids[j].style.color || '']);
          o.extra.push({ kind: 'pill', css: e.style.cssText, text: e.textContent, spans: spans });
        } else {
          var bs = [], btns = e.querySelectorAll('button');
          for (var b = 0; b < btns.length; b++) { var ic = btns[b].querySelector('svg'), bl = btns[b].childNodes[btns[b].childNodes.length - 1]; bs.push({ label: bl ? bl.textContent : '', color: btns[b].style.color, css: btns[b].style.cssText, icon: ic ? ic.outerHTML : '' }); }
          o.extra.push({ kind: 'buttons', css: e.style.cssText, buttons: bs });
        }
      }
      // Slide & Splash's lane arrows while you ride: which edge each is on, its arrow (Unity draws them: YardGameArt)
      o.pad = [];
      var pb = padBtns();
      for (var pk = 0; pk < pb.length; pk++) { var pi = pb[pk].querySelector('svg'); o.pad.push({ right: /(^|;)\s*right\s*:/.test(pb[pk].style.cssText) ? 1 : 0, icon: pi ? pi.outerHTML : '' }); }
      // the toasts, each with an id (Unity runs its animation from when it first sees it)
      o.toasts = [];
      var tl = q('.yg-toasts');
      if (tl) for (var t = 0; t < tl.childNodes.length; t++) {
        var te = tl.childNodes[t]; if (!te.__tid) te.__tid = ++tid;
        o.toasts.push({ id: te.__tid, text: te.textContent, x: pc(te.style.left), y: pc(te.style.top), col: te.style.color || '#ffffff', big: cls(te, 'yg-big') });
      }
      if (o.phase === 'intro') {
        var sh = q('.yg-isheet'), how = [], li = sh ? sh.querySelectorAll('.yg-how li') : [], opts = [], ob = sh ? sh.querySelectorAll('.yg-opt') : [];
        for (var k = 0; k < li.length; k++) how.push(li[k].textContent);
        var lk2 = cur && LOCKS[cur.id], og = cur && cur.options ? cur.options : [];
        for (var p = 0; p < ob.length; p++) opts.push({ label: ob[p].textContent, on: cls(ob[p], 'on'), lock: (lk2 && og[p] && lk2[og[p].id]) || '' });
        var lens = [], ln2 = cur && LENS[cur.id];
        if (ln2) for (var m = 0; m < ln2.length; m++) lens.push({ label: ln2[m].label, on: m === lenI, lock: ln2[m].lock || '' });
        o.intro = { how: how, opts: opts, lens: lens, best: txt(sh ? sh.querySelector('.yg-best') : null), color: ov.style.getPropertyValue ? ov.style.getPropertyValue('--gc') : '' };
      } else if (o.phase === 'result') {
        var rc = qo('.yg-res'), st = rc ? (rc.querySelector('.yg-stars') ? rc.querySelectorAll('.yg-star.on').length : -1) : 0,   // (-1: no stars row: the coin games, Bounce Dunk and Hoop Climb)
            bt = rc ? rc.querySelectorAll('.yg-btn') : [], labels = [];
        for (var r = 0; r < bt.length; r++) labels.push(bt[r].textContent);
        // (the title: its text, before or after the app's lettering took it over)
        var te2 = qo('.yg-res-t'), svgT = te2 && te2.querySelector('svg');
        o.result = { title: svgT ? svgT.getAttribute('aria-label') : txt(te2), stars: st, score: txt(qo('.yg-res-score')), sub: txt(qo('.yg-res-sub')), coins: txt(qo('.yg-res-coins')), buttons: labels };
        o.result.lines = lines(cur ? cur.id : '', +(/\d+/.exec(o.result.coins) || [0])[0]);
        // (Bounce Dunk's number is its coins, which the lines count: its hoops are the big number, its best said to be coins)
        if (cur && cur.id === 'dunk') { var hp = /(\d+) hoops?/.exec(o.result.sub); if (hp) { o.result.score = hp[0]; o.result.sub = /New best/.test(o.result.sub) ? 'New best!' : o.result.sub.replace(/^.*Best (\d+)$/, 'Best $1 coins'); } }
      }
      return JSON.stringify(o);
    },
    // the elements Unity's buttons stand for, by what they are
    el: function (what, i) {
      if (what === 'play') { var sh = q('.yg-isheet'); return sh ? sh.querySelector('.yg-go') : null; }
      if (what === 'iback') return q('.yg-iback');
      if (what === 'back') return q('.yg-back');
      if (what === 'opt') { var s2 = q('.yg-isheet'); return (s2 ? s2.querySelectorAll('.yg-opt') : [])[i] || null; }
      if (what === 'res') { var r2 = qo('.yg-res'); return (r2 ? r2.querySelectorAll('.yg-btn') : [])[i] || null; }
      if (what === 'btn') { var hud = q('.yg-hud'), all = hud ? hud.querySelectorAll('button') : []; return all[i] || null; }
      if (what === 'pad') return padBtns()[i] || null;
      if (what === 'art') return q('.yg-iart');
      return null;
    },
    click: function (el) { if (el) el.dispatchEvent(ev('click')); },
    press: function (el) { if (el) el.dispatchEvent(ev('pointerdown')); },
    pointer: function (type, x, y) {
      var inp = q('.yg-input'); if (!inp) return;
      inp.__rect = { left: 0, top: 0, width: Y().W, height: Y().H };
      inp.dispatchEvent(ev(type, x, y));
    },
    sfx: function () { var s = sfx; sfx = []; return s; },
    saved: function () { try { return G.localStorage.getItem('yardgames.v1'); } catch (e) { return null; } },
    locks: function (json) { try { LOCKS = JSON.parse(json) || {}; } catch (e) { LOCKS = {}; } },
    lens: function (json) { try { LENS = JSON.parse(json) || {}; } catch (e) { LENS = {}; } },
    len: function (i) { var ln = cur && LENS[cur.id]; if (!ln || !ln[i] || ln[i].lock) return false; lenI = i; cur._len = ln[i].len; return true; },
  };
  // the app's page has window.SquishApp (the patched yard-games.js reads it: the results' YARD GAMES button); its other
  // hooks (yardPopup) restyle the page's own cards, which Unity draws itself. (rig-look.js read it at its load, before
  // this: the rigs keep their own looks.)
  G.SquishApp = G.SquishApp || {};
})(typeof globalThis !== 'undefined' ? globalThis : this);
