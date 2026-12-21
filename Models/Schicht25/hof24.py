"""Original modular boiler yard at first light and fitted stair ironwork.
All game lengths are metres. The courtyard local origin is the top step."""
from pathlib import Path
import sys,math
sys.path.insert(0,str(Path(__file__).parent))
from kit23 import *
from random import uniform as ran
random.seed(31842)
for id,h,k in [
 ('asphalt','544f48',7),('quartz','837765',7),('frost','847b6c',7),('blacktop','413e39',7),
 ('soot','363736',7),('faceBrick','855340',7),('spall','674937',7),('lightBrick','9d6953',7),
 ('gutter','4b5456',3),('pane','434b4c',8),('night','242d2d',8),('shine','676861',8),
 ('lampOn','f7bd78',10),('lath','675742',1),('pale','b5b39a',8),('post','544836',1),
 ('bark','463e33',7),('branch','453e35',7),('wither','82704a',7),('shoot','72724b',7),
 ('hedge','484b37',7),('wire','393833',3),('enamelD','34514e',2),
 ('damp','474840',7),('mortar','867666',7),('ash','a6a18b',7)
]:newmat(id,h,k)
def inside():
    o=Model()
    for s in (-1,1):
        x=s*.651
        # Wall saddles. A bent rail rises by exactly the total step rise.
        h=lambda z:1.04+min(1.65,max(0.,(z-.121)*.15/.33))
        path=[(x+s*.094,1.04,-.006),(x+.018*s,1.04,-.006),(x,1.04,.024),
              (x,1.04,.095),(x,1.055,.16),(x,2.669,3.713),(x,2.69,3.8),
              (x,2.69,4.117),(x+s*.013,2.69,4.15),(x+s*.093,2.69,4.15)]
        o.curve('green',path,.024,12,False,.71)
        for z in [.176,1.498,2.814,4.073]:
            y=h(z)
            o.ring('iron',(x,y,z),(0,.414,.91) if z<4 else Z,.032,.024,.029,18)
            o.rod('iron',(x,y-.068,z),Y,.104,.012,16)
            o.rod('steel',(x+.052*s,y-.119,z),X,.122,.014,16)
            o.rod('iron',(x+.089*s,y-.119,z),X,.021,.051,22)
            for sign in (-1,1):o.bolt((x+.08*s,y-.119+sign*.036,z),(-s,0,0),.006)
    o.finish('Treppengriff24',(0,0,-6),True,True)
    o=Model()
    for side in (-1,1):
        for j in range(3):
            x=side*(.81+.158*j);y=2.607
            radius=[.032,.049,.043][j]
            o.rod(['iron','green','slate'][j],(x,y,5.411),Z,10.659,radius,18)
            for z in [.389,2.065,4.274,6.216,8.35,10.343]:
                o.ring('iron',(x,y,z),Z,.052,radius,radius+.013,16)
                o.rod('steel',(x,y+.088,z),Y,.126,.008,12)
                o.rod('bronze',(x,y-.049,z),Y,.016,.011,10)
            for z in [1.01+j*.28,5.17+j*.258,9.418+j*.196]:
                o.ring('cold',(x,y,z),Z,.097,radius-.003,radius+.006,18)
                for off in (-.039,.039):
                    o.ring('slate',(x,y,z+off),Z,.022,radius+.003,radius+.016,16)
        for z in [.389,2.065,4.274,6.216,8.35,10.343]:
            o.box('iron',(side*.97,2.781,z),(.511,.026,.067),.003)
    o.finish('Schleusenleitung24',(0,0,-16),True,True)

