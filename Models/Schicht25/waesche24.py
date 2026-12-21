"""Laundry and stores. Wall-mounted fixtures project along local +Z."""
import sys
from pathlib import Path
sys.path.insert(0,str(Path(__file__).parent))
from kit23 import *
newmat('tile','b4b6a2',8)
newmat('patchy','c0bfab',8)
newmat('deep','354940',2)
newmat('dull','4a585c',3)
newmat('wicker','916c43',1)
newmat('straw','b18b5c',1)
newmat('leaf','526433',6)
newmat('tip','888555',6)
newmat('dead','836644',6)
newmat('clay','98563b',8)
newmat('salt','be835b',8)
def wash():
    o=Model()
    o.box('grey',(0,1.255,.012),(2.414,1.086,.024),.003)
    for i in range(16):
        for j in range(7):
            x=(i-7.5)*.15;y=.804+j*.15
            o.box('tile' if (i+j*3)%9 else 'patchy',(x,y,.028),(.147,.147,.011),.002,seg=1)
    o.box('enamelBlue',(0,1.782,.029),(2.421,.032,.029),.005)
    for s in (-1,1):
        x=s*.86
        o.box('deep',(x,.567,.064),(.071,.376,.064),.004)
        o.box('deep',(x,.598,.359),(.061,.053,.653),.004)
        o.beam('deep',(x,.402,.067),(x,.602,.626),.055,.046,.006)
        for y in (.414,.529,.69):o.bolt((x,y,.097),Z,.013)
    # Continuous cement wash trough with enamel bullnose and a central trap.
    o.box('tile',(0,.648,.382),(2.385,.062,.64),.027,seg=3)
    for i in (-1,1):
        o.box('tile',(i*1.17,.746,.382),(.065,.236,.633),.018,seg=3)
        o.box('enamelBlue',(i*1.17,.862,.382),(.068,.023,.634),.009)
        o.box('tile',(0,.746,.382+i*.298),(2.323,.236,.062),.016,seg=3)
        o.box('enamelBlue',(0,.862,.382+i*.298),(2.306,.023,.066),.009)
    o.rod('black',(0,.681,.38),Y,.004,.052,26)
    for j in range(-3,4):o.rod('cold',(.012*j,.684,.38),Z,.098,.0028,8)
    o.ring('steel',(0,.684,.38),Y,.008,.047,.061,26)
    o.curve('dull',[(0,.635,.38),(0,.488,.38),(0,.422,.351),(0,.4,.296),(0,.414,.244),(0,.462,.218),(0,.485,.175),(0,.486,.02)],.036,16)
    o.rod('cold',(0,.486,.021),Z,.042,.093,22)
    for y in (.551,.604):o.rod('iron',(0,y,.38),Y,.026,.057,8)
    o.rod('copper',(0,1.188,.106),X,2.669,.022,18)
    for s in [-1,1]:
        x=s*1.339
        o.curve('copper',[(x-s*.041,1.188,.106),(x,1.188,.106),(x+s*.035,1.209,.106),(x+s*.043,1.258,.106),(x+s*.043,2.999,.106)],.022,14)
        o.rod('iron',(x+s*.043,2.977,.106),Y,.046,.084,22)
        for y in (1.479,2.575):
            o.ring('iron',(x+s*.043,y,.106),Y,.043,.021,.032,20)
            o.rod('cold',(x+s*.043,y,.043),Z,.086,.013,16)
            o.rod('iron',(x+s*.043,y,.012),Z,.024,.041,18)
    for x in (-.753,0,.753):
        o.rod('bronze',(x,1.188,.105),X,.117,.037,16)
        o.rod('bronze',(x,1.188,.181),Z,.159,.028,16)
        o.rod('brass',(x,1.188,.218),Z,.048,.042,6)
        o.rod('bronze',(x,1.233,.21),Y,.103,.021,16)
        o.rod('ceramic',(x,1.298,.21),X,.163,.012,16,.003)
        for s in (-1,1):o.rod('brass',(x+.074*s,1.298,.21),X,.023,.018,16,.003)
        o.curve('bronze',[(x,1.188,.23),(x,1.188,.329),(x,1.173,.366),(x,1.137,.389),(x,1.086,.39)],.019,16)
        o.ring('brass',(x,1.086,.39),Y,.042,.014,.026,16)
        o.rod('gap',(x,1.068,.39),Y,.006,.014,14)
        for s in [-1,1]:
            o.ring('brass',(x+s*.097,1.188,.106),X,.026,.021,.029,16)
        o.rod('dull',(x,1.188,.061),Z,.061,.014,12)
        o.rod('dull',(x,1.188,.047),Z,.026,.049,16)
    o.box('enamel',(0,1.504,.061),(.779,.19,.053),.008)
    o.box('milk',(0,1.504,.091),(.747,.162,.01),.003)
    for s in [-1,1]:o.screw((s*.344,1.504,.098),Z,.008)
    o.box('ceramic',(-.357,.906,.693),(.132,.061,.071),.02,seg=4)
    o.finish('Waschrinne24',(0,0,0),True)
    o=Model()
    for x in (-.762,.762):o.box('dark',(x,.018,0),(.085,.036,.659),.005)
    for i in range(8):
        z=(i-3.5)*.081
        o.box(['end','oak','walnut'][i%3],(0,.05,z),(2.21,.028,.074),.005)
        for x in (-.762,.762):o.screw((x,.065,z),Y,.005)
    o.finish('Waschrost24',(0,0,1.13),True)
