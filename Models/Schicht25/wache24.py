"""Fictional gatekeeper. Joint-local metre geometry for the existing Unity patrol.
Front -Z. The head, arms and boots keep their existing animation pivots.
No insignia. The strap carries the second register in a dispatch bag."""
import sys,math
from pathlib import Path
sys.path.insert(0,str(Path(__file__).parent))
from kit23 import *
from math import sqrt,exp
for k,color,f in [
 ('serge','383d3a',6),('lapel','313631',6),('under','292c2b',6),
 ('cuff','434641',6),('sewn','505348',6),('seam','212423',6),('braid','76715e',6),
 ('flannel','9e9980',6),('starched','c5b999',6),('clothTie','24201d',6),
 ('trouser','41423b',6),('pantFold','34372f',6),('felt','303632',6),
 ('band','202321',6),('hide','3b3026',9),('welt','4b392c',9),('saddle','5b402c',9),
 ('wax','272321',9),('glove','493931',9),('mitt','3d302a',9),('knuckle','5b4639',9),
 ('oxideBrass','978567',4),('buck','928675',3),('shine','50473a',9),
 ('beard','584437',7),('skin','946850',11),('tip','906048',11),('lips','56362d',11),
 ('shade','322721',7),('orbit','49382b',7),('hair','2c241e',7),('brow','302821',7),
 ('capShadow','181b19',6),('shadowHide','211d1a',9)
]:newmat(k,color,f)

def blend(a,b,t): return a+(b-a)*t
def sat(x):return min(1.,max(0.,x))
def g(x,mu,s):return exp(-((x-mu)/s)**2)
def sample(prof,y):
    i=1
    while i<len(prof)-1 and prof[i][0]<y:i+=1
    a,b=prof[i-1:i+1]
    t=sat((y-a[0])/(b[0]-a[0]))
    return [blend(x,z,t) for x,z in zip(a[1:],b[1:])]
def densify(rows,n):
    out=[]
    for a,b in zip(rows,rows[1:]):
        for i in range(n):out.append(tuple(blend(x,y,i/n) for x,y in zip(a,b)))
    return out+[rows[-1]]
def shell(o,name,p,n,warp=None):
    sections(o,name,p,n,warp,.025)
def fin(o,id,p):
    return o.finish(id,p,False,True)
def dart(o,m,fn,t=.0011):
    seam(o,m,fn,t,18,6)
def dome(o,x,y,z,r=.008,m='buck'):
    o.turn(m,(x,y,z),NZ,[(-.003,r*.78),(0,r),(.002,r),(.0045,r*.84),(.0058,r*.45)],14,.115)
def pearl(o,m,c,r):
    sections(o,m,[(h*r[1],sqrt(1-h*h)*r[0],sqrt(1-h*h)*r[2]) for h in (-.99,-.84,-.58,-.26,0,.26,.58,.84,.99)],16,origin=c)
# Anatomical cross-sections, slightly forward at the breast. The hem drapes over the pelvis.
body=[
 (.752,.195,.145,0,.025),(.759,.201,.147,0,.024),(.831,.197,.144,0,.016),
 (.931,.184,.128,0,.006),(.998,.167,.119,0,.007),(1.066,.153,.11,0,.005),
 (1.116,.153,.112,0,.002),(1.135,.162,.123,0,-.001),(1.151,.157,.117,0,-.001),
 (1.211,.169,.123,0,-.002),(1.303,.191,.132,0,-.009),(1.362,.2,.129,0,-.014),
 (1.414,.218,.116,0,-.011),(1.441,.213,.108,0,-.008),(1.468,.179,.093,0,-.006),
 (1.49,.117,.088,0,-.009),(1.508,.081,.072,0,-.011)]
def front(x,y,off=0):
    rx,rz,cx,cz=sample(body,y)
    return cz-rz*sqrt(max(.02,1-((x-cx)/rx)**2))-off
