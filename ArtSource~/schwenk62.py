"""Sample the exact existing hinge and wheel motion in the Blender assembly."""
from pathlib import Path
import bpy,sys,json,math
from mathutils import Matrix,Vector
from mathutils.bvhtree import BVHTree
root=Path(__file__).resolve().parent
bpy.ops.wm.open_mainfile(filepath=str(root/'Hof62.blend'),load_ui=False)
dep=bpy.context.evaluated_depsgraph_get()
groups={k:([],[],[]) for k in ('static','Blatt','Handrad')}
for o in bpy.context.scene.objects:
 if o.type!='MESH':continue
 vs,ts,names=groups.get(o['part'],groups['static'])
 ev=o.evaluated_get(dep);me=ev.to_mesh();me.calc_loop_triangles()
 off=len(vs)
 vs.extend(o.matrix_world@v.co for v in me.vertices)
 for t in me.loop_triangles:
  ts.append(tuple(i+off for i in t.vertices))
  names.append(o.name.split('.')[0])
 ev.to_mesh_clear()
vs,ts,labels=groups['static']
fixed=BVHTree.FromPolygons(vs,ts,all_triangles=True)
def rot(c,a,axis):return Matrix.Translation(c)@Matrix.Rotation(math.radians(a),4,axis)@Matrix.Translation(-Vector(c))
def e(x,a,b):
 v=min(1,max(0,(x-a)/(b-a)))
 return v*v*(3-2*v)
hits={}
steps=int(sys.argv[-1]);assert steps>1
for j in range(steps+1):
 t=j/steps
 angle=87*e(t,.19,.963)+1.2*math.sin(math.pi*e(t,.828,1))
 blade=rot((.6,-.108,0),angle,'Z')
 for key in ('Blatt','Handrad'):
  v,tri,n=groups[key]
  mx=blade if key=='Blatt' else blade@rot((.027188,-.177,-.02),-49*e(t,0,.25),'Y')
  moving=BVHTree.FromPolygons([mx@x for x in v],tri,all_triangles=True)
  for a,b in fixed.overlap(moving):
   pair=labels[a]+' / '+n[b]
   hits.setdefault(pair,set()).add(round(angle,2))
res={'samples':steps+1,'pairs':{k:sorted(v) for k,v in hits.items()}}
(root.parent/'Test~'/'schwenk62.json').write_text(json.dumps(res,indent=1,ensure_ascii=False),'utf8')
print('Motion',steps+1,'poses',len(hits),'pairs')
for k,v in list(hits.items())[:7]:print(k,min(v),max(v))
