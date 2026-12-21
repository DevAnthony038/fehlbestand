using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEditor.Build.Reporting;
using System.IO;
using System.Collections.Generic;
using V=UnityEngine.Vector3;

public static partial class Construct {
 const float origin=19.13f;
 static readonly V station=new V(origin,-3,25.79f);
 static Dictionary<string,Transform> pieces;
 static void LoadInstrument(){
  pieces=new();
  using var f=new BinaryReader(File.OpenRead("Models/Regler.bin"));
  int count=f.ReadInt32();
  V ReadVec()=>new V(f.ReadSingle(),f.ReadSingle(),f.ReadSingle());
  for(int j=0;j<count;j++){
   var id=f.ReadString();var pivot=ReadVec();
   int n=f.ReadInt32(),nIndex=f.ReadInt32();
   var vs=new V[n];var ns=new V[n];var cs=new Color32[n];var features=new Vector2[n];
   for(int i=0;i<n;i++){
    vs[i]=ReadVec();ns[i]=ReadVec();
    cs[i]=new Color32(f.ReadByte(),f.ReadByte(),f.ReadByte(),f.ReadByte());
    features[i]=new Vector2(f.ReadByte()/255f,f.ReadByte());
   }
   int[] indices=new int[nIndex];
   for(int i=0;i<nIndex;i++)indices[i]=f.ReadInt32();
   string path="Assets/R17/"+id+".asset";
   var m=AssetDatabase.LoadAssetAtPath<Mesh>(path);
   if(!m){m=new Mesh();AssetDatabase.CreateAsset(m,path);}
   m.Clear();m.name=id;m.indexFormat=UnityEngine.Rendering.IndexFormat.UInt32;
   m.vertices=vs;m.normals=ns;m.colors32=cs;m.uv=features;m.triangles=indices;
   m.RecalculateBounds();EditorUtility.SetDirty(m);
   var o=new GameObject(id,typeof(MeshFilter),typeof(MeshRenderer));
   o.GetComponent<MeshFilter>().sharedMesh=m;o.GetComponent<MeshRenderer>().sharedMaterial=mats["Regler"];
   var t=o.transform;t.SetParent(root);t.position=station+pivot;
   if(id=="Screen"||id=="Surround")t.position+=V.forward*.21f;
   pieces.Add(id,t);Debug.Log("R17 mesh "+id+" "+nIndex/3+" triangles "+o.GetComponent<Renderer>().bounds);
  }
 }
 static BoxCollider Solid(Transform t,V size,V offset=default){
  var c=t.gameObject.AddComponent<BoxCollider>();c.size=size;c.center=offset;return c;
 }
 static void Regler(){
  game=Object.FindAnyObjectByType<Survey>();
  var prior=GameObject.Find("R17 assembly");
  if(prior)Object.DestroyImmediate(prior);
  else{
   // Retire only the prototype north bay, its apron furniture and the original plate.
   Object.DestroyImmediate(game.liftScreen.gameObject);
   Object.DestroyImmediate(GameObject.Find("Commissioning board"));
   var saved=new List<GameObject>();
   foreach(var zone in game.gameObject.scene.GetRootGameObjects()){
    if(zone.name!="Air exchange"&&zone.name!="Day sheet"&&zone.name!="Lift commissioning")continue;
    foreach(Transform t in zone.transform){
     var p=t.position;
     if(zone.name=="Air exchange"&&p.z>24.7f&&p.y< -1.9f ||
        zone.name=="Day sheet"&&p.z>25.85f ||
        zone.name=="Lift commissioning"&&Mathf.Abs(p.z-26.24f)<.01f)saved.Add(t.gameObject);
    }
   }
   foreach(var o in saved)Object.DestroyImmediate(o);
  }
  if(!AssetDatabase.IsValidFolder("Assets/R17"))AssetDatabase.CreateFolder("Assets","R17");
  Mat("Regler","FFFFFF",15,"ColdSteel",.45f);
  mats["Regler"].SetTexture("_Detail",AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/Oxide.png"));
  foreach(var id in new[]{"Iron","Graphite","Wood","Brass","Plank","Floor","Green","Milk","Ochre","Paper","Bronze","Slag"})
   mats[id]=AssetDatabase.LoadAssetAtPath<Material>("Assets/"+id+".mat");
  Group("R17 assembly");LoadInstrument();
  Transform Piece(string id)=>pieces[id];
  var frame=Piece("Housing");frame.name="Vent";
  Solid(frame,P(1.54f,2.34f,.58f),P(0,1.17f,-.21f));
  game.liftScreen=Piece("Screen");Solid(game.liftScreen,P(1.68f,2.36f,.18f),P(0,0,-.055f));
  foreach(var id in new[]{"Supply","Spare"})Solid(Piece(id),P(.55f,.52f,.18f),P(0,0,-.043f));
  Solid(Piece("Blind"),P(1.203f,.35f,.159f),P(0,0,-.062f));
  for(int i=0;i<3;i++){
   var t=Piece("Blade"+i);t.name="Lift"+i;
   var pad=new GameObject(t.name).transform;pad.SetParent(root);
   pad.position=t.position+P(0,.044f,-.027f);
   Solid(pad,P(.353f,.28f,.134f)).isTrigger=true;
  }
  var lamp=Piece("DeskLamp");lamp.position=P(21.47f,-2.103f,23.1f);
  var spool=Piece("Spool");spool.position=P(17.67f,-3,25.59f);
  Solid(spool,P(.48f,.48f,.47f),V.up*.24f);
  var other=Object.Instantiate(spool,root);other.position=P(17.55f,-3,24.94f);other.Rotate(0,19,0);
  void Type(string text,float x,float y,float z,float sz,float fit,string color="E2D9BB"){
   Label(text,origin+x,y-3,25.79f+z,0,sz,color,fit);
  }
  Type("LUFTWACHE    /    R 17",0,2.079f,-.475f,.055f,.65f);
  for(int s=-1;s<=1;s+=2){
   float x=s*.33f;
   Type(s<0?"ZULUFT":"RESERVE",x,1.3f,-.462f,.048f,.31f);
   for(int i=0;i<6;i++){
    float a=(-120+48*i)*Mathf.Deg2Rad;
    Type(i.ToString(),x+.153f*Mathf.Sin(a),1.67f+.153f*Mathf.Cos(a),-.525f,.043f,.063f,"251F18");
   }
   Type(s<0?"PRÜFEN":"ZIEHEN",s*.478f,1.015f,-.691f,.032f,.163f);
   root.GetChild(root.childCount-1).SetParent(Piece("Blind"),true);
  }
  for(int i=0;i<3;i++)Type(new[]{"BREMSE","MOTOR","KUPPLUNG"}[i],.39f*(i-1),1.106f,-.45f,.037f,.272f,"241F19");
  // Receiver and lower landing. The grille parks in the air gap behind the cabinet.
  B("Graphite",18.02f,-1.5f,26.14f,.22f,3,.18f,true);
  B("Iron",20.85f,-.57f,26.52f,1.91f,.1f,.14f);
  B("Iron",20.85f,-2.988f,26.31f,1.65f,.022f,.37f);
  B("Graphite",20.85f,.995f,28.814f,2.01f,7.99f,.035f,true);
  B("Graphite",20.85f,3.54f,26.27f,2.04f,6.99f,.1f,true);
  B("Graphite",20.85f,7.06f,27.56f,2.32f,.12f,2.76f);
  B("Floor",20.85f,4.92f,28.95f,2,.16f,.31f,true);
  for(int j=0;j<3;j++){
   float x=18.07f+j*1.38f;
   for(int side=-1;side<=1;side+=2){
    float z=22.05f+side*.37f;
    Tube("Brass",P(x,-.32f,z),P(x,-.32f,z+.043f),.366f);
   }
  }
  // Surface landmarks and railings.
  for(int s=-1;s<=1;s+=2){
   float x=20.85f+1.23f*s;
   for(int i=0;i<5;i++)Tube("Iron",P(x,5,29+i*2),P(x,6,29+i*2),.052f);
   for(float h=5.5f;h<6.1f;h+=.5f)Tube("Iron",P(x,h,28.8f),P(x,h,37.14f),.054f);
  }
  EditorUtility.SetDirty(game);
  Physics.SyncTransforms();
  var spot=P(20.56f,-2.14f,24.59f);
  foreach(var hit in Physics.OverlapCapsule(spot-V.up*.52f,spot+V.up*.52f,.34f))Debug.Log("Old approach clearance "+GetPath(hit.transform));
  foreach(var hit in Physics.OverlapCapsule(P(20.67f,-2.65f,26.19f),P(20.67f,-1.54f,26.19f),.29f))Debug.Log("Closed approach contact "+GetPath(hit.transform));
 }
 public static void RoomBuild(){
  var scene=EditorSceneManager.OpenScene("Assets/Intake.unity");
  Regler();AssetDatabase.SaveAssets();EditorSceneManager.SaveScene(scene);
  var result=BuildPipeline.BuildPlayer(new[]{"Assets/Intake.unity"},"../Windows-R17-Candidate/FEHLBESTAND.exe",BuildTarget.StandaloneWindows64,BuildOptions.None);
  Debug.Log("R17 Windows "+result.summary.result);
  if(result.summary.result!=BuildResult.Succeeded)throw new System.Exception("Player build failed");
 }
}
