"""Bau 17. Moulded concrete throat and integrated hardware, assembled at the old door pivot."""
import sys
from pathlib import Path
sys.path.insert(0,str(Path(__file__).resolve().parent))
from kunst61 import *

def strip(name,path,a,b,axis,k):
 # A single continuous strip so the board seams turn the corner.
 vs=[];fs=[]
 for u,v in path:
  for q in (a,b):
   vs.append((u,v,q) if axis=='Z' else (q,u,v))
 for i in range(0,len(vs)-2,2):
  fs.append((i,i+2,i+3,i+1) if axis=='Z' else (i,i+1,i+3,i+2))
 return obj(name,vs,fs,k)

def throat():
 mat('cast','Bretterschalung, Kalk','8C8678',11,.95)
 mat('base','Abgeriebener Zementsockel','504E46',12,.9)
 mat('dark','Schwarzlack','292F2C',2,.65,.32)
 mat('porcelain','Porzellan','EEE6C4',5,.34)
 mat('lit','Pressglas über Glühlampe','EED6A2',13,.34,.1)
 mat('tin','Verzinnter Stahl','969981',3,.49,.62)
 mat('ochre','Ockergelber Korrosionsschutz','AA793A',2,.67,.2)
 part('Wand')
 # The original stops, seal, jambs and clear opening sit behind the splayed cheek.
 path=[(-2.149,-.312),(-2.114,-.312),(-2.051,-.351),(-1.062,-.351),(-1.025,-.339),(-.765,-.151),(-.747,-.114),(-.736,-.081),(-.684,-.081)]
 strip('Verputzte Flanke',path,-1.124,1.142,'Z','wall')
 strip('Bandseite',[(.682,-.081),(.74,-.081)],-1.124,1.142,'Z','wall')
 strip('Sturzrücksprung',[(-.081,1.142),(-.081,1.251)],-2.144,.735,'X','wall')
 # Cast in board shuttering. Deep beam underside kicks back above the head of the steel lining.
 profile=[(-.072,1.246),(-.153,1.246),(-.268,1.132),(-.563,1.132),(-.593,1.162),(-.593,1.613),(-.646,1.667),(-.646,1.677)]
 strip('Stahlbetonsturz',profile,-2.144,.733,'X','cast')
 # Rain lip and a continuous cove between the painted walls and the screed.
 strip('Sockel',[(-2.145,-.367),(-1.069,-.367),(-1.033,-.354),(-.759,-.164),(-.738,-.131),(-.728,-.11)],-1.118,-.957,'Z','base')
 a=[(-2.145,-.367),(-1.069,-.367),(-1.033,-.354),(-.759,-.164),(-.738,-.131),(-.728,-.11)]
 b=[(-2.145,-.302),(-1.070,-.337),(-1.026,-.329),(-.775,-.147),(-.762,-.112),(-.733,-.071)]
 vs=[(x,y,z) for path,z in [(a,-.957),(b,-.925)] for x,y in path]
 obj('Hohlkehle',vs,[(j,j+1,j+7,j+6) for j in range(5)],'base')
 for s,face,tail in [(-1,-2.139,-.358),(1,.723,-.104)]:
  x=face-s*.021
  block('Wandsockel',(x,(tail-2.115)/2,-1.043),(.046,tail+2.115,.18),'base',.012)
  # The last pair of ceiling pipe supports terminate at circular cast sleeves.
 part('Einbau')
 for s in (-1,1):
  for dx,r in ((.81,.032),(.968,.049),(1.126,.043)):
   x=-.708+s*dx;z=1.464
   line('Wanddurchführung',(x,-.586,z),(x,-.610,z),r+.023,'iron',.003,36)
   line('Rohrmuffe',(x,-.608,z),(x,-.662,z),r+.009,'dark',.002,32)
   ring('Pressring',(x,-.655,z),r+.011,.004,'dull','Y',32,8)
 # Angled steel sheathing at the vulnerable reveal, pegged to the concrete.
 e=Vector((.260,.188,0)).normalized();normal=Vector((e.y,-e.x,0))
 p=Vector((-1.025,-.339,0))+e*.22+normal*.003
 block('Anfahrschutz',p+Vector((0,0,.073)),(.146,.015,2.092),'edge',.003,(0,0,math.atan2(e.y,e.x)))
 for z in (-.826,-.386,.054,.494,.934):
  a=p+Vector((0,0,z))
  line('Maueranker',a+.006*normal,a+.022*normal,.014,'dull',.0015,6)
  line('Ring',a,a+.011*normal,.022,'iron',.001,16)
 # Set the shoe into the floor and keep the top below the moving panel.
 block('Trittbett',(0,-.351,-1.12),(1.356,.512,.018),'iron',.004)
 for j in range(2):
  x=(j-.5)*.666
  block('Gussrost',(x,-.35,-1.114),(.662,.486,.011),'dull',.003)
  for u in (-.302,.302):
   for v in (-.211,.211):
    line('Senkschraube',(x+u,-.35+v,-1.112),(x+u,-.35+v,-1.106),.009,'steel',.0007,12)
  for i in range(13):
   u=x+(i-6)*.043
   block('Entwässerung',(u,-.353,-1.108),(.015,.363,.0026),'black',.001)
   block('Steg',(u+.016,-.353,-1.107),(.01,.381,.005),'steel',.0015)
 for x in (-.674,.674):
  block('Einfasswinkel',(x,-.358,-1.111),(.014,.498,.012),'iron',.003)
 # The mechanical interlocks on the inside face turn with the leaf.
 part('Blatt')
 for s in (-1,1):
  x=-.35;z=s*.553-.02
  line('Zugstange',(x,-.114,s*.056-.02),(x,-.114,s*.95-.02),.015,'dull',.001,16)
  for d in (.19,.84):
   a=s*d-.02
   block('Gleitlager',(x,-.104,a),(.105,.06,.077),'edge',.01)
   for u in (-.033,.033):stud(x+u,-.134,a,-1,.007)
  line('Stellmutter',(x,-.114,z-.042),(x,-.114,z+.042),.022,'steel',.002,6)
  line('Schubstück',(x,-.114,s*.882-.02),(x,-.114,s*.993-.02),.024,'iron',.002,20)
  block('Fanglasche',(-.401,-.108,s*.941-.02),(.211,.053,.082),'edge',.009)
  for u in (-.467,-.323):stud(u,-.135,s*.941-.02,-1,.011)
 rounded('Winkeltrieb',-.35,-.02,[(-.088,.239,.201,.042),(-.134,.218,.181,.036),(-.139,.186,.160,.032)],'paint')
 line('Umlenkung',(-.35,-.134,-.02),(-.35,-.16,-.02),.047,'iron',.003,28)
 line('Schraubzapfen',(-.35,-.155,-.02),(-.35,-.172,-.02),.019,'steel',.002,6)
 for s in (-1,1):
  for d in (-1,1):stud(-.35+d*.068,-.139,-.02+s*.057,-1,.007)
 # The heavy pull sits in the gap between pressed ribs so it clears the jamb.
 for z in (.355,.604):
  block('Griffplatte',(.39,-.085,z),(.115,.029,.084),'edge',.007)
  for d in (-.038,.038):stud(.39+d,-.1,z,-1,.007)
  line('Bügelanschluss',(.39,-.092,z),(.39,-.135,z),.025,'iron',.002,20)
 pipe('Zuziehgriff',[(.39,y,z) for y,z in [(-.122,.355),(-.159,.355),(-.175,.364),(-.181,.379),(-.181,.58),(-.175,.595),(-.159,.604),(-.122,.604)]],.015,'rim',16)
 # The grip is part of the wheel, with a single worn index tab.
 part('Handrad')
 x=.027188
 for j in range(5):
  a=(j+.25)*2*pi/5;c=cos(a);d=sin(a)
  line('Speichenschuh',(x+.124*c,-.177,-.02+.124*d),(x+.155*c,-.177,-.02+.155*d),.018,'lever',.003,16)
 a=pi*.5
 pipe('Stellmarke',[(x+.158*cos(a+.06*j),-.177,-.02+.158*sin(a+.06*j)) for j in range(-2,3)],.0177,'ochre',18)
 part('Einbau')
 lamp()

