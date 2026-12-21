"""Blender 5.3. Run in a fresh background session. All dimensions in metres."""
import bpy, bmesh, math, random, struct, os
from mathutils import Vector, Matrix
from mathutils.bvhtree import BVHTree
from math import sin,cos,pi,radians
bpy.ops.wm.read_factory_settings(use_empty=True)
random.seed(17)
directory=os.path.dirname(os.path.abspath(__file__))
palette={'Enamel':'355653','Trim':'8c7651','Brass':'c39659','Steel':'616862','Black':'221f1c','Bone':'e4d7b4','Scarlet':'923929','Recess':'131c1c','Duct':'46534e','Wire':'46382c','Glow':'ffe0a2','Walnut':'6b4935'}
mats={}
for k,v in palette.items():
    m=bpy.data.materials.new(k)
    m.diffuse_color=tuple((int(v[i:i+2],16)/255)**2.2 for i in [0,2,4])+(1,)
    m.metallic=.67 if k in ['Brass','Trim','Steel'] else .1
    m.roughness=.38 if k in ['Brass','Bone','Black'] else .65
    mats[k]=m
parts={}
def group(name,x=0,h=0,d=0):
    global part
    part=bpy.data.objects.new(name,None)
    bpy.context.scene.collection.objects.link(part)
    part.location=x,d,h
    part.empty_display_size=.06
    parts[name]=part
def finish(b,k,x,h,d,r,rot,name):
    if r:
        bmesh.ops.bevel(b,geom=list(b.edges),offset=r,segments=2,affect='EDGES',clamp_overlap=True)
    b.normal_update()
    mesh=bpy.data.meshes.new(name)
    b.to_mesh(mesh)
    b.free()
    mesh.materials.append(mats[k])
    o=bpy.data.objects.new(name,mesh)
    bpy.context.scene.collection.objects.link(o)
    o.parent=part
    o.location=Vector((x,d,h))-part.location
    o.rotation_euler=rot
    return o
def box(k,x,h,d,w,H,t,r=.003,angle=0,tilt=0,name='Fold'):
    b=bmesh.new()
    bmesh.ops.create_cube(b,size=1)
    bmesh.ops.scale(b,vec=(w,t,H),verts=list(b.verts))
    return finish(b,k,x,h,d,min(r,.44*min(w,H,t)),(tilt,angle,0),name)
def disc(k,x,h,d,r,t,N=48,bev=.002,axis='y'):
    b=bmesh.new()
    if N<=16 or r<.02 or part.name in ("DeskLamp","Spool"):bev=0
    if part.name in ("DeskLamp","Spool"):N=min(N,36)
    bmesh.ops.create_cone(b,cap_ends=True,segments=N,radius1=r,radius2=r,depth=t)
    return finish(b,k,x,h,d,min(bev,.36*t),((pi/2 if axis=='y' else 0),(pi/2 if axis=='x' else 0),0),'Turned')
def line(k,a,b,r,N=12):
    a,b=Vector(a),Vector(b)
    v=b-a
    o=disc(k,*((a+b)*.5),r,v.length,N,.0006,'z')
    o.rotation_euler=Vector((v.x,v.z,v.y)).to_track_quat('Z','Y').to_euler()
def rivet(x,h,d,R=.012):
    disc('Steel',x,h,d,R,.008,12)
    box('Black',x,h,d-.004,R*1.41,.002,.001,0,random.uniform(-1,1))
def grille(x,h,d,w,H,count):
    box('Recess',x,h,d,w,H,.028,.008)
    for i in [-1,1]:
        box('Duct',x+i*(w/2-.022),h,d-.031,.043,H,.067,.006)
        box('Duct',x,h+i*(H/2-.022),d-.031,w-.086,.043,.067)
        for j in [-1,1]:rivet(x+i*(w/2-.023),h+j*(H/2-.044),d-.068)
    for n in range(count):
        y=h-H/2+.065+n*(H-.13)/(count-1)
        box('Duct' if n%6 else 'Steel',x,y,d-.028,w-.088,.012,.062,.002,0,.51,'Louvre')
    box('Duct',x,h,d-.063,.021,H-.09,.02)
group('Housing')
box('Black',0,.12,-.155,1.56,.23,.55,.033)
box('Enamel',0,1.24,-.154,1.51,2.14,.47,.045)
for h in [.22,2.3]:
    box('Duct',0,h,-.16,1.57,.087,.52,.014)
    box('Trim',0,h+.016,-.424,1.51,.012,.008)
