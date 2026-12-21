"""Distribution room. Enamel switchgear, ceramic screw fuses, armoured pipe drops, isolation screens."""
import sys
from pathlib import Path
sys.path.insert(0,str(Path(__file__).parent))
from kit23 import *
for k,h,c in [('tafel','506257',2),('staub','818675',2),('rippe','35423d',2),('lichtgrau','9e9983',2),('schiefer','3d4d4d',2),
              ('oxid','874130',2),('ton','e2d9bf',8),('blech','626861',3),('braun','5e4433',7),('mantel','202524',7),
              ('bruen','463c2b',3),('zink','8a8879',3),('samt','2e322a',7),('ader','714333',7),('kerbe','99927d',3)]: newmat(k,h,c)

def board():
    o=Model()
    o.box('iron',(0,1.108,.367),(.838,2.214,.734),.011,wear=.372)
    o.box('gap',(0,1.138,.745),(.819,2.067,.044),.006)
    for s in (-1,1):
        o.box('rippe',(s*.396,1.115,.75),(.05,2.189,.109),.006,wear=.57)
        for h in (.141,.648,1.154,1.76,2.064):o.bolt((s*.397,h,.805),Z,.009)
        for h in (.3,1.21,1.967):
            o.box('bruen',(s*.369,h,.816),(.042,.134,.017),.004,wear=.617)
            o.rod('bronze',(s*.377,h,.823),Y,.117,.011,14,.002)
    o.box('black',(0,.058,.413),(.846,.116,.826),.006)
    o.box('staub',(0,1.465,.777),(.729,1.337,.057),.008,wear=.354)
    o.box('tafel',(0,.44,.777),(.731,.656,.057),.007,wear=.397)
    o.box('rippe',(0,2.202,.418),(.849,.067,.832),.007)
    o.box('cold',(0,2.238,.421),(.85,.018,.846),.003,wear=.622)
    o.box('rippe',(0,.782,.786),(.77,.03,.067),.003)
    for j in range(7):
        y=.218+j*.049
        for s in [-1,1]:
            o.box('gap',(s*.153,y,.806),(.271,.026,.003),.001,wear=.097)
            o.box('tafel',(s*.153,y+.01,.819),(.278,.031,.023),.006,rot('X',-.392),.419)
    o.box('bruen',(0,.657,.815),(.211,.094,.021),.004)
    o.box('cream',(0,.657,.827),(.181,.059,.006),.002)
    o.rod('brass',(-.298,.667,.821),Z,.031,.027,24,.003)
    o.box('gap',(-.298,.667,.838),(.004,.027,.003),.001)
    o.box('rippe',(0,2.032,.815),(.616,.145,.024),.005)
    for s in [-1,1]:o.screw((s*.281,2.032,.827),Z,.008,'brass')
    for s in (-1,1):
        # Porcelain fuse carriers and pinhole status indicators on a common slate slab.
        o.box('graphite',(s*.247,1.137,.836),(.168,.532,.068),.012,wear=.259)
        for j in range(3):
            y=.967+j*.164
            for z,r,h in [(.889,.063,.071),(.936,.051,.035),(.964,.055,.029)]:
                o.rod('ton',(s*.247,y,z),Z,h,r,22,.005,.228)
            o.ring('bronze',(s*.247,y,.955),Z,.02,.046,.056,24,.002)
            o.rod('cold',(s*.247,y,.978),Z,.016,.027,18,.003)
            o.rod('red' if j==2 else 'black',(s*.247,y,.987),Z,.005,.013,16,.0008)
    # Isolating knife handle and riveted bakelite base.
    o.box('bruen',(0,1.151,.816),(.301,.586,.033),.009)
    o.box('black',(0,1.151,.851),(.281,.549,.059),.017,wear=.13,seg=3)
    for s in (-1,1):
        for d in (-1,1):o.bolt((s*.112,1.151+d*.241,.881),Z,.009,'steel')
        o.rod('bronze',(s*.085,1.17,.908),Z,.062,.032)
        o.beam('brass',(s*.085,1.17,.911),(s*.085,1.016,1.04),.026,.028,.004)
    o.rod('brass',(0,1.016,1.04),X,.227,.018)
    o.rod('oxid',(0,1.016,1.04),X,.179,.032,20,.005,.515)
    for d in (-1,1):
        o.rod('bronze',(0,1.168+.186*d,.886),Z,.016,.028,20)
        o.rod('red' if d<0 else 'milk',(0,1.168+.186*d,.896),Z,.009,.019,20)
    # Rigid conduits terminate against ceiling bushings, never in midair.
    for d in [-1,1]:
        x=.211*d
        o.rod('blech',(x,2.621,.353),Y,.754,.045,20,.006)
        for y in [2.28,2.91]:o.rod('rippe',(x,y,.353),Y,.071,.061,18,.003)
        for y in [2.258,2.978]:o.rod('iron',(x,y,.353),Y,.034,.094,22,.003)
        o.rod('bronze',(x,2.468,.353),Y,.035,.051,14,.002)
    o.finish('Kraftfeld25',(0,0,0),True)
