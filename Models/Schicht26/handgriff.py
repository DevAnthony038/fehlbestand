"""Schicht 26 • short opposed thumb, flexible left glove and wool sleeve. Metric, +Z at fingertips."""
import sys
from pathlib import Path
src=Path(__file__).resolve().parent
sys.path.insert(0,str(src))
from kit23 import *
# Reuse the sewn cuff and loft tools of the original waking hands.
study=(src.parent/'Schicht25'/'haende.py').read_text(encoding="utf-8")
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
    # Set the pad across the barrel instead of extending it along the barrel.
    base=o;o=Model()
    thumb=loft(o,'pad',path([(36,9,-53,18,16),(32,19,-48,19,18),(26,26,-42,18.3,17),
              (20,31,-38,17,16.3),(14,34,-35,16,15.4),(8,36,-32,15,14.2),
              (3,37,-30,14.3,13.7),(-1,37,-28,13.8,13.1),(-5,36,-25,14.3,13.7),
              (-9,35,-22,14.7,14),(-12,34,-19,14.1,13.1),(-15,33,-16,13.2,12.4),
              (-17,31,-13,12.7,11.9),(-19,29,-10,12.4,11.7),(-21,27,-7,11.3,10.4),
              (-22,25,-5,9.3,8.7),(-23,23,-3.5,6.6,6),(-24,22,-2.5,3.8,3.1),
              (-24,21,-2,1.8,1.4)]),Y,32,.32,.067,press)
    for a in (.37,2.81):ribbon(o,thumb,range(2,17),a,.00075,'welt')
    for i in (4,7,9,10):crease(o,thumb,i,1.63,.812,.00041,'welt')
    strip(o,'buff',[thumb(i,1.1,.00014) for i in range(3,13)],.00093,7)
    o.finish('Daumen26',(0,.52,0),False,True)
    o=base
    cuff(o,wrist,(-.044,.602,.8),(.81,.59,-.19))
    o.finish('Griff26',(0,.52,0),False,True)
grip()

# A working left glove. Each glove finger turns around its own metacarpal head.
# Sleeves, leather gussets, raised seams and brass snaps share the morning work clothes.
def reach():
    o=Model()
    def mm(rows):
        return [tuple(t*.001 for t in row) for row in rows]
    palm=loft(o,'glove',mm([(-2,-3,-14,31,23),(-1,-1,-6,32,24),(0,0,3,33,24),
            (0,0,12,35,23),(1,1,23,38,22),(1,2,36,43,21),(0,2,47,45,20),
            (0,2,58,46,19),(0,2,66,46,19),(1,2,74,45,18),(3,2,82,42,16),
            (7,2,87,36,13),(10,2,91,28,8),(14,2,94,15,3)]),Y,36,.37,.056)
    for j in [-1,0,1]:
        a=pi*.5+j*.423
        strip(o,'buff',[palm(i,a,.00046) for i in range(2,11)],.00142,8)
        stitch(o,[palm(i,a,.00185) for i in range(2,11)],.0046,.00029)
    for j in (0,1):ribbon(o,palm,range(2,11),.28+j*2.59,.00099,'welt')
    for i in (2,4,8):crease(o,palm,i,1.6,.69,.00038,'pad')
    cuff(o,(-.001,-.002,.002),(.178,.255,.977),(-.052,1,0),-1)
    o.finish('Zughand26',(.32,.52,0),False,True)
    for j,(x,z,length,width,splay,curve) in enumerate([(32,77,82,11.7,7,.54),(10,83,89,11.9,1,.62),(-12,79,84,11.2,-4,.71),(-32,69,69,9.86,-9,.82)]):
        o=Model()
        def joint(k,r):
            ang=curve*k
            d=length/curve
            return (splay*k,d*(cos(ang)-1),d*sin(ang),width*r,width*r*.993)
        data=[joint(k,r) for k,r in [(-.107,.66),(-.022,.98),(.07,1.066),(.183,1.05),(.26,.967),
          (.36,.94),(.418,.98),(.49,1.005),(.578,.95),(.701,.9),(.762,.914),(.816,.879),(.891,.84),(.94,.733),(.988,.48),(1.009,.193)]]
        fn=loft(o,'glove',mm(data),Y,20,.36,.056)
        for k in [5,7,10]:
            crease(o,fn,k,pi*.5,.71,.0004,'pad')
        for a in (.26,2.91):ribbon(o,fn,range(2,14),a,.00057,'welt',False)
        o.finish('Zugfinger26'+str(j),(.32+.001*x,.521,z*.001),False,True)
    o=Model()
    t=loft(o,'pad',mm([(-12,4,-18,14,16),(-7,1,-11,16,18),(0,0,0,17,19),(9,-3,10,17,17),
        (16,-7,18,15,15),(21,-12,25,14,14),(25,-18,32,13.8,13.2),(27,-25,40,13,12),
        (28,-31,47,12,11),(28,-36,53,11,10),(28,-39,56,9,8),(27,-41,58,6,5),(27,-42,59,3,2)]),Y,26,.42,.056)
    ribbon(o,t,range(1,11),pi*.56,.00081,'welt')
    for k in [4,6,7]:crease(o,t,k,1.08,.88,.00047,'cut')
    o.finish('Zugfinger264',(.347,.516,.032),False,True)
reach()
commit('Handwerk26')
