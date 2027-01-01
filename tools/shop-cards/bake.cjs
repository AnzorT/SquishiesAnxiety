// The pictures of the Shop's Deals cards (2026-12-26, the user picked every scene from mockups), the gem jar's pop-up and the
// gems' card of the jar's reveal, drawn here as SVG (Chromium, Playwright) and shown by the app as they are:
//
//   node tools/shop-cards/bake.cjs [name ...]      (no name: all of them)
//     → unity/Assets/Resources/Shop/deals/*.png    the cards' scenes in their gold frames (pack-*: the Gems tab's), the jar's layers, the pop-up's parts;
//                                                  coin-*: the Coins tab's (2026-12-27)
//                                                  card-*, who: the Chests tab's cards and the icon on them (2027-01-02)
//     → unity/Assets/Resources/Chests/gemcard/*.png the +1,500 gems card
//
// What can change is left out and drawn by the app over them (ShopScenes.cs, ShopPacks.cs, ShopCoins.cs, ShopChestCards.cs, ShopJar.cs, ChestSmashView.cs): the buttons and
// prices, a bundle's name, amounts, tag and timer, the streak's days and count, the jar's count and sign.
// src/: the characters (stills of their own rigs), the game's own backdrops, coins, gems and chests, at the size used.
// Then node tools/shop-cards/meta.mjs: the .meta of any new picture (their import: Editor/ProjectSetup.cs MenuArtImport).
const fs=require('fs'),http=require('http'),path=require('path'),{chromium}=require('playwright');
const RES=path.join(__dirname,'../../unity/Assets/Resources/');

const Z=JSON.parse(fs.readFileSync(__dirname+'/sizes.json'));let uid=0,seed=7,LAY='';const R=()=>(seed=(seed*16807)%2147483647)/2147483647,rr=(a,b)=>a+R()*(b-a);const O='#4a2208';
const lg=(stops,x2=0,y2=1)=>{const id='g'+uid++;return[id,`<linearGradient id="${id}" x1="0" y1="0" x2="${x2}" y2="${y2}">${stops.map(([o,c,a=1])=>`<stop offset="${o}" stop-color="${c}" stop-opacity="${a}"/>`).join('')}</linearGradient>`]};
const rect=(x,y,w,h,stops,ex='',x2=0,y2=1)=>{const[i,d]=lg(stops,x2,y2);return`${d}<rect x="${x}" y="${y}" width="${w}" height="${h}" fill="url(#${i})" ${ex}/>`};
const glow=(x,y,r,c,a=1,m='screen',ry)=>{const i='r'+uid++;return`<radialGradient id="${i}"><stop stop-color="${c}" stop-opacity="${a}"/><stop offset=".45" stop-color="${c}" stop-opacity="${a*.38}"/><stop offset="1" stop-color="${c}" stop-opacity="0"/></radialGradient><ellipse cx="${x}" cy="${y}" rx="${r}" ry="${ry||r}" fill="url(#${i})" style="mix-blend-mode:${m}"/>`};
const rays=(x,y,len,c,a,n=14,a0=0,a1=360,w=7)=>{const i='r'+uid++;let p='';for(let k=0;k<n;k++){const t=(a0+(a1-a0)*(k+.5)/n)*Math.PI/180,d=(w*rr(.6,1.4))*Math.PI/360;p+=`M${x} ${y}L${x+len*Math.cos(t-d)} ${y+len*Math.sin(t-d)}L${x+len*Math.cos(t+d)} ${y+len*Math.sin(t+d)}Z`}return`<radialGradient id="${i}" gradientUnits="userSpaceOnUse" cx="${x}" cy="${y}" r="${len}"><stop stop-color="${c}" stop-opacity="${a}"/><stop offset="1" stop-color="${c}" stop-opacity="0"/></radialGradient><path d="${p}" fill="url(#${i})" style="mix-blend-mode:screen"/>`};
const im=(f,x,y,w,h,ex='')=>`<image href="${f}" x="${x}" y="${y}" width="${w}" height="${h}" preserveAspectRatio="none" ${ex}/>`;
const sh=(x,y,rx,ry=rx*.24,a=.5,c='#1a0830')=>`<ellipse cx="${x}" cy="${y}" rx="${rx}" ry="${ry}" fill="${c}" opacity="${a}" filter="url(#b2)"/>`;

