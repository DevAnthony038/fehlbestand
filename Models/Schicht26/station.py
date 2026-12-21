"""Station U1, nurse's dispatch bay and portable equipment. All dimensions in metres.
Faces the corridor along +Z. Blender positions coincide with Unity at (19,-3,6)."""
import sys
from pathlib import Path
src=Path(__file__).resolve().parent
sys.path.insert(0,str(src))
from kit23 import *
for k,h,c in [('cast','384943',2),('hammer','4e6059',2),('duck','a09073',6),('ox','914331',2),
              ('ivory','e5d7af',8),('rubber2','282624',7),('twine','d4c393',6),('teal','304541',8),
              ('blackwood','493325',1),('zinc','787b76',3),('leinen','ded8b9',6),('smoke','635541',9),
              ('brown','674331',9),('stove','254039',2),('sail','b6a487',6),('blueink','314254',5),
              ('fieldgrey','68705e',6),('umberglass','603722',8),('bone','cabe9f',8)]:newmat(k,h,c)

def plate(o,x,y,z,w,h,bg='teal',rim='bronze',r=.006):
    o.box(rim,(x,y,z),(w,h,.014),r)
    o.box(bg,(x,y,z+.008),(w-.014,h-.014,.005),.002)
    for s in (-1,1):
        o.screw((x+s*(w/2-.022),y,z+.011),Z,.005,'brass')
def station():
    o=Model()
    # Battens, board-and-bead backing, knots at the fasteners and dark bronze edge moulding.
    for i in range(-7,8):
        x=i*.176
        o.box(('dark','walnut','blackwood','walnut','dark')[i%5],(x,1.646,.042),(.175,1.365,.068),.005,grain=1)
        o.box('dark',(x+.079,1.646,.077),(.005,1.351,.004),.001)
        for h in (1.019,2.266):o.screw((x+.013,h,.077),Z,.006,'black')
    for s in (-1,1):
        o.box('walnut',(s*1.325,1.647,.069),(.068,1.397,.094),.005)
        o.box('brass',(s*1.295,1.661,.114),(.009,1.33,.012),.003,wear=.45)
    o.box('walnut',(0,2.332,.079),(2.766,.081,.138),.009)
    o.box('dark',(0,2.385,.114),(2.822,.026,.188),.004)
    o.box('brass',(0,2.298,.146),(2.681,.013,.012),.002)
    plate(o,0,2.18,.096,1.848,.172,'teal','black')
    # Cast iron angle brackets, working shelf, brass-edged blotter and narrow pigeonholes.
    for x in (-1.229,-.414,.414,1.229):
        o.box('iron',(x,.702,.049),(.061,.529,.098),.005)
        o.box('iron',(x,.926,.252),(.077,.058,.504),.005)
        o.beam('cast',(x,.468,.096),(x,.914,.477),.039,.042,.005)
        o.rod('bronze',(x,.763,.182),X,.023,.068,20,.003)
        o.hoop('hammer',(x,.763,.182),X,.087,.013,24)
        for h in (.543,.831):o.bolt((x,h,.1),Z,.012)
    for i in range(3):o.box(('oak','walnut','oak')[i],(0,.986,.097+i*.185),(2.78,.061,.184),.004)
    o.box('walnut',(0,.972,.556),(2.814,.083,.061),.006)
    o.box('bronze',(0,1.002,.587),(2.785,.009,.007),.002)
    o.box('archive',(-.414,1.021,.339),(1.54,.009,.385),.004)
    for s in (-1,1):
        o.box('tan',(-.414,1.026,.339+.171*s),(1.5,.001,.003),.0004)
        o.box('tan',(-.414+.748*s,1.026,.339),(.003,.001,.343),.0004)
    for i in range(4):o.box('walnut',(.488+i*.254,1.115,.209),(.019,.198,.257),.004)
    for i in range(3):
        x=.615+i*.254
        o.box('oak',(x,1.053,.327),(.237,.067,.017),.002)
        plate(o,x,1.052,.343,.149,.049,'ivory','bronze')
        if i!=1:
            for j in range(5+i):
                o.box(('kraft','paper','creamPaper')[j%3],(x+.003*sin(j),1.025+j*.008,.218+.004*cos(j)),(.219,.007,.178),.001,rot('Y',j*.003-.018))
    # A wired enamel light over the records. The flared reflector has a rolled rim.
    o.rod('cast',(0,2.698,.049),Z,.092,.084,24,.005)
    for i in (-1,1):o.bolt((.063*i,2.698,.099),Z,.009)
    o.curve('iron',[(0,2.697,.08),(0,2.697,.31),(0,2.682,.344),(0,2.643,.367),(0,2.571,.367)],.021,14)
    o.turn('stove',(0,2.534,.367),Y,[(-.095,.256),(-.082,.257),(-.076,.248),(-.042,.149),(-.016,.103),(.047,.079),(.07,.043)],44)
    o.ring('ivory',(0,2.438,.367),Y,.009,.073,.25,42,.001)
    o.hoop('bronze',(0,2.44,.367),Y,.252,.007,42)
    o.turn('lamp',(0,2.437,.367),Y,[(-.082,.013),(-.075,.034),(-.055,.052),(-.034,.058),(.009,.051)],24)
    o.rod('black',(0,2.883,.036),Y,.233,.015,12)
    o.rod('iron',(0,2.986,.036),Y,.029,.058,20)
    o.finish('Schreibplatz26',(0,0,0),True)
