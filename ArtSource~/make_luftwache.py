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
# Riveted regulator housing with an open, four-foot machine stand.
for x in (-.644,.644):
 for y in (-.177,.22):
  block('Verschraubter Maschinenfuß',x,y,.054,.26,.23,.095,1,.026)
  block('Ständerprofil',x,y,.525,.133,.123,.977,0,.026)
  for xx in (x-.087,x+.087):block('Ankerbolzen',xx,y,.109,.041,.039,.037,2,.008)
for y in (-.194,.229):
 block('Unterzug',0,y,.362,1.396,.101,.078,1,.017)
 block('Frontrahmen',0,y,.987,1.496,.105,.15,1,.024)
for x in (-.627,.627):
 block('Seitenträger',x,.006,.568,.091,.463,.093,1,.013)
block('Reglerkasten',0,.032,1.66,1.486,.353,1.224,0,.055)
block('Abdeckung',0,.052,2.286,1.536,.392,.082,1,.022)
block('Sockelsims',0,.02,1.07,1.493,.388,.092,1,.017)
for x in (-.698,.698):
 block('Seitlicher Stahlfalz',x,.201,1.667,.056,.046,1.162,1,.013)
 for z in (1.145,1.358,1.825,2.18): rivet(x,.226,z)
for z in (2.116,2.154,2.192):
 for x in (-.496,.496):
  block('Schmale Abluftlippe',x,.218,z,.206,.022,.018,3,.004)
# Tall, separately detailed load-bearing support next to the equipment.
x=-1.11;y=-.59
block('Stütze mit gerundetem Kern',x,y,1.5,.201,.16,2.96,0,.025)
for z in (.094,2.918):
 block('Fuß- und Kopfplatte',x,y,z,.265,.216,.13,1,.021)
 for side in (-1,1):
  block('Stützenschraube',x+.087*side,y+.071,z+.07,.029,.028,.029,2,.004)
for z in (.52,2.64):
 block('Gusskragen',x,y,z,.233,.189,.074,1,.014)
bpy.ops.wm.save_as_mainfile(filepath=os.path.join(root,'Luftwache-Regler-und-Stuetze.blend'))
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
with open(os.path.join(root,'Luftwache-mesh.json'),'w',encoding='utf-8') as f:json.dump({'parts':result},f,separators=(',',':'))

