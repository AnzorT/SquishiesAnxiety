import {rig} from './rig.mjs'; import {ext} from './clips.mjs'; import fs from 'node:fs';
const {CLIPS}=await import('./clips-'+(process.env.FILM||'snack')+'.mjs'); const [,,part,of,only]=process.argv; const names=Object.keys(CLIPS).filter(n=>!only||only.split(',').includes(n)); const w=n=>CLIPS[n].dur*(CLIPS[n].px>600?2:1);
const bins=Array.from({length:+of},()=>({s:0,n:[]})); names.sort((a,b)=>w(b)-w(a)).forEach(n=>{const x=bins.reduce((a,b)=>a.s<=b.s?a:b);x.s+=w(n);x.n.push(n);});
const {b,p}=await rig({width:400,height:300}); const T0=Date.now();
for(const n of bins[+part].n){ const c=CLIPS[n],N=Math.ceil(c.dur*30),E=[]; for(let i=0;i<N*2;i++)E.push(ext(c.ext||{},i/60)); fs.mkdirSync('web/clips/'+n,{recursive:true});
 await p.evaluate(async k=>{window.C=await mk(k);window.T=0;window.A=0;const e=C.h.querySelector('svg > ellipse[fill="#6a1b9a"]');window.gy=+e.getAttribute('cy');},c.k);
 let gy=await p.evaluate(()=>gy);
 for(let i=0;i<N;i+=15){ const r=await p.evaluate(async([i,m,E,acts,px,fx])=>{const out=[];for(let f=i;f<m;f++){for(let s=0;s<2;s++){while(A<acts.length&&T>=acts[A][0]){C.play(acts[A][1]);A++;}C.ext(E[f*2+s]);__clock.frame(1000/60);T+=1000/60;}
   if(!fx)C._I.fxG&&(C._I.fxG.style.display='none'); const im=await shot(C,px,true);const cv=document.createElement('canvas');cv.width=cv.height=px;cv.getContext('2d').drawImage(im,0,0,px,px);const bl=await new Promise(r=>cv.toBlob(r,'image/webp',.95));const u=new Uint8Array(await bl.arrayBuffer());let s='';for(let q=0;q<u.length;q+=8192)s+=String.fromCharCode.apply(0,u.subarray(q,q+8192));out.push(btoa(s));}return out;},[i,Math.min(N,i+15),E,c.acts,c.px,c.fx!==false]);
  r.forEach((d,j)=>fs.writeFileSync(`web/clips/${n}/${i+j}.webp`,Buffer.from(d,'base64'))); }
 await p.evaluate(()=>{C.destroy();C.h.remove()}); fs.writeFileSync(`web/clips/${n}/i.json`,JSON.stringify({n:N,gy,px:c.px,k:c.k})); console.log(n,N,gy,((Date.now()-T0)/1000).toFixed(0)); }
await b.close();
const all=fs.readdirSync('web/clips').filter(n=>fs.existsSync('web/clips/'+n+'/i.json')).sort(); fs.writeFileSync('web/clips.json',JSON.stringify(all));
