using UnityEngine;

public partial class Survey {
 public Transform liftScreen,car;
 int contacts,hintLevel;
 bool comparing,aligned,located;
 string annotation="";
 void MarkPlan(int bay){
  if(bay!=4){annotation=bay==2?"02 ist eingetragen. Im Gerätelager hängt noch der Ausgabeschein.":"06 ist eingetragen. Die Prüfkarte hängt in der Verteilung.";return;}
  located=true;annotation="04 stand auf dem Foto. In der Planfassung C fehlt die Werkstatt.";hintLevel=0;
 }
 Transform supply,spare,blind;
 Vector3 blindHome;
 float reveal,leftAngle,rightAngle,barStroke;
 int leftStop,rightStop;
 void OperateRegler(){
  if(reveal>0)return;
  if(target=="Blind")barStroke=1; Sound(15,blind.position);
  if(target=="Supply")leftStop=(leftStop+1)%6;
  else if(target=="Spare")rightStop=(rightStop+1)%6;
  else if(leftStop==3&&rightStop==2){
   reveal=.001f;Sound(12,blind.position);Say("Drei Schalter unter der Klappe. Die Reihenfolge steht auf dem Durchschlag.");return;
  }else{
   leftStop=rightStop=0;Sound(2,blind.position);Say("Die Zeiger springen zurück. Wie viele Leitungen sind noch offen?");return;
  }
  Say("Zuluft   "+leftStop+"     /     Reserve   "+rightStop,1.3f);
 }
 Transform[] contactHandles=new Transform[3];
 Color bunkerSky;
 CameraClearFlags bunkerClear;
 void RegisterPhoto(){
  Vector3 mark=new Vector3(-1.36f,transform.position.y,11.42f);
  if(Vector3.Distance(transform.position,mark)>.72f||Mathf.Abs(Mathf.DeltaAngle(yaw,80))>12||Mathf.Abs(pitch-4)>13){
   Say("Die Fugen passen noch nicht. Der Fotograf stand am Westende der Bodenfuge.");return;
  }
  comparing=false;aligned=true;hintLevel=0;Say("Die Fuge stimmt. Hier war der Zugang zu Raum 04.");
 }
 void ContactPoses(){
  for(int i=0;i<3;i++)contactHandles[i].localRotation=Quaternion.Euler(contacts>=3-i?43:-39,0,0);
 }
 float wake,opening,ride;
 bool copy,ascending;
 Vector3 screenHome;
 void PrepareEscape(){
  screenHome=liftScreen.position;
  bunkerSky=cam.backgroundColor;bunkerClear=cam.clearFlags;
  var rack=GameObject.Find("R17 assembly").transform;
  supply=rack.Find("Supply");spare=rack.Find("Spare");blind=rack.Find("Blind");blindHome=blind.position;
  foreach(Transform t in rack)if(t.name.StartsWith("Lift")&&t.GetComponent<MeshRenderer>())contactHandles[t.name[4]-48]=t;
 }
 void ResetEscape(){
  comparing=aligned=located=false;annotation=""; cam.backgroundColor=bunkerSky;cam.clearFlags=bunkerClear;if(cam.TryGetComponent<Skybox>(out var sky)&&sky.material==dawn24)sky.material=null; leftStop=rightStop=0;leftAngle=rightAngle=120;barStroke=reveal=0;blind.position=blindHome;
  supply.localRotation=spare.localRotation=Quaternion.Euler(0,0,120);
  wake=0;wakeScrapes27=0;contacts=hintLevel=0;opening=ride=0;copy=ascending=false;
  ContactPoses();liftScreen.position=screenHome;car.position=Vector3.zero;PoseLift25(0);
  cam.transform.localPosition=Vector3.up*.15f;
 }
 bool Wake(float dt){
  if(wake>=5)return false;
  float before=wake;
  float speed=before<1.29f?1:before<2.34f?.56f:before<grasp27?.62f:.72f;
  wake=Mathf.Min(5,wake+dt*speed);
  clock+=dt;
  {
   bool Cross(float t)=>before<t&&wake>=t;
   if(Cross(1.68f))Sound(7,new Vector3(1.42f,1.3f,9.3f));
   if(Cross(dragFirst27)||Cross(dragSecond27)){
    WakeLampPose27(out Vector3 contact,out _);
    Foley26("Griff",contact,wakeScrapes27==0?.23f:.30f);
    wakeScrapes27++;
    if(running)Debug.Log("FB27 intro scrape "+wakeScrapes27);
   }
   if(Cross(grasp27))Foley26("Griff",eye,.28f);
   if(Cross(3.43f))Foley26("Griff",transform.TransformPoint(-.20f,.02f,.27f),.29f);
  }
  float Ease(float from,float to)=>Mathf.SmoothStep(0,1,Mathf.InverseLerp(from,to,wake));
  float lift=Ease(3.16f,3.84f),kneel=Ease(3.67f,4.32f),stand=Ease(4.10f,5);
  float y=.192f+.399f*lift+.308f*kneel+.691f*stand;
  float tilt=12+27*lift-13*kneel+(pitch-26)*stand;
  float roll=-12*(1-Ease(1.67f,3.45f))+3*(kneel-stand);
  float lean=.043f*(lift-kneel);
  if(!reduced19){
   float unsteady=Ease(1.29f,1.74f)*(1-Ease(2.17f,2.77f));
   roll+=2.9f*Mathf.Sin(3.1f*clock)*unsteady;
   tilt+=3.1f*Mathf.Sin(2.65f*clock+.35f)*unsteady;
   lean+=.018f*Mathf.Sin(3.1f*clock+.4f)*unsteady;
  }
  if(reduced19){y=Mathf.Lerp(.192f,1.59f,Ease(3.16f,5));tilt=Mathf.Lerp(12,pitch,stand);lean=roll=0;}
  cam.transform.localPosition=new Vector3(lean,y,lean*.54f);
  cam.transform.localRotation=Quaternion.Euler(tilt,0,roll);
  if(wake>=5){
   RequestStand();
   torch=true;drawn19=1;raise=1;
   nextDrop=clock+.28f;
   Say("Wo bin ich?",1.65f);
   if(powerTime<0)Say("Ich muss den Lichtschalter finden.",4);
  }
  return true;
 }
 bool WakeTorch27=>page==""&&wake<5;
 int wakeScrapes27;
 const float dragFirst27=2.40f,dragSecond27=2.76f,grasp27=3.06f;
 float WakeDrag27=>.43f*TakeLamp27(wake,dragFirst27,2.60f)+.57f*TakeLamp27(wake,dragSecond27,3.01f);
 float WakeRegrip27=>TakeLamp27(wake,2.58f,2.68f)*(1-TakeLamp27(wake,2.69f,dragSecond27));
 static float TakeLamp27(float t,float from,float to)=>Mathf.SmoothStep(0,1,Mathf.InverseLerp(from,to,t));
 void WakeLampPose27(out Vector3 position,out Quaternion rotation){
  var space=cam.transform;
  var floor=transform.TransformPoint(.155f,.055f,.51f);
  var close=transform.TransformPoint(.269f,.055f,.345f);
  var brace=transform.TransformPoint(.27f,.117f,.35f);
  float drag=WakeDrag27,grip=TakeLamp27(wake,grasp27,3.25f);
  float lift=TakeLamp27(wake,3.79f,4.76f);
  position=Vector3.Lerp(Vector3.Lerp(Vector3.Lerp(floor,close,drag),brace,grip),space.TransformPoint(.208f,-.143f,.421f),lift);
  // Turn it against the floor before curling the wrist into the final grip.
  var floorTurn=transform.rotation*Quaternion.Euler(Mathf.Lerp(9,0,drag),Mathf.Lerp(-136,-24,drag),0);
  var braced=Quaternion.Slerp(floorTurn,transform.rotation*Quaternion.Euler(5,-16,11),grip);
  rotation=Quaternion.Slerp(braced,space.rotation*Quaternion.Euler(-2,-8,24),lift);
 }
 float Eyelid(){
  if(wake<1.27f)return 1;
  if(reduced19)return 1-Mathf.SmoothStep(0,1,(wake-1.27f)/.94f);
  float first=1-Mathf.SmoothStep(0,1,(wake-1.27f)/.53f);
  float blink=Mathf.SmoothStep(0,1,(wake-1.86f)/.115f)*(1-Mathf.SmoothStep(0,1,(wake-1.99f)/.213f));
  return Mathf.Max(first,blink);
 }
 void LiftContact(int n){if(shelfH&&!releasedH){Say("Freigabe fehlt. Zur Meldestelle am Treppenfuß.");return;}
  if(contacts==3||reveal<1)return;
  if(!copy){Say("Drei offene Kontakte. Das Prüfblatt fehlt in seiner Klammer.");return;}
  int expected=contacts==0?2:contacts==1?1:0;
  Sound(15,eye);
  if(n!=expected){if(running)Debug.Log("Trip reset");contacts=0;ContactPoses();Say("Der Bügel ist gefallen. Alle drei Kontakte sind zurückgesprungen.");return;}
  contacts++;if(contacts==3)Sound(3,liftScreen.position);ContactPoses();hintLevel=0;
  Say(contacts==1?"Die Kupplung greift in die Trommel.":contacts==2?"Der Motor hält die Last.":"Die Bremse ist frei. Hinter der Verkleidung bewegt sich etwas.");
 }
 public Material dawn24;
 void SetUpperSky23(float height){
  if(dawn24){
   if(!cam.TryGetComponent<Skybox>(out var sky))sky=cam.gameObject.AddComponent<Skybox>();
   sky.material=dawn24;cam.clearFlags=CameraClearFlags.Skybox;return;
  }
  cam.clearFlags=CameraClearFlags.SolidColor;
  cam.backgroundColor=Color.Lerp(bunkerSky,new Color(.56f,.65f,.67f),(height-5)/3);
 }
 bool MoveLift(float dt){
  leftAngle=Mathf.MoveTowards(leftAngle,120-48*leftStop,dt*365);
  rightAngle=Mathf.MoveTowards(rightAngle,120-48*rightStop,dt*365);
  supply.localRotation=Quaternion.Euler(0,0,leftAngle);spare.localRotation=Quaternion.Euler(0,0,rightAngle);
  if(barStroke>0){ barStroke=Mathf.Max(0,barStroke-dt*3); blind.position=blindHome-Vector3.forward*(.054f*Mathf.Sin(barStroke*Mathf.PI)); } else if(reveal>0&&reveal<1){
   reveal=Mathf.Min(1,reveal+dt);
   blind.position=blindHome-Vector3.up*.39f*Mathf.SmoothStep(0,1,reveal);
   if(reveal==1)Sound(13,blind.position);
  }
  if(contacts==3&&opening<1){
   opening=Mathf.Min(1,opening+dt*.53f);
   liftScreen.position=screenHome+Vector3.left*1.74f*Mathf.SmoothStep(0,1,opening);
  }
  
  if(ascending)Carry25(dt);
  return false;
 }
 void StartCar(){if(shelfH&&!releasedH){Say("Freigabe fehlt. Zur Meldestelle am Treppenfuß.");return;}
  if(contacts!=3||opening<1||ride>0)return;
  if(transform.position.z<26.94f||transform.position.z>28.4f||Mathf.Abs(transform.position.x-20.85f)>.66f){Say("Der Schalter ist innen im Korb.");return;}
  ascending=true;gateStop25[0].enabled=true;Sound(12,eye);Say("Der Korb fährt an.");
 }
}
