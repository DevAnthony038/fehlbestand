"""Hand study, real metric dimensions, right and left planted poses + right power grip.
The glove is assembled from a sprung leather palm, rounded fourchettes, a set-in thumb,
three raised welts, a strapped gauntlet and a heavier pleated wool sleeve.
"""
import sys
from pathlib import Path
sys.path.insert(0,str(Path(__file__).parent))
from fabricate import *
for name,h,k in [('glove','75492c',9),('pad','61402d',9),('welt','4a2d20',9),('buff','945c39',9),('cut','39241b',9),('thread','b58d57',6),('knit','474a3c',6),('wool','414838',6),('rib','2d342d',6),('bone','8f835b',2),('switch','332e28',7),('patina','7e6237',4),('uviol','8379ce',10),('iodine','403251',8)]:
    palette[name]=(h,k);mat=bpy.data.materials.new(name)
    mat.diffuse_color=tuple((c/255)**2.2 for c in bytes.fromhex(h))+(1,)
    mat.roughness=.85 if k==6 else .53;mats[name]=mat
def strip(o,material,path,r=.00065,count=7,wear=.16):
    if len(path)>=2:o.curve(material,path,r,count,False,wear)
def stitch(o,path,step=.0042,r=.00034,m='thread'):
    previous=None;total=0;ignore=0
    for v in map(V,path):
        if previous is not None:
            d=v-previous
            while total+d.length>ignore+step*.61:
                if d.length<.0001:break
                a=max(0,ignore-total)
                b=ignore+step*.61-total
                if b-a>.001:o.tube(m,previous+d.normalized()*a,previous+d.normalized()*b,r,5,0,.03)
                ignore+=step
            total+=d.length
        previous=v
def loft(o,m,rows,axis=Y,n=24,wrinkle=.0,wear=.036,project=None):
    points=[];faces=[];uv=[];frames=[];length=[0]
    centers=[V(r[:3]) for r in rows]
    along=V(axis)
    for i,rec in enumerate(rows):
        c=centers[i];a,b=rec[3:5]
        if i:length.append(length[-1]+(c-centers[i-1]).length)
        direction=(centers[min(len(rows)-1,i+1)]-centers[max(0,i-1)]).normalized()
        u=along.cross(direction)
        if u.length<.0001:u=direction.orthogonal()
        u.normalize();along=direction.cross(u).normalized()
        roll=rec[5] if len(rec)>5 else 0
        ex=u*cos(roll)+along*sin(roll)
        ey=along*cos(roll)-u*sin(roll)
        frames.append((ex,ey,c,a,b))
        for j in range(n):
            angle=tau*j/n
            k=1+wrinkle*(.026*sin(7*angle+.21*i)+.013*sin(12*angle-.16*i)+.015*sin(5*angle+.59*i))
            val=c+ex*(a*cos(angle)*k)+ey*(b*sin(angle)*k)
            if project:val=V(project(val,angle,i))
            points.append(val)
    for i in range(len(rows)-1):
        for j in range(n):
            a=i*n+j;b=i*n+(j+1)%n
            faces.append((a,b,b+n,a+n))
            r=tau*(rows[i][3]+rows[i][4]+rows[i+1][3]+rows[i+1][4])*.25
            x0=j*r/n;x1=(j+1)*r/n
            uv.append([(x0,length[i]),(x1,length[i]),(x1,length[i+1]),(x0,length[i+1])])
    for i in (0,len(rows)-1):
        f=list(range(i*n,i*n+n))
        if i==0:f.reverse()
        faces.append(f);ex,ey,c,a,b=frames[i];uv.append([((points[p]-c).dot(ex),(points[p]-c).dot(ey)) for p in f])
    o.add(m,points,faces,wear,uvs=uv)
    def surface(j,phi,d=.00012):
        ex,ey,c,a,b=frames[j]
        return c+ex*((a+d)*cos(phi))+ey*((b+d)*sin(phi))
    return surface
def ribbon(o,fun,indices,phi,r=.00067,m='welt',stitches=True):
    path=[fun(i,phi,.00026) for i in indices]
    strip(o,m,path,r,7)
    if stitches:stitch(o,[fun(i,phi,.00028+r) for i in indices])
