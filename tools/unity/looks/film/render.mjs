import { fileURLToPath } from 'node:url'; const REPO = path.resolve(path.dirname(fileURLToPath(import.meta.url)), '../../../..') + '/';
// node render.mjs <out dir> <part> <of> [t,t,t | from-to]   (30 frames a second)
import {createRequire} from 'node:module'; import fs from 'node:fs'; import http from 'node:http'; import path from 'node:path';
const {chromium}=createRequire(REPO)('playwright'); const [,,out,part,of,ts]=process.argv; fs.mkdirSync(out,{recursive:true});
const ty={'.html':'text/html','.js':'text/javascript','.json':'application/json','.png':'image/png','.webp':'image/webp','.woff2':'font/woff2'};
const srv=http.createServer((q,r)=>{if(q.method==='POST'){const b=[];q.on('data',d=>b.push(d));q.on('end',()=>{fs.writeFileSync(path.join(out,path.basename(q.url)),Buffer.concat(b));r.end()});return}fs.readFile('web'+q.url.split('?')[0],(e,d)=>{if(e){r.writeHead(404);r.end();return}r.writeHead(200,{'content-type':ty[path.extname(q.url)]||''});r.end(d)})}).listen(0,'127.0.0.1');
await new Promise(r=>srv.once('listening',r)); const b=await chromium.launch(),p=await b.newPage(); p.on('pageerror',e=>console.log('ERR',e.message));p.on('console',m=>console.log(m.text()));
await p.goto(`http://127.0.0.1:${srv.address().port}/film.html?film=${process.env.FILM||'snack'}&mb=${process.env.MB||1}`); await p.evaluate(()=>ready); let F=[];
if(ts&&/^[\d.]+-[\d.]+$/.test(ts)){const [a,z]=ts.split('-').map(Number);for(let f=Math.round(a*30);f<Math.round(z*30);f++)F.push(f)}else if(ts)F=ts.split(',').map(x=>Math.round(x*30));else for(let f=0;f<Math.round((await p.evaluate(()=>DUR))*30);f++)F.push(f);
const N=F.length;F=F.slice(Math.floor(N*part/of),Math.floor(N*(+part+1)/of)); const t0=Date.now();
for(const f of F){try{await p.evaluate(async f=>{const b=await frame(f/30);await fetch('/'+String(f).padStart(4,'0')+'.jpg',{method:'POST',body:b})},f)}catch(e){console.log(f/30,e.message.slice(0,300));}}
console.log(part,'frames',F.length,((Date.now()-t0)/1000).toFixed(1)+'s'); await b.close(); srv.close();
