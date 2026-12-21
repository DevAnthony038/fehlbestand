"""Original FEHLBESTAND assets. All dimensions in metres. Blender 5.3, bundled modules only."""
import bpy,bmesh,math,random,struct,csv,json
from math import sin,cos,pi,tau
from mathutils import Vector as V,Matrix as M
from mathutils.bvhtree import BVHTree
from pathlib import Path
from functools import lru_cache

root=Path(__file__).resolve().parent
bpy.ops.wm.read_factory_settings(use_empty=True)
sc=bpy.context.scene
sc.unit_settings.system='METRIC'
sc.unit_settings.length_unit='METERS'
random.seed(1719)
palette={
 # RGB is the approximate working albedo under a neutral inspection lamp.
 'oak':('94653e',1),'pine':('b58b58',1),'dark':('593927',1),'walnut':('70462d',1),'end':('815632',1),
 'oxide':('83402a',2),'field':('536352',2),'slate':('42585b',2),'green':('284740',2),'navy':('253843',2),
 'khaki':('847a53',2),'cream':('cbbd91',2),'red':('9f3923',2),'blue':('385977',2),'milk':('c6c3a9',2),
 'iron':('454849',3),'cold':('666c6d',3),'black':('222827',3),'steel':('878888',3),'edge':('a69e8c',3),
 'brass':('b38a4a',4),'bronze':('775830',4),'gold':('e2bd70',4),'copper':('a35d36',4),
 'paper':('d9c99d',5),'kraft':('ad8b59',5),'creamPaper':('eee0b9',5),'stamp':('89382c',5),'ink':('292621',5),
 'linen':('b4a789',6),'cloth':('6b6d59',6),'grey':('76796e',6),'tape':('596a7b',6),
 'rubber':('1b1b19',7),'gap':('111615',7),'graphite':('383b38',7),
 'ceramic':('ccc5aa',8),'glass':('537573',8),'umber':('744925',8),'enamel':('233737',8),
 'leather':('643e29',9),'wine':('67322b',9),'archive':('404c3e',9),'darkblue':('354455',9),'tan':('93704a',9),
 'lamp':('ffe6a9',10),'signal':('ffe1a3',10),'ruby':('f46337',10),'jade':('9ee4b6',10)
}
mats={}
for name,(h,k) in palette.items():
    mat=bpy.data.materials.new(name)
    mat.diffuse_color=tuple((c/255)**2.2 for c in bytes.fromhex(h))+(1,)
    mat.metallic={3:.72,4:.84}.get(k,.05)
    mat.roughness={3:.47,4:.37,8:.34,9:.64}.get(k,.79)
    mats[name]=mat

def game(v):return (v.x,v.z,-v.y)
def blender(v):return (v[0],-v[2],v[1])
def rot(axis,angle):return M.Rotation(angle,3,axis)
def axisframe(n):
    n=V(n).normalized()
    u=n.orthogonal().normalized()
    v=n.cross(u)
    return u,v,n

@lru_cache(None)
def blank(w,h,d,r,seg):
    bm=bmesh.new();bmesh.ops.create_cube(bm,size=1)
    for v in bm.verts:v.co=V((v.co.x*w,v.co.y*h,v.co.z*d))
    if r>0:bmesh.ops.bevel(bm,geom=list(bm.edges),offset=min(r,min(w,h,d)*.455),segments=seg,affect='EDGES',profile=.5)
    bm.verts.index_update();bm.normal_update()
    points=[v.co.copy() for v in bm.verts]
    faces=[tuple(v.index for v in f.verts) for f in bm.faces]
    edges=[max(abs(v) for v in f.normal)<.9999 for f in bm.faces]
    bm.free();return points,faces,edges