def tailor():
    o=Model()
    def drape(x,y,z,a,j):
        q=g(y,.811,.211);w=g(y,1.173,.107)
        fl=(.0045*q+.0028*w)*sin(11*a+y*4)+.003*q*sin(17*a-y*7)
        fl+=.0049*w*cos(4*a+68*y+3*sin(a))+.0036*g(y,1.275,.114)*sin(8*a+27*y)*abs(cos(a))
        fl-=.0058*g(abs(x),.086,.026)*g(y,1.196,.113)
        return x+fl*cos(a),y+q*(.008*sin(3*a)-.017*cos(a))-.006*w*cos(4*a),z-fl*sin(a)
    shell(o,'serge',densify(body,3),56,drape)
    def hem(u,v):
        a=tau*u
        x,y,z=drape(.199*cos(a),.757+v*.013,.025-.146*sin(a),a,0)
        return x+.002*cos(a),y,z-.002*sin(a)
    patch(o,'lapel',hem,54,1,1.172,.013,.002)
    # Back shaping and shoulder yoke.
    def back(x,y,off):
        rx,rz,_,cz=sample(body,y)
        return (x,y,cz+rz*sqrt(max(.015,1-(x/rx)**2))+off)
    for s in [-1,1]:
        dart(o,'seam',lambda t:back(s*(.087+.053*t+.006*sin(6*t)),.791+t*.634,.0039),.00165)
        dart(o,'sewn',lambda t:back(s*(.083+.053*t+.006*sin(6*t)),.791+t*.634,.0036),.001)
    dart(o,'seam',lambda t:back(0,.778+t*.655,.003),.0014)
    dart(o,'seam',lambda t:back(.357*(t-.5),1.409+.038*abs(t-.5),.004),.00165)
    # Shirt, set-in collar and a four-in-hand knot under the lapels.
    def bib(u,v):
        y=1.332+v*.169
        x=(.5-u)*(.027+.132*v)
        return (x,y,front(x,y,.007))
    patch(o,'flannel',bib,10,9,.137,.162,.004)
    def tie(u,v):
        y=1.308+.139*v;x=(.5-u)*(.023+.009*v)+.002
        return x,y,front(x,y,.013+.004*v+.0015*sin(u*tau*2))
    patch(o,'clothTie',tie,8,10,.03,.14,.003)
    shell(o,'clothTie',[(1.421,.009,.009,0,-.132),(1.435,.016,.014,0,-.134),(1.464,.024,.015,0,-.121),(1.477,.016,.013,0,-.111)],20)
    shell(o,'flannel',[(1.466,.075,.069,0,-.012),(1.492,.077,.077,0,-.012),(1.51,.074,.075,0,-.01),(1.523,.069,.069,0,-.009)],36,lambda x,y,z,a,j:(x,y-.025*max(0,sin(a))**3,z))
    # Broad collar roll and two notched, curved lapels. Follow the chest instead of bridging across it.
    shell(o,'lapel',[(1.472,.119,.078,0,.018),(1.495,.108,.073,0,.023),(1.531,.093,.069,0,.027),(1.542,.087,.063,0,.025)],38)
    for s in [-1,1]:
        def white(u,v):
            x=s*blend(.03-.024*v,.042+.024*v,u)
            y=1.407+.075*v+.026*u
            return x,y,front(x,y,.021+.005*sin(pi*u))
        patch(o,'starched',white,5,9,.042,.083,.00093)
        def lap(u,v):
            x=s*blend(.002+.059*v,.023+.11*v,u)
            y=1.272+.185*v-.031*u*v+(.016 if s==-1 else 0)
            return x,y,front(x,y,.015+.009*u+.006*sin(pi*u))
        patch(o,'lapel',lap,8,16,.061,.17,.0014)
        dart(o,'sewn',lambda t:lap(.965,t),.00091)
        dart(o,'under',lambda t:lap(.012,t),.00185)
        def collar(u,v):
            x=s*blend(.058+.005*v,.131-.034*v,u)
            y=1.421+.072*v+.014*u+.006*sin(pi*v)
            return x,y,front(x,min(1.48,y),.022+.006*u+.006*sin(pi*v))+.35*max(0,y-1.48)
        patch(o,'under',collar,9,10,.064,.086,.002)
        dart(o,'sewn',lambda t:collar(.96,t),.001)
        # Buttoned epaulette without badges.
        def shoulder(u,v):
            x=s*(.084+v*.121)
            y=1.506-.036*v-.012*v*v-.008*(2*u-1)**2
            return x,y,-.066+.069*u+.027*v
        patch(o,'lapel',shoulder,5,11,.067,.124,.006)
        for u in (.046,.958):dart(o,'sewn',lambda v:shoulder(u,v),.0012)
        o.rod('buck',(s*.103,1.505,-.026),Y,.007,.0085,16,.0015,.08)
        for y,cx,w,h in [(1.282,.104,.101,.137),(.955,.117,.107,.116)]:
            def pocket(u,v):
                x=s*(cx+w*(u-.5)*(1-.105*max(0,1-v*5)))
                yy=y+h*(v-.5)+.011*(u-.5)+.004*abs(2*u-1)
                return x,yy,front(x,yy,.009+.003*cos(tau*u)+.0036*sin(pi*v))
            patch(o,'serge',pocket,12,10,w,h,.004)
            for u in (.035,.44,.55,.965):dart(o,'seam',lambda t:pocket(u,t),.00082)
            dart(o,'seam',lambda t:pocket(t,.013),.0011)
            def flap(u,v):
                x=s*(cx+w*1.092*(u-.5))
                yy=y+.5*h-.034+.043*v+.012*(u-.5)-.011*(1-abs(2*u-1))*(1-v)
                return x,yy,front(x,yy,.019+.003*(1-v))
            patch(o,'lapel',flap,12,4,w,.045,.003)
            dart(o,'sewn',lambda t:flap(t,.075),.00086)
            dome(o,*flap(.5,.318),.0062)
    def fly(t):
        y=.768+.57*t;x=.018+.009*t
        return x,y,front(x,y,.0064)
    dart(o,'seam',fly,.0023)
    for y in [.835,.953,1.161,1.265]:
        dome(o,.002,y,front(.002,y,.009 if y<1.265 else .016),.0095)
    shell(o,'wax',[(1.051,.166,.126,0,.001),(1.057,.169,.129,0,.001),(1.11,.165,.128,0,0),(1.116,.161,.123,0,0)],44)
    for h in (1.058,1.109):
        o.curve('welt',[(.168*cos(tau*j/50),h,-.1285*sin(tau*j/50)) for j in range(50)],.00125,6,True)
    o.box('buck',(0,1.084,-.132),(.074,.05,.009),.004,wear=.118)
    o.box('hide',(-.001,1.084,-.137),(.057,.035,.005),.002,wear=.069)
    o.rod('buck',(-.013,1.085,-.141),X,.041,.0027,10,.0006,.116)
    for s in [-1,1]:
        o.box('welt',(s*.054,1.084,-.123),(.012,.065,.016),.002,rot('Y',-.36*s),.125)
    strap(o)
    fin(o,'Dienstrock24',(0,0,0))
