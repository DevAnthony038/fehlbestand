using UnityEngine;
using System;

public partial class Survey {
 // A single drawing in millimetres supplies the framed sheet and its reading view.
 public static void Schnittplan(Action<float,float,float,float,bool> line,Action<string,float,float,float,float,bool,bool> type){
   void Rule(float x,float y,float w,float h=1.5f,bool red=false)=>line(x,y,w,h,red);
   void Label(string s,float x,float y,float pts,float w,bool red=false,bool fr=false)=>type(s,x,y,pts,w,red,fr);
   Rule(48,44,904);Rule(48,593,904);Rule(48,44,1.6f,549);Rule(952,44,1.6f,550);
   Rule(48,121,904);Rule(48,486,904);Rule(303,486,1.5f,107);Rule(574,486,1.5f,107);Rule(807,486,1.5f,107);
   Label("Bauzeichnung",208,81,42,268,false,true);Label("Schnitt B    /    Rückluft",554,81,34,344,false,true);Label("BAU   17",845,81,24,174);
   Label("06    Verteilung",218,176,31,260,false,true);
   Label("E  2      /      Rückluft",699,207,28,305,true);
   for(int j=0;j<2;j++){Rule(376+j*10,150,3,66-j*10,true);Rule(376+j*10,213-j*10,148-j*10,3,true);}
   Rule(83,261,251,3);
   for(int j=0;j<16;j++){Rule(332+20*j,261+j*10,2.8f,12);Rule(332+20*j,271+j*10,21,2.8f);}
   Rule(652,421,251,3);
   Label("U 1    Sammelstelle",794,366,26,276,false,true);
   Label("Leitung über dem Antritt.",238,353,23,316);
   Label("In Fassung C ist die Treppe",238,386,23,317);
   Label("als zugemauert verzeichnet.",238,419,23,321);
   Label("Bauwerk",173,514,19,160);Label("Schutzraum 17",173,555,27,214,false,true);
   Label("Bearbeitung",436,514,19,177);Label("Einbau",436,555,27,154,false,true);
   Label("Stand",691,514,19,171);Label("14. VI. 1943",691,555,26,202);
   Label("Blatt",876,514,19,118);Label("B  /  2",876,555,25,114,true);
 }
 void Schnittblatt19(){
    var red=new Color(.48f,.173f,.1f);
    var title=new GUIStyle(GUI.skin.label){font=blackletter,alignment=TextAnchor.MiddleCenter,wordWrap=false};
    Schnittplan((x,y,w,h,r)=>Box(140+x,32+y,w,h,r?red:ink),
     (s,x,y,pts,width,r,fr)=>{
       if(!fr)Text(s,140+x,32+y-.66f*pts,(int)pts,r?red:ink,false,true,width);
       else{
         title.normal.textColor=ink;title.fontSize=(int)pts;
         GUI.Label(new Rect(140+x-width*.5f,32+y-pts,width,pts*2),s,title);
       }
     });
 }
}