def indicator():
    # Mechanical selection drum, indexed independently from the four reversible tags.
    o=Model()
    o.box('iron',(0,0,.079),(.694,.916,.158),.026,seg=4)
    o.box('rubber2',(0,0,.168),(.683,.896,.031),.014)
    o.box('hammer',(0,0,.191),(.667,.886,.043),.02,seg=3)
    o.box('cast',(0,0,.216),(.614,.819,.034),.014)
    for s in (-1,1):
        for j in range(4):o.bolt((s*.316,-.386+.257*j,.212),Z,.012,'zinc')
        for d in (-1,1):o.screw((s*.274,d*.378,.234),Z,.01)
    cy=.177
    o.rod('black',(0,cy,.239),Z,.03,.18,50,.005)
    o.ring('brass',(0,cy,.266),Z,.036,.149,.168,48,.003)
    o.ring('bronze',(0,cy,.269),Z,.024,.141,.15,48)
    o.rod('ivory',(0,cy,.257),Z,.008,.143,48)
    for j in range(21):
        a=(j-10)*pi/24
        l=.023 if not j%5 else .012
        o.box('ox' if j==15 else 'ink',(.125*sin(a),cy+.125*cos(a),.262),(.003 if j%5 else .005,l,.001),.0003,rot('Z',-a))
    o.rod('bronze',(0,cy,.28),Z,.035,.017,16,.003)
    o.rod('steel',(0,cy,.301),Z,.012,.008,12)
    o.box('graphite',(0,-.165,.238),(.259,.315,.043),.015)
    o.box('gap',(0,-.173,.261),(.062,.269,.006),.002)
    for s in (-1,1):
        o.box('brass',(s*.039,-.173,.268),(.012,.281,.014),.003)
        for d in (-1,1):o.bolt((.097*s,-.165+d*.123,.259),Z,.009)
    for s in (-1,1):
        for j in range(6):o.box('black',(s*.21,-.217+j*.033,.235),(.095,.012,.007),.003)
    plate(o,0,-.365,.247,.322,.059,'ivory')
    o.finish('Lastwerk26',(0,1.572,.083),True)
    o=Model()
    o.beam('ox',(0,-.032,0),(0,.124,0),.006,.007,.0012)
    o.rod('iron',(0,-.022,0),Z,.007,.014,18,.002)
    o.finish('Lastzeiger26',(0,1.749,.354))
    o=Model()
    o.rod('steel',(0,0,.059),Z,.124,.021,20,.003)
    o.rod('bronze',(0,0,.113),Z,.044,.032,20,.004)
    o.rod('brass',(0,0,.132),X,.251,.017,20,.003)
    o.rod('ox',(0,0,.132),X,.198,.029,22,.006)
    for s in (-1,1):
        o.rod('bronze',(.103*s,0,.132),X,.014,.032,20,.003)
        o.rod('black',(.122*s,0,.132),X,.015,.025,20,.003)
    o.finish('Abzughebel26',(0,1.494,.344),True,True)
