"""Three false books of the registry. Gilt calf, marbled boards, jointed brass bail.
The local origin is the shelf catch. Positive z faces the reader."""
import sys
from pathlib import Path
src=Path(__file__).resolve().parent
sys.path.insert(0,str(src))
from kit23 import *
for name,h,k in [('kalb','5e3226',9),('hals','493326',9),('haut','6d4634',9),('bord','9d7442',9),
                 ('goldleaf','ac8954',4),('papier','dbc592',5),('ochre','d0b77e',5),('heft','947655',6),
                 ('grau','4b5050',6),('leinen','5c6356',6),('malz','7a5740',6),
                 ('patina','7f6238',4),('ebony','221c19',9),('faden','ad8a5c',6)]:
    newmat(name,h,k)
def volume(i,cloth,leather):
    o=Model()
    # The existing latch and neighbouring folders leave 349 mm overhead and 192 mm behind the heel.
    o.box('papier',(0,.149,-.093),(.084,.247,.179),.0014,wear=.035)
    for n in range(19):
        o.box(('kraft','paper','creamPaper','papier')[n%4],(.00438*(n-9),.149,-.093),
              (.00113,.247+random.random()*.00178,.179+random.random()*.002),.00031,wear=.043,seg=1)
    for s in (-1,1):
        o.box(cloth,(s*.046,.15,-.093),(.0078,.261,.191),.0025,wear=.52,seg=3)
        o.box(leather,(s*.046,.15,-.024),(.0095,.262,.064),.0026,wear=.57)
        for t in (-1,1):o.box(leather,(s*.046,.15+t*.114,-.17),(.0091,.033,.039),.0026,wear=.67)
    # Convex spine, slightly bagged between the bands.
    def back(u,v):
        x=(u-.5)*.101
        y=.019+.262*v
        z=.005+.017*(1-(2*u-1)**2)+.00056*sin(v*9*pi)*sin(u*pi)
        return x,y,z
    patch(o,leather,back,28,30,.101,.262,.011)
    for h in [.051,.128,.224,.255]:
        v=(h-.019)/.262
        seam(o,'hals',lambda u:back(u,v),.00366,19,10)
        for s in [-1,1]:seam(o,'goldleaf',lambda u:back(u,v+s*.0196),.00073,20,7)
    for u in [.066,.934]:
        seam(o,'hals',lambda v:back(u,v),.00129,24,7)
        for j in range(28):
            v=.012+j*.035
            t=V((0,0,.00115))
            o.tube('faden',V(back(u,v))+t,V(back(u,v+.019))+t,.00039,5,0,.04)
    o.box('hals',(0,.177,.019),(.082,.079,.011),.004,wear=.59)
    o.box('goldleaf',(0,.177,.0246),(.075,.073,.0026),.0007)
    o.box('ochre',(0,.177,.02587),(.069,.067,.0018),.00075)
    for y in (.168,.171):o.box('kraft',(0,y,.02684),(.061,.00084,.00026),.0001)
    # Escutcheon, two folded hinge leaves, knuckle and pin.
    o.rod('hals',(0,.094,.021),Z,.006,.029,32,.001)
    o.rod('patina',(0,.094,.025),Z,.004,.025,32,.00089)
    o.ring('bronze',(0,.094,.027),Z,.003,.018,.021,32,.00045)
    for s in [-1,1]:
        o.screw((s*.018,.094,.028),Z,.0036,'brass')
        o.box('bronze',(s*.012,.102,.029),(.009,.014,.013),.0027)
    o.rod('brass',(0,.104,.035),X,.038,.00456,16,.00086)
    o.box('ebony',(0,.034,-.025),(.032,.024,.044),.0012)
    o.finish('Schliessband26'+str(i),((i-1)*.233,.82,0),True,True)
def handle():
    o=Model()
    o.rod('bronze',(0,0,0),X,.0138,.0071,20,.0014)
    o.box('patina',(0,-.008,.001),(.009,.015,.008),.002)
    o.curve('brass',[(.019*sin(tau*i/36),-.033+.022*cos(tau*i/36),.002) for i in range(36)],.00341,10,True,.54)
    o.rod('bronze',(0,-.055,.002),X,.0174,.00427,12,.00083)
    o.finish('Buchring26',(0,.924,.035),True,True)
for i,(cloth,skin) in enumerate([('grau','kalb'),('leinen','hals'),('malz','haut')]):volume(i,cloth,skin)
handle()
commit('Schliessbaende26')
