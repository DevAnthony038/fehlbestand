using UnityEngine;
using V=UnityEngine.Vector3;

public partial class Survey{
 bool mirrorEquipped19;
 public Mesh mirrorGlove57;
 Transform handMirror19,mirrorGripHand50;

 static readonly V MirrorHandleCenter19=new V(0,-.278f,-.005f);
 static readonly V MirrorStartSocket19=new V(0,-.027f,.103f);
 static readonly V MirrorPalmSocket19=new V(-.011f,-.027f,.103f);
 static readonly V ThumbPad55=new V(.027f,-.034f,.060f);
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
  if(mirrorGlove57){PoseMirror57(pos);return;}
  if(!mirrorGripHand50&&reach26){
   mirrorGripHand50=Instantiate(reach26,cam.transform,false);
   mirrorGripHand50.name="Spiegelgriff-Hand";
   mirrorGripHand50.SetParent(cam.transform,false);
   mirrorGripHand50.localScale=V.one;
   CurlMirrorFingers54();
  }
  if(!mirrorGripHand50)return;
  // Match palm roll to the handle axis, without bending the wrist toward the lens.
  V shaft=new V(-.23f,.94f,.18f).normalized;
  V arm=V.ProjectOnPlane(new V(-.10f,-.06f,.99f),shaft).normalized;
  var oldPose=Quaternion.LookRotation(arm,V.Cross(arm,shaft));
  var wrist=Quaternion.AngleAxis(7f,shaft)*oldPose;
  pos+=new V(.035f,-.075f,.040f);
  var grip=pos+oldPose*MirrorStartSocket19;
  mirrorGripHand50.SetLocalPositionAndRotation(grip-wrist*MirrorPalmSocket19,wrist);
  glove.gameObject.SetActive(false);
  mirrorGripHand50.gameObject.SetActive(true);


  var mirrorPose=Quaternion.LookRotation(-arm,shaft);
  handMirror19.localScale=mirror19.lossyScale;
  handMirror19.SetLocalPositionAndRotation(grip-mirrorPose*V.Scale(handMirror19.localScale,MirrorHandleCenter19),mirrorPose);
  handMirror19.gameObject.SetActive(true);
  Sleeve25(1,false);
 }
 void PoseMirror57(V pos){
  if(!mirrorGripHand50){
   mirrorGripHand50=new GameObject("Handschuh mit Feldjacke").transform;
   mirrorGripHand50.SetParent(handMirror19,false);
   mirror112=Palm112(mirrorGlove57,V.back,-.116f);
   mirrorGripHand50.gameObject.AddComponent<MeshFilter>().sharedMesh=mirror112;
   mirrorGripHand50.gameObject.AddComponent<MeshRenderer>().sharedMaterial=mirror19.GetComponent<Renderer>().sharedMaterial;
  }
  V shaft=new V(-.23f,.94f,.18f).normalized;
  V arm=V.ProjectOnPlane(new V(-.10f,-.06f,.99f),shaft).normalized;
  var oldPose=Quaternion.LookRotation(arm,V.Cross(arm,shaft));
  float tuck=Mathf.SmoothStep(0,1,Mathf.InverseLerp(.28f,.9f,compression19));
  var grip=pos+new V(.035f,-.075f,.040f)+oldPose*MirrorStartSocket19-new V(.041f,.15f,.084f)*tuck+new V(-.038f,.093f,.029f)*tuck*duck19*(1-fold25);
  shaft=V.Slerp(shaft,new V(-.36f,.898f,.18f),tuck);
  var pose=Quaternion.LookRotation(-arm,shaft);
  handMirror19.localScale=mirror19.lossyScale;
  handMirror19.SetLocalPositionAndRotation(grip-pose*V.Scale(handMirror19.localScale,new V(0,-.207f,0)),pose);
  glove.gameObject.SetActive(false);
  mirrorGripHand50.gameObject.SetActive(true);
  handMirror19.gameObject.SetActive(true);
 }
 void CurlMirrorFingers54(){
  // Move the digit surfaces around the handle cross-section, keeping each knuckle attached.
  // Local X follows the handle and separates the fingers.
  for(int j=0;j<4;j++){
   var digit=mirrorGripHand50.GetChild(j);
   digit.localRotation=Quaternion.identity;
   digit.localScale=V.one;
   var f=digit.GetComponent<MeshFilter>();
   var mesh=Instantiate(f.sharedMesh);
   var vertices=mesh.vertices;
   float length=Mathf.Max(.042f,mesh.bounds.max.z);
   V root=digit.localPosition;
   V diff=root-MirrorPalmSocket19;
   float start=Mathf.Atan2(diff.z,diff.y);
   for(int i=0;i<vertices.Length;i++){
    var v=vertices[i];
    float u=Mathf.Clamp01(v.z/length);
    if(u<=0)continue;
    float angle=start+(3.50f-.12f*j)*u;
    float radius=Mathf.Lerp(new Vector2(diff.y,diff.z).magnitude,.026f,Mathf.SmoothStep(0,1,u*2.7f));
    float thickness=v.y+.024f*u*u;
    V bent=new V(v.x,MirrorPalmSocket19.y+(radius+thickness)*Mathf.Cos(angle)-root.y,
                       MirrorPalmSocket19.z+(radius+thickness)*Mathf.Sin(angle)-root.z);
    vertices[i]=V.Lerp(v,bent,Mathf.SmoothStep(0,1,u*4f));
   }
   mesh.vertices=vertices;mesh.RecalculateNormals();mesh.RecalculateBounds();
   f.sharedMesh=mesh;
  }
  var thumb=mirrorGripHand50.GetChild(4);
  thumb.localPosition=new V(.043f,-.014f,.019f);
  V pad=new V(.036f,-.028f,.082f);
  V toPad=pad-thumb.localPosition;
  thumb.localRotation=Quaternion.FromToRotation(ThumbPad55,toPad);
  thumb.localScale=V.one*toPad.magnitude/ThumbPad55.magnitude;

 }
}