# the Pet Shop film's sound. The storm by itself, then the tune's quiet part by the fire, and its big moment on the bark
DUR=54.8
from mixkit import *
M='music/velvet_map_study.mp3'; DROP=32.52; AT=108.1; BEAT=.7144   # the tune's big moment lands on DROP
O=0; put0=put   # O: everything after the kiss is written as if it began at 17.0; it begins O later
def put(x,at,*a,**k): put0(x,at+O,*a,**k)
S=lambda p,at,g=1,pan=0,send=.15,r=1:put(rate(load(p),r) if r!=1 else load(p),at,g,pan,send)
C=lambda n,at,g=.4,pan=0,r=1:S('creatures/%d.ogg'%n,at,g,pan,.2,r)
# ---------- music
q=load(M,AT-DROP+7.8,DROP-7.8); e=env(len(q),[(0,0),(1.6,.8),(3.4,.55),(6.2,.6),(9.2,.85),(18.0,.95),(18.6,.5),(23.6,.55),(24.1,0),(24.7,0)]); put(q*e[:,None],7.8,1.9,0,.25,mus)   # a breath of silence before the bark
cut=DROP+16*BEAT; skip=60*BEAT; f=int(.03*SR); x=load(M,AT,16*BEAT+.03); x[-f:]*=np.linspace(1,0,f)[:,None]; put(x,DROP,1.4,0,.02,mus)
y=load(M,AT+16*BEAT+skip,DUR-cut+.1); y[:f]*=np.linspace(0,1,f)[:,None]; put(y,cut,1.4,0,.04,mus)
# ---------- voices made here
def voice(pts,d,lo,hi,h=9,vib=0,noise_=.05,drv=1.5):   # a throat: a gliding tone with overtones, through a mouth
    t=T(d); fr=np.interp(t,[p[0] for p in pts],[p[1] for p in pts])*(1+vib*np.sin(2*np.pi*6.5*t)); ph=2*np.pi*np.cumsum(fr)/SR; x=sum(np.sin(ph*k)/k**.8 for k in range(1,h)); x=np.stack([x,x],1)*.4+noise(d)[:len(t)]*noise_; return np.tanh(bp(x,lo,hi,2)*drv)
def whimper(at,g=.3,p=0,r=1,send=.35): d=.52; put(voice([(0,520*r),(.12,920*r),(.3,860*r),(.52,560*r)],d,500,3200,5,.03,.01)*env(int(d*SR),[(0,0),(.05,.8),(.3,1),(.52,0)])[:,None],at,g,p,send)
def woof(at,g=1,r=1,big=1):
    d=.42; put(voice([(0,150*r),(.05,300*r),(.13,270*r),(.42,95*r)],d,180*r,2600,16,0,.35,2.6)*env(int(d*SR),[(0,0),(.012,1),(.12,.9),(.42,0)])[:,None]**1.0,at,.62*g,-.1,.5)
    if big: put(boom(2.2,150,36,3),at,1.15*g,0,.6); x=noise(1.6); put(lp(x,3800)*np.exp(-np.arange(len(x))/SR*4)[:,None],at,.42*g,0,.5)
def snd(p): return load('../../../../tools/unity/looks/film/sounds/'+p)
def _th(p):   # recordings; the very lowest is thinned and the rest brought up, or a phone plays only half of it
    x=hp(snd(p),45); x=x+2.6*hp(x,260,1); return x/np.sqrt((x[:int(1.2*SR)]**2).mean())
TH={k:_th('thunder-%s.mp3'%k) for k in ('big','massive')}; FAR=hp(snd('thunder-far.mp3')[int(.42*SR):],45); FAR/=np.sqrt((FAR[:int(1.2*SR)]**2).mean())
def thunder(at,g=1,p=0,k='massive',r=1): x=TH[k]; put(rate(x,r) if r!=1 else x,at,.34*g,p,.14)
purr=lambda d:lp(noise(d),420)*(.5+.5*np.sign(np.sin(2*np.pi*25*T(d))))[:,None]
heart_=lambda at,g=.5:S('sleep/heart.wav',at,g,0,.3)
# ---------- the rain: a real recording (sounds/rain.mp3), one long shower under every scene: open outside, dull behind the walls, and gone with the bark
RAIN=snd('rain.mp3')[:,0]; RAIN=hp(RAIN[int(.3*SR):-int(.3*SR)],90); RAIN/=np.sqrt((RAIN**2).mean())
def shower(d,seed):   # pieces of it, laid over each other with long soft joins, so no loop is heard
    r=np.random.default_rng(seed); L=int(5*SR); f=int(1.6*SR); w=np.ones(L); w[:f]=np.sin(np.linspace(0,np.pi/2,f)); w[-f:]=w[:f][::-1]; y=np.zeros(int(d*SR)+2*L); p=0
    while p<len(y)-L: k=r.integers(0,len(RAIN)-L); y[p:p+L]+=RAIN[k:k+L]*w; p+=L-f
    return y[f:f+int(d*SR)]