def boundary():
    # A reusable panel with the posts' wire ties actually meeting the horizontal wires.
    o=Model()
    for i in range(2):
        x=2.72*i
        o.box('post',(x,1.126,0),(.116,2.452,.126),.007)
        o.box('gutter',(x,2.358,0),(.128,.022,.14),.003)
        o.box('iron',(x,.234,0),(.126,.486,.134),.004)
        for y in (.16,.35):o.bolt((x,y,-.066),NZ,.012,'iron')
    for h in (.246,.514,.764,1.016,1.27,1.528,1.786,2.037,2.251):
        o.curve('wire',[(2.72*t/9,h-.042*sin(pi*t/9),-.066)for t in range(10)],.0053,6)
        for x in (0,2.72):
            o.curve('cold',[(x-.029,h,-.054),(x-.013,h,-.077),(x+.013,h-.004,-.077),(x+.027,h,-.057)],.0041,6)
    for k in range(1,13):
        x=2.72*k/13
        o.rod('wire',(x,1.25-.042*sin(pi*k/13),-.063),Y,2.032,.0029,5,.00032)
    o.finish('Drahtfeld24',(-5,0,0))
    o=Model()
    for s in (-1,1):
        x=s*.52
        o.box('enamelD',(x,.986,0),(.052,1.892,.061),.005)
        o.box('iron',(x,1.963,0),(.064,.061,.071),.004)
    for i in range(-5,6):
        x=i*.088
        o.rod('iron',(x,1.008,0),Y,1.851,.011,12)
        o.rod('cold',(x,1.914,0),Y,.026,.017,12)
    for y in (.226,1.732,1.83):
        o.box('enamelD',(0,y,-.02),(1.034,.061,.042),.004)
        for s in (-1,1):o.bolt((s*.458,y,-.04),NZ,.008)
    o.beam('iron',(-.49,.267,.032),(.488,1.705,.032),.041,.039,.003)
    o.box('iron',(.489,1.072,-.033),(.109,.201,.061),.01)
    o.curve('cold',[(.507,1.11,-.046),(.506,1.11,-.11),(.482,1.11,-.13),(.36,1.11,-.13)],.013,10)
    for y in (.331,1.68):o.rod('bronze',(-.543,y,.031),Y,.118,.023,16,.003)
    o.finish('Gartentor24',(0,0,0),True)
    # Dressed oak poles, porcelain bell insulators, two lines with the same sag.
    o=Model()
    o.turn('post',(0,0,0),Y,[(-.142,.155),(.102,.15),(2.4,.121),(5.319,.093),(5.417,.087)],18)
    o.box('lath',(0,4.906,-.128),(2.01,.167,.112),.012)
    o.box('gutter',(0,5.422,0),(.2,.039,.2),.004)
    for x in (-.821,-.385,.385,.821):
        o.rod('iron',(x,5.06,-.13),Y,.362,.024,12)
        o.turn('pale',(x,5.194,-.13),Y,[(-.12,.071),(-.107,.076),(-.044,.051),(-.041,.074),(-.02,.068),
            (.031,.051),(.05,.041),(.074,.042),(.077,.058),(.093,.054),(.11,.032)],18,.057)
    for s in (-1,1):
        o.beam('iron',(s*.659,4.846,-.124),(0,4.323,-.125),.035,.035)
        o.bolt((s*.612,4.906,-.188),NZ,.019)
    for y in (.24,.593,4.3,4.401,5.242):
        o.rod('iron',(0,y,0),Y,.042,.159-y*.0111,16,.003)
    for j in range(8):
        s=-1 if j%2 else 1
        o.rod('iron',(s*.169,1.773+j*.28,0),X,.203,.013,12)
    o.finish('Freileitung24',(4,0,0),True,True)
    o=Model()
    for k,x in enumerate((-.821,-.385,.385,.821)):
        sag=.628+.071*k
        o.curve('wire',[(x+14*t/32,5.256-sag*(1-(2*t/32-1)**2),-.14)for t in range(33)],.009,7)
    o.finish('Kabelhang24',(4,0,0))

