"""Original station fixtures. Coordinates in game metres. Z points into the cabinet."""
import sys, tempfile, shutil
from pathlib import Path
src=Path(__file__).resolve().parent
sys.path.insert(0,str(src))
import fabricate as fab
from fabricate import *
argv=sys.argv;sys.argv=argv[:1]
from check_faces import test
sys.argv=argv
def prepare():
    tmp=tempfile.TemporaryDirectory()
    fab.root=Path(tmp.name)
    (fab.root/'mesh').mkdir()
    return tmp
def commit(title):
    for ob in sc.objects:
        if ob.type!='MESH': continue
        bm=bmesh.new();bm.from_mesh(ob.data)
        vol=bm.calc_volume(signed=True)
        assert vol>0 and all(e.is_manifold for e in bm.edges), (ob.name,vol)
        assert not any(f.calc_area()<1.e-12 for f in bm.faces),ob.name
        bm.free()
        r=report[ob.name];r['volume']=round(vol,10)
        assert r['skipped']==r['uv_degenerate']==r['open_edges']==0,ob.name
        assert test(fab.root/'mesh'/(ob.name+'.bin'))==0
    temporary=fab.root;fab.root=src
    save(title)
    for k in report:shutil.copyfile(temporary/'mesh'/(k+'.bin'),src/'mesh'/(k+'.bin'))
tmp=prepare()
def newmat(name,h,k):
    palette[name]=(h,k)
    mat=bpy.data.materials.new(name)
    mat.diffuse_color=tuple((c/255)**2.2 for c in bytes.fromhex(h))+(1,)
    mat.roughness=.72;mats[name]=mat
newmat('oxblood','73342b',9);newmat('faded','aeb5a6',2);newmat('toile','385979',6)
# Canvas-covered spine with a red leather binding, marbled leaves, two separate hinges.
def register():
    b=Model()
    b.box('oxblood',(.113,.003,0),(.235,.006,.326),.0025,wear=.54)
    b.box('paper',(.111,.0227,0),(.226,.033,.316),.001,wear=.14)
    b.rod('oxblood',(-.002,.024,0),Z,.325,.024,36,.0018,.49)
    for z in (-.136,-.126,.126,.136):b.rod('bronze',(-.002,.024,z),Z,.003,.02445,34,.0006,.85)
    for i in range(16):
        h=.008+i*.002
        b.box(('kraft','paper','creamPaper')[i%3],(.112,h,0),(.2245+random.random()*.0012,.00052,.3165+random.random()*.001),0)
    b.box('creamPaper',(.113,.0398,0),(.224,.001,.316),.0004)
    for k in range(8):
        b.box('kraft',(.119,.04036,.07-.019*k),(.182,.0001,.00053),0)
    b.box('stamp',(.047,.04036,-.001),(.00053,.0001,.198),0)
    b.box('tape',(.069,.018,-.177),(.014,.001,.052),.0004,rot('X',-.22))
    b.finish('Abgangsbuch23',(0,1.1,0),True,True)
    c=Model()
    c.box('oxblood',(.113,0,0),(.234,.006,.326),.0026,wear=.36)
    c.box('wine',(.024,.00315,0),(.002,.0008,.313),.00026)
    for sign in (-1,1):
        for d in (0,.003):
            c.box('brass',(.123,.00312,sign*(.146-d)),(.182-2*d,.00036,.00066),0,wear=.93)
        c.box('bronze',(.218,.0003,.151*sign),(.025,.007,.025),.0017)
        c.screw((.218,.0038,.151*sign),Y,.0024,'brass')
    for x in (.032,.035,.211,.214):c.box('brass',(x,.00312,0),(.00066,.00036,.292),0)
    c.box('kraft',(.117,-.0031,0),(.211,.0006,.301),.0002)
    c.box('paper',(.128,-.0036,.043),(.157,.0006,.125),.00023,rot('Y',.061))
    c.finish('Abgangsdeckel23',(0,1.145,0),True,True)
    c=Model()
    c.box('creamPaper',(.112,0,0),(.224,.00082,.316),.00035)
    for j in range(7):
        c.box('kraft',(.119,.00047,.066-.023*j),(.181,.0001,.00061),0)
    c.box('stamp',(.053,.00047,-.002),(.00059,.0001,.208),0)
    c.box('tape',(.219,0,.097),(.029,.00125,.041),.0005)
    c.finish('Abgangsblatt23',(0,1.1416,0))
