"""Blender 5.3. Run with --background --factory-startup --python kunst61.py -- <asset>.
Metres. X across, Y depth, Z up. Unity imports (X,Z,Y), reversing triangle winding once."""
import bpy,math,json,sys,os,random
from math import pi,cos,sin,radians
from mathutils import Vector,Matrix,Quaternion
from pathlib import Path
root=Path(__file__).resolve().parent
def start(name):
 global title,group,materials
 bpy.ops.wm.read_factory_settings(use_empty=True)
 bpy.context.scene.unit_settings.system='METRIC'
 bpy.context.preferences.filepaths.save_version=0
 title=group=name
 materials={}
 random.seed(1756)

def mat(key,label,rgb,cat,rough=.69,metal=.0):
 m=bpy.data.materials.new(label)
 color=tuple(n/255 for n in bytes.fromhex(rgb))+(1.,)
 m.diffuse_color=color
 if not m.node_tree:m.use_nodes=True
 shader=m.node_tree.nodes.get('Principled BSDF')
 shader.inputs['Base Color'].default_value=color
 shader.inputs['Metallic'].default_value=metal;shader.inputs['Roughness'].default_value=rough
 # Preserve the pigment and physical material class for Bau17/Werkstoff.
 m['Werkstoff']=int(rgb,16)*256+cat if int(rgb,16)<8388608 else int(rgb,16)*256+cat-4294967296
 if cat in (2,3,4,6,9,12):
  ns=m.node_tree.nodes.new('ShaderNodeTexNoise');ns.location=(-628,94)
  ns.inputs['Scale'].default_value=87 if cat in (6,9) else 17
  ns.inputs['Detail'].default_value=3
  relief=m.node_tree.nodes.new('ShaderNodeBump');relief.location=(-300,104)
  relief.inputs['Strength'].default_value=.29;relief.inputs['Distance'].default_value=.00058
  m.node_tree.links.new(ns.outputs['Fac'],relief.inputs['Height'])
  m.node_tree.links.new(relief.outputs['Normal'],shader.inputs['Normal'])
 materials[key]=m

def metalwork(color='46584F'):
 mat('paint','Feuerhemmender Anstrich',color,2,.68,.14)
 mat('iron','Geschwärzter Stahl','3C403F',3,.6,.64)
 mat('steel','Kantenblanker Stahl','878578',3,.45,.76)
 mat('dull','Stumpfes Graueisen','626760',3,.55,.67)
 mat('brass','Angelaufenes Messing','AE874B',4,.44,.81)
 mat('black','Dichtgummi','242420',7,.9)
 mat('rust','Oxidierte Naht','6E4831',2,.83,.11)
 mat('bone','Helles Email','E5D5AB',5,.65)
 mat('red','Zinnober','903F2B',2,.66)
 mat('stamp','Druckerschwärze','251E19',7,.86)

def part(key):
 global group
 group=key

def finish(o,name,key,bevel=0,wear=.28):
 o.name=name;o.data.materials.append(materials[key]);o['part']=group;o['wear']=wear
 if bevel:
  mod=o.modifiers.new('Kantenradius','BEVEL');mod.width=bevel;mod.segments=3 if bevel>.002 else 2;mod.harden_normals=True
  o.modifiers.new('Flächennormalen','WEIGHTED_NORMAL')
 return o
def obj(name,vs,faces,key,b=0,smooth=False,w=.25):
 me=bpy.data.meshes.new(name);me.from_pydata(vs,[],faces);me.update()
 o=bpy.data.objects.new(name,me);bpy.context.scene.collection.objects.link(o)
 if smooth:
  for p in me.polygons:p.use_smooth=True
 return finish(o,name,key,b,w)
def block(name,c,size,k,b=.002,rot=None):
 bpy.ops.mesh.primitive_cube_add(size=1,location=c)
 o=bpy.context.object;o.dimensions=size
 bpy.ops.object.transform_apply(location=False,rotation=False,scale=True)
 if rot is not None:o.rotation_euler=rot
 return finish(o,name,k,b)
def line(name,a,b,r,k,bevel=.001,n=20):
 a=Vector(a);b=Vector(b);d=b-a
 bpy.ops.mesh.primitive_cylinder_add(vertices=n,radius=r,depth=d.length,location=(a+b)/2)
 o=bpy.context.object;o.rotation_euler=d.to_track_quat('Z','Y').to_euler()
 for f in o.data.polygons:f.use_smooth=len(f.vertices)==4
 return finish(o,name,k,bevel)
