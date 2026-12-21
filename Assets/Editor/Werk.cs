using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEditor.Build.Reporting;
using System.IO;
using System.Collections.Generic;
using System.Linq;
using V=UnityEngine.Vector3;
public static partial class Construct{
 const string ga="Assets/G/";
 const string src="../../work/G/";
 static Dictionary<string,GameObject> prefabs=new();
 static List<string> placed=new();
 static MeshRenderer[] oldArt;
 static string room;
 static void ImportKit(){
  var mat=AssetDatabase.LoadAssetAtPath<Material>(ga+"Werk.mat");
  if(!mat){mat=new Material(Shader.Find("Archive/Surface"));AssetDatabase.CreateAsset(mat,ga+"Werk.mat");}
  mat.SetFloat("_Kind",18);mat.mainTexture=AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/ColdSteel.png");
  mat.SetTexture("_Detail",AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/Boards.png"));EditorUtility.SetDirty(mat);
  foreach(var path in Directory.GetFiles(src+"mesh","*.bin")){
   string id=Path.GetFileNameWithoutExtension(path);
   using var r=new BinaryReader(File.OpenRead(path));
   int n=r.ReadInt32(),count=r.ReadInt32();
   var v=new V[n];var normal=new V[n];var uv=new Vector2[n];var colors=new Color32[n];var indices=new int[count];
   V Read()=>P(r.ReadSingle(),r.ReadSingle(),r.ReadSingle());
   for(int i=0;i<n;i++){
    v[i]=Read();normal[i]=Read();uv[i]=new Vector2(r.ReadSingle(),r.ReadSingle());colors[i]=new Color32(r.ReadByte(),r.ReadByte(),r.ReadByte(),r.ReadByte());
   }
   for(int j=0;j<count;j++)indices[j]=r.ReadInt32();
   if(r.BaseStream.Position!=r.BaseStream.Length||indices.Max()>=n)throw new System.Exception(id);
   for(int j=0;j<count;j+=3){
    int a=indices[j],b=indices[j+1],c=indices[j+2];
    if(V.Dot(V.Cross(v[b]-v[a],v[c]-v[a]),normal[a])<=0)throw new System.Exception("Face reversed in "+id);
   }
   var mesh=AssetDatabase.LoadAssetAtPath<Mesh>(ga+id+".asset");
   if(!mesh){mesh=new Mesh{name=id};AssetDatabase.CreateAsset(mesh,ga+id+".asset");}
   mesh.Clear();mesh.indexFormat=UnityEngine.Rendering.IndexFormat.UInt32;
   mesh.vertices=v;mesh.normals=normal;mesh.uv=uv;mesh.colors32=colors;mesh.triangles=indices;mesh.RecalculateBounds();EditorUtility.SetDirty(mesh);
   var o=new GameObject(id);o.AddComponent<MeshFilter>().sharedMesh=mesh;o.AddComponent<MeshRenderer>().sharedMaterial=mat;
   prefabs[id]=PrefabUtility.SaveAsPrefabAsset(o,ga+id+".prefab");Object.DestroyImmediate(o);
  }
  AssetDatabase.SaveAssets();
 }
 static Transform Put(string id,V pos,float yaw=0,Transform parent=null){
  var go=(GameObject)PrefabUtility.InstantiatePrefab(prefabs[id]);var t=go.transform;
  t.SetPositionAndRotation(pos,Quaternion.Euler(0,yaw,0));
  if(parent)t.SetParent(parent,true);
  PrefabUtility.RecordPrefabInstancePropertyModifications(t);
  placed.Add(room+"\tWerkstatt.blend / "+id+"\tmesh/"+id+".bin\t"+ga+id+".asset\t"+ga+id+".prefab\t"+pos.ToString("F3"));
  return t;
 }
 static void Hide(System.Func<MeshRenderer,V,bool> test){
  foreach(var r in oldArt)if(r.enabled&&!r.GetComponent<TextMesh>()&&test(r,r.transform.position))r.enabled=false;
 }
 static bool Near(V a,V b,float x,float y,float z)=>Mathf.Abs(a.x-b.x)<x&&Mathf.Abs(a.y-b.y)<y&&Mathf.Abs(a.z-b.z)<z;
 static void Sign(V p,float yaw,string label,float scale=1,Transform par=null){
  var t=Put("Schild",p,yaw,par);t.localScale=V.one*scale;
  root=par?par:new GameObject("Beschriftung").transform;
  V q=p+t.right*(.029f*scale);
  Label(label,q.x,q.y,q.z,yaw-90,.105f*scale,"F2E6BF",.786f*scale);
 }
 static void DeskFit(string name,float x,float y,float z,string wood,int side){
  room=name;V p=P(x,y,z);
  Hide((r,a)=>Near(a,p+V.up*.45f,.46f,.43f,1.01f)&&a.y>y+.026f&&r.name!="Floor"||Near(a,p+P(0,.969f,.65f),.105f,.093f,.134f)&&r.name!="Tag");
  Put("Pult_"+wood,p,side==1?0:180);
  if(name!="Wache")Put("Tasse",p+P(0,.876f,.65f),side==1?0:180);
 }
 static void FitHall(){
  room="Hauptgang";
  Hide((r,p)=>r.transform.parent&&((r.transform.parent.name=="Intake / corridor"&&Mathf.Abs(Mathf.Abs(p.x)-1.47f)<.01f&&p.y>2.7f)||(r.transform.parent.name=="Fire main"&&p.y>2.5f)));
  for(int i=0;i<6;i++){
   int side=i%2==0?-1:1;float z=5+7*(i/2);
   V anchor=P(2*side,0,z);
   Hide((r,p)=>r.transform.parent&&r.transform.parent.name=="Intake / corridor"&&Near(p,anchor+V.up*1.19f,.27f,1.18f,.875f)&&Mathf.Abs(p.z-z)>.7f&&Mathf.Abs(p.z-z)<.87f);
   Put("Zarge",anchor,side==1?180:0);
  }
  foreach(int side in new[]{-1,1}){
   for(int j=0;j<6;j++)Put("Rohr",P(1.47f*side,2.77f,1.89f+j*3.78f),side==1?180:0);
   Put("Bogen",P(1.47f*side,2.77f,22.68f));
  }
  foreach(var leaf in game.gameObject.scene.GetRootGameObjects().Where(g=>g.name.EndsWith(" / Tür"))){
   var t=leaf.transform;Hide((r,p)=>r.transform.IsChildOf(t));
   foreach(var tx in t.GetComponentsInChildren<TextMesh>())tx.gameObject.SetActive(false);
   var center=t.TransformPoint(P(0,0,.73f));
   Put("Schutztuer",center,t.eulerAngles.y,t);
   var handle=Put("Klinke",t.TransformPoint(P(0,1.12f,1.235f)),t.eulerAngles.y,t);
   var hinge=leaf.AddComponent<Fluegel>();hinge.handle=handle;
   foreach(var c in leaf.GetComponentsInChildren<Collider>())c.name="Türblatt";
  }
  Hide((r,p)=>r.name=="WatchPlate"||r.name=="StoresPlate"||r.name=="ExitPlate"||r.transform.parent&&r.transform.parent.name=="Enamel and water damage"&&(Near(p,P(1.86f,1.71f,6.52f),.06f,.14f,.49f)||Near(p,P(-1.86f,1.75f,6.53f),.06f,.14f,.49f)||Near(p,P(0,1.67f,.21f),.49f,.14f,.06f)));
  Sign(P(-1.862f,1.75f,6.53f),0,"Wache");Sign(P(1.862f,1.71f,6.52f),180,"Gerätelager");Sign(P(0,1.67f,.21f),-90,"Ausgang");
  Hide((r,p)=>Near(p,P(1.77f,1.19f,3.81f),.12f,.143f,.125f));
  Put("Schalter",P(1.808f,1.19f,3.81f),180);
  Put("Knebel",game.toggle.position,180,game.toggle);
  Hide((r,p)=>Near(p,P(1.71f,1.5f,10.64f),.018f,1.5f,.016f));
  Put("Ventil",P(1.71f,1.5f,10.64f),180);
  DeskFit("Eingang",-1.39f,0,2.7f,"walnut",1);
  DeskFit("Wache",-6.48f,0,5,"oak",1);
  Hide((r,p)=>Near(p,P(-5.43f,.5f,6.12f),.3f,.51f,.3f));
  Put("Stuhl",P(-5.43f,0,6.12f),-12);
  Put("Buch_oxblood",P(-6.52f,.94f,4.37f),-9).localScale=P(.78f,1,.73f);
  Hide((r,p)=>r.transform.parent&&r.transform.parent.name=="Watch furniture"&&p.z>6.68f&&p.x>-5.9f);
  Put("Bett",P(-4.1f,0,7.14f)).localScale=P(1.58f,.804f,1);
  Put("Fernsprecher",P(-6.486f,.879f,5.646f));
  Hide((r,p)=>Near(p,P(-6.48f,.966f,5.65f),.09f,.1f,.14f));
  room="Titel";
  Hide((r,p)=>r.transform.parent&&r.transform.parent.name=="Isolated title set"&&p.y<2.55f&&p.y>.02f&&p.z>6.95f&&p.z<7.36f&&Mathf.Abs(p.x-40)<1.15f);
  foreach(var tx in Object.FindObjectsByType<TextMesh>(FindObjectsInactive.Exclude))if(tx.text=="GESPERRT"&&tx.transform.position.x>35)tx.gameObject.SetActive(false);
  var title=P(40,0,7.22f);
  Put("Zarge",title,90).localScale=P(1.1f,1.08f,1.21f);
  Put("Schutztuer",title,90).localScale=P(1.1f,1.08f,1.21f);
  Put("Klinke",title+P(.61f,1.21f,0),90);Sign(title+P(0,1.57f,-.091f),90,"Gesperrt",.8f);
 }
 static void FitRooms(){
  DeskFit("Gerätelager",6.39f,0,5.78f,"green",-1);
  DeskFit("Krankenstube",-6.43f,0,12,"green",1);
  DeskFit("Wartung",6.43f,0,12,"oak",-1);
  DeskFit("Anwesenheit",16.32f,-3,19,"walnut",-1);
  DeskFit("Registratur",13.13f,-3,23.66f,"oak",1);
  DeskFit("Luftwache",21.3f,-3,23.76f,"green",-1);
  foreach(var t in game.gameObject.scene.GetRootGameObjects().Where(g=>g.name=="Archive rack"||g.name=="Night shift records").Select(g=>g.transform)){
   var p=t.position;
   room=p.y<0?"Registratur":p.x<0?"Wache":p.z<8?"Gerätelager":"Wartung";
   Hide((r,a)=>r.transform.IsChildOf(t));
   Put("Regal",p,t.eulerAngles.y+(p.y<0||p.z<5?180:0));
   int count=p.y<0?13:p.z>8?8:p.x<0?11:14;
   for(int i=0;i<count;i++){
    var a=t.TransformPoint(P(0,.307f+i/4*.49f,-.66f+i%4*.44f));
    if((i==9||i==6)&&p.y<=0){
     for(int j=0;j<2;j++)Put(j==0?"Buch_green":"Buch_navy",a+V.up*(j*.116f-.102f),90+4*j).localScale=P(.72f,.91f,.61f);
    }else Put((i+(int)p.x)%3==0?"Kiste_green":"Kiste_ash",a,t.eulerAngles.y);
   }
  }
  foreach(float z in new[]{10.05f,14.01f,17.04f,21.02f}){
   bool bunk=z>16;room=bunk?"Mannschaft":"Krankenstube";float x=bunk?-4.46f:-4.42f;
   Hide((r,p)=>Near(p,P(x,1,z),1.04f,.99f,.47f));
   Put("Bett",P(x,0,z));
   if(bunk)Put("Bett",P(x,.98f,z));
  }
  room="Gerätelager";
  Put("Pruefschrank",P(6.55f,0,3.86f),-90);
  Put("Spindtuer",P(6.035f,1.43f,3.446f),-20);
  room="Krankenstube";
  Put("Verbandkasten",P(-6.44f,.878f,11.347f));
  Hide((r,p)=>Near(p,P(-6.62f,.983f,11.55f),.04f,.12f,.33f));
  for(int j=0;j<5;j++)Put("Flasche",P(-6.64f,.876f,11.681f+j*.097f)).localScale=V.one*(j%3==0?.8f:1);
  room="Mannschaft";
  Hide((r,p)=>Near(p,P(-6.64f,1,19),.331f,1,1.38f));
  for(int i=-2;i<=2;i++)Put(i==0?"Spind_navy":"Spind_green",P(-6.64f,.99f,19+i*.55f));
  foreach(var tx in Object.FindObjectsByType<TextMesh>(FindObjectsInactive.Exclude)){
   if(Near(tx.transform.position,P(-6.319f,1.52f,19),.01f,.01f,1.2f))tx.transform.position+=V.left*.009f;
  }
  room="Wartung";
  Put("Werkzeugbrett",P(6.884f,1.59f,13.814f),180).localScale=P(1,1,.65f);
  Hide((r,p)=>r.transform.parent&&r.transform.parent.name=="Tools and return pipes"&&p.z>13.9f);
  for(int i=0;i<3;i++){
   float x=3.12f+.54f*i;Put("Ventil",P(x,1.5f,14.4f),90);
   Put("Handrad",P(x,1.36f,14.11f),90).localScale=V.one*.78f;
  }
  Hide((r,p)=>r.transform.IsChildOf(game.door)&&p.y<2.24f);
  Put("Schiebetuer",P(2.4f,.03f,12),0,game.door);
  Sign(P(2.4f-.095f,1.68f,12),180,"04   WARTUNG",.72f,game.door);
  Sign(P(2.4f+.095f,1.68f,12),0,"04   GANG",.72f,game.door);
  room="Verteilung";
  Hide((r,p)=>r.transform.IsChildOf(game.panel)&&r.name=="Cover");
  Put("Wartungsfeld",P(6.48f,1.25f,19),0,game.panel);
  Put("Griff",P(6.579f,1.18f,19.53f),0,game.panel);
  Put("Falz",P(6.47f,1.25f,19));
  foreach(float side in new[]{-1,1}){
   Hide((r,p)=>r.name=="Fixed"&&Mathf.Abs(p.z-19-side*1.68f)<.1f);
   Put("Wartungsfeld",P(6.48f,1.25f,19+side*1.68f));
  }
  foreach(var data in new[]{("Anwesenheit","oxblood",16.13f,-2.06f,19f),("Registratur","green",13.18f,-2.059f,23.07f),("Luftwache","navy",21.12f,-2.057f,23.75f)}){
   var (name,cloth,x,y,z)=data;room=name;var a=P(x,y,z);
   Hide((r,p)=>Near(a,p,.246f,.063f,.331f));
   Put("Buch_"+cloth,P(x,-2.0575f,z));
  }
  room="Treppe";
  Hide((r,p)=>p.x>7.23f&&p.x<12.5f&&Mathf.Abs(Mathf.Abs(p.z-19)-.85f)<.052f&&(r.name=="Red"||r.name=="Iron")&&p.y<1);
  foreach(int i in new[]{-1,1})Put("Handlauf",P(7.35f,.86f,19+.82f*i)).localScale=P(1,1,i);
  room="Registratur";
  foreach(string key in new[]{"Return","Exhaust"}){
   var spindle=GameObject.Find(key+" spindle").transform;
   Hide((r,p)=>r.transform.IsChildOf(spindle)||Near(p,spindle.position+V.right*.19f,.012f,.24f,.01f));
   Put("Handrad",spindle.position,180,spindle);
   Put("Ventil",spindle.position+P(.19f,.14f,0),180).localScale=P(.78f,1,.78f);
  }
  room="Luftwache";
  for(int j=0;j<3;j++){
   var p=P(18.07f+j*1.38f,-1.69f,21.81f);
   Hide((r,a)=>Near(a,p,.48f,1.022f,.569f));
   Put("Kessel",p);
  }
  foreach(var lamp in oldArt.Where(r=>r.name=="Amber"||r.name=="Milk")){
   var p=lamp.transform.position;if(lamp.bounds.size.y<.2f||lamp.bounds.size.y>.23f)continue;
   Hide((r,a)=>r!=lamp&&Near(p,a,.11f,.17f,.11f)&&r.transform.parent==lamp.transform.parent);
   room=p.x>30?"Titel":p.y<0?p.z<21?"Anwesenheit":p.x>17?"Luftwache":"Registratur":Mathf.Abs(p.x)<2?"Hauptgang":p.x<0?p.z<8?"Wache":p.z<15?"Krankenstube":"Mannschaft":p.z<8?"Gerätelager":p.z<15?"Wartung":"Verteilung";
   Put("Schutzkorb",p);
  }
 }
 public static void BuildG(){
  var scene=EditorSceneManager.OpenScene("Assets/Wing18.unity");game=Object.FindAnyObjectByType<Survey>();
  oldArt=Object.FindObjectsByType<MeshRenderer>(FindObjectsInactive.Exclude);
  ImportKit();FitHall();FitRooms();
  File.WriteAllLines(src+"Platzierung.tsv",new[]{"Raum\tBlender\tExport\tMesh\tPrefab\tPosition"}.Concat(placed));
  if(!EditorSceneManager.SaveScene(scene,"Assets/Werk18.unity"))throw new System.Exception("Scene save");
  var saved=EditorSceneManager.OpenScene("Assets/Werk18.unity");
  var active=Object.FindObjectsByType<MeshFilter>(FindObjectsInactive.Exclude).Where(f=>f.sharedMesh&&AssetDatabase.GetAssetPath(f.sharedMesh).StartsWith(ga)&&f.GetComponent<MeshRenderer>().enabled).ToArray();
  Debug.Log("WERK live "+active.Length+" expected "+placed.Count);
  if(active.Length!=placed.Count)throw new System.Exception("Missing instances");
  var result=BuildPipeline.BuildPlayer(new[]{saved.path},"../Windows-R18-G3/FEHLBESTAND.exe",BuildTarget.StandaloneWindows64,BuildOptions.None);
  if(result.summary.result!=BuildResult.Succeeded)throw new System.Exception("Build failed");
 }
}