def tags():
    o=Model()
    o.box('iron',(0,0,.048),(.862,.788,.096),.015)
    o.box('cast',(0,0,.102),(.845,.749,.037),.013)
    o.box('hammer',(0,-.013,.129),(.781,.682,.026),.009)
    o.box('blackwood',(0,-.041,.149),(.722,.416,.02),.007)
    plate(o,0,.259,.15,.624,.1,'ivory','black')
    for s in (-1,1):
        for d in (-1,1):
            o.bolt((s*.399,d*.329,.124),Z,.012,'bronze')
            o.screw((s*.367,d*.292,.147),Z,.009)
        o.box('bronze',(0,-.04+s*.21,.206),(.741,.031,.13),.004)
        for i in range(4):
            x=.255-.17*i
            o.rod('brass',(x,-.04+s*.195,.244),Y,.034,.026,20,.003)
            o.rod('iron',(x,-.04+s*.167,.244),Y,.031,.01,12)
            o.screw((x,-.04+s*.21,.273),Z,.007,'cold')
    plate(o,0,-.297,.143,.551,.068,'teal','zinc')
    o.finish('Markenrahmen26',(.995,1.56,.084),True)
    # A positive 14 mm free gap between adjacent trunnions, even in counter-rotation.
    o=Model()
    o.box('bronze',(0,0,0),(.143,.311,.031),.012,seg=4)
    for s in (-1,1):
        face='ivory' if s==1 else 'ox'
        o.box(face,(0,.004,.016*s),(.124,.275,.006),.0025)
        for end in (-1,1):
            o.screw((0,.109*end,.02*s),Z if s>0 else NZ,.006,'brass')
        o.box('teal' if s>0 else 'milk',(0,-.061,.0194*s),(.079,.005,.001),.0004)
        o.rod('brass',(0,-.143,.019*s),X,.128,.01,16,.0015)
        for k in range(-4,5):o.ring('bronze',(k*.012,-.143,.019*s),X,.004,.009,.011,12,.0006)
    o.finish('Transportmarke26',(1.25,1.52,.328),True)
def record():
    o=Model()
    o.box('dark',(0,0,.019),(.673,.807,.038),.017,seg=3)
    o.box('oak',(0,0,.038),(.634,.761,.009),.004)
    for s in (-1,1):
        for d in (-1,1):o.screw((.304*s,.364*d,.047),Z,.008)
    for i in range(5):o.box(('kraft','paper')[i%2],(.005*sin(i),-.012,.048+.001*i),(.541,.683,.0009),0,rot('Z',.012*i-.029))
    def form(u,v):
        x=.534*(u-.5);y=.657*(v-.5)-.015
        z=.055+.0015*sin(u*8+v*12)+.016*(1-v)**6*(.45+.32*cos(u*9))
        return x,y,z
    patch(o,'creamPaper',form,16,15,.534,.657,.0007)
    for i in range(5):
        h=.056-.052*i
        o.box('kraft',(0,h,.0575),(.449,.0014,.0005),0)
    for x in (-.035,.151):o.box('kraft',(x,-.048,.0578),(.001,.21,.0004),0)
    o.box('stamp',(0,.159,.0576),(.45,.003,.0004),0)
    for i in (-1,1):
        o.box('stamp',(-.13,-.25+i*.023,.058),(.158,.002,.0005),0)
        o.box('stamp',(-.13+.078*i,-.25,.058),(.002,.047,.0005),0)
    o.box('zinc',(0,.342,.053),(.218,.088,.023),.008)
    for s in (-1,1):
        o.screw((s*.085,.353,.068),Z,.009)
        o.rod('iron',(s*.054,.308,.073),X,.029,.019,14)
    o.box('iron',(0,.294,.077),(.155,.052,.014),.006,rot('X',.56))
    o.rod('bronze',(0,.275,.067),X,.178,.009,14)
    o.finish('Krankenblatt26',(-.858,1.571,.084),True)
