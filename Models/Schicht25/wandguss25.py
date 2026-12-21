"""Fictional 1940s civil defence shelter. Worn die-cast wall relief, hand-modelled from the supplied reference."""
import sys
from pathlib import Path
sys.path.insert(0,str(Path(__file__).parent))
from kit23 import *
for k,h in [('guss','b9b29f'),('zinn','c5bfac'),('abrieb','c9c4b8'),('sicke','918e84'),('grund','777469'),('mulde','66645f')]:
    newmat(k,h,12)
S=.001103
def P(x,y,h):return V(((x-1028)*S,(514-y)*S,-h*S))
o=Model()
# A thin but closed backing under each stamp makes the sides continuous even at glancing angles.
def die(m,fn,nx,ny,d=8):
    pts=[];ff=[];uv=[]
    for j in range(ny+1):
        for i in range(nx+1):
            x,y,h=fn(i/nx,j/ny);pts.append(P(x,y,h))
    A=nx+1;N=len(pts)
    flip=(pts[1]-pts[0]).cross(pts[A]-pts[0]).z>0
    pts+=[V((v.x,v.y,-d*S)) for v in pts]
    for j in range(ny):
        for i in range(nx):
            a=j*A+i;f=[a,a+1,a+A+1,a+A]
            if flip:f=f[::-1]
            for t in (f,[k+N for k in f[::-1]]):
                ff.append(t);uv.append([(pts[q].x,pts[q].y) for q in t])
    rim=[i for i in range(nx)]+[j*A+nx for j in range(ny)]+[A*ny+i for i in range(nx,0,-1)]+[j*A for j in range(ny,0,-1)]
    if flip:rim.reverse()
    for i,a in enumerate(rim):
        b=rim[(i+1)%len(rim)];dist=(pts[a]-pts[b]).length
        ff.append((a,a+N,b+N,b));uv.append([(0,0),(0,.035),(dist,.035),(dist,0)])
    o.add(m,pts,ff,.206,uvs=uv)
def bell(t):return max(0,sin(t*pi))**.61
def fac(t):return 1-abs(t*2-1)**5
def interpolate(rows,v):
    a=min(len(rows)-2,int(v*(len(rows)-1)));t=v*(len(rows)-1)-a
    return tuple(x+(y-x)*t for x,y in zip(rows[a],rows[a+1]))
def ribbon(rows,m='guss',amp=12,nx=10,ny=1,d=6):
    def field(u,v):
        y,l,r,h=interpolate(rows,v)
        return l+(r-l)*u,y,h+fac(u)*amp*(.48+.52*fac(v))
    die(m,field,nx,(len(rows)-1)*ny,d)
def both():
    for s in (-1,1):
        X=lambda x:1028+s*(1028-x)
        for j,(x0,x1,x2,y0,y1) in enumerate([(45,68,775,134,211),(60,101,718,205,279),(86,136,675,272,342),(135,206,689,334,399),(204,295,752,389,459)]):
            def long(u,v):
                edge=x0+(x1-x0)*(1-math.sqrt(max(0,1-v*v)))
                x=edge+(x2-edge)*u
                y=y0+(y1-y0)*v+10*u*(1-.5*v)
                return X(x),y,14+4*(4-j)+9*bell(v)+4*fac(u)+.72*sin(4*u+1.6*v)
            die('guss',long,16,10,1.3)
        for j in range(2):
            def short(u,v):
                x0=336+j*68+61*(1-math.sqrt(max(0,1-v*v)))
                x=x0+(672-x0)*u
                y=151+j*67+55*v+7*u
                return X(x),y,36-j*3+5*fac(u)+8*bell(v)
            die('guss',short,10,7,10)
        # Fan of overlapping, rounded secondary feathers from the carpal joint.
        for ring in [0,1]:
            n=10 if ring==0 else 8
            for j in range(n):
                def small(u,v):
                    a=(j+.008+u*.997)/n
                    t=.045+a*1.454
                    r=(.683+.317*v) if ring==0 else (.374+.339*v)
                    x=948-cos(t)*411*r
                    y=198+sin(t)*343*r
                    return X(x),y,30+ring*14+15*bell(u)+6*bell(v)+3*a
                die('zinn' if j%3 else 'guss',small,7,7,9)
        def bar(u,v):
            x=502+453*u
            bend=.5-.5*cos(pi*min(1,max(0,(u-.536)/.375)))
            y=145+57*v+bend*79
            return X(x),y,47+17*bell(v)+3*fac(u)
        die('zinn',bar,36,9,10)
        def shoulder(u,v):
            x=755+195*u
            y=178+56*v+87*sin(u*pi*.694)
            return X(x),y,40+15*bell(v)+5*u
        die('guss',shoulder,21,7,11)
        # Rounded breast feather tips above the talons.
        for j in range(4):
            def tail(u,v):
                x=1026-(j+u)*(19+12*v)
                y=351+v*252-12*bell(u)*v
                return X(x),y,47+6*bell(u)+9*bell(v)+.62*j
            die('guss',tail,7,11,11)
