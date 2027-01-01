// ================= the shots =================
const SHOTS=[['play',0,3.8],['kick',3.8,6.9],['sun',6.9,8.9],['boba',8.9,13.1],['still',13.1,14.7],['shake',14.7,16.7],['crack',16.7,17.7],['huddle',17.7,19.2],['burst',19.2,22.8],['bun',22.8,24.3],['pop',24.3,25.9],['ice',25.9,28.0],['wave',28.0,29.8],['map',29.8,32.9],['end',32.9,39.9]];
const DUR=39.9,FIN={dark:11.5,turn:20.6,day:22.8,open:20.5},BLUR=['kick','sun','shake','crack','huddle','burst','bun','pop','ice','wave'];
function snack(g,t,o={}){sky(g,t,o.sky);lay(g,'snack_ground');lay(g,'snack_beach');lay(g,'snack_tb');lay(g,'snack_yard');lay(g,'snack_path');(o.house||(g=>snackHouse(g,FULL)))(g);lay(g,'snack_bushes');lay(g,'snack_ft1');}
// the snack house in parts, each with its own drop / squash
const FULL={fries:1,lw:1,bun:0,bunS:0,straw:1,rw:1,pop:1,ice:0,iceS:0,fudge:1,cherry:0,mid:1};
function snackHouse(g,h){const P=n=>'snack_h_'+n;lay(g,P('base'));
 if(h.fries>0)lay(g,P('fries'),1,g=>{g.translate(0,-(1-Math.min(1,h.fries))*160);about(268,130,1,1,(h.friesR||0))(g)});
 if(h.lw>0)lay(g,P('lwall'),1,about(340,300,1+(1-h.lw)*.25,h.lw));
 if(h.lw>0&&h.bun>-400)lay(g,P('bun'),1,g=>{g.translate(0,h.bun);about(340,163,1+h.bunS*.5,1-h.bunS,h.bunR||0)(g)});
 if(h.straw>0)lay(g,P('straw'),1,g=>{g.translate(20*(1-h.straw),-150*(1-h.straw));about(706,118,1,1,h.strawR||0)(g)});
 if(h.rw>0)lay(g,P('rwall'),1,about(660,300,1+(1-h.rw)*.25,h.rw));
 if(h.pop>0)lay(g,P('pop'),1,about(660,158,.5+.5*Math.min(1.1,h.pop),h.pop));
 if(h.rw>0)lay(g,P('rim'),1,about(660,300,1+(1-h.rw)*.25,h.rw));
 if(h.ice>-400){lay(g,P('ice'),1,g=>{g.translate(0,h.ice);about(500,187,1+h.iceS*.55,1-h.iceS)(g)});
  if(h.fudge>0)lay(g,P('fudge'),1,g=>{about(500,187,1+h.iceS*.55,1-h.iceS)(g);g.beginPath();const y=112+58*h.fudge;g.moveTo(440,100);g.lineTo(560,100);for(let i=0;i<=12;i++)g.lineTo(560-i*10,y+(i%2?-5:4)*(h.fudge<1?1:0)+(h.fudge>=1?20:0));g.closePath();g.clip()});
  if(h.cherry>-300)lay(g,P('cherry'),1,g=>{g.translate(0,h.cherry);about(500,118,1,1,h.cherryR||0)(g)});}
 if(h.mid>0){lay(g,P('mid'),1,about(500,300,1+(1-h.mid)*.2,h.mid));}
 if(h.lw>0&&h.rw>0&&h.mid>0)lay(g,P('feet'));}
// kernels and sprinkles thrown up, falling back
function shower(g,x,y,age,o={}){if(age<0)return;view(g,o.p||1);for(let i=0;i<(o.n||30);i++){const a=-1.57+(rnd(i,o.seed||3)-.5)*(o.spread||1.8),v=(o.v||170)*(.4+.6*rnd(i,5)),T=age*(o.speed||1),X=x+(rnd(i,8)-.5)*(o.w||10)+Math.cos(a)*v*T,Y=y+Math.sin(a)*v*T+.5*(o.gr||240)*T*T;if(Y>(o.floor||999))continue;if(o.spr&&i%o.spr===0)sprinkle(g,X,Y,(o.r||5)*.8,i+T*7,SPR[i%6]);else kernel(g,X,Y,(o.r||5)*(.6+.6*rnd(i,6)),i+T*(4*rnd(i,7)-2),i,o.blur)}}
// the crack that runs from the door to us, k = how far it has got, w = how wide open
const CR=(()=>{const p=[];for(let i=0;i<=16;i++){const u=i/16,y=314+u*u*190+u*4;p.push([500+(rnd(i,31)-.5)*(8+u*46),y,u])}return p})();
function crack(g,k,w,glow=1){view(g);const n=CR.filter(p=>p[2]<=k);if(n.length<2)return;const side=(q,s,m)=>[q[0]+s*(1.2+q[2]*q[2]*15)*w*m*(1-.85*ss(k-.18,k+.001,q[2]))*(.7+.6*rnd(q[1],s)),q[1]];const poly=(m)=>{g.beginPath();n.forEach((q,i)=>{const a=side(q,-1,m);g[i?'lineTo':'moveTo'](a[0],a[1])});[...n].reverse().forEach(q=>{const a=side(q,1,m);g.lineTo(a[0],a[1])});g.closePath()};
 g.lineJoin='round';const br=[];n.forEach((q,i)=>{if(i%2&&i>1&&q[2]<k-.08){const s=i%4===1?1:-1,L=(10+q[2]*55)*Math.min(1,(k-q[2])*3);br.push([[q[0],q[1]],[q[0]+s*L*.5,q[1]+L*.05],[q[0]+s*L,q[1]+L*.16]])}});
 g.strokeStyle='#4a2a20';br.forEach(b=>{g.lineWidth=1+w*2.2;g.beginPath();b.forEach((q,i)=>g[i?'lineTo':'moveTo'](q[0],q[1]));g.stroke()});
 g.fillStyle='#4a2a20';poly(1.55);g.fill();const q=g.createLinearGradient(0,310,0,500);q.addColorStop(0,'#fff6c8');q.addColorStop(.5,'#ffd25a');q.addColorStop(1,'#ff9a2e');g.fillStyle=q;poly(.95);g.fill();
 g.globalCompositeOperation='lighter';g.strokeStyle=`rgba(255,190,80,${.8*glow})`;br.forEach(b=>{g.lineWidth=.8+w;g.beginPath();b.forEach((q,i)=>g[i?'lineTo':'moveTo'](q[0],q[1]));g.stroke()});
 n.forEach((c,i)=>{const r=(14+c[2]*46)*w*glow;puff(g,c[0],c[1],r,.32*glow,GLOW)});
 for(let i=1;i<n.length;i++){const c=n[i],h=(50+c[2]*170)*w*glow*(.7+.5*rnd(i,77)),v=(3+c[2]*16)*w;const l=g.createLinearGradient(0,c[1],0,c[1]-h);l.addColorStop(0,`rgba(255,214,110,${.30*glow})`);l.addColorStop(1,'rgba(255,214,110,0)');g.fillStyle=l;const b=(c[0]-500)*.5;g.beginPath();g.moveTo(c[0]-v,c[1]);g.lineTo(c[0]+v,c[1]);g.lineTo(c[0]+b+v*2.4,c[1]-h);g.lineTo(c[0]+b-v*2.4,c[1]-h);g.fill()}
 g.globalCompositeOperation='source-over';}