def ell(name,p,r,k,n=14):
 bpy.ops.mesh.primitive_uv_sphere_add(segments=n,ring_count=max(5,n//2),radius=1,location=p)
 o=bpy.context.object;o.scale=r
 bpy.ops.object.transform_apply(location=False,rotation=False,scale=True)
 for f in o.data.polygons:f.use_smooth=True
 return finish(o,name,k,0,.44)
def ring(name,p,r,t,k,axis='Z',n=56,m=10):
 rot={'Z':(0,0,0),'Y':(pi/2,0,0),'X':(0,pi/2,0)}[axis]
 bpy.ops.mesh.primitive_torus_add(major_radius=r,minor_radius=t,major_segments=n,minor_segments=m,location=p,rotation=rot)
 o=bpy.context.object
 for f in o.data.polygons:f.use_smooth=True
 return finish(o,name,k,0,.45)
def pipe(name,points,r,k,steps=8,closed=False,w=.36):
 # Rings in the tangent frame with round or elliptical cross sections.
 pts=[Vector(p) for p in points];vs=[];fs=[];u=None
 for i,p in enumerate(pts):
  prev=pts[i-1] if i or closed else p
  after=pts[(i+1)%len(pts)] if i<len(pts)-1 or closed else p
  d=(after-prev).normalized()
  if u is None:u=d.orthogonal().normalized()
  u=(u-d*u.dot(d)).normalized();v=d.cross(u)
  rad=r[i] if isinstance(r,list) else r
  ru,rv=rad if isinstance(rad,tuple) else (rad,rad)
  for j in range(steps):
   a=2*pi*j/steps;vs.append(p+ru*u*cos(a)+rv*v*sin(a))
 for i in range(len(pts) if closed else len(pts)-1):
  a=i*steps;d=((i+1)%len(pts))*steps
  for j in range(steps):
   b=(j+1)%steps;fs.append((a+j,a+b,d+b,d+j))
 if not closed:
  fs.append(tuple(reversed(range(steps))));fs.append(tuple(range(len(vs)-steps,len(vs))))
 return obj(name,vs,fs,k,smooth=True,w=w)
def uv_for(o,p,n):
 if o.get('unroll',False):
  r=.96
  return r*math.atan2(p.x,-p.y),p.z
 if o.get('front',False):
  return p.x+math.copysign(.96*(pi/2-1),p.x),p.z
 k=max(range(3),key=lambda j:abs(n[j]))
 return [(p.y,p.z),(p.x,p.z),(p.x,p.y)][k]

def save():
 bpy.context.view_layer.update()
 for o in bpy.context.scene.objects:
  if o.type!='MESH':continue
  me=o.data;layer=me.uv_layers.active or me.uv_layers.new(name='Meter')
  layer.name='Meter'
  R=o.matrix_world.to_3x3().inverted_safe().transposed()
  for f in me.polygons:
   n=R@f.normal
   for i in f.loop_indices:
    p=o.matrix_world@me.vertices[me.loops[i].vertex_index].co
    layer.data[i].uv=uv_for(o,p,n)
 bpy.ops.wm.save_as_mainfile(filepath=str(root/(title+'.blend')),check_existing=False,compress=True)
 dep=bpy.context.evaluated_depsgraph_get();parts={}
 for o in bpy.context.scene.objects:
  if o.type!='MESH':continue
  slot=o['part'];g=parts.setdefault(slot,dict(key=slot,v=[],n=[],uv=[],t=[],c=[],edge=[]))
  eo=o.evaluated_get(dep);me=eo.to_mesh();me.calc_loop_triangles()
  mat=o.data.materials[0];pigment=mat['Werkstoff'];wear=o['wear']
  origin=Vector((.027188,-.177,-.020)) if slot=='Handrad' else Vector((0,0,0))
  R=o.matrix_world.to_3x3().inverted_safe().transposed()
  # Split on UV seams and hard normals. UVs are projected in metres, including bevels.
  seen={}
  for tri in me.loop_triangles:
   for li in tri.loops:
    l=me.loops[li];p=o.matrix_world@me.vertices[l.vertex_index].co-origin
    n=(R@me.corner_normals[li].vector).normalized()
    uv=tuple(round(u,6) for u in me.uv_layers.active.data[li].uv)
    key=(l.vertex_index,tuple(round(v,5) for v in n),uv)
    if key not in seen:
     seen[key]=len(g['v'])//3
     g['v'].extend(round(v,6) for v in (p.x,p.z,p.y))
     g['n'].extend(round(v,6) for v in (n.x,n.z,n.y))
     g['uv'].extend(uv)
     g['c'].append(pigment)
     g['edge'].append(round(min(.95,wear*(.36+2.42*(1-max(map(abs,n))))),3))
    g['t'].append(seen[key])
  eo.to_mesh_clear()
 for name,g in parts.items():
  n=len(g['c']);assert n and len(g['v'])==len(g['n'])==n*3 and len(g['uv'])==2*n
  assert len(g['t'])%3==0 and max(g['t'])<n
 print('ART61',title,len(parts),'parts',sum(len(p['t'])//3 for p in parts.values()),'triangles')
 (root/(title+'-mesh.json')).write_text(json.dumps(dict(parts=list(parts.values())),separators=(',',':'),allow_nan=False),'utf8')


def shaft():
 start('Nische61');metalwork('485549')
 mat('wall','Kalkanstrich auf Stampfbeton','91866F',1)
 mat('floor','Abgelaufener Estrich','736C5F',1)
 mat('bar','Dunkles Walzeisen','484B44',2,.73,.14)
 mat('weld','Schweißraupe','776E5F',3,.71,.55)
 # Room lip, cylindrical shell and upper closure abut on shared edges.
 part('Putz')
 R=.96;h=5.38;N=96
 arc=[(-R*cos(i*pi/N),-R*sin(i*pi/N)) for i in range(N+1)]
 arc[0]=(-R,0);arc[-1]=(R,0)
 verts=[(x,y,z) for z in (0,h) for x,y in arc]
 wall=obj('Schachtwand R 96',verts,[(i,i+N+1,i+N+2,i+1) for i in range(N)],'wall',smooth=True)
 wall['unroll']=True
 for a,b in [(-1.9,-R),(R,1.9)]:
  wall=obj('Anschluss Putz',[(a,0,0),(b,0,0),(a,0,3),(b,0,3)],[(0,2,3,1)],'wall')
  wall['front']=True
 obj('Schachtbrust oberhalb Decke',[(-R,0,3),(R,0,3),(-R,0,h),(R,0,h)],[(0,1,3,2)],'wall')
 part('Boden')
 obj('Estrich',verts[:N+1],[tuple(range(N+1))],'floor')
 part('Kopf')
 obj('Decke',verts[N+1:],[tuple(reversed(range(N+1)))],'wall')
 part('Leiter')
 for side in (-1,1):
  x=side*.278
  block('Walzprofil',(x,-.673,2.567),(.044,.06,5.094),'bar',.006)
  block('Verschlusskappe',(x,-.673,5.114),(.048,.064,.017),'iron',.004)
  block('Verankerung im Boden',(x,-.673,.014),(.13,.166,.036),'iron',.004)
  for dx in (-.042,.042):
   for y in (-.622,-.724):
    line('Steinschraube',(x+dx,y,.028),(x+dx,y,.047),.013,'dull',.0012,6)
  for z in (.222,1.382,2.542,3.702,4.862):
   xw=x*1.25;yw=-math.sqrt(R*R-xw*xw)
   a=Vector((x,-.68,z));b=Vector((xw,yw,z))
   n=Vector((xw,yw,0)).normalized()
   line('Konsolarm',a,b,.024,'bar',.001)
   line('Ankerflansch',b+n*.006,b-n*.021,.078,'iron',.002,24)
   line('Gussmuffe',b-n*.016,b-n*.056,.039,'bar',.003)
   for d in (-.052,.052):
    v=b+Vector((0,0,d))
    line('Flanschbolzen',v-n*.018,v-n*.036,.0105,'dull',.0013,6)
 for i in range(17):
  z=.222+i*.29
  line('Sprosse',(-.278,-.66,z),(.278,-.66,z),.0175,'dull',.001,16)
  for side in (-1,1):
   line('Schulter',(side*.231,-.66,z),(side*.257,-.66,z),.022,'iron',.002)
   line('Kopf',(side*.278,-.667,z),(side*.278,-.636,z),.0102,'steel',.001,6)
   for dx in (.217,.224):
    ring('Griffkerbe',(side*dx,-.66,z),.0174,.0016,'iron','X',16,6)
 part('Luke')
 cy=-.475
 def disc(label,r,b,t,k):line(label,(0,cy,b),(0,cy,t),r,k,.0035,96)
 disc('Einbetonierter Gussring',.458,5.324,5.401,'iron')
 disc('Dichtfläche',.396,5.311,5.33,'black')
 disc('Verschlussplatte',.358,5.277,5.341,'paint')
 disc('Tiefgezogene Wölbung',.277,5.259,5.286,'paint')
 ring('Äußere Sicke',(0,cy,5.277),.298,.008,'bar','Z',96)
 ring('Glühsaum',(0,cy,5.308),.371,.021,'rust','Z',96)
 ring('Schlackenrand',(0,cy,5.294),.36,.019,'iron','Z',96)
 for i in range(18):
  a=2*pi*(i+.5)/18;x=.422*cos(a);y=cy+.422*sin(a)
  line('Scheibe',(x,y,5.317),(x,y,5.329),.022,'bar',.001,16)
  line('Ankerkopf',(x,y,5.304),(x,y,5.319),.014,'dull',.0015,6)
 pts=[];radii=[]
 for i in range(432):
  a=i*2*pi/432;r=.362+.0014*sin(16*a)+random.uniform(-.0008,.0008)
  pts.append((r*cos(a),cy+r*sin(a),5.273+.0016*cos(108*a)))
  radii.append(.012+.002*sin(108*a)+random.uniform(-.001,.001))
 pipe('Umlaufende Schweißraupe',pts,radii,'weld',10,True,.88)
 for i in random.sample(range(124),43):
  a=2*pi*i/124;r=random.uniform(.326,.344)
  ell('Schlacke',(r*cos(a),cy+r*sin(a),5.2767),(.002,.0026,.0019),'dull',8)
 for d in (-.158,.158):
  block('Aussteifungsrippe',(0,cy+d,5.244),(.445,.038,.052),'paint',.008)
  for x in (-.184,.184):
   line('Senkkopf',(x,cy+d,5.211),(x,cy+d,5.226),.0105,'dull',.001,6)
 for x in (-.236,-.031):
  block('Lagerbock',(x,cy,5.248),(.067,.119,.032),'iron',.009)
  line('Lasche',(x,cy,5.25),(x,cy,5.162),.018,'dull',.004)
  for d in (-.041,.041):
   line('Niete',(x,cy+d,5.236),(x,cy+d,5.225),.008,'steel',.001,8)
 line('Bügel',(-.25,cy,5.16),(-.014,cy,5.16),.016,'steel',.004)
 line('Griff',(-.215,cy,5.16),(-.052,cy,5.16),.018,'iron',.002)
 for d in (-.065,.065):
  block('Scharnierblatt',(.273,cy+d,5.254),(.105,.071,.026),'iron',.005)
  line('Scharnierbolzen',(.319,cy+d-.036,5.24),(.319,cy+d+.036,5.24),.021,'dull',.003)
  line('Stift',(.255,cy+d,5.246),(.255,cy+d,5.231),.011,'steel',.002,6)
 line('Drehachse',(.319,cy-.117,5.24),(.319,cy+.117,5.24),.011,'steel',.002)
 save()

def rounded(name,x,z,sections,k,side=-1):
 # Pressed steel profile. The last loop is the rim of the front face.
 vs=[];fs=[];n=28
 for y,w,h,r in sections:
  for j,(sx,sz) in enumerate([(1,1),(-1,1),(-1,-1),(1,-1)]):
   for i in range(7):
    a=pi*(j+i/6)/2
    vs.append((x+sx*(w/2-r)+r*cos(a),y,z+sz*(h/2-r)+r*sin(a)))
 for j in range(len(sections)-1):
  for i in range(n):
   l=j*n+i;r=j*n+(i+1)%n
   fs.append((l,r,r+n,l+n))
 fs.extend([tuple(reversed(range(n))),tuple(range(len(vs)-n,len(vs)))])
 if side==1:fs=[tuple(reversed(f)) for f in fs]
 return obj(name,vs,fs,k,w=.33)
def stud(x,y,z,s=1,r=.011,k='dull'):
 line('Unterlegscheibe',(x,y-s*.004,z),(x,y+s*.003,z),r*1.45,'iron',.0007,16)
 line('Sechskant',(x,y+s*.001,z),(x,y+s*.012,z),r,k,.0011,6)
def gate(interior=None):
 start('Hof62' if interior else 'Hof61');metalwork('546358' if interior else '45584E')
 mat('wall','Mineralischer Putz','958772',1)
 mat('seal','Vulkanisierter Gummi','181B1A',7,.87)
 mat('edge','Dickschichtlack','343F39',2,.73,.12)
 mat('lever','Brünierter Guss','55564E',3,.52,.72)
 mat('rim','Abgegriffener Kranz','807D6D',3,.49,.82)
 part('Wand')
 # One continuous skin spanning the old infill and header, meeting both corridor walls.
 def surround(y,rev):
  L=-2.14;R=.722;l=-.69;r=.69;b=-1.124;t=1.142;h=1.675
  vs=[(x,y,z) for z in (b,t,h) for x in (L,l,r,R)]
  fs=[(i,i+1,i+5,i+4) for i in (0,2,4,5,6)]
  obj('Innenputz' if not rev else 'Außenputz',vs,[tuple(reversed(f)) for f in fs] if rev else fs,'wall')
 if interior:interior()
 else:surround(-.081,False)
 part('Wand')
 surround(.161,True)
 part('Zarge')
 for s in (-1,1):
  # Return, reveal, backing stop and compressible gasket. Front clear width 1.30m.
  block('Zargenfalz',(s*.667,.026,-.004),(.043,.227,2.244),'edge',.006)
  block('Blendkante',(s*.688,-.102,.012),(.085,.05,2.269),'paint',.008)
  block('Rückumschlag',(s*.685,.165,.008),(.081,.026,2.255),'edge',.005)
  block('Anschlag',(s*.636,.115,-.003),(.061,.056,2.206),'iron',.005)
  block('Dichtung',(s*(.627 if interior else .624),.083 if interior else .079,-.005),(.029 if interior else .035,.025,2.196 if interior else 2.202),'seal',.003)
  for j in range(6):stud(s*.684,-.127,-.947+j*.379,-1,.009)
 for sign in (-1,1):
  y=-.102 if sign==-1 else .166
  block('Querzarge',(0,y,1.175),(1.46,.05 if sign==-1 else .025,.087),'paint',.008)
  for x in (-.578,-.289,0,.289,.578):stud(x,y+sign*(.025 if sign==-1 else .0125),1.176,sign,.009)
 block('Sturzfutter',(0,.025,1.128),(1.29,.221,.043),'edge',.004)
 block('Anschlag oben',(0,.116,1.094),(1.209,.056,.056),'iron',.003)
 block('Dichtung oben',(0,.083 if interior else .08,1.084),(1.216,.027,.032),'seal',.003)
 block('Schwelle',(0,-.006,-1.115),(1.284,.19,.016),'iron',.003)
 block('Dichtung unten',(0,.083 if interior else .079,-1.095),(1.215,.025,.049),'seal',.003)
 for z in (-.775,.0,.775):
  # The fixed knuckles are concentric with the runtime axis. Positive clearance to moving barrels.
  for direction in (-1,1):
   a=z+direction*.100
   block('Zargenband',(.661,-.116,a),(.145,.053,.048),'iron',.007)
   line('Bandauge',(.6,-.108,a-.031),(.6,-.108,a+.031),.038,'dull',.003,28)
   stud(.699,-.14,a,-1,.009,'steel')
  if interior:
   for d in (-1,1):
    line('Bandstift',(.6,-.108,z+d*.0648),(.6,-.108,z+d*.103),.015,'steel',.0007,18)
  else:line('Bandstift',(.6,-.108,z-.142),(.6,-.108,z+.142),.015,'steel',.002,18)
  line('Schmierkappe',(.6,-.108,z+.13),(.6,-.108,z+.15),.026,'brass',.003,20)
 part('Blatt')
 block('Verbundkern',(0,0,0),(1.258 if interior else 1.274,.132,2.199),'edge',.012)
 for s in (-1,1):
  rear=interior and s==1
  side=.568 if rear else .584
  for x in (-side,side):
   # Break the lock rail around the fixed knuckles and grease cap.
   spans=[(-1.018,-.934),(-.616,-.159),(.159,.616),(.934,1.018)] if interior and s==-1 and x>0 else [(-1.006,1.006)] if rear else [(-1.021,1.021)] if interior else [(-1.038,1.038)]
   for lo,hi in spans:
    block('Kantprofil',(x,s*.07,(lo+hi)/2),(.061,.029,hi-lo),'paint',.005)
   for i in range(9):
    z=-.969+i*.2423
    if s==-1 and x>0 and min(abs(z-d) for d in (-.775,0,.775))<.15:continue
    stud(x,s*.0845,z,s,.0088)
  for z in ((-1.036,1.036) if rear else (-1.049,1.049)):
   block('Abschlussprofil',(0,s*.069,z),(1.188 if rear else 1.221,.03,.049),'paint',.005)
   for x in (-.47,-.24,0,.24,.47):stud(x,s*.084,z,s,.0085)
  # Pressings use successive rings with depth, not coincident sheets.
  for z,h in [(.612,.75),(-.614,.74),(-.006,.409)]:
   rounded('Gesenkfeld',0,z,[(s*.063,1.062,h,.072),(s*.075,1.045,h-.019,.069),
       (s*.086,1.003,h-.061,.064),(s*.086,.966,h-.098,.055),
       (s*.073,.936,h-.126,.049)],'paint',s)
  for z in (-.714,.71):
   rounded('Sicke',0,z,[(s*.070,.891,.087,.041),(s*.084,.879,.068,.032),(s*.095,.839,.037,.018)],'paint',s)
  for z in (-.220,.217):
   block('Kraftsteg',(0,s*.079,z),(1.114,.035,.046),'edge',.007)
  x=.027188
  rounded('Riegelgetriebe',x,-.020,[(s*.071,.372,.315,.057),(s*.100,.339,.286,.043),(s*.111,.308,.259,.038)],'edge',s)
  for dx in (-.124,.124):
   for z in (-.115,.074):stud(x+dx,s*.111,z,s,.009,'steel')
  line('Wellenlager',(x,s*.105,-.02),(x,s*.135,-.02),.081,'iron',.006,40)
  line('Lagerbuchse',(x,s*.13,-.02),(x,s*.143,-.02),.054,'brass',.002,36)
  line('Welle',(x,s*.132,-.02),(x,s*.174,-.02),.027,'dull',.002,24)
  for bx in (-.38,.4):
   if bx>0 and s==-1:
    bx=.345
    block('Riegelkanal',(bx-.03,s*.089,-.02),(.243,.026,.049),'dull',.004)
   else:block('Riegelkanal',(bx,s*.089,-.02),(.403,.026,.049),'dull',.004)
   block('Riegelführung',(bx,s*.094,-.02),(.073,.048,.097),'edge',.006)
   for z in (-.054,.014):stud(bx,s*.118,z,s,.007)
 for z in (-.775,0,.775):
  block('Flügelband',(.514,-.093,z),(.196,.038,.104),'iron',.009)
  block('Hinterlage',(.532,-.081,z),(.136,.04,.088),'edge',.006)
  line('Drehrolle',(.6,-.108,z-.064),(.6,-.108,z+.064),.036,'lever',.004,32)
  for x in (.45,.516):stud(x,-.112,z,-1,.012,'steel')
 for s in (1,-1):
  if s==-1:part('Handrad')
  x=.027188;y=.177*s;z=-.020
  ring('Handradkranz',(x,y,z),.158,.016,'rim','Y',80,14)
  for j in range(5):
   a=(j+.25)*2*pi/5;c=cos(a);d=sin(a)
   line('Speiche',(x+.039*c,y,z+.039*d),(x+.153*c,y,z+.153*d),.012,'lever',.0015,14)
  line('Nabe',(x,y-.024,z),(x,y+.024,z),.048,'lever',.004,36)
  line('Sicherungsring',(x,y+s*.019,z),(x,y+s*.031,z),.031,'brass',.0025,32)
  line('Vierkant',(x,y+s*.029,z),(x,y+s*.041,z),.017,'steel',.001,6)
 # Rotate the front wheel about the original handle pivot, keeping the assembled .blend intact.
 save()

if __name__=='__main__':
 arg=sys.argv[sys.argv.index('--')+1]
 jobs={'shaft':shaft,'gate':gate}
 for key in jobs if arg=='all' else arg.split(','):jobs[key]()
