// The creature rig, compiled to C#: the app's own rig code (rive-rig.js, rive-generic.js, the defs and move files, as
// parity.mjs loads them) and the browser stand-in it runs on (dom-shim.js, virtual-clock.js, live-host.js), turned into
// plain C# ahead of time, so Unity animates every creature natively (Creatures/NativeRig.cs): no JS engine, no
// recordings, the same frames as the app.
//
// Why compiled and not rewritten by hand: the rig is ~2 MB of dense JS (rive-generic.js alone draws a hundred
// creatures, each its own special cases) and it changes with every design drop. A hand port would take months and
// drift; this is the same code, so it draws the same thing, and re-running this after a drop keeps Unity in step.
//
// Each script becomes one static class with Run() (unity/Assets/Scripts/Creatures/Js/Gen/<name>.cs). The JS values
// live in Creatures/Js (JsValue.cs: V, a struct; JsObject.cs; Rt.cs: the operators and the built-ins, as the
// language defines them: number formatting, property order, stable sort, regexes...). What the compiler does:
//   - every binding a C# local (closures are C# lambdas, which capture the same way), `let` in a loop a fresh one per
//     turn when a closure keeps it; var / function declarations hoisted; the top level the global object's
//   - functions take (this, argc, a0..a3, rest): no array for a call of up to four arguments
//   - numbers stay doubles and strings C# strings where the expression's type is plain (arithmetic, literals,
//     concatenation), V otherwise; a let / const that only ever holds numbers is a C# double; Math.* (fdlibm, as V8)
//     and a few built-ins called directly; the stand-in's markup writer done natively (Creatures/Js/Dom.cs)
//   - small arrays a caller only takes apart never made (2026-11-26: the rig's point functions, `glob = (x, y) =>
//     [gx, gy]`, made most of a frame's garbage): a function returning `[x, y]` / `[x, y, z]` (or another such
//     function's value) gets a body giving the elements (JsFunction.FnT, a Tup), and `const [a, b] = f()`, `f()[0]`,
//     a const only ever read as `q[0]`, `q[1]` and such a function's own `return f()` call it that way (Rt.CallT); any
//     other function there gives its value as it is. JSC_NOTUP=1 turns it off.
//   - tiny number helpers called directly (2026-11-27: clamp, r2, SM, lerp... thousands of calls a frame, each a
//     closure call with its numbers boxed): a `const f = (a, b) => <numbers>` whose body uses only its parameters,
//     Math, numbers and other such helpers is also a static C# method on doubles, called as one where the call can't
//     tell the difference (inferHelpers below), its value a number the caller's own numbers can keep. JSC_NOINLINE=1
//     turns it off.
//   - a read of a fixed name (`o.name`) keeps its own cache (Rt.GetC: the object it read last and the slot), so the
//     same object read again at that place is one slot read, not a scan or a hash of the name. JSC_NOIC=1 turns it off.
//
//   node tools/unity/rig/jsc.mjs            (after node webgame/build.mjs; writes Creatures/Js/Gen)
//   node tools/unity/rig/jsc.mjs --test     (also the test scenarios, tools/unity/rig-test/scenarios.js, for rig-test)
import fs from 'node:fs';
import path from 'node:path';
import { createRequire } from 'node:module';
import { fileURLToPath } from 'node:url';

const require = createRequire(import.meta.url);
const { parse } = require('@babel/parser');
const traverse = require('@babel/traverse').default;

const HERE = path.dirname(fileURLToPath(import.meta.url));
const REPO = path.resolve(HERE, '../../..');
const WORK = path.join(REPO, 'webgame/test/out/unity-webgame');
const OUT = path.join(REPO, 'unity/Assets/Scripts/Creatures/Js/Gen');
const RIG = eval(fs.readFileSync(path.join(HERE, 'parity.mjs'), 'utf8').match(/export const RIG_SCRIPTS = (\[[\s\S]*?\]);/)[1]);

export const YARD_SCRIPTS = ['yard-games.js', 'yg-intros.js', 'yg-hoop.js', 'yg-dunk.js', 'yg-climb.js', 'yg-soccer.js', 'yg-hop.js', 'yg-tramp.js', 'yg-slide.js', 'yg-corn.js', 'yg-pong.js'];

// ---------------------------------------------------------------------------------------------------------------
// the scripts, in the order the host runs them
export function scriptList(test) {
  const list = [
    ['dom-shim.js', path.join(HERE, 'dom-shim.js')],
    ['live-host.js', path.join(HERE, 'live-host.js')],
    ['virtual-clock.js', path.join(HERE, 'virtual-clock.js')],
    ...RIG.map((s) => [s, path.join(WORK, s)]),
    // the creatures' border looks (the menu loads them before the rig: Main Menu.dc.html)
    ['app/look-lines.js', path.join(WORK, 'app/look-lines.js')],
    ['app/rig-look.js', path.join(WORK, 'app/rig-look.js')],
    ['result-states.js', null],   // tools/rig/result.html addStates (below)
    ['native-host.js', path.join(HERE, 'native-host.js')],
    // the kitchen feeding game's moves (Unity's own: the reactions to a held food, the refusals; Games/Feed)
    ['feed-moves.js', path.join(HERE, 'feed-moves.js')],
    // the yard games (Games/Yard/YardJs.cs): the bridge first (it hands the saved bests over before yard-games.js
    // reads them), then the page's scripts in the menu page's order (Main Menu.dc.html: yard-games.js, yg-intros.js,
    // the games)
    ['yard-host.js', path.join(HERE, 'yard-host.js')],
    ...YARD_SCRIPTS.map((s) => [s, path.join(WORK, s)]),
    // the mini-games' rig stages (tools/rig/sort.html, hop.html: each page's own script, taken from it below), then
    // the bridge Unity talks to them through (Creatures/RigStage.cs)
    ...STAGE_PAGES.map((p) => [p + '-stage.js', null]),
    ['stage-host.js', path.join(HERE, 'stage-host.js')],
    // the house's drawings at runtime (House/HouseDraw.cs's Eval): the Squad House page's scripts from house4.js on
    // (the pieces, movies, club fx, vacuum bot, TV sound, the beach) and tools/unity/house/draw-host.js with the page's
    // own methods and constants copied in, as tools/unity/rig/bundle.mjs bundles them (taken from its scripts.bytes)
    ...houseScripts().map((n) => [n, null]),
  ];
  if (test) list.push(['scenarios.js', path.join(REPO, 'tools/unity/rig-test/scenarios.js')]);
  return list;
}

// The house's scripts as bundle.mjs bundled them (unity/Assets/Resources/Rig/scripts.bytes, from house4.js to
// house-draw.js): name -> source
let _house = null;
function houseBundle() {
  if (_house) return _house;
  const zlib = require('node:zlib');
  const all = JSON.parse(zlib.gunzipSync(fs.readFileSync(path.join(REPO, 'unity/Assets/Resources/Rig/scripts.bytes'))));
  const i = all.findIndex((x) => x[0] === 'house4.js');
  _house = new Map(i < 0 ? [] : all.slice(i));
  return _house;
}
export function houseScripts() { return [...houseBundle().keys()]; }

// A script's source: its file, or one taken from a page (the result card's states, a stage page's script, the house's)
export function scriptSource(name, file) {
  if (file) return fs.readFileSync(file, 'utf8');
  if (houseBundle().has(name)) return houseBundle().get(name);
  if (name === 'result-states.js') return resultStates();
  const m = name.match(/^(\w+)-stage\.js$/);
  if (m) return stagePage(m[1]);
  throw new Error('no source for ' + name);
}

// tools/rig/<page>.html's own script (the last one, the stage: `window.<page>Stage`), run as the page runs it but in
// the rig's one realm: with a `window` of its own over the global one (its innerWidth / innerHeight the play area's,
// its __rigPause, its stage and posted messages kept apart from the other page's) and a fresh <div id="board"> (the
// page's body). The page's first script (fetch over XHR, the frame pause) is the WebView's: the realm has its clock.
export const STAGE_PAGES = ['sort', 'hop'];
export function stagePage(page) {
  const html = fs.readFileSync(path.join(REPO, 'tools/rig', page + '.html'), 'utf8').replace(/\r\n/g, '\n');
  const body = html.match(/<div id="board"><\/div>\s*<script>\n([\s\S]*?)<\/script>\s*<\/body>/);
  if (!body) throw new Error(`tools/rig/${page}.html: no stage script after #board`);
  // the page's one CSS rule that changes a rig's measured box: its own floor shadow hidden (sort.html), which the
  // stand-in's getBBox then leaves out as Chrome does (dom-shim.js __cssHidden)
  const hideShadow = /\.ch ellipse\[fill="#6a1b9a"\]\s*\{\s*display:\s*none;?\s*\}/.test(html);
  return `// tools/rig/${page}.html's stage script (taken from the page by tools/unity/rig/jsc.mjs), in a window of its own\n`
    + `(function (G) {\n`
    + `  var d = G.document, old = d.getElementById('board'); if (old) old.removeAttribute('id');\n`
    + `  var b = d.createElement('div'); b.setAttribute('id', 'board'); d.body.appendChild(b);\n`
    + (hideShadow ? `  var hid = G.__cssHidden; G.__cssHidden = function (el) { if (el.localName === 'ellipse' && el.getAttribute('fill') === '#6a1b9a') for (var p = el.parentNode; p; p = p.parentNode) if (p === b) return true; return hid ? hid(el) : false; };\n` : '')
    + `  var W = Object.create(G); W.innerWidth = 400; W.innerHeight = 300; W.__rigPause = function () {};\n`
    + `  (G.__stages || (G.__stages = {}))[${JSON.stringify(page)}] = { win: W, board: b };\n`
    + `  (function (window) {\n${body[1]}\n  })(W);\n`
    + `  b.removeAttribute('id');\n`
    + `})(typeof globalThis !== 'undefined' ? globalThis : this);\n`;
}

// tools/rig/result.html's addStates, as record.mjs --clip result takes it from the page: the result card's states
export function resultStates() {
  const page = fs.readFileSync(path.join(REPO, 'tools/rig/result.html'), 'utf8');
  const helpers = page.match(/const AR = K => \(\{ armL: K, armR: K \}\), ER = K => \(\{ earL: K, earR: K \}\);/)[0];
  const body = page.match(/function addStates\(\) \{\n([\s\S]*?)\n  \}\n/)[1];
  return `// tools/rig/result.html addStates (taken from the page by tools/unity/rig/jsc.mjs): the result card's states\n`
    + `(function () { if (window.__resStates) return; window.__resStates = true;\n${helpers}\n${body}\n})();\n`;
}

// ---------------------------------------------------------------------------------------------------------------
const CS_KEYWORDS = new Set('abstract as base bool break byte case catch char checked class const continue decimal default delegate do double else enum event explicit extern false finally fixed float for foreach goto if implicit in int interface internal is lock long namespace new null object operator out override params private protected public readonly ref return sbyte sealed short sizeof stackalloc static string struct switch this throw true try typeof uint ulong unchecked unsafe ushort using virtual void volatile while var dynamic value yield async await'.split(' '));

const csStr = (s) => '"' + Array.from(String(s)).map((ch) => {
  const c = ch.codePointAt(0);
  if (ch === '"') return '\\"';
  if (ch === '\\') return '\\\\';
  if (c >= 0x20 && c < 0x7f) return ch;
  if (c === 10) return '\\n';
  if (c === 13) return '\\r';
  if (c === 9) return '\\t';
  if (c > 0xffff) { const s2 = ch; return '\\u' + s2.charCodeAt(0).toString(16).padStart(4, '0') + '\\u' + s2.charCodeAt(1).toString(16).padStart(4, '0'); }
  return '\\u' + c.toString(16).padStart(4, '0');
}).join('') + '"';

function csNum(v) {
  if (Number.isNaN(v)) return 'double.NaN';
  if (v === Infinity) return 'double.PositiveInfinity';
  let s = String(v);
  if (/^-?\d+$/.test(s)) return s + 'D';
  if (/e/.test(s) && !/\./.test(s)) return s.replace('e', '.0e').replace('e+', 'e');
  return s.replace('e+', 'e');
}

