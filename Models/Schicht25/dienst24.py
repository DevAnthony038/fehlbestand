"""Night admission desk, fittings and personal effects. Model space has its visitor at -Z."""
import sys
from pathlib import Path
sys.path.insert(0,str(Path(__file__).parent))
from kit23 import *
from math import exp
newmat('resin','282321',8)
newmat('baize','28473c',6)
newmat('cherry','82432c',1)
newmat('mohair','744238',6)
newmat('russet','a2704d',9)
newmat('ash','a67c52',1)

def desk():
    o=Model()
    # Double-pedestal counter, beaded insets and two feet under each side. Front has no false drawer pulls.
    o.box('dark',(0,.775,0),(1.96,.065,.794),.009)
    o.box('walnut',(0,.81,0),(2.024,.044,.836),.012,seg=4)
    o.box('oak',(0,.783,-.406),(1.971,.012,.008),.003,wear=.92)
    o.box('cherry',(0,.834,0),(1.955,.006,.764),.003)
    o.box('baize',(-.02,.838,.033),(1.094,.004,.603),.0014)
    for s in (-1,1):
        for d in (0,.005):
            o.box('bronze',(-.02,.8403,.033+s*(.285-d)),(1.062-2*d,.0005,.0016),0)
            o.box('bronze',(-.02+s*(.531-d),.8403,.033),(.0016,.0005,.57-2*d),0)
        x=s*.682
        for sign in (-1,1):
            o.box('walnut',(x+sign*.243,.406,0),(.042,.68,.685),.0045)
            for z in (-.297,.297):
                o.box('dark',(x+sign*.207,.041,z),(.096,.082,.107),.007)
                o.box('bronze',(x+sign*.207,.011,z),(.099,.018,.11),.0025)
        for h in (.081,.722):o.box('oak',(x,h,0),(.538,.042,.696),.004)
        # Recessed backs; the working well is on the other side.
        o.box('dark',(x,.403,-.312),(.464,.628,.038),.002)
        o.box('walnut',(x,.404,-.336),(.381,.538,.018),.005)
        for side in (-1,1):
            o.box('oak',(x+side*.201,.403,-.344),(.019,.57,.018),.005)
            o.box('oak',(x,.404+side*.285,-.344),(.42,.019,.018),.005)
        o.box('gap',(x,.41,.299),(.455,.608,.012),.001)
        for j in range(3):
            y=.206+j*.201
            o.box('walnut',(x,y,.325),(.433,.192,.041),.004)
            o.box('oak',(x,y,.346),(.388,.149,.01),.003)
            o.rod('bronze',(x,y+.035,.355),Z,.01,.018,16)
            o.rod('gap',(x,y+.035,.362),Z,.005,.006,12)
            for side in (-1,1):
                o.rod('brass',(x+side*.074,y-.026,.37),Z,.036,.009,12)
                o.rod('bronze',(x+side*.074,y-.026,.355),Z,.011,.021,16)
            o.rod('brass',(x,y-.026,.391),X,.164,.009,16)
    o.box('dark',(0,.495,-.274),(.863,.489,.048),.004)
    for j in range(9):o.box('walnut',((j-4)*.091,.492,-.305),(.089,.452,.029),.003)
    for j in (-1,1):o.box('oak',(0,.502+j*.218,-.316),(.857,.036,.031),.005)
    o.box('bronze',(0,.609,-.337),(.616,.145,.013),.003)
    o.box('enamel',(0,.609,-.345),(.592,.128,.006),.002)
    for j in (-1,1):o.screw((j*.273,.611,-.35),NZ,.008,'brass')
    o.finish('Annahme24',(0,0,0),True)

