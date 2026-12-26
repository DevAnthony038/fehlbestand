from pathlib import Path
src=Path(__file__).with_name('make_schleuse.py').read_text(encoding='utf-8-sig')
head=src[:src.index('# Fictional')]
tail=src[src.index('deps='):].replace("for o in bpy.context.scene.objects:","for o in objects:").replace("'Schleuse-mesh.json'","output+'-mesh.json'")
exec(head)
def cyl(name,x,y,z,r,d,slot,along_y=False):
 bpy.ops.mesh.primitive_cylinder_add(vertices=24,radius=r,depth=d,location=(x,y,z),rotation=(math.pi/2 if along_y else 0,0,0))
 return finish(bpy.context.object,name,slot,.003)
block('Massives gekantetes Tuerblatt',0,0,0,1.33,.16,2.218,0,.022)
for s in (-1,1):
 block('Gepresstes Deckblech',0,s*.081,0,1.20,.029,2.086,0,.026)
 for x in (-.606,.606):
  block('Umlaufender Falz',x,s*.093,0,.035,.038,2.08,1,.008)
  for z in (-.91,-.69,-.47,-.25,0,.25,.47,.69,.91):cyl('Sechskant',x,s*.115,z,.014,.012,1,True)
 for z in (-1.023,1.023):block('Stirnfalz',0,s*.093,z,1.19,.038,.035,1,.006)
 for z in (-.70,.69):
  block('Gekantete Versteifungsrippe',0,s*.103,z,1.16,.061,.118,0,.024)
  block('Aufgedoppeltes Rippenende',-.48,s*.138,z,.19,.021,.085,1,.009)
 block('Versenkter Verschlusskasten',0,s*.097,-.02,.446,.060,.359,3,.023)
 for x in (-.18,.18):
  for z in (-.155,.115):cyl('Gehäuseschraube',x,s*.133,z,.014,.013,1,True)
 cyl('Handradwelle',0,s*.144,-.02,.047,.065,1,True)
 bpy.ops.mesh.primitive_torus_add(major_segments=48,minor_segments=12,location=(0,s*.177,-.02),rotation=(math.pi/2,0,0),major_radius=.164,minor_radius=.018)
 finish(bpy.context.object,'Gusseisernes Handrad',1,0)
 for k in range(3):
  o=block('Handrad-Speiche',0,s*.177,-.02,.027,.028,.311,1,.007);o.rotation_euler.y=k*math.pi/3
 cyl('Messingkappe',0,s*.195,-.02,.037,.023,2,True)
for z in (-.78,.76):
 block('Bandlasche',.54,.093,z,.24,.055,.184,1,.016)
 cyl('Bandrolle',.600,.108,z,.047,.187,1)
 cyl('Bandbolzen',.600,.108,z+.112,.019,.036,2)
leaf=list(bpy.context.scene.objects)
for x in (-.704,.704):
 block('Stahlzarge',x,0,0,.107,.232,2.26,0,.012)
 block('Dichtungsanschlag',x*.929,.077,0,.046,.069,2.211,3,.006)
 for z in (-.85,-.42,0,.42,.85):cyl('Rahmenanker',x,-.122,z,.018,.012,1,True)
block('Zargensturz',0,0,1.134,1.504,.232,.111,0,.012)
block('Dichtung am Sturz',0,.078,1.092,1.32,.067,.042,3,.007)
for x in (-.54,-.27,0,.27,.54):cyl('Sturzanker',x,-.122,1.134,.016,.011,1,True)
for z in (-.78,.76):
 block('Ankerlasche zum Bandbock',.661,.080,z+.145,.126,.112,.085,1,.009)
 cyl('Fester Bandbock',.600,.108,z+.145,.048,.096,2)
frame=[o for o in bpy.context.scene.objects if o not in leaf]
bpy.context.preferences.filepaths.save_version=0
bpy.ops.wm.save_as_mainfile(filepath=os.path.join(root,'Hofstiege58.blend'))
for objects,output in [(leaf,'Hofstiege58Blatt'),(frame,'Hofstiege58Zarge')]:exec(tail)