function rubble(g,t,n,a){view(g);for(let i=0;i<n;i++){const u=(t*1.6+rnd(i,1))%1,x=440+rnd(i,2)*130+(rnd(i,6)-.5)*90*u,y0=330+rnd(i,3)*130,h=(16+40*rnd(i,4))*a*4*u*(1-u),r=1.3+3*rnd(i,5)*(y0-300)/100;g.save();g.translate(x,y0-h);g.rotate(t*6+i);g.fillStyle=i%3?'#8a5c3a':'#c79a62';g.strokeStyle='#4a2a20';g.lineWidth=.5;g.beginPath();g.moveTo(-r,-r*.4);g.lineTo(r*.2,-r);g.lineTo(r,r*.3);g.lineTo(-r*.3,r*.8);g.closePath();g.fill();g.stroke();g.restore()}}
// the squad's places on the lawn while they play
const bao=(g,t,h,dip,s=66)=>{tramp(g,296,392,60,dip);person(g,'bao_up',t,296,391+dip,s,{lift:h,noCast:h>2,shadow:.5,sx:1-Math.min(.12,h/1500)+(h<3?.08:0),sy:1+Math.min(.1,h/1500)-(h<3?.12:0)})};
function saw(g,t){const a=.20*Math.sin(t*3.1),x=432,y=372,w=112,c=Math.cos(a),s=Math.sin(a);person(g,'sunny_see',t,x-w*.42*c,y-24-w*.42*s,44,{rot:a*.6,shadow:0});person(g,'churro_see',t,x+w*.42*c,y-24+w*.42*s,48,{rot:a*.6,shadow:0});seesaw(g,x,y,w,a);}
// 1 ---- playtime, wide: past the big tree, over the lawn
R.play=(g,t,d)=>{LT=LIGHTS.gold;const u=ss(0,1,t/d);cam(lerp(360,520,u),lerp(200,283,u),lerp(1.34,1.15,u));hand(t,.8);clr(back);classic(back.g,t);lay(back.g,'classic_fb');bgd(g,.9);
 person(g,'toco_cheer',t,640,352,42);person(g,'flossie_cheer',t+.4,704,346,50);person(g,'scoop_cheer',t,752,348,48);
 goalBack(g);saw(g,t);const j=jump(t+.5,1.25,86);bao(g,t,j[0],j[1]);
 person(g,'noodle_cheer',t+.8,586,366,48);person(g,'frybo_keep',t+.6,804,402,70);goalFront(g);const bk=clamp(t/1.0-2.2);ballShadow(g,668,428,7,0);person(g,'dunkie_kick',0,640,424,74,{rot:.02*Math.sin(t*6)});const bh=14*Math.abs(Math.sin(t*4.6));ball(g,672,421-bh,7,t*2);person(g,'boba_wide',t,540,436,76);
 clr(front);lay(front.g,'classic_ft2',1.5);lay(front.g,'classic_ft3',1.3);put(g,front,5);const s=toS(150,128,.3);rays(g,s[0],s[1],t,.13,{n:11});motes(g,t,34,.5)};
// 2 ---- the kick
R.kick=(g,t,d)=>{LT=LIGHTS.gold;const c=1.02,f=seg(c,c+.62,t),w=ss(c-.02,c+.5,t),hero=ss(1.1,2.0,t);cam(lerp(648,790,w)+t*2,lerp(367,352,w),lerp(2.85,2.55,w)+.09*t);hand(t,.6);hit(t,c,16);hit(t,c+.62,9);
 clr(back);classic(back.g,t+4);person(back.g,'flossie_cheer',t,712,346,52);person(back.g,'toco_cheer',t,664,344,44);person(back.g,'scoop_cheer',t,762,344,50);bgd(g,4.5);
 const bul=t>c+.62?22*Math.exp(-(t-c-.62)*3)*Math.cos((t-c-.62)*13):0,bx=lerp(672,848,f),by=lerp(420,360,f)-24*Math.sin(f*3.14),X=t>c+.62?846+bul*.7:bx,Y=t>c+.62?Math.min(400,360+90*Math.pow(t-c-.62,2)):by;goalBack(g,Math.max(0,bul),846,360);
 if(t>c+.5)ball(g,X,Y,8.4,t*16);
 // the keeper: watches, crouches, flies
 const dv=seg(c+.12,c+1.55,t),q=eo(dv);if(t<c+.12)person(g,'frybo_keep',t+.4,806,402,78);else person(g,'frybo_dive',t-c+.1,806-14*q,402,78,{lift:46*Math.sin(Math.min(1,dv*1.02)*2.2),rot:-.62*q,sx:1+.05*q,sy:1-.02*q});goalFront(g);
 const kt=t<c?lerp(0,.72,Math.pow(t/c,1)):.72+(t-c)*.8;person(g,'dunkie_kick',kt,642,424,86,{lift:t>c?10*Math.sin(seg(c,c+.4,t)*3.14):0});if(t<=c+.5){ballShadow(g,bx,428,8,430-by);if(f>0&&f<1)for(let i=1;i<5;i++){g.globalAlpha=.16/i;const F=clamp(f-i*.05);ball(g,lerp(672,848,F),lerp(420,360,F)-24*Math.sin(F*3.14),8.4,t*16);}g.globalAlpha=1;ball(g,bx,by,8.4,t*(f>0?22:0))}
 if(t>c){const a=t-c;view(g);for(let i=0;i<16;i++){const k=eo(a/.7),x=668+(rnd(i,1)-.2)*60*k,y=428-(14+36*rnd(i,2))*4*(a*1.4)*(1-a*1.4);if(a<.7){g.fillStyle=i%2?'#5fae3c':'#8a5c3a';g.fillRect(x,y,1.8,2.6)}}burst(g,668,430,a,{n:12,v:34,r:10,a:.7,d:.7})}
 clr(front);grass(front.g,t);put(g,front,8);motes(g,t+3,24,.45)};
