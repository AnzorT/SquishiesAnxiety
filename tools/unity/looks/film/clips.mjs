// the actors: name -> creature, picture size, seconds, moves [ms, move], extra pose channels over time (t in s)
const lerpK=(K,t)=>{let a=K[0];for(const k of K){if(k[0]<=t)a=k;else{const u=(t-a[0])/(k[0]-a[0]),s=u*u*(3-2*u);return a[1]+(k[1]-a[1])*s;}}return a[1];};
export const ext=(E,t)=>{const o={};for(const k in E)o[k]=typeof E[k]==='function'?E[k](t):lerpK(E[k],t);return o;};
const S=560,XL=1000,W=300;
const thump=(ts,a)=>t=>{let v=0;for(const x of ts){const d=t-x;if(d>0&&d<.7)v+=a*Math.exp(-d*7)*Math.sin(d*38);}return v;};
const kickUp=(d,h)=>d>0&&d<.34?h*4*(d/.34)*(1-d/.34):0;
const jit=(a,f,p)=>t=>a*Math.sin(t*f+p)*(.6+.4*Math.sin(t*f*.37+p));
export const CLIPS={
 // 1 playtime
 dunkie_kick:{k:'dunkie',px:S,dur:3.2,acts:[[0,'kick']]}, frybo_keep:{k:'frybo',px:S,dur:4,acts:[[0,'g_keep']]},
 frybo_dive:{k:'frybo',px:S,dur:1.6,acts:[[0,'idle']],ext:{armL:[[0,10],[.25,20],[.45,95]],armR:[[0,10],[.25,20],[.45,95]],lx:[[0,-.9],[.5,-.7]],wide:[[0,0],[.2,1]],open:[[0,0],[.3,.8]]}},
 bao_up:{k:'bao',px:640,dur:4,acts:[[0,'idle']],ext:{armL:t=>35+35*Math.sin(t*4.4),armR:t=>35+35*Math.sin(t*4.4),hap:[[0,1]],open:[[0,.5]],sq:t=>.09*Math.sin(t*4.4)}},
 sunny_see:{k:'sunny',px:W,dur:4,acts:[[0,'idle']],ext:{hap:t=>Math.sin(t*3.1)>0?1:0,armL:t=>25+25*Math.sin(t*3.1),armR:t=>25+25*Math.sin(t*3.1)}},
 churro_see:{k:'churro',px:W,dur:4,acts:[[0,'idle']],ext:{hap:t=>Math.sin(t*3.1)<0?1:0,armL:t=>25-25*Math.sin(t*3.1),armR:t=>25-25*Math.sin(t*3.1)}},
 flossie_cheer:{k:'flossie',px:W,dur:4,acts:[[0,'dance']]}, noodle_cheer:{k:'noodle',px:W,dur:4,acts:[[0,'happy']]}, scoop_cheer:{k:'scoop',px:W,dur:4,acts:[[0,'dance']]}, toco_cheer:{k:'toco',px:W,dur:4,acts:[[0,'happy']]}, boba_wide:{k:'boba',px:W,dur:4,acts:[[0,'idle']],ext:{lx:[[0,.7]]}},
 // 2 the tremor: boba feels it in the pearls (thumps at 1.2, 2.2, 3.1)
 boba_close:{k:'boba',px:XL,dur:4.6,fx:false,acts:[[0,'idle'],[3100,'surprised']],ext:{lx:[[0,.75],[1.05,.75],[1.4,.2],[2.6,.1],[2.9,-.5],[3.3,0]],ly:[[0,0],[1.3,0],[1.6,.9],[2.6,.9],[3,0],[3.4,-.15]],hap:[[0,.0],[.3,.9],[1.1,.9],[1.2,0]],wide:[[0,0],[1.2,0],[1.35,.5],[2.2,.5],[2.3,.9]],armL:[[0,0],[2.2,0],[2.4,28]],armR:[[0,0],[2.2,0],[2.4,28]],lift:t=>kickUp(t-1.2,6)+kickUp(t-2.2,11),sq:t=>thump([1.2],.10)(t)+thump([2.2],.15)(t)}},
 // 3 fear
 ...Object.fromEntries([['boba',0],['dunkie',1],['bao',2],['frybo',3],['toco',4],['scoop',5],['flossie',6],['sunny',7]].map(([k,i])=>[k+'_fear',{k,px:S,dur:4.4,fx:false,acts:[[0,'idle']],ext:{wide:[[0,.0],[.15,1]],open:t=>.35+.3*Math.abs(Math.sin(t*5+i)),frown:[[0,0],[.3,.6]],armL:t=>36+14*Math.sin(t*23+i),armR:t=>36+14*Math.cos(t*21+i),tilt:jit(4,17+i,i),sq:jit(.05,29+i,i*2),lx:[[0,.8-(i%3)*.8],[1.4,.8-(i%3)*.8],[1.7,0]],ly:[[0,0],[1.5,0],[1.9,.6]]}}])),
 // 4 corny
 corny_rise:{k:'corny',px:XL,dur:3.6,acts:[[0,'idle'],[2150,'happy']],ext:{close:[[0,1],[1.3,1],[1.4,0]],wide:[[0,0],[1.3,0],[1.42,1],[2.0,.2]],open:[[0,0],[1.35,0],[1.5,.7],[2.1,.3]],armL:[[0,-10],[.7,-10],[1.3,75],[1.7,75],[2,20]],armR:[[0,-10],[.7,-10],[1.3,75],[1.7,75],[2,20]],sq:[[0,-.12],[.5,-.12],[1.1,.03],[1.6,0]]}},
 corny_spin:{k:'corny',px:S,dur:1.6,acts:[[0,'happy']],ext:{armL:[[0,60]],armR:[[0,60]]}},
 // 5 cheer: the whole squad
 ...Object.fromEntries('corny mallow bao dunkie frybo bunbun choco scoop boba chefbun frankie peppi nori sunny toco churro khinki maki noodle flossie'.split(' ').map((k,i)=>[k+'_joy',{k,px:k==='corny'?S:380,dur:7.1,acts:[[0,'idle'],[60+(i*137)%420,i%3===1&&k!=='corny'?'dance':'happy']],ext:{armL:t=>12+10*Math.sin(t*6+i),armR:t=>12+10*Math.sin(t*6+i+1)}}])),
};
