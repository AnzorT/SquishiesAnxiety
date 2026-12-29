import numpy as np, subprocess, os
from scipy.signal import butter, sosfilt, fftconvolve
SR=44100; DUR=39.9; N=int(DUR*SR); A=os.path.join(os.path.dirname(os.path.abspath(__file__)),'../../../../unity/Assets/Resources/Audio/'); rng=np.random.default_rng(7)
def load(p,ss=0,t=None):
    c=['ffmpeg','-v','error']+(['-ss',str(ss)] if ss else [])+(['-t',str(t)] if t else [])+['-i',A+p,'-f','f32le','-ac','2','-ar',str(SR),'-']
    return np.frombuffer(subprocess.run(c,capture_output=True,check=True).stdout,np.float32).reshape(-1,2).astype(np.float64)
dry=np.zeros((N,2)); wet=np.zeros((N,2)); mus=np.zeros((N,2))
def put(x,at,g=1,pan=0,send=.15,bus=None):
    if x.ndim==1: x=np.stack([x,x],1)
    i=int(at*SR); 
    if i<0: x=x[-i:]; i=0
    n=min(len(x),N-i); 
    if n<=0: return
    y=x[:n]*g*np.array([1-max(0,pan),1+min(0,pan)]); (dry if bus is None else bus)[i:i+n]+=y; wet[i:i+n]+=y*send
def rate(x,r): # play faster / slower
    i=np.arange(0,len(x)-1,r); k=i.astype(int); f=(i-k)[:,None] if x.ndim==2 else i-k; return x[k]*(1-f)+x[k+1]*f
def bp(x,lo,hi,o=2): return sosfilt(butter(o,[lo,hi],'band',fs=SR,output='sos'),x,axis=0)
def lp(x,f,o=2): return sosfilt(butter(o,f,'low',fs=SR,output='sos'),x,axis=0)
def hp(x,f,o=2): return sosfilt(butter(o,f,'high',fs=SR,output='sos'),x,axis=0)
T=lambda d:np.arange(int(d*SR))/SR
def boom(d=1.6,f0=95,f1=36,drive=2.2):   # felt on a phone too: driven, so it has overtones
    t=T(d); f=f1+(f0-f1)*np.exp(-t*9); x=np.sin(2*np.pi*np.cumsum(f)/SR)*np.exp(-t*3.2/d*1.4); x=np.tanh(x*drive)*.8+lp(rng.standard_normal(len(t)),420)*np.exp(-t*26)*2.2; return x*np.minimum(1,t/.002)
def noise(d): return rng.standard_normal((int(d*SR),2))
def env(n,pts): return np.interp(np.arange(n)/SR,[p[0] for p in pts],[p[1] for p in pts])
def saw(f,t,det=(0,.12,-.11,.07)): 
    y=0
    for i,d in enumerate(det): 
        ph=f*2**(d/12)*t+i*.37; y=y+2*(ph%1)-1
    return y/len(det)
hz=lambda m:440*2**((m-69)/12)
def pad(notes,d,cut0,cut1,at=1.0,rel=1.0):  # strings / brass-like chord with an opening filter
    t=T(d); L=sum(saw(hz(m),t,(0,.09,-.08)) for m in notes)/len(notes); R=sum(saw(hz(m),t,(.03,-.1,.12)) for m in notes)/len(notes); x=np.stack([L,R],1); n=len(t); out=np.zeros_like(x); B=2048
    # moving low-pass by crossfading a few fixed ones
    F=np.geomspace(cut0,cut1,5); Y=[lp(x,f) for f in F]; p=np.linspace(0,3.999,n); k=p.astype(int); a=(p-k)[:,None]; S=np.stack(Y); ii=np.arange(n); out=S[k,ii]*(1-a)+S[k+1,ii]*a
    e=np.minimum(1,t/at)*np.minimum(1,(d-t)/rel); return out*e[:,None]