// 3 ---- up into the sun
R.sun=(g,t,d)=>{LT={...LIGHTS.gold,cool:[80,36,110,.55],warm:[255,214,130,.5],rimA:1};const u=t/d,h=t<.16?0:455*eo(seg(.16,1.35,t))+12*Math.sin(u*3),dip=t<.16?13*Math.sin(t/.16*3.14):0;cam(300,Math.min(352,391-h-40+30*(1-seg(.16,1,t))),2.5+.2*u);CAM.r=.05*Math.sin(u*2);hand(t,.5);hit(t,.12,8);
 const [px,py]=toS(296,391-h-44);const sc=(CAM.z-1)*.3+1,k=eo(seg(.35,1.3,t));const sx=500+((px-W/2)/(sc*U))+(CAM.x-500)*.3+30,sy=300+((py-H/2)/(sc*U))+(CAM.y-300)*.3-22+190*(1-k);
 clr(back);classic(back.g,t+8,{sky:{sunX:sx,sunY:sy,sunR:2.1,n:14}});view(back.g,.5);for(let i=0;i<6;i++){const cc=clouds();back.g.globalAlpha=.95;back.g.drawImage(cc[i%3],150+i*120+t*5,-60+70*rnd(i,3),190,99)}back.g.globalAlpha=1;bgd(g,2.2);const s=toS(sx,sy,.3);if(k>.3)rays(g,s[0],s[1],t,.24*ss(.3,1,k),{n:18});tramp(g,296,392,60,dip);
 person(g,'bao_up',.35+t*.8,296,391+dip,82,{lift:h,shadow:t<.3?.4:0,noCast:1,rot:.16*Math.sin(t*2.1),sx:t<.16?1.1:.95+.05*u,sy:t<.16?.88:1.06-.05*u});motes(g,t+5,46,.8)};
// 4 ---- boba feels it
R.boba=(g,t,d)=>{const L=ss(1.1,3.4,t);LT=mixL('gold','dread',L);const pun=.0+.10*ss(1.2,1.3,t)+.14*ss(2.2,2.3,t)+.22*ss(3.1,3.2,t);cam(lerp(500,527,ss(0,1,t/d)),lerp(372,378,t/d),3.05+t*.09+pun);hand(t,.45);hit(t,1.2,9);hit(t,2.2,17);hit(t,3.1,27);
 clr(back);classic(back.g,t+10);const ft=t<2.2?t:2.2+ (t-2.2)*.1;const j=t<2.2?jump(t+.2,1.25,70):[0,0];person(back.g,'flossie_cheer',ft,420,340,52);tramp(back.g,376,378,46,j[1]);person(back.g,'bao_up',ft,376,377+j[1],54,{lift:j[0]});person(back.g,'dunkie_kick',ft*.3,640,362,56);person(back.g,'noodle_cheer',ft,604,346,46);bgd(g,8.5);
 const D=[1.2,2.2,3.1];let kick=0;D.forEach((x,i)=>{const a=t-x;if(a>0&&a<.42)kick=(8+8*i)*4*(a/.42)*(1-a/.42)});ballShadow(g,455,440,15,kick);ball(g,455+Math.max(0,t-3.1)*7,425-kick,15,.4+Math.max(0,t-3.1)*.5);
 person(g,'boba_close',t,545,431,104,{shadow:1});
 view(g);D.forEach((x,k)=>{const a=t-x;if(a>0&&a<.62)for(let i=0;i<34;i++){const X=400+rnd(i,k)*220,Y=424+rnd(i,k+5)*26,h=(9+17*rnd(i,k+9))*(1+k*.4)*4*(a/.62)*(1-a/.62);g.fillStyle=i%3?'#5a9a3e':'#7a5236';g.save();g.translate(X,Y-h);g.rotate(i+a*9);g.fillRect(-.7,-1.5,1.4,3);g.restore()}burst(g,510,436,a,{n:16,v:120,r:15,a:.34*(1+k*.5),d:.8,wide:1.2,tall:.12})});
 clr(front);grass(front.g,t);put(g,front,10);motes(g,t+2,20,.4*(1-L))};
// 5 ---- everybody stops
const STILL=[['toco',640,352,44],['flossie',704,346,52],['scoop',752,348,50],['sunny',420,352,46],['bao',330,392,62],['dunkie',640,414,76],['frybo',752,404,72],['boba',545,432,80]];
R.still=(g,t,d)=>{LT=mixL('dread','storm',ss(.4,1.8,t)*.45);cam(lerp(545,525,t/d),lerp(290,286,t/d),1.24+.05*t);hand(t,.6);quake(t,1.2+5*ss(.7,1.6,t));clr(back);classic(back.g,t+14,{sky:{speed:5}});bgd(g,1.6);
 view(g,.8);for(let i=0;i<11;i++){const a=t-.25-rnd(i,3)*.3;if(a>0)bird(g,(i%2?200:735)+(rnd(i,1)-.5)*70+a*(i%2?60:95)*(.6+rnd(i,4)),205-a*88*(.7+.6*rnd(i,2))-20*rnd(i,5),.75+.4*rnd(i,6),t+i)}
 goalBack(g);STILL.slice(0,5).forEach(p=>person(g,p[0]+'_fear',t*.55,p[1],p[2],p[3]));person(g,'frybo_fear',t*.55,752,404,72);goalFront(g);person(g,'dunkie_fear',t*.55,640,414,76);const r=(t*24);ballShadow(g,690-r,432,8,2);ball(g,690-r,424-2.5*Math.abs(Math.sin(t*30)),8,-r/8);person(g,'boba_fear',t*.55+.2,545,434,80);
 clr(front);lay(front.g,'classic_ft2',1.4);put(g,front,5)};
