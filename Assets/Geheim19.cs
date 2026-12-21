using UnityEngine;
using V=UnityEngine.Vector3;

public partial class Survey {
 public Transform[] bookPins19,bails26;
 Transform BookBail26(int i)=>bails26!=null&&i>=0&&i<bails26.Length?bails26[i]:null;
 bool bookOpen19;
 int pin19=-1;
 float pull19;
 bool latch19;
 const float Travel19=1.87f;
 bool ShelfInMotion19=>Mathf.Abs(shelfH.position.z-(bookOpen19?Travel19:0))>.0005f;
 void SeatPin29(int i,float angle){
  // Der Rücken muss vor dem Kippen unter dem Fachboden hervor.
  bookPins19[i].localPosition=V.forward*(.043f*Mathf.Clamp01(angle/9f));
  bookPins19[i].localRotation=Quaternion.Euler(angle,0,0);
 }
 void SeatBooks19(){
  latch19=bookOpen19;pin19=-1;pull19=0;
  if(bails26!=null)foreach(var t in bails26)if(t)t.localRotation=Quaternion.identity;
  if(bookPins19!=null)for(int i=0;i<bookPins19.Length;i++)SeatPin29(i,i==2&&bookOpen19?22:0);
  shelfH.position=V.forward*(bookOpen19?Travel19:0);
 }
 string BookPrompt19(){
  if(pin19>=0||ShelfInMotion19)return "";
  if(target=="Regalzug")return bookOpen19?"Regal schließen":"Regal zurückschieben";
  if(target.Length!=5||!target.StartsWith("Band"))return "";
  int i=target[4]-48;
  if(i<0||i>2||bookPins19==null||i>=bookPins19.Length||!bookPins19[i])return "";
  if(bookOpen19)return i==2?"Band zurückdrücken":"";
  return new[]{"Wachbuch","Belegung","Fundsachen"}[i]+" vorziehen";
 }
 bool PullBook19(){
  if(BookPrompt19()=="")return false;
  bool back=target=="Regalzug";
  var p=transform.position;
  if(p.x>15.77f&&p.x<17.16f&&p.z>=12.86f&&p.z<17.28f){
   Say("Hier stehe ich dem Regal im Weg.");return true;
  }
  pin19=back?2:target[4]-48;
  pull19=0;
  latch19=bookOpen19;
  Foley26("Griff",eye+cam.transform.forward,.62f);
  if(!assigned)Say("Der Ring sitzt fest. Unter dem Meldepult läuft ein Draht zum Regal.");
  else if(pin19!=2)Say("Der Einband federt zurück.");
  if(running)Debug.Log("FB19 "+target+" interlock="+assigned+" open="+bookOpen19);
  return true;
 }
 void BookMotion19(float dt){
  if(pin19>=0){
   pull19+=dt;
   var k=Ease24(pull19,.166f,.451f);
   var tug=Ease24(pull19,.091f,.246f)*(1-Ease24(pull19,.398f,.67f));
   var bail=BookBail26(pin19);
   if(bail)bail.localRotation=Quaternion.Euler(-68*tug+6*Mathf.Sin(2*Mathf.PI*Ease24(pull19,.608f,.78f)),0,0);
   bool release=assigned&&pin19==2;
   if(!release)k*=Mathf.SmoothStep(1,0,Mathf.Clamp01((pull19-.43f)/.32f));
   float angle=latch19?22*(1-k):(release?22:assigned?11:3)*k;
   SeatPin29(pin19,angle);
   if(pull19>=.78f){
    if(bail)bail.localRotation=Quaternion.identity;
    Foley26("Marke",bail?bail.position:bookPins19[pin19].position,.379f);
    pin19=-1;
    if(release){
     bookOpen19=!latch19;
     Sound(12,new V(16.55f,-1.45f,14.4f));
     RequestStand();
    }
   }
  }
  var p=transform.position;
  if(ShelfInMotion19&&p.x>15.77f&&p.x<17.16f&&p.z>12.85f&&p.z<17.27f){
   float dz=p.z-(14.15f+shelfH.position.z);
   if(bookOpen19&&dz>0&&dz<1.38f||!bookOpen19&&dz<0&&dz>-1.38f)return;
  }
  var prev=shelfH.position.z;
  float goal=bookOpen19?Travel19:0;
  float speed=.38f+.96f*Mathf.Clamp01(Mathf.Min(prev,Travel19-prev)*4.2f);
  shelfH.position=V.forward*Mathf.MoveTowards(prev,goal,speed*dt);
  if(running&&prev!=shelfH.position.z)CheckTrack(shelfH,shelfH.position.z/Travel19);
  if(prev!=shelfH.position.z&&!ShelfInMotion19){Sound(7,new V(16.4f,-2.61f,14.15f+goal));RequestStand();}
 }
}