const FL={};const vol=(d,lc,sc,la,sa,ol)=>{const k=[d,lc,sc,la,sa,ol].join('|');if(FL[k])return['',FL[k]];const id='v'+uid++;FL[k]=id;const lx=d?-d*1.5:0,ly=d?1.1:1.9,sx=d?d*5:0,sy=d?-3:-6;
return[`<filter id="${id}" x="-15%" y="-15%" width="130%" height="130%" color-interpolation-filters="sRGB"><feMorphology in="SourceAlpha" operator="dilate" radius="${ol}" result="fat"/><feFlood flood-color="#2a0f18"/><feComposite in2="fat" operator="in" result="line"/><feColorMatrix in="SourceGraphic" type="saturate" values="1.3" result="src"/>
<feOffset in="SourceAlpha" dx="${sx}" dy="${sy}" result="o1"/><feGaussianBlur in="o1" stdDeviation="3.4" result="o2"/><feFlood flood-color="${sc}" flood-opacity="${sa}"/><feComposite in2="o2" operator="out"/><feComposite in2="SourceAlpha" operator="in" result="core"/><feBlend in="core" in2="src" mode="multiply" result="a"/>
<feOffset in="SourceAlpha" dx="${lx}" dy="${ly}" result="r1"/><feGaussianBlur in="r1" stdDeviation=".8" result="r2"/><feFlood flood-color="${lc}" flood-opacity="${la}"/><feComposite in2="r2" operator="out"/><feComposite in2="SourceAlpha" operator="in" result="rim"/><feBlend in="rim" in2="a" mode="screen" result="b"/><feMerge><feMergeNode in="line"/><feMergeNode in="b"/></feMerge></filter>`,id]};
// d: the side the light comes from (-1 left, 1 right, 0 above / behind); cast: how far the shadow leans (+ right), its length
const thing=(f,x,yb,w,{lc='#fff6c8',sc='#4a1a80',d=0,la=.85,sa=.6,rot=0,shadow=1,cast=null,len=.3,ol=.75,sc2='#1a0830',ca=.45}={})=>{const[iw,ih]=Z[f],h=w*ih/iw,X=x-w/2,Y=yb-h;const[fd,id]=vol(d,lc,sc,la,sa,ol);const lean=cast===null?(d?-d*.55:.35):cast,m='k'+uid++;
return`${fd}${shadow?`<mask id="${m}" style="mask-type:alpha">${im('src/'+f,X,Y,w,h)}</mask><g transform="translate(${x} ${yb-1}) matrix(1 0 ${-lean/Math.abs(len||1)*Math.abs(len)} ${len} 0 0) translate(${-x} ${-yb})" filter="url(#b1)"><g mask="url(#${m})"><rect x="${X}" y="${Y}" width="${w}" height="${h}" fill="${sc2}" opacity="${ca}"/></g></g>`+sh(x,yb-1.5,w*.4,w*.09,.6):''}<g transform="rotate(${rot} ${x} ${yb})" filter="url(#${id})">${im('src/'+f,X,Y,w,h)}</g>`};
const piece=(k,x,y,s,sq=1,rot=rr(-25,25))=>{const n=k=='coin'?R()*6|0:R()*8|0;return`<g transform="translate(${x} ${y}) scale(1 ${sq}) rotate(${rot})">${im(`src/${k}-${n}.png`,-s/2,-s/2,s,s)}</g>`};
// a mound of treasure lying on the ground, back to front, some of it rolled away
const mound=(k,cx,yb,w,h,s=24)=>{let o=sh(cx,yb-2,w*.62,9,.55);const rows=Math.round(h/8);for(let r=0;r<=rows;r++){const t=r/rows,half=w/2*Math.sqrt(1-(1-t)*(1-t))*.92,n=Math.max(1,Math.round(half*2/(s*.62)));for(let i=0;i<n;i++){const x=cx+(n>1?-half+half*2*i/(n-1):0)+rr(-2,2);o+=piece(k,x,yb-h+s*.35+t*(h-s*.45)+rr(-2,2)+Math.abs(x-cx)/w*6*(1-t),s*rr(.88,1.08),rr(.8,1))}}return o+glow(cx,yb-h*.7,w*.45,k=='coin'?'#fff0a0':'#d9c4ff',.12)};
const roll=(k,pts,s=17)=>pts.map(([x,y])=>sh(x,y+4,s*.5,3,.4)+piece(k,x,y,s,.72)).join('');
const wood=(x,y,w,h,rot,inner,post=1)=>{const[i,d]=lg([[0,'#d9914a'],[.5,'#b06a2c'],[1,'#8a4a1a']]);return`${d}<g transform="rotate(${rot} ${x+w/2} ${y+h})">${post?`<rect x="${x+w/2-4}" y="${y+h-3}" width="8" height="15" fill="#7a4218" stroke="${O}" stroke-width="1.6"/>`:''}<path d="M${x+3} ${y+1}L${x+w*.4} ${y}L${x+w-2} ${y+1.5}L${x+w} ${y+h*.45}L${x+w-2.5} ${y+h}L${x+w*.55} ${y+h-1}L${x+2} ${y+h}L${x} ${y+h*.5}Z" fill="url(#${i})" stroke="${O}" stroke-width="2" stroke-linejoin="round"/><path d="M${x+5} ${y+3}H${x+w-6}" stroke="#ffd79a" stroke-width="1.5" stroke-linecap="round" opacity=".8"/><path d="M${x+8} ${y+h*.72}H${x+w*.5}M${x+w*.6} ${y+h*.35}H${x+w-8}" stroke="#6b3410" stroke-width="1" opacity=".45"/>${inner}</g>`};
const tx=(s,x,y,z,{f='F',c='#fff6dc',o=O,w=3.4,a='middle'}={})=>`<text x="${x}" y="${y}" word-spacing="${f=='F'?z*.16:0}" font-family="${f}" font-size="${z}" fill="${c}" text-anchor="${a}" ${w?`stroke="${o}" stroke-width="${w}" stroke-linejoin="round" paint-order="stroke"`:''}>${s}</text>`;
const label=()=>'';
const grass=(x0,x1,y,c1,c2,h=11,st=3.2)=>{let a='',b='';for(let x=x0;x<x1;x+=st){const H=h*rr(.5,1.2),l=rr(-4,4),p=`M${x-2} ${y}Q${x+l*.3} ${y-H*.6} ${x+l} ${y-H}Q${x+l*.5+2} ${y-H*.5} ${x+2.4} ${y}Z`;R()>.5?a+=p:b+=p}return`<path d="${a}" fill="${c1}"/><path d="${b}" fill="${c2}"/>`};
const motes=(n,x0,x1,y0,y1,c,r=1.6)=>Array.from({length:n},()=>{const x=rr(x0,x1),y=rr(y0,y1),q=rr(.5,1)*r;return`<circle cx="${x}" cy="${y}" r="${q*3}" fill="${c}" opacity=".22"/><circle cx="${x}" cy="${y}" r="${q}" fill="#fffbe6"/>`}).join('');
const star=(x,y,s,c='#fff')=>`<path d="M${x} ${y-s}Q${x} ${y} ${x+s} ${y}Q${x} ${y} ${x} ${y+s}Q${x} ${y} ${x-s} ${y}Q${x} ${y} ${x} ${y-s}Z" fill="${c}"/>`;
const flower=(x,y,c,s=3)=>`<path d="M${x} ${y}V${y+8}" stroke="#2f7a2a" stroke-width="1.4"/>${[0,1,2,3,4].map(i=>`<circle cx="${x+s*Math.cos(i*1.257)}" cy="${y+s*Math.sin(i*1.257)}" r="${s*.72}" fill="${c}"/>`).join('')}<circle cx="${x}" cy="${y}" r="${s*.6}" fill="#ffd83a"/>`;
const puff=(x,y,w,c,hi,ol)=>{const c0=[[-.36,.12,.24],[.36,.12,.24],[-.26,-.14,.25],[.26,-.14,.25],[0,-.28,.27],[0,.06,.32],[-.18,.26,.22],[.18,.26,.22]];const[g,d]=lg([[0,hi],[.55,c],[1,ol]]);const id='p'+uid++;return`${d}<g>${c0.map(([a,b,r])=>`<circle cx="${x+a*w}" cy="${y+b*w}" r="${r*w+1.5}" fill="${ol}"/>`).join('')}<clipPath id="${id}">${c0.map(([a,b,r])=>`<circle cx="${x+a*w}" cy="${y+b*w}" r="${r*w}"/>`).join('')}</clipPath><g clip-path="url(#${id})"><rect x="${x-w}" y="${y-w*.56}" width="${2*w}" height="${w*1.1}" fill="url(#${g})"/>${[[-.3,-.2],[-.05,-.36],[.22,-.18],[-.12,-.02],[.34,.08],[-.38,.1],[.1,.14]].map(([a,b],k)=>`<path d="M${x+(a-.1)*w} ${y+b*w}q${w*.05} ${-w*.09} ${w*.1} ${-w*.02}q${w*.06} ${-w*.06} ${w*.1} ${w*.03}" fill="none" stroke="${k<3?'#fff2a8':hi}" stroke-width="${Math.max(1.1,w*.03)}" stroke-linecap="round" opacity=".65"/>`).join('')}</g></g>`};
const tree=(x,yb,w,c,hi,ol,t)=>`<path d="M${x-w*.09} ${yb}Q${x-w*.05} ${yb-w*.4} ${x-w*.08} ${yb-w*.75}H${x+w*.08}Q${x+w*.05} ${yb-w*.4} ${x+w*.1} ${yb}Z" fill="${t}" stroke="${ol}" stroke-width="1.4"/>${puff(x,yb-w*.95,w,c,hi,ol)}`;
const pine=(x,yb,h,c)=>{let p='';for(let i=0;i<4;i++){const y=yb-h+i*h*.2,w=h*(.13+.075*i);p+=`M${x} ${y}L${x+w} ${y+h*.32}Q${x} ${y+h*.25} ${x-w} ${y+h*.32}Z`}return`<rect x="${x-h*.035}" y="${yb-h*.15}" width="${h*.07}" height="${h*.16}" fill="${c}"/><path d="${p}" fill="${c}"/>`};
const crystal=(x,y,w,h,rot,[a,b,c])=>`<g transform="rotate(${rot} ${x} ${y})" stroke="#2a0b60" stroke-width="1.5" stroke-linejoin="round"><path d="M${x-w/2} ${y}V${y-h*.72}L${x-w*.1} ${y-h}L${x+w/2} ${y-h*.7}V${y}Z" fill="${b}"/><g stroke="none"><path d="M${x-w/2} ${y}V${y-h*.72}L${x-w*.1} ${y-h}L${x-w*.16} ${y-h*.66}V${y}Z" fill="${a}"/><path d="M${x+w*.2} ${y}V${y-h*.62}L${x+w/2} ${y-h*.7}V${y}Z" fill="${c}"/><path d="M${x-w*.34} ${y-h*.64}V${y-h*.25}" stroke="#fff" stroke-width="${w*.09}" stroke-linecap="round" opacity=".9"/></g></g>`;
const PU=['#e3c8ff','#a45cff','#5a1fc8'],PK=['#ffd3f3','#ff6fd0','#b81f8e'],CY=['#d8fbff','#4fd8ff','#1a7fd0'];
const title=(s,o)=>`<g transform="translate(0 2.5)">${tx(s,15,33,24,{c:o,o,w:7,a:'start'})}</g>`+(()=>{const[i,d]=lg([[0,'#ffffff'],[.55,'#fff6cf'],[1,'#ffd65a']]);return d+tx(s,15,33,24,{c:`url(#${i})`,o,w:6,a:'start'})})();
// (the app draws the buttons, the words that can change and the prices)
const btn=()=>'',PART={v:''};
const S={};
// ---------------------------------------------------------------- the cinema, from the seats behind
S.noads=()=>{let o=rect(0,0,318,250,[[0,'#3a0a2e'],[.5,'#5a1038'],[1,'#1e0618']]);
// side walls in perspective, with their panels and lamps
o+=`<path d="M0 0L52 18V128L0 176Z" fill="#7a1440"/><path d="M318 0L266 18V128L318 176Z" fill="#7a1440"/><path d="M0 0L52 18V26L0 12Z M318 0L266 18V26L318 12Z" fill="#ffb83a"/>`;
// the floor falls away to the screen
o+=rect(0,120,318,130,[[0,'#6a2a6a'],[.25,'#3a1240'],[1,'#14040f']]);
const sx=44,sy=15,sw=230,shh=104;
o+=glow(159,70,220,'#6ad0ff',.75)+`<rect x="${sx-5}" y="${sy-5}" width="${sw+10}" height="${shh+10}" rx="6" fill="#1a0614" stroke="#ffc24a" stroke-width="2"/>`+rect(sx,sy,sw,shh,[[0,'#4a1fd0'],[.55,'#b02ad8'],[1,'#ff5a9a']],'rx="3"');
o+=`<clipPath id="scr"><rect x="${sx}" y="${sy}" width="${sw}" height="${shh}" rx="3"/></clipPath><g clip-path="url(#scr)">${rays(159,60,240,'#ffe0ff',.75,20,0,360,9)}${glow(159,50,110,'#ffffff',.35)}</g>`;
{const[g,d]=lg([[0,'#fffbd0'],[.5,'#ffe03a'],[1,'#ff9a1a']]);o+=d+`<g transform="translate(159 0)">${tx('NO MORE ADS!',0,50.5,31,{c:'#2a0b60',o:'#2a0b60',w:9})}${tx('NO MORE ADS!',0,47.5,31,{c:`url(#${g})`,o:'#2a0b60',w:7})}</g>`}
o+=`<circle cx="${sx+37}" cy="87" r="21" fill="#3a1a9a"/>${tx('AD',sx+37,94,19,{f:'N',c:'#ffd83a',o:'#1a0640',w:3})}<g fill="none"><circle cx="${sx+37}" cy="87" r="21" stroke="#fff" stroke-width="8"/><path d="M${sx+23} 101L${sx+51} 73" stroke="#fff" stroke-width="6.5"/><circle cx="${sx+37}" cy="87" r="21" stroke="#f0143f" stroke-width="5"/><path d="M${sx+23} 101L${sx+51} 73" stroke="#f0143f" stroke-width="4.2"/></g>`;
['No banners or pop-ups','Ad chests, no video','Video-free boosts &amp; revives'].forEach((t,i)=>{const y=72+i*15.5;o+=`<circle cx="${sx+75}" cy="${y}" r="6" fill="#1fb85a" stroke="#fff" stroke-width="1.4"/><path d="M${sx+72.4} ${y}l2 2.2 3.5-4.4" fill="none" stroke="#fff" stroke-width="1.8" stroke-linecap="round" stroke-linejoin="round"/>`+tx(t,sx+85,y+3.6,10.2,{f:'N',c:'#fff',o:'#3a0c78',w:2.8,a:'start'})});
// curtains: folds, each a lit ridge
const cur=(x0,dir)=>{let c='';for(let k=0;k<5;k++){const x=x0+dir*k*9.5,w=11,b=150-k*5,[g,d]=lg([[0,'#7a0820'],[.4,'#ff3a4a'],[.6,'#e01a38'],[1,'#5a0418']],1,0);c=d+`<path d="M${x} -2H${x+dir*w}Q${x+dir*(w-2)} ${b*.55} ${x+dir*(w-5+k*-.6)} ${b}Q${x+dir*(w/2-2)} ${b+5} ${x-dir*2} ${b+1}Q${x+dir*1} ${b*.5} ${x} -2Z" fill="url(#${g})" stroke="#3a0212" stroke-width="1"/>`+c}return c};
o+=cur(-4,1)+cur(322,-1)+`<path d="M-2 92Q22 104 40 86" fill="none" stroke="#3a0212" stroke-width="7"/><path d="M-2 92Q22 104 40 86" fill="none" stroke="#ffc24a" stroke-width="4"/><path d="M320 92Q296 104 278 86" fill="none" stroke="#3a0212" stroke-width="7"/><path d="M320 92Q296 104 278 86" fill="none" stroke="#ffc24a" stroke-width="4"/>`;
let v='';for(let k=0;k<9;k++){const x=k*35.4,[g,d]=lg([[0,'#ff4a55'],[.6,'#c81230'],[1,'#7a0820']]);v+=d+`<path d="M${x-1} -4H${x+36.4}V6Q${x+17.7} 21 ${x-1} 6Z" fill="url(#${g})" stroke="#3a0212" stroke-width="1.2"/><path d="M${x} 7.5Q${x+17.7} 22 ${x+35.4} 7.5" fill="none" stroke="#ffc24a" stroke-width="2.2"/>`}o+=v;
// light off the screen, over the seats
o+=`<path d="M${sx} ${sy+shh+5}L-30 250H348L${sx+sw} ${sy+shh+5}Z" fill="#b06aff" opacity=".22" style="mix-blend-mode:screen"/>`+glow(159,134,150,'#ff8ae0',.6,'screen',22);
// a seat from behind: a rounded velvet back, its top edge caught by the screen's light
const seat=(x,y,w,h,k)=>{const[g,d]=lg([[0,k?'#e0263f':'#b01838'],[.35,k?'#a8142e':'#7a0e2a'],[1,'#3a0514']]);return d+sh(x,y+h,w*.55,5,.6)+`<path d="M${x-w/2} ${y+h}V${y+w*.3}Q${x-w/2} ${y} ${x-w*.2} ${y}H${x+w*.2}Q${x+w/2} ${y} ${x+w/2} ${y+w*.3}V${y+h}Z" fill="url(#${g})" stroke="#24020e" stroke-width="${k?2:1.4}"/><path d="M${x-w/2+3} ${y+w*.3}Q${x-w/2+3} ${y+2.4} ${x-w*.2} ${y+2.4}H${x+w*.2}Q${x+w/2-3} ${y+2.4} ${x+w/2-3} ${y+w*.3}" fill="none" stroke="#ffb0d8" stroke-width="${k?2.2:1.4}" stroke-linecap="round" opacity=".9"/><path d="M${x-w*.32} ${y+h}V${y+w*.36}Q${x-w*.32} ${y+w*.2} ${x-w*.16} ${y+w*.2}H${x+w*.16}Q${x+w*.32} ${y+w*.2} ${x+w*.32} ${y+w*.36}V${y+h}" fill="none" stroke="#24020e" stroke-width="1.3" opacity=".45"/>${k?`<circle cx="${x}" cy="${y+w*.42}" r="1.8" fill="#24020e" opacity=".5"/>`:''}`};
const PAW={mittens:[.29,.99,.33,'#a85f1e'],biscuit:[.05,.95,.2,'#8a5418'],boba:[.05,.95,.4,'#a87a3a'],frybo:[.07,.95,.4,'#9a1414'],bao:[.1,.91,.3,'#b88a3a'],bean:[.03,.97,.36,'#9a6a28'],berri:[.07,.94,.34,'#8a0a28'],mimi:[.13,.87,.42,'#7a5a78'],maki:[.11,.91,.28,'#8a7a50'],peachy:[.06,.94,.31,'#b0381c']};
const cheer=(k,x,yb,w,op,c)=>{const f=`x-${k}-back.png`,[iw,ih]=Z[f],h=w*ih/iw,[l,r,py,ol]=PAW[k],[c1,c2]=c,big=k=='mittens'?.9:1,[g,gd]=(()=>{const i='pw'+uid++;return[i,`<radialGradient id="${i}" cx=".42" cy=".25" r=".85"><stop stop-color="${c2}"/><stop offset=".55" stop-color="${c1}"/><stop offset="1" stop-color="${ol}"/></radialGradient>`]})();const[fd,fid]=vol(op.d||0,op.lc,op.sc,op.la,op.sa,op.ol||.75);
const paw=(u,q)=>{const X=x-w/2+u*w,Y=yb-h+py*h,rx=w*.088*big,ry=w*.15*big;return`<ellipse cx="${X}" cy="${Y}" rx="${rx}" ry="${ry}" transform="rotate(${q*24} ${X} ${Y+ry})" fill="url(#${g})" stroke="${ol}" stroke-width="${w*.016}"/>`};
return thing(f,x,yb,w,op)};
const far={lc:'#ffd8ff',sc:'#2a0650',la:1,sa:.75,d:0,shadow:0,ol:.5};
const CO={bao:['#f3e6d2','#fff'],bean:['#d9b07c','#f6dcb0'],mimi:['#cfc8dc','#fff'],maki:['#f4efe4','#fff'],berri:['#ee4060','#ff9aa8'],panko:['#34304a','#6a6488'],mochi:['#f6e4e8','#fff'],peachy:['#fa9a78','#ffd0b8'],mittens:['#dd9450','#ffcf98'],biscuit:['#c98a4c','#f4c890'],boba:['#e8cfa4','#fff4dc'],frybo:['#f0564a','#ff9c90']};
[['bao',64,29,[1,-1]],['bean',101,28,[0,2]],['berri',138,25,[-1,1]],['mimi',179,27,[1,0]],['maki',216,25,[0,-1]],['peachy',254,26,[1,-1]]].forEach(([k,x,w,sp])=>o+=cheer(k,x,161,w,far,CO[k],sp)+seat(x,150,33,34,0));
o+=rect(0,152,318,60,[[0,'#1e0618',0],[1,'#1e0618',.75]]);
const near={lc:'#ffe0ff',sc:'#3a0a5a',la:1,sa:.5,d:0,shadow:0};
const kern=(x,y,q,i)=>`<circle cx="${x}" cy="${y}" r="${q}" fill="${i%3?'#fff6cc':'#ffe07a'}" stroke="#8a5210" stroke-width="${q*.24}"/><circle cx="${x+q*.5}" cy="${y+q*.35}" r="${q*.62}" fill="${i%3?'#fff6cc':'#ffe07a'}" stroke="#8a5210" stroke-width="${q*.2}"/><circle cx="${x-q*.25}" cy="${y-q*.3}" r="${q*.34}" fill="#fff"/>`;
// the popcorn goes up with the hands
const pop=(x,y,k)=>`<g transform="translate(${x} ${y}) scale(${k})"><path d="M-14 0L-10 27H10L14 0Z" fill="#fff" stroke="#2a0f18" stroke-width="2"/><path d="M-9 0L-6.5 27H-2.5L-3.5 0ZM4 0L3 27H7L10 0Z" fill="#f0243f"/>${[[-11,-1],[-5,-3],[1,-2],[7,-3],[12,0],[-8,-7],[-1,-9],[6,-8]].map(([a,b],i)=>kern(a,b,4,i)).join('')}</g>`;
o+=cheer('biscuit',103,210,50,near,CO.biscuit,[2,-1])+seat(103,191,56,66,1)+cheer('boba',215,212,42,near,CO.boba,[-1,2])+seat(215,191,56,66,1);
o+=cheer('mittens',39,216,54,near,CO.mittens,[-7,2])+seat(37,193,64,66,1)+cheer('frybo',279,216,48,near,CO.frybo,[0,-3])+seat(281,193,64,66,1);
o+=pop(159,181,.95)+[[150,164,3.4],[166,158,3.6],[157,149,3],[174,168,3],[143,154,2.6],[179,150,2.6],[163,140,2.4]].map(([x,y,q],i)=>kern(x,y,q,i)).join('');
o+=rect(0,205,318,45,[[0,'#14040f',0],[1,'#14040f',.8]])+motes(12,60,260,122,150,'#ffc8ff',.8);
return o+btn('$0.99','ONE-TIME PURCHASE','#9c4d06','',1)};
// ---------------------------------------------------------------- the campfire: a clearing, the squad all round the fire
const DAYS=[['1','coin-0.png','200',1],['2','gem-0.png','30',1],['3','pet-common-tile.png','Common',2],['4','coin-3.png','500'],['5','gem-0.png','60'],['6','pet-rare-tile.png','Rare'],['7','pet-epic-grow.png','Epic',3]];
S.streak0=()=>S.streak(1);S.streak=(out)=>{const fx=159,fy=182;let o=rect(0,0,318,250,out?[[0,'#081a5a'],[.3,'#1a4aa8'],[.55,'#3a7ad0'],[1,'#0a1440']]:[[0,'#0c0a48'],[.3,'#2a1a8a'],[.55,'#6a2a9a'],[1,'#120830']]);
for(let i=0;i<50;i++)o+=`<circle cx="${rr(0,318)}" cy="${rr(0,62)}" r="${rr(.4,1.1)}" fill="#fff" opacity="${rr(.5,1)}"/>`;o+=star(204,18,4.5)+star(150,14,3);
o+=glow(284,28,60,'#fff0b0',.75)+(()=>{const i='mo'+uid++;return`<radialGradient id="${i}" cx=".38" cy=".34"><stop stop-color="#fffdf0"/><stop offset=".7" stop-color="#ffeebc"/><stop offset="1" stop-color="#e0bf80"/></radialGradient><circle cx="284" cy="28" r="14" fill="url(#${i})"/><circle cx="279" cy="24" r="2.8" fill="#e8cd90" opacity=".7"/><circle cx="289" cy="33" r="2" fill="#e8cd90" opacity=".7"/>`})();
// the wood behind: the game's painted trees, at night, the fire on their trunks
{const W=640,m='nf'+uid++;o+=`<linearGradient id="${m}g" x1="0" y1="0" x2="0" y2="1"><stop offset=".27" stop-color="#fff" stop-opacity="0"/><stop offset=".37" stop-color="#fff"/></linearGradient><mask id="${m}"><rect x="-150" y="-34" width="${W}" height="${W*.46}" fill="url(#${m}g)"/></mask><g mask="url(#${m})" style="isolation:isolate">${im('src/forest-sunny-0.jpg',-150,-34,W,W*.46,'filter="url(#sat)"')}${rect(0,0,318,250,out?[[0,'#2a5ae0'],[.5,'#3a78e8'],[.72,'#2a58b8'],[1,'#0a1440']]:[[0,'#3a2ad0'],[.5,'#5a3ad8'],[.72,'#5a2a9a'],[1,'#1a0c3a']],'style="mix-blend-mode:multiply"')}${out?glow(250,60,190,'#9ad0ff',.5,'screen',110):glow(fx,140,150,'#ff8a2a',.95,'soft-light',95)+glow(fx,140,150,'#ff8a2a',.95,'soft-light',95)+glow(fx,146,120,'#ff7a1a',.55,'screen',60)}</g>`}
// mist between the trees
o+=`<ellipse cx="60" cy="142" rx="90" ry="7" fill="#b08aff" opacity=".25" filter="url(#b6)"/><ellipse cx="270" cy="140" rx="90" ry="7" fill="#b08aff" opacity=".25" filter="url(#b6)"/>`;
// the clearing's floor: earth lit in rings round the fire
{const i='gd'+uid++;o+=`<radialGradient id="${i}" gradientUnits="userSpaceOnUse" cx="0" cy="0" r="190">${out?'<stop stop-color="#7aa8e8"/><stop offset=".3" stop-color="#4a78c8"/><stop offset=".65" stop-color="#26489a"/><stop offset="1" stop-color="#0a1440"/>':'<stop stop-color="#ffe08a"/><stop offset=".16" stop-color="#ffa83a"/><stop offset=".38" stop-color="#b8582a"/><stop offset=".68" stop-color="#5a2478"/><stop offset="1" stop-color="#1a0c3a"/>'}</radialGradient><g transform="translate(${fx} ${fy}) scale(1 .42)"><ellipse rx="215" ry="175" cy="22" fill="url(#${i})"/></g>`}
// pebbles and leaves on it, smaller further off
for(let k=0;k<46;k++){const y=rr(146,248),q=(y-130)/110,x=rr(0,318);o+=`<ellipse cx="${x}" cy="${y}" rx="${1+q*2.6}" ry="${.5+q*1.1}" fill="${(out?['#0a1a4a','#8ab8f0','#1a3a7a']:['#2a1038','#d8803a','#5a2a3a'])[k%3]}" opacity=".55"/>`}
// the tent: two lit faces, a glow inside
{const[g1,d1]=lg(out?[[0,'#d88a78'],[1,'#7a4a78']]:[[0,'#ffb04a'],[1,'#e0482a']]),[g2,d2]=lg(out?[[0,'#54407a'],[1,'#2a2458']]:[[0,'#8a2a4a'],[1,'#4a1444']]),[g3,d3]=lg(out?[[0,'#1a2050'],[1,'#0c1030']]:[[0,'#fff0a0'],[1,'#ffb03a']]);o+=d1+d2+d3+sh(262,158,48,6,.6)+`<path d="M258 98L304 108L316 152L286 158Z" fill="url(#${g2})" stroke="#24081e" stroke-width="1.6" stroke-linejoin="round"/><path d="M258 98L222 153L286 158Z" fill="url(#${g1})" stroke="#24081e" stroke-width="1.6" stroke-linejoin="round"/><path d="M257 108L240 154L268 156Z" fill="url(#${g3})" stroke="#24081e" stroke-width="1.2"/><path d="M257 108L246 154.5L240 154Z" fill="${out?'#5a4a88':'#ff7a3a'}"/><path d="M258 98L222 153" stroke="#fff0b0" stroke-width="1.6" opacity=".8"/><path d="M222 153L214 158M316 152L322 156M286 158L292 164" stroke="#24081e" stroke-width="1.4"/>`+(out?'':glow(255,140,34,'#ffd060',.7))}
// a log on its side round the fire: a lit top, its cut end
const log=(x,y,l,a,t=11)=>{const[g,d]=lg(out?[[0,'#a8c0e8'],[.3,'#6a5a7a'],[1,'#1a1838']]:[[0,'#ffb05a'],[.3,'#b0602a'],[1,'#3a1424']]);return d+`<g transform="rotate(${a} ${x} ${y})">${sh(x,y+t*.65,l*.55,5,.6)}<rect x="${x-l/2}" y="${y-t/2}" width="${l}" height="${t}" rx="${t/2}" fill="url(#${g})" stroke="#24081e" stroke-width="1.6"/><path d="M${x-l*.35} ${y-1}h${l*.3}M${x+l*.02} ${y+2}h${l*.25}" stroke="#24081e" stroke-width="1" opacity=".5" stroke-linecap="round"/><ellipse cx="${x+l/2-3}" cy="${y}" rx="3.6" ry="${t/2-.8}" fill="#ffd08a" stroke="#24081e" stroke-width="1.3"/><ellipse cx="${x+l/2-3}" cy="${y}" rx="1.6" ry="${t/4}" fill="none" stroke="#a8602a" stroke-width="1"/></g>`};
// far side of the ring: small, facing us and the fire, lit from the front
const sd=out?'sad':'fire',face={...(out?{lc:'#cfe8ff',sc:'#0a1a6a'}:{lc:'#ffe08a',sc:'#3a0c4a'}),la:.9,sa:.5,sc2:'#14062a',ca:.6,len:-.35};
o+=sh(101,158,13,3,.5)+sh(126,154,11,2.6,.5)+sh(206,158,11,2.6,.5);
o+=thing(`x-mallow-${sd}.png`,101,158,31,{...face,d:1,cast:.35})+thing(`x-bao-${sd}.png`,126,154,25,{...face,d:1,cast:.12})+thing(`x-choco-${sd}.png`,206,158,26,{...face,d:-1,cast:-.35});
// the near-side pair at the left and right, three-quarter on, with long shadows running away from the fire
const side={...(out?{lc:'#cfe8ff',sc:'#0a1a6a',sa:.6}:{lc:'#ffd05a',sc:'#240a4a',sa:.85}),la:1,sc2:'#10041e',ca:.7,len:.12};
o+=sh(72,186,20,4.4,.55)+sh(246,186,17,4,.55);
o+=thing(`x-bean-${sd}.png`,72,186,46,{...side,d:1,cast:1.1})+thing(`x-frybo-${sd}.png`,246,186,40,{...side,d:-1,cast:-1.1});
// the fire: embers, crossed logs, ring of stones, flames in soft layers
o+=(out?'':glow(fx,fy-4,95,'#ff9a2a',.9,'screen',36))+sh(fx,fy+3,36,9,.55,'#24060a');
const st=(x,y,r)=>{const i='st'+uid++,t=x<fx-4?.8:x>fx+4?.2:.5;return`<radialGradient id="${i}" cx="${t}" cy="${y<fy?.85:.12}" r=".95">${out?'<stop stop-color="#d8ecff"/><stop offset=".45" stop-color="#7a90c0"/><stop offset="1" stop-color="#1e2a5a"/>':'<stop stop-color="#ffd08a"/><stop offset=".45" stop-color="#9a6a7a"/><stop offset="1" stop-color="#34184a"/>'}</radialGradient><ellipse cx="${x}" cy="${y}" rx="${r}" ry="${r*.74}" fill="url(#${i})" stroke="#1c0820" stroke-width="1.4"/>`};
const ring=(a0,a1,n)=>Array.from({length:n},(_,k)=>{const a=(a0+(a1-a0)*k/(n-1))*Math.PI/180;return st(fx+31*Math.cos(a),fy+3+10.5*Math.sin(a),5.6+1.6*Math.sin(a)+rr(-.4,.6))}).join('');
o+=ring(180,360,7)+`<ellipse cx="${fx}" cy="${fy+2}" rx="25" ry="7.5" fill="${out?'#1c1c34':'#ff5a1a'}"/><ellipse cx="${fx}" cy="${fy+1}" rx="18" ry="5" fill="${out?'#4a4a66':'#ffd84a'}"/>`;
const stick=(x1,y1,x2,y2)=>`<path d="M${x1} ${y1}L${x2} ${y2}" stroke="#1c0820" stroke-width="9.4" stroke-linecap="round"/><path d="M${x1} ${y1}L${x2} ${y2}" stroke="${out?'#34283a':'#6a3020'}" stroke-width="6.8" stroke-linecap="round"/><path d="M${x1} ${y1-1.8}L${x2} ${y2-1.8}" stroke="${out?'#7a86b0':'#ffa040'}" stroke-width="${out?1.4:2}" stroke-linecap="round"/>`;
o+=stick(fx-24,fy+3,fx+4,fy-20)+stick(fx+24,fy+3,fx-4,fy-20)+stick(fx-12,fy+7,fx+3,fy-19)+stick(fx+13,fy+7,fx-2,fy-19);
const fl=(id,c0,c1,c2,k,dx=0,b=0,op=1)=>{const[g,d]=lg([[0,c0],[.5,c1],[1,c2]]);return d+`<g transform="translate(${fx+dx} ${fy+3}) scale(${k})" opacity="${op}" ${b?`filter="url(#b${b})"`:''}><path d="M3 -84C6 -66 17 -60 20 -46C24 -52 24 -58 22 -64C34 -52 36 -36 33 -22C30 -6 16 2 0 2C-17 2 -31 -7 -33 -24C-35 -38 -27 -46 -25 -58C-20 -54 -17 -48 -16 -43C-8 -54 4 -64 3 -84Z" fill="url(#${g})"/></g>`};
if(out){for(const[x,y]of[[-9,0],[2,-3],[10,1],[-2,3],[5,5]])o+=glow(fx+x,fy+y,6,'#ff6a2a',.9)+`<circle cx="${fx+x}" cy="${fy+y}" r="1.5" fill="#ffb06a"/>`;o+=`<g fill="none" stroke-linecap="round"><path d="M${fx-2} ${fy-20}q-13 -13 0 -26t-2 -26" stroke="#e0ecff" stroke-width="11" opacity=".4" filter="url(#b2)"/><path d="M${fx+4} ${fy-20}q12 -10 2 -21t5 -22" stroke="#fff" stroke-width="5" opacity=".5" filter="url(#b2)"/></g>`+''}else o+=fl(0,'#ff3a1a','#ff5a1a','#ff8a1a',.98,0,2,.8)+fl(1,'#ff4a1a','#ff7a1a','#ffa82a',.86)+fl(2,'#ff9a1a','#ffc02a','#ffe05a',.63,1,1)+fl(3,'#ffe05a','#fff2a0','#fffde0',.42,0,1);
if(!out)o+=glow(fx,fy-26,60,'#ffb83a',.75);o+=ring(0,180,8);
// sparks and smoke going up between the lanterns
o+=`<path d="M${fx} 112Q${fx+14} 92 ${fx-2} 74T${fx+8} 34" fill="none" stroke="#c8a0ff" stroke-width="13" opacity=".16" filter="url(#b6)"/>`;if(!out)for(let k=0;k<26;k++){const t=R(),x=fx+rr(-14,14)*(1+t*2.4),y=150-t*86;o+=`<circle cx="${x}" cy="${y}" r="${rr(.7,1.7)*(1-t*.5)}" fill="${k%3?'#ffb83a':'#fff0a0'}"/>`}
// the big trees the string hangs from
const trunk=(x,dir)=>{const[g,d]=lg(out?(dir>0?[[0,'#0a1030'],[.55,'#22305a'],[1,'#7aa0e0']]:[[0,'#7aa0e0'],[.45,'#22305a'],[1,'#0a1030']]):dir>0?[[0,'#1a0828'],[.55,'#4a1c3a'],[.76,'#a8502e'],[1,'#ffa040']]:[[0,'#ffa040'],[.24,'#a8502e'],[.45,'#4a1c3a'],[1,'#1a0828']],1,0);const X=a=>x+dir*a;return d+`<path d="M${X(-30)} -5H${X(17)}Q${X(12)} 50 ${X(14)} 110Q${X(15)} 150 ${X(33)} 168Q${X(20)} 167 ${X(15)} 176Q${X(8)} 170 ${X(2)} 181Q${X(-10)} 174 ${X(-30)} 184Z" fill="url(#${g})" stroke="#14041e" stroke-width="1.8"/><path d="M${X(9)} 0Q${X(5)} 60 ${X(9)} 128M${X(3)} 40Q${X(0)} 110 ${X(6)} 162M${X(12)} 104Q${X(11)} 134 ${X(16)} 156" stroke="#14041e" stroke-width="1.3" fill="none" opacity=".6"/>`};
o+=trunk(0,1)+trunk(318,-1);
// lanterns, lit from inside, throwing light
const ly=i=>46+13*Math.sin(Math.PI*(i+.5)/7);let p=`M4 42`;const lx=i=>32+i*42.4;DAYS.forEach((_,i)=>p+=`L${lx(i)} ${ly(i)}`);o+=`<path d="${p}L314 42" fill="none" stroke="#14041e" stroke-width="2.2"/><path d="${p}L314 42" fill="none" stroke="#b86a4a" stroke-width=".8" transform="translate(0 .7)"/>`;
// nearest us, their backs to the picture: big, dark, edged by the fire
const back={...(out?{lc:'#cfe8ff',sc:'#0a1a6a',sa:.55}:{lc:'#ffb43a',sc:'#1a0638',sa:.95}),la:1,sc2:'#0c0218',ca:.7,len:.1,ol:1};
o+=sh(34,243,25,5,.6)+sh(286,243,25,5,.6)+thing(`x-mittens-${out?'sad':'back'}.png`,34,244,56,{...back,d:1,cast:.9})+thing(`x-biscuit-${out?'sad':'back'}.png`,286,244,56,{...back,d:-1,cast:-.9});
if(out){for(let k=0;k<34;k++){const x=rr(0,330),y=rr(0,235),l=rr(6,12);o+=`<path d="M${x} ${y}l${-l*.28} ${l}" stroke="#cfe6ff" stroke-width=".9" stroke-linecap="round" opacity="${rr(.25,.6)}"/>`}}o+=rect(0,190,318,60,[[0,'#0c0218',0],[1,'#0c0218',.5]]);
return o+title('Daily Streak',out?'#050e38':'#7a1404')+btn(out?'CLAIM DAY 1':'CLAIM DAY 3',out?'FREE · 200 COINS':'FREE · COMMON CHEST','#17652f','',1)};
// ---------------------------------------------------------------- crystal cave: Jinni fills the jar
const xtal=(x,y,w,h,rot,[a,b,c],ol='#2a0b60',lw=1.1,op=1)=>{const t=w*.5,sh1=h*.24,[g1,d1]=lg([[0,'#ffffff'],[.3,a],[1,b]]),[g2,d2]=lg([[0,a],[.45,b],[1,c]]),[g3,d3]=lg([[0,b],[.5,c],[1,'#1c0450']]);const T=y-h,S=y-h+sh1;return d1+d2+d3+`<g transform="rotate(${rot} ${x} ${y})" opacity="${op}"><path d="M${x-t} ${y}V${S}L${x-w*.08} ${T}L${x+t} ${S+h*.05}V${y}Z" fill="url(#${g2})" stroke="${ol}" stroke-width="${lw*2}" stroke-linejoin="round"/><path d="M${x-t} ${y}V${S}L${x-w*.08} ${T}L${x-w*.2} ${S+h*.07}V${y}Z" fill="url(#${g1})"/><path d="M${x-w*.2} ${S+h*.07}L${x-w*.08} ${T}L${x+w*.24} ${S+h*.09}V${y}H${x-w*.2}Z" fill="url(#${g2})"/><path d="M${x+w*.24} ${S+h*.09}L${x-w*.08} ${T}L${x+t} ${S+h*.05}V${y}H${x+w*.24}Z" fill="url(#${g3})"/><path d="M${x-w*.2} ${y}V${S+h*.07}L${x-w*.08} ${T}M${x-w*.2} ${S+h*.07}L${x+w*.24} ${S+h*.09}L${x+t} ${S+h*.05}" fill="none" stroke="#fff" stroke-width="${lw*.6}" opacity=".7"/><path d="M${x-w*.36} ${S+h*.12}V${S+h*.42}" stroke="#fff" stroke-width="${Math.max(.8,w*.1)}" stroke-linecap="round" opacity=".95"/></g>`};
S.jar=()=>{const cx=172,cy=92;let o=rect(0,0,318,250,[[0,'#8a2af0'],[1,'#5a14c8']])+glow(cx,cy,150,'#ff9af0',1)+glow(cx,cy,95,'#fff0ff',1)+rays(cx,cy,230,'#ffffff',.55,18,0,360,8);
// a layer of the cave: a wall of rock with a hole in it, crystals growing from its rim toward the light
const layer=(rx,ry,n,w,h,rock,edge,pals,ol,lw,op,ybot=1)=>{const N=22,ph=rr(0,6),at=(k,q0)=>{const a=k/N*Math.PI*2,q=q0*(1+.07*Math.sin(a*5+ph)+.05*Math.sin(a*9+ph*2)+(k%2?.05:-.03));return[cx+rx*q*Math.cos(a),cy+ry*q*Math.sin(a)]};const P=q=>Array.from({length:N},(_,k)=>at(k,q)),A=P(1),B=P(1.26),C=P(1.7),D=P(2.6),pt=a=>a.map(v=>v.toFixed(1)).join(' '),p='M'+A.map(pt).join('L')+'Z',[g,d]=lg([[0,rock[0]],[1,rock[1]]]);
const list=[];for(let k=0;k<n;k++){const a0=(k+rr(-.25,.25))/n*Math.PI*2;if(!ybot&&Math.sin(a0)>.5)continue;const pal=pals[k%pals.length];for(const[da,q]of[[-.17,.62],[.16,.72],[0,1.1]]){const a=a0+da*1.1,x=cx+rx*1.1*Math.cos(a),y=cy+ry*1.1*Math.sin(a),l=h*q*rr(.85,1.2)+Math.hypot(rx*Math.cos(a),ry*Math.sin(a))*.1;list.push([x,y,Math.atan2(cx-x,-(cy-y))*180/Math.PI+da*95+rr(-6,6),l,w*(.65+q*.35),pal])}}
let c=list.map(([x,y,rot,l,ww,pal])=>xtal(x,y,ww,l,rot,pal,ol,lw,op)).join(''),f='';const tri=(a,b,e,o)=>f+=`<path d="M${pt(a)}L${pt(b)}L${pt(e)}Z" fill="${o>0?edge:'#12033f'}" opacity="${Math.abs(o)}"/>`;for(let k=0;k<N;k++){const m=(k+1)%N;tri(A[k],A[m],B[k],rr(.12,.34));tri(A[m],B[m],B[k],-rr(.05,.3));tri(B[k],B[m],C[m],k%2?rr(.05,.2):-rr(.1,.3));tri(B[k],C[m],C[k],-rr(.1,.4));tri(C[k],C[m],D[k],k%2?rr(.03,.1):-rr(.2,.45))}
return c+d+`<path fill-rule="evenodd" d="M-60 -60H378V310H-60Z${p}" fill="url(#${g})"/>${f}<path d="${p}" fill="none" stroke="${edge}" stroke-width="1.8" opacity=".9" stroke-linejoin="round"/>`};
const P1=[['#fff0ff','#f0b8ff','#c88af8'],['#f0fbff','#b0e4ff','#8ab0f8'],['#fff0fa','#ffb8e8','#e08af0']],P2=[['#f8e0ff','#c87aff','#7a2ae0'],['#ffe0f6','#ff7ad8','#b82ab0'],['#e0fbff','#62d8ff','#2a80e0']],P3=[['#ecd0ff','#a44cff','#5210c0'],['#ffd0f0','#ff4ac0','#a01090'],['#ccf8ff','#2ec8ff','#1060c8'],['#fff0c0','#ffc040','#d06a10']];
o+=layer(74,56,13,7,24,['#b46af8','#9a4af0'],'#ffe0ff',P1,'#b070f0',.35,.95);o+=glow(cx,cy,130,'#ffb0ff',.6);
o+=layer(104,78,11,11,36,['#7a2ae0','#6a1ad0'],'#ff9aff',P2,'#4a10a0',.6,1);o+=glow(cx,cy,150,'#ff7af0',.38);
o+=layer(138,100,10,16,50,['#3a0e98','#2a0878'],'#c86aff',P3,'#1c0450',.9,1,0);
o+=[[214,-8,20,52,172,P3[1]],[236,-8,15,36,190,P3[0]],[196,-8,13,30,158,P3[2]],[150,-10,14,30,186,P3[0]],[330,60,17,44,-104,P3[2]],[330,78,13,32,-84,P3[1]],[-8,92,17,40,100,P3[1]],[-8,110,13,30,82,P3[2]]].map(a=>xtal(...a,'#1c0450',1.1)).join('');
// a still pool of light down the middle, then ledges of gems, one below another
seed=17;const ledge=(y,dip,s,rows,tone,sh0)=>{const[g,d]=lg([[0,tone[0]],[1,tone[1]]]);let q=d+`<path d="M-10 ${y}Q80 ${y+dip} 160 ${y+dip*.8}T328 ${y-2}V260H-10Z" fill="url(#${g})" stroke="#1c0450" stroke-width="1.4"/>`;const Y=x=>y+dip*Math.sin(Math.max(0,Math.min(1,x/318))*Math.PI)*.85;for(let r=0;r<rows;r++)for(let x=-6+(r%2)*s*.4;x<326;x+=s*.74)q+=piece('gem',x+rr(-2,2),Y(x)+r*s*.5+rr(-2,2),s*rr(.85,1.12),rr(.72,.98));return q+rect(0,y+rows*s*.5-2,318,20,[[0,'#1c0450',0],[1,'#1c0450',sh0]])};
o+=ledge(158,8,15,2,['#7a2ae0','#4a12b0'],.55);
[[150,172,10,30,-8,P3[2]],[162,174,12,42,4,P3[1]],[174,173,9,26,14,P3[0]],[300,170,15,50,12,P3[1]],[312,172,13,36,24,P3[2]],[2,172,14,46,-14,P3[2]],[14,174,11,30,8,P3[0]]].forEach(a=>o+=glow(a[0],a[1]-a[3]*.5,a[3]*.6,a[5][1],.45)+xtal(a[0],a[1],a[2],a[3],a[4],a[5],'#1c0450',.9));
o+=ledge(181,6,18,2,['#6420c8','#360a90'],.6);o+=ledge(206,4,21,3,['#5216b0','#22066c'],.7);
// the jar
const J='M44 22H100V32C116 40 126 52 126 68V130Q126 148 108 148H36Q18 148 18 130V68C18 52 28 40 44 32Z';let g='';seed=11;for(let r=0;r<5;r++)for(let c=0;c<6;c++)g+=piece('gem',30+c*17.5+(r%2)*8-3,138-r*12.5+rr(-2,2)-(c==2||c==3?4:0),27);
const JO='M100 22V32C116 40 126 52 126 68V130Q126 148 108 148H36Q18 148 18 130V68C18 52 28 40 44 32V22',mg=lg([[0,'#4a18a8'],[1,'#a870f0']]),jt='translate(18 50) translate(72 148) scale(.9) translate(-72 -148)';
o+=mg[1]+`<g transform="${jt}">${sh(72,147,64,11,.75,'#12033f')}<clipPath id="jc"><path d="${J}"/></clipPath><g clip-path="url(#jc)"><rect width="140" height="150" fill="#ffd8ff" opacity=".32"/>${glow(72,104,80,'#ffffff',.65)}</g><ellipse cx="72" cy="22" rx="31" ry="8" fill="url(#${mg[0]})" stroke="#2a0b60" stroke-width="5"/><ellipse cx="72" cy="22" rx="31" ry="8" fill="none" stroke="#f3e0ff" stroke-width="2.2"/></g>`;
if(LAY=='bg')return o;if(LAY=='front')o='';
o+=`<g transform="${jt}"><clipPath id="jc2"><path d="${J}"/></clipPath><g clip-path="url(#jc2)"><rect width="140" height="150" fill="#c87aff" opacity=".1"/>${rect(14,0,30,150,[[0,'#fff',.55],[1,'#fff',0]],'',1,0)}${rect(104,0,26,150,[[0,'#5a14b8',0],[1,'#5a14b8',.55]],'',1,0)}</g><path d="${JO}" fill="none" stroke="#2a0b60" stroke-width="5.5"/><path d="${JO}" fill="none" stroke="#f3e0ff" stroke-width="2.4"/><path d="M30 66V112M30 120V126" stroke="#fff" stroke-width="6" stroke-linecap="round" opacity=".9"/><path d="M41 22A31 8 0 0 0 103 22" fill="none" stroke="#2a0b60" stroke-width="6.4" stroke-linecap="round"/><path d="M41 22A31 8 0 0 0 103 22" fill="none" stroke="#fbeeff" stroke-width="3" stroke-linecap="round"/></g>`;
o+=glow(256,66,58,'#ffffff',.75)+thing('x-jinni-gem.png',256,113,62,{lc:'#ffffff',sc:'#2a0a6e',d:-1,shadow:0,rot:-6});
o+=wood(170,118,138,62,2,'');
seed=23;for(let i=0;i<9;i++)o+=piece('gem',176+i*16+rr(-3,3),196+rr(-3,3),22,.85);for(let i=0;i<8;i++)o+=piece('gem',24+i*17+rr(-3,3),203+rr(-3,3),23,.85);
o+=xtal(24,256,18,40,10,P3[0],'#1c0450',1.1)+xtal(2,256,27,74,-10,P3[1],'#1c0450',1.2)+xtal(44,258,13,28,22,P3[2],'#1c0450',1)+xtal(292,256,18,40,-12,P3[0],'#1c0450',1.1)+xtal(316,256,27,72,10,P3[2],'#1c0450',1.2)+xtal(274,258,13,26,-22,P3[1],'#1c0450',1);
o+=`<g transform="rotate(-3 90 190)"><rect x="49" y="180" width="82" height="21" rx="5" fill="#fff3d0" stroke="#4a2208" stroke-width="1.8"/></g>`;
if(LAY=='front')return o+title('Gem Jar','#45107a');
return o+title('Gem Jar','#45107a')+btn('WATCH VIDEO','','#9c4d06')};
// the loot of a bundle, in the scene: chest on its spot, mounds with signs, amounts carved in the signs
const loot=(o,L)=>mound('gem',44,218,80,L.h,L.s)+mound('coin',274,218,80,L.h,L.s)+o.chest+(L.front||'')+label(43,210,o.g,-4)+label(275,210,o.k,4)+label(159,180,o.c,0,13);
S.starter=()=>{const L=620;let o=im('src/house28.jpg',-151,-22,L,L*1174/2630,'filter="url(#sat)"');
o+=glow(20,10,190,'#fff2a0',.85)+rays(10,-6,330,'#fffbd0',.6,9,8,82,7)+rect(0,130,318,120,[[0,'#ffe04a',0],[.4,'#a8ff3a',.35],[1,'#0a6a3a',.55]],'style="mix-blend-mode:soft-light"');
o+=rect(0,190,318,60,[[0,'#4fb82a',0],[.5,'#3aa02a',.9],[1,'#1f7a2a']]);
// path to the chest
o+=`<path d="M128 170Q159 160 190 170L236 250H82Z" fill="#ffd894"/><path d="M128 170Q120 200 82 250H98Q132 200 136 169Z" fill="#fff0c0" opacity=".7"/>`;
// bunting + balloons
let q='',B=['#ff4a7a','#ffc21a','#3ac8ff','#7a5aff','#3ad86a'];for(let i=0;i<13;i++){const x=i*26.5,y=58+14*Math.sin(Math.PI*((i%6.5)/6.5));q+=`<path d="M${x} ${y}h15l-7.5 14z" fill="${B[i%5]}" stroke="#4a2208" stroke-width="1.1"/>`}o+=q;
const bal=(x,y,c,xx,yy)=>`<path d="M${x} ${y+13}Q${x+4} ${(y+yy)/2} ${xx} ${yy}" fill="none" stroke="#fff" stroke-width="1.2"/><ellipse cx="${x}" cy="${y}" rx="11" ry="13.5" fill="${c}" stroke="#4a2208" stroke-width="1.5"/><ellipse cx="${x-4}" cy="${y-5}" rx="2.6" ry="4" fill="#fff" opacity=".85" transform="rotate(20 ${x-4} ${y-5})"/>`;
o+=bal(226,82,'#ff4a7a',238,140)+bal(246,70,'#ffc21a',240,140)+bal(290,86,'#7a5aff',280,140);
const l={lc:'#fffbd0',sc:'#5a3a9a',d:-1,sa:.55,sc2:'#0a3a1a',ca:.55};
o+=glow(159,140,92,'#fff0a0',.9)+rays(159,140,120,'#fff6c0',.6,14,180,360,9);
o+=thing('x-biscuit-yard.png',84,166,50,l)+thing('x-berri-yard.png',238,168,46,l)+thing('x-mittens-yard.png',36,180,62,l)+thing('x-pina-yard.png',284,180,44,l);
o+=loot({g:'500',k:'5,000',c:'Epic chest',chest:''},{h:40,s:23});
o+=roll('gem',[[96,196],[104,184]])+roll('coin',[[222,196],[214,184]]);
o+=grass(0,20,238,'#2f9a2a','#7ad83a',13)+grass(74,100,206,'#4fc02a','#8ae04a',8)+grass(222,250,206,'#4fc02a','#8ae04a',8)+grass(0,56,254,'#1f8a2a','#5ac83a',20)+grass(262,320,254,'#1f8a2a','#5ac83a',20);
[[8,232,'#ff6fb0'],[22,238,'#fff'],[50,240,'#ffb02a'],[270,240,'#fff'],[296,237,'#ff6fb0'],[310,231,'#b48aff']].forEach(a=>o+=flower(...a,3.4));o+=motes(10,20,300,60,170,'#fff6a0',1.2);
return o+''+btn('$1.99','','#17652f','$9.99')};
// a floor going back to a vanishing point: rows of tiles (or boards), nearer ones bigger
const floor=(y0,vx,vy,cols,rows,c1,c2,line,boards=0)=>{let o='';const Y=k=>y0+(256-y0)*Math.pow(k/rows,1.55),X=(u,y)=>vx+(u-vx)*(y-vy)/(256-vy);const HW=560,w=2*HW/cols;for(let r=0;r<rows;r++)for(let c=0;c<cols;c++){const a=vx-HW+c*w,b=a+w,p=Y(r),q=Y(r+1);o+=`<path d="M${X(a,p)} ${p}L${X(b,p)} ${p}L${X(b,q)} ${q}L${X(a,q)} ${q}Z" fill="${(boards?c:(r+c))%2?c1:c2}" stroke="${line}" stroke-width=".6"/>`}return o};
const awn=(x,y,w,h,n,a,b)=>{let o='';const s=w/n;for(let k=0;k<n;k++){const X=x+k*s,c=k%2?a:b,[g,d]=lg([[0,c],[1,k%2?'#a8102c':'#e8d8d0']]);o+=d+`<path d="M${X} ${y}H${X+s}V${y+h}Q${X+s/2} ${y+h+s*.55} ${X} ${y+h}Z" fill="url(#${g})" stroke="#4a1020" stroke-width="1.2"/>`}return o+`<rect x="${x-2}" y="${y-3}" width="${w+4}" height="5" rx="2.5" fill="#fff" opacity=".85" stroke="#4a1020" stroke-width="1"/>`};
const col=(bg,cast,L,name,oo)=>bg+glow(159,140,95,'#fff0a0',.85)+rays(159,140,125,'#fff6c0',.55,14,180,360,9)+cast+loot({g:'1,200',k:'10,000',c:'Legendary chest',chest:L},{h:42,s:23})+''+btn('$9.99','','#17652f','$24.99');
const bulb=(x,y,c)=>glow(x,y,9,c,.8)+`<circle cx="${x}" cy="${y}" r="2.1" fill="#fffbe0" stroke="${c}" stroke-width=".9"/>`;
// ---- Snack Shack: a diner at night, its neon on
S.snack=()=>{let o=rect(0,0,318,170,[[0,'#ff3a78'],[.55,'#ff7a4a'],[1,'#ffc04a']])+rays(159,80,260,'#fff0a0',.6,22,0,360,8);
for(let k=0;k<46;k++)o+=`<rect x="${rr(0,318)}" y="${rr(40,100)}" width="6" height="2.2" rx="1.1" fill="${['#ffe04a','#5ae0ff','#ffffff','#ff9ad8'][k%4]}" transform="rotate(${rr(0,180)} ${rr(0,318)} 70)" opacity=".8"/>`;
// the window hatch and shelves of shakes
const shake=(x,y,c)=>`<path d="M${x-5} ${y-14}L${x-3.4} ${y}H${x+3.4}L${x+5} ${y-14}Z" fill="${c}" stroke="#4a1020" stroke-width="1.1"/><path d="M${x-5.6} ${y-14}q-1 -6 5.6 -7t5.6 7Z" fill="#fff" stroke="#4a1020" stroke-width="1.1"/><circle cx="${x}" cy="${y-22}" r="2.2" fill="#f0143f" stroke="#4a1020" stroke-width=".8"/><path d="M${x+2} ${y-20}l3 -8" stroke="#3ac8ff" stroke-width="1.7" stroke-linecap="round"/>`;
for(const x0 of[8,232])o+=`<rect x="${x0}" y="104" width="78" height="5" rx="2" fill="#fff" stroke="#4a1020" stroke-width="1.2"/>`+[0,1,2,3].map(k=>shake(x0+11+k*19,104,['#ffb0d8','#b8783a','#b8f07a','#ffe07a'][(k+(x0>100?2:0))%4])).join('');
// neon sign
o+=glow(159,72,80,'#ff4ad0',.85,'screen',34)+`<rect x="99" y="53" width="120" height="31" rx="12" fill="#3a0c48" stroke="#1e0428" stroke-width="2"/><rect x="102.5" y="56.5" width="113" height="24" rx="9" fill="none" stroke="#5af0ff" stroke-width="2"/><rect x="102.5" y="56.5" width="113" height="24" rx="9" fill="none" stroke="#fff" stroke-width=".7"/>`+tx('SNACK SHACK',159,73.6,14.5,{c:'#fff',o:'#ff2ab0',w:3});
// counter with chrome edge, tiled front
o+=rect(0,126,318,34,[[0,'#3ae0d0'],[1,'#0a8a98']]);for(let x=0;x<318;x+=13)for(let y=0;y<3;y++)o+=`<rect x="${x}" y="${130+y*10}" width="12" height="9" rx="1.4" fill="${(x/13+y)%2?'#8af6ea':'#2ac8c0'}" opacity=".55"/>`;
o+=rect(-2,120,322,8,[[0,'#ffffff'],[.4,'#b8c8e0'],[1,'#6a7aa0']],'rx="2" stroke="#2a1838" stroke-width="1.2"');
o+=floor(156,159,96,32,6,'#ff3a4a','#fff6ee','#b8203a')+rect(0,156,318,94,[[0,'#ff7a3a',0],[1,'#6a0a4a',.5]],'style="mix-blend-mode:multiply"')+glow(159,196,150,'#ffe08a',.5,'screen',36);
// stools
for(const x of[64,262])o+=sh(x,166,10,2.5,.5)+`<path d="M${x} 140V165" stroke="#2a1838" stroke-width="5"/><path d="M${x} 140V165" stroke="#d8e4f4" stroke-width="2.6"/><ellipse cx="${x}" cy="139" rx="12" ry="4.6" fill="#f0243f" stroke="#2a1838" stroke-width="1.4"/><ellipse cx="${x-2}" cy="137.6" rx="7" ry="1.6" fill="#ff9aa8"/>`;
const l={lc:'#fff0b0',sc:'#6a0a5a',la:.9,sa:.5,sc2:'#3a0420',ca:.5,len:-.3};
o+='';const cast=thing('x-boba-col.png',88,168,36,{...l,d:1,cast:.5})+thing('x-peppi-col.png',236,170,50,{...l,d:-1,cast:-.5})+thing('x-bunbun-col.png',37,184,58,{...l,d:1,cast:.6})+thing('x-frybo-col.png',286,184,50,{...l,d:-1,cast:-.6});
const front=awn(-4,-2,326,9,16,'#f0243f','#fff');
return col(o+front,cast,thing('snack-legendary-grow.png',159,186,102,{...l,shadow:0,la:.6})+[[8,240,'#ff5ab0'],[310,240,'#3ac8ff']].map(([x,y,c])=>`<path d="M${x-9} ${y-5}l6 5-6 5ZM${x+9} ${y-5}l-6 5 6 5Z" fill="${c}" stroke="#4a1020" stroke-width="1.1"/><circle cx="${x}" cy="${y}" r="5.4" fill="${c}" stroke="#4a1020" stroke-width="1.2"/><path d="M${x-3} ${y-3}q3 3 0 6" stroke="#fff" stroke-width="1.6" fill="none"/>`).join(''),'','#8a0a3a')};
// ---- Fruit Patch: the orchard on a bright morning, its market stand
S.fruit=()=>{const W=600;let o=im('src/forest-sunny-2.jpg',-120,-14,W,W*.46,'filter="url(#sat)"');
o+=rect(0,0,318,90,[[0,'#1a9aff',.75],[1,'#8ae8ff',0]])+glow(36,60,170,'#fff6a0',.75)+rays(20,40,330,'#fffbd0',.45,10,-20,70,8);
for(const[x,y,w]of[[214,54,46],[40,60,40]])o+=`<g fill="#fff"><ellipse cx="${x}" cy="${y}" rx="${w/2}" ry="5"/><ellipse cx="${x-6}" cy="${y-5}" rx="${w/4}" ry="7"/><ellipse cx="${x+8}" cy="${y-4}" rx="${w/5}" ry="6"/></g>`;
const apple=(x,y,q,c)=>`<circle cx="${x}" cy="${y}" r="${q}" fill="${c}" stroke="#4a1a10" stroke-width=".9"/><circle cx="${x-q*.32}" cy="${y-q*.35}" r="${q*.28}" fill="#fff" opacity=".85"/><path d="M${x} ${y-q}q.5 -2.4 2.4 -3" stroke="#3a7a1a" stroke-width="1.3" fill="none"/>`;
o+=rect(0,150,318,100,[[0,'#7ae03a',0],[.2,'#5ac82a',.75],[1,'#14803a',1]])+`<path d="M112 160Q159 150 206 160L262 250H56Z" fill="#ffd894"/><path d="M112 160Q100 200 56 250H78Q116 204 124 158Z" fill="#fff0c8" opacity=".75"/>`;
// the stand: back board, posts, shelf of crates, awning, its sign
o+=sh(159,164,84,8,.5)+rect(80,74,158,88,[[0,'#8a4a1c'],[1,'#5a2a10']],'stroke="#3a1808" stroke-width="1.6"')+[88,226].map(x=>rect(x,62,6,102,[[0,'#e0a058'],[1,'#a8642c']],'stroke="#3a1808" stroke-width="1.2"',1,0)).join('');
const crate=(x,y,w,c)=>{let q='';for(let r=0;r<2;r++)for(let k=0;k<5-r;k++)q+=apple(x-w/2+5+k*(w-10)/4+r*3,y-13-r*5,4.6,c[(k+r)%c.length]);return q+`<rect x="${x-w/2}" y="${y-12}" width="${w}" height="12" rx="1.5" fill="#d8954c" stroke="#3a1808" stroke-width="1.2"/><path d="M${x-w/2+2} ${y-6}H${x+w/2-2}" stroke="#8a4a1c" stroke-width="1.1"/>`};
o+=`<rect x="84" y="120" width="150" height="6" rx="2" fill="#e8ac64" stroke="#3a1808" stroke-width="1.2"/>`+crate(108,120,34,['#f0243f','#ff5a4a'])+crate(210,120,34,['#ff9a1a','#ffc02a']);
const aw=(()=>{let q='';const n=10,x=70,w=178,s0=w/n;for(let k=0;k<n;k++){const X=x+k*s0,T=84+k*(150/n),t0=150/n,[g,d]=lg(k%2?[[0,'#ff5a6a'],[1,'#d0143a']]:[[0,'#ffffff'],[1,'#ffe4d8']]);q+=d+`<path d="M${T} 50H${T+t0}L${X+s0} 74Q${X+s0/2} 84 ${X} 74Z" fill="url(#${g})" stroke="#5a1020" stroke-width="1.1"/>`}return q})();
o+=sh(159,84,84,4,.45)+aw+wood(106,54,106,18,-1,tx('FRUIT PATCH',159,68,13.4,{w:3}),0);
o+=grass(0,96,162,'#3aa82a','#8ae83a',9)+grass(224,318,162,'#3aa82a','#8ae83a',9);
const l={lc:'#fffbd0',sc:'#3a2a8a',la:.9,sa:.5,sc2:'#083a1a',ca:.55,d:-1};
const cast=thing('x-melo-col.png',86,170,46,{...l})+thing('x-peachy-col.png',236,170,46,{...l})+thing('x-berri-col.png',36,184,56,{...l})+thing('x-pina-col.png',286,184,45,{...l});
const bf=(x,y,c)=>`<g transform="rotate(-18 ${x} ${y})" stroke="#3a1030" stroke-width=".9"><ellipse cx="${x-4}" cy="${y-2}" rx="4.4" ry="5.4" fill="${c}"/><ellipse cx="${x+4}" cy="${y-2}" rx="4.4" ry="5.4" fill="${c}"/><ellipse cx="${x-3}" cy="${y+4}" rx="3" ry="3.4" fill="${c}"/><ellipse cx="${x+3}" cy="${y+4}" rx="3" ry="3.4" fill="${c}"/><path d="M${x} ${y-4}V${y+6}" stroke-width="1.8"/></g>`;
return col(o,cast,thing('fruit-legendary-grow.png',159,186,108,{...l,la:.7,ca:.4})+grass(0,58,254,'#14803a','#4ac83a',18)+grass(262,320,254,'#14803a','#4ac83a',18)+[[10,234,'#ff6fb0'],[24,240,'#fff'],[296,240,'#ffb02a'],[310,233,'#fff']].map(a=>flower(...a,3.4)).join('')+bf(62,102,'#ff9ae0')+bf(262,104,'#6ad8ff'),'','#0e5a4a')};
// ---- Pet Shop: a sunny shop with a big round window, toys on the shelves
S.pet=()=>{let o=rect(0,0,318,165,[[0,'#ff9ac8'],[.6,'#ffc8a0'],[1,'#ffe6b0']]);for(let x=0;x<318;x+=26)o+=`<rect x="${x}" y="0" width="13" height="160" fill="#fff" opacity=".2"/>`;
const pw=(x,y,k,c,a=1,r=0)=>`<g transform="translate(${x} ${y}) rotate(${r}) scale(${k})" fill="${c}" opacity="${a}"><ellipse cy="3" rx="5" ry="4"/><circle cx="-5.4" cy="-2.4" r="2"/><circle cx="-2" cy="-5" r="2.2"/><circle cx="2" cy="-5" r="2.2"/><circle cx="5.4" cy="-2.4" r="2"/></g>`;
[[70,60],[112,104],[206,104],[250,58],[20,72],[300,82],[92,132],[228,134]].forEach(([x,y],k)=>o+=pw(x,y,1,'#ff6aa8',.45,k*23));
// the window and the light through it
o+=`<circle cx="159" cy="98" r="50" fill="#a8602c" stroke="#4a2208" stroke-width="2"/>`+(()=>{const i='pw'+uid++;return`<clipPath id="${i}"><circle cx="159" cy="98" r="44"/></clipPath><g clip-path="url(#${i})">${rect(110,50,100,100,[[0,'#3ab0ff'],[.6,'#a8f0ff'],[1,'#e8ffe0']])}<ellipse cx="132" cy="138" rx="40" ry="20" fill="#6ad84a"/><ellipse cx="190" cy="142" rx="44" ry="24" fill="#4ac03a"/><ellipse cx="136" cy="84" rx="13" ry="4.5" fill="#fff"/><ellipse cx="184" cy="92" rx="11" ry="4" fill="#fff"/></g>`})()+`<path d="M159 54V142M115 98H203" stroke="#4a2208" stroke-width="6.5"/><path d="M159 54V142M115 98H203" stroke="#c07a3c" stroke-width="4"/>`;
o+=rays(159,88,240,'#fffbe0',.5,18,0,360,8);
const cur=(x0,q)=>{const[g,d]=lg([[0,'#ff8ac0'],[.5,'#ff4a98'],[1,'#c81a68']],1,0);return d+`<path d="M${x0} 46Q${x0+q*4} 100 ${x0-q*20} 146L${x0-q*2} 150Q${x0+q*26} 110 ${x0+q*30} 46Z" fill="url(#${g})" stroke="#5a0a30" stroke-width="1.4" transform="translate(${q*-2} 0)"/>`};o+=cur(103,1)+cur(215,-1)+`<rect x="94" y="42" width="130" height="6" rx="3" fill="#ffd05a" stroke="#4a2208" stroke-width="1.4"/>`;
// shelves: food bags, a ball, a bone, a fish bowl
const shelf=(x,w)=>`<rect x="${x}" y="110" width="${w}" height="6" rx="2" fill="#d08a48" stroke="#4a2208" stroke-width="1.3"/><path d="M${x+3} 112H${x+w-3}" stroke="#ffd094" stroke-width="1.2"/>`,bag=(x,c,q)=>`<path d="M${x-9} 110V86Q${x} 81 ${x+9} 86V110Z" fill="${c}" stroke="#4a2208" stroke-width="1.3"/><circle cx="${x}" cy="98" r="6" fill="#fff"/>`+pw(x,98.6,.62,q);
o+=shelf(6,76)+shelf(236,76)+bag(20,'#4a8aff','#4a8aff')+bag(42,'#ff9a2a','#ff7a1a')+`<circle cx="66" cy="101" r="9" fill="#ff4a6a" stroke="#4a2208" stroke-width="1.3"/><path d="M58 98Q66 106 74 98" stroke="#fff" stroke-width="2.4" fill="none"/>`;
o+=`<path d="M244 90Q238 110 246 110H270Q278 110 272 90Z" fill="#a8f0ff" fill-opacity=".85" stroke="#1a5a8a" stroke-width="1.4"/><path d="M252 101q5 -5 10 0q-5 5 -10 0l-4 -3v6Z" fill="#ff8a1a" stroke="#7a3208" stroke-width=".9"/><ellipse cx="258" cy="90" rx="14" ry="2.6" fill="#e8ffff" stroke="#1a5a8a" stroke-width="1.2"/>`+bag(294,'#7a5aff','#7a5aff');
o+=floor(152,159,80,40,1,'#e8a058','#d88a44','#8a4a1c',1)+rect(0,152,318,98,[[0,'#ffb04a',0],[1,'#7a2a4a',.55]],'style="mix-blend-mode:multiply"')+`<rect x="0" y="148" width="318" height="6" fill="#fff4e4" stroke="#8a4a1c" stroke-width="1"/>`;
const[rg,rd]=lg([[0,'#ff8ac8'],[1,'#e83a90']]);o+=rd+sh(159,198,138,22,.35)+`<ellipse cx="159" cy="194" rx="136" ry="25" fill="url(#${rg})" stroke="#8a1450" stroke-width="1.8"/><ellipse cx="159" cy="194" rx="126" ry="21" fill="none" stroke="#fff" stroke-width="1.6" stroke-dasharray="7 5" opacity=".85"/>`+glow(159,190,120,'#fff0c0',.45,'screen',26);
const l={lc:'#fffbe0',sc:'#7a1a6a',la:.9,sa:.48,sc2:'#5a0a30',ca:.5,len:-.3};
const cast=thing('x-clover-col.png',90,168,33,{...l,d:1,cast:.5})+thing('x-puddles-col.png',232,170,36,{...l,d:-1,cast:-.5})+thing('x-mittens-col.png',38,184,54,{...l,d:1,cast:.6})+thing('x-biscuit-col.png',284,184,58,{...l,d:-1,cast:-.6});
o+=wood(110,52,98,18,1,tx('PET SHOP',152,66,13.6,{w:3})+pw(195,61.5,.95,'#fff0d0'),0);
const yarn=(x,y,c)=>sh(x,y+7,9,2.5,.5)+`<circle cx="${x}" cy="${y}" r="9" fill="${c}" stroke="#5a0a30" stroke-width="1.4"/><path d="M${x-8} ${y-2}Q${x} ${y-9} ${x+8} ${y-1}M${x-8} ${y+3}Q${x} ${y-4} ${x+7} ${y+5}M${x-4} ${y+8}Q${x-2} ${y-3} ${x+3} ${y-8}" stroke="#fff" stroke-width="1.2" fill="none" opacity=".75"/>`;
return col(o,cast,thing('pet-legendary-grow.png',159,186,98,{...l,shadow:0,la:.6})+yarn(12,239,'#3ac8ff')+yarn(306,239,'#ffb02a'),'','#8a1458')};
S.mega=()=>{const L=600;let o=im('src/vault.jpg',-136,-30,L,L*1080/2340,'filter="url(#sat)"');
const i='r'+uid++;o+=`<radialGradient id="${i}" gradientUnits="userSpaceOnUse" cx="162" cy="104" r="230"><stop offset=".326" stop-color="#8a2af0" stop-opacity="0"/><stop offset=".334" stop-color="#8a2af0" stop-opacity=".92"/><stop offset="1" stop-color="#5a1ae0" stop-opacity="1"/></radialGradient><rect width="318" height="250" fill="url(#${i})" style="mix-blend-mode:color"/><rect width="318" height="250" fill="url(#${i})" opacity=".55" style="mix-blend-mode:multiply"/>`;
o+=glow(158,106,150,'#ffc83a',.55)+glow(158,106,52,'#fffbd8',1)+rays(158,106,270,'#ffe88a',.6,18,0,360,8);
seed=31;for(let r=0;r<9;r++){const y=150+r*12.5,s=15+r*2.1;for(let x=-6+(r%2)*8;x<328;x+=s*.66){const mid=Math.abs(x-159)/159,yy=y-mid*mid*26*(1-r/11);o+=piece(x<105+rr(-26,26)?'gem':'coin',x+rr(-3,3),yy+rr(-3,3),s*rr(.88,1.12),rr(.62,.95))}
if(r==2){const l={lc:'#fff0a0',sc:'#5a1a9a',la:.9,sa:.55,shadow:0};o+=thing('x-peachy-gold.png',40,176,58,{...l,d:1,rot:-6})+thing('x-pina-gold.png',280,178,46,{...l,d:-1,rot:6})}
if(r==3){const l={lc:'#fff6c0',sc:'#6a1a7a',la:.4,sa:.45,shadow:0};o+=thing('x-mittens-gold.png',94,184,54,{...l,la:.9,d:1,rot:-5})}
if(r==4)o+=sh(146,198,58,9,.5,'#5a1a04');if(r==4){if(PART.v=='back')return o;if(PART.v=='front')o=''}}
o+=rect(0,185,318,65,[[0,'#5a1a04',0],[1,'#5a0a5a',.6]],'style="mix-blend-mode:multiply"');
o+=label(43,203,'2,800',-5)+label(275,203,'25,000',5)+label(159,180,'2× Legendary',0,13);
seed=5;for(let k=0;k<5;k++){o+=piece('gem',14+k*14,235+rr(-2,2),21,.85)+piece('coin',250+k*14,235+rr(-2,2),21,.85)}for(let k=0;k<7;k++)o+=piece('coin',116+k*15,205,16,.8);
[[62,72],[86,44],[236,60],[262,92],[30,104],[212,38],[116,30]].forEach(([x,y],k)=>o+=piece(k%2?'coin':'gem',x,y,rr(15,22),1,rr(-60,60)));
[[72,92,6],[250,44,5],[148,58,5],[190,150,6],[60,190,6],[290,196,6]].forEach(a=>o+=star(...a));o+=motes(26,10,308,30,190,'#ffe05a',1.3);
return o+''+btn('$19.99','','#17652f','$59.99')};
// ---------------------------------------------------------------- the Gems tab's packs (2026-12-26): six small scenes, 114 x 192, each what its pack
// is called, the gems lying in it, more of them the dearer it is. The app puts the name over the top, the amount's sign at y 128-152, the button at y 157-186
const G={};
// a heap lying on the ground, rows back to front: half(t) its half width at t (0 the top, 1 the foot), darker toward the foot
const gheap=(cx,yt,yb,half,s,{step=.42,sq=1,dark=.5,jit=1.6,kind='gem'}={})=>{let o='';const rows=Math.max(1,Math.round((yb-yt)/(s*step)));for(let r=0;r<=rows;r++){const t=r/rows,h=half(t),n=Math.max(1,Math.round(h*2/(s*.68))+1);const q=[];for(let i=0;i<n;i++)q.push(i);q.sort(()=>R()-.5);for(const i of q)o+=piece(kind,cx+(n>1?-h+2*h*i/(n-1):0)+rr(-jit,jit),yt+(yb-yt)*t+rr(-jit,jit)*.7,s*rr(.88,1.1),sq)}const i='gh'+uid++;return`<filter id="${i}" x="-10%" y="-10%" width="120%" height="120%" color-interpolation-filters="sRGB"><feFlood flood-color="#4a12b0" result="f"/><feComponentTransfer in="SourceAlpha" result="a"><feFuncA type="linear" slope="1"/></feComponentTransfer><feMorphology in="SourceAlpha" operator="dilate" radius=".9" result="fat"/><feFlood flood-color="${kind=='coin'?'#5a2404':'#2a0b60'}"/><feComposite in2="fat" operator="in" result="ln"/><feMerge><feMergeNode in="ln"/><feMergeNode in="SourceGraphic"/></feMerge></filter><g filter="url(#${i})">${o}</g>`+(dark?`<ellipse cx="${cx}" cy="${yb+s*.2}" rx="${half(1)+s*.4}" ry="${s*.7}" fill="${kind=='coin'?'#7a2a04':'#2a0870'}" opacity="${dark}" filter="url(#b2)" style="mix-blend-mode:multiply"/>`:'')};
const cover=(x,y,L,f,ar,ex='filter="url(#sat)"')=>im('src/'+f,x,y,L,L*ar,ex);
const bub=(x,y,r)=>`<circle cx="${x}" cy="${y}" r="${r}" fill="#d8fbff" fill-opacity=".28" stroke="#e8fdff" stroke-width="${Math.max(.6,r*.2)}"/><circle cx="${x-r*.35}" cy="${y-r*.35}" r="${r*.25}" fill="#fff"/>`;
const paw=(x,y,k,c,a=1)=>`<g transform="translate(${x} ${y}) scale(${k})" fill="${c}" opacity="${a}"><ellipse cy="3" rx="5" ry="4"/><circle cx="-5.4" cy="-2.4" r="2"/><circle cx="-2" cy="-5" r="2.2"/><circle cx="2" cy="-5" r="2.2"/><circle cx="5.4" cy="-2.4" r="2"/></g>`;
// ---- Handful: a stump in the wood, a few gems on it in a beam of sun
G.handful=()=>{let o=cover(-172,-22,400,'forest-sunny-0.jpg',.46)+rect(0,0,114,70,[[0,'#2aa8ff',.5],[1,'#8ae8ff',0]])+glow(16,8,110,'#fff2a0',.85);
o+=rect(0,104,114,88,[[0,'#8ae83a',0],[.18,'#5ac82a',.9],[1,'#14702a']])+rays(8,-10,210,'#fffbd0',.6,8,28,84,9);
o+=glow(57,92,54,'#fff6b0',.9);
{const[g,d]=lg([[0,'#6a3a18'],[.35,'#b87838'],[.65,'#8a5226'],[1,'#4a2410']],1,0),[t,e]=lg([[0,'#ffe2ac'],[1,'#e0a860']]);
o+=sh(57,127,44,8,.5,'#0a3a14')+d+e+`<path d="M25 97Q27 114 14 127Q26 124 31 129Q38 124 46 131Q56 125 67 131Q75 124 83 129Q89 123 100 126Q87 113 89 97Z" fill="url(#${g})" stroke="#2e1608" stroke-width="1.6" stroke-linejoin="round"/><path d="M36 106Q37 116 33 124M50 108Q49 118 51 126M66 108Q68 118 66 126M80 105Q80 116 85 122" stroke="#2e1608" stroke-width="1.1" fill="none" opacity=".55" stroke-linecap="round"/><ellipse cx="57" cy="97" rx="32" ry="10" fill="url(#${t})" stroke="#2e1608" stroke-width="1.6"/><ellipse cx="57" cy="97" rx="23" ry="6.8" fill="none" stroke="#b87838" stroke-width="1"/><ellipse cx="57" cy="97" rx="14" ry="4" fill="none" stroke="#b87838" stroke-width="1"/>`
+`<path d="M24 98Q30 108 39 106Q43 113 49 107Q40 106 30 101Z" fill="#6ad03a" stroke="#1f6a1a" stroke-width="1"/>`}
o+=sh(57,99,25,4,.45,'#3a1a08');const g=(n,x,y,s,r)=>`<g transform="translate(${x} ${y}) rotate(${r})">${im(`src/gem-${n}.png`,-s/2,-s/2,s,s)}</g>`;
o+=g(3,41,84,25,-12)+g(2,73,84,25,12)+sh(57,97,15,3,.55,'#3a1a08')+g(0,57,78,42,0)+g(7,36,93,20,-20)+g(5,79,93,20,16);
o+=`<path d="M12 118q-1 -9 7 -9t7 9Z" fill="#ff5a4a" stroke="#4a1208" stroke-width="1.1"/><path d="M16.4 118h5.4v7q-2.7 1.6 -5.4 0Z" fill="#fff4e0" stroke="#4a1208" stroke-width="1.1"/><circle cx="16.4" cy="113.4" r="1.3" fill="#fff"/><circle cx="21.6" cy="114.6" r="1.1" fill="#fff"/>`;
o+=grass(-2,30,136,'#2f9a2a','#7ad83a',10)+grass(86,118,136,'#2f9a2a','#7ad83a',10)+grass(-2,116,196,'#14702a','#3ab83a',17);
[[9,141,'#ff6fb0'],[104,139,'#fff'],[97,146,'#ffb02a'],[7,164,'#fff'],[107,166,'#ff6fb0']].forEach(a=>o+=flower(...a,2.8));
return o+star(82,56,5)+star(30,62,4)+star(64,46,3)+motes(9,8,106,40,120,'#fff6a0',1)};
// ---- Pouch: on the beach, its string undone
G.pouch=()=>{let o=rect(0,0,114,84,[[0,'#1a9af0'],[.6,'#6ad8ff'],[1,'#d8fbff']])+glow(28,30,80,'#fff6b0',.9)+rays(28,30,130,'#fffbe0',.45,14,0,360,9);
for(const[x,y,w]of[[84,40,34],[30,58,24]])o+=`<g fill="#fff"><ellipse cx="${x}" cy="${y}" rx="${w/2}" ry="4"/><ellipse cx="${x-5}" cy="${y-4}" rx="${w/4}" ry="5.6"/><ellipse cx="${x+6}" cy="${y-3}" rx="${w/5}" ry="4.6"/></g>`;
o+=rect(0,76,114,34,[[0,'#0a78c8'],[.5,'#1ab8d8'],[1,'#6af0e0']])+[[12,82,14],[60,80,18],[92,86,12],[34,90,16],[78,93,14]].map(([x,y,w])=>`<path d="M${x} ${y}q${w/4} -2 ${w/2} 0t${w/2} 0" stroke="#fff" stroke-width="1.1" fill="none" opacity=".75" stroke-linecap="round"/>`).join('');
{const[g,d]=lg([[0,'#fff0bc'],[.4,'#ffdc90'],[1,'#e09a4a']]);o+=d+`<path d="M-2 104Q30 94 60 101T116 97V196H-2Z" fill="#fff" opacity=".9"/><path d="M-2 108Q30 98 60 105T116 101V196H-2Z" fill="url(#${g})"/>`}
for(let k=0;k<40;k++)o+=`<circle cx="${rr(0,114)}" cy="${rr(110,190)}" r="${rr(.4,.9)}" fill="#b86a2a" opacity=".45"/>`;
// a palm leaning in from the right
o+=`<path d="M122 118Q104 84 101 40" fill="none" stroke="#3a1a08" stroke-width="10"/><path d="M122 118Q104 84 101 40" fill="none" stroke="#b8763a" stroke-width="7.4"/><path d="M122 118Q104 84 101 40" fill="none" stroke="#6a3a18" stroke-width="7.4" stroke-dasharray="1.2 5"/>`;
o+=[[-150,38],[-178,40],[-205,36],[-120,34],[-60,34],[-20,30],[150,30]].map(([a,l],k)=>{const t=a*Math.PI/180,x=101+l*Math.cos(t),y=36+l*Math.sin(t)*.7+8,mx=101+l*.55*Math.cos(t),my=36+l*.55*Math.sin(t)*.7-7;return`<path d="M101 37Q${mx} ${my-4} ${x} ${y}Q${mx+1} ${my+7} 101 37Z" fill="${k%2?'#3ac04a':'#1f9a3a'}" stroke="#0a4a20" stroke-width="1.2" stroke-linejoin="round"/>`}).join('')+`<circle cx="97" cy="40" r="3.6" fill="#8a4a1c" stroke="#3a1a08"/><circle cx="104" cy="41" r="3.6" fill="#a85f2a" stroke="#3a1a08"/>`;
o+=glow(54,82,56,'#fff6d0',.7)+sh(55,129,45,8,.5,'#6a3008');
// the pouch: its back rim, the gems, its front
const[g,d]=lg([[0,'#e08a48'],[.35,'#ffb878'],[.7,'#c8682c'],[1,'#7a3414']],1,0);o+=d+`<path d="M30 74Q24 64 33 66Q38 60 44 65Q50 59 57 64Q64 59 69 65Q76 61 79 67Q87 66 80 76Z" fill="#7a3414" stroke="#3a1408" stroke-width="1.6" stroke-linejoin="round"/>`;
o+=gheap(55,54,74,t=>4+17*Math.sqrt(t),19,{dark:.55});
o+=`<path d="M32 79Q3 98 14 121Q24 133 55 132Q86 133 97 121Q107 98 78 79Q55 87 32 79Z" fill="url(#${g})" stroke="#3a1408" stroke-width="1.8" stroke-linejoin="round"/><path d="M30 72Q34 78 40 74Q46 80 52 76Q58 81 64 76Q71 79 80 72Q83 78 78 82Q55 90 32 82Q27 78 30 72Z" fill="#ffc488" stroke="#3a1408" stroke-width="1.6" stroke-linejoin="round"/><path d="M31 83Q55 92 79 83" fill="none" stroke="#3a1408" stroke-width="6" stroke-linecap="round"/><path d="M31 83Q55 92 79 83" fill="none" stroke="#ffd23a" stroke-width="3.6" stroke-linecap="round"/><path d="M77 85Q88 90 85 101M74 87Q80 95 75 104" stroke="#3a1408" stroke-width="3.8" fill="none" stroke-linecap="round"/><path d="M77 85Q88 90 85 101M74 87Q80 95 75 104" stroke="#ffd23a" stroke-width="2" fill="none" stroke-linecap="round"/><path d="M19 107Q20 97 29 91" stroke="#fff0d0" stroke-width="3" fill="none" stroke-linecap="round" opacity=".8"/><path d="M42 92Q38 104 41 116M66 93Q68 104 65 118" stroke="#7a3414" stroke-width="1.2" fill="none" opacity=".5" stroke-linecap="round"/>`+paw(53,110,1.5,'#8a3c14',.75);
o+=roll('gem',[[14,128],[98,129],[86,133],[27,134]],18);
o+=`<g transform="translate(104 148) rotate(14)"><path d="M0 -7L2 -2 7 -2 3 1.4 5 7 0 3.6 -5 7 -3 1.4 -7 -2 -2 -2Z" fill="#ff7a5a" stroke="#8a2414" stroke-width="1.2" stroke-linejoin="round"/></g><g transform="translate(9 156)"><path d="M0 5Q-8 2 -6 -4Q0 -9 6 -4Q8 2 0 5Z" fill="#ffd0e0" stroke="#a03a5a" stroke-width="1.1"/><path d="M0 4V-6M-1 4L-4 -4M1 4L4 -4" stroke="#a03a5a" stroke-width=".8"/></g>`;
return o+star(32,58,4.5)+star(80,54,4)+star(56,44,3)};
// ---- Bag: a sack at the end of the mine, by lantern light
G.bag=()=>{let o=rect(0,0,114,192,[[0,'#ff7a2a'],[.45,'#ffb03a'],[1,'#c8402a']])+glow(57,66,70,'#ffe07a',1)+glow(57,62,40,'#fffbe0',1)+rays(57,66,110,'#fff6c0',.6,16,0,360,9);
// the rock, a hole through it
seed=41;{const N=15,at=(k,q)=>{const a=k/N*Math.PI*2;return[57+(47+(k%2?3:-3))*q*Math.cos(a),76+(54+(k%3?3:-4))*q*Math.sin(a)]},P=q=>Array.from({length:N},(_,k)=>at(k,q)),A=P(1),B=P(1.3),C=P(2.6),pt=a=>a.map(v=>v.toFixed(1)).join(' ');const[g,d]=lg([[0,'#a84a5a'],[1,'#5a2050']]);let f='';for(let k=0;k<N;k++){const m=(k+1)%N;f+=`<path d="M${pt(A[k])}L${pt(A[m])}L${pt(B[k])}Z" fill="#ffb06a" opacity="${rr(.25,.6)}"/><path d="M${pt(A[m])}L${pt(B[m])}L${pt(B[k])}Z" fill="#1e0420" opacity="${rr(.05,.35)}"/><path d="M${pt(B[k])}L${pt(B[m])}L${pt(C[m])}Z" fill="${k%2?'#ff9a6a':'#14021a'}" opacity="${rr(.06,.24)}"/>`}
o+=d+`<path fill-rule="evenodd" d="M-20 -20H134V212H-20Z M${A.map(pt).join('L')}Z" fill="url(#${g})"/>${f}<path d="M${A.map(pt).join('L')}Z" fill="none" stroke="#ffc88a" stroke-width="1.4" opacity=".8"/>`}
const V=[['#f0d6ff','#b05cff','#5e18cc'],['#d2f8ff','#38ccff','#1668d0'],['#ffd6f0','#ff54c4','#aa1698']];
o+=[[6,34,9,26,112,V[1]],[4,44,8,20,84,V[2]],[108,58,9,26,-104,V[0]],[110,68,7,18,-76,V[1]]].map(a=>xtal(...a,'#1c0420',.8)).join('');
// the props
const beam=(x,y,w,h,v)=>{const[g,d]=lg(v?[[0,'#6a3818'],[.35,'#d8924c'],[1,'#7a4420']]:[[0,'#e8a45c'],[.4,'#b06a30'],[1,'#6a3818']],v?1:0,v?0:1);return d+`<rect x="${x}" y="${y}" width="${w}" height="${h}" rx="1.6" fill="url(#${g})" stroke="#2a1006" stroke-width="1.5"/>`};
o+=beam(9,30,9,100,1)+beam(96,30,9,100,1)+beam(3,24,108,11,0)+[[13.5,29.5],[100.5,29.5]].map(([x,y])=>`<circle cx="${x}" cy="${y}" r="1.7" fill="#ffe0a0" stroke="#2a1006" stroke-width=".8"/>`).join('')+`<path d="M28 31.5h20M66 28.5h22" stroke="#6a3818" stroke-width="1" opacity=".6"/>`;
// the floor and its rails
{const[g,d]=lg([[0,'#c8744a'],[.3,'#8a4438'],[1,'#2a0c2a']]);o+=d+`<path d="M-2 112Q57 104 116 112V196H-2Z" fill="url(#${g})"/>`;for(let k=0;k<6;k++){const y=116+k*k*2.3+k*4,w=26+k*13;o+=`<rect x="${57-w}" y="${y}" width="${2*w}" height="${2.6+k*.8}" rx="1" fill="#6a3818" stroke="#2a1006" stroke-width=".9"/>`}o+=`<path d="M41 112L-6 194M73 112L120 194" stroke="#2a1006" stroke-width="4.6"/><path d="M41 112L-6 194M73 112L120 194" stroke="#d8c8d8" stroke-width="2.4"/>`}
// the lantern
o+=`<g transform="translate(3 0)">`+glow(24,50,30,'#ffd84a',.95)+`<path d="M24 35V42" stroke="#2a1006" stroke-width="1.6"/><path d="M19 44H29L30.5 57H17.5Z" fill="#fff2a0" stroke="#2a1006" stroke-width="1.5"/><path d="M18.5 44Q24 38 29.5 44ZM17 57H31V60H17Z" fill="#b8641c" stroke="#2a1006" stroke-width="1.3"/><path d="M24 54q-3 -3 0 -7q3 4 0 7" fill="#ff8a1a"/></g>`;
// the sack
o+=glow(57,72,46,'#ffe8b0',.6)+sh(57,130,48,8,.65,'#1a0414');const[g,d]=lg([[0,'#c8a06a'],[.32,'#ffe6b4'],[.68,'#d8a868'],[1,'#7a4e2a']],1,0);
o+=d+`<ellipse cx="57" cy="74" rx="34" ry="9" fill="#5a3418" stroke="#2a1006" stroke-width="1.6"/>`+gheap(59,54,75,t=>5+22*Math.sqrt(t),20,{dark:.55});
o+=`<path d="M23 77Q6 102 13 124Q20 134 57 133Q94 134 101 124Q108 102 91 77Q57 92 23 77Z" fill="url(#${g})" stroke="#2a1006" stroke-width="1.8" stroke-linejoin="round"/><path d="M22 72Q20 80 24 82Q57 96 90 82Q94 80 92 72Q88 78 57 85Q26 78 22 72Z" fill="#fff0c8" stroke="#2a1006" stroke-width="1.6" stroke-linejoin="round"/><path d="M20 112Q18 100 26 90" stroke="#fffbe8" stroke-width="3" fill="none" stroke-linecap="round" opacity=".8"/><path d="M36 94Q33 108 36 124M82 92Q85 106 82 120" stroke="#8a5a2c" stroke-width="1.2" fill="none" opacity=".55" stroke-linecap="round"/>`;
o+=`<g transform="rotate(-7 60 110)"><rect x="46" y="98" width="28" height="24" rx="4" fill="#ff7a8a" stroke="#2a1006" stroke-width="1.4"/><rect x="48.6" y="100.6" width="22.8" height="18.8" rx="2.4" fill="none" stroke="#fff" stroke-width="1.1" stroke-dasharray="2.6 2"/></g>`+paw(60,110.5,1.15,'#fff');
o+=roll('gem',[[10,128],[104,129],[93,135],[20,135],[36,137]],18)+xtal(108,160,10,26,12,V[0],'#1c0420',.9)+xtal(4,164,10,28,-12,V[1],'#1c0420',.9);
return o+star(42,56,4)+star(84,60,4)+star(62,44,3.6)+motes(8,20,94,44,110,'#ffd07a',.9)};
// ---- Treasure: a chest on the sea's floor
G.treasure=()=>{let o=rect(0,0,114,192,[[0,'#5af0ff'],[.3,'#1aa8e8'],[.7,'#1462c0'],[1,'#0a2a78']])+glow(57,-6,90,'#ffffff',.9)+rays(57,-20,190,'#eaffff',.6,10,48,132,9);
o+=`<path d="M-4 118V78Q8 66 14 80Q22 60 32 82Q36 92 40 118ZM118 118V66Q108 58 102 74Q92 62 86 88L82 118Z" fill="#0e5ab0" opacity=".75"/>`;
const fish=(x,y,k,c,e)=>`<g transform="translate(${x} ${y}) scale(${k} ${Math.abs(k)})"><path d="M-6 0L-13 -5V5Z" fill="${e}" stroke="#2a1008" stroke-width="1.2" stroke-linejoin="round"/><ellipse rx="8" ry="5.4" fill="${c}" stroke="#2a1008" stroke-width="1.2"/><path d="M-1 -5Q1 0 -1 5" stroke="#fff" stroke-width="2.2" fill="none"/><circle cx="4.4" cy="-1" r="1.2" fill="#1a0808"/></g>`;
o+=fish(18,44,.8,'#ff9a2a','#ff6a1a')+fish(30,58,.6,'#ff9a2a','#ff6a1a')+fish(98,78,-.75,'#ffe03a','#ffb01a');
{const[g,d]=lg([[0,'#ffeeb8'],[.35,'#e8c080'],[1,'#5a5a98']]);o+=d+`<path d="M-2 112Q28 103 58 109T116 106V196H-2Z" fill="url(#${g})" stroke="#1a4a90" stroke-width="1"/>`}
const weed=(x,y,h,c,q)=>`<path d="M${x} ${y}Q${x-7*q} ${y-h*.3} ${x} ${y-h*.5}T${x} ${y-h}Q${x+7*q} ${y-h*.7} ${x+4*q} ${y-h*.45}T${x+5*q} ${y}Z" fill="${c}" stroke="#08503a" stroke-width="1.1" stroke-linejoin="round"/>`;
o+=weed(6,120,46,'#2ad08a',1)+weed(13,122,30,'#6af0a0',-1)+weed(106,118,44,'#2ad08a',-1)+weed(99,120,28,'#6af0a0',1);
const coral=(x,y,k,c)=>`<g transform="translate(${x} ${y}) scale(${k})"><path d="M0 0V-14M0 -6Q-9 -8 -9 -17M0 -9Q8 -11 8 -21M-9 -12Q-14 -14 -14 -19M8 -15Q13 -16 13 -21" fill="none" stroke="#6a0a3a" stroke-width="7" stroke-linecap="round"/><path d="M0 0V-14M0 -6Q-9 -8 -9 -17M0 -9Q8 -11 8 -21M-9 -12Q-14 -14 -14 -19M8 -15Q13 -16 13 -21" fill="none" stroke="${c}" stroke-width="4.6" stroke-linecap="round"/></g>`;
// the chest: its lid thrown back, the heap in it, its front
o+=glow(57,66,64,'#ffe8ff',.95)+sh(57,130,50,8,.55,'#0a1a5a');
const gold=(()=>{const[g,d]=lg([[0,'#fff6b0'],[.45,'#ffc42a'],[1,'#c06a0c']]);o+=d;return`url(#${g})`})(),[w1,d1]=lg([[0,'#a8562a'],[.5,'#8a3c1c'],[1,'#5a2010']]),[w2,d2]=lg([[0,'#4a1a10'],[1,'#7a3418']]);
o+=d1+d2+`<path d="M15 84L20 52Q22 40 35 40H79Q92 40 94 52L99 84Z" fill="url(#${w2})" stroke="#24080a" stroke-width="1.9" stroke-linejoin="round"/><path d="M15 84L20 52Q22 40 35 40H79Q92 40 94 52L99 84" fill="none" stroke="${gold}" stroke-width="4.4" transform="translate(57 62) scale(.955 .93) translate(-57 -62)"/><path d="M41 43L38 84M73 43L76 84" stroke="#24080a" stroke-width="5.4"/><path d="M41 43L38 84M73 43L76 84" stroke="${gold}" stroke-width="3.2"/>`;
o+=gheap(57,57,91,t=>9+29*Math.sqrt(t),20,{dark:.6});
o+=`<path d="M12 92H102L97 126Q96 131 91 131H23Q18 131 17 126Z" fill="url(#${w1})" stroke="#24080a" stroke-width="1.9" stroke-linejoin="round"/><path d="M16 104H98M17.5 116H96.5" stroke="#3a1008" stroke-width="1.2" opacity=".7"/><path d="M10 88H104V96H10Z" fill="${gold}" stroke="#24080a" stroke-width="1.7" stroke-linejoin="round"/><path d="M27 96H36L38 131H30ZM87 96H78L76 131H84Z" fill="${gold}" stroke="#24080a" stroke-width="1.5" stroke-linejoin="round"/><path d="M13 90.4H101" stroke="#fff" stroke-width="1.5" opacity=".8" stroke-linecap="round"/><path d="M48 90H66V104Q66 111 57 111Q48 111 48 104Z" fill="${gold}" stroke="#24080a" stroke-width="1.6"/><circle cx="57" cy="99" r="2.6" fill="#24080a"/><path d="M57 99V105.5" stroke="#24080a" stroke-width="2.4" stroke-linecap="round"/>`+[[31.5,101],[33.5,125],[82.5,101],[80.5,125]].map(([x,y])=>`<circle cx="${x}" cy="${y}" r="1.4" fill="#fffbe0" stroke="#8a4a0c" stroke-width=".6"/>`).join('');
o+=coral(12,134,.95,'#ff5aa8')+coral(103,133,.85,'#ff8a4a')+roll('gem',[[27,133],[90,134],[42,135],[74,136]],18);
o+=[[30,30,3],[34,22,2],[88,34,3.4],[84,24,2],[94,52,2.4],[14,70,2],[66,32,2.2]].map(a=>bub(...a)).join('')+rect(0,140,114,52,[[0,'#0a2a78',0],[1,'#0a1a60',.6]])+weed(4,196,40,'#1aa87a',1)+weed(110,196,42,'#1aa87a',-1);
return o+star(36,56,5)+star(80,60,4.4)+star(58,47,3.6)};
// ---- Vault: the round door open, the gems pouring out
G.vault=()=>{const L=372;let o=cover(57-L*.4975,72-L*.2135,L,'vault.jpg',1080/2340)+rect(0,0,114,192,[[0,'#ffb02a',0],[.45,'#ff8a1a',.12],[1,'#5a1a08',.75]],'style="mix-blend-mode:multiply"');
o+=glow(57,70,80,'#ffd84a',.75)+glow(57,64,40,'#fffbe0',1)+rays(57,66,170,'#fff0a0',.65,18,0,360,8);
seed=19;o+=gheap(57,52,96,t=>8+27*Math.sqrt(t),20,{dark:.35});
// the door's near rim, the gems over it, down to the floor
o+=gheap(57,98,150,t=>32+36*Math.pow(t,.8),22,{dark:0,step:.4});
o+=rect(0,120,114,72,[[0,'#3a0a80',0],[.6,'#2a0660',.55],[1,'#1a0440',.85]],'style="mix-blend-mode:multiply"');
seed=9;o+=gheap(57,170,196,t=>66,24,{dark:0})+rect(0,150,114,42,[[0,'#2a0660',.15],[1,'#1a0440',.6]],'style="mix-blend-mode:multiply"');
{const l={lc:'#fff0a0',sc:'#8a3a2a',la:.5,sa:.25,shadow:0};o+=thing('x-mittens-gold.png',21,130,38,{...l,d:1,rot:-5})+[[8,130],[22,133],[35,130]].map(([x,y])=>piece('gem',x,y,21)).join('')}
return o+star(36,46,5.4)+star(80,60,4.6)+star(60,42,4)+star(96,100,4)+motes(12,8,106,34,110,'#ffe05a',1)};
// ---- Mountain: a peak of gems over the clouds, Jinni behind it
G.mountain=()=>{let o=rect(0,0,114,192,[[0,'#1a0a78'],[.22,'#4a1ad0'],[.42,'#b03af0'],[.6,'#ff6ad0'],[.75,'#ffb08a'],[1,'#4a1a9a']]);
seed=5;for(let k=0;k<44;k++)o+=`<circle cx="${rr(0,114)}" cy="${rr(0,80)}" r="${rr(.35,1)}" fill="#fff" opacity="${rr(.5,1)}"/>`;
// the northern lights
o+=[['#4affd0',18,8],['#6ab0ff',30,-6],['#ff8af0',44,7]].map(([c,y,q])=>`<path d="M-6 ${y+q}Q28 ${y-12} 58 ${y}T122 ${y-q}" fill="none" stroke="${c}" stroke-width="13" opacity=".4" filter="url(#b6)" style="mix-blend-mode:screen"/>`).join('');
o+=glow(57,58,62,'#ffc8ff',.9)+glow(57,52,30,'#ffffff',1)+rays(57,54,150,'#ffe8ff',.42,18,0,360,8);
// far crystal peaks
const V=[['#e8ccff','#a864ff','#5a1ec8'],['#ccf4ff','#4ac4ff','#1a68d0'],['#ffd0f0','#ff62cc','#a81a9a']];
o+=[[6,120,24,62,-6,V[1]],[24,122,16,44,4,V[0]],[108,120,24,66,6,V[2]],[91,122,16,44,-5,V[1]]].map(a=>xtal(...a,'#2a0b60',1,.95)).join('');
const cloud=(x,y,w,a=1)=>`<g fill="#fff" opacity="${a}"><ellipse cx="${x}" cy="${y}" rx="${w/2}" ry="${w*.12}"/><ellipse cx="${x-w*.18}" cy="${y-w*.1}" rx="${w*.2}" ry="${w*.16}"/><ellipse cx="${x+w*.14}" cy="${y-w*.13}" rx="${w*.24}" ry="${w*.2}"/></g>`;
o+=cloud(10,116,46,.75)+cloud(104,112,44,.75);
o+=glow(24,74,26,'#ffffff',.6)+`<g transform="rotate(-12 25 98)"><image href="src/x-jinni-gem.png" x="7.5" y="42" width="34" height="${34*470/271}" filter="url(#b0)"/></g>`;
seed=23;o+=gheap(57,56,150,t=>3+55*Math.pow(t,.92),20,{dark:0,step:.4});
o+=rect(0,100,114,92,[[0,'#3a0a90',0],[.55,'#3a0a90',.5],[1,'#1e0660',.85]],'style="mix-blend-mode:multiply"');
seed=3;o+=gheap(57,170,196,t=>66,24,{dark:0})+rect(0,150,114,42,[[0,'#2a0660',.15],[1,'#1a0440',.6]],'style="mix-blend-mode:multiply"');
o+=`<g transform="translate(57 50)">${im('src/gem-0.png',-17,-19,34,38)}</g>`+[[44,64],[70,64],[57,70]].map(([x,y])=>piece('gem',x,y,20)).join('');
o+=cloud(4,138,44,.9)+cloud(112,140,46,.9);
return o+star(40,38,5.4)+star(74,34,4)+star(84,64,5)+star(32,112,4)+star(78,96,4)+motes(12,8,106,30,120,'#ffd8ff',.9)};
const packCard=k=>{seed=7;const c='c'+uid++,[fr,fd]=lg([[0,'#fff0b0'],[.25,'#f0b040'],[.7,'#c0761c'],[1,'#8a4a10']]);return`<rect x="2" y="7" width="120" height="203" rx="21" fill="#3a1500" opacity=".45" filter="url(#b2)"/><rect x="-1.5" y="-1.5" width="127" height="209" rx="22" fill="#5e3410"/>${fd}<rect width="124" height="202" rx="20.5" fill="url(#${fr})"/><rect x="3.4" y="3.4" width="117.2" height="195.2" rx="17.6" fill="#5e3410"/><g transform="translate(5 5)"><clipPath id="${c}"><rect width="114" height="192" rx="16"/></clipPath><g clip-path="url(#${c})" style="isolation:isolate">${G[k]()}<rect x=".8" y=".8" width="112.4" height="190.4" rx="15.4" fill="none" stroke="#fff" stroke-opacity=".4" stroke-width="1.3"/></g></g>`};
// ---------------------------------------------------------------- the Coins tab's packs (2026-12-27): as the Gems tab's, wider (180 x 192): the
// pot at the rainbow's end, a barrel on a pirate ship's deck, the gold vault. The name over the top, the amount's sign at y 124-150, the button at y 153-186
const M={};
const chp=(cx,yt,yb,half,s,o={})=>gheap(cx,yt,yb,half,s,{kind:'coin',dark:0,...o});
const goldg=(x2=0,y2=1)=>{const[g,d]=lg([[0,'#fff6b0'],[.45,'#ffc42a'],[1,'#c06a0c']],x2,y2);return[`url(#${g})`,d]};
const cld=(x,y,w,a=1)=>`<g fill="#fff" opacity="${a}"><ellipse cx="${x}" cy="${y}" rx="${w/2}" ry="${w*.12}"/><ellipse cx="${x-w*.18}" cy="${y-w*.1}" rx="${w*.2}" ry="${w*.16}"/><ellipse cx="${x+w*.14}" cy="${y-w*.13}" rx="${w*.24}" ry="${w*.2}"/></g>`;
// ---- Pot of Gold: a meadow, the rainbow coming down into the pot
M.pot=()=>{let o=rect(0,0,180,130,[[0,'#1a8af0'],[.55,'#6ad0ff'],[1,'#e0fbff']])+glow(150,14,90,'#fff6b0',.95)+rays(150,14,200,'#fffbe0',.4,16,60,230,8);
// the rainbow
o+=['#ff4a5a','#ff9a2a','#ffe03a','#4ad86a','#3aa8ff','#8a5aff'].map((c,k)=>{const r=100-k*6.2;return`<ellipse cx="6" cy="100" rx="${r-6}" ry="${r-14}" fill="none" stroke="${c}" stroke-width="6.6" opacity=".88"/>`}).join('');
o+=`<ellipse cx="6" cy="100" rx="97" ry="89" fill="none" stroke="#fff" stroke-width="1.6" opacity=".55"/>`;
o+=cld(30,46,52,.95)+cld(146,58,44,.95)+cld(100,32,26,.7);
// the hills, the meadow
const hill=(d,a,b)=>{const[g,dd]=lg([[0,a],[1,b]]);return`${dd}<path d="${d}" fill="url(#${g})" stroke="#1f7a2a" stroke-width="1.1"/>`};
o+=hill('M-4 104Q30 72 74 96T140 88T186 82V140H-4Z','#a8ec6a','#4ab83a');
o+=puff(22,88,30,'#4ac04a','#b0f07a','#1f7a34')+puff(163,84,34,'#3ab04a','#a0ea70','#1a6a30')+puff(146,90,22,'#4ac04a','#b0f07a','#1f7a34');
o+=hill('M-4 112Q44 98 92 106T184 104V196H-4Z','#9ae84a','#1a7a2e');
o+=glow(92,74,64,'#fff6b0',.85)+sh(92,128,52,9,.55,'#0a3a14');
// the pot: its back rim, the heap, its front
const ink='#06301e';{const[g,d]=[...(()=>{const i='pt'+uid++;return[i,`<radialGradient id="${i}" gradientUnits="userSpaceOnUse" cx="72" cy="84" r="72"><stop stop-color="#c8ffdc"/><stop offset=".22" stop-color="#4ae8a0"/><stop offset=".6" stop-color="#16b070"/><stop offset="1" stop-color="#07603e"/></radialGradient>`]})()],[G1,gd]=goldg(1,0);
o+=d+gd+`<ellipse cx="92" cy="76" rx="37" ry="8" fill="#063a26" stroke="${ink}" stroke-width="2"/>`+chp(92,48,78,t=>5+28*Math.sqrt(t),19);
o+=[-1,1].map(q=>`<path d="M${92+q*42} 88C${92+q*62} 84 ${92+q*62} 107 ${92+q*47} 104" fill="none" stroke="${ink}" stroke-width="7.6"/><path d="M${92+q*42} 88C${92+q*62} 84 ${92+q*62} 107 ${92+q*47} 104" fill="none" stroke="#ffc42a" stroke-width="4"/>`).join('');
o+=`<path d="M63 122L62 131H76L78 122ZM121 122L122 131H108L106 122Z" fill="#0f7a4c" stroke="${ink}" stroke-width="1.8" stroke-linejoin="round"/><path d="M56 80C38 90 38 110 50 121C58 129 74 130 92 130C110 130 126 129 134 121C146 110 146 90 128 80Q92 90 56 80Z" fill="url(#${g})" stroke="${ink}" stroke-width="2.1" stroke-linejoin="round"/>`
+`<path d="M42.5 97Q92 113 141.500 97L142 107Q92 124 42 107Z" fill="${G1}" stroke="${ink}" stroke-width="1.7" stroke-linejoin="round"/><path d="M45 99.500Q92 115 139 99.500" fill="none" stroke="#fff" stroke-width="1.2" opacity=".7"/>`
+`<path d="M53 72Q92 84 131 72Q136 76 131 81Q92 94 53 81Q48 76 53 72Z" fill="#22c080" stroke="${ink}" stroke-width="2" stroke-linejoin="round"/><path d="M57 77Q80 84 104 83.500" fill="none" stroke="#d8ffe8" stroke-width="2" stroke-linecap="round" opacity=".9"/>`
+im('src/coin-0.png',81,97.5,22,22)}
o+=roll('coin',[[46,130],[58,134],[126,134],[139,130],[32,127]],17);
// a squishy finding it
o+=thing('x-berri-yard.png',158,130,34,{d:1,lc:'#fffbd0',sc:'#1a5a3a',sc2:'#0a3a14'});
o+=grass(-2,30,140,'#2f9a2a','#7ad83a',10)+grass(148,184,142,'#2f9a2a','#7ad83a',10)+grass(-2,182,196,'#14702a','#3ab83a',17);
[[12,146,'#ff6fb0'],[168,148,'#fff'],[24,154,'#fff'],[158,158,'#ffb02a'],[8,168,'#ffb02a'],[172,172,'#ff6fb0']].forEach(a=>o+=flower(...a,2.8));
return o+star(66,52,5)+star(118,56,4.6)+star(92,40,4)+star(136,72,3.4)+motes(10,50,140,40,120,'#fff6a0',1)};
// ---- Pirate Barrel: on the ship's deck at sundown, the coins over its brim
M.barrel=()=>{let o=rect(0,0,180,110,[[0,'#5a2ac0'],[.35,'#e0509a'],[.68,'#ff9a5a'],[1,'#ffe27a']])+glow(48,74,80,'#fff0a0',1)+`<circle cx="48" cy="78" r="17" fill="#fffbe0"/>`+rays(48,78,190,'#fff6c0',.45,18,180,360,8);
o+=[[18,34,40],[136,26,46],[96,48,30]].map(([x,y,w])=>`<g opacity=".75">${cld(x,y,w).replace('#fff','#ffc8d8')}</g>`).join('');
o+=rect(0,84,180,36,[[0,'#ff9a6a'],[.3,'#c0508a'],[1,'#3a2a90']])+[[34,88,30],[60,92,22],[28,97,38],[132,90,22],[150,98,26],[100,95,18]].map(([x,y,w])=>`<path d="M${x-w/2} ${y}q${w/4} -2 ${w/2} 0t${w/2} 0" stroke="#fff0b0" stroke-width="1.3" fill="none" opacity=".8" stroke-linecap="round"/>`).join('');
// an island far off
o+=`<path d="M146 86Q160 74 178 84L184 88H142Z" fill="#7a3a80" opacity=".8"/>`;
const ink='#2a1006',W1=lg([[0,'#e8a45c'],[.45,'#b8702c'],[1,'#7a4018']]),W2=lg([[0,'#7a4018'],[.35,'#e0984c'],[1,'#8a4a1c']],1,0);
// the mast and its rope ladder, a furled corner of sail with the paw flag
o+=W1[1]+W2[1]+`<path d="M146 -6H162V118H144Z" fill="url(#${W2[0]})" stroke="${ink}" stroke-width="2"/><path d="M144 44H164V51H144Z" fill="#ffc42a" stroke="${ink}" stroke-width="1.5"/><path d="M164 -4L184 50M148 60L120 -6" stroke="${ink}" stroke-width="1.6"/>`;
o+=`<path d="M145 6Q118 0 92 8Q98 24 94 40Q118 32 145 38Z" fill="#2a1a4a" stroke="${ink}" stroke-width="1.8" stroke-linejoin="round"/><path d="M143 9Q118 4 96 11" fill="none" stroke="#7a5ac0" stroke-width="1.6" opacity=".9"/>`+paw(120,21,1.5,'#fff6dc');
// the bulwark behind, the deck
o+=[[8],[40],[72],[104],[136],[168]].map(([x])=>`<path d="M${x-4} 90H${x+4}V118H${x-4}Z" fill="url(#${W2[0]})" stroke="${ink}" stroke-width="1.5"/>`).join('')+`<path d="M-4 84H184V93H-4Z" fill="url(#${W1[0]})" stroke="${ink}" stroke-width="1.8"/><path d="M0 86.500H180" stroke="#ffe0a8" stroke-width="1.4" opacity=".8"/>`;
{const[g,d]=lg([[0,'#d88a48'],[.35,'#a85c2c'],[1,'#4a2010']]);o+=d+`<path d="M-4 112H184V196H-4Z" fill="url(#${g})" stroke="${ink}" stroke-width="1.8"/>`;for(let k=-6;k<=6;k++)o+=`<path d="M${90+k*20} 112L${90+k*44} 196" stroke="${ink}" stroke-width="1.5" opacity=".6"/>`;o+=[[40,124],[132,128],[24,150],[150,158],[70,168],[112,172]].map(([x,y])=>`<circle cx="${x}" cy="${y}" r="1.2" fill="${ink}" opacity=".6"/>`).join('')}
// a coil of rope, a cannonball or two
o+=sh(24,133,18,5,.5)+[0,1,2].map(k=>`<ellipse cx="24" cy="${131-k*5}" rx="${15-k*1.6}" ry="5.4" fill="none" stroke="${ink}" stroke-width="6.4"/><ellipse cx="24" cy="${131-k*5}" rx="${15-k*1.6}" ry="5.4" fill="none" stroke="#f0d08a" stroke-width="3.8"/>`).join('');
// the barrel
o+=glow(88,66,60,'#ffe8a0',.75)+sh(88,131,42,8,.6,'#1a0414');
const top=74,bot=131,bx=y=>{const t=(y-top)/(bot-top)*2-1;return 29+7*(1-t*t)};
const side=q=>Array.from({length:11},(_,i)=>{const y=top+(bot-top)*i/10;return`${88+q*bx(y)} ${y}`});
const bod='M'+side(-1).join('L')+`Q88 ${bot+7} `+side(1).reverse().join('L')+`Q88 ${top+12} ${88-bx(top)} ${top}Z`;
{const[g,d]=lg([[0,'#b8642a'],[.28,'#ffc27a'],[.62,'#d07c34'],[1,'#7a3a14']],1,0),[G1,gd]=goldg(1,0);
o+=d+gd+`<ellipse cx="88" cy="${top}" rx="29" ry="7" fill="#4a200a" stroke="${ink}" stroke-width="2"/>`+chp(88,46,76,t=>4+23*Math.sqrt(t),19);
o+=`<path d="${bod}" fill="url(#${g})" stroke="${ink}" stroke-width="2.1" stroke-linejoin="round"/>`+[-.62,-.22,.22,.62].map(q=>`<path d="M${88+q*29} ${top+6.5-q*q*4}Q${88+q*41} ${(top+bot)/2} ${88+q*29} ${bot+3.5-q*q*3}" fill="none" stroke="#5a240a" stroke-width="1.4" opacity=".7"/>`).join('');
const hoop=(y,h)=>{const a=bx(y),b=bx(y+h);return`<path d="M${88-a-1} ${y}Q88 ${y+11} ${88+a+1} ${y}L${88+b+1} ${y+h}Q88 ${y+h+11} ${88-b-1} ${y+h}Z" fill="${G1}" stroke="${ink}" stroke-width="1.7" stroke-linejoin="round"/><path d="M${88-a+2} ${y+2.4}Q88 ${y+13} ${88+a-3} ${y+2.4}" fill="none" stroke="#fff" stroke-width="1.1" opacity=".7"/>`};
o+=hoop(79,7)+hoop(118,7)+im('src/coin-2.png',74.5,89.5,27,27)+`<path d="M58 100Q57 92 60 88" stroke="#fff6dc" stroke-width="2.6" fill="none" stroke-linecap="round" opacity=".8"/>`}
o+=roll('coin',[[52,128],[64,135],[116,133],[128,129],[104,137],[42,137]],17);
o+=thing('x-pina-gold.png',150,134,27,{d:-1,lc:'#fff0b0',sc:'#8a2a5a',sc2:'#2a0a14'});
o+=rect(0,140,180,52,[[0,'#2a0a2a',0],[1,'#2a0a2a',.45]]);
return o+star(66,52,5)+star(112,56,4.6)+star(90,40,4)+star(122,84,3.4)+motes(10,50,130,40,120,'#ffe89a',1)};
// ---- Gold Vault: its red door thrown open, a hill of coins pouring out over the floor
M.vault=()=>{const ink='#4a1f02';let o=rect(0,0,180,192,[[0,'#8a0a2a'],[.5,'#c01a34'],[1,'#4a0418']]);
// the wall: panels of gold round the door
{const[g,d]=lg([[0,'#ffe27a'],[.5,'#e8a01c'],[1,'#a85c04']]);o+=d;for(let r=0;r<4;r++)for(let c=0;c<5;c++){const x=c*36,y=r*30-4;o+=`<rect x="${x+1}" y="${y+1}" width="34" height="28" rx="3" fill="url(#${g})" stroke="${ink}" stroke-width="1.3"/><path d="M${x+4} ${y+25}V${y+4.500}H${x+31}" fill="none" stroke="#fff6c0" stroke-width="1.3" opacity=".8"/>`+[[5,5],[31,5],[5,25],[31,25]].map(([a,b])=>`<circle cx="${x+a}" cy="${y+b}" r="1.5" fill="#fffbe0" stroke="${ink}" stroke-width=".7"/>`).join('')}}
o+=rect(0,0,180,120,[[0,'#6a0420',.62],[.5,'#6a0420',.12],[1,'#6a0420',.3]],'style="mix-blend-mode:multiply"');
const X=84,Y=74;{const[g,d]=lg([[0,'#fff6bc'],[.35,'#ffd23a'],[.75,'#d8860a'],[1,'#8a4a04']],1,1),i='vl'+uid++;
o+=glow(X,Y,90,'#ffd84a',.8)+d+`<radialGradient id="${i}"><stop stop-color="#fffbe0"/><stop offset=".5" stop-color="#ffc62a"/><stop offset="1" stop-color="#b0480a"/></radialGradient><circle cx="${X}" cy="${Y}" r="58" fill="url(#${g})" stroke="${ink}" stroke-width="2.4"/><circle cx="${X}" cy="${Y}" r="47" fill="url(#${i})" stroke="${ink}" stroke-width="2.200"/>`+Array.from({length:16},(_,k)=>{const a=k/16*6.283+.2;return`<circle cx="${X+52.5*Math.cos(a)}" cy="${Y+52.5*Math.sin(a)}" r="2.3" fill="#fffbe0" stroke="${ink}" stroke-width=".9"/>`}).join('')+`<clipPath id="${i}c"><circle cx="${X}" cy="${Y}" r="46"/></clipPath><g clip-path="url(#${i}c)">${rays(X,Y,60,'#fffbe0',.8,16,0,360,10)}</g>`+`<path d="M${X-54} ${Y-14}Q${X-46} ${Y-46} ${X-16} ${Y-54}" fill="none" stroke="#fff" stroke-width="2.4" opacity=".85" stroke-linecap="round"/>`}
// the door, thrown open to the right, seen from its edge: thick gold, its red face with the wheel
{const[g,d]=lg([[0,'#ff8a7a'],[.4,'#e8243c'],[1,'#8a0a2a']],1,1),[G1,gd]=goldg(1,0);
o+=d+gd+`<rect x="138" y="50" width="12" height="9" rx="2" fill="${G1}" stroke="${ink}" stroke-width="1.5"/><rect x="138" y="90" width="12" height="9" rx="2" fill="${G1}" stroke="${ink}" stroke-width="1.5"/><ellipse cx="156" cy="${Y}" rx="17" ry="55" fill="${G1}" stroke="${ink}" stroke-width="2.3"/><ellipse cx="162" cy="${Y}" rx="16" ry="54" fill="${G1}" stroke="${ink}" stroke-width="2"/><ellipse cx="163" cy="${Y}" rx="12.500" ry="46" fill="url(#${g})" stroke="${ink}" stroke-width="1.8"/><path d="M155 ${Y-24}Q157 ${Y-37} 162 ${Y-41}" stroke="#fff" stroke-width="1.8" fill="none" opacity=".8" stroke-linecap="round"/>`
+[0,1,2,3,4].map(k=>{const a=-1.57+k*1.2566;return`<path d="M164 ${Y}L${164+9.500*Math.cos(a)} ${Y+27*Math.sin(a)}" stroke="${ink}" stroke-width="4.600" stroke-linecap="round"/><path d="M164 ${Y}L${164+9.500*Math.cos(a)} ${Y+27*Math.sin(a)}" stroke="#ffd545" stroke-width="2.400" stroke-linecap="round"/>`}).join('')+`<ellipse cx="164" cy="${Y}" rx="6.600" ry="19" fill="none" stroke="${ink}" stroke-width="5"/><ellipse cx="164" cy="${Y}" rx="6.600" ry="19" fill="none" stroke="#ffd545" stroke-width="2.800"/><ellipse cx="164.500" cy="${Y}" rx="3.600" ry="8" fill="#fff0a0" stroke="${ink}" stroke-width="1.500"/>`}
// the floor, the coins: in the vault, out over its sill, down to the front
o+=rect(0,118,180,76,[[0,'#e8243c'],[.4,'#a00a2a'],[1,'#3a0414']]);
seed=19;o+=chp(X,44,96,t=>8+34*Math.sqrt(t),20);
o+=chp(X+2,92,146,t=>40+44*Math.pow(t,.8),21,{step:.4});
o+=rect(0,112,180,80,[[0,'#7a2a04',0],[.6,'#7a2a04',.42],[1,'#4a1204',.8]],'style="mix-blend-mode:multiply"');
seed=9;o+=chp(90,154,196,t=>100,23)+rect(0,150,180,42,[[0,'#7a2a04',.1],[1,'#4a1204',.6]],'style="mix-blend-mode:multiply"');
{const l={lc:'#fff0a0',sc:'#8a3a2a',la:.5,sa:.25,shadow:0};o+=thing('x-mittens-gold.png',26,133,42,{...l,d:1,rot:-5})+[[10,133],[24,136],[40,133]].map(([x,y])=>piece('coin',x,y,20)).join('');
o+=thing('x-peachy-gold.png',151,136,40,{...l,d:-1,rot:4})+[[136,137],[152,139],[168,136]].map(([x,y])=>piece('coin',x,y,20)).join('')}
return o+star(60,42,5.4)+star(110,58,4.8)+star(84,34,4.4)+star(126,100,4.4)+star(52,104,4)+motes(14,40,130,34,120,'#ffe89a',1)};
const coinCard=k=>{seed=7;const c='c'+uid++,[fr,fd]=lg([[0,'#fff0b0'],[.25,'#f0b040'],[.7,'#c0761c'],[1,'#8a4a10']]);return`<rect x="2" y="7" width="186" height="203" rx="21" fill="#3a1500" opacity=".45" filter="url(#b2)"/><rect x="-1.5" y="-1.5" width="193" height="209" rx="22" fill="#5e3410"/>${fd}<rect width="190" height="202" rx="20.5" fill="url(#${fr})"/><rect x="3.4" y="3.4" width="183.2" height="195.2" rx="17.6" fill="#5e3410"/><g transform="translate(5 5)"><clipPath id="${c}"><rect width="180" height="192" rx="16"/></clipPath><g clip-path="url(#${c})" style="isolation:isolate">${M[k]()}<rect x=".8" y=".8" width="178.4" height="190.4" rx="15.4" fill="none" stroke="#fff" stroke-opacity=".4" stroke-width="1.3"/></g></g>`};
// ---------------------------------------------------------------- the frame, the pill, the burst
const OV=new Proxy({},{get:()=>[]});
const burst=t=>{let p='';for(let i=0;i<32;i++){const r=i%2?28:35,a=i*Math.PI/16;p+=`${296+r*Math.cos(a)},${20+r*Math.sin(a)} `}const[g,d]=lg([[0,'#fff36b'],[1,'#ffa800']]);return`${d}<polygon points="${p}" fill="#a3001f" transform="translate(0 3)"/><polygon points="${p}" fill="url(#${g})" stroke="#fff" stroke-width="2.5"/><g transform="rotate(8 296 20)">${tx(t,296,23,20,{f:'N',c:'#a3001f',w:0})}${tx('OFF',296,35,10.5,{f:'N',c:'#a3001f',w:0})}</g>`};
const card=(k,x,y)=>{seed=7;const c='c'+uid++,[fr,fd]=lg([[0,'#fff0b0'],[.25,'#f0b040'],[.7,'#c0761c'],[1,'#8a4a10']]),[t,off,gr]=OV[k],inner=S[k]();const[pg,pd]=lg(gr?[[0,'#7be08a'],[1,'#1f9a48']]:[[0,'#ffe14d'],[1,'#ffa800']]);const pw=t?t.length*8.1+22:0;
return`<g transform="translate(${x} ${y})"><rect x="2" y="8" width="326" height="264" rx="26" fill="#3a1500" opacity=".45" filter="url(#b6)"/><rect x="-2" y="-2" width="334" height="272" rx="28" fill="#5e3410"/>${fd}<rect width="330" height="262" rx="26" fill="url(#${fr})"/><rect x="4" y="4" width="322" height="254" rx="23" fill="#5e3410"/><g transform="translate(6 6)"><clipPath id="${c}"><rect width="318" height="250" rx="21"/></clipPath><g clip-path="url(#${c})" style="isolation:isolate">${inner}<rect x="1" y="1" width="316" height="248" rx="20" fill="none" stroke="#fff" stroke-opacity=".35" stroke-width="1.5"/></g></g>${t?`${pd}<rect x="${165-pw/2}" y="-11" width="${pw}" height="23" rx="11.5" fill="url(#${pg})" stroke="#fff" stroke-width="2.4"/>${tx(t,165,5,11,{f:'N',c:gr?'#fff':'#7a3d00',w:0})}`:''}${off?burst(off):''}</g>`};
const defs=`<defs><filter id="b0" x="-20%" y="-20%" width="140%" height="150%"><feDropShadow dx="0" dy="1.2" stdDeviation=".7" flood-color="#3a1400" flood-opacity=".7"/></filter><filter id="b1" x="-30%" y="-30%" width="160%" height="160%"><feGaussianBlur stdDeviation="1.1"/></filter><filter id="b2" x="-50%" y="-100%" width="200%" height="300%"><feGaussianBlur stdDeviation="2.2"/></filter><filter id="b6" x="-30%" y="-30%" width="160%" height="160%"><feGaussianBlur stdDeviation="6"/></filter><filter id="sat2" color-interpolation-filters="sRGB"><feColorMatrix type="saturate" values="1.4"/></filter><filter id="sat"><feColorMatrix type="saturate" values="1.45"/><feComponentTransfer><feFuncR type="linear" slope="1.12" intercept="-.05"/><feFuncG type="linear" slope="1.12" intercept="-.05"/><feFuncB type="linear" slope="1.12" intercept="-.05"/></feComponentTransfer></filter></defs>`;

// ---- the gem jar: its gems (10 more a video), the gems on their way in
const J='M44 22H100V32C116 40 126 52 126 68V130Q126 148 108 148H36Q18 148 18 130V68C18 52 28 40 44 32Z';
const cl=(v,a=0,b=1)=>Math.max(a,Math.min(b,v)),ss=v=>{v=cl(v);return v*v*(3-2*v)},back=v=>{v=cl(v)-1;return 1+2.7*v*v*v+1.7*v*v};
seed=77;const SLOT=[];for(let r=0;r<13;r++){const n=12,x0=r>=10?36:24,x1=r>=10?108:120,row=[];for(let c=0;c<n;c++)row.push([x0+(c+.5+(r%2?.25:-.25))*(x1-x0)/n+rr(-2,2),139-r*8.1+rr(-1.6,1.6),rr(19,22.5),rr(-28,28),R()*8|0]);row.sort(()=>R()-.5);SLOT.push(...row)}
const g1=([x,y,q,a,n],k=1,ky=1)=>`<use href="#G${n}" transform="translate(${x.toFixed(2)} ${y.toFixed(2)}) scale(${(q*k/100).toFixed(4)} ${(q*k*ky/100).toFixed(4)}) rotate(${a.toFixed(1)})"/>`;
const JT='translate(18 50) translate(72 148) scale(.9) translate(-72 -148)';
const bez=(u,a,b,c,d)=>(1-u)**3*a+3*(1-u)**2*u*b+3*(1-u)*u*u*c+u**3*d;
const ARCN=10,ARCT=1.7;
const arcAt=(have,t)=>{const n=have/10,top=139-Math.floor(n/12)*8.1-2;let inn='',air='';for(let i=0;i<ARCN;i++){const v=(t/ARCT+i/ARCN)%1,f=.74,x1=66+(i*5%4)*4;if(v<f){const u=v/f,q=20,x=bez(u,219,180,108,x1*.9+25.2),y=bez(u,58,8,20,78);air+=g1([x,y,q,(i%2?1:-1)*(80-160*u),i%8],.6+.4*cl(u/.15))}else{const e=(v-f)/(1-f);inn+=g1([x1,15+(top-15)*(.45*e+.55*e*e),21,(i%2?-1:1)*80,i%8]);if(0)inn+=`<circle cx="${x1}" cy="${top}" r="${4+(e-.86)*90}" fill="none" stroke="#fff" stroke-width="2" opacity="${(1-e)*6}"/>`}}
return{inn,air:`<path d="M219 58C180 8 108 20 91 76" fill="none" stroke="#fff0ff" stroke-width="13" opacity=".22" stroke-linecap="round"/>`+air}};

// ---- the pop-up's jar
const JB='M19 19C19 31 2 27 2 46L2 96Q2 111 17 111L72 111Q87 111 87 96L87 46C87 27 70 31 70 19Z';
seed=404;const HS=[];for(let r=0;r<20;r++){const row=[],y=104-r*3.95,nar=y<40?9:y<34?14:0;for(let c=0;c<15;c++)row.push([7+nar+(c+.5+(r%2?.25:-.25))*(75-2*nar)/15+rr(-1.2,1.2),y+rr(-1,1),rr(12.5,14.5),rr(-30,30),R()*8|0]);row.sort(()=>R()-.5);HS.push(...row)}
const lidS=`<rect x="12" y="0" width="65" height="17" rx="6" fill="url(#LG)" stroke="#a04a00" stroke-width="2.5"/>${Array.from({length:10},(_,i)=>`<path d="M${19+i*5.6} 5V13" stroke="#a04a00" stroke-opacity=".45" stroke-width="1.6" stroke-linecap="round"/>`).join('')}<rect x="17" y="3" width="55" height="3" rx="1.5" fill="#fff" opacity=".65"/>`;
const POPD=`<linearGradient id="LG" x1="0" y1="0" x2="0" y2="1"><stop stop-color="#fff3b0"/><stop offset=".5" stop-color="#ffc933"/><stop offset="1" stop-color="#f08c00"/></linearGradient><linearGradient id="GG"><stop stop-color="#d9ecff"/><stop offset=".45" stop-color="#f4fbff"/><stop offset="1" stop-color="#c7dcff"/></linearGradient><linearGradient id="GF" x1="0" y1="0" x2="0" y2="1"><stop stop-color="#a58aff" stop-opacity=".3"/><stop offset="1" stop-color="#6a22d6" stop-opacity=".6"/></linearGradient><linearGradient id="HG" x1="0" y1="0" x2="0" y2="1"><stop stop-color="#fff6b8"/><stop offset=".5" stop-color="#ffd53a"/><stop offset="1" stop-color="#ff9a12"/></linearGradient><linearGradient id="PG" x1="0" y1="0" x2="0" y2="1"><stop stop-color="#b9824f"/><stop offset="1" stop-color="#8a5630"/></linearGradient><linearGradient id="MG" x1="0" x2="1"><stop stop-color="#b9e6ff"/><stop offset="1" stop-color="#8a5cff"/></linearGradient><clipPath id="JB"><path d="${JB}"/></clipPath>`;

// ---- the +1,500 card. (0,0) its middle, 2*CW x 2*CH
const HW=100,HH=140,CP={v:['#f0d6ff','#b05cff','#5e18cc'],p:['#ffd6f0','#ff54c4','#aa1698'],b:['#d2f8ff','#38ccff','#1668d0'],g:['#fff6cc','#ffce50','#e87c1a']};
// crystals out of the frame: x, y (on its edge), width, length, turn, colour, when
const CX=[[-84,-128,20,52,-38,'p',0],[-58,-134,15,40,-18,'v',.05],[-98,-98,16,42,-62,'b',.08],[84,-128,20,52,38,'b',.02],[58,-134,15,40,18,'g',.07],[98,-98,16,42,62,'v',.1],[-98,-46,13,28,-84,'g',.14],[98,-40,13,28,84,'p',.12],[-98,40,16,34,-98,'v',.1],[98,46,16,34,98,'b',.13],[-98,86,20,46,-118,'b',.04],[98,90,20,46,118,'p',.06],[-80,126,22,50,-146,'p',.02],[80,126,22,50,146,'v',.03],[-46,-136,10,24,-6,'b',.16],[46,-136,10,24,6,'p',.17]];
const rrect=(w,h,q)=>`M${-w+q} ${-h}H${w-q}Q${w} ${-h} ${w} ${-h+q}V${h-q}Q${w} ${h} ${w-q} ${h}H${-w+q}Q${-w} ${h} ${-w} ${h-q}V${-h+q}Q${-w} ${-h} ${-w+q} ${-h}Z`;
const stud=(x,y,z,c)=>{const[a,b,d]=CP[c];return`<g transform="translate(${x} ${y}) scale(${z})"><circle r="11" fill="#8a4a08"/><circle r="9.6" fill="url(#cGold)"/><path d="M0 -7.4L6.4 -3.7V3.7L0 7.4L-6.4 3.7V-3.7Z" fill="${b}" stroke="#4a1a08" stroke-width="1.2"/><path d="M0 -7.4L6.4 -3.7L0 0L-6.4 -3.7Z" fill="${a}"/><path d="M6.4 -3.7V3.7L0 7.4V0Z" fill="${d}"/><path d="M-3.6 -4.2L-.4 -5.9" stroke="#fff" stroke-width="1.5" stroke-linecap="round"/></g>`};
// the card's gems: a mound over its whole width, back to front ([x, y, size, turn, which]); the cat sits in it after the first BK
seed=2026;const MT=[];let BK=0;for(const[y,n,w,z,up]of[[26,4,34,32,10],[34,6,66,34,16],[0],[36,2,57,38,0],[45,4,42,37,4],[61,6,76,37,8],[78,7,80,37,10],[97,7,80,37,6],[116,7,80,37,3],[133,7,80,36,0]]){if(!n){BK=MT.length;continue}for(let i=0;i<n;i++){const u=n>1?i/(n-1)*2-1:0;MT.push([w*u+rr(-3,3),y+Math.abs(u)*up+rr(-2.5,2.5),z*rr(.92,1.1),rr(-24,24),R()*8|0])}}
const FN=Array.from({length:36},(_,i)=>{const a=-Math.PI/2+(i/35-.5)*Math.PI*1.75;const v=rr(330,560);return[Math.cos(a)*v*1.1,Math.sin(a)*v,rr(-400,400),rr(17,27),R()*8|0,rr(0,.28)]});
const bg=([x,y,q,a,n],k=1)=>`<ellipse cx="${x}" cy="${y+q*.4*k}" rx="${q*.34}" ry="${q*.08}" fill="#1c0450" opacity=".4"/><use href="#G${n}" transform="translate(${x} ${y}) rotate(${a}) scale(${q*k/100})"/>`;
const CARDD=`<radialGradient id="cTint" cx=".5" cy=".4" r=".62"><stop stop-color="#ff9af4"/><stop offset=".5" stop-color="#c04af0"/><stop offset="1" stop-color="#4a18c0"/></radialGradient><linearGradient id="cGold" x1="0" y1="0" x2=".5" y2="1"><stop stop-color="#fffbd0"/><stop offset=".22" stop-color="#ffd955"/><stop offset=".5" stop-color="#f09a18"/><stop offset=".62" stop-color="#ffe88a"/><stop offset="1" stop-color="#c06a08"/></linearGradient><linearGradient id="cHolo" x1="0" y1="0" x2="1" y2="1"><stop stop-color="#7af0ff"/><stop offset=".2" stop-color="#c08aff"/><stop offset=".4" stop-color="#ff8ae0"/><stop offset=".6" stop-color="#ffe08a"/><stop offset=".8" stop-color="#8affc8"/><stop offset="1" stop-color="#8ab8ff"/></linearGradient><linearGradient id="cFoil"><stop stop-color="#7af0ff" stop-opacity="0"/><stop offset=".3" stop-color="#8af0ff" stop-opacity=".5"/><stop offset=".5" stop-color="#fff" stop-opacity=".9"/><stop offset=".7" stop-color="#ff9af0" stop-opacity=".5"/><stop offset="1" stop-color="#ffe08a" stop-opacity="0"/></linearGradient><linearGradient id="cNum" x1="0" y1="0" x2="0" y2="1"><stop offset=".12" stop-color="#ffffff"/><stop offset=".4" stop-color="#ffec7a"/><stop offset=".62" stop-color="#ffb81a"/><stop offset="1" stop-color="#ff7a0a"/></linearGradient><linearGradient id="cRib" x1="0" y1="0" x2="0" y2="1"><stop stop-color="#ff7ad8"/><stop offset="1" stop-color="#c81a9a"/></linearGradient><linearGradient id="cDn" x1="0" y1="0" x2="0" y2="1"><stop offset=".68" stop-color="#2a0878" stop-opacity="0"/><stop offset="1" stop-color="#1c0450" stop-opacity=".9"/></linearGradient><radialGradient id="cLt"><stop stop-color="#fff"/><stop offset=".35" stop-color="#ffe6ff" stop-opacity=".8"/><stop offset="1" stop-color="#ff9af0" stop-opacity="0"/></radialGradient><radialGradient id="cBk"><stop stop-color="#a05cff"/><stop offset="1" stop-color="#2a0878"/></radialGradient><clipPath id="cW"><path d="${rrect(HW-9,HH-9,13)}"/></clipPath><clipPath id="cA"><path d="${rrect(HW,HH,20)}"/></clipPath><image id="Kcat" href="src/big-0.png" x="-50" y="-50" width="100" height="100"/><image id="Kcave" href="src/cave-mid.png" x="-142" y="-152" width="284" height="290"/>`;
const ribbon=(y,w,h,s,z)=>`<path d="M${-w-13} ${y+5}H${-w+8}V${y+h+5}H${-w-13}L${-w-5} ${y+h/2+5}Z" fill="#8a0a6a" stroke="#4a0438" stroke-width="2" stroke-linejoin="round"/><path d="M${w+13} ${y+5}H${w-8}V${y+h+5}H${w+13}L${w+5} ${y+h/2+5}Z" fill="#8a0a6a" stroke="#4a0438" stroke-width="2" stroke-linejoin="round"/><path d="M${-w} ${y+3}Q0 ${y-5} ${w} ${y+3}V${y+h+3}Q0 ${y+h-5} ${-w} ${y+h+3}Z" fill="url(#cRib)" stroke="#4a0438" stroke-width="2.2"/><path d="M${-w+6} ${y+6.5}Q0 ${y-1} ${w-6} ${y+6.5}" stroke="#ffd0f4" stroke-width="1.8" fill="none" stroke-linecap="round" opacity=".9"/>${tx(s,0,y+h/2+z*.36-.5,z,{c:'#fff',o:'#6a0650',w:3.6})}`;
const cardBack=()=>`<path d="${rrect(HW,HH,20)}" fill="url(#cGold)" stroke="#5a2a04" stroke-width="3"/><path d="${rrect(HW-9,HH-9,13)}" fill="url(#cBk)" stroke="#5a2a04" stroke-width="2"/><path d="${rrect(HW-18,HH-18,9)}" fill="none" stroke="#ffd955" stroke-width="2"/><use href="#Kcat" transform="scale(1.1)"/>`;
const cardFront=(word='GEM JAR')=>{let c='';c=`<path d="${rrect(HW,HH,20)}" fill="url(#cGold)" stroke="#5a2a04" stroke-width="3.2"/><path d="${rrect(HW-3,HH-3,17.5)}" fill="none" stroke="#fffbe0" stroke-width="1.6" opacity=".9"/><path d="${rrect(HW-7.5,HH-7.5,14)}" fill="none" stroke="url(#cHolo)" stroke-width="4"/><g clip-path="url(#cW)"><use href="#Kcave" transform="scale(1.05)"/><rect x="-100" y="-140" width="200" height="280" fill="url(#cTint)" style="mix-blend-mode:multiply"/><circle cy="-34" r="84" fill="url(#cLt)" opacity=".62"/><g fill="#ffd0ff" opacity=".2">${Array.from({length:14},(_,i)=>{const g=i/14*6.283+.1,w=.075;return`<path d="M0 -34L${230*Math.cos(g-w)} ${-34+230*Math.sin(g-w)}L${230*Math.cos(g+w)} ${-34+230*Math.sin(g+w)}Z"/>`}).join('')}</g></g><path d="${rrect(HW-9.5,HH-9.5,12.5)}" fill="none" stroke="#4a1a08" stroke-width="2"/>`;

// the cat in the mound (2026-12-26, the user: it was "hovering ... it needs to be part of the card"): its feet and tail behind
// the gems in front of it, its shadow on those behind, the mound's purple light and shade on its lower half
const CAT='translate(0 -20) scale(1.46)',cut='<mask id="cM" style="mask-type:alpha"><g filter="url(#cS)"><use href="#Kcat" transform="'+CAT+'"/></g></mask>';
c+=`<defs>${cut}<linearGradient id="cUnder" x1="0" y1="0" x2="0" y2="1"><stop offset=".45" stop-color="#4a12b0" stop-opacity="0"/><stop offset="1" stop-color="#5a20c8" stop-opacity=".6"/></linearGradient><filter id="cS" x="-10%" y="-10%" width="120%" height="120%"><feMorphology in="SourceAlpha" operator="erode" radius="1.7" result="a"/><feComposite in="SourceGraphic" in2="a" operator="in"/></filter><filter id="cB" x="-30%" y="-30%" width="160%" height="160%"><feGaussianBlur stdDeviation="4"/></filter></defs><g clip-path="url(#cW)"><circle cy="-30" r="66" fill="url(#cLt)" opacity=".75"/>${MT.slice(0,BK).map(m=>bg(m)).join('')}<ellipse cx="4" cy="34" rx="56" ry="20" fill="#1c0450" opacity=".6" filter="url(#cB)"/><g filter="url(#cS)"><use href="#Kcat" transform="${CAT}"/></g><g mask="url(#cM)"><rect x="-80" y="-96" width="160" height="146" fill="url(#cUnder)" style="mix-blend-mode:multiply"/><g filter="url(#cB)" opacity=".55">${MT.slice(BK,BK+8).map(([x,y,q])=>`<circle cx="${x}" cy="${y-5}" r="${q*.52}" fill="#1c0450"/>`).join('')}</g></g>${MT.slice(BK).map(m=>bg(m)).join('')}</g><path d="${rrect(HW-9,HH-9,13)}" fill="url(#cDn)"/>`;
c+=[[-HW+7,-HH+7,'p'],[HW-7,-HH+7,'b']].map(([x,yy,k])=>stud(x,yy,1,k)).join('');
c+=ribbon(-HH-11,66,24,word,14.5);
return c};
// ---- the coin packs' card (2026-12-27): the gems' in red and gold, a great coin standing in a hill of coins
const COIND=`<radialGradient id="kRed" cx=".5" cy=".38" r=".75"><stop stop-color="#ff7a4a"/><stop offset=".45" stop-color="#d81a34"/><stop offset="1" stop-color="#5a0420"/></radialGradient><radialGradient id="kLt"><stop stop-color="#fffbe0"/><stop offset=".4" stop-color="#ffe27a" stop-opacity=".7"/><stop offset="1" stop-color="#ffb02a" stop-opacity="0"/></radialGradient><linearGradient id="kDn" x1="0" y1="0" x2="0" y2="1"><stop offset=".6" stop-color="#4a1204" stop-opacity="0"/><stop offset="1" stop-color="#4a1204" stop-opacity=".82"/></linearGradient><linearGradient id="kRib" x1="0" y1="0" x2="0" y2="1"><stop stop-color="#ff6a5a"/><stop offset="1" stop-color="#c80a2a"/></linearGradient>`;
const kribbon=(...a)=>ribbon(...a).replaceAll('#cRib','#kRib').replaceAll('#8a0a6a','#8a0420').replaceAll('#4a0438','#4a0410').replaceAll('#ffd0f4','#ffe0c0').replaceAll('#6a0650','#6a0618');
const cn=(i,x,y,q,a=0)=>`<ellipse cx="${x}" cy="${y+q*.42}" rx="${q*.4}" ry="${q*.09}" fill="#4a1204" opacity=".45"/><g transform="translate(${x} ${y}) rotate(${a})">${im(`src/coin-${i}.png`,-q/2,-q/2,q,q)}</g>`;
const coinBack=()=>`<path d="${rrect(HW,HH,20)}" fill="url(#cGold)" stroke="#5a2a04" stroke-width="3"/><path d="${rrect(HW-9,HH-9,13)}" fill="url(#kRed)" stroke="#5a2a04" stroke-width="2"/><path d="${rrect(HW-18,HH-18,9)}" fill="none" stroke="#ffd955" stroke-width="2"/><circle r="66" fill="url(#kLt)" opacity=".55"/>${cn(0,0,0,92)}${star(38,-34,11)}${star(-40,30,8)}`;
const coinFront=()=>{const w=rrect(HW-9,HH-9,13);let c=`<clipPath id="kW"><path d="${w}"/></clipPath><path d="${rrect(HW,HH,20)}" fill="url(#cGold)" stroke="#5a2a04" stroke-width="3.2"/><path d="${rrect(HW-3,HH-3,17.5)}" fill="none" stroke="#fffbe0" stroke-width="1.6" opacity=".9"/><path d="${rrect(HW-7.5,HH-7.5,14)}" fill="none" stroke="#e8243c" stroke-width="4"/>`;
c+=`<g clip-path="url(#kW)"><rect x="-100" y="-140" width="200" height="280" fill="url(#kRed)"/><g fill="#ffe89a" opacity=".3">${Array.from({length:16},(_,i)=>{const g=i/16*6.283+.1,q=.075;return`<path d="M0 -34L${230*Math.cos(g-q)} ${-34+230*Math.sin(g-q)}L${230*Math.cos(g+q)} ${-34+230*Math.sin(g+q)}Z"/>`}).join('')}</g><circle cy="-34" r="96" fill="url(#kLt)" opacity=".95"/>`;
// back to front: the far coins, the great coin, the hill it stands in
c+=MT.slice(0,BK).map(([x,y,q,a],i)=>cn(i*5%6,x,y,q*.98,a)).join('')+`<ellipse cx="0" cy="38" rx="58" ry="16" fill="#4a1204" opacity=".6" filter="url(#b2)"/>`+cn(0,0,-26,126,-5)+MT.slice(BK).map(([x,y,q,a],i)=>cn((i*7+2)%6,x,y,q*.98,a)).join('');
c+=star(48,-74,13)+star(-52,-52,9)+star(-30,20,7)+star(60,16,8)+`<rect x="-100" y="-140" width="200" height="280" fill="url(#kDn)"/></g><path d="${rrect(HW-9.5,HH-9.5,12.5)}" fill="none" stroke="#4a1a08" stroke-width="2"/>`;
c+=[[-HW+7,-HH+7],[HW-7,-HH+7]].map(([x,y])=>stud(x,y,1,'g')).join('');
return c+kribbon(-HH-11,66,24,'',14.5)};
// ---------------------------------------------------------------- the Chests tab's cards: a scene a chest (150 x 192)
// (2027-01-02, the user picked them from mockups: Snack Shack, Fruit Patch and Pet Shop; the rarer the chest, the fancier its place.
// BB: where the chest itself lies in its 480 x 400 picture, Resources/Shop/img/gc)
const H={};
const BB={'snack-common':[106,80,361,386],'snack-rare':[51,55,410,393],'snack-epic':[39,70,442,396],'fruit-common':[110,106,350,383],'fruit-rare':[74,131,390,390],'fruit-epic':[61,102,417,392],'pet-common':[104,87,352,385],'pet-rare':[53,107,408,393],'pet-epic':[36,92,442,396]};
// a chest `w` wide to the eye, standing at (x, yb)
const chest=(k,x,yb,w,op={})=>{const b=BB[k];if(!b)return thing(k+'-grow.png',x,yb,w,{shadow:0,la:.6,...op});const f='@'+k+'-grow.png',q=w/(b[2]-b[0]);Z[f]=[480,400];return thing(f,x+(240-(b[0]+b[2])/2)*q,yb+(400-b[3]+3)*q,480*q,{shadow:0,la:.55,sa:.35,ol:.01,...op})};
const hillc=(d,a,b,s='#1f7a2a')=>{const[g,dd]=lg([[0,a],[1,b]]);return`${dd}<path d="${d}" fill="url(#${g})" stroke="${s}" stroke-width="1.1"/>`};
const bush=(x,y,w,c)=>puff(x,y,w,'#3aa83a','#9ae860','#1a6a2c')+Array.from({length:Math.round(w/5)},()=>{const a=rr(0,6.28),q=rr(.1,.38)*w,X=x+q*Math.cos(a),Y=y+q*.8*Math.sin(a);return`<circle cx="${X}" cy="${Y}" r="2.7" fill="${c[R()*c.length|0]}" stroke="#4a0a20" stroke-width=".8"/><circle cx="${X-.8}" cy="${Y-.9}" r=".8" fill="#fff"/>`}).join('');
const apl=(x,y,q,c='#f0243f')=>sh(x,y+q*.9,q,q*.3,.4)+`<circle cx="${x}" cy="${y}" r="${q}" fill="${c}" stroke="#4a1a10" stroke-width="1"/><circle cx="${x-q*.32}" cy="${y-q*.35}" r="${q*.28}" fill="#fff" opacity=".85"/><path d="M${x} ${y-q}q.5 -2.4 2.4 -3" stroke="#3a7a1a" stroke-width="1.4" fill="none"/>`;
const bulbs=(x0,y0,x1,y1,sag,n,cs)=>{let o=`<path d="M${x0} ${y0}Q${(x0+x1)/2} ${(y0+y1)/2+sag*2} ${x1} ${y1}" fill="none" stroke="#2a1030" stroke-width="1.2"/>`;for(let i=1;i<n;i++){const t=i/n,x=(1-t)*(1-t)*x0+2*t*(1-t)*(x0+x1)/2+t*t*x1,y=(1-t)*(1-t)*y0+2*t*(1-t)*((y0+y1)/2+sag*2)+t*t*y1,c=cs[i%cs.length];o+=glow(x,y+3,10,c,.9)+`<ellipse cx="${x}" cy="${y+3.4}" rx="2.3" ry="3" fill="${c}" stroke="#2a1030" stroke-width=".7"/><circle cx="${x-.6}" cy="${y+2.6}" r=".8" fill="#fff"/>`}return o};
const gingham=(d,c,id='gc'+uid++)=>`<pattern id="${id}" width="12" height="12" patternUnits="userSpaceOnUse" patternTransform="skewX(-18)"><rect width="12" height="12" fill="#fff8f0"/><rect width="6" height="12" fill="${c}" opacity=".55"/><rect width="12" height="6" fill="${c}" opacity=".55"/></pattern><path d="${d}" fill="url(#${id})" stroke="#4a1020" stroke-width="1.4" stroke-linejoin="round"/>`;
const soda=(x,y,k,c)=>sh(x,y,7*k,2,.45)+`<g transform="translate(${x} ${y}) scale(${k})"><path d="M3 -24l4 -9h4" stroke="#fff" stroke-width="3.4" fill="none"/><path d="M3 -24l4 -9h4" stroke="${c}" stroke-width="2" fill="none"/><path d="M-7.500 -22H7.500L5.500 0H-5.500Z" fill="${c}" stroke="#4a1020" stroke-width="1.3" stroke-linejoin="round"/><path d="M-7 -15H7L6.300 -8H-6.300Z" fill="#fff" opacity=".9"/><rect x="-8.600" y="-25" width="17.200" height="4" rx="1.6" fill="#fff" stroke="#4a1020" stroke-width="1.2"/></g>`;
const bottle=(x,y,c)=>sh(x,y,5,1.6,.4)+`<path d="M${x-1.4} ${y-22}H${x+1.4}L${x+2} ${y-17}Q${x+5} ${y-15} ${x+5} ${y-11}V${y-2}Q${x+5} ${y} ${x+3} ${y}H${x-3}Q${x-5} ${y} ${x-5} ${y-2}V${y-11}Q${x-5} ${y-15} ${x-2} ${y-17}Z" fill="${c}" stroke="#4a1020" stroke-width="1.2" stroke-linejoin="round"/><path d="M${x-2.600} ${y-12}V${y-4}" stroke="#fff" stroke-width="1.6" stroke-linecap="round" opacity=".8"/>`;
const donut=(x,y,q,c,r=0)=>`<g transform="translate(${x} ${y}) rotate(${r}) scale(${q/10})"><circle r="10" fill="#e0a050" stroke="#4a1a08" stroke-width="1.3"/><path d="M-9 0A9 9 0 0 1 9 0Q7.500 3.500 5 2Q2.500 5.500 0 3Q-3 6 -5 2.500Q-8 4 -9 0Z" fill="${c}"/><circle r="3.200" fill="#8a3a2a" stroke="#4a1a08" stroke-width="1"/>${[[-5,-3,'#fff'],[-1,-6.500,'#ffe03a'],[4.500,-4,'#5ae0ff'],[6.500,0,'#fff'],[-6.500,0,'#ffe03a']].map(([a,b,k])=>`<rect x="${a-1.300}" y="${b-.5}" width="2.600" height="1.100" rx=".5" fill="${k}" transform="rotate(${a*22} ${a} ${b})"/>`).join('')}</g>`;
const ballp=(x,y,r,a,b)=>sh(x,y+r*.95,r*.95,r*.3,.45)+`<circle cx="${x}" cy="${y}" r="${r}" fill="${a}" stroke="#4a1030" stroke-width="1.3"/><path d="M${x-r*.95} ${y-r*.1}Q${x} ${y+r*.7} ${x+r*.95} ${y-r*.1}" stroke="${b}" stroke-width="${r*.34}" fill="none"/><circle cx="${x-r*.35}" cy="${y-r*.45}" r="${r*.2}" fill="#fff" opacity=".9"/>`;
const bone=(x,y,k,r)=>`<g transform="translate(${x} ${y}) rotate(${r}) scale(${k})"><path d="M-7 -2.400H7A3.400 3.400 0 1 1 11 0A3.400 3.400 0 1 1 7 2.400H-7A3.400 3.400 0 1 1 -11 0A3.400 3.400 0 1 1 -7 -2.400Z" fill="#fffaf0" stroke="#5a3a2a" stroke-width="1.3"/></g>`;
const sparkle=(a)=>a.map(([x,y,s])=>star(x,y,s)).join('');
const coinsat=(pts,s=15)=>roll('coin',pts,s);

// ---- Snack Shack
// Common: the paper bag on a picnic table in the park
H['snack-common']=()=>{let o=cover(-120,-26,360,'forest-sunny-0.jpg',.46)+rect(0,0,150,60,[[0,'#2aa8ff',.45],[1,'#8ae8ff',0]])+glow(112,16,80,'#fff2a0',.8);
o+=rect(0,118,150,76,[[0,'#6ad83a'],[1,'#1a7a34']]);
o+=`<path d="M22 140L10 196M128 140L140 196" stroke="#4a2208" stroke-width="10"/><path d="M22 140L10 196M128 140L140 196" stroke="#b06a2c" stroke-width="7"/>`;
o+=rect(-6,112,162,34,[[0,'#e8ac64'],[1,'#a8642c']],'rx="3" stroke="#4a2208" stroke-width="1.5"')+gingham('M24 104H126L142 138Q134 145 126 139Q118 146 108 139Q99 146 89 139Q80 146 71 139Q62 146 52 139Q43 146 33 139Q25 145 16 138Z','#ff3a4a');
o+=sh(75,121,32,6,.45)+soda(122,122,1,'#ff5a4a')+bottle(24,122,'#f0243f')+bottle(36,125,'#ffc02a')+chest('snack-common',75,124,62);
return o+sparkle([[46,58,4.5],[108,66,4],[100,44,3]])+motes(8,20,130,36,100,'#fff6a0',.9)};
// Rare: the takeout box on the diner's counter
H['snack-rare']=()=>{let o=rect(0,0,150,120,[[0,'#1a6ad8'],[.6,'#3ab8f0'],[1,'#a8f0ff']]);
for(let x=0;x<150;x+=15)for(let y=0;y<8;y++)o+=`<rect x="${x+(y%2?-7.5:0)}" y="${y*14}" width="14.200" height="13.200" rx="2" fill="#fff" opacity=".13"/>`;
o+=glow(75,70,80,'#eaffff',.95)+rays(75,76,150,'#ffffff',.35,16,0,360,8);
o+=`<rect x="6" y="66" width="36" height="4.500" rx="2" fill="#fff" stroke="#1a2a5a" stroke-width="1.2"/><rect x="108" y="66" width="36" height="4.500" rx="2" fill="#fff" stroke="#1a2a5a" stroke-width="1.2"/>`+soda(15,66,.78,'#ff5ab0')+soda(32,66,.78,'#ffb02a')+soda(118,66,.78,'#5ad86a')+soda(135,66,.78,'#ff5a4a');
o+=rect(-2,120,154,74,[[0,'#ff4a5a'],[1,'#8a0a2a']]);for(let x=0;x<150;x+=15)for(let y=0;y<5;y++)o+=`<rect x="${x+1}" y="${130+y*13}" width="13" height="11.500" rx="1.600" fill="${(x/15+y)%2?'#fff6ee':'#ff7a80'}" opacity=".35"/>`;
o+=rect(-3,112,156,13,[[0,'#ffffff'],[.45,'#c0d0e8'],[1,'#6a7aa0']],'rx="2.500" stroke="#1a2040" stroke-width="1.400"');
o+=awn(-4,0,158,7,10,'#f0243f','#fff');
o+=sh(75,121,42,5,.5)+donut(20,112,8.500,'#ff7ac0',-10)+donut(131,113,8.500,'#7a4a2a',12)+chest('snack-rare',75,123,80);
return o+sparkle([[36,50,4.5],[114,46,4],[120,92,3.6]])};
// Epic: the crate at a food court in the evening, lights over it
H['snack-epic']=()=>{let o=rect(0,0,150,130,[[0,'#2a0a78'],[.45,'#8a2ad0'],[.8,'#ff5ab8'],[1,'#ffb06a']]);
for(let k=0;k<26;k++)o+=`<circle cx="${rr(0,150)}" cy="${rr(0,56)}" r="${rr(.4,1)}" fill="#fff" opacity="${rr(.5,1)}"/>`;
for(const[x,w,h]of[[-4,26,52],[20,18,70],[38,22,44],[92,20,58],[110,18,76],[126,28,50]]){o+=`<rect x="${x}" y="${116-h}" width="${w}" height="${h+4}" fill="#3a1478" stroke="#1e0648" stroke-width="1"/>`;for(let a=x+4;a<x+w-4;a+=6)for(let b=120-h;b<108;b+=8)if(R()>.35)o+=`<rect x="${a}" y="${b}" width="3.200" height="4.200" fill="#ffe07a" opacity="${rr(.6,1)}"/>`}
o+=glow(75,86,70,'#ff9af0',.95)+rays(75,84,140,'#ffe0ff',.35,16,0,360,8);
o+=floor(114,75,70,34,6,'#8a3ac8','#5a1ea0','#2a0a60')+rect(0,112,150,82,[[0,'#ff7ad0',.25],[1,'#1a0440',.7]]);
o+=`<g><path d="M8 62H40V46Q24 38 8 46Z" fill="#1e0648"/><rect x="5" y="44" width="36" height="17" rx="5" fill="#2a0648" stroke="#5af0ff" stroke-width="1.800"/>${glow(23,52,24,'#5af0ff',.6)}${tx('YUM!',23,57,11.5,{c:'#fff',o:'#ff2ab0',w:2.6})}</g>`;
o+=bulbs(-4,34,154,34,7,11,['#ffe04a','#ff6ad0','#5af0ff','#8aff7a']);
o+=sh(75,126,48,7,.6,'#1a0440')+chest('snack-epic',75,128,88)+donut(20,134,10,'#ff7ac0',-16)+donut(133,133,9,'#5ae0ff',14);
return o+sparkle([[40,74,5],[112,66,5],[122,98,4],[28,104,3.6]])+motes(8,10,140,60,120,'#ffb0f0',.9)};
// Legendary: the vault on a golden stage
H['snack-legendary']=()=>{let o=rect(0,0,150,192,[[0,'#ff8a1a'],[.4,'#ffd23a'],[.75,'#ff9a2a'],[1,'#8a1a1a']])+glow(75,76,90,'#fffbe0',1)+rays(75,80,190,'#fffbd0',.8,20,0,360,9);
const cu=(x0,q)=>{let c='';for(let k=0;k<3;k++){const x=x0+q*k*9,[g,d]=lg([[0,'#7a0820'],[.4,'#ff3a4a'],[.6,'#e01a38'],[1,'#5a0418']],1,0);c=d+`<path d="M${x} -2H${x+q*11}Q${x+q*9} 70 ${x+q*(4-k)} ${132-k*8}H${x-q*2}Z" fill="url(#${g})" stroke="#4a0212" stroke-width="1"/>`+c}return c};
o+=cu(-3,1)+cu(153,-1);let v='';for(let k=0;k<5;k++){const x=k*30,[g,d]=lg([[0,'#ff4a55'],[.6,'#c81230'],[1,'#7a0820']]);v+=d+`<path d="M${x-1} -4H${x+31}V4Q${x+15} 17 ${x-1} 4Z" fill="url(#${g})" stroke="#4a0212" stroke-width="1.100"/><path d="M${x} 6Q${x+15} 19 ${x+30} 6" fill="none" stroke="#ffd04a" stroke-width="2"/>`}o+=v;
const[g,d]=lg([[0,'#fff2a0'],[.4,'#ffc42a'],[1,'#b0600c']]);o+=sh(75,142,66,9,.5,'#5a0a10')+d+`<path d="M14 130V142Q75 158 136 142V130Z" fill="url(#${g})" stroke="#5a2404" stroke-width="1.500"/><ellipse cx="75" cy="130" rx="61" ry="11" fill="#ffe88a" stroke="#5a2404" stroke-width="1.500"/><ellipse cx="75" cy="129.500" rx="53" ry="8" fill="#e01a38" stroke="#8a0a20" stroke-width="1"/>`;
o+=sh(75,131,44,6,.5,'#3a0410')+chest('snack-legendary',75,134,92,{lc:'#fffbd0',sc:'#8a1a2a'});
o+=coinsat([[30,151],[120,151],[44,154],[107,154]],15)+donut(13,138,9,'#ff7ac0',-16)+donut(137,138,9,'#7a4a2a',18);
return o+sparkle([[32,60,6],[118,62,6],[24,92,4.5],[128,96,5],[75,36,4.5]])+motes(14,10,140,34,130,'#fff2a0',1)};

// ---- Fruit Patch
// Common: among the berry bushes
H['fruit-common']=()=>{let o=rect(0,0,150,110,[[0,'#2aa8ff'],[.6,'#9aeaff'],[1,'#eaffe0']])+glow(26,14,80,'#fff6b0',.95)+rays(26,14,170,'#fffbe0',.4,14,10,100,7)+cld(108,44,38,.95)+cld(54,56,24,.7);
o+=hillc('M-4 92Q34 66 76 84T154 78V140H-4Z','#b8f07a','#5ac03a')+hillc('M-4 108Q40 92 84 102T154 98V196H-4Z','#8ae04a','#1a7a30');
o+=bush(14,96,40,['#f0243f','#ff5a6a'])+bush(138,94,42,['#4a5af0','#7a8aff'])+bush(112,92,24,['#f0243f'])+bush(40,94,24,['#4a5af0']);
o+=glow(75,90,56,'#fffbd0',.8)+sh(75,127,38,7,.5,'#0a3a14')+chest('fruit-common',75,129,68);
o+=grass(-2,36,136,'#2f9a2a','#8ae83a',10)+grass(114,154,136,'#2f9a2a','#8ae83a',10)+grass(-2,154,196,'#14702a','#3ab83a',18);
[[14,142,'#ff6fb0'],[134,143,'#fff'],[28,148,'#fff'],[122,150,'#ffb02a'],[8,160,'#ffb02a'],[142,162,'#ff6fb0']].forEach(a=>o+=flower(...a,2.8));
o+=`<g stroke="#f0243f">${[[40,131],[106,132]].map(([x,y])=>`<circle cx="${x}" cy="${y}" r="3.400" fill="#4a5af0" stroke="#1a1a6a" stroke-width="1"/><circle cx="${x-1}" cy="${y-1.200}" r="1" fill="#fff" stroke="none"/>`).join('')}</g>`;
return o+sparkle([[46,62,4.4],[106,66,4]])};
// Rare: under the apple trees, a ladder in the best one
H['fruit-rare']=()=>{let o=cover(-60,-26,360,'forest-sunny-2.jpg',.46)+rect(0,0,150,64,[[0,'#1a8aff',.7],[1,'#8ae8ff',0]])+glow(120,20,90,'#fff6b0',.9)+rays(120,16,190,'#fffbe0',.4,12,90,190,8);
o+=rect(0,112,150,82,[[0,'#8ae84a',0],[.15,'#5ac82a',.9],[1,'#14702a']]);
o+=tree(14,128,70,'#3ab03a','#b0f060','#145a24','#8a5228')+[[2,50],[18,38],[34,52],[12,66],[30,70],[42,60]].map(([x,y])=>apl(x,y,4)).join('');
o+=`<g transform="rotate(14 46 128)"><path d="M42 62V130M54 62V130" stroke="#4a2208" stroke-width="5"/><path d="M42 62V130M54 62V130" stroke="#e8ac64" stroke-width="2.800"/>${[72,84,96,108,120].map(y=>`<path d="M42 ${y}H54" stroke="#4a2208" stroke-width="4.400"/><path d="M42 ${y}H54" stroke="#e8ac64" stroke-width="2.400"/>`).join('')}</g>`;
o+=tree(140,124,54,'#3ab03a','#b0f060','#145a24','#8a5228')+[[130,58],[142,70],[146,54],[126,72]].map(([x,y])=>apl(x,y,3.600)).join('');
o+=glow(80,92,60,'#fffbd0',.75)+sh(80,127,46,7,.5,'#0a3a14')+chest('fruit-rare',80,129,84)+apl(22,134,6.400)+apl(34,139,5.600,'#8ad83a')+apl(130,135,6.400);
o+=grass(-2,26,146,'#2f9a2a','#7ad83a',10)+grass(122,154,148,'#2f9a2a','#7ad83a',10)+grass(-2,154,196,'#14702a','#3ab83a',18);
return o+sparkle([[62,58,4.6],[112,80,4],[92,46,3.4]])+motes(8,40,140,40,110,'#fff6a0',.9)};
// Epic: a picnic at sundown, lanterns in the trees
H['fruit-epic']=()=>{let o=rect(0,0,150,120,[[0,'#3a1a9a'],[.35,'#b03ac0'],[.68,'#ff7a7a'],[1,'#ffd27a']])+glow(75,92,84,'#fff0a0',1)+`<circle cx="75" cy="92" r="20" fill="#fffbe0"/>`+rays(75,92,170,'#fff0c0',.5,18,180,360,8);
for(let k=0;k<16;k++)o+=`<circle cx="${rr(0,150)}" cy="${rr(0,34)}" r="${rr(.4,.9)}" fill="#fff"/>`;
o+=hillc('M-4 102Q34 82 76 96T154 90V140H-4Z','#c86ab0','#7a2a90','#4a1460')+hillc('M-4 114Q40 102 84 109T154 105V196H-4Z','#7ac05a','#1a4a4a','#1a4a3a');
o+=tree(2,128,58,'#4a7a5a','#ffb07a','#2a1a4a','#5a2a3a')+tree(150,126,58,'#4a7a5a','#ffb07a','#2a1a4a','#5a2a3a')+bulbs(6,48,146,46,10,9,['#ffe04a','#ffb02a','#ff8ad0']);
o+=gingham('M24 116H126L148 148Q75 160 2 148Z','#ff4a8a');
o+=sh(75,130,46,7,.5,'#3a0a30')+chest('fruit-epic',75,132,84);
o+=sh(20,140,13,3,.4)+`<path d="M6 132A14 14 0 0 0 34 132Z" fill="#2a9a3a" stroke="#1a3a20" stroke-width="1.300"/><path d="M8.500 132A11.500 11.500 0 0 0 31.500 132Z" fill="#fff"/><path d="M10 132A10 10 0 0 0 30 132Z" fill="#ff3a5a"/>${[[15,135],[20,138],[25,135]].map(([x,y])=>`<ellipse cx="${x}" cy="${y}" rx=".9" ry="1.400" fill="#2a0a10"/>`).join('')}`+soda(130,142,.82,'#ffc02a');
return o+sparkle([[38,76,5],[112,74,5],[75,54,4]])+motes(12,10,140,50,125,'#ffe08a',1)};
// Legendary: the golden harvest
H['fruit-legendary']=()=>{let o=rect(0,0,150,120,[[0,'#ff9a1a'],[.5,'#ffd84a'],[1,'#fffbd0']])+glow(75,78,90,'#ffffff',1)+`<circle cx="75" cy="74" r="44" fill="#fffbe0" opacity=".55"/>`+rays(75,78,190,'#fffbd8',.85,20,0,360,9);
o+=hillc('M-4 98Q34 82 76 92T154 86V150H-4Z','#ffe07a','#e09a2a','#a8601a')+hillc('M-4 112Q40 100 84 108T154 102V196H-4Z','#ffd04a','#a8540c','#8a4a0c');
const wheat=(x,y,h,l,c)=>{let q=`<path d="M${x} ${y}Q${x+l*.3} ${y-h*.6} ${x+l} ${y-h}" fill="none" stroke="#a8600c" stroke-width="1.500"/>`;for(let k=0;k<5;k++){const X=x+l*(1-k*.06),Y=y-h+k*4.200;q+=`<ellipse cx="${X-2.200}" cy="${Y+1}" rx="1.700" ry="3.300" transform="rotate(-28 ${X-2.200} ${Y+1})" fill="${c}" stroke="#8a4a08" stroke-width=".6"/><ellipse cx="${X+2.200}" cy="${Y+1}" rx="1.700" ry="3.300" transform="rotate(28 ${X+2.200} ${Y+1})" fill="${c}" stroke="#8a4a08" stroke-width=".6"/>`}return q};
for(let k=0;k<13;k++)o+=wheat(rr(0,150),rr(112,120),rr(20,32),rr(-4,4),'#ffe27a');
for(const[x,l]of[[4,-3],[13,2],[22,-2],[30,4],[120,-4],[128,2],[137,-2],[146,3]])o+=wheat(x,138,rr(40,54),l,x%2?'#ffd23a':'#ffea8a');
o+=sh(75,130,48,8,.5,'#5a2404')+chest('fruit-legendary',75,134,92,{lc:'#fffbd0',sc:'#6a3a0a'});
const pump=(x,y,q)=>sh(x,y+q*.7,q*1.100,q*.3,.45)+`<g stroke="#7a2a04" stroke-width="1.200"><ellipse cx="${x-q*.5}" cy="${y}" rx="${q*.55}" ry="${q*.75}" fill="#ff8a1a"/><ellipse cx="${x+q*.5}" cy="${y}" rx="${q*.55}" ry="${q*.75}" fill="#ff8a1a"/><ellipse cx="${x}" cy="${y}" rx="${q*.55}" ry="${q*.8}" fill="#ffa83a"/><path d="M${x-1.500} ${y-q*.7}q0 -4 3 -6l2 2q-2 1 -2 4Z" fill="#3a8a2a"/></g>`;
o+=pump(17,138,11)+pump(134,139,10)+apl(36,145,5.400)+apl(116,146,5,'#8ad83a')+coinsat([[48,149],[102,150]],14);
return o+sparkle([[30,54,6],[120,56,6],[22,88,4.500],[128,92,5],[75,34,4.600]])+motes(14,10,140,34,130,'#fffbd0',1)};

// ---- Pet Shop
// Common: in the shop, by the window
const pwall=(a,b,c)=>{let o=rect(0,0,150,130,[[0,a],[1,b]]);for(let x=0;x<150;x+=20)o+=`<rect x="${x}" width="10" height="124" fill="#fff" opacity=".18"/>`;return o+[[14,44],[134,40],[30,92],[120,96],[62,30]].map(([x,y],k)=>paw(x,y,.9,c,.45)).join('')};
H['pet-common']=()=>{let o=pwall('#ff9ac8','#ffe0c0','#ff6aa8');
o+=`<rect x="44" y="36" width="62" height="60" rx="31" fill="#a8602c" stroke="#4a2208" stroke-width="1.800"/><clipPath id="pcw"><rect x="49" y="41" width="52" height="50" rx="25"/></clipPath><g clip-path="url(#pcw)">${rect(48,40,54,52,[[0,'#3ab0ff'],[.7,'#c8f6ff'],[1,'#e8ffe0']])}<ellipse cx="62" cy="92" rx="26" ry="14" fill="#6ad84a"/><ellipse cx="92" cy="94" rx="24" ry="16" fill="#4ac03a"/>${cld(66,60,20)}</g><path d="M75 41V91M49 66H101" stroke="#4a2208" stroke-width="3.400"/><path d="M75 41V91M49 66H101" stroke="#d8944c" stroke-width="1.900"/>`+glow(75,66,60,'#fffbe0',.7)+rays(75,62,150,'#fffbe0',.35,12,30,150,9);
o+=floor(118,75,60,26,5,'#e8a058','#d88a44','#8a4a1c',1)+`<rect y="114" width="150" height="5.500" fill="#fff4e4" stroke="#8a4a1c" stroke-width="1"/>`;
{const[g,d]=lg([[0,'#8ad8ff'],[1,'#2a8ae0']]);o+=d+`<ellipse cx="75" cy="134" rx="66" ry="15" fill="url(#${g})" stroke="#0a3a7a" stroke-width="1.500"/><ellipse cx="75" cy="134" rx="59" ry="12" fill="none" stroke="#fff" stroke-width="1.400" stroke-dasharray="5 4" opacity=".85"/>`}
o+=sh(75,130,32,6,.45)+chest('pet-common',75,133,60)+ballp(24,134,9,'#ff4a6a','#fff')+bone(125,137,1,-18);
return o+sparkle([[38,62,4.400],[116,70,4.200]])};
// Rare: the doghouse in its garden
H['pet-rare']=()=>{let o=rect(0,0,150,110,[[0,'#1a8af8'],[.6,'#7ad8ff'],[1,'#e8fdff']])+glow(118,18,84,'#fff6b0',.95)+rays(118,16,180,'#fffbe0',.4,14,70,190,8)+cld(38,46,44,.95)+cld(112,60,28,.8);
o+=puff(8,92,40,'#3ab04a','#a8ec6a','#1a6a30')+puff(144,90,44,'#3ab04a','#a8ec6a','#1a6a30')+puff(110,98,26,'#4ac04a','#b0f07a','#1f7a34');
o+=rect(-2,88,154,6,[[0,'#ffffff'],[1,'#c0d0e0']],'stroke="#5a7090" stroke-width="1"')+rect(-2,104,154,6,[[0,'#ffffff'],[1,'#c0d0e0']],'stroke="#5a7090" stroke-width="1"');for(let x=-2;x<152;x+=13)o+=`<path d="M${x} 118V82L${x+4.500} 76L${x+9} 82V118Z" fill="#fff" stroke="#5a7090" stroke-width="1.100"/><path d="M${x+2} 84V116" stroke="#d0dcec" stroke-width="1.600"/>`;
o+=hillc('M-4 116Q40 108 84 113T154 110V196H-4Z','#8ae84a','#14702a');
o+=glow(75,92,56,'#fffbe0',.6)+sh(75,130,46,7,.5,'#0a3a14')+chest('pet-rare',75,133,90);
o+=grass(-2,26,140,'#2f9a2a','#8ae83a',10)+grass(126,154,140,'#2f9a2a','#8ae83a',10)+ballp(20,140,8,'#ffb02a','#fff')+bone(130,142,1,16)+grass(-2,154,196,'#14702a','#3ab83a',18);
[[8,150,'#ff6fb0'],[40,148,'#fff'],[112,150,'#ffb02a'],[144,154,'#fff']].forEach(a=>o+=flower(...a,2.800));
return o+sparkle([[34,66,4.400],[116,58,4.200],[126,104,3.400]])};
// Epic: a velvet room at night
H['pet-epic']=()=>{let o=rect(0,0,150,130,[[0,'#0a1470'],[.6,'#1f58d0'],[1,'#7ac0ff']]);for(let y=0;y<6;y++)for(let x=0;x<8;x++)o+=paw(x*22+(y%2?11:0),16+y*20,.72,'#9ad0ff',.3);
o+=glow(75,84,74,'#fff0c8',1)+rays(75,84,150,'#fff6d8',.4,18,0,360,8);
const cu=(x0,q)=>{const[g,d]=lg([[0,'#8a0a50'],[.4,'#ff6ab0'],[.65,'#e01a80'],[1,'#5a0434']],1,0);return d+`<path d="M${x0} -2H${x0+q*36}Q${x0+q*34} 50 ${x0+q*9} 78Q${x0+q*16} 104 ${x0+q*13} 122H${x0-q*4}Z" fill="url(#${g})" stroke="#3e0424" stroke-width="1.300"/><path d="M${x0+q*-2} 78H${x0+q*13}" stroke="#5a2a04" stroke-width="6"/><path d="M${x0+q*-2} 78H${x0+q*13}" stroke="#ffd04a" stroke-width="3.600"/>`};
o+=cu(0,1)+cu(150,-1)+bulbs(-2,32,152,32,6,10,['#ffe04a','#ff9af0','#8af0ff']);
o+=floor(118,75,60,26,5,'#3a62d8','#2a4ab8','#0a1450',1)+rect(0,116,150,78,[[0,'#8ac0ff',.2],[1,'#060a40',.65]]);
{const[g,d]=lg([[0,'#ff8ae0'],[.5,'#e03ab8'],[1,'#8a1480']]);o+=sh(75,146,64,8,.5,'#1a0440')+d+`<path d="M16 128Q10 138 18 146Q75 154 132 146Q140 138 134 128Q75 122 16 128Z" fill="url(#${g})" stroke="#4a0450" stroke-width="1.500"/><path d="M17 132Q75 126 133 132" fill="none" stroke="#ffe0fa" stroke-width="1.600" opacity=".8"/>`+[[15,130],[135,130],[17,146],[133,146]].map(([x,y])=>`<circle cx="${x}" cy="${y}" r="3.400" fill="#ffd04a" stroke="#5a2a04" stroke-width="1"/>`).join('')}
o+=sh(75,133,46,6,.5,'#2a0440')+chest('pet-epic',75,136,88);
return o+sparkle([[40,62,5],[112,60,5],[34,104,4],[120,102,4],[75,46,4]])+motes(10,10,140,50,120,'#ffc8ff',.9)};
// Legendary: the palace over the clouds
H['pet-legendary']=()=>{let o=rect(0,0,150,192,[[0,'#1a5af0'],[.3,'#5ab8ff'],[.55,'#ffe8a0'],[1,'#ffb04a']])+glow(75,80,90,'#fffbe0',1)+rays(75,82,190,'#fff6c0',.8,20,0,360,9);
const tw=(x,y,w,h,c)=>{const[g,d]=lg([[0,'#e8d0a0'],[.4,'#fffbf0'],[1,'#d0a868']],1,0),[g2,d2]=lg([[0,c[0]],[1,c[1]]]);return d+d2+`<rect x="${x-w/2}" y="${y}" width="${w}" height="${h}" fill="url(#${g})" stroke="#8a5a1a" stroke-width="1.100"/><path d="M${x-w/2-3} ${y}L${x} ${y-w*1.300}L${x+w/2+3} ${y}Z" fill="url(#${g2})" stroke="#1a2a7a" stroke-width="1.200" stroke-linejoin="round"/><path d="M${x} ${y-w*1.300}v-9" stroke="#8a5a1a" stroke-width="1.300"/><path d="M${x} ${y-w*1.300-9}l9 3l-9 3Z" fill="#ff3a5a" stroke="#7a0a20" stroke-width=".8"/><path d="M${x-2.600} ${y+15}v-5a2.600 2.600 0 0 1 5.200 0v5Z" fill="#5a3ab0" stroke="#8a5a1a" stroke-width=".8"/>`};
const B=['#6a9aff','#2a4ae0'];o+=tw(20,70,18,60,B)+tw(130,70,18,60,B)+tw(42,56,15,70,B)+tw(108,56,15,70,B)+rect(28,84,94,40,[[0,'#fffbf0'],[1,'#e0c080']],'stroke="#8a5a1a" stroke-width="1.100"');
for(let x=28;x<120;x+=12)o+=`<rect x="${x}" y="79" width="7" height="7" fill="#fffbf0" stroke="#8a5a1a" stroke-width="1"/>`;
o+=glow(75,88,52,'#fffbe0',.9)+cld(10,120,60,1)+cld(142,120,60,1)+cld(74,124,90,1);
{const[g,d]=lg([[0,'#fff2a0'],[.4,'#ffc42a'],[1,'#b0600c']]);o+=sh(75,146,62,8,.4,'#5a2a04')+d+`<path d="M14 132V144Q75 158 136 144V132Z" fill="url(#${g})" stroke="#5a2404" stroke-width="1.500"/><ellipse cx="75" cy="132" rx="61" ry="11" fill="#ffe88a" stroke="#5a2404" stroke-width="1.500"/><ellipse cx="75" cy="131.500" rx="53" ry="8" fill="#3a6af0" stroke="#1a2a8a" stroke-width="1"/>`}
o+=sh(75,133,42,6,.5,'#0a1040')+chest('pet-legendary',75,136,86,{lc:'#fffbd0',sc:'#1a1a7a'});
o+=rect(0,150,150,42,[[0,'#fff',0],[.5,'#fff',.5],[1,'#ffe0b0',.9]])+cld(18,160,64,1)+cld(132,162,64,1)+cld(75,172,110,1)+coinsat([[20,146],[131,146],[33,151],[117,151]],14);
return o+sparkle([[30,48,5.500],[120,50,5.500],[16,98,4.500],[134,98,4.800],[75,36,4.600]])+motes(12,10,140,34,130,'#fffbd0',1)};
const catface=(x,y,q,c)=>'<g transform="translate('+x+' '+y+') scale('+q+')"><path d="M-7.500 -1.500L-7 -8.500L-2.600 -5.600H2.600L7 -8.500L7.500 -1.500Q8.500 6.500 0 6.800Q-8.500 6.500 -7.500 -1.500Z" fill="'+c+'" stroke="'+c+'" stroke-width="1.200" stroke-linejoin="round"/><circle cx="-3" cy="0" r="1.250" fill="#fff8ea"/><circle cx="3" cy="0" r="1.250" fill="#fff8ea"/><path d="M-1.700 2.600Q0 4.400 1.700 2.600" stroke="#fff8ea" stroke-width="1.100" fill="none" stroke-linecap="round"/></g>';
const RAR={common:['#d8b48c','#a8744a'],rare:['#6ac0ff','#1a72e8'],epic:['#d88aff','#9a2ae8'],legendary:['#ffe04a','#ff9a0a']};
// the top's shade under each name, in the name's own ink (ShopChestCards.cs writes the name)
const CINK={'snack-common':'#7a2a0a','snack-rare':'#7a0a24','snack-epic':'#3a0a78','snack-legendary':'#7a1404','fruit-common':'#0e5a2a','fruit-rare':'#0e5a2a','fruit-epic':'#5a0a6a','fruit-legendary':'#7a3a00','pet-common':'#8a1458','pet-rare':'#0a4a8a','pet-epic':'#3a0a78','pet-legendary':'#0a2a88'};
const chestCard=k=>{seed=7;const z=k.split('-')[1],r=RAR[z],c='c'+uid++,[fr,fd]=lg([[0,'#fff0b0'],[.25,'#f0b040'],[.7,'#c0761c'],[1,'#8a4a10']]),s='★ '+z.toUpperCase()+' ★',tw=z.length*7+38,[tg,td]=lg([[0,r[0]],[1,r[1]]]);
return`<rect x="2" y="7" width="156" height="203" rx="21" fill="#3a1500" opacity=".45" filter="url(#b2)"/><rect x="-1.5" y="-1.5" width="163" height="209" rx="22" fill="#5e3410"/>${fd}<rect width="160" height="202" rx="20.5" fill="url(#${fr})"/><rect x="3.4" y="3.4" width="153.2" height="195.2" rx="17.6" fill="#5e3410"/><g transform="translate(5 5)"><clipPath id="${c}"><rect width="150" height="192" rx="16"/></clipPath><g clip-path="url(#${c})" style="isolation:isolate"><g transform="translate(75 0) scale(1.07) translate(-75 -3)">${H[k]()}</g>${rect(0,0,150,36,[[0,CINK[k],.55],[1,CINK[k],0]])}<rect x=".8" y=".8" width="148.4" height="190.4" rx="15.4" fill="none" stroke="#fff" stroke-opacity=".4" stroke-width="1.3"/></g></g>`
+`${td}<rect x="${80-tw/2}" y="-7.5" width="${tw}" height="18" rx="9" fill="#3a1500" opacity=".5"/><rect x="${80-tw/2}" y="-9" width="${tw}" height="18" rx="9" fill="url(#${tg})" stroke="#fff" stroke-width="1.6"/>`+tx(s,80,3.7,9.6,{f:'N',c:z=='legendary'?'#6a2a00':'#fff',w:0})};
// the icon at a card's top right: who's inside
const whoIcon=()=>{const[g,d]=lg([[0,'#fffdf2'],[1,'#ffdf9a']]),r=14.5;return`${d}<circle cy="2.4" r="${r+1.6}" fill="#3a1500" opacity=".75"/><circle r="${r+1.6}" fill="#5e3410"/><circle r="${r+.2}" fill="#f0b040"/><circle r="${r-2}" fill="url(#${g})"/>`+catface(-4.6,1,.58,'#c98a4a')+catface(4.6,1,.58,'#c98a4a')+catface(0,1.4,.86,'#6a2f10')};

// ---- the pictures: [name, folder, x, y, w, h (the box drawn), pixels a unit, its drawing]
const GEMS=`<defs>${Array.from({length:8},(_,i)=>`<image id="G${i}" href="src/gem-${i}.png" x="-50" y="-50" width="100" height="100"/>`).join('')}</defs>`;
const D='Shop/deals/',C='Chests/gemcard/',P=[];
const add=(n,dir,box,k,f)=>P.push([n,dir,box,k,f]);
const scene=(n,k=n,part='')=>add(n,D,[-13,-19,356,300],3,()=>{PART.v=part;const h=part=='front'?`<clipPath id="fc"><rect width="318" height="250" rx="21"/></clipPath><g transform="translate(6 6)" clip-path="url(#fc)">${(seed=7,S[k]())}</g>`:card(k,0,0);PART.v='';return h});
for(const k of['noads','streak','streak0','starter','snack','fruit','pet'])scene(k);
scene('mega','mega','back');
// (its near coins and gems lie in front of the chests, which the app puts on the pile)
add('mega-front',D,[6,150,318,106],3,()=>{PART.v='front';seed=7;const h=`<clipPath id="fc"><rect width="318" height="250" rx="21"/></clipPath><g transform="translate(6 6)" clip-path="url(#fc)">${S.mega()}</g>`;PART.v='';return h});
// the Gems tab's packs
for(const k in G)add('pack-'+k,D,[-5,-4,134,220],3,()=>packCard(k));
// the Coins tab's
for(const k in M)add('coin-'+k,D,[-5,-4,200,220],3,()=>coinCard(k));
// the Chests tab's: the cards, and the icon on them
for(const k in H)add('card-'+k,D,[-5,-12,170,228],3,()=>chestCard(k));
add('who',D,[-17,-17,34,37],4,whoIcon);
// a bundle's chest, of any group: 100 wide, standing at (60, 100)
for(const f of fs.readdirSync(path.join(RES,'Shop/img/gc')).filter(f=>/-(epic|legendary)-grow\.png$/.test(f)))add('chest-'+f.replace('-grow.png',''),D,[0,0,120,108],3.2,()=>{const b=fs.readFileSync(path.join(RES,'Shop/img/gc',f));Z['@'+f]=[b.readUInt32BE(16),b.readUInt32BE(20)];return thing('@'+f,60,100,100,{lc:'#fffbd0',sc:'#5a3a9a',la:.5,sa:.42,d:-1,sc2:'#2a1030',ca:.5})});
// the gem jar: the cave with the jar's back, the gems in it (a picture every 100), the gems on their way, all that's in front
const jl=(l,h)=>{LAY=l;seed=7;const o=S.jar();LAY='';return l=='bg'?null:`<clipPath id="fc"><rect width="318" height="250" rx="21"/></clipPath><g transform="translate(6 6)" clip-path="url(#fc)">${o}</g>`};
add('jar',D,[-13,-19,356,300],3,()=>{LAY='bg';const o=card('jar',0,0);LAY='';return o});
add('jar-front',D,[6,6,318,250],3,()=>jl('front'));
for(let n=0;n<=15;n++)add('jar-'+n,D,[40,86,114,122],3,()=>`${GEMS}<clipPath id="JC"><path d="${J}"/></clipPath><g transform="translate(6 6)"><g transform="${JT}"><g clip-path="url(#JC)">${SLOT.slice(0,n*10).map(s=>g1(s)).join('')}${n<15?arcAt(n*100,.3).inn:''}</g></g></g>`);
add('jar-arc',D,[78,6,170,104],3,()=>`${GEMS}<g transform="translate(6 6)">${arcAt(0,.3).air}</g>`);
// the pop-up: the jar in three layers, its heap in strips of 20 gems (a strip a video), the lid, the plaque, the bits
const pp=(n,box,k,f)=>add('pop-'+n,D,box,k,()=>`<defs>${POPD}</defs>${GEMS}`+f());
pp('jar',[-5,-1,99,120],4.8,()=>`<ellipse cx="44.5" cy="112" rx="40" ry="4" fill="#000" opacity=".5"/><path d="${JB}" fill="#45189a" stroke="#45189a" stroke-width="6" stroke-linejoin="round"/><path d="${JB}" fill="url(#GG)"/><rect x="14.5" y="8" width="60" height="16" rx="8" fill="#45189a"/><ellipse cx="44.5" cy="14.5" rx="27" ry="4.6" fill="#7a3ae0"/>`);
const heapTop=n=>n?Math.min(...HS.slice(0,n).map(s=>s[1]))-3:113;
const STRIPS=[];for(let k=0;k<15;k++){const g=HS.slice(k*20,k*20+20),y0=Math.max(18,Math.floor(Math.min(...g.map(s=>s[1]-s[2]*.75)))),y1=Math.min(113,Math.ceil(Math.max(...g.map(s=>s[1]+s[2]*.75))));STRIPS.push([y0,y1]);
pp('heap-'+k,[0,y0,89,y1-y0],4.8,()=>`<g clip-path="url(#JB)"><rect y="${heapTop(k*20+20)}" width="89" height="${heapTop(k*20)-heapTop(k*20+20)}" fill="#7a4ae0" opacity=".5"/>${g.map(s=>g1(s)).join('')}</g>`)}
pp('glass',[-5,-1,99,120],4.8,()=>`<g clip-path="url(#JB)"><rect width="89" height="113" fill="#e1f2ff" opacity=".14"/><rect x="9" y="44" width="7" height="50" rx="3.5" fill="#fff" opacity=".7"/><rect x="10" y="98" width="5" height="5" rx="2.5" fill="#fff" opacity=".6"/><rect x="76" y="52" width="4" height="30" rx="2" fill="#fff" opacity=".45"/></g><path d="${JB}" fill="none" stroke="#fff" stroke-width="2.5" stroke-linejoin="round"/><path d="M15.5 14.5Q44.5 21 73.5 14.5V20Q73.5 23 70.5 23H18.5Q15.5 23 15.5 20Z" fill="#e8f4ff" stroke="#45189a" stroke-width="2.5" stroke-linejoin="round"/><path d="M20 19.6Q44.5 23 69 19.6" stroke="#fff" stroke-width="2" fill="none" stroke-linecap="round"/>`);
pp('lid',[10,-2,69,21],4.8,()=>lidS);
pp('shape',[-3,14,95,101],3,()=>`<path d="${JB}" fill="none" stroke="#fff" stroke-width="2.6" stroke-linejoin="round"/>`);
pp('plaque',[-2,-2,264,60],3,()=>`<rect y="4" width="260" height="52" rx="18" fill="#3b1d0a"/><rect width="260" height="52" rx="18" fill="url(#PG)" stroke="#3b1d0a" stroke-width="2.5"/><rect x="5" y="4" width="250" height="20" rx="14" fill="#fff" opacity=".12"/><rect x="16" y="12" width="228" height="28" rx="14" fill="#2a0b60" stroke="#fff" stroke-width="2.4"/>`);
pp('bar',[0,0,222,22],3,()=>`<rect width="222" height="22" fill="url(#MG)"/><rect y="3" width="222" height="4" fill="#fff" opacity=".5"/>`);
const BITS=['<rect x="-3" y="-7" width="6" height="14" rx="2"/>','<circle r="5.5"/>','<path d="M0 -7L2 -2.2 7 -2 3 1.4 4.4 6.4 0 3.6 -4.4 6.4 -3 1.4 -7 -2 -2 -2.2Z"/>','<path d="M0 6C-8 0 -6 -6 -2.5 -5.5Q-.5 -5 0 -3Q.5 -5 2.5 -5.5C6 -6 8 0 0 6Z"/>'];
['#ff6b8b','#ffd23f','#5fd6a6','#5cc4ff','#b98cff','#ff9f45','#ffffff'].forEach((c,i)=>pp('bit-'+i,[-9,-9,18,18],3.4,()=>`<g fill="${c}" stroke="#2a1608">${BITS[i%4]}</g>`));
pp('star',[-13,-13,26,26],3,()=>star(0,0,12));
pp('ring',[-10,-10,20,20],3,()=>'<circle r="8.7" fill="none" stroke="#fff" stroke-width="1.5"/>');
pp('trail',[-2,-12,4,24],4.8,()=>'<path d="M0 -10V10" stroke="#d9ccff" stroke-width="2.2" stroke-linecap="round" opacity=".4"/>');
// the +1,500 card: (0, 0) its middle, 200 x 280
const cc=(n,box,k,f)=>add(n,C,box,k,()=>`<defs>${CARDD}</defs>${GEMS}`+f());
const shade=`<ellipse cy="${HH+6}" rx="${HW*.9}" ry="8" fill="#000" opacity=".35"/>`;
cc('front',[-112,-156,224,312],3.4,()=>shade+cardFront());
// (a gem pack's: the ribbon empty, the app writes the pack's name on it)
cc('front-pack',[-112,-156,224,312],3.4,()=>shade+cardFront(''));cc('back',[-112,-156,224,312],2.4,()=>shade+cardBack());
for(const k of'pvbg')cc('crystal-'+k,[-12,-66,24,68],3.4,()=>xtal(0,0,20,64,0,CP[k],'#1c0450',1.1));
cc('gems',[-66,112,132,40],3.4,()=>ribbon(117,48,24,'GEMS',17));
// (the hill the Gold Vault's coins make as they pour out of it, chest-coins.js vault(), ChestDoor.cs)
add('vault-spill',C,[14,92,140,57],4.5,()=>{seed=19;return chp(84,102,138,t=>14+46*Math.pow(t,.8),21,{step:.4})+star(70,108,4.4)+star(112,122,4)+star(46,130,3.6)});
cc('front-coin',[-112,-156,224,312],3.4,()=>`<defs>${COIND}</defs>`+shade+coinFront());cc('back-coin',[-112,-156,224,312],2.4,()=>`<defs>${COIND}</defs>`+shade+coinBack());cc('coins',[-66,112,132,40],3.4,()=>`<defs>${COIND}</defs>`+kribbon(117,48,24,'COINS',17));
cc('foil',[-38,0,76,8],2,()=>'<rect x="-38" width="76" height="8" fill="url(#cFoil)"/>');
cc('ring',[-108,-148,216,296],2,()=>`<path d="${rrect(HW,HH,20)}" fill="none" stroke="#fff" stroke-width="7"/>`);
cc('white',[-105,-147,210,294],.8,()=>`<path d="${rrect(HW*1.05,HH*1.05,21)}" fill="#fff"/>`);
cc('light',[-100,-100,200,200],1,()=>'<circle r="100" fill="url(#cLt)"/>');cc('star',[-13,-13,26,26],3,()=>star(0,0,12));

const only=process.argv.slice(2);
const srv=http.createServer((q,r)=>{const u=decodeURIComponent(q.url).slice(1),f=u.startsWith('src/@')?path.join(RES,'Shop/img/gc',u.slice(5)):[path.join(__dirname,u),path.join(__dirname,u.replace(/\.\w+$/,".webp"))].find(x=>fs.existsSync(x))||u;fs.readFile(f,(e,b)=>{if(e){console.log('missing',u);r.statusCode=404;return r.end()}r.setHeader('content-type',{'.html':'text/html','.png':'image/png','.jpg':'image/jpeg','.webp':'image/webp','.ttf':'font/ttf'}[path.extname(f)]||'text/plain');r.end(b)})});
srv.listen(0,'127.0.0.1',async()=>{const b=await chromium.launch(),todo=P.filter(([n])=>!only.length||only.includes(n));
const work=async()=>{for(let j;(j=todo.shift());){const[n,dir,[x,y,w,h],k,f]=j;for(const q in FL)delete FL[q];const pre=n+'-';
let svg=f();const html=`<!doctype html><meta charset=utf-8><style>@font-face{font-family:F;src:url(src/fredoka.ttf)}@font-face{font-family:N;src:url(src/nunito.ttf)}body{margin:0}svg{display:block}</style><svg id="r" width="${w}" height="${h}" viewBox="${x} ${y} ${w} ${h}">${defs}${svg}</svg>`;
const t=path.join(__dirname,`.page-${n}.html`);fs.writeFileSync(t,html);const p=await b.newPage({viewport:{width:Math.ceil(w),height:Math.ceil(h)},deviceScaleFactor:k});p.on('pageerror',e=>console.log(n,e.message));
await p.goto(`http://127.0.0.1:${srv.address().port}/.page-${n}.html`,{waitUntil:'load'});await p.evaluate(()=>document.fonts.ready);fs.unlinkSync(t);
fs.mkdirSync(RES+dir,{recursive:true});await p.locator('#r').screenshot({path:RES+dir+n+'.png',omitBackground:true});await p.close();console.log(dir+n)}};
await Promise.all([work(),work(),work()]);await b.close();srv.close();
if(!only.length)fs.writeFileSync(RES+D+'heap.json',JSON.stringify({strips:STRIPS,slots:HS.map(a=>a.map((v,i)=>i<4?+v.toFixed(2):v))}))});
