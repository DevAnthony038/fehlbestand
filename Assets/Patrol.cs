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
  if(patrol)patrol.gameObject.SetActive(false);
  foreach(var tag in tagsI)tag.localRotation=Quaternion.identity;
 }
 void Reconcile(){
  if(carriers!=13){Say("Nur die Abtransporte nach Dienstschluss zählen. Rückläufer streichen.");return;}
  releasedH=true;
  Sound(12,tripH.position);
  ttl=0;pending.Clear();Say("Die Freigabe hält. Zur Registratur.",3);
 }

}