wash()
def wringer():
    # Crank and rollers are separate on their real axes. Towels are fed from the front.
    o=Model()
    for x in (-.579,.579):
        for z in (-.223,.223):
            o.beam('deep',(x,.791,z*.61),(x,.028,z*1.204),.065,.054,.006)
            o.box('iron',(x,.03,z*1.202),(.108,.059,.093),.006)
        o.box('green',(x,.372,0),(.048,.038,.397),.004)
        o.box('deep',(x,.726,0),(.072,.093,.526),.004)
        o.box('deep',(x,1.091,-.064),(.071,.657,.286),.027,seg=4)
        o.box('greenGrey',(x,1.115,-.064),(.08,.321,.157),.022,seg=3)
        for y in (.995,1.203):o.rod('black',(x,y,-.066),X,.099,.063,22,.006)
        o.rod('cold',(x,1.451,-.064),Y,.173,.018,16)
        o.rod('black',(x,1.419,-.064),Y,.046,.039,6)
        o.rod('dark',(x,1.548,-.064),Z,.28,.018,16,.003)
        for z in [-.201,.071]:o.rod('brass',(x,1.548,z),Z,.029,.022,14,.002)
    o.rod('iron',(0,.331,-.074),X,1.192,.028,16)
    o.box('deep',(0,1.378,-.068),(1.159,.088,.137),.008)
    o.box('walnut',(0,.798,0),(1.387,.058,.667),.007)
    for i in range(4):o.box('pine' if i%2 else 'oak',(0,1.01,.176+i*.107),(1.098,.041,.105),.003)
    for x in (-.49,.49):o.beam('green',(x,.807,.167),(x,.993,.47),.037,.041,.003)
    o.box('brass',(0,1.379,.006),(.513,.071,.013),.003)
    for x in (-.239,.239):o.screw((x,1.379,.014),Z,.006)
    o.finish('Mangel24',(0,0,-1.23),True)
    o=Model()
    o.rod('pine',(0,0,0),X,1.057,.101,34,.006,.42)
    for s in (-1,1):
        o.rod('iron',(s*.539,0,0),X,.025,.089,24,.004)
        o.rod('cold',(s*.586,0,0),X,.095,.028,16,.003)
    o.finish('Walze24',(0,.995,-1.296),True,True)
    o=Model()
    o.rod('iron',(.041,0,0),X,.103,.057,20,.003)
    o.rod('steel',(.074,0,0),X,.046,.024,6)
    o.ring('iron',(.041,0,0),X,.032,.211,.238,46,.005)
    for i in range(6):
        a=tau*i/6
        o.beam('deep',(.041,.045*cos(a),.045*sin(a)),(.041,.216*cos(a),.216*sin(a)),.03,.024,.004)
    o.rod('brass',(.112,0,.224),X,.131,.011,14)
    o.rod('walnut',(.142,0,.224),X,.114,.023,16,.005,.83)
    o.finish('Mangelkurbel24',(.622,.995,-1.296),True)
    o=Model()
    def linen(u,v):
        q=max(v-.63,0)*4.245
        return (.638*(.5-u),1.100-.048*(1-cos(min(1,v/.36)*pi*.5))-.315*(q-sin(q))+.006*sin(22*u+7*v)*min(v*3,1),-.068+.914*min(v,.63)+.198*sin(q)+.012*sin(15*u)*v)
    patch(o,'gauze',linen,24,39,.648,1.047,.003)
    for t in (.13,.154,.89):seam(o,'tape',lambda v:V(linen(t,v))+V((0,.0014,.0014)),.0025,39)
    o.finish('Mangeltuch24',(0,0,-1.23),False,True)

