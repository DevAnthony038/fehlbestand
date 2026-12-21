"""Engineering and utility hardware for the protection rooms. Reuse 25's switchgear castings, split all moving parts."""
from pathlib import Path
import sys
sys.path.insert(0,str(Path(__file__).parent))
from kit23 import *
old=Path(__file__).parent.parent/'Schicht25'
gear=(old/'verteilung25.py').read_text(encoding='utf8')
gear=gear[gear.index('for k,h,c in '):gear.index('def meter():')]
gear=gear[:gear.index("        o.beam('brass',(s*.085")] + gear[gear.index("    for d in (-1,1):\n        o.rod('bronze',(0,1.168"):]
exec(gear.replace('Kraftfeld25','Kraftfeld26'))
board()
o=Model()
for s in (-1,1):
    o.beam('brass',(s*.085,0,0),(s*.085,-.154,.129),.026,.028,.004)
    o.rod('bronze',(s*.085,0,.026),Z,.021,.022,16,.003)
    o.screw((s*.085,0,.038),Z,.011)
o.rod('brass',(0,-.154,.129),X,.227,.018)
o.rod('oxid',(0,-.154,.129),X,.179,.032,20,.005,.515)
for i in [-1,1]:
    o.rod('braun',(i*.087,-.154,.129),X,.011,.033,16)
o.finish('Trenner26',(0,1.17,.911),True,True)
basin=(old/'waesche24.py').read_text(encoding='utf8')
basin=basin[basin.index("newmat('tile'"):basin.index('    o=Model()\n    for x in (-.762')]
basin=basin[:basin.index("        o.rod('ceramic',(x,1.298")]+basin[basin.index("        o.curve('bronze',[(x,1.188,.23)"): ]
exec(basin.replace('Waschrinne24','Waschrinne26').replace('(0,0,0),True)','(3,0,0),True)'))
wash()
o=Model()
o.rod('ceramic',(0,0,0),X,.163,.012,16,.003)
o.rod('bronze',(0,-.003,0),Y,.047,.021,18,.003)
o.screw((0,.021,0),Y,.009)
for s in (-1,1):o.rod('brass',(.074*s,0,0),X,.023,.018,16,.003)
o.finish('Hahn26',(3,1.298,.21),True,True)
newmat('fluss','b0d7d0',14)
o=Model()
sections(o,'fluss',[(-.386,.014,.017),(-.38,.009,.009),(-.29,.006,.007),(-.11,.008,.008),(-.03,.01,.009),(0,.011,.011)],12)
for j in range(7):
    x,z=cos(j*.898),sin(j*.898)
    o.curve('fluss',[(x*.007,-.38,z*.007),(x*.018,-.367,z*.018),(x*.029,-.365,z*.029),(x*.041,-.38,z*.041)],.0015,5)
o.finish('Strahl26',(3,1.064,.39),False,True)
o=Model()
for j in range(3):
    x=(j-1)*.753
    o.box('bruen',(x,1.004,.72),(.179,.093,.017),.006)
    o.box('ton',(x,1.004,.731),(.164,.079,.006),.002)
    o.rod('bruen',(x,.925,.716),Y,.167,.012,12)
    for s in [-1,1]:o.screw((x+.067*s,1.004,.735),Z,.005)
o.finish('Kennziffer26',(3,0,0),True)
o=Model()
def linen(u,v):
    a=1.11*(u-.5);b=v*1.04
    y=.688+.005*sin(35*u+v)+.007*cos(23*v+.86*u)+.003*sin(33*v-16*u)
    return (a,y,.251+.32*v)
patch(o,'linen',linen,36,13,1.11,.32,.003)
for v in (.068,.93):
    seam(o,'blue',lambda t:(linen(t,v)[0],linen(t,v)[1]+.002,linen(t,v)[2]),.0037,42)