m_=shower(34,1); RN=np.stack([.5*m_+.866*shower(34,2),.5*m_+.866*shower(34,3)],1)
def under(t):   # the rain steps back for a moment at every thunder
    y=1.0
    for at,k in ((.62,.45),(1.85,.6),(4.15,.45),(6.55,.6),(27.62,.5),(29.06,.4)): y=y*(1-k*np.clip((t-at+.04)/.04,0,1)*np.exp(-np.maximum(0,t-at-.5)*1.3))
    return y
def rainy(a,b,g,cut=None,fi=.05,fo=.05):
    x=RN[int(a*SR):int(b*SR)] if b<=34 else RN[:int((b-a)*SR)]; x=lp(x,cut) if cut else x; d=len(x)/SR; x=x*under(a+O+np.arange(len(x))/SR)[:,None]; put(x*env(len(x),[(0,0),(fi,1),(d-fo,1),(d,0)])[:,None],a,g,0,.06)
rainy(0,4.8,.115,fi=1.2); rainy(4.75,7.8,.10); rainy(7.75,11.25,.045,900); rainy(11.2,14.0,.095); rainy(13.95,17.0,.055,3500); rainy(17,26.0,.028,800); rainy(25.95,28.4,.10); rainy(28.35,32.7,.105,fo=.12)
def drops(a,b,n,g):   # on cardboard
    for i in range(n): S('yard/tap.wav',rng.uniform(a,b),g*rng.uniform(.4,1),rng.uniform(-.5,.5),.05,rng.uniform(1.5,2.6))
drops(4.85,7.7,46,.10); drops(14.1,16.9,22,.05)
# ---------- the storm, the box
thunder(.62,.45,-.5,'big',.9); thunder(1.85,1.15,.3); put(FAR,3.0,.06,-.3,.2); thunder(4.15,.95,-.4,'big'); put(pad([37,44,49,52],4.6,90,700,2.4,.6),.3,.5,0,.5)
for i in range(6): S('sleep/rustle_%d.wav'%(1+i%3),3.05+i*.09,.40,0,.1,1.3)
whimper(3.35,.16,0,1.05); whimper(4.05,.13,0,1.15)
S('chest/paper_hit_1.wav',5.22,.8); S('chest/wicker_hit_1.wav',5.24,.4); S('park/ss_creak_1.wav',5.25,.3,0,.1,1.5)
S('yard/pop_1.wav',5.5,.35,-.2,.1,1.3); S('yard/pop_2.wav',5.62,.35,.2,.1,1.5); whimper(5.95,.24,-.15); S('sleep/meow_2.wav',6.25,.3,.2,.3,1.3)
thunder(6.55,1.2,.1,'massive',1.08); S('chest/paper_hitHeavy_1.wav',6.64,1.0); S('bath/shiver.wav',6.72,.55); whimper(7.25,.2,-.1,1.12)
# ---------- by the fire
def fire(a,b,g):
    d=b-a; n=bp(noise(d),80,500,1); put(n*env(len(n),[(0,0),(.2,1),(d-.1,1),(d,0)])[:,None],a,.12*g,0,.1)
    for i in range(int(d*11)): x=hp(noise(.03),1800); put(x*np.exp(-np.arange(len(x))/SR*220)[:,None],a+rng.uniform(0,d-.05),g*rng.uniform(.05,.28),rng.uniform(-.2,.2),.15)
