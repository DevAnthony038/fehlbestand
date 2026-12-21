"""Krankenstube: enamel stand, linen, used dressings, a mobile supply trolley. Metres."""
import sys
from pathlib import Path
sys.path.insert(0,str(Path(__file__).parent))
from kit23 import *
newmat('sage','8b9b8b',2)
newmat('oldlinen','b9af91',6)
newmat('sand','979473',6)
newmat('bluegrey','637776',6)
newmat('wineStripe','903e35',6)
newmat('iodine','784429',5)
newmat('darkglass','35291f',8)

def basin():
    o=Model()
    for j in range(3):
        a=tau*j/3+.26;n=V((sin(a),0,cos(a)))
        def p(y,r):return n*r+V((0,y,0))
        o.rod('black',p(.015,.272),Y,.03,.021,18,.003)
        o.curve('sage',[p(y,r) for y,r in [(.016,.272),(.084,.269),(.155,.232),(.259,.204),(.645,.204),(.754,.226),(.811,.235)]],.013,10)
        o.rod('cold',p(.8,.235),Y,.043,.018,16)
        o.tube('sage',p(.243,.199),p(.197,.037),.012,12)
        o.bolt(p(.794,.249),n,.007)
    o.hoop('sage',(0,.252,0),Y,.207,.0125,40,10)
    o.hoop('sage',(0,.791,0),Y,.233,.014,44,12)
    o.hoop('iron',(0,.814,0),Y,.231,.008,44,9)
    # Both sides of the enamel and the rolled lip have actual thickness.
    o.turn('enamelWhite',(0,0,0),Y,[(.657,.031),(.658,.125),(.668,.146),(.69,.17),(.758,.206),(.808,.223),(.821,.233),(.823,.254),(.832,.256),(.835,.247),(.827,.229),(.815,.218),(.76,.198),(.696,.164),(.674,.14),(.667,.123),(.666,.031)],52,.23,True)
    o.rod('enamelWhite',(0,.661,0),Y,.01,.036,32)
    o.hoop('enamelBlue',(0,.831,0),Y,.255,.0055,54,10)
    o.hoop('enamelBlue',(0,.807,0),Y,.223,.0026,52,7)
    o.rod('glass',(0,.702,0),Y,.007,.167,44,.001)
    for i in [3,16,32,41]:
        a=i*tau/54
        o.rod('iron',(.255*cos(a),.835,.255*sin(a)),Y,.002,.0037,8,.0004)
    for x in (-.143,.143):
        o.curve('sage',[(x,.74,-.155),(x,.739,-.226),(x,.759,-.279),(x,.799,-.29)],.008,10)
    o.rod('sage',(0,.798,-.29),X,.315,.009,14)
    for z in (-.304,-.278):
        def tow(u,v):
            return (.216*(u-.5)+.011*sin(v*5),.805-(.392 if z<-.29 else .302)*v+.01*sin(4*u)*v,z+.009*sin(u*16+v*.93)*(.21+.79*v)-.013*v)
        patch(o,'oldlinen',tow,22,18,.217,.4,.002)
        for t in (.86,.881,.93):seam(o,'wineStripe',lambda u:V(tow(u,t))+V((0,0,-.0008)),.002)
    o.curve('oldlinen',[(-.108,.802,-.288),(.108,.802,-.288)],.016,10)
    o.finish('Waschstaender24',(0,0,0),False,True)
    # Slop pail and bail resting at a slant.
    o=Model()
    o.turn('faded',(0,0,0),Y,[(.003,.014),(.003,.101),(.009,.109),(.229,.134),(.239,.139),(.24,.132),(.223,.128),(.013,.103),(.012,.014)],30,.31,True)
    for h,r in [(.013,.11),(.17,.129),(.229,.135)]:o.hoop('cold',(0,h,0),Y,r,.004,30,7)
    o.rod('black',(0,.02,0),Y,.007,.103,24,.001)
    for s in (-1,1):o.bolt((.133*s,.203,0),(s,0,0),.011)
    o.curve('iron',[(.144*cos(t*pi/22),.203+.061*sin(t*pi/22),-.139*sin(t*pi/22)) for t in range(23)],.0037,7)
    o.rod('dark',(0,.263,-.139),X,.072,.011,14,.002)
    o.finish('Wassereimer24',(0,.255,0),True,True)