class Compiler {
  constructor(name, src) {
    this.name = name; this.src = src;
    this.names = new Map();   // babel Binding -> C# name
    this.uid = 0;
    this.fnStack = [];        // { self, argc, arrow, strict }
    this.loops = [];          // { kind, cont: label or null, used }
    this.regexes = [];
    this.strict = false;
  }
  tmp(p = 't') { return '_' + p + (++this.uid); }
  nameOf(binding) {
    let n = this.names.get(binding);
    if (!n) {
      const base = binding.identifier.name.replace(/\$/g, '_S');
      n = (CS_KEYWORDS.has(base) ? '@' + base : base) + '_' + (++this.uid);
      this.names.set(binding, n);
    }
    return n;
  }
  // (JSC_COUNT=1) how a call's value is used: destructured, indexed, returned, an argument, kept in a const
  useOf(p) {
    const q = p.parentPath, n = q.node;
    if (q.isVariableDeclarator() && n.init === p.node) {
      if (q.get('id').isArrayPattern()) return 'destr';
      if (q.get('id').isIdentifier()) {
        const b = q.scope.getBinding(n.id.name);
        if (!b) return 'local?';
        const idx = b.referencePaths.every((r) => r.parentPath.isMemberExpression() && r.parentPath.node.object === r.node && r.parentPath.node.computed && r.parentPath.node.property.type === 'NumericLiteral' && !(r.parentPath.parentPath.isAssignmentExpression() && r.parentPath.parentPath.node.left === r.parentPath.node));
        return (b.constantViolations.length ? 'let-' : 'const-') + (idx ? 'idx' : 'esc');
      }
    }
    if (q.isAssignmentExpression() && n.right === p.node) return q.get('left').isArrayPattern() ? 'destr=' : 'assign';
    if (q.isMemberExpression() && n.object === p.node) return n.computed && n.property.type === 'NumericLiteral' ? 'index' : 'member';
    if (q.isReturnStatement() || (q.isArrowFunctionExpression() && n.body === p.node)) return 'return';
    if (q.isCallExpression() && n.callee !== p.node) { const c = q.get('callee'); return 'arg ' + (c.isIdentifier() ? c.node.name : c.isMemberExpression() && !c.node.computed ? '.' + c.node.property.name : '?'); }
    if (q.isConditionalExpression()) return 'cond';
    if (q.isExpressionStatement()) return 'stmt';
    return 'other ' + n.type;
  }
  // (JSC_COUNT=1, a measuring build: each allocation site counted, Gen.Cnt, its places in sites.json)
  cnt(p, kind, code) {
    if (!COUNT) return code;
    const l = p.node.loc ? p.node.loc.start : { line: 0, column: 0 };
    SITES.push(`${this.name}:${l.line}:${l.column} ${kind}`);
    return `Cnt.A(${SITES.length - 1}, ${code})`;
  }
  err(path, msg) { const l = path.node.loc ? path.node.loc.start : { line: '?', column: '?' }; return new Error(`${this.name}:${l.line}:${l.column}: ${msg}`); }

  compile() {
    const ast = parse(this.src, { sourceType: 'script', allowReturnOutsideFunction: false });
    let prog;
    traverse(ast, { Program(p) { prog = p; p.stop(); } });
    this.prog = prog;
    this.sbufs = this.inferStrBufs(prog);
    // (the ones only their own function uses, no closure: dead when it returns, their buffers lent: JsStrBuf.Local)
    this.sbufLocal = new Set([...this.sbufs].filter((b) => { const f = b.path.getFunctionParent(); return f && !f.node.async && !f.node.generator && b.referencePaths.concat(b.constantViolations).every((r) => r.getFunctionParent() === f); }));
    this.helpers = process.env.JSC_NOINLINE ? new Map() : this.inferHelpers(prog);
    this.helperDefs = [];
    this.inferKnown(prog);
    this.icOn = !process.env.JSC_NOIC; this.icN = 0; this.mcN = 0; this.lits = [];
    this.typed = process.env.JSC_UNTYPED && (process.env.JSC_UNTYPED === '*' || process.env.JSC_UNTYPED.split(',').includes(this.name)) ? new Set() : this.inferNumbers(prog);
    this.strict = (prog.node.directives || []).some((d) => d.value.value === 'use strict');
    this.tupOn = !process.env.JSC_NOTUP;
    this.tupFns = this.tupOn ? this.inferTupleFns(prog) : new Set();
    this.tupLocals = this.tupOn ? this.inferTupleLocals(prog) : new Set();
    const body = [];
    // the top level: var / function declarations are the global object's (they are in a browser too)
    for (const [n, b] of Object.entries(prog.scope.bindings)) {
      if (b.kind === 'var' || b.kind === 'hoisted') body.push(`GDecl(${csStr(n)});`);
    }
    this.fnStack.push({ self: 'V.Undef', top: true, strict: this.strict });
    for (const s of prog.get('body')) if (s.isFunctionDeclaration()) body.push(this.funcDecl(s));
    for (const s of prog.get('body')) if (!s.isFunctionDeclaration()) body.push(this.stmt(s));
    this.fnStack.pop();
    const cls = 'S_' + this.name.replace(/[^A-Za-z0-9]/g, '_');
    const known = this.knownDefs();
    if (known) this.helperDefs.push(known);
    // (2026-11-30: the statics are set as Run starts, not by initialisers: a class with a static constructor is checked by
    // IL2CPP at every use of its statics)
    const re = this.regexes.map((r, i) => `        static System.Text.RegularExpressions.Regex RX${i};`).join('\n');
    const init = [...this.regexes.map((r, i) => `RX${i} = JsRegExp.Compile(${csStr(r.src)}, ${csStr(r.flags)});`),
      ...(this.icN ? [`_ic = NewIC(${this.icN});`] : []), ...(this.mcN ? [`_mc = NewMC(${this.mcN});`] : []),
      ...(this.lits.length ? [`_sh = new Shape[${this.lits.length}];`, `_ln = new string[][] {\n${this.lits.map((l) => `new string[] { ${l.map(csStr).join(', ')} }`).join(',\n')}\n};`] : [])];
    return { cls, code: `// ${this.name}, compiled to C# by tools/unity/rig/jsc.mjs from the app's script. Generated: don't edit, re-run jsc.mjs.
#pragma warning disable CS0162, CS0164, CS0168, CS0219, CS8321
using static SquishSquad.Creatures.Js.Rt;

namespace SquishSquad.Creatures.Js.Gen
{
    public static class ${cls}
    {
${re}
${this.helperDefs.join('\n')}
${this.icN ? `        static IC[] _ic;` : ''}${this.mcN ? ` static MC[] _mc;` : ''}${this.lits.length ? ` static Shape[] _sh; static string[][] _ln;` : ''}
        public static void Run()
        {
${[...init, ...body].join('\n')}
        }
    }
}
` };
  }

  // ------------------------------------------------------------------ bindings
  // the C# declarations of the bindings a scope owns (at its top: closures may use them before their line)
  declsOf(scope, skip) {
    const out = [];
    for (const [n, b] of Object.entries(scope.bindings)) {
      if (b.kind === 'param' || (skip && skip.has(b))) continue;
      if (scope.path.isProgram()) continue;
      if (b.kind === 'local' && b.path.isFunctionExpression()) continue;   // a named function expression: its own
      out.push(this.typed.has(b) ? `double ${this.nameOf(b)} = 0;` : this.sbufs.has(b) ? `JsStrBuf ${this.nameOf(b)} = null;` : this.tupLocals.has(b) ? `Tup ${this.nameOf(b)} = default;` : `V ${this.nameOf(b)} = default;`);
    }
    return out;
  }
  hoistedFns(stmts) { return stmts.filter((s) => s.isFunctionDeclaration()).map((s) => this.funcDecl(s)); }
  funcDecl(s) {
    const b = s.scope.parent.getBinding(s.node.id.name) || s.parentPath.scope.getBinding(s.node.id.name);
    const nat = ((!process.env.JSC_NONATIVE && NATIVE[this.name]) || {})[s.node.id.name];
    const fn = nat ? `Fn(${nat}, ${s.node.params.length}, ${csStr(s.node.id.name)}, false)` : this.cnt(s, 'function', this.func(s, s.node.id.name));
    if (!b || b.scope.path.isProgram()) return `GSet(${csStr(s.node.id.name)}, ${fn});`;
    return `${this.nameOf(b)} = ${fn};`;
  }
  ref(path, name) {
    const b = path.scope.getBinding(name);
    if (!b || b.scope.path.isProgram()) return null;
    if (b.kind === 'local' && b.path.isFunctionExpression()) return { named: b, code: this.namedRef(b) };
    return { code: this.nameOf(b), b, num: this.typed.has(b), sb: this.sbufs.has(b), tup: this.tupLocals.has(b) };
  }

  // ------------------------------------------------------------------ strings built up in place
  // a `let` that starts as a string and is only ever added to (`s += ...`) or set to a string: a JsStrBuf (the parts
  // written into one buffer, the string made when it's read), not a new string at every +=
  inferStrBufs(prog) {
    const out = new Set();
    const isStr = (p) => {
      const n = p.node;
      if (n.type === 'StringLiteral' || n.type === 'TemplateLiteral') return true;
      if (n.type === 'BinaryExpression' && n.operator === '+') return isStr(p.get('left')) || isStr(p.get('right'));
      if (n.type === 'ConditionalExpression') return isStr(p.get('consequent')) && isStr(p.get('alternate'));
      return false;
    };
    prog.traverse({
      VariableDeclarator: (d) => {
        const decl = d.parentPath;
        if (decl.node.kind !== 'let' || !d.get('id').isIdentifier() || !d.node.init || !isStr(d.get('init'))) return;
        if (!decl.parentPath.isBlockStatement() && !decl.parentPath.isProgram()) return;   // (not a for head)
        const b = d.scope.getBinding(d.node.id.name);
        if (!b || b.scope.path.isProgram() || b.path !== d) return;
        if (!b.constantViolations.length) return;
        if (!b.constantViolations.every((v) => v.isAssignmentExpression() && v.get('left').isIdentifier() && (v.node.operator === '+=' || (v.node.operator === '=' && isStr(v.get('right')))))) return;
        out.add(b);
      },
    });
    return out;
  }

  // ------------------------------------------------------------------ small arrays taken apart (Tup)
  // [x], [x, y], [x, y, z]: no spread, no holes
  plainArr(n) { return n.type === 'ArrayExpression' && n.elements.length >= 1 && n.elements.length <= 3 && n.elements.every((e) => e && e.type !== 'SpreadElement'); }
  // a call CallT can make: a named function (not a built-in the compiler calls directly), up to four arguments
  tupCall(p) { const n = p.node; return n.type === 'CallExpression' && p.get('callee').isIdentifier() && !!p.scope.getBinding(n.callee.name) && n.arguments.length <= 4 && !n.arguments.some((a) => a.type === 'SpreadElement'); }
  // an expression whose value can come as a Tup without being made: a small array literal, a call, either of a ?:
  tupSource(p) {
    const n = p.node;
    if (n.type === 'ParenthesizedExpression') return this.tupSource(p.get('expression'));
    if (n.type === 'ConditionalExpression') return this.tupSource(p.get('consequent')) || this.tupSource(p.get('alternate'));
    return this.plainArr(n) || this.tupCall(p);
  }
  // the expression as a Tup (C#)
  tup(p) {
    const n = p.node;
    if (n.type === 'ParenthesizedExpression') return this.tup(p.get('expression'));
    if (n.type === 'ConditionalExpression') return `(${this.b(p.get('test'))} ? ${this.tup(p.get('consequent'))} : ${this.tup(p.get('alternate'))})`;
    if (this.plainArr(n)) return `new Tup(${p.get('elements').map((e) => this.v(e)).join(', ')})`;
    if (this.tupCall(p)) return `CallT(${[this.v(p.get('callee')), 'V.Undef', ...p.get('arguments').map((a) => this.v(a))].join(', ')})`;
    return `Tup.Of(${this.v(p)})`;
  }
  // a reference read as `q[k]` (k a whole number) and nothing else: not assigned to, called, deleted, destructured into
  indexRead(r) {
    const m = r.parentPath;
    if (!m || !m.isMemberExpression() || m.node.object !== r.node || !m.node.computed) return false;
    const k = m.node.property;
    if (k.type !== 'NumericLiteral' || !Number.isInteger(k.value) || k.value < 0) return false;
    const g = m.parentPath, gn = g.node;
    if (g.isAssignmentExpression() && gn.left === m.node) return false;
    if (g.isUpdateExpression() || (g.isUnaryExpression() && gn.operator === 'delete')) return false;
    if ((g.isCallExpression() || g.isNewExpression() || g.isOptionalCallExpression()) && gn.callee === m.node) return false;
    if (g.isTaggedTemplateExpression() || g.isArrayPattern() || g.isRestElement() || (g.isAssignmentPattern() && gn.left === m.node)) return false;
    if (g.isObjectProperty() && g.parentPath.isObjectPattern()) return false;
    if ((g.isForInStatement() || g.isForOfStatement()) && gn.left === m.node) return false;
    return true;
  }
  // the functions that return a small array (an own `return [x, y]`, or the value of a call to another such function
  // bound to a name), found by a fixpoint as the numbers are
  inferTupleFns(prog) {
    const fns = [];
    prog.traverse({ Function(f) { if (f.node.async || f.node.generator || f.isObjectMethod() || f.isClassMethod() || f.isClassPrivateMethod()) return; fns.push(f); } });
    const own = new Map();
    for (const f of fns) {
      const rets = [];
      if (f.isArrowFunctionExpression() && f.node.body.type !== 'BlockStatement') rets.push(f.get('body'));
      else f.get('body').traverse({ Function(q) { q.skip(); }, ReturnStatement(r) { if (r.node.argument) rets.push(r.get('argument')); } });
      own.set(f.node, rets);
    }
    const marked = new Set();
    // a name some marked function is bound to (`const glob = (x, y) => ...`, `function f()`, `a ? f : g`)
    const bound = (b, seen) => {
      if (!b || b.constantViolations.length || seen.has(b)) return false;
      seen.add(b);
      if (b.kind === 'hoisted') return marked.has(b.path.node);
      if (!b.path.isVariableDeclarator() || !b.path.node.init || b.path.node.id.type !== 'Identifier') return false;
      const val = (p) => {
        if (p.isFunction()) return marked.has(p.node);
        if (p.isConditionalExpression()) return val(p.get('consequent')) || val(p.get('alternate'));
        if (p.isParenthesizedExpression()) return val(p.get('expression'));
        if (p.isIdentifier()) return bound(p.scope.getBinding(p.node.name), seen);
        return false;
      };
      return val(b.path.get('init'));
    };
    const ish = (p) => {
      const n = p.node;
      if (this.plainArr(n)) return true;
      if (n.type === 'ParenthesizedExpression') return ish(p.get('expression'));
      if (n.type === 'ConditionalExpression') return ish(p.get('consequent')) || ish(p.get('alternate'));
      if (n.type === 'SequenceExpression') { const e = p.get('expressions'); return ish(e[e.length - 1]); }
      return this.tupCall(p) && bound(p.scope.getBinding(n.callee.name), new Set());
    };
    for (let changed = true; changed;) {
      changed = false;
      for (const f of fns) if (!marked.has(f.node) && own.get(f.node).some(ish)) { marked.add(f.node); changed = true; }
    }
    return marked;
  }
  // const / let bindings given a Tup source and only ever read as `q[k]`: a Tup local
  inferTupleLocals(prog) {
    const out = new Set();
    prog.traverse({
      VariableDeclarator: (d) => {
        const decl = d.parentPath;
        if (decl.node.kind === 'var' || !d.get('id').isIdentifier() || !d.node.init || !this.tupSource(d.get('init'))) return;
        if (!decl.parentPath.isBlockStatement() && !decl.parentPath.isProgram() && !decl.parentPath.isSwitchCase()) return;   // (not a for head)
        const b = d.scope.getBinding(d.node.id.name);
        if (!b || b.scope.path.isProgram() || b.path !== d || b.constantViolations.length || !b.referencePaths.length) return;
        if (b.referencePaths.every((r) => this.indexRead(r))) out.add(b);
      },
    });
    return out;
  }