def mill():
    # Retired boiler building with a pitched roof, set-back bays and small-pane iron windows.
    o=Model()
    o.box('spall',(0,2.008,.239),(10.67,4.095,.512),.004)
    for x in (-5.285,-2.636,0,2.636,5.285):
        o.box('faceBrick',(x,2.135,-.089),(.429,4.286,.162),.009)
        for h in (.169,.516,3.707,4.04):
            o.box('lightBrick',(x,h,-.138),(.495,.132,.179),.005)
    for x in (-3.972,-1.318,1.318,3.972):
        o.box('soot',(x,2.145,-.038),(1.976,2.517,.058),.006)
        for y in (1.002,3.392):
            o.box('mortar',(x,y,-.088),(2.11,.087,.169),.005)
        for j in range(5):
            for i in range(4):
                if random.random()>.952:continue
                xx=x+(i-1.5)*.454;yy=1.296+j*.449
                kind=random.choice(['night','pane','pane','shine']) if x<0 else random.choice(['night','night','pane'])
                if x>3 and j==2 and i==1:kind='lampOn'
                o.box(kind,(xx,yy,-.075),(.429,.418,.016),0)
        for i in range(5):o.box('iron',(x+(i-2)*.454,2.161,-.091),(.024,2.35,.04),.001)
        for i in range(6):o.box('iron',(x,1.071+i*.449,-.091),(1.843,.035,.041),.001)
        for i in range(9):o.box('lightBrick',(x+(i-4)*.231,3.521+.08*cos((i-4)*.36),-.049),(.218,.155,.091),.004,rot('Z',.069*(4-i)))
        for k in range(23):
            xx=x+random.randint(-4,4)*.224
            yy=random.choice([.215,.31,.405,.5,.595,.69,.785,3.761,3.856])
            o.box(random.choice(['faceBrick','lightBrick','spall']),(xx+(.057 if yy<.5 else 0),yy,-.02-ran(.001,.009)),(.215,.087,.019),.002)
    o.box('blacktop',(0,.136,-.039),(10.706,.339,.229),.007)
    for h in (3.988,4.054,4.237):o.box('faceBrick',(0,h,-.079),(10.748,.057,.284),.004)
    o.box('gutter',(0,4.153,-.193),(10.77,.124,.134),.012)
    o.box('soot',(0,4.889,2.33),(10.949,.167,5.431),.011,rot('X',-.249))
    for j in range(-14,15):o.box('gutter',(j*.381,4.986,2.33),(.028,.038,5.42),.004,rot('X',-.249))
    o.box('gutter',(0,5.603,4.955),(10.918,.128,.116),.021)
    for s in (-1,1):
        o.box('spall',(s*5.204,2.102,2.587),(.318,4.219,5.18),.007)
        o.curve('gutter',[(s*4.93,4.164,-.231),(s*4.93,3.857,-.236),(s*4.93,.428,-.238),(s*4.93,.242,-.409)],.067,10)
        for y in [.536,1.731,3.182]:
            o.rod('iron',(s*4.93,y,-.238),Y,.056,.079,12,.003)
    o.finish('Kesselhaus24',(0,0,9),False)
    o=Model()
    o.turn('spall',(0,0,0),Y,[(0,1.006),(1.23,.99),(1.436,.832),(11.79,.477),(12.064,.49),(12.116,.544),(12.348,.539)],40)
    for i in range(13):
        y=1.6+i*.838
        o.rod('soot',(0,y,0),Y,.063,.844-.034*i,32,.003)
    for y,r in [(1.372,.985),(11.817,.531),(12.25,.573),(12.396,.568)]:o.rod('faceBrick',(0,y,0),Y,.137,r,36,.002)
    for x in [-.181,.181]:o.beam('iron',(x,1,-1.095),(x,12.39,-.583),.03,.026)
    for j in range(37):o.rod('iron',(0,1.326+j*.305,-1.082+j*.01367),X,.422,.014,9)
    o.finish('Schlot24',(-2.861,0,12),False,True)