def meter():
    o=Model()
    o.box('graphite',(0,0,.033),(.288,.268,.067),.021,seg=3,wear=.43)
    o.rod('black',(0,0,.071),Z,.052,.129,40,.009,.495)
    o.ring('bronze',(0,0,.098),Z,.018,.11,.123,44,.002,.657)
    o.rod('creamPaper',(0,0,.096),Z,.013,.11,42,.003,.195)
    for i in range(-10,11):
        a=i*.098
        x,y=.119*sin(a),.119*cos(a)-.04
        o.box('ink' if i<9 else 'stamp',(x,y,.104),(.0027,.019 if i%5==0 else .009,.001),.0002,rot('Z',-a),.082)
    o.rod('bronze',(0,-.04,.111),Z,.015,.013,16,.002)
    for s in [-1,1]:
        for d in [-1,1]:o.screw((s*.119,d*.111,.068),Z,.006,'brass')
    o.finish('Messwerk25',(-.171,1.694,.805))
    o=Model()
    o.box('red',(0,.064,0),(.0045,.151,.002),.0006,wear=.14)
    o.rod('black',(0,0,.002),Z,.009,.009,14,.001)
    o.finish('Messzeiger25',(-.171,1.654,.918))

def screen():
    # Keep every part within the measured stroke envelope. All pieces move with the door, including the vents.
    o=Model()
    o.box('iron',(.018,0,0),(.116,2.426,1.623),.013,wear=.484)
    o.box('schiefer',(-.045,0,0),(.056,2.397,1.574),.012,wear=.468)
    for s in (-1,1):
        z=.754*s
        o.box('rippe',(-.061,0,z),(.078,2.428,.115),.007,wear=.658)
        o.box('blech',(-.101,0,z-s*.044),(.014,2.349,.022),.003,wear=.813)
        o.box('rippe',(-.061,1.154*s,0),(.084,.103,1.471),.006,wear=.552)
        for h in [-1.137,-.689,-.227,.244,.735,1.136]:
            o.bolt((-.101,h,z),NX,.013,'zink')
        for z in (-.556,-.18,.18,.556):
            o.bolt((-.104,1.151*s,z),NX,.011,'blech')
        o.box('bruen',(-.081,.029,s*.667),(.027,1.224,.013),.003,wear=.645)
        o.box('staub',(-.082,.616*s,0),(.025,.037,1.315),.004,wear=.48)
        y=s*.856
        o.box('mantel',(-.076,y,0),(.019,.37,1.198),.005,wear=.178)
        for j in range(7):
            o.box('tafel',(-.093,y+.047*(j-3),0),(.042,.039,1.166),.004,rot('Z',.43),.561)
        for d in (-1,1):
            o.box('blech',(-.104,y,d*.583),(.049,.376,.035),.003,wear=.751)
            for h in (-.153,.153):o.screw((-.13,y+h,d*.584),NX,.007,'brass')
    # Layered enamel number board and separate corner fasteners.
    o.box('iron',(-.091,.39,0),(.039,.248,.618),.014,wear=.682,seg=3)
    o.box('cream',(-.111,.39,0),(.008,.225,.597),.003,wear=.25)
    o.box('enamel',(-.117,.39,0),(.009,.211,.58),.003,wear=.265)
    for y in (.319,.461):
        for z in (-.26,.26):o.screw((-.124,y,z),NX,.007,'brass')
    # Offset pressings. A dull patch around the grip and crossbars inside.
    o.box('tafel',(-.079,-.139,0),(.018,.808,1.248),.005,wear=.311)
    for y in (-.475,.19):
        o.box('rippe',(-.096,y,0),(.021,.017,1.183),.003,wear=.626)
    for y in (-.815,0,.8):
        o.box('rippe',(.084,y,0),(.044,.094,1.564),.005,wear=.613)
        for z in (-.73,-.24,.24,.73):o.bolt((.108,y,z),X,.009,'zink')
    o.finish('Verteilerfront25',(1.924,1.25,0),True)