def basket():
    o=Model()
    # Broad bands crossing narrow uprights in a tapered cane basket.
    o.box('wicker',(0,.022,0),(.483,.04,.282),.014,seg=3)
    o.turn('wicker',(0,.034,0),Y,[(0,.08),(.008,.113)],20)
    def p(a,h,run):
        def power(t):return math.copysign(abs(t)**.693,t)
        return V(((.261+h*.264+run)*power(cos(a)),h,(.165+h*.18+run)*power(sin(a))))
    for j in range(32):
        a=j*tau/32
        o.curve('wicker',[p(a,h,.002) for h in [.024,.12,.249,.391]],.006,6)
    for j in range(21):
        h=.036+j*.017
        o.curve('straw' if j%3 else 'wicker',[p(k*tau/64,h,.005*cos(k*pi/2+j*pi)) for k in range(64)],.009,6,True,.078)
    for h in (.023,.381,.394):o.curve('walnut',[p(t*tau/48,h,.002) for t in range(48)],.013,8,True,.3)
    for s in [-1,1]:
        o.curve('wicker',[(s*(.343+.029*sin(pi*j/16)),.388+.058*sin(pi*j/16),.09*cos(pi*j/16)) for j in range(17)],.011,8)
    o.finish('Waeschekorb24',(2,0,0),True,True)
def clothes():
    o=Model()
    for s in [-1,1]:
        o.box('iron',(1.379*s,0,.012),(.094,.2,.024),.004)
        o.rod('cold',(1.379*s,0,.331),Z,.643,.014,14)
        o.beam('iron',(1.379*s,-.084,.019),(1.379*s,-.008,.314),.024,.018,.002)
        for i in [-1,1]:o.bolt((s*1.379,.076*i,.023),Z,.01)
    def rope(u):return -.044*(1-(u/1.38)**2)
    o.curve('linen',[(j*.069,rope(j*.069),.552) for j in range(-20,21)],.006,8)
    for k,(x,w,h,mat) in enumerate([(-.934,.584,.74,'canvas'),(-.25,.592,1.276,'gauze'),(.416,.468,.796,'thread'),(1.027,.426,1.134,'linen')]):
        def towel(u,v):
            a=x+w*(.5-u)
            return (a+.027*sin(v*4+u*2)*v,rope(a)-.01-h*v+.023*v*sin(4*u+k),.559+(.015*sin(23*u+k+2*v)+.025*cos(9*u+3*v))*(.2+.839*v)+.032*v)
        patch(o,mat,towel,26,23,w,h,.002)
        for q in (.89,.907):seam(o,'tape' if k%2 else 'old',lambda u:V(towel(u,q))+V((0,0,.0007)),.0024,35)
        for a in (x-w*.406,x+w*.406):
            o.box('pine',(a,rope(a),.563),(.021,.085,.023),.004,rot('Z',.113))
            o.rod('iron',(a,rope(a)+.002,.574),Z,.008,.008,10)
    o.finish('Trockenleine24',(0,2.273,1.774),False,True)
