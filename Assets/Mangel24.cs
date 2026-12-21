using UnityEngine;
public partial class Survey {
    public Transform lowerRoll24,upperRoll24,crank24,stamp24;
    int hem24;
    float arc24;
    bool found24;
    sealed partial class Stand19 { public int hem; public bool mangle; }
    void SeatMangle24(){
        if(!crank24)return;
        float angle=hem24*90-arc24;
        lowerRoll24.localRotation=crank24.localRotation=Quaternion.Euler(angle,0,0);
        upperRoll24.localRotation=Quaternion.Euler(-angle,0,0);
        if(laundryCloth37)PoseLaundry37(); else stamp24.gameObject.SetActive(found24);
    }
    partial void ResetLaundry19(){hem24=0;arc24=0;found24=false;ResetService26();SeatMangle24();}
    partial void MoreMotion19(ref bool busy){busy|=ServiceBusy26||arc24>0||drawerBusy24||GateMoving24||BookTurning24;}
    partial void ExtraBusy19(ref bool busy){busy|=ServiceBusy26||arc24>0||BookTurning24||GateMoving24||drawerBusy24;}
    partial void MoreState19(Stand19 s,bool restore){
        StoreService26(s,restore);
        if(!restore){s.hem=hem24;s.mangle=found24;return;}
        arc24=0;hem24=s.hem&3;found24=s.mangle;SeatMangle24();
    }
    partial void LaundryTick19(float dt){
        if(arc24<=0)return;
        arc24=Mathf.Max(0,arc24-dt*173);
        SeatMangle24();
        if(arc24==0){Sound(15,crank24.position);RequestStand();}
    }
    partial void LaundryPrompt19(ref string action){
        if(LaundryPrompt37(ref action))return;
        if(target=="Wäschekarte")action="Kennzeichen lesen";
        if(arc24>0)return;
        if(target=="Mangelrad"&&!found24)action="Kurbel weiterdrehen";
        if(target=="Mangeltuch")action=found24?"Wäschezeichen lesen":"Saum am Tuch prüfen";
    }
    partial void LaundryUse19(ref bool used){
        if(LaundryUse37()){used=true;return;}
        if(target=="Wäschekarte"){QueueWords19("Den Streifen unter dem Hahn mit der Bettnummer auswaschen. Dann den blauen Saum mit zwei fehlenden Stichen nach vorn drehen.",5);used=true;return;}
        if(target!="Mangelrad"&&target!="Mangeltuch")return;
        used=true;
        if(arc24>0)return;
        if(found24){Open("Saum24");return;}
        if(target=="Mangelrad"){
            hem24=(hem24+1)%4;arc24=90;Sound(7,crank24.position);return;
        }
        if(!washed26){
            QueueWords19("Noch Seife im Stoff. Im Waschraum brauche ich die Nummer vom Bett mit dem Schlüssel.",4);
            return;
        }
        if(hem24==2){
            found24=true;SeatMangle24();Sound(12,stamp24.position);Open("Saum24");RequestStand();
        }else QueueWords19(hem24==1?"Hier fehlt nur ein Stich. Ich suche zwei nebeneinander.":"Der Saum ist rot. Die Schwester hat den blauen Stoff beschrieben.",3);
        if(running)Debug.Log($"FB24 Saum {hem24} gelesen={found24}");
    }
    void HemCard24(){
        GUI.DrawTexture(new Rect(140,32,1000,640),folio);
        Letterhead19(laundryCloth37?"Ausgabeliste 07 / L":"Wäschezeichen",640,142,47,670,ink,true);
        Text("Raum 13   /   Bett 7                                     21. April, 03.50 Uhr",241,214,24,ink);
        Box(241,266,785,2,ink);
        Text("Eine Marke fehlt. Die Decke trägt noch die Nummer.\nIch habe die Abgänge der Gefangenen abgeschrieben.\nDas Blatt liegt beim Luftverteiler.\n\nFalls sie den Eingang versiegeln, nimm die Hofstiege.\nUnter dem Schild sitzen zwei Stifte.\n\nJohanna",241,294,24,ink);
        Text("E    /    Schließen",640,676,19,ivory,true,true);
    }
}