  // ------------------------------------------------------------------ numbers in doubles
  // `let` / `const` bindings that only ever hold numbers (every value they get is an arithmetic result, a numeric
  // literal, a Math call or another such binding) are C# doubles: no conversions, no V in between. Found by a
  // fixpoint: assume all candidates, drop the ones a value can't be shown numeric for, until nothing changes.
  // ---- tiny number helpers (see the top): Map binding -> { params, coerced, path, id }
  inferHelpers(prog) {
    const H = new Map();
    prog.traverse({
      VariableDeclarator: (d) => {
        const decl = d.parentPath, init = d.get('init');
        if (decl.node.kind === 'var' || !d.get('id').isIdentifier() || !init.node || !init.isArrowFunctionExpression()) return;
        if (init.node.async || init.node.generator) return;
        const ps = init.get('params');
        if (ps.length === 0 || ps.length > 4 || !ps.every((q) => q.isIdentifier())) return;
        const b = d.scope.getBinding(d.node.id.name);
        if (!b || b.scope.path.isProgram() || b.path !== d || b.constantViolations.length) return;
        // the body: one number expression, or `p = <number>;` lines then `return <number>;`
        const body = init.get('body');
        if (body.isBlockStatement()) {
          const st = body.get('body');
          if (!st.length || !st[st.length - 1].isReturnStatement() || !st[st.length - 1].node.argument) return;
          for (const x of st.slice(0, -1)) {
            if (!x.isExpressionStatement() || !x.get('expression').isAssignmentExpression({ operator: '=' }) || !x.get('expression.left').isIdentifier()) return;
            const lb = x.scope.getBinding(x.node.expression.left.name);
            if (!lb || lb.kind !== 'param' || lb.scope !== init.scope) return;
          }
        }
        const params = ps.map((q) => init.scope.getBinding(q.node.name));
        if (params.some((q) => !q || q.constantViolations.some((v) => !v.parentPath.isExpressionStatement() || v.parentPath.parentPath.node !== body.node))) return;
        H.set(b, { b, params, coerced: params.map(() => true), path: init, id: 0 });
      },
    });
    // a number expression of the helper's (its parameters as numbers)
    const num = (h, p) => {
      const n = p.node;
      switch (n.type) {
        case 'NumericLiteral': return true;
        case 'ParenthesizedExpression': return num(h, p.get('expression'));
        case 'Identifier': {
          const b = p.scope.getBinding(n.name);
          if (!b) return n.name === 'NaN' || n.name === 'Infinity';
          return h.params.includes(b);
        }
        case 'UnaryExpression': return (n.operator === '-' || n.operator === '+') && num(h, p.get('argument'));
        case 'BinaryExpression': return ['+', '-', '*', '/', '%', '**'].includes(n.operator) && num(h, p.get('left')) && num(h, p.get('right'));
        case 'ConditionalExpression': return test(h, p.get('test')) && num(h, p.get('consequent')) && num(h, p.get('alternate'));
        case 'MemberExpression': return this.isGlobal(p.get('object'), 'Math') && !n.computed && ['PI', 'E', 'SQRT2', 'LN2', 'LN10', 'LOG2E', 'LOG10E', 'SQRT1_2'].includes(n.property.name);
        case 'CallExpression': {
          const c = p.get('callee'), a = p.get('arguments');
          if (a.some((x) => x.isSpreadElement()) || !a.every((x) => num(h, x))) return false;
          if (c.isMemberExpression() && !c.node.computed && this.isGlobal(c.get('object'), 'Math') && MATH[c.node.property.name]) return true;
          if (c.isIdentifier()) { const g = H.get(c.scope.getBinding(c.node.name)); return !!g && a.length === g.params.length; }
          return false;
        }
        default: return false;
      }
    };
    const test = (h, p) => {
      const n = p.node;
      if (n.type === 'ParenthesizedExpression') return test(h, p.get('expression'));
      if (n.type === 'LogicalExpression' && (n.operator === '&&' || n.operator === '||')) return test(h, p.get('left')) && test(h, p.get('right'));
      if (n.type === 'UnaryExpression' && n.operator === '!') return test(h, p.get('argument'));
      return n.type === 'BinaryExpression' && ['<', '>', '<=', '>='].includes(n.operator) && num(h, p.get('left')) && num(h, p.get('right'));
    };
    const ok = (h) => {
      const body = h.path.get('body');
      if (!body.isBlockStatement()) return num(h, body);
      const st = body.get('body');
      return st.slice(0, -1).every((x) => num(h, x.get('expression.right'))) && num(h, st[st.length - 1].get('argument'));
    };
    for (let changed = true; changed;) { changed = false; for (const [b, h] of [...H]) if (!ok(h)) { H.delete(b); changed = true; } }
    // which parameters the helper turns into numbers itself (JS's ToNumber, as Math.*, -, *, /, %, ** and a comparison
    // with a number do): those take any value; the others (in a +, returned as they are) need a number from the caller
    const definitelyNum = (p) => {
      const n = p.node;
      return n.type === 'NumericLiteral' || (n.type === 'UnaryExpression' && n.operator === '-' && definitelyNum(p.get('argument'))) ||
        (n.type === 'BinaryExpression' && ['-', '*', '/', '%', '**'].includes(n.operator)) ||
        (n.type === 'CallExpression' && p.get('callee').isMemberExpression() && this.isGlobal(p.get('callee.object'), 'Math'));
    };
    const coercing = (r) => {
      let q = r;
      while (q.parentPath.isParenthesizedExpression()) q = q.parentPath;
      const par = q.parentPath, pn = par.node;
      if (par.isUnaryExpression() && (pn.operator === '-' || pn.operator === '+')) return true;
      if (par.isBinaryExpression()) {
        if (['-', '*', '/', '%', '**'].includes(pn.operator)) return true;
        if (['<', '>', '<=', '>='].includes(pn.operator)) return definitelyNum(pn.left === q.node ? par.get('right') : par.get('left'));
        return false;
      }
      if (par.isCallExpression() && pn.callee !== q.node) {
        const c = par.get('callee'), k = pn.arguments.indexOf(q.node);
        if (c.isMemberExpression() && !c.node.computed && this.isGlobal(c.get('object'), 'Math')) return true;
        if (c.isIdentifier()) { const g = H.get(c.scope.getBinding(c.node.name)); return !!g && g.coerced[k]; }
      }
      return false;
    };
    for (let changed = true; changed;) {
      changed = false;
      for (const h of H.values()) h.params.forEach((pb, i) => {
        if (!h.coerced[i]) return;
        const body = h.path.get('body');
        // (in a body of lines: once the parameter is set to a number, its later reads are numbers)
        let setAt = Infinity;
        if (body.isBlockStatement()) body.get('body').forEach((x, j) => { if (j < setAt && x.isExpressionStatement() && x.get('expression').isAssignmentExpression() && x.node.expression.left.name === pb.identifier.name) setAt = j; });
        const after = (r) => { if (setAt === Infinity) return false; const st = body.get('body'); for (let j = setAt + 1; j < st.length; j++) if (r.isDescendant(st[j])) return true; return false; };
        if (pb.referencePaths.some((r) => !after(r) && !coercing(r))) { h.coerced[i] = false; changed = true; }
      });
    }
    return H;
  }
  // KNOWN: this script's exported helpers (the binding of the shallowest number helper of that name) and the names it
  // takes out of objects (`const { clamp } = H`: a const, never assigned) that a KNOWN script exports
  inferKnown(prog) {
    this.exports = new Map(); this.imports = new Map();
    if (process.env.JSC_NOKNOWN) return;
    KNOWN.forEach(([file, name, arity], i) => {
      if (file !== this.name) return;
      let best = null;
      for (const h of this.helpers.values()) {
        if (h.b.identifier.name !== name || h.params.length !== arity) continue;
        let depth = 0; for (let s = h.b.scope; s; s = s.parent) depth++;
        if (!best || depth < best.depth) best = { h, depth };
      }
      if (best) this.exports.set(best.h.b, { id: i + 1, name, h: best.h });
    });
    const from = KNOWN_USERS[this.name];
    if (!from) return;
    const byName = new Map(KNOWN.map(([file, name, arity], i) => [name, { file, name, arity, id: i + 1 }]).filter(([, k]) => k.file === from));
    prog.traverse({
      VariableDeclarator: (d) => {
        if (d.parentPath.node.kind !== 'const' || !d.get('id').isObjectPattern()) return;
        for (const pr of d.get('id.properties')) {
          if (!pr.isObjectProperty() || pr.node.computed || !pr.get('key').isIdentifier() || !pr.get('value').isIdentifier()) continue;
          const k = byName.get(pr.node.key.name);
          const b = k && d.scope.getBinding(pr.node.value.name);
          if (b && !b.constantViolations.length) this.imports.set(b, k);
        }
      },
    });
  }
  // the exported helpers' public number methods (K_<name>)
  knownDefs() {
    const out = [];
    for (const [, e] of this.exports) {
      const m = this.helperMethod(e.h), ps = e.h.params.map((q, i) => `double p${i}`);
      out.push(`        // ${e.name}, for the scripts it's handed to (jsc.mjs KNOWN)\n        public static double K_${e.name}(${ps.join(', ')}) => ${m}(${ps.map((_, i) => 'p' + i).join(', ')});`);
    }
    return out.join('\n');
  }

  // the call's arguments suit the helper: a number for each parameter it doesn't turn into one itself
  helperArgsOk(h, args, isNum) { return args.length === h.params.length && !args.some((a) => a.isSpreadElement()) && args.every((a, i) => h.coerced[i] || isNum(a)); }
  // the helper's static method (made the first time a call uses it): its parameters doubles, its body the same numbers
  helperMethod(h) {
    if (h.id) return `H${h.id}`;
    h.id = ++this.uid;
    const name = `H${h.id}`;
    const saved = this.typed; this.typed = new Set([...saved, ...h.params]);
    this.fnStack.push({ self: 'V.Undef', top: false, strict: true, arrow: true, argc: '_hc', rest: '_hr', slots: [], argsName: null });
    const body = h.path.get('body'), lines = [];
    if (body.isBlockStatement()) {
      const st = body.get('body');
      for (const x of st.slice(0, -1)) lines.push(`${this.nameOf(h.params.find((q) => q.identifier.name === x.node.expression.left.name))} = ${this.n(x.get('expression.right'))};`);
      lines.push(`return ${this.n(st[st.length - 1].get('argument'))};`);
    } else lines.push(`return ${this.n(body)};`);
    this.fnStack.pop();
    this.typed = saved;
    this.helperDefs.push(`        // ${h.b.identifier.name} (${this.name}:${h.path.node.loc ? h.path.node.loc.start.line : '?'}), called directly
        static double ${name}(${h.params.map((q) => 'double ' + this.nameOf(q)).join(', ')}) { ${lines.join(' ')} }`);
    return name;
  }

