// the actors: name -> creature, picture size, seconds, moves [ms, move], extra pose channels over time (t in s)
const lerpK=(K,t)=>{let a=K[0];for(const k of K){if(k[0]<=t)a=k;else{const u=(t-a[0])/(k[0]-a[0]),s=u*u*(3-2*u);return a[1]+(k[1]-a[1])*s;}}return a[1];};
export const ext=(E,t)=>{const o={};for(const k in E)o[k]=typeof E[k]==='function'?E[k](t):lerpK(E[k],t);return o;};
export const S=560,XL=1000,W=300;
export const thump=(ts,a)=>t=>{let v=0;for(const x of ts){const d=t-x;if(d>0&&d<.7)v+=a*Math.exp(-d*7)*Math.sin(d*38);}return v;};
export const kickUp=(d,h)=>d>0&&d<.34?h*4*(d/.34)*(1-d/.34):0;
export const jit=(a,f,p)=>t=>a*Math.sin(t*f+p)*(.6+.4*Math.sin(t*f*.37+p));
