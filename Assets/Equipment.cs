using UnityEngine;
using V=UnityEngine.Vector3;

public partial class Survey{
 public Transform glove,support,otherHand,torchBody,uvTool19;
 float raise,inspect19,compression19,fold25;
 int drawn19;
 bool reduced19,crouch19;
 float duck19;
 void HandsHome(){
  raise=inspect19=compression19=fold25=0;drawn19=0;
  Relax26();dash26=0;sprintKey26=false;
  crouch19=false;duck19=0;
  motor.height=1.77f;motor.center=V.up*.895f;
  foreach(var t in new[]{glove,support,otherHand,torchBody})if(t)t.gameObject.SetActive(false);
 }
 void Crawl19(float dt){
  bool low=running?crouch19:Input.GetKey(KeyCode.LeftControl)||Input.GetKey(KeyCode.C);
  if(!low&&duck19>0){
   var p=transform.position;
   foreach(var c in Physics.OverlapCapsule(p+V.up*.69f,p+V.up*1.478f,.276f,~0,QueryTriggerInteraction.Ignore)){
    if(c!=motor&&!c.transform.IsChildOf(transform)){low=true;break;}
   }
  }
  float next=Mathf.MoveTowards(duck19,low?1:0,dt*(reduced19?8:3.26f));
  if(next==duck19)return;
  duck19=next;
  float u=Mathf.SmoothStep(0,1,duck19),height=Mathf.Lerp(1.77f,.954f,u);
  motor.height=height;motor.center=V.up*(height*.5f+.01f);
  cam.transform.localPosition=V.up*Mathf.Lerp(1.59f,.73f,u);
 }
 void LateUpdate(){DrawHands19(Time.deltaTime);}
 bool Paused26=>page=="Pause"||page=="Settings"&&back=="Pause";
 void DrawHands19(float dt){
  if(Paused26)return;
  PoseGloves26();
  if(!glove||!uvTool19){Feet24();return;}
  bool pushing=page==""&&wake>1.82f&&wake<4.13f;
  for(int j=0;j<2;j++){
   var h=j==0?support:otherHand;
   h.gameObject.SetActive(pushing);
   if(!pushing)continue;
   float s=j==0?1:-1;
   float land=1-Mathf.SmoothStep(0,1,Mathf.InverseLerp(1.82f+j*.14f,2.528f+j*.114f,wake));
   float pull=Mathf.SmoothStep(0,1,Mathf.InverseLerp(3.43f+j*.126f,4.118f,wake));
   h.localPosition=new V(s*(.19f+land*.13f+pull*.142f),-transform.position.y+.0009f+land*.068f+pull*.112f,
    (j==0?.242f:.299f)-land*.352f-pull*.447f);
   h.localRotation=Quaternion.Euler(-14*land+11*pull,s*(13+11*land+22*pull),s*5*land);
  }
  if(page=="")inspect19=Mathf.MoveTowards(inspect19,0,dt);
  int wanted=wake>=5&&page==""&&!search19&&blackout<=0?(uvOn||inspect19>0?2:torch?1:0):0;
  if(wanted!=drawn19){
   raise=Mathf.MoveTowards(raise,0,dt*6.8f);
   if(raise==0)drawn19=wanted;
  }
  if(drawn19==wanted&&wanted>0)raise=Mathf.MoveTowards(raise,1,dt*3.86f);
  bool held=drawn19!=0&&wake>=5&&page==""&&!search19&&blackout<=0;
  torchBody.gameObject.SetActive(held&&drawn19==1);
  glove.gameObject.SetActive(held);
  if(acquired)uvLamp.gameObject.SetActive(held&&drawn19==2);
  Feet24();
  if(!held)return;
  var space=cam.transform;
  float request=0;
  // Cast towards the lamp head. A close fitting draws the wrist in and tips the lens towards the floor.
  V axis=(space.forward+space.right*.329f-space.up*.245f).normalized;
  if(Physics.SphereCast(eye,.109f,axis,out var obstacle,.612f,~0,QueryTriggerInteraction.Ignore)&&obstacle.collider!=motor)
   request=1-Mathf.InverseLerp(.16f,.564f,obstacle.distance);
  float lowerLens=Mathf.SmoothStep(0,1,Mathf.InverseLerp(.318f,.836f,request));
  fold25=Mathf.MoveTowards(fold25,lowerLens,dt*(lowerLens>fold25?12:5));
  float knees=duck19*Mathf.SmoothStep(0,1,Mathf.InverseLerp(.387f,.822f,-space.forward.y));
  compression19=Mathf.MoveTowards(compression19,Mathf.Max(request,knees*.83f),dt*7);
  float lower=1-Mathf.SmoothStep(0,1,raise);
  float breath=reduced19?0:Mathf.Sin(clock*1.731f)*.0027f;
  float show=inspect19>0?Mathf.SmoothStep(0,1,Mathf.Min(inspect19,.26f)/.26f):0;
  V pos=new V(.208f+.065f*lower-.072f*compression19-.093f*show,
    -.143f-.26f*lower+breath-.009f*compression19+.081f*show+.064f*knees,.421f-.199f*compression19+.033f*show);
  var rot=Quaternion.Euler(-2-32*compression19-33*show+39*lower,-8-19*compression19,24-12*show-21*lower);
  if(!reduced19&&stride24.sqrMagnitude>.0001f){
   float t=(foot24+travel/StepLength26)*Mathf.PI;
   float slow=Mathf.Lerp(1,.66f,duck19);
   pos+=new V(Mathf.Cos(t)*(.006f+.013f*dash26)*slow,Mathf.Sin(t*2f)*(.0045f+.009f*dash26)*slow-.037f*dash26,0)*stride24.magnitude;
   rot*=Quaternion.Euler(12*dash26,Mathf.Sin(t)*4*dash26,-6*dash26);
  }
  pos=V.Lerp(pos,new V(.134f,-.196f-.166f*lower,.111f),fold25);
  rot=Quaternion.Slerp(rot,Quaternion.Euler(64,-21,23),fold25);
  var tool=drawn19==1?torchBody:uvLamp;
  glove.localPosition=tool.localPosition=pos;
  glove.localRotation=tool.localRotation=rot;
 }
}