class Model:
    def __init__(self):
        self.v=[];self.f=[];self.props=[];self.used=[];self.uvs=[]
    def add(self,mat,points,faces,wear=0,edges=None,uvs=None,grain=None):
        k=len(self.v)
        if mat not in self.used:self.used.append(mat)
        self.v.extend(blender(v) for v in points)
        off=(random.uniform(-1.5,1.5),random.uniform(-1.5,1.5))
        for i,f in enumerate(faces):
            self.f.append(tuple(k+a for a in f))
            self.props.append((mat,wear if edges is None or edges[i] else wear*.036,off,grain))
            self.uvs.append(uvs[i] if uvs else None)
    def box(self,m,c,s,r=.003,R=None,wear=.64,seg=2,grain=None):
        v,f,edges=blank(*s,r,seg)
        center=V(c)
        pts=[center+(R@p if R is not None else p) for p in v]
        if grain is None and palette[m][1]==1:grain=max(range(3),key=lambda j:s[j])
        self.add(m,pts,f,wear,edges,grain=grain)
    def beam(self,m,a,b,w,h,r=.002,wear=.6):
        a,b=V(a),V(b);d=b-a
        u,v,n=axisframe(d)
        self.box(m,(a+b)*.5,(w,h,d.length),r,M((u,v,n)).transposed(),wear)
    def turn(self,m,c,axis,profile,n=24,wear=.52,closed=False,phase=0):
        c=V(c);u,v,d=axisframe(axis)
        pts=[];faces=[];uv=[];edges=[];rows=len(profile)
        for t,r in profile:
            pts.extend(c+t*d+(cos(phase+j*tau/n)*u+sin(phase+j*tau/n)*v)*r for j in range(n))
        for i in range(rows if closed else rows-1):
            t,r=profile[i];t2,r2=profile[(i+1)%rows]
            dr=math.hypot(t2-t,r2-r)
            for j in range(n):
                a=i*n+j;b=i*n+(j+1)%n;h=(i+1)%rows*n
                faces.append((a,b,h+(j+1)%n,h+j))
                edges.append((abs(r-r2)>.00001 and dr<.018) or (n<=8 and abs(t2-t)<.04))
                start=j*tau/n;end=(j+1)*tau/n
                uv.append([(start*r,t),(end*r,t),(end*r2,t+dr),(start*r2,t+dr)])
        if not closed:
            for i in (0,rows-1):
                f=list(range(i*n,i*n+n))
                if i==0:f.reverse()
                faces.append(f);edges.append(False)
                uv.append([((pts[j]-c).dot(u),(pts[j]-c).dot(v)) for j in f])
        self.add(m,pts,faces,wear,edges,uv)
    def tube(self,m,a,b,r,n=20,bevel=.001,wear=.6,r2=None):
        a,b=V(a),V(b);end=r if r2 is None else r2
        l=(b-a).length;bev=min(r*.28,end*.28,l*.26,bevel)
        profile=[(0,r),(l,end)] if bev<.00015 else [(0,r-bev),(bev,r),(l-bev,end),(l,end-bev)]
        self.turn(m,a,b-a,profile,n,wear)
    def rod(self,m,c,axis,l,r,n=20,bevel=.001,wear=.6):
        c=V(c);a=V(axis).normalized()*l*.5
        self.tube(m,c-a,c+a,r,n,bevel,wear)
    def ring(self,m,c,axis,depth,inner,outer,n=28,bev=.0015,wear=.65):
        b=min(bev,depth*.3,(outer-inner)*.32);h=depth*.5
        p=[(-h,outer-b),(-h+b,outer),(h-b,outer),(h,outer-b),(h,inner),(-h,inner)]
        self.turn(m,c,axis,p,n,wear,True)
    def curve(self,m,path,r,N=10,loop=False,wear=.3):
        path=list(map(V,path));length=len(path);pts=[];faces=[];edges=[];uvs=[]
        u=None;t=0
        for i,p in enumerate(path):
            d=(path[(i+1)%length if loop else min(i+1,length-1)]-path[i-1 if loop or i>0 else 0]).normalized()
            if u is None or abs(u.dot(d))>.98:u=d.orthogonal().normalized()
            v=d.cross(u).normalized();u=v.cross(d).normalized()
            for j in range(N):pts.append(p+r*(u*cos(j*tau/N)+v*sin(j*tau/N)))
            if i>=length-1 and not loop:break
            dt=(path[(i+1)%length]-p).length
            for j in range(N):
                a=i*N+j;b=i*N+(j+1)%N;h=(i+1)%length*N
                faces.append((a,b,h+(j+1)%N,h+j));edges.append(j%5==1)
                u0=r*j*tau/N;u1=r*(j+1)*tau/N
                uvs.append([(u0,t),(u1,t),(u1,t+dt),(u0,t+dt)])
            t+=dt
        # The last ring is needed for an open path.
        if not loop:
            for i in (0,length-1):
                f=list(range(i*N,i*N+N))
                if not i:f.reverse()
                faces.append(f);edges.append(False)
                uvs.append([(cos(j*tau/N)*r,sin(j*tau/N)*r) for j in f])
        self.add(m,pts,faces,wear,edges,uvs)
    def hoop(self,m,c,axis,R,r,n=40,N=10,wear=.4):
        u,v,d=axisframe(axis);c=V(c)
        self.curve(m,[c+R*(u*cos(j*tau/n)+v*sin(j*tau/n)) for j in range(n)],r,N,True,wear)
    def screw(self,c,axis,r=.008,mat='steel'):
        c=V(c);u,v,a=axisframe(axis)
        self.rod(mat,c,a,r*.6,r,n=10,bevel=r*.2)
        q=random.uniform(0,pi)
        self.box('gap',c+a*r*.315,(r*1.35,r*.18,r*.05),0,M((u*cos(q)+v*sin(q),v*cos(q)-u*sin(q),a)).transposed())
    def bolt(self,c,axis,r=.011,mat='cold'):
        c=V(c);d=V(axis).normalized()
        self.rod('black',c+d*r*.1,d,r*.21,r*1.38,12,.0005)
        self.rod(mat,c+d*r*.53,d,r*.72,r,6,.0014,.95)
    def finish(self,name,layout=(0,0,0),ao=False,smooth=False):
        me=bpy.data.meshes.new(name);me.from_pydata(self.v,[],self.f);me.update()
        if me.validate():raise ValueError('Bad geometry '+name)
        ob=bpy.data.objects.new(name,me);sc.collection.objects.link(ob)
        for m in self.used:me.materials.append(mats[m])
        uv=me.uv_layers.new(name='Metre');attrs=me.attributes.new('wear','FLOAT','FACE')
        # Blender may move CustomData when layers are allocated. Resolve the final handles here.
        uv=me.uv_layers['Metre']
        for f,(mat,edge,offset,grain),coords in zip(me.polygons,self.props,self.uvs):
            f.material_index=self.used.index(mat);attrs.data[f.index].value=edge
            axes=sorted(range(3),key=lambda i:abs(game(f.normal)[i]))
            if grain is not None and grain in axes[:2] and axes[0]!=grain:axes[0],axes[1]=axes[1],axes[0]
            for j,l in enumerate(f.loop_indices):
                v=game(me.vertices[me.loops[l].vertex_index].co)
                q=coords[j] if coords else (v[axes[0]],v[axes[1]])
                uv.data[l].uv=(offset[0]+q[0],offset[1]+q[1])
        if smooth:
            for p in me.polygons:p.use_smooth=True
            me.set_sharp_from_angle(angle=math.radians(42))
            me.update()
        me.calc_loop_triangles()
        # AO stored per face, sampled in a short hemisphere, with no contribution from distant geometry.
        tree=BVHTree.FromPolygons(self.v,self.f) if ao else None
        rows=[];indices=[];bad=0;uvbad=0
        for p,(m,edge,_,_) in zip(me.polygons,self.props):
            h,category=palette[m];col=bytes.fromhex(h)
            k=1
            if tree:
                u,v,n=axisframe(p.normal)
                c=p.center+n*.0006
                for j in range(6):
                    a=j*2.3999;z=(j+.5)/6
                    d=n*z+(u*cos(a)+v*sin(a))*math.sqrt(1-z*z)
                    _,_,_,dist=tree.ray_cast(c,d,.16)
                    if dist is not None:k-=.075*(1-dist/.16)
            for l in p.loop_indices:
                a=me.vertices[me.loops[l].vertex_index].co
                normal=me.corner_normals[l].vector if smooth else p.normal
                if normal.dot(p.normal)<.38:normal=p.normal
                rows.append(struct.pack('<10f4B',*game(a),*game(normal),*uv.data[l].uv,edge,k,*col,category))
        for tri in me.loop_triangles:
            a,b,c=[me.vertices[i].co for i in tri.vertices]
            if (b-a).cross(c-a).dot(tri.normal)<=1e-12:bad+=1;continue
            u,v,w=[uv.data[i].uv for i in tri.loops]
            if abs((v-u).cross(w-u))<1e-12:uvbad+=1
            indices.extend(tri.loops)
        bm=bmesh.new();bm.from_mesh(me);open_edges=sum(not e.is_manifold for e in bm.edges);bm.free()
        report[name]=dict(vertices=len(self.v),triangles=len(indices)//3,materials=self.used,open_edges=open_edges,skipped=bad,uv_degenerate=uvbad,
          bounds=[[round(fn(p[i] for p in self.v),5) for i in range(3)] for fn in (min,max)])
        if open_edges or bad or uvbad:print('CHECK',name,open_edges,bad,uvbad)
        with (root/'mesh'/(name+'.bin')).open('wb') as f:
            f.write(struct.pack('<ii',len(rows),len(indices)));f.write(b''.join(rows))
            f.write(struct.pack('<%di'%len(indices),*indices))
        ob.location=blender(layout)
        return ob
X=(1,0,0);Y=(0,1,0);Z=(0,0,1);NX=(-1,0,0);NY=(0,-1,0);NZ=(0,0,-1)
report={}
def save(name):
    (root/(name+'.json')).write_text(json.dumps(report,indent=2))
    bpy.context.preferences.filepaths.save_version=0
    bpy.ops.wm.save_as_mainfile(filepath=str(root/(name+'.blend')))
    print(name,len(report),sum(o['triangles'] for o in report.values()),'triangles')

