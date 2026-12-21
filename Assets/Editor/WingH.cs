using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEditor.Build.Reporting;
using System.IO;
using System.Collections.Generic;
using System.Linq;
using V=UnityEngine.Vector3;
public static partial class Construct{
 const string ha="Assets/H/";static void ImportH(){  foreach(var path in Directory.GetFiles("../../work/H/mesh","*.bin")){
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
   var mat=id.Contains("_")?mats[id.StartsWith("pipe_")?"modular_pipes":id]:AssetDatabase.LoadAssetAtPath<Material>(ga+"Werk.mat");   var mesh=AssetDatabase.LoadAssetAtPath<Mesh>(ha+id+".asset");
   if(!mesh){mesh=new Mesh{name=id};AssetDatabase.CreateAsset(mesh,ha+id+".asset");}
   mesh.Clear();mesh.indexFormat=UnityEngine.Rendering.IndexFormat.UInt32;
   mesh.vertices=v;mesh.normals=normal;mesh.uv=uv;mesh.colors32=colors;mesh.triangles=indices;mesh.RecalculateBounds();EditorUtility.SetDirty(mesh);
   var o=new GameObject(id);o.AddComponent<MeshFilter>().sharedMesh=mesh;o.AddComponent<MeshRenderer>().sharedMaterial=mat;
   prefabs[id]=PrefabUtility.SaveAsPrefabAsset(o,ha+id+".prefab");Object.DestroyImmediate(o);
  }
  AssetDatabase.SaveAssets();
 }