for x in [-.71,.71]:
    box('Duct',x,1.25,-.4,.058,1.99,.052,.01)
    for h in [.32,.83,1.3,1.92,2.19]:rivet(x,h,-.429)
    for h in [2.4,2.54,2.64]:
        disc('Trim',x*.66,h,-.16,.093,.052,32,.005,'z')
    disc('Wire',x*.66,2.65,-.16,.067,.68,32,.006,'z')
box('Recess',0,1.686,-.394,1.335,1.009,.044,.02)
box('Enamel',0,1.686,-.421,1.306,.982,.05,.024)
box('Trim',0,2.079,-.452,.79,.124,.022,.008)
box('Black',0,2.079,-.467,.762,.1,.011)
for s in [-1,1]:
    rivet(s*.356,2.079,-.474)
    x=s*.33
    for k,r,d,t in [('Black',.295,-.46,.04),('Trim',.28,-.488,.03),('Brass',.259,-.504,.014),('Black',.249,-.511,.01),('Bone',.237,-.518,.008)]:
        disc(k,x,1.67,d,r,t,96)
    for n in range(31):
        a=radians(-120+8*n)
        big=n%6==0
        R=.203 if big else .212
        box('Black',x+R*sin(a),1.67+R*cos(a),-.523,.008 if big else .003,.043 if big else .019,.002,0,a)
    for n in range(8):
        a=n*pi/4
        rivet(x+.27*sin(a),1.67+.27*cos(a),-.505,.009)
    box('Black',x,1.30,-.45,.42,.092,.019,.008)
    for n in [-1,1]:rivet(x+n*.18,1.30,-.464,.008)
grille(0,.558,-.398,1.31,.53,10)
box('Black',0,1.015,-.399,1.31,.343,.026)
for x in [-.63,.63]:box('Trim',x,1.015,-.495,.044,.355,.215,.008)
for i in [-1,0,1]:
    x=.39*i
    box('Enamel',x,1.015,-.42,.373,.303,.025,.009)
    box('Bone',x,1.106,-.44,.321,.079,.014)
    for s in [-1,1]:rivet(x+.145*s,1.106,-.448,.006)
    disc('Black',x,.965,-.455,.073,.052)
    disc('Trim',x,.965,-.489,.054,.021,8)
    disc('Steel',x,.965,-.505,.034,.02)
for s in [-1,1]:
    x=.33*s
    group('Supply' if s<0 else 'Spare',x,1.67,-.533)
    box('Scarlet',x,1.735,-.532,.014,.235,.011,.003)
    disc('Trim',x,1.67,-.55,.099,.022)
    disc('Black',x,1.67,-.595,.088,.079,64,.009)
    for n in range(32):
        a=n*pi/16
        box('Black',x+.087*sin(a),1.67+.087*cos(a),-.595,.009,.009,.062,.003,a)
    disc('Brass',x,1.67,-.637,.053,.01)
    box('Black',x,1.67,-.649,.034,.134,.03,.008)
    box('Bone',x,1.714,-.665,.006,.029,.003)
group('Blind',0,1.015,-.56)
box('Duct',0,1.015,-.565,1.203,.35,.048,.009)
for y in [.875,.908,1.12,1.153]:box('Enamel',0,y,-.592,1.14,.017,.021)
for x in [-.187,.187]:
    disc('Trim',x,1.014,-.614,.047,.049)
    disc('Brass',x,1.014,-.655,.023,.067)
line('Brass',(-.216,1.014,-.687),(.216,1.014,-.687),.024,36)
line('Black',(-.162,1.014,-.687),(.162,1.014,-.687),.029,36)
for x in [-.478,.478]:
    box('Black',x,1.015,-.594,.186,.084,.013)
for i in range(3):
    x=.39*(i-1)
    group('Blade'+str(i),x,.965,-.51)
    line('Brass',(x,.965,-.508),(x,.965,-.585),.014)
    disc('Black',x,.965,-.59,.023,.067,24,.005,'x')
group('Screen',1.72,1.18,.16)
box('Recess',1.72,1.18,.168,1.68,2.36,.063,.008)
for h in [.60,1.75]:grille(1.72,h,.095,1.649,1.148,19)
for x in [.9,2.54]:
    box('Duct',x,1.18,.09,.04,2.36,.128)
group('Surround')
for x in [.844,2.593]:
    box('Duct',x,1.26,-.006,.082,2.52,.055,.006)
    for h in [.15,1.17,2.3]:rivet(x,h,-.037)
