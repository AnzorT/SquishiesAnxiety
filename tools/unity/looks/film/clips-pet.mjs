// the Pet Shop film's actors
import {S,XL} from './clips.mjs';
const saw=(t,a,f,p=0)=>a*Math.sin(t*f+p);
export const ALL='biscuit mittens truffle nibbles quill waffles poppy duchess mamapaws ribbit shelly tilly pico clover chilla mimi puddles bean zippy'.split(' ');
const each=(L,suf,f)=>Object.fromEntries(L.split(' ').map((k,i)=>[k+suf,{k,px:S,fx:false,acts:[[0,'idle']],...f(k,i)}]));
export const CLIPS={
 // 1 a quiet evening by the fire
 mama_hear:{k:'mamapaws',px:XL,dur:3.8,fx:false,acts:[[0,'idle']],ext:{close:[[0,1],[1.45,1],[1.6,0]],sq:t=>saw(t,.02,2.4),htilt:[[0,-5],[1.5,-5],[1.7,0],[2.35,0],[2.6,9]],earR:[[0,0],[2.0,0],[2.12,34],[2.22,22],[2.34,40],[3.8,36]],earL:[[0,0],[2.5,0],[2.62,-26],[3.8,-20]],hyaw:[[0,-.2],[2.0,0],[2.5,.35]],lx:[[0,0],[2.05,0],[2.2,.9],[3.0,.9]],wide:[[0,0],[2.05,0],[2.25,1]],open:[[0,0],[2.6,0],[2.8,.3]],wag:t=>saw(t,8,3)}},
 biscuit_play:{k:'biscuit',px:S,dur:3.8,fx:false,acts:[[0,'happy']],ext:{wag:t=>saw(t,26,18),lx:t=>saw(t,.7,5),armL:t=>22+saw(t,20,9),armR:t=>22+saw(t,20,9,3)}},
 mittens_nap:{k:'mittens',px:S,dur:3.8,fx:false,acts:[[0,'idle']],ext:{close:[[0,1]],htilt:[[0,10]],sq:t=>.05+saw(t,.035,2.2),wag:t=>saw(t,10,1.7),earL:t=>t%1.7<.16?-14:0}},
 duchess_sit:{k:'duchess',px:S,dur:3.8,fx:false,acts:[[0,'idle']],ext:{close:[[0,.55]],htilt:t=>saw(t,3,1.1),wag:t=>saw(t,12,1.6)}},
 ...each('truffle nibbles waffles mimi puddles quill','_cosy',(k,i)=>({dur:3.8,ext:{hap:t=>Math.sin(t*1.9+i*1.7)>.2?1:0,htilt:t=>saw(t,4,1.6,i),armL:t=>12+saw(t,6,2,i),armR:t=>12+saw(t,6,2,i+1),wag:t=>saw(t,14,7,i)}})),
 // Duchess, the group's rainbow one: on the cushion, the kiss, riding, the wave of a paw, the ball, the end
 duchess_throne:{k:'duchess',px:XL,dur:3.8,fx:false,acts:[[0,'idle']],ext:{close:[[0,1],[2.15,1],[2.3,.35],[2.7,.35],[2.85,0]],htilt:[[0,-6],[2.2,-6],[2.6,3]],sq:t=>saw(t,.02,2.1),lx:[[0,0],[2.6,0],[2.85,.9]],earR:[[0,0],[2.12,0],[2.22,16],[2.34,4],[2.5,14]],wag:t=>saw(t,12,1.6)}},
 duchess_kiss:{k:'duchess',px:XL,dur:3.8,fx:false,acts:[[0,'idle']],ext:{hyaw:[[0,.35],[1.1,.35],[1.5,.6],[2.0,.6],[2.4,.3]],lx:[[0,.8],[2.2,.8]],ly:[[0,.4]],close:[[0,0],[1.25,0],[1.42,1],[1.95,1],[2.1,0]],hap:[[0,0],[2.1,0],[2.2,1]],armL:[[0,12],[1.0,12],[1.4,40],[2.3,40],[2.6,20]],armR:[[0,12],[1.0,12],[1.4,52],[2.3,52],[2.6,20]],htilt:[[0,0],[1.1,0],[1.5,9],[2.0,9],[2.4,-4]],wag:t=>saw(t,16,4)}},
 duchess_ride:{k:'duchess',px:XL,dur:4,fx:false,acts:[[0,'idle']],ext:{hap:t=>t%4>1.2&&t%4<3.2?1:0,open:t=>.35+.3*Math.max(0,Math.sin(t*3.1)),armL:t=>62+saw(t,14,6.28),armR:t=>62+saw(t,14,6.28,1),wag:t=>saw(t,20,6.28),htilt:t=>saw(t,4,3.14)}},
 duchess_cast:{k:'duchess',px:XL,dur:2.6,fx:false,acts:[[0,'idle']],ext:{hap:[[0,0],[.3,1]],open:[[0,.1],[.45,.7]],armL:[[0,16],[.3,8],[.55,30],[2.6,30]],armR:[[0,16],[.3,4],[.5,128],[.9,112],[2.6,112]],sq:[[0,0],[.3,.14],[.52,-.1],[.8,0]],wag:t=>saw(t,20,9)}},
 duchess_ball:{k:'duchess',px:S,dur:2.8,fx:false,acts:[[0,'idle']],ext:{hap:[[0,1]],open:[[0,.8]],armL:t=>72+saw(t,24,13),armR:t=>72+saw(t,24,13,2),footL:t=>saw(t,1,20),footR:t=>-saw(t,1,20),tilt:t=>saw(t,6,7),wag:t=>saw(t,24,13)}},
 duchess_star:{k:'duchess',px:XL,dur:8,fx:false,acts:[[0,'idle']],ext:{hap:t=>t%3.1>1.0?1:0,open:t=>.3+.35*Math.max(0,Math.sin(t*3)),spin:[[0,0],[2.6,0],[3.35,360]],armL:t=>t>2.4&&t<3.6?80:24+saw(t,16,6),armR:t=>t>2.4&&t<3.6?80:t>5?118+saw(t,14,11):24+saw(t,16,6,1),wag:t=>saw(t,20,8),htilt:t=>saw(t,4,3)}},
 // 2 looking down into the box
 ...each('mamapaws biscuit mittens truffle waffles puddles duchess clover','_peek',(k,i)=>({dur:3.2,ext:{wide:[[0,.5],[.5+i*.06,1]],open:t=>.3+.2*Math.max(0,Math.sin(t*2.6+i)),ly:[[0,.7]],lx:t=>saw(t,.25,1.4,i),pitch:[[0,-.12]],htilt:t=>saw(t,7,1.5,i*1.3),earL:t=>saw(t,8,2,i),earR:t=>saw(t,8,2,i+2),armL:[[0,34]],armR:[[0,34]]}})),
 // 3 hugs, then: oh.
 mama_love:{k:'mamapaws',px:XL,dur:6,fx:false,acts:[[0,'idle']],ext:{hap:[[0,1],[3.7,1],[3.8,0]],htilt:t=>t<3.8?saw(t,5,3):0,wide:[[0,0],[3.8,0],[4.0,1]],armL:[[0,46],[3.8,46],[4.0,14]],armR:[[0,46],[3.8,46],[4.0,14]],open:[[0,.4],[3.8,.3],[4.1,.1]],lx:[[0,0],[4.3,0],[4.45,-1],[4.95,-1],[5.1,1],[5.6,1]],ly:[[0,.3],[3.8,0],[4.2,-.6]],wag:t=>saw(t,20,12)}},
 ...each('biscuit mittens duchess truffle waffles puddles mimi clover nibbles','_love',(k,i)=>({dur:6,ext:{hap:t=>t<3.7?1:0,armL:t=>t<3.8?30+saw(t,18,8,i):8,armR:t=>t<3.8?30+saw(t,18,8,i+1):8,wide:[[0,0],[3.8,0],[4.0,1]],lx:[[0,0],[4.3,0],[4.45,i%2?1:-1],[4.95,i%2?1:-1],[5.1,i%2?-1:1],[5.6,i%2?-1:1]],ly:[[0,0],[3.8,0],[4.1,-.7]],sq:t=>t<3.8?saw(t,.05,8,i):-.05,wag:t=>saw(t,18,12,i),htilt:t=>t<3.8?saw(t,6,4,i):0}})),
 // 4 outside: running, on top of the ball, delighted
 biscuit_ball:{k:'biscuit',px:S,dur:2.8,fx:false,acts:[[0,'idle']],ext:{hap:[[0,1]],open:[[0,.8]],tongue:[[0,.6]],armL:t=>70+saw(t,26,13),armR:t=>70+saw(t,26,13,2),footL:t=>saw(t,1,20),footR:t=>-saw(t,1,20),tilt:t=>saw(t,6,7),earL:t=>saw(t,20,13),earR:t=>-saw(t,20,13)}},
 ...Object.fromEntries(ALL.map((k,i)=>[k+'_joy',{k,px:k==='mamapaws'?S:380,dur:7.6,fx:false,acts:[[0,'idle'],[60+(i*137)%420,i%3===1?'dance':'happy']],ext:{armL:t=>12+saw(t,10,6,i),armR:t=>12+saw(t,10,6,i+1),wag:t=>saw(t,18,11,i)}}])),
};
