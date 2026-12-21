using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEditor.Build.Reporting;
using System.Collections.Generic;
using System.IO;
using V=UnityEngine.Vector3;

public static partial class Construct {
 static Dictionary<string,Material> mats=new();
 static Survey game;
 static Transform root;
 static V P(float x,float y,float z)=>new V(x,y,z);
 static void Mat(string id,string hex,int kind=0,string map=null,float rough=.78f){
  var path="Assets/"+id+".mat";
  Material m=AssetDatabase.LoadAssetAtPath<Material>(path);
  if(!m){m=new Material(Shader.Find("Archive/Surface")); AssetDatabase.CreateAsset(m,path);}
  if(m.shader.name!="Archive/Surface")m.shader=Shader.Find("Archive/Surface");
  ColorUtility.TryParseHtmlString("#"+hex,out Color c);
  m.color=c;m.SetFloat("_Rough",rough);m.SetFloat("_Kind",kind);
  m.mainTexture=AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/"+(map??(kind==1?"Cast":kind==2?"Oxide":"Grout"))+".png");
  EditorUtility.SetDirty(m);mats[id]=m;
 }
 static Transform Group(string id){
  root=new GameObject(id).transform;return root;
 }
 static Transform B(string mat,float x,float y,float z,float w,float h,float d,bool solid=false,string id="",bool round=false){
  if(mat=="CastWall"){
   if(root.name.Contains("Watch"))mat="Lime";
   else if(root.name.Contains("Service"))mat="Plank";
   else if(root.name.Contains("Distribution"))mat="Chalk";
   else if(root.name.Contains("register"))mat="Slag";
   else if(y>3||z>22)mat="Plank";
  }
  var o=GameObject.CreatePrimitive(round?PrimitiveType.Cylinder:PrimitiveType.Cube);
  o.name=id==""?mat:id;o.transform.SetParent(root);o.transform.position=P(x,y,z);o.transform.localScale=P(w,round?h/2:h,d);
  o.GetComponent<Renderer>().sharedMaterial=mats[mat];
  if(!solid) Object.DestroyImmediate(o.GetComponent<Collider>());
  return o.transform;
 }
 static void Label(string s,float x,float y,float z,float angle,float size,string color="E2D9BB",float fit=0){
  var t=new GameObject(s).AddComponent<TextMesh>();t.transform.SetParent(root);t.transform.position=P(x,y,z);
  t.transform.rotation=Quaternion.Euler(0,angle,0);t.anchor=TextAnchor.MiddleCenter;t.alignment=TextAlignment.Center;
  t.font=game.printFace;t.GetComponent<Renderer>().sharedMaterial=game.stencil;
  t.fontSize=72;t.characterSize=size/5;t.text=s;
  if(fit>0&&s.Length>0){
   var extent=t.GetComponent<Renderer>().bounds.size;
   float factor=Mathf.Min(1,fit/Mathf.Max(.01f,Mathf.Max(extent.x,extent.z)));
   t.characterSize*=factor;
  }
  ColorUtility.TryParseHtmlString("#"+color,out Color c);t.color=c;
 }
 static void Tube(string m,V a,V b,float r){
  V p=(a+b)/2;var t=B(m,p.x,p.y,p.z,r,V.Distance(a,b),r,false,"",true);t.up=b-a;
 }
 static void Lamp(float x,float y,float z,bool cool=false){
  B("Iron",x,y+.16f,z,.3f,.21f,.3f,false,"",true);
  B(cool?"Milk":"Amber",x,y,z,.17f,.22f,.17f,false,"",true);
  for(int i=-1;i<=1;i++)B("Iron",x,y+i*.085f,z,.2f,.011f,.2f,false,"",true);
  for(int i=0;i<6;i++)B("Iron",x+.095f*Mathf.Cos(i*1.0472f),y,z+.095f*Mathf.Sin(i*1.0472f),.009f,.24f,.009f);
 }
 static void Desk(float x,float z){
  int face=x>0?-1:1;
  B("Wood",x,.816f,z,.85f,.073f,1.94f,true);
  for(int j=0;j<4;j++)B("Wood",x+(j-1.5f)*.219f,.864f,z,.217f,.022f,2);
  foreach(int i in new[]{-1,1}){
   B("Bronze",x,.838f,z+i*.997f,.875f,.068f,.012f);
   B("Wood",x+.43f*i,.78f,z,.018f,.14f,1.96f);
   foreach(int t in new[]{-1,1}){
    B("Iron",x+.32f*i,.064f,z+t*.74f,.088f,.128f,.34f);
    B("Brass",x+.38f*i,.877f,z+t*.941f,.019f,.004f,.019f,false,"",true);
   }
  }
  for(int i=-1;i<=1;i+=2){
   B("Wood",x,.438f,z+.73f*i,.76f,.68f,.47f,true);
   for(int j=0;j<3;j++){
    B("Wood",x+face*.392f,.203f+j*.209f,z+.73f*i,.025f,.194f,.439f);
    B("Iron",x+face*.415f,.203f+j*.209f,z+.73f*i,.024f,.068f,.194f);
    B("Brass",x+face*.445f,.203f+j*.209f,z+.73f*i,.041f,.022f,.16f);
   }
  }
  if(x<12)for(int j=0;j<6;j++)B("Paper",x+.12f*Mathf.Sin(j),.88f+j*.003f,z-.24f+j*.06f,.32f,.003f,.24f).Rotate(0,17*j,0);
  B("Paper",x,.96f,z+.65f,.14f,.17f,.14f,false,"",true);
  for(int i=0;i<10;i++){
   float a=-1.87f+i*.374f,b=a+.374f;
   Tube("Paper",P(x,.96f+.061f*Mathf.Sin(a),z+.719f+.053f*Mathf.Cos(a)),P(x,.96f+.061f*Mathf.Sin(b),z+.719f+.053f*Mathf.Cos(b)),.014f);
  }
  B("Ink",x,1.046f,z+.65f,.122f,.004f,.122f,false,"",true);
 }
 static void Board(string id,float x,float z,float w,float h,string title,int side=-1){
  B("Iron",x,1.56f,z,.075f,h+.1f,w+.1f,true,id);
  bool drawing=id=="Plan"||id=="Section";
  B(drawing?"Wood":"Paper",x-side*.043f,1.56f,z,.017f,h,w);
  if(drawing){
   float sheetWidth=w-.055f,sheetHeight=sheetWidth*.64f;
   Face(id=="Plan"?"MountedPlan":"MountedSection",P(x-side*.057f,1.56f,z),side*90,sheetWidth,sheetHeight);
   foreach(int a in new[]{-1,1})foreach(int b in new[]{-1,1})
    Tube("Brass",P(x-side*.057f,1.56f+sheetHeight*.416f*a,z+sheetWidth*.441f*b),P(x-side*.069f,1.56f+sheetHeight*.416f*a,z+sheetWidth*.441f*b),.015f);
  }
  string trim=id=="Photo"||id=="Record"||id=="Section"?"Wood":"Graphite";
  foreach(int i in new[]{-1,1}){
   B(trim,x-side*.052f,1.56f+i*(h/2+.016f),z,.066f,.052f,w+.084f);
   B(trim,x-side*.052f,1.56f,z+i*(w/2+.016f),.066f,h-.02f,.052f);
   B("Bronze",x-side*.069f,1.56f+i*(h/2-.014f),z,.018f,.014f,w-.02f);
   B("Bronze",x-side*.069f,1.56f,z+i*(w/2-.014f),.018f,h-.042f,.014f);
   foreach(int j in new[]{-1,1}){
    V pt=P(x-side*.085f,1.56f+i*(h/2+.015f),z+j*(w/2-.017f));
    Tube("Brass",pt,pt-V.right*side*.008f,.021f);
   }
  }
  if(!drawing)Label(title,x-side*.056f,1.56f,z,side*90,id=="Plant"?.041f:id=="Plan"?.052f:.061f,"382F23",w-.083f);
 }
 static void Room(int s,int z){
  B("Floor",4.55f*s,-.11f,z,5.1f,.22f,5.8f,true);
  B("CastWall",4.55f*s,3.11f,z,5.1f,.22f,5.8f,true);
  foreach(int i in new[]{-1,1})B("CastWall",4.55f*s,1.5f,z+i*2.8f,5.1f,3,.2f,true);
  if(z!=19) B("CastWall",7.1f*s,1.5f,z,.2f,3,5.6f,true);
  Lamp(4.5f*s,2.73f,z,z==19);
 }
 static void Portal(int s,int z,int n){
  foreach(int i in new[]{-1,1})B("Iron",1.98f*s,1.15f,z+i*.79f,.31f,2.3f,.095f,true);
  B("Iron",1.98f*s,2.32f,z,.31f,.15f,1.67f,true);
  B("Bronze",1.87f*s,2.57f,z,.09f,.31f,.64f);
  Face("Bay"+n,P(1.821f*s,2.57f,z),s*90,.628f,.298f);
  foreach(int a in new[]{-1,1}){
   B("Graphite",1.809f*s,1.15f,z+a*.824f,.029f,2.3f,.127f);
   B("Zinc",1.788f*s,1.15f,z+a*.772f,.014f,2.3f,.016f);
   for(int j=0;j<5;j++)Tube("Iron",P(1.795f*s,.15f+j*.488f,z+a*.835f),P(1.772f*s,.15f+j*.488f,z+a*.835f),.041f);
   foreach(int k in new[]{-1,1})Tube("Brass",P(1.826f*s,2.57f+.111f*k,z+a*.274f),P(1.806f*s,2.57f+.111f*k,z+a*.274f),.023f);
  }
  B("Graphite",1.803f*s,2.32f,z,.045f,.149f,1.773f);
  if(n==1||n==6)return;
  var old=root;
  if(n==4){
   Track(2.4f,12,1,2.38f);
   game.door=Group("04 / inside runner");
   B("HatchSteel",2.4f,1.15f,z,.11f,2.24f,1.68f,true,"Hatch");
   Details(2.4f,12,2.24f,"Hatch");
   root=old;
   return;
  }
  string m=n==2?"Ochre":n==3?"Graphite":"Rust";
  B(m,2*s,1.12f,z,.13f,2.22f,1.46f,true,"Seal");
  for(int i=-1;i<=1;i+=2){
   B("Iron",1.922f*s,1.12f,z+i*.62f,.026f,2.13f,.043f);
   for(int j=0;j<3;j++){
    B("Iron",1.92f*s,.22f+j*.88f,z,.03f,.061f,1.19f);
    Tube("Brass",P(1.91f*s,.22f+j*.88f,z+i*.62f),P(1.882f*s,.22f+j*.88f,z+i*.62f),.055f);
   }
  }
  B("Paper",1.925f*s,1.52f,z,.02f,.26f,.64f);
  Label("VERSIEGELT",1.911f*s,1.52f,z,s*90,.058f,"502117",.56f);
  B("Iron",1.86f*s,.85f,z-.46f,.14f,.22f,.054f,true,"Seal");
 }
 static void Track(float x,float z,int sign,float h){
  float length=sign>0?3.62f:3.73f;
  B("Iron",x,h+.07f,z+sign*.82f,.16f,.12f,length,true,"Runner");
  B("Brass",x-.084f,h+.065f,z+sign*.82f,.012f,.02f,length);
  for(int i=0;i<3;i++){
   float q=z+sign*(i*1.52f-.7f);
   B("Iron",x-sign*.17f,h+.075f,q,.32f,.11f,.07f);
  }
  foreach(int i in new[]{-1,1}){
   float q=z+sign*.82f+i*(length/2-.022f);
   B("Ink",x,h-.092f,q,.15f,.20f,.044f,true,"End stop");
  }
  B("Iron",x,.005f,z+sign*.82f,.148f,.01f,length);
  B("Ink",x,.011f,z+sign*.82f,.047f,.003f,length);
 }
 static void Details(float x,float z,float h,string id){
  float half=id=="Hatch"?.055f:.066f;
  for(int i=-1;i<=1;i+=2){
   float q=z+.60f*i;
   B("Iron",x,h+.071f,q,.073f,.09f,.116f);
   Tube("Iron",P(x-.088f,h+.079f,q),P(x+.088f,h+.079f,q),.115f);
   for(int a=-1;a<=1;a+=2){
    float f=x+a*(half+.014f);
    B("Iron",f,h/2+.03f,z+i*.755f,.027f,h-.09f,.043f);
    B("Iron",f,h/2+.03f+i*(h/2-.105f),z,.026f,.069f,1.46f);
    for(int j=0;j<5;j++)Tube("Brass",P(f,h*j*.221f+.15f,z+i*.755f),P(f+a*.024f,h*j*.221f+.15f,z+i*.755f),.032f);
   }
  }
  foreach(int a in new[]{-1,1}){
   if(id=="Cover"&&a==-1)continue;
   float f=x+a*(half+.1f),q=z+(id=="Hatch"?-.49f:.49f);
   foreach(int i in new[]{-1,1})Tube("Iron",P(x+a*half,1.17f+i*.155f,q),P(f,1.17f+i*.155f,q),.048f);
   var handle=B("Brass",f,1.17f,q,.047f,.357f,.047f,true,id,true);
   handle.gameObject.AddComponent<Grip>();
   if(id=="Hatch"){
    B("Ochre",x+a*.062f,1.68f,z,.013f,.237f,.61f);
    Label("W  /  04",x+a*.073f,1.68f,z,-90*a,.115f,"24190E",.54f);
   }
  }
 }
 static void Locker(){
  game.locker=Group("Rail cabinet");
  B("Green",1.54f,1.14f,12,.57f,2.22f,1.74f,true,"Locker");
  for(int i=-1;i<=1;i++){
   float z=12+i*.57f;
   B("Ink",1.248f,1.14f,z,.02f,2.14f,.559f);
   B("Skin"+(i+1),1.227f,1.14f,z,.034f,2.11f,.532f,false,"Face"+i);
   for(int k=0;k<6;k++)B("Ink",1.204f,1.86f+k*.04f,z,.017f,.018f,.32f);
   B("Brass",1.19f,1.15f,z-.17f,.06f,.17f,.048f,true,"Locker").gameObject.AddComponent<Grip>();
   B("Paper",1.206f,1.63f,z,.012f,.106f,.22f);
   Label("S / "+(8+i),1.195f,1.63f,z,90,.051f,"35302A");
  }
  foreach(int a in new[]{-1,1})foreach(float x in new[]{1.32f,1.73f})
   Tube("Iron",P(x-.035f,.055f,12+a*.74f),P(x+.035f,.055f,12+a*.74f),.088f);
  foreach(Transform child in game.locker)child.position+=V.left*.12f;
  Group("Floor rails");
  foreach(float x in new[]{1.2f,1.61f}){
   B("Iron",x,.009f,13,.065f,.018f,4.1f);
   for(int i=0;i<12;i++)B("Brass",x,.022f,11.02f+i*.35f,.036f,.012f,.036f,false,"",true);
  }
 }
 // Separate the two facing materials and the reveals in the shared wall mesh.
 static Mesh partition;
 static void Partitions(int side,float start,float end){
  foreach(float edge in new[]{8.5f,15.5f,23f}){
   float last=Mathf.Min(end,edge);
   if(last<=start)continue;
   Partition(side,(start+last)/2,last-start,1.5f,3);
   start=last;
  }
 }
 static void Partition(int side,float z,float width,float y,float h){
  var wall=B("CastWall",side*2,y,z,.2f,h,width,true,"Partition");
  var filter=wall.GetComponent<MeshFilter>();
  if(!partition){
   var cube=filter.sharedMesh;
   partition=AssetDatabase.LoadAssetAtPath<Mesh>("Assets/Facing.asset");
   if(!partition){partition=new Mesh();AssetDatabase.CreateAsset(partition,"Assets/Facing.asset");}
   partition.Clear();partition.vertices=cube.vertices;partition.normals=cube.normals;partition.uv=cube.uv;
   var indices=cube.triangles;var normals=cube.normals;
   var faces=new[]{new List<int>(),new List<int>(),new List<int>()};
   for(int i=0;i<indices.Length;i+=3){
    float dir=normals[indices[i]].x;
    var list=faces[dir<-.9f?0:dir>.9f?1:2];
    for(int j=0;j<3;j++)list.Add(indices[i+j]);
   }
   partition.subMeshCount=3;
   for(int j=0;j<3;j++)partition.SetTriangles(faces[j],j);
   partition.RecalculateBounds();EditorUtility.SetDirty(partition);
  }
  filter.sharedMesh=partition;
  var inside=mats[side<0?"Lime":z<15.5f?"Plank":"Chalk"];
  var outside=mats["CastWall"];
  wall.GetComponent<Renderer>().sharedMaterials=new[]{side>0?outside:inside,side>0?inside:outside,mats["Graphite"]};
 }
 static void Hall(){
  Group("Intake / corridor");
  B("Floor",0,-.12f,11.5f,4,.24f,23,true);
  B("CastWall",0,3.1f,11.5f,4,.2f,23,true);
  B("Iron",0,1.5f,0,4,3,.18f,true,"Exit");
  B("CastWall",0,1.5f,23,4,3,.2f,true);

  foreach(int s in new[]{-1,1}){
   float start=0;
   for(int i=0;i<3;i++){
    int z=5+i*7;
    Partitions(s,start,z-.8f);
    Partition(s,z,1.6f,2.66f,.68f);
    start=z+.8f;
    Portal(s,z,2*i+(s<0?1:2));
   }
   Partitions(s,start,23);
   Tube("Iron",P(s*1.47f,2.77f,0),P(s*1.47f,2.77f,23),.19f);
   for(int j=1;j<23;j+=2)Tube("Brass",P(s*1.47f,2.77f,j),P(s*1.47f,2.77f,j+.07f),.24f);
  }
  for(int j=0;j<4;j++)Lamp(0,2.73f,2+j*6,j%2==1);
  Desk(-1.39f,2.7f);Board("Plan",-1.85f,2.77f,1.49f,1.02f,"BESTANDSPLAN    /    REV. C    1991\n\n05    |    06\n03    |    04\n01    |    02\n\nB A U   17");
  B("Ink",1.71f,1.5f,10.64f,.18f,3,.18f,true,"Riser").GetComponent<Renderer>().enabled=false;
  Tube("Red",P(1.71f,0,10.64f),P(1.71f,3,10.64f),.126f);
  for(int i=0;i<4;i++)B("Iron",1.71f,.4f+i*.7f,10.64f,.18f,.095f,.18f,false,"",true);
  B("Ink",0,.004f,10.64f,3.8f,.008f,.045f);
  Locker();
  Group("01 / Watch");Room(-1,5);
  Board("Photo",-6.94f,5,1.47f,.94f,"");game.wallPrint=B("Print",-6.877f,1.56f,5,.014f,.85f,1.37f).GetComponent<Renderer>();
  Desk(-6.48f,5);
  Group("04 / Service");Room(1,12);
  Board("Section",6.94f,12.85f,1.36f,.91f,"SCHNITT   B    /    1968\n\n06     ______\n                |__\n                       |__    U1",1);
  Board("Note",6.94f,11.28f,.64f,.81f,"ABGANG\n\n14. 11. 91\n\nKELLER\n________",1);
  Desk(6.43f,12);
 }
 static void Below(){
  Group("06 / Distribution");Room(1,19);
  foreach(int i in new[]{-1,1}){
   B("CastWall",7.21f,1.5f,19+i*1.82f,.2f,3,1.98f,true);
   B("Enamel",6.48f,1.25f,19+i*1.68f,.132f,2.44f,1.649f,true,"Fixed");
   Panel(i);
  }
  foreach(int a in new[]{-1,1})B("Iron",6.48f,1.24f,19+a*.84f,.165f,2.48f,.027f,true,"Jamb");
  B("CastWall",7.1f,2.76f,19,.2f,.48f,1.7f,true);
  B("Iron",6.73f,2.535f,19,.74f,.12f,5.04f,true);
  B("Graphite",6.36f,2.494f,19,.063f,.105f,5.04f);
  B("Graphite",6.36f,.023f,19,.063f,.046f,5.04f);
  foreach(int e in new[]{-1,1})B("Iron",6.82f,1.24f,19+e*2.52f,.59f,2.48f,.035f,true);
  B("Iron",6.85f,1.22f,19.86f,.52f,2.44f,.055f,true);
  B("Brass",7.088f,1.34f,18.19f,.04f,.31f,.108f,true,"Cover");
  B("Brass",6.347f,1.34f,18.16f,.059f,.31f,.066f,true,"Cover");
  game.panel=Group("E2 / pocket");
  B("Enamel",6.48f,1.25f,19,.132f,2.44f,1.635f,true,"Cover");Panel(0);
  Tube("Iron",P(6.52f,1.04f,19.53f),P(6.61f,1.04f,19.53f),.03f);
  Tube("Iron",P(6.52f,1.32f,19.53f),P(6.61f,1.32f,19.53f),.03f);
  B("Brass",6.61f,1.18f,19.53f,.039f,.32f,.039f,true,"Cover").gameObject.AddComponent<Grip>();
  game.catchBar=B("Brass",6.292f,1.2f,18.48f,.089f,.33f,.07f,true,"Catch");game.catchBar.gameObject.AddComponent<Grip>();
  B("Iron",6.373f,1.2f,18.48f,.074f,.45f,.29f,true,"Catch");
  Group("Return duct");
  Tube("Red",P(5.96f,3,19),P(5.96f,2.86f,19),.19f);
  Tube("Red",P(5.96f,2.86f,19),P(7.5f,2.86f,19),.19f);
  B("Graphite",6.34f,2.66f,19,.11f,.144f,.52f);
  Label("V  /  2",6.28f,2.66f,19,90,.077f);
  Group("U1 / register");
  for(int i=0;i<16;i++) {
   float x=7.6f+i*.32f,y=-i*.1875f;
   B("Floor",x,y-.14f,19,.321f,.28f,1.92f);
   B("Iron",x-.13f,y+.005f,19,.055f,.012f,1.92f);
  }
  var ramp=B("Ink",10,-1.69f,19,6.12f,.25f,1.9f,true);
  ramp.rotation=Quaternion.Euler(0,0,-30.37f);ramp.GetComponent<Renderer>().enabled=false;
  B("Floor",7.23f,-.11f,19,.46f,.22f,1.94f,true);
  B("Floor",14.77f,-3.11f,19,4.62f,.22f,3.8f,true);
  foreach(int s in new[]{-1,1}){
   B("CastWall",9.86f,0,19+s*1.03f,5.48f,6.4f,.2f,true);
   Tube("Red",P(7.35f,.86f,19+s*.82f),P(12.49f,-2.14f,19+s*.82f),.061f);
   if(s<0)B("CastWall",14.8f,-1.5f,19+s*1.92f,4.6f,3,.2f,true);
   else foreach(int edge in new[]{-1,1})B("Slag",14.8f+edge*1.53f,-1.5f,20.92f,1.54f,3,.2f,true);
   B("CastWall",12.53f,-1.5f,19+s*1.45f,.18f,3,1,true);
  }
  B("CastWall",9.88f,1.65f,19,6.15f,.2f,1.9f,true).rotation=Quaternion.Euler(0,0,-30.37f);
  B("CastWall",14.8f,.1f,19,4.6f,.2f,4,true);
  B("CastWall",17,-1.5f,19,.22f,3,4,true);
  Lamp(14.8f,-.27f,19);
  Group("Roll call desk");Desk(16.32f,19);root.position=V.down*3;Group("Balance");
  Volume(16.13f,-2.06f,19,"Ledger","Rust");
  B("Paper",16.13f,-1.993f,19,.24f,.018f,.37f);
  B("Bronze",16.845f,-1.34f,19,.085f,.357f,2.055f);
  Face("Register",P(16.799f,-1.34f,19),90,2.02f,.328f);
  foreach(int i in new[]{-1,1})foreach(int j in new[]{-1,1})Tube("Brass",P(16.774f,-1.34f+i*.119f,19+j*.958f),P(16.812f,-1.34f+i*.119f,19+j*.958f),.025f);
 }
 static void Panel(int i){
  float z=19+i*1.68f;float dx=-.406f;
  foreach(int a in new[]{-1,1})B("Iron",6.41f,1.25f,z+a*.78f,.026f,2.42f,.054f);
  if(i!=0)B("Graphite",6.366f,1.2f,z-.52f,.085f,.36f,.128f);
  B("Ink",6.8f+dx,1.74f,z,.04f,.26f,.58f);
  Label("E - "+(i+2),6.765f+dx,1.74f,z,90,.142f);
  for(int j=0;j<6;j++)B("Iron",6.79f+dx,.29f+j*.059f,z,.064f,.027f,.81f);
  foreach(int s in new[]{-1,1})for(int j=0;j<3;j++)B("Brass",6.8f+dx,.1f+j*1.12f,z+s*.73f,.052f,.05f,.05f);
 }
 static void SideRack(float x,float z,int count){
  var old=root;var rack=Group("Archive rack");
  Shelf(.001f,0,count);rack.rotation=Quaternion.Euler(0,90,0);rack.position=P(x,0,z);root=old;
 }
 static void Shelf(float x,float z,int count){
  for(int s=-1;s<=1;s+=2)for(int j=-1;j<=1;j+=2)
   B("Iron",x+.27f*s,1.08f,z+.89f*j,.045f,2.16f,.045f);
  for(int j=0;j<5;j++)B("Iron",x,.11f+.49f*j,z,.6f,.054f,1.84f);
  B("Ink",x,1,z,.5f,2,1.75f,true).GetComponent<Renderer>().enabled=false;
  for(int j=0;j<count;j++){
   float h=.33f+.49f*(j/4),u=z-.666f+.44f*(j%4);
   B(j%3==1?"Wood":"Green",x,h,u,.52f,.37f,.4f);
   B("Paper",x-Mathf.Sign(x)*.263f,h+.035f,u,.01f,.09f,.23f);
   B("Iron",x-Mathf.Sign(x)*.273f,h-.057f,u,.026f,.036f,.15f);
  }
 }
 static void Chair(float x,float z){
  B("Canvas",x,.48f,z,.52f,.1f,.53f,true);
  B("Wood",x+.245f,.87f,z,.073f,.32f,.5f,true);
  foreach(int i in new[]{-1,1})foreach(int j in new[]{-1,1})
   Tube("Iron",P(x+i*.223f,0,z+j*.226f),P(x+i*.218f,i==1?.91f:.47f,z+j*.218f),.034f);
 }
 static void Dress(){
  Group("Watch furniture");
  SideRack(-4.45f,2.72f,13);Chair(-5.43f,6.12f);
  B("Green",-4.1f,.34f,7.14f,3.23f,.09f,.88f,true);
  B("Paper",-4.1f,.47f,7.14f,3.12f,.18f,.81f,true);
  B("Canvas",-4.64f,.57f,7.14f,1.98f,.055f,.82f);
  for(int i=0;i<2;i++)B("Iron",-5.56f+2.94f*i,.18f,7.14f,.085f,.36f,.81f,true);
  Board("Record",-6.94f,6.94f,.66f,.87f,"WACHE   01\n\n18 : 00\n00 : 00\n06 : 00");
  Group("Tools and return pipes");
  SideRack(4.62f,9.72f,9);
  for(int i=0;i<3;i++){
   float x=3.12f+i*.54f;
   B("Ink",x,1.49f,14.31f,.46f,2.98f,.48f,true,"Valve").GetComponent<Renderer>().enabled=false;
   Tube(i==1?"Red":"Iron",P(x,0,14.4f),P(x,3,14.4f),.23f);
   for(int j=0;j<3;j++)B("Brass",x,.25f+j*1.12f,14.4f,.31f,.078f,.31f,false,"",true);
   Tube("Brass",P(x,1.31f,14.4f),P(x,1.31f,14.11f),.11f);
   for(int j=0;j<12;j++){
    float a=j*Mathf.PI/6,b=a+Mathf.PI/6;
    V v=P(x+.211f*Mathf.Cos(a),1.31f+.211f*Mathf.Sin(a),14.11f);
    Tube("Red",v,P(x+.211f*Mathf.Cos(b),1.31f+.211f*Mathf.Sin(b),14.11f),.034f);
    if(j%3==0)Tube("Iron",v,P(x,1.31f,14.11f),.027f);
   }
  }
  Group("Relay cabinets");
  for(int i=0;i<4;i++){
   float x=2.86f+i*.85f;
   B("Iron",x,1.14f,16.79f,.84f,2.28f,.84f,true);
   B("Green",x,1.14f,17.22f,.785f,2.11f,.058f);
   for(int j=0;j<3;j++){
    B("Ink",x+.221f*(j-1),1.71f,17.27f,.194f,.184f,.058f);
    B("Paper",x+.221f*(j-1),1.71f,17.31f,.151f,.119f,.024f);
    B("Ink",x+.221f*(j-1),1.695f,17.33f,.008f,.081f,.012f).Rotate(0,0,i*15-30);
   }
   B("Ink",x,1.12f,17.28f,.356f,.45f,.088f);B("Red",x,1.01f,17.38f,.26f,.073f,.17f);
   Tube("Iron",P(x,2,16.8f),P(x,3,16.8f),.14f);
  }
  Board("Plant",6.32f,21.22f,.43f,.78f,"PRÃœFUNG\n\n04     /     06\n\n1968",1);
  B("Ink",5.21f,.012f,19,1.92f,.022f,4.14f);
  for(int j=0;j<30;j++)B("Iron",4.31f+.06f*j,.023f,19,.014f,.004f,4.08f);
  Group("Fire main");
  foreach(int s in new[]{-1,1}){
   Tube("Iron",P(s*1.2f,2.86f,0),P(s*1.2f,2.86f,23),.061f);
   for(int j=0;j<6;j++){
    B("Iron",s*1.51f,2.63f,1.5f+j*3.94f,.78f,.036f,.078f);
    B("Iron",s*1.15f,2.8f,1.5f+j*3.94f,.036f,.4f,.059f);
   }
  }
  B("Green",0,1.27f,.123f,2.21f,2.54f,.111f,true,"Exit");
  for(int j=0;j<3;j++)B("Iron",0,.43f+j*.79f,.208f,2.13f,.106f,.093f);

  B("Ink",0,.009f,1.06f,1.72f,.016f,1.63f);
  for(int i=0;i<22;i++)B("Iron",0,.019f,.3f+.069f*i,1.69f,.006f,.019f);
  Group("Ledger bindings");


  Label("BAU 17",16.13f,-1.98f,19,90,.054f,"372D21");root.GetChild(root.childCount-1).Rotate(90,0,0,Space.Self);
  foreach(int i in new[]{-1,1})B("Bronze",16.13f+i*.085f,-1.983f,19,.004f,.004f,.31f);
  for(int i=0;i<4;i++)foreach(int s in new[]{-1,1})
   Tube("Iron",P(7.35f+i*1.55f,.86f-i*.904f,19+s*.82f),P(7.35f+i*1.55f,.86f-i*.904f,19+s*.95f),.047f);
 }
 public static void Make(){
  var scene=EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Single);
  Mat("Lime","C4BCA5",5,"Lime");Mat("Plank","B4AC9A",6,"Boards");Mat("Slag","979D99",7,"Landing");
  Mat("Chalk","DFDBCD",8,"Lime");Mat("Bronze","584D3A",2,"Oxide",.46f);
  Mat("Zinc","87928A",2,"ColdSteel",.39f);
  Mat("WatchPlate","FFFFFF",9,"WatchPlate");Mat("StoresPlate","FFFFFF",9,"StoresPlate");Mat("ExitPlate","FFFFFF",9,"ExitPlate");
  for(int j=0;j<3;j++){
   var name="Seep"+j;Mat(name,"FFFFFF",0,name);
   var m=mats[name];m.shader=Shader.Find("Archive/Seep");m.mainTexture=AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/"+name+".png");
  }
  Mat("HatchSteel","798782",2,"Oxide",.34f);Mat("Graphite","535D64",2,"ColdSteel",.48f);Mat("Rust","864F3F",2);Mat("Ochre","B1915C",2,"ColdSteel",.62f);Mat("Enamel","758D8F",2,"Oxide",.42f);
  Mat("Floor","898781");mats["Floor"].SetTexture("_Detail",AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/Tread.png"));Mat("CastWall","BCBCB1",1,"Shutter");Mat("Casting","A39E92",11,"Verdigris",.52f);Mat("Green","56695E",2);Mat("Iron","484542",2);
  Mat("Brass","C4965C",2,"ColdSteel",.29f);Mat("Red","A43F2B",2);Mat("Ink","1D2222");Mat("Wood","AC7951",10,"Oak",.56f);Mat("Paper","E8D8AF",11,"Fibre");
  Mat("Canvas","626357",11,"Fibre");Mat("Amber","FFCA79",3);Mat("Milk","DDE5CF",3);Mat("Print","FFFFFF",4);
  for(int j=0;j<2;j++){
   var name="Mineral"+j;Mat(name,"FFFFFF",0,name);
   var m=mats[name];m.shader=Shader.Find("Archive/Seep");m.mainTexture=AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/"+name+".png");
  }
  var imp=(TextureImporter)AssetImporter.GetAtPath("Assets/Landing.png");
  imp.maxTextureSize=2048;imp.textureCompression=TextureImporterCompression.Uncompressed;
  imp.mipmapEnabled=true;imp.filterMode=FilterMode.Trilinear;imp.anisoLevel=8;imp.mipMapBias=-.2f;imp.SaveAndReimport();
  mats["Casting"].SetTexture("_Detail",AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/Grout.png"));
  mats["Slag"].SetTexture("_Detail",AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/Grout.png"));
  for(int j=0;j<3;j++)Mat("Skin"+j,"68796D",14,"Wear"+j,.5f);
  for(int j=1;j<=6;j++)Mat("Bay"+j,"FFFFFF",9,"Bay"+j);
  Mat("Register","FFFFFF",9,"Register");
  Mat("MountedPlan","FFFFFF",12,"Revision");
  Mat("MountedSection","FFFFFF",12,"Elevation");
  Mat("Water","749697",13,"ColdSteel",.08f);
  var body=new GameObject("Surveyor");game=body.AddComponent<Survey>();
  Texture2D Sheet(string name){
   var path="Assets/"+name+".png";
   var importer=(TextureImporter)AssetImporter.GetAtPath(path);
   importer.alphaIsTransparency=true;importer.textureCompression=TextureImporterCompression.Uncompressed;
   importer.maxTextureSize=2048;importer.mipmapEnabled=true;importer.SaveAndReimport();
   return AssetDatabase.LoadAssetAtPath<Texture2D>(path);
  }
  game.revision=Sheet("Revision");game.elevation=Sheet("Elevation");game.folio=Sheet("Folio");
  var cc=body.AddComponent<CharacterController>();cc.height=1.77f;cc.radius=.29f;cc.center=V.up*.895f;cc.skinWidth=.025f;cc.stepOffset=.29f;
  body.transform.position=P(.51f,.045f,.84f);
  var cam=new GameObject("Observer").AddComponent<Camera>();cam.tag="MainCamera";cam.transform.SetParent(body.transform);cam.transform.localPosition=V.up*1.59f;
  cam.nearClipPlane=.035f;cam.farClipPlane=48;cam.fieldOfView=68;cam.gameObject.AddComponent<AudioListener>();
  game.cam=cam;cam.gameObject.AddComponent<Emulsion>().shader=Shader.Find("Archive/Film");
  game.stencil=AssetDatabase.LoadAssetAtPath<Material>("Assets/Type.mat");
  if(!game.stencil){game.stencil=new Material(Shader.Find("Archive/Stencil"));AssetDatabase.CreateAsset(game.stencil,"Assets/Type.mat");}
  game.printFace=AssetDatabase.LoadAssetAtPath<Font>("Assets/Crimson.ttf");
  game.stencil.mainTexture=game.printFace.material.mainTexture;
  Hall();Below();Dress();Atmosphere();Leak();Annex();EscapeWorks();UpperGround();
  EditorSceneManager.SaveScene(scene,"Assets/Intake.unity");
  EditorBuildSettings.scenes=new[]{new EditorBuildSettingsScene("Assets/Intake.unity",true)};
  PlayerSettings.productName="FEHLBESTAND";PlayerSettings.companyName="Bau17";
  PlayerSettings.fullScreenMode=FullScreenMode.Windowed;PlayerSettings.defaultScreenWidth=1280;PlayerSettings.defaultScreenHeight=720;
  PlayerSettings.resizableWindow=true;PlayerSettings.runInBackground=true;
  AssetDatabase.SaveAssets();
 }
 [InitializeOnLoadMethod]
 static void StartScene(){
  if(Application.isBatchMode)return;
  EditorApplication.delayCall+=()=>{
   var first=EditorSceneManager.GetActiveScene();
   if(first.isDirty||first.path!=""||EditorSceneManager.sceneCount!=1||EditorApplication.isPlayingOrWillChangePlaymode)return;
   if(File.Exists("Assets/Intake.unity"))EditorSceneManager.OpenScene("Assets/Intake.unity");
  };
 }
 public static void Build(){
  Make();
  var r=BuildPipeline.BuildPlayer(new[]{"Assets/Intake.unity"},"../../work/FinalCandidate/FEHLBESTAND.exe",BuildTarget.StandaloneWindows64,BuildOptions.None);
  if(r.summary.result!=BuildResult.Succeeded||r.summary.totalErrors>0)throw new System.Exception(r.summary.result.ToString());
 }
}
