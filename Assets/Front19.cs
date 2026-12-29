using UnityEngine;
using V=UnityEngine.Vector3;

public partial class Survey{
 public Font blackletter;
 public Material frakturInk;
 bool newConfirm19;
 readonly float[] titleFocus27=new float[6];
 bool titleFocusReady27;
 int titleMouseRow27=-1;
 float titleHoverTick27=-1;
 void TitleHoverSound27(){
  if(running||Time.unscaledTime-titleHoverTick27<.045f)return;
  titleHoverTick27=Time.unscaledTime;MenuKey27(false);
 }
 float titleExitAt27=-1;
 bool quitProof27,quitDipProof27;
 int titleDarkFrame27=-1;
 float TitleRow27(int row)=>newConfirm19?393+row*51:354+row*49+(row==0?0:9);
 Rect TitleHit27(int row)=>new Rect(79,TitleRow27(row)-23,346,46);
 static float TitleFocusWeight27(float from,int active,float dt,bool reduced)=>
  reduced?active:Mathf.MoveTowards(from,active,dt/.14f);
 void DrawTitleFocus27(int action){
  if(Event.current.type!=EventType.Repaint)return;
  bool snap=!titleFocusReady27||reduced19;
  for(int j=0;j<titleFocus27.Length;j++)
   titleFocus27[j]=TitleFocusWeight27(titleFocus27[j],j==action?1:0,Time.unscaledDeltaTime,snap);
  titleFocusReady27=true;
 }
 void BeginTitleExit27(){
  if(titleExitAt27>=0)return;
  if(page!="Title")Open("Title");
  titleExitAt27=Time.realtimeSinceStartup;
  quitProof27=running&&System.Array.IndexOf(System.Environment.GetCommandLineArgs(),"-quitProof27")>=0;
  if(lampNoise25&&lampNoise25.isPlaying)lampNoise25.Stop();
  if(quitProof27){
   flicker=true;reduced19=false;
   Shot19(folder+"/exitLit.png");
   titleExitAt27=Time.realtimeSinceStartup;
  }
 }
 bool TitleExit27(){
  if(titleExitAt27<0)return false;
  float elapsed=Time.realtimeSinceStartup-titleExitAt27;
  float pulse=reduced19||!flicker?0:.24f;
  bool off=elapsed>=pulse;
  Shader.SetGlobalFloat("_TitelFlackern",off?1:Dip25(elapsed)*2.65f);
  Shader.SetGlobalFloat("_TitelAus27",off?1:0);
  if(quitProof27&&!quitDipProof27&&!off&&elapsed>=.035f&&elapsed<=.095f){
   quitDipProof27=true;Shot19(folder+"/exitDip.png");
  }
  if(off&&titleDarkFrame27<0){
   titleDarkFrame27=Time.frameCount;
   if(quitProof27)Shot19(folder+"/exitDark.png");
  }else if(off&&Time.frameCount>titleDarkFrame27){
   if(quitProof27)Debug.Log("QA COMPLETE title lamp off before exit");
   Quit();
  }
  return true;
 }
 bool preview26;
 float previewStart26=-1;
 void OpenPreview26(){
  if(!running&&!Application.isBatchMode)preview26=true;
 }
 void UpdatePreview26(){
  if(previewStart26<0)return;
  float elapsed=Time.realtimeSinceStartup-previewStart26;
  if(elapsed>=3.2f||elapsed>=.5f&&(Input.GetKeyDown(KeyCode.Return)||Input.GetKeyDown(KeyCode.Escape)||Input.GetMouseButtonDown(0))){
   preview26=false;
   Debug.Log("FB26 preview card finished; main title ready");
  }
 }
 void DrawPreview26(){
  if(previewStart26<0&&Event.current.type==EventType.Repaint){
   previewStart26=Time.realtimeSinceStartup;
   Debug.Log("FB26 preview card shown");
  }
  Box(-4000,-4000,9280,8720,new Color(.047f,.045f,.030f));
  Wash25(true,.65f);
  var gold=new Color(.843f,.639f,.389f);
  Letterhead19("Fehlbestand",640,327,102,840,new Color(.962f,.871f,.708f),true);
  Text("Preview / Testversion",640,409,28,gold,false,true,640);
 }
 int FrontCount19=>newConfirm19?2:hasSave19?4:3;
 int MenuAction19(int i)=>newConfirm19?(i==0?4:5):hasSave19?(i==0?3:i-1):i;
 void TitlePose19(){
   if(!blackletter){cam.transform.position=new V(39.57f,1.44f,2.77f);cam.transform.rotation=Quaternion.Euler(1,-21,0);return;}
   cam.transform.SetPositionAndRotation(new V(39.762f,1.58f,3.575f),Quaternion.Euler(24.5f,9.5f,0));
   cam.fieldOfView=39;
 }
 void Word19(string label,float x,float y,int pixel,float gap,Color tint){
   style.fontSize=pixel;style.fontStyle=FontStyle.Normal;style.wordWrap=false;style.alignment=TextAnchor.UpperLeft;
   style.normal.textColor=tint;
   for(int i=0;i<label.Length;i++){
    var c=new GUIContent(label[i].ToString());
    float step=style.CalcSize(c).x;
    GUI.Label(new Rect(x,y,Mathf.Max(18,step+6),pixel*1.63f),c,style);x+=step+gap;
   }
 }
 void Front(){
  ReadyInk19();
  Wash25(false,.869f);
  var gold=new Color(.843f,.639f,.389f);
  Letterhead19("Fehlbestand",116,234,56,217,new Color(.962f,.871f,.708f));
  if(newConfirm19)Text("Den letzten Spielstand ersetzen?",117,311,23,ivory,false,false,439);
  var here=Event.current.mousePosition;
  bool moved=(here-lastMouse).sqrMagnitude>.01f;
  int first=newConfirm19||hasSave19?0:1, rows=newConfirm19?2:4;
  if(!running&&!Loading105&&Event.current.type==EventType.Repaint&&titleExitAt27<0){
   int rowUnder=-1;
   if(menuPointerInside27)for(int row=first;row<rows;row++)if(TitleHit27(row).Contains(here)){rowUnder=row;break;}
   if(rowUnder>=0&&(moved||rowUnder!=titleMouseRow27)){
    focusIndex=rowUnder-first;
    if(rowUnder!=titleMouseRow27)TitleHoverSound27();
   }
   titleMouseRow27=rowUnder;
  }
  int focus=Mathf.Clamp(focusIndex,0,rows-first-1);
  DrawTitleFocus27(MenuAction19(focus));
  for(int row=0;row<rows;row++){
   float y=TitleRow27(row);
   var place=TitleHit27(row);
   int i=row-first;
   bool enabled=i>=0;
   int action=enabled?MenuAction19(i):3;
   string label=new[]{"Neues Spiel","Einstellungen","Beenden","Fortfahren","Zurück","Neu beginnen"}[action];
   float weight=enabled?Mathf.SmoothStep(0,1,titleFocus27[action]):0;
   var inkGold=enabled?Color.Lerp(gold,new Color(.989f,.919f,.754f),weight):new Color(.49f,.411f,.313f);
   Tint19(new Rect(116,y-12,25,25),titleMarks26[action],inkGold);
   Text(label,173,y-15,23,enabled?Color.Lerp(new Color(.69f,.588f,.438f),new Color(.985f,.918f,.755f),weight):new Color(.492f,.441f,.349f),false,false,243);
   if(enabled&&titleExitAt27<0&&GUI.Button(place,"",GUIStyle.none)){Choose(action);return;}
  }
  if(saveError19!="")Text(saveError19,118,572,20,ivory);
  lastMouse=here;
 }
}
