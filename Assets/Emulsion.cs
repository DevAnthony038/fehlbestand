using UnityEngine;
public class Emulsion:MonoBehaviour{
 public Shader shader;public float amount;
 Material film;
 void Awake(){GetComponent<Camera>().depthTextureMode|=DepthTextureMode.Depth;}
 void OnDestroy(){if(film)Destroy(film);}
 void OnRenderImage(RenderTexture src, RenderTexture dest){
  if(!film)film=new Material(shader);
  film.SetFloat("_Amount",amount);Graphics.Blit(src,dest,film);
 }
}
