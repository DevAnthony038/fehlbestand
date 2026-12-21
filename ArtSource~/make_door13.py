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
block('Kantblech mit Falz',0,0,0,1.56,.092,2.18,0,.022)
for s in (-1,1):
 depth=s*.051
 # Two pressed fields, matching the old painted sheet metal rather than a flat wall.
 block('Oberes geprägtes Feld',0,depth,.478,1.354,.022,1.02,0,.035)
 block('Unteres geprägtes Feld',0,depth,-.547,1.354,.024,.888,0,.034)
 for xx in (-.735,.735):
  block('Kantfalz',xx,s*.054,0,.052,.025,2.095,1,.009)
 for zz in (-1.023,-.082,1.023):
  block('Querfalz',0,s*.056,zz,1.439,.024,.038,1,.006)
 block('Stoßblech',0,s*.059,-.924,1.356,.033,.162,1,.011)
 hx=-s*.475
 block('Versenkte Griffwanne',hx,s*.077,-.055,.255,.029,.175,3,.018)
 for x in (hx-.083,hx+.083):block('Stützen',x,s*.091,-.055,.027,.039,.037,1,.006)
 block('Alter Messingbügel',hx,s*.111,-.055,.205,.031,.034,2,.011)
 for x in (-.658,.658):
  for z in (-.977,-.780,-.396,-.14,.055,.394,.722,.96):rivet(x,s*.074,z)
 for x in (-.54,-.27,0,.27,.54):rivet(x,s*.078,-.927)
# Keep shutters and rollers in one modeled asset while letting Unity drive the old travel.
for x in (-.49,.49):
 block('Obere Aufhängelasche',x,0,1.071,.159,.089,.147,1,.014)
bpy.ops.wm.save_as_mainfile(filepath=os.path.join(root,'Raum13-Schiebetuer.blend'))
deps=bpy.context.evaluated_depsgraph_get();result=[{'v':[],'n':[],'uv':[],'t':[]} for _ in mats]
def axis(v): return (v.y,v.z,v.x)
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
with open(os.path.join(root,'Raum13-mesh.json'),'w',encoding='utf-8') as f:json.dump({'parts':result},f,separators=(',',':'))