def lamp():
 x=-1.474;z=.785
 # Steel conduit with return bend, round connection box and insulated gland.
 route=[(-1.941,-.38,1.172),(-1.941,-.38,.888)]
 for i in range(1,8):
  a=i*pi/14
  route.append((-1.838-.103*cos(a),-.38,.888-.103*sin(a)))
 route.extend([(-1.769,-.38,z),(x-.075,-.38,z)])
 pipe('Panzerschlauch',route,.013,'dark',14)
 for a in (1.042,):
  block('Rohrschelle',(-1.941,-.366,a),(.079,.033,.026),'iron',.003)
  ring('Rohrband',(-1.941,-.38,a),.013,.004,'dull','Z',20,8)
  for s in (-1,1):stud(-1.941+s*.028,-.383,a,-1,.005)
 for r,y,k in ((.073,-.414,'dark'),(.064,-.423,'dull'),(.056,-.429,'edge')):
  line('Abzweigdose',(-1.789,y+.09,z),(-1.789,y,z),r,k,.004,32)
 for s in (-1,1):stud(-1.789+s*.044,-.429,z,-1,.006)
 for u in (-1.864,-1.713,x-.104):
  line('Kabeleinführung',(u-.018,-.38,z),(u+.018,-.38,z),.022,'iron',.001,8)
 # Blackened wall shoe with a porcelain insulator, ribbed pressed-glass lens, cage and visor.
 rounded('Wandleuchte',x,z,[(-.344,.225,.357,.103),(-.405,.229,.357,.105),(-.422,.202,.332,.094)],'dark')
 for s in (-1,1):
  for d in (-1,1):
   stud(x+s*.085,-.412,z+d*.107,-1,.008)
 rounded('Gummidichtung',x,z,[(-.411,.19,.329,.09),(-.436,.189,.323,.088)],'black')
 rounded('Porzellan',x,z,[(-.427,.177,.311,.087),(-.447,.166,.3,.082)],'porcelain')
 rounded('Streuglas',x,z,[(-.441,.156,.289,.077),(-.488,.15,.273,.074),(-.512,.129,.258,.062),(-.528,.087,.219,.042),(-.535,.022,.15,.010)],'lit')
 for h in (-.085,0,.085):
  pts=[(x+.101*cos(i*pi/16),-.421-.134*sin(i*pi/16),z+h) for i in range(17)]
  pipe('Glaskorb',pts,.005,'iron',10)
 for u in (-.062,-.021,.021,.062):
  dz=.174-2.15*u*u;f=.138-6.47*u*u
  pts=[(x+u,-.42-f*sin(i*pi/12),z-dz*cos(i*pi/12)) for i in range(7)]
  pts=[(a,b,max(z-dz,c-.056)) for a,b,c in pts]
  pts.extend((a,b,2*z-c) for a,b,c in reversed(pts.copy()))
  pipe('Strebe',pts,.0047,'iron',10)
 # Rolled edge of the reflector.
 pts=[];fs=[]
 for i in range(15):
  a=(i-7)*pi/24
  for y,h in [(-.372,.004),(-.54,0),(-.569,-.014),(-.567,-.023),(-.537,-.006),(-.377,-.003)]:
   pts.append((x+.165*sin(a),y,z+.018+(.185+h)*cos(a)))
 for i in range(14):
  for j in range(6):
   l=i*6+j;r=i*6+(j+1)%6
   fs.append((l,r,r+6,l+6))
 obj('Blechschirm',pts,fs,'edge',smooth=True)
 pipe('Bördelung',[pts[i*6+2] for i in range(15)],.006,'dull',10)

