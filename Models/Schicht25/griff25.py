"""Hand and sleeve for a torch carried along the forearm, and relaxed walking hands. Local tool axis is forward +Z."""
import sys
from pathlib import Path
src=Path(__file__).resolve().parent
sys.path.insert(0,str(src))
from kit23 import *
# Reuse the sewn cuff and loft tools of the original waking hands.
study=(src/'haende.py').read_text(encoding="utf-8")
# A tighter rib knit on the raised wrist keeps the leather cuff folded over it.
study=study.replace('(-.069,.046,.042,0),(-.052,.043,.041,0)','(-.069,.042,.037,0),(-.052,.036,.031,0)')
exec(study[study.index('for name,h,k in '):study.index('def brace(')])
# Constant sections suit the broad palm better than a bent spine with an inside offset greater than its radius.
def muscle(o,m,rows,axis,n,wrinkle,wear,project):
    # Radial u = -Y and v = +X, as for loft with +X guide and +Z direction.
    ff=[];uv=[];pp=[]
    for i,(x,y,z,ry,rx) in enumerate(rows):
        for j in range(n):
            t=tau*j/n
            k=1+wrinkle*(.026*sin(7*t+.21*i)+.013*sin(12*t-.16*i)+.015*sin(5*t+.59*i))
            pp.append(V(project(V((x+rx*k*sin(t),y-ry*k*cos(t),z)),t,i)))
        if not i:continue
        for j in range(n):
            a=(i-1)*n+j;b=(i-1)*n+(j+1)%n
            ff.append((a,b,b+n,a+n));x0=j*.188/n;x1=x0+.188/n;z0=rows[i-1][2]
            uv.append([(x0,z0),(x1,z0),(x1,z),(x0,z)])
    for i in [0,len(rows)-1]:
        f=list(range(i*n,i*n+n))
        if i==0:f.reverse()
        ff.append(f);uv.append([(pp[t].x,pp[t].y) for t in f])
    o.add(m,pp,ff,wear,uvs=uv)
    def surface(i,phi,d=.00012):
        r=phi*n/tau
        j=math.floor(r)
        return pp[i*n+j%n].lerp(pp[i*n+(j+1)%n],r-j)+V((sin(phi)*d,-cos(phi)*d,0))
    return surface
for k,h,m in [('glove','623f2d',9),('pad','56382a',9),('welt','3e2a20',9),('buff','735039',9),('cut','2e1f19',9),
              ('thread','977850',6),('coat','454b3c',6),('wool','454b3c',6),('staple','8f8265',3),('cord','555b48',6)]:
    palette[k]=(h,m)
    if k not in mats:newmat(k,h,m)
    mats[k].diffuse_color=tuple((c/255)**2.2 for c in bytes.fromhex(h))+(1,)