o.finish('Waschstreifen26',(3,0,0),True,True)
def meter():
    # Keyed mechanical counter mounted to the middle drawer, front points toward -Z.
    o=Model()
    o.box('bruen',(0,0,.001),(.471,.178,.034),.011,seg=3)
    o.box('rippe',(0,0,-.019),(.448,.161,.021),.008)
    for s in [-1,1]:
        o.box('rippe',(s*.135,0,-.048),(.146,.149,.055),.007)
        o.box('bruen',(s*.138,0,-.076),(.122,.111,.008),.003)
        o.rod('graphite',(s*.137,0,-.089),Z,.022,.047,32,.004)
        for t in [-1,1]:o.screw((s*.215,t*.059,-.031),NZ,.0075)
        o.box('tafel',(0,s*.055,-.065),(.149,.048,.083),.006,seg=3)
        o.box('brass',(0,s*.034,-.107),(.145,.006,.005),.001)
        o.box('bronze',(s*.064,0,-.097),(.011,.078,.024),.002)
    o.box('graphite',(0,0,-.035),(.154,.104,.012),.002)
    o.box('bruen',(0,0,-.099),(.005,.063,.021),.002)
    o.finish('Sperrwerk26',(0,1,2.4),True)
    o=Model()
    o.rod('bronze',(0,0,-.105),Z,.017,.041,32,.002)
    o.rod('ton',(0,0,-.115),Z,.004,.032,32,.001)
    o.finish('Druecker26',(.137,1,2.4),True)
    o=Model()
    o.rod('bronze',(0,0,0),X,.054,.047,40,.002)
    for j in range(10):
        a=j*tau/10;v=(0,.049*sin(a),-.049*cos(a))
        o.box('creamPaper',v,(.052,.0313,.004),.0008,rot('X',a),.023)
    o.finish('Rolle26',(.028,1,2.341),False)
def grille():
    # Air-intake inspection wall. The two banks of fins and fan body replace the old lower exit.
    o=Model()
    o.box('schiefer',(0,1.37,.043),(2.09,2.19,.086),.021,seg=3)
    o.box('gap',(0,1.381,.089),(1.953,2.055,.046),.013)
    for s in [-1,1]:
        x=s*.975
        o.box('rippe',(x,1.355,.14),(.135,2.227,.174),.013)
        for j in range(11):o.bolt((x,.36+.201*j,.23),Z,.018)
        o.box('tafel',(0,1.36+s*1.027,.158),(1.91,.163,.149),.012)
        for j in range(6):o.bolt((-.81+j*.324,1.36+s*1.027,.234),Z,.016,'blech')
    o.box('staub',(0,.654,.135),(1.84,.484,.104),.016)
    o.box('rippe',(0,.651,.194),(.971,.302,.038),.008)
    o.box('ton',(0,.651,.215),(.934,.268,.009),.004)
    o.box('enamel',(0,.651,.222),(.914,.248,.007),.002)
    for s in [-1,1]:
        for d in [-1,1]:o.screw((s*.424,.65+.093*d,.227),Z,.009,'brass')
        for d in range(4):o.box('bruen',(s*.702,.565+d*.057,.193),(.255,.026,.014),.003)
    o.box('iron',(0,.943,.169),(1.89,.09,.121),.009)
    for j in range(11):
        y=1.035+j*.118
        o.box('tafel',(0,y,.178),(1.85,.049,.119),.006,rot('X',.382),.98)
        o.box('zink',(0,y-.021,.233),(1.831,.011,.009),.002,wear=.923)
    for j in range(-9,10):o.rod('iron',(j*.093,1.648,.128),Y,1.319,.008,10)
    for s in (-1,1):
        for j in range(2):
            x=s*(.267+j*.483)
            o.box('rippe',(x,1.634,.247),(.027,1.377,.028),.004)
            for h in (1.01,2.26):o.bolt((x,h,.261),Z,.011,'cold')
    o.finish('Frischluft26',(-2.2,0,0),True)
def hinge():
    o=Model()
    o.rod('iron',(0,0,0),Y,.234,.033,24,.004)
    for y in [-.09,.09]:o.rod('bronze',(0,y,0),Y,.034,.039,18,.002)
    o.rod('steel',(0,.121,0),Y,.012,.026,16,.004)
    o.box('schiefer',(0,0,.073),(.055,.185,.127),.005)
    o.finish('Torangel26',(-1,1,2),True)
meter();grille();hinge()
commit('Schaltwerke26')