// 6 ---- the quake
const shakyHouse=(t,a)=>g=>{['l','r','m'].forEach((k,i)=>classicWing(g,k,g=>{const x=k==='l'?330:k==='r'?670:500;about(x,300,1+.012*a*Math.sin(t*41+i),1+.02*a*Math.sin(t*37+i*2),.012*a*Math.sin(t*33+i*2.1))(g)}));view(g);for(let i=0;i<16;i++){const u=(t*1.15+rnd(i,3))%1,x=236+rnd(i,1)*520,y=150+u*u*160;g.save();g.translate(x,y);g.rotate(i+u*9);g.fillStyle=i%2?'#7e1f38':'#a8324a';g.strokeStyle='#3a1420';g.lineWidth=.8;g.beginPath();g.rect(-3.6,-2.2,7.2,4.4);g.fill();g.stroke();g.restore()}for(let i=0;i<10;i++){const u=(t*.8+rnd(i,9))%1;puff(g,240+rnd(i,8)*520,302-8*u,14+22*u,.55*(1-u))}};
const wob=(g,k,t,x,y,s,i,o={})=>person(g,k+'_fear',t,x+3*Math.sin(t*19+i),y,s,{rot:.09*Math.sin(t*15+i*1.7),lift:4*Math.abs(Math.sin(t*21+i)),...o});
R.shake=(g,t,d)=>{const u=t/d;LT=mixL('dread','storm',ss(0,.5,u)*.6+.4);const dn=ss(.22,.72,u);cam(500,lerp(178,326,dn),lerp(2.05,1.5,dn)+.12*u);CAM.r=.014*Math.sin(t*2.2);hand(t,.6);quake(t,lerp(9,15,u));clr(back);classic(back.g,t*1+20,{sky:{speed:16,n:14},house:shakyHouse(t,lerp(.7,1.5,u))});bgd(g,.8);
 crack(g,ss(.28,.82,u)*1.02,ss(.25,1,u)*.75,ss(.3,.75,u));goalBack(g,5*Math.sin(t*30),846,370);[['toco',650,352,44],['flossie',712,346,52],['scoop',762,350,50],['sunny',398,350,46],['bao',318,392,62]].forEach((p,i)=>wob(g,p[0],t*.9,p[1],p[2],p[3],i));wob(g,'frybo',t*.9,748,406,72,8);goalFront(g);wob(g,'dunkie',t*.9+.2,636,420,76,5);{const q=seg(.5,.74,u);wob(g,'boba',t*.9+.4,lerp(545,402,ss(0,1,q)),432,80,6,q>0&&q<1?{lift:46*4*q*(1-q),rot:-.4*Math.sin(q*3.14)}:{})};rubble(g,t,30,ss(.2,.6,u));
 clr(front);lay(front.g,'classic_ft2',1.4,g=>about(92,372,1,1,.03*Math.sin(t*17))(g));put(g,front,5)};
R.crack=(g,t,d)=>{const u=t/d;LT=LIGHTS.storm;cam(500+6*Math.sin(t*5),lerp(388,412,u),lerp(2.6,3.1,u));CAM.r=-.05+.05*u;hand(t,.5);quake(t,17);clr(back);classic(back.g,t+22,{sky:{speed:16},house:shakyHouse(t+3,1.4)});bgd(g,3.5);const k=ss(-.15,.62,u)*1.05;crack(g,k,.5+.75*u,.9);
 const a=eo(seg(.12,.62,u)),hp=Math.sin(seg(.12,.62,u)*3.14);wob(g,'toco',t+.3,452-46*a,432,92,1,{lift:34*hp,rot:-.35*hp});wob(g,'dunkie',t+.5,556+52*a,438,98,2,{lift:42*hp,rot:.35*hp});rubble(g,t*1.2,60,1.5);const h=toS(500,440);clr(front);grass(front.g,t,'#241a3c');put(g,front,9)};
R.huddle=(g,t,d)=>{const u=t/d,up={...LIGHTS.storm,warm:[255,206,96,.5],cool:[36,14,80,.62],rim:'#ffe58a',rimA:.95};LT=LIGHTS.storm;cam(500,lerp(352,360,u),lerp(2.55,3.15,ss(0,1,u)));hand(t,.6);quake(t,lerp(6,14,u));clr(back);classic(back.g,t+24,{sky:{speed:16},house:shakyHouse(t+5,1.2)});bgd(g,7);rays(g,W/2,H+140,t,.30+.25*u,{n:16,from:-2.5,arc:1.9,w:.12});
 const o={light:up,under:1,shadow:.5,noCast:1};[['flossie',430,398,92],['scoop',570,398,90],['bao',498,396,92]].forEach((p,i)=>wob(g,p[0],t*.8+1.6,p[1],p[2],p[3],i,o));[['toco',398,424,90],['frybo',606,424,98],['dunkie',454,430,100],['boba',545,432,104]].forEach((p,i)=>wob(g,p[0],t*.8+1.6,p[1],p[2],p[3],i+3,o));
 g.setTransform(1,0,0,1,0,0);g.globalCompositeOperation='lighter';const k=.24+.08*Math.sin(t*24)+ei(u)*.6;let q=g.createLinearGradient(0,H,0,H*.25);q.addColorStop(0,`rgba(255,196,90,${clamp(k)})`);q.addColorStop(1,'rgba(255,160,60,0)');g.fillStyle=q;g.fillRect(0,0,W,H);g.globalCompositeOperation='source-over';motes(g,t*3,60,1,90);g.fillStyle=`rgba(255,248,220,${ei(seg(.72,1,u))})`;g.setTransform(1,0,0,1,0,0);g.fillRect(0,0,W,H)};
