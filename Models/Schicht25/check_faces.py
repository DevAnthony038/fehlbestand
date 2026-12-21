from pathlib import Path
import struct,json,math,sys
def test(fp):
 f=fp.read_bytes()
 n,m=struct.unpack_from('<ii',f,0)
 verts=list(struct.iter_unpack('<10f4B',f[8:8+n*44]));tri=list(struct.iter_unpack('<iii',f[8+n*44:]))
 bad=0;worst=0;pos=None
 for index,(i,j,k) in enumerate(tri):
  a,b,c=verts[i],verts[j],verts[k];r=[b[l]-a[l] for l in range(3)];s=[c[l]-a[l] for l in range(3)]
  cross=[r[(e+1)%3]*s[(e+2)%3]-r[(e+2)%3]*s[(e+1)%3] for e in range(3)]
  score=min(sum(cross[t]*v[3+t] for t in range(3)) for v in [a,b,c])/(math.hypot(*cross)+1.e-20)
  if score<=0:
   bad+=1
   if bad<=3:print('triangle',index,round(score,3),a[10:],[[round(y,6) for y in x[:3]] for x in (a,b,c)])
  if score<worst:worst=score;pos=a[:3]
 print(fp.stem,bad,round(worst,2),tuple(round(x,4) for x in pos) if pos else '')
 return bad
root=Path(__file__).parent
files=[root/(key+'.json') for key in sys.argv[1:]]
assert sum(test(root/'mesh'/(name+'.bin')) for path in files for name in json.loads(path.read_text()))==0