def rolls():
    o=Model()
    for i in range(3):
        c=V((-.049+.095*(i%2)+(.053 if i==2 else 0),.046+.079*(i//2),.004*i))
        o.ring('gauze' if i!=1 else 'linen',c,Z,.132,.011,.046,24,.003,.08)
        for h in (.014,.019,.026,.031,.039,.045):
            o.hoop('oldlinen',c+V((0,0,-.066)),Z,h,.0008,22,6)
        o.ring('paper',c,Z,.049,.045,.047,28,.0004,.05)
        for s in (-1,1):o.hoop('stamp',c+V((0,0,s*.018)),Z,.047,.001,26,6)
    o.finish('Mullrollen24',(.176,.85,.41),False,True)
    o=Model()
    def band(u,v):
        return (.075*(.5-u)+.032*sin(v*7),.003+.002*cos(u*5+v*12)+.003*math.sin(13*v)**4,.126-.268*v)
    patch(o,'gauze',band,14,30,.075,.27,.001)
    for j in range(11):
        a=.37+.019*j;b=.25+.99*random.random()*.38
        p=V(band(a,b))+V((0,.00115,0))
        o.rod('iodine',p,Y,.00032,.002+.005*random.random(),10,.0001)
    o.finish('Verbandrest24',(.176,.85,-.06),False,True)

def meds():
    for k in range(3):
        o=Model()
        h=[.186,.144,.204][k];r=[.041,.035,.038][k]
        o.turn(['bottle','enamelWhite','darkglass'][k],(0,0,0),Y,[(0,r*.86),(.005,r),(.63*h,r),(.681*h,r*.94),(.75*h,r*.67),(.774*h,r*.475),(.9*h,r*.475),(.905*h,r*.578),(.942*h,r*.58)],24,.082)
        o.rod('tan' if k!=1 else 'navy',(0,.964*h,0),Y,.072*h,r*.496,20,.0017,.12)
        o.ring('paper',(0,.37*h,0),Y,.349*h,r-.0005,r+.0014,24,.00043,.08)
        for y in (.238,.49):o.hoop('stamp' if k==0 else 'navy',(0,y*h,0),Y,r+.0016,.0012,24,6)
        o.box('creamPaper',(0,h*.36,-r-.0019),(.054,.034,.0023),.00044)
        o.finish('Apotheke24'+str(k),(.51+.12*k,.85,-.06),True,True)
    o=Model()
    for s in [-1,1]:
        o.box('faded',(.609*s,0,.104),(.034,.724,.208),.004)
        for t in [-1,1]:o.bolt((.606*s,.32*t,.208),Z,.007)
    for i in range(3):
        y=-.34+i*.34
        o.box('sage',(0,y,.106),(1.203,.031,.208),.003)
        o.box('faded',(0,y,.212),(1.243,.046,.023),.004)
        if i<2:o.rod('cold',(0,y+.079,.197),X,1.209,.005,12)
    for j in range(6):o.box('greenGrey',((j-2.5)*.198,0,.011),(.197,.663,.022),.002)
    o.box('sage',(-.006,0,.087),(.024,.657,.166),.003)
    o.finish('Arzneischrank24',(0,1.72,-.42),True)
    o=Model()
    for i in (-1,1):
        for j in (-1,1):
            o.rod('greenGrey',(.346*i,.46,.206*j),Y,.792,.016,16,.002)
            o.rod('iron',(.346*i,.084,.206*j),Y,.073,.021,16)
            o.rod('rubber',(.346*i,.041,.206*j),X,.028,.041,20,.004)
            o.rod('cold',(.346*i,.041,.206*j),X,.037,.026,16,.002)
        o.curve('sage',[(.346*i,.78,-.206),(.346*i,.902,-.206),(.346*i,.939,-.183),(.346*i,.954,-.149),(.346*i,.954,.149),(.346*i,.939,.183),(.346*i,.902,.206),(.346*i,.78,.206)],.015,10)
    for h in (.18,.523,.84):
        o.box('enamelWhite',(0,h,0),(.695,.023,.404),.006)
        for s in [-1,1]:
            o.box('faded',(0,h+.014,s*.198),(.68,.057,.013),.004)
            o.box('sage',(s*.344,h+.014,0),(.013,.057,.402),.004)
            o.rod('enamelBlue',(0,h+.041,s*.198),X,.669,.004,10)
    o.finish('Visitenwagen24',(1.231,0,0),True)
basin()
rolls()
meds()
def linen():
    # Keep the seam on top of the thickness. The rails are at x=±.975 and z=±.423.
    for j in range(2):
        o=Model()
        def fold(u,v):
            x=.901-u*(1.343-.157*j)
            t=2*v-1; q=max(0,(abs(t)-.748)/.252)
            z=t*.512 if q==0 else math.copysign(.383+.079*math.sin(1.34*q),t)
            wrinkle=.013*sin(23*u+3*t+j)+.008*cos(36*u+6*t+1.9*sin(2*t))+.006*sin(56*u-3*t)
            crest=.047*math.exp(-((u-.868+.03*sin(5*t))/.093)**2)
            y=.651+.014*(1-t*t)+wrinkle*(.59+.41*math.cos(3*t))+crest-.145*q*q
            return (x+.014*cos(5*t+u)+.007*sin(9*t-2*u),y,z+.005*sin(15*u+3*t))
        patch(o,'bluegrey' if j else 'sand',fold,52,32,1.34,1.027,.013,.046)
        for t in (.027,.044,.913,.923,.986):
            seam(o,'thread' if j else 'oldlinen',lambda v:V(fold(t,v))+V((0,.0013,0)),.0025,48)
        for t in (.034,.961):seam(o,'tape' if j else 'grey',lambda u:V(fold(u,t))+V((0,.001,0)),.003,52)
        # A pressed turnover, no faceted occlusion baked into deforming cloth.
        def rib(u,v):
            p=V(fold(.02+.103*u,v))
            p.y+=.006+.002*sin(pi*u);p.z+=.006*(2*v-1)
            return p
        patch(o,'oldlinen' if j==0 else 'cloth',rib,8,32,.14,1.027,.003)
        o.finish('Bettdecke24'+str(j),(-2.01,0,-1.23*j),False,True)

def drape():
    # Curtain on isolated runner. Deliberately bunched at one end with an irregular hem.
    o=Model()
    for x in (-.63,.63):
        o.rod('cold',(x,.21,0),Y,.42,.009,14)
        o.rod('greenGrey',(x,.411,0),Y,.018,.052,16)
        o.ring('iron',(x,0,0),X,.026,.014,.026,14)
    o.rod('sage',(0,0,0),X,1.41,.014,18)
    for s in (-1,1):o.rod('iron',(.701*s,0,0),X,.021,.022,14)
    for i in range(10):
        o.hoop('brass',(-.515+.106*i,-.023,0),X,.041,.002,16,6)
    def sheet(u,v):
        x=-.566+u*1.058+.042*sin(4*v+3*u)*v
        y=-.049-1.955*v+.023*cos(u*13.4)*v
        z=.055*sin(20*pi*(u-.047)+v*.89)+.022*v*cos(37*u-4*v)+.048*sin(5*v)*v
        return (x,y,z)
    patch(o,'oldlinen',sheet,100,26,1.068,1.955,.002)
    for v in (.04,.059,.945,.955):
        seam(o,'tape' if v<.4 else 'grey',lambda u:V(sheet(u,v))+V((0,0,-.0006)),.002,110)
    o.finish('Sichtschutz24',(-1.3,2.58,1.11),False,True)
linen()
drape()
commit('Station24')