// 7 ---- corny
R.burst=(g,t,d)=>{const op=1.38,m=ss(op-.1,op+.55,t);LT=mixL('storm','candy',m);const rise=eo5(seg(.05,1.25,t)),cy=lerp(405,72,ss(0,1,rise));cam(500,cy+10*Math.sin(t*.8),lerp(2.15,1.78,rise)+.07*Math.max(0,t-1));CAM.r=.03*Math.sin(t*.9);hand(t,.5);quake(t,14*Math.exp(-t*2.6));hit(t,op,20);
 clr(back);classic(back.g,t*.6+30,{sky:{speed:lerp(14,1,m),n:12}});bgd(g,2.6);const Y=lerp(470,146,rise)-6*Math.sin((t-1)*1.5),[x,y]=toS(500,Y-54);
 // the pillar of light it comes up on
 const pw=lerp(230,60,ss(.2,1.5,t)),pa=1-ss(1.0,2.0,t);if(pa>0){clr(aux);const A=aux.g;A.globalCompositeOperation='lighter';for(let i=0;i<6;i++){const X=W/2+(i-2.5)*pw*.62,q=A.createLinearGradient(X-pw*.62,0,X+pw*.62,0);q.addColorStop(0,`rgba(${RB[i]},0)`);q.addColorStop(.5,`rgba(${RB[i]},.55)`);q.addColorStop(1,`rgba(${RB[i]},0)`);A.fillStyle=q;A.fillRect(X-pw*.62,-20,pw*1.24,H+40)}A.globalCompositeOperation='destination-in';const q=A.createLinearGradient(0,y-190,0,y+160);q.addColorStop(0,'rgba(0,0,0,0)');q.addColorStop(1,'#000');A.fillStyle=q;A.fillRect(0,0,W,H);g.globalCompositeOperation='lighter';put(g,aux,0,pa);g.globalCompositeOperation='source-over'}
 rays(g,x,y,t,lerp(.10,.24,m)*(1-.5*ss(2.6,3.6,t)),{n:18,R:1500,col:i=>m>.3?RB[i%6]:'255,214,130'});
 const T=.62*eo5(seg(0,1.0,t))+t*.045;view(g);for(let i=0;i<70;i++){const a=-1.57+(rnd(i,1)-.5)*2.5,v=230+560*rnd(i,2),X=500+Math.cos(a)*v*T,Yk=430+Math.sin(a)*v*T*1.05+60*T*T;kernel(g,X,Yk,3+4.5*rnd(i,3),i+t*(rnd(i,4)-.5)*3,i)}for(let i=0;i<34;i++){const a=-1.57+(rnd(i,11)-.5)*2.4,v=230+560*rnd(i,12);sprinkle(g,500+Math.cos(a)*v*T,430+Math.sin(a)*v*T,3+2*rnd(i,3),i+t,SPR[i%6])}
 if(t<1)for(let i=0;i<16;i++){const a=-1.57+(rnd(i,21)-.5)*2.2,v=120+240*rnd(i,22);g.save();g.translate(500+Math.cos(a)*v*T,440+Math.sin(a)*v*T+220*T*T);g.rotate(i+t*4);g.fillStyle='#8a5c3a';g.strokeStyle='#4a2a20';g.lineWidth=.8;const r=3+5*rnd(i,5);g.beginPath();g.moveTo(-r,-r*.4);g.lineTo(r*.2,-r);g.lineTo(r,r*.3);g.lineTo(-r*.3,r*.8);g.closePath();g.fill();g.stroke();g.restore()}
 burst(g,500,440,t,{n:40,v:190,r:44,a:.95,d:1.5,tall:.5,up:30});
 person(g,'corny_rise',t,500,Y,lerp(120,146,rise),{shadow:0,noCast:1,spin:(1-eo(seg(.05,1.15,t)))*-12.566,light:{...LT,rimA:.9}});
 // big kernels right by the lens
 clr(front);front.g.setTransform(1,0,0,1,0,0);for(let i=0;i<11;i++){if(i>3&&i<7)continue;const a=-1.57+(i/10-.5)*3.0,v=W*(.55+.5*rnd(i,31)),k=.35*eo5(seg(0,1.1,t))*2+t*.05;kernel(front.g,W/2+Math.cos(a)*v*k*1.15,H*.98+Math.sin(a)*v*k*.62,34+36*rnd(i,33),i+t*.5,i)}put(g,front,7);
 if(t>op){const a=(t-op)/.75;if(a<1){g.setTransform(1,0,0,1,0,0);g.globalCompositeOperation='lighter';g.strokeStyle=`rgba(255,244,210,${.8*(1-a)})`;g.lineWidth=60*(1-a)+4;g.beginPath();g.arc(x,y,60+1100*eo(a),0,7);g.stroke();g.globalCompositeOperation='source-over'}}
 motes(g,t,30,.6);const fl=Math.max(1-ss(0,.42,t),.55*Math.exp(-Math.max(0,t-op)*7)*(t>op?1:0));if(fl>.01){g.setTransform(1,0,0,1,0,0);g.fillStyle=`rgba(255,250,232,${fl})`;g.fillRect(0,0,W,H)}
 };