  inferNumbers(prog) {
    const cand = new Set();
    prog.traverse({
      VariableDeclarator: (d) => {
        const decl = d.parentPath;
        if (decl.node.kind === 'var' || !d.get('id').isIdentifier() || !d.node.init) return;
        if (decl.parentPath.isForInStatement() || decl.parentPath.isForOfStatement()) return;
        const b = d.scope.getBinding(d.node.id.name);
        if (!b || b.scope.path.isProgram() || b.path !== d) return;
        if (b.constantViolations.some((v) => !(v.isUpdateExpression() || (v.isAssignmentExpression() && v.get('left').isIdentifier())))) return;
        // a for-loop `let` a closure keeps (a fresh copy each turn: forStmt) stays a V
        if (decl.parentPath.isForStatement() && decl.parentPath.node.init === decl.node) {
          const fnp = decl.parentPath.getFunctionParent();
          if (b.referencePaths.concat(b.constantViolations).some((r) => r.getFunctionParent() !== fnp)) return;
        }
        cand.add(b);
      },
    });
    const isNum = (p) => {
      const n = p.node;
      switch (n.type) {
        case 'NumericLiteral': return true;
        case 'ParenthesizedExpression': return isNum(p.get('expression'));
        case 'UnaryExpression': return n.operator === '-' || n.operator === '+' || n.operator === '~';
        case 'UpdateExpression': return true;
        case 'BinaryExpression':
          if (n.operator === '+') return isNum(p.get('left')) && isNum(p.get('right'));
          return ['-', '*', '/', '%', '**', '|', '&', '^', '<<', '>>', '>>>'].includes(n.operator);
        case 'ConditionalExpression': return isNum(p.get('consequent')) && isNum(p.get('alternate'));
        case 'SequenceExpression': { const e = p.get('expressions'); return isNum(e[e.length - 1]); }
        case 'AssignmentExpression':
          if (n.operator === '=') return isNum(p.get('right'));
          if (n.operator === '+=') return isNum(p.get('left')) && isNum(p.get('right'));
          return !['&&=', '||=', '??='].includes(n.operator);
        case 'Identifier': {
          if (n.name === 'NaN' || n.name === 'Infinity') return !p.scope.getBinding(n.name);
          const b = p.scope.getBinding(n.name);
          return !!b && cand.has(b);
        }
        case 'CallExpression': {
          const c = p.get('callee');
          if (c.isMemberExpression() && !c.node.computed && this.isGlobal(c.get('object'), 'Math') && MATH[c.node.property.name] && !p.node.arguments.some((a) => a.type === 'SpreadElement')) return true;
          if (c.isIdentifier() && !c.scope.getBinding(c.node.name) && ['parseFloat', 'parseInt', 'Number'].includes(c.node.name)) return true;
          // a number helper (inferHelpers): a number when each parameter it doesn't coerce gets a number
          if (c.isIdentifier()) { const h = this.helpers.get(c.scope.getBinding(c.node.name)); if (h && this.helperArgsOk(h, p.get('arguments'), isNum)) return true; }
          return false;
        }
        case 'MemberExpression': return this.isGlobal(p.get('object'), 'Math') && !n.computed && ['PI', 'E', 'SQRT2', 'LN2', 'LN10', 'LOG2E', 'LOG10E', 'SQRT1_2'].includes(n.property.name);
        default: return false;
      }
    };
    for (let changed = true; changed;) {
      changed = false;
      for (const b of [...cand]) {
        const ok = isNum(b.path.get('init')) && b.constantViolations.every((v) => v.isUpdateExpression() || (v.node.operator === '+=' ? isNum(v.get('right')) : v.node.operator === '=' ? isNum(v.get('right')) : true));
        if (!ok) { cand.delete(b); changed = true; }
      }
    }
    return cand;
  }
  namedRef(b) { return this.nameOf(b) + '.v'; }

  // ------------------------------------------------------------------ statements
  block(stmts, scopeOwner) {
    const out = [];
    if (scopeOwner) out.push(...this.declsOf(scopeOwner.scope));
    out.push(...this.hoistedFns(stmts));
    for (const s of stmts) if (!s.isFunctionDeclaration()) out.push(this.stmt(s));
    return out.join('\n');
  }
  // (JSC_LINES=1, a desktop measuring build: the bytes each statement made, its calls' own statements' not counted, Gen.Ln)
  ln(p, code) {
    if (!LINES) return code;
    const l = p.node.loc ? p.node.loc.start : { line: 0, column: 0 };
    LSITES.push(`${this.name}:${l.line}:${l.column}`);
    return `${code}${/[;}]\s*$/.test(code) ? '' : ';'}\nLn.L(${LSITES.length - 1});`;
  }
  stmt(p) {
    const n = p.node;
    switch (n.type) {
      case 'ExpressionStatement': return this.ln(p, this.exprStmt(p.get('expression')));
      case 'VariableDeclaration': return this.ln(p, this.varDecl(p));
      case 'FunctionDeclaration': return '';
      case 'ReturnStatement': {
        const fr = this.fnStack[this.fnStack.length - 1];
        if (fr.top) throw this.err(p, 'return at the top level');
        if (fr.tuple) return n.argument ? `return ${this.tup(p.get('argument'))};` : 'return default;';
        return n.argument ? `return ${this.v(p.get('argument'))};` : 'return default;';
      }
      case 'IfStatement': {
        let s = `if (${this.b(p.get('test'))}) {\n${this.stmtIn(p.get('consequent'))}\n}`;
        if (n.alternate) s += ` else {\n${this.stmtIn(p.get('alternate'))}\n}`;
        return s;
      }
      case 'BlockStatement': return `{\n${this.block(p.get('body'), p.scope.path === p ? p : null)}\n}`;
      case 'EmptyStatement': return ';';
      case 'ForStatement': return this.forStmt(p);
      case 'WhileStatement': {
        this.loops.push({ kind: 'while' });
        const s = `while (${this.b(p.get('test'))}) {\n${this.stmtIn(p.get('body'))}\n}`;
        this.loops.pop();
        return s;
      }
      case 'DoWhileStatement': {
        this.loops.push({ kind: 'do' });
        const s = `do {\n${this.stmtIn(p.get('body'))}\n} while (${this.b(p.get('test'))});`;
        this.loops.pop();
        return s;
      }
      case 'ForInStatement': case 'ForOfStatement': return this.forInOf(p);
      case 'BreakStatement': if (n.label) throw this.err(p, 'labels'); return 'break;';
      case 'ContinueStatement': {
        if (n.label) throw this.err(p, 'labels');
        const l = this.loops[this.loops.length - 1];
        if (l && l.cont) { l.used = true; return `goto ${l.cont};`; }
        return 'continue;';
      }
      case 'ThrowStatement': return `throw Throw(${this.v(p.get('argument'))});`;
      case 'TryStatement': {
        let s = `try {\n${this.stmtIn(p.get('block'))}\n}`;
        if (n.handler) {
          const h = p.get('handler'), ex = this.tmp('ex');
          let pre = '';
          if (n.handler.param) {
            const decls = this.declsOf(h.scope);
            pre = decls.join('\n') + '\n' + this.assignPattern(h.get('param'), `Caught(${ex})`, h) + '\n';
          }
          s += ` catch (System.Exception ${ex}) {\n${pre}${this.stmtIn(h.get('body'))}\n}`;
        }
        if (n.finalizer) s += ` finally {\n${this.stmtIn(p.get('finalizer'))}\n}`;
        return s;
      }
      case 'SwitchStatement': return this.switchStmt(p);
      case 'ClassDeclaration': {
        const b = p.scope.getBinding(n.id.name);
        const cls = this.classExpr(p);
        if (!b || b.scope.path.isProgram()) return `GSet(${csStr(n.id.name)}, ${cls});`;
        return `${this.nameOf(b)} = ${cls};`;
      }
      default: throw this.err(p, 'statement ' + n.type);
    }
  }
  // a statement as a loop's or an if's body (a block: its own braces are ours)
  stmtIn(p) {
    if (p.isBlockStatement()) return this.block(p.get('body'), p.scope.path === p ? p : null);
    return this.stmt(p);
  }
  exprStmt(p) {
    const n = p.node;
    if (n.type === 'SequenceExpression') return p.get('expressions').map((e) => this.exprStmt(e)).join('\n');
    if (n.type === 'LogicalExpression' && (n.operator === '&&' || n.operator === '||')) {
      const t = this.b(p.get('left'));
      return `if (${n.operator === '&&' ? t : '!(' + t + ')'}) {\n${this.exprStmt(p.get('right'))}\n}`;
    }
    if (n.type === 'ConditionalExpression') return `if (${this.b(p.get('test'))}) {\n${this.exprStmt(p.get('consequent'))}\n} else {\n${this.exprStmt(p.get('alternate'))}\n}`;
    if (n.type === 'UnaryExpression' && n.operator === 'void') return this.exprStmt(p.get('argument'));
    if (n.type === 'AssignmentExpression' && n.operator === '=' && n.left.type !== 'Identifier' && n.left.type !== 'MemberExpression') {
      // a destructuring assignment
      if (this.tupPattern(p.get('left'), ['Identifier', 'MemberExpression']) && this.tupSource(p.get('right'))) return this.tupDestructure(p.get('left'), p.get('right'), p);
      const t = this.tmp();
      return `{ V ${t} = ${this.v(p.get('right'))};\n${this.assignPattern(p.get('left'), t, p)} }`;
    }
    const e = this.expr(p);
    if (e.stmtCode) return e.stmtCode + ';';
    if (e.stmt) return e.code + ';';
    return `_ = ${e.code};`;
  }
  varDecl(p) {
    const out = [];
    for (const d of p.get('declarations')) {
      const id = d.get('id');
      if (!d.node.init) {
        // `var x;` keeps its value; `let x;` is undefined (each pass through a loop body too)
        if (p.node.kind !== 'var' && id.isIdentifier()) { const r = this.ref(d, id.node.name); out.push(r ? `${r.code} = V.Undef;` : `GSet(${csStr(id.node.name)}, V.Undef);`); }
        continue;
      }
      if (id.isIdentifier()) {
        const r = this.ref(d, id.node.name);
        // a function done natively (NATIVE: Creatures/Js/Natives.cs gives what its JS gives)
        const nat = p.node.kind === 'const' && d.get('init').isFunction() && ((!process.env.JSC_NONATIVE && NATIVE[this.name]) || {})[id.node.name];
        if (nat) { const fnv = `Fn(${nat}, ${d.node.init.params.length}, ${csStr(id.node.name)}, ${d.get('init').isArrowFunctionExpression() ? 'true' : 'false'})`; out.push(r ? `${r.code} = ${fnv};` : `GSet(${csStr(id.node.name)}, ${fnv});`); continue; }
        // a function wrapped natively (WRAP: the compiled function handed to Natives, which answers some calls itself)
        const wrap = p.node.kind === 'const' && d.get('init').isFunction() && ((!process.env.JSC_NONATIVE && WRAP[this.name]) || {})[id.node.name];
        if (wrap && !(r && (r.num || r.sb || r.tup))) { const fnv = `${wrap}(${this.v(d.get('init'))})`; out.push(r ? `${r.code} = ${fnv};` : `GSet(${csStr(id.node.name)}, ${fnv});`); continue; }
        let val = r && r.num ? this.n(d.get('init')) : r && r.sb ? `${this.sbufLocal.has(r.b) ? 'JsStrBuf.Local' : 'new JsStrBuf'}(${this.s(d.get('init'))})` : r && r.tup ? this.tup(d.get('init')) : this.v(d.get('init'));
        // (an exported helper: its function tagged, KNOWN)
        const ex = p.node.kind === 'const' && this.exports.get(d.scope.getBinding(id.node.name));
        if (ex && !(r && (r.num || r.sb || r.tup))) val = `KnownFn(${val}, ${ex.id})`;
        out.push(r ? `${r.code} = ${val};` : `GSet(${csStr(id.node.name)}, ${val});`);
      } else if (this.tupPattern(id, ['Identifier']) && this.tupSource(d.get('init'))) {
        out.push(this.tupDestructure(id, d.get('init'), d));
      } else {
        const t = this.tmp();
        out.push(`{ V ${t} = ${this.v(d.get('init'))};\n${this.assignPattern(id, t, d)} }`);
      }
    }
    return out.join('\n');
  }
  // `[a, , b]` of plain targets (no defaults, rest or nested patterns): taken apart from a Tup
  tupPattern(p, kinds) { return this.tupOn && p.isArrayPattern() && p.node.elements.length >= 1 && p.node.elements.every((e) => !e || kinds.includes(e.type)); }
  tupDestructure(pat, src, ctx) {
    const t = this.tmp(), out = [`{ Tup ${t} = ${this.tup(src)}.Listed();`];
    pat.get('elements').forEach((e, i) => { if (e.node) out.push(this.assignPattern(e, `${t}.Get(${i})`, ctx)); });
    out.push('}');
    return out.join('\n');
  }
  // assigns `src` (a C# V expression, evaluated once: a variable) to a target: an identifier, a member, a pattern
  assignPattern(p, src, ctx) {
    const n = p.node;
    if (n.type === 'Identifier') {
      const r = this.ref(p, n.name);
      return r ? `${r.code} = ${r.num ? `ToNum(${src})` : src};` : `GSet(${csStr(n.name)}, ${src});`;
    }
    if (n.type === 'MemberExpression') return this.setMember(p, src) + ';';
    if (n.type === 'AssignmentPattern') {
      const t = this.tmp();
      return `{ V ${t} = ${src}; if (${t}.IsUndef) ${t} = ${this.v(p.get('right'))};\n${this.assignPattern(p.get('left'), t, ctx)} }`;
    }
    if (n.type === 'ArrayPattern') {
      const t = this.tmp(), out = [`{ V ${t} = ListOf(${src});`];
      p.get('elements').forEach((e, i) => {
        if (!e.node) return;
        if (e.isRestElement()) out.push(this.assignPattern(e.get('argument'), `RestFrom(${t}, ${i})`, ctx));
        else { const ti = this.tmp(); out.push(`{ V ${ti} = GetIdx(${t}, ${i}D);\n${this.assignPattern(e, ti, ctx)} }`); }
      });
      out.push('}');
      return out.join('\n');
    }
    if (n.type === 'ObjectPattern') {
      const out = [`if (${src}.IsNullish) throw TypeErr("Cannot destructure " + ToStr(${src}));`], keys = [];
      for (const pr of p.get('properties')) {
        if (pr.isRestElement()) { out.push(this.assignPattern(pr.get('argument'), `ObjRest(${src}, new string[] { ${keys.map(csStr).join(', ')} })`, ctx)); continue; }
        let key;
        if (pr.node.computed) key = `GetK(${src}, ${this.v(pr.get('key'))})`;
        else { const k = pr.node.key.type === 'Identifier' ? pr.node.key.name : String(pr.node.key.value); keys.push(k); key = `Get(${src}, ${csStr(k)})`; }
        const ti = this.tmp();
        out.push(`{ V ${ti} = ${key};\n${this.assignPattern(pr.get('value'), ti, ctx)} }`);
      }
      return out.join('\n');
    }
    throw this.err(p, 'pattern ' + n.type);
  }

