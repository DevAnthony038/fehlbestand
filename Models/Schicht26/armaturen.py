"""Pressure doors, lock hardware, filter shutter, lamp locker, light fittings and number lock.
All pivots use the installation datums of the built game. No external model dependency."""
from pathlib import Path
import sys
sys.path.insert(0,str(Path(__file__).parent))
from kit23 import *
for name,h,k in [('lack','4a5b51',2),('alt','667362',2),('schiefer','3a4640',2),('rost','793e27',2),
 ('falzzink','807e6b',3),('stahl26','464844',3),('braun','4a3226',7),('opal','ffdf9a',13),
 ('perle','ecdcaf',8),('kupfer','9e7042',4),('asbest','b0a78b',6),('blei','333631',3)]:newmat(name,h,k)
def door(tone,name,where):
    a=Model()
    a.box('gap',(0,1.128,.727),(.085,2.214,1.445),.029,seg=3)
    a.box(tone,(0,1.127,.728),(.107,2.2,1.425),.019,seg=3,wear=.76)
    # Fold-over lip and pressed stiffeners have stepped sections, no painted-on outline.
    for s in (-1,1):
        axis=(s,0,0)
        def panel(m,x,y,z,u,v,w,r=.004,wear=.55):a.box(m,(s*x,y,z),(u,v,w),r,wear=wear)
        for z in (.076,1.378):
            panel('schiefer',.057,1.124,z,.023,2.115,.102,.008)
            panel(tone,.0695,1.124,z,.012,2.106,.084,.004)
            for i in range(10):
                h=.151+i*.214
                a.rod('stahl26',(s*.078,h,z),X,.009,.0125,12,.003,.98)
        for j,h in enumerate((.112,.719,1.344,2.134)):
            panel('schiefer',.059,h,.727,.024,.094,1.213,.009)
            panel(tone,.074,h,.727,.025,.066,1.201,.008,.91)
            for z in (.159,1.295):a.bolt((s*.086,h,z),axis,.012,'falzzink')
        for z in (.24,1.206):
            panel(tone,.061,.41,z,.024,.436,.041,.009)
        # Riveted oblong inspection hatch with a baffled glass window.
        panel('gap',.055,1.73,.716,.017,.302,.475,.008)
        panel('schiefer',.069,1.73,.716,.031,.286,.455,.014)
        panel('iron',.088,1.73,.716,.021,.229,.379,.008)
        panel('gap',.099,1.73,.716,.009,.182,.332)
        panel('enamel',.105,1.73,.716,.008,.141,.294)
        for y in (1.667,1.726,1.785):panel('blei',.116,y,.716,.036,.023,.34,.005)
        for d in (-1,1):
            for e in (-1,1):a.bolt((s*.087,1.73+d*.116,.716+e*.202),axis,.011)
        # Removable enamel room name and brass edge.
        panel('bronze',.063,1.124,.681,.022,.212,.654,.008,.89)
        panel('milk',.075,1.124,.681,.006,.193,.635)
        panel('enamel',.079,1.124,.681,.006,.179,.618)
        for y in (1.056,1.192):
            for z in (.4,.962):a.screw((s*.083,y,z),axis,.007,'brass')
        panel('iron',.071,1.12,1.235,.041,.327,.157,.012,.77)
        a.ring('bronze',(s*.098,1.12,1.235),X,.035,.027,.063,28,.004)
        for y in (.995,1.245):
            for z in (1.186,1.284):a.bolt((s*.094,y,z),axis,.01)
        a.rod('brass',(s*.094,1.022,1.235),X,.012,.022,18)
        panel('gap',.102,1.021,1.235,.004,.024,.006)
        for y in (.347,1.884):
            panel('schiefer',.068,y,.184,.023,.117,.274,.006)
            for z in (.156,.276):a.bolt((s*.081,y,z),axis,.017)
            a.rod('iron',(s*.091,y,.048),Y,.22,.036,16,.003)
            for dy in (-.086,0,.086):a.rod('falzzink',(s*.091,y+dy,.048),Y,.021,.041,18,.003)
        # Faint factory plate.
        panel('falzzink',.062,.273,.947,.017,.081,.224,.002)
        for y in (.257,.269,.282):panel('graphite',.071,y,.95,.003,.004,.162)
        for z in (.847,1.047):a.screw((s*.071,.273,z),axis,.005)
    a.finish(name,where,True,True)
def handle():
    a=Model()
    a.rod('cold',(0,0,0),X,.318,.023,22)
    for s in (-1,1):
        a.rod('iron',(s*.149,0,0),X,.053,.041,20,.003)
        a.bolt((s*.174,0,0),(s,0,0),.015,'brass')
        a.rod('iron',(s*.155,0,-.106),Z,.21,.019,18)
        a.turn('braun',(s*.155,0,0),Z,[(-.255,.016),(-.248,.027),(-.227,.026),(-.186,.023),(-.098,.0235),(-.082,.025),(-.071,.019)],24)
        for z in (-.248,-.079):a.rod('kupfer',(s*.155,0,z),Z,.012,.027,24,.002)
    a.finish('Druckgriff26',(0,1.12,1.235),True,True)
