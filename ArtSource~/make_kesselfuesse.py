import bpy, json, math, os
from mathutils import Vector

bpy.ops.object.select_all(action='SELECT')
bpy.ops.object.delete(use_global=False)
root = os.path.dirname(os.path.abspath(__file__))
mats = []
for name, color in [('Cast enamel',(.15,.24,.21,1)), ('Iron',(.22,.23,.21,1)),
                    ('Aged brass',(.43,.32,.18,1)), ('Gasket',(.065,.067,.059,1))]:
    mat = bpy.data.materials.new(name)
    mat.diffuse_color = color
    mats.append(mat)

def finish(name, slot, bevel):
    obj = bpy.context.object
    obj.name = name
    bpy.ops.object.transform_apply(location=False, rotation=False, scale=True)
    obj.data.materials.append(mats[slot])
    if bevel:
        chamfer = obj.modifiers.new('Cast edge','BEVEL')
        chamfer.width = bevel
        chamfer.segments = 2
        obj.modifiers.new('Weighted normals','WEIGHTED_NORMAL')
    return obj

def block(name, x, y, z, w, d, h, slot, bevel):
    bpy.ops.mesh.primitive_cube_add(size=1, location=(x,y,z))
    bpy.context.object.dimensions = (w,d,h)
    return finish(name, slot, bevel)

def cylinder(name, x, y, z, dx, dy, depth, slot, bevel, upright=True, sides=32):
    bpy.ops.mesh.primitive_cylinder_add(vertices=sides, radius=1, depth=1, location=(x,y,z))
    obj = bpy.context.object
    obj.scale = (dx*.5,dy*.5,depth)
    if not upright: obj.rotation_euler.x = math.pi/2
    return finish(name, slot, bevel)

# Four independent anchor shoes bear a circular casting, rather than a solid slab.
for x in (-.344,.344):
    for y in (-.351,.351):
        block('Anchor shoe',x,y,.038,.303,.324,.078,1,.024)
        block('Vibration pad',x,y,.014,.276,.296,.026,3,.008)
        foot = block('Tapered cast leg',x*.96,y*.96,.159,.178,.192,.252,0,.026)
        for v in foot.data.vertices:
            if v.co.z > 0: v.co.x *= .75; v.co.y *= .75
        for side in (-1,1):
            cylinder('Anchor nut',x+side*.104,y,.086,.038,.038,.026,1,.004,sides=6)
cylinder('Round bedplate',0,0,.256,1.055,1.055,.084,0,.018)
cylinder('Compressed seat',0,0,.291,.998,.998,.026,3,.007)
for j in range(12):
    a = j * math.tau / 12
    cylinder('Bedplate nut', .507*math.cos(a),.507*math.sin(a),.291,.033,.033,.025,1,.004,sides=6)
# Inspection cover on the lower face, well below the stock dial and clear of the sight glass.
cylinder('Inspection cover gasket', .055,-.468,.895,.286,.216,.082,3,.011,False)
cylinder('Bolted inspection cover', .055,-.508,.895,.258,.191,.051,0,.018,False)
for j in range(6):
    a = j * math.tau / 6
    cylinder('Inspection stud', .055+.100*math.cos(a),-.537,.895+.067*math.sin(a),.026,.026,.018,1,.004,False,6)
block('Service tag',.055,-.538,.895,.083,.013,.043,2,.005)

bpy.ops.wm.save_as_mainfile(filepath=os.path.join(root,'Kessel-Sockel-und-Wartungsdeckel.blend'))
deps = bpy.context.evaluated_depsgraph_get()
parts = [dict(v=[],n=[],uv=[],t=[]) for _ in mats]
def axis(v): return (v.x,v.z,-v.y)
for obj in bpy.context.scene.objects:
    eo = obj.evaluated_get(deps)
    me = eo.to_mesh()
    me.calc_loop_triangles()
    part = parts[mats.index(obj.data.materials[0])]
    normal = obj.matrix_world.to_3x3().inverted_safe().transposed()
    for tri in me.loop_triangles:
        for i in tri.loops:
            loop = me.loops[i]
            p = obj.matrix_world @ me.vertices[loop.vertex_index].co
            n = (normal @ me.corner_normals[i].vector).normalized()
            part['t'].append(len(part['v'])//3)
            part['v'].extend(round(a,6) for a in axis(p))
            part['n'].extend(round(a,6) for a in axis(n))
            part['uv'].extend((round(p.x+.5,6),round(p.z,6)))
    eo.to_mesh_clear()
with open(os.path.join(root,'Kesselfuesse-mesh.json'),'w',encoding='utf-8') as f:
    json.dump({'parts':parts},f,separators=(',',':'))