def phone():
    # Black moulded Bakelite base, tilted dial facing the clerk, cloth lead and separate receiver.
    o=Model()
    for x in (-.076,.076):
        for z in (-.089,.089):o.rod('rubber',(x,.005,z),Y,.01,.014,12)
    o.box('resin',(0,.022,0),(.213,.03,.245),.013,seg=4)
    o.box('graphite',(0,.038,0),(.206,.012,.235),.005,seg=3)
    def mould(x,h,z,t,i):
        def power(q):return math.copysign(abs(q)**.57,q)
        y,rx,rz,cz=body[i]
        return rx*power(cos(t)),h,cz-rz*power(sin(t))
    body=[(.041,.1,.112,0),(.054,.099,.111,.001),(.061,.098,.109,.002),(.083,.092,.094,.016),(.119,.086,.055,.054),(.127,.083,.051,.056),(.135,.076,.044,.056)]
    sections(o,'resin',[(h,x,z,0,cz) for h,x,z,cz in body],36,mould,.21)
    # Inclination plane in local X and T. Cutout rims over a recessed ivory number ring.
    N=V((0,.776,-.631)).normalized();T=V(X).cross(N)
    base=V((0,.092,-.041))
    def pos(x,t,h=0):return base+V(X)*x+T*t+N*h
    o.turn('resin',base,N,[(-.028,.068),(.002,.077),(.009,.077),(.014,.073)],44)
    o.rod('ceramic',pos(0,0,.014),N,.003,.067,44)
    o.ring('bronze',pos(0,0,.016),N,.004,.061,.071,48,.001)
    o.ring('resin',pos(0,0,.019),N,.007,.031,.062,48,.0015)
    o.rod('rubber',pos(0,0,.019),N,.007,.03,32)
    o.rod('paper',pos(0,0,.023),N,.001,.025,32)
    o.ring('brass',pos(0,0,.024),N,.003,.024,.027,32,.0007)
    for j in range(10):
        a=.03+(j+1)*.52
        p=pos(.047*cos(a),.047*sin(a),.0226)
        o.rod('ceramic',p,N,.00065,.0094,16,.00012)
        o.ring('cold',p+N*.00075,N,.0018,.0092,.0108,16,.0003,.25)
        o.rod('gap',p+N*.0005,N,.00034,.002,8,.00005)
    o.beam('steel',pos(.068,-.024,.016),pos(.039,-.013,.029),.008,.007,.001)
    for s in [-1,1]:
        o.rod('resin',(s*.065,.139,.058),Y,.022,.021,18,.003)
        for z in (.036,.078):
            o.tube('resin',(s*.067,.133,z),(s*.066,.168,z+(.012 if z>.05 else -.012)),.011,16,.002,.21,.009)
        o.rod('steel',(s*.065,.151,.057),Y,.017,.007,14)
    # A desk lead disappears over the rear edge through a brass chase on the actual desk.
    o.curve('rubber',[(.08,.046,.078),(.117,.032,.09),(.139,.007,.106),(.153,.005,.156),(.141,.004,.197),(.134,.004,.225)],.0037,8)
    o.rod('bronze',(.134,.003,.225),Y,.006,.019,18)
    o.rod('rubber',(.134,.006,.225),Y,.002,.011,14)
    o.finish('Fernruf24',(-.724,.838,.037),True,True)
    h=Model()
    h.curve('resin',[(x*.001,.18-.023*(x/107)**2,.056) for x in range(-108,109,9)],.017,18)
    for s in (-1,1):
        n=(.46*s,-.888,-.01);c=(.097*s,.164,.056)
        h.turn('resin',c,n,[(-.017,.014),(-.012,.025),(.006,.031),(.02,.034),(.031,.039),(.04,.04),(.044,.037)],28)
        a=V(n).normalized()
        h.ring('black',V(c)+a*.043,n,.008,.03,.042,26,.0014)
        h.rod('resin',V(c)+a*.046,n,.004,.031,26)
        for j in range(7):
            h.rod('gap',V(c)+a*.0483+V((.012*cos(j*tau/7),.006*cos(j*tau/7)*s,.014*sin(j*tau/7))),n,.001,.0023,10,.0001)
    h.curve('graphite',[(-.112,.153,.083),(-.142,.141,.09),(-.149,.104,.104),(-.159,.062,.105),(-.166,.021,.102),(-.173,.005,.077),(-.175,.004,.03),(-.166,.006,-.025),(-.13,.027,-.046),(-.09,.046,-.034)],.0046,9)
    h.finish('Hoerer24',(-.724,.838,.037),True,True)
desk()
phone()
def coat():
    # Oak rail with pressed double hooks, one scarf and a snapped leather hanger.
    o=Model()
    o.box('walnut',(0,0,.026),(2.12,.155,.052),.009)
    for s in (-1,1):
        o.box('oak',(0,.072*s,.049),(2.091,.011,.019),.004)
        for t in (-1,1):o.bolt((s*1.019,.044*t,.058),Z,.009)
    for i in range(6):
        x=(i-2.5)*.352
        o.box('iron',(x,0,.061),(.057,.104,.019),.007)
        for s in [-1,1]:o.screw((x,.037*s,.071),Z,.006)
        for path in [[(.063,.006),(.103,.018),(.133,.059),(.146,.121),(.162,.143)],[ (.062,-.018),(.097,-.049),(.139,-.047),(.167,-.025)]]:
            pts=[(x,y,z) for z,y in path]
            o.curve('bronze',pts,.009,10)
            o.rod('brass',pts[-1],Y,.023,.014,14,.004,.89)
    o.finish('Hutleiste24',(0,1.755,1.84),True,True)
    h=Model()
    for i in range(2):
        def wool(u,v):
            y=.088-(.814+.184*i)*v
            x=(u-.5)*(.11+.074*v)+(.035-i*.073)*v+.024*sin(6*v+i)
            z=.116+i*.042+.011*cos(13*u+3*v)+.004*sin(19*u-1.6*v)+.033*v*v
            return (-x,y+.018*v*u,z)
        patch(h,'mohair',wool,28,30,.17,.87,.0016)
        for line in (.878,.899,.964):
            seam(h,'thread',lambda u:V(wool(u,line))+V((0,0,.0013)),.0025)
        for j in range(16):
            p=V(wool((j+.5)/16,1))
            h.curve('mohair',[p,p+V((.004,-.024,.006)),p+V((-.003,-.04-random.random()*.022,.003))],.0023,6)
    h.curve('mohair',[(-.045,.025,.11),(-.036,.079,.12),(-.026,.108,.13),(.006,.116,.147),(.034,.086,.165),(.032,.026,.173)],.025,12)
    h.finish('Wollschal24',(.528,1.755,1.84),False,True)