def crease(o,fun,i,phi,width=.61,r=.00048,m='cut'):
    strip(o,m,[fun(i,phi+width*(k/4-1),.00005) for k in range(9)],r,6,.01)
def cuff(o,base,direction,top,side=1,watch=False):
    # direction is from forearm towards the palm.
    f=V(direction).normalized();u=V(top).cross(f).normalized();v=f.cross(u).normalized();base=V(base)
    def p(x,y,z):return base+u*x+v*y+f*z
    def rows(spec):return [(*p(0,0,z),w,h,roll) for z,w,h,roll in spec]
    g=loft(o,'glove',rows([(-.067,.049,.043,.1),(-.064,.05,.044,.08),(-.055,.046,.039,.08),(-.048,.043,.034,.05),(-.041,.044,.035,.01),(-.036,.041,.033,.02),(-.024,.039,.033,0),(-.016,.039,.031,-.04),(-.012,.041,.032,-.04),(-.008,.04,.031,-.03),(.005,.036,.027,0),(.016,.036,.024,0)]),v,36,.46)
    for i in (1,8):
        ring=[g(i,k*tau/44) for k in range(44)];o.curve('welt',ring,.0015,8,True,.45)
        stitch(o,[g(i,k*tau/44,.00155) for k in range(45)],.0046,.00039)
    h=loft(o,'pad',rows([(-.043,.044,.035,0),(-.041,.045,.036,0),(-.024,.043,.035,0),(-.023,.041,.033,0)]),v,32,.14)
    for i in (1,2):stitch(o,[h(i,k*tau/46,.00052) for k in range(47)],.0046,.00032)
    center=p(.008*side,.036,-.032)
    o.rod('welt',center,v,.0038,.0101,20,.0012)
    o.rod('patina',center+v*.002,v,.0036,.008,20,.0013,.71)
    o.ring('bronze',center+v*.0041,v,.0014,.0051,.0074,20,.0003,.48)
    o.rod('edge',center+v*.0043,v,.0009,.0025,14,.0002)
    for i in range(2,7):crease(o,g,i,.8+side*.77,.4,.00046,'welt')
    # Ribbed undercuff and open wool sleeve. Loose cloth gathers on the forearm.
    h=loft(o,'rib',rows([(-.123,.053,.052,0),(-.112,.054,.049,0),(-.081,.047,.044,0),(-.069,.046,.042,0),(-.052,.043,.041,0)]),v,36,.12)
    for i in range(30):ribbon(o,h,range(1,5),i*tau/30,.00105,'knit',False)
    spec=[(-.405,.076,.077,.17),(-.327,.071,.071,.15),(-.271,.065,.067,.1),(-.237,.072,.064,.03),(-.224,.068,.061,.03),(-.214,.063,.06,-.02),(-.202,.067,.065,0),(-.193,.064,.063,.07),(-.176,.062,.059,.14),(-.148,.058,.056,.09),(-.141,.061,.056,.1),(-.134,.063,.06,.12),(-.124,.061,.061,.18),(-.119,.057,.058,.21),(-.114,.061,.058,.22),(-.102,.062,.059,.16),(-.089,.059,.056,.14),(-.085,.057,.054,.13)]
    def fold(pt,a,i):
        if 2<i<14:return pt+f*(.0028*sin(a*2+i*.27)+.0017*cos(a*3-i*.52))*min(1,(14-i)*.32,(i-2)*.34)
        return pt
    h=loft(o,'wool',rows(spec),v,40,1.27,.14,fold)
    for j in (14,16):
        o.curve('rib',[h(j,k*tau/40,.0005) for k in range(40)],.00135,8,True,.12)
    ribbon(o,h,range(1,len(spec)),.48,.0013,'rib',False)
    if watch:
        band=loft(o,'welt',rows([(-.104,.063,.06,0),(-.102,.065,.062,0),(-.079,.062,.058,0),(-.077,.059,.056,0)]),v,40,.22)
        center=p(0,.062,-.09)
        o.rod('steel',center,v,.01,.021,32,.002)
        o.rod('ink',center+v*.0055,v,.002,.019,32,.0007)
        o.ring('edge',center+v*.007,v,.003,.017,.021,32,.0008)
        for k in range(12):
            a=tau*k/12
            vec=u*sin(a)+f*cos(a)
            o.tube('paper',center+v*.007+vec*.013,center+v*.007+vec*.016,.00053,6,0)
        for a,l in [(1.13,.013),(-.67,.008)]:o.tube('gold',center+v*.008,center+v*.008+(u*sin(a)+f*cos(a))*l,.00072,7,0)
        o.rod('bronze',center+v*.008,v,.0021,.0017,12,.0003)
