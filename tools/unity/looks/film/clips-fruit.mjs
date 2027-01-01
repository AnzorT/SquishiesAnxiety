// the Fruit Patch film's actors
import {S,XL} from './clips.mjs';
const saw=(t,a,f,p=0)=>a*Math.sin(t*f+p), MAIN='avo berri nana pina lemmy razzy blueby'.split(' '), wing=t=>.25+.75*Math.sin(t*24), leaf=(t,a)=>a*(.5+.5*Math.sin(t*9));
const REST='kiwi melo peachy pitaya bing plummy clemmy appy coco perry grana mangie'.split(' ');
export const CLIPS={
 // 1 the kitchen
 nana_stir:{k:'nana',px:S,dur:6.4,acts:[[0,'cook']]},
 berri_deco:{k:'berri',px:S,dur:4.6,fx:false,acts:[[0,'idle']],ext:{hap:t=>Math.sin(t*2.2)>.1?1:0,lx:[[0,.8]],armL:t=>18+saw(t,10,7),armR:t=>70+saw(t,22,9),tilt:t=>saw(t,4,3.3)}},
 lemmy_roll:{k:'lemmy',px:S,dur:4.6,fx:false,acts:[[0,'idle']],ext:{armL:t=>38+saw(t,14,8),armR:t=>38+saw(t,14,8),ly:[[0,.8]],sq:t=>saw(t,.05,8,1),hap:t=>t>2.4?1:0}},
 razzy_clap:{k:'razzy',px:S,dur:4.6,fx:false,acts:[[0,'dance']]}, blueby_hop:{k:'blueby',px:S,dur:4.6,fx:false,acts:[[0,'happy']]}, pina_groove:{k:'pina',px:S,dur:4.6,fx:false,acts:[[0,'dance']]},
 // avo flips (up at .55 and 1.65), the lamps die at 2.2, the pancake comes down at 3.1
 avo_flip:{k:'avo',px:XL,dur:4.2,fx:false,acts:[[0,'idle']],ext:{sq:[[0,0],[.42,.13],[.58,-.10],[.8,0],[1.15,.10],[1.3,0],[1.5,.17],[1.68,-.14],[1.95,0],[3.08,0],[3.13,.2],[3.27,-.05],[3.4,0]],armL:[[0,20],[.42,8],[.58,62],[.9,24],[1.5,6],[1.68,76],[2.1,30],[2.4,40],[3.1,20]],armR:[[0,20],[.42,8],[.58,62],[.9,24],[1.5,6],[1.68,76],[2.1,30],[2.4,40],[3.1,20]],
   ly:[[0,.4],[.5,.3],[.62,-1],[1.0,-.6],[1.15,.5],[1.6,.3],[1.72,-1],[2.2,-1],[2.4,0],[3.3,0],[3.55,-1],[4.2,-1]],lx:[[0,-.3],[2.25,0],[2.42,-1],[3.1,-1],[3.3,0]],hap:[[0,1],[.35,1],[.4,0],[1.15,0],[1.2,1],[1.45,1],[1.5,0]],wide:[[0,0],[2.25,0],[2.35,1],[3.06,1],[3.1,0]],open:[[0,.4],[2.2,.5],[2.35,.8],[3.1,.3],[3.4,0]],close:[[0,0],[3.05,0],[3.1,1],[3.3,1],[3.42,0]],lfl:[[0,0],[1.7,.8],[2.1,0],[3.1,1],[3.3,0]],tilt:[[0,0],[2.3,0],[2.5,-5],[3.1,-5],[3.25,0]]}},
 // berri and the star: it trembles at .5, lifts at 1.0, leaves at 2.4
 berri_star:{k:'berri',px:XL,dur:3.2,fx:false,acts:[[0,'idle']],ext:{lx:[[0,-.8],[.5,-.8],[.72,.85],[1.4,.85],[2.2,.3],[2.45,.1],[2.65,-.9]],ly:[[0,0],[.6,0],[.8,.35],[1.2,-.1],[2.0,-1],[2.6,-1]],wide:[[0,.5],[.6,.5],[.8,1]],open:[[0,0],[1.0,0],[1.3,.55],[2.4,.8]],armL:[[0,10],[1.2,14],[1.8,40]],armR:[[0,10],[1.2,14],[1.8,40]],lfl:t=>t>1?leaf(t,.5):0,pitch:[[0,0],[1.2,0],[2.1,.2]],sq:[[0,0],[.62,0],[.7,-.07],[.9,0]]}},
 // 2 looking up in wonder, running, from behind, delighted
 ...Object.fromEntries(MAIN.map((k,i)=>[k+'_awe',{k,px:S,dur:3.4,fx:false,acts:[[0,'idle']],ext:{wide:[[0,.6],[.3,1]],open:t=>.42+.14*Math.sin(t*3+i),ly:[[0,-.2],[.4,-1]],lx:[[0,((i%3)-1)*.5],[1.2,((i%3)-1)*.2]],pitch:[[0,0],[.5,.2]],armL:t=>18+saw(t,5,2.4,i),armR:t=>18+saw(t,5,2.4,i+1),lfl:t=>leaf(t+i,.35),tilt:t=>saw(t,2.5,1.7,i)}}])),
 ...Object.fromEntries(MAIN.map((k,i)=>[k+'_run',{k,px:S,dur:2,fx:false,acts:[[0,'idle']],ext:{open:[[0,.6]],wide:[[0,.7]],ly:[[0,-.5]],armL:t=>40+saw(t,34,17,i),armR:t=>40-saw(t,34,17,i),tilt:t=>saw(t,7,17,i),footL:t=>saw(t,1,17,i),footR:t=>-saw(t,1,17,i),lfl:t=>leaf(t*2,.6)}}])),
 ...Object.fromEntries(MAIN.map((k,i)=>[k+'_back',{k,px:S,dur:5,fx:false,acts:[[0,'idle']],ext:{spin:[[0,180]],lfl:t=>leaf(t+i,.6),armL:t=>10+saw(t,5,2.2,i),armR:t=>10+saw(t,5,2.2,i+1),tilt:t=>saw(t,2.5,1.4,i),sq:t=>saw(t,.02,3,i)}}])),
 // 3 tutti
 tutti_hover:{k:'tutti',px:XL,dur:5,fx:false,acts:[[0,'idle']],ext:{wfl:wing,wide:[[0,.4]],hap:t=>t%2.6>1.7?1:0,open:[[0,.35]],armL:t=>30+saw(t,10,3),armR:t=>30+saw(t,10,3,1),tilt:t=>saw(t,4,2)}},
 tutti_cast:{k:'tutti',px:XL,dur:2.6,fx:false,acts:[[0,'idle']],ext:{wfl:wing,spin:[[0,0],[.62,0],[1.35,360]],hap:[[0,0],[.3,1]],open:[[0,.5],[.4,.9]],armL:[[0,30],[.45,8],[.7,120],[1.5,110]],armR:[[0,30],[.45,8],[.7,120],[1.5,110]],sq:[[0,0],[.5,.14],[.75,-.1],[1,0]]}},
 tutti_zoom:{k:'tutti',px:S,dur:4,fx:false,acts:[[0,'idle']],ext:{wfl:t=>.2+.8*Math.sin(t*30),hap:[[0,1]],open:[[0,.8]],armL:t=>90+saw(t,20,8),armR:t=>90+saw(t,20,8,1)}},
 // 4 the whole squad
 ...Object.fromEntries([...MAIN,...REST,'tutti'].map((k,i)=>[k+'_joy',{k,px:k==='tutti'?S:380,dur:7.2,fx:false,acts:[[0,'idle'],[60+(i*137)%420,i%3===1&&k!=='tutti'?'dance':'happy']],ext:{armL:t=>12+saw(t,10,6,i),armR:t=>12+saw(t,10,6,i+1),...(k==='tutti'?{wfl:wing}:{})}}])),
};
