using UnityEngine;
using System.Collections.Generic;
using V=UnityEngine.Vector3;
public partial class Survey{
 bool running,clean,shotTitle,shotCaption;
 int checkedFrames,clashes;
 Color32[] reference;
 // Render only the moving substrate, looking at an identical local patch at three points in the stroke.
 void CompareSurface(Transform part){
  var skin=part.GetComponentInChildren<BoxCollider>();
  var surface=part==locker?part.Find("Face0"):part==door?part.Find("Wartungsblatt"):part.Find("Wartungsfeld");
  var go=surface?surface.gameObject:skin.gameObject;
  int original=go.layer;
  go.layer=29;
  var c=new GameObject("Material travel check").AddComponent<Camera>();
  c.enabled=false;c.orthographic=true;c.orthographicSize=part==locker?.22f:.53f;c.nearClipPlane=.02f;c.farClipPlane=3;c.cullingMask=1<<29;
  c.transform.position=go.transform.position-V.right*1.35f;c.transform.forward=V.right;
  var rt=RenderTexture.GetTemporary(64,64,16);var old=RenderTexture.active;c.targetTexture=rt;
  Shader.SetGlobalFloat("_Probe",1);c.Render();Shader.SetGlobalFloat("_Probe",0);
  RenderTexture.active=rt;var tex=new Texture2D(64,64,TextureFormat.RGB24,false);
  tex.ReadPixels(new Rect(0,0,64,64),0,0);tex.Apply();var pixels=tex.GetPixels32();
  if(reference!=null){
   int delta=0,min=255,max=0;
   for(int i=0;i<pixels.Length;i++){int g=pixels[i].g;delta+=Mathf.Abs(reference[i].g-g);min=Mathf.Min(min,g);max=Mathf.Max(max,g);}
   Debug.Log("UV "+part.name+" mean byte error="+(delta/4096f)+" range="+(max-min));
   if(delta>4096||max-min<10)Debug.LogError("Surface travel test failed");
  }else reference=pixels;
  go.layer=original;RenderTexture.active=old;c.targetTexture=null;RenderTexture.ReleaseTemporary(rt);Destroy(tex);Destroy(c.gameObject);
 }