def arrow():
 # Draw the wayfinding stencil into the wall texture, in metres on the wall.
 import numpy as np
 w=1024;h=512
 y,x=np.mgrid[0:h,0:w]/h
 mask=np.zeros_like(x)
 def stroke(a,b,r):
  u,v=a;s,t=b
  k=np.clip(((x-u)*(s-u)+(y-v)*(t-v))/((s-u)**2+(t-v)**2),0,1)
  d=np.hypot(x-u-k*(s-u),y-v-k*(t-v))
  np.maximum(mask,np.clip((r-d)*h+.5,0,1),out=mask)
 letters={
  'H':['00 08','40 48','04 44'],
  'O':['18 07 01 10 30 41 47 38 18'],
  'F':['00 08 48','04 34'],
  'S':['47 38 18 07 05 14 34 43 41 30 10 01'],
  'T':['08 48','28 20'],
  'I':['20 28'],
  'E':['40 00 08 48','04 34'],
  'G':['47 38 18 07 01 10 30 41 44 24']}
 for j,c in enumerate('HOFSTIEGE'):
  for path in letters[c]:
   pts=[(.161+j*.195+int(p[0])*.027,.609+int(p[1])*.031) for p in path.split()]
   for a,b in zip(pts,pts[1:]):stroke(a,b,.0168)
 mask[(x>.147)&(x<1.53)&(y>.239)&(y<.365)]=1
 mask[(x>1.281)&(x<1.89)&(abs(y-.302)<.43*(1.89-x))]=1
 mask[(x<1.435)&(x>1.278)&(abs(y-.302)>.063)&(abs(y-.302)<1.41*(1.435-x))]=0
 mask[(x>.416)&(x<.434)&(y>.565)]=0
 mask[(x>.844)&(x<.858)&(y>.575)]=0
 mask[(x>1.739)&(x<1.752)&(y>.566)]=0
 im=bpy.data.images.new('Wegezeichen',width=w,height=h,alpha=False)
 buf=np.stack([mask,mask,mask,np.ones_like(mask)],axis=2).astype(np.float32)
 im.pixels.foreach_set(buf.ravel());im.file_format='PNG'
 im.filepath_raw=str(root.parent/'Assets/Art61/Hofstiege62.png')
 im.save()

if __name__=='__main__':
 gate(throat)
 arrow()