// 8 ---- the house changes, part by part
R.bun=(g,t,d)=>{LT=LIGHTS.candy;const w=.30,b=.80,f=1.05;const out=ei(seg(d-.2,d,t));cam(lerp(334,346,t/d)+out*230,196-14*ss(.4,.78,t)+8*ss(b,b+.2,t),2.32+.10*ss(0,b,t)-.05*ss(b,b+.1,t));hand(t,.5);quake(t,4*(1-ss(w,w+.1,t))*ss(0,.3,t));hit(t,b,34);hit(t,f,10);const lw=t<w?0:.12+.88*spring(t-w,2.6,8);
 clr(back);classic(back.g,t+40,{house:g=>{const sh=t<w?1.2:0;classicWing(g,'r');classicWing(g,'m');if(t<w)classicWing(g,'l',g=>{crushed(t,w,330)(g);about(330,300,1,1+.03*Math.sin(t*60),.02*Math.sin(t*47))(g)});const wk=lw*(1-.10*(t>b?Math.exp(-(t-b)*8)*Math.cos((t-b)*24):0));let B=drop(t,b,-250,.3);if(t>=b)B+=(1-wk)*140;snackHouse(g,{fries:t<f-.2?0:seg(f-.2,f,t),friesR:t>f?.3*Math.exp(-(t-f)*6)*Math.sin((t-f)*34):0,lw:lw*(1-.10*(t>b?Math.exp(-(t-b)*8)*Math.cos((t-b)*24):0)),bun:B,bunS:squash(t,b),bunR:t<b?.10*(1-seg(b-.3,b,t)):0,straw:0,rw:0,pop:0,ice:-999,mid:0});if(t>w+.05&&t<b)shadowOn(g,340,158,40+70*seg(w,b,t),.55*seg(w,b,t))}});bgd(g);
 burst(g,340,292,t-w,{n:30,v:150,r:30,d:.8,tall:.35,a:.9});burst(g,340,158,t-b,{n:34,v:170,r:24,d:.7,tall:.12,a:.95,c:WHITE});zap(g,t,w,340,230,60);
 if(t>b){const a=t-b;view(g);for(let i=0;i<26;i++){const an=-3.0+rnd(i,1)*2.86,v=90+150*rnd(i,2),x=340+Math.cos(an)*v*a+(rnd(i,7)-.5)*160,y=150+Math.sin(an)*v*a+260*a*a;g.save();g.translate(x,y);g.rotate(i+a*7);if(i%2){g.fillStyle='#fff4d0';g.strokeStyle=OL;g.lineWidth=.6;g.beginPath();g.ellipse(0,0,3.4,1.9,0,0,7);g.fill();g.stroke()}else{g.fillStyle='#8fd44c';g.strokeStyle='#3d7a22';g.lineWidth=.7;g.beginPath();g.ellipse(0,0,4.6,2.6,0,0,7);g.fill();g.stroke()}g.restore()}}
 burst(g,268,120,t-f,{n:12,v:46,r:12,d:.5,c:WHITE});clr(front);lay(front.g,'classic_ft2',1.25);put(g,front,6);motes(g,t,20,.6)};
R.pop=(g,t,d)=>{LT=LIGHTS.candy;const w=.30,p=.80,s=1.30;const inn=1-eo(seg(0,.24,t)),out=ei(seg(d-.18,d,t));cam(lerp(656,668,t/d)-inn*230-out*150,190-10*ss(p-.2,p+.3,t),2.3+.12*ss(0,p,t)-.14*ss(p,p+.12,t));hand(t,.5);quake(t,7*ss(w,p,t)*(1-ss(p+.25,p+.5,t)));hit(t,p,28);hit(t,s,11);const rw=t<w?0:.12+.88*spring(t-w,2.6,8),bl=t<p&&t>w?.06*ei(seg(w+.1,p,t)):0;
 clr(back);classic(back.g,t+42,{house:g=>{classicWing(g,'m');if(t<w)classicWing(g,'r',g=>{crushed(t,w,670)(g);about(670,300,1,1+.03*Math.sin(t*60),.02*Math.sin(t*47))(g)});snackHouse(g,{...FULL,ice:-999,mid:0,rw:rw*(1+bl*Math.sin(t*70)),pop:t<p?0:spring(t-p,2.3,6),straw:t<s-.16?0:seg(s-.16,s,t),strawR:t>s?.35*Math.exp(-(t-s)*6)*Math.sin((t-s)*36):0})}});bgd(g);
 burst(g,660,292,t-w,{n:30,v:150,r:30,d:.8,tall:.35,a:.9});zap(g,t,w,660,230,60);shower(g,660,140,t-p,{n:90,v:330,spread:1.7,gr:420,r:8,w:110,speed:.95,spr:9});shower(g,660,140,t-p-.12,{n:50,v:260,spread:2.4,gr:420,r:7,w:120,seed:9,speed:.95});burst(g,660,130,t-p,{n:24,v:120,r:30,d:.8,tall:.8,up:40,c:WHITE});
 if(t>p){const a=t-p;clr(front);front.g.setTransform(1,0,0,1,0,0);for(let i=0;i<9;i++){const an=-1.57+(i/8-.5)*2.6,k=eo(a/1.0);kernel(front.g,W*.5+Math.cos(an)*980*k*(.6+.5*rnd(i,1)),H*.5+Math.sin(an)*700*k+700*a*a,(30+40*rnd(i,3))*(.3+k),i+a*3,i)}put(g,front,8)}motes(g,t,20,.6)};
