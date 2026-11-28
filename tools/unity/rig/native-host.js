// The native host's helpers, compiled with the rig (tools/unity/rig/jsc.mjs; Creatures/Js/RigHost.cs calls them):
// what Creatures/ResultRig.cs used to hand the JS engine as text (its walk step, its bursts), and live-host.js's ext /
// events without the JSON in between. Plain ES2017.
(function (G) {
  'use strict';
  var ctl = {}, ext = {}, walk = {}, park = {}, els = {};
  var EIO = function (t) { return t < 0.5 ? 2 * t * t : 1 - Math.pow(-2 * t + 2, 2) / 2; };
  // each creature's controller (RiveRig.mount's: the last one it made), by its live-host id
  var mount = G.__live.mount;
  G.__live.mount = function (key) {
    var id = mount(key), b = G.document.body.childNodes;
    ctl[id] = G.RiveRig && G.RiveRig._last; els[id] = b[b.length - 1];
    return id;
  };
  function hostEl(id) { return els[id] || null; }
  var unmount = G.__live.unmount;
  G.__live.unmount = function (id) { delete ctl[id]; delete ext[id]; delete walk[id]; delete park[id]; delete els[id]; delete mv[id]; return unmount(id); };
  function I(id) { var c = ctl[id]; return c && c._I; }
  G.__native = {
    ctl: function (id) { return ctl[id] || null; },
    host: function (id) { return els[id] || null; },
    // the house walk's / the result card's channels on the rig this frame (live-host.js ext, from an object)
    ext: function (id, o) {
      var c = ctl[id]; if (!c) return;
      var h = ext[id];
      if (!h) { h = ext[id] = {}; if (c.ext) c.ext(h); }
      for (var k in h) h[k] = 0;
      for (var k2 in o) h[k2] = o[k2];
    },
    events: function (id) { return JSON.parse(G.__live.events(id)); },
    // tools/rig/walk.html step(): the Squad House's walk (HouseWalk.step) on the rig's ext, `w` its weight
    walkStep: function (id, key, w, dt, spin) {
      var i = I(id); if (!i) return;
      var s = walk[id] || (walk[id] = { E: {}, ws: {} });
      if (i.ext !== s.E) i.ext = s.E;
      for (var k in s.E) s.E[k] = 0;
      if (w > 0 && G.HouseWalk) try { G.HouseWalk.step(key, s.ws, s.E, w, dt, 1, spin); } catch (e) { /* as the page */ }
    },
    // tools/rig/result.html burst(): RiveRig.emit at the rig's own spot (`at`: eyeL...) or at x, y
    emit: function (id, kind, at, x, y, n) {
      var i = I(id); if (!i || !G.RiveRig.emit) return;
      var p = at ? ((i.W && i.W[at]) || [50, 50]) : [x, y];
      G.RiveRig.emit(i, kind, p, n > 0 ? n : 0);
    },
    // webgame/app/menu.js enterPark / leavePark, the creature's part (as record.mjs recorded it): it turns (spinOff),
    // walks with the Squad House's gait (HouseWalk), turns back, then 'happy'; parkStep(id, ms since the start)
    parkStart: function (id, key, enter) {
      var i = I(id), c = ctl[id]; if (!i) return;
      var HW = G.HouseWalk, E = {}, ws = {}, prev = i.ext, ph = 0;
      var turn = enter ? 380 : 340, walkMs = enter ? 2300 : 2100, dir = enter ? -90 : 90;
      park[id] = function (now) {
        if (ph === 0) { c.play('idle'); ph = 1; }
        if (now < turn) { i.spinOff = dir * EIO(now / turn); return; }
        if (now < turn + walkMs) {
          if (i.ext !== E) i.ext = E;
          var tt = (now - turn) / walkMs, w = Math.min(1, tt / 0.08, (1 - tt) / 0.1);
          for (var k in E) E[k] = 0;
          try { HW.step(key, ws, E, Math.max(0, w), 0.016, 1, dir); } catch (e) { /* as the page */ }
          i.spinOff = dir;
          return;
        }
        if (i.ext === E) { for (var k2 in E) E[k2] = 0; i.ext = prev; }
        if (now < 2 * turn + walkMs) { i.spinOff = dir * (1 - EIO((now - turn - walkMs) / turn)); return; }
        if (ph === 1) { i.spinOff = 0; c.play('happy'); ph = 2; delete park[id]; }
      };
    },
    parkStep: function (id, ms) { if (park[id]) park[id](ms); },
    // a pointer on the creature (x, y in its 0-100 box), as the page's touch reaches the rig's own handlers
    pointer: function (id, type, x, y) {
      var el = hostEl(id); if (!el) return;
      el.__rect = { left: 0, top: 0, width: 100, height: 100 };
      var w = el.firstChild; if (!w) return;
      w.dispatchEvent({ type: type, clientX: x, clientY: y, pointerId: 1, preventDefault: function () {}, stopPropagation: function () {} });
    },
    // intro.js's squish: the squeeze starts at once (the rig's own starts after a 170 ms hold)
    press: function (id) { var i = I(id); if (i) { i.press = true; i.pressT = G.performance.now(); } },
    // the scene's light on the rig (ctl.light), from JSON (null: its own)
    light: function (id, json) { var c = ctl[id]; if (c && c.light) c.light(json ? JSON.parse(json) : null); },
    // tools/chest/host.html rigReady: its body's box at rest (idle, t 0), [x, y, w, h], once it's drawn (null before);
    // the landing's dust and sparkles defined once (host.html adds them to RiveRig.PRE)
    restBox: function (id) {
      var c = ctl[id], i = I(id), el = els[id]; if (!c || !el) return null;
      if (i.generic && !i.ready) return null;
      if (!G.__heroPre) { G.__heroPre = 1; Object.assign(G.RiveRig.PRE, {
        unDust: { n: 8, sp: 26, vy: -5, g: 10, life: 650, r: [1.4, 2.6], col: ['#ffffff', '#fff6e6', '#f6e2c4'], kind: 'dot' },
        unSpark: { n: 8, sp: 34, vy: -14, g: 0, life: 800, r: [2.2, 3.8], col: ['#fff3a0', '#ffffff', '#ffd23a', '#ffd1f5'], kind: 'star' },
      }); }
      c._pose('idle', 0);
      var svg = el.querySelector('svg'), b = null;
      try { b = svg && svg.getBBox(); } catch (e) { /* not drawn yet */ }
      if (!b || !(b.width > 1)) return null;
      return [b.x, b.y, b.width, b.height];
    },
    // the rig's state machine and a few of its switches
    state: function (id) { var i = I(id); return i && i.cur ? i.cur.name : null; },
    spinOff: function (id, deg) { var i = I(id); if (i) i.spinOff = deg; },
    // the border looks (below): `n` everyone's, `over` JSON { key: n } for single creatures, `keys` JSON [the creatures
    // that have look pictures] (null: every creature)
    looks: function (n, over, keys) {
      LOOK.n = n == null ? 4 : Math.max(0, Math.min(4, n | 0));
      LOOK.over = over ? JSON.parse(over) || {} : {};
      LOOK.keys = keys ? JSON.parse(keys) : null;
      auto = auto.filter(alive);
      auto.forEach(function (r) { r.I.lookM = lookOf(r.key); });
      // (setLook re-applies every rig's look: its line and shading redrawn on the next frame)
      if (G.RiveRig && G.RiveRig.setLook) G.RiveRig.setLook(LOOK.n);
    },
    lookOf: function (key) { return lookOf(key); },
    // one creature in a look of its own whatever config/roster says (the yard games' posters: 3, as develop's
    // yg-intros.js mounts them); its scene light kept
    look: function (id, n) {
      var c = ctl[id], i = c && c._I; if (!i) return;
      auto = auto.filter(function (r) { return r.I !== i; });
      i.lookM = Math.max(0, Math.min(4, n | 0));
      if (c.light) c.light(i.sceneL || null);
    },
    // the Characters page's MOVES (Menu/CharactersMoves.cs): the moves list and the player, below
    moves: function (key) { return movesOf(key); },
    playMove: function (id, key, k) { playMove(id, key, k); },
    moveNow: function (id) { var m = mv[id], i = I(id); if (!m || !i) return 'idle'; return m.walk ? m.act : (i.cur && i.cur.name) || 'idle'; },
  };

  // ---- the moves list (2026-11-27, the user: an option on the Characters screen to play the animations of the zip
  // "ASMR Creature Squash Game-project-1-of-2", All Creatures Animations.dc.html) ----
  // That page's own lists, as it builds them: RiveRig.GROUPS (only the moves this creature has, by its own names from
  // RiveRig.DESC), then the Squad House's moves this creature has (RiveRig.HS), its walks and runs on the spot and its
  // standing fidgets. Here also without the moves config/roster switches off (SquishConfig.allowed: the rig would play
  // another one instead). As text, one line each: 'G<tab><group name>', then its moves 'M<tab><move><tab><its name>'.
  var HG = [
    ['House · Sitting', [['sitdown', 'Sit down'], ['sit', 'Sit'], ['standup', 'Stand up'], ['sitdown_lounge', 'Sit down to lounge'], ['lounge', 'Lounge'], ['sitdown_watch', 'Sit down for TV'], ['watch', 'Watch TV'], ['snuggleL', 'Snuggle (left seat)'], ['snuggleR', 'Snuggle (right seat)'], ['poufin', 'Pouf: hop on'], ['pouf', 'Pouf: bounce'], ['poufout', 'Pouf: hop off']]],
    ['House · Bedtime', [['bedin', 'Bed: climb in'], ['bed', 'Bed: sleep'], ['bedwake', 'Bed: wake up'], ['bedout', 'Bed: climb out'], ['liein', 'Lie down'], ['lie', 'Lie and sleep'], ['liewake', 'Lie: wake up'], ['lieout', 'Lie: get up'], ['beanin', 'Beanbag: sink in'], ['bean', 'Beanbag nap'], ['beanwake', 'Beanbag: wake up'], ['beanout', 'Beanbag: get out']]],
    ['House · Bathroom & water', [['tubin', 'Tub: climb in'], ['tub', 'Bathe'], ['tubout', 'Tub: climb out'], ['showerin', 'Shower: step in'], ['shower', 'Shower'], ['showerout', 'Shower: step out'], ['shake', 'Shake dry'], ['sinkwash', 'Wash at sink'], ['brush', 'Brush teeth'], ['swimin', 'Swim: wade in'], ['swim', 'Swim'], ['swimout', 'Swim: climb out'], ['splashin', 'Kiddie pool: in'], ['splash', 'Pool splash'], ['splashout', 'Kiddie pool: out'], ['surf', 'Surf'], ['fishing', 'Fish'], ['sunin', 'Sunbathe: lie down'], ['sun', 'Sunbathe'], ['sunout', 'Sunbathe: get up'], ['shellpick', 'Pick up shell']]],
    ['House · Kitchen', [['fridge', 'Fridge rummage'], ['cookin', 'Cook: step up'], ['cook', 'Cook'], ['bowl', 'Eat from bowl'], ['dinein', 'Table: sit down'], ['dine', 'Eat at table'], ['dineout', 'Table: get up'], ['dishes', 'Wash dishes'], ['toastwait', 'Toaster: wait'], ['toast', 'Toaster: catch toast'], ['grill', 'Grill'], ['roastin', 'Bonfire: sit down'], ['roast', 'Roast marshmallow'], ['roastout', 'Bonfire: get up']]],
    ['House · Play', [['swingin', 'Swing: get on'], ['swing', 'Swing'], ['swingout', 'Swing: hop off'], ['ridein', 'Rocking horse: get on'], ['ride', 'Rocking horse'], ['rideout', 'Rocking horse: get off'], ['slide', 'Slide'], ['bouncein', 'Trampoline: climb on'], ['bounce', 'Trampoline'], ['bounceout', 'Trampoline: get off'], ['digin', 'Sand: sit down'], ['dig', 'Dig / build sand'], ['digout', 'Sand: get up'], ['blocksin', 'Blocks: sit down'], ['blocks', 'Stack blocks'], ['blocksout', 'Blocks: get up'], ['water', 'Water plants'], ['kick', 'Kick ball']]],
    ['House · Games', [['g_goal', 'Soccer goal'], ['g_keep', 'Goalkeeper'], ['g_hoop', 'Basketball hoop'], ['g_golf', 'Putting green'], ['g_dome', 'Climbing dome'], ['g_agility', 'Agility course'], ['g_bocce', 'Bocce / ping-pong'], ['g_pong', 'Pong'], ['g_tether', 'Tetherball'], ['g_villa', 'Pet villa'], ['g_cornhole', 'Cornhole'], ['g_hop', 'Hopscotch'], ['g_shoe', 'Horseshoes'], ['g_tunnel', 'Tunnel'], ['g_frisbee', 'Frisbee'], ['g_cheer', 'Cheering spectator'], ['pinball', 'Pinball'], ['dancecab', 'Dance cabinet'], ['hockey', 'Air hockey'], ['billiards', 'Billiards']]],
    ['House · Stage & club', [['perform', 'Stage: sing'], ['dj', 'DJ booth']]],
    ['House · Walk & run', [['~w90', 'Walk (side)'], ['~w0', 'Walk (toward you)'], ['~w180', 'Walk (away)'], ['~w45', 'Walk (three-quarter)'], ['~r90', 'Run (side)'], ['~r0', 'Run (toward you)']]],
  ];
  var HNEXT = { sitdown: 'sit', sitdown_lounge: 'lounge', sitdown_watch: 'watch', poufin: 'pouf', bedin: 'bed', bedwake: 'bedout', liein: 'lie', liewake: 'lieout', beanin: 'bean', beanwake: 'beanout', tubin: 'tub', showerin: 'shower', swimin: 'swim', splashin: 'splash', sunin: 'sun', cookin: 'cook', dinein: 'dine', toastwait: 'toast', roastin: 'roast', swingin: 'swing', ridein: 'ride', bouncein: 'bounce', digin: 'dig', blocksin: 'blocks' };
  var movesMemo = {};
  function movesOf(key) {
    if (movesMemo[key]) return movesMemo[key];
    var RS = G.RiveRig; if (!RS || !RS.GROUPS || !RS.STATES) return '';
    var ck = (G.SQ_ALIAS || {})[key] || key, HS = RS.HS || {}, DK = (RS.DESC && RS.DESC[ck]) || {}, C = G.SquishConfig;
    var on = function (k) { return !C || !C.allowed || C.allowed(key, k); };
    var has = function (k) { return !!(RS.STATES[k + '@' + ck] || (RS.STATES[k] && k !== 'idle_quirk')) && on(k); };
    var out = [], gi, j;
    for (gi = 0; gi < RS.GROUPS.length; gi++) {
      var g = RS.GROUPS[gi], it = [];
      if (g.only && g.only.indexOf(ck) < 0) continue;
      for (j = 0; j < g.items.length; j++) {
        var x = g.items[j]; if (!has(x[0])) continue;
        it.push([x[0], DK[x[0]] ? DK[x[0]][0] : x[1]]);
      }
      if (it.length) out.push([g.name, it]);
    }
    for (gi = 0; gi < HG.length; gi++) {
      var h = HG[gi], hi = [];
      for (j = 0; j < h[1].length; j++) {
        var y = h[1][j], k = y[0];
        if (k.charAt(0) !== '~' && !((HS[k + '@' + ck] || HS[k]) && on(k))) continue;
        hi.push([k, y[1]]);
      }
      if (hi.length) out.push([h[0], hi]);
    }
    var fk = ((RS.FIDK && RS.FIDK[ck]) || []).filter(function (n) { return /^hf/.test(n); });
    if (fk.length) out.push(['House · Stand-idle fidgets', fk.map(function (n, i) { return [n, 'Fidget ' + (i + 1)]; })]);
    var txt = [], clean = function (t) { return String(t).replace(/[\t\n]/g, ' '); };
    for (gi = 0; gi < out.length; gi++) {
      txt.push('G\t' + clean(out[gi][0]));
      for (j = 0; j < out[gi][1].length; j++) txt.push('M\t' + out[gi][1][j][0] + '\t' + clean(out[gi][1][j][1]));
    }
    return (movesMemo[key] = txt.join('\n'));
  }

  // ---- the player: a move played, as that page plays it ----
  // A House move that leads into another (HNEXT: sit down -> sit) goes on into it when it's back to idle; a walk or a
  // run is the Squad House's gait (HouseWalk.step) on the spot, added to the rig's ext channels each frame, the way it
  // faces in ext.spin. Both run on the realm's own animation frame (one loop per creature, only while it walks or a
  // chain waits), so Unity calls nothing each frame.
  var mv = {};
  function playMove(id, key, k) {
    var c = ctl[id], i = I(id); if (!c || !i || !k) return;
    var m = mv[id] || (mv[id] = { E: {}, act: 'idle', last: null, walk: null, loop: false, key: key });
    if (m.walk) { for (var q in m.E) m.E[q] = 0; if (i.ext === m.E) i.ext = m.prev; m.walk = null; }
    if (k.charAt(0) === '~') {
      c.play('idle');
      m.prev = i.ext; m.E = {}; i.ext = m.E;
      m.walk = { st: {}, w: 0, run: k.charAt(1) === 'r', spin: +k.slice(2), t: G.performance.now() };
      m.act = k; m.last = null;
    } else { m.last = k; m.act = k; m.seen = false; c.play(k); }
    loop(id);
  }
  function loop(id) {
    var m = mv[id]; if (!m || m.loop) return;
    if (!m.walk && !HNEXT[m.last]) return;
    m.loop = true;
    var tick = function () {
      var c = ctl[id], i = I(id);
      if (mv[id] !== m) return;
      if (!c || !i) { delete mv[id]; return; }
      var W = m.walk;
      if (W) {
        var now = G.performance.now(), dt = Math.min(0.05, (now - W.t) / 1000); W.t = now;
        var E = m.E; for (var q in E) E[q] = 0;
        W.w = Math.min(1, W.w + dt * 4); W.st.run = W.run ? 1 : 0;
        if (G.HouseWalk) try { G.HouseWalk.step(m.key, W.st, E, W.w, dt, 1, W.spin); } catch (e) { /* no gait for this one */ }
        E.spin = W.spin;
      } else if (HNEXT[m.last] && i.cur) {
        // (once the move has started and come back to idle: the page's onState 'idle' after it)
        if (i.cur.name !== 'idle') m.seen = true;
        else if (m.seen) { var nx = HNEXT[m.last]; m.last = nx; m.act = nx; m.seen = false; c.play(nx); }
      }
      if (!m.walk && !HNEXT[m.last]) { m.loop = false; return; }
      G.requestAnimationFrame(tick);
    };
    G.requestAnimationFrame(tick);
  }

  // ---- the creatures' border looks (2026-11-26, the user: "i want all of them to have the number 3") ----
  // Firestore config/roster's `look` (everyone) and `looks` ({ creature id or key: n }), as src/squad/looks.js reads
  // them; Unity: Creatures/CreatureLooks.cs hands them over (__native.looks). The rig draws the look itself (rive-rig.js
  // applyLook, MODES: 1 shading only, 2 thin ink line, 3 bold ink line, 4 bold line in each part's own darker colour;
  // 0 off), its line round each part as the look pictures have it. Every creature mounted gets its look; a mount that
  // brings its own (the yard games' posters: look 3) keeps it; a creature without look pictures gets none (as the app's
  // rigLookOf). The app's own outline (webgame/app/rig-look.js, an outer edge as an SVG filter) isn't used here: it
  // waits for the app's page (window.SquishApp), which the realm doesn't have.
  var LOOK = { n: 4, over: {}, keys: null }, auto = [];
  function lookOf(key) {
    if (LOOK.keys && LOOK.keys.indexOf(key) < 0) return 0;
    return LOOK.over[key] != null ? Math.max(0, Math.min(4, LOOK.over[key] | 0)) : LOOK.n;
  }
  function alive(r) { var s = r.I.shadow; return !s || s.isConnected; }
  var R = G.RiveRig;
  if (R && typeof R.mount === 'function' && !R.__unityLook) {
    var rmount = R.mount;
    R.mount = function (host, key, o) {
      var own = !!(o && o.look != null), oo = o;
      if (!own) { oo = {}; if (o) for (var k in o) oo[k] = o[k]; oo.look = lookOf(key); }
      var c = rmount.call(this, host, key, oo);
      if (!own && c && c._I) { auto = auto.filter(alive); auto.push({ I: c._I, key: key }); }
      return c;
    };
    R.__unityLook = true;
    if (R.setLook) R.setLook(LOOK.n);
  }
})(typeof globalThis !== 'undefined' ? globalThis : this);
