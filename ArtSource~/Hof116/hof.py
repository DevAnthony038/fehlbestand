"""Dawn service yard. Blender X/north/height. Unity anchor W(0,6.82,0)."""
from pathlib import Path
import sys
out=Path(__file__).resolve().parent
src=out.parents[1].parent/'Art-Bau17-M60/Uebergabe/r21-Berlin81/ArtSource~'
sys.path.insert(0,str(src))
import kunst61
from anlauf65 import *
kunst61.root=out
start('Hof116');palette();part('Stiege')
# Portal wraps the existing stair. No geometry inside the 1520 mm passage.
c=21.59
for side in [-1,1]:
 x=c+side*1.014
 slab('Wange',(x,44.082,1.08),(.505,2.76,2.40),'darkcalc',.017)
 slab('Putzkante',(x,45.475,1.157),(.498,.065,2.31),'calc',.008)
 for h in [.22,1.1,2.06]:
  for dx in [-.146,.146]:
   bar('Anker',(x+dx,45.506,h),(x+dx,45.516,h),.014,'wet',9)
 for z in [.51,1.49]:
  slab('Schalnaht',(x,45.508,z),(.493,.003,.006),'wet')
 # Galvanised field drain and a pair of clamping bands.
 pipe=c+side*1.391
 bar('Fallrohr',(pipe,45.33,.16),(pipe,45.33,2.683),.054,'zinc',16)
 for h in [.24,1.89]:
  bar('Schelle',(pipe,45.33,h),(pipe,45.33,h+.037),.066,'iron',16)
  slab('Steg',(pipe,45.244,h+.017),(.036,.122,.025),'iron')
 bar('Speier',(pipe,45.33,.19),(pipe,45.51,.062),.057,'zinc',16)
 # Parapet bedded on the outer paving, beyond the enamel cup and boot.
 x=c+side*1.211
 slab('Bord',(x,47.216,.056),(.169,3.55,.134),'darkcalc',.008)
 for y in [45.53,46.6,47.73,48.88]:
  slab('Fussplatte',(x,y,.139),(.138,.173,.033),'iron',.004)
  for dy in [-.06,.06]:bar('Bolzen',(x,y+dy,.155),(x,y+dy,.164),.012,'zinc',6)
  bar('Stuetzen',(x,y,.147),(x,y,1.008),.024,'iron',12)
  bar('Muffe',(x,y,.139),(x,y,.265),.035,'iron',12)
 for h in [.564,1.005]:
  bar('Handlauf',(x,45.495,h),(x,48.9,h),.025 if h>.6 else .018,'iron',14)
slab('Betonsturz',(c,44.06,2.457),(2.622,2.85,.414),'calc',.022)
slab('Deckplatte',(c,44.086,2.716),(3.174,3.18,.121),'darkcalc',.012)
slab('Blechkante',(c,45.678,2.663),(3.192,.037,.081),'zinc',.005)
slab('Ausgang',(c,45.509,2.437),(.957,.049,.248),'enamel',.009)
for side in [-1,1]:
 for h in [2.358,2.514]:bar('Schrauben',(c+side*.44,45.523,h),(c+side*.44,45.542,h),.009,'zinc',8)
# The return wall closes the service yard all the way to the brickwork.
for lo,hi in [(-9,c-1.255),(c+1.255,52)]:
 span=hi-lo
 count=math.ceil(span/2.6)
 for i in range(count):
  x=lo+(i+.5)*span/count
  slab('Feld',(x,45.021,1.013),(span/count-.004,.374,2.21),'mortar',.007)
  slab('Sockel',(x,45.189,.181),(span/count,.123,.408),'wet',.009)
  slab('Kappe',(x,45.027,2.159),(span/count-.006,.474,.092),'edge',.006)
  if i:
   x-=span/(2*count)
   slab('Pfeiler',(x,45.02,1.073),(.311,.509,2.28),'brick2',.009)
   slab('Pfeilerkopf',(x,45.021,2.248),(.361,.599,.11),'darkcalc',.006)
