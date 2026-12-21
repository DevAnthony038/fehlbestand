"""Original pressed and turned hardware. Model axes are Unity metres. Front faces -X."""
import sys
from pathlib import Path
sys.path.insert(0,str(Path(__file__).parent))
from kit23 import *
for k,h,c in [('lack','3e5048',2),('staub','697567',2),('sand','d0c49d',2),('bruniert','383c38',3),
              ('altmessing','856639',4),('wachsgelb','ceaa64',4),('griff','35261e',7),('weiss','eee1b9',8),
              ('abgesetzt','2c3936',2),('dunkelgruen','30473d',2),('braunrot','943f28',2)]:newmat(k,h,c)

def selector():
    o=Model()
    o.rod('bruniert',(0,0,0),X,.025,.113,44,.003,wear=.541)
    o.ring('bronze',(-.015,0,0),X,.012,.082,.107,44,.0025)
    o.rod('black',(-.021,0,0),X,.014,.081,44,.0021)
    for k in range(4):
        a=k*pi/2
        o.rod('weiss',(-.023,.095*cos(a),.095*sin(a)),X,.006,.0074,14,.001)
        a+=pi/4
        o.screw((-.022,.094*cos(a),.094*sin(a)),NX,.008,'brass')
    for k in range(16):
        if k%4==0:continue
        a=k*pi/8
        o.box('wachsgelb',(-.0215,.093*cos(a),.093*sin(a)),(.002,.011,.002),.0004,rot('X',a),.16)
    o.finish('Stellfassung25',(0,1.39,0))
    o=Model()
    o.rod('bronze',(-.035,0,0),X,.025,.073,42,.003)
    o.rod('griff',(-.047,0,0),X,.025,.067,42,.003)
    for i in range(32):
        a=2*pi*i/32
        o.rod('altmessing',(-.04,.0718*cos(a),.0718*sin(a)),X,.016,.0024,7)
    o.box('brass',(-.069,.012,0),(.026,.114,.037),.007,wear=.56,seg=4)
    o.box('weiss',(-.083,.037,0),(.004,.074,.016),.0014,wear=.09)
    o.rod('brass',(-.077,.071,0),X,.012,.017,24,.002)
    o.rod('weiss',(-.084,.071,0),X,.006,.014,24,.001)
    o.screw((-.082,-.029,0),NX,.009,'cold')
    o.finish('Steller25',(0,1.39,0))
    o=Model()
    o.box('bruniert',(0,0,0),(.034,.191,.188),.012,wear=.704,seg=4)
    o.box('bronze',(-.019,0,0),(.016,.163,.16),.006)
    for y in [-.058,.058]:
        for z in [-.054,.054]:o.screw((-.029,y,z),NX,.009,'cold')
    for z in [-.047,.047]:
        o.box('brass',(-.039,0,z),(.068,.063,.029),.008)
        o.rod('gold',(-.065,0,z),Z,.031,.034,22,.002)
    o.rod('black',(-.065,0,0),Z,.151,.018,22,.002)
    o.finish('Hebellager25',(0,1.13,0))
    o=Model()
    o.rod('bronze',(0,0,0),Z,.066,.032,20,.003)
    o.box('brass',(0,-.078,0),(.032,.122,.048),.006,wear=.761)
    o.box('bronze',(-.0165,-.076,0),(.004,.064,.021),.001,wear=.341)
    o.rod('brass',(0,-.151,0),Z,.259,.017,24,.002)
    for s in (-1,1):
        o.rod('griff',(0,-.151,s*.076),Z,.093,.027,24,.004,.387)
        for d in (.032,.12):o.ring('brass',(0,-.151,s*d),Z,.012,.015,.029,24,.002)
        o.rod('gold',(0,-.151,s*.133),Z,.008,.021,20,.002)
        o.screw((0,-.151,s*.138),V(Z)*s,.007)
    o.finish('Pruefhebel25',(-.065,1.13,0),True)
    o=Model()
    for s in [-1,1]:
        z=.853*s
        o.box('lack',(.007,1.155,z),(.774,2.284,.036),.005,wear=.342)
        o.box('abgesetzt',(.356,1.15,z+.016*s),(.066,2.283,.009),.003,wear=.331)
        for y in (.075,.55,1.54,2.203):
            o.screw((.353,y,z+.022*s),V(Z)*s,.009,'bruniert')
        o.box('bruniert',(.375,1.157,z-.023*s),(.04,2.285,.012),.002,wear=.345)
    o.box('lack',(.34,1.156,0),(.11,2.278,1.701),.005,wear=.29)
    o.box('lack',(.032,2.275,0),(.726,.059,1.741),.006,wear=.553)
    o.box('bruniert',(.018,.053,0),(.751,.103,1.731),.006,wear=.34)
    for i in range(3):
        z=.57*(i-1)
        o.box('bruniert',(-.329,2.169,z),(.037,.046,.541),.004,wear=.386)
        for d in (-1,1):
            o.screw((-.348,2.169,z+d*.236),NX,.009,'bronze')
    o.finish('Spindwangen25',(1.72,0,0))
