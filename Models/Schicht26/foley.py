"""Close switch sounds. Raw torch detents by BenjaminNelan, Freesound 410359 and 410360, CC0 1.0.
All body, room, contact, cloth, paper, liquid and mechanical layers synthesised here.
Python 3.10, numpy, scipy, soundfile 0.14."""
from pathlib import Path
import math
import numpy as np
from scipy import signal
import soundfile as sf
root=Path(__file__).parent
out=root.parents[1]/'Assets/Resources/R26'
out.mkdir(parents=True,exist_ok=True)
sr=44100
rng=np.random.default_rng(21675)
def source(num):
    s,rate=sf.read(root/'samples'/f'{num}.mp3')
    assert rate==sr
    return s.mean(1)
def band(s,lo,hi):
    return signal.sosfilt(signal.butter(2,[lo,hi],fs=sr,btype='bandpass',output='sos'),s)
def norm(s):return s/(abs(s).max()+1.e-8)
def retime(a,ratio):
    return np.interp(np.arange(0,len(a),ratio),np.arange(len(a)),a)
def begin(dur):
    global a
    a=np.zeros(int(sr*dur))
def put(t,v,amp):
    j=int(t*sr)
    a[j:j+len(v)]+=amp*norm(v[:len(a)-j])
def grain(t,dur,gain,lo,hi,power=1,attack=.4):
    u=np.linspace(0,1,int(dur*sr))
    env=np.sin(np.pi*.5*np.where(u<attack,u/attack,(1-u)/(1-attack)))**power
    put(t,band(rng.standard_normal(len(u)),lo,hi)*env,gain)
def plate(t,base,amp,decay=55):
    u=np.arange(int(sr*min(.4,7/decay)))/sr
    impulse=np.zeros_like(u)
    for i,ratio in enumerate([1,1.58,2.77,3.98,5.33,7.53,9.1]):
        freq=base*ratio*rng.uniform(.984,1.018)
        impulse+=np.sin(2*np.pi*u*freq)*np.exp(-decay*(1+.35*i)*u)/(1+.48*i)
    put(t,impulse,amp)
def room():
    # Early concrete reflections only. Leave air and music to the game.
    dry=a.copy()
    for ms,g in [(7,.088),(14,-.066),(23,.058),(36,-.043),(49,.028),(68,.017)]:
        n=int((ms+rng.uniform(-.7,.7))*44.1)
        a[n:]+=band(dry[:-n],180,6500)*g
def write(name,i,peak=.76):
    room()
    v=np.tanh(norm(band(a,67,15700))*1.41)
    v[-700:]*=np.linspace(1,0,700)**2
    v=norm(v)*peak
    sf.write(out/f'{name}{i}.wav',v,sr,subtype='PCM_16')
    print(name,i,round(20*np.log10(np.max(np.abs(v))),2),round(10*np.log10((v*v).mean()),2))
on1,on2=map(source,[410359,410360])
detents=[[on1[1260:4600],on2[:3750]],[on1[11700:15800],on2[10650:14550]]]
for uv in range(2):
    for off in range(2):
        for i in range(4):
            begin(.358)
            tick=rng.uniform(.014,.028)+.013*uv
            release=tick+rng.uniform(.038,.063)+uv*.028
            tone=(385 if uv else 542)*(1-.18*off)*rng.uniform(.96,1.04)
            grain(.0001,tick+.022,.125,270,2400,1.4,.69)
            put(tick,retime(detents[off][i%2],rng.uniform(.84,1.035)-uv*.13),1)
            plate(tick+.005,tone,.26,83)
            plate(tick+.006,tone*.36,.16,99)
            grain(tick+.006,.022,.11,2100,7000,.8,.06)
            if uv:grain(tick,.11,.17,700,3900,1.2,.39)
            put(release,retime(detents[1-off][(i+1)%2],rng.uniform(.79,.99)),.52 if not off else .33)
            plate(release+.007,tone*.71,.196,57)
            grain(release+.011,.081,.039,110,1560,1.8,.22)
            write(('Filter' if uv else 'Licht')+('Aus' if off else 'Ein'),i)
for i in range(3):
    begin(.66)
    grain(.0,.45,.26,350,4100,1.75,.34)
    for j in range(27):
        t=rng.uniform(.02,.414)
        grain(t,rng.uniform(.006,.041),rng.uniform(.026,.197),700,8500,.85,.23)
    grain(.3,.136,.17,100,1800,.9,.72);plate(.392,156,.21,71)
    write('Blatt',i,.56)
    begin(.61)
    grain(.021,.4,.29,112,1620,.86,.27)
    for j in range(21):
        t=.013+.386*(j/21)**1.39;plate(t,204+rng.uniform(-58,42),rng.uniform(.022,.115),126)
    for t,b,g in [(0,418,.32),(.023,143,.62),(.398,111,.81),(.412,306,.325),(.451,488,.087)]:
        plate(t,b*rng.uniform(.91,1.09),g,51)
        grain(t,.063,g*.59,128,5100,2,.046)
    write('Lade',i)
    begin(.463)
    for t,b,g in [(0,234,.43),(.022,439,.245),(.109,171,.68),(.114,593,.86),(.132,1148,.25),(.169,281,.21)]:
        plate(t,b*rng.uniform(.937,1.062),g,52)
        grain(t,.023,g*.61,286,7600,2,.05)
    grain(.009,.17,.117,300,3400,1.17,.71)
    write('Last',i)
    begin(1.09)
    plate(.003,410,.74)
    grain(.039,.755,.31,1020,10200,.72,.28)
    grain(.106,.703,.32,343,2800,.67,.41)
    for j in range(92):
        l=rng.uniform(.102,.877)
        u=np.arange(int(.034*sr))/sr
        put(l,np.sin(6.283*u*rng.uniform(490,2900)*(1+9.1*u))*np.exp(-u*rng.uniform(109,251)),rng.uniform(.018,.138))
    write('Hahn',i,.73)
    begin(.34)
    grain(0,.239,.23,250,2750,1.65,.43)
    grain(.028,.081,.132,1100,6500,1.2,.55)
    plate(.077,149,.132,87)
    write('Griff',i,.34)
    begin(.403)
    plate(.018,423,.47,84)
    grain(0,.108,.2,445,5200,1.64,.35)
    plate(.097,283,.65,61)
    plate(.118,651,.17,59)
    write('Marke',i,.69)