 static Transform H(string id,float x,float y,float z,float angle=0){
  var g=(GameObject)PrefabUtility.InstantiatePrefab(prefabs[id]);var t=g.transform;t.SetParent(root);t.position=P(x,y,z);t.rotation=Quaternion.Euler(0,angle,0);return t;
 }
 static Transform Hit(string id,float x,float y,float z,float w,float h,float d){
  var t=B("Iron",x,y,z,w,h,d,true,id);t.GetComponent<Renderer>().enabled=false;return t;
 }
 static void Poster(string id,float x,float y,float z,float angle,float h){
  float w=h*mats[id].mainTexture.width/mats[id].mainTexture.height;
  var parent=root;root=new GameObject(id).transform;root.SetParent(parent);
  var verts=new List<V>();var uv=new List<Vector2>();var faces=new List<int>();
  for(int j=0;j<=20;j++)for(int i=0;i<=16;i++){
   float u=i/16f,v=j/20f;int a=verts.Count;
   verts.Add(P((u-.5f)*w,(v-.5f)*h,-.031f*Mathf.Pow(u*(1-v),9)-.002f*Mathf.Sin(u*15+v*2)));
   uv.Add(new Vector2(u,v));if(i<16&&j<20)faces.AddRange(new[]{a,a+17,a+1,a+1,a+17,a+18});
  }
  var m=new Mesh{vertices=verts.ToArray(),uv=uv.ToArray(),triangles=faces.ToArray()};m.RecalculateNormals();
  AssetDatabase.CreateAsset(m,ha+id+".asset");root.gameObject.AddComponent<MeshFilter>().sharedMesh=m;root.gameObject.AddComponent<MeshRenderer>().sharedMaterial=mats[id];
  foreach(int i in new[]{-1,1})foreach(int j in new[]{-1,1})if(i!=1||j!=-1)B("Bronze",i*(w*.5f-.021f),j*(h*.5f-.024f),-.004f,.013f,.01f,.013f,false,"Pin",true).Rotate(90,0,0);
  root.position=P(x,y,z);root.rotation=Quaternion.Euler(0,angle,0);root=parent;
 }
 public static void BuildH(){
  EditorSceneManager.OpenScene("Assets/Werk18.unity");game=Object.FindAnyObjectByType<Survey>();
  foreach(var p in Directory.GetFiles("Assets","*.mat"))mats[Path.GetFileNameWithoutExtension(p)]=AssetDatabase.LoadAssetAtPath<Material>(p);
  foreach(var p in Directory.GetFiles(ha,"*.jpg")){
   string id=Path.GetFileNameWithoutExtension(p);var m=new Material(Shader.Find("Archive/Surface"));
   m.mainTexture=AssetDatabase.LoadAssetAtPath<Texture2D>(p);
   m.SetFloat("_Kind",id.Contains("_")?19:id.StartsWith("Concrete")||id.StartsWith("Painted")?21:20);
   AssetDatabase.CreateAsset(m,ha+id+".mat");mats[id]=m;
  }
  foreach(var p in Directory.GetFiles(ga,"*.prefab"))prefabs[Path.GetFileNameWithoutExtension(p)]=AssetDatabase.LoadAssetAtPath<GameObject>(p);
  ImportH();
  var wall=Object.FindObjectsByType<MeshRenderer>(FindObjectsInactive.Exclude).Single(t=>V.Distance(t.transform.position,P(14.8f,-1.5f,17.08f))<.01f);
  wall.gameObject.SetActive(false);
  Group("Meldestelle");
  Poster("Blackout",10,.067f,19.908f,0,.93f);
  B("Concrete028",14.73f,-3.1f,14.18f,4.54f,.2f,5.84f,true);
  B("Slag",14.73f,.1f,14.18f,4.54f,.2f,5.84f,true);
  B("Concrete032",12.5f,-1.5f,14.18f,.2f,3,5.86f,true);
  B("Plank",14.75f,-1.5f,11.25f,4.7f,3,.2f,true);
  foreach(int i in new[]{-1,1}){
   B("Slag",14.8f+1.54f*i,-1.5f,17.08f,1.52f,3,.2f,true);
   B("Iron",14.8f+.78f*i,-1.9f,17.08f,.08f,2.2f,.32f,true);
  }
  B("Slag",14.8f,-.4f,17.08f,1.56f,.8f,.2f,true);
  Label("MELDESTELLE",14.8f,-.55f,17.2f,180,.103f);
  H("Schutzkorb",14.76f,-.35f,14.04f);H("Schutzkorb",19.6f,-.38f,14.2f);H("Schutzkorb",19.6f,-.35f,8.5f);
  Lamp(14.76f,-.35f,14.04f);
  Poster("Luftschutz",12.62f,-1.42f,14.25f,-90,1.15f);
  H("painted_wooden_table",14.77f,-3,12.07f);Hit("Tisch",14.77f,-2.53f,12.07f,2.4f,.94f,1.12f);
  H("painted_wooden_chair_02",13.38f,-3,12.95f,138);Hit("Stuhl",13.38f,-2.6f,12.95f,.54f,.8f,.54f);
  for(int i=0;i<5;i++)H("decorative_book_set_01",13.76f+i*.047f,-2.041f,12,180).localScale=P(1,1+i*.036f,1);
  void Sheet(string id,string title,float x,float z,float angle){
   B("Paper",x,-1.43f,z,.62f,.76f,.025f,true,id);
   float front=z+(angle==0?-.017f:.017f);
   Label(title,x,-1.22f,front,angle,.064f,"392C24",.56f);
   Label("18. IV. 1945",x,-1.4f,front,angle,.05f,"80332A");
   Label("U 1    •    Ablage",x,-1.62f,front,angle,.042f,"392C24");
  }
  Sheet("Dienst","Dienstplan",14.23f,11.38f,180);Sheet("Auftrag","Laufzettel",15.29f,11.38f,180);
  B("Brass",14.77f,-1.905f,12.409f,1.63f,.207f,.26f);
  B("Green",14.77f,-1.916f,12.41f,1.6f,.25f,.28f);
  Label("FEHLENDE ZUTEILUNG",14.77f,-.87f,11.41f,180,.077f);
  for(int i=0;i<3;i++){
   float x=14.23f+i*.54f;
   H("Zug",x,-1.97f,12.56f,180);Hit("Posten"+i,x,-1.91f,12.59f,.47f,.25f,.14f);
   Label(new[]{"Küche","Lazarett","Wache"}[i],x,-1.83f,12.57f,180,.055f);
  }
  B("Concrete032",17,-1.5f,12.25f,.2f,3,2.2f,true);B("Concrete032",17,-1.5f,16.04f,.2f,3,2.18f,true);
  B("Iron",17,-.36f,14.15f,.2f,.72f,1.6f,true);
  game.shelfH=Group("Aktenregal");
  B("PaintedMetal006",16.86f,-1.5f,14.15f,.065f,3,1.89f,true);
  H("Regal",16.55f,-3,14.15f,180);
  H("Kiste_ash",16.55f,-2.7f,13.77f,180);H("Kiste_green",16.55f,-2.7f,14.47f,180);
  H("Kiste_green",16.55f,-2.21f,13.76f,180);
  for(int j=0;j<9;j++)H("decorative_book_set_01",16.45f,-1.889f,14.78f-.054f*j,90).localScale=P(1,1.2f+.064f*(j%3),1);
  H("Kiste_ash",16.55f,-1.23f,14.23f,180);
  Hit("Regal",16.54f,-1.91f,14.15f,.6f,2.18f,1.84f);
  Group("Fernsprechstelle");
  B("Concrete028",19.55f,-3.1f,11.5f,5.1f,.2f,11.2f,true);
  B("Chalk",19.55f,.1f,11.5f,5.1f,.2f,11.2f,true);
  B("Concrete032",22,-1.5f,11.5f,.2f,3,11.3f,true);
  B("Lime",19.54f,-1.5f,17.05f,5.1f,3,.2f,true);
  Lamp(19.6f,-.38f,14.2f,true);Poster("Words",21.88f,-1.43f,14.1f,90,1.18f);
  H("painted_wooden_table",19.55f,-3,16.31f,180);Hit("Tisch",19.55f,-2.53f,16.31f,2.4f,.94f,1.12f);
  Tube("Ink",P(19.55f,-1.73f,16.72f),P(19.55f,-2.03f,16.72f),.018f);
  Tube("Ink",P(19.55f,-2.03f,16.72f),P(19.55f,-2.03f,16.13f),.018f);
  H("Feldapparat",19.55f,-2.041f,16.04f);Hit("Ruf",19.55f,-1.82f,16.04f,.65f,.43f,.39f);
  B("PaintedMetal006",19.55f,-1.37f,16.84f,1.75f,.76f,.2f);
  Label("NACHTDIENST   /   RÜCKRUF",19.55f,-1.13f,16.72f,0,.067f);
  for(int i=0;i<3;i++){
   float x=19+i*.55f;
   H("Buchse",x,-1.47f,16.71f);Hit("Leitung"+i,x,-1.42f,16.64f,.45f,.38f,.18f);
   Label(new[]{"Tor","Station","Kessel"}[i],x,-1.63f,16.71f,0,.063f);
  }
  game.plugH=H("Stecker",19,-2,16.09f);game.plugH.gameObject.SetActive(false);
  Sheet("Bestand","Lagerbuch",17.98f,16.92f,0);Sheet("Abzug","Durchschrift",21.12f,16.92f,0);
  B("Plank",17.88f,-1.5f,11.25f,1.84f,3,.2f,true);B("Plank",21.15f,-1.5f,11.25f,1.7f,3,.2f,true);
  B("Iron",19.55f,-.36f,11.25f,1.5f,.72f,.2f,true);
  game.drawerH=Group("Magazin");
  B("Plank",19.55f,-1.5f,11.39f,1.86f,3,.067f,true);
  H("vintage_wooden_drawer_01",19.55f,-3,11.94f);Hit("Kommode",19.55f,-2.46f,11.94f,1.71f,1.08f,1);
  B("Iron",19.55f,-2.17f,12.46f,1.7f,.29f,.05f);
  for(int i=0;i<3;i++){
   float x=19+i*.55f;H("Zug",x,-2.25f,12.5f,180);Hit("Fach"+i,x,-2.17f,12.53f,.52f,.32f,.145f);
   Label(new[]{"Mull","Schienen","Decken"}[i],x,-2.09f,12.5f,180,.053f);
  }
  Group("Notlager");
  B("Concrete032",17,-1.5f,8.53f,.2f,3,5.33f,true);B("Slag",19.5f,-1.5f,5.9f,5.1f,3,.2f,true);
  Poster("Coal",17.12f,-1.43f,8.45f,-90,1.16f);Lamp(19.6f,-.35f,8.5f);
  for(int i=0;i<3;i++){
   float x=20.52f+i*.49f;
   H("pipe_200cm_metal",x,-3,6.42f);H("pipe_valve_large_metal",x,-1,6.42f,180);H("pipe_chamber_large_metal",x,-.5f,6.42f);
  }
  Hit("Heizung",21,-1.5f,6.42f,1.6f,3,.66f);
  for(int i=0;i<3;i++)H("wooden_military_crate",21.5f,-3+.465f*i,8.84f,90+i*2);
  Hit("Lager",21.5f,-2.31f,8.84f,.59f,1.4f,1.28f);
  H("Regal",17.5f,-3,7,0);
  for(int j=0;j<3;j++)H(j==1?"Kiste_green":"Kiste_ash",17.5f,-2.7f+j*.49f,6.83f+.24f*(j%2),0);
  Hit("Regal",17.5f,-1.91f,7,.6f,2.18f,1.84f);
  B("PaintedMetal006",19,-1.47f,6.14f,1,.94f,.26f);
  Label("AUFZUG",19,-1.17f,6.29f,180,.084f);
  game.tripH=H("Zug",19,-1.48f,6.32f,180);Hit("Freigabe",19,-1.5f,6.36f,.74f,.7f,.22f);
  Label("Freigabe",19,-1.78f,6.29f,180,.06f);
  Label("3 Decken an Station • über den Lastenaufzug",19,-2.18f,6.02f,180,.066f);
  EditorUtility.SetDirty(game);AssetDatabase.SaveAssets();
  string scene="Assets/Dispatch18.unity";
  if(!EditorSceneManager.SaveScene(EditorSceneManager.GetActiveScene(),scene))throw new System.Exception("save");
  EditorSceneManager.OpenScene(scene);
  var rows=new List<string>{"Room,Prefab,X,Y,Z"};
  foreach(var r in Object.FindObjectsByType<MeshRenderer>(FindObjectsInactive.Include)){
   var t=r.transform;string path=PrefabUtility.GetPrefabAssetPathOfNearestInstanceRoot(t.gameObject);
   if(path.StartsWith(ha)||path.StartsWith(ga)&&new[]{"Notlager","Aktenregal","Meldestelle","Fernsprechstelle"}.Contains(t.root.name))rows.Add(System.FormattableString.Invariant($"{t.root.name},{path},{t.position.x},{t.position.y},{t.position.z}"));
  }
  File.WriteAllLines("../../work/H/Instances.csv",rows);
  if(BuildPipeline.BuildPlayer(new[]{scene},"../Windows-R18-H/FEHLBESTAND.exe",BuildTarget.StandaloneWindows64,BuildOptions.None).summary.result!=BuildResult.Succeeded)throw new System.Exception("build");
 }
}
