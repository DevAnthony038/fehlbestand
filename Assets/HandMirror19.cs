using UnityEngine;
using V=UnityEngine.Vector3;

public partial class Survey{
 bool mirrorEquipped19;
 Transform handMirror19;
 const float MirrorHandScale19=.76f;
 static readonly V MirrorHandleCenter19=new V(0,-.263f,-.006f);
 static readonly V MirrorPalmSocket19=new V(0,.001f,-.018f);
 void EquipMirror19(){
  if(!hasMirror19)return;
  mirrorEquipped19=true;
  torch=uvOn=selectedUV19=false;
  inspect19=0;
  if(!uvTool19&&uvLamp)uvLamp.gameObject.SetActive(false);
  RequestStand();
 }
 void PoseMirrorHand19(V pos,Quaternion rot){
  if(!handMirror19&&mirror19){
   handMirror19=Instantiate(mirror19,cam.transform,false);
   handMirror19.name="Taschenspiegel in der Hand";
   foreach(var collider in handMirror19.GetComponentsInChildren<Collider>(true))collider.enabled=false;
   foreach(var part in handMirror19.GetComponentsInChildren<Renderer>(true))if(glass19&&part.sharedMaterial==mirrored19)part.sharedMaterial=glass19;
  }
  if(!handMirror19)return;
  // Take the cylinder in the same hollow as the flashlight, not by the mirror's rim.
  float wristPitch=Mathf.Lerp(-5f,Mathf.DeltaAngle(0,rot.eulerAngles.x),.45f);
  var wrist=Quaternion.Euler(wristPitch,-10,9);
  pos+=new V(-.022f,-.045f,.025f);
  glove.SetLocalPositionAndRotation(pos,wrist);
  if(thumb26)thumb26.SetLocalPositionAndRotation(new V(.002f,-.009f,-.003f),Quaternion.Euler(6,-7,-5));
  var gripPose=Quaternion.LookRotation(new V(0,.87f,-.5f),new V(0,.5f,.87f));
  var mirrorPose=wrist*gripPose;
  var grip=pos+wrist*MirrorPalmSocket19;
  handMirror19.localScale=mirror19.localScale*MirrorHandScale19;
  handMirror19.SetLocalPositionAndRotation(grip-mirrorPose*V.Scale(handMirror19.localScale,MirrorHandleCenter19),mirrorPose);
  handMirror19.gameObject.SetActive(true);
 }
}