newmat('old','ad8a68',6)
wringer()
basket()
clothes()
def plant():
    # A thin, tired aspidistra brought down from the office above.
    o=Model()
    o.turn('clay',(0,0,0),Y,[(0,.072),(.009,.109),(.018,.119),(.029,.121),(.032,.114),(.009,.091)],36,.33,True)
    o.turn('clay',(0,0,0),Y,[(.008,.067),(.012,.071),(.136,.097),(.142,.106),(.171,.106),(.175,.099),(.175,.089),(.029,.062)],36,.37,True)
    o.rod('mulch',(0,.152,0),Y,.02,.092,36)
    o.hoop('salt',(0,.17,0),Y,.104,.0035,36,6)
    for j in range(13):
        a=j*2.399
        ray=V((cos(a),0,sin(a))); side=V((-sin(a),0,cos(a)))
        tall=.169+.06*(j%3);lean=.109+.019*(j%4)
        origin=ray*(.032+(.013 if j%2 else 0))+V((0,.158,0))
        mid=origin+ray*lean*.343+V((0,tall*.579,0))
        o.curve('leaf',[origin,origin+V((0,.064,0)),mid],.0023,6)
        def fn(u,v):
            spine=mid+ray*(lean*v*(1+.29*v))+V((0,tall*(v-.758*v*v)-(.212 if j%4==0 else .058)*v*v*v,0))
            width=.002+.031*sin(v*pi)**.86
            return spine+side*(width*(2*u-1))+V((0,(.006+.002*sin(17*v))*abs(2*u-1)*sin(v*pi),0))
        patch(o,'dead' if j%4==0 else 'tip' if j%3==0 else 'leaf',fn,4,18,.064,tall,.0007)
        seam(o,'tip',lambda v:V(fn(.5,v))+V((0,.0004,0)),.00076,15,5)
    o.finish('Schusterpalme24',(2,1.14,0),False,True)
def linenrack():
    o=Model()
    for x in (-.94,.94):
        for z in (-.245,.245):
            o.box('walnut',(x,1.025,z),(.066,2.035,.059),.005)
            o.box('iron',(x,.044,z),(.069,.088,.063),.004)
        for h in (.18,.614,1.048,1.482,1.916):
            o.box('walnut',(x,h-.04,0),(.066,.06,.487),.003)
            o.bolt((x,h-.044,.28),Z,.009)
        o.beam('iron',(x,.188,-.277),(-x,1.948,-.277),.037,.014,.002)
    for h in (.18,.614,1.048,1.482,1.916):
        for j in range(4):o.box(['pine','oak'][j%2],(0,h,(j-1.5)*.136),(1.813,.041,.134),.003)
        o.box('oak',(0,h-.028,.263),(1.816,.066,.028),.002)
        o.box('bronze',(0,h-.028,.281),(.331,.059,.009),.002)
        o.box('paper',(0,h-.028,.286),(.305,.045,.003),.001)
        for x in (-.153,.153):o.screw((x,h-.027,.286),Z,.005)
    o.finish('Leinenregal24',(-2.688,0,0),True)
    o=Model()
    for i in range(3):
        h=.027+i*.055
        o.box('linen' if i!=1 else 'canvas',(.004*i,h,.006*i),(.53,.055,.393),.023,rot('Y',.019*i),.093,4)
        o.rod('old',(0,h,.195+.006*i),X,.511,.014,14,.002,.21)
        for s in (-1,1):
            o.box('thread',(s*.21,h,.206+.006*i),(.022,.035,.01),.003)
    for s in (-1,1):
        for h in (.003,.165):o.box('tape',(s*.159,h,0),(.024,.005,.433),.002)
        for z in (-.214,.214):o.box('tape',(s*.159,.082,z),(.024,.167,.006),.002)
    o.box('kraft',(.012,.086,.211),(.215,.096,.008),.003,rot('Z',.063))
    o.finish('Leinenpaket24',(-2.585,.202,0),False,True)
plant()
linenrack()
commit('Wirtschaft24')
