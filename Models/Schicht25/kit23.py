"""Shared validation and original modelling helpers for the room fixtures."""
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
temp_export=prepare()
def newmat(name,h,k):
    palette[name]=(h,k)
    mat=bpy.data.materials.new(name)
    mat.diffuse_color=tuple((c/255)**2.2 for c in bytes.fromhex(h))+(1,)
    mat.roughness=.72;mats[name]=mat

def sections(o,mat,rows,n=24,relief=None,wear=.035,axis=Y,origin=(0,0,0)):
    # Elliptical sections in anatomical space. Coordinates and texture scale follow the garment.
    pp=[];ff=[];uv=[]
    if axis==Y:a,b,d=V(X),V(NZ),V(Y)
    else:a,b,d=axisframe(axis)
    for i,rec in enumerate(rows):
        h,rx,rz,*c=rec
        cx=c[0] if c else 0
        cz=c[1] if len(c)>1 else 0
        for j in range(n):
            angle=tau*j/n
            x=cx+rx*cos(angle);z=cz-rz*sin(angle)
            if relief:x,h0,z=relief(x,h,z,angle,i)
            else:h0=h
            pp.append(V(origin)+a*x+d*h0-b*z)
    for i in range(len(rows)-1):
        for j in range(n):
            r=i*n+j;l=i*n+(j+1)%n;lo,hi=rows[i][0],rows[i+1][0]
            ff.append((r,l,l+n,r+n))
            w=tau*(rows[i][1]+rows[i][2]+rows[i+1][1]+rows[i+1][2])*.25
            x0=j*w/n;x1=(j+1)*w/n
            uv.append([(x0,lo),(x1,lo),(x1,hi),(x0,hi)])
    for i in [0,len(rows)-1]:
        f=list(range(i*n,i*n+n))
        if i==0:f.reverse()
        ff.append(f);uv.append([(pp[t].dot(a),pp[t].dot(b)) for t in f])
    o.add(mat,pp,ff,wear,uvs=uv)
def patch(o,mat,fn,nx,ny,w,h,thickness=.003,wear=.022):
    # Closed, gently draped cloth or curved metal. fn(u,v) maps to front surface.
    pts=[];faces=[];uv=[];count=(nx+1)*(ny+1)
    def idx(i,j):return j*(nx+1)+i
    def normal(u,v):
        du=V(fn(min(1,u+.0003),v))-V(fn(max(0,u-.0003),v))
        dv=V(fn(u,min(1,v+.0003)))-V(fn(u,max(0,v-.0003)))
        return du.cross(dv).normalized()
    for side in [0,1]:
        for j in range(ny+1):
            v=j/ny
            for i in range(nx+1):
                u=i/nx
                pts.append(V(fn(u,v))-normal(u,v)*(side*thickness))
        for j in range(ny):
            for i in range(nx):
                a=idx(i,j)+side*count;b=a+nx+1
                face=[a,a+1,b+1,b]
                tex=[(w*i/nx,h*j/ny),(w*(i+1)/nx,h*j/ny),(w*(i+1)/nx,h*(j+1)/ny),(w*i/nx,h*(j+1)/ny)]
                if side:face.reverse();tex.reverse()
                faces.append(face);uv.append(tex)
    rim=[idx(i,0) for i in range(nx)]+[idx(nx,j) for j in range(ny)]+[idx(i,ny) for i in range(nx,0,-1)]+[idx(0,j) for j in range(ny,0,-1)]
    for i,a in enumerate(rim):
        b=rim[(i+1)%len(rim)];dist=(pts[a]-pts[b]).length
        faces.append((a,a+count,b+count,b));uv.append([(0,0),(0,thickness),(dist,thickness),(dist,0)])
    o.add(mat,pts,faces,wear,uvs=uv)
def seam(o,mat,fn,r=.0015,steps=22,n=6):
    o.curve(mat,[fn(i/steps) for i in range(steps+1)],r,n)
def pins(o,mat,x,y,z,axis=NZ,r=.004):
    for u in (-1,1):
        for v in (-1,1):o.rod(mat,(u*x,v*y,z),axis,.004,r,8,.0006)
def orbit(mat,o,c,axis,length,r,wear=.6):
    o.rod(mat,c,axis,length,r,16,.0015,wear)
def dripfoot(o,x,z,mat='black'):
    o.rod(mat,(x,.011,z),Y,.022,.026,14,.002,.68)
newmat('oxblood','73342b',9);newmat('faded','aeb5a6',2);newmat('toile','385979',6)
newmat('enamelWhite','d4d7c6',8);newmat('enamelBlue','314c62',8)
newmat('mulch','443526',7);newmat('softBlack','23221e',8)
newmat('canvas','898273',6);newmat('file','b59d65',5);newmat('gauze','ded8b9',6)
newmat('primer','6f3128',2);newmat('greenGrey','7b8977',2)
newmat('bottle','673817',8);newmat('polished','bb9254',4)
newmat('coal','2b302e',7);newmat('thread','a69973',6)

