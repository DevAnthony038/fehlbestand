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
  foreach(var t in new[]{glove,support,otherHand,torchBody,handMirror19,mirrorGripHand50})if(t)t.gameObject.SetActive(false);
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

 Transform wakeLeft27,wakeFinger27,wakeGrip27;
 Transform[] wakeDigits27;
 Transform WakePalm27(Transform original,float cut){
  var clone=Instantiate(original,transform);
  var filter=clone.GetComponent<MeshFilter>();
  filter.sharedMesh=Palm112(filter.sharedMesh,V.forward,cut);
  return clone;
 }
 // These models include rigid sleeves. Keep the original grip, with a moving forearm behind it.
 static Mesh Palm112(Mesh source,V normal,float cut){
  var mesh=Instantiate(source);
  var v=mesh.vertices;
  var triangles=mesh.triangles;
  var palm=new System.Collections.Generic.List<int>();
  bool Keep(int i)=>V.Dot(v[triangles[i]],normal)>=cut;
  for(int i=0;i<triangles.Length;i+=3)
   if(Keep(i)&&Keep(i+1)&&Keep(i+2)){
    palm.Add(triangles[i]);palm.Add(triangles[i+1]);palm.Add(triangles[i+2]);
   }
  mesh.SetTriangles(palm,0,true);
  return mesh;
 }
 MeshFilter gloveFilter112;
 Mesh whole112,grip112,mirror112;
 void Glove112(bool held){
  if(!gloveFilter112){
   if(!held)return;
   gloveFilter112=glove.GetComponent<MeshFilter>();
   whole112=gloveFilter112.sharedMesh;
   grip112=Palm112(whole112,new V(-.044f,.601f,.798f),-.120f);
  }
  var mesh=held?grip112:whole112;
  if(gloveFilter112.sharedMesh!=mesh)gloveFilter112.sharedMesh=mesh;
 }
 void HideWakeRig27(){
  if(!wakeFinger27||!wakeLeft27.gameObject.activeSelf)return;
  wakeLeft27.gameObject.SetActive(false);wakeFinger27.gameObject.SetActive(false);wakeGrip27.gameObject.SetActive(false);
 }
 void DrawWakeRig27(){
  if(!wakeFinger27){
   wakeLeft27=WakePalm27(reach26,-.008f);
   wakeLeft27.localScale=V.one;
   wakeLeft27.name="Stützhand";
   wakeFinger27=WakePalm27(reach26,-.008f);wakeFinger27.localScale=new V(-1,1,1);
   wakeDigits27=new Transform[5];for(int i=0;i<5;i++)wakeDigits27[i]=wakeFinger27.GetChild(i);
   wakeGrip27=WakePalm27(glove,-.09f);
  }
  support.gameObject.SetActive(false);otherHand.gameObject.SetActive(false);glove.gameObject.SetActive(false);
  float release=TakeLamp27(wake,3.79f,4.63f);
  float rise=TakeLamp27(wake,3.16f,4.91f);
  var shoulders=new V(0,Mathf.Lerp(.162f,cam.transform.localPosition.y-.30f,rise),Mathf.Lerp(-.053f,-.16f,rise));
  jacket24.gameObject.SetActive(true);
  jacket24.localScale=V.one;
  var torso=Quaternion.Euler(Mathf.Lerp(86,-13,rise),0,0);
  jacket24.localRotation=torso;jacket24.localPosition=shoulders-torso*new V(0,.419f,.043f);
  V left=Plant107(shoulders,release);
  WakeLampPose27(out V lamp,out Quaternion pose);
  torchBody.gameObject.SetActive(true);torchBody.SetPositionAndRotation(lamp,pose);
  var lampLocal=transform.InverseTransformPoint(lamp);
  var lampRotation=Quaternion.Inverse(transform.rotation)*pose;
  var rightRest=new V(.25f,.064f,.223f);
  var socket=lampLocal+lampRotation*new V(.043f,-.069f,-.096f);
  bool held=wake>=grasp27;
  wakeGrip27.gameObject.SetActive(held);wakeFinger27.gameObject.SetActive(!held);
  V right;
  if(held){
   wakeGrip27.SetPositionAndRotation(lamp,pose);
   right=socket;
  }else{
   float scoop=TakeLamp27(wake,2.88f,grasp27);
   var wristRotation=Quaternion.Euler(-6+9*scoop,Mathf.Lerp(-23,6,TakeLamp27(wake,2.05f,2.42f))-53*scoop,6+17*scoop);
   // Index and thumb hook against the cylinder; wrist stays behind the contact.
   var hook=lampLocal+new V(.025f,.038f,-.042f);
   float reach=TakeLamp27(wake,2.06f,dragFirst27);
   float regrip=WakeRegrip27;
   right=V.Lerp(rightRest,hook-wristRotation*new V(-.018f,0,.137f),reach)+new V(.02f,.034f,-.009f)*regrip;
   // Slide into the same wrist socket used by the closed grip before switching meshes.
   right=V.Lerp(right,socket,scoop);
   wakeFinger27.SetLocalPositionAndRotation(right,wristRotation);
   float pinch=TakeLamp27(wake,2.34f,dragFirst27)*(1-regrip)*(1-.58f*scoop);
   for(int i=0;i<4;i++)wakeDigits27[i].localRotation=Quaternion.Euler(i<2?5+23*pinch:22+28*pinch,0,0);
   wakeDigits27[4].localRotation=Quaternion.Euler(-13+20*pinch,-7-27*pinch,10*pinch);
  }
  WakeSleeve27(0,shoulders,left);
  WakeSleeve27(1,shoulders,right);
 }
 void LateUpdate(){DrawHands19(Time.deltaTime);if(!running&&!Paused26){TorchOrigin27();CastCone63();}}
 bool Paused26=>page=="Pause"||page=="Settings"&&back=="Pause";
 void DrawHands19(float dt){
  if(mirrorGripHand50)mirrorGripHand50.gameObject.SetActive(false);
  if(handMirror19&&(page!=""||EntryActive38||search19||reverse29&&setAside29||blackout>0))handMirror19.gameObject.SetActive(false);
  if(Paused26||outside89)return;
  if(DrawEntry38())return;
  PoseGloves26();
  if(!glove||!uvTool19){Feet24();return;}
  if(WakeTorch27&&torchBody&&reach26&&jacket24&&sleeve25[0]&&sleeve25[1]){
   Glove112(false);DrawWakeRig27();return;
  }
  HideWakeRig27();
  support.gameObject.SetActive(false);
  otherHand.gameObject.SetActive(false);
  if(reverse29&&setAside29){Glove112(false);Feet24();DeskLamp29();return;}
        if(page=="")inspect19=Mathf.MoveTowards(inspect19,0,dt);
  int wanted=cut98<=0&&wake>=5&&page==""&&!search19&&blackout<=0?(mirrorEquipped19?3:uvOn||inspect19>0?2:torch?1:0):0;
  if(wanted!=drawn19){
   raise=Mathf.MoveTowards(raise,0,dt*6.8f);
   if(raise==0)drawn19=wanted;
  }
  if(drawn19==wanted&&wanted>0)raise=Mathf.MoveTowards(raise,1,dt*3.86f);
  bool held=cut98<=0&&drawn19!=0&&wake>=5&&page==""&&!search19&&blackout<=0;
  torchBody.gameObject.SetActive(held&&drawn19==1);
  glove.gameObject.SetActive(held);
  if(acquired)uvLamp.gameObject.SetActive(held&&drawn19==2);
  if(handMirror19)handMirror19.gameObject.SetActive(held&&drawn19==3);
  Glove112(held&&drawn19!=3);
  Feet24(held);
  if(!held)return;
  var space=cam.transform;
  float request=0;
  // Cast towards the lamp head. A close fitting draws the wrist in and tips the lens towards the floor.
  float reach=drawn19==3?.835f:.714f;
  V axis=(space.forward+space.right*.375f-space.up*(drawn19==3?.08f:.27f)).normalized;
  int seen=Physics.SphereCastNonAlloc(eye,drawn19==3?.158f:.129f,axis,wallRays37,reach,~0,QueryTriggerInteraction.Ignore);
  for(int i=0;i<seen;i++){
   var ob=wallRays37[i];
   if(!ob.collider||ob.collider==motor||ob.transform.IsChildOf(transform))continue;
   request=Mathf.Max(request,1-Mathf.InverseLerp(.164f,reach-.033f,ob.distance));
  }
  if(drawn19==3)foreach(var leaf in leaves)if(leaf.Busy&&(leaf.transform.position-transform.position).sqrMagnitude<5)request=1;
  float lowerLens=Mathf.SmoothStep(0,1,Mathf.InverseLerp(.318f,.836f,request));
  fold25=Mathf.Max(lowerLens*.84f,Mathf.MoveTowards(fold25,lowerLens,dt*(lowerLens>fold25?12:5)));
  float knees=duck19*Mathf.SmoothStep(0,1,Mathf.InverseLerp(.387f,.822f,-space.forward.y));
  compression19=Mathf.Max(request,Mathf.MoveTowards(compression19,Mathf.Max(request,knees*.83f),dt*7));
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
  // Tuck above the raised knee in player space. Fade out when looking level or against a wall.
  float liftKnee=knees*(1-fold25)*(1-lower)*(1-.28f*stride24.magnitude);
  pos+=space.InverseTransformDirection(transform.TransformDirection(new V(.007f,.092f,.127f)))*liftKnee;
  if(drawn19==3){
   PoseMirrorHand19(pos,rot);
   if(mirrorGlove57&&handMirror19)Hold112(handMirror19,new V(-.007f,-.237f,.108f));
   return;
  }
  var tool=drawn19==1?torchBody:uvLamp;
  glove.localPosition=tool.localPosition=pos;
  glove.localRotation=tool.localRotation=rot;
  Hold112(tool,new V(.043f,-.069f,-.096f));
  glove.position=tool.position;
 }
}
