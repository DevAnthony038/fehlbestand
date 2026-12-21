"""Through-carriage goods lift, timber rubbing boards and crossed safety gates. All dimensions in metres."""
import sys
from pathlib import Path
sys.path.insert(0,str(Path(__file__).parent))
from kit23 import *

for k,h,c in [('tafelgruen','30433b',2),('staubgruen','636851',2),('kohle','262723',3),('glanz','91877b',3),
              ('gruss','70634e',3),('buchen','926344',1),('brett','85583c',1),('sitz','6d452e',1),('creme','c6b487',2)]:
    newmat(k,h,c)

def carriage():
    o=Model()
    # Channels bolted through the floor and top rim. The stiles carry the running shoes.
    o.box('iron',(0,-.089,0),(1.86,.079,2.38),.009)
    o.box('kohle',(0,-.043,0),(1.78,.036,2.352),.003)
    for i in range(13):
        x=(i-6)*.131
        o.box(['sitz','brett','buchen','brett'][i%4],(x,-.013,0),(.129,.026,2.19),.0025,wear=.275,grain=2)
        for z in (-.99,.99):
            for d in (-.033,.033):o.rod('gruss',(x+d,.0001,z),Y,.0018,.0055,10,.0004)
    for j in [-1,1]:
        o.box('cold',(0,-.0225,j*1.135),(1.81,.046,.102),.004,wear=.819)
        for i in range(3):o.box('steel',(0,.0007,j*(1.119+i*.016)),(1.686,.003,.006),.0008,wear=.86)
        for i in range(8):o.bolt(((i-3.5)*.216,.001,j*1.171),Y,.006)
        o.box('tafelgruen',(0,2.303,j*1.118),(1.817,.181,.094),.01)
        o.box('iron',(0,2.236,j*1.117),(1.77,.029,.116),.003)
        o.box('brass',(0,2.21,j*1.116),(1.644,.011,.04),.002,wear=.712)
        for s in [-1,1]:
            o.box('tafelgruen',(s*.826,1.144,j*1.097),(.093,2.301,.133),.005)
            o.box('cold',(s*.772,1.107,j*1.117),(.016,2.184,.057),.002)
            for h in [.135,.59,1.024,1.49,1.978,2.291]:
                o.bolt((s*.832,h,j*1.164),V(Z)*j,.011)
    o.box('kohle',(0,2.399,0),(1.845,.052,2.342),.005)
    for k in range(10):
        o.box('staubgruen',(0,2.361,(k-4.5)*.218),(1.74,.043,.216),.003,wear=.266)
    for s in (-1,1):
        for h in [.119,1.143,2.237]:
            o.box('tafelgruen',(s*.843,h,0),(.046,.18,2.142),.005,wear=.45)
            for d in (-1,1):o.box('cold',(s*.813,h+d*.09,0),(.022,.016,2.143),.002,wear=.55)
            for z in (-.896,-.63,-.31,0,.285,.586,.912):
                o.bolt((s*.819,h,z),V(X)*-s,.01)
        o.box('kohle',(s*.899,1.18,0),(.048,2.354,2.16),.006)
        for i in range(14):
            z=(i-6.5)*.15
            o.box(['buchen','brett','brett','sitz','buchen','sitz'][(i+s)%6],(s*.862,1.174,z),(.031,2.342,.148),.003,wear=.25,grain=1)
            for h in [.273,.963,1.306,2.078]:o.screw((s*.846,h,z),V(X)*-s,.005)
        # Three horizontal rubbing boards on the lower walls, a grab rail on the left.
        for h in [.364,.604,.84]:
            o.box('walnut',(s*.825,h,0),(.056,.136,2.09),.009,wear=.351,grain=2)
            for z in (-.925,-.41,.437,.902):o.bolt((s*.797,h,z),V(X)*-s,.008)
        for z in (-.959,.959):
            o.box('iron',(s*.81,1.18,z),(.046,2.348,.058),.005)
            for h in (.28,.95,1.755,2.092):o.bolt((s*.788,h,z),V(X)*-s,.009)
        # Inside edge of roof and toe kick.
        o.box('iron',(s*.848,2.294,0),(.118,.095,2.31),.004)
        o.box('kohle',(s*.813,.048,0),(.054,.096,2.167),.003)
    o.rod('brass',(-.736,1.134,0),Z,1.613,.022,24,.004,.85)
    for d in [-.773,0,.773]:
        o.rod('bronze',(-.778,1.134,d),X,.102,.016)
        o.rod('bronze',(-.811,1.134,d),X,.023,.047)
        o.ring('bronze',(-.736,1.134,d),Z,.028,.019,.028)
    o.box('iron',(-.838,1.639,.164),(.023,.447,.64),.009)
    o.box('creme',(-.825,1.639,.164),(.01,.408,.596),.004,wear=.316)
    for h in [1.459,1.817]:
        for z in [-.111,.44]:o.screw((-.819,h,z),X,.009)
    for z in [-.696,.696]:
        # Two overhead suspension rods and central dome light conduit.
        o.box('tafelgruen',(0,2.32,z),(1.68,.041,.087),.006,wear=.4)
        for x in [-.677,-.319,.319,.677]:o.bolt((x,2.3,z),V(Y)*-1,.013)
    o.rod('iron',(.409,2.32,0),X,.842,.014)
    o.finish('Fahrkorb25',(0,0,0),True)
