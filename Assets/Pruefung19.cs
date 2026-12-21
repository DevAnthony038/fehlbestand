using UnityEngine;
using V=UnityEngine.Vector3;

public partial class Survey{
 void WheelAudit(){
   if(testWheels19==null||testWheels19.Length==0)return;
   Physics.SyncTransforms();
   int samples=0,bad=0,ray=0;
   foreach(var wheel in testWheels19){
    V p=wheel.position;
    V front=wheel.forward;
    var c=wheel.GetComponentInChildren<Collider>();
    V eyeLevel=new V(p.x,p.y<0?-1.41f:1.59f,p.z);
    for(int k=0;k<3;k++){
     V lookFrom=eyeLevel+front*1.17f+wheel.right*(k-1)*.178f;
     if(!Physics.Raycast(lookFrom,p-lookFrom,out var hit,1.93f)||hit.collider!=c){
      Debug.LogError("REACH "+c.name+" instead "+(hit.collider?hit.collider.name:"air"));bad++;
     }else ray++;
    }
    for(int turn=0;turn<72;turn++){
     var side=Quaternion.AngleAxis(5*turn,front)*wheel.right;
     void Sphere(string key,V pos,float r){
      samples++;
      foreach(var h in Physics.OverlapSphere(pos,r,~0,QueryTriggerInteraction.Ignore)){
       if(h==c)continue;
       if(++bad<=8)Debug.LogError("SWEEP "+key+" "+c.name+" touches "+h.name+" at "+turn*5+" degrees");
      }
     }
     Sphere("rim",p+side*.169f+front*.009f,.019f);
     Sphere("fingers",p+side*.17f+front*.068f,.057f);
    }
    Debug.Log("FB19 wheel "+c.name+" pivot "+p+" direction "+front);
   }
   Debug.Log("FB19 wheel sweep "+samples+" rim and hand samples, "+ray+" reach tests, "+bad+" obstructions");
 }
}
