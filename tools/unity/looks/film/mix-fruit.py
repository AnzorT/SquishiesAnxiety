# the Fruit Patch film's sound. The music is one of the menu's tunes: its start in the kitchen, its quiet part under the moon, and its big moment on the watermelon
DUR=44.2
from mixkit import *
M='music/main_menu_2.mp3'; DROP=26.44; AT=111.64; BEAT=.6977   # the tune's big moment lands on DROP
# ---------- music
m1=load(M,0,7.6); a=int(6.36*SR); x=m1[:a]*np.minimum(1,np.arange(a)/SR/.8)[:,None]; put(x,0,.8,0,0,mus)
b=m1[a:a+int(1.0*SR)]; t=np.arange(int(1.0*SR))/SR; sp=np.cumsum(np.clip(1-t,0,1)**1.1); sp=sp[sp<len(b)-2]; k=sp.astype(int); put(b[k]*np.linspace(1,0,len(k))[:,None]**.7,6.36,.8,0,.3,mus)   # it dies with the lamps
off=AT-DROP; q=load(M,8.4+off,DROP-8.4); e=env(len(q),[(0,0),(2.5,.55),(7.5,.8),(9.2,.45),(12.5,.45),(13.1,1.0),(18.04,1.1)]); put(q*e[:,None],8.4,1.25,0,.25,mus)
cut=DROP+16*BEAT; skip=24*BEAT; x=load(M,AT,16*BEAT+.03); n=len(x); f=int(.03*SR); x[-f:]*=np.linspace(1,0,f)[:,None]; put(x,DROP,1.4,0,.02,mus)
y=load(M,AT+16*BEAT+skip,DUR-cut+.1); y[:f]*=np.linspace(0,1,f)[:,None]; put(y,cut,1.4,0,.04,mus)   # six bars out, so that the tune ends with the film
S=lambda p,at,g=1,pan=0,send=.15,r=1:put(rate(load(p),r) if r!=1 else load(p),at,g,pan,send)
C=lambda n,at,g=.4,pan=0,r=1:S('creatures/%d.ogg'%n,at,g,pan,.2,r)
# ---------- the kitchen
kt=load('amb/kitchen.ogg',0,8.2); put(kt*env(len(kt),[(0,0),(.8,1),(6.3,1),(6.7,.15),(8.1,0)])[:,None],0,.45)
for i in range(5): put(bp(noise(.22),900,3200)*np.hanning(int(.22*SR))[:,None],.5+i*.62,.10,-.5)   # the whisk
sz=hp(noise(6.2),3000); sz*=(.5+.5*np.abs(lp(rng.standard_normal((len(sz),2)),30)*40).clip(0,1)); put(sz*env(len(sz),[(0,0),(.6,1),(4.2,1),(4.5,2.2),(5.9,2.2),(6.2,0)])[:,None],.3,.016,.4)   # the pan
for at,c,p in ((.7,3,-.3),(1.7,7,.3),(2.6,12,-.1),(3.5,9,.5)): C(c,at,.36,p)
for at in (2.0,): S('yard/swish_1.wav',at,.4,.5)
S('yard/tap.wav',3.0,.35,.5); S('yard/tap.wav',4.62,.3); S('yard/swish_2.wav',4.72,.75); S('hop/hp_jump_1.wav',4.72,.3); S('chest/soft_hit_1.wav',5.32,.8); S('yard/tap.wav',5.32,.45,r=.8); C(5,5.35,.45,.2)
S('yard/swish_3.wav',5.80,.9); put(whoosh(.7,400,3000,.35),5.80,.42); S('hop/hp_jump_2.wav',5.82,.4)
# ---------- the lamps die
S('sleep/lightsOff.wav',6.38,1.2,0,.4); t=T(1.5); f=np.geomspace(420,34,len(t)); put(np.tanh(2*np.sin(2*np.pi*np.cumsum(f)/SR))*np.exp(-t*2.2),6.38,.36,0,.4); put(boom(1.5,80,34),6.42,.55,0,.5); C(14,6.62,.4,.2)
put(pad([49,56,61,65],8.4,260,1500,1.4,1.4),6.9,.34,0,.6)
for i,m in enumerate((73,77,80,85,89,92,97)): put(bell(m,1.8),6.85+i*.09,.075,-.8+i*.26,.9)
put(whoosh(.35,2600,500,.7),7.0,.3); S('chest/soft_hitHeavy_2.wav',7.3,1.0); S('squish/happy.wav',7.32,.55); put(boom(.5,130,60),7.3,.45); S('bath/boing.wav',7.36,.45); C(16,7.75,.45)
# ---------- the star
for i in range(8): S('chest/glass_hit_%d.wav'%(1+i%3),8.70+i*.062,.10+.012*i,.2,.3,1.6)   # it shakes itself loose
S('yard/pop_2.wav',9.2,.7,.1); put(bell(97,2.4),9.22,.18,0,.9); S('chest/shine2.ogg',9.25,.45,0,.4)
t=T(1.6); f=hz(73)*2**(np.linspace(0,1,len(t))+.012*np.sin(2*np.pi*6*t)); put(np.sin(2*np.pi*np.cumsum(f)/SR)*env(len(t),[(0,0),(.3,1),(1.3,1),(1.6,0)]),9.2,.05,0,.8)
C(8,9.5,.45,-.3); C(11,10.0,.35,.4); put(whoosh(.75,700,8000,.75),10.4,.5,-.3); S('sfx/swoosh.wav',10.62,.6,-.4); S('sfx/sparkle.ogg',10.6,.4,-.4,.4)
# ---------- at the window
yn=load('amb/yard.ogg',0,9.5); put(lp(yn,2600)*env(len(yn),[(0,0),(.6,1),(8,.6),(9.4,0)])[:,None],11.2,.22)
put(whoosh(.7,5200,500,.25),11.2,.6,-.4,.3)
for i,at in enumerate((.30,.44,.52,.66,.74,.88,.98)): put(rate(load('yard/pop_%d.wav'%(1+i%3)),.8+.09*i),11.2+at,.55,-.5+i*.16,.15); S('bath/squeak_%d.wav'%(1+i%3),11.25+at,.12,-.5+i*.16)
C(2,12.35,.45,-.1); C(18,12.7,.4,.3)
# ---------- out of the door
S('sleep/handle.wav',13.34,.8,0,.2); S('sleep/doorOpen.wav',13.46,1.0,0,.3); S('chest/wood_hitHeavy_1.wav',13.54,.8,0,.3); put(boom(.8,120,50),13.54,.5,0,.3)
for i in range(22): S('house/step_%d.wav'%(1+i%4),13.75+i*.072+rng.uniform(0,.03),rng.uniform(.25,.5),rng.uniform(-.5,.5),.12,rng.uniform(1.0,1.4))
for at,c,p in ((13.75,1,0),(14.05,13,-.4),(14.4,6,.4)): C(c,at,.36,p,1.05)
put(whoosh(1.0,600,5200,.8),14.3,.42,.1,.3); C(15,15.35,.4)
# ---------- something rises in front of the moon
put(whoosh(.7,3600,700,.3),16.12,.35,-.3); put(pad([37,44,49],5.6,120,900,2.2,.6),16.0,.62,0,.4); put(pad([49,56,61,65,68],3.4,200,2600,2.8,.35),17.9,.50,0,.6)
n=noise(5.4); r=np.tanh((lp(n,130,2)*3.4)*1.4); put(r*env(len(r),[(0,0),(1.2,.10),(3.2,.5),(4.7,.95),(5.3,1),(5.4,0)])[:,None],16.05,.30,0,.2)
for at,g in ((17.6,.45),(18.7,.65),(19.7,.85),(20.5,1.1)): put(boom(1.7,84,33,2.8),at,g,0,.5); put(whoosh(.8,130,560,.45),at-.35,.55*g,0,.4)   # the wings
S('sleep/thump_1.wav',19.0,.5); put(bell(49,2.2),19.02,.28,0,.7); C(10,19.1,.5,.2); C(4,19.3,.4,-.4); S('squish/happy.wav',19.88,.2)
t=T(1.7); f=np.geomspace(139,1109,len(t)); ris=sum(np.sin(2*np.pi*np.cumsum(f*k)/SR+k)/k for k in (1,1.5,2,3)); put(ris*env(len(t),[(0,0),(1.4,.8),(1.66,1),(1.7,0)])**1.6,19.76,.13,0,.4); put(whoosh(1.6,300,6800,.97),19.85,.42,0,.3)
# ---------- it is Tutti
put(boom(2.4,120,34,3),21.45,1.1,0,.6); S('chest/full.ogg',21.45,.65,0,.4); S('chest/bam.ogg',21.45,.75,0,.4); x=noise(2.0); put(lp(x,3200)*np.exp(-np.arange(len(x))/SR*3.2)[:,None],21.45,.42,0,.5)
put(pad([49,56,61,65,68,73],2.9,900,4600,.12,1.0),21.5,.62,0,.7)
for i,m in enumerate((73,77,80,85,89,92,97,101)): put(bell(m),21.5+i*.07,.13,-.7+i*.2,.8)
for i in range(40): u=rng.uniform(0,1)**1.7; put(rate(load('yard/pop_%d.wav'%(1+i%3)),rng.uniform(1.0,1.9)),21.5+u*1.6,rng.uniform(.08,.25)*(1-u*.7),rng.uniform(-.9,.9),.35)
S('bath/giggle_1.wav',22.15,.75,0,.3); C(17,22.5,.5); S('bath/giggle_2.wav',23.0,.6,0,.3)
# ---------- night turns into morning
put(whoosh(.8,400,6000,.95),23.35,.45,0,.3); put(boom(2.0,110,37,2.8),24.12,.95,0,.6); S('intro/dawn.ogg',24.10,.9,0,.4); S('chest/shine5.ogg',24.12,.75,0,.3); put(pad([46,53,58,61,65],2.5,500,5200,.4,.4),24.0,.46,0,.6)
for i,m in enumerate((70,73,77,82,85,89,94,97,101)): put(bell(m,1.3),24.14+i*.085,.11,.8-i*.2,.7)
put(whoosh(.9,900,7000,.6),25.05,.5,-.3); t=T(.85); f=np.geomspace(180,1500,len(t)); put(np.sin(2*np.pi*np.cumsum(f)/SR)*env(len(t),[(0,0),(.7,1),(.84,1),(.85,0)]),25.58,.07,0,.4)
# ---------- the house
sl=lambda at,g=1:(put(boom(1.3,130,42,2.8),at,1.1*g,0,.3),S('chest/soft_hitHeavy_1.wav',at,.9*g,0,.3),S('yard/thud_2.wav',at,.8*g,0,.2))
def poof(at,p=0): S('chest/poof.ogg',at-.05,.85,p,.2); put(whoosh(.4,300,1800,.5),at-.2,.3,p); S('bath/boing.wav',at+.12,.25,p)
def pops(at,d,n,g=.3): 
    for i in range(n): u=rng.uniform(0,1)**1.4; put(rate(load('yard/pop_%d.wav'%(1+i%3)),rng.uniform(.7,1.8)),at+u*d,rng.uniform(.4,1)*g*(1-u*.6),rng.uniform(-.7,.7),.15)
