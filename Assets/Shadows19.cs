using UnityEngine;
public partial class Survey{
 public Texture2DArray shadows19;
 public Vector4[] lights19;
 void Light19(){
  bool ok=shadows19&&lights19!=null&&lights19.Length>0;
  Shader.SetGlobalFloat("_UseShadow19",ok?1:0);
  if(!ok)return;
  Shader.SetGlobalTexture("_Depth19",shadows19);
  Shader.SetGlobalVectorArray("_Lamps19",lights19);
 }
}
