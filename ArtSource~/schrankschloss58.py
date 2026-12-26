from pathlib import Path
import sys
sys.path.insert(0,str(Path(__file__).resolve().parent))
import bau17_56 as b
from math import pi,cos,sin
b.start('Schrankschloss58')
b.metalwork('4E5146')
b.part('Gehaeuse')
b.block('Befestigungsplatte',(0,-.045,0),(.342,.028,.153),'iron',.007)
b.block('Obere Gusswange',(0,-.079,.047),(.204,.054,.052),'paint',.007)
b.block('Untere Gusswange',(0,-.079,-.047),(.204,.054,.052),'paint',.007)
for s in (-1,1):
 b.block('Lagerwange',(s*.085,-.078,0),(.034,.054,.096),'dull',.005)
 b.block('Fensterlippe',(0,-.106,s*.027),(.131,.005,.012),'iron',.002)
 b.block('Messingkante',(0,-.108,s*.020),(.127,.002,.003),'brass',.0006)
 for z in (-.053,.053):
  x=s*.148
  b.line('Schlitzschraube',(x,-.06,z),(x,-.066,z),.007,'steel',.0008)
  b.block('Schlitz',(x,-.0666,z),(.009,.001,.0017),'black',.00025)
 b.ring('Drueckerfuehrung',(s*.137,-.078,0),.026,.003,'iron',axis='Y')
b.part('Druecker')
b.line('Drueckerstift',(0,-.058,0),(0,-.108,0),.020,'steel',.001)
b.line('Messingkappe',(0,-.103,0),(0,-.115,0),.026,'brass',.002)
b.part('Ziffernrolle')
r=.0495
v=[(x,r*cos((i+.5)*pi/5),r*sin((i+.5)*pi/5)) for x in (-.023,.023) for i in range(10)]
faces=[tuple(reversed(range(10))),tuple(range(10,20))]+[(i,(i+1)%10,(i+1)%10+10,i+10) for i in range(10)]
b.obj('Zehnflächige Emaille-Rolle',v,faces,'bone',.001)
for s in (-1,1):
 b.line('Achskragen',(s*.023,0,0),(s*.028,0,0),.024,'brass',.001)
b.save()

