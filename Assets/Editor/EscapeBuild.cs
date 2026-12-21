using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEditor.SceneManagement;
using UnityEngine;
using V=UnityEngine.Vector3;

public static partial class Construct {
 public static void DumpEscape(){
  var scene=EditorSceneManager.OpenScene("Assets/Intake.unity");
  var p=P(20.56f,-2.99f,24.59f);
  foreach(var c in Object.FindObjectsByType<BoxCollider>()){
   var b=c.bounds;
   if(b.Intersects(new Bounds(p,new V(2.2f,2.2f,2.2f))))
    Debug.Log($"ESCAPE COLLIDER {c.name} parent={c.transform.parent?.name} center={b.center} size={b.size} path={GetPath(c.transform)}");
  }
  foreach(var id in new[]{"Lift0","Lift1","Lift2"}){
   var face=GameObject.Find(id);
   Debug.Log($"ESCAPE LIFT {id} found={(face!=null)} colliders={(face?face.GetComponentsInChildren<Collider>().Length:0)} enabled={(face&&face.GetComponent<Collider>()?face.GetComponent<Collider>().enabled:false)} trigger={(face&&face.GetComponent<Collider>()?face.GetComponent<Collider>().isTrigger:false)}");
  }
 }
 static string GetPath(Transform t){var s=t.name;while(t.parent!=null){t=t.parent;s=t.name+"/"+s;}return s;}
 public static void EscapeBuild(){
  var scene=EditorSceneManager.OpenScene("Assets/Intake.unity");
  foreach(var id in new[]{"Lift0","Lift1","Lift2"}){
   var face=GameObject.Find(id);
   if(face)foreach(var collider in face.GetComponentsInChildren<Collider>())collider.enabled=false;
  }
  if(!GameObject.Find("Lift commissioning")){
   game=Object.FindAnyObjectByType<Survey>();
   foreach(var id in new[]{"Iron","Graphite","Wood","Bronze","Paper","Brass","Plank","Floor","Green","Milk","Ochre","Ink","Slag","Casting"})
    mats[id]=AssetDatabase.LoadAssetAtPath<Material>("Assets/"+id+".mat");
   EscapeWorks();
   EditorSceneManager.SaveScene(scene);
  }
  if(!GameObject.Find("Weather station boundary")){
   foreach(var id in new[]{"Iron","Wood","Plank","Floor","Green","Ochre","Slag","Graphite","Bronze","Paper"})
    mats[id]=AssetDatabase.LoadAssetAtPath<Material>("Assets/"+id+".mat");
   game=Object.FindAnyObjectByType<Survey>();
   UpperGround();
   EditorSceneManager.SaveScene(scene);
  }
  // Persisted scenes may already contain the original lift face objects. They
  // are visual controls, so remove their physical colliders. Survey supplies a
  // narrow look-target fallback for these three controls.
  foreach(var c in Object.FindObjectsByType<Collider>()){
   var path=GetPath(c.transform);
   if(c.name=="Lift0"||c.name=="Lift1"||c.name=="Lift2"||path.Contains("Commissioning board/Lift")){
    c.enabled=false;
   }
  }
  EditorSceneManager.SaveScene(scene);
  Relief(true); AssetDatabase.SaveAssets();
  var r=BuildPipeline.BuildPlayer(new[]{"Assets/Intake.unity"},"../Windows-Escape-Test/FEHLBESTAND.exe",BuildTarget.StandaloneWindows64,BuildOptions.None);
  if(r.summary.result!=BuildResult.Succeeded)throw new System.Exception(r.summary.result.ToString());
 }
 static void UpperGround(){
  Group("Weather station boundary");
  B("Slag",20.85f,4.78f,46,90,.25f,34,true);
  B("Bronze",20.85f,6.38f,38.95f,2.3f,.48f,.06f);
  Label("MESSSTELLE 17",20.85f,6.38f,38.90f,0,.14f);
  for(int i=0;i<5;i++){
   float x=5+i*8;
   B("Wood",x,8.6f,48,.19f,7.4f,.19f);
   B("Wood",x,11.65f,48,1.9f,.15f,.17f);
   for(int j=-1;j<=1;j+=2){
    B("Paper",x+.72f*j,11.85f,48,.13f,.28f,.13f,false,"",true);
    if(i<4){
     V a=P(x+.72f*j,11.91f,48),b=a+V.right*8,c=(a+b)/2-V.up*.35f;
     Tube("Iron",a,c,.028f);Tube("Iron",c,b,.028f);
    }
   }
  }
 }
 static void EscapeWorks(){
  Group("Lift commissioning");
  // Split the original north wall around a flush removable lining.
  Transform north=null;
  foreach(var c in Object.FindObjectsByType<BoxCollider>())
   if(Vector3.Distance(c.transform.position,P(17.25f,-1.5f,26.35f))<.01f)north=c.transform;
  if(!north)throw new System.Exception("Missing north wall");
  north.position=P(16.275f,-1.5f,26.35f);north.localScale=P(7.55f,3,.2f);
  B("Plank",21.825f,-1.5f,26.35f,.35f,3,.2f,true);
  B("Plank",20.85f,-.31f,26.35f,1.6f,.62f,.2f,true);
  game.liftScreen=B("Plank",20.85f,-1.81f,26.36f,1.61f,2.38f,.16f,true);
  foreach(int side in new[]{-1,1}){
   B("Iron",20.85f+.83f*side,-1.8f,26.24f,.11f,2.4f,.035f);
   B("Graphite",20.85f+1.08f*side,2,27.6f,.16f,10,2.6f,true);
   B("Iron",20.85f+.91f*side,2,27.6f,.085f,10,.1f);
   B("Iron",6.375f,1.25f,19+.84f*side,.03f,2.52f,.09f);
  }
  B("Iron",6.375f,.025f,19,.03f,.08f,1.75f);
  B("Iron",6.375f,2.49f,19,.03f,.1f,1.75f);
  B("Graphite",20.85f,.35f,28.88f,2.3f,6.7f,.16f,true);
  Group("Lift car");game.car=root;
  B("Floor",20.85f,-3.07f,27.63f,2,.14f,2.48f,true);
  B("Iron",21.77f,-1.9f,27.62f,.11f,2.15f,2.42f,true);
  B("Bronze",21.67f,-1.55f,27.55f,.16f,.45f,.32f,true,"Ascent");
  Label("FAHRT",21.575f,-1.19f,27.55f,90,.09f);
  Group("Upper landing");
  B("Floor",20.85f,4.93f,35,18,.14f,12,true);
  for(int i=0;i<9;i++)B("Wood",12.7f+2*i,5.59f,39,.12f,1.18f,.12f);
  B("Wood",20.7f,5.86f,39,16,.08f,.06f);
  Group("Commissioning board");
  for(int i=0;i<3;i++){
   float x=20.05f+i*.53f;
    B("Bronze",x,-1.47f,26.19f,.36f,.33f,.08f,false,"Lift"+i);
   B("Brass",x,-1.47f,26.105f,.054f,.21f,.1f);
   Label(new[]{"BREMSE","MOTOR","KUPPLUNG"}[i],x,-1.14f,26.13f,0,.069f);
  }
 }
}