both()
ribbon([(64,1001,1067,44),(87,990,1077,46),(134,975,1084,48),(174,953,1105,52),(226,908,1148,55),
        (289,926,1128,54),(365,933,1120,47),(435,923,1132,48),(508,908,1146,45),(562,927,1128,43),(580,958,1098,40)],
       'guss',23,20,3,7)
# Cast-over facets and small chevrons in the breast.
for i in range(5):
    ct=[3,4,5,4,5][i]
    for j in range(ct):
        x=1027+(j-(ct-1)*.5)*35
        y=115+i*54
        def plume(u,v):
            return x+(u-.5)*(39-13*v),y+53*v+30*v*bell(u),71-abs(1027-x)*.086+(4-i)*1.6+7*bell(u)+5*bell(v)
        die('guss',plume,7,6,33)
ribbon([(31,986,1036,40),(33,966,1051,49),(39,952,1065,54),(49,944,1071,61),(59,943,1076,62),
        (77,953,1079,58),(90,979,1081,59),(111,988,1080,59),(147,977,1084,52),(183,964,1092,49)],
       'zinn',23,18,3,7)
ribbon([(36,962,993,55),(42,951,999,67),(56,940,995,74),(71,932,979,70),
        (84,929,953,63),(97,931,943,49),(102,936,939,42)],'guss',12,12,2,6)
ribbon([(66,952,994,72),(70,946,1003,74),(78,950,1016,72),(83,959,1017,69),(90,984,1011,65)],'sicke',8,9,2,10)
o.rod('sicke',P(1005,52,84),Z,.011,.016,24,.004)
o.rod('zinn',P(1005,50,90),Z,.013,.011,24,.003)
o.rod('abrieb',P(1002,48,96),Z,.006,.0038,14,.001)
o.curve('zinn',[P(x,y,z) for x,y,z in [(959,39,68),(983,37,77),(1001,37,84),(1028,38,83),(1044,36,72)]],.0042,10)
# Wreath with paired leaves, deep recessed centre and nicks in the raised rim.
mid=P(1028,790,0)
o.rod('sicke',P(1028,790,16),Z,.031,.208*S*1000,64,.009)
o.rod('grund',P(1028,790,33),Z,.009,.155*S*1000,60,.004)
o.ring('zinn',P(1028,790,32),Z,.035,141*S,209*S,80,.008,.24)
o.ring('sicke',P(1028,790,48),Z,.009,134*S,149*S,80,.003,.36)
for k in range(32):
    for s in [-1,1]:
        def leaf(u,v):
            t=(k+v*1.04+u*.45)*tau/32
            r=174+s*(u*27+3*bell(v))
            return 1028+r*cos(t),790+r*sin(t),46+8*bell(u)*bell(v)
        die('guss',leaf,5,6,25)
for s in [-1,1]:
    for j in [-1,0,1]:
        x=1028+s*96+j*27
        o.curve('guss',[P(x-5*s,567,42),P(x+5*s,593,66),P(x+6*s,614,68),P(x,636,56),P(x-5*s,648,43)],.0118,12)
# The relief is confined to the original wall location. No faction interface or collectible.
for j in range(4):
    a=j*pi*.5+pi*.25
    d=V((cos(a),sin(a),0));e=V((sin(a),-cos(a),0));c=P(1028,790,49)
    o.box('zinn',c+d*(.5*77*S),(115*S,38*S,26*S),.004,rot('Z',a),.37,seg=3)
    o.box('zinn',c+d*77*S+e*(.5*77*S),(38*S,115*S,25.9*S),.004,rot('Z',a),.37,seg=3)
o.finish('Amtsguss25',(0,1.748,0),True,True)
commit('Wandguss25')