# Upright boiler house overlooking stair. Stepped parapet, clerestories, slate eaves.
for i,(x,y,w,h) in enumerate([(27.84,42.28,8.39,6.93),(34.58,42.92,5.08,4.95),(12.47,41.08,10.43,7.99),(3.1,40.44,7.95,6.26)]):
 # The two attached wings flank the bunker shell (X 15.24..26.46, roof Y 8.03).
 # Their footings start at yard grade Y 6.82, so keep them clear in plan.
 x+=3.25 if i<2 else -3.25
 slab('Fabrik',(x,y-2.7,h*.5),(w,5.4,h),'brick2' if i%2 else 'brick',.01)
 slab('Gesims',(x,y,h-.05),(w+.29,.48,.203),'darkcalc',.009)
 for side in [-1,1]:
  slab('Dach',(x,y-2.7+side*1.35,h+.41),(w+.3,3.02,.16),'slate',.01,(-side*.299,0,0))
 slab('First',(x,y-2.7,h+.851),(w+.39,.193,.19),'zinc',.018)
 for j in range(int(w/1.82)):
  b=x-w/2+(j+.5)*w/int(w/1.82)
  slab('Rundbogenfeld',(b,y+.066,h-1.693),(1.256,.136,2.108),'wet',.009)
  for k in range(3):
   for l in range(4):
    slab('Sprossenfenster',(b+.389*(k-1),y+.14,h-1.713+.49*(l-1.5)),(.359,.017,.452),pick(('glass','glass','burnt')),.003)
  slab('Tropfkante',(b,y+.092,h-2.816),(1.431,.266,.143),'calc',.008)
  slab('Sturz',(b,y+.079,h-.564),(1.41,.2,.15),'brick3',.005)
  slab('Lisene',(b-.814,y+.127,h*.5),(.204,.277,h-.27),'brick',.005)
 for dx in [-w*.473,w*.473]:
  bar('Abfluss',(x+dx,y+.324,0),(x+dx,y+.324,h),.063,'zinc',14)
# Extend the paving beyond the fence ends. A perimeter wall and trees break up the horizon.
slab('Untergrund',(21.59,69.18,-.224),(108,48,.342),'ground')
for side in [-1,1]:
 x=c+side*19.243
 slab('Hofabschluss',(x,58.4,1.14),(.48,26.67,2.47),'brick2',.016)
 slab('Abdeckung',(x,58.4,2.393),(.61,26.68,.112),'calc',.011)
 for y in [46.5,49.75,53,56.25,59.5,62.75,66,69.25]:
  slab('Pfeiler',(x,y,1.22),(.64,.449,2.62),'brick')
slab('Zaunmauer',(c,70.849,1.14),(39,.38,2.44),'brick2')
# Sand, chips and fall leaves collected along joints outside the access walk.
for i in range(330):
 side=pick([-1,1])
 y=R(45.33,49.837)
 x=c+side*R(1.34,8.1)
 a=R(.021,.11)
 slab('Bruch',(x,y,R(.004,.012)),(a,R(.023,.063),.023),pick(('darkcalc','wet','brick2','mud')),0,(R(-.26,.26),R(-.22,.22),R(-3,3)))
# Join the flat canopy to the original stair soffit. Preserve headroom on the descent.
slab('Stiegendecke',(c,41.976,2.411),(2.62,1.53,.39),'darkcalc')
slab('Ruecksprung',(c,41.412,1.704),(2.53,.332,1.615),'wet',.008)
for side in [-1,1]:
 slab('Deckenwange',(c+side*1.014,41.962,1.164),(.505,1.52,2.49),'darkcalc')
# Fill the exposed wedge under each original mono-pitch boiler shed, and its lane facade.
for dx,dz,yaw,sx,sy,sz in [(8.44,10.43,-15,1,1,1),(-10.55,13.07,21,1.059,.803,1),(-2.06,23.72,-6,.911,.713,.883)]:
 a=math.radians(-yaw)
 def house(label,x,z,h,w,d,b,material,bevel=0,tilt=0):
  slab(label,(c+dx+x*sx*math.cos(a)-z*sz*math.sin(a),45.25+dz+z*sz*math.cos(a)+x*sx*math.sin(a),h*sy),
      (w*sx,d*sz,b*sy),material,bevel,(tilt,0,a))
 for side in (-1,1):
  for j in range(24):
   z=(j+.5)*.212
   top=4.205+.252*z
   house('Giebel',side*5.189,z,(4.127+top)*.5,.319,.213,top-4.127,'brick2')
  house('Ortgang',side*5.365,2.423,4.745,.106,5.463,.16,'slate',.004,math.atan(.252*sy/sz))
  house('Sockel',side*5.37,2.58,.266,.12,5.16,.592,'darkcalc',.008)
  for z in [.157,2.531,4.99]:
   house('Lisene',side*5.382,z,2.062,.172,.31,4.146,'brick',.006)
  for z in [1.357,3.779]:
   house('Fenster',side*5.38,z,2.415,.064,1.512,2.166,'wet')
   for k in [-1,0,1]:
    for j in range(4):
     house('Scheibe',side*5.421,z+k*.471,2.415+(j-1.5)*.505,.022,.441,.476,pick(('glass','glass','burnt')))
   house('Sims',side*5.43,z,1.301,.163,1.632,.094,'darkcalc',.004)
   house('Ziegelsturz',side*5.39,z,3.621,.128,1.628,.235,'brick3')
flush();save()
