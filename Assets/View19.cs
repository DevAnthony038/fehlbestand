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
   cam.targetTexture=rt;cam.Render();RenderTexture.active=rt;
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
    {
     patrol.gameObject.SetActive(false);
     Shader.SetGlobalVector("_UVLamp",V.zero);
     string kind=vals.Length>9?vals[9]:"none";
     if(kind=="ober"||kind=="unten"||kind=="fahrt"){
      PoseLift25(kind=="ober"?1:kind=="fahrt"?.5f:0);
      liftScreen.position=screenHome+V.left*1.74f;
     }
     torch=kind=="licht"||kind.StartsWith("griff");uvOn=kind=="filter";
     if(kind.StartsWith("fuss")){
      bool low=kind=="fussTief";
      motor.enabled=false;
      transform.SetPositionAndRotation(a-V.up*(low?.73f:1.59f),Quaternion.Euler(0,Quaternion.LookRotation(b-a).eulerAngles.y,0));
      cam.transform.SetPositionAndRotation(a,Quaternion.LookRotation(b-a));
      duck19=low?1:0;stride24=kind=="fussSchritt"?V.forward:V.zero;travel=.218f;
      torch=Num(7)==1;
     }
     if(kind=="filter"){CollectLamp();uvOn=true;inspect19=0;}
     if(kind=="titel"||kind=="optik"){
      Open("Title");Shader.SetGlobalFloat("_Title19",1);
      if(kind=="optik")cam.transform.SetPositionAndRotation(a,Quaternion.LookRotation(b-a));
     }
     else if(kind.StartsWith("auge")){
      ResetGame();wake=float.Parse(kind.Substring(4),CultureInfo.InvariantCulture)-.001f;
      Wake(.001f,false);Shader.SetGlobalFloat("_PowerStage",0);Shader.SetGlobalFloat("_Switch",1);
     }else{
      wake=5;page="";Shader.SetGlobalFloat("_Title19",0);
      if(kind=="guard"){patrol.gameObject.SetActive(true);WalkGuard(3.2f,new V(.229f,0,19),-90,1.12f);}
      if(kind=="dienst"){patrol.gameObject.SetActive(true);WalkGuard(4.31f,new V(19.51f,-3,13.2f),90,.49f);}
     }
     DrawHands19(1);DrawHands19(1);
     if(kind.StartsWith("griff")){
      float angle=float.Parse(kind.Substring(5),CultureInfo.InvariantCulture);
      glove.localRotation=torchBody.localRotation=Quaternion.Euler(1,-11,angle);
     }
     if(uvOn)Shader.SetGlobalVector("_UVLamp",cam.transform.forward);
    }
    Still19(Path.Combine(folder,id+".png"),vals.Length>=9?Mathf.Clamp((int)Num(8),640,3840):1600);
    Debug.Log("FB19 field "+row);
   }
   Debug.Log("QA COMPLETE field");
  }catch(Exception e){Debug.LogException(e);}
  finally{Quit();}
 }
}