def control():
    o=Model()
    # Console faces the centre of the cage along -X.
    o.box('iron',(.018,0,0),(.064,.532,.298),.022,wear=.572,seg=4)
    o.box('tafelgruen',(-.036,0,0),(.064,.498,.264),.022,wear=.425,seg=4)
    o.box('kohle',(-.073,0,0),(.013,.455,.233),.007,wear=.321)
    for h in [.208,-.208]:
        for z in [-.092,.092]:o.screw((-.084,h,z),(-1,0,0),.007)
    o.box('bronze',(-.089,.143,0),(.021,.079,.206),.006)
    o.box('milk',(-.101,.143,0),(.007,.062,.188),.003)
    for h in (-.013,-.156):
        rad=.082 if h>-.08 else .043
        o.rod('bronze',(-.092,h,0),X,.026,rad,32,.004)
        o.ring('brass',(-.112,h,0),X,.031,rad*.685,rad*.91,40,.002)
        o.rod('gap',(-.112,h,0),X,.025,rad*.699,32,.002)
    o.rod('red',(-.127,-.156,0),X,.013,.028,24,.003)
    for s in (-1,1):
        o.rod('iron',(.026,s*.561,0),Y,.615,.019)
        for h in (.279,.46,.725):
            o.ring('cold',(.026,s*h,0),Y,.029,.018,.026)
            o.box('iron',(.041,s*h,0),(.015,.04,.113),.003)
    o.finish('Fahrschalter25',(.795,1.463,-.08),True)
    o=Model()
    o.rod('graphite',(0,0,0),X,.048,.053,36,.005)
    o.rod('ceramic',(-.024,0,0),X,.021,.051,40,.008,.176)
    o.ring('bronze',(-.033,0,0),X,.004,.037,.041,40,.0006)
    o.finish('Fahrtaste25',(.666,1.45,-.08))

def grille():
    # The rivets at the crossing are on the flanks, never floating in the centre of the passage.
    o=Model()
    o.box('iron',(0,1.091,0),(.026,2.184,.028),.0025,wear=.62)
    for h in (.034,2.15):o.rod('cold',(0,h,0),Z,.043,.018,12)
    for h in (.22,.791,1.357,1.929):
        o.rod('brass',(0,h,0),Z,.071,.009,12)
    o.finish('Scherengitter25',(-1.72,0,0))
    o=Model()
    o.box('staubgruen',(0,1.11,0),(.063,2.213,.068),.004,wear=.5)
    o.box('kohle',(0,1.031,0),(.072,.337,.075),.003,wear=.817)
    for h in (.918,1.146):
        o.rod('bronze',(0,h,0),Z,.169,.013,16)
        o.ring('brass',(0,h,.046),Z,.018,.012,.02)
        o.ring('brass',(0,h,-.046),Z,.018,.012,.02)
    for z in (-.084,.084):o.rod('brass',(0,1.032,z),Y,.239,.014,18,.003)
    o.finish('Griffkante25',(-1.52,0,0))
    o=Model()
    for i in range(8):
        x=(i-3.5)*.178
        for j in range(3):
            y=.505+j*.5695
            for s in (-1,1):
                o.beam('cold' if s>0 else 'gruss',(x-s*.092,y-.289,s*.019),(x+s*.092,y+.289,s*.019),.016,.01,.002,wear=.56)
            o.rod('bronze',(x,y,0),Z,.061,.013,12)
    o.finish('Scherenband25',(-2.745,0,0))
def reveal():
    o=Model()
    for s in [-1,1]:
        x=s*.935
        o.box('tafelgruen',(x,1.24,0),(.188,2.48,.204),.012,wear=.467)
        o.box('iron',(s*.845,1.222,.106),(.039,2.443,.055),.005)
        o.box('iron',(s*1.03,1.22,.096),(.041,2.438,.06),.005)
        for h in (.182,.663,1.121,1.614,2.116,2.38):
            o.bolt((x,h,.105),Z,.017)
        o.box('cold',(x,.141,.085),(.218,.279,.092),.006)
    o.box('tafelgruen',(0,2.46,0),(2.123,.207,.216),.009,wear=.59)
    for k in range(13):o.bolt(((k-6)*.158,2.454,.108),Z,.011)
    o.box('iron',(0,2.572,.03),(2.209,.048,.253),.007)
    o.box('cold',(0,-.013,.064),(1.739,.025,.146),.004)
    for j in range(5):o.box('steel',(0,.001,.012+j*.024),(1.665,.003,.006),.0009)
    for h in [.455,.987,1.57,2.017]:
        for s in (-1,1):
            o.box('bronze',(s*.861,h,.067),(.076,.056,.073),.006,wear=.631)
    o.finish('Schachtfassung25',(0,0,3.8))
carriage();control();grille();reveal()
commit("Lastenaufzug25")
