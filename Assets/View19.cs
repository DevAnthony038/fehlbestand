using System;
using System.IO;
using System.Globalization;
using UnityEngine;
using V=UnityEngine.Vector3;

public partial class Survey {
 bool fast19,images19,glance19;
 string captureSet19;
 void Shot19(string path) {
  if(captureSet19!=null&&!path.EndsWith("failed.png")&&!captureSet19.Contains(","+Path.GetFileNameWithoutExtension(path)+","))return;
  if(proof24){BeginStill24(path);return;}
  if(images19||fast19&&path.EndsWith("failed.png")){
   if(page==""||path.EndsWith("failed.png")||path.EndsWith("menu.png")){
    DrawHands19(.1f);Still19(path,1600);
   }
  }else if(!fast19){
   int factor=folder.EndsWith("x2")?2:1;
   if(path.EndsWith("Licht.png"))Debug.Log($"FB19 HUD {Screen.width}x{Screen.height} multiplier={factor}");
   ScreenCapture.CaptureScreenshot(path,factor);
  }
  else if(path.EndsWith("failed.png"))Still19(path,1280);
 }
 void Still19(string path,int width) {
  int height=width*9/16;
  var rt=RenderTexture.GetTemporary(width,height,24,RenderTextureFormat.Default,RenderTextureReadWrite.Default,2);
  var prior=RenderTexture.active;var target19=cam.targetTexture;
  var image=new Texture2D(width,height,TextureFormat.RGB24,false);
  try{
   cam.targetTexture=rt;CastCone63();cam.Render();RenderTexture.active=rt;
   image.ReadPixels(new Rect(0,0,width,height),0,0,false);
   File.WriteAllBytes(path,image.EncodeToPNG());
  }finally{cam.targetTexture=target19;RenderTexture.active=prior;RenderTexture.ReleaseTemporary(rt);DestroyImmediate(image);}
 }
 void Field19(){
  try{
   fast19=false;grain=2;film.amount=.048f;
   Shader.SetGlobalFloat("_PowerStage",6);Shader.SetGlobalFloat("_Dim",.04f);
   Shader.SetGlobalFloat("_Switch",0);Shader.SetGlobalVector("_UVLamp",V.zero);
   ResetGame();wake=5;
   var spec=File.ReadAllLines(Path.Combine(folder,"views.tsv"));
   foreach(var row in spec){
    if(row.Trim().Length==0||row.StartsWith("#"))continue;
    var vals=row.Trim().Split(new[]{' ','\t'},StringSplitOptions.RemoveEmptyEntries);
    string id=vals[0];
    if(!System.Text.RegularExpressions.Regex.IsMatch(id,"^[0-9a-zA-Z_-]+$"))throw new FormatException(id);
    float Num(int i)=>float.Parse(vals[i],CultureInfo.InvariantCulture);
    var a=new V(Num(1),Num(2),Num(3));var b=new V(Num(4),Num(5),Num(6));
    cam.transform.SetPositionAndRotation(a,Quaternion.LookRotation(b-a));
    if(a.y>4.5&&a.z>29.9)SetUpperSky23(8);
    Shader.SetGlobalVector("_Beam",Num(7)==1?cam.transform.forward:V.zero);
     string kind=vals.Length>9?vals[9]:"none";
    {
     patrol.gameObject.SetActive(false);
     Shader.SetGlobalVector("_UVLamp",V.zero);

     if(kind=="ober"||kind=="unten"||kind=="fahrt"){
      PoseLift25(kind=="ober"?1:kind=="fahrt"?.5f:0);
      liftScreen.position=screenHome+V.left*1.74f;
     }
     torch=kind=="licht"||kind=="netzLampe"||kind.StartsWith("griff");uvOn=kind=="filter";
     // Held tools solve from the player's shoulder. A detached camera would cast from spawn.
     bool lampView=kind=="licht"||kind=="netzLampe";
     if(kind.StartsWith("fuss")||kind=="spiegelHand"||kind=="filter"||lampView){
      bool low=kind=="fussTief"||((kind=="spiegelHand"||kind=="filter")&&a.y>.6f&&a.y<.8f);
      motor.enabled=false;
      transform.SetPositionAndRotation(a-V.up*(low?.73f:1.59f),Quaternion.Euler(0,Quaternion.LookRotation(b-a).eulerAngles.y,0));
      cam.transform.SetPositionAndRotation(a,Quaternion.LookRotation(b-a));
      duck19=low?1:0;stride24=kind=="fussSchritt"?V.forward:V.zero;travel=.218f;
      torch=Num(7)==1||lampView;
     }
     if(kind=="filter"){CollectLamp();uvOn=true;inspect19=0;}
     if(kind=="waeschemangel47"){hem24=2;arc24=0;PoseLaundry37();}
     if(kind=="flackern"){
      var on=HallGlow26(34.058f,6,true);
      if(on.x!=8||on.y<.25f||HallGlow26(34.058f,6,false)!=Vector4.zero||
         HallGlow26(33.9f,6,true)!=Vector4.zero||HallGlow26(34.5f,6,true)!=Vector4.zero)
        throw new InvalidOperationException("Hall lamp flicker timing or opt-out");
      Shader.SetGlobalVector(hallGlow26,on);
     }else Shader.SetGlobalVector(hallGlow26,Vector4.zero);
     if(kind=="titel"||kind=="optik"||kind.StartsWith("titelLampe")){
      if(kind=="titelLampeWeiss"){torch=true;uvOn=false;}
      if(kind=="titelLampeUV"){CollectLamp();uvOn=true;torch=false;}
      Open("Title");Shader.SetGlobalFloat("_Title19",1);
      if(kind=="optik")cam.transform.SetPositionAndRotation(a,Quaternion.LookRotation(b-a));
     }
     else if(kind.StartsWith("auge")){
      ResetGame();wake=float.Parse(kind.Substring(4),CultureInfo.InvariantCulture)-.001f;
      Wake(.001f);Shader.SetGlobalFloat("_PowerStage",0);Shader.SetGlobalFloat("_Switch",1);
     }else{
      wake=5;page="";Shader.SetGlobalFloat("_Title19",0);
     }
     mirrorEquipped19=false;
     if(kind=="spiegelHand"){hasMirror19=true;EquipMirror19();}
     DrawHands19(1);DrawHands19(1);
     if(kind=="spiegelHand"||kind=="filter"||lampView||kind.StartsWith("fuss")&&Num(7)==1){
      var tool=drawn19==3?handMirror19:drawn19==2?uvLamp:torchBody;
      var wrist=tool.TransformPoint(drawn19==3?new V(-.007f,-.237f,.108f):new V(.043f,-.069f,-.096f));
      var elbow=cuff25[1].position;
      if(V.Distance(wrist,cam.transform.position)>1.12f)
       throw new InvalidOperationException("Held tool detached from field camera "+id);
      if(!tool.gameObject.activeInHierarchy||!cuff25[1].gameObject.activeInHierarchy||
         Mathf.Abs(V.Distance(elbow,wrist)-.25f)>.001f||Mathf.Abs(V.Distance(elbow,sleeve25[1].position)-.282f)>.001f||
         V.Distance(cuff25[1].TransformPoint(0,-.281f,0),wrist)>.001f)
       throw new InvalidOperationException("Held tool arm length or wrist alignment "+kind);
     }
     if(kind=="spiegelHand"){
      if(!handMirror19||!handMirror19.gameObject.activeSelf||!mirrorGripHand50||!mirrorGripHand50.gameObject.activeSelf||glove.gameObject.activeSelf||torchBody.gameObject.activeSelf||
         (mirrorGlove57? mirrorGripHand50.parent!=handMirror19 || !mirror112 || mirrorGripHand50.GetComponent<MeshFilter>().sharedMesh!=mirror112 : V.Distance(mirrorGripHand50.TransformPoint(MirrorPalmSocket19),handMirror19.TransformPoint(MirrorHandleCenter19))>.004f)||
         V.Distance(handMirror19.lossyScale,mirror19.lossyScale)>.001f||
         handMirror19.GetComponent<MeshFilter>().sharedMesh!=mirror19.GetComponent<MeshFilter>().sharedMesh)
       throw new InvalidOperationException("Mirror handle missing or not seated in the palm");
      if(!mirrorGlove57){
      V pad=mirrorGripHand50.InverseTransformPoint(mirrorGripHand50.GetChild(4).TransformPoint(ThumbPad55));
      if(pad.x<.025f||Mathf.Abs(pad.y-MirrorPalmSocket19.y)>.012f||
         Mathf.Abs(pad.z-MirrorPalmSocket19.z)>.026f)
       throw new InvalidOperationException("Mirror thumb does not meet the stem above the other fingers");
      Debug.Log("FB55 mirror control: thumb meets the shaft on the index side; original model and scale");
      }else Debug.Log("FB57 mirror shares the Blender grip transform, table geometry and scale");
     }
     if(kind.StartsWith("griff")){
      float angle=float.Parse(kind.Substring(5),CultureInfo.InvariantCulture);
      glove.localRotation=torchBody.localRotation=Quaternion.Euler(1,-11,angle);
     }
     if(uvOn)Shader.SetGlobalVector("_UVLamp",cam.transform.forward);
    }
    bool off=kind=="netzAus"||kind=="netzLampe";
    if(kind.StartsWith("wartung")){
     phase=kind=="wartungVerborgen"?0:2;
     locker.position=phase==0?V.zero:Stroke(locker);
     door.position=kind=="wartungOffen"?Stroke(door):V.zero;
     WartungSicht27();
     if(!wartungSchild27||wartungSchild27.activeSelf!=(phase>=2)||wartungSchild27.transform.IsChildOf(door)||
        Mathf.Abs(wartungSchild27.transform.position.y-2.55f)>.005f)
      throw new InvalidOperationException("Room 04 fixed plate or reveal");
    }
    if(kind.StartsWith("auge")&&wake>=1.74f&&wake<4.15f){
     if(!torchBody.gameObject.activeSelf||!wakeLeft27.gameObject.activeSelf||!jacket24.gameObject.activeSelf||
        !sleeve25[0].gameObject.activeSelf||!sleeve25[1].gameObject.activeSelf||
        wakeGrip27.gameObject.activeSelf!=(wake>=grasp27)||wakeFinger27.gameObject.activeSelf!=(wake<grasp27))
      throw new InvalidOperationException("Wake pose missing hand or shoulder connection");
     // Test contact at the gathered cuff against the palm mesh, not its animation pivot.
     var palm=wakeLeft27.GetComponent<MeshFilter>().sharedMesh.bounds;
     var cuffToPalm=wakeLeft27.worldToLocalMatrix*cuff25[0].localToWorldMatrix;
     if(!Array.Exists(cuff25[0].GetComponent<MeshFilter>().sharedMesh.vertices,
         v=>v.y<-.24f && palm.Contains(cuffToPalm.MultiplyPoint3x4(v))))
      throw new InvalidOperationException("Left sleeve is detached from the wrist");
     if(wake>=grasp27&&(torchBody.position-wakeGrip27.position).sqrMagnitude>.0001f)
      throw new InvalidOperationException("Wake grip detached");
    }
    if(kind.StartsWith("wasser")){
     float t=float.Parse(kind.Substring(6),CultureInfo.InvariantCulture);
     InitImpact28(0);fallPoint28=fallOffset28=V.zero;dropScale28=.0065f;
     DrawDrop28(t<0?fallDuration28+t:-1,t);
     if((t<0)!=drop.gameObject.activeSelf||t>=0&&!ripple28.gameObject.activeSelf)
      throw new InvalidOperationException("Water drop and splash phases overlap or are missing");
    }
    film.amount=kind.StartsWith("korn")?filmGrain28[int.Parse(kind.Substring(4))]:filmGrain28[2];
    TorchOrigin27();
    if(kind.StartsWith("titelLampe")&&
       (Shader.GetGlobalVector("_Beam")!=Vector4.zero||Shader.GetGlobalVector("_UVLamp")!=Vector4.zero||
        torchBody.gameObject.activeSelf||glove.gameObject.activeSelf||kind=="titelLampeUV"&&uvLamp.gameObject.activeSelf))
     throw new InvalidOperationException("Gameplay lamp leaked into title");
    if(Num(7)==1&&!torch&&!kind.StartsWith("auge")&&!InTitle)Shader.SetGlobalVector("_Beam",cam.transform.forward);
    int stage=kind.StartsWith("strom")?int.Parse(kind.Substring(5)):off?0:6;
    if(kind.StartsWith("auge"))stage=0;
    Shader.SetGlobalFloat("_NetzStufe27",stage);
    Shader.SetGlobalFloat("_BunkerAus27",stage==0?1:0);
    Shader.SetGlobalFloat("_BunkerTorch27",kind.StartsWith("auge")?2:!InTitle&&(kind=="netzLampe"||uvOn)?1:0);
    Still19(Path.Combine(folder,id+".png"),vals.Length>=9?Mathf.Clamp((int)Num(8),640,3840):1600);
    Debug.Log("FB19 field "+row);
   }
   Debug.Log("QA COMPLETE field");
  }catch(Exception e){Debug.LogException(e);}
  finally{Quit();}
 }
}
