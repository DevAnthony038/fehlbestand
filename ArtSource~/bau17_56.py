"""Blender 5.3. Run with --background --factory-startup --python bau17_56.py -- <asset>.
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
 m.diffuse_color=color;m.use_nodes=True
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
  mod=o.modifiers.new('Kantenradius','BEVEL');mod.width=bevel;mod.segments=3;mod.harden_normals=True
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
def save():
 bpy.context.view_layer.update()
 bpy.ops.wm.save_as_mainfile(filepath=str(root/(title+'.blend')),check_existing=False,compress=True)
 dep=bpy.context.evaluated_depsgraph_get();parts={}
 for o in bpy.context.scene.objects:
  if o.type!='MESH':continue
  slot=o['part'];g=parts.setdefault(slot,dict(key=slot,v=[],n=[],uv=[],t=[],c=[],edge=[]))
  eo=o.evaluated_get(dep);me=eo.to_mesh();me.calc_loop_triangles()
  mat=o.data.materials[0];pigment=mat['Werkstoff'];wear=o['wear']
  R=o.matrix_world.to_3x3().inverted_safe().transposed()
  # Split on UV seams and hard normals. UVs are projected in metres, including bevels.
  seen={}
  for tri in me.loop_triangles:
   for li in tri.loops:
    l=me.loops[li];p=o.matrix_world@me.vertices[l.vertex_index].co
    n=(R@me.corner_normals[li].vector).normalized()
    key=(l.vertex_index,tuple(round(v,5) for v in n))
    if key not in seen:
     seen[key]=len(g['v'])//3
     g['v'].extend(round(v,6) for v in (p.x,p.z,p.y))
     g['n'].extend(round(v,6) for v in (n.x,n.z,n.y))
     if o.name=='Schacht konkav':g['uv'].extend((round(.96*math.atan2(-p.y,-p.x),6),round(p.z,6)))
     else:g['uv'].extend((round(p.x if abs(n.x)<.72 else p.y,6),round(p.z if abs(n.z)<.72 else p.y,6)))
     g['c'].append(pigment)
     g['edge'].append(round(min(.95,wear*(.36+2.42*(1-max(map(abs,n))))),3))
    g['t'].append(seen[key])
  eo.to_mesh_clear()
 for name,g in parts.items():
  n=len(g['c']);assert n and len(g['v'])==len(g['n'])==n*3 and len(g['uv'])==2*n
  assert len(g['t'])%3==0 and max(g['t'])<n
 print('FB56',title,len(parts),'parts',sum(len(p['t'])//3 for p in parts.values()),'triangles')
 (root/(title+'-mesh.json')).write_text(json.dumps(dict(parts=list(parts.values())),separators=(',',':'),allow_nan=False),'utf8')

def entry():
 start('Hauptschacht56');metalwork('44564C')
 mat('wall','Gestrichener Schutzbeton','858274',1)
 mat('floor','Betonestrich','706A60',1)
 # A vertical half-cylinder removed from the front wall. No soffit at the mouth.
 part('Nische')
 R=.96;N=64;h=5.38
 arc=[(-R*cos(i*pi/N),-R*sin(i*pi/N)) for i in range(N+1)]
 v=[(x,y,z) for z in (0,h) for x,y in arc]
 obj('Schacht konkav',v,[(i,i+N+1,i+N+2,i+1) for i in range(N)],'wall',smooth=True)
 for side in (-1,1):
  block('Stirnwand',(side*(2+R)/2,-.118,1.5),(2-R,.236,3),'wall',0)
 block('Rücksprung über Flurdecke',(0,.06,(h+3)/2),(2*R,.12,h-3),'wall',0)
 part('Boden')
 obj('Sohle',v[:N+1],[tuple(range(N+1))],'floor')
 part('Kopf')
 obj('Schachtkopf',v[N+1:],[tuple(reversed(range(N+1)))],'wall')
 part('Leiter')
 for side in (-1,1):
  x=side*.278
  block('Holm',(x,-.673,2.568),(.043,.059,5.094),'iron',.006)
  block('Holmkappe',(x,-.673,5.114),(.048,.064,.017),'dull',.004)
  block('Fußplatte',(x,-.673,.018),(.115,.164,.036),'dull',.003)
  for z in (.22,1.38,2.54,3.70,4.86):
   a=(x,-.682,z);b=(x*1.25,-math.sqrt(R*R-(x*1.25)**2),z)
   line('Wandkonsole',a,b,.021,'dull',.002)
   n=Vector((b[0],b[1],0)).normalized()
   line('Wandanker',Vector(b)+n*.004,Vector(b)-n*.029,.072,'iron',.002,24)
   for d in (-.045,.045):line('Sechskant',Vector(b)-n*.022+Vector((0,0,d)),Vector(b)-n*.037+Vector((0,0,d)),.009,'steel',0,6)
 for i in range(17):
  z=.222+i*.29
  line('Rundsprosse',(-.298,-.66,z),(.298,-.66,z),.0175,'dull',.001)
  for s in (-1,1):
   line('Klemmhülse',(s*.25,-.66,z),(s*.266,-.66,z),.023,'iron')
   line('Niet',(s*.278,-.66,z),(s*.278,-.638,z),.009,'steel')
 part('Luke')
 cy=-.475
 def disc(label,r,b,t,k):line(label,(0,cy,b),(0,cy,t),r,k,.004,96)
 disc('Betonankerflansch',.455,5.321,5.392,'iron')
 disc('Dichtung',.383,5.307,5.333,'black')
 disc('Gepresster Panzerdeckel',.36,5.275,5.339,'paint')
 disc('Mittelplatte',.287,5.269,5.284,'paint')
 ring('Sicke',(0,cy,5.276),.301,.012,'paint','Z',80)
 ring('Wärmespur',(0,cy,5.294),.364,.022,'rust','Z',88)
 for i in range(16):
  a=2*pi*(i+.5)/16;x=.415*cos(a);y=cy+.415*sin(a)
  line('Unterlegscheibe',(x,y,5.316),(x,y,5.324),.023,'dull')
  line('Ankerkopf',(x,y,5.301),(x,y,5.318),.014,'steel',.001,6)
 # A continuous irregular weld with overlapping ripples and a heat-affected edge.
 points=[];radii=[]
 for i in range(360):
  a=2*pi*i/360;r=.362+.0023*sin(18*a)+random.uniform(-.001,.001)
  points.append((r*cos(a),cy+r*sin(a),5.272+.0016*cos(96*a)))
  radii.append(.012+.0023*sin(120*a)+random.uniform(-.0015,.0015))
 pipe('Dichtgeschweißt',points,radii,'dull',10,True,.93)
 for i in range(74):
  a=random.random()*2*pi;r=random.uniform(.326,.344)
  ell('Schweißspritzer',(r*cos(a),cy+r*sin(a),5.274),(.0027,.0027,.0023),'iron',6)
 for d in (-.169,.169):
  block('Querrippe',(0,cy+d,5.25),(.48,.043,.063),'paint',.011)
  for x in (-.185,.185):
   line('Senkkopf',(x,cy+d,5.214),(x,cy+d,5.229),.011,'dull',.001,6)
 for x in (-.236,-.031):
  block('Griffbock',(x,cy,5.259),(.063,.115,.028),'iron',.009)
  line('Lasche',(x,cy,5.25),(x,cy,5.161),.018,'dull',.003)
  for d in (-.039,.039):line('Niete',(x,cy+d,5.247),(x,cy+d,5.24),.008,'steel')
 line('Zuggriff',(-.25,cy,5.16),(-.014,cy,5.16),.016,'steel',.005)
 line('Griffzone',(-.214,cy,5.16),(-.053,cy,5.16),.018,'iron',.003)
 # Hinge barrels on the far side, set into the collar.
 for d in (-.064,.064):
  block('Scharnierblatt',(.288,cy+d,5.259),(.124,.068,.021),'iron',.005)
  line('Scharnierbolzen',(.318,cy+d-.037,5.244),(.318,cy+d+.037,5.244),.021,'dull',.003)
 save()

def glove():
 # Right hand. +Y points through the knuckles, +Z towards the index finger.
 mat('hide','Rindsleder','623F2D',9,.62)
 mat('palm','Handballen','56382A',9,.7)
 mat('welt','Paspel','3E2A20',9,.7)
 mat('thread','Zwirn','977850',6,.82)
 mat('wool','Feldjacke','454B3C',6,.87)
 mat('fold','Köper','31392E',6,.89)
 def cross(y,x,z,w,h,a,power=1):
  def curve(t):return math.copysign(abs(t)**power,t)
  return (x+w*curve(cos(a)),y,z+h*curve(sin(a)))
 def loft(name,profiles,key,power=1,n=32):
  vs=[];fs=[]
  for y,x,z,w,h in profiles:
   vs.extend(cross(y,x,z,w,h,i*2*pi/n,power) for i in range(n))
  for j in range(len(profiles)-1):
   for i in range(n):
    a=j*n+i;b=j*n+(i+1)%n;fs.append((a,a+n,b+n,b))
  fs.extend([tuple(range(n)),tuple(reversed(range(len(vs)-n,len(vs))))])
  return obj(name,vs,fs,key,smooth=True,w=.18)
 def binding(y,x,z,w,h,t,k):
  pipe('Lederkante',[cross(y,x,z,w,h,i*2*pi/48) for i in range(48)],t,k,7,True)
 def seam(pts):
  for a,b in zip(pts,pts[1:]):
   a=Vector(a);b=Vector(b);n=max(1,round((b-a).length/.0052))
   for i in range(n):line('Steppstich',a.lerp(b,i/n),a.lerp(b,(i+.62)/n),.00039,'thread',0,5)
 # Opposing thumb mound and an unbroken heel into the gauntlet. The inner edge sits against the grip.
 palm=[(-.137,.016,-.005,.036,.041),(-.116,.016,-.004,.034,.038),
       (-.102,.016,-.004,.030,.035),(-.092,.016,-.004,.030,.034),
       (-.084,.016,-.004,.031,.035),(-.073,.016,-.004,.031,.036),
       (-.052,.017,-.004,.030,.040),(-.034,.022,-.003,.026,.043),
       (-.026,.024,-.002,.023,.044),(-.017,.028,-.001,.020,.044),
       (-.010,.030,0,.017,.044),(-.003,.0315,0,.0165,.043),
       (.005,.0317,0,.0165,.043),(.013,.031,.003,.014,.040),(.019,.030,.004,.009,.033),(.021,.030,.006,.004,.027)]
 loft('Handrücken und Handballen',palm,'hide',.79)
 # Index, middle, ring and little finger. Keep the opposing pads away from the centre of the wood.
 for j,(z,thick) in enumerate([(.0326,.0108),(.0108,.01065),(-.0104,.01015),(-.0303,.0093)]):
  angles=[14,33,56,78,98,118,137,154,169,181,190,195]
  angles=[a-(.055*j)*max(0,a-120) for a in angles]
  rr=[.032,.0284,.0268,.026,.0257,.0259,.0257,.0254,.0255,.0258,.0253,.0248]
  sizes=[1.09,1.03,1,.954,.952,1,.971,.924,.926,.84,.63,.26]
  if j==3:rr=[r-.001 for r in rr]
  pts=[(.031,.001,z-.001)]
  for i,(a,r) in enumerate(zip(angles,rr)):
   pts.append((r*cos(radians(a)),r*sin(radians(a)),z-.0026*(i/11)**2))
  radii=[thick]+[thick*t for t in sizes]
  pipe(('Zeigefinger','Mittelfinger','Ringfinger','Kleiner Finger')[j],pts,radii,'hide',14,w=.21)
  welt=[(x,y,h+r*.91) for (x,y,h),r in zip(pts,radii)]
  pipe('Fingernaht',welt,.00079,'welt',6)
  seam([(x,y,h+.00065) for x,y,h in welt[2:-2]])
  # Soft crease over the second joint.
  for idx in (5,9):
   x,y,h=pts[idx];angle=math.atan2(y,x);r=radii[idx]
   pipe('Knöchelfalte',[(x+cos(a)*r*cos(angle),y+cos(a)*r*sin(angle),h+r*sin(a)) for a in (-.78,-.44,-.08,.47,.79)],.00052,'palm',5)
 thumb=[(.013,-.086,.008),(.007,-.073,.012),(.004,-.058,.020),
        (.004,-.045,.027),(.006,-.035,.033),(.006,-.030,.037),(.001,-.027,.039),
        (-.006,-.026,.038),(-.015,-.0235,.034),(-.022,-.0198,.029),
        (-.027,-.016,.025),(-.029,-.013,.022),(-.029,-.012,.020)]
 rad=[.012,.017,.0188,.018,.0156,.014,.0128,.0126,.0124,.0117,.0102,.0078,.0038]
 pipe('Opponierter Daumen',thumb,rad,'hide',20,w=.19)
 # The web arches across the first metacarpal and leads into the upper knuckle.
 pipe('Daumenbeuge',[(.012,-.049,.026),(.016,-.034,.035),(.018,-.023,.038),(.0225,-.014,.0375),(.025,-.006,.035)],[.012,.0118,.010,.009,.008],'hide',18)
 contour=[(x-.51*r,y-.55*r,z+.62*r) for (x,y,z),r in zip(thumb,rad)]
 pipe('Daumennaht',contour[1:],.00087,'welt',7)
 seam([(x,y-.00046,z+.00043) for x,y,z in contour[2:-1]])
 for a in (-.52,.01,.55):
  pipe('Rückennähte',[cross(*p,a,.79) for p in palm[5:13]],.0009,'welt',7)
 loft('Bund',[(-.153,.016,-.004,.042,.045),(-.146,.016,-.004,.042,.045),
              (-.118,.016,-.004,.036,.04),(-.106,.016,-.004,.033,.037),(-.099,.016,-.004,.032,.036)],'palm')
 for y,w,h in [(-.148,.042,.045),(-.135,.04,.043),(-.106,.033,.037),(-.101,.032,.036)]:
  binding(y,.016,-.004,w,h,.00152,'welt')
 loft('Handschuhriemen',[(-.131,.016,-.004,.040,.043),(-.127,.016,-.004,.0405,.0435),
                         (-.115,.016,-.004,.0375,.0415),(-.113,.016,-.004,.036,.0405)],'hide')
 for y in (-.126,-.117):
  seam([cross(y,.016,-.004,.041 if y<-.12 else .038,.044 if y<-.12 else .042,a*2*pi/16) for a in range(17)])
 line('Druckknopf',(-.005,-.121,.031),(-.008,-.121,.038),.0076,'brass')
 ell('Niete',(-.008,-.121,.038),(.0054,.0054,.00255),'brass')
 # Tailored cloth extends behind the near plane as one rigid sleeve, never scaled during motion.
 sleeve=[(-.51,.105,-.097,.086,.091),(-.424,.083,-.078,.081,.086),
         (-.368,.06,-.055,.075,.078),(-.311,.044,-.038,.071,.071),
         (-.282,.037,-.029,.069,.068),(-.263,.034,-.025,.066,.065),
         (-.25,.031,-.022,.065,.068),(-.241,.029,-.020,.061,.060),
         (-.235,.028,-.019,.060,.061),(-.224,.026,-.017,.065,.066),
         (-.21,.023,-.014,.065,.064),(-.195,.021,-.011,.060,.061),
         (-.186,.019,-.009,.056,.054),(-.179,.018,-.008,.055,.054),
         (-.171,.017,-.007,.050,.051),(-.165,.016,-.006,.049,.05),
         (-.146,.016,-.004,.046,.048),(-.141,.016,-.004,.042,.044)]
 loft('Feldjacke rechts',sleeve,'wool')
 for a in (1.93,2.01):pipe('Kappnaht',[cross(*p,a) for p in sleeve[:-1]],.00143,'fold',7)
 for i in (-6,-4,-2):binding(*sleeve[i],.00147,'fold')
 bpy.context.view_layer.update()
 # Bake this single neutral pose in the mirror's frame so hand, shaft and sleeve share one rigid transform.
 grip=Matrix.Translation(Vector((0,0,-.207)))@Matrix.Rotation(radians(202),4,'Z')
 for o in bpy.context.scene.objects:
  if o.get('part')=='Griffhand':o.matrix_world=grip@o.matrix_world

def turned(name,profile,key,n=40,flutes=0):
 # A solid of revolution about the handle axis, bottom to top.
 v=[];f=[]
 for z,r in profile:
  for i in range(n):
   a=2*pi*i/n
   w=r*(1+.037*cos(flutes*a)) if flutes else r
   v.append((w*cos(a),w*sin(a),z))
 for j in range(len(profile)-1):
  for i in range(n):
   a=j*n+i;b=j*n+(i+1)%n;f.append((a,b,b+n,a+n))
 f.extend([tuple(reversed(range(n))),tuple(range(len(v)-n,len(v)))])
 return obj(name,v,f,key,smooth=True)

def mirror():
 start('Handspiegel57');metalwork()
 mat('wood','Gebeiztes Nussbaumholz','72442A',1,.54)
 mat('nickel','Matt vernickeltes Messing','B5AB8E',3,.38,.79)
 mat('glass','Versilbertes Spiegelglas','A1B6B0',8,.09,.94)
 mat('brun','Patinierte Fassung','72532D',4,.48,.77)
 part('Fassung')
 def disk(name,r,y0,y1,k,rim=.0004):
  o=line(name,(0,y0,0),(0,y1,0),r,k,rim,96)
  o.scale.y=1.103
  return o
 def oval(name,r,y,t,k):
  o=ring(name,(0,y,0),r,t,k,'Y',96,10)
  o.scale.y=1.103
  return o
 disk('Rückdeckel',.089,-.0098,.004,'brun',.003)
 disk('Satiniertes Medaillon',.078,-.0124,-.009,'nickel',.001)
 oval('Gebördelter Rand',.088,.0036,.0058,'brass')
 oval('Gegenfalz',.0868,-.006,.0028,'nickel')
 oval('Glasauflage',.0829,.006,.0036,'black')
 oval('Polierter Innenrand',.0826,.009,.0018,'nickel')
 oval('Perlstab',.088,.0088,.0013,'brass')
 for i in range(128):
  a=i*2*pi/128
  ell('Prägung',(.088*cos(a),.00944,.09705*sin(a)),(.00145,.00116,.00145),'brass',6)
 for r in (.029,.065,.072):oval('Gravur',r,-.0124,.00077,'brun')
 for side in (-1,1):
  pipe('Schulter',[(side*.041,0,-.088),(side*.034,0,-.096),(side*.02,0,-.105),(side*.009,0,-.116)], [.003,.004,.005,.0057],'brass',10)
  for i in range(4):
   ell('Palmette',(side*(.011+.0049*i),.004,-.100+.0025*i),(.0036,.003,.0082-.0009*i),'brass')
 turned('Zwinge',[(-.151,.014),(-.148,.017),(-.142,.016),(-.135,.015),(-.131,.013),(-.122,.0105),(-.11,.013),(-.104,.019),(-.096,.017),(-.092,.012)],'brun')
 for z,r in [(-.143,.016),(-.136,.015),(-.111,.013),(-.105,.0185)]:
  ring('Zierring',(0,0,z),r,.0016,'nickel')
 ell('Muschel',(0,.012,-.107),(.009,.0045,.009),'brass')
 ell('Kitt',(0,.016,-.107),(.005,.0014,.005),'iron')
 turned('Griffstück',[(-.28,.011),(-.276,.015),(-.268,.016),(-.26,.015),(-.247,.0144),(-.228,.0148),(-.205,.0147),(-.187,.0143),(-.16,.0136),(-.151,.014),(-.146,.015)],'wood',48,12)
 turned('Endkappe',[(-.292,.006),(-.29,.010),(-.283,.015),(-.277,.017),(-.27,.0165),(-.266,.0152)],'brun')
 ring('Endband',(0,0,-.27),.0162,.0014,'nickel')
 ring('Öse',(0,0,-.297),.0068,.0019,'brass','Y',24)
 part('Glas')
 disk('Glas mit Facette',.0814,.0052,.0098,'glass',.0015)
 part('Griffhand')
 glove()
 save()

if __name__=='__main__':
 request=sys.argv[sys.argv.index('--')+1]
 jobs={'shaft':entry ,'mirror':mirror}
 if request=='all':
  for build in jobs.values():build()
 else:jobs[request]()
