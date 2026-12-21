using UnityEngine;
using System.Collections.Generic;
using V=UnityEngine.Vector3;

public partial class Survey{
 public Transform[] levelWheel19,levelNeedle19,testWheels19;
 public TextMesh[] dialText19;
 readonly int[] maxTank={10,8,3};
 public Transform resetPump19;
 float resetTime19;
 readonly string[] tankName={"Vorrat","Kolben","Rücklauf"};
 readonly int[] level19={10,0,0};
 readonly float[] shown19=new float[3];
 readonly float[] wheelAngle=new float[3];
 int input19=-1;
 // Older saves recorded the former source-selection step; it no longer has gameplay effect.
 float transfer19;
 int flow19=-1;
 static int PumpDestination19(int wheel)=>(wheel+1)%3;
 string PumpRoute19(int wheel)=>tankName[wheel]+" > "+tankName[PumpDestination19(wheel)];
 void SetPressureNotice19(){
   if(!resetPump19||!resetPump19.parent)return;
   foreach(var label in resetPump19.parent.GetComponentsInChildren<TextMesh>()){
     if(label.text.StartsWith("Erst die abgebende"))label.text=PumpRoute19(0);
     else if(label.text.StartsWith("dann den Empf"))label.text=PumpRoute19(1);
     else if(label.text.StartsWith("endet am Anschlag"))label.text=PumpRoute19(2);
   }
 }
 bool balanced19;
 void ResetWater19(){
   if(levelWheel19==null||levelWheel19.Length!=3)return;
   resetTime19=0;flow19=-1;
   SetPressureNotice19();
   level19[0]=10;level19[1]=level19[2]=0;balanced19=false;input19=-1;transfer19=0;
   for(int j=0;j<3;j++){wheelAngle[j]=0;shown19[j]=level19[j];}
   MoveWater19(2);
 }
 bool AtPump19()=>transform.position.y>-.3f&&transform.position.x>2.71f&&transform.position.x<6.94f&&transform.position.z>11.81f&&transform.position.z<14.61f;
 void ResetPump19(){
   if(balanced19||!AtPump19())return;
   if(!hatchOpen){Say("Tür 04 ist zu. Der Pumpenkontakt ist offen.");return;}
   if(resetTime19>0)return;
   ResetWater19();resetTime19=.55f;RequestStand();Sound(7,resetPump19.position);
   if(running)Debug.Log("FB19 pump reset "+string.Join("/",level19));
 }
 int Pour19(int[] amounts,int from,int to){
   if(from==to)return 0;
   int amount=Mathf.Min(amounts[from],maxTank[to]-amounts[to]);
   amounts[from]-=amount;amounts[to]+=amount;return amount;
 }
 void TestPump19(){
   var queue=new Queue<int[]>();
   var states=new Dictionary<int,int>();var prev=new Dictionary<int,List<int>>();
   int start=1000;states.Add(start,0);queue.Enqueue(new int[]{10,0,0});
   while(queue.Count>0){
     var old=queue.Dequeue();int key=old[0]*100+old[1]*10+old[2];
     for(int a=0;a<3;a++){
       var h=(int[])old.Clone();
       if(Pour19(h,a,PumpDestination19(a))==0)continue;
       if(h[0]+h[1]+h[2]!=10)Debug.LogError("Pump volume changed");
       int k=h[0]*100+h[1]*10+h[2];
       if(!prev.ContainsKey(k))prev[k]=new List<int>();prev[k].Add(key);
       if(!states.ContainsKey(k)){states[k]=states[key]+1;queue.Enqueue(h);}
     }
   }
   var solved=new HashSet<int>();var todo=new Stack<int>();todo.Push(550);
   while(todo.Count>0){
    var k=todo.Pop();if(!solved.Add(k)||!prev.ContainsKey(k))continue;
    foreach(var key in prev[k])todo.Push(key);
   }
   int min=states.ContainsKey(550)?states[550]:-1;
   Debug.Log("FB19 counterweight reachable="+states.Count+" recoverable="+solved.Count+" min="+min);
   if(states.Count!=21||solved.Count!=states.Count||min!=3)Debug.LogError("Pump graph failed");
 }
 string PressurePrompt(){
   if(target=="Rueckstellen")return balanced19?"Gegengewicht eingerastet":"Wasser zurückpumpen";
   if(target=="Druckblatt")return "Anweisung zum Gegengewicht";
   if(!target.StartsWith("Druck"))return "";
   if(balanced19)return "Gegengewicht im Gleichstand";
   int j=target[5]-48;
   if(transfer19>0)return "Wasser läuft";
   return PumpRoute19(j);
 }
 void Transfer19(){
   if(target=="Rueckstellen"){ResetPump19();return;}
   if(target=="Druckblatt"){Open("Druckblatt");return;}
   if(balanced19||transfer19>0||resetTime19>0)return;
   int j=target[5]-48;
   if(!hatchOpen){Say("Die Tür zu 04 muss offen bleiben.");return;}
   int to=PumpDestination19(j);
   if(level19[j]==0){Say(tankName[j]+" ist leer.",1.8f);return;}
   int q=Pour19(level19,j,to);
   if(q<1){Say(tankName[to]+" ist voll.",1.5f);return;}
   wheelAngle[j]+=180;
   transfer19=.67f;flow19=j;
   Sound(15,levelWheel19[j].position);Sound(7,levelWheel19[j].position);
   RequestStand();
   if(running)Debug.Log("Ausgleich "+string.Join("/",level19));
 }
 void MoveWater19(float dt){
   if(levelWheel19==null||levelWheel19.Length!=3)return;
   resetTime19=Mathf.MoveTowards(resetTime19,0,dt);
   if(resetPump19)resetPump19.localPosition=new V(0,-.813f,.083f+Mathf.Sin(resetTime19/.55f*Mathf.PI)*.07f);
   float was=transfer19;
   transfer19=Mathf.MoveTowards(transfer19,0,dt);
   for(int j=0;j<3;j++){
     levelWheel19[j].localRotation=Quaternion.RotateTowards(levelWheel19[j].localRotation,Quaternion.Euler(0,0,wheelAngle[j]),dt*355);
     shown19[j]=Mathf.MoveTowards(shown19[j],level19[j],dt*13);
     levelNeedle19[j].localRotation=Quaternion.Euler(0,0,270*shown19[j]/maxTank[j]-135);
     if(was>0||dt>1)dialText19[j].text=Mathf.RoundToInt(shown19[j])+"  /  "+maxTank[j]+" l";
   }
   if(was>0&&transfer19<=0&&!balanced19&&level19[0]==level19[1]&&level19[2]==0){
    balanced19=true;Sound(12,new V(3.66f,1.9f,14.4f));Say("Beide Kolben stehen gleich. Die Sperre von E 2 ist frei.");
    if(running)Debug.Log("FB19 Gleichstand 5/5/0");
   }
 }
 void PressureUI(){
   if(transform.position.x<2.8f||transform.position.x>6.97f||transform.position.z<9.3f||transform.position.z>14.68f||transform.position.y<-.3f)return;
   if(page!=""||(!target.StartsWith("Druck")&&target!="Rueckstellen"&&transfer19<=0&&resetTime19<=0))return;
   Box(321,28,638,155,shade);
   Text(balanced19?"E 2   ·   Sperre gelöst":!hatchOpen?"Zuerst Tür 04 öffnen":"Ziel: Vorrat 5 l   ·   Kolben 5 l   ·   Rücklauf leer",640,155,19,accent,false,true,596);
   for(int j=0;j<3;j++){
     int x=430+j*209;
     bool active=transfer19>0&&flow19==j;
     var c=active?new Color(.97f,.76f,.38f):ivory;
     Text(PumpRoute19(j),x,43,17,c,active,true,192);
     Text(Mathf.RoundToInt(shown19[j])+" / "+maxTank[j]+" l",x,77,21,c,false,true,174);
     Box(x-72,109,144,5,new Color(.19f,.21f,.19f));Box(x-72,109,144*shown19[j]/maxTank[j],5,c);
   }
 }
 bool PressureSheet(){
   if(page!="Druckblatt")return false;
   GUI.DrawTexture(new Rect(140,32,1000,640),folio);
   Text("Werkstatt    /    Hebewerk E 2",218,92,32,ink,true);Box(218,146,810,2,ink);
   Text("Prüfstellung bei offener Tür 04",218,175,29,ink,true);
   Text("Zwei Kolben tragen das Gegengewicht des Schiebers.\nVorrat und Kolben je 5 Liter. Rücklauf leer.\nDer Vorrat faßt 10 Liter, der Kolben 8, der Rücklauf 3.",218,235,24,ink);
   Text("Jedes Rad pumpt auf einem festen Weg.\n"+PumpRoute19(0)+"   /   "+PumpRoute19(1)+"   /   "+PumpRoute19(2)+"\nDer Übertritt endet, wenn die Quelle leer oder das Ziel voll ist.",218,378,23,ink);
   Text("Zum Neubeginn den Messinggriff unter der Tafel ziehen.",218,552,22,new Color(.53f,.19f,.1f),true);
   Text("E    Schließen",860,595,18,ink);return true;
 }
}
