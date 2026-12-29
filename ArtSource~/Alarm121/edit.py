"""Edit existing FEHLBESTAND assets. Run from project root, Python + NumPy."""
from pathlib import Path
import wave
import numpy as np

rate=44100
frames=154350
resources=Path("Assets/Resources")
t=np.arange(frames)/rate

def read(path):
    with wave.open(str(path),"rb") as f:
        assert (f.getnchannels(),f.getsampwidth())==(1,2)
        return f.getframerate(), np.frombuffer(f.readframes(f.getnframes()),"<i2")/32768.

def fade(lo,hi):
    a=np.clip((t-lo)/(hi-lo),0.,1.)
    return a*a*(3-2*a)

def lay(name,offset,speed):
    sr,x=read(resources/(name+".wav"))
    return np.interp((t-offset)*(sr*speed),np.arange(len(x)),x,left=0,right=0)

# Keep the winding, noisy edge of one original pulse. Slow down the diaphragm,
# taper its drive and let the power drop into the existing roller recording.
sr,source=read(Path(__file__).with_name("Hof99.wav"))
assert sr==rate and len(source)==frames
source=source[:round(.99*sr)]
drive=.246+.088*fade(.011,.394)+.014*fade(.72,1.58)-.085*fade(2.18,2.93)
def horn(speed):
    return np.interp(np.cumsum(speed),np.arange(len(source)),source,right=0)
body=horn(drive)*.91
rasp=horn(drive*1.98)*.31
rollers=lay("R61/Rollen1",.005,.806)*.84
strain=lay("R61/Scharnier2",.068,.66)*.69
bed=(body+rasp+rollers+strain)*fade(0,.016)*(1-fade(2.58,3.012))
bed*=1-.56*fade(.675,.818)*(1-fade(.894,1.158))
# The original physical contact recordings keep a separate attack at bolt arrival.
metal=lay("R18/metal1",.813,.81)
brake=lay("R61/Bremse1",.829,.78)
impact=(.61*metal+.74*brake)*fade(.813,.82)*(1-fade(1.47,1.73))
dry=bed+impact
room=dry.copy()
# Short hard wall returns, then scattered, progressively muffled reflections.
for ms,level in [(24,.22),(39,-.17),(64,.15),(87,.119),(133,-.085),(171,.08),(216,-.056),(279,.042),(352,.034),(438,-.025),(515,.015)]:
    delay=round(ms*rate/1000)
    width=3+int(ms/28)
    room[delay:]+=level*np.convolve(dry[:-delay],np.ones(width)/width,"same")
out=.79*np.tanh(room*2.15)*(1-fade(3.21,3.5))
assert len(out)==frames and np.max(np.abs(out))<.8
with wave.open(str(resources/"Hof121.wav"),"wb") as w:
    w.setparams((1,2,rate,0,"NONE","not compressed"))
    w.writeframes(np.rint(out*32767).astype('<i2').tobytes())
print('peak',abs(out).max(),'impact',t[np.argmax(abs(impact))])
print('RMS 100ms',np.sqrt(np.mean(out.reshape(-1,4410)**2,axis=1)).round(3))
