using UnityEngine;
using V=UnityEngine.Vector3;

public partial class Survey{
 public Font blackletter;
 public Material frakturInk;
 bool newConfirm19;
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
  for(int row=0;row<(newConfirm19?2:4);row++){
   float y=newConfirm19?393+row*51:354+row*49+(row==0?0:9);
   var place=new Rect(96,y-23,311,46);
   int i=row-(newConfirm19||hasSave19?0:1);
   bool enabled=i>=0;
   if(enabled&&moved&&place.Contains(here)&&!running)focusIndex=i;
   bool selected=enabled&&focusIndex==i;
   int action=enabled?MenuAction19(i):3;
   string label=new[]{"Neues Spiel","Einstellungen","Beenden","Fortfahren","Zurück","Neu beginnen"}[action];
   if(selected)Tint19(new Rect(56,y-33,339,66),washInk19,new Color(.78f,.51f,.219f,.414f));
   var inkGold=enabled?selected?new Color(1,.768f,.461f):gold:new Color(.54f,.448f,.332f);
   Tint19(new Rect(116,y-13,26,26),emblems19[newConfirm19?(row==0?3:1):row],inkGold);
   Text(label,173,y-15,23,enabled?(selected?new Color(.987f,.836f,.593f):new Color(.846f,.765f,.63f)):new Color(.556f,.496f,.393f),false,false,243);
   if(enabled&&GUI.Button(place,"",GUIStyle.none)){Choose(action);return;}
  }
  if(saveError19!="")Text(saveError19,118,572,20,ivory);
  lastMouse=here;
 }
}