def brace(side):
    o=Model()
    def row(x,y,z,a,b):return (x*side,y,z,a,b)
    def floor(p,a,i):
        if p.y<.003:p.y=.003+(p.y-.003)*.28
        return p
    palm=loft(o,'glove',[row(0,.054,-.031,.035,.025),row(0,.043,-.021,.034,.027),row(0,.036,-.006,.035,.026),row(-.0008,.029,.009,.038,.025),row(-.002,.025,.023,.042,.022),row(-.001,.023,.038,.046,.021),row(.001,.022,.054,.047,.021),row(.002,.021,.065,.048,.02),row(.002,.021,.077,.047,.019),row(.001,.02,.088,.044,.016),row(.001,.018,.095,.037,.012)],Y,40,.32,.052,floor)
    for j in [-1,0,1]:
        phi=pi/2+j*.411
        path=[palm(k,phi,.0003) for k in range(2,10)]
        strip(o,'buff',path,.00165,9,.48)
        strip(o,'welt',[palm(k,phi+.044,.00045) for k in range(2,10)],.00052,6)
        stitch(o,[palm(k,phi,.00191) for k in range(2,10)],.0046,.0003)
    for j in (0,1):
        ribbon(o,palm,range(1,9),.28+j*2.59,.00099,'welt')
    # Four separate metacarpal lines, each ending in a gently compressed fingertip.
    for i,(rootx,rootz,dz,dx,r) in enumerate([(-.031,.076,.094,-.028,.0117),(-.009,.083,.101,-.008,.0119),(.014,.079,.094,.013,.0111),(.035,.068,.084,.032,.00985)]):
        if side<0:dx*=.8;dz*=(1-.027*i)
        values=[(-.132,.022,1.08,.99),(-.043,.022,1.096,1.11),(.016,.022,1.06,1.18),(.154,.019,.976,.985),(.32,.016,.92,.966),(.357,.015,.97,.931),(.397,.0151,1.005,1.014),(.448,.0153,.968,.948),(.56,.0136,.924,.911),(.638,.0125,.867,.84),(.68,.012,.916,.929),(.741,.0116,.853,.85),(.869,.0106,.823,.804),(.928,.0102,.785,.747),(.974,.0098,.595,.533),(1,.0097,.33,.32),(1.009,.0096,.116,.14)]
        rows=[row(rootx+dx*f+.0014*sin(f*pi),y+(i==1)*.0004,rootz+f*dz,r*w,r*h) for f,y,w,h in values]
        fun=loft(o,'glove',rows,Y,24,.23,.086,floor)
        for j in (.185,pi-.185):ribbon(o,fun,range(2,15),j,.00068,'welt')
        strip(o,'welt',[fun(14,k*pi/10) for k in range(11)],.00043,6)
        for k in (5,7,9):crease(o,fun,k,pi/2,.83,.00043,'welt')
        crease(o,fun,12,pi/2,.72,.00049,'buff')
    th=[row(*r) for r in [(-.019,.03,.008,.02,.019),(-.031,.024,.021,.02,.021),(-.043,.021,.033,.02,.019),(-.052,.018,.042,.017,.016),(-.057,.015,.048,.015,.0138),(-.062,.014,.051,.015,.0137),(-.071,.013,.057,.014,.012),(-.078,.0125,.061,.013,.012),(-.084,.013,.065,.0133,.012),(-.094,.012,.07,.012,.01),(-.101,.011,.073,.011,.009),(-.106,.0105,.075,.008,.007),(-.109,.0102,.077,.004,.004)]]
    thumb=loft(o,'pad',th,Y,24,.31,.06,floor)
    for j in (.24,2.85):ribbon(o,thumb,range(1,12),j,.00082,'welt')
    for k in (4,7):crease(o,thumb,k,pi/2,.9)
    strip(o,'buff',[palm(i,pi/2+side*.83,.0006) for i in range(2,5)]+[thumb(2,1.69),thumb(3,1.7),thumb(4,1.72)],.00125)
    cuff(o,(0,.043,-.015),(-.14*side,-.592,.795),Y,side,side<0)
    o.finish('Bodenhand'+('R' if side>0 else 'L'),(.205*side,0,0),True,True)