fire(7.8,11.2,1); fire(17.0,25.9,.7)
for i,at in enumerate((8.05,8.55,9.05)): S('hop/hp_jump_%d.wav'%(1+i%3),at,.22,.1); S('sleep/stepSoft_%d.wav'%(1+i%4),at+.45,.4,.1)
C(5,8.3,.35,.2); C(12,9.0,.28,-.3); put(purr(1.5)*env(int(1.5*SR),[(0,0),(.3,1),(1.2,1),(1.5,0)])[:,None],8.2,.10,.4)
put(lp(FAR,700),8.95,.20,.35,.25)   # thunder behind the window
whimper(9.80,.17,.7,1.05,.8); whimper(10.35,.13,.7,1.15,.8); S('squish/happy.wav',9.86,.25,-.1); S('yard/boing_1.wav',9.88,.22,-.1,.2,1.5); C(10,10.55,.45,0,.9)
# ---------- the lid opens, the faces
S('sleep/doorOpen.wav',11.0,.5,0,.4); S('chest/paper_hitHeavy_2.wav',11.55,.9); S('chest/wicker_hit_2.wav',11.6,.45); put(whoosh(.7,300,3600,.6),11.5,.5,0,.3); put(pad([49,56,61,65],2.6,300,3000,.9,.8),11.6,.34,0,.6)
for at,c,p in ((11.76,10,0),(12.16,1,.6),(12.24,6,-.6),(12.36,3,.5),(12.44,8,-.5),(12.55,13,.1),(12.62,4,-.1)): S('yard/pop_%d.wav'%(1+c%3),at,.4,p,.15,1+.05*c); C(c,at+.05,.30,p)
S('bath/plop_1.wav',12.72,.35,-.4,.1,1.3); S('bath/plop_2.wav',13.16,.35,.4,.1,1.2)
# ---------- the three
for i,at in enumerate((14.28,14.48)): S('sleep/paw_%d.wav'%(1+i),at,.7,-.3+.6*i); S('bath/squeak_%d.wav'%(1+i),at+.03,.16,-.3+.6*i,.1,1.3)
whimper(14.55,.24,-.25); S('sleep/meow_1.wav',14.95,.36,.3,.3,1.3); S('bath/shiver.wav',14.35,.3)
S('bath/plop_3.wav',15.26,.55,-.2,.2,1.5)
t=T(.34); x=hp(noise(.34),700)*(np.linspace(0,1,len(t))**2*np.where(t<.31,1,0))[:,None]; put(x,15.40,.10,-.2,.2); x=bp(noise(.22),1200,7000)*np.exp(-T(.22)*16)[:,None]; put(x,15.75,.55,-.2,.3); put(voice([(0,900),(.16,1300)],.16,700,4000,5)*env(int(.16*SR),[(0,0),(.02,1),(.16,0)])[:,None],15.76,.22,-.2,.3)   # a-tchoo
S('bath/giggle_1.wav',16.15,.3,.2,.3,1.25)
for i in range(3): S('yard/pop_%d.wav'%(1+i),16.36+i*.16,.4,-.2+.2*i,.2,1.2+.15*i); put(bell((85,89,92)[i],1.4),16.36+i*.16,.13,-.2+.2*i,.8)
for c,at in ((10,16.45),): C(c,at,.4)
# ---------- Duchess: soft steps over the rug, a kiss, a rainbow
S('sleep/meow_1.wav',10.45,.16,.4,.4,1.5)
for i in range(5): S('sleep/stepSoft_%d.wav'%(1+i%4),17.12+i*.19,.75,-.5+i*.08,.1,1.2)
S('bath/shiver.wav',17.2,.45,.2); whimper(17.35,.18,.1,1.1); C(10,17.95,.22,.4,.95)
put(whoosh(.5,400,2200,.8),18.18,.16,-.1); S('bath/plop_3.wav',18.60,.75,0,.3,1.5); S('sfx/popOpen.wav',18.61,.45,0,.3,1.35)   # mwah
for i,m in enumerate((73,77,80,85,89,92)): put(bell(m,2.2),18.68+i*.075,.17,-.5+i*.2,.8)   # one note for each of her colours
S('chest/shine2.ogg',18.68,.6,0,.4); S('sfx/sparkle.ogg',18.72,.4,0,.4); put(pad([49,56,61,65,68],2.0,400,4200,.15,1.0),18.66,.36,0,.6)
S('yard/pop_1.wav',18.80,.4,0,.2,1.3); S('yard/pop_2.wav',19.06,.4,.3,.2,1.5); S('bath/giggle_1.wav',19.15,.4,.1,.3,1.25); S('sleep/meow_2.wav',19.6,.3,.35,.3,1.35); put(purr(1.6)*env(int(1.6*SR),[(0,0),(.3,1),(1.3,1),(1.6,0)])[:,None],18.9,.12)
O=3.4
# ---------- every hug: a squeeze, a pop, a step up the scale
S('park/hg_hug.wav',17.15,.8); put(purr(3.8)*env(int(3.8*SR),[(0,0),(.5,.6),(3.5,1.4),(3.8,0)])[:,None],17.2,.13)
GT=(.95,1.6,2.15,2.6,2.98,3.3,3.58)
for i,a in enumerate(GT):
    at=17+a; k=i/6; S('squish/happy.wav',at-.05,.55,0,.2,1.25-.55*k); S('chest/poof.ogg',at-.06,.45+.35*k,0,.2,1.2-.35*k); S('yard/pop_%d.wav'%(1+i%3),at,.8,0,.2,1.5-.75*k); put(boom(.6+.6*k,150-50*k,60-24*k),at,.30+.6*k,0,.3)
    for j,m in enumerate((61,65,68)): put(bell(m+(0,2,4,5,7,9,12)[i]+12,1.6),at+j*.03,.11,-.4+.4*j,.6)
    S('sfx/sparkle.ogg',at+.02,.2+.03*i,0,.3)
