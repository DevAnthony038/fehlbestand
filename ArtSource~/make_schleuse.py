import bpy, math, json, os, random
from mathutils import Vector
bpy.ops.object.select_all(action='SELECT')
bpy.ops.object.delete(use_global=False)
root=os.path.dirname(os.path.abspath(__file__))
names=['Graphitlack','Stahlkanten','Altmessing','Griffmulde']
colors=[(.115,.145,.12,1),(.24,.24,.20,1),(.47,.32,.13,1),(.075,.083,.073,1)]
mats=[]
for name,color in zip(names,colors):
 m=bpy.data.materials.new(name);m.diffuse_color=color;mats.append(m)
def finish(obj,name,slot,bevel):
 obj.name=name;obj.data.materials.append(mats[slot])
 if bevel:
  mod=obj.modifiers.new('Abgerundete Stahlkanten','BEVEL');mod.width=bevel;mod.segments=3
  obj.modifiers.new('Flächennormalen','WEIGHTED_NORMAL')
 return obj
def block(name, x, y, z, w, d, h, slot, bevel):
 bpy.ops.mesh.primitive_cube_add(size=1,location=(x,y,z));o=bpy.context.object;o.dimensions=(w,d,h)
 bpy.ops.object.transform_apply(location=False,rotation=False,scale=True)
 return finish(o,name,slot,bevel)
def rivet(x,y,z):
 bpy.ops.mesh.primitive_uv_sphere_add(segments=12,ring_count=6,radius=1,location=(x,y,z))
 o=bpy.context.object;o.scale=(.010,.004,.010)
 bpy.ops.object.transform_apply(location=False,rotation=False,scale=True)
 return finish(o,'Nietkopf',1,0)
# Fictional, heavy-looking exit leaf; visual proportions only.
block('Schweres Türblatt',0,0,0,1.24,.105,2.14,0,.03)
for s in (-1,1):
 block('Gefalztes Innenfeld',0,s*.055,.045,1.087,.031,1.981,0,.034)
 for x in (-.544,.544):
  block('Rahmenfalz',x,s*.070,0,.046,.026,1.974,1,.01)
 for z in (-.953,.953):
  block('Rahmensteg',0,s*.070,z,1.120,.027,.049,1,.006)
 for z in (-.66,.59):
  block('Querleiste',0,s*.070,z,1.055,.03,.107,1,.013)
  for x in (-.44,-.22,.22,.44):rivet(x,s*.091,z)
 for x in (-.495,.495):
  for z in (-.82,-.51,-.22,.1,.38,.77):rivet(x,s*.088,z)
 block('Gehäuse des Verschlusses',0,s*.086,0,.47,.043,.43,3,.035)
 # The visible operator sits in the middle so it remains clear of the moving jamb.
 bpy.ops.mesh.primitive_torus_add(major_segments=40,minor_segments=10,location=(0,s*.141,0),
   rotation=(math.pi/2,0,0),major_radius=.164,minor_radius=.017)
 finish(bpy.context.object,'Handrad',1,0)
 for k in range(3):
  o=block('Handrad-Speiche',0,s*.139,0,.025,.025,.31,1,.007);o.rotation_euler.y=k*math.pi/3
 block('Handradnabe',0,s*.151,0,.081,.072,.077,2,.014)
bpy.ops.wm.save_as_mainfile(filepath=os.path.join(root,'Schleuse-Notausgang.blend'))
deps=bpy.context.evaluated_depsgraph_get();result=[{'v':[],'n':[],'uv':[],'t':[]} for _ in mats]
def axis(v): return (v.x,v.z,-v.y)
for o in bpy.context.scene.objects:
 if o.type!='MESH':continue
 eo=o.evaluated_get(deps);me=eo.to_mesh();me.calc_loop_triangles(); group=result[mats.index(o.data.materials[0])]
 normal=o.matrix_world.to_3x3().inverted_safe().transposed()
 for tri in me.loop_triangles:
  for li in tri.loops:
   loop=me.loops[li];p=o.matrix_world@me.vertices[loop.vertex_index].co;n=(normal@me.corner_normals[li].vector).normalized()
   group['t'].append(len(group['v'])//3);group['v'].extend(axis(p));group['n'].extend(axis(n))
   group['uv'].extend(((p.x+.8)/1.6,(p.z+1.12)/2.24))
 eo.to_mesh_clear()
with open(os.path.join(root,'Schleuse-mesh.json'),'w',encoding='utf-8') as f:json.dump({'parts':result},f,separators=(',',':'))