  forStmt(p) {
    const n = p.node, out = ['{'];
    if (p.scope.path === p) out.push(...this.declsOf(p.scope));
    if (n.init) out.push(n.init.type === 'VariableDeclaration' ? this.varDecl(p.get('init')) : this.exprStmt(p.get('init')));
    // `let` bindings a closure in the loop keeps: a fresh one per turn (the JS semantics), carried over to the next
    const perIter = [];
    if (n.init && n.init.type === 'VariableDeclaration' && n.init.kind !== 'var') {
      for (const [name, b] of Object.entries(p.scope.bindings)) {
        const fnp = p.getFunctionParent();
        if (b.referencePaths.concat(b.constantViolations).some((r) => r.getFunctionParent() !== fnp)) perIter.push(b);
      }
    }
    const loop = { kind: 'for', cont: this.tmp('cont'), used: false };
    this.loops.push(loop);
    let saved = [];
    if (perIter.length) {
      // inside the loop the binding is the turn's own copy
      saved = perIter.map((b) => [b, this.names.get(b)]);
    }
    const inner = [];
    const copies = perIter.map((b) => { const outer = this.nameOf(b), own = outer + '_it'; return { b, outer, own }; });
    for (const c of copies) { inner.push(`V ${c.own} = ${c.outer};`); this.names.set(c.b, c.own); }
    if (n.test) inner.push(`if (!(${this.b(p.get('test'))})) break;`);
    inner.push(this.stmtIn(p.get('body')));
    this.loops.pop();
    if (loop.used) inner.push(`${loop.cont}: ;`);
    for (const c of copies) { this.names.set(c.b, c.outer); inner.push(`${c.outer} = ${c.own};`); }
    if (n.update) inner.push(this.exprStmt(p.get('update')));
    out.push(`while (true) {\n${inner.join('\n')}\n}`);
    out.push('}');
    return out.join('\n');
  }
  forInOf(p) {
    const n = p.node, it = this.tmp('k'), out = ['{'];
    const left = p.get('left');
    const decl = left.isVariableDeclaration() ? left : null;
    const target = decl ? decl.get('declarations')[0].get('id') : left;
    // bindings of a `let` / `const` head: declared in the body (a fresh one each turn)
    const own = decl && decl.node.kind !== 'var' && p.scope.path === p ? Object.values(p.scope.bindings) : [];
    const src = n.type === 'ForInStatement' ? `ForInKeys(${this.v(p.get('right'))})` : `new JsIter(${this.v(p.get('right'))})`;
    this.loops.push({ kind: 'foreach' });
    const body = [...own.map((b) => `V ${this.nameOf(b)} = default;`), this.assignPattern(target, it, p), this.stmtIn(p.get('body'))];
    this.loops.pop();
    out.push(`foreach (V ${it} in ${src}) {\n${body.join('\n')}\n}`);
    out.push('}');
    return out.join('\n');
  }
  switchStmt(p) {
    const n = p.node, d = this.tmp('sw'), c = this.tmp('c'), out = ['{'];
    if (p.scope.path === p) out.push(...this.declsOf(p.scope));
    out.push(`V ${d} = ${this.v(p.get('discriminant'))}; int ${c} = -1;`);
    const cases = p.get('cases');
    let def = -1;
    const tests = [];
    cases.forEach((cs, i) => { if (!cs.node.test) def = i; else tests.push(`${tests.length ? 'else ' : ''}if (SEq(${d}, ${this.v(cs.get('test'))})) ${c} = ${i};`); });
    out.push(...tests);
    if (def >= 0) out.push(`if (${c} < 0) ${c} = ${def};`);
    const secs = cases.map((cs, i) => `case ${i}: {\n${this.hoistedFns(cs.get('consequent')).join('\n')}\n${cs.get('consequent').filter((s) => !s.isFunctionDeclaration()).map((s) => this.stmt(s)).join('\n')}\n}\n${i + 1 < cases.length ? `goto case ${i + 1};` : 'break;'}`);
    out.push(`switch (${c}) {\n${secs.join('\n')}\n}`);
    out.push('}');
    return out.join('\n');
  }

  // ------------------------------------------------------------------ functions
  func(p, name) {
    const n = p.node, arrow = n.type === 'ArrowFunctionExpression';
    const parent = this.fnStack[this.fnStack.length - 1];
    const strict = this.strict || parent.strict || (n.body.directives || []).some((d) => d.value.value === 'use strict');
    const self = arrow ? (parent.top ? 'GlobalV' : parent.self) : this.tmp('self');
    const argc = this.tmp('argc'), rest = this.tmp('rest');
    const tuple = this.tupFns.has(n);
    const fr = { self, argc, rest, arrow, strict, top: false, argsName: null, slots: [], tuple };
    const slots = [0, 1, 2, 3].map(() => this.tmp('a'));
    fr.slots = slots;
    this.fnStack.push(fr);
    const savedLoops = this.loops; this.loops = [];
    const pro = [];
    if (!arrow && !strict) pro.push(`if (${self}.IsNullish) ${self} = GlobalV;`);
    // parameters: the four slots, then the rest array
    const params = p.get('params');
    const simpleNames = [];
    params.forEach((pp, i) => { if (pp.isIdentifier() && i < 4) simpleNames[i] = this.nameOf(p.scope.getBinding(pp.node.name)); });
    const slotNames = slots.map((s, i) => simpleNames[i] || s);
    params.forEach((pp, i) => {
      const src = i < 4 ? slots[i] : `(${argc} > ${i} ? ${rest}[${i - 4}] : V.Undef)`;
      if (pp.isIdentifier() && i < 4) return;
      if (pp.isRestElement()) { pro.push(this.assignPattern(pp.get('argument'), `RestArgs(${i}, ${argc}, ${slotNames.join(', ')}, ${rest})`, p)); return; }
      pro.push(this.assignPattern(pp, src, p));
    });
    // `arguments`
    let usesArgs = false;
    if (!arrow) p.traverse({ Function(q) { if (!q.isArrowFunctionExpression()) q.skip(); }, Identifier(q) { if (q.node.name === 'arguments' && !q.scope.getBinding('arguments') && q.isReferencedIdentifier()) usesArgs = true; } });
    if (usesArgs) { fr.argsName = this.tmp('arguments'); pro.push(`V ${fr.argsName} = Arguments(${argc}, ${slotNames.join(', ')}, ${rest});`); }
    // parameter bindings that aren't a slot of their own (patterns, defaults, past the fourth): locals
    const lam = new Set(simpleNames.filter(Boolean));
    const pdecl = Object.values(p.scope.bindings).filter((b) => b.kind === 'param' && !lam.has(this.nameOf(b))).map((b) => `V ${this.nameOf(b)} = default;`);
    pro.unshift(...pdecl);
    // (an arrow's `this` is its parent's: its own this-parameter gets a name of its own, never read, so it doesn't
    // shadow the parent's, or the global object's at the top level)
    const sig = [arrow ? this.tmp('arrowThis') : self, argc, ...slots.map((s, i) => simpleNames[i] || s), rest];
    let body;
    if (n.body.type === 'BlockStatement') {
      const bp = p.get('body');
      const strs = bp.get('body');
      body = [...this.declsOf(p.scope), ...pro, this.block(strs, null), 'return default;'].join('\n');
    } else {
      body = [...this.declsOf(p.scope), ...pro, `return ${tuple ? this.tup(p.get('body')) : this.v(p.get('body'))};`].join('\n');
    }
    // (JSC_PROF=1, a measuring build: each function's calls and time, Gen.Prof, its places in prof-sites.json)
    if (PROF) {
      const l = n.loc ? n.loc.start : { line: 0, column: 0 }, id = PSITES.length;
      PSITES.push(`${this.name}:${l.line}:${l.column} ${name || (n.id && n.id.name) || '(anon)'}`);
      body = `int _pf${id} = Prof.Enter(${id});
try {
${body}
} finally { Prof.Exit(_pf${id}); }`;
    }
    if (fr.ic) body = `IC[] ${fr.ic} = _ic;\n${body}`;
    if (fr.mc) body = `MC[] ${fr.mc} = _mc;\n${body}`;
    this.loops = savedLoops;
    this.fnStack.pop();
    const lamc = `(V ${sig[0]}, int ${sig[1]}, V ${sig[2]}, V ${sig[3]}, V ${sig[4]}, V ${sig[5]}, V[] ${sig[6]}) => {\n${body}\n}`;
    const nm = name || (n.id && n.id.name) || '';
    const mk = `${tuple ? 'FnTup' : 'Fn'}(${lamc}, ${n.params.length}, ${csStr(nm)}, ${arrow ? 'true' : 'false'})`;
    // a named function expression that names itself inside: a holder the body reads
    if (n.type === 'FunctionExpression' && n.id) {
      const b = p.scope.getBinding(n.id.name);
      if (b && b.kind === 'local' && b.path === p && b.referencePaths.length) {
        return `Named(${this.nameOf(b)} => ${mk})`;
      }
    }
    return mk;
  }
  paramDecls(pp, fnp) { return ''; }   // (parameter bindings are declared with the function's scope)
  classExpr(p) {
    const n = p.node;
    let ctor = null;
    const methods = [];
    for (const m of p.get('body').get('body')) {
      if (!m.isClassMethod()) throw this.err(m, 'class member ' + m.node.type);
      if (m.node.kind === 'constructor') ctor = m;
      else methods.push(m);
    }
    if (n.superClass) throw this.err(p, 'extends');
    const c = ctor ? this.func(ctor, n.id ? n.id.name : '') : `Fn((V s, int c, V a, V b, V d, V e, V[] r) => default, 0, ${csStr(n.id ? n.id.name : '')}, false)`;
    const ms = methods.map((m) => {
      const key = m.node.computed ? this.v(m.get('key')) : csStr(m.node.key.name);
      if (m.node.static) return `.Static(${key}, ${this.func(m, m.node.key.name)})`;
      return m.node.kind === 'get' ? `.ProtoGetter(${key}, ${this.func(m)})` : m.node.kind === 'set' ? `.ProtoSetter(${key}, ${this.func(m)})` : `.Method(${key}, ${this.func(m, m.node.key.name)})`;
    });
    return `ClassOf(${c})${ms.join('')}.V`;
  }

  // ------------------------------------------------------------------ expressions
  // e: { code, t: 'v' | 'n' | 's' | 'b', stmt?: true when the C# can stand as a statement }
  v(p) { return this.toV(this.expr(p)); }
  n(p) { return this.toN(this.expr(p)); }
  s(p) { return this.toS(this.expr(p)); }
  b(p) { return this.toB(this.expr(p)); }
  toV(e) { return e.t === 'v' ? e.code : e.t === 'n' ? `((V)(${e.code}))` : e.t === 's' ? `((V)(${e.code}))` : `(${e.code} ? V.True : V.False)`; }
  toN(e) { if (e.nCode) return e.nCode; return e.t === 'n' ? e.code : e.t === 'v' ? `ToNum(${e.code})` : e.t === 's' ? `ToNum((V)(${e.code}))` : `(${e.code} ? 1D : 0D)`; }
  toS(e) { return e.t === 's' ? e.code : e.t === 'n' ? `NumStr(${e.code})` : e.t === 'v' ? `ToStr(${e.code})` : `(${e.code} ? "true" : "false")`; }
  toB(e) { return e.t === 'b' ? e.code : e.t === 'v' ? `Truthy(${e.code})` : e.t === 'n' ? `NumTruthy(${e.code})` : `((${e.code}).Length != 0)`; }