def strap(o):
    # Taut over the chest, then following the right waist to the rear gusset.
    points=[(-.153,1.475,.045),(-.153,1.487,-.012),(-.151,1.477,-.069),(-.142,1.446,-.1),
            (-.106,1.393,-.15),(-.06,1.327,-.178),(-.006,1.272,-.16),
            (.058,1.206,-.146),(.101,1.158,-.122),(.135,1.116,-.081),
            (.162,1.094,-.046),(.177,1.069,.004),(.171,1.058,.063),(.152,1.052,.137)]
    back=[(-.153,1.477,.043),(-.127,1.436,.084),(-.075,1.364,.118),
          (.011,1.245,.131),(.07,1.139,.127),(.1,1.047,.139)]
    def sling(path):
        pts=[V(p) for p in path]
        def spans(t):
            d=t*(len(pts)-1);i=min(len(pts)-2,int(d));u=d-i
            a,b,c,e=pts[max(0,i-1)],pts[i],pts[i+1],pts[min(len(pts)-1,i+2)]
            return .5*(2*b+(-a+c)*u+(2*a-5*b+4*c-e)*u*u+(-a+3*b-3*c+e)*u*u*u)
        def band(u,v):
            tangent=(spans(sat(v+.0001))-spans(sat(v-.0001))).normalized()
            leg=V(X) if len(pts)<8 or v<.23 else V((1,1.03,0)).normalized()
            axis=(leg-tangent*tangent.dot(leg)).normalized()
            return spans(v)+axis*((u-.5)*.032)
        patch(o,'hide',band,3,len(pts)*5,.032,.68,.004,.105)
        for u in (.073,.927):seam(o,'welt',lambda t:band(u,t),.00086,len(pts)*4,6)
    sling(points);sling(back)
    # Dull metal D loop at the shoulder.
    c=V((-.111,1.403,-.15))
    m=rot('Y',-.36)@rot('Z',.571)
    o.curve('buck',[c+m@V(v) for v in [(-.019,-.015,0),(.016,-.015,0),(.02,-.011,0),(.02,.015,0),(-.016,.015,0),(-.02,.011,0)]],.0026,8,True,.18)
    o.beam('oxideBrass',(-.051,1.284,-.177),(-.026,1.31,-.178),.004,.003,.00071,.12)
    # Fold-over dispatch satchel. Its rear face sits off the elbow arc.
    def bag(x,y,z):
        return V((.127,.928,.173))+rot('Y',.355)@rot('Z',-.107)@V((x,y,z))
    def body(u,v):
        x=(u-.5)*.264*(1-.07*(1-v)**3)
        return bag(x,.207*(v-.5),.041+.008*cos(x*18)+.009*sin(v*2.7))
    patch(o,'saddle',body,18,8,.266,.207,.007,.13)
    for u in (.012,.988):dart(o,'shine',lambda t:body(u,t),.0027)
    dart(o,'shine',lambda t:body(t,.021),.0029)
    for s in (-1,1):
        def gusset(u,v):
            return bag(s*(.126+.004*v-.012*sin(u*pi)**2),.204*(v-.5),-.037+u*.077)
        patch(o,'hide',gusset,8,8,.077,.204,.004,.12)
        dart(o,'welt',lambda t:gusset(.5,t),.0014)
    for dx,h,m in [(.005,.102,'paper'),(-.005,.111,'oxblood')]:
        o.box(m,bag(dx,.024,-.004+(0 if m=='paper' else .016)),(.224,.17 if m=='paper' else .176,.034 if m=='paper' else .005),.0023,rot('Y',.355)@rot('Z',-.107),.068)
    def back(u,v):return bag((.5-u)*.263,.209*(v-.5),-.04)
    patch(o,'hide',back,4,4,.263,.209,.005)
    def flap(u,v):
        a=v*pi*.5
        return bag((u-.5)*.275,.035+.083*sin(a)+.008*(2*u-1)**2,.067-.11*v**3)
    patch(o,'hide',flap,12,16,.275,.152,.005,.14)
    dart(o,'welt',lambda t:flap(t,.03),.0017)
    for s in (-1,1):
        o.box('wax',bag(s*.08,.006,.064),(.024,.121,.011),.005,rot('Y',.355)@rot('Z',-.107),.105)
        o.rod('oxideBrass',bag(s*.08,-.021,.073),(.345,0,.938),.009,.008,18,.002,.1)
        o.box('welt',bag(s*.08,.1,0),(.023,.026,.098),.005,rot('Y',.355)@rot('Z',-.107),.08)
        o.ring('buck',bag(s*.08,.122,-.015),Z,.006,.012,.016,16,.001,.1)

