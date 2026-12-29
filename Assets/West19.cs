using UnityEngine;
using V=UnityEngine.Vector3;

public partial class Survey {
 public Fluegel washDoor19,wardDoor19;
 public Transform mirror19,mirrorHit19,silver19,lockerSeven19,bedKey19;
 public Material mirrorFinish19;
 Material glass19,mirrored19;
 Camera viewMirror19;
 RenderTexture reflection19;
 bool numberedHolders19;
 bool hasMirror19,bedToken19,unbolted19,letterOpen19,search19,returning19,letterRead19;
 float letterAngle19,focusTime19,shift19,shiftZ19,button19;
 V beforeMirror19;
 Quaternion beforeLook19;
 int slot19,row19;
 Vector2 heldDir19;
 const int BedNumber19=7;
 static readonly int[,] BedTags19={{4,6,9},{12,8,5},{BedNumber19,10,11}};
 string reflectionMessage19="";
 bool LetterMoving19=>Mathf.Abs(letterAngle19-(letterOpen19?1:0))>.0005f;
 void SeatWest19(){
   letterAngle19=letterOpen19?1:0;
   lockerSeven19.localRotation=Quaternion.Euler(0,-98*letterAngle19,0);
   mirror19.gameObject.SetActive(!hasMirror19);mirrorHit19.gameObject.SetActive(!hasMirror19);
   bedKey19.gameObject.SetActive(!bedToken19);
 }
 void ResetWest19(){
   mirrorEquipped19=hasMirror19=bedToken19=unbolted19=letterOpen19=letterRead19=search19=returning19=false;
   if(!mirror19)return;
   if(!glass19)glass19=silver19.GetComponent<Renderer>().sharedMaterial;
   mirror19.SetPositionAndRotation(new V(-6.148f,.978f,12.511f),Quaternion.Euler(-90,-104,0));
   silver19.GetComponent<Renderer>().sharedMaterial=glass19;
   SeatWest19();
   ResetLaundry19();
 }
 partial void ResetLaundry19();
 partial void LaundryTick19(float dt);
 partial void LaundryPrompt19(ref string action);
 partial void LaundryUse19(ref bool used);
 void WestTick19(float dt){
   if(LetterMoving19){
    float angle=Mathf.MoveTowards(letterAngle19,letterOpen19?1:0,dt*1.35f);
    var p=lockerSeven19.parent.InverseTransformPoint(transform.position);
    if(p.z<.004f||p.z>1.17f||p.x<-.634f||p.x>.56f){
      letterAngle19=angle;
      lockerSeven19.localRotation=Quaternion.Euler(0,-98*Mathf.SmoothStep(0,1,letterAngle19),0);
    }
   }
   if(wheelPick76)wheelPick76.enabled=!parts61.crank&&letterOpen19&&letterAngle19>.9f;
   LaundryTick19(dt);
 }
 string WestPrompt19(){
   if(target=="Feldpost")return LetterMoving19?"":letterOpen19?"Spind schließen":parts61.wardOpen?"Spind 7 öffnen":"Schloss von Spind 7 prüfen";
   if(target=="Naht")return "Wäschezeichen prüfen";
   if(target=="Spiegel")return "Taschenspiegel nehmen";
   if(target=="Bettrost")return bedToken19?"":hasMirror19?"Spiegel unter den Rost halten":"Schlüsselhalter prüfen";
   if(facing&&!facing.Busy&&!facing.open){
    if(facing==washDoor19&&!bedToken19)return "Schloß prüfen";
    if(facing==wardDoor19&&!unbolted19)return transform.position.x< -7.1f?"Riegel lösen":"Tür prüfen";
   }
   string a="";LaundryPrompt19(ref a);return a;
 }
 bool UseWest19(){
   if(target=="Spiegel"){
     Sound(7,mirror19.position);hasMirror19=true;mirror19.gameObject.SetActive(false);mirrorHit19.gameObject.SetActive(false);
     EquipMirror19();Say("Ein Taschenspiegel. Mit 3 nehme ich ihn in die Hand.");return true;
   }
   if(target=="Feldpost"){
     if(!parts61.wardOpen){Inspect61(View61.Locker);return true;}
     if(!LetterMoving19){
      var p=lockerSeven19.parent.InverseTransformPoint(transform.position);
      if(p.z<1.17f&&p.x>-.634f&&p.x<.56f){Say("Die Tür schwenkt nach außen.");return true;}
      letterOpen19=!letterOpen19;Sound(7,lockerSeven19.position);
     }
     return true;
   }
   if(target=="Brief")letterRead19=true;
   if(target=="Naht"){Say("Das Wäschezeichen trägt dieselbe Nummer wie Bett und Spind: 07.");return true;}
   if(target=="Bettrost"){
    if(!bedToken19){
     if(!hasMirror19)Say("Die Schrift sitzt auf der Unterseite. Von hier sehe ich nichts.");
     else BeginSearch19();
    }
    return true;
   }
   if(facing&&!facing.Busy&&!facing.open){
    if(facing==washDoor19&&!bedToken19){Say("Wäschekammer. Der Ersatzschlüssel gehört zum Wäschedienst. Die Bettnummer steht auf dem Schlüsselhalter.");return true;}
    if(facing==wardDoor19&&!unbolted19){
      if(transform.position.x> -7.1f){Say("Von der anderen Seite verriegelt.");return true;}
      unbolted19=true;Sound(7,facing.handle.position);
    }
   }
   bool used=false;LaundryUse19(ref used);return used;
 }
 void NumberHolders19(){
   if(numberedHolders19||!bedKey19||!printFace||!stencil)return;
   var kit=bedKey19.parent.parent;
   foreach(Transform holder in kit){
    if(holder.name!="Schlaufe")continue;
    int x=Mathf.RoundToInt(holder.localPosition.x/.244f),z=Mathf.RoundToInt(holder.localPosition.z/.19f);
    if(x < -1 || x > 1 || z < -1 || z > 1)continue;
    foreach(Transform mark in holder)
     if(mark.name=="Papier"||mark.name=="Nahtblau"||mark.name=="Feld")mark.gameObject.SetActive(false);
    var plate=new GameObject("Halter-Nummer");plate.layer=holder.gameObject.layer;
    plate.transform.SetParent(holder,false);
    plate.transform.SetLocalPositionAndRotation(new V(0,-.021f,-.044f),Quaternion.Euler(-90,0,180));
    var number=plate.AddComponent<TextMesh>();
    number.text=BedTags19[x+1,z+1].ToString("00");number.font=printFace;number.fontSize=84;
    number.characterSize=.012f;number.color=ivory;number.anchor=TextAnchor.MiddleCenter;
    number.GetComponent<Renderer>().sharedMaterial=stencil;
   }
   numberedHolders19=true;
 }
 void BeginSearch19(){
   if(search19)return;
   NumberHolders19();
   if(!viewMirror19){
    viewMirror19=new GameObject("Spiegelbild").AddComponent<Camera>();viewMirror19.enabled=false;
    reflection19=new RenderTexture(512,512,24,RenderTextureFormat.Default);reflection19.antiAliasing=2;
    reflection19.Create();viewMirror19.targetTexture=reflection19;viewMirror19.aspect=1;
    viewMirror19.cullingMask=1<<28;viewMirror19.fieldOfView=36;viewMirror19.nearClipPlane=.065f;viewMirror19.farClipPlane=3.5f;
    viewMirror19.clearFlags=CameraClearFlags.SolidColor;viewMirror19.backgroundColor=new Color(.045f,.055f,.053f);
    mirrored19=new Material(mirrorFinish19);mirrored19.mainTexture=reflection19;
   }
   EquipMirror19();
   search19=true;returning19=false;slot19=row19=0;focusTime19=shift19=shiftZ19=button19=0;
   beforeMirror19=eye;beforeLook19=cam.transform.rotation;heldDir19=Vector2.zero;
   reflectionMessage19="Am Bettgestell steht 07. Welcher Halter trägt dieselbe Nummer?";
   mirror19.gameObject.SetActive(true);silver19.GetComponent<Renderer>().sharedMaterial=mirrored19;
   Sound(7,new V(-4.624f,.39f,17.4f));
 }
 void Reflect19(){
    var n=mirror19.forward;
    var c=mirror19.position+n*.0098f;
    var from=eye-2*V.Dot(eye-c,n)*n;
    var rot=Quaternion.LookRotation(c-from,V.Reflect(cam.transform.up,n));
    viewMirror19.transform.SetPositionAndRotation(from,rot);
    Shader.SetGlobalFloat("_MirrorGlow19",1);
    try{viewMirror19.Render();}finally{Shader.SetGlobalFloat("_MirrorGlow19",0);}
    mirrored19.SetMatrix("_Reflektiert19",viewMirror19.projectionMatrix*viewMirror19.worldToCameraMatrix);
 }
 void Search19(float dt,Vector2 move,bool use,bool exit){
    if(exit)returning19=true;
    focusTime19=Mathf.MoveTowards(focusTime19,returning19?0:1,dt*(reduced19?5:1.26f));
    float f=Mathf.SmoothStep(0,1,focusTime19);
    if(focusTime19==1&&!returning19){
     button19-=dt;
     if(move.sqrMagnitude<.35f)button19=0;
     else if(button19<=0||Vector2.Dot(move,heldDir19)<.5f){
       slot19=Mathf.Clamp(slot19-Mathf.RoundToInt(move.x),-1,1);
       row19=Mathf.Clamp(row19-Mathf.RoundToInt(move.y),-1,1);
       heldDir19=move;button19=.39f;Sound(7,mirror19.position);
     }
     if(use&&Mathf.Abs(shift19-slot19)+Mathf.Abs(shiftZ19-row19)<.011f){
       if(BedTags19[slot19+1,row19+1]==BedNumber19){
        bedToken19=true;bedKey19.gameObject.SetActive(false);returning19=true;
        Sound(15,mirror19.position);Say("Auf dem Bart ist noch die Sieben zu sehen.");
       }else{
        reflectionMessage19="Dieser Halter gehört zu einem anderen Bett.";Sound(7,mirror19.position);
       }
       if(running)Debug.Log("FB19 mirror slot="+slot19+" row="+row19+" key="+bedToken19);
     }
    }
    shift19=Mathf.MoveTowards(shift19,slot19,dt*4.77f);
    shiftZ19=Mathf.MoveTowards(shiftZ19,row19,dt*4.77f);
    var center=new V(-4.624f+.244f*shift19,.263f,17.04f+.19f*shiftZ19);
    var end=center+new V(0,.021f,.649f);
    cam.transform.SetPositionAndRotation(V.Lerp(beforeMirror19,end,f),Quaternion.Slerp(beforeLook19,Quaternion.LookRotation(center-end),f));
    cam.fieldOfView=Mathf.Lerp(68,23,f);
    mirror19.SetPositionAndRotation(center+V.forward*(.35f*(1-f)),Quaternion.Euler(-44,0,0));
    Reflect19();
    if(returning19&&focusTime19==0){
      silver19.GetComponent<Renderer>().sharedMaterial=glass19;
      mirror19.gameObject.SetActive(false);search19=false;returning19=false;target="";RequestStand();
    }
 }
 void MirrorOverlay19(){
   InkLamp19();
   if(focusTime19<1)return;
   if(!returning19 && Mathf.Abs(shift19-slot19)+Mathf.Abs(shiftZ19-row19)<.011f){
    Box(580,510,120,47,shade);
    Text("HALTER  "+BedTags19[slot19+1,row19+1].ToString("00"),640,522,20,ivory,true,true,116);
   }
   Box(147,588,986,86,shade);
   Text(reflectionMessage19,640,598,22,ivory,true,true);
   Text("W A S D    Spiegel führen            E    Schlüssel prüfen            Esc    Aufstehen",640,633,19,accent,false,true);
 }
 sealed partial class Stand19{
   public bool mirror,wardkey,openedWard,openedLetter,letterRead,heldMirror;
 }
 partial void MoreState19(Stand19 s,bool restore);
 partial void MoreMotion19(ref bool busy);
 partial void StandExtension(Stand19 s,bool restore){
   if(restore){
    hasMirror19=s.mirror;mirrorEquipped19=s.mirror&&s.heldMirror;if(mirrorEquipped19)torch=uvOn=false;bedToken19=s.wardkey;unbolted19=s.openedWard;letterOpen19=s.openedLetter;letterRead19=s.letterRead;SeatWest19();
   }else{
    s.mirror=hasMirror19;s.heldMirror=mirrorEquipped19;s.wardkey=bedToken19;s.openedWard=unbolted19;s.openedLetter=letterOpen19;s.letterRead=letterRead19;
   }
   MoreState19(s,restore);
 }
 partial void IsMoving19(ref bool busy){
   busy|=search19||LetterMoving19;MoreMotion19(ref busy);
 }
}
