using System;
using System.Linq;
using UnityEngine;
using UnityEditor;
using U=UnityEngine.Object;
public static partial class Production19 {
 // Bake only fixed objects. A moving cupboard must leave no ghost when its track opens.
 static void Shadows(params int[] slices){
  Vector4 L(float x,float y,float z,float extent=3.1f)=>new Vector4(x,y,z,extent);
  var lights=new[]{
   L(0,2.65f,2),L(0,2.65f,8),L(0,2.65f,14),L(0,2.65f,20),
   L(-4.5f,2.66f,5),L(-4.5f,2.66f,12),L(-4.5f,2.66f,19),
   L(4.5f,2.66f,5),L(4.5f,2.66f,12),L(4.5f,2.66f,19),
   L(-9.92f,2.61f,12),L(-9.92f,2.61f,19),L(9,1,19),
   L(9.46f,-.38f,8.3f),L(9.46f,-.38f,14.1f),
   L(14.86f,-.36f,23.74f),L(19.65f,-.36f,23.74f),
   L(14.8f,-.4f,19),L(14.76f,-.35f,14.04f),
   L(19.6f,-.38f,14.2f),L(19.6f,-.38f,8.5f),
   L(15.68f,-1.79f,12.02f,3.8f),L(40.687f,1.229f,5.007f,4.7f),L(-1.32f,2.36f,22.12f),
   L(20.85f,7.475f,32),L(17,7.475f,33),L(24.7f,7.475f,37),L(20.85f,7.475f,38.9f),L(20.12f,7.337f,42.15f)
  };
  const int width=672;
  const string path="Assets/R19/Schatten24.asset";
  var sh=Asset<Shader>("Assets/R19/Schattentiefe.shader");
  var tex=AssetDatabase.LoadAssetAtPath<Texture2DArray>(path);
  bool newTex=!tex;
  if(newTex)tex=new Texture2DArray(width,width,lights.Length,TextureFormat.RHalf,false,true){name="Schlagschatten",wrapMode=TextureWrapMode.Clamp,filterMode=FilterMode.Point};
  if(tex.depth!=lights.Length||tex.width!=width)throw new Exception("Shadow depth texture size changed");
  var tmp=new Texture2D(width,width,TextureFormat.RHalf,false,true);
  var rt=RenderTexture.GetTemporary(width,width,24,RenderTextureFormat.RHalf,RenderTextureReadWrite.Linear);
  var previous=RenderTexture.active;
  var cam=new GameObject("Festes Licht").AddComponent<Camera>();cam.enabled=false;
  cam.targetTexture=rt;cam.clearFlags=CameraClearFlags.SolidColor;cam.backgroundColor=Color.white;
  cam.farClipPlane=11;cam.transform.rotation=Quaternion.Euler(90,0,0);cam.aspect=1;
  var moving=new[]{game.transform,game.locker,game.door,game.panel,game.shelfH,game.drawerH,game.plugH,game.fileRack,game.shutter,game.liftScreen,game.car,game.patrol,game.false22,game.exit22,game.binding24,game.folio24,game.ledger26,game.upperRoll24,game.lowerRoll24,game.crank24,game.stamp24,game.tripH,game.loadNeedle26,game.lockerDoor26}.Concat(game.tagsI).Concat(game.drawers24).Concat(game.wheels26).Concat(game.knives26).Concat(game.taps26).ToArray();
  var disabled=U.FindObjectsByType<Renderer>().Where(r=>r.enabled&&
   (r.GetComponentInParent<Fluegel>()||r.GetComponent<TextMesh>()||moving.Any(t=>t&&r.transform.IsChildOf(t))||r.sharedMaterial&&r.sharedMaterial.renderQueue>=2500||r.CompareTag("Player")||r.transform.root.name.StartsWith("Laufwerk "))).ToArray();
  try{
   foreach(var r in disabled)r.enabled=false;
   for(int i=0;i<lights.Length;i++){
    if(!newTex&&slices.Length>0&&!slices.Contains(i))continue;
    var pos=lights[i];cam.transform.position=pos;cam.nearClipPlane=i==21||i==22?.035f:.31f;
    cam.fieldOfView=Mathf.Rad2Deg*2*Mathf.Atan(pos.w);
    cam.RenderWithShader(sh,"");
    RenderTexture.active=rt;
    tmp.ReadPixels(new Rect(0,0,width,width),0,0,false);
    tex.SetPixelData(tmp.GetPixelData<ushort>(0),0,i);
    if(i==18)Debug.Log("FB19 depth to desk floor "+tmp.GetPixel(width/2,width/2).r*12);
   }
   tex.Apply(false);
   if(newTex)AssetDatabase.CreateAsset(tex,path);
   EditorUtility.SetDirty(tex);game.shadows19=tex;game.lights19=lights;
  }finally{
   foreach(var r in disabled)r.enabled=true;
   cam.targetTexture=null;RenderTexture.active=previous;
   U.DestroyImmediate(cam.gameObject);U.DestroyImmediate(tmp);RenderTexture.ReleaseTemporary(rt);
  }
 }
}