 void CheckTrack(Transform part,float fraction){
  Physics.SyncTransforms();checkedFrames++;
  foreach(var c in part.GetComponentsInChildren<Collider>()){
   Bounds b=c.bounds;
   foreach(var overlap in Physics.OverlapBox(b.center,b.extents*.999f)){
    if(!overlap.transform.IsChildOf(part)&&clashes++<4)Debug.LogError("CLEARANCE "+c.name+" against "+overlap.name+" at "+b.center);
   }
  }
  if(fraction==1)Debug.Log("Track "+part.name+" checks="+checkedFrames+" intersections="+clashes);
 }
 void InspectMotion(Transform part){
  Physics.SyncTransforms();
  if(reference==null||slide>=.5f&&!midTaken||slide==1)CompareSurface(part);
  checkedFrames++;
  foreach(var c in part.GetComponentsInChildren<Collider>()){
   Bounds b=c.bounds;
   foreach(var overlap in Physics.OverlapBox(b.center,b.extents*.999f)){
    if(overlap.transform.IsChildOf(part))continue;
    if(clashes++<4)Debug.LogError("CLEARANCE "+c.name+" against "+overlap.name+" at "+b.center);
   }
  }
  if(part==panel&&!closing&&slide>.248f&&slide<.27f){clean=true;Shot19(folder+(transform.position.x>7?"/recessBack.png":"/recess.png"));}
  if(slide>=.5f&&!midTaken){
   midTaken=true;clean=true;
   string key=part==door?"door":part==panel?"panel":"locker";
   Shot19(folder+"/"+key+(closing?"Return":phase==3||phase==5||part==locker?"Mid":"Reopen")+".png");
  }
  if(slide==1){
   reference=null;midTaken=false;
   Debug.Log("Track "+part.name+" closing="+closing+" checks="+checkedFrames+" intersections="+clashes+" handles="+part.GetComponentsInChildren<Grip>().Length);
  }
 }
 bool midTaken;
 string folder;
 Queue<(string,V)> route=new();
 float elapsed;int frames;float started;
 void BeginRun(){
  var args=System.Environment.GetCommandLineArgs();int arg=System.Array.IndexOf(args,"-surveyQA");
  if(arg<0)return;
  folder=args[arg+1];running=true;grain=folder.EndsWith("off")?0:2;if(grain==0){volume=0;flicker=false;}
  proof24=System.Array.IndexOf(args,"-bild24")>=0;
  fast19=System.Array.IndexOf(args,"-fast19")>=0&&Application.isBatchMode;
  images19=System.Array.IndexOf(args,"-images19")>=0&&Application.isBatchMode;
  int pick=System.Array.IndexOf(args,"-capture19");
  if(pick>=0&&pick+1<args.Length){captureSet19=","+args[pick+1]+",";images19=Application.isBatchMode;}
  glance19=System.Array.IndexOf(args,"-glance19")>=0;
  if(fast19){Application.targetFrameRate=-1;Time.captureDeltaTime=1f/60;}
  if(System.Array.IndexOf(args,"-local23")>=0){
    // Interactive QA uses this run's save files and never the player's own slot.
    running=false;Focus19();return;
  }
  if(System.Array.IndexOf(args,"-sweep26")>=0&&Application.isBatchMode){route.Enqueue(("00sweep",V.zero));return;}
  if(System.Array.IndexOf(args,"-field19")>=0&&Application.isBatchMode){route.Enqueue(("00field",V.zero));return;}
  if(grain!=0&&!fast19)meter.capture=new float[AudioSettings.outputSampleRate*160];
  WheelAudit();TestPump19();started=Time.realtimeSinceStartup;
  void Go(float x,float z)=>route.Enqueue(("walk",new V(x,0,z)));
  void Aim(string s,float x=0,float y=0,float z=0)=>route.Enqueue((s,new V(x,y,z)));
  void Pair(string id,float x,float y,float z){Aim("#"+id,x,y,z);Aim("#"+id+"Lit",x,y,z);}
  void FinalChoice(){
   Go(20.12f,39);Aim("#choice22",20.12f,6.4f,40.8f);Go(20.12f,40.16f);Aim("TorA22",20.12f,6.4f,40.8f);Aim("retry22");
   Go(21.58f,39);Go(21.58f,40.16f);Aim("TorB22",21.58f,6.4f,40.8f);Aim("hof26");Go(21.58f,45.55f);Aim("finish");
  }
  if(System.Array.IndexOf(args,"-resume23")>=0){Aim("resume23");FinalChoice();return;}
  Aim("settings");Aim("start");Aim("wake");
  if(System.Array.IndexOf(args,"-pace26")>=0){Aim("pace26");return;}
  if(System.Array.IndexOf(args,"-klang26")>=0){Aim("klang26");return;}
  Aim("taster19");if(glance19){Aim("#stift",-.91f,1.38f,6.18f);Aim("#stiftLit",-.91f,1.38f,6.18f);Aim("lichttest");return;}if(folder.EndsWith("bench")){Aim("#spawnBench",-.95186f,1.4605f,5.62152f);return;}Aim("#spawn",-.95186f,1.4605f,5.62152f);Aim("#intake",-1,1.55f,4);Go(0,2);Pair("planFrame",-1.85f,1.56f,2.77f);Aim("Plan",-1.85f,1.55f,2.77f);
  Go(0,5);Pair("01hall",-2,1.3f,5.17f);Pair("02seal",2,1.3f,5);Aim("auf26",2.08f,1.12f,5.42f);Go(3.21f,5);Go(4.32f,5);Aim("shutStore",2.73f,1.12f,4.19f);Aim("#closedStore",2,1.24f,5);Aim("openStore",2,1.1f,5);Go(3.21f,5);Aim("#storesWide",6,1.2f,5);Go(4.84f,5);Aim("#stores",6.34f,1.05f,4.2f);Aim("Stores",6.94f,1.56f,5.78f);Aim("Lampenfach",6.23f,1.43f,4.087f);Aim("fach26");Aim("#lamp",6.418f,1.09f,3.86f);Aim("Prueflampe",6.418f,1.09f,3.86f);Go(0,5);Aim("#sign",-1.82f,1.74f,6.53f);Aim("#tag",2,1.44f,5);Aim("auf26",-2.08f,1.12f,5.39f);Go(-4.84f,5);Aim("#watch",-7,1.54f,5);Aim("#frame",-6.94f,1.8f,5.27f);Aim("Photo",-7,1.56f,5);Aim("Record",-6.94f,1.55f,6.94f);
  Aim("#wood",-6.5f,.84f,5);Aim("#rack",-4.6f,1.2f,2.7f);
  Go(-4.23f,3.83f);Aim("#watchSide",-6.35f,1.17f,5.25f);Go(-4.23f,5);Pair("01room",-2,1.29f,5.16f);
  Go(0,3.8f);Aim("Toggle",1.687f,1.19f,3.81f);Aim("#fuse",1.687f,1.34f,3.81f);Aim("Toggle",1.687f,1.19f,3.81f);Go(0,5);if(grain==0){Go(0,19);Aim("auf26",2.08f,1.12f,18.6f);Go(4.84f,19);Aim("early",6.292f,1.2f,18.48f);Go(0,19);Go(0,5);}Aim("pause");Aim("english");Aim("long");Aim("caption");Aim("#wall",-1.92f,1.23f,6.72f);Aim("#hall",.17f,1.3f,13);Aim("blick");Go(0,8.5f);Aim("#bucket",-1.47f,.27f,8.32f);Aim("#bucketLit",-1.47f,.27f,8.32f);Aim("#splashLit",-1.47f,.27f,8.32f);Aim("#leak",-1.47f,2.54f,8.32f);Aim("#surface",-1.91f,1.19f,8.6f);Go(-1.25f,11.55f);Aim("align",2,1.4f,12);Aim("#comparison",2,1.4f,12);Aim("#lockersLit",1.24f,1.32f,12);Go(0,11.67f);Go(0,12);Aim("auf26",-2.08f,1.12f,12.41f);Go(-3.21f,12);Aim("#wardWide",-6,1.2f,12);Go(-4.84f,12);Aim("#infirmary",-6.32f,1.2f,12);Aim("Tag",-6.94f,1.56f,12);Aim("Spiegel",-6.29f,1.009f,12.51f);Go(0,12);Go(0,19);Aim("auf26",-2.08f,1.12f,19.41f);Go(-3.21f,19);Aim("#bunksWide",-6,1.2f,19);Go(-4.84f,19);Aim("#barracks",-6.34f,1.22f,19);Aim("Feldpost",-6.34f,1.24f,19);Aim("stand19");Pair("schrank7",-6.63f,1.13f,19);Aim("Brief",-6.81f,1.22f,19);Aim("Naht",-6.51f,.597f,19);
  Go(-4.624f,18.55f);Pair("bett7",-4.624f,.54f,17.42f);Aim("Bettrost",-4.624f,.484f,17.49f);
  Aim("suchen");Aim("stand19");Go(-5.96f,19.86f);Go(-5.94f,20.44f);
  Aim("Türblatt",-7.23f,1.12f,20.43f);Aim("tuerwest");Go(-9.92f,20.45f);Go(-9.92f,19);Aim("#waesche",-12.23f,1.16f,19);
  Aim("Wäschekarte",-12.63f,1.71f,20.102f);Aim("Mangeltuch",-11.67f,1.132f,18.863f);
  Go(-9.92f,12);Go(-10.97f,12);
  Aim("Hahn0",-12.369f,1.298f,12.647f);Aim("tapBad26");Aim("Hahn1",-12.369f,1.298f,11.894f);Aim("tapGood26");
  Go(-11.337f,11.91f);Aim("#washed26",-12.18f,.712f,11.894f);Aim("stand19");
  Go(-9.92f,12);Go(-9.92f,18.87f);
  for(int turn=0;turn<2;turn++){
   Go(-9.92f,18.12f);Aim("Mangelrad",-11.917f,.995f,18.123f);Aim("mangelstill");
   Go(-9.92f,18.87f);Aim("Mangeltuch",-11.67f,1.132f,18.863f);
  }
  Aim("stand19");Aim("saumtest");
  Go(-9.92f,12);Aim("#wannen",-11.61f,1.1f,12);Go(-9.76f,13.87f);Aim("Türblatt",-7.29f,1.14f,13.87f);Aim("tuerost");Aim("stand19");
  Go(-5.95f,13.83f);Go(-5.73f,12);Go(0,12);Go(0,19);Go(0,11.67f);Aim("#marks",.38f,0,11.86f);Aim("#before",1.6f,1.5f,12);Pair("03seal",-2,1.3f,12);
  Aim("Test",1.013f,.973f,12);Aim("#rejected",1,1.22f,12);
  for(int i=0;i<3;i++)for(int j=0;j<new[]{1,3,2}[i];j++)Aim("Dial"+i,1.045f,1.39f,11.43f+i*.57f);
  Aim("#selectors",1,1.28f,12);Aim("Test",1.013f,.973f,12);Aim("rail");Aim("#after",2,1.4f,12);Aim("Hatch",2,1.3f,12);Aim("#entry",5,1.3f,12);Pair("04hall",2,1.32f,11.88f);
  Go(0,12);
  if(grain==0){Go(2.4f,12);Aim("block04",2.4f,1.27f,13.68f);}
  Go(3.77f,12);Aim("#inside",2.4f,1.24f,13.43f);Aim("shut04",2.4f,1.32f,13.68f);Aim("stand19");Aim("Druck0",3.12f,1.36f,14.098f);Aim("gesperrt04");Aim("#low04",2.4f,.64f,12);Aim("#jamb04Lit",2.4f,1.24f,12.79f);Aim("again04",2.4f,1.32f,12);Aim("stand19");Pair("04room",2,1.37f,12);Go(4.62f,12);Aim("#sectionFrameLit",6.93f,1.52f,12.41f);if(grain==0){Aim("Section",7,1.54f,12.85f);Aim("Note",7,1.57f,11.28f);}else{Aim("Note",7,1.57f,11.28f);Aim("Section",7,1.54f,12.85f);}
  Aim("Druckblatt",5.41f,1.58f,14.62f);
  Go(3.66f,12.76f);Pair("druck",3.66f,1.51f,14.2f);
  void Tank(int j)=>Aim("Druck"+j,3.12f+.54f*j,1.36f,14.098f);
  Tank(1);Tank(0);Tank(0);Tank(0);Tank(1);Aim("fluss");Tank(0);Tank(1);Tank(0);Tank(1);Tank(0);Aim("fluss");
  Tank(0);Tank(2);Aim("fluss");Aim("Rueckstellen",5.41f,.786f,14.536f);Aim("pumpeNull");
  foreach(var pair in new[]{1,12,20}){
   Tank(pair/10);Tank(pair%10);Aim("fluss");
  }
  Aim("#gleichLit",3.66f,1.532f,14.2f);Aim("waage");Go(3.66f,12);
  Go(0,12);Go(0,19);Go(0,20.72f);Aim("#relief",0,1.6f,22.9f);Go(0,22.03f);Pair("beak",-.08f,2.2f,22.77f);Go(0,20.72f);Go(0,19);Pair("05seal",-2,1.3f,19);Pair("06hall",2,1.3f,19);Aim("auf26",2.08f,1.12f,18.6f);Go(4.84f,19);Pair("06room",2,1.3f,19);Go(3.91f,19.5f);Aim("#bank",6.4f,1.44f,19);Go(4.84f,19);Aim("#switch",4.4f,1.5f,17.3f);Aim("Plant",5.478f,1.56f,21.644f);Aim("Fixed",7,1.44f,20.68f);
  Aim("gridBlock26",6.292f,1.2f,18.48f);Aim("gridInterlock26");
  Go(4.136f,19.1f);
  foreach(int i in new[]{3,0,2,1,3}){
   Aim("Kreis"+i,2.86f+.85f*i,1.016f,17.343f);
   Aim("gridStill26");
   if(i==2){Aim("stand19");Aim("#gridHalf26",4.135f,1.4f,17.12f);}
  }
  Aim("gridCheck26");Aim("#gridFull26",4.135f,1.4f,17.12f);Go(4.84f,19);Aim("#closedSide",6.41f,1.4f,18.47f);Aim("Cover",7,1.45f,19);Aim("Catch",6.292f,1.2f,18.48f);
  Aim("#stairs",10,.24f,19);Pair("E2hall",7,1,19);Go(8.35f,19);Pair("E2room",6.6f,1.42f,19);Go(8.35f,19.5f);Aim("shut06",7.088f,1.34f,18.19f);Aim("stand19");Aim("#low06",6.48f,.57f,19);Aim("#jamb06Lit",6.48f,1.11f,18.16f);Aim("#fromStairs",6.48f,1.33f,19);Aim("again06",6.48f,1.34f,19);Aim("stand19");Go(8.35f,19);Aim("#blackoutWide",10,.067f,19.9f);Go(9.92f,19);Aim("#blackoutNear",10,.067f,19.9f);Pair("stairWall",10.25f,.18f,19.94f);Aim("#landing",14.95f,-1.62f,19);Go(14.55f,19);Pair("register",16.77f,-1.34f,19);Aim("#book",16,-1.82f,19);
  Go(4.5f,19);Go(0,19);Go(4.5f,19);Go(14.55f,19);
  Aim("#portal",14.8f,-1,17.08f);Go(14.77f,14.15f);Aim("#dispatch",14.77f,-1.64f,12);Aim("#museumWide",12.62f,-1.42f,14.25f);Go(13.58f,14.25f);Aim("#museumNear",12.62f,-1.42f,14.25f);
  Go(14.77f,14.15f);Aim("#lowShelf",16.6f,-1.38f,14.15f);Aim("#roster",14.77f,-1.48f,11.4f);Aim("Dienst",14.23f,-1.4f,11.38f);Aim("Auftrag",15.29f,-1.4f,11.38f);
  Aim("Band2",16.26f,-1.55f,14.666f);Aim("bandfest");
  Aim("Posten0",14.23f,-1.91f,12.59f);Aim("Posten1",14.77f,-1.91f,12.59f);Aim("stand19");
  Go(15.27f,14.15f);Pair("band",16.26f,-1.57f,14.15f);
  Aim("Band0",16.26f,-1.55f,13.634f);Aim("bandfest");Aim("Band2",16.26f,-1.55f,14.666f);Aim("#buchzugLit",16.26f,-1.57f,14.666f);Aim("slide1");Aim("stand19");Aim("#phoneOpen",19,-1.4f,14);
  Go(18.47f,14.15f);Aim("Regalzug",17.16f,-1.62f,13.191f);Aim("bandfest");Aim("stand19");Pair("buchrueck",16.87f,-1.57f,14.15f);Aim("Regalzug",17.16f,-1.62f,13.191f);Aim("slide1");Go(14.77f,14.15f);
  Go(19.55f,14.1f);Aim("#wordsWide",21.88f,-1.43f,14.1f);Go(20.9f,14.1f);Aim("#wordsNear",21.88f,-1.43f,14.1f);Go(19.55f,14.1f);
  Aim("#phone",19.55f,-1.7f,16.35f);Aim("Leitung0",19,-1.42f,16.64f);Aim("Stecker",19,-1.99f,16.09f);Aim("Leitung0",19,-1.42f,16.64f);Aim("Ruf",19.55f,-1.82f,16.04f);Aim("wrongline");Aim("Leitung1",19.55f,-1.42f,16.64f);Aim("Ruf",19.55f,-1.82f,16.04f);Aim("localtest");Aim("#melderLit",19.55f,-1.135f,16.72f);Aim("Melder",19.55f,-1.105f,16.72f);
  Go(19.55f,14.65f);Aim("Bestand",17.98f,-1.43f,16.92f);Aim("Abzug",21.12f,-1.43f,16.92f);Aim("#lowDrawer",19.26f,-1.7f,11.94f);
  Aim("#drawer",19.26f,-1.86f,12);Go(19.15f,13.61f);Pair("siegel",18.90f,-1.841f,12.21f);Aim("Vermerk",18.90f,-1.841f,12.21f);
  Go(19.26f,13.037f);Aim("Fach1",19.26f,-2.17f,12.53f);Aim("eingerastet");Aim("Fach2",19.81f,-2.17f,12.53f);Aim("#schubLit",19.81f,-2.17f,12.64f);Aim("slide2");Aim("stand19");Aim("#storeOpen",19.55f,-1.5f,8);
  Go(19.26f,11.25f);Go(19.26f,9.81f);Aim("Kistenzug",18.367f,-1.62f,11.1f);Aim("eingerastet");Aim("stand19");Pair("fachRueck",19.26f,-1.64f,11.49f);
  Aim("Kistenzug",18.367f,-1.62f,11.1f);Aim("slide2");Go(19.26f,13.86f);Go(19.26f,11.25f);Go(19.55f,8.45f);Aim("#socketLit",21.01f,-2.94f,6.42f);Aim("#valveLit",21.01f,-.75f,6.42f);Aim("#utility",20,-1.44f,6.23f);Aim("#coalWide",17.12f,-1.43f,8.45f);Go(18.1f,8.45f);Aim("#coalNear",17.12f,-1.43f,8.45f);Go(19.55f,8.45f);Aim("Schein",18.1f,-1.45f,6.04f);
  foreach(int i in new[]{0,1,2})Aim("Trage"+i,20.25f-i*.17f,-1.48f,6.27f);
  Aim("tagsWait26");Aim("#marksWrong26",19.519f,-1.455f,6.305f);
  Aim("Freigabe",19,-1.5f,6.36f);Aim("reject");
  foreach(int i in new[]{1,3})Aim("Trage"+i,20.25f-i*.17f,-1.48f,6.27f);
  Aim("tagsWait26");Aim("#marksRight26",19.519f,-1.455f,6.305f);Aim("Freigabe",19,-1.5f,6.36f);
  Aim("#patrol",19.55f,-1.4f,13.2f);Aim("watch");Aim("stand19");Go(19.26f,11.25f);Go(19.55f,14.15f);Go(14.77f,14.15f);Go(14.55f,19);Aim("Ledger",16.13f,-2.04f,19);Aim("echo");Aim("#files",14.8f,-1.7f,20.35f);Aim("Index",14.52f,-1.775f,20.32f);Aim("File",14.96f,-1.775f,20.32f);Aim("filing");Go(14.8f,23.72f);Aim("#annex",13.1f,-1.66f,24.5f);Aim("#deskLit",13.21f,-2.11f,23.75f);Aim("Tag",13.18f,-2.059f,23.07f);Aim("Field",13.21f,-2.11f,23.87f);Aim("Gate",16.7f,-1.39f,23.75f);Aim("Exhaust",16.101f,-1.64f,22.17f);Aim("Return",16.101f,-1.64f,25.28f);Aim("venting");Aim("#chamber",19.65f,-1.55f,23.75f);Go(19.34f,23.75f);Aim("#plantRoom",19.22f,-1.48f,21.81f);Aim("#coveredLit",19.94f,-1.58f,25.3f);Aim("Vent",19.13f,-.94f,25.3f);Go(14.8f,23.75f);Go(14.8f,19);Go(14.8f,23.75f);Go(19.34f,23.75f);Aim("cancel",21.12f,-2.057f,23.75f);Aim("Carbon",21.12f,-2.057f,23.75f);Go(19.13f,24.12f);
  void Dial(bool left)=>Aim(left?"Supply":"Spare",left?18.8f:19.46f,-1.33f,25.26f);
  void Pull()=>Aim("Blind",19.13f,-1.985f,25.14f);
  void Switch(int i)=>Aim("Lift"+i,19.13f+.39f*(i-1),-1.99f,25.25f);
  Dial(true);Pull();Aim("rejected");Dial(true);Dial(true);Dial(true);Dial(false);Dial(false);Aim("#setLit",19.13f,-1.52f,25.26f);Pull();Aim("exposed");Aim("#contactsLit",19.13f,-1.84f,25.25f);
  Switch(0);Switch(2);Switch(1);Switch(0);Aim("cleared");Aim("stand19");Aim("#passageLit",20.85f,-1.55f,26.4f);Go(20.38f,24.15f);Go(20.38f,25.44f);Go(20.85f,27.55f);Aim("Ascent",21.67f,-1.55f,27.55f);Aim("fahrprobe25");Go(20.85f,29.4f);Aim("#daylight",20.85f,6.45f,38.9f);Go(20.85f,33);Aim("stand19");Go(17,33);Go(17,33.963f);Aim("down26");Aim("Lade241",17,5.63f,34.444f);Aim("ladestill");Aim("Lade241",17,5.63f,34.059f);Aim("ladestill");Aim("up26");Go(17,33);Aim("Liste22",17,6.51f,35.2f);Go(20.85f,33);Go(20.85f,37);Go(24.7f,37);Go(24.7f,37.942f);Aim("down26");Aim("Auszug22",24.7f,5.60f,38.444f);Aim("Auszug22",24.7f,5.60f,38.059f);Aim("ladestill");Aim("Auszug22",24.7f,5.60f,38.444f);Aim("up26");Go(24.7f,37);Aim("Plan22",24.7f,6.51f,39.2f);Go(20.85f,37);Aim("stand19");FinalChoice();
 }
 int sampleFrames;
 float sampleStart;
 void CaptureUHD(string label){
  var rt=RenderTexture.GetTemporary(3840,2160,24);
  var prior=RenderTexture.active;
  var image=new Texture2D(3840,2160,TextureFormat.RGB24,false);
  try{
   cam.targetTexture=rt;cam.Render();RenderTexture.active=rt;
   image.ReadPixels(new Rect(0,0,3840,2160),0,0);
   System.IO.File.WriteAllBytes(folder+"/"+label+"-4K.png",image.EncodeToPNG());
  }finally{cam.targetTexture=null;RenderTexture.active=prior;RenderTexture.ReleaseTemporary(rt);Destroy(image);}
 }
 bool photoDot25;
 void Replay(float dt){
  frames++;elapsed+=dt;
  if(route.Count==0){Debug.Log("Game peak="+meter.peak+" input="+meter.inputPeak+" scoreStopped="+!score.isPlaying+" types="+keySeq);meter.Save(folder+"/player.wav");Debug.Log("QA COMPLETE "+frames+" frames "+(Time.realtimeSinceStartup-started)+"s");Quit();return;}
  var (s,p)=route.Peek();
  if(s=="00sweep"){route.Clear();CheckArcs26();return;}
  if(s=="00field"){route.Clear();Field19();return;}
  void Next(){if(meter.capture!=null)Debug.Log("Cue "+s+" "+(meter.used/(float)AudioSettings.outputSampleRate));Debug.Log("Passed "+s+" "+transform.position+" phase "+phase);route.Dequeue();elapsed=0;clean=false;}
  if(elapsed>9&&s!="#spawnBench"){Debug.LogError("BLOCKED "+s+" at "+transform.position+" target="+target+" phase="+phase);Shot19(folder+"/failed.png");running=false;Invoke(nameof(Quit),1);return;}
  if(s=="down26"||s=="up26"){
   crouch19=s=="down26";
   Control(dt,Vector2.zero,Vector2.zero,false,false);
   if(duck19==(crouch19?1:0))Next();
   return;
  }
  if(Stepping26){
   string key=stepTarget26;
   if(stepAge26==0){
    if(Save19(true))Debug.LogError("FB26 step save failed");
    Shot19(folder+"/vor"+key+".png");
   }
   Control(dt,Vector2.zero,Vector2.zero,false,false);
   if(!Stepping26){
    if(target!=key&&page==""&&!drawerBusy24&&activeBin19<0)Debug.LogError("FB26 step failed "+key);
    Shot19(folder+"/nach"+key+".png");
    if(page=="TorA22"||page=="")Next();
   }
   return;
  }
  if(s=="pace26"){if(CheckPace26(elapsed,dt))Next();return;}
  if(s=="klang26"){if(CheckSound26(elapsed,dt))Next();return;}
  if(s=="resume23"){
   if(elapsed<1)return;
   if(!hasSave19||MenuAction19(0)!=3){Debug.LogError("FB23 Continue missing");Quit();return;}
   Control(dt,Vector2.zero,Vector2.zero,false,false,false,true);
   if(page==""&&records22==7&&ride==1&&!stair22&&car.position==V.up*8&&guard22&&!guard22.gameObject.activeSelf&&motor.enabled){
    Debug.Log("FB23 fresh process Continue passed");Next();
   }
   return;
  }
  if(s=="fahrprobe25"){
   float last=ride;
   float x=ride<.18f?0:ride<.315f?1:ride<.469f?-1:ride<.56f?1:0;
   float z=ride<.33f?1:ride<.69f?-1:1;
   var d=transform.InverseTransformDirection(new V(x,0,z));
   Control(dt,new Vector2(d.x,d.z),new Vector2(Mathf.DeltaAngle(yaw,ride<.48f?180:0)*.097f,(pitch-2)*.096f),false,false);
   var u=transform.position-new V(20.85f,car.position.y-3,27.63f);
   if(!motor.enabled||Mathf.Abs(u.x)>.737f||Mathf.Abs(u.z)>1.15f||Mathf.Abs(u.y)>.087f)Debug.LogError("CLEARANCE lift "+u);
   if(last<.315f&&ride>=.315f){
    Debug.Log("FB25 lift right "+u);if(u.x<.19f||u.z<.48f)Debug.LogError("FB25 lift walk failed");
    Shot19(folder+"/aufzugHinten.png");
   }
   if(last<.468f&&ride>=.468f){
    Debug.Log("FB25 lift left "+u);if(u.x>-.13f||u.z>-.35f)Debug.LogError("FB25 lift return failed");
   }
   if(last<.691f&&ride>=.691f){
    Shot19(folder+"/aufzugFahrt.png");
    var oldEye=eye;var oldHeading=cam.transform.rotation;var height=car.position.y;
    Open("Pause");Control(dt,Vector2.zero,Vector2.zero,false,false);
    bool wrote=Save19(true);
    ChoosePause25(0);
    if(wrote||V.Distance(oldEye,eye)>.002f||Quaternion.Angle(oldHeading,cam.transform.rotation)>.1f||
       height!=car.position.y||!motor.enabled)Debug.LogError("FB25 lift pause failed");
    else Debug.Log("FB25 paused lift preserved pose and denied in-motion save");
   }
   if(!ascending&&ride==1){Debug.Log("FB25 arrived "+transform.position+" controller="+motor.enabled);Next();}
   return;
  }
  if(s=="taster19"){
   int shut=System.Array.FindAll(leaves,t=>!t.open&&!t.Busy).Length;
   if(shut!=7||lockerOpen26||hatchOpen||panelOpen||stair22)Debug.LogError("FB26 fresh doors failed");
   else Debug.Log("FB26 fresh start "+shut+" shut leaves, lamp compartment, hatches and gates shut");
   LampTest19(false);Next();return;}
  if(s is "tapBad26" or "tapGood26" or "gridStill26" or "gridCheck26" or "gridInterlock26"){
   Control(dt,Vector2.zero,Vector2.zero,false,false);
   if(s=="tapGood26"&&elapsed>=.58f&&elapsed-dt<.58f)Shot19(folder+"/water26.png");
   if(ServiceBusy26)return;
   if(s.StartsWith("tap")&&washed26!=(s=="tapGood26")||s=="gridCheck26"&&gridStep26!=4||s=="gridInterlock26"&&phase!=4)
      Debug.LogError("FB26 "+s+" failed");
   Next();return;
  }
  if(s=="fach26"||s=="hof26"){
   bool lamp=s=="fach26";
   Control(dt,Vector2.zero,Vector2.zero,false,false);
   void Grab(float t,string key){if(elapsed>=t&&elapsed-dt<t)Shot19(folder+"/"+key+".png");}
   if(lamp){Grab(.115f,"lockerGrip");Grab(.461f,"lockerMid");}
   else {Grab(.28f,"gateLatch");Grab(.63f,"gateStart");Grab(1.194f,"gateMid");Grab(1.717f,"gateWide");}
   if(lamp?lockerOpen26&&!LockerBusy26:stair22&&gate24==1){
     Shot19(folder+(lamp?"/lockerOpen.png":"/gateOpen.png"));
     Debug.Log("FB26 "+s+" seconds="+elapsed+" angle="+(lamp?lockerDoor26:exit22).localEulerAngles.y);
     if(!lamp&&elapsed<2.04f)Debug.LogError("FB26 gate duration failed");
     Next();
   }
   return;
  }
  if(s=="tuerwest"||s=="tuerost"){
   var leaf=s=="tuerwest"?washDoor19:wardDoor19;
   Control(dt,Vector2.zero,Vector2.zero,false,false);
   if(leaf.open&&!leaf.Busy)Next();return;
  }
  if(s=="suchen"){
   bool t0=elapsed>=1.13f&&elapsed<1.13f+dt,t1=elapsed>=2.69f&&elapsed<2.69f+dt;
   var dir=elapsed>1.47f&&elapsed<1.589f?Vector2.left:elapsed>1.98f&&elapsed<2.13f?Vector2.up:Vector2.zero;
   if(t0)Shot19(folder+"/spiegelProbe.png");
   if(t1)Shot19(folder+"/spiegelFund.png");
   Control(dt,dir,Vector2.zero,t0||t1,false);
   if(bedToken19&&!search19)Next();return;
  }
  if(s=="stand19"){
   Control(dt,Vector2.zero,Vector2.zero,false,false);
   if(elapsed<.15f||!Settled19())return;
   var beforeSave=JsonUtility.ToJson(Record19());
   if(!Save19())return;
   Load19();
   var afterSave=JsonUtility.ToJson(Record19());
   if(beforeSave!=afterSave){
    Debug.LogError("SAVE MISMATCH "+beforeSave+" vs "+afterSave);return;
   }
   Next();return;
  }
  if(s=="wrongline"||s=="localtest"){
   Control(dt,Vector2.zero,Vector2.zero,false,false);
   if(elapsed>.84f&&lineLatched==(s=="localtest")&&phoneCard19.gameObject.activeSelf==lineLatched&&ring19==0)Next();return;
  }
  if(s=="gesperrt04"||s=="pumpeNull"){
    Control(dt,Vector2.zero,Vector2.zero,false,false);
    if(resetTime19>0||elapsed<.23f)return;
    if(input19>=0||level19[0]!=10||level19[1]!=0||level19[2]!=0||s=="gesperrt04"&&hatchOpen)Debug.LogError("Interlock/reset failed");
    Next();return;
  }
  if(s=="mangelstill"||s=="ladestill"){
   Control(dt,Vector2.zero,Vector2.zero,false,false);
   if(arc24==0&&!drawerBusy24)Next();return;
  }
  if(s=="saumtest"){
   if(found24&&hem24==2&&stamp24.gameObject.activeSelf)Next();return;
  }
  if(s=="fluss"||s=="waage"){
   Control(dt,Vector2.zero,Vector2.zero,false,false);
   if(s=="waage"?balanced19:transfer19<=0&&input19<0)Next();return;
  }
  if(s=="rejected"||s=="exposed"||s=="cleared"){
   Control(dt,Vector2.zero,Vector2.zero,false,false);
   if(s=="rejected"?elapsed>.4f&&leftStop==0&&rightStop==0&&reveal==0:s=="exposed"?reveal==1:opening==1)Next();
   return;
  }
  if(s=="blick"){
   float prior=pass19;
   Control(dt,Vector2.zero,Vector2.zero,false,false);
   if(prior<4.508f&&pass19>=4.508f)Shot19(folder+"/Schatten.png");
   if(crossed&&pass19==0)Next();return;
  }
  if(s=="align"){comparing=true;Control(dt,Vector2.zero,new Vector2(Mathf.DeltaAngle(yaw,80),Mathf.DeltaAngle(4,pitch)),true,false);if(aligned){Next();}return;}
  if(s=="settings"){
   if(page=="Title"){Choose(1);return;}
   if(elapsed>.75f){Shot19(folder+"/settings.png");Next();}return;
  }
  if(s=="start"&&page=="Settings"){Open(back);return;}
  if(s=="reject"||s=="tagsWait26"){
   Control(dt,Vector2.zero,Vector2.zero,false,false);
   if(s=="reject"&&elapsed>.34f&&elapsed-dt<=.34f)Shot19(folder+"/rejectHandle26.png");
   if(!TransportBusy26&&!releasedH)Next();
   return;
  }
  if(s=="watch"){
   if(patrolTime>4&&patrolTime<=4+dt)Shot19(folder+"/guard.png");
   bool challenge=folder.EndsWith("caught");
   Control(dt,challenge&&patrolTime>4.1f?Vector2.up:Vector2.zero,Vector2.zero,false,false);
   if(releasedH&&patrolTime==0&&blackout==0&&carriers==13&&unlockedH&&lineLatched&&assigned)Next();return;
  }
  if(s=="echo"||s=="filing"||s=="venting"){
   Control(dt,Vector2.zero,Vector2.zero,false,false);
   if(s=="echo"?shadowSteps==3&&echo>4:s=="filing"?fileTime==1:gateTime==1){
    Shot19(folder+"/"+s+".png");Next();
   }
   return;
  }
  if(s=="start"){
   if(elapsed<1.6f)return;
   if(proof24&&flicker&&!reduced19&&elapsed<5.29f){
    if(sinceSpark25>=.045f&&sinceSpark25-dt<.045f){
     Shot19(folder+"/lichtAus25.png");Debug.Log("FB25 title dip "+Dip25(sinceSpark25)+" sound="+lampNoise25.isPlaying);
    }
    return;
   }
   if(!shotTitle){Debug.Log("Menu peak="+meter.peak+" samples="+score.timeSamples);meter.peak=0;Shot19(folder+"/menu.png");shotTitle=true;return;}
   Control(0,Vector2.zero,Vector2.zero,false,false,false,true);Shot19(folder+"/controls.png");Next();return;
  }
  if(s=="english"){
   if(elapsed<=dt){ttl=0;pending.Clear();}if(elapsed<.08f)Say("The watch officer kept the only surviving copy of the attendance register in the ventilation chamber behind the return line.");
   TypeLog(dt,true);
   if(elapsed>.28f){Shot19(folder+"/english.png");Next();}return;
  }
  if(s=="long"){
   if(elapsed<=dt){ttl=0;pending.Clear();}if(elapsed<.08f)Say("Hinter der RÃƒÂ¼ckluftleitung hÃƒÂ¶re ich Schritte. Die TÃƒÂ¼r zum Raum 13 war doch seit der SchlieÃƒÅ¸ung im November 1991 versiegelt.");
   TypeLog(dt,true);
   if(elapsed>.28f){Shot19(folder+"/long.png");Next();}return;
  }
  if(s=="caption"){
   if(elapsed<=dt){ttl=0;visible=0;pending.Clear();}
   if(ttl<=0||caption!="The cabinet stood north of the maintenance door.")Say("The cabinet stood north of the maintenance door.");
   TypeLog(dt,false);
   if(elapsed>.53f&&!shotCaption){Shot19(folder+"/captionTyping.png");shotCaption=true;}
   if(elapsed>.64f){
    Shot19(folder+"/caption.png");
    TypeLog(0,true);
    if(visible!=caption.Length)Debug.LogError("Skip failed");
    if(pending.Count!=0||visible==0)Debug.LogError("Repeated caption failed");else Debug.Log("FB19 single caption including repeat and skip");
    Next();
   }
   return;
  }
  if(s=="pause"){
   if(page==""){
    var e=eye;var f=cam.transform.forward;
    Shot19(folder+"/prePause.png");
    Control(dt,Vector2.zero,Vector2.zero,false,false,true);
    Shot19(folder+"/pause25.png");
    ChoosePause25(2);Shot19(folder+"/regler25.png");
    Control(dt,Vector2.zero,Vector2.zero,false,false,true);
    if(page!="Pause")Debug.LogError("FB25 settings back failed");
    ChoosePause25(0);
    if(page!=""||V.Distance(e,eye)>.002f||V.Angle(f,cam.transform.forward)>.1f)Debug.LogError("FB25 resume pose failed");
    else Debug.Log("FB25 pause, settings, resume view passed");
    Control(dt,Vector2.zero,Vector2.zero,false,false,true);return;
   }
   if(page=="Pause"&&elapsed>.3f){Control(dt,Vector2.zero,Vector2.zero,false,false,true);if(page=="")Next();}
   return;
  }
  if(page=="Zahl22"){
   Control(dt,Vector2.zero,Vector2.zero,false,false);
   if(dialT26<.71f)return;
   if(count22==0&&dialT26<.84f){
    if(dialT26-dt<.71f){
     Shot19(folder+"/zahl00.png");
     Dial22(-1);if(count22!=19)Debug.LogError("FB26 dial underflow failed");
     Dial22(1);
    }
    return;
   }
   int step=Mathf.FloorToInt((dialT26-.84f)/.212f);
   if(count22<Mathf.Min(11,step+1)){Dial22(1);return;}
   if(count22==11&&!rejected24&&step>=11){
    Control(dt,Vector2.zero,Vector2.zero,true,false);
    if(!rejected24||Unlatched24(4))Debug.LogError("FB26 wrong count failed");
    Shot19(folder+"/zahlFalsch24.png");return;
   }
   if(rejected24&&step>=14){Dial22(1);return;}
   if(count22==12&&step>=16){
    for(int j=0;j<2;j++)if(Quaternion.Angle(wheels26[j].localRotation,Quaternion.Euler(-36*(j+1),0,0))>.12f)Debug.LogError("FB26 dial pose failed");
    Shot19(folder+"/zahl12.png");
    Control(dt,Vector2.zero,Vector2.zero,true,false);
    if(page!="Auszug22"||(records22&2)==0)Debug.LogError("FB26 right count failed");
   }
   return;
  }
  if(s=="retry22"){
   if(page=="Wache22"){
     if(shot22<.7f&&shot22+dt>=.7f)Still19(folder+"/guard22.png",1280);
     if(shot22<.35f&&shot22+dt>=.35f)Still19(folder+"/tritt24.png",1280);
     if(shot22<1.278f&&shot22+dt>=1.278f)Still19(folder+"/wendung24.png",1280);
    }
   bool retry=page=="Verloren";
   if(retry&&defeat26<2.11f){
    float prev=defeat26;
    Control(dt,Vector2.zero,Vector2.zero,false,false);
    if(prev<.49f&&defeat26>=.49f)Shot19(folder+"/verlorenFade.png");
    if(prev<1.88f&&defeat26>=1.88f)Shot19(folder+"/verloren.png");
    return;
   }
   Control(dt,Vector2.zero,Vector2.zero,false,false,false,true);
   if(retry&&page==""&&records22==7)Next();return;
  }
  if(s=="TorB22"&&page=="TorB22"){Control(dt,Vector2.zero,Vector2.zero,false,false,false,true);if(stair22)Next();return;}
  if(s=="finish"){if(page=="End"&&elapsed>.5f&&elapsed<=.5f+dt)Shot19(folder+"/ending.png");if(page!="End"||elapsed<1)return;Debug.Log("Before reset splashes="+splashes+" boot events="+boots+" peak dip="+maxDip);Control(dt,Vector2.zero,Vector2.zero,false,false,false,true);if(!stair22&&records22==0&&count22==0&&exit22.gameObject.activeSelf&&false22.gameObject.activeSelf&&!guard22.gameObject.activeSelf&&!hasPlug&&carriers==0&&!slipRead&&!carbonRead&&!assigned&&!lineLatched&&!releasedH&&!unlockedH&&jackH==-1&&shelfH.position==V.zero&&drawerH.position==V.zero&&!acquired&&!uvOn&&phase==0&&locker.position==V.zero&&panel.position==V.zero&&!collected&&fileRack.position==V.zero&&shutter.position==V.zero&&contacts==0&&opening==0&&ride==0&&reveal==0&&!copy&&liftScreen.position==screenHome&&car.position==V.zero)Next();return;}
  if(s=="cancel"&&page=="Carbon"){
   Control(dt,Vector2.zero,Vector2.zero,false,false,true);if(page=="")Next();return;
  }
  if(page=="End"&&s=="walk"){Next();return;}
  if(InBook26){
   bool list=page=="Liste22";
   float b=book24;
   bool retreat=withdraw26>0;
   Control(dt,Vector2.zero,Vector2.zero,false,false);
   if(!InBook26){
    if(!list&&(!collected||ledger26.gameObject.activeSelf)||V.Distance(cam.transform.localPosition,oldEye24)>.004f)Debug.LogError("FB26 book close failed");
    Debug.Log("FB26 "+s+" open, turn, read and return");
    Next();return;
   }
   void Frame(float at,string id){
    if(b>=at||book24<at)return;
    DrawHands19(0);Still19(folder+"/"+(list?"":"unten")+id+".png",1440);
   }
   Frame(.746f,"buch24");Frame(1.397f,"vorsatz26");Frame(1.853f,"blatt24");Frame(2.449f,"offen24");
   if(!retreat&&!BookTurning24){
    Shot19(folder+"/doc"+page+".png");
    copyPage26=true;Shot19(folder+"/copy"+page+".png");copyPage26=false;
    Control(dt,Vector2.zero,Vector2.zero,true,false);
   }
   return;
  }
  if(page=="Auszug22"&&drawerBusy24){
   Control(dt,Vector2.zero,Vector2.zero,false,false);
   if(!drawerBusy24){Still19(folder+"/lade24.png",1440);Shot19(folder+"/doc"+page+".png");}
   return;
  }
  if(page!=""){
   if(TouchPage26){
    Control(dt,Vector2.zero,Vector2.zero,false,false);
    if(!TouchPage26){
     Shot19(folder+"/doc"+page+".png");
     if(proof24&&page=="Photo"){photoFocus25=1;Shot19(folder+"/nahFoto25.png");photoFocus25=0;}
    }
    return;
   }
   if(elapsed>.55f){Control(dt,Vector2.zero,Vector2.zero,true,false);Next();}return;
  }
  if(page=="End"&&s=="walk"){Next();return;}
  if(s=="Prueflampe"&&elapsed<=dt){ToggleUV();if(uvOn||acquired)Debug.LogError("Early UV");}
  if(s=="lichttest"){torch=true;Control(dt,Vector2.zero,Vector2.zero,false,false);if(elapsed>.72f){Shot19(folder+"/Licht.png");Next();}return;}
  if(s=="wake"){
   float before=wake;Control(dt,Vector2.zero,Vector2.zero,false,false);
   if(before<1.817f&&wake>=1.817f)Shot19(folder+"/eyes.png");
   if(before<2.147f&&wake>=2.147f)Shot19(folder+"/closedeyes.png");
   if(before<2.61f&&wake>=2.61f)Shot19(folder+"/reopeneyes.png");
   if(before<3.12f&&wake>=3.12f)Shot19(folder+"/push.png");
   if(before<3.48f&&wake>=3.48f)Shot19(folder+"/rise.png");
   if(wake>=5)Next();return;
  }
  if(s=="rail"){Control(dt,Vector2.zero,Vector2.zero,false,false);if(phase==2)Next();return;}
  if(s=="#rejected"&&phase!=0)Debug.LogError("Incorrect selector accepted");
  if(s=="eingerastet"){
    Control(dt,Vector2.zero,Vector2.zero,false,false);
    if(elapsed>.94f&&activeBin19<0&&!drawerOpen19&&drawerH.position.x==0)Next();
    return;
  }
  if(s=="bandfest"){
    Control(dt,Vector2.zero,Vector2.zero,false,false);
    if(elapsed>.84f&&pin19<0&&!bookOpen19&&shelfH.position.z==0){
      if(bookPins19[2].localRotation!=Quaternion.identity)Debug.LogError("Band reset failed");
      Next();
    }
    return;
  }
  if(s=="slide1"||s=="slide2"){Control(dt,Vector2.zero,Vector2.zero,false,false);if(s=="slide1"?shelfH.position.z>1.86f:drawerH.position.x>1.72f)Next();return;}
  bool walk=s=="walk";V delta=p-eye;if(walk)delta.y=0;
  if(walk&&delta.magnitude<.075f){Next();return;}
  var rot=s.StartsWith("#spawn")?new V(2,-17,0):Quaternion.LookRotation(delta).eulerAngles;
  Vector2 look=new Vector2(Mathf.DeltaAngle(yaw,rot.y),-Mathf.DeltaAngle(pitch,rot.x));
  if(s=="auf26"){
   var leaf=System.Array.Find(leaves,a=>Mathf.Abs(a.transform.position.x-p.x)<.24f&&Mathf.Abs(a.Station26-p.z)<.55f);
   bool hit=leaf&&facing==leaf&&!leaf.Busy&&!leaf.open&&elapsed>.21f;
   Control(dt,Vector2.zero,look,hit,hit);
   if(elapsed>=.426f&&elapsed-dt<.426f)Shot19(folder+"/griff"+(p.x>0?"R":"L")+Mathf.RoundToInt(p.z)+".png");
   if(leaf&&leaf.open&&!leaf.Busy)Next();
   return;
  }
  if(s=="shutStore"||s=="openStore"){
   bool desired=s=="openStore";
   bool useDoor=facing&&!facing.Busy&&facing.open!=desired&&elapsed>.21f;
   Control(dt,Vector2.zero,look,useDoor,useDoor);
   if(elapsed>.27f&&System.Array.Exists(leaves,t=>t.transform.position.x>0&&t.transform.position.z<6&&t.open==desired&&!t.Busy))Next();
   return;
  }
  if(s.StartsWith("#")){
   cam.transform.localPosition=V.up*(s.StartsWith("#low")?.73f:1.59f);
   if(s=="#before"&&uvOn)ToggleUV();
   torch=s.EndsWith("Lit")||s=="#sign"||s=="#frame"||s=="#wood"||s=="#tag"||s=="#surface"||s=="#switch"||s=="#relief";
   clean=true;Control(dt,Vector2.zero,look,false,false);
   if(s=="#before"&&elapsed>=.2f&&elapsed-dt<.2f&&!photoDot25){
    photoDot25=true;clean=false;Shot19(folder+"/frei25.png");clean=true;
    Debug.Log("FB25 free reticle target="+target+" active="+(Prompt()!=""));
   }
   if(s=="#bucketLit"&&clock-nextDrop<.58f&&elapsed<4)return;
   if(s=="#splashLit"&&clock-lastFall>.33f&&elapsed<4)return;
   if(s=="#spawnBench"){
    if(elapsed<.5f)return;
    MeasureScene(1920);MeasureScene(3840);Next();return;
   }
   if(s=="#hall"||s=="#chamber"||s=="#watch"||s=="#book"||s=="#selectors"){
    if(elapsed<.2f){sampleStart=Time.realtimeSinceStartup;sampleFrames=0;return;}
    sampleFrames++;if(elapsed<1.4f)return;
    Debug.Log("View "+s+" "+Screen.width+"x"+Screen.height+" FPS "+sampleFrames/(Time.realtimeSinceStartup-sampleStart)+" score "+ambient.volume);
    CaptureUHD(s.Substring(1));
   }
   if(elapsed>.25f){if(!fast19&&(s=="#dispatch"||s=="#phone"||s=="#utility"))CaptureUHD(s.Substring(1));Shot19(folder+"/"+s.Substring(1)+".png");route.Dequeue();elapsed=0;}return;
  }
  clean=moving!=null;
  if(s=="block04"){
   bool pull=!moving&&target=="Hatch"&&elapsed>.15f;
   Control(dt,Vector2.zero,look,pull,pull);
   if(elapsed>.72f&&moving==door&&slide==0){Debug.Log("Occupied 04 remained open");Next();}
   return;
  }
  if(s.StartsWith("shut")||s.StartsWith("again")){
   bool first=s.EndsWith("04"),shut=s.StartsWith("shut");
   if(!moving&&(first?hatchOpen:panelOpen)!=shut){
    Physics.SyncTransforms();
    V a=first?new V(1,1.25f,12):new V(5.5f,1.25f,19);
    bool hitLeaf=Physics.Raycast(a,V.right,out var obstruction,2.1f);
    if(hitLeaf!=shut)Debug.LogError("Threshold test failed "+s);
    else Debug.Log("Threshold passed "+s+" blocked="+hitLeaf);
    Next();return;
   }
   bool act=!moving&&target==(first?"Hatch":"Cover")&&elapsed>.15f;
   Control(dt,Vector2.zero,look,act,act);return;
  }
  bool use=!moving&&!walk&&target==(s=="cancel"?"Carbon":s=="early"||s=="gridBlock26"?"Catch":s=="obstruction"?"Locker":s)&&elapsed>.16f;
  if(use&&(s=="Photo"||s=="Record"||s=="Dial0"||s=="Test"||s=="Catch"||s=="Liste22")){
   if(Prompt()=="")Debug.LogError("FB25 missing use target "+s);
   else Debug.Log("FB25 red reticle "+s);
   if(s!="Dial0"&&s!="Test")Shot19(folder+"/ziel"+s+"25.png");
  }
  Control(dt,walk?Vector2.up:Vector2.zero,look,use,use);
  if(Stepping26)return;
  if(page!=""){
   if(!TouchPage26)Shot19(folder+"/doc"+page+".png");
   if(!TouchPage26&&proof24&&page=="Photo"){photoFocus25=1;Shot19(folder+"/nahFoto25.png");photoFocus25=0;}
   if(page=="TorA22")Next();return;
  }
  if(walk)return;
  if(s=="Prueflampe"&&use){LampTest19(true);if(!uvOn)Debug.LogError("Missing UV");}
  if(s=="obstruction"){if(elapsed>1.3f&&phase==1&&slide==0)Next();return;}
  if(s=="early"&&use&&phase!=0)Debug.LogError("Early latch moved");
  if(s=="Locker"?phase==2:s=="Hatch"?phase==4:s=="Catch"?phase==6:use)Next();
 }
}