def bell(m,d=1.6): t=T(d); f=hz(m); return (np.sin(2*np.pi*f*t)+.4*np.sin(2*np.pi*f*2.76*t)*np.exp(-t*6)+.2*np.sin(2*np.pi*f*5.4*t)*np.exp(-t*12))*np.exp(-t*3.4)*np.minimum(1,t/.003)
def whoosh(d,lo,hi,peak=.5): 
    n=noise(d); m=len(n); F=np.geomspace(lo,hi,4); Y=[bp(n,f*.6,f*1.6,1) for f in F]; p=np.linspace(0,2.999,m); k=p.astype(int); a=(p-k)[:,None]; S=np.stack(Y); ii=np.arange(m); y=S[k,ii]*(1-a)+S[k+1,ii]*a; u=np.arange(m)/m; return y*(np.where(u<peak,(u/peak)**2,((1-u)/(1-peak))**1.5))[:,None]
# ---------- music
m1=load('music/main_menu_3.mp3',0,11.4); a=int(10.08*SR); m1x=m1[:a].copy(); b=m1[a:a+int(.9*SR)]; t=np.arange(int(.95*SR))/SR; sp=np.cumsum(np.clip(1-t/.95,0,1)**1.1); sp=sp[sp<len(b)-2]; k=sp.astype(int); stop=b[k]*np.linspace(1,0,len(k))[:,None]**.7   # the record slows down and dies
m1x*=np.minimum(1,np.arange(a)/SR/1.2)[:,None]; put(m1x,0,.8,0,.0,mus); put(stop,10.08,.8,0,.3,mus)
m2=load('music/main_menu_4.mp3',62.08,18.1); e=env(len(m2),[(0,0),(.25,.0),(1.0,.6),(1.9,.8),(2.0,1.0),(17.4,1.0),(18.0,0)]); put(m2*e[:,None],21.6,1.45,0,.03,mus)
# ---------- playtime
put(load('amb/yard.ogg',0,10.5)*env(int(10.5*SR),[(0,0),(1,1),(9.6,1),(10.4,0)])[:len(load('amb/yard.ogg',0,10.5)),None],0,.35)
for at in (.62,1.87,3.12): put(load('yard/boing_%d.wav'%(1+int(at)%3)),at,.26,-.4)
for at,c in ((.9,3),(2.2,7),(3.1,12)): put(load('creatures/%d.ogg'%c),at,.35,.2)
put(whoosh(.5,300,1500,.8),4.42,.10); put(load('yard/thud_1.wav'),4.80,.9); put(boom(.5,140,60),4.80,.42); put(whoosh(.8,500,2600,.25),4.82,.32,.2); put(load('yard/swish_2.wav'),5.40,.8,.4); put(load('creatures/5.ogg'),5.0,.45,.3); put(load('yard/score.ogg'),5.55,.35); put(load('creatures/9.ogg'),5.8,.4,-.3)
put(load('yard/boing_2.wav'),7.02,.85); put(boom(.5,120,55),6.98,.3); put(whoosh(1.5,250,2200,.35),7.05,.34); put(load('creatures/1.ogg'),7.6,.45); w=noise(1.6); put(bp(w,300,900)*env(len(w),[(0,0),(.7,1),(1.6,0)])[:,None],7.3,.05)
# ---------- the tremor
for at,g in ((10.1,.62),(11.1,.85),(12.0,1.15)):
    put(boom(1.7,88,34,2.6),at,g,0,.45); put(load('chest/fallHeavy.wav'),at,.35*g,0,.4)
    for i in range(int(9*g)): put(rate(load('yard/tap.wav'),rng.uniform(1.2,2.2)),at+.03+rng.uniform(0,.4),rng.uniform(.10,.3)*g,rng.uniform(-.1,.5),.2)   # the pearls
