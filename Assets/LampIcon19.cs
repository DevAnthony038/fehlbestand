using UnityEngine;
using V2=UnityEngine.Vector2;

public partial class Survey{
 Texture2D penlight19,empty19,filterIcon19,mirrorIcon19,mirrorEmpty19;
 Texture2D DrawLightIcon(bool available,bool filter,bool mirror=false){
  const int w=216,h=306;
  var pixels=new Color32[w*h];int seq=0;
  // Pen strokes on a 72 x 102 drafting grid. Each stroke has a slight pressure taper.
  void Line(float x0,float y0,float x1,float y1,float thickness=1.6f,float opacity=1){
    seq++;V2 a=new V2(x0,y0)*3,b=new V2(x1,y1)*3,d=b-a;
    int xlo=Mathf.Max(0,(int)Mathf.Min(a.x,b.x)-8),xhi=Mathf.Min(w-1,(int)Mathf.Max(a.x,b.x)+8);
    int ylo=Mathf.Max(0,(int)Mathf.Min(a.y,b.y)-8),yhi=Mathf.Min(h-1,(int)Mathf.Max(a.y,b.y)+8);
    for(int y=ylo;y<=yhi;y++)for(int x=xlo;x<=xhi;x++){
     var p=new V2(x+.5f,y+.5f);
     float t=Mathf.Clamp01(V2.Dot(p-a,d)/Mathf.Max(.0001f,d.sqrMagnitude));
     float l=(p-a-t*d).magnitude;
     float r=thickness*1.52f*(.92f+.13f*Mathf.Sin(3.14f*t)+.06f*Mathf.Cos(x*.312f+y*.19f+seq));
     float a0=Mathf.Clamp01(r+.55f-l)*opacity;
     int k=x+(h-y-1)*w;
     if(a0*255>pixels[k].a)pixels[k]=new Color32(255,255,255,(byte)(a0*255));
    }
  }
  void Path(float thickness,params float[] list){
    for(int j=0;j<list.Length-2;j+=2)Line(list[j],list[j+1],list[j+2],list[j+3],thickness);
  }
  void Arc(float cx,float cy,float rx,float ry,float start,float end,float thickness=1.5f){
    int n=Mathf.Max(4,(int)(Mathf.Abs(end-start)*rx*.78f));float last=start;
    for(int i=1;i<=n;i++){
     float a=Mathf.Lerp(start,end,i/(float)n);
     Line(cx+Mathf.Cos(last)*rx,cy+Mathf.Sin(last)*ry,cx+Mathf.Cos(a)*rx,cy+Mathf.Sin(a)*ry,thickness);last=a;
    }
  }
  float pi=Mathf.PI;
  if(mirror){
    Arc(36,38,21,28,0,2*pi,2.1f);Arc(36,38,16.3f,22,0,2*pi,1.05f);
    Path(2,31,65,31,91,36,95,41,91,41,65);Line(26,38,37,22,1.2f,.81f);Line(27,46,43,23,1,.6f);
  }else{
  Arc(36,16,21,8.5f,0,2*pi,2.1f);Arc(36,16,16.3f,5.5f,0,2*pi,1.3f);
  Arc(36,15,12,3,.18f,1.79f,1);
  Path(2.1f,15,16,15,28,21,34,25,39,25,85,27,90,32,92,42,92,47,89,48,85,48,39,52,34,57,28,57,16);
  Arc(36,26,21,6,0,pi);Arc(36,21,21,6,0,pi,1);
  Arc(36,38,11.3f,3.8f,0,pi);Arc(36,41,11.3f,3.8f,0,pi,1);
  Arc(36,82,11.5f,3.5f,0,pi);Arc(36,86,11.5f,3.5f,0,pi,1);
  Path(1.3f,31,47,38,48,38,61,31,60,31,47);Line(31,53,38,54,1.2f);
  Line(28,44,28,80,1.2f);Line(45,45,45,82,1);
  for(int j=0;j<8;j++)Line(39,46+4.4f*j,45,42+4.4f*j,.93f,.88f);
  for(int j=0;j<5;j++)Line(30,65+3.1f*j,36,66+3.1f*j,.95f,.71f);
  for(int j=0;j<6;j++)Line(42+1.9f*j,35-.39f*j,46+1.65f*j,31-.63f*j,.85f,.85f);
  Arc(36,94,4,4,-.14f,pi+.15f);
  if(filter){
    for(int j=0;j<6;j++)Line(24+j*4,13.3f,28+j*4,19,.9f,.89f);
    Line(15,26,15,31,2);Line(57,26,57,31,2);
  }
  }
  if(!available){
    for(int y=0;y<h;y++)for(int x=0;x<w;x++)if((x/6+y/6)%3!=0)pixels[x+y*w]=default;
  }
  var tex=new Texture2D(w,h,TextureFormat.RGBA32,true);
  tex.name="Tusche "+(filter?"Prüflicht":"Stablampe");tex.wrapMode=TextureWrapMode.Clamp;tex.filterMode=FilterMode.Trilinear;
  tex.SetPixels32(pixels);tex.Apply(true,true);return tex;
 }
 void InkLamp19(){
   if(!penlight19){
    penlight19=DrawLightIcon(true,false);empty19=DrawLightIcon(false,true);filterIcon19=DrawLightIcon(true,true);
    mirrorIcon19=DrawLightIcon(true,false,true);mirrorEmpty19=DrawLightIcon(false,false,true);
   }
   for(int j=0;j<3;j++){
    bool isMirror=j==2,isFilter=j==1,available=isMirror?hasMirror19:!isFilter||acquired,active=isMirror?(search19||mirrorEquipped19):!search19&&(isFilter?uvOn:torch);
    float x=20+53*j,y=571;
    var pen=isMirror?(hasMirror19?mirrorIcon19:mirrorEmpty19):isFilter?(acquired?filterIcon19:empty19):penlight19;
    var orig=GUI.matrix;
    var anchor=new Vector3(x+19,y+26,0);
    GUI.matrix=orig*Matrix4x4.TRS(anchor,Quaternion.Euler(0,0,-14),Vector3.one)*Matrix4x4.Translate(-anchor);
    GUI.color=new Color(.01f,.009f,.006f,.88f);GUI.DrawTexture(new Rect(x+1.5f,y+2,38,54),pen);
    Color color=active?(isFilter?new Color(.842f,.772f,1):new Color(1,.861f,.578f)):available?new Color(.932f,.858f,.721f,.81f):new Color(.813f,.747f,.615f,.52f);
    GUI.color=color;GUI.DrawTexture(new Rect(x,y,38,54),pen);
    GUI.matrix=orig;GUI.color=Color.white;
    Text(isMirror?"3":isFilter?"F":"L",x+20,630,18,new Color(.02f,.02f,.012f,.94f),true,true,39);
    Text(isMirror?"3":isFilter?"F":"L",x+19,629,18,color,true,true,39);
    if(active)Box(x+8,655,22,1.4f,color);
   }
 }
}