register()
# The two leaves run into pockets in the head wall. Lock shafts share the handle datum.
def gate():
    m=Model()
    for x in (-1.418,0,1.418):
        m.box('green',(x,1.178,.026),(.082,2.356,.209),.006)
        m.box('black',(x,1.159,-.08),(.092,2.318,.023),.004)
        for h in (.101,.64,1.17,1.70,2.19):m.bolt((x,h,-.093),NZ,.012)
    m.box('green',(0,2.322,.008),(2.93,.137,.27),.01)
    m.box('iron',(0,2.25,-.012),(2.886,.027,.206),.006)
    for sign in (-1,1):
        m.box('steel',(.71*sign,.009,.012),(1.339,.018,.193),.004)
        for j in range(5):m.box('black',(.71*sign,.018,.032*j-.054),(1.29,.002,.006),.0006)
        for j in range(4):m.bolt((sign*(.236+.321*j),2.327,-.128),NZ,.013)
    m.finish('Schleusenrahmen23',(0,0,2.6),True)
    for s in (-1,1):
        t='slate' if s==-1 else 'field'
        b=Model()
        b.box(t,(0,1.124,.016),(1.33,2.22,.082),.014,wear=.31)
        for i in (-1,1):
            b.box('black',(i*.633,1.128,-.029),(.042,2.181,.014),.003)
            b.box(t,(i*.621,1.13,-.04),(.048,2.174,.02),.004)
            for k in range(9):b.rod('iron',(i*.62,.108+k*.25,-.054),Z,.012,.013,12,.003,.8)
        for h in (.076,.438,1.31,2.162):
            b.box(t,(0,h,-.04),(1.21,.058,.035),.006)
            for i in (-1,1):b.bolt((i*.557,h,-.058),NZ,.009)
        for i in (-1,1):b.box('iron',(i*.475,.245,-.03),(.096,.242,.012),.003)
        b.box('enamel',(0,1.604,-.036),(.407,.265,.022),.009)
        b.box('milk',(0,1.604,-.049),(.382,.242,.006),.003)
        for x in (-.17,.17):
            for h in (1.51,1.698):b.screw((x,h,-.053),NZ,.007)
        b.box('black',(0,1.926,-.039),(.446,.212,.025),.006)
        for k in range(5):b.box(t,(0,1.842+.04*k,-.065),(.404,.031,.067),.004,rot('X',-.31))
        for x in (-.217,.217):b.box('iron',(x,1.926,-.064),(.019,.22,.076),.004)
        hx=-s*.387
        b.box('iron',(hx,1.068,-.052),(.191,.33,.041),.018)
        b.ring('bronze',(hx,1.068,-.085),Z,.038,.023,.064)
        for i in (-1,1):
            for j in (-1,1):b.bolt((hx+i*.066,1.068+j*.13,-.076),NZ,.009)
        for j in range(1 if s==-1 else 2):
            x=hx if s==-1 else hx-.044+j*.088
            b.rod('steel',(x,1.39,-.059),Z,.071,.024,24,.005,.93)
            b.ring('brass',(x,1.39,-.043),Z,.024,.0245,.036)
        b.finish('Schleuse'+('A' if s<0 else 'B')+'23',(.708*s,0,2.6),True)
    m=Model()
    m.rod('steel',(0,0,-.061),Z,.125,.021)
    m.rod('cold',(0,0,-.121),Z,.058,.043)
    m.bolt((0,0,-.151),NZ,.014,'brass')
    m.rod('iron',(-.134,0,-.123),X,.223,.016)
    m.turn('dark',(-.143,0,-.123),X,[(-.115,.018),(-.109,.028),(-.083,.026),(.054,.022),(.065,.025),(.074,.022)],26,.94)
    m.rod('bronze',(-.253,0,-.123),X,.017,.028,24,.003,.83)
    m.finish('Schleusengriff23',(.321,1.068,2.528),True,True)
