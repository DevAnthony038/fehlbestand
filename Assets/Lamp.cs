using UnityEngine;
using V=UnityEngine.Vector3;

public partial class Survey{
 Transform uvLamp;
 bool acquired,uvOn,selectedUV19;
 int ignoreClick19;
 float lampBadge25;
 int Slot25=>mirrorEquipped19?3:uvOn?2:torch?1:0;
 void SelectLamp25(int n,bool busy=false){
    if(n==2&&!acquired||n==3&&!hasMirror19||page!=""||wake<5||busy||Time.frameCount<=ignoreClick19||WorkInHand19())return;
    if(n==3){EquipMirror19();return;}
    if(n==0&&mirrorEquipped19){mirrorEquipped19=false;RequestStand();return;}
    if(n==0){inspect19=0;if(Slot25!=0)SwitchLamp19(0);return;}
    if(n==Slot25)return;
    SwitchLamp19(n);
 }
 void Cycle25(int by,bool busy=false){
    int next=Slot25;
    do{next=(next+(by>0?1:3))%4;}while(next==2&&!acquired||next==3&&!hasMirror19);
    SelectLamp25(next,busy);
 }
 bool WorkInHand19(){
    bool other=false;ExtraBusy19(ref other);
    return other||Stepping26||TransportBusy26||LockerBusy26||moving||transfer19>0||input19>=0||resetTime19>0||activeBin19>=0||ChestMoving19||pin19>=0||ShelfInMotion19||
           ring19>0||LetterMoving19||search19||barStroke>0||stroke>0||blackout>0||comparing||ascending||pulled19>=0||
           System.Array.Exists(leaves,t=>t.Busy);
 }
 partial void ExtraBusy19(ref bool busy);
 // 0 is the primary mouse button, 1 and 2 are the dedicated L and F shortcuts.
 void SwitchLamp19(int key,bool usingObject=false){
   if(page!=""||wake<5||blackout>0||search19||comparing||ascending)return;
   if(usingObject||Time.frameCount<=ignoreClick19||WorkInHand19())return;
   if(key==0&&mirrorEquipped19)return;
   bool filter=key==2||key==0&&selectedUV19;
   if(filter&&!acquired)return;
   mirrorEquipped19=false;inspect19=0;selectedUV19=filter;lampBadge25=1.36f;
   if(filter){uvOn=!uvOn;torch=false;}
   else {torch=!torch;uvOn=false;}
   if(!uvTool19)uvLamp.gameObject.SetActive(uvOn);
   TorchClick26(filter,uvOn||torch);
   RequestStand();
 }
 void LampTest19(bool owned){
   var old=page;var oldTarget=target;int oldFrame=ignoreClick19;
   bool oldMirror=hasMirror19,oldEquipped=mirrorEquipped19;hasMirror19=mirrorEquipped19=false;
   ignoreClick19=-1;torch=uvOn=selectedUV19=false;
   bool ok=owned==acquired;
   Cycle25(1);ok&=Slot25==1;
   Cycle25(1);ok&=Slot25==(owned?2:0);
   if(owned)Cycle25(1);
   Cycle25(-1,true);ok&=Slot25==0;
   SelectLamp25(2);ok&=Slot25==(owned?2:0);
   SelectLamp25(0);ok&=Slot25==0;
   Cycle25(-1);ok&=Slot25==(owned?2:1);
   Open("Tag");Cycle25(1);ok&=Slot25==(owned?2:1);
   Open("");ignoreClick19=-1;SelectLamp25(0);ok&=Slot25==0;
   torch=uvOn=selectedUV19=false;
   if(ok)Debug.Log("FB25 wheel and direct selection, free hands, UV="+owned);
   SwitchLamp19(2);ok&=uvOn==owned&&selectedUV19==owned;
   SwitchLamp19(1);ok&=torch&&!uvOn&&!selectedUV19;
   SwitchLamp19(0);ok&=!torch&&!uvOn;
   SwitchLamp19(0);ok&=torch&&!uvOn;
   SwitchLamp19(0,true);SwitchLamp19(2,true);SwitchLamp19(1,true);ok&=torch&&!uvOn;
   Open("Pause");SwitchLamp19(0);ok&=torch;
   Open("");SwitchLamp19(0);ok&=torch;ignoreClick19=-1;
   SwitchLamp19(0);ok&=!torch;
   if(owned){
     SwitchLamp19(2);ok&=uvOn&&!torch;
     SwitchLamp19(0);ok&=!uvOn&&selectedUV19;
     SwitchLamp19(0);ok&=uvOn&&!torch;
     Open("Tag");SwitchLamp19(0);ok&=uvOn;
     Open("");ignoreClick19=-1;SwitchLamp19(1);ok&=torch&&!uvOn;
     SwitchLamp19(2);ok&=uvOn&&!torch;
   }
   bool postTorch=torch, postUV=uvOn, postSelected=selectedUV19;
   torch=uvOn=selectedUV19=false;
   SelectLamp25(3);bool mirrorOK=Slot25==0;
   hasMirror19=true;SelectLamp25(3);mirrorOK&=Slot25==3&&!torch&&!uvOn;
   Cycle25(1);mirrorOK&=Slot25==0;
   Cycle25(-1);mirrorOK&=Slot25==3;
   SelectLamp25(1);mirrorOK&=Slot25==1&&!mirrorEquipped19;
   SelectLamp25(3);SelectLamp25(0);mirrorOK&=Slot25==0;
   if(mirrorOK)Debug.Log("FB39 mirror ownership, direct selection, wheel, lamp switch and empty hands passed");
   ok&=mirrorOK;torch=postTorch;uvOn=postUV;selectedUV19=postSelected;
   hasMirror19=oldMirror;mirrorEquipped19=oldEquipped;if(oldEquipped)torch=uvOn=false;
   target=oldTarget;page=old;ignoreClick19=oldFrame;
   if(!ok)Debug.LogError("Mouse lamp state failed");
   else Debug.Log("FB19 lamp input handler passed, UV in inventory="+owned+", click, keyboard, use, pause, resume, reading");
 }
 void FitLamp(){
  var shelf=new GameObject("Gerätespind").transform;
  shelf.position=new V(6.55f,0,3.86f);
  shelf.rotation=Quaternion.Euler(0,-90,0);
  bool modeled=GameObject.Find("Pruefschrank")!=null;
  var metal=locker.Find("Locker").GetComponent<Renderer>().sharedMaterial;
  void Panel(float x,float y,float z,float w,float h,float d,float angle=0){
   var o=GameObject.CreatePrimitive(PrimitiveType.Cube);
   o.transform.SetParent(shelf,false);o.transform.localPosition=new V(x,y,z);
   o.transform.localScale=new V(w,h,d);o.transform.localRotation=Quaternion.Euler(0,angle,0);
   o.GetComponent<Renderer>().sharedMaterial=metal;
   o.GetComponent<Renderer>().enabled=!modeled;
  }
  Panel(0,.96f,-.21f,.64f,1.92f,.025f);
  foreach(float sign in new[]{-1f,1f})Panel(.31f*sign,.96f,0,.025f,1.92f,.45f);
  foreach(float y in new[]{.08f,.96f,1.89f})Panel(0,y,0,.62f,.04f,.45f);
  Panel(0,.52f,.22f,.62f,.88f,.03f);
  if(!lockerDoor26)Panel(-.414f,1.43f,.515f,.62f,.87f,.027f,70);
  if(uvTool19){uvLamp=uvTool19;return;}
  uvLamp=Instantiate(Resources.Load<GameObject>("R18/Prueflampe")).transform;
  FinishMetal(uvLamp);uvLamp.name="Prueflampe";
  var c=uvLamp.gameObject.AddComponent<BoxCollider>();c.size=new V(.16f,.26f,.16f);
 }
 void ReturnLamp(){
  lampBadge25=0;acquired=uvOn=selectedUV19=false;uvLamp.SetParent(null);if(uvScale61!=V.zero)uvLamp.localScale=uvScale61;uvLamp.gameObject.SetActive(true);
  uvLamp.GetComponent<BoxCollider>().enabled=true;
  uvLamp.SetPositionAndRotation(new V(6.418f,uvTool19?1.103f:1.063f,3.86f),uvTool19?Quaternion.Euler(-90,0,0):Quaternion.identity);
 }
 void CollectLamp(){
  mirrorEquipped19=false;lampBadge25=2;acquired=selectedUV19=true;torch=false;inspect19=1.25f;uvLamp.GetComponent<BoxCollider>().enabled=false;
  uvLamp.SetParent(cam.transform,false);if(uvScale61!=V.zero)uvLamp.localScale=uvScale61;uvLamp.localPosition=new V(.19f,-.145f,.33f);
  uvLamp.localRotation=Quaternion.Euler(82,-16,0);
  uvLamp.gameObject.SetActive(false);Foley26("Griff",eye,.82f,true);Say("Prüflampe. Mit dem Mausrad wechseln. F schaltet das Filterlicht ein.");
 }
 void ToggleUV(){
  if(!acquired)return;
  selectedUV19=true;uvOn=!uvOn;inspect19=0;if(!uvTool19)uvLamp.gameObject.SetActive(uvOn);
  if(uvOn){torch=false;mirrorEquipped19=false;}
 }
 void LampIcon(){
  var tint=uvOn?new Color(.78f,.72f,1):new Color(.91f,.86f,.72f,.72f);
  for(int y=0;y<40;y+=acquired?1:4){
   int w=y<10?10:6;
   Box(65-w,513+y,2,2,tint);Box(65+w,513+y,2,2,tint);
   if(y==0||y==8||y>=38)Box(65-w,513+y,2*w,2,tint);
  }
  if(acquired)Text("F",66,560,16,tint,true,true);
 }
}
