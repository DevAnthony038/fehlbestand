using UnityEngine;
using System.Collections.Generic;
using V=UnityEngine.Vector3;

public partial class Survey {
 readonly Queue<(string text,float duration)> pending=new();
 readonly int[] stops=new int[3];
 readonly Transform[] knobs=new Transform[3];
 Transform probe;
 public Transform[] steller25=new Transform[3];
 public Transform pruefer25;
 float stroke;
 void FinishMetal(Transform part){
  var trim=locker.GetComponentInChildren<Grip>().GetComponent<Renderer>().sharedMaterial;
  var shell=locker.Find("Face0").GetComponent<Renderer>().sharedMaterial;
  foreach(var r in part.GetComponentsInChildren<Renderer>()){
   bool bright=r.name=="Bund"||r.name=="Achse"||r.name=="Rand"||r.name=="Schalter"||r.name=="Marke";
   r.sharedMaterial=bright?trim:shell;
  }
 }
 void InstallSelectors(){
  if(pruefer25){
    for(int i=0;i<3;i++)knobs[i]=steller25[i];
    probe=pruefer25;return;
  }
  var brass=locker.GetComponentInChildren<Grip>().GetComponent<Renderer>().sharedMaterial;
  Transform Part(Transform parent,V pos,V size,string id=""){
   var o=GameObject.CreatePrimitive(PrimitiveType.Cube);
   o.transform.SetParent(parent,false);o.transform.localPosition=pos;o.transform.localScale=size;
   o.GetComponent<Renderer>().sharedMaterial=brass;
   o.name=id;o.GetComponent<Collider>().enabled=id!="";
   return o.transform;
  }
  for(int i=0;i<3;i++){
   var hub=knobs[i]=new GameObject("Steller").transform;
   hub.SetParent(locker,false);hub.localPosition=new V(1.086f,1.39f,11.43f+i*.57f);
   var dial=Instantiate(Resources.Load<GameObject>("R18/Steller"),hub);
   dial.transform.localRotation=Quaternion.Euler(0,0,90);
   FinishMetal(dial.transform);
   Part(hub,new V(-.069f,.034f,0),new V(.012f,.078f,.021f)).GetComponent<Renderer>().sharedMaterial=locker.Find("Paper").GetComponent<Renderer>().sharedMaterial;
   var pick=hub.gameObject.AddComponent<BoxCollider>();pick.center=V.left*.04f;pick.size=new V(.085f,.2f,.2f);
   hub.name="Dial"+i;
  }
  probe=new GameObject("Probe").transform;probe.SetParent(locker,false);
  probe.localPosition=new V(1.08f,1.13f,12);
  Part(probe,new V(-.067f,-.076f,0),new V(.035f,.18f,.035f),"Test");
  Part(probe,new V(-.067f,-.157f,0),new V(.056f,.056f,.24f),"Test");
  Part(probe,V.left*.042f,new V(.084f,.06f,.06f),"Test");
 }
 void TurnControls(float dt){
  for(int i=0;i<3;i++)knobs[i].localRotation=Quaternion.RotateTowards(knobs[i].localRotation,Quaternion.Euler(90*stops[i],0,0),dt*530);
  stroke=Mathf.Max(0,stroke-dt);
  probe.localRotation=Quaternion.Euler(0,0,-55*Mathf.Sin(stroke*6.283185f));
 }
 static readonly int[] pruefung25={1,3,2};
 void TryRail(){
  if(phase!=0||target=="Test"&&stroke>0)return;
  if(target!="Test"){
   int i=target[4]-48;stops[i]=(stops[i]+1)%4;Sound(15,knobs[i].position);return;
  }
  stroke=.5f;
  if(!parts61.turned){Say("Die Welle unten dreht leer. Der Antrieb fehlt.");return;}
  if(dimmed||powerStage<6){Say("Kein Strom am Relais. Der Schalter hängt am Eingang gegenüber der Wache.");return;}
  if(stops[0]!=pruefung25[0]||stops[1]!=pruefung25[1]||stops[2]!=pruefung25[2]){
   int seated=0;
   for(int i=0;i<stops.Length;i++)if(stops[i]==pruefung25[i])seated++;
   Sound(21,probe.position);
   Say(seated==0?"Keiner der drei Riegel greift. Die Stellmarken neben den Rädern prüfen.":
    seated==1?"Ein Riegel greift, zwei noch nicht.":"Zwei Riegel greifen. Eine Stellung fehlt.",2.7f);
   return;
  }
  Sound(22,probe.position);BeginMove(locker);
 }
}