  expr(p) {
    const n = p.node;
    switch (n.type) {
      case 'NumericLiteral': return { code: csNum(n.value), t: 'n' };
      case 'StringLiteral': return { code: csStr(n.value), t: 's' };
      case 'BooleanLiteral': return { code: n.value ? 'true' : 'false', t: 'b' };
      case 'NullLiteral': return { code: 'V.Null', t: 'v' };
      case 'RegExpLiteral': {
        let i = this.regexes.findIndex((r) => r.src === n.pattern && r.flags === n.flags);
        if (i < 0) { i = this.regexes.length; this.regexes.push({ src: n.pattern, flags: n.flags }); }
        return { code: `NewRegExp(RX${i}, ${csStr(n.pattern)}, ${csStr(n.flags)})`, t: 'v' };
      }
      case 'TemplateLiteral': {
        const parts = [];
        n.quasis.forEach((q, i) => { if (q.value.cooked) parts.push(csStr(q.value.cooked)); if (i < n.expressions.length) parts.push(this.s(p.get('expressions')[i])); });
        return { code: parts.length ? `string.Concat(${parts.length === 1 ? parts[0] + ', ""' : parts.join(', ')})` : '""', t: 's' };
      }
      case 'Identifier': return this.ident(p);
      case 'ThisExpression': { const f = this.fnStack[this.fnStack.length - 1]; return { code: f.top ? 'GlobalV' : f.self, t: 'v' }; }
      case 'ArrayExpression': return this.arrayLit(p);
      case 'ObjectExpression': return this.objectLit(p);
      case 'FunctionExpression': case 'ArrowFunctionExpression': return { code: this.cnt(p, 'closure', this.func(p)), t: 'v' };
      case 'ClassExpression': return { code: this.classExpr(p), t: 'v' };
      case 'MemberExpression': return this.member(p);
      case 'CallExpression': return this.call(p);
      case 'NewExpression': {
        const args = this.args(p.get('arguments'));
        return { code: args.spread ? `NewSpread(${this.v(p.get('callee'))}, ${args.spread})` : `New(${[this.v(p.get('callee')), ...args.list].join(', ')})`, t: 'v', stmt: true };
      }
      case 'SequenceExpression': {
        const es = p.get('expressions').map((e) => this.v(e));
        return { code: es.reduce((a, b) => `Seq(${a}, ${b})`), t: 'v' };
      }
      case 'ConditionalExpression': {
        const a = this.expr(p.get('consequent')), b = this.expr(p.get('alternate'));
        const t = this.b(p.get('test'));
        if (a.t === b.t) return { code: `(${t} ? ${a.code} : ${b.code})`, t: a.t };
        return { code: `(${t} ? ${this.toV(a)} : ${this.toV(b)})`, t: 'v' };
      }
      case 'LogicalExpression': {
        const a = this.expr(p.get('left')), b = this.expr(p.get('right'));
        if (n.operator === '??') { const tt = this.tmp(); return { code: `(${this.toV(a)} is var ${tt} && !${tt}.IsNullish ? ${tt} : ${this.toV(b)})`, t: 'v' }; }
        if (a.t === 'b' && b.t === 'b') return { code: `(${a.code} ${n.operator} ${b.code})`, t: 'b' };
        const tt = this.tmp();
        if (n.operator === '||') return { code: `(${this.toV(a)} is var ${tt} && Truthy(${tt}) ? ${tt} : ${this.toV(b)})`, t: 'v' };
        return { code: `(${this.toV(a)} is var ${tt} && !Truthy(${tt}) ? ${tt} : ${this.toV(b)})`, t: 'v' };
      }
      case 'UnaryExpression': return this.unary(p);
      case 'BinaryExpression': return this.binary(p);
      case 'AssignmentExpression': return this.assign(p);
      case 'UpdateExpression': return this.update(p);
      case 'ParenthesizedExpression': return this.expr(p.get('expression'));
      default: throw this.err(p, 'expression ' + n.type);
    }
  }
  ident(p) {
    const name = p.node.name;
    const r = this.ref(p, name);
    if (r && r.sb) return { code: `${r.code}.Str`, t: 's' };
    if (r && r.tup) throw this.err(p, 'a Tup local read whole');
    if (r) return { code: r.code, t: r.num ? 'n' : 'v' };
    if (name === 'arguments') {
      const f = [...this.fnStack].reverse().find((f) => !f.arrow);
      if (f && f.argsName) return { code: f.argsName, t: 'v' };
    }
    if (name === 'undefined') return { code: 'V.Undef', t: 'v' };
    if (name === 'NaN') return { code: 'double.NaN', t: 'n' };
    if (name === 'Infinity') return { code: 'double.PositiveInfinity', t: 'n' };
    return { code: this.icOn && !this.fnStack[this.fnStack.length - 1].top ? `GV(${csStr(name)}, ${this.ic()})` : `G(${csStr(name)})`, t: 'v' };
  }
  isGlobal(p, name) { return p.isIdentifier({ name }) && !p.scope.getBinding(name); }
  arrayLit(p) {
    const els = p.get('elements');
    if (els.some((e) => e.node && e.isSpreadElement())) return { code: this.spreadArr(els), t: 'v' };
    if (els.some((e) => !e.node)) return { code: `ArrHoles(${els.map((e) => e.node ? this.v(e) : 'Hole').join(', ')})`, t: 'v' };
    return { code: this.cnt(p, 'array' + els.length, els.length ? `Arr(${els.map((e) => this.v(e)).join(', ')})` : 'Arr()'), t: 'v' };
  }
  spreadArr(els) {
    return `new ArrBuilder()${els.map((e) => !e.node ? '.Add(V.Undef)' : e.isSpreadElement() ? `.Spread(${this.v(e.get('argument'))})` : `.Add(${this.v(e)})`).join('')}.V`;
  }
  objectLit(p) {
    // plain fixed names, each once: the values as a list, the names' shape kept at the place (Rt.Lit)
    const ps = p.get('properties');
    if (this.icOn && !process.env.JSC_NOLIT && !COUNT && ps.length >= 1 && ps.length <= 32 && ps.every((q) => q.isObjectProperty() && !q.node.computed && (q.node.key.type === 'Identifier' || q.node.key.type === 'StringLiteral'))) {
      const names = ps.map((q) => (q.node.key.type === 'Identifier' ? q.node.key.name : String(q.node.key.value)));
      if (new Set(names).size === names.length && !names.includes('__proto__')) {
        const vals = ps.map((q, i) => { const vp = q.get('value'); return (vp.isFunctionExpression() || vp.isArrowFunctionExpression()) && !vp.node.id && names[i] ? this.func(vp, names[i]) : this.v(vp); });
        this.lits.push(names);
        const i = this.lits.length - 1;
        return { code: `Lit(ref _sh[${i}], _ln[${i}], ${vals.join(', ')})`, t: 'v' };
      }
    }
    const parts = [];
    for (const pr of p.get('properties')) {
      const n = pr.node;
      if (pr.isSpreadElement()) { parts.push(`.Spread(${this.v(pr.get('argument'))})`); continue; }
      const key = n.computed ? null : n.key.type === 'Identifier' ? n.key.name : String(n.key.value);
      const kc = key != null ? csStr(key) : null;
      if (pr.isObjectMethod()) {
        const fn = this.func(pr, key || '');
        if (n.kind === 'get') parts.push(kc ? `.Getter(${kc}, ${fn})` : `.GetterK(${this.v(pr.get('key'))}, ${fn})`);
        else if (n.kind === 'set') parts.push(kc ? `.Setter(${kc}, ${fn})` : `.SetterK(${this.v(pr.get('key'))}, ${fn})`);
        else parts.push(kc ? `.Put(${kc}, ${fn})` : `.PutK(${this.v(pr.get('key'))}, ${fn})`);
        continue;
      }
      let val;
      const vp = pr.get('value');
      if ((vp.isFunctionExpression() || vp.isArrowFunctionExpression()) && !vp.node.id && key) val = this.func(vp, key);
      else val = this.v(vp);
      parts.push(kc ? `.Put(${kc}, ${val})` : `.PutK(${this.v(pr.get('key'))}, ${val})`);
    }
    return { code: this.cnt(p, 'object', `NewObj(${p.node.properties.length})${parts.join('')}.V`), t: 'v' };
  }
  ic() { const f = this.fnStack[this.fnStack.length - 1]; if (f.top) return `ref _ic[${this.icN++}]`; f.ic = f.ic || this.tmp('ic'); return `ref ${f.ic}[${this.icN++}]`; }
  mc() { const f = this.fnStack[this.fnStack.length - 1]; if (f.top) return `ref _mc[${this.mcN++}]`; f.mc = f.mc || this.tmp('mc'); return `ref ${f.mc}[${this.mcN++}]`; }
  propName(p) {
    // a member's key: a C# string literal when it's fixed, else null
    const n = p.node;
    if (!n.computed) return csStr(n.property.name);
    if (n.property.type === 'StringLiteral') return csStr(n.property.value);
    return null;
  }
  member(p) {
    const n = p.node, obj = p.get('object');
    // Math.PI and friends
    if (this.isGlobal(obj, 'Math') && !n.computed) {
      const c = { PI: 'System.Math.PI', E: 'System.Math.E', SQRT2: '1.4142135623730951D', LN2: '0.6931471805599453D', LN10: '2.302585092994046D', LOG2E: '1.4426950408889634D', LOG10E: '0.4342944819032518D', SQRT1_2: '0.7071067811865476D' }[n.property.name];
      if (c) return { code: c, t: 'n' };
    }
    if (this.tupOn && n.computed && n.property.type === 'NumericLiteral' && Number.isInteger(n.property.value) && n.property.value >= 0) {
      const i = n.property.value;
      if (obj.isIdentifier()) { const r = this.ref(obj, obj.node.name); if (r && r.tup) return { code: `${r.code}.Get(${i})`, t: 'v' }; }
      else if (this.tupSource(obj)) return { code: `${this.tup(obj)}.Get(${i})`, t: 'v' };
    }
    const o = this.expr(obj);
    const k = this.propName(p);
    if (k === '"length"' && o.t === 's') return { code: `((double)(${o.code}).Length)`, t: 'n' };
    if (k === '"length"') return { code: `GetLen(${this.toV(o)})`, t: 'v' };
    if (k) return { code: this.icOn ? `GetC(${this.toV(o)}, ${k}, ${this.ic()})` : `Get(${this.toV(o)}, ${k})`, t: 'v' };
    const kp = p.get('property'), ke = this.expr(kp);
    if (kp.isNumericLiteral() && Number.isInteger(kp.node.value) && kp.node.value >= 0 && kp.node.value < 1e6) return { code: `GetI(${this.toV(o)}, ${kp.node.value})`, t: 'v' };
    if (ke.t === 'n') return { code: `GetIdx(${this.toV(o)}, ${ke.code})`, t: 'v' };
    return { code: `GetK(${this.toV(o)}, ${this.toV(ke)})`, t: 'v' };
  }
  args(list) {
    if (list.some((a) => a.isSpreadElement())) return { spread: this.spreadArr(list) };
    return { list: list.map((a) => this.v(a)) };
  }
  call(p) {
    const n = p.node, callee = p.get('callee');
    const argsP = p.get('arguments');
    // built-ins called directly (when not shadowed)
    if (callee.isMemberExpression() && !callee.node.computed && !argsP.some((a) => a.isSpreadElement())) {
      const ob = callee.get('object'), m = callee.node.property.name;
      if (this.isGlobal(ob, 'Math') && MATH[m]) {
        const r = MATH[m](argsP.map((a) => this.n(a)));
        if (r) return { code: r, t: 'n', stmt: true };
      }
      if (this.isGlobal(ob, 'Object') && ['keys', 'assign', 'entries', 'values', 'create', 'defineProperty', 'getPrototypeOf', 'freeze', 'getOwnPropertyNames', 'setPrototypeOf', 'fromEntries'].includes(m))
        return { code: `Object_${m}(${argsP.map((a) => this.v(a)).join(', ')})`, t: 'v', stmt: true };
      if (this.isGlobal(ob, 'Array') && (m === 'isArray' || m === 'from' || m === 'of')) {
        if (m === 'isArray') return { code: `${this.v(argsP[0])}.IsArr`, t: 'b' };
        return { code: `Array_${m}(${argsP.map((a) => this.v(a)).join(', ')})`, t: 'v', stmt: true };
      }
      if (this.isGlobal(ob, 'String') && m === 'fromCharCode') return { code: `String_fromCharCode(${argsP.map((a) => this.v(a)).join(', ')})`, t: 's', stmt: true };
    }
    if (callee.isIdentifier() && !callee.scope.getBinding(callee.node.name) && !argsP.some((a) => a.isSpreadElement())) {
      const g = callee.node.name, A = argsP.map((a) => this.v(a));
      if (g === 'String' && A.length === 1) return { code: `ToStrS(${A[0]})`, t: 's', stmt: true };
      if (g === 'String' && A.length === 0) return { code: '""', t: 's' };
      if (g === 'Number' && A.length === 1) return { code: `ToNum(${A[0]})`, t: 'n', stmt: true };
      if (g === 'Boolean' && A.length === 1) return { code: `Truthy(${A[0]})`, t: 'b', stmt: true };
      if (g === 'parseFloat' && A.length === 1) return { code: `ParseFloat(${A[0]})`, t: 'n', stmt: true };
      if (g === 'parseInt') return { code: `ParseInt(${A[0]}, ${A[1] || 'V.Undef'})`, t: 'n', stmt: true };
      if (g === 'isFinite' && A.length === 1) return { code: `IsFiniteV(${A[0]})`, t: 'b', stmt: true };
      if (g === 'isNaN' && A.length === 1) return { code: `double.IsNaN(ToNum(${A[0]}))`, t: 'b', stmt: true };
    }
    if (callee.isIdentifier() && this.helpers.size) {
      const h = this.helpers.get(callee.scope.getBinding(callee.node.name));
      if (h && argsP.length === h.params.length && !argsP.some((a) => a.isSpreadElement())) {
        const es = argsP.map((a) => this.expr(a));
        if (es.every((e, i) => h.coerced[i] || e.t === 'n')) return { code: `${this.helperMethod(h)}(${es.map((e) => this.toN(e)).join(', ')})`, t: 'n', stmt: true };
      }
    }
    // a KNOWN helper taken out of an object, number arguments: its number method when the value is the tagged function
    if (callee.isIdentifier() && this.imports.size) {
      const k = this.imports.get(callee.scope.getBinding(callee.node.name));
      if (k && argsP.length === k.arity && !argsP.some((a) => a.isSpreadElement())) {
        const es = argsP.map((a) => this.expr(a));
        // (each argument's code is in both branches: none that declares a pattern variable, which C# allows once)
        if (es.every((e) => e.t === 'n' && !/ is var /.test(e.code))) {
          const f = this.v(callee), ns = es.map((e) => e.code);
          const kc = `S_${k.file.replace(/[^A-Za-z0-9]/g, '_')}.K_${k.name}(${ns.join(', ')})`, cc = `Call(${[f, 'V.Undef', ...ns.map((c) => `((V)(${c}))`)].join(', ')})`;
          return { code: `(IsKnown(${f}, ${k.id}) ? (V)(${kc}) : ${cc})`, nCode: `(IsKnown(${f}, ${k.id}) ? ${kc} : ToNum(${cc}))`, t: 'v', stmt: true };
        }
      }
    }
    const args = this.args(argsP);
    if (callee.isMemberExpression()) {
      const o = this.v(callee.get('object'));
      const k = this.propName(callee);
      if (args.spread) return { code: k ? `InvokeSpread(${o}, ${k}, ${args.spread})` : `InvokeSpreadK(${o}, ${this.v(callee.get('property'))}, ${args.spread})`, t: 'v', stmt: true };
      // (a named method, up to four arguments: with the call's own cache, Rt.MethodOfC)
      const call = k === '"push"' && this.icOn && !process.env.JSC_NOMIC && args.list.length === 1 ? `PushC(${o}, ${this.mc()}, ${args.list[0]})` : k && this.icOn && !process.env.JSC_NOMIC && args.list.length <= 4 ? `InvokeC(${[o, k, this.mc(), ...args.list].join(', ')})`
        : k ? `Invoke(${[o, k, ...args.list].join(', ')})` : `InvokeK(${[o, this.v(callee.get('property')), ...args.list].join(', ')})`;
      return { code: k && COUNT_CALLS.has(JSON.parse(k)) ? this.cnt(p, '.' + JSON.parse(k), call) : call, t: 'v', stmt: true };
    }
    const f = this.v(callee);
    if (args.spread && argsP.length === 1 && argsP[0].isSpreadElement()) return { code: `CallSpread1(${f}, V.Undef, ${this.v(argsP[0].get('argument'))})`, t: 'v', stmt: true };
    if (args.spread) return { code: `CallSpread(${f}, V.Undef, ${args.spread})`, t: 'v', stmt: true };
    const plain = `Call(${[f, 'V.Undef', ...args.list].join(', ')})`;
    return { code: COUNT && callee.isIdentifier() ? this.cnt(p, 'call ' + callee.node.name + ' ' + this.useOf(p), plain) : plain, t: 'v', stmt: true };
  }
  unary(p) {
    const n = p.node, op = n.operator;
    if (op === 'typeof') {
      const a = p.get('argument');
      if (a.isIdentifier() && !this.ref(a, a.node.name) && !['undefined', 'NaN', 'Infinity', 'arguments'].includes(a.node.name)) return { code: `GTypeof(${csStr(a.node.name)})`, t: 's' };
      return { code: `Typeof(${this.v(a)})`, t: 's' };
    }
    if (op === 'delete') {
      const a = p.get('argument');
      if (!a.isMemberExpression()) return { code: 'true', t: 'b' };
      const k = this.propName(a);
      return { code: k ? `Delete(${this.v(a.get('object'))}, ${k})` : `DeleteK(${this.v(a.get('object'))}, ${this.v(a.get('property'))})`, t: 'b', stmt: true };
    }
    if (op === 'void') return { code: `Seq(${this.v(p.get('argument'))}, V.Undef)`, t: 'v' };
    if (op === '!') return { code: `!(${this.b(p.get('argument'))})`, t: 'b' };
    if (op === '-') { const a = p.get('argument'); if (a.isNumericLiteral()) return { code: '(-' + csNum(a.node.value) + ')', t: 'n' }; return { code: `(-${this.n(a)})`, t: 'n' }; }
    if (op === '+') return { code: this.n(p.get('argument')), t: 'n' };
    if (op === '~') return { code: `((double)(~ToInt32(${this.n(p.get('argument'))})))`, t: 'n' };
    throw this.err(p, 'unary ' + op);
  }
  binaryOp(op, a, b) {
    // a, b: { code, t }
    switch (op) {
      case '+': {
        if (a.t === 'n' && b.t === 'n') return { code: `(${a.code} + ${b.code})`, t: 'n' };
        if (a.t === 's' || b.t === 's') {
          // the chain's parts as they are (numbers too): strings only, four or fewer: string.Concat; else written into
          // a lent buffer (JsStrBuf.Begin ... End: one string made, none for the numbers)
          const parts = [];
          const flat = (e) => { if (e.cparts) parts.push(...e.cparts); else parts.push(e); };
          flat(a); flat(b);
          const code = parts.length <= 4 && parts.every((q) => q.t === 's') ? `string.Concat(${parts.map((q) => q.code).join(', ')})` : `JsStrBuf.Begin()${this.appendParts({ cparts: parts })}.End()`;
          return { code, t: 's', cparts: parts };
        }
        return { code: `Add(${this.toV(a)}, ${this.toV(b)})`, t: 'v' };
      }
      case '-': case '*': case '/': return { code: `(${this.toN(a)} ${op} ${this.toN(b)})`, t: 'n' };
      case '%': return { code: `(${this.toN(a)} % ${this.toN(b)})`, t: 'n' };
      case '**': return { code: `Pow(${this.toN(a)}, ${this.toN(b)})`, t: 'n' };
      case '|': case '&': case '^': return { code: `((double)(ToInt32(${this.toN(a)}) ${op} ToInt32(${this.toN(b)})))`, t: 'n' };
      case '<<': return { code: `((double)(ToInt32(${this.toN(a)}) << (int)(ToUint32(${this.toN(b)}) & 31)))`, t: 'n' };
      case '>>': return { code: `((double)(ToInt32(${this.toN(a)}) >> (int)(ToUint32(${this.toN(b)}) & 31)))`, t: 'n' };
      case '>>>': return { code: `((double)(ToUint32(${this.toN(a)}) >> (int)(ToUint32(${this.toN(b)}) & 31)))`, t: 'n' };
      case '===': case '!==': {
        const neg = op === '!==' ? '!' : '';
        if (a.t === 'n' && b.t === 'n') return { code: `(${a.code} ${op === '===' ? '==' : '!='} ${b.code})`, t: 'b' };
        if (a.t === 's' && b.t === 's') return { code: `${neg}string.Equals(${a.code}, ${b.code})`, t: 'b' };
        if (b.t === 's') return { code: `${neg}SEqS(${this.toV(a)}, ${b.code})`, t: 'b' };
        if (a.t === 's') return { code: `${neg}SEqS(${this.toV(b)}, ${a.code})`, t: 'b' };
        if (b.t === 'n') return { code: `${neg}SEqN(${this.toV(a)}, ${b.code})`, t: 'b' };
        if (a.t === 'n') return { code: `${neg}SEqN(${this.toV(b)}, ${a.code})`, t: 'b' };
        return { code: `${neg}SEq(${this.toV(a)}, ${this.toV(b)})`, t: 'b' };
      }
      case '==': case '!=': {
        const neg = op === '!=' ? '!' : '';
        if (a.t === 'n' && b.t === 'n') return { code: `(${a.code} ${op} ${b.code})`, t: 'b' };
        if (b.code === 'V.Null' || b.code === 'V.Undef') return { code: `${neg}${this.toV(a)}.IsNullish`, t: 'b' };
        if (a.code === 'V.Null' || a.code === 'V.Undef') return { code: `${neg}${this.toV(b)}.IsNullish`, t: 'b' };
        return { code: `${neg}LEq(${this.toV(a)}, ${this.toV(b)})`, t: 'b' };
      }
      case '<': case '>': case '<=': case '>=': {
        if (a.t === 'n' && b.t === 'n') return { code: `(${a.code} ${op} ${b.code})`, t: 'b' };
        const f = { '<': 'Lt', '>': 'Gt', '<=': 'Le', '>=': 'Ge' }[op];
        if (b.t === 'n') return { code: `${f}N(${this.toV(a)}, ${b.code})`, t: 'b' };
        return { code: `${f}(${this.toV(a)}, ${this.toV(b)})`, t: 'b' };
      }
      case 'instanceof': return { code: `InstanceOf(${this.toV(a)}, ${this.toV(b)})`, t: 'b' };
      case 'in': return { code: `HasProperty(${this.toV(b)}, ${this.toV(a)})`, t: 'b' };
    }
    throw new Error('binary ' + op);
  }
  // a JsStrBuf's appends for an expression (its concatenation's parts, or itself)
  appendParts(e) {
    const parts = e.cparts || [e];
    return parts.map((q) => q.t === 's' ? `.S(${q.code})` : q.t === 'n' ? `.N(${q.code})` : q.t === 'b' ? `.B(${q.code})` : `.V(${q.code})`).join('');
  }
  binary(p) {
    const n = p.node;
    return this.binaryOp(n.operator, this.expr(p.get('left')), this.expr(p.get('right')));
  }
  setMember(p, val) {
    const n = p.node, o = this.v(p.get('object')), k = this.propName(p);
    if (k) return this.icOn ? `SetC(${o}, ${k}, ${val}, ${this.ic()})` : `Set(${o}, ${k}, ${val})`;
    const ke = this.expr(p.get('property'));
    if (ke.t === 'n') return `SetIdx(${o}, ${ke.code}, ${val})`;
    return `SetK(${o}, ${this.toV(ke)}, ${val})`;
  }
  assign(p) {
    const n = p.node, left = p.get('left');
    if (n.operator === '=') {
      if (left.isIdentifier()) {
        const r = this.ref(left, left.node.name);
        // (as a value, in parentheses: C#'s = binds looser than JS's parenthesised assignment, `(s = x) / k`; as a
        // statement, bare: C# takes no parenthesised assignment there)
        if (r && r.num) { const c = `${r.code} = ${this.n(p.get('right'))}`; return { code: `(${c})`, stmtCode: c, t: 'n', stmt: true }; }
        if (r && r.sb) { const c = `${r.code}.Set(${this.s(p.get('right'))})`; return { code: `${c}.Str`, t: 's', stmtCode: c }; }
        const val = this.v(p.get('right'));
        if (r) { const c = `${r.code} = ${val}`; return { code: `(${c})`, stmtCode: c, t: 'v', stmt: true }; }
        return { code: `GSet(${csStr(left.node.name)}, ${val})`, t: 'v', stmt: true };
      }
      if (left.isMemberExpression()) return { code: this.setMember(left, this.v(p.get('right'))), t: 'v', stmt: true };
      const t = this.tmp();
      return { code: `DestructureExpr(${this.v(p.get('right'))}, (V ${t}) => { ${this.assignPattern(left, t, p)} })`, t: 'v', stmt: true };
    }
    const op = n.operator.slice(0, -1);
    if (op === '&&' || op === '||' || op === '??') throw this.err(p, 'logical assignment');
    if (left.isIdentifier()) {
      const r = this.ref(left, left.node.name);
      if (r && r.sb && op === '+') { const c = r.code + this.appendParts(this.expr(p.get('right'))); return { code: `${c}.Str`, t: 's', stmtCode: c }; }
      const cur = r ? { code: r.code, t: r.num ? 'n' : 'v' } : { code: `G(${csStr(left.node.name)})`, t: 'v' };
      const res = this.binaryOp(op, cur, this.expr(p.get('right')));
      if (r && r.num) { const c = `${r.code} = ${this.toN(res)}`; return { code: `(${c})`, stmtCode: c, t: 'n', stmt: true }; }
      if (r) { const c = `${r.code} = ${this.toV(res)}`; return { code: `(${c})`, stmtCode: c, t: 'v', stmt: true }; }
      return { code: `GSet(${csStr(left.node.name)}, ${this.toV(res)})`, t: 'v', stmt: true };
    }
    // a member: the object and key evaluated once
    const OPS = { '+': 0, '-': 1, '*': 2, '/': 3, '%': 4, '|': 5, '&': 6, '^': 7, '<<': 8, '>>': 9, '>>>': 10, '**': 11 };
    const o = this.v(left.get('object')), k = this.propName(left);
    const rhs = this.v(p.get('right'));
    return { code: k ? (this.icOn ? `OpSetC(${o}, ${k}, ${OPS[op]}, ${rhs}, ${this.ic()})` : `OpSet(${o}, ${k}, ${OPS[op]}, ${rhs})`) : `OpSetK(${o}, ${this.v(left.get('property'))}, ${OPS[op]}, ${rhs})`, t: 'v', stmt: true };
  }
  update(p) {
    const n = p.node, a = p.get('argument'), d = n.operator === '++' ? '1D' : '-1D';
    if (a.isIdentifier()) {
      const r = this.ref(a, a.node.name);
      if (r && r.num) return { code: n.prefix ? `${n.operator}${r.code}` : `${r.code}${n.operator}`, t: 'n', stmt: true };
      if (r) return { code: `${n.prefix ? 'PreInc' : 'PostInc'}(ref ${r.code}, ${d})`, t: 'n', stmt: true };
      return { code: `GInc(${csStr(a.node.name)}, ${d}, ${n.prefix ? 'true' : 'false'})`, t: 'n', stmt: true };
    }
    if (a.isMemberExpression()) {
      const o = this.v(a.get('object')), k = this.propName(a);
      return { code: k ? `IncM(${o}, ${k}, ${d}, ${n.prefix ? 'true' : 'false'})` : `IncK(${o}, ${this.v(a.get('property'))}, ${d}, ${n.prefix ? 'true' : 'false'})`, t: 'n', stmt: true };
    }
    throw this.err(p, 'update of ' + a.node.type);
  }
}