R.ice=(g,t,d)=>{LT=LIGHTS.candy;const w=.20,b=.70,fd=[.95,1.38],c=1.70;const inn=1-eo(seg(0,.22,t));cam(500+inn*180,lerp(212,168,ss(0,1.2,t))-15*ss(c-.45,c,t),2.55+.75*ss(.6,1.65,t));hand(t,.5);quake(t,5*(1-ss(w,w+.1,t))*ss(0,.25,t));hit(t,b,30);hit(t,c,7);const md=t<w?0:.12+.88*spring(t-w,2.6,8);
 const cb=t<c-.34?-999:t<c?-190*(1-Math.pow(seg(c-.34,c,t),2)):-9*Math.abs(Math.sin((t-c)*13))*Math.exp(-(t-c)*7);
 clr(back);classic(back.g,t+44,{house:g=>{if(t<w)classicWing(g,'m',g=>{crushed(t,w,500)(g);about(500,300,1,1+.03*Math.sin(t*60),.02*Math.sin(t*47))(g)});snackHouse(g,{...FULL,ice:drop(t,b,-260,.26),iceS:squash(t,b,.42)+.1*(t>c?Math.exp(-(t-c)*9)*Math.cos((t-c)*30):0),fudge:ss(fd[0],fd[1],t),cherry:cb,cherryR:t>c?.3*Math.exp(-(t-c)*6)*Math.sin((t-c)*22):0,mid:md})}});bgd(g);
 burst(g,500,292,t-w,{n:24,v:120,r:26,d:.8,tall:.35,a:.9});zap(g,t,w,500,240,46);burst(g,500,182,t-b,{n:26,v:110,r:20,d:.7,tall:.3,c:PINK});
 if(t>b){const a=t-b;view(g);for(let i=0;i<20;i++){const an=-2.9+rnd(i,1)*2.7,v=70+120*rnd(i,2),x=500+Math.cos(an)*v*a,y=165+Math.sin(an)*v*a+240*a*a,r=2+3.4*rnd(i,3);g.fillStyle='#ffa6cb';g.strokeStyle='#a8406c';g.lineWidth=.7;g.beginPath();g.arc(x,y,r,0,7);g.fill();g.stroke()}}
 // the fudge pours from above while it runs down the scoop
 if(t>fd[0]-.12&&t<fd[1]+.02){view(g);const top=t<fd[0]?lerp(-60,117,seg(fd[0]-.12,fd[0],t)):120,from=t>fd[1]-.12?lerp(-60,117,seg(fd[1]-.12,fd[1],t)):-60;g.strokeStyle=OL;g.lineCap='round';g.lineWidth=11;const ln=()=>{g.beginPath();for(let i=0;i<=10;i++){const y=lerp(from,top,i/10);g[i?'lineTo':'moveTo'](500+2.4*Math.sin(y*.05+t*14),y)}g.stroke()};ln();g.strokeStyle='#5a2a18';g.lineWidth=8.6;ln();g.strokeStyle='#8a4a30';g.lineWidth=2;g.translate(-2,0);ln()}
 shower(g,500,60,t-fd[1]+.25,{n:26,v:50,spread:5,gr:150,r:3.2,w:90,spr:1,floor:152});
 if(t>c){const a=t-c,[x,y]=toS(496,106);g.setTransform(1,0,0,1,0,0);g.globalCompositeOperation='lighter';const k=Math.exp(-a*5);g.save();g.translate(x,y);g.rotate(a*1.5);g.fillStyle=`rgba(255,255,255,${k})`;for(let i=0;i<4;i++){g.rotate(1.5708);g.beginPath();g.moveTo(-7,0);g.quadraticCurveTo(0,-14,0,-190*(.4+eo(a*3)*.6));g.quadraticCurveTo(0,-14,7,0);g.fill()}g.restore();puff(g,x,y,130*(1+a),.8*k,WHITE);g.globalCompositeOperation='source-over'}motes(g,t,24,.7)};
// 9 ---- and out over the lawn
const TR=[['ft1',178,330],['ft2',92,372],['ft3',1010,410]];
R.wave=(g,t,d)=>{LT=LIGHTS.candy;const r=900*ss(.10,1.05,t);const up=ei(seg(d-.42,d,t));cam(lerp(500,505,t),lerp(186,262,ss(0,.55,t))-520*up,lerp(3.1,1.13,eo(seg(0,.75,t)))+.25*up);hand(t,.5);hit(t,.12,14);
 clr(back);classic(back.g,t+46,{house:()=>{}});clr(aux);{const a=aux.g;lay(a,'snack_ground');lay(a,'snack_beach');lay(a,'snack_yard');lay(a,'snack_path');view(a);a.translate(500,305);a.scale(1,.52);a.globalCompositeOperation='destination-in';const q=a.createRadialGradient(0,0,Math.max(0,r-46),0,0,r+1);q.addColorStop(0,'#000');q.addColorStop(1,'rgba(0,0,0,0)');a.fillStyle=q;a.beginPath();a.arc(0,0,2400,0,7);a.fill()}put(back.g,aux);
 // trees and bushes turn as it reaches them
 const swap=(n,x,y,G=back.g,p=1)=>{const D=Math.hypot(x-500,(y-305)/.52),at=.10+.95*(()=>{let lo=0,hi=1;for(let i=0;i<18;i++){const m=(lo+hi)/2;900*m*m*(3-2*m)<D?lo=m:hi=m}return lo})(),a=t-at;if(a<0)lay(G,'classic_'+n,p,about(x,y,1+.12*seg(-.1,0,a),1-.2*seg(-.1,0,a)));else{const k=.35+.65*spring(a,2.6,6);lay(G,'snack_'+n,p,about(x,y,2-k>1.4?1.4:2-k,k));if(a<.5)burst(G,x,y-60,a,{n:14,v:80,r:24,d:.5,tall:.9,c:n==='ft1'?WHITE:PINK})}};
 swap('tb',225,300);snackHouse(back.g,FULL);swap('bushes',500,300);swap('ft1',178,330);bgd(g);
 // the edge of the wave
 view(g);g.save();g.translate(500,305);g.scale(1,.52);g.globalCompositeOperation='lighter';g.strokeStyle=`rgba(255,240,190,${.75*(1-ss(.8,1.1,t))})`;g.lineWidth=16;g.beginPath();g.arc(0,0,r,0,Math.PI);g.stroke();g.lineWidth=5;g.stroke();g.restore();g.globalCompositeOperation='source-over';
 view(g);for(let i=0;i<80;i++){const a=rnd(i,1)*3.6-.23,q=r*(.94+.08*rnd(i,2)),x=500+Math.cos(a)*q,y=305+Math.sin(a)*q*.52-(8+26*rnd(i,3))*Math.abs(Math.sin(t*9+i));if(r>20&&r<890)(i%2?kernel(g,x,y,4+4*rnd(i,4),i+t*5,i):sprinkle(g,x,y,4,i+t*6,SPR[i%6]))}
 person(g,'corny_spin',t*.9,500,430,96,{lift:t<.2?0:0});[['boba',404,428,80],['dunkie',598,428,80],['bao',324,404,66],['frybo',682,406,72],['scoop',748,388,60],['toco',262,390,56]].forEach((p,i)=>person(g,p[0]+'_joy',t+.4,p[1],p[2],p[3]));
 clr(front);swap('ft2',92,372,front.g,1.05);swap('ft3',1010,410,front.g,1.05);swap('fb',500,440,front.g,1.05);put(g,front,2);
 // up through the clouds
 g.setTransform(1,0,0,1,0,0);const c=clouds();for(let i=0;i<9;i++){const k=seg(d-.40,d+.02,t),y=lerp(-420,H*.45,k)+rnd(i,2)*220,w=900+500*rnd(i,3);g.globalAlpha=clamp(k*2);g.drawImage(c[i%3],(i/8)*W-w/2,y-180,w,w*.52)}g.globalAlpha=1;g.fillStyle=`rgba(255,255,255,${ss(.6,1,seg(d-.42,d,t))})`;g.fillRect(0,0,W,H)};