def cot():
    # A canvas litter. Wooden runners, hinged feet, metal ferrules and stitched reinforcements.
    # Local +Z runs head to toe, +X towards the aisle.
    o=Model()
    for s in (-1,1):
        x=s*.27
        o.turn('oak',(x,0,0),Z,[(-1.105,.019),(-1.096,.022),(-1.049,.021),(-.923,.02),(-.884,.029),
            (.884,.029),(.923,.02),(1.049,.021),(1.096,.022),(1.105,.019)],20)
        for d in (-1,1):
            o.rod('dark',(x,0,d*.992),Z,.141,.022,20,.003)
            o.rod('brass',(x,0,d*.895),Z,.035,.03,18,.003)
            o.rod('iron',(x,0,d*.707),Z,.071,.032,20,.003)
            o.tube('cast',(x,0,d*.7),(x,-.185,d*.797),.017,14)
            o.tube('cast',(x,0,d*.598),(x,-.185,d*.797),.013,14)
            o.rod('black',(x,-.188,d*.797),Z,.091,.022,18,.004)
            o.bolt((x+s*.031,-.003,d*.712),X if s>0 else NX,.012,'bronze')
        z=s*.711
        o.beam('iron',(-.259,-.069,z),(.259,-.069,z),.023,.024,.002)
        o.rod('bronze',(0,-.069,z),Y,.066,.023,12)
    def bed(u,v):
        x=(u-.5)*.546;z=(v-.5)*1.71
        y=.028-.067*sin(pi*u)+.009*sin(25*v+2*u)*sin(pi*u)+.003*cos(111*v+12*u)
        return x,y,z
    patch(o,'sail',bed,28,66,.546,1.71,.008)
    for s in (-1,1):
        u=.5+.462*s
        seam(o,'twine',lambda v:bed(u,v),.002,66)
        for t in range(12):
            z=-.782+.142*t
            o.ring('duck',(s*.269,0,z),Z,.081,.028,.034,14)
    for z in (-.528,.471):
        def strap(u,v):
            x,y,z0=bed(u,z/1.71+.5+(v-.5)*.031)
            return x,y+.008,z0
        patch(o,'brown',strap,24,3,.546,.052,.006)
        for d in (-1,1):
            o.box('bronze',(.094+d*.026,-.012,z),(.006,.009,.067),.002)
            o.box('brass',(.094,-.012,z+d*.033),(.058,.008,.006),.001)
        o.box('bronze',(.094,-.007,z),(.057,.006,.005),.001)
    o.finish('Krankentrage26',(-1.453,.213,2.77),True,True)
def provisions():
    o=Model()
    # Double-ridged brown glass, pressed cotton plugs, turned wooden stopper and aged label.
    o.turn('umberglass',(0,0,0),Y,[(0,.035),(.004,.041),(.009,.042),(.119,.042),(.129,.038),
        (.14,.027),(.147,.017),(.164,.017),(.166,.022),(.18,.022)],26)
    o.rod('oak',(0,.19,0),Y,.023,.016,24,.002)
    o.ring('paper',(0,.072,0),Y,.067,.041,.0428,26,.0004)
    for y in (.045,.099):o.ring('stamp',(0,y,0),Y,.002,.0425,.0432,26,.0002)
    o.finish('Arznei26',(-.781,1.015,.212),False,True)
    o=Model()
    # Rolled field blanket stitched and lashed at two places.
    o.rod('fieldgrey',(0,.121,0),X,.47,.12,32,.008)
    for s in (-1,1):
        x=.234*s
        o.curve('cloth',[(x,.121+(.112-.103*t/128)*sin(t*pi/16),(.112-.103*t/128)*cos(t*pi/16)) for t in range(129)],.0053,7)
        o.ring('brown',(.145*s,.121,0),X,.042,.118,.128,32,.002)
        o.box('bronze',(.145*s,.19,.107),(.057,.037,.009),.003,rot('X',-.51))
    o.finish('Deckenrolle26',(-1.457,.271,3.383),True,True)
    o=Model()
    o.turn('bone',(0,0,0),Y,[(0,.104),(.006,.112),(.115,.118),(.142,.116),(.148,.107)],32)
    o.ring('teal',(0,.143,0),Y,.017,.106,.12,32,.003)
    o.turn('ivory',(0,.151,0),Y,[(0,.115),(.012,.115),(.019,.087),(.023,.055)],32)
    o.curve('black', [(-.041,.171,0),(-.041,.193,0),(-.033,.201,0),(.033,.201,0),(.041,.193,0),(.041,.171,0)],.006,10)
    plate(o,0,.081,.118,.135,.064,'ivory','teal')
    o.finish('Verbanddose26',(-1.078,1.018,.251),True)
station()
indicator()
tags()
record()
cot()
provisions()
commit('StationU126')

