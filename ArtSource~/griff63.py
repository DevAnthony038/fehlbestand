"""Right-hand power grip over the original Handspiegel57. Only the gloved hand is exported."""
import sys
from pathlib import Path
sys.path.insert(0,str(Path(__file__).resolve().parent))
from feldzeug63 import *
from mathutils.bvhtree import BVHTree

def rolled(name,path,k='hide',steps=22):
 # Elliptic finger sections with a continuous upper surface, including the bent fingertips.
 rows=[];ridge=[];inside=[]
 for i,(x,y,z,r,h) in enumerate(path):
  prev=Vector(path[max(0,i-1)][:3]);nxt=Vector(path[min(i+1,len(path)-1)][:3])
  p=Vector((x,y,z));d=(nxt-prev).normalized()
  out=Vector((d.y,-d.x,0)).normalized()
  top=out.cross(d)
  def edge(a):return p+out*(r*power(cos(a),.93))+top*(h*power(sin(a),.93))
  rows.append([edge(j*tau/steps) for j in range(steps)])
  ridge.append(edge(2.33 if name=='Opponierter Daumen' else .98));inside.append(edge(-1.17))
 # d cross out points down, so rows are oriented consistently with loops().
 o=loops(name,rows,k,.14)
 if name!='Daumenballen':
  pipe('Fingerkeder',ridge[1:-1],.00072,'welt',7,w=.09)
  stitches([p+Vector((0,0,.00044)) for p in ridge[2:-3]],'thread',.00027,.004)
  pipe('Vierchette',inside[1:-1],.00048,'heel',7,w=.09)
 return o

