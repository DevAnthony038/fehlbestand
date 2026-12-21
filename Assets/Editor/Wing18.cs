using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEditor.Build.Reporting;
using System.IO;
public static partial class Construct{
 static void OpenBay(int side,int z,string name){
  var frame=GameObject.Find("Intake / corridor").transform;
  var leaf=Group(name+" / Tür");
  leaf.position=P(2*side,0,z-.73f);
  for(int j=frame.childCount-1;j>=0;j--){
   Transform part=frame.GetChild(j);var a=part.position;
   if(a.x*side>1.82f&&a.x*side<=2.01f&&Mathf.Abs(a.z-z)<.7f&&a.y<2.2f){
    part.SetParent(leaf,true);
    if(part.name=="Seal")part.name="Türblatt";
    var t=part.GetComponent<TextMesh>();if(t)t.text=name;
   }
  }
  if(leaf.childCount<10)throw new System.Exception("Missing door "+name);

  leaf.rotation=Quaternion.Euler(0,96*side,0);
  Group(name);Room(side,z);
  if(z==19)B("CastWall",-7.1f,1.5f,z,.2f,3,5.6f,true);
  Label(name,side*1.78f,2.88f,z,side*90,.073f,"E7DFBC",1.3f);
 }
 static void Bed(float x,float z,bool doubleDeck){
  float top=doubleDeck?1.92f:.95f;
  foreach(int i in new[]{-1,1})foreach(int j in new[]{-1,1}){
   Tube("Iron",P(x+i*.98f,0,z+j*.42f),P(x+i*.98f,top,z+j*.42f),.045f);
   Tube("Iron",P(x+i*.98f,top,z-.42f),P(x+i*.98f,top,z+.42f),.04f);
  }
  for(int k=0;k<(doubleDeck?2:1);k++){
   float h=.43f+k*.98f;
   B("Green",x,h,z,2,.095f,.88f,true);
   B("Paper",x,h+.12f,z,1.93f,.15f,.81f,true);
   B("Canvas",x+.27f,h+.223f,z,1.33f,.068f,.846f);
   B("Paper",x-.72f,h+.251f,z,.42f,.123f,.63f).localRotation=Quaternion.Euler(0,-6,5);
   B("Canvas",x+.54f,h+.31f,z,.39f,.12f,.72f);
  }
 }
 public static void BuildWing(){
  var scene=EditorSceneManager.OpenScene("Assets/Intake.unity");
  game=Object.FindAnyObjectByType<Survey>();
  foreach(string path in Directory.GetFiles("Assets","*.mat"))mats[Path.GetFileNameWithoutExtension(path)]=AssetDatabase.LoadAssetAtPath<Material>(path);
  OpenBay(1,5,"GERÄTELAGER");
  SideRack(4.5f,7.23f,15);SideRack(4.5f,2.78f,11);
  Desk(6.39f,5.78f);
  Board("Stores",6.94f,5.78f,.76f,.81f,"AUSGABE\n14. IV. 45\n\n12 + 1",1);
  for(int j=0;j<5;j++){
   float x=3.63f+j*.32f;
   Tube("Iron",P(x,1.15f,7.01f),P(x,1.61f,7.01f),.039f);
   B("Brass",x,1.61f,7.01f,.167f,.059f,.08f);
  }
  OpenBay(-1,12,"KRANKENSTUBE");
  Bed(-4.42f,14.01f,false);Bed(-4.42f,10.05f,false);Desk(-6.43f,12);
  Board("Tag",-6.94f,12,.73f,.92f,"BEHANDLUNG\n20. IV. 45\n\nBETT 7");
  for(int j=0;j<7;j++){
   float z=11.26f+j*.098f;
   Tube("Bronze",P(-6.62f,.88f,z),P(-6.62f,1.04f,z),.075f);
   Tube("Paper",P(-6.62f,.92f,z),P(-6.62f,.99f,z),.078f);
   Tube("Wood",P(-6.62f,1.04f,z),P(-6.62f,1.095f,z),.041f);
  }
  OpenBay(-1,19,"MANNSCHAFT");
  Bed(-4.46f,17.04f,true);Bed(-4.46f,21.02f,true);
  for(int i=-2;i<=2;i++){
   float z=19+i*.55f;
   B("Green",-6.64f,.99f,z,.59f,1.97f,.54f,true,i==0?"Brief":"Spind");
   B("Brass",-6.32f,.92f,z+.17f,.057f,.17f,.035f);
   B("Paper",-6.335f,1.52f,z,.024f,.11f,.22f);
   Label((7+i).ToString(),-6.319f,1.52f,z,-90,.065f,"241B10");
   for(int j=0;j<4;j++)B("Ink",-6.338f,1.7f+.052f*j,z,.018f,.024f,.31f);
  }
  B("Paper",-6.306f,1.24f,19,.02f,.173f,.25f,false).localRotation=Quaternion.Euler(9,0,0);
  Label("Emilie",-6.29f,1.24f,19,-90,.041f,"352C1F");
  if(!EditorSceneManager.SaveScene(scene,"Assets/Wing18.unity",true))throw new System.Exception("Save failed");
  var report=BuildPipeline.BuildPlayer(new[]{"Assets/Wing18.unity"},"../Windows-R18-F/FEHLBESTAND.exe",BuildTarget.StandaloneWindows64,BuildOptions.None);
  if(report.summary.result!=BuildResult.Succeeded)throw new System.Exception(report.summary.result.ToString());
 }
}