def spares():
    # Shelved fuses and varnished coil box, facing +Z. Viewing direction reverses in Unity.
    o=Model()
    o.box('dark',(0,0,.035),(1.142,1.057,.069),.008)
    for s in (-1,1):
        o.box('walnut',(.546*s,0,.173),(.05,1.043,.316),.004)
        o.box('oak',(.555*s,0,.336),(.047,1.091,.027),.004)
        o.box('oak',(0,.516*s,.169),(1.206,.054,.368),.005)
        for j in range(4):o.screw((s*.555,(j-1.5)*.298,.35),Z,.007,'bronze')
        o.beam('cold',(.484*s,-.746,.024),(.484*s,-.54,.268),.032,.024,.002)
        o.box('iron',(.484*s,-.636,.014),(.056,.249,.031),.005)
    for y in (-.187,.151):
        o.box('pine',(0,y,.181),(1.04,.031,.298),.004)
        o.box('oak',(0,y+.016,.329),(1.042,.059,.02),.003)
    for k in range(7):
        x=(k-3)*.131
        o.rod('graphite',(x,.18,.165),Y,.033,.047)
        for i in range(4):
            y=.214+i*.048
            o.rod('ton',(x,y,.165),Y,.048,.036,17,.005)
            o.rod('ton',(x,y+.016,.165),Y,.024,.056,21,.005)
        o.rod('copper',(x,.413,.165),Y,.078,.014,14)
    for i in range(5):
        x=.404-i*.205
        o.box(['kraft','creamPaper','kraft','paper','kraft'][i],(x,-.058,.164),(.187,.218,.204),.004)
        o.box('tape',(x,-.059,.164),(.038,.221,.209),.002)
        o.box('paper',(x,-.036,.272),(.128,.071,.003),.001)
        for h in [-.025,-.044]:o.box('ink',(x,h,.274),(.084,.003,.001),.0002)
    for i in range(4):
        x=-.397+i*.238
        o.rod('walnut',(x,-.391,.166),Y,.181,.094,22,.002)
        for y in (-.308,-.478):
            o.rod('pine',(x,y,.166),Y,.016,.105,21,.002)
        for j in range(13):
            o.rod(['copper','oxid','copper','iron'][i],(x,-.462+.012*j,.166),Y,.012,.097,22,.002,wear=.18)
    o.finish('Sicherungsfach25',(0,1.62,3.55),True)
def hook():
    o=Model()
    o.box('oak',(0,0,.026),(.775,.128,.052),.005)
    for s in (-1,1):
        o.bolt((s*.332,0,.053),Z,.015)
        o.rod('cold',(s*.146,0,.172),Z,.251,.017,20,.003)
        o.rod('brass',(s*.146,0,.298),Z,.014,.032,20,.002)
    for j in range(7):
        r=.263+.0043*j
        path=[(r*cos(t),-.335+(.33+.0046*j)*sin(t),.082+.027*j+.006*sin(2*t+j)) for t in (tau*k/43 for k in range(43))]
        o.curve('mantel' if j<6 else 'samt',path,.0124,9,True,.18)
    for s in (-1,1):
        o.curve('mantel',[(.268*s,-.472,.232),(.246*s,-.625,.241),(.278*s,-.825-.151*s,.218),(.264*s,-.97-.151*s,.185)],.0123,10)
        o.rod('braun',(.264*s,-.986-.151*s,.185),Y,.098,.024,16,.003)
        o.rod('brass',(.264*s,-1.048-.151*s,.185),Y,.055,.009,14,.002)
    o.finish('Messleitung25',(1.069,1.762,3.55))
def carpet():
    o=Model()
    o.box('mantel',(0,.006,0),(3.38,.012,1.29),.005,wear=.06)
    for j in range(43):
        z=(j-21)*.0282
        o.box('samt',(0,.014,z),(3.309,.008,.017),.003,wear=.07)
    for x in (-1.665,0,1.665):o.box('mantel',(x,.014,0),(.027,.009,1.273),.003,wear=.06)
    o.finish('Gummimatte25',(0,0,1.823))
board();meter();screen();spares();hook();carpet()
commit("Stromverteilung25")
