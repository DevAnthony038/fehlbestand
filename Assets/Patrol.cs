using UnityEngine;
public partial class Survey {
 public Transform patrol;
 public Transform[] limbs;
 public Transform[] tagsI=new Transform[4];
 int carriers;
 bool slipRead,carbonRead;
 float patrolTime,blackout;
 void ResetPatrol(){
  ResetWatch19();carriers=0;slipRead=carbonRead=false;blackout=patrolTime=0;
  if(patrol){patrol.gameObject.SetActive(false);foreach(var tag in tagsI)tag.localRotation=Quaternion.identity;}
 }
 void Reconcile(){
  if(!slipRead||!carbonRead){Say("Die Durchschrift und der Krankenschein fehlen.");return;}
  if(carriers!=13){Say("Nur die Abtransporte nach Dienstschluss zählen. Rückläufer streichen.");return;}
  releasedH=true;
  patrolTime=.001f;Sound(12,tripH.position);
  ttl=0;pending.Clear();Say("Schritte vor der Tür. Im Notlager bleiben!",5);
 }
 void PatrolTick(float dt){
  FirstPass19(dt);
  if(blackout>0){
   blackout=Mathf.Max(0,blackout-dt);
   if(blackout==0){
    motor.enabled=false;transform.position=new Vector3(19.55f,-2.98f,8.45f);motor.enabled=true;
    yaw=0;pitch=2;Look();Say("Er ist vorbei. Die Freigabe hält.");
    Debug.Log("Patrol recovery "+releasedH);
   }
   return;
  }
  if(patrolTime<=0)return;
  float t=patrolTime+=dt;
  int beat=(int)(t/.64f);
  if(beat!=(int)((t-dt)/.64f))Sound(1,new Vector3(21.6f-.49f*t,-2.95f,13.2f));
  patrol.gameObject.SetActive(t>2&&t<7);
  if(watchHead)WalkGuard(t,new Vector3(21.6f-.49f*t,-3,13.2f),90,.49f);
  else patrol.position=new Vector3(21.6f-.49f*t,-3+.025f*Mathf.Sin(t*9.82f),13.2f);
  if(limbs!=null&&limbs.Length==4){
   patrol.localRotation=Quaternion.Euler(0,51,0);
   for(int i=0;i<4;i++)limbs[i].localRotation=Quaternion.Euler(Mathf.Sin(t*4.91f)*(i==0||i==3?1:-1)*(i<2?13:9),0,0);
  }
  if(t>2&&t<7&&transform.position.z>10.9f){
   patrol.gameObject.SetActive(false);patrolTime=0;blackout=1.35f;Sound(2,eye);
   Debug.Log("Patrol caught");return;
  }
  if(t>=8){patrolTime=0;Say("Der Gang ist frei. Zur Registratur.");Debug.Log("Patrol clear");}
 }
}