def oval():
    # Mount at y=0. Long axis lies across the lamp. Sealed cast shell, porcelain base,
    # ribbed opal bell with a curved iron basket secured to separate mounting lugs.
    o=Model()
    sections(o,'blei',[(-.084,.225,.129),(-.074,.243,.141),(-.047,.232,.133),(-.026,.218,.126),(-.013,.217,.125),(-.002,.224,.132)],52)
    o.box('iron',(0,-.005,0),(.509,.013,.087),.004)
    for s in (-1,1):
        o.bolt((s*.239,-.013,0),NY,.013,'cold')
        o.rod('iron',(s*.242,-.043,0),X,.07,.027,6)
        o.rod('bronze',(s*.282,-.043,0),X,.021,.021,12)
        o.curve('iron',[(s*.28,-.043,0),(s*.307,-.043,0),(s*.326,-.035,0),(s*.337,-.022,0),(s*.337,.002,0)],.014,10)
    sections(o,'lack',[(-.105,.223,.118),(-.099,.245,.144),(-.09,.247,.145),(-.082,.242,.142)],48)
    sections(o,'rubber',[(-.109,.221,.115),(-.103,.224,.119)],48)
    sections(o,'opal',[(-.217,.035,.021),(-.214,.073,.042),(-.207,.112,.059),(-.191,.157,.082),(-.172,.191,.099),(-.137,.209,.106),(-.108,.211,.109),(-.103,.209,.108)],68)
    for s in (-1,1):
        for d in (-1,1):
            x=s*.175;z=d*.096
            o.box('iron',(x,-.087,z),(.047,.048,.045),.009)
            o.bolt((x,-.111,z),NY,.012)
    for h,rx,rz,r in [(-.115,.231,.125,.006),(-.176,.213,.113,.005),(-.215,.153,.083,.0048)]:
        o.curve('stahl26',[(rx*cos(j*tau/56),h,rz*sin(j*tau/56)) for j in range(56)],r,9,True)
    for j in range(-2,3):
        x=j*.072;z=.128*math.sqrt(1-(x/.232)**2)
        pts=[(x,-.10,z),(x,-.151,z*.986),(x,-.188,z*.893),(x,-.216,z*.72),(x,-.232,z*.4),(x,-.236,0)]
        o.curve('iron',pts+[(a,b,-c) for a,b,c in pts[:-1][::-1]],.005,10)
    for z in (-.041,.041):
        pts=[(.222,-.10,z),(.216,-.151,z),(.198,-.188,z),(.147,-.219,z),(.099,-.225,z),(0,-.229,z)]
        o.curve('stahl26',pts+[(-a,b,c) for a,b,c in pts[:-1][::-1]],.0048,9)
    o.finish('Schiffsarmatur26',(0,2.88,0),True,True)
def dome():
    o=Model()
    o.rod('schiefer',(0,-.021,0),Y,.043,.115,28,.003)
    o.turn('blei',(0,0,0),Y,[(-.125,.129),(-.113,.128),(-.087,.086),(-.055,.084),(-.039,.109)],34)
    for j in range(6):
        x,z=cos(tau*j/6),sin(tau*j/6)
        o.bolt((x*.092,-.041,z*.092),NY,.009,'steel')
        o.rod('iron',(x*.081,-.064,z*.081),Y,.064,.008,10)
    o.turn('lack',(0,0,0),Y,[(-.156,.201),(-.141,.196),(-.118,.158),(-.094,.091)],48)
    o.hoop('falzzink',(0,-.154,0),Y,.198,.005,46,8)
    o.turn('opal',(0,0,0),Y,[(-.318,.023),(-.313,.044),(-.296,.07),(-.269,.086),(-.223,.092),(-.158,.095),(-.151,.092)],44)
    o.rod('bronze',(0,-.155,0),Y,.017,.114,36,.002)
    for y,r in [(-.187,.105),(-.264,.099),(-.315,.062)]:o.hoop('iron',(0,y,0),Y,r,.0045,34,8)
    for j in range(8):
        v=V((cos(tau*j/8),0,sin(tau*j/8)))
        o.curve('stahl26',[v*r+V((0,y,0)) for y,r in ((-.149,.106),(-.22,.105),(-.26,.1),(-.287,.092),(-.309,.073),(-.324,.052),(-.333,.019))],.0042,8)
    o.rod('iron',(0,-.333,0),Y,.012,.027,16)
    o.bolt((0,-.34,0),NY,.012,'bronze')
    o.finish('Glocke26',(0,2.88,1.2),True,True)
def flap():
    o=Model()
    # Pivot is the lower edge of the opening on the hinge side; the handle projects toward the visitor (+Z).
    o.box('lack',(.305,0,0),(.612,.858,.032),.007)
    for x in (.02,.59):
        o.box('alt',(x,0,.018),(.032,.834,.009),.003)
    for y in (-.405,.405):o.box('alt',(.305,y,.018),(.536,.037,.009),.003)
    for j in range(4):
        y=.191+j*.047
        o.box('gap',(.312,y,.016),(.342,.019,.004),.001)
        o.box('lack',(.312,y+.01,.026),(.358,.029,.028),.004,rot('X',-.31))
    for y in (-.292,.292):o.rod('iron',(.006,y,.018),Y,.119,.021,16)
    o.box('graphite',(.533,0,.021),(.062,.239,.018),.006)
    for s in (-1,1):
        o.rod('bronze',(.533,.074*s,.042),Z,.052,.016)
        o.screw((.533,s*.098,.032),Z,.006)
    o.rod('kupfer',(.533,0,.069),Y,.166,.014,18,.003)
    o.box('bronze',(.299,-.244,.018),(.261,.105,.011),.004)
    o.box('paper',(.299,-.244,.025),(.237,.081,.005),.001)
    o.finish('Spindklappe26',(2,1.43,0),True,True)
door('lack','Gastuer26',(0,0,0))
door('alt','Nebentuer26',(0,0,2))
handle();oval();dome();flap()
commit('Armaturen26')
