using UnityEngine;
using V2=UnityEngine.Vector2;

public partial class Survey {
 Texture2D washInk19,pointer19,sightFree19;
 Texture2D[] emblems19,titleMarks26;
 // Brush hairs follow their own traces across the wash. Each end has a broken edge.
 Texture2D Brush19(int seed=145){
  const int w=754,h=156;
  var p=new Color32[w*h];
  var rng=new System.Random(seed);
  float R()=>(float)rng.NextDouble();
  for(int j=0;j<780;j++){
   float y0=(R()+R()+R())/3;
   float start=R()*.31f+Mathf.Abs(y0-.5f)*.12f;
   float end=.632f+R()*.35f,delta=R()*.06f-.03f,phi=R()*6.28f;
   float op=.014f+.095f*R();
   for(int x=(int)(start*w);x<end*w;x++){
    float t=x/(float)w;
    int y=(int)((y0+(t-.5f)*delta+.004f*Mathf.Sin(6.6f*t+phi))*h);
    if(y<0||y>=h)continue;
    int k=x+w*y;
    float fade=Mathf.Clamp01((t-start)*16)*Mathf.Clamp01((end-t)*13);
    float amount=op*fade*(.78f+.46f*R());
    p[k]=new Color32(255,255,255,(byte)Mathf.Min(255,p[k].a+Mathf.RoundToInt((255-p[k].a)*amount)));
   }
  }
  var tex=new Texture2D(w,h,TextureFormat.RGBA32,true);tex.name="Lasur";tex.wrapMode=TextureWrapMode.Clamp;tex.filterMode=FilterMode.Trilinear;
  tex.SetPixels32(p);tex.Apply(true,true);return tex;
 }
 static Texture2D DrawMark19(int kind){
  const int w=96;
  var p=new Color32[w*w];
  float S(float x,float y,float a,float b,float c,float d){
   x-=a;y-=b;c-=a;d-=b;
   var k=Mathf.Clamp01((x*c+y*d)/(c*c+d*d+.0000001f));
   return Mathf.Sqrt((x-k*c)*(x-k*c)+(y-k*d)*(y-k*d));
  }
  for(int j=0;j<w;j++)for(int i=0;i<w;i++){
   float x=(i+.5f)/4,y=(j+.5f)/4;
   float a=x-12,b=y-12,r=Mathf.Sqrt(a*a+b*b);
   bool ink=false,outline=false;
   switch(kind){
    case 0:ink=x>=6&&x<=20&&Mathf.Abs(b)<(20-x)*.66f;break;
    case 1:ink=r>=5.25f&&r<(Mathf.Sin(Mathf.Atan2(a,b)*9)>.26f?11.3f:8.32f);break;
    case 2:
     for(int k=-1;k<=1;k++){
       float y0=12+7*k,x0=k<0?16:k==0?7:14;
       ink|=S(x,y,2,y0,22,y0)<.94f||S(x,y,x0,y0-1.82f,x0,y0+1.82f)<1.78f;
     }break;
    case 3:
     ink=S(x,y,5,2,5,22)<1.16f||S(x,y,5,2,16,2)<1.16f||S(x,y,5,22,16,22)<1.16f||S(x,y,16,2,16,7)<1.18f||S(x,y,16,17,16,22)<1.18f;
     ink|=S(x,y,9,12,22,12)<1.08f||S(x,y,18,8,22,12)<1.15f||S(x,y,18,16,22,12)<1.15f;break;
    case 4:
     // Tip at (2,2) from the upper left. The displayed offset equals that hot spot.
     y=24-y;
     float bed=S(x,y,2,2,3,18);
     float edge=S(x,y,2,2,14,13);
     outline=bed<1||edge<1||S(x,y,3,18,7,14)<1.15f||S(x,y,10,13,14,13)<1.14f||S(x,y,8,11.6f,12.45f,20)<2.32f;
     ink=x>=2+.058f*(y-2)&&y>=2+.92f*(x-2)&&y<=Mathf.Max(13,21-x)&&x<14;
     ink|=S(x,y,8,11.6f,12.4f,19.85f)<1.24f;break;
    case 7:
     ink=x>2&&x<22&&y>2&&y<22&&x+y<41&&!(x>6&&x<18&&y>3.7f&&y<10)&&!(x>6&&x<17&&y>15&&y<22);
     ink|=x>13&&x<15&&y>16&&y<21;break;
    case 8:
     float d=Mathf.Abs(a);
     ink=d<11&&(Mathf.Abs(y-4-d*.25f)<.81f||Mathf.Abs(y-17-d*.25f)<.85f||d>9.6f&&y>6&&y<20||d<.8f&&y>4&&y<17);
     ink|=S(x,y,16,15,16,12)<.84f;break;
    // Small period office marks: file leaf, bakelite dial, door and ledger ribbon.
    case 10:
    case 15:
     ink=S(x,y,6,4,17,4)<.92f||S(x,y,6,4,6,20)<1.05f||S(x,y,6,20,14,20)<.97f||
         S(x,y,14,20,18,16)<.92f||S(x,y,18,16,18,4)<.92f||S(x,y,14,20,14,16)<.73f||S(x,y,14,16,18,16)<.73f;
     ink|=S(x,y,9,13,14,13)<.61f||S(x,y,9,10,15,10)<.68f;
     if(kind==15)ink|=S(x,y,9,7,12,5)<.92f||S(x,y,12,5,16,9)<.92f;
     break;
    case 11:
     ink=r>6.6f&&r<8.6f+.42f*Mathf.Cos(15*Mathf.Atan2(b,a));
     ink|=r>2.7f&&r<4.2f||S(x,y,12,12,14.4f,17.1f)<.91f;
     break;
    case 12:
     ink=S(x,y,4,4,20,4)<1.04f||S(x,y,6,4,6,19)<1.01f||S(x,y,6,19,18,19)<.95f||
         S(x,y,18,19,18,4)<.99f||S(x,y,15,11,13,11)<.98f||S(x,y,9,14,15,14)<.63f||
         S(x,y,9,8,15,8)<.58f;break;
    case 13:
     ink=S(x,y,7,4,7,20)<.98f||S(x,y,7,20,17,20)<.95f||S(x,y,17,20,17,4)<.92f||
         S(x,y,7,4,12,8)<.95f||S(x,y,12,8,17,4)<.91f||S(x,y,9,17,15,17)<.68f;break;
    case 14:
     ink=S(x,y,6,4,17,4)<.99f||S(x,y,6,4,6,20)<1.25f||S(x,y,6,20,17,20)<.96f||
         S(x,y,17,20,17,4)<.94f||S(x,y,9,16,14,16)<.62f||S(x,y,9,12,14,12)<.62f;break;
    case 16:
     ink=(x>=8&&x<18&&y>5+(x-8)*.70f&&y<19-(x-8)*.70f)||r>8.5f&&r<9.6f&&x<11;break;
    case 17:
     ink=S(x,y,4,4,20,4)<.9f||S(x,y,5,4,5,17)<1.02f||S(x,y,19,4,19,17)<1.02f||
       S(x,y,4,17,20,17)<.89f||S(x,y,3,20,21,20)<1||S(x,y,9,10,15,10)<.89f||
       S(x,y,9,13,16,13)<.63f;break;
    case 18:
     ink=S(x,y,4,18,4,6)<.92f||S(x,y,4,6,20,6)<.92f||S(x,y,20,6,20,18)<.92f||
       S(x,y,3,18,21,18)<.94f||S(x,y,8,14,16,14)<.72f||S(x,y,9,10,15,10)<.76f;break;
    case 9:
     ink=S(x,y,5,5,19,19)<1.87f||S(x,y,5,19,19,5)<1.87f;break;
    default:
     ink=r<2.11f;outline=r<2.836f;break;
   }
   int stamp=(i*1117+j*571+kind*293+(i*j)*47)&127;
   byte solid=(byte)(kind>=10&&kind<=18?(stamp<9?111:200+stamp%56):255);
   p[i+w*j]=ink?new Color32(255,255,255,solid):outline?new Color32(9,8,6,215):new Color32(255,255,255,0);
  }
  var t=new Texture2D(w,w,TextureFormat.RGBA32,true);t.name="Federstrich "+kind;t.wrapMode=TextureWrapMode.Clamp;t.filterMode=FilterMode.Trilinear;
  t.SetPixels32(p);t.Apply(true,true);return t;
 }
 void ReadyInk19(){
  if(washInk19)return;
  washInk19=Brush19();emblems19=new Texture2D[4];
  for(int j=0;j<4;j++)emblems19[j]=DrawMark19(j);
  titleMarks26=new Texture2D[6];
  for(int j=0;j<titleMarks26.Length;j++)titleMarks26[j]=DrawMark19(10+j);
  pointer19=DrawMark19(4);sightFree19=DrawMark19(5);
 }
 void Tint19(Rect r,Texture t,Color c){
  var was=GUI.color;GUI.color=c;GUI.DrawTexture(r,t);GUI.color=was;
 }
 void Letterhead19(string label,float x,float y,int fontSize,float width,Color c,bool centred=false){
   var f=new GUIStyle(style){font=blackletter?blackletter:printFace,fontStyle=FontStyle.Normal,fontSize=fontSize,alignment=centred?TextAnchor.MiddleCenter:TextAnchor.MiddleLeft,wordWrap=false};
   var msg=new GUIContent(label);
   f.fontSize=Mathf.Max(15,Mathf.RoundToInt(f.fontSize*Mathf.Min(1,width/f.CalcSize(msg).x)));
   f.normal.textColor=c;
   GUI.Label(new Rect(centred?x-width*.5f:x,y-fontSize*.86f,width+3,fontSize*1.72f),msg,f);
 }
 bool Pointing19=>page=="Title"||page=="Pause"||page=="Settings"||page=="End"||page=="Verloren"||page=="TorA22"||page=="TorB22"||page=="Zahl22"||page=="Plan"&&aligned;
 void Focus19(){

  Cursor.lockState=page==""&&!running?CursorLockMode.Locked:CursorLockMode.None;
  SyncPointer27();
 }
 void AimDot19(){
  if(!running && Cursor.lockState!=CursorLockMode.Locked)return;
  ReadyInk19();
  bool waterLocked=target.StartsWith("Druck")&&target!="Druckblatt"||target=="Rueckstellen";
  bool use=!comparing&&!moving&&!ascending&&!(waterLocked&&(balanced19||transfer19>0||resetTime19>0))&&
      !(target=="Test"&&stroke>0)&&!string.IsNullOrEmpty(Prompt());
  Tint19(new Rect(628,348,24,24),sightFree19,use?new Color(1,.104f,.069f):Color.white);
 }
 void Pointer19(){
  if(Cursor.lockState==CursorLockMode.Locked||!Pointing19||Event.current.type!=EventType.Repaint||
     (!running&&!menuPointerInside27))return;
  ReadyInk19();
  var pos=Event.current.mousePosition;
  if(pos.x<0||pos.y<0||pos.x>=Screen.width||pos.y>=Screen.height)return;
  Tint19(new Rect(pos.x-2.5f,pos.y-2.5f,30,30),pointer19,new Color(1,.917f,.703f,.99f));
 }
}