def grip():
    o=Model()
    def press(q,a,i):
        r=math.hypot(q.x,q.y)
        if r<.0247 and q.z>-.09:
            return (q.x*.0247/r,q.y*.0247/r,q.z)
        return q
    def path(points):
        return [tuple(t*.001 for t in p) for p in points]
    wrist=V((.042,-.057,-.080))
    palm=muscle(o,'glove',path([(43,-66,-93,32,23),(42,-60,-84,36,26),(41,-53,-75,37,26),
          (41,-45,-66,40,25),(41,-37,-59,40,25),(41,-27,-51,40,24),(41,-21,-44,38,23),
          (40,-17,-37,36,21),(40,-14,-30,37,20),(41,-12,-23,36,20),(42,-12,-9,34,19),
          (42,-11,6,33,19),(42,-11,22,32,18),(43,-14,31,27,17),(42,-18,39,22,14),
          (40,-20,44,14,9),(38,-21,46,6,4)]),X,40,.5,.058,press)
    for j in [-1,0,1]:
        a=pi*.5+j*.43
        strip(o,'buff',[palm(i,a,.00046) for i in range(2,13)],.00125,8)
        stitch(o,[palm(i,a,.0016) for i in range(2,13)],.0046,.00029)
    for i in [3,5,7]:crease(o,palm,i,1.55,.59,.00039,'pad')
    # The palm joints begin higher than the compressed pads. Little and ring finger stop before the index.
    for j,(z,s,reach) in enumerate([(31,1.01,1.13),(8.2,1.03,1.16),(-13.6,.956,1.061),(-33.9,.867,.895)]):
        data=[(46,-8,0,11.3,11.4),(44,-17,0,12.2,11.4),(41,-25,0,12.8,11.8),
              (37,-32,0,13.2,12),(30,-37,0,12.2,11.8),(24,-40,1,11.9,11.5),
              (17,-42,2,12.2,11.7),(12,-42,2,12.5,11.6),(7,-42,2,11.6,11.3),
              (-1,-40,2,10.8,10.8),(-11,-37,1,10.3,10.6),(-16,-35,.4,10.9,10.4),
              (-21,-32,0,10.7,10.6),(-24,-29,0,10.5,10.6),(-28,-24,0,10,10),
              (-32,-17,.5,9.7,9.4),(-34,-12,1,9.2,9),(-34,-8,1,8.2,8.3),(-34,-5,1,6.1,6.3),
              (-34,-3,1,3.8,4.2),(-34,-2,1,2.1,2.2)]
        def pos(i,row):
            x,y,d,w,h=row
            angle=(reach-1)*(.5-.5*cos(min(1,i/18)*pi))*1.76
            x,y=x*cos(angle)+y*sin(angle),y*cos(angle)-x*sin(angle)
            return (x*.001,y*.001*(.55+.45*s),(z+d+(j-1.6)*i*.052)*.001,w*s*.001,h*s*.001)
        f=loft(o,'glove',[pos(i,a) for i,a in enumerate(data)],Z,22,.275,.046,press)
        for a in (-1.25,1.25):ribbon(o,f,range(1,19),a,.00067,'welt',False)
        for i in [5,8,11,13,16]:crease(o,f,i,.08,.56,.00042,'pad')
    # Opposition starts below the wrist seam, with the pad lying diagonally beside the slide switch.
    thenar=muscle(o,'glove',path([(36,-35,-82,20,19),(37,-26,-74,24,20),(37,-14,-65,28,20),
              (37,-9,-60,29,20),(37,1,-56,30,20),(36,9,-51,29,20),(35,15,-44,27,19),
              (32,20,-37,23,17),(29,25,-32,20,16),(26,28,-25,18,14),(21,31,-19,15,11)]),Z,32,.44,.04,press)
    thumb=loft(o,'pad',path([(36,9,-55,19,16),(32,19,-48,20,19),(25,26,-39,19.5,18.3),
              (17,31,-31,18,17),(7,35,-23,17,16.3),(-1,37,-16,16,15.7),(-8,37,-9,15.4,14.5),
              (-13,36,-2,15,14.3),(-16,35,3,14.9,14.1),(-18,34,9,15.2,14.5),(-19,33,13,14.8,14.1),
              (-19,33,20,14.2,13.2),(-18,33,27,13.9,12.6),(-16,33,33,13.8,12.1),
              (-13,33,39,13,11.5),(-11,33,43,12,10),(-9,33,46,10,9),(-8,33,48,7.2,7),
              (-7,33,49,4.4,3.6),(-6,33,49.5,2.2,1.6)]),Y,32,.29,.047,press)
    for a in (.37,2.81):ribbon(o,thumb,range(2,18),a,.00081,'welt')
    for i in (4,6,8,10,11):crease(o,thumb,i,1.63,.812,.00043,'welt')
    strip(o,'buff',[thumb(i,1.1,.00014) for i in range(3,14)],.00093,7)
    cuff(o,wrist,(-.044,.602,.8),(.81,.59,-.19))
    o.finish('Griff25',(0,.52,0),False,True)
grip()
# Add the lamp for the anatomical check only when rendering a study.
if __name__=='__main__' and '--probe' in sys.argv:
    exec(study[study.index('def light('):study.index('brace(-1);brace(1)')])
    light()