def head():
    o=Model()
    shell(o,'beard',[(-.063,.055,.063,0,.017),(-.011,.064,.067,0,.012),(.053,.06,.062,0,.022),(.096,.057,.063,0,.012)],28)
    # Continuous sculpt from mandibular angle and under-chin plane to the crown.
    skull=[(.005,.021,.033,0,-.064),(.01,.033,.039,0,-.058),(.017,.041,.046,0,-.052),
           (.026,.05,.058,0,-.039),(.04,.063,.071,0,-.027),(.053,.067,.078,0,-.021),
           (.075,.069,.086,0,-.014),(.094,.074,.092,0,-.008),(.111,.077,.096,0,-.004),
           (.123,.076,.098,0,-.002),(.14,.077,.101,0,-.002),(.17,.082,.101,0,0),
           (.182,.077,.09,0,.003),(.189,.068,.08,0,.005),(.195,.042,.053,0,.004),(.2,.013,.017,0,.011)]
    def portrait(x,y,z,a,j):
        ax=abs(x);f=max(0,sin(a));m=f**3
        relief=.014*g(ax,.032,.018)*g(y,.117,.012)
        relief-=.009*g(ax,.032,.027)*g(y,.132+.11*ax,.008)
        relief-=.006*g(ax,.048,.019)*g(y,.098,.014)
        relief+=.007*g(ax,.048,.027)*g(y,.069,.016)
        relief-=.006*g(ax,0,.027)*g(y,.052,.014)
        relief-=.004*g(ax,.005,.017)*g(y,.021,.009)
        # Nose bridge and the two alae are integrated with the cheeks.
        relief-=(.017*g(y,.105,.024)+.024*g(y,.084,.009))*g(x,.002,.009+.003*g(y,.086,.01))
        relief-=.012*g(ax,.013,.006)*g(y,.08,.008)
        relief+=.003*g(ax,.021,.0029)*g(y,.064,.014)
        relief+=.0014*g(ax,0,.0028)*g(y,.067,.011)
        return x*(1-.055*g(y,.063,.022)),y+.014*g(y,.035,.02)*(1-f)**2,z+m*relief
    shell(o,'skin',densify(skull,4),72,portrait)
    def face(x,y,extra=0):
        rx,rz,_,cz=sample(skull,y)
        a=math.acos(max(-1,min(1,x/rx)))
        xx,yy,z=portrait(x,y,cz-rz*sin(a),a,0)
        return (xx,yy,z-extra)
    for s in (-1,1):
        # Ears, shell ridge, temple and broken hairline.
        pearl(o,'tip',(s*.074,.094,.001),(.0102,.032,.018))
        pearl(o,'beard',(s*.082,.096,-.0005),(.003,.018,.009))
        o.curve('skin',[(s*.081,.081,-.011),(s*.082,.112,-.013),(s*.081,.119,-.005),
                   (s*.081,.116,.011),(s*.08,.1,.015),(s*.081,.078,.006)],.0026,8)
        o.curve('hair',[(s*.069,.142,-.039),(s*.074,.123,-.029),(s*.074,.094,-.025)],.006,9)
        def brow(t):
            x=.011+.046*t
            return face(x*s,.131+.005*sin(pi*t)-.004*t,.0025)
        dart(o,'brow',brow,.0029)
        def rim(u,v):
            x=.017+.031*u
            y=.1155+.0009*u+(.006*v-.0026)*(.11+.89*sin(pi*u))
            return face(x*s,y,.0035+.0027*sin(pi*u))
        patch(o,'shade',rim,12,4,.034,.007,.0012)
        dart(o,'orbit',lambda t:rim(t,.974),.00109)
        dart(o,'beard',lambda t:face(s*(.018+.026*t),.11-.003*sin(t*pi),.0017),.00087)
        pearl(o,'shade',(s*.009,.0785,-.116),(.0035,.00155,.003))
    def lips(t):
        x=(t-.5)*.045
        y=.0495+.002*math.cos(3*t-.96)+.00039*math.cos(4*pi*t)-.0018*abs(2*t-1)
        return face(x,y,.0016)
    dart(o,'lips',lips,.00118)
    dart(o,'beard',lambda t:face((t-.5)*.021,.038-.0016*sin(t*pi),.0012),.00073)
    def hair(x,y,z,a,i):return x,y+.006*sin(3*a)*g(y,.078,.041)*sat((y-.037)/.025)*sat((.184-y)/.022),z+.002*cos(8*a+7*y)*sat((y-.037)/.025)*sat((.184-y)/.022)
    shell(o,'hair',[(.037,.034,.025,0,.048),(.049,.051,.041,0,.048),(.087,.073,.06,0,.044),(.124,.08,.073,0,.037),(.166,.083,.086,0,.024),(.184,.072,.062,0,.013)],40,hair)
    # Low, worn peak with a soft front welt and a plain leather band.
    def cap(x,y,z,a,j):
        return x,y+.042*z-.006*cos(a)+.0023*sin(a*3+1),z
    shell(o,'band',[(.143,.087,.108),(.147,.093,.113),(.174,.096,.116),(.187,.098,.119),(.193,.097,.117)],48,cap)
    def crush(x,y,z,a,j):
        x+=.003*sin(5*a+.07*j)*g(y,.214,.022)
        y+=.023*sin(a)*min(1,j/6)-.009*cos(a)+.002*sin(6*a)*g(y,.215,.024)
        return x,y,z
    shell(o,'felt',[(.179,.092,.112),(.185,.103,.119),(.199,.109,.126),(.213,.123,.14),
        (.222,.123,.143),(.229,.117,.135),(.234,.102,.117),(.239,.066,.081),(.2365,.023,.032)],56,crush)
    o.curve('sewn',[crush(.1235*cos(tau*j/72),.222,-.1435*sin(tau*j/72),tau*j/72,4)for j in range(72)],.00155,7,True)
    def peak(u,v):
        a=(u-.5)*2.79
        x=sin(a)*(.091+v*.01)
        z=-.009-cos(a)*(.09+v*.078)
        return (x,.148-.036*v*cos(a)**2-.007*abs(sin(a))-.007*x,z)
    patch(o,'wax',peak,30,7,.269,.085,.005,.15)
    dart(o,'shine',lambda t:peak(t,.997),.0022)
    dart(o,'welt',lambda t:peak(t,.911),.00084)
    def chin(u,v):
        a=pi*u
        return (.096*cos(a),.154+.012*v-.006*sin(a)-.004*cos(a),-.116*sin(a))
    patch(o,'hide',chin,36,2,.339,.012,.002,.12)
    for s in (-1,1):
        o.rod('oxideBrass',(s*.096,.162-s*.005,-.002),X,.009,.006,16,.0009,.061)
    fin(o,'Schirm24',(0,1.53,-.022))

