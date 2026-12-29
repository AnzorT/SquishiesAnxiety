import { fileURLToPath } from 'node:url'; const REPO = path.resolve(path.dirname(fileURLToPath(import.meta.url)), '../../../..') + '/';
import fs from 'node:fs'; import path from 'node:path';
const D=REPO+'tools/unity/looks/'; let s=fs.readFileSync(D+'look.mjs','utf8');
const rp=(a,b)=>{ if(!s.includes(a)) throw new Error('no '+a.slice(0,50)); s=s.replace(a,()=>b); };
rp("path.dirname(fileURLToPath(import.meta.url))","'"+D.slice(0,-1)+"'"); rp("'./park-snack.mjs'","'"+D+"park-snack.mjs'"); rp("'./park.mjs'","'"+D+"park.mjs'");
rp("  if (look) rep('state, svg, mix };'", `  s = s.replace('  function svg(st) {', () => \`  function layers(st) { const P = st.P, T = {
      sea: sky(st), ground: ground(st), path: path(st),
      tb: tree(236, 292, 1.05, st, 3) + tree(214, 300, 0.8, st, 4, { fruit: true }) + tree(744, 270, 0.8, st, 5), beach: beach(st), yard: backyard(st), house: house(st),
      bushes: [[276, 302, 1], [356, 304, 0.9], [440, 306, 0.8], [560, 306, 0.8], [626, 304, 0.95], [716, 303, 1]].map(([x, y, s], i) => bush(x, y, s, st, i + 11)).join(''),
      ft1: tree(178, 330, 0.95, st, 10), ft2: tree(92, 372, 1.55, st, 9, { fruit: true }), ft3: tree(1010, 410, 1.3, st, 12),
      fb: bush(40, 466, 1.4, st, 21) + bush(930, 446, 1.5, st, 22) + bush(250, 392, 1.1, st, 23) + bush(780, 396, 1.15, st, 24),
      tree1: tree(100, 200, 1.6, st, 9, { fruit: true }), tree2: tree(100, 200, 1.6, st, 10), bush1: bush(100, 150, 2, st, 23) };
      const full = svg(st); return { defs: DEFS, T, full }; }
    let DEFS = ''; function svg(st) {\`);
  s = s.replace("    + '</defs>';", "    + '</defs>'; DEFS = defs;");
  if (look !== 'snack' && look) { const M = (a, n) => rp2(a, "g += '<!--P:" + n + "-->'; " + a), rp2 = (a, b) => { if (!s.includes(a)) throw new Error('mark ' + a); s = s.replace(a, () => b); };   // a K look (common.js)
    M("g += K.backL(st) +", 'backL'); rp2("K.backL(st) + K.wallL(", "K.backL(st) + '<!--P:lwall-->' + K.wallL("); rp2("K.roofL(st, bed) + K.footL(", "'<!--P:roofL-->' + K.roofL(st, bed) + '<!--P:footL-->' + K.footL(");
    M("g += K.backR(st) +", 'rwall'); rp2("K.roofR(st, bat) + K.footR(", "'<!--P:roofR-->' + K.roofR(st, bat) + '<!--P:footR-->' + K.footR("); M("g += K.dome(st, dan)", 'dome'); M("g += K.ledge(", 'mid'); }
  if (look === 'snack') for (const [a, n] of [['// the chimney: a box of fries','fries'],['// the walls: soft bun','lwall'],['// the roof: lettuce, tomato','bun'],['// ---------- the right wing is','straw'],['{ const N = 9, w = 156 / N;','rwall'],['// its popcorn is the roof','pop'],["// the box's scalloped rim",'rim'],['// ---------- the middle: an ice','ice'],['// hot fudge, sprinkles','fudge'],["g += '<path d=\\"M500 104 Q502 90",'cherry'],['// the ledge: a chocolate bar','mid'],["// the ground floor's feet",'feet']]) { const i = s.indexOf(a); if (i < 0) throw new Error('mark ' + a); s = s.slice(0, i) + (a[0]==='/'? '' : '') + "g += '<!--P:" + n + "-->'; " + s.slice(i); }
  s = s.replace('window.MainMenuScene = { v: 2,', 'window.MainMenuScene = { v: 2, layers,');
  if (look) rep('state, svg, mix };'`);
fs.writeFileSync('look2.mjs',s);
const {load,lookState}=await import(process.cwd()+'/look2.mjs'); const out={};
let gd0='';const LOOK=process.env.FILM||'snack'; for(const look of [null,LOOK]){ const Sc=load(look), r=Sc.layers(lookState(Sc,look,30,'sunny')); const L={...r.T};
  if(look){ const a=r.T.house.split(/<!--P:(\w+)-->/); L.h_base=a[0]; for(let i=1;i<a.length;i+=2)L['h_'+a[i]]=a[i+1]; const gd=gd0=(a[0].match(/<(linear|radial)Gradient[\s\S]*?<\/\1Gradient>/g)||[]).join(''); for(const k in L)if(k.startsWith('h_'))L[k]=gd+L[k]; }
  if(L.h_dome&&look==='fruit'){ const d=L.h_dome,i=d.indexOf('<path d="M444 172'),j=d.indexOf('<path d="M500 112'); L.h_grape=gd0+(d.match(/<circle[^>]*mmGrp[^>]*\/><ellipse[^>]*\/>/)||[''])[0]; L.h_bowl=gd0+d.slice(i,j); L.h_stem=gd0+d.slice(j); if(i<0||j<0)throw new Error('dome'); }
  out[look||'classic']={defs:r.defs,L,full:r.full}; console.log(look,Object.keys(L).map(k=>k+':'+L[k].length).join(' ')); }
fs.writeFileSync('web/layers.json',JSON.stringify(out));