def hand():
 # Positive X is the back of the right hand. Positive Y runs toward the fingertips before curling.
 palm=[(-.151,.026,-.046,.038,.041),(-.129,.025,-.038,.036,.038),
       (-.112,.024,-.031,.033,.036),(-.100,.023,-.027,.031,.035),
       (-.092,.022,-.023,.032,.035),(-.081,.021,-.019,.033,.036),
       (-.067,.020,-.015,.033,.038),(-.054,.020,-.011,.033,.041),
       (-.039,.022,-.007,.031,.044),(-.030,.024,-.004,.027,.046),
       (-.022,.027,-.002,.023,.047),(-.014,.030,-.001,.020,.047),
       (-.006,.031,.000,.018,.046),(.001,.032,.001,.018,.045),
       (.008,.033,.001,.015,.043),(.014,.032,.003,.012,.038),
       (.019,.030,.005,.007,.031),(.021,.029,.006,.003,.022)]
 body=loft('Handfläche',palm,'hide',.8,44)
 # Thenar and first web space transition into the palm by voxel union. Do not fuse separate fingers.
 heel=pipe('Daumenballen',[(.015,-.087,-.016),(.007,-.069,-.003),(.006,-.051,.01),(.006,-.039,.022),(.005,-.032,.031)], [.011,.017,.0198,.020,.014],'hide',24)
 web=pipe('Sattelgelenk',[(.008,-.046,.016),(.013,-.032,.03),(.021,-.022,.0345),(.025,-.011,.036),(.029,-.001,.034)], [.018,.015,.013,.011,.010],'hide',22)
 bpy.ops.object.select_all(action='DESELECT')
 for o in (body,heel,web):o.select_set(True)
 bpy.context.view_layer.objects.active=body;bpy.ops.object.join()
 body.data.remesh_voxel_size=.00108
 bpy.ops.object.voxel_remesh()
 sm=body.modifiers.new('Weiche Übergänge','SMOOTH');sm.factor=.75;sm.iterations=4
 bpy.ops.object.modifier_apply(modifier=sm.name)
 dec=body.modifiers.new('Reduktion','DECIMATE');dec.ratio=.28
 bpy.ops.object.modifier_apply(modifier=dec.name)
 for p in body.data.polygons:p.use_smooth=True
 for a in (-.43,.015,.46):
  ledge=[section(*s,a,.8,.00028) for s in palm[5:14]]
  pipe('Ziernaht Rücken',ledge,.00098,'heel',8,w=.13)
  stitches([p+Vector((.00071,0,0)) for p in ledge],r=.00028)
 # Glove cut: four independent fingers, index highest, individual fingertip roll and depth.
 for j,(name,z,h,reach) in enumerate([('Zeigefinger',.03355,.01165,4),('Mittelfinger',.01085,.01155,18),('Ringfinger',-.01155,.0109,13),('Kleiner Finger',-.0321,.0094,-4)]):
  path=[]
  for a,r,f in [(0,.035,.93),(11,.0332,1.055),(26,.031,1.016),(42,.029,.997),(60,.028,.98),(76,.0269,.956),(88,.0267,.992),(101,.0264,1.003),(117,.0261,.98),(131,.0258,.93),(147,.0256,.94),(160,.0256,.95),(172,.0254,.921),(185,.0251,.878),(198,.0246,.838),(209,.0242,.747),(218,.0241,.546),(223,.0241,.295),(225,.024,.095)]:
   q=radians(a+reach*max(0,(a-112)/113))
   # The little fingertip folds in a little more tightly around the wood.
   r-=max(0,j-1)*.00067*min(1,a/70)
   dz=.00132*sin(q+.15)-.00225*max(0,(a-117)/108)+.00051*j
   path.append((r*cos(q),r*sin(q),z+dz,h*f*1.064,h*f))
  rolled(name,path,'grain' if j==0 else 'hide')
  for idx in (6,11):
   x,y,zc,r0,h0=path[idx];d=atan2(y,x)
   for off in (-.105,.02):
    pts=[]
    for a in [-.9,-.57,-.22,.16,.47,.76]:
     v=d+off+.086*a*a
     rr=hypot(x,y)+r0*cos(a)
     pts.append((rr*cos(v),rr*sin(v),zc+h0*sin(a)))
    pipe('Beugefalte',pts,.00048,'heel',6,w=.08)
 # Thumb opposes index from the near side of the grip and crosses its pad.
 thumb=[(.011,-.063,.004,.011,.012),(.006,-.052,.015,.017,.017),
        (.006,-.042,.024,.0179,.0176),(.006,-.034,.032,.0163,.0168),
        (.004,-.030,.037,.0146,.0152),(-.002,-.0271,.039,.0137,.014),
        (-.009,-.0252,.039,.0131,.0136),(-.015,-.0254,.036,.0126,.013),
        (-.020,-.0241,.032,.0123,.0121),(-.024,-.022,.027,.0115,.011),
        (-.026,-.020,.023,.0093,.0089),(-.027,-.019,.02,.0066,.0062),(-.0278,-.0185,.018,.0027,.0025)]
 thumb=[tuple(v) for pair in zip(thumb,thumb[1:]) for v in (pair[0],tuple((a+b)*.5 for a,b in zip(*pair)))]+[thumb[-1]]
 rolled('Opponierter Daumen',thumb,'grain',32)
 for i in [0,1]:
  path=[section(*s,2.49+.063*i-.023*j,.8,.00037) for j,s in enumerate(palm[4:10])]
  pipe('Zugfalte',path,[.00038,.00081,.00092,.00088,.00061,.0003],'heel',7,w=.1)
 for a in (.95,1.22):
  pipe('Daumenbeuge',[(-.009-.0108*cos(t),-.026-.012*sin(t),.039+.012*cos(t)*a*.72) for t in (.55,.87,1.2,1.58,1.9)],.00042,'heel',6)
 # Supple rolled glove cuff and short welt at the wrist. Shaft radius is sampled from the original fluted shaft.
 band=[(-.162,.027,-.049,.044,.046),(-.154,.026,-.047,.044,.045),(-.145,.026,-.044,.042,.043),
       (-.133,.025,-.039,.040,.042),(-.126,.025,-.036,.038,.041),(-.121,.024,-.035,.037,.04),
       (-.111,.024,-.031,.034,.037),(-.104,.023,-.028,.0335,.0365),(-.101,.023,-.027,.032,.0358)]
 loft('Handschuhbund',band,'heel')
 for row in (band[1],band[-2]):bind(row,'welt',.00128)
 strap=[(y,x,z,w+.00165,h+.00165) for y,x,z,w,h in band[3:7]]
 loft('Kappstreifen',strap,'hide',.88)
 for row in strap[1:-1]:stitches([section(*row,a*tau/56,.88,.00022) for a in range(57)],'thread',.00033)
 p=section(*strap[1],1.074,.88,.00017);n=Vector((.478,-.23,.879)).normalized()
 line('Knopfunterteil',p-n*.001,p+n*.003,.0089,'welt',.0012,24)
 line('Knopf',p+n*.002,p+n*.005,.00785,'copper',.0015,24)
 line('Niete',p+n*.004,p+n*.0057,.004,'brass',.00062,20)
 sleeve=[(-.50,.143,-.202,.086,.091),(-.415,.113,-.17,.081,.082),(-.36,.087,-.138,.076,.074),
         (-.315,.067,-.116,.073,.074),(-.296,.058,-.107,.069,.067),(-.285,.054,-.102,.071,.068),
         (-.271,.049,-.096,.066,.064),(-.260,.046,-.091,.07,.068),(-.247,.042,-.085,.068,.067),
         (-.229,.038,-.077,.063,.067),(-.218,.035,-.072,.059,.065),(-.209,.034,-.069,.063,.061),
         (-.197,.032,-.064,.061,.06),(-.187,.031,-.061,.054,.054),(-.185,.030,-.059,.053,.054),
         (-.180,.029,-.057,.053,.054),(-.163,.027,-.051,.052,.052),(-.145,.026,-.045,.050,.05),(-.142,.026,-.044,.047,.048)]
 tunic_sleeve(sleeve,side=1,angle=1.98)