gate()
# Open-backed notice counter with working guides. All three fronts pull towards the visitor.
def counter():
    c=Model()
    c.box('walnut',(0,.869,.43),(2.416,.062,.859),.008)
    c.box('dark',(0,.82,.424),(2.36,.039,.77),.004)
    c.box('pine',(0,.357,.427),(2.29,.04,.706),.004)
    c.box('dark',(0,.421,.778),(2.316,.782,.043),.007)
    for x in (-1.132,-.378,.378,1.132):
        c.box('walnut',(x,.427,.433),(.048,.831,.729),.004)
        c.box('dark',(x,.445,.069),(.047,.708,.031),.005)
        for z in (.114,.732):c.box('iron',(x,.031,z),(.054,.056,.073),.003)
        for s in (-1,1):
            if abs(x+s*.045)>1.15:continue
            c.box('oak',(x+s*.037,.439,.374),(.026,.039,.622),.002)
    for x in (-.754,0,.754):
        c.box('dark',(x,.091,.38),(.714,.044,.674),.004)
        c.box('oak',(x,.23,.057),(.695,.229,.048),.005)
        for h in (.151,.312):c.box('dark',(x,h,.033),(.604,.014,.006),.002)
        c.box('walnut',(x,.406,.067),(.708,.062,.033),.004)
    c.box('green',(0,.901,.413),(1.43,.004,.634),.001)
    for z in (.108,.712):c.box('bronze',(0,.9033,z),(1.4,.0008,.0018),0)
    c.finish('Schaltertisch23',(-2.87,0,0),True)
    b=Model()
    b.box('walnut',(0,0,0),(.692,.33,.041),.005)
    b.box('dark',(0,-.013,-.024),(.598,.229,.012),.003)
    b.box('oak',(0,-.013,-.031),(.569,.202,.007),.002)
    b.box('pine',(0,-.121,.335),(.679,.021,.63),.002)
    for x in (-.33,.33):
        b.box('oak',(x,-.029,.333),(.024,.201,.625),.0025)
        for y in (.022,-.079):b.screw((x,y,-.021),NZ,.0045)
    b.box('pine',(0,-.029,.637),(.644,.201,.022),.0025)
    b.box('bronze',(0,.038,-.039),(.232,.081,.013),.002)
    b.box('paper',(0,.038,-.047),(.201,.055,.003),.001)
    for s in (-1,1):
        b.rod('bronze',(s*.085,-.067,-.062),Z,.065,.016)
        b.rod('brass',(s*.085,-.067,-.042),Z,.014,.026)
        b.screw((s*.106,.038,-.047),NZ,.005)
    b.rod('brass',(0,-.067,-.093),X,.203,.0145,22,.002,.96)
    b.finish('Schalterlade23',(-2.87,.59,.056),True)
counter()
def fixtures():
    m=Model()
    m.turn('iron',(0,0,0),Y,[(-.126,.04),(-.116,.061),(-.079,.062),(-.057,.05),(-.037,.046),(-.029,.096),(-.003,.101)],32)
    m.turn('green',(0,0,0),Y,[(-.134,.163),(-.113,.159),(-.071,.102),(-.066,.061)],36)
    m.turn('lamp',(0,0,0),Y,[(-.306,.016),(-.291,.048),(-.265,.065),(-.139,.066),(-.121,.052)],32)
    for h in (-.192,-.275):m.hoop('black',(0,h,0),Y,.075,.0035,26,6)
    for k in range(8):
        v=V((cos(tau*k/8),0,sin(tau*k/8)))
        m.curve('iron',[v*r+V((0,h,0)) for r,h in ((.075,-.12),(.076,-.26),(.065,-.288),(.034,-.31),(.012,-.316))],.0034,7)
    m.rod('iron',(0,-.316,0),Y,.012,.02)
    m.finish('Schutzkorb23',(0,2.77,0),True,True)
    b=Model()
    for x in (-.941,.941):
        for z in (-.183,.183):
            b.box('green',(x,.216,z),(.042,.418,.04),.004)
            b.box('black',(x,.022,z),(.07,.034,.069),.004)
        b.box('field',(x,.41,0),(.061,.046,.483),.004)
        b.box('field',(x,.61,.201),(.043,.69,.041),.003)
        b.beam('iron',(x,.4,-.157),(x,.173,.178),.028,.029,.003)
    for j in range(4):
        b.box('oak',(0,.45,-.18+j*.12),(2.395,.044,.112),.006,wear=.82)
        for x in (-.941,.941):b.screw((x,.472,-.18+.12*j),Y,.007)
    for j in range(2):
        b.box('oak',(0,.734+.16*j,.166),(2.397,.144,.04),.006,wear=.81)
        for x in (-.941,.941):b.screw((x,.734+.16*j,.145),NZ,.007)
    b.finish('Sammelbank23',(0,0,-1.62),True)
    # Tilted tracing box with brass register pegs and steel corner locks.
    b=Model()
    b.box('dark',(0,.079,0),(1.34,.153,.796),.014)
    b.box('bronze',(0,.162,0),(1.328,.022,.789),.007)
    b.box('ceramic',(0,.177,0),(1.251,.013,.712),.003)
    b.box('lamp',(0,.184,0),(1.216,.003,.681),.001)
    for x in (-.548,.548):
        for z in (-.304,.304):b.screw((x,.188,z),Y,.01)
    for x,z in [(-.47,.238),(.14,.238),(.448,-.253)]:
        b.rod('brass',(x,.194,z),Y,.026,.0085,16,.0015)
        b.ring('bronze',(x,.188,z),Y,.005,.009,.021)
    b.rod('bronze',(.514,.075,-.42),Z,.083,.05)
    for j in range(12):b.box('gap',(-.31+j*.041,.08,-.398),(.012,.07,.004),.001)
    b.finish('Pauskasten23',(2.86,.905,0),True)
fixtures()
commit('Schleusensatz23')