put(load('creatures/14.ogg'),12.25,.55,.1); put(pad([33,40,45],8.0,140,520,3.0,.6),11.2,.42,0,.3); t=T(3.4); put(np.sin(2*np.pi*hz(88)*t)*env(len(t),[(0,0),(1.5,1),(3.4,0)]),10.7,.018,0,.6)
for i in range(16): d=rng.uniform(0,1.0); put(bp(noise(.05),700,2600)*np.hanning(int(.05*SR))[:,None],13.32+i*.075+d*.05,.16*(1-i/18),-.6+i*.08)  # wings
# ---------- the quake
n=noise(6.6); r=lp(n,170,2)*3.2+bp(n,170,520)*.42; am=1+.45*np.sin(2*np.pi*11*np.arange(len(r))/SR)*np.sin(2*np.pi*3.1*np.arange(len(r))/SR); r=np.tanh(r*1.5)*am[:,None]; put(r*env(len(r),[(0,0),(1.0,.16),(1.6,.75),(4.2,.85),(6.1,1.0),(6.25,0)])[:,None],13.0,.50,0,.15)
for i,at in enumerate(np.arange(14.8,18.9,.17)): put(rate(load('chest/%s_debris_%d.wav'%(('wood','stone')[i%2],1+i%3)),rng.uniform(.6,1.0)),at+rng.uniform(0,.1),rng.uniform(.25,.55),rng.uniform(-.8,.8),.25)
for at in (14.72,15.35,16.7,17.05,17.7): put(boom(1.2,100,38),at,.75,0,.35)
put(load('chest/stone_burst.ogg'),15.3,.9,0,.35); put(load('chest/stone_hitHeavy_2.ogg'),16.72,.95,0,.35); put(load('chest/stone_burst.ogg'),17.0,.9,.2,.35); put(load('chest/wood_burst.ogg'),15.9,.5,-.4,.3)
for at,c in ((15.1,11),(16.95,16),(17.9,18),(18.3,2)): put(load('creatures/%d.ogg'%c),at,.4,rng.uniform(-.4,.4),.2)
t=T(2.3); f=np.geomspace(110,880,len(t)); ris=sum(np.sin(2*np.pi*np.cumsum(f*k)/SR+k)/k for k in (1,1.5,2,3)); put(ris*env(len(t),[(0,0),(1.9,.8),(2.24,1),(2.3,0)])**1.6,16.9,.13,0,.4); w=whoosh(2.2,300,6500,.97); put(w,17.0,.42,0,.3)
# ---------- corny
put(boom(3.2,120,30,3.2),19.2,1.45,0,.6); x=noise(2.6); put(lp(x,2600)*np.exp(-np.arange(len(x))/SR*2.6)[:,None],19.2,.62,0,.5); put(load('chest/full.ogg'),19.2,.7,0,.4); put(load('chest/bam.ogg'),19.2,.9,0,.4)
for i in range(70): u=rng.uniform(0,1)**1.8; put(rate(load('yard/pop_%d.wav'%(1+i%3)),rng.uniform(.8,1.7)),19.3+u*2.6,rng.uniform(.10,.34)*(1-u*.7),rng.uniform(-.9,.9),.35)
put(pad([45,52,57,61,64],2.0,300,1500,.5,.5),19.45,.42,0,.6); put(pad([50,57,62,66,69,74],2.6,900,4200,.35,1.1),20.55,.62,0,.7); put(boom(1.4,110,49),20.58,.7,0,.6)
for i,m in enumerate((74,78,81,86,90,93,98)): put(bell(m),20.58+i*.075,.12,-.6+i*.2,.8)
put(load('creatures/19.ogg'),20.95,.6,0,.3); put(whoosh(1.0,400,7000,.96),22.6,.4,0,.2)
# ---------- the house
poof=load('chest/poof.ogg'); sl=lambda at,g=1:(put(boom(1.3,130,42,2.8),at,1.1*g,0,.3),put(load('chest/soft_hitHeavy_1.wav'),at,.9*g,0,.3),put(load('yard/thud_2.wav'),at,.8*g,0,.2))
for at in (23.1,24.6,26.1): put(poof,at-.05,.9,0,.2); put(whoosh(.4,300,1800,.5),at-.18,.3)
put(rate(load('chest/fall.wav'),1.0),23.2,.3); sl(23.6,1.1); put(load('yard/boing_3.wav'),23.66,.35); put(load('chest/paper_hitHeavy_2.wav'),23.85,.8,-.4); put(whoosh(.35,600,3000,.5),24.15,.35,.3)
sl(25.1,.85); put(load('chest/paper_burst.ogg'),25.1,.9,.1)
for i in range(110): u=rng.uniform(0,1)**1.5; put(rate(load('yard/pop_%d.wav'%(1+i%3)),rng.uniform(.7,1.9)),25.08+u*1.0,rng.uniform(.14,.42)*(1-u*.6),rng.uniform(-.6,.8),.15)
put(load('chest/plastic_hitHeavy_1.wav'),25.6,.7,.4); put(whoosh(.35,3000,600,.5),25.75,.35,-.2)
sl(26.6,.95); put(load('yard/splash_2.wav'),26.6,.55); put(rate(load('slime.wav'),.8),26.85,.7); put(load('yard/tap.wav'),27.6,.9); put(bell(93,2.2),27.6,.34,0,.6); put(bell(98,2.0),27.6,.16,0,.6); put(load('sfx/sparkle.ogg'),27.62,.8,0,.3)
put(boom(1.2,120,45),28.1,.8,0,.3); put(whoosh(1.4,350,5200,.35),28.05,.5)
for i in range(6): put(load('yard/pop_%d.wav'%(1+i%3)),28.25+i*.09,.5,(-1)**i*.6); 
put(load('chest/shine3.ogg'),28.2,.5); put(whoosh(1.1,500,3800,.6),29.3,.5)
put(boom(1.2,110,45),30.6,.65,0,.4); put(load('chest/shine5.ogg'),30.55,.7,0,.3); put(whoosh(1.7,300,4200,.4),30.55,.42)
for i,m in enumerate((74,76,78,81,83,86,88,90,93)): put(bell(m,1.2),30.6+i*.125,.10,-.8+i*.2,.6)
put(whoosh(.9,3500,500,.5),32.5,.4)
for at,c in ((33.1,0),(33.35,8),(33.7,13),(34.1,4),(34.4,17),(35.0,6)): put(load('creatures/%d.ogg'%c),at,.36,rng.uniform(-.7,.7),.2)
for i in range(15): put(load('chest/paper_hit_%d.wav'%(1+i%3)),35.6+i*.035,.42,-.7+i*.1)
sl(35.62,.9); put(load('sfx/jackpot.ogg'),35.65,.75,0,.2); put(load('sfx/coinShower.ogg'),35.75,.4); put(load('sfx/sparkle.ogg'),36.6,.5)
# ---------- together
L=2.4; t=T(L); ir=np.stack([lp(rng.standard_normal(len(t)),5200),lp(rng.standard_normal(len(t)),5200)],1)*np.exp(-t*2.7)[:,None]; ir/=np.sqrt((ir**2).sum(0)); W=np.stack([fftconvolve(wet[:,c],ir[:,c])[:N] for c in (0,1)],1)
fx=dry+.55*hp(W,90)
# the music steps back a little under every hard hit
lev=np.sqrt(np.convolve((fx**2).mean(1),np.ones(2205)/2205,'same')); duck=1/(1+np.clip(lev-.10,0,1)*1.5); mix=mus*.95*duck[:,None]+fx*.62
mix=hp(mix,28); g=1.25; y=np.tanh(mix*g*.9)/.9; y*=.89/np.abs(y).max(); e=env(N,[(0,1),(39.2,1),(39.88,0)]); y*=e[:,None]
subprocess.run(['ffmpeg','-v','error','-y','-f','f32le','-ac','2','-ar',str(SR),'-i','-','mix.wav'],input=y.astype(np.float32).tobytes(),check=True)
for i in range(0,40,2): s=slice(i*SR,(i+2)*SR); print(i,'all %.2f peak %.2f music %.2f fx %.2f'%(np.sqrt((y[s]**2).mean()),np.abs(y[s]).max(),np.sqrt(((mus*.95*duck[:,None])[s]**2).mean()),np.sqrt(((fx*.62)[s]**2).mean())))