// functions done natively in C# instead (the same result, run.mjs checks it): the stand-in's markup writer
const NATIVE = {
  'dom-shim.js': { serialize: 'Dom.SerializeFn', parseInto: 'Dom.ParseIntoFn' },
  // 2026-11-27 (the A15's rig profile): the convex hull of a part's points, ~3 ms of a 15 ms step through the JS sort
  'rive-rig.js': { hull: 'Natives.HullFn' },
  // 2026-11-28 (a snack's mount, PC profile): its outline's point-in-polygon and distance, ~6,000 calls a mount
  'snack-3d.js': { inside: 'Natives.InsideFn', segDist: 'Natives.SegDistFn' },
};

// functions handed to C# as compiled, which answers the calls it can itself and passes the rest on (Creatures/Js/Natives.cs)
// 2026-12-21: rive-rig's kv reads a creature's packed move tracks (Natives.PackTracks, after the boot) without their
// keyframes as arrays; an ordinary track still goes to the compiled kv. run.mjs checks the frames are the same.
const WRAP = {
  'rive-rig.js': { kv: 'Natives.KvWrap' },
};

// Number helpers one script hands another as values (rive-rig.js passes rive-generic.js its own: `build(I, svg, key,
// { ..., SM, clamp, lerp, r2 })`, taken apart there as `const { ..., clamp, ... } = H`): the exporting script tags the
// function (Rt.KnownFn, its id: the place here, from 1) and names its number method K_<name>; an importing script's
// call through a name taken out of an object that way, with number arguments, runs that method when the value is the
// tagged function (Rt.IsKnown), else calls the value as before. Its value is the same either way (a JS value).
// 2026-11-27, the A15's rig profile: rive-generic's glob (1,500 calls a frame) called clamp 2-6 times each through the
// JS call. [script, name, arity]; JSC_NOKNOWN=1: off.
const KNOWN = [['rive-rig.js', 'clamp', 3], ['rive-rig.js', 'SM', 1], ['rive-rig.js', 'r2', 1], ['rive-rig.js', 'lerp', 3]];
const KNOWN_USERS = { 'rive-generic.js': 'rive-rig.js' };