S('bath/giggle_2.wav',18.7,.45,-.3); S('bath/giggle_3.wav',19.6,.45,.3); C(5,19.3,.35,-.4); C(8,20.0,.35,.4)
for i in range(4): S('park/ss_creak_%d.wav'%(1+i%3),21.0+i*.33,.32+.07*i,(-.4,.4)[i%2],.3,.8)
C(10,21.45,.5,0,1.15); r=np.tanh(lp(noise(1.0),130,2)*5)*env(int(1.0*SR),[(0,0),(.6,.7),(1,1)])[:,None]; put(r,21.65,.40)
for i in range(9): S('sleep/thump_%d.wav'%(1+i%4),21.72+i*.10,.35,(-.5,.5)[i%2])   # two tails on the floor
# ---------- the house can hardly hold them
r=np.tanh(lp(noise(3.1),120,2)*5)*env(int(3.1*SR),[(0,.3),(1.5,.5),(1.7,1),(2.4,.8),(3.0,1.25),(3.1,0)])[:,None]; put(r,22.55,.48,0,.2)
S('bath/squeak_1.wav',23.03,.35,-.2,.3,.7); S('bath/squeak_2.wav',23.86,.35,.2,.3,.7); put(whoosh(.3,300,1500,.5),23.4,.35)
thunder(24.22,1.0,-.1,'big',1.06)
for i in range(16): S('chest/wood_hit_%d.wav'%(1+i%3),24.22+i*.085+rng.uniform(0,.02),.25+.018*i,(-.6,.6)[i%2],.15,rng.uniform(.8,1.2)); 
for i in range(7): S('park/ss_creak_%d.wav'%(1+i%3),24.3+i*.18,.35,(-.5,.5)[i%2],.2,.8+.07*i)
t=T(1.35); fr=np.geomspace(90,560,len(t)); put(sum(np.sin(2*np.pi*np.cumsum(fr*k)/SR)/k for k in (1,1.5,2))*env(len(t),[(0,0),(1.2,.9),(1.34,1),(1.35,0)])**1.5,24.27,.12,0,.3)
put(boom(1.8,120,34,3),25.62,1.15,0,.5); S('chest/wood_burst.ogg',25.60,1.1,0,.3); S('chest/bam.ogg',25.62,.8,0,.3); thunder(25.66,.8,.1,'massive',.94); S('yard/boing_2.wav',25.72,.7,0,.2,.7); S('yard/boing_3.wav',25.98,.4,0,.2,.8)
for i in range(18): S('chest/%s_debris_%d.wav'%(('wood','stone')[i%2],1+i%3),25.8+i*.075,.40*(1-i/26),rng.uniform(-.8,.8),.15)
t=T(1.0); fr=np.geomspace(1500,380,len(t)); put(np.sin(2*np.pi*np.cumsum(fr)/SR)*env(len(t),[(0,0),(.1,1),(1,0)]),25.72,.05,-.5,.4)
# the shake: wet ears, left and right
for i in range(15): at=26.72+i*.0785; S('sleep/rustle_%d.wav'%(1+i%3),at,.7*(1-i/24),(-.7,.7)[i%2],.1,.75); S('chest/soft_hit_%d.wav'%(1+i%3),at,.42*(1-i/24),(-.7,.7)[i%2],.1,1.2)
x=hp(noise(1.5),1600); x*=(.5+.5*np.sin(2*np.pi*6.4*T(1.5)))[:,None]; put(x*env(len(x),[(0,0),(.2,1),(1.0,.8),(1.5,0)])[:,None],26.72,.12)
for i,at in enumerate((26.95,27.05,27.2,27.32,27.4,27.45,27.5)): S('bath/plop_%d.wav'%(1+i%3),at,.45,rng.uniform(-.7,.7),.1,rng.uniform(1,1.6))
S('bath/giggle_3.wav',27.85,.35,0,.3,.7)
# ---------- WOOF
x=bp(noise(.8),300,2200); put(x*env(len(x),[(0,0),(.7,1),(.78,.2),(.8,0)])[:,None]**1.4,28.30,.30,-.1,.2); t=T(.8); fr=np.geomspace(140,420,len(t)); put(np.sin(2*np.pi*np.cumsum(fr)/SR)*env(len(t),[(0,0),(.72,1),(.8,0)]),28.30,.07)
woof(29.12,1.25,.82); put(whoosh(1.3,7000,300,.05),29.13,.75,0,.4); S('chest/full.ogg',29.14,.6,0,.4); put(pad([49,56,61,65,68],3.0,700,5200,.2,1.2),29.2,.5,0,.6); S('intro/dawn.ogg',29.35,.8,0,.4)
for i,m in enumerate((73,77,80,85,89,92,97,101)): put(bell(m),29.5+i*.09,.11,-.7+i*.2,.8)
woof(30.45,.62,1.35,0); S('yard/pop_1.wav',30.05,.6,-.2,.2,.8); S('chest/shine5.ogg',30.1,.5,.2,.3)
for i,at in enumerate((29.75,30.7,31.2)): C((3,9,12)[i],at,.28,(.4,-.4,.2)[i])
# Duchess draws the rainbow, then jumps over to the other roof
t=T(1.0); fr=np.geomspace(500,1900,len(t)); put(np.sin(2*np.pi*np.cumsum(fr)/SR)*env(len(t),[(0,0),(.15,1),(.8,.8),(1,0)]),30.47,.05,-.2,.6)
for i,m in enumerate((77,80,85,89,92,97)): put(bell(m,1.4),30.5+i*.07,.10,-.5+i*.2,.7)
S('hop/hp_jump_1.wav',31.78,.5,-.2); S('chest/soft_hit_1.wav',32.06,.8,.2); S('hop/hp_jump_2.wav',33.14,.4,.1); S('chest/soft_hit_2.wav',33.57,.6,.1)
# ---------- the kitten
put(whoosh(.35,500,4200,.5),31.72,.45,.3); 
for i in range(4): S('chest/wood_hit_%d.wav'%(1+i%3),31.85+i*.08,.4,.2)
def poof(at,p=0): S('chest/poof.ogg',at-.05,.85,p,.2); put(whoosh(.4,300,1800,.5),at-.2,.3,p); S('bath/boing.wav',at+.12,.25,p)
poof(32.15,.2); put(boom(.9,120,45),32.15,.6); S('sleep/creak_1.wav',32.3,.5,.2,.2,1.2); S('sleep/meow_2.wav',32.5,.45,.2,.3,.9); S('yard/pop_2.wav',32.85,.5,.2,.2,.7)
put(whoosh(.7,500,2600,.4),33.12,.4,.5); S('yard/boing_3.wav',33.2,.45,.1,.2,1.3); S('yard/boing_1.wav',33.26,.35,.3,.2,1.5); S('chest/fall.wav',33.2,.35,.6); S('chest/wood_hitHeavy_2.wav',33.72,.9,.7); S('yard/thud_2.wav',33.72,.7,.7); S('chest/wood_debris_1.wav',33.8,.5,.7)
put(whoosh(.35,700,3000,.5),33.5,.3,.5); S('sleep/meow_1.wav',33.85,.95,.1,.4,.62); put(purr(1.1)*env(int(1.1*SR),[(0,0),(.2,1),(.8,1),(1.1,0)])[:,None],34.5,.20,.1)
for i in range(3): S('yard/pop_%d.wav'%(1+i),34.62+i*.1,.35,-.1+.2*i,.2,1.3+.15*i)
# ---------- the bowl
put(whoosh(.4,3000,600,.5),34.95,.4,-.3); S('bath/boing.wav',35.05,.25,.4,.2,1.3); poof(35.22); put(boom(1.1,125,44),35.22,.8,0,.3); S('chest/fall.wav',35.3,.35); S('chest/glass_hitHeavy_1.ogg',35.55,.55); S('yard/thud_1.wav',35.52,.9); put(bell(85,2),35.55,.16,0,.6); put(boom(.8,130,50),35.52,.6)
S('bath/rinse_1.wav',35.62,.55); rainy(35.6,36.38,.05,fi=.08,fo=.1); t=T(.8); fr=np.geomspace(260,900,len(t)); put(np.sin(2*np.pi*np.cumsum(fr)/SR)*env(len(t),[(0,0),(.1,1),(.7,1),(.8,0)]),35.62,.05); put(whoosh(.5,700,3500,.7),36.35,.22)
S('yard/splash_3.wav',36.18,.35,-.3,.1,1.4); put(whoosh(.8,700,5200,.45),36.2,.42,-.2)
for i,m in enumerate((80,85,89,92)): put(bell(m,1.2),36.3+i*.14,.10,-.3+i*.1,.6)
S('yard/splash_1.wav',37.02,.95); S('bath/plop_2.wav',37.02,.8); S('sfx/sparkle.ogg',37.05,.6,0,.3); put(bell(97,2),37.03,.2,0,.7); S('bath/fizz_1.wav',37.2,.3); C(9,37.25,.35,-.5)
# ---------- the ball of wool
put(whoosh(.35,500,3200,.7),37.92,.5,.5); S('chest/soft_hitHeavy_1.wav',38.1,1.0,.6); S('yard/boing_2.wav',38.12,.55,.6)
r=lp(noise(1.7),260)*(.6+.4*np.sin(2*np.pi*7*T(1.7)))[:,None]; put(r*env(len(r),[(0,0),(.15,1),(1.3,1),(1.7,0)])[:,None],38.15,.62)
for i in range(6): S('yard/thud_%d.wav'%(1+i%3),38.2+i*.27,.40,.6-i*.24)
for i in range(9): at=38.2+i*.15; S('hop/hp_jump_%d.wav'%(1+i%3),at,.26,.7-i*.17); S('yard/pop_%d.wav'%(1+i%3),at+.1,.5,.7-i*.17,.15,.75+.06*i); put(bell((73,75,77,80,82,85,87,89,92)[i],.9),at+.1,.10,.7-i*.17,.5)
for at,c,p in ((38.45,5,.3),(38.8,13,.1),(39.2,8,-.2),(39.6,1,-.4)): C(c,at,.34,p)
put(whoosh(1.0,500,4200,.7),39.85,.5)
# ---------- paws on the island
for i,a in enumerate((.62,.92,1.2,1.46,1.7,1.98)):
    at=40.4+a; b=i==5; p=(-.6,-.2,0,.3,.6,0)[i]; put(whoosh(.22,400,2600,.8),at-.2,.3,p); S('chest/soft_hitHeavy_%d.wav'%(1+i%3),at,1.1 if b else .75,p); put(boom(1.6 if b else .5,120 if b else 150,38 if b else 60),at,1.0 if b else .55,p,.3); S('yard/pop_%d.wav'%(1+i%3),at+.03,.5,p,.2,.8+.08*i)
    for j in range(3): put(bell((73,77,80,82,85,89)[i]+(0,4,7)[j],1.3),at+.02+j*.03,.10,p,.6)