def power():
    o=Model()
    # Long axis from wrist to knuckle fan. Finger breadth runs along the tool.
    wrist=V((.075,-.04,-.079))
    axis=V((-.38,.34,.82)).normalized()
    palm=loft(o,'glove',[(.091,-.05,-.094,.034,.022),(.08,-.041,-.084,.036,.025),(.069,-.034,-.071,.037,.026),(.058,-.026,-.058,.039,.025),(.046,-.016,-.039,.044,.021),(.046,-.013,-.024,.043,.021),(.047,-.011,-.008,.042,.022),(.047,-.01,.012,.039,.022),(.045,-.012,.025,.036,.022),(.041,-.012,.037,.028,.018),(.04,-.009,.045,.018,.012)],X,36,.36,.065)
    for j in (-1,0,1):
        phi=pi/2+j*.53
        strip(o,'buff',[palm(i,phi,.0005) for i in range(2,10)],.0011)
        stitch(o,[palm(i,phi,.0015) for i in range(2,10)],.0041,.00031)
    # Four finger pads, increasing reach from little finger to index. Clear 23 mm radius tool.
    for j,(z,r,L) in enumerate([(.0345,.01155,1),(.011,.01185,1.035),(-.0123,.01118,.95),(-.0346,.0102,.795)]):
        h=.0241+r
        def around(deg,rad,w,dep,offs=0):
            a=math.radians(deg*L);return (rad*cos(a),-rad*sin(a),z+offs,r*w,r*dep)
        rings=[(.044,-.006,z,.014,.0117),(.042,-.018,z,.013,.012),around(36,h+.005,1.12,1.03),around(54,h+.002,1.065,1.01),
        around(69,h,.95,.97),around(83,h,.98,.98),around(94,h,1.04,1.01),around(108,h-.0004,.98,.951),around(125,h-.001,.918,.94,.0003),
        around(142,h-.0008,.929,.92,.00063),around(155,h-.001,.953,.93,.00066),around(163,h-.001,.956,.94,.0008),around(177,h-.001,.918,.89,.00088),
        around(192,h-.001,.86,.872,.0011),around(205,h-.001,.809,.821,.0013),around(212,h-.0014,.667,.681,.0015),
        around(216,h-.0014,.38,.45,.0018),around(218,h-.0017,.18,.21,.0018)]
        finger=loft(o,'glove',rings,Z,24,.24,.082)
        for a in (.96,-.96):ribbon(o,finger,range(2,16),a,.00066,'welt')
        for k in (4,7,9,12):
            crease(o,finger,k,0,.86,.00054,'welt')
            crease(o,finger,k-1,0,.62,.00064,'buff')
        strip(o,'buff',[finger(i,.17,.00024) for i in range(13,17)],.0008,6)
    thumb=loft(o,'pad',[(.068,-.017,-.057,.021,.02),(.059,.002,-.044,.021,.019),(.048,.014,-.033,.02,.016),(.038,.024,-.024,.017,.016),(.033,.028,-.018,.016,.015),(.025,.033,-.006,.015,.014),(.018,.035,.004,.014,.014),(.012,.036,.015,.0145,.0133),(.009,.037,.02,.013,.012),(.007,.037,.027,.0128,.012),(.002,.037,.038,.012,.0113),(-.001,.0365,.043,.011,.009),(-.003,.036,.047,.008,.007),(-.004,.036,.049,.004,.003)],Y,30,.19,.072)
    for a in (.58,2.76):ribbon(o,thumb,range(2,13),a,.00089,'welt')
    for k in (3,5,8):crease(o,thumb,k,1.92,.74,.00059,'welt')
    strip(o,'buff',[thumb(k,1.14) for k in range(1,10)],.001,9)
    cuff(o,wrist,(-.427,.389,.775),(.56,.83,-.034))
    o.finish('GriffhandR',(0,.352,0),True,True)