// Math.* called directly: (args as C# doubles) -> C# double expression, or null to call it the slow way
const MATH = {
  abs: (a) => a.length === 1 && `System.Math.Abs(${a[0]})`,
  floor: (a) => a.length === 1 && `System.Math.Floor(${a[0]})`,
  ceil: (a) => a.length === 1 && `System.Math.Ceiling(${a[0]})`,
  round: (a) => a.length === 1 && `Round(${a[0]})`,
  trunc: (a) => a.length === 1 && `System.Math.Truncate(${a[0]})`,
  sign: (a) => a.length === 1 && `Sign(${a[0]})`,
  sqrt: (a) => a.length === 1 && `System.Math.Sqrt(${a[0]})`,
  cbrt: (a) => a.length === 1 && `FdLibm.Cbrt(${a[0]})`,
  sin: (a) => a.length === 1 && `FdLibm.Sin(${a[0]})`,
  cos: (a) => a.length === 1 && `FdLibm.Cos(${a[0]})`,
  tan: (a) => a.length === 1 && `FdLibm.Tan(${a[0]})`,
  asin: (a) => a.length === 1 && `FdLibm.Asin(${a[0]})`,
  acos: (a) => a.length === 1 && `FdLibm.Acos(${a[0]})`,
  atan: (a) => a.length === 1 && `FdLibm.Atan(${a[0]})`,
  atan2: (a) => a.length === 2 && `FdLibm.Atan2(${a[0]}, ${a[1]})`,
  exp: (a) => a.length === 1 && `FdLibm.Exp(${a[0]})`,
  log: (a) => a.length === 1 && `FdLibm.Log(${a[0]})`,
  log2: (a) => a.length === 1 && `FdLibm.Log2(${a[0]})`,
  log10: (a) => a.length === 1 && `FdLibm.Log10(${a[0]})`,
  pow: (a) => a.length === 2 && `Pow(${a[0]}, ${a[1]})`,
  hypot: (a) => a.length >= 1 && `Hypot(${a.join(', ')})`,
  min: (a) => `Min(${a.join(', ')})`,
  max: (a) => `Max(${a.join(', ')})`,
  fround: (a) => a.length === 1 && `((double)(float)(${a[0]}))`,
  sinh: (a) => a.length === 1 && `FdLibm.Sinh(${a[0]})`,
  cosh: (a) => a.length === 1 && `FdLibm.Cosh(${a[0]})`,
  tanh: (a) => a.length === 1 && `FdLibm.Tanh(${a[0]})`,
};

const COUNT = process.env.JSC_COUNT === '1', SITES = [];
const PROF = process.env.JSC_PROF === '1', PSITES = [];
const LINES = process.env.JSC_LINES === '1', LSITES = [];
const COUNT_CALLS = new Set(['map', 'filter', 'slice', 'concat', 'split', 'join', 'toFixed', 'replace', 'flatMap', 'fill', 'reverse', 'sort']);
export function compileScript(name, src) {
  return new Compiler(name, src).compile();
}

// ---------------------------------------------------------------------------------------------------------------
if (process.argv[1] && path.resolve(process.argv[1]) === fileURLToPath(import.meta.url)) {
  const test = process.argv.includes('--test');
  const outDir = process.argv.includes('--out') ? process.argv[process.argv.indexOf('--out') + 1] : OUT;
  if (!fs.existsSync(path.join(WORK, 'rive-rig.js'))) { const { build } = await import('../../../webgame/build.mjs'); await build(WORK); }
  fs.mkdirSync(outDir, { recursive: true });
  // Unity wants a .meta (a fresh guid) for each new file and folder; the existing ones keep theirs
  const inUnity = path.resolve(outDir).startsWith(path.join(REPO, 'unity/Assets') + path.sep);
  const guid = () => [...Array(32)].map(() => Math.floor(Math.random() * 16).toString(16)).join('');
  const meta = (f, folder) => {
    if (!inUnity || fs.existsSync(f + '.meta')) return;
    fs.writeFileSync(f + '.meta', folder ? `fileFormatVersion: 2\nguid: ${guid()}\nfolderAsset: yes\nDefaultImporter:\n  externalObjects: {}\n  userData: \n  assetBundleName: \n  assetBundleVariant: \n` : `fileFormatVersion: 2\nguid: ${guid()}\n`);
  };
  meta(path.resolve(outDir), true);
  const written = new Set(['Scripts.cs']);
  const classes = [];
  let total = 0;
  for (const [name, file] of scriptList(test)) {
    const src = scriptSource(name, file);
    const t0 = Date.now();
    const { cls, code } = compileScript(name, src);
    const out = path.join(outDir, cls + '.cs');
    fs.writeFileSync(out, code);
    meta(out);
    written.add(cls + '.cs');
    total += code.length;
    classes.push([name, cls]);
    console.log(`${name.padEnd(22)} ${(src.length / 1024).toFixed(0).padStart(5)} KB js -> ${(code.length / 1024).toFixed(0).padStart(5)} KB c# (${Date.now() - t0} ms)`);
  }
  // the scripts in order, for the host (Creatures/NativeRig.cs runs them once, as the page loads them)
  const list = `// The compiled scripts in the order the host runs them (tools/unity/rig/jsc.mjs). Generated: don't edit.
namespace SquishSquad.Creatures.Js.Gen
{
    public static class Scripts
    {
        public static readonly (string name, System.Action run)[] All =
        {
${classes.map(([n, c]) => `            (${csStr(n)}, ${c}.Run),`).join('\n')}
        };
    }
}
`;
  fs.writeFileSync(path.join(outDir, 'Scripts.cs'), list);
  if (COUNT) { fs.writeFileSync(path.join(outDir, 'sites.json'), JSON.stringify(SITES)); fs.writeFileSync(path.join(outDir, 'Cnt.cs'), `namespace SquishSquad.Creatures.Js.Gen { public static class Cnt { public static readonly long[] N = new long[${SITES.length}]; public static bool On; public static V A(int i, V v) { if (On) N[i]++; return v; } } }
`); written.add('Cnt.cs'); }
  if (LINES) { fs.writeFileSync(path.join(outDir, 'Ln.cs'), `namespace SquishSquad.Creatures.Js.Gen {
  // (JSC_LINES=1) each statement's own allocated bytes and runs, while On
  public static class Ln {
    public static readonly long[] B = new long[${LSITES.length}], C = new long[${LSITES.length}];
    static long _last; static bool _on;
    public static bool On { get => _on; set { _on = value; _last = System.GC.GetAllocatedBytesForCurrentThread(); } }
    public static void L(int i) { if (!_on) return; long b = System.GC.GetAllocatedBytesForCurrentThread(); B[i] += b - _last; C[i]++; _last = b; }
    public static readonly string[] Names = {
${LSITES.map((x) => csStr(x)).join(',\n')}
    };
  }
}
`); written.add('Ln.cs'); }
  if (PROF) { fs.writeFileSync(path.join(outDir, 'prof-sites.json'), JSON.stringify(PSITES)); fs.writeFileSync(path.join(outDir, 'Prof.cs'), `namespace SquishSquad.Creatures.Js.Gen {
  // (JSC_PROF=1) each compiled function's calls, time in it (inclusive: its outermost calls) and its own (minus the
  // compiled functions it called), Stopwatch ticks, while On; Names from prof-sites.json
  public static class Prof {
    public const int N = ${PSITES.length};
    public static readonly long[] Calls = new long[N], Incl = new long[N], Self = new long[N], Bytes = new long[N];
    // (desktop) Bytes: each function's own allocated bytes too (GC.GetAllocatedBytesForCurrentThread), when Alloc
    public static bool Alloc;
    static readonly long[] _b0 = new long[1 << 16], _bkid = new long[1 << 16];
    static readonly int[] Depth = new int[N];
    static readonly int[] _id = new int[1 << 16]; static readonly long[] _t0 = new long[1 << 16], _kid = new long[1 << 16];
    static int _sp;
    public static bool On;
    public static void Reset() { System.Array.Clear(Calls, 0, N); System.Array.Clear(Incl, 0, N); System.Array.Clear(Self, 0, N); System.Array.Clear(Bytes, 0, N); }
    // (a phone: App/PerfLog.cs calls this by reflection with PerfLab jsprof=1) the top functions by their own time since
    // the last call, ms a frame over \`frames\`, then starts over
    public static string Dump(int top, int frames) {
      var ids = new int[N]; for (int i = 0; i < N; i++) ids[i] = i;
      System.Array.Sort(ids, (a, b) => Self[b].CompareTo(Self[a]));
      double k = 1000.0 / System.Diagnostics.Stopwatch.Frequency / System.Math.Max(1, frames); long all = 0;
      for (int i = 0; i < N; i++) all += Self[i];
      var sb = new System.Text.StringBuilder();
      sb.Append("own ms a frame, calls a frame, inclusive ms; all compiled JS ").Append((all * k).ToString("0.00")).Append(" ms a frame");
      for (int i = 0; i < top && i < N; i++) { int j = ids[i]; if (Self[j] == 0) break; sb.Append("\\n  ").Append((Self[j] * k).ToString("0.000")).Append(' ').Append((Calls[j] / (double)System.Math.Max(1, frames)).ToString("0.0")).Append(' ').Append((Incl[j] * k).ToString("0.000")).Append("  ").Append(Names[j]); }
      Reset();
      return sb.ToString();
    }
    static readonly string[] Names = {
${PSITES.map((x) => csStr(x)).join(',\n')}
    };
    public static int Enter(int id) { if (!On) return -1; int sp = _sp++; _id[sp] = id; _kid[sp] = 0; Depth[id]++; if (Alloc) { _bkid[sp] = 0; _b0[sp] = System.GC.GetAllocatedBytesForCurrentThread(); } _t0[sp] = System.Diagnostics.Stopwatch.GetTimestamp(); return sp; }
    public static void Exit(int sp) {
      if (sp < 0) return;
      long t = System.Diagnostics.Stopwatch.GetTimestamp() - _t0[sp]; int id = _id[sp]; _sp = sp;
      Calls[id]++; Self[id] += t - _kid[sp]; if (--Depth[id] == 0) Incl[id] += t; if (sp > 0) _kid[sp - 1] += t;
      if (Alloc) { long b = System.GC.GetAllocatedBytesForCurrentThread() - _b0[sp]; Bytes[id] += b - _bkid[sp]; if (sp > 0) _bkid[sp - 1] += b; }
    }
  }
}
`); written.add('Prof.cs'); }
  meta(path.join(outDir, 'Scripts.cs'));
  // (scripts no longer in the list: gone, with their .meta)
  for (const f of fs.readdirSync(outDir)) if (f.endsWith('.cs') && !written.has(f)) { fs.rmSync(path.join(outDir, f)); fs.rmSync(path.join(outDir, f + '.meta'), { force: true }); }
  console.log(`${classes.length} scripts, ${(total / 1048576).toFixed(1)} MB of C# -> ${path.relative(REPO, outDir)}`);
}
