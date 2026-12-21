using UnityEngine;
using V=UnityEngine.Vector3;
public partial class Survey {
 public Transform slide22,guard22,false22,exit22;
 int records22,count22;
 float shot22;
 bool stair22;
 void Reset22(){
  records22=count22=0;stair22=false;shot22=0;
  if(!exit22)return;
  guard22.gameObject.SetActive(false);
  Fit24(false);
 }
 string Ask22(){
  if(target.StartsWith("Lade24"))return Unlatched24(target[6]-'0')?"Schubfach schließen":"Schubfach aufziehen";
  switch(target){
   case "Liste22":return "Abgangsliste lesen";
   case "Auszug22":return (records22&2)==0?"Kopfzahl einstellen":Unlatched24(4)?"Schubfach schließen":"Nachtrag herausziehen";
   case "Plan22":return "Grundriss vergleichen";
   case "TorA22":case "TorB22":return "Weg "+target[3]+" prüfen";
  }
  return "";
 }
 bool Use22(){
  if(Ask22()=="")return false;
  if(target.StartsWith("Lade24")){ToggleDrawer24(target[6]-'0');return true;}
  switch(target){
   case "Liste22":records22|=1;StartList24();break;
   case "Auszug22":
    if((records22&1)==0){Say("Eine Zahl fehlt. Ich brauche die Abgangsliste.");break;}
    if(drawerBusy24)break;
    if(Unlatched24(4)){ToggleDrawer24(4);break;}
    if(!ClearDrawer24(4))break;
    if((records22&2)!=0){ToggleDrawer24(4);Open("Auszug22");}
    else {rejected24=false;EnterDial26();}
    break;
   case "Plan22":if((records22&2)!=0)records22|=4;Open("Plan22");break;
   default:
    if(stair22){QueueWords19("Die Hofstiege ist frei.",2);break;}
    if(records22!=7){Say("Erst die Liste, den Nachtrag und den Plan vergleichen.");break;}
    if(!Save19())QueueWords19("Der letzte Stand ließ sich nicht sichern.",4);
    Open(target);break;
  }
  return true;
 }
 bool Choice22(float dt,bool press,bool enter,bool escape){
  if(ReadChoice26(escape,press,enter))return true;
  if(page=="Zahl22"){
   if(escape){LeaveDial26(false);return true;}
   if(!running){
    float wheel=Input.mouseScrollDelta.y;
    if(Input.GetKeyDown(KeyCode.LeftArrow)||wheel<0)Dial22(-1);
    if(Input.GetKeyDown(KeyCode.RightArrow)||wheel>0)Dial22(1);
   }
   if(press||enter)CheckTotal24();
   return true;
  }
  if(page=="Wache22"){
   shot22+=dt;WatchPose24(shot22);
   if(shot22>=1.45f){
    defeat26=0;Open("Verloren");
    var a=AudioClip.Create("Schuss",17640,1,44100,false);
    var data=new float[17640];var rand=new System.Random(22);
    for(int j=0;j<data.Length;j++)data[j]=(float)(rand.NextDouble()-.5)*Mathf.Exp(-j/2100f);
    a.SetData(data,0);AudioSource.PlayClipAtPoint(a,eye,effects);Destroy(a,1);
    Debug.Log("FB22 Verloren");
   }
   return true;
  }
  if(page=="Verloren"){
   defeat26+=dt;
   Shader.SetGlobalFloat("_Loss26",Ease24(defeat26,0,.98f));
   if((enter||press)&&defeat26>=.64f)Retry23();
   return true;
  }
  if(page!="TorA22"&&page!="TorB22")return false;
  if(escape||press)Open("");
  else if(enter){
   Sound(7,eye);
   StartReach26(page,page=="TorA22"?falseHandle24:exitHandle24,new V(-.105f,0,-.119f),.674f);
   if(page=="TorA22"){
    entering24=true;gate24=0;guard22.gameObject.SetActive(true);
    shot22=0;WatchPose24(0);Open("Wache22");
   }else{stair22=true;gate24=0;Open("");Debug.Log("FB22 service stair");}
  }
  return true;
 }
 void Retry23(){
  entering24=false;gate24=0;SetGate24(true,0);guard22.gameObject.SetActive(false);Open("");
  Debug.Log("FB22 retry "+transform.position+" records="+records22);
 }
 void Dial22(int n){slideKnob26=.188f*n;rejected24=false;count22=(count22+n+20)%20;Foley26("Marke",eye,.51f,true);}
 bool Paper22(){
  if(page=="Zahl22"){
   CounterDial24();return true;
  }
  if(page=="Wache22"||BookTurning24||page=="Auszug22"&&drawerBusy24)return true;
  if(page=="Verloren"){
   Defeat26();
   return true;
  }
  if(!page.EndsWith("22"))return false;
  if(page.StartsWith("Tor"))GateQuestion24();else ReadRegister24();
  return true;
 }
}