def legs(s,k):
    x=s*.104
    o=Model()
    def wool(x,y,z,a,j):
        f=g(y,-.354,.119);q=g(y,-.19,.093)
        p=.0036*sin(8*a+3*y)+.0023*sin(13*a-8*y)+f*.005*sin(4*a+82*y)+q*.003*sin(5*a+30*y)
        u=f*.009*sin(2*a+y*22)+.003*q*sin(4*a)
        return x+p*cos(a),y+u,z-p*sin(a)
    rows=[(-.459,.051,.056,0,0),(-.442,.066,.067,0,0),(-.411,.071,.074,0,-.003),
          (-.39,.068,.071,0,.001),(-.373,.081,.079,0,.004),(-.356,.077,.075,0,.003),
          (-.32,.08,.081,0,.004),(-.256,.092,.087,s*.004,.007),(-.207,.099,.098,s*.006,.011),
          (-.141,.102,.106,s*.004,.009),(-.049,.101,.112,0,.005),(.044,.094,.103,0,.009)]
    shell(o,'trouser',densify(rows,3),32,wool)
    def side(t):
        y=-.423+.391*t;rx,rz,cx,cz=sample(rows,y)
        return (cx+s*(rx+.003),y,cz)
    dart(o,'pantFold',side,.0016)
    fin(o,'Bein24'+k,(x,.912,0))
    o=Model()
    def gathers(x,y,z,a,j):
        d=.006*sin(6*a+41*y)+.0025*sin(9*a+48*y)
        return x+cos(a)*d,y+.009*sin(3*a+17*y),z-d*sin(a)
    shell(o,'trouser',[(-.121,.064,.069,0,.006),(-.091,.062,.069,0,.009),(-.076,.077,.081,0,.009),(-.065,.086,.088,0,.011),
                      (-.054,.078,.081,0,.007),(-.038,.079,.077,0,.005),(-.028,.072,.077),(-.014,.077,.076),(.006,.069,.073),(.026,.068,.073),(.051,.049,.054)],32,gathers)
    # Creases in the boot leather gather across the front of the ankle.
    def leather(x,y,z,a,j):
        flex=g(y,-.303,.047)
        d=flex*.0042*cos(3*a-105*y)
        return x+d*cos(a),y+flex*.011*sin(2*a+31*y),z-d*sin(a)
    shaft=[(-.392,.049,.064,0,.008),(-.363,.057,.066,0,.008),(-.341,.058,.068,0,.009),
           (-.322,.055,.064,0,.007),(-.307,.06,.07,0,.008),(-.297,.055,.064,0,.01),
           (-.277,.06,.064,0,.013),(-.238,.057,.067,0,.018),(-.162,.064,.081,0,.018),
           (-.127,.067,.082,0,.015),(-.089,.07,.081,0,.009),(-.079,.07,.079,0,.009)]
    shell(o,'wax',densify(shaft,2),32,leather)
    shell(o,'hide',[(-.115,.069,.084,0,.011),(-.108,.071,.085,0,.011),(-.082,.074,.086,0,.009),(-.078,.073,.085,0,.009)],32)
    for h in [-.084,-.109]:
        o.curve('shine',[(.073*cos(tau*j/36),h,.01-.086*sin(tau*j/36)) for j in range(36)],.0014,6,True)
    dart(o,'shine',lambda t:(0,-.368+.26*t,.079+.0214*t+.003*sin(9*t)),.0016)
    fin(o,'Schaft24'+k,(x,.493,0))
    o=Model()
    def sole(x,y,z,a,j):
        toe=sat((-z-.125)/.071)
        return x*(.956-.096*g(z,-.026,.041)+.123*g(z,-.111,.05))+s*.0054*sin(a),y+.013*toe*toe,z
    shell(o,'rubber',[(-.113,.055,.062,0,.031),(-.111,.06,.062,0,.031),(-.092,.062,.066,0,.03),(-.088,.06,.064,0,.03)],32)
    shell(o,'rubber',[(-.11,.062,.086,0,-.113),(-.107,.066,.087,0,-.113),(-.094,.068,.09,0,-.112),(-.09,.064,.088,0,-.111)],36,sole)
    shell(o,'welt',[(-.094,.069,.148,0,-.053),(-.089,.071,.149,0,-.053),(-.082,.069,.148,0,-.053)],44,sole)
    shell(o,'wax',[(-.084,.067,.146,0,-.051),(-.071,.068,.145,0,-.052),(-.057,.069,.144,0,-.05),
            (-.042,.068,.133,0,-.042),(-.033,.065,.113,0,-.029),(-.023,.061,.092,0,-.014),
            (-.002,.058,.074,0,.001),(.036,.054,.064,0,.008),(.057,.048,.061,0,.006)],40,sole)
    dart(o,'shine',lambda t:(.064*cos(pi*t),-.078+.043*sin(pi*t)**.86,-.122+.01*cos(2*pi*t)),.00145)
    for i in range(3):
        dart(o,'hide',lambda t:(.052*cos(pi*t),-.063+.034*sin(pi*t)+.006*i,-.102+i*.009),.00127)
    fin(o,'Stiefel24'+k,(x,.113,0))