def trinkets():
    # Family pocket watch. Worn hinge and an open cover with an inset ivory keepsake.
    o=Model()
    o.turn('bronze',(0,0,0),Y,[(0,.021),(.002,.026),(.008,.028),(.011,.026),(.012,.024)],32)
    o.rod('ceramic',(0,.012,0),Y,.001,.024,36)
    o.ring('polished',(0,.012,0),Y,.0025,.022,.025,36,.0006)
    for i in range(12):
        t=tau*i/12
        o.box('ink',(.019*cos(t),.01263,-.019*sin(t)),(.003,.0002,.0007),0,rot('Y',t))
    for a,l in [(.65,.011),(-1.29,.018)]:
        o.box('navy',(.43*l*cos(a),.01295,-.43*l*sin(a)),(l,.00038,.0012),0,rot('Y',a))
    o.rod('brass',(0,.0134,0),Y,.0009,.0015,10,.0002)
    o.rod('polished',(0,.006,.029),Z,.008,.0034,12)
    o.hoop('brass',(0,.006,.037),Y,.006,.001,14,6)
    o.rod('brass',(.027,.009,0),Z,.017,.0026,12)
    axis=V((-.874,.486,0));c=V((.04,.032,0))
    o.rod('bronze',c,axis,.003,.026,30,.0008)
    o.ring('polished',c+axis*.002,axis,.003,.021,.025,28,.0006)
    o.rod('creamPaper',c+axis*.0025,axis,.001,.018,28)
    for i in range(36):
        a=i/35
        p=(.05-.05*cos(3.88*a),.002+.003*exp(-i),.043+.045*sin(3.88*a))
        o.hoop('bronze',p,(0,1,0) if not i%2 else (cos(3.88*a),0,-sin(3.88*a)),.0033,.00077,10,5)
    o.finish('Taschenuhr24',(.626,.837,-.217),False,True)
    o=Model()
    for i in [-1,1]:
        o.box('iron',(i*.068,.031,0),(.016,.054,.095),.005)
        o.box('brass',(i*.068,.055,0),(.017,.006,.096),.002)
    o.box('oak',(0,.008,0),(.169,.016,.107),.003)
    o.turn('enamelBlue',(0,.011,0),Y,[(0,.037),(.015,.039),(.04,.036),(.047,.031),(.058,.024)],22)
    o.ring('brass',(0,.072,0),Y,.012,.017,.024,26,.002)
    o.rod('ink',(0,.073,0),Y,.003,.019,20)
    o.finish('Tintenfass24',(.411,.842,.224),True,True)

def post():
    o=Model()
    # Service window for depositing surrendered papers, including a visibly empty tag.
    o.box('dark',(0,.502,.021),(1.386,.978,.042),.005)
    for x in (-.699,-.233,.233,.699):
        o.box('walnut',(x,.51,.204),(.036,.965,.397),.004)
    for i in range(5):
        h=.159+i*.199
        o.box('oak',(0,h,.207),(1.393,.027,.378),.003)
        o.box('walnut',(0,h+.016,.401),(1.41,.054,.019),.003)
        if i==4:continue
        for j in range(3):
            x=(j-1)*.466
            o.box('bronze',(x,h+.015,.411),(.116,.039,.006),.0014)
            o.box('paper',(x,h+.015,.415),(.1,.028,.002),.0004)
            if (i,j) in [(1,0),(2,2),(3,1)]:continue
            for n in range(1+(2*j+i)%4):
                o.box(('kraft','paper','file')[(i+j+n)%3],(x+random.uniform(-.026,.026),h+.024+.018*n,.22+random.uniform(-.02,.024)),(.34,.018,.281),.002,rot('Y',random.uniform(-.075,.075)))
                o.box('creamPaper',(x,h+.022+.018*n,.222),(.319,.012,.289),.001)
    for y in (.057,.998):o.box('walnut',(0,y,.211),(1.458,.048,.422),.006)
    for x in (-.586,.586):
        o.box('iron',(x,-.062,.018),(.042,.173,.035),.003)
        o.beam('iron',(x,-.116,.028),(x,.034,.32),.036,.021,.002)
        o.bolt((x,-.112,.037),Z,.009)
    o.finish('Postfaecher24',(2,1.12,-.36),True)

coat()
post()
trinkets()
commit('Wachstube24')