def arm(s):
    tag='R' if s>0 else 'L'
    def drape(x,h,z,t,i):
        fold=.0026*sin(8*t+27*h)+.0017*cos(5*t-39*h)+.0023*sin(3*t+87*h)
        return x+fold*cos(t),h+.0034*sin(t*3+12*h),z-fold*sin(t)
    o=Model()
    sections(o,'coat',[(-.358,.036,.038),(-.346,.049,.057),(-.332,.061,.061),
      (-.31,.062,.066),(-.298,.066,.07),(-.284,.061,.066),(-.257,.065,.069),(-.24,.068,.071),
      (-.224,.063,.065),(-.188,.068,.071),(-.162,.071,.074),(-.089,.075,.079),(-.057,.072,.077),
      (-.044,.075,.077),(-.021,.078,.084),(.018,.075,.082),(.038,.063,.073),(.055,.042,.055),(.062,.019,.027)],32,drape)
    o.curve('rib',[(.073*s,.012,0),(.077*s,-.043,.004),(.077*s,-.067,.006),(.069*s,-.178,.004),(.066*s,-.266,.001)],.00168,7)
    o.finish('Aermel25'+tag,(s*.201,1.26,-.212),False,True)
    o=Model()
    sections(o,'coat',[(-.237,.047,.051),(-.23,.055,.057),(-.21,.059,.059),(-.193,.06,.062),(-.183,.056,.059),
         (-.161,.058,.06),(-.15,.06,.063),(-.142,.059,.061),(-.127,.057,.058),(-.096,.061,.065),
         (-.082,.065,.067),(-.065,.069,.072),(-.05,.068,.07),(-.034,.063,.069),(-.021,.068,.067),
         (-.002,.066,.066),(.023,.061,.064),(.047,.048,.053),(.054,.029,.035)],32,drape)
    sections(o,'rib',[(-.261,.045,.045),(-.256,.048,.049),(-.229,.049,.051),(-.221,.05,.05)],32)
    for y,r in [(-.228,.054),(-.204,.059)]:
        o.curve('rib',[drape(r*cos(tau*i/36),y,-(r+.002)*sin(tau*i/36),tau*i/36,0) for i in range(36)],.0014,7,True)
    for i in range(25):
        a=tau*i/25
        o.rod('cord',(.047*cos(a),-.244,.048*sin(a)),Y,.029,.00125,6)
    o.finish('Manschette25'+tag,(s*.246,.955,-.159),False,True)
    o=Model()
    def row(x,y,z,rx,rz):return (x*s*.001,y*.001,z*.001,rx*.001,rz*.001)
    def handloft(m,coords,steps=24):
        return loft(o,m,[row(*v) for v in coords],Z,steps,.34,.055)
    palm=handloft('glove',[(0,51,0,42,49),(0,48,0,43,50),(0,38,0,41,48),(0,28,0,39,45),(0,21,0,36,43),
          (0,15,0,36,43),(0,7,0,32,41),(0,1,1,31,42),(0,-9,2,29,39),(1,-14,3,28,38),
          (2,-31,6,25,40),(3,-44,8,24,44),(4,-56,9,24,46),(4,-67,9,23,47),
          (3,-75,10,22,47),(2,-84,11,20,45),(-1,-93,13,16,41),(-3,-96,14,11,35)],32)
    for i in (1,5,8):
        ring=[palm(i,tau*k/42,.00064) for k in range(42)]
        o.curve('welt',ring,.00121,7,True)
        stitch(o,[palm(i,tau*k/42,.00161) for k in range(43)],.0052,.00039)
    for j in [-1,0,1]:
        strip(o,'buff',[palm(i,(0 if s>0 else pi)+j*.442,.0007) for i in range(9,16)],.00133,7)
    o.rod('patina',(s*.039,.023,.004),X,.004,.009,18,.0012)
    o.rod('staple',(s*.042,.023,.004),X,.002,.0066,18,.0006)
    # A natural resting hand, thumb in front, middle finger longest, last two curling in.
    for j,(z,lenf,width,curve) in enumerate([(43,77,11.3,.80),(21,85,11.6,.93),(-1,79,11,1.06),(-21,62,9.7,1.17)]):
        def joint(k,r):
            ang=1.53*curve*k
            d=lenf/(1.53*curve)
            return (3+d*(cos(ang)-1),-79-d*sin(ang),z+(2-j)*k*2.7+.83*sin(ang),width*r*1.07,width*r)
        data=[joint(k,r) for k,r in [(-.06,.94),(.01,1.04),(.145,1.05),(.26,.967),(.36,.938),(.418,.98),
          (.49,1.005),(.578,.95),(.701,.9),(.762,.914),(.816,.879),(.891,.84),(.94,.733),(.988,.48),(1.009,.193)]]
        fn=handloft('glove',data,18)
        for k in [4,7,9]:
            crease(o,fn,k,0 if s>0 else pi,.78,.00057,'pad')
        strip(o,'welt',[fn(k,pi*.42,.00039) for k in range(2,14)],.00058,6)
    t=handloft('pad',[(-10,-19,20,15,17),(-15,-29,30,18,19),(-19,-38,40,18,16),(-23,-44,49,16,14),
         (-29,-53,58,14,14),(-35,-62,61,14,13),(-39,-69,63,14,13),(-42,-79,64,13,12),
         (-43,-87,64,12,11),(-44,-95,63,10,10),(-44,-98,62,7,7),(-44,-100,62,3,3)])
    ribbon(o,t,range(1,10),pi*.56,.00081,'welt')
    o.finish('Ruhehand25'+tag,(s*.241,.675,-.076),False,True)
for s in (-1,1):arm(s)
# The same tailored waist, with curved utility pockets and cloth flaps at the chest.
def chest():
    o=Model()
    for s in (-1,1):
        def panel(u,v):
            x=s*.097+(u-.5)*.11
            y=.238+.134*v-.011*math.sin(pi*u)*(1-v)
            z=.129*math.sqrt(max(.1,1-(x/(.167+.024*v))**2))+.008+.0024*sin(pi*v)+.0019*cos(tau*u)
            return x,y,z
        patch(o,'coat',panel,18,7,.11,.134,.0095)
        for u in [.025,.975]:seam(o,'rib',lambda t:panel(u,t),.0011,9,7)
        seam(o,'rib',lambda t:panel(t,.028),.00122,12,7)
        def flap(u,v):
            x,y,z=panel(u,.8+v*.268-.055*math.sin(u*pi)*(1-v))
            return x,y,z+.004+.0016*math.cos(u*pi)
        patch(o,'cord',flap,18,5,.11,.039,.006)
        seam(o,'rib',lambda t:flap(t,.09),.00112,12,7)
        x,y,z=flap(.5,.32)
        o.rod('staple',(x,y,z+.003),V((.47*s,.14,1)).normalized(),.005,.0085,16,.0012,.089)
    o.finish('Brusttaschen25',(0,.85,-.214),False,True)
chest()
if '--probe' not in sys.argv:commit('Dienstkleidung25')
