"""One continuous casting from the existing 25a wall relief. Voxel fuse in metric units, simplify, check facing, export with continuous grain."""
from pathlib import Path
import bpy,bmesh,sys,struct,math,json
from mathutils import Vector
src=Path(__file__).resolve().parent
bpy.ops.wm.open_mainfile(filepath=str(src.parent/'Schicht25'/'Wandguss25.blend'))
o=bpy.data.objects['Amtsguss25']
bpy.ops.object.select_all(action='DESELECT')
o.select_set(True);bpy.context.view_layer.objects.active=o
o.name='Amtsguss26'
# A single shell eliminates the doubled surfaces between the old pressed components.
o.data.remesh_voxel_size=.0018
o.data.remesh_voxel_adaptivity=0.0
o.data.use_remesh_fix_poles=False
o.data.use_remesh_preserve_volume=False
bpy.ops.object.voxel_remesh()
print('fused',len(o.data.polygons),flush=True)
def mod(t,**props):
    m=o.modifiers.new(t,t)
    for k,v in props.items():setattr(m,k,v)
    bpy.ops.object.modifier_apply(modifier=m.name)
mod('SMOOTH',factor=.67,iterations=4)
mod('DECIMATE',ratio=min(1.,52000/len(o.data.polygons)),use_collapse_triangulate=True)
me=o.data
bm=bmesh.new();bm.from_mesh(me)
# Keep only the main connected casting. Discard trapped interior shells of the original overlaps.
visited=set()
def region(v):
    found={v};queue=[v]
    while queue:
        p=queue.pop()
        for e in p.link_edges:
            n=e.other_vert(p)
            if n not in found:found.add(n);queue.append(n)
    return found
shells=[]
for v in bm.verts:
    if v in visited:continue
    s=region(v);shells.append(s);visited|=s
largest=max(shells,key=len)
print('shells',len(shells),'discarded',len(visited)-len(largest),flush=True)
bmesh.ops.delete(bm,geom=list(visited-largest),context='VERTS')
bmesh.ops.triangulate(bm,faces=list(bm.faces))
bmesh.ops.recalc_face_normals(bm,faces=list(bm.faces))
bm.normal_update()
assert bm.calc_volume(signed=True)>0
assert all(e.is_manifold for e in bm.edges)
bm.to_mesh(me);bm.free()
me.materials.clear();me.materials.append(bpy.data.materials['sicke'])
for p in me.polygons:p.use_smooth=True;p.material_index=0
me.set_sharp_from_angle(angle=math.radians(49));me.update()
uv=me.uv_layers.new(name='Schnitt')
def game(v):return (v.x,v.z,-v.y)
# Mild curvature tint. Triangle projection aligns the texture on the front and along the shoulder seams.
rows=[];inds=[];area=0
for p in me.polygons:
    axes=sorted(range(3),key=lambda j:abs(game(p.normal)[j]))[:2]
    axes.sort()
    area+=p.area
    for i in p.loop_indices:
        v=me.vertices[me.loops[i].vertex_index]
        q=game(v.co)
        n=me.corner_normals[i].vector
        if n.dot(p.normal)<.37:n=p.normal
        edge=max(0,min(1,(1-p.normal.dot(v.normal))*6.1))
        occl=.86+min(.14,-q[2]*1.8)
        pair=(q[axes[0]],q[axes[1]])
        uv.data[i].uv=pair
        inds.append(len(rows))
        rows.append(struct.pack('<10f4B',*q,*game(n),*pair,edge,occl,153,145,123,12))
name=o.name;out=src/'mesh'/(name+'.bin')
with out.open('wb') as f:
    f.write(struct.pack('<ii',len(rows),len(inds)));f.write(b''.join(rows));f.write(struct.pack('<%di'%len(inds),*inds))
(src/'Wandguss26.json').write_text(json.dumps({name:dict(vertices=len(me.vertices),triangles=len(inds)//3,shells=1,open_edges=0,area=area)},indent=2))
bpy.context.preferences.filepaths.save_version=0
bpy.ops.wm.save_as_mainfile(filepath=str(src/'Wandguss26.blend'))
print('done',len(inds)//3,flush=True)
