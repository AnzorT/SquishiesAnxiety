import path from 'node:path'; import { fileURLToPath } from 'node:url'; const REPO = path.resolve(path.dirname(fileURLToPath(import.meta.url)), '../../../..') + '/';
// opens Chrome with the creature engine on a hand-driven clock
import {createRequire} from 'node:module'; import fs from 'node:fs'; import {pathToFileURL} from 'node:url';
const {chromium}=createRequire(REPO)('playwright'); const C=process.cwd()+'/', W=process.env.RIG+'/';
export async function rig(vp){const b=await chromium.launch(),p=await b.newPage({viewport:vp||{width:1800,height:1200}});p.on('pageerror',e=>console.log('ERR',e.message.slice(0,200)));
 await p.addInitScript({path:REPO+'tools/unity/rig/virtual-clock.js'});await p.addInitScript('window.__files='+fs.readFileSync(C+'web/files.json','utf8')+';'+fs.readFileSync(C+'web/pre.js','utf8'));
 const src=fs.readFileSync(REPO+'tools/unity/rig/parity.mjs','utf8'),RIG=eval(src.match(/export const RIG_SCRIPTS = (\[[\s\S]*?\]);/)[1]);fs.writeFileSync(W+'__cin0.html','<!doctype html><meta charset=utf-8><body>'+RIG.filter(s=>fs.existsSync(W+s)).map(s=>`<script src="${s}"></script>`).join(''));
 await p.goto(pathToFileURL(W+'__cin0.html').href);
 await p.evaluate(()=>{document.body.innerHTML='';window.wait=ms=>new Promise(r=>__realSetTimeout(r,ms));
  window.mk=async k=>{const h=document.createElement('div');h.style.cssText='position:absolute;left:-900px;top:0;width:300px;height:300px';document.body.append(h);const c=RiveRig.mount(h,k,{});for(let i=0;i<200&&!h.querySelector('svg path[d],svg ellipse[cx]');i++){await wait(10);__clock.frame(16);}await wait(20);__clock.frame(16);c.h=h;c._I.fidAt=1e15;return c;};
  window.shot=async(c,px,noShadow,m=30)=>{const s=c.h.querySelector('svg').cloneNode(true);s.setAttribute('viewBox',`${-m} ${-m-20} ${100+2*m} ${100+2*m}`);s.setAttribute('width',px);s.setAttribute('height',px);s.setAttribute('xmlns','http://www.w3.org/2000/svg');s.removeAttribute('style');if(noShadow&&s.firstElementChild.tagName==='ellipse')s.firstElementChild.remove();const im=new Image();im.src='data:image/svg+xml;charset=utf-8,'+encodeURIComponent(new XMLSerializer().serializeToString(s));await new Promise(r=>{im.onload=im.onerror=r});return im;};});
 return {b,p};}