def assemble(angle):
 start('Spiegel63');kit();part('Griffhand');hand()
 bpy.context.view_layer.update()
 grip=Matrix.Translation(Vector((0,0,-.207)))@Matrix.Rotation(radians(angle),4,'Z')
 # Respect the lobed walnut handle with a slight cushion preload. Only correct the inner contact surface.
 shaft=[(-.26,.015),(-.247,.0144),(-.228,.0148),(-.205,.0147),(-.187,.0143),(-.16,.0136),(-.151,.014)]
 for o in bpy.context.scene.objects:
  w=grip@o.matrix_world
  if o.name.split('.')[0] in ['Handfläche','Zeigefinger','Mittelfinger','Ringfinger','Kleiner Finger','Opponierter Daumen']:
   inv=w.inverted()
   for v in o.data.vertices:
    p=w@v.co;r=hypot(p.x,p.y)
    if r>.017 or p.z<-.26 or p.z>-.151:continue
    a=atan2(p.y,p.x)
    for (za,ra),(zb,rb) in zip(shaft,shaft[1:]):
     if za<=p.z<=zb:
      radius=(ra+(rb-ra)*(p.z-za)/(zb-za))*(1+.037*cos(a*12))
      if r<radius+.00012:
       p.x=cos(a)*(radius+.00012);p.y=sin(a)*(radius+.00012);v.co=inv@p
      break
  o.matrix_world=w
 # The exact reference is visible to an artist in the .blend but never exported as a second mirror.
 with bpy.data.libraries.load(str(root/'Handspiegel57.blend'),link=False) as (src,dst):dst.objects=src.objects
 ref=bpy.data.collections.new('Suchspiegel 57 · Maßreferenz, kein Export')
 bpy.context.scene.collection.children.link(ref)
 for o in dst.objects:
  if o and o.get('part') in ('Fassung','Glas'):ref.objects.link(o)
 assert len(ref.objects)>100
 bpy.context.view_layer.update()
 handle=next(o for o in ref.objects if o.name.startswith('Griffstück'))
 bvh=BVHTree.FromObject(handle,bpy.context.evaluated_depsgraph_get())
 checks={}
 for o in bpy.context.scene.objects:
  if o.get('part')!='Griffhand':continue
  # A triangle across two valleys can still touch a flute. Check triangle pairs against the actual turning.
  me=o.data;me.calc_loop_triangles();w=o.matrix_world;inv=w.inverted()
  tris=[tuple(t.vertices) for t in me.loop_triangles]
  for i in range(16):
   world=[w@v.co for v in me.vertices]
   touched=BVHTree.FromPolygons(world,tris,all_triangles=True).overlap(bvh)
   if not touched:break
   for j in {v for a,b in touched for v in tris[a]}:
    p=world[j];r=hypot(p.x,p.y)
    if r<.019:
     p.x+=.000082*p.x/r;p.y+=.000082*p.y/r;me.vertices[j].co=inv@p
  me.update()
  if o.name not in ('Handfläche','Zeigefinger','Mittelfinger','Ringfinger','Kleiner Finger','Opponierter Daumen'):continue
  d=[]
  for v in o.data.vertices:
   pt=handle.matrix_world.inverted()@o.matrix_world@v.co
   if hypot(pt.x,pt.y)<.024:
    point,n,i,dist=bvh.find_nearest(pt)
    d.append(dist if n.dot(pt-point)>0 else -dist)
  finger=BVHTree.FromObject(o,bpy.context.evaluated_depsgraph_get())
  inv=o.matrix_world.inverted()
  reverse=[finger.find_nearest(inv@handle.matrix_world@p.co)[-1] for p in handle.data.vertices]
  checks[o.name]=[round(1000*min(min(d),min(reverse)),3),sum(v<.0008 for v in d+reverse)]
 print('Walnut contact [mm,count]',checks)
 assert len(checks)==6
 dep=bpy.context.evaluated_depsgraph_get()
 def tree(os):
  vs=[];ts=[]
  for o in os:
   ev=o.evaluated_get(dep);me=ev.to_mesh();me.calc_loop_triangles()
   off=len(vs);vs.extend(o.matrix_world@v.co for v in me.vertices)
   ts.extend(tuple(i+off for i in t.vertices) for t in me.loop_triangles)
   ev.to_mesh_clear()
  return BVHTree.FromPolygons(vs,ts,all_triangles=True)
 stem=tree([handle])
 crosses={}
 for o in bpy.context.scene.objects:
  if o.get('part')!='Griffhand':continue
  n=len(stem.overlap(tree([o])))
  if n:crosses[o.name]=n
 print('Triangle intersections with handle',crosses)
 assert not crosses,crosses
 bpy.context.scene.collection.children.unlink(ref)
 save()
 bpy.context.scene.collection.children.link(ref)
 (root.parent/'Test~'/'griff63.json').write_text(json.dumps(dict(angle=angle,mm=checks,intersections=crosses),indent=1,ensure_ascii=False),'utf-8')
 bpy.ops.wm.save_as_mainfile(filepath=str(root/'Spiegel63.blend'),check_existing=False,compress=True)

if __name__=='__main__':assemble(float(sys.argv[-1]))