grille(1.72,2.66,.08,1.66,.57,9)
group('Sconce')
for x in [-.26,.26]:
    line('Steel',(x,2.45,-.29),(x,2.45,-.696),.018)
    disc('Black',x,2.428,-.689,.071,.06,36,.007,'x')
line('Glow',(-.26,2.428,-.689),(.26,2.428,-.689),.047,48)
box('Enamel',0,2.50,-.685,.68,.052,.22,.022)
for i in range(-4,5):line('Trim',(i*.052,2.47,-.739),(i*.052,2.386,-.739),.004)
# Compact work light and cable on the return desk
group('DeskLamp')
disc('Black',0,0,0,.148,.037,48,.009,'z')
disc('Trim',0,.024,0,.1,.027,48,.007,'z')
for a,b in [((0,.027,0),(0,.31,0)),((0,.31,0),(-.21,.5,.13)),((-.21,.5,.13),(-.21,.44,.13))]:
    line('Trim',a,b,.015)
    disc('Black',*b,.032,.048)
for i in range(13):
    disc('Enamel',-.21,.436-i*.008,.13,.048+.092*(i/12)**1.6,.013,48,.003,'z')
disc('Brass',-.21,.334,.13,.145,.013,64,.003,'z')
disc('Glow',-.21,.32,.13,.102,.016,48,.004,'z')
group('Spool')
for side in [-1,1]:
    disc('Walnut',0,.24,.191*side,.233,.025,48,.006)
    disc('Steel',0,.24,.213*side,.084,.022,24,.003)
    disc('Black',0,.24,.227*side,.044,.008,24,.002)
    for n in range(6):
        a=n*pi/3
        rivet(.165*sin(a),.24+.165*cos(a),.206*side)
for i in range(-9,10):disc('Wire',0,.24,i*.018,.178+.004*sin(i),.019,48,.007)
for s in [-1,1]:box('Walnut',s*.191,.045,0,.1,.09,.46,.008)
parts['Blind'].location.y-=.088
bpy.context.view_layer.update()
bpy.context.preferences.filepaths.save_version=0
bpy.ops.wm.save_as_mainfile(filepath=os.path.join(directory,'Regler.blend'))
# Export the assembled parts with local pivots. Store cavity occlusion, bevel mask and stock in vertex colours.
objects=[o for o in bpy.context.scene.objects if o.type=='MESH']
vs=[];faces=[]
for o in objects:
    start=len(vs)
    vs.extend(o.matrix_world@v.co for v in o.data.vertices)
    faces.extend(tuple(start+i for i in p.vertices) for p in o.data.polygons)
tree=BVHTree.FromPolygons(vs,faces)
def shade(p,n):
    t=n.orthogonal().normalized()
    b=n.cross(t)
    ao=0
    for i in range(8):
        a=i*2.39996
        d=n*(.28+.09*i)+t*sin(a)+b*cos(a)
        hit=tree.ray_cast(p+n*.0005,d,.163)[3]
        if hit!=None:ao+=1-hit/.163
    return int(255-19*ao)
def vec(f,p): f.write(struct.pack('<fff',p.x,p.z,p.y))
with open(os.path.join(directory,'Regler.bin'),'wb') as f:
    f.write(struct.pack('<i',len(parts)))
    for name,parent in parts.items():
        f.write(bytes([len(name)])+name.encode())
        vec(f,parent.location)
        rows=[];inds=[]
        for o in parent.children:
            m=o.data
            color=bytes.fromhex(palette[o.active_material.name])
            lookup={}
            for tri in m.loop_triangles:
                n=(o.matrix_world.to_3x3()@tri.normal).normalized()
                rim=int(255*min(1,(1-max(abs(c) for c in tri.normal))*8))
                for i in (0,2,1):
                    idx=tri.vertices[i]
                    key=(idx,*[round(c,4) for c in n])
                    if key not in lookup:
                        lookup[key]=len(rows)
                        p=o.matrix_world@m.vertices[idx].co
                        rows.append((p-parent.location,n,color,shade(p,n),rim,list(palette).index(o.active_material.name)))
                    inds.append(lookup[key])
        print(name,len(rows),'vertices',len(inds)//3,'triangles',flush=True)
        f.write(struct.pack('<ii',len(rows),len(inds)))
        for p,n,c,ao,rim,stock in rows:
            vec(f,p);vec(f,n);f.write(c+bytes([ao,rim,stock]))
        f.write(struct.pack('<%di'%len(inds),*inds))