def bolts():
    o=Model()
    o.box('bruniert',(0,0,0),(.034,.444,.256),.015,wear=.54,seg=3)
    o.box('altmessing',(-.019,0,0),(.012,.417,.232),.005,wear=.823)
    o.box('abgesetzt',(-.029,0,0),(.012,.366,.188),.005,wear=.458)
    for y in [-.173,.173]:
        for z in [-.085,.085]:o.screw((-.037,y,z),NX,.011,'brass')
    o.rod('bronze',(-.04,0,0),X,.031,.084,29,.003)
    o.ring('brass',(-.063,0,0),X,.019,.053,.071,32,.003)
    o.rod('black',(-.059,0,0),X,.018,.052,26)
    for i in range(2):
        a=i*pi/2;o.box('weiss',(-.037,.123*cos(a),.1*sin(a)),(.006,.036,.009),.001,rot('X',a),.177)
    o.finish('Riegellager25',(0,1.24,2.153),True)
    o=Model()
    o.rod('brass',(.012,0,0),X,.058,.044,28,.002)
    o.box('altmessing',(-.018,0,0),(.033,.331,.056),.007,wear=.74,seg=3)
    o.box('brass',(-.035,0,0),(.018,.318,.041),.006,wear=.588,seg=3)
    o.rod('bronze',(-.045,0,0),X,.016,.036,20,.002)
    o.bolt((-.056,0,0),NX,.014,'steel')
    for s in [-1,1]:
        o.rod('wachsgelb',(-.022,s*.146,0),Y,.034,.033,22,.004,.818)
        for d in (.119,.104,.091):o.rod('bronze',(-.023,s*d,0),Y,.005,.03,18,.001)
    o.finish('Messingriegel25',(-.098,1.24,2.153),True)
    o=Model()
    o.box('bruniert',(0,0,0),(.039,.362,.109),.007,wear=.63)
    for s in [-1,1]:
        o.box('altmessing',(-.048,.116*s,0),(.111,.083,.101),.011,wear=.636,seg=3)
        o.box('brass',(-.051,.109*s,0),(.108,.029,.114),.004,wear=.73)
        o.bolt((-.102,.122*s,0),NX,.014)
    o.box('brass',(-.082,0,0),(.034,.197,.09),.008,wear=.74)
    o.box('bruniert',(-.1,0,0),(.004,.107,.041),.001,wear=.479)
    o.finish('Halterung25',(0,1.24,1.798),True)
    o=Model()
    for s in [-1,1]:
        o.rod('bronze',(-.02,.133*s,0),X,.035,.038,24,.003)
        o.tube('brass',(-.018,.133*s,0),(-.079,.133*s,0),.018,20,.002,.593)
    o.rod('brass',(-.078,0,0),Y,.3,.018,24,.003)
    o.rod('griff',(-.078,0,0),Y,.205,.023,24,.004,.437)
    o.finish('Feldgriff25',(0,1.218,1.479))
selector();bolts()
commit('Schrankbeschlag25')
