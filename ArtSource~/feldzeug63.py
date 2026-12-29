"""Original enlisted field clothing. Metric lofts in the Bau 17 Blender coordinate system."""
import sys
from pathlib import Path
sys.path.insert(0,str(Path(__file__).resolve().parent))
from kunst61 import *
from math import tau,atan2,hypot

def kit():
 metalwork()
 for k,title,col,cat,rough in [
 ('hide','Handschuhleder · tabak','79533B',9,.72),('grain','Abrieb · Rauleder','835C40',9,.74),
 ('heel','Rindsleder · Handballen','65432E',9,.76),('welt','Keder · gefalzt','4E3527',9,.81),
 ('thread','Gewachster Zwirn','B59969',6,.78),('cotton','Baumwollsatin · OD 7','585538',6,.89),
 ('hem','Besatz · OD 7','4C4C32',6,.85),('trim','Einlage Schatten','363823',6,.88),
 ('seam','Leinenfaden · feldgrau','88815D',6,.84),('web','Gurtband · OD 3','85764E',6,.85),
 ('button','Pressstoff · Steinnuss','473528',7,.58),('copper','Brünierter Druckknopf','63513B',3,.57),
 ('wool','Wolltuch · OD','6D6142',6,.94),('boot','Fettleder · Kappe','5F3924',9,.62),
 ('boot2','Fettleder · Beinschutz','764A2C',9,.67),('sole','Gummisohle','292824',7,.92)]:
  mat(k,title,col,cat,rough,.26 if cat==3 else 0.)

def power(x,p):return math.copysign(abs(x)**p,x)
def loops(name,rows,k,w=.16,caps=True):
 n=len(rows[0]);assert all(len(row)==n for row in rows)
 vs=sum(rows,[]);fs=[]
 for j in range(len(rows)-1):
  for i in range(n):
   a=j*n+i;b=j*n+(i+1)%n;fs.append((a,a+n,b+n,b))
 if caps:fs.extend([tuple(range(n)),tuple(reversed(range(len(vs)-n,len(vs))))])
 return obj(name,vs,fs,k,smooth=True,w=w)
def stitches(points,k='thread',r=.00038,pitch=.0042):
 # One mesh per topstitch line, flat lockstitch on the bias.
 vs=[];fs=[];u=None
 for p,q in zip(points,points[1:]):
  p=Vector(p);q=Vector(q);d=q-p
  if d.length<.001:continue
  v=d.normalized();u=v.orthogonal().normalized();w=u.cross(v)
  count=max(1,round(d.length/pitch))
  for i in range(count):
   a=p+d*(i+.088)/count;b=p+d*(i+.75)/count;o=len(vs)
   for loc in (a,b):
    for j in range(5):vs.append(loc+r*(u*cos(tau*j/5)+w*sin(tau*j/5)))
   for j in range(5):
    l=o+j;m=o+(j+1)%5;fs.append((l,l+5,m+5,m))
 if vs:obj('Steppnaht',vs,fs,k,smooth=True,w=.07)

def section(y,x,z,w,h,a,p=.88,r=0):
 return Vector((x+(w+r)*power(cos(a),p),y,z+(h+r)*power(sin(a),p)))
def loft(name,shape,k,p=.88,n=36,w=.17):
 return loops(name,[[section(*row,i*tau/n,p) for i in range(n)] for row in shape],k,w)
def bind(row,k,r=.0012,offset=0,p=.88):
 return pipe('Nahtwulst',[section(*row,i*tau/48,p,offset) for i in range(48)],r,k,8,True,w=.12)
def soften(passes,points):
 a=[Vector(p) for p in points]
 for it in range(passes):
  b=[a[0]]
  for x,y in zip(a,a[1:]):b.extend([x.lerp(y,.25),x.lerp(y,.75)])
  a=b+[a[-1]]
 return a

def tunic_sleeve(shape,side=1,angle=1.87,fold=.0036,detail=True):
 # Shape [(y,x,z,width,depth)...] from elbow to the cuff. Bias folds die out into the button band.
 n=48;L=len(shape);c=shape[-1][0]
 def point(i,a,dr=0):
  y,x,z,w,h=shape[i]
  f=min(1,max(0,(c-y-.045)/.055))
  g=side*a+y*12
  v=fold*(.63*sin(5*g)+.21*cos(8*a-y*19)+.35*sin(3*a-y*36))
  delta=dr+f*v
  p=section(y,x,z,w,h,a,.94,delta)
  p.y+=f*(.006*sin(a*2+.6+y*5)+.005*cos(3*a+y*7))
  return p
 rows=[[point(i,tau*j/n) for j in range(n)] for i in range(L)]
 loops('Satinärmel mit Stauchfalten',rows,'cotton')
 for a in [angle,angle+.088]:
  path=[point(i,a,.0003) for i in range(L-3)]
  pipe('Kappnaht',path,.00085,'hem',7,w=.09)
  if detail:stitches([point(i,a,.00104) for i in range(L-3)],'seam',.00029,.0047)
 for i in (-2,-4):
  bind(shape[i],'hem',.00118,.00014,.94)
  if detail:
   y,x,z,w,h=shape[i]
   stitches([section(y+(.003 if i==-4 else -.002),x,z,w,h,tau*j/52,.94,.00054) for j in range(53)],'seam',.00036)
 # The cuff tab lies over the cloth and follows its curvature.
 y,x,z,w,h=shape[-3]
 rows=[]
 for i in range(20):
  t=i/19;a=angle+(t-.62)*1.35*side
  width=.0165*(1-.47*max(0,(t-.86)/.14))
  rows.append([section(y+dy,x,z,w,h,a,.94,h0) for dy,h0 in [(-width,-.0025),(-width,.0027),(width,.0027),(width,-.0025)]])
 if side>0:rows=[list(reversed(q)) for q in rows]
 tab=loops('Verstelllasche',rows,'hem');tab.modifiers.new('Kanten','BEVEL').width=.0012
 if detail:
  for sign in (-1,1):stitches([section(y+sign*.013,x,z,w,h,angle+(i/20-.62)*1.35*side,.94,.003) for i in range(1,18)],'seam',.00029)
 a=angle+.243*side;v=Vector((cos(a),0,sin(a)))
 p=section(y,x,z,w,h,a,.94,.0026)
 line('Manschettenknopf',p-v*.0015,p+v*.0045,.0102,'button',.0014,24)
 ring0=ring('Rand',p+.0043*v,.0084,.00089,'welt','Z',24,6)
 ring0.rotation_euler=v.to_track_quat('Z','Y').to_euler()
 for d in (-1,1):line('Zwirn',p+v*.0046+Vector((0,d*.00145,0)),p+v*.005+Vector((0,d*.00145,0)),.0011,'seam',0,8)
