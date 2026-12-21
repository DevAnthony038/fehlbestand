using UnityEngine;
public sealed class Fluegel:MonoBehaviour{
 public Transform handle;
 public bool open,startsClosed=true,reversed26;
 public float Station26=>transform.position.z+(reversed26?-1:1)*.729f;
 Quaternion Swing(float amount){
  float t=Mathf.Sign(transform.position.x)*amount;
  return Quaternion.Euler(0,reversed26?180-t:t,0);
 }
 float angle;
 float latch;
 public bool Busy=>latch>0||angle!=(open?96:0);
 public void Restore(bool opened){angle=opened?96:0;latch=0;open=opened;Pose();}
 public bool Use(Vector3 p){
  if(Busy)return false;
  open=!open;latch=.48f;return true;
 }
 void Pose(){
  transform.rotation=Swing(angle);
  handle.localRotation=Quaternion.Euler(-28*Mathf.Sin(latch/.48f*Mathf.PI),0,0);
 }
 public void Advance(float dt,Vector3 player){
  if(!Busy)return;
  latch=Mathf.Max(0,latch-dt);
  if(latch<.31f){
   float path=open?angle:96-angle;
   float speed=35+70*Mathf.Sin(Mathf.PI*Mathf.Clamp01(path/96));
   float next=Mathf.MoveTowards(angle,open?96:0,dt*speed);
   Vector3 local=Quaternion.Inverse(Swing(next))*(player-transform.position);
   if(Mathf.Abs(local.x)>.43f||local.z<-.36f||local.z>1.84f)angle=next;
  }
  Pose();
 }
}