S('chest/full.ogg',42.38,.5,0,.4); S('chest/shine3.ogg',42.4,.6,0,.3); put(whoosh(.9,900,6500,.7),43.0,.42,.3)
# ---------- all of them, and the name
S('bath/giggle_1.wav',43.95,.6,.3); put(whoosh(1.4,500,6000,.7),44.9,.42,-.2)
for i,(at,c) in enumerate(((43.9,5),(44.2,8),(44.55,13),(44.9,4),(45.3,17),(45.8,6),(47.6,1),(48.6,12))): C(c,at,.34,(-.6,.5,-.2,.6,-.5,.1,.4,-.4)[i])
for i in range(16): S('chest/paper_hit_%d.wav'%(1+i%3),46.32+i*.035,.40,-.7+i*.09)
S('chest/soft_hitHeavy_1.wav',46.45,.9); S('yard/thud_2.wav',46.45,.7); put(boom(1.3,130,42,2.8),46.45,.8,0,.3); S('sfx/jackpot.ogg',46.5,.55,0,.2); S('sfx/sparkle.ogg',47.6,.4)
S('yard/splash_3.wav',47.72,.3,0,.1,1.3); woof(48.15,.42,1.5,0); S('sleep/meow_1.wav',48.42,.42,.4,.3,1.05)
finish()
