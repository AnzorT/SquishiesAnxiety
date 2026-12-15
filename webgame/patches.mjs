// The only edits the build makes inside the design's own code: one call into window.SquishConfig (app/config.js) at
// each spot where the engines decide what a creature does or what a house item costs, so the admin can control it
// from Firebase. With no config they change nothing (every call returns what the design already had).
//
// Each edit must match the prototype exactly once. If a new prototype zip changed one of these spots, the build stops
// and says which one, instead of shipping a game where a switch silently does nothing.
export const PATCHES = [
  {
    file: 'rive-rig.js',
    why: 'every animation on every screen goes through setState: a switched-off one plays its fallback instead',
    find: "    if (!KS(name)) name = 'idle';\n    if (!keepQ) I.queue = [];",
    replace: "    if (!KS(name)) name = 'idle';\n    if (window.SquishConfig) name = window.SquishConfig.gateState(I.ak, name, STATES);\n    if (!keepQ) I.queue = [];",   // (design rive-rig v1214a: setState checks KS(name), a move only one creature has counts)
  },
  {
    file: 'rive-rig.js',
    why: 'a sequence (e.g. "poke") starts with its first step: gate that too',
    find: "if (KS(name).seq) { I.queue = KS(name).seq.slice(1); name = KS(name).seq[0]; if (!KS(name)) name = 'idle'; }",
    replace: "if (KS(name).seq) { I.queue = KS(name).seq.slice(1); name = KS(name).seq[0]; if (!KS(name)) name = 'idle'; if (window.SquishConfig) name = window.SquishConfig.gateState(I.ak, name, STATES); }",
  },
  {
    file: 'rive-rig.js',
    why: 'idle fidgets: pick only from the switched-on ones',
    find: 'const FL = (I.hfid && I.key && FIDK[I.key]) || FIDGETS;',
    replace: 'const FL = window.SquishConfig ? window.SquishConfig.filter(I.ak, (I.hfid && I.key && FIDK[I.key]) || FIDGETS) : ((I.hfid && I.key && FIDK[I.key]) || FIDGETS);',
  },
  {
    file: 'rive-rig.js',
    why: 'a tap on a creature pokes it again (2026-11-26): the let-go reaction was added with a // comment on the same line as the tap\'s branch, so "else { poke the spot tapped }" became part of the comment and a tap did nothing; the comment is a block comment now',
    find: "(RS.em || []).forEach(m => emit(I, m[0], m[1], m[2])); } // own let-go reaction (pet-anims.js) else {",
    replace: "(RS.em || []).forEach(m => emit(I, m[0], m[1], m[2])); } /* own let-go reaction (pet-anims.js) */ else {",
  },
  {
    file: 'rive-rig.js',
    why: 'a pose channel that takes away the raised arm\'s upper arm (2026-12-07, the user: "from the bounce dunk image take away the arm extensions, the thing that connects the hands to the body"): noArm 1 in a pose (a poster\'s data-pose, Unity\'s Ext) and the tube from shoulder to paw (E.armT) is not drawn; its outline follows its fade. 0 (every other pose) changes nothing',
    find: "dbb: 0, dbh: 0, dbs: 0, wsk: 0, prs: 0 };",
    replace: "dbb: 0, dbh: 0, dbs: 0, wsk: 0, prs: 0, noArm: 0 };",   // (design rive-rig v1213a added prs: a held finger's depth, the hold moves)
  },
  {
    file: 'rive-rig.js',
    why: 'noArm (above): the upper arm\'s fade times what noArm leaves (2026-12-08: develop\'s design rig fades it over (len - 8) / 2.5, was (len - 7.5) / 5)',
    find: "set(E.armT[i], 'opacity', r2(SM((len - 8) / 2.5)));",
    replace: "set(E.armT[i], 'opacity', r2(SM((len - 8) / 2.5) * (1 - clamp(P.noArm || 0, 0, 1))));",
  },
  {
    file: 'yg-intros.js',
    why: 'Hoop Shot\'s picture (its card and intro) without the upper arms joining the raised paws to the body, as Bounce Dunk\'s (noArm, above; the user 2026-12-07: "remove the arm extensions from hoop shoot and hoop climb images as well")',
    find: "{ armL: 125, armR: 150, lift: 8, footL: 1.4, footR: 1.4, sq: -0.08, ly: -0.7, lx: 0.5, open: 0.5, smile: 0.3 });",
    replace: "{ armL: 125, armR: 150, lift: 8, footL: 1.4, footR: 1.4, sq: -0.08, ly: -0.7, lx: 0.5, open: 0.5, smile: 0.3, noArm: 1 });",
  },
  {
    file: 'rig-shuffle.js',
    why: 'menu / picker showcase: pick only switched-on moves',
    find: 'if (!ctrl) return; let k; do { k = LIST[Math.floor(Math.random() * LIST.length)]; } while (k === last);',
    replace: 'if (!ctrl) return; const L = window.SquishConfig && ctrl._I ? window.SquishConfig.filter(ctrl._I.ak, LIST) : LIST; if (!L.length) { wait(); return; } let k; do { k = L[Math.floor(Math.random() * L.length)]; } while (k === last && L.length > 1);',
  },
  {
    file: 'house-walk.js',
    why: 'the walk style (gait) can be chosen per creature',
    find: 'prof(key) { key = (window.SQ_ALIAS && window.SQ_ALIAS[key]) || key; return PROF[key] || DEF; },',
    replace: 'prof(key) { key = (window.SQ_ALIAS && window.SQ_ALIAS[key]) || key; const P0 = PROF[key] || DEF; return window.SquishConfig ? window.SquishConfig.walkProfile(key, P0) : P0; },',
  },
  {
    file: 'Squad House v6.dc.html',
    why: 'furniture actions: a switched-off one is skipped like one the creature does not have',
    find: "hsGet(c, n) { const S = window.RiveRig && window.RiveRig.HS; return S ? S[n + '@' + c.key] || S[n] || null : null; }",
    replace: "hsGet(c, n) { const S = window.RiveRig && window.RiveRig.HS; if (S && window.SquishConfig && !window.SquishConfig.allowed(c.key, n)) return null; return S ? S[n + '@' + c.key] || S[n] || null : null; }",
  },
  {
    file: 'Squad House v6.dc.html',
    why: 'PERF 2026-11-20: the house stands still (creatures, clocks, fish…) while its Catalog book, its map or the level-up card covers the room (SquishPerf.freeze, set by app/menu.js): the creatures walking behind the open Catalog made every frame composite the house\'s ~22 MP of layers, 15-20 fps on the Galaxy A16; still, nothing changes and nothing is drawn',
    find: "safe(n) { try { this.tick(n); } catch (e) { console.error('house tick ' + e.message); } }",
    replace: "safe(n) { if (window.SquishPerf && window.SquishPerf.freeze) { this.last = n; return; } try { this.tick(n); } catch (e) { console.error('house tick ' + e.message); } }",
  },
  {
    file: 'Squad House v6.dc.html',
    why: 'PERF 2026-11-20: from the map, the new room comes up under a cream veil (app/menu.js SquishVeil) that fades out once the room is drawn. The map closed straight onto the bare cream page and the WebView took 0.5-1.2 s to raster the room\'s big SVG on the Galaxy A16: a blank page, then the room popping in. Through a door (no map) nothing changes.',
    find: 'this.setState({ ready: true, cur: room, map: false, sel: si >= 0 ? si : null, qa: false, party: false, edit: false, eSel: null, shop: false, det: null, coins: this.coinCount() }, () => this.mountVis());',
    replace: 'if (this.state.map && window.SquishVeil) window.SquishVeil(); this.setState({ ready: true, cur: room, map: false, sel: si >= 0 ? si : null, qa: false, party: false, edit: false, eSel: null, shop: false, det: null, coins: this.coinCount() }, () => this.mountVis());',
  },
  {
    file: 'Squad House v6.dc.html',
    why: 'PERF 2026-11-20: the rooms\' soft shading along their edges (a 22-unit stroke under a 6-unit Gaussian blur, ~25 px at the room\'s zoom on the phone) is six see-through strokes of growing width instead, the same falloff without a filter (compared side by side at 2.8x: no visible difference). The blur ran again for every tile the room\'s edges cross each time a room was drawn: about half the raster time of a room on the Galaxy A16, the cream pause between rooms.',
    find: '<path d="{{ rs.edge }}" stroke="{{ P.edge }}" stroke-width="22" fill="none" opacity="0.13" filter="url(#hsAO)"></path>',
    replace: '<g fill="none" stroke="{{ P.edge }}" stroke-linejoin="round"><path d="{{ rs.edge }}" stroke-width="38" opacity="0.018"></path><path d="{{ rs.edge }}" stroke-width="32" opacity="0.02"></path><path d="{{ rs.edge }}" stroke-width="26" opacity="0.022"></path><path d="{{ rs.edge }}" stroke-width="20" opacity="0.024"></path><path d="{{ rs.edge }}" stroke-width="14" opacity="0.024"></path><path d="{{ rs.edge }}" stroke-width="8" opacity="0.022"></path></g>',
  },
  {
    file: 'Squad House v6.dc.html',
    why: 'PERF 2026-11-20: the rooms\' wall, floor, ceiling and fence textures are pictures (app/menu.js SquishTex: each SVG texture drawn once into a WebP and kept), not SVGs the WebView redraws for every tile of the room (120-400 ms a tile on the Galaxy A16: the cream pause between rooms and the stalls under Heading home)',
    find: "  rnTex(id, slot) {\n    const r = this.byId.get(id); if (!r) return ''; const key = id + '|' + slot; this.texC = this.texC || {};",
    replace: "  rnTex(id, slot) { const u0 = this.rnTex0(id, slot); return u0 && window.SquishTex ? window.SquishTex(u0, slot) : u0; }\n  rnTex0(id, slot) {\n    const r = this.byId.get(id); if (!r) return ''; const key = id + '|' + slot; this.texC = this.texC || {};",
  },
  {
    file: 'Squad House v6.dc.html',
    why: 'PERF 2026-11-20: the map is shown as a picture of itself (app/menu.js SquishMapShown) as soon as it is in the page',
    find: 'openMap(carry) { this.carry = carry || null; clearTimeout(this.mapGT); this.setState({ map: true, mapGo: null, mapHov: null, mapIn: false, edit: false, eSel: null, shop: false }, () => { clearTimeout(this.mapIT);',
    replace: 'openMap(carry) { this.carry = carry || null; clearTimeout(this.mapGT); this.setState({ map: true, mapGo: null, mapHov: null, mapIn: false, edit: false, eSel: null, shop: false }, () => { if (window.SquishMapShown) window.SquishMapShown(); clearTimeout(this.mapIT);',
  },
  {
    file: 'Squad House v6.dc.html',
    why: 'PERF 2026-11-20: picking a room on the map fades it to cream without first zooming 2.6x into the room. The zoom made the WebView raster the whole map again at 2.6x before its first step (0.7-0.9 s on the Galaxy A16): the map stood frozen after the tap, then cut to cream; the zoom itself was never seen. 2026-11-21 (the user wanted the zoom back): it zooms again when mapPick says so (this.sqZoom, next patch: only while the map shows its picture, made its own layer first), so it only scales a picture on the GPU',
    find: "mapT: gB ? 'scale(2.6)' : S.mapIn ? 'scale(1)' : 'scale(0.92)'",
    replace: "mapT: gB && this.sqZoom ? 'scale(2.6)' : S.mapIn || gB ? 'scale(1)' : 'scale(0.92)'",
  },
  {
    file: 'Squad House v6.dc.html',
    why: '2026-11-21 (the user wanted the map\'s zoom back, without fps trouble): picking a room asks app/menu.js SquishMapZoom whether the map shows its picture (the SVG hidden under it); if so the zooming box has been made its own layer (will-change: transform) and the zoom starts two frames later, once that layer is drawn at 1x, so the zoom only scales it and nothing is drawn again. Otherwise (the first opening of a new map state, its picture not made yet) it fades to cream as before, no zoom.',
    find: 'mapPick(rk) { if (this.state.mapGo) return; if (!this.isOpen(rk) || rk === this.state.cur) { this.pickRoom(rk); return; } this.setState({ mapGo: rk, mapHov: rk }); clearTimeout(this.mapGT); this.mapGT = setTimeout(() => this.pickRoom(rk), 650); }',
    replace: 'mapPick(rk) { if (this.state.mapGo || this.sqPick) return; if (!this.isOpen(rk) || rk === this.state.cur) { this.pickRoom(rk); return; } this.sqZoom = !!(window.SquishMapZoom && window.SquishMapZoom()); const sqGo = () => { this.sqPick = false; this.setState({ mapGo: rk, mapHov: rk }); clearTimeout(this.mapGT); this.mapGT = setTimeout(() => this.pickRoom(rk), 650); }; if (this.sqZoom) { this.sqPick = true; requestAnimationFrame(() => requestAnimationFrame(sqGo)); } else sqGo(); }',
  },
  {
    file: 'Squad House v6.dc.html',
    why: 'PERF 2026-11-20: on a touch screen a room on the map doesn\'t light up when touched or picked (its glow, a 16 px stroke through a blur faded in over 0.2 s, and its label growing 1.12x: each repainted and rastered the map\'s tiles again, and every map tile replays the whole map picture with its blurs: ~0.3-0.6 s frozen right after the tap on the Galaxy A16, then the map fades to cream anyway). A mouse hovering over a room still lights it up.',
    find: 'const hv = S.mapHov === rk || going === rk,',
    replace: "const hv = !(window.matchMedia && matchMedia('(hover: none)').matches) && (S.mapHov === rk || going === rk),",
  },
  {
    file: 'Squad House v6.dc.html',
    why: 'PERF 2026-11-20: the map\'s cream veil (it fades in when a room is picked) is its own layer from the start: made one when its fade began, the map\'s layers were rebuilt and ~20 of its tiles rastered again (~0.2 s on the Galaxy A16)',
    find: '<div style="position:absolute; inset:0; background:#fff6e2; opacity:{{ mapFade }}; pointer-events:none; transition:opacity 0.3s ease-in 0.3s;"></div>',
    replace: '<div style="position:absolute; inset:0; background:#fff6e2; opacity:{{ mapFade }}; pointer-events:none; transition:opacity 0.3s ease-in 0.3s; will-change:opacity;"></div>',
  },
  {
    file: 'Squad House v6.dc.html',
    why: 'PERF 2026-11-21 (the user chose it: room first, creatures after): on the trip in the creatures are mounted after the house is shown, one at a time (app/menu.js SquishFill / fillEnd); mountVis(1) mounts the next one',
    find: 'mountVis() { this.vis.forEach(c => { if (c.ctrl || !c.host.current) return;',
    replace: 'mountVis(max) { if (!max && window.SquishFill && window.SquishFill.hold(this)) return; let sqN = 0; this.vis.forEach(c => { if (c.ctrl || !c.host.current) return; if (max && sqN >= max) return; sqN++;',
  },
  {
    file: 'Squad House v6.dc.html',
    why: '(the furniture layer, faded in after the bare room on the trip in)',
    find: '<div style="position:absolute; inset:0; z-index:3; pointer-events:none;">',
    replace: '<div class="sq-items" style="position:absolute; inset:0; z-index:3; pointer-events:none;">',
  },
  {
    file: 'Squad House v6.dc.html',
    why: 'PERF 2026-11-20: no CSS filter on the room\'s creatures (a 22% drop shadow with a 1.5 px blur, +6% saturation, +3% contrast: barely visible). A filter over content that changes every frame makes the GPU draw each creature into an offscreen pass and filter it on every frame: with 4-5 creatures the Living Room needed ~15 ms of WebView drawing a frame on the Galaxy A16 (50-58 fps); without, ~13 ms and a flat 60. The creatures keep their own floor shadow.',
    find: '<div ref="{{ c.host }}" style="position:absolute; inset:0; filter:drop-shadow(1.5px 2px 1.5px rgba(50,25,8,0.22)) saturate(1.06) contrast(1.03);"></div>',
    replace: '<div ref="{{ c.host }}" style="position:absolute; inset:0;"></div>',
  },
  {
    file: 'Squad House v6.dc.html',
    why: 'PERF 2026-11-20: frozen (SquishPerf.freeze), the house loop asks for no frames: an Android WebView that asks for a frame makes the phone composite the whole page again even when nothing changed (~75 ms under the open Catalog on the Galaxy A16); a cheap timer checks back instead',
    find: 'const loop = () => { this.raf = requestAnimationFrame(loop); this.safe(performance.now()); };',
    replace: 'const loop = () => { if (window.SquishPerf && window.SquishPerf.freeze) { this.raf = 0; this.last = performance.now(); clearTimeout(this.sqFz); this.sqFz = setTimeout(() => { if (!this.dead && !this.raf) loop(); }, 120); return; } this.raf = requestAnimationFrame(loop); this.safe(performance.now()); };',
  },
  {
    file: 'Squad House v6.dc.html',
    why: 'PERF 2026-11-20: an item\'s picture (the Catalog\'s cards, the item sheet, the Renovate tray) is a still: its SVG carried the shared defs, some with SMIL <animate> (a screen\'s glow, a clock), and an animated SVG used as a background image is animated by the browser for as long as it shows: every frame the Catalog\'s cards were rastered again with their blurs and patterns (13-20 fps on the Galaxy A16, the GPU busy all the time, even with the page asleep). The room\'s own furniture keeps its animations.',
    find: "    return (this.imgs[key] = 'data:image/svg+xml,' + encodeURIComponent(svg));",
    replace: "    return (this.imgs[key] = 'data:image/svg+xml,' + encodeURIComponent(svg.replace(/<(animate|animateTransform|animateMotion|animateColor|set)\\b[^>]*\\/>/g, '').replace(/<(animate|animateTransform|animateMotion|animateColor)\\b[^>]*>[\\s\\S]*?<\\/\\1>/g, '')));",
  },
  {
    file: 'Squad House v6.dc.html',
    why: 'PERF 2026-11-20: the Catalog\'s cards show each item as a still (SquishStill, app/perf.js): the item\'s picture is the room\'s, with its SMIL animations (a lamp\'s glow, a screen), and as a background image the browser re-rastered every animated card every frame with its blurs and patterns: the open Catalog drew at 13-20 fps on the Galaxy A16 with the GPU busy all the time',
    find: "img: D && D.src ? D.src : '', tier:",
    replace: "img: D && D.src ? (window.SquishStill ? window.SquishStill(D.src) : D.src) : '', tier:",
  },
  {
    file: 'Squad House v6.dc.html',
    why: 'PERF 2026-11-20: the furniture in the room is drawn still too (SquishStill), and as a picture (SquishTex, app/menu.js: a 40-100 KB vector drawing redrawn for every tile it crosses became a bitmap fill): a few items sway or blink with SMIL inside their pictures, and each step re-rastered whole 1152 x 288 px tiles of the room around them, with its blurs and patterns, 30-60 ms each on the Galaxy A16 (the Kitchen at 9 fps). The creatures, the clocks, fish and screens the house moves itself keep moving.',
    find: "hasSrc: !!(Dr && Dr.src), src: Dr ? (sF ? Dr.srcB : Dr.src || '') : '', srcF: sF,",
    replace: "hasSrc: !!(Dr && Dr.src), src: (u => { u = window.SquishStill ? window.SquishStill(u) : u; return window.SquishTex ? window.SquishTex(u, 'item') : u; })(Dr ? (sF ? Dr.srcB : Dr.src || '') : ''), srcF: (u => { u = window.SquishStill ? window.SquishStill(u) : u; return window.SquishTex ? window.SquishTex(u, 'item') : u; })(sF),",
  },
  {
    file: 'Squad House v6.dc.html',
    why: 'PERF 2026-11-20: the item sheet\'s picture, a still too (as the Catalog\'s cards)',
    find: "return { on: true, img: D.src || '', imgH:",
    replace: "return { on: true, img: (window.SquishStill ? window.SquishStill(D.src || '') : D.src || ''), imgH:",
  },
  {
    file: 'Squad House v6.dc.html',
    why: 'house items: prices and unlock levels from Firebase',
    find: 'const rows = RD.edit(RD.parseCSV(await q.text()))',
    replace: 'const rows = (r => window.SquishConfig ? window.SquishConfig.applyItems(r) : r)(RD.edit(RD.parseCSV(await q.text())))',
  },
  {
    file: 'Squad House v6.dc.html',
    why: 'house items: hidden ones leave the catalog (already bought ones still draw)',
    find: 'if (rows.length) { this.rows = rows; this.byId = new Map(rows.map(x => [x.id, x])); return; }',
    replace: 'if (rows.length) { this.byId = new Map(rows.map(x => [x.id, x])); this.rows = window.SquishConfig ? window.SquishConfig.visibleItems(rows) : rows; return; }',
  },
  // ---- the Main Menu's Mini Games page: the app's games (PLAY / GAMES); the yard games only from the backyard ----
  {
    file: 'main-menu.js',
    why: 'PLAY / GAMES lists the app\'s games (Squish Time, Squishdoku, Sort, Stack, Hop: app/games.js), not the yard games',
    find: 'const games = () => [SQUISH].concat((window.YardGames && window.YardGames.GAMES) || []);',
    replace: 'const games = () => (window.SquishApp && window.SquishApp.menuGames && window.SquishApp.menuGames(SQUISH)) || [SQUISH].concat((window.YardGames && window.YardGames.GAMES) || []);',
  },
  {
    file: 'main-menu.js',
    why: 'an app game is open unless the app says it isn\'t; a yard game needs the Backyard and (2026-11-18, the user) its toy bought there (app/games.js yardLocked)',
    find: "const open = G => G.id === 'squish' || !!(st && st.open.backyard);",
    replace: "const open = G => G.app ? G.open !== false : (G.id === 'squish' || (!!(st && st.open.backyard) && !(window.SquishApp && window.SquishApp.yardLocked && window.SquishApp.yardLocked(G.id))));",
  },
  {
    file: 'main-menu.js',
    why: 'an app game\'s card shows its progress (e.g. "Level 37 / 600")',
    find: "'<div class=\"best\">' + (B[g.id] ? '★ Best ' + B[g.id] : 'New!') + '</div>'",
    replace: "'<div class=\"best\">' + (g.best != null ? esc(g.best) : B[g.id] ? '★ Best ' + B[g.id] : 'New!') + '</div>'",
  },
  {
    file: 'main-menu.js',
    why: 'PLAY on an app game opens it in the app',
    find: "    function playGame(g) {\n      if (g.id === 'squish') {",
    replace: "    function playGame(g) {\n      if (g.app && opts.onPlay) { opts.onPlay(g.id, selId()); return; }\n      if (g.id === 'squish') {",
  },
  {
    file: 'main-menu.js',
    why: 'the same page, as the Yard Games (the backyard\'s button: kind "yard"), also from inside the house',
    find: "    function openGames() {\n      if (busy || inside) return; const G = games(), B = yb(), c = cre();",
    replace: "    function openGames(kind) {\n      if (busy || (inside && kind !== 'yard')) return; opts._yard = kind === 'yard'; const G = opts._yard ? ((window.YardGames && window.YardGames.GAMES) || []) : games(), B = yb(), c = cre();",
  },
  {
    file: 'main-menu.js',
    why: 'the Yard Games page\'s title',
    find: "ft('Mini Games', 'gold', 30)",
    replace: "ft(opts._yard ? 'Yard Games' : 'Mini Games', 'gold', 30)",
  },
  {
    file: 'main-menu.js',
    why: 'the app games page\'s subtitle (the app\'s note; the yard page keeps the design\'s)',
    find: "' ready · your creature plays every game</div>",
    replace: "' ready · ' + (!opts._yard && window.SquishApp && window.SquishApp.gamesNote || 'your creature plays every game') + '</div>",
  },
  {
    file: 'main-menu.js',
    why: 'a yard page opened from the house shows over the house (it sits in the menu frame, under the house)',
    find: "ov.appendChild(page); fitFT(page); return page; }",
    replace: "ov.appendChild(page); if (opts._yard && inside) { host.style.position = 'relative'; host.style.zIndex = '30'; } fitFT(page); return page; }",
  },
  {
    file: 'main-menu.js',
    why: 'closing it shows the house again',
    find: "if (page) { page.remove(); page = null; } }",
    replace: "if (page) { page.remove(); page = null; } host.style.zIndex = ''; }",
  },
  {
    file: 'main-menu.js',
    why: 'a yard game\'s back button returns to the Yard Games, not the app games',
    find: "p.querySelector('[data-x]').onclick = () => openGames();",
    replace: "p.querySelector('[data-x]').onclick = () => openGames(opts._yard ? 'yard' : undefined);",
  },
  {
    file: 'main-menu.js',
    why: 'and so does finishing one',
    find: "if (page && page.contains(mid)) openGames(); }, 0);",
    replace: "if (page && page.contains(mid)) openGames(opts._yard ? 'yard' : undefined); }, 0);",
  },
  // ---- the yard games' zip (2026-11-18, yard-mini-games.zip, laid over the prototype by build.mjs): the games went
  // landscape (yard-games v6) and got intro posters (yg-intros.js). These bring the designer's main-menu v14 parts
  // they need into our Nov 13 menu. ----
  // ---- the design's hold & squish moves (2026-12-14, design pet-holds.js v1213b, webgame/design-rig): Mittens' 12 long-press
  // reactions (hold_<spot>@mittens); they build on pet-pokes.js (R.POKELIB), so they load right after it ----
  {
    file: 'Main Menu.dc.html',
    why: 'Mittens\' hold & squish moves (pet-holds.js, after pet-pokes.js: it uses its POKELIB)',
    find: '<script src="pet-pokes.js?v=1109y"></script>',
    replace: '<script src="pet-pokes.js?v=1109y"></script><script src="pet-holds.js?v=1215c"></script>',
  },
  {
    file: 'Main Menu.dc.html',
    why: 'the yard games\' intro posters (yg-intros.js: the zip\'s load order, after yard-games.js, before the games)',
    find: '<script src="yard-games.js?v=1"></script>',
    replace: '<script src="yard-games.js?v=6"></script>\n<script src="yg-intros.js?v=7"></script>',
  },
  {
    file: 'main-menu.js',
    why: 'a landscape yard game (G.land) plays across the whole page: no side columns (its own top bar and intro sheet carry back and how to play; main-menu v14)',
    find: '.mm-gp .bst{padding:4px 12px;border-radius:999px;font-size:12px;}',
    replace: '.mm-gp .bst{padding:4px 12px;border-radius:999px;font-size:12px;}\n.mm-gp.land .side{display:none;}\n.mm-gp.land .mid{flex:1;aspect-ratio:auto;padding:6px;display:flex;align-items:center;justify-content:center;}',
  },
  {
    file: 'rive-rig.js',
    why: 'no built-in look line (the app turns it off: app/rig-look.js draws the Firebase look): the creature\'s shapes aren\'t measured for one (it sampled every shape with isPointInFill as each creature appeared)',
    find: '  function outline(I) {\n    if (I.generic && !I.ready) return;\n',
    replace: '  function outline(I) {\n    if (I.generic && !I.ready) return;\n    if (!I.olEls && !(I.curL && I.curL.line)) { I.olDirty = 0; return; }\n',
  },
  {
    file: 'rive-rig.js',
    why: 'isPointInFill with a point older WebViews take (they want an SVGPoint, not a DOMPoint: "parameter 1 is not of type SVGPoint")',
    find: 'under[k].e.isPointInFill(new DOMPoint(lp.x, lp.y))',
    replace: 'under[k].e.isPointInFill(sqSvgPt(under[k].e, lp.x, lp.y))',
  },
  {
    file: 'rive-rig.js',
    why: '(its helper: createSVGPoint gives the type every WebView takes)',
    find: '  function outlineEls(I) {',
    replace: '  function sqSvgPt(e, x, y) { const s = e.ownerSVGElement; if (!s || !s.createSVGPoint) return new DOMPoint(x, y); const q = s.createSVGPoint(); q.x = x; q.y = y; return q; }\n  function outlineEls(I) {',
  },
  {
    file: 'main-menu.js',
    why: 'the gold ring round a yard game: its outer edge in the wood\'s brown, not purple (REDESIGN_V8\'s rule; now that the game fills the page it shows all round it)',
    find: '.mm-gp .mid .yg-frame{height:100%;width:auto;max-width:none;box-shadow:0 0 0 4px #ffd76a,0 0 0 6px #3d1268,',
    replace: '.mm-gp .mid .yg-frame{height:100%;width:auto;max-width:none;box-shadow:0 0 0 4px #ffd76a,0 0 0 6px #6b4426,',
  },
  {
    file: 'main-menu.js',
    why: 'the game page is .land for a landscape game (main-menu v14)',
    find: "const p = pageOpen('<div class=\"mm-gp\"><div class=\"side\">",
    replace: "const p = pageOpen('<div class=\"mm-gp' + (g.land ? ' land' : '') + '\"><div class=\"side\">",
  },
  // ---- 2026-11-18, the user on the Yard Games: wide cards with each game's poster, a list you drag sideways, and a
  // game opens only once its toy is bought in the Backyard (app/games.js yardCard / yardPage / yardLocked / yardNeed) ----
  {
    file: 'main-menu.js',
    why: 'a yard game\'s card on the Yard Games page: wide, with the game\'s poster (app/games.js yardCard)',
    find: "      const card = g => { const op = open(g), col = g.color || '#ff8a3d', feat = g.id === 'squish';",
    replace: "      const card = g => { if (opts._yard && window.SquishApp && window.SquishApp.yardCard) return window.SquishApp.yardCard(g, { open: open(g), best: B[g.id], backyard: !!(st && st.open.backyard), lv: Sc.ROOMS.backyard.lv, ft, esc, shade });\n        const op = open(g), col = g.color || '#ff8a3d', feat = g.id === 'squish';",
  },
  {
    file: 'main-menu.js',
    why: 'tapping a yard game whose toy isn\'t bought says which one to buy',
    find: "if (!open(g)) { toast(g.name + ' opens with the Backyard at level ' + Sc.ROOMS.backyard.lv); return; }",
    replace: "if (!open(g)) { toast((st && st.open.backyard && window.SquishApp && window.SquishApp.yardNeed && window.SquishApp.yardNeed(g.id)) || g.name + ' opens with the Backyard at level ' + Sc.ROOMS.backyard.lv); return; }",
  },
  {
    file: 'main-menu.js',
    why: 'the Yard Games page: the posters drawn in, and the list dragged sideways with a finger or the mouse (app/games.js yardPage)',
    find: "const gr = p.querySelector('.mm-gr'); gr.addEventListener('wheel', e => { if (Math.abs(e.deltaY) > Math.abs(e.deltaX)) { gr.scrollLeft += e.deltaY; e.preventDefault(); } }, { passive: false });",
    replace: "const gr = p.querySelector('.mm-gr'); gr.addEventListener('wheel', e => { if (Math.abs(e.deltaY) > Math.abs(e.deltaX)) { gr.scrollLeft += e.deltaY; e.preventDefault(); } }, { passive: false });\n      if (opts._yard && window.SquishApp && window.SquishApp.yardPage) window.SquishApp.yardPage(p, gr, G, cre());",
  },
  {
    file: 'main-menu.js',
    why: 'no coins pill on the Yard Games page (the user, 2026-11-18)',
    find: "+ '<div class=\"mm-pill mm-p tip v-vel\"><img alt=\"\" src=\"' + ((window.SquishCoin && window.SquishCoin.coin(0)) || BL) + '\"><span class=\"tx-w\">' + fmt(Q ? Q.wallet().coins : 0) + '</span></div></div>'",
    replace: "+ (opts._yard ? '' : '<div class=\"mm-pill mm-p tip v-vel\"><img alt=\"\" src=\"' + ((window.SquishCoin && window.SquishCoin.coin(0)) || BL) + '\"><span class=\"tx-w\">' + fmt(Q ? Q.wallet().coins : 0) + '</span></div>') + '</div>'",
  },
  // ---- 2026-11-18, the user: "change the popups of the yard mini games to match the ones in the app" (the look is
  // app/games.js YPOP: the app's cream card, outlined titles, gold / cream buttons, numbered rules, orange back) ----
  {
    file: 'yard-games.js',
    why: 'the results card, once built, gets the app\'s title lettering and coin (app/games.js yardPopup)',
    find: 'if (inst && inst.celebrate) try { inst.celebrate(st); } catch (e) {} }',
    replace: 'if (window.SquishApp && window.SquishApp.yardPopup) try { window.SquishApp.yardPopup(card, \'result\', st); } catch (e) { console.warn(\'[yard popup]\', e); }\n      if (inst && inst.celebrate) try { inst.celebrate(st); } catch (e) {} }',
  },
  {
    file: 'yard-games.js',
    why: 'and so does the intro\'s how-to sheet',
    find: "D('div', { cls: 'yg-best' }, sh, SAVE.best[G.id] ? 'Best ' + SAVE.best[G.id] : 'No best yet'); return; }",
    replace: "D('div', { cls: 'yg-best' }, sh, SAVE.best[G.id] ? 'Best ' + SAVE.best[G.id] : 'No best yet'); if (window.SquishApp && window.SquishApp.yardPopup) try { window.SquishApp.yardPopup(sh, 'intro'); } catch (e) { console.warn('[yard popup]', e); } return; }",
  },
  {
    file: 'yard-games.js',
    why: 'the results card\'s buttons in the app\'s words: YARD GAMES (cream) and PLAY AGAIN (gold)',
    find: "D('button', { cls: 'yg-btn yg-ghost', onclick: () => app.hub() }, row, 'Yard'); D('button', { cls: 'yg-btn', onclick: () => app.play(G) }, row, 'Play again');",
    replace: "D('button', { cls: 'yg-btn yg-ghost', onclick: () => app.hub() }, row, window.SquishApp ? 'Yard games' : 'Yard'); D('button', { cls: 'yg-btn', onclick: () => app.play(G) }, row, 'Play again');",
  },
  // ---- 2026-11-18, the user on Hoop Shot: "the character is too far away from the widest white line and that makes
  // us holding the balls not long enough because i then exit the screen", "each time i score i want to add 10 seconds
  // to the timer", "the ball is too much in the air and not in the characters hands" ----
  {
    file: 'yard-games.js',
    why: 'a game can add time to its clock (Hoop Shot: +10 s a basket)',
    find: 'setScore(n) { score = n; scP.textContent = score; }, timer(txt) {',
    replace: "setScore(n) { score = n; scP.textContent = score; }, addTime(s) { if (G.dur && playing) { left += s; tmP.classList.remove('yg-hurry'); } }, timer(txt) {",
  },
  // (2026-12-07) Hoop Shot's own patches (you stand at the arc, the ball between the paws, +10 s a basket, the how-to)
  // are in the app's own yg-hoop.js now (webgame/app/yg-hoop.js, which replaces the zip's): Hoop Shot v4 changes spot
  // every 3 baskets round the arc in a 3D backyard (the user: "the original basketball game i want it to behave like
  // the horse game, the only thing i want to take from the horse game is the changing of positions").
  // ---- 2026-12-07, the user: "we will take the current game i have, hoop climb and bounce dunk as the games for the
  // basketball yard games; bounce and dunk need to match the texture and resolutions and characters of the original
  // game": Bounce Dunk and Hoop Climb on the yard games' engine (webgame/app/yg-dunk.js, yg-climb.js), three cards all
  // opened by the Basketball Hoop ----
  {
    file: 'Main Menu.dc.html',
    why: 'the two new basketball games load after the seven (each registers itself with YardGames.add)',
    find: '<script src="yg-pong.js?v=1"></script>',
    replace: '<script src="yg-pong.js?v=1"></script>\n<script src="yg-dunk.js?v=1"></script>\n<script src="yg-climb.js?v=1"></script>',
  },
  {
    file: 'yard-games.js',
    why: 'a game without stars (the coin games: every hoop is 2 coins, the user: "instead of stars") has no star row on its results card',
    find: "const sr = D('div', { cls: 'yg-stars' }, card); for (let i = 0; i < 3; i++) D('span', { cls: 'yg-star' + (i < st ? ' on' : ''), style: 'animation-delay:' + (i * 0.15 + 0.1) + 's' }, sr, '★');",
    replace: "if (G.stars) { const sr = D('div', { cls: 'yg-stars' }, card); for (let i = 0; i < 3; i++) D('span', { cls: 'yg-star' + (i < st ? ' on' : ''), style: 'animation-delay:' + (i * 0.15 + 0.1) + 's' }, sr, '★'); }",
  },
  {
    file: 'yg-intros.js',
    why: 'the posters\' helpers are shared (YardGames.POSTER_KIT), so a game can bring its own poster in its own file',
    find: 'YG.POSTER = { hoop, soccer, hop, tramp, slide, corn, pong };',
    replace: 'YG.POSTER = Object.assign(YG.POSTER || {}, { hoop, soccer, hop, tramp, slide, corn, pong }); YG.POSTER_KIT = { TAU, f, esc, lg, rg, rays, spark, cloud, speed, logo, stk, wrapL, badge, backdrop };',
  },
  // ---- 2026-12-07, the user on Ping-Pong: fix the shots you can't reach, the opponent you can't beat, the balls that
  // go out scored the wrong way and the dust on the table; "it's really hard to hit the ball"; "the paddle doesn't look
  // like it's in his hand, it looks like it's behind him". Measured with a bot over 200 matches before: a bot that
  // always knew where the ball would cross lost 38 % of its points, every one a ball 0.8-1.1 m out to the side (you
  // stopped at 0.64); none of your 10,955 shots got past the opponent (every point you won was its random miss) ----
  {
    file: 'yg-pong.js',
    why: 'you can run out past the side of the table (to 1.0 m from the middle, was 0.64); you reach a ball from just past the middle of your body (RB) out to just past your paddle (RP), and your creature leans up to ASSIST toward it by itself; the opponent can run as far, and its shots cross your line within 0.95 m',
    find: 'KP = P(0, TY, ZP)[2], PXM = TW + 0.04;',
    replace: "KP = P(0, TY, ZP)[2], PXM = 1.0, RB = 0.15, RP = 0.14, ASSIST = 0.12, OXM = 1.0, XCM = 0.95, KO = P(0, TY, ZO)[2], SWT = 0.28, PTB = 2000, PTE = 2400, CRY = 'cry';",
  },
  {
    file: 'yg-pong.js',
    why: 'your paddle sticks out to the side of your paw (turned 75° out, was straight up over your back) and is held by the middle of its handle; MEFX: how far its face is out past your paw, ready, in rig units. MEL / OPL: the same in the other paw (the user, 2026-12-07: the paddle goes to the side you move to)',
    find: "offN: 0, rot: -25, pad: PADDLE('#e8483c', '#7a1c18'), k: 2.9 }, OP = { paw: 'pawR', arm: 'armR', side: -1, ws: {}, off: [24, -38], offN: 0, rot: 20, pad: PADDLE('#2f6fe0', '#14306e'), k: 2.3 };",
    replace: "offN: 0, rot: 50, rot0: 50, grip: 2.5, pk: -0.05, yaw0: 150, pad: PADDLE('#e8483c', '#7a1c18'), k: 2.9 }, OP = { paw: 'pawR', arm: 'armR', side: -1, ws: {}, off: [24, -38], offN: 0, rot: 20, rot0: 20, yaw0: 8, pad: PADDLE('#2f6fe0', '#14306e'), k: 2.3 },\n        MEFX = ME.k * (ME.grip + 3.2) * Math.sin((ME.rot0 + 10) * Math.PI / 180),\n        MEL = Object.assign({}, ME, { paw: 'pawR', arm: 'armR', side: -1, off: [-ME.off[0], ME.off[1]], rot0: -ME.rot0, yaw0: 360 - ME.yaw0 }),\n        OPL = Object.assign({}, OP, { paw: 'pawL', arm: 'armL', side: 1, off: [-OP.off[0], OP.off[1]], rot0: -OP.rot0, yaw0: -OP.yaw0 });\n      // which paw holds the paddle: u -1 (out to the left) .. 1 (out to the right), heading for uT, a whole change in SWT s; w: u eased (0 left .. 1 right);\n      // r: the paddle's turn; opSide: the paw they'll take the ball with\n      let meU = 1, meUT = 1, opU = 1, opUT = 1, wMe = 1, wOp = 1, rMe = ME.rot0, rOp = OP.rot0, opSide = 0, ptWin = true, ptIdle = 1;\n      // how far the paddle's face is out from the middle of the body (m; s 1 the right, -1 the left), and where it is now\n      const dMe = s => (Math.abs((s > 0 ? ME : MEL).off[0]) + MEFX) * MESZ / 100 / KP, dOp = s => Math.abs((s > 0 ? OP : OPL).off[0]) * OPSZ / 100 / KO,\n        faceMe = () => px + lerp(-dMe(-1), dMe(1), wMe), faceOp = () => ox + lerp(-dOp(-1), dOp(1), wOp),\n        // you reach a ball from just past the middle of your body out to just past the paddle, on the paddle's side, or the side it's going to (m: a margin)\n        // a point's reaction (the user, 2026-12-07): both turn to you, the winner jumps for joy, the loser cries; held still till PTB (the match's last\n        // point: till the end), then they turn back. fc: how far turned to you (0 playing .. 1); hopY: the winner's jumps (3, stage px, size sz)\n        ptDone = () => pts[0] >= 7 || pts[1] >= 7, stillNow = t => phase === 'done' || phase === 'point' && (t - ph0 < PTB || ptDone()),\n        reactF = t => phase === 'done' ? 1 : phase !== 'point' ? 0 : t - ph0 < PTB || ptDone() ? SM((t - ph0) / 350) : 1 - SM((t - ph0 - PTB) / 400),\n        hopY = (mine, sz) => { if (!(phase === 'point' || phase === 'done') || mine !== ptWin) return 0; const rt = tNow - ph0 - 240, i = Math.floor(rt / 660); if (rt < 0 || i > 2) return 0; const u = (rt - i * 660) / 400; return u < 1 ? sz * 0.2 * 4 * u * (1 - u) : 0; },\n        reachMe = (x, m) => { const r = s => { const u = (x - px) * s; return u > -RB - (m || 0) && u < dMe(s) + RP + (m || 0); }; return r(wMe >= 0.5 ? 1 : -1) || r(meUT); };",
  },
  {
    file: 'yg-pong.js',
    why: '(drawn just behind the arm (propK -0.05, was in front of it), so the paw closes over the handle; while it changes paws, carried between them)',
    find: `I.propArm = Q.arm; I.propFn = I2 => { const p = I2.W && I2.W[Q.paw]; return p ? '<g transform="translate(' + r2(p[0]) + ' ' + r2(p[1]) + ') rotate(' + r2(Q.rot) + ') scale(' + Q.k + ')">' + Q.pad + '</g>' : ''; }; });`,
    replace: "I.propArm = Q.arm; if (Q.pk != null) I.propK = Q.pk; I.propFn = I2 => { const m = c === me, A = I2.W && I2.W[(m ? MEL : OPL).paw], B2 = I2.W && I2.W[(m ? ME : OP).paw], w = m ? wMe : wOp; return A && B2 ? '<g transform=\"translate(' + r2(lerp(A[0], B2[0], w)) + ' ' + r2(lerp(A[1], B2[1], w)) + ') rotate(' + r2(m ? rMe : rOp) + ') scale(' + Q.k + ')' + (Q.grip ? ' translate(0 ' + -Q.grip + ')' : '') + '\">' + Q.pad + '</g>' : ''; }; });",
  },
  {
    file: 'yg-pong.js',
    why: '(the swing turns the paddle from where it rests; mixed between the two paws, the body turning from one side to the other: it returns the paddle\'s turn)',
    find: 'c.yaw(yaw0 + p.yaw * Q.side); Q.rot = (Q.side > 0 ? -25 : 20) + p.rot * Q.side; }',
    replace: 'const sd = 2 * w - 1, y = lerp(QL.yaw0, Q.yaw0, w) + yaw0 + p.yaw * Q.side * sd; c.yaw(y + ((y > 180 ? 360 : 0) - y) * (1 - amt)); return (Q.rot0 + p.rot * Q.side) * sd; }',
  },
  {
    file: 'yg-pong.js',
    why: '(both arms: the one with the paddle by w, the other by 1 - w)',
    find: "function poseCreature(c, Q, p, run, dt, spin, yaw0, extra) { const E = Object.assign({ lean: p.lean, lift: p.lift, sq: p.sq }, extra || {}); E[Q.arm] = p.a; E[Q.side > 0 ? 'hLx' : 'hRx'] = Q.side > 0 ? p.hx : -p.hx; E[Q.side > 0 ? 'hLy' : 'hRy'] = p.hy; E[Q.side > 0 ? 'hLz' : 'hRz'] = p.hz;",
    replace: "function poseCreature(c, Q, QL, w, p, run, dt, spin, yaw0, extra, amt) { const E = Object.assign({ lean: p.lean * amt, lift: p.lift * amt, sq: p.sq * amt }, extra || {});\n        [[Q, w], [QL, 1 - w]].forEach(([q, f]) => { f *= amt; if (f < 0.001) return; const l = q.side > 0; E[q.arm] = p.a * f; E[l ? 'hLx' : 'hRx'] = (l ? p.hx : -p.hx) * f; E[l ? 'hLy' : 'hRy'] = p.hy * f; E[l ? 'hLz' : 'hRz'] = p.hz * f; });",
  },
  {
    file: 'yg-pong.js',
    why: '(your finger puts the middle of your body, so a change of paws moves the paddle, not you)',
    find: '{ const g = P(px, TY + 0.11, ZP), k = MESZ / 100; me.set(g[0] - ME.off[0] * k, g[1] - ME.off[1] * k, MESZ); }',
    replace: "{ const g = P(px, TY + 0.11, ZP), k = MESZ / 100; me.set(g[0], g[1] - lerp(MEL.off[1], ME.off[1], wMe) * k - hopY(true, MESZ), MESZ); }",
  },
  {
    file: 'yg-pong.js',
    why: '(and so the ball you serve is on the paddle\'s face)',
    find: 'b = { x: who ? ox : px + 0.04, y: TY + 0.3,',
    replace: "b = { x: who ? faceOp() : faceMe(), y: TY + 0.3,",
  },
  {
    file: 'yg-pong.js',
    why: '(the same on the serve\'s bounce)',
    find: 'if (b && phase === \'serve\' && serve === 0) { b.x = px + 0.04;',
    replace: "if (b && phase === 'serve' && serve === 0) { b.x = faceMe();",
  },
  {
    file: 'yg-pong.js',
    why: '(and the serve\'s hit)',
    find: "phase = 'play'; ctx.hint(''); b.x = px + 0.04; hitByMe(); }",
    replace: "phase = 'play'; ctx.hint(''); b.x = faceMe(); hitByMe(1); }",
  },
  {
    file: 'yg-pong.js',
    why: '(the tests\' perfect aim)',
    find: 'pxT = cl(b.x + b.vx * tz - 0.04, -PXM, PXM); } },',
    replace: 'pxT = cl(b.x + b.vx * tz, -PXM, PXM); } },',
  },
  {
    file: 'yg-pong.js',
    why: 'a shot that would clip the net is sent higher and slower to the same spot (the old fix only lifted it, so it flew long: some of their shots went out past your end); the fastest flight is 0.40 s (was 0.34)',
    find: 'function send(from, lx, lz) { const T = Math.max(0.34, 0.6 - rally * 0.012) * (from ? 1.05 : 1); b.vx = (lx - b.x) / T; b.vz = (lz - b.z) / T; b.vy = (TY + BR - b.y + 0.5 * G * T * T) / T;',
    replace: 'function send(from, lx, lz) { let T = Math.max(0.40, 0.62 - rally * 0.01) * (from ? 1.05 : 1);\n        for (let i = 0; i < 12; i++) { b.vx = (lx - b.x) / T; b.vz = (lz - b.z) / T; b.vy = (TY + BR - b.y + 0.5 * G * T * T) / T; const tn = (ZN - b.z) / b.vz; if (!(tn > 0 && tn < T) || b.y + b.vy * tn - 0.5 * G * tn * tn >= TY + NH + BR + 0.03) break; T *= 1.1; }',
  },
  {
    file: 'yg-pong.js',
    why: '(the old lift)',
    find: 'const tn = (ZN - b.z) / b.vz; if (tn > 0 && tn < T) { const yn = b.y + b.vy * tn - 0.5 * G * tn * tn; if (yn < TY + NH + BR + 0.03) b.vy += (TY + NH + BR + 0.05 - yn) / tn; }',
    replace: '',
  },
  {
    file: 'yg-pong.js',
    why: 'how far out from your finger the ball meets you (not on a serve) and how fast you\'re moving angle your shot more (it was always reached: an angle never won a point); the opponent waits a moment after your hit before it runs',
    find: 'function hitByMe() { const off = (b.x - px) / 0.11, lx = cl(b.x + off * 0.35 + pv * 0.18 + (Math.random() - 0.5) * 0.06, -TW + 0.06, TW - 0.06), lz = 2.25 + Math.random() * 0.5;\n        send(0, lx, lz); rally++;',
    replace: "function hitByMe(sv) { const off = sv ? 0 : cl((b.x - pxT) / (dMe(wMe >= 0.5 ? 1 : -1) + RP + ASSIST), -1, 1), lx = cl(b.x + off * 0.45 + cl(pv, -3, 3) * 0.18 + (Math.random() - 0.5) * 0.06, -TW + 0.06, TW - 0.06), lz = 2.25 + Math.random() * 0.5;\n        send(0, lx, lz); rally++; myHitAt = tNow; opSide = 0;",
  },
  {
    file: 'yg-pong.js',
    why: '(when you last hit it)',
    find: 'let px = 0, pxT = 0, pv = 0,',
    replace: 'let myHitAt = -9, px = 0, pxT = 0, pv = 0,',
  },
  {
    file: 'yg-pong.js',
    why: 'they play away from you more (as often as their skill, 40-85 %, was 24-51 %): you can reach every ball now',
    find: 'aim = Math.random() < skill * 0.6 ? away * (0.3 + Math.random() * 0.25)',
    replace: 'aim = Math.random() < skill ? away * (0.3 + Math.random() * 0.25)',
  },
  {
    file: 'yg-pong.js',
    why: 'their angled shots cross your line no further out than 0.95 m (a ball keeps going sideways after it bounces: aimed 0.55 m out at a short spot, it crossed your line 1.1 m out)',
    find: 'send(1, cl(aim, -TW + 0.08, TW - 0.08), 0.8 + Math.random() * 0.55); rally++;',
    replace: 'const lz = 0.8 + Math.random() * 0.55, kx = (b.z - ZP) / (b.z - lz); let lx = cl(aim, -TW + 0.08, TW - 0.08); const xc = b.x + (lx - b.x) * kx; if (Math.abs(xc) > XCM) lx = b.x + (Math.sign(xc) * XCM - b.x) / kx;\n        send(1, cl(lx, -TW + 0.08, TW - 0.08), lz); rally++;',
  },
  {
    file: 'yg-pong.js',
    why: 'a ball of theirs that reaches you without landing on your side is out: your point (you lost it, or returned it); you reach it from just past your body\'s middle to just past your paddle',
    find: 'if (b.vz < 0 && pz >= ZP && b.z < ZP && b.y < TY + 0.75) { if (Math.abs(b.x - px) < 0.13) { if (b.bounces === 1 || b.side === 1 && b.bounces >= 1) hitByMe(); else if (b.bounces === 0) { hitByMe(); } } }',
    replace: "if (b.vz < 0 && pz >= ZP && b.z < ZP) { if (b.bounces === 0) point(true, 'Out!'); else if (b.y < TY + 0.75 && reachMe(b.x)) hitByMe(); }",
  },
  {
    file: 'yg-pong.js',
    why: 'and yours that reaches them without landing is out: their point (they returned it, or you won it); they miss less at random (1-5 %, was 3-32 %) and more when they have to stretch for it (up to +15 % at the paddle\'s edge), so the points you win are mostly ones you made',
    find: 'if (b.vz > 0 && pz <= ZO && b.z > ZO && b.y < TY + 0.75) { const pMiss = cl(0.05 + rally * 0.012 - (skill - 0.5) * 0.12, 0.03, 0.32); if (Math.abs(b.x - ox) < 0.13 && Math.random() > pMiss) hitByOpp(); else if (Math.abs(b.x - ox) < 0.2) { swingO = tNow; } }',
    replace: "if (b.vz > 0 && pz <= ZO && b.z > ZO) { if (b.bounces === 0) point(false, 'Out'); else if (b.y < TY + 0.75) { const dx = Math.abs(b.x - faceOp()), pMiss = cl(0.01 + rally * 0.002 + dx / 0.13 * 0.15 - (skill - 0.5) * 0.08, 0.01, 0.4); if (dx < 0.13 && Math.random() > pMiss) hitByOpp(); else if (dx < 0.2) { swingO = tNow; } } }",
  },
  {
    file: 'yg-pong.js',
    why: 'your creature leans by itself, up to ASSIST, while the ball comes to you, so the paddle (on the side the ball comes) meets it (the how-to: "your creature runs to the ball")',
    find: 'update(dt, t) { tNow = t; const px0 = px; px += (pxT - px) * (1 - Math.exp(-dt * 12));',
    replace: "update(dt, t) { tNow = t; const px0 = px; let tgt = pxT; if (b && phase === 'play' && b.vz < 0 && b.z > ZP) { const tz = (ZP - b.z) / b.vz, gx = b.x + b.vx * tz, s = Math.abs(gx - pxT) > 0.04 ? Math.sign(gx - pxT) : meUT; tgt = cl(pxT + cl(gx - s * dMe(s) - pxT, -ASSIST, ASSIST), -PXM, PXM); } if (!stillNow(t)) px += (tgt - px) * (1 - Math.exp(-dt * 12));",
  },
  {
    file: 'yg-pong.js',
    why: 'the opponent starts after your hit (0.12-0.16 s, less as it gets better), runs slower (1.0-1.3 m/s, was 1.5-2.1) and as far out as you can; it takes the ball in the paw on the ball\'s side and runs so that paddle meets it',
    find: 'if (b && phase === \'play\' && b.vz > 0) { const tz = (ZO - b.z) / b.vz, gx = b.x + b.vx * tz, err = (1 - skill) * 0.16 * Math.sin(t / 300 + rally); oxT = cl(gx + err, -TW, TW); }',
    replace: "if (b && phase === 'play' && b.vz > 0) { if (t - myHitAt > (0.2 - skill * 0.1) * 1000) { const tz = (ZO - b.z) / b.vz, gx = b.x + b.vx * tz, err = (1 - skill) * 0.16 * Math.sin(t / 300 + rally); if (Math.abs(gx - ox) > 0.04) opSide = Math.sign(gx - ox); else if (!opSide) opSide = opUT; oxT = cl(gx - opSide * dOp(opSide) + err, -OXM, OXM); } }",
  },
  {
    file: 'yg-pong.js',
    why: '(its speed)',
    find: 'const sp = 0.9 + skill * 1.4, ox0 = ox;',
    replace: "const sp = stillNow(t) ? 0 : 0.7 + skill * 0.7, ox0 = ox;",
  },
  {
    file: 'yg-pong.js',
    why: '(your swing starts when the ball will be within reach)',
    find: 'if (tz < 0.075 && Math.abs(gx - px) < 0.2) swingP = t + tz * 1000 - 60;',
    replace: "if (tz < 0.075 && reachMe(gx, 0.08)) swingP = t + tz * 1000 - 60;",
  },
  {
    file: 'yg-pong.js',
    why: 'no dust puffs: they were for your feet, which are below the screen since the game went landscape, so they were pushed up onto the table',
    find: "if (Math.abs(pv - pvPrev) > 9 * dt * 60 * 0.05 && Math.abs(pv) > 1.2 && t > dustAt) { dustAt = t + 260; const f = P(px - 0.2, 0, 0.2); ctx.burst(f[0], Math.min(H - 40, f[1]), 'dust', 4, { v: 50, life: 0.5, layer: fg }); } pvPrev = pv;",
    replace: 'pvPrev = pv;',
  },
  {
    file: 'yg-pong.js',
    why: 'the paddle goes to the side you move to (the user, 2026-12-07: "if we take the character to the left, the bat and the character are towards the left, to the right towards the right, ours and the other team\'s"; then: "the moment the character walks left, even 1 step, move him to the left position, with a transition instead of just jumping"): held out to the left in the other paw, the body turned that way (yaw 210, the mirror of 150; them -8, the mirror of 8). Handed across in front of the body over 0.28 s while the body turns; the body stays where it is',
    find: "if (!api._done) poseCreature(me, ME, swingPose(windMe, t - swingP), runMe, dt, 180, 150 + cl(pv * 6, -14, 14), { tilt: cl(pv * 5, -7, 7), smile: phase === 'point' ? 0 : 0.2 });\n          poseCreature(opp, OP, swingPose(windOp, t - swingO), runOp, dt, 0, cl(-ov * 6, -16, 16) + 8, { tilt: cl(-ov * 5, -7, 7) });",
    replace: "const fc = reactF(t);\n          { // the paddle goes to the side you move to, the moment you move (the body turns that way); in the last 0.45 s before the ball reaches you, to the\n            // side it'll reach you on; never during a swing. Them the same (as the ball comes, the paw they've picked to take it with). Handed across in SWT s\n            const swM = t - swingP > -60 && t - swingP < 450, swO = t - swingO > -60 && t - swingO < 450;\n            if (!swM && !api._done) { let s = 0; if (b && phase === 'play' && b.vz < 0 && b.z > ZP) { const tz = (ZP - b.z) / b.vz, gx = b.x + b.vx * tz; if (tz < 0.45 && Math.abs(gx - px) > 0.04) s = Math.sign(gx - px); } if (!s && Math.abs(pv) > 0.3) s = Math.sign(pv); if (s) meUT = s; }\n            if (!swO) { let s = b && phase === 'play' && b.vz > 0 ? opSide : 0; if (!s && Math.abs(ov) > 0.3) s = Math.sign(ov); if (s) opUT = s; }\n            const st = 2 * dt / SWT; meU += cl(meUT - meU, -st, st); opU += cl(opUT - opU, -st, st); wMe = SM((meU + 1) / 2); wOp = SM((opU + 1) / 2);\n            // while they react, turned to you, the paddle is held behind the body (propK -999: under every part), so it never covers the face\n            if (me.I) { me.I.propArm = (wMe >= 0.5 ? ME : MEL).arm; me.I.propK = fc > 0.5 ? -999 : ME.pk; } if (opp.I) { opp.I.propArm = (wOp >= 0.5 ? OP : OPL).arm; opp.I.propK = fc > 0.5 ? -999 : null; } }\n          if (!api._done) rMe = poseCreature(me, ME, MEL, wMe, swingPose(windMe, t - swingP), runMe, dt, 180, cl(pv * 6, -14, 14), { tilt: cl(pv * 5, -7, 7), smile: phase === 'point' ? 0 : 0.2 }, 1 - fc);\n          rOp = poseCreature(opp, OP, OPL, wOp, swingPose(windOp, t - swingO), runOp, dt, 0, cl(-ov * 6, -16, 16), { tilt: cl(-ov * 5, -7, 7) }, 1 - fc);",
  },
  {
    file: 'yg-pong.js',
    why: '(each hand\'s paw is measured on its own, once the turn has settled)',
    find: 'if (t > 600 && ME.offN < 6 && windMe < 0.05 && t - swingP > 700 && runMe < 0.05) learn(me, ME); if (t > 600 && OP.offN < 6 && windOp < 0.05 && t - swingO > 700 && runOp < 0.05) learn(opp, OP);',
    replace: "{ const mq = meU === 1 && !fc ? ME : meU === -1 && !fc ? MEL : null, oq = opU === 1 && !fc ? OP : opU === -1 && !fc ? OPL : null; if (mq && t > 600 && mq.offN < 6 && windMe < 0.05 && t - swingP > 700 && runMe < 0.05) learn(me, mq); if (oq && t > 600 && oq.offN < 6 && windOp < 0.05 && t - swingO > 700 && runOp < 0.05) learn(opp, oq); }",
  },
  {
    file: 'yg-pong.js',
    why: '(them placed the same way: the middle of the body at ox)',
    find: '{ const g = P(ox, TY + 0.12, ZO), k = OPSZ / 100; opp.set(g[0] - OP.off[0] * k, g[1] - OP.off[1] * k, OPSZ); }',
    replace: "{ const g = P(ox, TY + 0.12, ZO), k = OPSZ / 100; opp.set(g[0], g[1] - lerp(OPL.off[1], OP.off[1], wOp) * k - hopY(false, OPSZ), OPSZ); }",
  },
  {
    file: 'yg-pong.js',
    why: '(the tests\' state: the paws in use)',
    find: 'off: ME.off.map(v => +v.toFixed(1)), offO: OP.off.map(v => +v.toFixed(1))',
    replace: "off: (wMe >= 0.5 ? ME : MEL).off.map(v => +v.toFixed(1)), offO: (wOp >= 0.5 ? OP : OPL).off.map(v => +v.toFixed(1)), hand: wMe >= 0.5 ? 'right' : 'left', handO: wOp >= 0.5 ? 'right' : 'left', u: +meU.toFixed(2), uO: +opU.toFixed(2), ox: +ox.toFixed(2)",
  },
  {
    file: 'yg-pong.js',
    why: '(the ball they serve sits on their paddle\'s face)',
    find: 'ox = lerp(ox, 0, 0.1); b.x = ox;',
    replace: 'ox = lerp(ox, 0, 0.1); b.x = faceOp();',
  },
  {
    file: 'yg-pong.js',
    why: '(their swing starts when the ball will be at their paddle)',
    find: 'if (tz < 0.075 && Math.abs(gx - ox) < 0.2) swingO = t + tz * 1000 - 60;',
    replace: 'if (tz < 0.075 && Math.abs(gx - faceOp()) < 0.2) swingO = t + tz * 1000 - 60;',
  },
  {
    file: 'yg-pong.js',
    why: '(what the finger lines up with now)',
    find: '// the finger lines up with the paddle on screen, pan included',
    replace: '// the finger lines up with the middle of your creature on screen, pan included',
  },
  {
    file: 'yg-pong.js',
    why: '(the paddle\'s layer is let go with the game)',
    find: '[me, opp].forEach(c => { if (c.I) { c.I.propFn = null; c.I.propArm = null; } });',
    replace: '[me, opp].forEach(c => { if (c.I) { c.I.propFn = null; c.I.propArm = null; c.I.propK = null; } });',
  },
  {
    file: 'yg-pong.js',
    why: 'a point\'s reaction (the user, 2026-12-07: "when we score a point, the character turns to us and does the happy animation with jumping, the losing character starts crying; and when we lose, our character turns to us and starts crying and the other one jumps for joy"): the winner plays happy (was you happy, them surprised; them happy and you nothing when they scored), the loser cry (quiet crying, tears)',
    find: "me.play('happy'); opp.play('surprised'); } else { ctx.toast(why || 'Point ' + okName, W / 2, H * 0.42, '#ffffff'); SFX.miss(); opp.play('happy'); }",
    replace: "me.play('happy'); opp.play(CRY); } else { ctx.toast(why || 'Point ' + okName, W / 2, H * 0.42, '#ffffff'); SFX.miss(); me.play(CRY); opp.play('happy'); } ptWin = !!win; ptIdle = 0;",
  },
  {
    file: 'yg-pong.js',
    why: '(the reaction takes 2.4 s before the next serve, was 1.2)',
    find: "if (phase === 'point' && t - ph0 > 1200) {",
    replace: "if (phase === 'point' && !ptIdle && t - ph0 >= PTB && !ptDone()) { ptIdle = 1; me.play('idle'); opp.play('idle'); }\n          if (phase === 'point' && t - ph0 > PTE) {",
  },
  {
    file: 'yg-pong.js',
    why: 'a bigger ball (the user, 2026-12-07: "the ball is way too small, enlarge it a little"): drawn 1.4x its size (radius 6.6 stage px near you, was 4.7; 3.4 at their end, was 2.4); its trail a bit wider. Only the drawing: it bounces and clears the net as before',
    find: 'r = Math.max(2.4, BR * s[2]);',
    replace: 'r = Math.max(3.4, BR * s[2] * 1.4);',
  },
  {
    file: 'yg-pong.js',
    why: '(the trail to match)',
    find: "trail = S('path', { fill: 'none', stroke: '#ffffff', 'stroke-width': 3,",
    replace: "trail = S('path', { fill: 'none', stroke: '#ffffff', 'stroke-width': 4,",
  },
  // ---- REDESIGN_V8 (2026-11-14): the wood look; the lettering's purple outline and lavender white turn brown and cream ----
  {
    file: 'main-menu.js',
    why: 'the gold lettering\'s outline is the wood\'s brown, not purple (REDESIGN_V8)',
    find: "    gold: { f: ['#fffbe6', '#ffe57e', '#ffbe2e', '#f08c10'], o: '#3d1268', w: 1 },",
    replace: "    gold: { f: ['#fffbe6', '#ffe57e', '#ffbe2e', '#f08c10'], o: '#6b4426', w: 1 },",
  },
  {
    file: 'main-menu.js',
    why: 'the white lettering: cream to warm, with a brown outline (was lavender and purple)',
    find: "    white: { f: ['#ffffff', '#ffffff', '#f6eeff', '#e4d4ff'], o: '#3d1268' },",
    replace: "    white: { f: ['#ffffff', '#ffffff', '#fff6e2', '#ffe6b8'], o: '#6b4426' },",
  },
  {
    file: 'main-menu.js',
    why: 'the gold tab\'s icon in the wood\'s brown (was purple)',
    find: "ic(d, cls === 'v-gold' ? '#3d1268' : '#fff', 2.5)",
    replace: "ic(d, cls === 'v-gold' ? '#6b4426' : '#fff6e2', 2.5)",
  },
  {
    file: 'main-menu.js',
    why: 'no SQUAD logo in the top bar (REDESIGN_V8): MY HOUSE / CHARACTERS / SHOP move to the left',
    find: "hud.innerHTML = '<div class=\"mm-top\">' + ft('SQUAD', 'gold', 30, 'mm-logo') + '<div class=\"mm-tabs\">'",
    replace: "hud.innerHTML = '<div class=\"mm-top\"><div class=\"mm-tabs\">'",
  },
  {
    file: 'main-menu.js',
    why: 'a trophy button next to the gear opens Achievements (REDESIGN_V8: taken out of Settings)',
    find: "+ '<button class=\"mm-orb\" data-act=\"settings\" aria-label=\"Settings\">' + ic(GEAR, '#fff', 2.2) + '</button></div>'",
    replace: "+ (window.SquishMenu && window.SquishMenu.trophy ? '<button class=\"mm-orb sq-troph\" data-act=\"trophies\" aria-label=\"Achievements\">' + window.SquishMenu.trophy() + '</button>' : '') + '<button class=\"mm-orb\" data-act=\"settings\" aria-label=\"Settings\">' + ic(GEAR, '#fff', 2.2) + '</button></div>'",
  },
  {
    file: 'main-menu.js',
    why: 'the trophy button asks the app for its Achievements screen',
    find: "        else if (a === 'settings') { if (opts.onSettings) opts.onSettings(); else toast('Settings open in the full app'); }",
    replace: "        else if (a === 'settings') { if (opts.onSettings) opts.onSettings(); else toast('Settings open in the full app'); }\n        else if (a === 'trophies') { if (window.SquishApp && window.SquishApp.inApp) window.SquishApp.send('open', { what: 'achievements' }); else toast('Achievements open in the full app'); }",
  },
  {
    file: 'Main Menu.dc.html',
    why: 'the page under the menu while the house loads: warm dark brown, not dark purple (REDESIGN_V8)',
    find: 'body { margin:0; background:#24123f; }',
    replace: 'body { margin:0; background:#3a2210; }',
  },
  {
    file: 'Main Menu.dc.html',
    why: 'its glow: amber, not violet (REDESIGN_V8)',
    find: 'background:radial-gradient(ellipse at 50% 0%, #4a2a7a 0%, #24123f 70%);',
    replace: 'background:radial-gradient(ellipse at 50% 0%, #6b4426 0%, #3a2210 70%);',
  },
  {
    file: 'Main Menu.dc.html',
    why: '"Loading your house…" in cream, not lavender (REDESIGN_V8)',
    find: "font:700 22px/1 'Fredoka',sans-serif; color:#e8dcff; }",
    replace: "font:700 22px/1 'Fredoka',sans-serif; color:#ffe9c8; }",
  },
  // ---- round 11 (2026-11-14, the user's requests): app/menu.js does the new parts; these hand it the menu's insides ----
  {
    file: 'main-menu.js',
    why: 'app/menu.js gets the menu\'s insides (its layers, creature, state, helpers) and is told when the menu is up',
    find: '    draw(); layout(); mountRig();',
    replace: String.raw`    opts._x = { root, frame, world, scene, hots, stage, name, veil, hud, ov, fade, cre, selId, mountRig, nameDraw, hudDraw, draw, layout, toast, pageOpen, closePage, games, open, playGame, fitFT, Q, Lb, Sc,
      get geo() { return geo; }, get k() { return k; }, get busy() { return busy; }, set busy(v) { busy = v; }, get inside() { return inside; },
      get ctrl() { return ctrl; }, get sh() { return sh; }, get st() { return st; }, set preview(v) { preview = v; } };
    draw(); layout(); mountRig();
    if (window.SquishMenu && window.SquishMenu.mounted) window.SquishMenu.mounted(opts._x);`,
  },
  {
    file: 'main-menu.js',
    why: 'CREATURES is CHARACTERS (the user)',
    find: "tab('creatures', 'CREATURES', ",
    replace: "tab('creatures', 'CHARACTERS', ",
  },
  {
    file: 'main-menu.js',
    why: 'MY HOUSE is CRIBFLUF (the user, 2026-11-16)',
    find: "tab('house', 'MY HOUSE', ",
    replace: "tab('house', 'CRIBFLUF', ",
  },
  {
    file: 'main-menu.js',
    why: 'no GAMES tab (the user): PLAY is the way to the games',
    find: "+ tab('games', 'GAMES', 'M6 9h12a3 3 0 0 1 3 3v2a3 3 0 0 1-5.4 1.8L14.5 14h-5l-1.1 1.8A3 3 0 0 1 3 14v-2a3 3 0 0 1 3-3Z M8 11v3 M6.5 12.5h3', 'v-vel')",
    replace: '',
  },
  {
    file: 'main-menu.js',
    why: 'no "Let\'s play / Mini Games" board (the user): PLAY stays, on its own',
    find: String.raw`+ '<div class="mm-card mm-p v-vel">' + STARG + gems() + '<div class="k">LET\'S PLAY</div><div class="ttl">' + ft('Mini Games', 'gold', 21) + '</div>'`,
    replace: String.raw`+ '<div class="mm-card sq-solo">'`,
  },
  {
    file: 'main-menu.js',
    why: 'the board\'s "All 5 games ready!" line goes with it',
    find: String.raw`+ '<div class="sub">' + (nOpen === G.length ? 'All ' + G.length + ' games ready!' : nOpen + ' ready · ' + (G.length - nOpen) + ' open at Lv ' + Sc.ROOMS.backyard.lv) + '</div>'`,
    replace: '',
  },
  {
    file: 'main-menu.js',
    why: 'and so do its game icons',
    find: String.raw`+ '<div class="icons">' + G.slice(0, 8).map(g => '<i class="' + (open(g) ? '' : 'lk') + '" title="' + esc(g.name) + '">' + (g.icon || squishIcon()) + '</i>').join('') + '</div>'`,
    replace: '',
  },
  {
    file: 'main-menu.js',
    why: 'PLAY on its own: bigger, with a glint running across it',
    find: String.raw`'<button class="mm-play mm-p tip v-gold" data-act="play" aria-label="Play">' + ft('PLAY', 'whiteB', 30) + '</button></div>'`,
    replace: String.raw`'<button class="mm-play mm-p tip v-gold" data-act="play" aria-label="Play"><span class="sq-glint"></span>' + ft('PLAY', 'whiteB', 34) + '</button></div>'`,
  },
  {
    file: 'main-menu.js',
    why: 'no "Cozy home" / "Next: room" pills (the user); the crest is alive (app/menu.js) and opens the Level Pass',
    find: String.raw`+ '<div class="mm-lv"><div class="tag"><div class="h mm-p tip v-gold" data-act="house">' + st.tierName + '</div>' + (st.next ? '<div class="n mm-p tip v-vel" data-act="house"><span class="tx-w" style="display:flex;align-items:center;gap:4px">' + LOCK + 'Next: ' + st.next.name + ' · Lv ' + st.next.lv + '</span></div>' : '<div class="n mm-p tip v-vel" data-act="house"><span class="tx-w">Every room is open!</span></div>') + '</div><div data-act="house">' + crest(st.L) + '</div></div>';`,
    replace: String.raw`+ '<div class="mm-lv"><div class="sq-crest" data-act="level" role="button" aria-label="Level Pass">' + (window.SquishMenu ? window.SquishMenu.crest(st.L, crest) : crest(st.L)) + '</div></div>';`,
  },
  {
    file: 'main-menu.js',
    why: 'CHARACTERS opens the full Characters screen (app/menu.js), not the small picker',
    find: "if (t === 'creatures') openPicker();",
    replace: "if (t === 'creatures') { if (!(window.SquishMenu && window.SquishMenu.characters(opts._x))) openPicker(); }",
  },
  {
    file: 'main-menu.js',
    why: 'PLAY walks to the Game Park (app/menu.js); the crest opens the Level Pass',
    find: "        if (a === 'play') openGames();",
    replace: "        if (a === 'level') { if (window.SquishMenu) window.SquishMenu.levels(opts._x); else goHome('living'); }\n        else if (a === 'play') { if (!(window.SquishMenu && window.SquishMenu.play(opts._x))) openGames(); }",
  },
  // ---- performance (2026-11-14): the scene is drawn still; the weather moves on its own layer (app/menu.js) ----
  {
    file: 'rive-rig.js',
    why: 'every creature on its own layer: its frame-by-frame redraw no longer repaints the room / scene under it (opacity, not transform: a transform hint would freeze its sharpness when the house zooms)',
    find: "const wrap = document.createElement('div'); wrap.style.cssText = 'position:relative;width:100%;height:100%;touch-action:none;cursor:pointer;user-select:none;-webkit-user-select:none;';",
    replace: "const wrap = document.createElement('div'); wrap.style.cssText = 'position:relative;width:100%;height:100%;touch-action:none;cursor:pointer;user-select:none;-webkit-user-select:none;will-change:opacity;';",
  },
  {
    file: 'rive-rig.js',
    why: 'creatures: every other frame when the phone cannot keep 60 (app/perf.js), none at all while hidden (sqHold); a creature\'s house moves are built before its first frame (SquishLazy, app/perf.js)',
    find: "function loop(now) { raf = ALL.size ? requestAnimationFrame(loop) : 0; const dt = clamp((now - (last || now - 16)) / 1000, 0.001, 1 / 20); last = now; ALL.forEach(I => { try { tick(I, now, dt); } catch (e) { if (!I.err) { I.err = 1; console.error('RiveRig', e); } } }); }",
    // PERF 2026-11-20: at step N each creature is drawn every Nth frame, but they take turns (creature j on the frames where
    // (j + frame) % N == 0): every frame draws 1/N of them, instead of all of them on one frame and none on the next. On the
    // Galaxy A16 the house's 4-5 creatures together took ~25 ms, so the frames that drew them missed the 16.7 ms vsync and
    // the house ran at ~35 fps unevenly; half of them a frame fits, and the house draws 60 even frames. Each creature keeps
    // its own dt (the time since it was last drawn).
    replace: "function loop(now) { const SP = window.SquishPerf; if (SP && SP.freeze) { if (raf) cancelAnimationFrame(raf); raf = 0; last = now; clearTimeout(loop.fz); const back = () => { if (SP.freeze) { loop.fz = setTimeout(back, 120); return; } if (!raf && ALL.size) raf = requestAnimationFrame(loop); }; loop.fz = setTimeout(back, 120); return; } raf = ALL.size ? requestAnimationFrame(loop) : 0; const N = SP && SP.rigStride ? SP.rigStride() : 1, F = loop.f = ((loop.f || 0) + 1) % 997920; let j = 0; last = now; const c0 = performance.now(); ALL.forEach(I => { if (I.sqHold) return; if ((j++ + F) % N) return; if (I.key && window.SquishLazy) window.SquishLazy.need(I.key); const dt = clamp((now - (I.sqT || now - 16 * N)) / 1000, 0.001, 1 / 20); I.sqT = now; try { tick(I, now, dt); } catch (e) { if (!I.err) { I.err = 1; console.error('RiveRig', e); } } }); if (SP && SP.rigCost && j) SP.rigCost(performance.now() - c0, N); }",
  },
  // ---- memory (2026-11-14): every creature's house moves were built at page load (~230 MB); now on demand ----
  {
    file: 'house-moves.js',
    why: 'the house builders keep each creature\'s calls until it is drawn (SquishLazy in app/perf.js): only the creatures on screen get their moves built',
    find: "  if (window.HouseCreatures) window.HouseCreatures.forEach(f => f(R.HOUSE));\n  window.HouseCreatures = { push: f => f(R.HOUSE) };",
    replace: "  if (window.SquishLazy) window.SquishLazy.house(R.HOUSE);\n  if (window.HouseCreatures) window.HouseCreatures.forEach(f => f(R.HOUSE));\n  window.HouseCreatures = { push: f => f(R.HOUSE) };",
  },
  {
    file: 'rive-rig.js',
    why: 'a pose asked for by name and creature (thumbnails, _pose) builds that creature\'s house moves first',
    find: "  function poseAt(name, t, key) {\n",
    replace: "  function poseAt(name, t, key) {\n    if (key && window.SquishLazy) window.SquishLazy.need(key);\n",
  },
  {
    file: 'main-menu.js',
    why: 'the menu\'s picture without its animations (they repainted the whole full-screen SVG, blur filters included, every frame: ~30 fps on a weak phone)',
    find: 'function draw() { st = Sc.state({ level: level(), season: season === \'auto\' ? null : season }); scene.innerHTML = Sc.svg(st);',
    replace: 'function draw() { st = Sc.state({ level: level(), season: season === \'auto\' ? null : season }); scene.innerHTML = window.SquishMenu && window.SquishMenu.still ? window.SquishMenu.still(Sc.svg(st), st, scene) : Sc.svg(st);',
  },
  {
    file: 'main-menu-scene.js',
    why: 'rain, snow and birds: app/menu.js draws them on a layer the GPU slides (no repaint), so the scene leaves them out',
    find: '  function weather(st) {\n',
    replace: '  function weather(st) {\n    if (window.SquishMenu && window.SquishMenu.still) return \'\';\n',
  },
  {
    file: 'main-menu-scene.js',
    why: 'no "Lv n · room" sign hanging on each locked part of the house (the user: not needed). The boards stay, so locked still shows.',
    find: '  function lockSign(x, y, lv, name, sc) {\n',
    replace: '  function lockSign(x, y, lv, name, sc) {\n    if (window.SquishMenu) return \'\';\n',
  },
  {
    file: 'main-menu-scene.js',
    why: 'a road from the creature\'s pad to the left edge, where it joins the Game Park\'s road (the user: connect them)',
    find: '    // the pad the creature stands on (a soft lit stone)\n',
    replace: '    if (window.SquishMenu && window.SquishMenu.houseRoad) g += window.SquishMenu.houseRoad(st, c0, c1, mix);\n    // the pad the creature stands on (a soft lit stone)\n',
  },
  {
    file: 'main-menu-scene.js',
    why: 'no stone pad (the user: "the carpet") under the creature: it stands on the path',
    find: "    g += '<ellipse cx=\"500\" cy=\"420\" rx=\"118\" ry=\"24\" fill=\"url(#mmPadGlow)\"/>",
    replace: "    if (!window.SquishMenu) g += '<ellipse cx=\"500\" cy=\"420\" rx=\"118\" ry=\"24\" fill=\"url(#mmPadGlow)\"/>",
  },
  {
    file: 'main-menu-scene.js',
    why: '2026-11-24 (the user: the big front apple tree had its right side hidden under the tree to its right): the nearer tree (its foot lower on the screen, y 372) is drawn after the farther one (y 330), so it\'s in front. (Each tree\'s shape comes from its own seed: the order changes nothing else.)',
    find: 'g += tree(92, 372, 1.55, st, 9, { fruit: true }) + tree(178, 330, 0.95, st, 10) + ',
    replace: 'g += tree(178, 330, 0.95, st, 10) + tree(92, 372, 1.55, st, 9, { fruit: true }) + ',
  },
  {
    file: 'main-menu-scene.js',
    why: 'the front-left bush stood where that road runs: it moves to the roadside, below it',
    find: 'g += bush(40, 420, 1.4, st, 21) + ',
    replace: 'g += bush(40, 466, 1.4, st, 21) + ',
  },
  {
    file: 'main-menu-scene.js',
    why: 'the Game Park (left of the house): the same sky, grass, trees and weather, drawn by app/menu.js',
    find: '    let g = defs + sky(st) + ground(st);',
    replace: String.raw`    if (st.park && window.SquishMenu && window.SquishMenu.parkArt) {
      let pg = defs + window.SquishMenu.parkArt(st, { sky, ground, tree, bush, palm, weather, mix, rnd, SS });
      const pu = 'mm' + (++UID) + '_'; pg = pg.replace(/(id="|url\(#)mm/g, '$1' + pu);
      return '<svg xmlns="http://www.w3.org/2000/svg" viewBox="0 0 1000 460" preserveAspectRatio="xMidYMax slice" width="100%" height="100%" style="display:block">' + pg + '</svg>';
    }
    let g = defs + sky(st) + ground(st);`,
  },
  // REDESIGN_V9 (2026-11-16, the user's zip): the trip home gets its loading screen, "Heading home" (app/menu.js
  // headingHome): after the walk to the door, night falls on the house while the house loads underneath, then the
  // camera flies in through the door as before. These three let the trip, the house and the loader meet.
  {
    file: 'main-menu.js',
    why: 'the trip home: the house starts loading as the creature reaches the door, under the Heading home screen (PERF 2026-11-20: once that screen is on screen, HH.shown()); the fly-in waits for it',
    find: "      await tween(900, (e, t) => { world.style.transform = 'scale(' + (1 + 5.2 * e).toFixed(3) + ')'; veil.style.opacity = t > 0.45 ? Math.min(1, (t - 0.45) / 0.5).toFixed(3) : 0; }, easeIn);\n      veil.style.pointerEvents = 'auto'; inside = true; busy = false;\n      const r = frame.getBoundingClientRect();\n      if (opts.onHome) opts.onHome(room || 'living', r);",
    replace: "      const HH = window.SquishMenu && window.SquishMenu.headingHome && opts.onHome ? window.SquishMenu.headingHome(frame, world, st) : null;\n      if (HH) { await HH.shown(); opts.onHome(room || 'living', frame.getBoundingClientRect()); if ((await HH.ready()) === 'cancel') { inside = true; busy = false; back(); return; } HH.zoom(); }\n      await tween(900, (e, t) => { world.style.transform = 'scale(' + (1 + 5.2 * e).toFixed(3) + ')'; veil.style.opacity = t > 0.45 ? Math.min(1, (t - 0.45) / 0.5).toFixed(3) : 0; }, easeIn);\n      veil.style.pointerEvents = 'auto'; inside = true; busy = false;\n      const r = frame.getBoundingClientRect();\n      if (HH) HH.end(); else if (opts.onHome) opts.onHome(room || 'living', r);",
  },
  {
    file: 'Main Menu.dc.html',
    why: 'the house is ready when it says so (its state.ready, after its first room is set up), not only when it has more than 12 pictures: a house with few things in it (11) always waited out the 12 s limit',
    find: "const el = this._hs, ok = el && el.querySelectorAll('svg').length > 12;",
    replace: "const el = this._hs, sh = window.__sh, ok = el && (el.querySelectorAll('svg').length > 12 || !!(sh && !sh.dead && sh.state && sh.state.ready));",
  },
  {
    file: 'Main Menu.dc.html',
    why: 'the house has drawn: with the Heading home screen up, it fades in once the camera has flown in through the door',
    find: 'if (ok || Date.now() - t0 > 12000) { clearInterval(this._poll); setTimeout(() => this.setState({ hop: 1 }), ok ? 250 : 0); }',
    replace: 'if (ok || Date.now() - t0 > 12000) { clearInterval(this._poll); const show = () => { if (this.state.house) this.setState({ hop: 1 }); }; if (window.SquishMenu && window.SquishMenu.houseDrawn) window.SquishMenu.houseDrawn(show); else setTimeout(show, ok ? 250 : 0); }',
  },
  {
    file: 'Main Menu.dc.html',
    why: 'back while the house is still loading: the Heading home screen gives up and the creature walks back out',
    find: '  leaveHouse = () => { clearInterval(this._poll); this.setState({ hop: 0 });',
    replace: '  leaveHouse = () => { clearInterval(this._poll); if (window.SquishMenu && window.SquishMenu.houseLeft) window.SquishMenu.houseLeft(); this.setState({ hop: 0 });',
  },
  // 2026-11-17 (the user: "when exiting crib back to main home page, the character exits with his back and not his
  // front"): the design walks the creature out of the door still turned round from the walk in (spinOff 180) and only
  // turns it to face us once it is back on its spot. It now comes out facing us: turned while it is still unseen
  // (the walk in ends at opacity 0 and the walk out starts there), and no turn at the end.
  {
    file: 'main-menu.js',
    why: 'back from the house: the creature walks out of the door facing us, not with its back to us',
    find: "if (!inside || busy) return; busy = true; inside = false; veil.style.pointerEvents = 'none'; const I = ctrl && ctrl._I;",
    replace: "if (!inside || busy) return; busy = true; inside = false; veil.style.pointerEvents = 'none'; const I = ctrl && ctrl._I; if (I) { I.spinTw = null; I.spinOff = 0; }",
  },
  {
    file: 'main-menu.js',
    why: 'back from the house: no turn round on the spot (it already faces us)',
    find: '      const s0 = I ? I.spinOff || 0 : 0; await tween(430, e => { if (I) I.spinOff = s0 + 180 * e; }); if (I) I.spinOff = 0;\n',
    replace: '',
  },
  {
    file: 'Squad House v6.dc.html',
    why: "the Dance Room's speakers play the room's own built-in beat, not the design's song (music/rubber-band-hustle.mp3, which the build no longer ships: the user kept only Velvet Map Study, 2026-11-16)",
    find: "const want = !this.dead && this.state.cur === 'dance' && !!(this.jams && this.jams.size), MN = window.MovieNight;",
    replace: 'const want = false, MN = window.MovieNight;',
  },
  // ---- 2026-11-18, the user: "in the yard, the games, they will not be placable, they will be purchasable and each game
  // that is purchased will unlock in the yard games icon on the top right corner". A yard game's toy (the hoop, the
  // goal, the hopscotch court, the trampolines, the slides, the cornhole boards, the ping-pong table:
  // SquishApp.yardGameOf, app/games.js) is bought once, never placed, and buying it unlocks its game behind the
  // backyard's YARD GAMES button (which shows a NEW badge). ----
  {
    file: 'Squad House v6.dc.html',
    why: 'a yard game\'s toy is bought once, and any one of its toys (three slides, two trampolines) unlocks the game, so the others are not for sale after it (the catalog, buyR)',
    find: 'const D = this.rnDraw(r, 0) || {}, surf = !!D.surf; if (surf && this.H.rOwn[id]) return true;',
    replace: "const D = this.rnDraw(r, 0) || {}, surf = !!D.surf; if (surf && this.H.rOwn[id]) return true;\n    const YGb = window.SquishApp && window.SquishApp.yardGameOf && window.SquishApp.yardGameOf('R:' + id, r); if (YGb && YGb.open) { this.toast(YGb.name + (YGb.many ? ' are already unlocked: play them' : ' is already unlocked: play it') + ' in YARD GAMES'); return false; }",
  },
  {
    file: 'Squad House v6.dc.html',
    why: 'buying it unlocks its game: says so, and the YARD GAMES button gets its NEW badge',
    find: "this.save(); this.setState({ coins: this.coinCount() }); this.toast(SN(r) + ' is yours!'); return true;",
    replace: "this.save(); this.setState({ coins: this.coinCount() }); if (YGb) { this.toast(YGb.name + ' unlocked! Play ' + (YGb.many ? 'them' : 'it') + ' in YARD GAMES'); if (window.SquishApp.yardNew) window.SquishApp.yardNew(YGb.id); } else this.toast(SN(r) + ' is yours!'); return true;",
  },
  {
    file: 'Squad House v6.dc.html',
    why: '(the catalog\'s item card: is it a yard game\'s toy)',
    find: 'const can = free || coinsN >= r.cost, on = surf && own && this.rnIsOn(r);\n    const tg = this.rnTag(r, D);',
    replace: "const can = free || coinsN >= r.cost, on = surf && own && this.rnIsOn(r), YGd = window.SquishApp && window.SquishApp.yardGameOf && window.SquishApp.yardGameOf('R:' + r.id, r);\n    const tg = YGd ? {} : this.rnTag(r, D);   // (no \"Tap to start the game, needs 3 friends in the room\": it never stands in the room)",
  },
  {
    file: 'Squad House v6.dc.html',
    why: '(no "x1" on it, and no price once its game is unlocked: UNLOCKED needs the room)',
    find: "hasCnt: !surf && own > 0, cnt: 'x' + own, op: lk ? 0.55 : 1,",
    replace: "hasCnt: !surf && own > 0 && !YGo, pD: YGo && YGo.open ? 'none' : 'flex', cnt: 'x' + own, op: lk ? 0.55 : 1,",
  },
  {
    file: 'Squad House v6.dc.html',
    why: '(the price on the tile can be hidden: both pages of the catalog book)',
    count: 2,
    find: `<div style="display:flex; align-items:center; gap:3px; font-family:'Fredoka',sans-serif; font-weight:700; font-size:11.5px; color:#5b3418;">{{ c.price }}`,
    replace: `<div style="display:{{ c.pD }}; align-items:center; gap:3px; font-family:'Fredoka',sans-serif; font-weight:700; font-size:11.5px; color:#5b3418;">{{ c.price }}`,
  },
  {
    file: 'Squad House v6.dc.html',
    why: 'a bought one says UNLOCKED',
    find: "bTxt: lk ? 'LV ' + r.lv : st === 'own' ? (on ? 'IN USE' : 'OWNED') : 'BUY',",
    replace: "bTxt: lk ? 'LV ' + r.lv : st === 'own' ? (YGo ? 'UNLOCKED' : on ? 'IN USE' : 'OWNED') : 'BUY',",
  },
  {
    file: 'Squad House v6.dc.html',
    why: 'its card says it is unlocked, not how many you own',
    find: "own: surf ? (own ? (on ? 'Up in the ' + RLAB[hr] : 'You own this') : '') : (own ? 'You own ' + own : ''),",
    replace: "own: YGd ? (YGd.open ? 'Unlocked! Play ' + YGd.name + ' in YARD GAMES' : '') : surf ? (own ? (on ? 'Up in the ' + RLAB[hr] : 'You own this') : '') : (own ? 'You own ' + own : ''),",
  },
  {
    file: 'Squad House v6.dc.html',
    why: 'its card says what buying it does',
    find: 'desc: NT(r), hasDesc: !!NT(r),',
    replace: "desc: YGd ? 'A yard game: buying it unlocks ' + YGd.name + ' in YARD GAMES (the button top right in the Backyard). It isn\\'t placed in the yard.' : NT(r), hasDesc: !!(YGd || NT(r)),",
  },
  {
    file: 'Squad House v6.dc.html',
    why: 'no second copy',
    find: 'canBuy: !lk && !(surf && own), price: String(r.cost),',
    replace: 'canBuy: !lk && !(surf && own) && !(YGd && YGd.open), price: String(r.cost),',
  },
  {
    file: 'Squad House v6.dc.html',
    why: 'and no Place it',
    find: "hasPlace: !lk && own > 0 && !on, placeTxt: surf ? 'Put it up' : 'Place it',",
    replace: "hasPlace: !lk && own > 0 && !on && !YGd, placeTxt: surf ? 'Put it up' : 'Place it',",
  },
  {
    file: 'Squad House v6.dc.html',
    why: 'the catalog\'s tile shows a bought one as owned (one copy), not for sale again',
    find: "st = lk ? 'lock' : surf && own ? 'own' : 'buy';",
    replace: "YGo = window.SquishApp && window.SquishApp.yardGameOf && window.SquishApp.yardGameOf('R:' + r.id, r), st = lk ? 'lock' : (surf && own) || (YGo && YGo.open) ? 'own' : 'buy';",
  },
  {
    file: 'Squad House v6.dc.html',
    why: 'Renovate\'s tray of things to place leaves the yard games\' toys out',
    find: "if (tab === 'furn') return Object.keys(H.owned).filter(t => X.CAT[t] && X.CAT[t].reno && X.CAT[t].room === rk && this.freeCount(t) > 0)",
    replace: "if (tab === 'furn') return Object.keys(H.owned).filter(t => X.CAT[t] && X.CAT[t].reno && X.CAT[t].room === rk && this.freeCount(t) > 0 && !(window.SquishApp && window.SquishApp.yardGameOf && window.SquishApp.yardGameOf(t)))",
  },
  {
    file: 'Squad House v6.dc.html',
    why: 'one already standing in the yard (placed before) is taken out; it stays bought, so its game stays unlocked',
    find: 'this.H = { owned: s.owned || {}, rooms: s.rooms || {},',
    replace: 'this.H = { owned: s.owned || {}, rooms: window.SquishApp && window.SquishApp.yardStrip ? window.SquishApp.yardStrip(s.rooms || {}) : (s.rooms || {}),',
  },
  {
    file: 'Squad House v6.dc.html',
    why: '(the house\'s other catalog, the same rules: bought once, never placed)',
    find: 'if (M.surf && this.H.sOwn[id]) return;',
    replace: "if (M.surf && this.H.sOwn[id]) return; const YGa = window.SquishApp && window.SquishApp.yardGameOf && window.SquishApp.yardGameOf(id, M); if (YGa && YGa.open) { this.toast(YGa.name + (YGa.many ? ' are already unlocked: play them' : ' is already unlocked: play it') + ' in YARD GAMES'); return; }",
  },
  {
    file: 'Squad House v6.dc.html',
    why: '(its buying says so too)',
    find: "this.save(); this.setState({ coins: this.coinCount() }); this.toast(M.n + ' is yours!');",
    replace: "this.save(); this.setState({ coins: this.coinCount() }); if (YGa) { this.toast(YGa.name + ' unlocked! Play ' + (YGa.many ? 'them' : 'it') + ' in YARD GAMES'); if (window.SquishApp.yardNew) window.SquishApp.yardNew(YGa.id); } else this.toast(M.n + ' is yours!');",
  },
  {
    file: 'Squad House v6.dc.html',
    why: '(and its card has no Place it for them)',
    find: 'hasPlace: !locked && (M.surf ? own && !useHere : this.freeCount(M.id) > 0),',
    replace: 'hasPlace: !locked && !(window.SquishApp && window.SquishApp.yardGameOf && window.SquishApp.yardGameOf(M.id, M)) && (M.surf ? own && !useHere : this.freeCount(M.id) > 0),',
  },
  // ---- PERF 2026-11-20 (the user: "performance is very poor … in the crib at the lower part there's something white that
  // makes it look like we're not in full screen"). See webgame/README.md, "Performance, 2026-11-20". ----
  {
    file: 'main-menu.js',
    why: 'the scene is drawn as a picture (app/menu.js picture()); the door opens and shuts in the live scene: live from the start of the trip home',
    find: "      if (busy || inside || !geo) return; busy = true; closePage(); ov.querySelectorAll('.mm-pick').forEach(e => e.remove()); fade(false);",
    replace: "      if (busy || inside || !geo) return; busy = true; closePage(); ov.querySelectorAll('.mm-pick').forEach(e => e.remove()); fade(false); if (window.SquishMenu && window.SquishMenu.live) window.SquishMenu.live(true);",
  },
  {
    file: 'main-menu.js',
    why: 'back from the house: the menu is drawn again at once (it was hidden under the house: SquishMenu.cover), live (the door is open)',
    find: "veil.style.pointerEvents = 'none'; const I = ctrl && ctrl._I; if (I) { I.spinTw = null; I.spinOff = 0; }",
    replace: "veil.style.pointerEvents = 'none'; const I = ctrl && ctrl._I; if (I) { I.spinTw = null; I.spinOff = 0; } if (window.SquishMenu && window.SquishMenu.cover) { window.SquishMenu.live(true); window.SquishMenu.cover(); }",
  },
  {
    file: 'main-menu.js',
    why: '… and the picture again once the door has shut behind the creature',
    find: "      stage.classList.remove('walk'); doorOpen(0); stage.style.transform = ''; stage.style.opacity = '';",
    replace: "      stage.classList.remove('walk'); doorOpen(0); stage.style.transform = ''; stage.style.opacity = ''; if (window.SquishMenu && window.SquishMenu.live) window.SquishMenu.live(false);",
  },
  {
    file: 'main-menu.js',
    why: 'a page closing: the menu under it is drawn again in the same frame (hidden while the page covered it: SquishMenu.cover)',
    find: 'function closePage() {',
    replace: 'function closePage() { if (window.SquishMenu && window.SquishMenu.uncover) window.SquishMenu.uncover();',
  },
  {
    file: 'Main Menu.dc.html',
    why: 'the house fills the screen on any shape of screen: its box is the screen at the design\'s scale (852 wide, taller on a taller screen; 393 tall, wider on a wider one), not 852 x 393 scaled to the width (it left a cream strip along the bottom: app/menu.js houseBox)',
    find: "renderVals() { const r = this.state.r || { x: 0, y: 0, w: 852, h: 393, rr: '0' };",
    replace: "renderVals() { const r = this.state.r || { x: 0, y: 0, w: 852, h: 393, rr: '0' }, HB = (window.SquishMenu && window.SquishMenu.houseBox && window.SquishMenu.houseBox(r.w, r.h)) || { k: r.w / 852, w: 852, h: 393 };",
  },
  {
    file: 'Main Menu.dc.html',
    why: '(its scale and size)',
    find: 'hk: (r.w / 852).toFixed(4), hop: this.state.hop,',
    replace: 'hk: HB.k.toFixed(4), hiw: HB.w.toFixed(2), hih: HB.h.toFixed(2), hop: this.state.hop,',
  },
  {
    file: 'Main Menu.dc.html',
    why: '(the box)',
    find: '<div class="mm-house-in" ref="{{ houseRef }}" style="transform:scale({{ hk }});">',
    replace: '<div class="mm-house-in" ref="{{ houseRef }}" style="transform:scale({{ hk }}); width:{{ hiw }}px; height:{{ hih }}px;">',
  },
  {
    file: 'Main Menu.dc.html',
    why: '(the house in it, the box\'s size)',
    find: 'hint-size="852px,393px" style="position:absolute; left:0; top:0; width:852px; height:393px;"',
    replace: 'hint-size="852px,393px" style="position:absolute; left:0; top:0; width:100%; height:100%;"',
  },
  {
    file: 'Squad House v6.dc.html',
    why: 'the house\'s frame is the box the menu gives it (app/menu.js houseBox); the room, the catalog and the map stay 852 x 393 in its middle, the HUD on its edges',
    find: 'const BARE = !!this.props.bare, chrome = {',
    replace: "const BARE = !!this.props.bare, HB = (BARE && window.SquishMenu && window.SquishMenu.houseBox && window.SquishMenu.houseBox()) || { w: 852, h: 393 }; this._box = { frW: HB.w, rmX: (HB.w - 852) / 2, rmY: (HB.h - 393) / 2 };\n    const chrome = { frW: HB.w.toFixed(2), frH: HB.h.toFixed(2), rmX: this._box.rmX.toFixed(2), rmY: this._box.rmY.toFixed(2), rmT: (50 + this._box.rmY).toFixed(2), rmB: (393 + this._box.rmY).toFixed(2),",
  },
  {
    file: 'Squad House v6.dc.html',
    why: '(the frame)',
    find: 'margin:0 auto {{ pzM }}px; flex:none; width:852px; height:393px;',
    replace: 'margin:0 auto {{ pzM }}px; flex:none; width:{{ frW }}px; height:{{ frH }}px;',
  },
  {
    file: 'Squad House v6.dc.html',
    why: '(the room, in the middle: on a taller screen more of its floor and ceiling shows, which the room\'s picture already draws)',
    find: '<div style="position:absolute; left:0; top:50px; width:852px; height:393px; transform:scale({{ camK }}); transform-origin:426px 343px;',
    replace: '<div style="position:absolute; left:{{ rmX }}px; top:{{ rmT }}px; width:852px; height:393px; transform:scale({{ camK }}); transform-origin:426px 343px;',
  },
  {
    file: 'Squad House v6.dc.html',
    why: '(the catalog book, in the middle; its dimmed backdrop fills the frame)',
    find: '<div style="position:absolute; left:0; top:0; width:852px; height:393px; animation:hsPop 0.2s ease-out both;">',
    replace: '<div style="position:absolute; left:{{ rmX }}px; top:{{ rmY }}px; width:852px; height:393px; animation:hsPop 0.2s ease-out both;">',
  },
  {
    file: 'Squad House v6.dc.html',
    why: '(the house map, in the middle; its sea fills the frame)',
    find: '<div style="position:absolute; inset:0; transform-origin:{{ mapO }}; transform:{{ mapT }};',
    replace: '<div style="position:absolute; left:{{ rmX }}px; top:{{ rmY }}px; width:852px; height:393px; transform-origin:{{ mapO }}; transform:{{ mapT }};',
  },
  {
    file: 'Squad House v6.dc.html',
    why: '(a tap in the room: the frame\'s point to the room\'s, with the room in the middle of the frame)',
    find: 'const r = el.getBoundingClientRect(), k = 852 / r.width, K = this.camK || 1; return { x: 426 + ((e.clientX - r.left) * k - 426) / K, y: 343 + ((e.clientY - r.top) * k - 393) / K }; }',
    replace: 'const r = el.getBoundingClientRect(), B = this._box || { frW: 852, rmX: 0, rmY: 0 }, k = B.frW / r.width, K = this.camK || 1; return { x: 426 + ((e.clientX - r.left) * k - B.rmX - 426) / K, y: 343 + ((e.clientY - r.top) * k - B.rmY - 393) / K }; }',
  },
  {
    file: 'Squad House v6.dc.html',
    why: 'the house, once gone, is let go (window.__sh held the whole unmounted house and its rooms in memory for the rest of the session)',
    find: 'componentWillUnmount() { window.removeEventListener(\'resize\', this.onPz); this.dead = 1;',
    replace: 'componentWillUnmount() { window.removeEventListener(\'resize\', this.onPz); this.dead = 1; if (window.__sh === this) window.__sh = null;',
  },
  {
    file: 'main-menu.js',
    why: 'the camera\'s flight in through the door: the GPU plays it (app/menu.js zoom: the same curve and veil), so the house starting up under it can\'t freeze it',
    find: "await tween(900, (e, t) => { world.style.transform = 'scale(' + (1 + 5.2 * e).toFixed(3) + ')'; veil.style.opacity = t > 0.45 ? Math.min(1, (t - 0.45) / 0.5).toFixed(3) : 0; }, easeIn);",
    replace: "await ((window.SquishMenu && window.SquishMenu.zoom && window.SquishMenu.zoom(world, veil, true)) || tween(900, (e, t) => { world.style.transform = 'scale(' + (1 + 5.2 * e).toFixed(3) + ')'; veil.style.opacity = t > 0.45 ? Math.min(1, (t - 0.45) / 0.5).toFixed(3) : 0; }, easeIn));",
  },
  {
    file: 'main-menu.js',
    why: '… and back out of it (the house is taken down meanwhile)',
    find: "await tween(850, (e, t) => { world.style.transform = 'scale(' + (1 + 5.2 * (1 - e)).toFixed(3) + ')'; veil.style.opacity = Math.max(0, 1 - t / 0.55).toFixed(3); }, easeOut);",
    replace: "await ((window.SquishMenu && window.SquishMenu.zoom && window.SquishMenu.zoom(world, veil, false)) || tween(850, (e, t) => { world.style.transform = 'scale(' + (1 + 5.2 * (1 - e)).toFixed(3) + ')'; veil.style.opacity = Math.max(0, 1 - t / 0.55).toFixed(3); }, easeOut));",
  },
  {
    file: 'Squad House v6.dc.html',
    why: '(the map\'s sea round the map: its gradient carried on, top colour above it and bottom colour below, not one flat colour that showed as a seam at its sides on a wide screen)',
    find: '<div data-screen-label="House map" style="position:absolute; inset:0; z-index:1000; overflow:hidden; background:{{ mx.seaBg }};">',
    replace: '<div data-screen-label="House map" style="position:absolute; inset:0; z-index:1000; overflow:hidden; background:{{ mx.seaBg }}; background:linear-gradient(180deg, {{ mx.sea0 }} {{ rmY }}px, {{ mx.sea1 }} {{ rmB }}px);">',
  },
  {
    file: 'main-menu-scene.js',
    why: '2026-11-21 (the user: Firebase says how many weathers we have; more than one, today\'s is picked as before): the menu\'s world takes today\'s weather from the app (Firestore config/weather, src/weather.js, sent in the state: app/bridge.js SquishWeatherNow) before its own month rule. Its once-a-minute season check (main-menu.js) redraws the world when that changes.',
    find: 'const autoSeason = () => { const mo = new Date().getMonth();',
    replace: 'const autoSeason = () => { const sqW = window.SquishWeatherNow && window.SquishWeatherNow(); if (sqW) return sqW; const mo = new Date().getMonth();',
  },
  {
    file: 'Squad House v6.dc.html',
    why: '2026-11-21 (config/weather, as the menu\'s world above): the house (its map, the Dance Room\'s glass dome, the beach) takes today\'s weather from the app before its own month rule; a season picked in the design\'s own test panel still comes first',
    find: 'if (SEASON[o]) return o; const mo = new Date().getMonth();',
    replace: 'if (SEASON[o]) return o; const sqW = window.SquishWeatherNow && window.SquishWeatherNow(); if (sqW) return sqW; const mo = new Date().getMonth();',
  },
  {
    file: 'Squad House v6.dc.html',
    why: 'PERF 2026-11-21 (the user: "the dance room has 1 fps all the time"): the Dance Room\'s glass-dome sky (glassSky, an SVG picture of 22 KB behind the glass panes) had 4 clouds drifting by SMIL (80-110 s loops). An animated SVG shown as an image is drawn again by the browser every frame, and with it the room\'s whole 796 x 308 layer: ~0.7 s a frame on the Galaxy A16, 2.5 fps (3 s traced at 4x CPU: the layer painted 136 times, 4.2 s of raster). The sky is shown still (SquishStill, app/perf.js: its clouds move relative to their place, so they stay where they are); the room then draws only when something in it moves.',
    find: "gls: cur === 'dance' ? this.glassSky() : ''",
    replace: "gls: cur === 'dance' ? (window.SquishStill ? window.SquishStill(this.glassSky()) : this.glassSky()) : ''",
  },
  {
    file: 'Squad House v6.dc.html',
    why: 'PERF 2026-11-21 (the user: "the dance room has 1 fps all the time"; measured on the Galaxy A16 over CDP by hiding one part at a time): the Dance Room\'s floor is a CSS 3D surface (3000 x 1200, rotateX 60deg, rnFlat) tiled with the floor\'s own SVG (a renovated floor: 15 KB, 25 SMIL animations, 3 filters). An animated SVG background is drawn again by the browser every frame, the whole tilted floor with it: ~0.3 s a frame, 3.5 fps; the floor hidden, 54.5. Each tile layer is now a still (SquishStill) and then a picture (SquishTex \'item\': drawn once into a WebP at 1,400 px, about its size on the phone, so its filters are never run again): the floor still 40.7 fps live on the phone before the picture step.',
    // (and 2026-11-21, the user wanted the light-up floors' colours back: flatFx, the floor's animation as a few moments
    // switched on in turn over it, no fade, app/menu.js SquishDisco; while those pictures aren't made, the floor is the
    // still one)
    find: `if (!FR) return { flatOn: false, flatBg: 'none' };
    return { flatOn: true, flatBg: FR.layers.map(l => "url('" + esc(l.url) + "') " + l.x + 'px ' + l.y + 'px / ' + l.w + 'px ' + l.h + 'px ' + (l.rep ? 'repeat' : 'no-repeat')).join(', ') + ', ' + (FR.bg || '#08080a') }; }`,
    replace: `if (!FR) return { flatOn: false, flatBg: 'none', flatFx: [] };
    const sqS = u => { u = window.SquishStill ? window.SquishStill(u) : u; return window.SquishTex ? window.SquishTex(u, 'item') : u; }, sqD = window.SquishDisco ? window.SquishDisco(f, FR.layers) : null, sqBg = (pick, bare) => FR.layers.map((l, i) => "url('" + esc(pick(l, i)) + "') " + l.x + 'px ' + l.y + 'px / ' + l.w + 'px ' + l.h + 'px ' + (l.rep ? 'repeat' : 'no-repeat')).join(', ') + (bare ? '' : ', ' + (FR.bg || '#08080a'));
    return { flatOn: true, flatBg: sqBg((l, i) => sqD && sqD.frames[i] ? sqD.frames[i][0] : sqS(l.url)), flatFx: sqD ? sqD.anims.map((anim, j) => ({ bg: sqBg((l, i) => sqD.frames[i] ? sqD.frames[i][j + 1] : sqS(l.url), true), anim })) : [] }; }`,
  },
  {
    file: 'Squad House v6.dc.html',
    why: '2026-11-21 (the light-up dance floors\' colours, app/menu.js SquishDisco): over the 3D floor, one copy of it per moment of its animation (rt.flatFx: its picture and its CSS opacity animation), so the floor\'s lights change by the GPU switching finished layers on and off (no fade)',
    find: '<div style="position:absolute; left:-854px; top:-550px; width:3000px; height:1200px; transform-origin:50% 100%; transform:rotateX(60deg); background:{{ rt.flatBg }};"></div>',
    replace: '<div style="position:absolute; left:-854px; top:-550px; width:3000px; height:1200px; transform-origin:50% 100%; transform:rotateX(60deg); background:{{ rt.flatBg }};"></div><sc-for list="{{ rt.flatFx }}" as="q" hint-placeholder-count="0"><div class="sq-disco" style="position:absolute; left:-854px; top:-550px; width:3000px; height:1200px; transform-origin:50% 100%; transform:rotateX(60deg); background:{{ q.bg }}; animation:{{ q.anim }};"></div></sc-for>',
  },
  // PERF 2026-11-21 (while finding the Dance Room's 1-3 fps): the round room's curved trims (where the wall meets the
  // ceiling and the floor, and the round ceiling's rim) were strokes as wide as the room under a Gaussian blur (hsBlur2),
  // run again over their whole region whenever the room's tiles are drawn. Measured on the phone they were NOT the
  // Dance Room's problem (that was its animated floor, above), but as the flat rooms' edge shading (2026-11-20, above)
  // each is now a few see-through strokes of growing width: the same soft line (compared side by side), no filter
  // (softStroke, below), so drawing the room costs a little less.
  {
    file: 'Squad House v6.dc.html',
    why: 'PERF 2026-11-21: the Dance Room\'s trim where the wall meets the ceiling, without its blur filter (softStroke)',
    find: '<path d="M-174 270 A600 300 0 0 1 1026 270" fill="none" stroke="#000000" stroke-opacity="0.45" stroke-width="8" filter="url(#hsBlur2)" transform="translate(0 3)"></path>',
    replace: softStroke('M-174 270 A600 300 0 0 1 1026 270', '#000000', 0.45, 8, 'translate(0 3)'),
  },
  {
    file: 'Squad House v6.dc.html',
    why: 'PERF 2026-11-21: the Dance Room\'s trim where the wall meets the floor, without its blur filter (softStroke)',
    find: '<path d="M-174 400 A600 300 0 0 1 1026 400" fill="none" stroke="#000000" stroke-opacity="0.45" stroke-width="8" filter="url(#hsBlur2)" transform="translate(0 -2)"></path>',
    replace: softStroke('M-174 400 A600 300 0 0 1 1026 400', '#000000', 0.45, 8, 'translate(0 -2)'),
  },
  {
    file: 'Squad House v6.dc.html',
    why: 'PERF 2026-11-21: the Dance Room\'s round ceiling rim (a ceiling picture instead of the glass dome), without its blur filter (softStroke)',
    find: '<path d="M-174 270 A600 300 0 0 1 1026 270" fill="none" stroke="#2a1608" stroke-opacity="0.25" stroke-width="12" filter="url(#hsBlur2)"></path>',
    replace: softStroke('M-174 270 A600 300 0 0 1 1026 270', '#2a1608', 0.25, 12, ''),
  },
  {
    file: 'snack-3d.js',
    why: "a snack's half-width at a height (2026-11-28, Unity on the Galaxy A15): every snack's draw asks its outline's width at the same heights hundreds of times a frame (rT(y) for its rings, stripes, rims), each a walk round the whole outline: 7 ms of the rig's 35 ms a frame when Ping-Pong's opponent was a snack. The outlines never change after setup, so each (outline, height) is worked out once and kept: the same numbers",
    find: '  const halfW = (O, y) => {',
    replace: '  const HWC = new Map(), halfW = (O, y) => { let m = HWC.get(O); if (!m) { if (HWC.size > 64) HWC.clear(); m = new Map(); HWC.set(O, m); } let v = m.get(y); if (v === undefined) { v = halfW0(O, y); if (m.size < 4096) m.set(y, v); } return v; };\n  const halfW0 = (O, y) => {',
  },
  {
    file: "rive-rig.js",
    why: "PERF 2026-12-04 (Unity on the Galaxy A15, the garbage collector's pauses): an ellipse drawn every frame (toD(ellS(...)), toD(ellAx(...)): cheeks, snouts, tags, feet, pads, hands...) was built as ~45 small arrays and objects (its segments and points) only to be written out as path text at once: ~5 KB of garbage an ellipse, ~75 KB a creature a frame. ellS1 / ellAx1 fill one kept set of segments per segment count in place instead (the same numbers, the same order: the same text); they're only for an ellipse handed straight to toD (it's read before the next one is made). The ellipses kept in a creature's parts (setup) still come from ellS. (ellS1)",
    find: "    out.push({ c: 'Z' }); return out; };\n",
    replace: "    out.push({ c: 'Z' }); return out; };\n  const ELB = [], ellS1 = (cx, cy, rx, ry, rot, n) => { n = n || 8; let B = ELB[n]; if (!B) { B = [{ c: 'M', p: [[0, 0]] }]; for (let i = 0; i < n; i++) B.push({ c: 'C', p: [[0, 0], [0, 0], [0, 0]] }); B.push({ c: 'Z' }); ELB[n] = B; }\n    const k = 4 / 3 * Math.tan(Math.PI / (2 * n)), c = Math.cos((rot || 0) * D2R), s = Math.sin((rot || 0) * D2R), y0 = 0; let q = B[0].p[0]; q[0] = cx + rx * c - y0 * s; q[1] = cy + rx * s + y0 * c;\n    for (let i = 0; i < n; i++) { const a0 = i / n * TAU, a1 = (i + 1) / n * TAU, c0 = Math.cos(a0), s0 = Math.sin(a0), c1 = Math.cos(a1), s1 = Math.sin(a1), p = B[i + 1].p;\n      const x1 = rx * (c0 - k * s0), y1 = ry * (s0 + k * c0), x2 = rx * (c1 + k * s1), y2 = ry * (s1 - k * c1), x3 = rx * c1, y3 = ry * s1;\n      q = p[0]; q[0] = cx + x1 * c - y1 * s; q[1] = cy + x1 * s + y1 * c; q = p[1]; q[0] = cx + x2 * c - y2 * s; q[1] = cy + x2 * s + y2 * c; q = p[2]; q[0] = cx + x3 * c - y3 * s; q[1] = cy + x3 * s + y3 * c; }\n    return B; };\n",
  },
  {
    file: "rive-rig.js",
    why: "PERF 2026-12-04 (Unity on the Galaxy A15, the garbage collector's pauses): an ellipse drawn every frame (toD(ellS(...)), toD(ellAx(...)): cheeks, snouts, tags, feet, pads, hands...) was built as ~45 small arrays and objects (its segments and points) only to be written out as path text at once: ~5 KB of garbage an ellipse, ~75 KB a creature a frame. ellS1 / ellAx1 fill one kept set of segments per segment count in place instead (the same numbers, the same order: the same text); they're only for an ellipse handed straight to toD (it's read before the next one is made). The ellipses kept in a creature's parts (setup) still come from ellS. (ellAx1)",
    find: "    return ellS(cx, cy, Math.sqrt(tr + df), Math.sqrt(Math.max(0.01, tr - df)), 0.5 * Math.atan2(2 * b, a - c) / D2R, 8); };\n",
    replace: "    return ellS(cx, cy, Math.sqrt(tr + df), Math.sqrt(Math.max(0.01, tr - df)), 0.5 * Math.atan2(2 * b, a - c) / D2R, 8); };\n  const ellAx1 = (cx, cy, A) => { let a = 0, b = 0, c = 0; for (let i = 0; i < A.length; i++) { const v = A[i]; a += v[0] * v[0]; b += v[0] * v[1]; c += v[1] * v[1]; } const tr = (a + c) / 2, df = Math.sqrt(Math.max(0, (a - c) * (a - c) / 4 + b * b));\n    return ellS1(cx, cy, Math.sqrt(tr + df), Math.sqrt(Math.max(0.01, tr - df)), 0.5 * Math.atan2(2 * b, a - c) / D2R, 8); };\n",
  },
  {
    file: "rive-rig.js",
    why: "PERF 2026-12-04 (Unity on the Galaxy A15, the garbage collector's pauses): an ellipse drawn every frame (toD(ellS(...)), toD(ellAx(...)): cheeks, snouts, tags, feet, pads, hands...) was built as ~45 small arrays and objects (its segments and points) only to be written out as path text at once: ~5 KB of garbage an ellipse, ~75 KB a creature a frame. ellS1 / ellAx1 fill one kept set of segments per segment count in place instead (the same numbers, the same order: the same text); they're only for an ellipse handed straight to toD (it's read before the next one is made). The ellipses kept in a creature's parts (setup) still come from ellS. (handed to the generic rigs)",
    find: "window.RiveGeneric.build(I, svg, key, { mk, ellS, toD, parsePath, ellAx, ",
    replace: "window.RiveGeneric.build(I, svg, key, { mk, ellS, ellS1, ellAx1, toD, parsePath, ellAx, ",
  },
  {
    file: "rive-rig.js",
    why: "PERF 2026-12-04 (Unity on the Galaxy A15, the garbage collector's pauses): an ellipse drawn every frame (toD(ellS(...)), toD(ellAx(...)): cheeks, snouts, tags, feet, pads, hands...) was built as ~45 small arrays and objects (its segments and points) only to be written out as path text at once: ~5 KB of garbage an ellipse, ~75 KB a creature a frame. ellS1 / ellAx1 fill one kept set of segments per segment count in place instead (the same numbers, the same order: the same text); they're only for an ellipse handed straight to toD (it's read before the next one is made). The ellipses kept in a creature's parts (setup) still come from ellS. (its uses)",
    find: "toD(ellS(",
    replace: "toD(ellS1(",
    count: 12,
  },
  {
    file: "rive-rig.js",
    why: "PERF 2026-12-04 (Unity on the Galaxy A15, the garbage collector's pauses): an ellipse drawn every frame (toD(ellS(...)), toD(ellAx(...)): cheeks, snouts, tags, feet, pads, hands...) was built as ~45 small arrays and objects (its segments and points) only to be written out as path text at once: ~5 KB of garbage an ellipse, ~75 KB a creature a frame. ellS1 / ellAx1 fill one kept set of segments per segment count in place instead (the same numbers, the same order: the same text); they're only for an ellipse handed straight to toD (it's read before the next one is made). The ellipses kept in a creature's parts (setup) still come from ellS. (its uses)",
    find: "toD(ellAx(",
    replace: "toD(ellAx1(",
    count: 10,
  },
  {
    file: "rive-generic.js",
    why: "PERF 2026-12-04 (Unity on the Galaxy A15, the garbage collector's pauses): an ellipse drawn every frame (toD(ellS(...)), toD(ellAx(...)): cheeks, snouts, tags, feet, pads, hands...) was built as ~45 small arrays and objects (its segments and points) only to be written out as path text at once: ~5 KB of garbage an ellipse, ~75 KB a creature a frame. ellS1 / ellAx1 fill one kept set of segments per segment count in place instead (the same numbers, the same order: the same text); they're only for an ellipse handed straight to toD (it's read before the next one is made). The ellipses kept in a creature's parts (setup) still come from ellS. (the generic rigs' draw)",
    find: "    const { toD, ellS, parsePath, ellAx, SM, clamp, lerp, r2, D2R, TAU } = H, g = I.geo,",
    replace: "    const { toD, ellS, ellS1, ellAx1, parsePath, ellAx, SM, clamp, lerp, r2, D2R, TAU } = H, g = I.geo,",
  },
  {
    file: "rive-generic.js",
    why: "PERF 2026-12-04 (Unity on the Galaxy A15, the garbage collector's pauses): an ellipse drawn every frame (toD(ellS(...)), toD(ellAx(...)): cheeks, snouts, tags, feet, pads, hands...) was built as ~45 small arrays and objects (its segments and points) only to be written out as path text at once: ~5 KB of garbage an ellipse, ~75 KB a creature a frame. ellS1 / ellAx1 fill one kept set of segments per segment count in place instead (the same numbers, the same order: the same text); they're only for an ellipse handed straight to toD (it's read before the next one is made). The ellipses kept in a creature's parts (setup) still come from ellS. (its uses)",
    find: "toD(ellS(",
    replace: "toD(ellS1(",
    count: 21,
  },
  {
    file: "rive-generic.js",
    why: "PERF 2026-12-04 (Unity on the Galaxy A15, the garbage collector's pauses): an ellipse drawn every frame (toD(ellS(...)), toD(ellAx(...)): cheeks, snouts, tags, feet, pads, hands...) was built as ~45 small arrays and objects (its segments and points) only to be written out as path text at once: ~5 KB of garbage an ellipse, ~75 KB a creature a frame. ellS1 / ellAx1 fill one kept set of segments per segment count in place instead (the same numbers, the same order: the same text); they're only for an ellipse handed straight to toD (it's read before the next one is made). The ellipses kept in a creature's parts (setup) still come from ellS. (its uses)",
    find: "toD(ellAx(",
    replace: "toD(ellAx1(",
    // 2026-12-07 (the design's rig v1207a, webgame/design-rig): 7 -> 8. Its paw-fade branch (Dec 6: `else if (I.occA && a.gl)`)
    // draws a paw's shine the same way as the branch before it: an ellipse handed straight to toD.
    count: 8,
  },
  {
    file: "rive-generic.js",
    why: "PERF 2026-12-04 (Unity on the Galaxy A15, the garbage collector's pauses): an ellipse drawn every frame (toD(ellS(...)), toD(ellAx(...)): cheeks, snouts, tags, feet, pads, hands...) was built as ~45 small arrays and objects (its segments and points) only to be written out as path text at once: ~5 KB of garbage an ellipse, ~75 KB a creature a frame. ellS1 / ellAx1 fill one kept set of segments per segment count in place instead (the same numbers, the same order: the same text); they're only for an ellipse handed straight to toD (it's read before the next one is made). The ellipses kept in a creature's parts (setup) still come from ellS. (its uses)",
    find: "toD(T.sea ? ellS(36, 50.5, 6.5, 2.3, -24, 12) : ellS(37, 42, 6.5, 2.6, -30, 12), glob)",
    replace: "toD(T.sea ? ellS1(36, 50.5, 6.5, 2.3, -24, 12) : ellS1(37, 42, 6.5, 2.6, -30, 12), glob)",
  },
  {
    file: "rive-rig.js",
    why: "PERF 2026-12-04 (Unity on the Galaxy A15, the garbage collector's pauses): a standing or flop ear's outline is the hull of ~200 points on its sections, each point a new [x, y] array every frame (~30 KB of garbage an ear, 60 KB a creature a frame). The points now go into arrays the ear keeps (e.__pt, e.__pp: made again in place each frame); hull and closedD read them at once, so the outline is the same. (the ear's lists)",
    find: "S = e.S, pts = [], lim = SR * SR * 0.81;",
    replace: "S = e.S, pts = e.__pt ? (e.__pt.length = 0, e.__pt) : (e.__pt = []), EP = e.__pp || (e.__pp = []), lim = SR * SR * 0.81;",
  },
  {
    file: "rive-rig.js",
    why: "PERF 2026-12-04 (Unity on the Galaxy A15, the garbage collector's pauses): a standing or flop ear's outline is the hull of ~200 points on its sections, each point a new [x, y] array every frame (~30 KB of garbage an ear, 60 KB a creature a frame). The points now go into arrays the ear keeps (e.__pt, e.__pp: made again in place each frame); hull and closedD read them at once, so the outline is the same. (its points)",
    find: "pts.push(sph(X, Y, Z)); } }",
    replace: "{ const [sx, sy] = sph(X, Y, Z), j = pts.length; let q = EP[j]; if (!q) EP[j] = q = [0, 0]; q[0] = sx; q[1] = sy; pts.push(q); } } }",
  },
  {
    file: "rive-generic.js",
    why: "PERF 2026-12-04 (Unity on the Galaxy A15, the garbage collector's pauses): a generic rig's ear (earP / earF) is the hull of ~140 points on its sections, each a new [x, y] array every frame (~290 arrays a frame for two ears). The points now go into arrays the part keeps (q.__pt, q.__pp: made again in place each frame); hull and closedD read them at once, so the outline is the same. (the ear's lists)",
    find: "S2 = q.S, out = [], lim = SR * SR * 0.81;",
    replace: "S2 = q.S, out = q.__pt ? (q.__pt.length = 0, q.__pt) : (q.__pt = []), EP = q.__pp || (q.__pp = []), lim = SR * SR * 0.81;",
  },
  {
    file: "rive-generic.js",
    why: "PERF 2026-12-04 (Unity on the Galaxy A15, the garbage collector's pauses): a generic rig's ear (earP / earF) is the hull of ~140 points on its sections, each a new [x, y] array every frame (~290 arrays a frame for two ears). The points now go into arrays the part keeps (q.__pt, q.__pp: made again in place each frame); hull and closedD read them at once, so the outline is the same. (its points)",
    find: "if (fl || dx * dx + dy * dy + Z * Z >= lim) out.push(sph(X, Y, Z)); } }",
    replace: "if (fl || dx * dx + dy * dy + Z * Z >= lim) { const [ex_, ey_] = sph(X, Y, Z), j_ = out.length; let p_ = EP[j_]; if (!p_) EP[j_] = p_ = [0, 0]; p_[0] = ex_; p_[1] = ey_; out.push(p_); } } }",
  },
  {
    file: "snack-3d.js",
    why: "PERF 2026-12-04 (Unity on the Galaxy A15, the garbage collector's pauses): a snack's 3D point (tiltW's R: every outline, grain and seed of a snack, ~3,300 a frame for Maki) made a new [cos, sin] array for the head's yaw each time it was asked (~330 KB of garbage a frame). The two numbers are read straight into locals now (D.yawH's array, or cyh / syh): the same arithmetic, the same points.",
    find: "const R = (x, y, z) => { const cs = D.yawH ? D.yawH(y) : [cyh, syh], dx = x - HX, x1 = dx * cs[0] + z * cs[1], z1 = -dx * cs[1] + z * cs[0], u = y - yc, w = z1 - zc;",
    replace: "const R = (x, y, z) => { let c0 = cyh, c1 = syh; if (D.yawH) { const cs = D.yawH(y); c0 = cs[0]; c1 = cs[1]; } const dx = x - HX, x1 = dx * c0 + z * c1, z1 = -dx * c1 + z * c0, u = y - yc, w = z1 - zc;",
  },
  {
    file: "rive-generic.js",
    why: "PERF 2026-12-04 (Unity on the Galaxy A15, the garbage collector's pauses): yawH / yawB (the head's and body's turn at a height, as [cos, sin]) made a new array every call: every 3D point of a generic rig and of a snack (snack-3d tiltW's R through D.yawH, ~3,300 a frame for Maki: ~330 KB of garbage a frame). Each now fills one pair kept for the frame (every caller reads [0] and [1] at once and keeps neither): the same numbers.",
    find: "const yawH = TWon ? y => { const a = yh + TWS * twU(y); return [Math.cos(a), Math.sin(a)]; } : () => [cyh, syh], yawB = TWon ? y => { const a = yb + TWS * twU(y); return [Math.cos(a), Math.sin(a)]; } : () => [cyb, syb];",
    replace: "const YH0 = [cyh, syh], YB0 = [cyb, syb], YHt = [0, 0], YBt = [0, 0];\n    const yawH = TWon ? y => { const a = yh + TWS * twU(y); YHt[0] = Math.cos(a); YHt[1] = Math.sin(a); return YHt; } : () => YH0, yawB = TWon ? y => { const a = yb + TWS * twU(y); YBt[0] = Math.cos(a); YBt[1] = Math.sin(a); return YBt; } : () => YB0;",
  },
  {
    file: "rive-generic.js",
    why: "PERF 2026-12-04 (Unity on the Galaxy A15, the garbage collector's pauses): yawH / yawB (the head's and body's turn at a height, as [cos, sin]) made a new array every call: every 3D point of a generic rig and of a snack (snack-3d tiltW's R through D.yawH, ~3,300 a frame for Maki: ~330 KB of garbage a frame). Each now fills one pair kept for the frame (every caller reads [0] and [1] at once and keeps neither): the same numbers. (bywZ)",
    find: "const cs = y == null ? [cyb, syb] : yawB(y);",
    replace: "const cs = y == null ? YB0 : yawB(y);",
  },
  // ---- 2026-12-14, the user: the outdoor games' scenery should match Squish Stack's (after Bounce Dunk's, which the user liked:
  // "can you record what we did here and do it for the rest"). YARD_SCENERY.md: the recipe. The shared backdrop YG.yard (Cornhole,
  // Hopscotch, Penalty Kick, Bounce Up) is drawn from YG.ST, the look's pieces, which the other outdoor games use too ----
  {
    file: 'yard-games.js',
    why: 'the outdoor look\'s gradients (YARD_SCENERY.md): Stack\'s deeper sky, its sun glow, the lawn, window panes, the sidewalk',
    find: "'<linearGradient id=\"ygWood\" x1=\"0\" y1=\"0\" x2=\"1\" y2=\"0\">",
    replace: "'<linearGradient id=\"ygSkyS\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"#5f9fd5\"/><stop offset=\"0.6\" stop-color=\"#9dcff0\"/><stop offset=\"1\" stop-color=\"#d6edf2\"/></linearGradient>' +\n      '<radialGradient id=\"ygSunS\" cx=\"50%\" cy=\"50%\" r=\"50%\"><stop offset=\"0\" stop-color=\"#fff6d6\" stop-opacity=\"0.85\"/><stop offset=\"0.45\" stop-color=\"#fff2c4\" stop-opacity=\"0.35\"/><stop offset=\"1\" stop-color=\"#fff2c4\" stop-opacity=\"0\"/></radialGradient>' +\n      '<linearGradient id=\"ygGrassS\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"#b2df8a\"/><stop offset=\"1\" stop-color=\"#8ccc66\"/></linearGradient>' +\n      '<linearGradient id=\"ygPaneS\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"#8ccdf3\"/><stop offset=\"1\" stop-color=\"#d6f0ff\"/></linearGradient>' +\n      '<linearGradient id=\"ygWalkS\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"#eee8dd\"/><stop offset=\"1\" stop-color=\"#dbd2c3\"/></linearGradient>' +\n      '<linearGradient id=\"ygWood\" x1=\"0\" y1=\"0\" x2=\"1\" y2=\"0\">",
  },
  {
    file: 'yard-games.js',
    why: 'the shared backyard backdrop in Squish Stack\'s look, from YG.ST (YARD_SCENERY.md)',
    find: "  // the shared backyard backdrop: sky, soft clouds, picket fence, grass (games add their own pieces on top)\n  YG.yard = function (p, o) { o = o || {}; const hz = o.hz || 250; if (o.sky !== false) S('rect', { x: -20, y: -20, width: W + 40, height: hz + 40, fill: 'url(#ygSky)' }, p);\n    const kw = W / 360;   // v4: spread over the stage's width (landscape = 2.17x)\n    if (o.sky !== false) (kw > 1.5 ? [[60, 70, 1], [250, 46, 0.8], [320, 120, 0.6], [140, 140, 0.55], [470, 60, 0.9], [610, 110, 0.6], [730, 40, 0.75]] : [[60, 70, 1], [250, 46, 0.8], [320, 120, 0.6], [140, 140, 0.55]]).forEach(([x, y, k]) => { const g = S('g', { opacity: 0.92, transform: 'translate(' + x + ' ' + (y * hz / 250) + ') scale(' + k + ')' }, p);\n      [[-26, 4, 18], [0, -6, 24], [26, 4, 18], [10, 8, 18], [-12, 9, 16]].forEach(([a, b, r]) => S('circle', { cx: a, cy: b, r, fill: '#ffffff' }, g)); });\n    if (o.trees !== false) (kw > 1.5 ? [[18, 0.9], [120, 0.75], [250, 1.05], [520, 0.8], [640, 1.1], [690, 0.7], [762, 0.95]] : [[18, 0.9], [342, 1.1], [300, 0.7]]).forEach(([x, k]) => { const g = S('g', { transform: 'translate(' + x + ' ' + (hz - 6) + ') scale(' + k + ')' }, p);\n      S('rect', { x: -4, y: -34, width: 8, height: 36, rx: 3, fill: '#8a5a34' }, g); [[-14, -44, 18], [12, -46, 20], [0, -62, 22], [-4, -40, 16]].forEach(([a, b, r]) => S('circle', { cx: a, cy: b, r, fill: '#57a854' }, g));\n      S('circle', { cx: -6, cy: -66, r: 9, fill: '#7cc46a', opacity: 0.8 }, g); });\n    if (o.fence !== false) { const fy = hz - 34, g = S('g', {}, p); S('rect', { x: -10, y: fy + 10, width: W + 20, height: 6, fill: '#f3e8da' }, g); S('rect', { x: -10, y: fy + 26, width: W + 20, height: 6, fill: '#f3e8da' }, g);\n      for (let x = -6; x < W + 10; x += 18) S('path', { d: 'M' + x + ' ' + (fy + 38) + 'V' + (fy + 6) + 'L' + (x + 6) + ' ' + fy + 'L' + (x + 12) + ' ' + (fy + 6) + 'V' + (fy + 38) + 'Z', fill: '#fff8ee', stroke: '#e2cfb8', 'stroke-width': 1 }, g); }\n    S('rect', { x: -20, y: hz, width: W + 40, height: H - hz + 20, fill: 'url(#ygGrass)' }, p);\n    // grass tufts + a few flowers, seeded so every game looks the same each time\n    let sd = 7; const rnd = () => (sd = (sd * 9301 + 49297) % 233280) / 233280; const tg = S('g', { opacity: 0.55 }, p);\n    for (let i = 0; i < Math.round(46 * kw); i++) { const x = rnd() * W, y = hz + 8 + rnd() * (H - hz - 10), k = 0.6 + (y - hz) / (H - hz) * 0.9; S('path', { d: 'M' + r2(x - 3 * k) + ' ' + r2(y) + 'q' + r2(1 * k) + ' ' + r2(-6 * k) + ' ' + r2(2 * k) + ' ' + r2(-8 * k) + 'q' + r2(0.5 * k) + ' ' + r2(5 * k) + ' ' + r2(1.6 * k) + ' ' + r2(8 * k) + 'q' + r2(1 * k) + ' ' + r2(-5 * k) + ' ' + r2(3 * k) + ' ' + r2(-7 * k) + 'q' + r2(-0.6 * k) + ' ' + r2(5 * k) + ' ' + r2(0.4 * k) + ' ' + r2(7 * k) + 'Z', fill: '#4f9a3e' }, tg); }\n    if (o.flowers !== false) for (let i = 0; i < Math.round(9 * kw); i++) { const x = rnd() * W, y = hz + 14 + rnd() * (H - hz - 30), k = 0.7 + (y - hz) / (H - hz) * 0.8, c = ['#ffd1e8', '#fff3a8', '#ffffff', '#d9c8ff'][i % 4];\n      for (let j = 0; j < 5; j++) S('circle', { cx: r2(x + Math.cos(j * 1.2566) * 2.6 * k), cy: r2(y + Math.sin(j * 1.2566) * 2.6 * k), r: r2(1.9 * k), fill: c }, p); S('circle', { cx: r2(x), cy: r2(y), r: r2(1.3 * k), fill: '#ffb84a' }, p); }\n  };\n",
    replace: "  // ---------- the outdoor look: Squish Stack's forest (2026-12-14, the user: the outdoor games' style should match Squish Stack's;\n  // first made for Bounce Dunk, then for every outdoor game: YARD_SCENERY.md). YG.ST: its pieces, in stage px, each drawn once\n  // into the group given (one path a colour a piece, no group opacity: OPTIMIZATION.md) ----------\n  const ST = YG.ST = {};\n  ST.INK = '#4b3b22';\n  // the trees' palettes: [outline (null: none), trunk, dark leaves, leaves, light leaves]: the near row, the middle row, the far row\n  ST.LIVE = ['#4b3b22', '#7c5333', '#3f9e37', '#6cc24f', '#aee87c']; ST.MID = ['#6a5a40', '#8f7256', '#63ad55', '#8fcc73', '#bfe6a2']; ST.PALE = [null, '#c6c0b4', '#c6e1b6', '#d6ebc9', '#e7f4dc'];\n  ST.DOTS = ['white', 'apple', 'white', 'pink', 'white', 'white', 'apple', 'pink'];\n  ST.rnd = seed => { let sd = seed; return () => (sd = (sd * 9301 + 49297) % 233280) / 233280; };\n  ST.C = (x, y, r) => 'M' + r2(x - r) + ' ' + r2(y) + 'a' + r2(r) + ' ' + r2(r) + ' 0 1 0 ' + r2(2 * r) + ' 0a' + r2(r) + ' ' + r2(r) + ' 0 1 0 ' + r2(-2 * r) + ' 0';\n  ST.P = (g, d, fill, more) => { const a = { d, fill }; if (more) for (const k in more) a[k] = more[k]; return S('path', a, g); };\n  const C = ST.C, P = ST.P;\n  // the sky (y0 to y1), a soft sun and its glow at (x, y)\n  ST.sky = (g, y0, y1, sx, sy, sk) => { S('rect', { x: -20, y: y0, width: W + 40, height: y1 - y0, fill: 'url(#ygSkyS)' }, g);\n    if (sx != null) { S('circle', { cx: r2(sx), cy: r2(sy), r: r2(130 * sk), fill: 'url(#ygSunS)' }, g); S('circle', { cx: r2(sx), cy: r2(sy), r: r2(24 * sk), fill: '#fbefbd' }, g); } };\n  // a cloud: white puffs with a flat bottom over a grey-blue underside\n  ST.cloud = (g, x, y, k) => { const p = (a, b, r) => C(x + a * k, y + b * k, r * k);\n    P(g, 'M' + r2(x - 50 * k) + ' ' + r2(y + 12 * k) + 'a' + r2(50 * k) + ' ' + r2(9 * k) + ' 0 1 0 ' + r2(100 * k) + ' 0a' + r2(50 * k) + ' ' + r2(9 * k) + ' 0 1 0 ' + r2(-100 * k) + ' 0', '#d5e3ef');\n    P(g, p(-24, 2, 16) + p(0, -8, 22) + p(22, 0, 17) + p(-36, 8, 10) + p(36, 8, 10), '#f5f6fa'); P(g, 'M' + r2(x - 42 * k) + ' ' + r2(y + 4 * k) + 'H' + r2(x + 42 * k) + 'V' + r2(y + 14 * k) + 'H' + r2(x - 42 * k) + 'Z', '#f5f6fa'); };\n  // a round tree, its foot at (x, y), k its size (about 140 k tall); pal a palette above (no outline: a far, pale tree); dots:\n  // 'white' / 'pink' blossoms or 'apple's\n  const BL = [[-22, -74, 19], [22, -76, 19], [-12, -98, 22], [14, -100, 21], [0, -82, 24], [1, -116, 17]];\n  ST.tree = (g, x, y, k, pal, seed, dots) => { const rnd = ST.rnd(seed);\n    const q = (a, b) => [x + a * k, y + b * k], cs = BL.map(([a, b, r]) => [a + (rnd() - 0.5) * 6, b + (rnd() - 0.5) * 5, r * (0.9 + rnd() * 0.2)]);\n    const ink = pal[0], trunk = pal[1], dk = pal[2], mid = pal[3], lt = pal[4], lw = 2.2 * k + 0.6;\n    const A = q(-6, 0), B = q(-4, -66), Cc = q(4, -66), E = q(6, 0);\n    P(g, 'M' + r2(A[0] - 3 * k) + ' ' + r2(A[1]) + 'Q' + r2(A[0]) + ' ' + r2(A[1] - 6 * k) + ' ' + r2(B[0]) + ' ' + r2(B[1]) + 'L' + r2(Cc[0]) + ' ' + r2(Cc[1]) + 'Q' + r2(E[0]) + ' ' + r2(E[1] - 6 * k) + ' ' + r2(E[0] + 3 * k) + ' ' + r2(E[1]) + 'Z', trunk, ink ? { stroke: ink, 'stroke-width': r2(lw), 'stroke-linejoin': 'round' } : null);\n    const ring = (f, dx, dy, rk, add) => cs.filter(f).map(c => { const o = q(c[0] + dx * c[2], c[1] + dy * c[2]); return C(o[0], o[1], c[2] * k * rk + add); }).join('');\n    const all = () => true;\n    if (ink) P(g, ring(all, 0, 0, 1, 2.4 * k + 0.6), ink);\n    P(g, ring(all, 0, 0, 1, 0), dk); P(g, ring(all, -0.14, -0.16, 0.78, 0), mid); P(g, ring((c, i) => i % 2 === 0, -0.3, -0.34, 0.36, 0), lt);\n    if (!ink) return;\n    let lf = ''; for (let i = 0; i < 7; i++) { const c = cs[i % 6], o = q(c[0] + (rnd() - 0.5) * c[2], c[1] + (rnd() - 0.3) * c[2] * 0.8), w = 2.4 * k, h = 1.2 * k;\n      lf += 'M' + r2(o[0] - w) + ' ' + r2(o[1] + h) + 'Q' + r2(o[0]) + ' ' + r2(o[1] - 2 * h) + ' ' + r2(o[0] + w) + ' ' + r2(o[1] - h) + 'Q' + r2(o[0]) + ' ' + r2(o[1] + 2 * h) + ' ' + r2(o[0] - w) + ' ' + r2(o[1] + h) + 'Z'; }\n    P(g, lf, dk);\n    if (dots) { let d = ''; const n = dots === 'apple' ? 6 : 9; for (let i = 0; i < n; i++) { const c = cs[i % 6], o = q(c[0] + (rnd() - 0.5) * c[2] * 1.3, c[1] + (rnd() - 0.5) * c[2] * 1.2); d += C(o[0], o[1], (dots === 'apple' ? 2.7 : 1.5) * k + 0.3); }\n      P(g, d, dots === 'apple' ? '#e8392f' : dots === 'pink' ? '#ffd3e6' : '#ffffff', dots === 'apple' ? { stroke: '#8f1f18', 'stroke-width': r2(0.8 * k + 0.3) } : null); } };\n  // a row of trees from x0 to x1, a tree about every step px (gaps, sizes and dots seeded)\n  ST.trees = (g, x0, x1, y, step, k, pal, seed, skip) => { const jr = ST.rnd(seed + 5); for (let i = 0, x = x0; x < x1; i++, x += step * (0.7 + jr() * 0.6)) if (!(skip && skip(x))) ST.tree(g, x, y, k * (0.94 + (i * 71 % 10) / 45), pal, seed + i * 13, pal[0] && pal !== ST.MID ? ST.DOTS[i % 8] : pal === ST.MID ? (i % 3 ? 'white' : 'pink') : null); };\n  // a house as the crib's backyard one, its middle x, its wall's foot y (it goes on 30 px under, behind the fence), k its size:\n  // clapboard walls, an orange trim under the eaves, white-framed windows with blue shutters; outlined\n  ST.HOUSES = [['#f6e7cf', '#e2cca6', '#d9826a', '#e9a28c'], ['#ece3f4', '#d4c7e4', '#9a86c4', '#b7a6dc']];\n  ST.house = (g, x, y, k, look) => { const wall = look[0], board = look[1], roof = look[2], roofHi = look[3], INK = ST.INK;\n    const w = 150 * k, h = 62 * k, rh = 44 * k, L = x - w / 2, T = y - h, ol = { stroke: INK, 'stroke-width': 2, 'stroke-linejoin': 'round' };\n    P(g, 'M' + r2(L) + ' ' + r2(T) + 'H' + r2(L + w) + 'V' + r2(y + 30) + 'H' + r2(L) + 'Z', wall, ol);\n    let d = ''; for (let yy = T + 7 * k; yy < y + 30; yy += 7 * k) d += 'M' + r2(L + 1) + ' ' + r2(yy) + 'H' + r2(L + w - 1); P(g, d, 'none', { stroke: board, 'stroke-width': 1.2 });\n    P(g, 'M' + r2(L - 2) + ' ' + r2(T) + 'H' + r2(L + w + 2) + 'V' + r2(T + 5 * k) + 'H' + r2(L - 2) + 'Z', '#d8691f', { stroke: INK, 'stroke-width': 1.4 });\n    const ox = 10 * k; P(g, 'M' + r2(L - ox) + ' ' + r2(T + 1) + 'L' + r2(x) + ' ' + r2(T - rh) + 'L' + r2(L + w + ox) + ' ' + r2(T + 1) + 'Z', roof, ol);\n    d = ''; for (let j = 1; j <= 3; j++) { const f = j / 4, yy = T - rh + rh * f; d += 'M' + r2(x - (w / 2 + ox) * f + 3) + ' ' + r2(yy) + 'H' + r2(x + (w / 2 + ox) * f - 3); } P(g, d, 'none', { stroke: roofHi, 'stroke-width': 1.4, 'stroke-linecap': 'round' });\n    [-0.28, 0.28].forEach(u => { const cx = x + u * w, ww = 22 * k, hh = 20 * k, wy = T + 14 * k;\n      P(g, 'M' + r2(cx - ww / 2 - 8 * k) + ' ' + r2(wy) + 'h' + r2(7 * k) + 'v' + r2(hh) + 'h' + r2(-7 * k) + 'ZM' + r2(cx + ww / 2 + k) + ' ' + r2(wy) + 'h' + r2(7 * k) + 'v' + r2(hh) + 'h' + r2(-7 * k) + 'Z', '#7cb6d3', { stroke: INK, 'stroke-width': 1.2 });\n      S('rect', { x: r2(cx - ww / 2), y: r2(wy), width: r2(ww), height: r2(hh), rx: 2, fill: 'url(#ygPaneS)', stroke: '#ffffff', 'stroke-width': 2.6 }, g);\n      P(g, 'M' + r2(cx) + ' ' + r2(wy) + 'v' + r2(hh) + 'M' + r2(cx - ww / 2) + ' ' + r2(wy + hh / 2) + 'h' + r2(ww), 'none', { stroke: '#ffffff', 'stroke-width': 1.8 });\n      S('rect', { x: r2(cx - ww / 2 - 1.3), y: r2(wy - 1.3), width: r2(ww + 2.6), height: r2(hh + 2.6), rx: 3, fill: 'none', stroke: INK, 'stroke-width': 1 }, g); }); };\n  // the fence as the crib's: weathered wooden pickets (fh tall, their tops at fy) on two rails, a hedge behind and round bushes\n  // over it (not where skip(x) says, e.g. before a house)\n  ST.fence = (g, x0, x1, fy, fh, skip) => { const INK = ST.INK; let bo = '', bd = '', bm = '', bl = '';\n    S('rect', { x: r2(x0), y: r2(fy + 4), width: r2(x1 - x0), height: r2(fh - 2), fill: '#5daa45' }, g);\n    for (let x = x0 + 8; x < x1; x += 30) { if (skip && skip(x)) continue; const r = 11 + (Math.round(x) * 7 % 5), cy = fy + 2;\n      bo += C(x, cy, r + 2.2); bd += C(x, cy, r); bm += C(x - r * 0.18, cy - r * 0.2, r * 0.74); bl += C(x - r * 0.36, cy - r * 0.4, r * 0.3); }\n    if (bo) { P(g, bo, INK); P(g, bd, '#3f9e37'); P(g, bm, '#6cc24f'); P(g, bl, '#aee87c'); }\n    const r1 = fy + fh * 0.25, r2y = fy + fh * 0.65;\n    S('rect', { x: r2(x0), y: r2(r1), width: r2(x1 - x0), height: 6, fill: '#d8bf94', stroke: '#6e5236', 'stroke-width': 1 }, g); S('rect', { x: r2(x0), y: r2(r2y), width: r2(x1 - x0), height: 6, fill: '#d8bf94', stroke: '#6e5236', 'stroke-width': 1 }, g);\n    let d = '', gr = ''; for (let x = x0, i = 0; x < x1; x += 18, i++) { d += 'M' + r2(x) + ' ' + r2(fy + fh) + 'V' + r2(fy + 6) + 'L' + r2(x + 6) + ' ' + r2(fy) + 'L' + r2(x + 12) + ' ' + r2(fy + 6) + 'V' + r2(fy + fh) + 'Z'; if (i % 2 === 0) gr += 'M' + r2(x + 5) + ' ' + r2(fy + 14) + 'v' + r2(Math.min(fh - 20, 10 + i % 7)); }\n    P(g, d, '#ecdcbc', { stroke: '#6e5236', 'stroke-width': 1.2, 'stroke-linejoin': 'round' }); P(g, gr, 'none', { stroke: '#cfb68a', 'stroke-width': 0.9, 'stroke-linecap': 'round' }); };\n  // the lawn's bits from x0 to x1 between y0 and y1 (deeper down = bigger): blades in little fans, flowers, stones (no mushrooms: the user, 2026-12-14)\n  ST.lawn = (g, x0, x1, y0, y1, o) => { o = o || {}; const rnd = ST.rnd(o.seed || 7), w = x1 - x0, kw = w / 780, kk = y => 0.6 + (y - y0) / Math.max(1, y1 - y0) * 0.8; let d = '';\n    for (let i = 0, n = Math.round((o.blades || 60) * kw); i < n; i++) { const x = x0 + rnd() * w, y = y0 + 6 + rnd() * (y1 - y0 - 6), k = kk(y);\n      d += 'M' + r2(x - 3 * k) + ' ' + r2(y - 6 * k) + 'L' + r2(x - 1 * k) + ' ' + r2(y) + 'M' + r2(x + 0.4 * k) + ' ' + r2(y - 8 * k) + 'L' + r2(x) + ' ' + r2(y) + 'M' + r2(x + 3.2 * k) + ' ' + r2(y - 5.5 * k) + 'L' + r2(x + 1 * k) + ' ' + r2(y); }\n    P(g, d, 'none', { stroke: '#5fae46', 'stroke-width': 1.1, 'stroke-linecap': 'round' });\n    if (o.flowers !== false) for (let i = 0, n = Math.round(14 * kw); i < n; i++) { const x = x0 + rnd() * w, y = y0 + 12 + rnd() * (y1 - y0 - 24), k = kk(y) + 0.1, c = ['#ffd1e8', '#fff3a8', '#ffffff', '#d9c8ff'][i % 4];\n      let f = ''; for (let j = 0; j < 5; j++) f += C(x + Math.cos(j * 1.2566) * 2.6 * k, y + Math.sin(j * 1.2566) * 2.6 * k, 1.9 * k); P(g, f, c); P(g, C(x, y, 1.3 * k), '#ffb84a'); }\n    if (o.bits === false) return;\n    for (let i = 0, n = Math.max(1, Math.round(4 * kw)); i < n; i++) { const sx = x0 + (i + 0.5 + (rnd() - 0.5) * 0.6) * w / n, u = rnd(), y = y0 + 10 + u * (y1 - y0 - 18), k = 1.5 + u * 0.9;   // a stone\n      P(g, 'M' + r2(sx - 7 * k) + ' ' + r2(y) + 'Q' + r2(sx - 6 * k) + ' ' + r2(y - 6 * k) + ' ' + r2(sx) + ' ' + r2(y - 6 * k) + 'Q' + r2(sx + 7 * k) + ' ' + r2(y - 6 * k) + ' ' + r2(sx + 7 * k) + ' ' + r2(y) + 'Z', '#9ea4ab', { stroke: '#6f757d', 'stroke-width': 0.8 });\n      P(g, 'M' + r2(sx - 4 * k) + ' ' + r2(y - 3.6 * k) + 'Q' + r2(sx) + ' ' + r2(y - 5.6 * k) + ' ' + r2(sx + 3 * k) + ' ' + r2(y - 4.4 * k), 'none', { stroke: '#c8cdd2', 'stroke-width': 1.2, 'stroke-linecap': 'round' }); } };\n  // the backyard backdrop most games share: the sky and its sun, clouds, a few trees (a pale far row, a sparse near row), the fence and\n  // its bushes, the lawn and its bits (games add their own pieces on top; o: hz, the lawn's top; sky / trees / fence / flowers false)\n  YG.yard = function (p, o) { o = o || {}; const hz = o.hz || 250, kw = W / 360, kt = cl(hz / 220, 0.5, 1);\n    if (o.sky !== false) { ST.sky(p, -20, hz + 20, W * 0.6, hz * 0.28, kt);\n      (kw > 1.5 ? [[70, 46, 0.9], [300, 30, 0.7], [560, 40, 0.85], [720, 88, 0.55]] : [[60, 50, 0.8], [270, 34, 0.7]]).forEach(([x, y, k]) => ST.cloud(p, x, y * hz / 250, k * Math.max(0.7, kt))); }\n    if (o.trees !== false) { const fy = hz - 34;\n      P(p, 'M-10 ' + r2(hz) + 'V' + r2(hz - 16 * kt) + 'Q' + r2(W * 0.25) + ' ' + r2(hz - 28 * kt) + ' ' + r2(W * 0.5) + ' ' + r2(hz - 17 * kt) + 'T' + r2(W + 10) + ' ' + r2(hz - 16 * kt) + 'V' + r2(hz) + 'Z', '#cfe7bf');\n      ST.trees(p, 40, W + 30, hz - 12 * kt, 115 * kt, 0.5 * kt, ST.PALE, 11);\n      ST.trees(p, 60, W + 40, Math.min(hz + 2, fy + 26), 170 * kt, kt, ST.LIVE, 5); }   // a backyard, not a forest (the user, 2026-12-14): a few trees\n    if (o.fence !== false) ST.fence(p, -10, W + 10, hz - 34, 36);\n    S('rect', { x: -20, y: hz, width: W + 40, height: H - hz + 20, fill: 'url(#ygGrassS)' }, p);\n    ST.lawn(p, -10, W + 10, hz, H, { flowers: o.flowers, blades: 60 });\n  };\n",
  },
  // ---- Bounce Up (yg-tramp.js): the trampolines' boosts (they were hand-edited into the C#), and the outdoor look (2026-12-14) ----
  {
    file: 'yg-tramp.js',
    why: "the trampoline's boost and top speed, set at the start (2026-12-13, the user: \"the old one will have regular high boost added and the sports one will give us a major boost in the jumps\"; was hand-edited into the C#): the Old one x1.25, the Sport one x2 and a higher top speed (30, was 24)",
    find: "look = ctx.G._opt || 'sport';",
    replace: "look = ctx.G._opt || 'sport'; BOOST = look === 'sport' ? 2 : 1.25; VCAP = look === 'sport' ? 30 : 24;",
  },
  {
    file: 'yg-tramp.js',
    why: "(its variables)",
    find: "let look = 'sport';",
    replace: "let look = 'sport', BOOST = 1, VCAP = 24;",
  },
  {
    file: 'yg-tramp.js',
    why: "(a perfect tap's boost)",
    find: "boost = 1.55;",
    replace: "boost = 1.55 * BOOST;",
  },
  {
    file: 'yg-tramp.js',
    why: "(a good tap's boost)",
    find: "boost = 0.6;",
    replace: "boost = 0.6 * BOOST;",
  },
  {
    file: 'yg-tramp.js',
    why: "(the top speed)",
    find: "Math.min(24, ",
    replace: "Math.min(VCAP, ",
  },
  {
    file: 'yg-tramp.js',
    why: "Squish Stack's sky (YARD_SCENERY.md)",
    find: "fill: 'url(#ygSky)', opacity: 1 }, bg);",
    replace: "fill: 'url(#ygSkyS)', opacity: 1 }, bg);",
  },
  {
    file: 'yg-tramp.js',
    why: "Stack's clouds, without the group's opacity (YARD_SCENERY.md)",
    find: "g = S('g', { opacity: 0.85 }, deco); [[-22, 4, 15], [0, -5, 20], [22, 4, 15], [8, 7, 14]].forEach(([a, b, r]) => S('circle', { cx: a, cy: b, r, fill: '#ffffff' }, g));",
    replace: "g = S('g', {}, deco); YG.ST.cloud(g, 0, 0, 0.78);",
  },
  // ---- Hopscotch (yg-hop.js): the sidewalk in the outdoor look (2026-12-14, YARD_SCENERY.md) ----
  {
    file: 'yg-hop.js',
    why: 'the sidewalk as Bounce Dunk\'s: slabs, beveled joints, outlined curbs, speckles',
    find: "      quad([[-0.95, -0.4], [0.95, -0.4], [0.95, 5.2], [-0.95, 5.2]], { fill: '#dcd6cc' }); for (let z = -0.4; z < 5.2; z += 0.6) quad([[-0.95, z], [0.95, z], [0.95, z + 0.012], [-0.95, z + 0.012]], { fill: '#c7c0b4' });\n      quad([[-0.95, -0.4], [-0.9, -0.4], [-0.9, 5.2], [-0.95, 5.2]], { fill: '#c2bbae' }); quad([[0.9, -0.4], [0.95, -0.4], [0.95, 5.2], [0.9, 5.2]], { fill: '#c2bbae' });",
    replace: "      // (2026-12-14, the outdoor look: YARD_SCENERY.md) concrete slabs with beveled joints between curbs outlined dark, speckles\n      quad([[-0.95, -0.4], [0.95, -0.4], [0.95, 5.2], [-0.95, 5.2]], { fill: '#e8e1d5' });\n      for (let z = -0.4; z < 5.2; z += 0.6) { quad([[-0.86, z + 0.012], [0.86, z + 0.012], [0.86, z + 0.026], [-0.86, z + 0.026]], { fill: '#faf6ef' }); quad([[-0.86, z], [0.86, z], [0.86, z + 0.012], [-0.86, z + 0.012]], { fill: '#9f9483' }); }\n      { const rnd = YG.ST.rnd(31); let d = '', e = ''; for (let i = 0; i < 90; i++) { const s = P(-0.84 + rnd() * 1.68, 0, -0.3 + rnd() * 5.4), r = r2((0.6 + rnd() * 0.8) * s[2] / 245.7); if (i % 3) d += YG.ST.C(s[0], s[1], r); else e += YG.ST.C(s[0], s[1], r); } YG.ST.P(bg, d, '#cbc1b0'); YG.ST.P(bg, e, '#fbf8f2'); }\n      [-1, 1].forEach(sd => { quad([[sd * 0.86, -0.4], [sd * 0.95, -0.4], [sd * 0.95, 5.2], [sd * 0.86, 5.2]], { fill: '#f8f4ec' }); quad([[sd * 0.855, -0.4], [sd * 0.875, -0.4], [sd * 0.875, 5.2], [sd * 0.855, 5.2]], { fill: '#c3b8a5' }); quad([[sd * 0.945, -0.4], [sd * 0.965, -0.4], [sd * 0.965, 5.2], [sd * 0.945, 5.2]], { fill: '#7d7262' }); });",
  },
  // ---- Ping-Pong (yg-pong.js): the backyard in the outdoor look (2026-12-14, YARD_SCENERY.md: Squish Stack's, as Bounce Dunk's) ----
  {
    file: 'yg-pong.js',
    why: "Stack's sky (YARD_SCENERY.md)",
    find: "<stop offset=\"0\" stop-color=\"#62b4f0\"/><stop offset=\"0.7\" stop-color=\"#aedcfa\"/><stop offset=\"1\" stop-color=\"#e2f4ff\"/>",
    replace: "<stop offset=\"0\" stop-color=\"#5f9fd5\"/><stop offset=\"0.6\" stop-color=\"#9dcff0\"/><stop offset=\"1\" stop-color=\"#d6edf2\"/>",
  },
  {
    file: 'yg-pong.js',
    why: "Stack's lawn",
    find: "<stop offset=\"0\" stop-color=\"#8fcf62\"/><stop offset=\"1\" stop-color=\"#4f9a3c\"/>",
    replace: "<stop offset=\"0\" stop-color=\"#b2df8a\"/><stop offset=\"1\" stop-color=\"#8ccc66\"/>",
  },
  {
    file: 'yg-pong.js',
    why: "Stack's sun and clouds",
    find: "        [[40, 96, 0.7], [210, 70, 0.55], [430, 104, 0.6], [-90, 70, 0.5], [620, 80, 0.6], [760, 60, 0.5]].forEach(([x, y, k]) => { const g = S('g', { transform: 'translate(' + x + ' ' + y + ') scale(' + k + ')', opacity: 0.92 }, sv); [[-28, 6, 17], [-6, -6, 24], [20, 0, 20], [38, 8, 13], [4, 10, 18], [-18, 12, 14]].forEach(([a, b2, r]) => S('circle', { cx: a, cy: b2, r, fill: '#ffffff' }, g)); });",
    replace: "        YG.ST.sky(S('g', {}, sv), 0, 0, 560, 40, 0.9); [[40, 96, 0.7], [210, 70, 0.55], [430, 104, 0.6], [-90, 70, 0.5], [620, 80, 0.6], [760, 60, 0.5]].forEach(([x, y, k]) => YG.ST.cloud(sv, x, y, k));",
  },
  {
    file: 'yg-pong.js',
    why: "the far row: pale trees and two neighbours' houses in the crib's look, over the fence",
    find: "        { let d = 'M-160 150'; for (let x = -160; x <= W + 160; x += 14) d += 'Q' + (x + 7) + ' ' + (122 - ((x * 37 + 999) % 21)) + ' ' + (x + 14) + ' ' + (134 - ((x * 53 + 999) % 11)); S('path', { d: d + 'V190H-160Z', fill: '#8fbf9a', opacity: 0.8 }, far); }\n        S('path', { d: 'M-40 128L-6 104L28 128V170H-40Z', fill: '#c9a596', opacity: 0.8 }, far); S('path', { d: 'M370 124L404 100L438 124V170H370Z', fill: '#c9a596', opacity: 0.8 }, far); S('path', { d: 'M600 126L640 98L680 126V170H600Z', fill: '#c9a596', opacity: 0.8 }, far); S('path', { d: 'M760 128L792 106L824 128V170H760Z', fill: '#c9a596', opacity: 0.75 }, far);",
    replace: "        YG.ST.trees(far, -130, W + 160, 152, 105, 0.42, YG.ST.PALE, 11); YG.ST.house(far, 40, 150, 0.55, YG.ST.HOUSES[0]); YG.ST.house(far, 640, 150, 0.5, YG.ST.HOUSES[1]);",
  },
  {
    file: 'yg-pong.js',
    why: "the big trees behind the fence outlined, as Stack's",
    find: "        const tree = (x, z, h, r, c1, c2) => { const a = gp(x, z), k = a[2]; S('path', { d: 'M' + r2(a[0] - 0.12 * k) + ' ' + r2(a[1]) + 'L' + r2(a[0] - 0.07 * k) + ' ' + r2(a[1] - h * k) + 'L' + r2(a[0] + 0.07 * k) + ' ' + r2(a[1] - h * k) + 'L' + r2(a[0] + 0.12 * k) + ' ' + r2(a[1]) + 'Z', fill: '#7a5034' }, sv);\n          [[-0.7, -h - 0.1, r * 0.8, c1], [0.65, -h, r * 0.85, c1], [0, -h - 0.7, r, c2], [-0.35, -h - 1.1, r * 0.7, c2], [0.4, -h - 1.0, r * 0.66, c2], [0.05, -h - 0.3, r * 0.8, c2]].forEach(([dx, dy, rr, c]) => S('circle', { cx: r2(a[0] + dx * k), cy: r2(a[1] + dy * k), r: r2(rr * k), fill: c }, sv)); };",
    replace: "        const tree = (x, z, h, r, c1, c2) => { const a = gp(x, z); YG.ST.tree(sv, a[0], a[1], (h + 1.6) * a[2] / 200, YG.ST.LIVE, Math.round(x * 7 + 50), ['white', 'apple', 'pink'][Math.abs(Math.round(x)) % 3]); };",
  },
  {
    file: 'yg-pong.js',
    why: "the fence as the crib's: wooden pickets, rails, a hedge and bushes",
    find: "        quad([[-10, 0, GZ], [10, 0, GZ], [10, 1.45, GZ], [-10, 1.45, GZ]], { fill: 'url(#ppFence)' }, sv);\n        { const g = S('g', { stroke: '#8a5a30', 'stroke-width': 0.9, opacity: 0.7 }, sv); for (let x = -10; x <= 10; x += 0.16) line([[x, 0, GZ], [x, 1.45, GZ]], {}, g); }\n        [0.25, 1.2].forEach(y => quad([[-10, y, GZ - 0.02], [10, y, GZ - 0.02], [10, y + 0.09, GZ - 0.02], [-10, y + 0.09, GZ - 0.02]], { fill: '#9a6436' }, sv));\n        for (let x = -9.8; x <= 10; x += 1.8) quad([[x - 0.05, 0, GZ - 0.03], [x + 0.05, 0, GZ - 0.03], [x + 0.05, 1.52, GZ - 0.03], [x - 0.05, 1.52, GZ - 0.03]], { fill: '#8a5a30' }, sv);",
    replace: "        { const a = gp(-10, GZ), b = gp(10, GZ), fh = 1.45 * a[2]; YG.ST.fence(sv, a[0], b[0], a[1] - fh, fh); }",
  },
  {
    file: 'yg-pong.js',
    why: "the shed outlined",
    find: "'V' + Y(0) + 'Z', fill: '#b9d0e6' }, sv);",
    replace: "'V' + Y(0) + 'Z', fill: '#b9d0e6', stroke: '#4b3b22', 'stroke-width': 1.6 }, sv);",
  },
  {
    file: 'yg-pong.js',
    why: "(its roof)",
    find: "'L' + X(0.95) + ' ' + Y(1.65) + 'Z', fill: '#b8604a' }, sv);",
    replace: "'L' + X(0.95) + ' ' + Y(1.65) + 'Z', fill: '#d9826a', stroke: '#4b3b22', 'stroke-width': 1.6, 'stroke-linejoin': 'round' }, sv);",
  },
  {
    file: 'yg-pong.js',
    why: "the tyre swing's tree as Stack's",
    find: "          S('path', { d: 'M' + r2(a[0] - 0.14 * k) + ' ' + r2(a[1]) + 'L' + r2(a[0] - 0.08 * k) + ' ' + r2(a[1] - 2.2 * k) + 'L' + r2(a[0] + 0.08 * k) + ' ' + r2(a[1] - 2.2 * k) + 'L' + r2(a[0] + 0.14 * k) + ' ' + r2(a[1]) + 'Z', fill: '#7a5034' }, sv);",
    replace: "          YG.ST.tree(sv, a[0], a[1], 3.9 * k / 140 * 1.0, YG.ST.LIVE, 77, 'apple');",
  },
  {
    file: 'yg-pong.js',
    why: "(its old leaves: Stack's tree has them)",
    find: "          [[-0.6, -2.5, 0.8, '#4f9a3e'], [0.55, -2.4, 0.75, '#4f9a3e'], [0, -3.0, 0.9, '#5aa84a'], [-0.3, -3.5, 0.6, '#66b456'], [0.4, -3.4, 0.55, '#66b456']].forEach(([dx, dy, r, c]) => S('circle', { cx: r2(a[0] + dx * k), cy: r2(a[1] + dy * k), r: r2(r * k), fill: c }, sv)); }",
    replace: "        }",
  },
  {
    file: 'yg-pong.js',
    why: "the lawn's tufts without the opacity (a layer each)",
    find: "fill: '#3f8a34', opacity: 0.6 }, sv);",
    replace: "fill: '#5fae46' }, sv);",
  },
  {
    file: 'yg-pong.js',
    why: "no warm wash over the scene: Stack's colours stay clear",
    find: "        S('rect', { x: -160, y: -20, width: W + 320, height: H + 40, fill: 'url(#ppSun)' }, sv);",
    replace: "        // (no warm wash: Squish Stack's colours stay clear, YARD_SCENERY.md)",
  },
  // ---------- the yard games' top bar (the user, 2026-12-15): the score pill counts coins (a coin icon on it, Unity's;
  // the coin bumps as coins come in), 3 hearts (ctx.hearts: shown top middle), and the time pill can carry an icon
  // (ctx.timer(text, icon): a counter, e.g. Hoops 3 with a hoop) ----------
  {
    file: 'yard-games.js',
    why: 'the score pill shows the coins the game will pay (score x coinK), bumping when they change',
    find: "let alive = true, playing = false, score = 0, left = G.dur || 0, raf = 0, last = 0, inst = null, parts = [], creatures = [], ended = false;",
    replace: "let alive = true, playing = false, score = 0, left = G.dur || 0, raf = 0, last = 0, inst = null, parts = [], creatures = [], ended = false, hearts = null;\n    const coinsOf = s => Math.round(s * (G.coinK || 1)), showCoins = () => { const c = String(coinsOf(score)); if (scP.textContent !== c) { scP.textContent = c; scP.classList.remove('yg-bump'); void scP.offsetWidth; scP.classList.add('yg-bump'); } };",
  },
  {
    file: 'yard-games.js',
    why: 'add / setScore show coins; ctx.hearts(n) (null: none); ctx.timer(text, icon)',
    find: "add(n, x, y, txt, col) { score = Math.max(0, score + n); scP.textContent = score; scP.classList.remove('yg-bump'); void scP.offsetWidth; scP.classList.add('yg-bump'); if (txt) ctx.toast(txt, x, y, col); },\n      setScore(n) { score = n; scP.textContent = score; }, addTime(s) { if (G.dur && playing) { left += s; tmP.classList.remove('yg-hurry'); } }, timer(txt) { tmP.textContent = txt; tmP.style.display = txt ? '' : 'none'; },",
    replace: "add(n, x, y, txt, col) { score = Math.max(0, score + n); showCoins(); if (txt) ctx.toast(txt, x, y, col); },\n      setScore(n) { score = n; showCoins(); }, addTime(s) { if (G.dur && playing) { left += s; tmP.classList.remove('yg-hurry'); } }, timer(txt, icon) { tmP.textContent = txt; tmP.style.display = txt ? '' : 'none'; tmP.setAttribute('data-icon', icon || ''); },\n      hearts(n) { hearts = n; hud.setAttribute('data-hearts', n == null ? '' : String(n)); }, get heartsLeft() { return hearts; },",
  },

  // ---------- Penalty Kick (the user, 2026-12-15): no 5 kicks and no dots; 3 hearts (a miss or a save costs one), the
  // top-right pill counts the goals, a goal icon on it ----------
  {
    file: 'yg-soccer.js',
    why: 'the how-to: hearts, not 5 penalties',
    find: "'5 penalties. Corners and top shots score bonus points.'",
    replace: "'You have 3 hearts: a save or a miss costs one. Corners and top shots score bonus points.'",
  },
  {
    file: 'yg-soccer.js',
    why: 'no dots pill',
    find: " ctx.crl.parentNode.querySelector('.yg-hud').appendChild(dotsEl);",
    replace: "   // (not shown since 2026-12-15: the hearts and the goals counter instead)",
  },
  {
    file: 'yg-soccer.js',
    why: 'the goals counter; the keeper gets better kick by kick (up to a point)',
    find: "skill = 0.3 + shot * 0.12; ctx.timer('Kick ' + (shot + 1) + '/5'); drawDots(); }",
    replace: "skill = Math.min(0.85, 0.3 + shot * 0.12); ctx.timer(String(res.filter(Boolean).length), 'goal'); drawDots(); }",
  },
  {
    file: 'yg-soccer.js',
    why: 'a save or a miss costs a heart; the goals counter at once',
    find: "outcome = goal ? 'goal' : 'miss'; res[shot] = goal ? 1 : 0; drawDots(); phase = 'after'; ph0 = tNow;",
    replace: "outcome = goal ? 'goal' : 'miss'; res[shot] = goal ? 1 : 0; drawDots(); phase = 'after'; ph0 = tNow;\n        ctx.timer(String(res.filter(Boolean).length), 'goal'); if (!goal) ctx.hearts(Math.max(0, (ctx.heartsLeft == null ? 3 : ctx.heartsLeft) - 1));",
  },
  {
    file: 'yg-soccer.js',
    why: 'the game ends with the last heart, not after 5 kicks',
    find: "shot++; if (shot >= 5) { phase = 'done'; const g = res.filter(Boolean).length; ctx.finish({ sub: g + '/5 goals vs ' + kpName }); } else resetShot(); }",
    replace: "shot++; if (ctx.heartsLeft != null && ctx.heartsLeft <= 0) { phase = 'done'; const g = res.filter(Boolean).length; ctx.finish({ sub: g + (g === 1 ? ' goal' : ' goals') + ' vs ' + kpName }); } else resetShot(); }",
  },
  {
    file: 'yg-soccer.js',
    why: '3 hearts at the start',
    find: "start() { shot = 0; res.length = 0; ctx.setScore(0);",
    replace: "start() { shot = 0; res.length = 0; ctx.setScore(0); ctx.hearts(3);",
  },

  // ---------- Hopscotch (the user, 2026-12-15): the hearts as the other games' (top middle; the ♥ text drew nothing in the
  // pill's font: an empty pill), the pill counts the full runs (laps), a hopscotch icon on it ----------
  {
    file: 'yg-hop.js',
    why: 'hearts + laps at the start of a lap',
    find: "drawStone(); ctx.timer('♥'.repeat(hearts) + '♡'.repeat(3 - hearts)); }",
    replace: "drawStone(); ctx.hearts(hearts); ctx.timer(String(lap), 'hop'); }",
  },
  {
    file: 'yg-hop.js',
    why: 'hearts after a move',
    find: "        ctx.timer('♥'.repeat(Math.max(0, hearts)) + '♡'.repeat(3 - Math.max(0, hearts)));",
    replace: "        ctx.hearts(Math.max(0, hearts));",
  },
  {
    file: 'yg-hop.js',
    why: 'the laps counter as a lap ends',
    find: "lap++; ctx.add(50 + lap * 10,",
    replace: "lap++; ctx.timer(String(lap), 'hop'); ctx.add(50 + lap * 10,",
  },

  // ---------- Bounce Up (the user, 2026-12-15): no clock; 3 hearts (a landing with no tap, or a wobble, costs one: not the
  // first drop onto the mat); the pill counts the bounces, a trampoline icon on it ----------
  {
    file: 'yg-tramp.js',
    why: 'no clock',
    find: "icon: ICON, dur: 40, stars: [200, 450, 800],",
    replace: "icon: ICON, stars: [200, 450, 800],",
  },
  {
    file: 'yg-tramp.js',
    why: 'the how-to: hearts',
    find: "'Tap in the air to twirl for points; finish it before you land!']",
    replace: "'Tap in the air to twirl for points; finish it before you land!', 'You have 3 hearts: a landing with no tap, or a wobble, costs one.']",
  },
  {
    file: 'yg-tramp.js',
    why: 'the bounces counted',
    find: "gotStars = 0, lastJ = '';",
    replace: "gotStars = 0, lastJ = '', bounces = 0;",
  },
  {
    file: 'yg-tramp.js',
    why: '3 hearts, the counter at 0',
    find: "tw = null; gotStars = 0; seedStars(); started = true;",
    replace: "tw = null; gotStars = 0; bounces = 0; ctx.hearts(3); ctx.timer('0', 'bounce'); seedStars(); started = true;",
  },
  {
    file: 'yg-tramp.js',
    why: 'each take-off counted; a missed landing or a wobble costs a heart, the last one ends the game',
    find: "lastJ = j || 'none'; vy = Math.min(VCAP, Math.max(4.3, vin * e + boost)); contact = -1; sag = 0; tapAt = -9; } }",
    replace: "lastJ = j || 'none'; vy = Math.min(VCAP, Math.max(4.3, vin * e + boost)); contact = -1; sag = 0; tapAt = -9;\n                bounces++; ctx.timer(String(bounces), 'bounce');\n                if (bounces > 1 && ctx.playing && (!j || j === 'wobble')) { const h = Math.max(0, (ctx.heartsLeft == null ? 3 : ctx.heartsLeft) - 1); ctx.hearts(h); SFX.miss();\n                  if (!j) { const p = PX(0, MY, cam); ctx.toast('Missed!', p[0] + 70, p[1] - 30, '#ff7a8a'); }\n                  if (h <= 0) ctx.finish({ sub: 'Highest ' + maxH.toFixed(1) + ' m · ' + bounces + ' bounces · ' + twirls + ' twirls', delay: 900 }); } } }",
  },


  // ---------- Ping-Pong (the user, 2026-12-15): the shed, the pots and the watering can in the yard's look; the table 20 %
  // wider, the net exactly as wide; the score plank at the top; no coins pill ----------
  {
    file: 'yg-pong.js',
    why: "Ping-Pong: the shed in the yard's look",
    find: "        { const a = gp(-3.4, GZ - 0.9), k = a[2], X = v => r2(a[0] + v * k), Y = v => r2(a[1] - v * k);\n          S('path', { d: 'M' + X(-0.8) + ' ' + Y(0) + 'V' + Y(1.7) + 'H' + X(0.8) + 'V' + Y(0) + 'Z', fill: '#b9d0e6', stroke: '#4b3b22', 'stroke-width': 1.6 }, sv); S('path', { d: 'M' + X(-0.95) + ' ' + Y(1.65) + 'L' + X(0) + ' ' + Y(2.35) + 'L' + X(0.95) + ' ' + Y(1.65) + 'Z', fill: '#d9826a', stroke: '#4b3b22', 'stroke-width': 1.6, 'stroke-linejoin': 'round' }, sv);\n          S('rect', { x: X(-0.32), y: Y(1.35), width: r2(0.64 * k), height: r2(1.35 * k), fill: '#8faecb', stroke: '#ffffff', 'stroke-width': 1.2 }, sv); S('circle', { cx: X(0.22), cy: Y(0.7), r: 1.3, fill: '#e6c060' }, sv); S('rect', { x: X(-0.68), y: Y(1.35), width: r2(0.26 * k), height: r2(0.3 * k), fill: '#3f6a88', stroke: '#ffffff', 'stroke-width': 1 }, sv); }",
    replace: "        // the garden shed in the yard's look (YARD_SCENERY.md, the user 2026-12-15): boarded walls, the houses' roof and trim, a\n        // double door with its brace, a little window with blue shutters, all outlined dark brown\n        { const a = gp(-3.4, GZ - 0.9), k = a[2], X = v => r2(a[0] + v * k), Y = v => r2(a[1] - v * k), INK = YG.ST.INK, P2 = YG.ST.P;\n          P2(sv, 'M' + X(-0.8) + ' ' + Y(0) + 'V' + Y(1.7) + 'H' + X(0.8) + 'V' + Y(0) + 'Z', '#cfe3ef', { stroke: INK, 'stroke-width': 1.6 });\n          let bd = ''; for (let u = -0.6; u < 0.79; u += 0.2) bd += 'M' + X(u) + ' ' + Y(0.02) + 'V' + Y(1.66); P2(sv, bd, 'none', { stroke: '#b3cde0', 'stroke-width': 1 });\n          P2(sv, 'M' + X(-0.86) + ' ' + Y(1.7) + 'H' + X(0.86) + 'V' + Y(1.6) + 'H' + X(-0.86) + 'Z', '#d8691f', { stroke: INK, 'stroke-width': 1.2 });\n          P2(sv, 'M' + X(-1.0) + ' ' + Y(1.68) + 'L' + X(0) + ' ' + Y(2.38) + 'L' + X(1.0) + ' ' + Y(1.68) + 'Z', '#d9826a', { stroke: INK, 'stroke-width': 1.6, 'stroke-linejoin': 'round' });\n          P2(sv, 'M' + X(-0.6) + ' ' + Y(1.86) + 'H' + X(0.6) + 'M' + X(-0.34) + ' ' + Y(2.04) + 'H' + X(0.34) + 'M' + X(-0.1) + ' ' + Y(2.2) + 'H' + X(0.1), 'none', { stroke: '#e9a28c', 'stroke-width': 1.3, 'stroke-linecap': 'round' });\n          P2(sv, 'M' + X(-0.36) + ' ' + Y(0) + 'V' + Y(1.3) + 'H' + X(0.36) + 'V' + Y(0) + 'Z', '#ecdcbc', { stroke: '#6e5236', 'stroke-width': 1.3 });\n          P2(sv, 'M' + X(0) + ' ' + Y(0.02) + 'V' + Y(1.28) + 'M' + X(-0.33) + ' ' + Y(0.08) + 'L' + X(-0.03) + ' ' + Y(1.22) + 'M' + X(0.33) + ' ' + Y(0.08) + 'L' + X(0.03) + ' ' + Y(1.22), 'none', { stroke: '#b8986a', 'stroke-width': 1.2 });\n          P2(sv, YG.ST.C(a[0] - 0.08 * k, a[1] - 0.66 * k, 1.4) + YG.ST.C(a[0] + 0.08 * k, a[1] - 0.66 * k, 1.4), '#e6b53a', { stroke: INK, 'stroke-width': 0.6 });\n          const wx = -0.6, wy = 1.08, ww = 0.22, wh = 0.26;\n          P2(sv, 'M' + X(wx - 0.1) + ' ' + Y(wy) + 'h' + r2(0.08 * k) + 'v' + r2(wh * k) + 'h' + r2(-0.08 * k) + 'Z' + 'M' + X(wx + ww + 0.02) + ' ' + Y(wy) + 'h' + r2(0.08 * k) + 'v' + r2(wh * k) + 'h' + r2(-0.08 * k) + 'Z', '#7cb6d3', { stroke: INK, 'stroke-width': 1 });\n          P2(sv, 'M' + X(wx) + ' ' + Y(wy) + 'h' + r2(ww * k) + 'v' + r2(wh * k) + 'h' + r2(-ww * k) + 'Z', '#bfe3f2', { stroke: INK, 'stroke-width': 1 });\n          P2(sv, 'M' + X(wx + ww / 2) + ' ' + Y(wy) + 'v' + r2(wh * k) + 'M' + X(wx) + ' ' + Y(wy - wh / 2) + 'h' + r2(ww * k), 'none', { stroke: '#ffffff', 'stroke-width': 1.4 }); }",
  },
  {
    file: 'yg-pong.js',
    why: "Ping-Pong: the potted plants in the yard's look",
    find: "        [[-1.3, 3.55], [1.3, 3.55]].forEach(([x, z]) => { const a = gp(x, z), k = a[2]; S('path', { d: 'M' + r2(a[0] - 0.17 * k) + ' ' + r2(a[1] - 0.36 * k) + 'H' + r2(a[0] + 0.17 * k) + 'L' + r2(a[0] + 0.13 * k) + ' ' + r2(a[1]) + 'H' + r2(a[0] - 0.13 * k) + 'Z', fill: '#c96a44' }, sv);\n          [[-0.12, -0.5, 0.14], [0.1, -0.54, 0.15], [0, -0.66, 0.15], [-0.04, -0.4, 0.12]].forEach(([dx, dy, r], i) => S('circle', { cx: r2(a[0] + dx * k), cy: r2(a[1] + dy * k), r: r2(r * k), fill: i % 2 ? '#4f9a3e' : '#5aa84a' }, sv)); [[-0.1, -0.58], [0.09, -0.62], [0.02, -0.46]].forEach(([dx, dy], i) => S('circle', { cx: r2(a[0] + dx * k), cy: r2(a[1] + dy * k), r: r2(0.04 * k + 0.4), fill: ['#ff6f91', '#ffd84a', '#ffffff'][i] }, sv)); });",
    replace: "        // potted plants in the yard's look (the user 2026-12-15): terracotta pots with a rim, the hedge's round greens and flowers, outlined\n        [[-1.3, 3.55], [1.3, 3.55]].forEach(([x, z], pi) => { const a = gp(x, z), k = a[2], INK = YG.ST.INK, P2 = YG.ST.P, C = YG.ST.C;\n          const bl = [[-0.12, -0.48, 0.14], [0.11, -0.5, 0.14], [0, -0.64, 0.15], [-0.05, -0.38, 0.12], [0.09, -0.38, 0.11]];\n          P2(sv, bl.map(([dx, dy, r]) => C(a[0] + dx * k, a[1] + dy * k, r * k + 1.4)).join(''), INK);\n          P2(sv, bl.map(([dx, dy, r]) => C(a[0] + dx * k, a[1] + dy * k, r * k)).join(''), '#3f9e37');\n          P2(sv, bl.map(([dx, dy, r]) => C(a[0] + (dx - 0.03) * k, a[1] + (dy - 0.03) * k, r * k * 0.72)).join(''), '#6cc24f');\n          P2(sv, bl.filter((_, i) => i % 2 === 0).map(([dx, dy, r]) => C(a[0] + (dx - 0.06) * k, a[1] + (dy - 0.06) * k, r * k * 0.3)).join(''), '#aee87c');\n          [[-0.1, -0.56], [0.1, -0.6], [0.02, -0.44], [-0.14, -0.4]].forEach(([dx, dy], i) => { const fx = a[0] + dx * k, fy = a[1] + dy * k, fr = 0.022 * k + 0.6, col = [pi ? '#ffd1e8' : '#fff3a8', '#ffffff', pi ? '#fff3a8' : '#ffd1e8', '#d9c8ff'][i];\n            let f = ''; for (let j = 0; j < 5; j++) f += C(fx + Math.cos(j * 1.2566) * fr * 1.3, fy + Math.sin(j * 1.2566) * fr * 1.3, fr); P2(sv, f, col, { stroke: INK, 'stroke-width': 0.5 }); P2(sv, C(fx, fy, fr * 0.7), '#ffb84a'); });\n          P2(sv, 'M' + r2(a[0] - 0.16 * k) + ' ' + r2(a[1] - 0.3 * k) + 'H' + r2(a[0] + 0.16 * k) + 'L' + r2(a[0] + 0.12 * k) + ' ' + r2(a[1]) + 'H' + r2(a[0] - 0.12 * k) + 'Z', '#d9826a', { stroke: INK, 'stroke-width': 1.4, 'stroke-linejoin': 'round' });\n          P2(sv, 'M' + r2(a[0] - 0.19 * k) + ' ' + r2(a[1] - 0.38 * k) + 'H' + r2(a[0] + 0.19 * k) + 'V' + r2(a[1] - 0.29 * k) + 'H' + r2(a[0] - 0.19 * k) + 'Z', '#c56a4f', { stroke: INK, 'stroke-width': 1.4, 'stroke-linejoin': 'round' });\n          P2(sv, 'M' + r2(a[0] - 0.1 * k) + ' ' + r2(a[1] - 0.24 * k) + 'L' + r2(a[0] - 0.08 * k) + ' ' + r2(a[1] - 0.05 * k), 'none', { stroke: '#e9a28c', 'stroke-width': 1.6, 'stroke-linecap': 'round' }); });",
  },
  {
    file: 'yg-pong.js',
    why: "Ping-Pong: the watering can in the yard's look",
    find: "        { const a = gp(1.75, 2.4), k = a[2]; S('path', { d: 'M' + r2(a[0] - 0.13 * k) + ' ' + r2(a[1]) + 'V' + r2(a[1] - 0.22 * k) + 'H' + r2(a[0] + 0.13 * k) + 'V' + r2(a[1]) + 'Z', fill: '#4fa8e8', stroke: '#2f78b8', 'stroke-width': 0.8 }, sv); S('path', { d: 'M' + r2(a[0] + 0.13 * k) + ' ' + r2(a[1] - 0.18 * k) + 'L' + r2(a[0] + 0.3 * k) + ' ' + r2(a[1] - 0.32 * k), stroke: '#2f78b8', 'stroke-width': r2(0.03 * k) }, sv); S('path', { d: 'M' + r2(a[0] - 0.08 * k) + ' ' + r2(a[1] - 0.22 * k) + 'Q' + r2(a[0]) + ' ' + r2(a[1] - 0.36 * k) + ' ' + r2(a[0] + 0.08 * k) + ' ' + r2(a[1] - 0.22 * k), stroke: '#2f78b8', 'stroke-width': 1, fill: 'none' }, sv); }",
    replace: "        // a watering can in the yard's look (the user 2026-12-15): a round blue can, its spout and rose, its handle, outlined, a shine\n        { const a = gp(1.75, 2.4), k = a[2], INK = YG.ST.INK, P2 = YG.ST.P, X = v => r2(a[0] + v * k), Y = v => r2(a[1] - v * k);\n          P2(sv, 'M' + X(-0.07) + ' ' + Y(0.24) + 'Q' + X(0) + ' ' + Y(0.4) + ' ' + X(0.07) + ' ' + Y(0.24), 'none', { stroke: INK, 'stroke-width': r2(0.035 * k + 2.2), 'stroke-linecap': 'round' });\n          P2(sv, 'M' + X(-0.07) + ' ' + Y(0.24) + 'Q' + X(0) + ' ' + Y(0.4) + ' ' + X(0.07) + ' ' + Y(0.24), 'none', { stroke: '#4fa8e8', 'stroke-width': r2(0.035 * k), 'stroke-linecap': 'round' });\n          P2(sv, 'M' + X(0.1) + ' ' + Y(0.08) + 'L' + X(0.3) + ' ' + Y(0.26), 'none', { stroke: INK, 'stroke-width': r2(0.04 * k + 2.2), 'stroke-linecap': 'round' });\n          P2(sv, 'M' + X(0.1) + ' ' + Y(0.08) + 'L' + X(0.3) + ' ' + Y(0.26), 'none', { stroke: '#4fa8e8', 'stroke-width': r2(0.04 * k), 'stroke-linecap': 'round' });\n          P2(sv, 'M' + X(0.27) + ' ' + Y(0.22) + 'L' + X(0.35) + ' ' + Y(0.33) + 'L' + X(0.38) + ' ' + Y(0.25) + 'Z', '#ffcf33', { stroke: INK, 'stroke-width': 1, 'stroke-linejoin': 'round' });\n          P2(sv, 'M' + X(-0.14) + ' ' + Y(0) + 'V' + Y(0.18) + 'Q' + X(-0.14) + ' ' + Y(0.25) + ' ' + X(-0.07) + ' ' + Y(0.25) + 'H' + X(0.07) + 'Q' + X(0.14) + ' ' + Y(0.25) + ' ' + X(0.14) + ' ' + Y(0.18) + 'V' + Y(0) + 'Z', '#4fa8e8', { stroke: INK, 'stroke-width': 1.4, 'stroke-linejoin': 'round' });\n          P2(sv, 'M' + X(-0.14) + ' ' + Y(0.06) + 'H' + X(0.14), 'none', { stroke: '#2f78b8', 'stroke-width': 1.2 });\n          P2(sv, 'M' + X(-0.09) + ' ' + Y(0.08) + 'V' + Y(0.19), 'none', { stroke: '#bfe3ff', 'stroke-width': r2(0.025 * k + 0.6), 'stroke-linecap': 'round' }); }",
  },
  {
    file: 'yg-pong.js',
    why: "Ping-Pong: the table 20% wider (0.6 -> 0.72 half width)",
    find: "G = 8.2, TW = 0.6, Z0 = 0.55,",
    replace: "G = 8.2, TW = 0.72, Z0 = 0.55,",
  },
  {
    file: 'yg-pong.js',
    why: "Ping-Pong: the net as wide as the table (it stuck out 6 cm each side)",
    find: "{ const a = P(-TW - 0.06, TY, ZN), b2 = P(TW + 0.06, TY, ZN), c = P(TW + 0.06, TY + NH, ZN), d = P(-TW - 0.06, TY + NH, ZN);",
    replace: "{ const a = P(-TW, TY, ZN), b2 = P(TW, TY, ZN), c = P(TW, TY + NH, ZN), d = P(-TW, TY + NH, ZN);",
  },
  {
    file: 'yg-pong.js',
    why: "Ping-Pong: the net's strings",
    find: "const x = -TW - 0.06 + (2 * TW + 0.12) * i / 30,",
    replace: "const x = -TW + 2 * TW * i / 30,",
  },
  {
    file: 'yg-pong.js',
    why: "Ping-Pong: the net's rows",
    find: "p = P(-TW - 0.06, y, ZN), q = P(TW + 0.06, y, ZN);",
    replace: "p = P(-TW, y, ZN), q = P(TW, y, ZN);",
  },
  {
    file: 'yg-pong.js',
    why: "Ping-Pong: the net's width in play",
    find: "b.y < TY + NH + BR && Math.abs(b.x) < TW + 0.06)",
    replace: "b.y < TY + NH + BR && Math.abs(b.x) < TW)",
  },
  {
    file: 'yg-pong.js',
    why: "Ping-Pong: the score plank at the top, level with the back button",
    find: "style: 'position:absolute;left:50%;top:12.5%;transform:translateX(-50%);font-size:14px;padding:6px 12px;white-space:nowrap;'",
    replace: "style: 'position:absolute;left:50%;top:3.4%;transform:translateX(-50%);font-size:14px;padding:6px 12px;white-space:nowrap;'",
  },
  {
    file: 'yg-pong.js',
    why: "Ping-Pong: no coins pill top right (the user, 2026-12-15)",
    find: "id: 'pong', land: true,",
    replace: "id: 'pong', land: true, noScore: true,",
  },
  {
    file: 'yard-games.js',
    why: "a game without a coins pill (G.noScore: Ping-Pong's score is its own plank; the user, 2026-12-15)",
    find: "const scP = D('div', { cls: 'yg-pill yg-score' }, pills, '0'),",
    replace: "const scP = D('div', { cls: 'yg-pill yg-score', style: G.noScore ? 'display:none' : '' }, pills, '0'),",
  },
];

// A stroke under a small Gaussian blur (stdDeviation ~1.6), drawn instead as five see-through strokes of growing width
// (2 units apart): together as dark as the original in the middle, fading out over ~6 units each side; no filter, so
// nothing has to be blurred again when the tiles under it are redrawn. (A function declaration: used in PATCHES above.)
function softStroke(d, color, op, w, tr) {
  const a = (1 - Math.pow(1 - op, 1 / 5)).toFixed(3);
  return '<g fill="none" stroke="' + color + '"' + (tr ? ' transform="' + tr + '"' : '') + '>'
    + [6, 4, 2, 0, -2].map(k => '<path d="' + d + '" stroke-width="' + Math.max(1, w + k) + '" stroke-opacity="' + a + '"></path>').join('') + '</g>';
}

export function applyPatches(rel, text) {
  for (const p of PATCHES) {
    if (p.file !== rel) continue;
    const n = text.split(p.find).length - 1;
    const want = p.count || 1;
    if (n !== want) throw new Error(`patch for ${p.file} (${p.why}): expected the code ${want} time(s), found it ${n} times. The prototype changed here; update webgame/patches.mjs.`);
    text = text.split(p.find).join(p.replace);
  }
  return text;
}