// 10 --- the island from above
R.map=(g,t,d)=>{LT=LIGHTS.candy;const u=t/d,z=lerp(1.75,1.10,eo(seg(0,.8,u)))+.03*u,rot=lerp(-.09,0,eo(u*1.2)),cx=lerp(330,426,eo(u*1.3)),cy=lerp(190,196,u),k=W/852*z;const M=(q)=>{q.setTransform(1,0,0,1,W/2,H/2);q.rotate(rot);q.scale(k,k);q.translate(-cx,-cy)};
 const zz=toS;g.setTransform(1,0,0,1,0,0);g.fillStyle='#3fb4ea';g.fillRect(0,0,W,H);const a=img('L/map0.png'),b=img('L/map1.png');if(!a||!b)return;M(g);g.drawImage(a,0,0,852,393);const r=640*ss(.62,2.1,t);clr(aux);M(aux.g);aux.g.drawImage(b,0,0,852,393);aux.g.globalCompositeOperation='destination-in';const q=aux.g.createRadialGradient(385,240,Math.max(0,r-34),385,240,r+1);q.addColorStop(0,'#000');q.addColorStop(1,'rgba(0,0,0,0)');aux.g.fillStyle=q;aux.g.fillRect(-900,-900,3000,3000);put(g,aux);
 M(g);if(r>2&&r<600){g.globalCompositeOperation='lighter';g.strokeStyle=`rgba(255,244,200,${.9*(1-r/640)})`;g.lineWidth=13;g.beginPath();g.arc(385,240,r,0,7);g.stroke();g.lineWidth=4;g.stroke();g.globalCompositeOperation='source-over';for(let i=0;i<90;i++){const n=rnd(i,1)*6.283,v=r*(.9+.12*rnd(i,2)),x=385+Math.cos(n)*v,y=240+Math.sin(n)*v;i%2?kernel(g,x,y,3+4*rnd(i,3),i+t*5,i):sprinkle(g,x,y,3.6,i+t*6,SPR[i%6])}}
 // cloud shadows and clouds between us and the island
 const c=clouds();for(let i=0;i<5;i++){const x=((rnd(i,3)*1200+t*26)%1300)-250,y=rnd(i,4)*400-40;g.globalAlpha=.10;g.filter='brightness(0)';g.drawImage(c[i%3],x+30,y+50,190,99);g.filter='none';g.globalAlpha=1}
 g.setTransform(1,0,0,1,0,0);const o=eo(seg(0,.42,u));for(let i=0;i<12;i++){const s=i%2?1:-1,w=950+500*rnd(i,3),x=W/2+s*(120+rnd(i,1)*420)*(1+o*5)+s*t*40,y=H*(rnd(i,2)*1.2-.1)+(rnd(i,2)-.5)*o*500;g.globalAlpha=clamp(1.3-o*1.35);g.filter='blur(4px)';g.drawImage(c[i%3],x-w/2,y-w*.26,w,w*.52);g.filter='none'}g.globalAlpha=1;g.fillStyle=`rgba(255,255,255,${1-ss(0,.22,u)})`;g.fillRect(0,0,W,H);
 const dn=seg(d-.34,d,t);if(dn>0){g.fillStyle=`rgba(255,255,255,${ss(0,1,dn)})`;g.fillRect(0,0,W,H)}LT=LIGHTS.candy;motes(g,t,30,.8)};
// 11 --- the squad and its new house
const ROW1='maki nori mallow bunbun choco peppi chefbun khinki churro frankie'.split(' '),ROW2='sunny toco scoop bao flossie noodle'.split(' '),ROW3='boba dunkie frybo'.split(' ');
R.end=(g,t,d)=>{LT=LIGHTS.candy;const back1=ss(1.25,2.7,t);cam(500+4*Math.sin(t*.5),lerp(356,202,back1),lerp(2.0,1.0,back1)-.012*t*(1-back1)+.006*Math.max(0,t-2.7));hand(t,.5);hit(t,2.85,12);clr(back);snack(back.g,t+50,{sky:{n:7}});bgd(g,lerp(3,0,ss(.9,2.4,t)));
 const s0=toS(150,128,.3);rays(g,s0[0],s0[1],t,.10,{n:12});const hop=(i,k=1)=>{const T=.62,u=((t+rnd(i,3)*.6)%(T*2))/T;return u<1?k*20*4*u*(1-u):0};
 const pl=(k,x,y,s,i)=>person(g,k+'_joy',t,x,y,s,{lift:hop(i)*(s/80)});
 'maki nori mallow bunbun chefbun khinki churro frankie'.split(' ').forEach((k,i)=>pl(k,[208,302,398,470,532,602,696,796][i],333+(i%2)*4,52,i));
 'sunny toco scoop peppi bao flossie noodle'.split(' ').forEach((k,i)=>pl(k,[162,254,352,448,552,650,746][i],368,62,i+20));pl('choco',300,407,74,30);pl('boba',402,411,78,31);pl('dunkie',600,411,78,32);pl('frybo',698,407,74,33);person(g,'corny_joy',t,500,417,92,{lift:hop(7)});
 // sprinkles come down
 g.setTransform(1,0,0,1,0,0);for(let i=0;i<120;i++){const v=150+170*rnd(i,2),a=t-rnd(i,4)*.8;if(a<0)continue;const y=-40+((a*v+rnd(i,3)*60)%(H+80)),x=rnd(i,1)*W+30*Math.sin(t*1.6+i),r=5+7*rnd(i,5);i%3?sprinkle(g,x,y,r,i+t*3*(rnd(i,6)-.5),SPR[i%6]):kernel(g,x,y,r*1.2,i+t*2,i)}
 clr(front);lay(front.g,'snack_ft2',1.08);lay(front.g,'snack_ft3',1.08);lay(front.g,'snack_fb',1.08);put(g,front,lerp(6,1.5,back1));
 title(g,t-2.7,'SNACK SHACK HOUSE');const w=1-ss(0,.45,t);if(w>0){g.setTransform(1,0,0,1,0,0);g.fillStyle=`rgba(255,255,255,${w})`;g.fillRect(0,0,W,H)}};
