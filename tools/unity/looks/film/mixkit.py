# the films' sound: its tools, and the last mix (finish). A film's own file gives DUR, puts its music and sounds, then calls finish()
import __main__, numpy as np, subprocess, os
from scipy.signal import butter, sosfilt, fftconvolve
DUR=__main__.DUR; SR=44100; N=int(DUR*SR); A=os.path.join(os.path.dirname(os.path.abspath(__file__)),'../../../../unity/Assets/Resources/Audio/'); rng=np.random.default_rng(7)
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
def finish():
    # ---------- together
    L=2.4; t=T(L); ir=np.stack([lp(rng.standard_normal(len(t)),5200),lp(rng.standard_normal(len(t)),5200)],1)*np.exp(-t*2.7)[:,None]; ir/=np.sqrt((ir**2).sum(0)); W=np.stack([fftconvolve(wet[:,c],ir[:,c])[:N] for c in (0,1)],1)
    fx=dry+.55*hp(W,90)
    # the music steps back a little under every hard hit
    lev=np.sqrt(np.convolve((fx**2).mean(1),np.ones(2205)/2205,'same')); duck=1/(1+np.clip(lev-.10,0,1)*1.5); mix=mus*.95*duck[:,None]+fx*.62
    mix=hp(mix,28); g=1.25; y=np.tanh(mix*g*.9)/.9; y*=.89/np.abs(y).max(); e=env(N,[(0,1),(DUR-.7,1),(DUR-.02,0)]); y*=e[:,None]
    subprocess.run(['ffmpeg','-v','error','-y','-f','f32le','-ac','2','-ar',str(SR),'-i','-','mix.wav'],input=y.astype(np.float32).tobytes(),check=True)
    for i in range(0,int(DUR)+1,2): s=slice(i*SR,(i+2)*SR); print(i,'all %.2f peak %.2f music %.2f fx %.2f'%(np.sqrt((y[s]**2).mean()),np.abs(y[s]).max(),np.sqrt(((mus*.95*duck[:,None])[s]**2).mean()),np.sqrt(((fx*.62)[s]**2).mean())))