fl=lambda at,d=.9,g=.38,p=0:put(whoosh(d,700,5200,.45),at,g,p,.2)
fl(25.6,.95,.42,-.2); poof(25.94,-.2); S('chest/fall.wav',26.1,.3); sl(26.44,1.3); S('yard/splash_1.wav',26.45,.7); S('bath/plop_2.wav',26.46,.8); S('slime.wav',26.5,.5); pops(26.5,.7,26,.34)
for i,at in enumerate((26.68,26.77,26.86)): S('bath/plop_%d.wav'%(1+i),at,.6,-.4,.1,1.15+.12*i)
fl(27.2,.9,.42,.3); poof(27.54,.2)
for i in range(7): S('park/ss_creak_%d.wav'%(1+i%3),27.62+i*.055,.16+.02*i,.2,.1,1.2+.06*i)
sl(28.02,.85); put(whoosh(.6,300,5000,.2),28.0,.7,0,.2); S('chest/paper_burst.ogg',28.02,.85,.1)
for i in range(16): S('sleep/rustle_%d.wav'%(1+i%3),28.03+i*.045,.40*(1-i/22),-.8+i*.1,.15,rng.uniform(1,1.5))
poof(29.04); S('chest/wood_hitHeavy_2.wav',29.42,.8); sl(29.42,.65); fl(29.1,1.8,.24,.3)
for i in range(24):   # one grape after another, up the scale
    at=29.66+i*.034; put(rate(load('yard/pop_%d.wav'%(1+i%3)),.9+i*.035),at,.42,-.5+(i%7)*.16,.12); 
    if i%3==0: put(bell((82,85,87,89,92,94,97,99)[i//3],.7),at,.10,-.4+i*.03,.4)
S('bath/plop_1.wav',30.82,.9); put(bell(101,2.4),30.84,.30,0,.7); put(bell(106,2.0),30.84,.14,0,.7); S('sfx/sparkle.ogg',30.86,.75,0,.3)
# ---------- the lawn, the island
put(whoosh(1.5,350,5400,.5),31.2,.62,-.3); S('chest/shine3.ogg',31.25,.5)
for i in range(8): S('yard/pop_%d.wav'%(1+i%3),31.4+i*.14,.55,-.8+i*.22,.15,.8+.06*i); S('hop/hp_jump_%d.wav'%(1+i%3),31.45+i*.14,.22,-.8+i*.22)
for at,c,p in ((31.7,0,-.5),(31.95,8,-.1),(32.2,13,.3),(32.45,3,.5)): C(c,at,.36,p)
put(whoosh(1.0,500,4200,.7),32.6,.5)
S('chest/shine5.ogg',33.85,.6,0,.3); put(boom(1.2,110,45),33.8,.5,0,.4)
for i in range(4): put(whoosh(.55,500,3800,.5),33.7+i*.4,.36,(-.5,.6,.4,-.6)[i],.2)
for i,m in enumerate((70,73,75,77,80,82,85,87,89,92,94,97)): put(bell(m,1.2),33.85+i*.125,.10,-.8+i*.145,.6)
put(whoosh(.9,900,6500,.7),35.5,.45,.4)
# ---------- all of them, and the name
S('bath/giggle_3.wav',36.75,.6,.3); fl(36.6,1.1,.42,.4); S('squish/happy.wav',37.75,.7); S('chest/soft_hitHeavy_1.wav',37.75,.7); put(boom(.7,130,55),37.75,.5)
for i,(at,c) in enumerate(((36.9,0),(37.2,8),(37.95,13),(38.2,4),(38.5,17),(38.8,6),(40.6,1),(41.4,12))): C(c,at,.34,(-.6,.5,-.2,.6,-.5,.1,.4,-.4)[i])
put(whoosh(1.4,500,6000,.9),37.95,.45,-.2)
for i in range(16): S('chest/paper_hit_%d.wav'%(1+i%3),39.32+i*.035,.42,-.7+i*.09)
sl(39.45,.8); S('sfx/jackpot.ogg',39.5,.6,0,.2); S('sfx/coinShower.ogg',39.6,.3); S('sfx/sparkle.ogg',40.6,.45)
finish()
