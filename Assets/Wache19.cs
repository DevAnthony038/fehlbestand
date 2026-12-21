using UnityEngine;
using V=UnityEngine.Vector3;

public partial class Survey{
 public Transform watchHead;
 bool crossed;
 float pass19,dusk19;
 void WalkGuard(float t,V p,float heading,float speed){
  if(limbs==null||limbs.Length<10)return;
  float cycle=Mathf.Repeat(t/1.16f,1);
  float hip=.849f+.025f*(.5f-.5f*Mathf.Cos(cycle*4*Mathf.PI));
  patrol.position=p+V.up*(hip-.912f);
  patrol.rotation=Quaternion.Euler(0,heading,0);
  var shadow=patrol.Find("Abdruck");
  if(shadow)shadow.localPosition=V.up*(.918f-hip);
  float turn=Mathf.DeltaAngle(heading+180,Quaternion.LookRotation(eye-watchHead.position).eulerAngles.y);
  watchHead.localRotation=Quaternion.Euler(-2,Mathf.Clamp(turn*.32f,-19,19),0);
  for(int j=0;j<2;j++){
    float u=Mathf.Repeat(cycle+j*.5f,1),k=Mathf.Clamp01(2*u-1);
    float swing=Mathf.Sin(k*Mathf.PI);
    float step=Mathf.Min(.298f,speed*.29f);
    float z=step*(u<.5f?4*u-1:Mathf.Cos(k*Mathf.PI));
    float h=hip-.115f-.088f*swing;
    float d=Mathf.Clamp(Mathf.Sqrt(z*z+h*h),.125f,.798f);
    float ang=Mathf.Atan2(-z,h)+Mathf.Acos(Mathf.Clamp((.419f*.419f+d*d-.38f*.38f)/(.838f*d),-1,1));
    float bend=Mathf.Acos(Mathf.Clamp((.419f*.419f+.38f*.38f-d*d)/(.838f*.38f),-1,1))-Mathf.PI;
    limbs[j].localRotation=Quaternion.Euler(ang*Mathf.Rad2Deg,0,0);
    limbs[j+2].localRotation=Quaternion.Euler(bend*Mathf.Rad2Deg,0,0);
    limbs[j+4].localRotation=Quaternion.Euler(-(ang+bend)*Mathf.Rad2Deg-13*swing,0,0);
    limbs[j+6].localRotation=Quaternion.Euler(-9*Mathf.Cos(2*Mathf.PI*u)-6,0,(j==0?-1:1)*2.1f);
    limbs[j+8].localRotation=Quaternion.Euler(13+3*Mathf.Cos(2*Mathf.PI*u),0,0);
  }
 }
 Fluegel westWatch26,eastWatch26;
 bool shutWest26,shutEast26;
 void ResetWatch19(){
   crossed=false;pass19=dusk19=0;shutWest26=shutEast26=false;
   foreach(var f in leaves)if(f.Station26>18.8f&&f.Station26<19.2f&&Mathf.Abs(f.transform.position.x)<2.7f){
     if(f.transform.position.x<0)westWatch26=f;else eastWatch26=f;
   }
 }
 void WatchLatch26(Fluegel leaf,bool open){
   if(!leaf||leaf.open==open||leaf.Busy)return;
   if(leaf.Use(transform.position))Foley26("Griff",leaf.handle.position,.42f);
 }
 void FirstPass19(float dt){
   if(!patrol||!watchHead||blackout>0)return;
   if(patrolTime>0){
    float u=Mathf.Clamp01(Mathf.Min(patrolTime-.88f,3.54f-patrolTime)*2.56f);
    dusk19=Mathf.MoveTowards(dusk19,u*.91f,dt*3);
    return;
   }
   dusk19=Mathf.MoveTowards(dusk19,0,dt*3);
   var p=transform.position;
   if(!crossed&&powerStage==6&&Mathf.Abs(p.x)<1.76f&&p.z>=3&&p.z<9.5f&&Vector3.Dot(cam.transform.forward,(new V(0,1.3f,19)-eye).normalized)>.82f){
    if(!westWatch26||!eastWatch26||westWatch26.Busy||eastWatch26.Busy)return;
    shutWest26=!westWatch26.open;shutEast26=!eastWatch26.open;
    if(shutWest26)WatchLatch26(westWatch26,true);
    crossed=true;pass19=.001f;
    if(running)Debug.Log("FB19 watchman enters upper corridor");
   }
   if(pass19<=0)return;
   float t=pass19+=dt;
   if(t<1.38f)dusk19=Mathf.Max(dusk19,.69f*Mathf.Clamp01(Mathf.Min(t-.14f,1.37f-t)*4));
   // He uses both latches and leaves each room as he found it.
   if(shutWest26&&t>=3.95f)WatchLatch26(westWatch26,false);
   if(shutEast26&&t>=3.68f&&t<5.12f)WatchLatch26(eastWatch26,true);
   var foot=new V(-3.17f+1.12f*(t-1.727f),0,19);
   int n=(int)(t/.58f);
   if((int)((t-dt)/.58f)!=n)Sound(23+n%4,foot);
   if(t>1.727f&&t<7.512f){
    patrol.gameObject.SetActive(true);
    WalkGuard(t-1.727f,foot,-90,1.12f);
   }else if(t>=7.512f){
    if(shutEast26)WatchLatch26(eastWatch26,false);
    patrol.gameObject.SetActive(false);pass19=0;
    if(running)Debug.Log("FB19 upper crossing clear");
   }
 }
}