def digit(o,mat,path,radii):
    # A transported cross section keeps the pad full past the last bent joint.
    n=12;pts=[];faces=[];uv=[]
    arc=0;prev=V((0,0,1))
    path=list(map(V,path))
    for j,c in enumerate(path):
        d=(path[min(j+1,len(path)-1)]-path[max(0,j-1)]).normalized()
        a=(prev-d*d.dot(prev)).normalized()
        b=d.cross(a).normalized()
        prev=a
        for k in range(n):
            angle=tau*k/n
            pts.append(c+(a*cos(angle)+b*sin(angle)*.93)*radii[j])
        if j==0:continue
        leng=(c-path[j-1]).length
        for k in range(n):
            l=(j-1)*n+k;h=(j-1)*n+(k+1)%n
            faces.append((l,h,h+n,l+n));u=k*.005
            uv.append([(u,arc),(u+.005,arc),(u+.005,arc+leng),(u,arc+leng)])
        arc+=leng
    for j in (0,len(path)-1):
        ids=list(range(n))
        if not j:ids.reverse()
        faces.append(tuple(j*n+i for i in ids))
        uv.append([(.006*cos(tau*i/n),.006*sin(tau*i/n))for i in ids])
    o.add(mat,pts,faces,.083,uvs=uv)
def hand(o,s):
    shell(o,'glove',[(-.376,.012,.029,s*.012,-.004),(-.366,.019,.041,s*.012,0),
                     (-.346,.023,.044,s*.008,0),(-.329,.025,.044,s*.005,-.002),(-.312,.026,.041,s*.002,-.004),
                     (-.293,.026,.036,0,-.002),(-.275,.027,.035,0,0),(-.258,.029,.037,0,.001)],26)
    pearl(o,'mitt',(-.009*s,-.319,-.022),(.018,.029,.023))
    for j in range(4):
        size=[.97,1.05,.96,.797][j]
        z=[-.0325,-.0098,.0125,.0332][j]
        x=[.014,.016,.014,.01][j]
        height=[-.349,-.354,-.353,-.347][j]
        sweep=(.023 if s<0 else .015)+j*.0038
        path=[(s*(x-.006),height+.009,z*.91),(s*(x+.004),height-.012*size,z),
              (s*(x+.006),height-.027*size,1.034*z),(s*(x+.004),height-.039*size,z+.001),
              (s*(x-.003),height-.055*size,z+.002),(s*(x-sweep*.81),height-.067*size,z+.001),
              (s*(x-sweep*1.345),height-.072*size,z-.001),(s*(x-sweep*1.51),height-.0723*size,z-.002)]
        digit(o,'glove' if j<3 else 'mitt',path,[r*(.88 if j==3 else .98) for r in (.009,.0116,.0102,.0108,.0095,.009,.007,.004)])
        dart(o,'knuckle',lambda t:(s*(.026+.0019*sin(pi*t)),height-.008+.057*t,z*(.98-.392*t)),.00091)
        o.curve('mitt',[(s*(x+.009),height-.04*size,z-.008),(s*(x+.014),height-.041*size,z),(s*(x+.009),height-.039*size,z+.008)],.00093,6)
    digit(o,'mitt',[(-s*.012,-.31,-.023),(-s*.019,-.323,-.038),(-s*.023,-.34,-.046),
                    (-s*.024,-.353,-.047),(-s*.021,-.367,-.041),(-s*.017,-.372,-.039)],
                     [.0145,.015,.013,.012,.01,.006])
    dart(o,'knuckle',lambda t:(-s*(.014+.008*t),-.319-.035*t,-.048-.009*sin(pi*t)),.00088)
    shell(o,'mitt',[(-.292,.028,.037),(-.288,.031,.039),(-.275,.031,.038),(-.272,.03,.037)],22)