def birches():
    # Mature April roadside trees. Branch radii decrease with each fork.
    for index in range(2):
        o=Model()
        def fork(origin,axis,length,r,gen):
            d=V(axis).normalized()
            a=V(origin)
            b=a+d*(length*.42)+V((ran(-.088,.088),ran(-.045,.055),ran(-.085,.085)))*length
            c=a+d*length
            m='bark' if gen>=3 else 'branch'
            n=max(5,gen*2)
            o.tube(m,a,b,r,n,0,.044,r2=r*.91)
            o.tube(m,b-d*(r*.54),c,r*.936,n,0,.044,r2=r*.68)
            if gen==0:return
            phase=ran(.1,tau)
            for j in range(3 if gen>=3 else 2):
                lean=.47 if j==0 else .95
                p=tau*j/3+phase
                v=V((lean*cos(p),ran(.033,.673),lean*sin(p)))+d*ran(.733,1.176)
                fork(c-d*.007 if j!=2 else b,v,length*ran(.55,.776),r*(.73 if j==0 else .522),gen-1)
        fork((0,-.17,0),(.044+.034*index,1,-.027),2.37+.36*index,.187,5)
        for j in range(6):
            a=tau*j/6
            o.tube('bark',(0,.571,0),(.52*cos(a),-.021,.52*sin(a)),.078,9,0,.01,r2=.041)
        o.finish('Hofbaum24'+str(index),(index*4-7,0,15),False,True)
    o=Model()
    for i in range(43):
        x,z=ran(-.43,.43),ran(-.18,.18)
        dx,dz=ran(-.081,.081),ran(-.057,.069);h=ran(.094,.406)
        o.tube(random.choice(['shoot','wither','hedge']),(x,-.018,z),(x+dx,h,z+dz),ran(.0036,.0077),5,0,.03,r2=.0012)
        if i%4==0:o.tube('wither',(x+dx,h,z+dz),(x+1.23*dx,h+.038,z+1.23*dz),.008,5,0,.04,r2=.003)
    o.finish('Gras24',(-2,0,-1),False)
def yard():
    o=Model()
    o.box('asphalt',(0,-.132,12.541),(56,.206,25.64),.012)
    for i in range(-2,3):
        for j in range(15):
            x=i*1.059+.192;z=.641+j*1.858
            if j>8 or i==-2 and j>1 or i==2 and j>1:continue
            o.box(random.choice(['quartz','frost','quartz','mortar']),(x,-.038-ran(.001,.009),z),(1.054,.078,1.851),.009,rot('Y',ran(-.0014,.0014)))
    for i in range(54):
        x=ran(-5,5);z=ran(.437,9.3)
        if abs(x-.192)<1.76:continue
        d=ran(.037,.184)
        o.box(random.choice(['spall','faceBrick','slag24','ash']),(x,-.017,z),(d,.476*d,.692*d),.006,rot('Y',ran(0,6))@rot('X',ran(-.32,.19)),.39,1)
    o.finish('Hofplatten24',(0,0,0),False)
    o=Model()
    # Discarded child's shoe. An empty heel and loose lace, rather than a solid shoe-shaped block.
    sections(o,'rubber',[(.005,.046,.09,0,-.022),(.009,.051,.098,0,-.023),(.018,.051,.098,0,-.023)],30)
    sections(o,'saddle',[(.017,.05,.097,0,-.023),(.025,.051,.096,0,-.023),(.039,.049,.093,0,-.022),(.052,.046,.081,0,-.013),(.066,.04,.055,0,.005),(.073,.037,.048,0,.011)],32)
    sections(o,'shadowHide',[(.071,.035,.045,0,.011),(.094,.035,.046,0,.012),(.111,.036,.047,0,.013)],26)
    def heel(x,y,z,a,j):return x,y-.027*max(0,sin(a))**2,z
    sections(o,'saddle',[(.059,.038,.057,0,.011),(.086,.042,.054,0,.012),(.112,.04,.052,0,.013),(.115,.037,.048,0,.013)],30,heel)
    sections(o,'gap',[(.112,.032,.044,0,.013),(.116,.033,.044,0,.013)],28,heel)
    for i in range(4):
        h=.056+.009*i;z=-.067+.0087*i
        o.curve('linen',[(-.022,h,z),(.004,h+.006,z-.007),(.025,h+.002,z)],.00169,6)
    o.curve('linen',[(.024,.084,-.044),(.049,.08,-.061),(.071,.018,-.068),(.109,.006,-.074),(.146,.004,-.043)],.0018,6)
    o.finish('Kinderschuh24',(1,0,1.1),False,True)
newmat('slag24','383834',7)
newmat('saddle','5b402c',9)
newmat('shadowHide','211d1a',9)
inside()
boundary()
mill()
birches()
yard()
commit('Morgenhof24')