def light(uv=False):
    o=Model()
    b='navy' if uv else 'field'
    o.turn(b,(0,0,0),Z,[(-.126,.022),(-.12,.024),(.061,.024),(.066,.027),(.072,.027),(.08,.034),(.095,.044),(.124,.044),(.13,.041)],48,.59)
    for i in range(10):
        o.ring('rubber' if uv else 'black',(0,0,-.088+i*.0143),Z,.0025,.0236,.0248,36,.0006,.29)
    for a in range(22):
        t=tau*a/22
        x=.024*cos(t);y=.024*sin(t)
        if abs(x)<.01 and y>0:continue
        o.rod(b,(x,y,-.021),Z,.132,.0009,7,.00023,.62)
    o.ring('bronze',(0,0,.066),Z,.009,.025,.029,40,.001,.67)
    o.ring('black',(0,0,.096),Z,.006,.04,.046,48,.001,.69)
    for i in range(4):o.ring(b,(0,0,.101+.005*i),Z,.003,.043,.0461,48,.0007,.65)
    o.ring('bronze' if not uv else 'iron',(0,0,.125),Z,.01,.038,.047,48,.002,.9)
    o.rod('uviol' if uv else 'lamp',(0,0,.131),Z,.004,.039,42,.0008,.05)
    if uv:
        o.turn('navy',(0,0,0),Z,[(.127,.046),(.136,.047),(.167,.046),(.171,.043),(.172,.041),(.172,.039),(.134,.039),(.127,.04)],44,.4,True)
        o.ring('iodine',(0,0,.146),Z,.008,.046,.048,44,.0014)
        for k in (-2,-1,0,1,2):
            o.rod('black',(k*.013,0,.165),Y,2*math.sqrt(.041**2-(k*.013)**2),.0014,8,.00034)
    # Spring switch, split bail, knurled cap and captive leather loop.
    o.box('bronze',(0,.023,.038),(.018,.006,.046),.003)
    o.box('switch',(0,.027,.039),(.013,.005,.021),.002)
    for j in range(5):o.box('iron',(0,.0296,.034+j*.0024),(.011,.001,.0012),.0002)
    for z in (.018,.056):o.screw((0,.0262,z),Y,.0024,'steel')
    o.turn('bronze' if not uv else 'iron',(0,0,0),Z,[(-.131,.019),(-.129,.026),(-.126,.027),(-.102,.027),(-.101,.025),(-.099,.024)],40,.74)
    for i in range(36):
        a=tau*i/36
        o.rod('patina' if not uv else 'cold',(.0268*cos(a),.0268*sin(a),-.115),Z,.017,.00085,6,.00021,.69)
    o.ring('black',(0,0,-.129),Z,.005,.013,.024,36,.0011)
    o.rod('switch' if not uv else 'iodine',(0,0,-.132),Z,.005,.013,32,.001)
    o.box('bronze',(0,-.003,-.136),(.019,.003,.003),.0005)
    o.hoop('patina',(0,-.028,-.121),X,.009,.0018,20,7)
    o.curve('welt',[(0,-.033,-.124),(-.004,-.043,-.119),(-.004,-.059,-.112),(-.004,-.065,-.111),(.002,-.071,-.112),(.007,-.064,-.12),(.003,-.041,-.131),(.001,-.034,-.126)],.0026,8,True,.31)
    o.finish('Filterlampe' if uv else 'Stablicht',(.26 if uv else 0,.352,0),True,True)
brace(-1);brace(1);power();light();light(True)
save('Handstudie')