def arms(s,k):
    o=Model()
    def sleeve(x,y,z,a,j):
        wr=g(y,-.28,.071)
        d=.0021*sin(6*a+11*y)+.0023*cos(4*a-16*y)+.004*wr*sin(3*a+89*y)
        return x+d*cos(a),y+.008*wr*cos(3*a+16*y),z-d*sin(a)
    upper=[(-.343,.046,.048,.025*s,.023),(-.323,.058,.061,.027*s,.025),(-.304,.062,.07,.027*s,.026),
           (-.27,.063,.071,.026*s,.026),(-.236,.066,.071,.025*s,.021),(-.178,.067,.068,.018*s,.014),
           (-.114,.073,.08,.012*s,.001),(-.065,.077,.081,.006*s,-.005),(-.022,.076,.084,-.001*s,-.008),
           (.014,.067,.075,-.006*s,-.008),(.038,.052,.059,-.015*s,-.009),(.049,.024,.044,-.029*s,-.012)]
    shell(o,'serge',densify(upper,3),32,sleeve)
    def stitch(t):
        h=-.301+.331*t
        rx,rz,cx,cz=sample(upper,h)
        return (cx+s*.012,h,cz+rz)
    dart(o,'seam',stitch,.0018)
    def yoke(t):
        a=t*pi
        return s*(.162+.033*sin(a)-.208),-.052+.096*sin(a),-.006-.078*cos(a)
    dart(o,'seam',yoke,.00163)
    fin(o,'Oberarm24'+k,(s*.208,1.418,0))
    o=Model()
    def wrinkle(x,y,z,a,j):
        w=g(y,-.061,.074)+.36*g(y,-.219,.054)
        d=.0035*w*sin(a*4+38*y)+.0026*cos(6*a+y*9)+.0025*w*sin(2*a+98*y)
        return x+d*cos(a),y+.009*w*sin(2*a+29*y)-.004*w*cos(4*a),z-d*sin(a)
    lower=[(-.272,.046,.049),(-.246,.048,.052),(-.217,.048,.053),(-.189,.048,.055),
           (-.146,.053,.058),(-.104,.056,.062),(-.082,.054,.064),(-.072,.061,.069),
           (-.057,.059,.063),(-.047,.063,.067),(-.029,.058,.064),(-.011,.062,.067),(.012,.057,.058),(.03,.047,.05),(.043,.029,.035)]
    shell(o,'serge',densify(lower,3),32,wrinkle)
    shell(o,'lapel',[(-.278,.047,.051),(-.273,.05,.056),(-.229,.051,.056),(-.213,.054,.057),(-.209,.052,.056)],30)
    for h in [-.27,-.217]:
        o.curve('sewn',[(.0523*cos(tau*j/34),h,-.0568*sin(tau*j/34))for j in range(34)],.00088,6,True)
    for h in [-.237,-.258]:
        o.rod('buck',(.051*s,h,.012),X,.006,.0054,16,.0016,.091)
    hand(o,s)
    fin(o,'Unterarm24'+k,(s*.235,1.111,.02))
if __name__=='__main__':
    tailor()
    head()
    for s,k in [(-1,'L'),(1,'R')]:
        legs(s,k);arms(s,k)
    commit('Nachtwache24')
