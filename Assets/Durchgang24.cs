using UnityEngine;

public partial class Survey {
    bool rejected24;
    readonly Color registerInk24=new Color(.176f,.224f,.239f);
    readonly Color pencil24=new Color(.402f,.144f,.087f);
    void ReadRegister24(){
        GUI.DrawTexture(new Rect(140,32,1000,640),folio);
        bool ledger=page=="Liste22",plan=page=="Plan22";
        Text(ledger?"SAMMELSTELLE    /    BLATT  7":plan?"OBERE SCHLEUSE    /    ABSCHRIFT":"LUFTSCHUTZLEITUNG    /    NACHTDIENST",218,79,20,ink,true);
        Text(ledger?"21. IV. 45     04.10":plan?"18. IV. 45":"21. IV. 45     04.20",961,79,20,ink,false,true,196);
        Box(213,119,855,2,ink);
        Letterhead19(ledger?"Abgangsbuch":plan?"Lageplan":"Nachtrag zur Lage der Ausgänge",640,176,44,728,ink,true);
        if(ledger){
            Text("Zeit",233,237,20,ink,true);
            Text("Eintragung",400,237,20,ink,true);
            Box(215,271,846,2,ink);
            Box(362,225,1.4f,198,ink);
            Text("04.05",235,287,25,ink);
            Text("Elf Erwachsene mit Marke abgegangen.",401,287,25,ink);
            Box(215,336,846,1,new Color(.18f,.12f,.089f,.5f));
            Text("04.10",235,351,25,pencil24);
            Text("Nachgetragen     /     Emilie Winter, Kind, ohne Marke",401,351,24,pencil24);
            Box(215,421,846,2,ink);
            Text("Emilie ging zwischen den anderen, auf meinen Arm gestützt.\nBei der Abgabe jeden Kopf zählen. Die Marken reichen nicht aus.",231,445,24,ink);
            Text("Berichtigung im mittleren Schubfach der Leitung.",231,556,22,ink);
            Text("J. Reuter",891,550,27,pencil24);
        }else if(plan){
            for(int i=0;i<2;i++){
                int x=421+438*i;
                Text(i==0?"HOFSTIEGE":"WACHRAUM",x,231,25,registerInk24,true,true,292);
                Box(x-129,214,258,2,registerInk24);
                Box(x-129,214,2,99,registerInk24);Box(x+127,214,2,99,registerInk24);
                Box(x-129,311,100,2,registerInk24);Box(x+29,311,100,2,registerInk24);
                Text(i==0?"A":"B",x,272,34,registerInk24,true,true,82);
                Box(x-2,324,4,43,registerInk24);
            }
            Box(419,366,442,4,registerInk24);
            Box(638,370,4,53,registerInk24);
            for(int j=0;j<12;j++)Box(638-j,376+1.55f*j,4+2*j,2,registerInk24);
            Text("ZUGANG",640,431,23,registerInk24,true,true);
            Box(213,495,855,1.6f,ink);
            Text((records22&2)==0?"Das Blatt ist so dünn, dass die Linien auf der Rückseite durchscheinen.":"Die Buchstaben widersprechen dem Nachtrag. Ich muss die Stifte zählen.",640,533,23,pencil24,false,true,842);
        }else{
            Text("Beim Durchpausen lag das Blatt verkehrt herum.\nDie Beschriftung der beiden Ausgänge ist vertauscht.",233,248,26,ink);
            Box(231,347,814,2,pencil24);
            Text("Hofstiege",235,370,25,ink,true);
            Text("Zwei Stahlstifte unter dem Schild.",506,370,25,ink);
            Text("Wachraum",235,418,25,ink,true);
            Text("Ein einzelner Stift.",506,418,25,ink);
            Box(231,475,814,2,pencil24);
            Text("Nehmt das Buch mit. Es darf der Wache nicht in die Hände fallen.",235,527,24,pencil24);
        }
        Text("E    /    Schließen",640,676,19,ivory,true,true);
    }
    bool Action24(string label,float x,float y,float width,int size=23){
        var r=new Rect(x-width*.5f,y-9,width,size+27);
        bool hot=r.Contains(Event.current.mousePosition);
        if(hot)Tint19(new Rect(r.x-25,r.y-12,width+50,r.height+26),washInk19,new Color(.84f,.577f,.204f,.56f));
        Text(label,x,y,size,hot?Color.white:ivory,false,true,width);
        return GUI.Button(r,"",GUIStyle.none);
    }
    void CheckTotal24(){
        if(count22==12){
            if(drawerBusy24||!ClearDrawer24(4))return;
            records22|=2;LeaveDial26(true);ToggleDrawer24(4);Sound(12,eye);RequestStand();
        }else{
            rejected24=true;Sound(21,eye);
            if(running)Debug.Log("FB22 wrong count, safe");
        }
    }
    void CounterDial24(){
        ReadyInk19();
        Wash25(true,.91f);
        Letterhead19("Kopfzahl bei Abgang",640,555,41,588,ivory,true);
        Text(rejected24?"Das Schloss hakt. Wer ging ohne Marke mit?":"Pfeiltasten oder Mausrad zum Drehen",640,592,22,rejected24?paleGold25:ivory,false,true,620);
        // Keep the brass controls clickable at all supported aspect ratios.
        for(int i=-1;i<=1;i+=2){
            var v=cam.WorldToScreenPoint(lock26.TransformPoint(new Vector3(i*.137f,0,-.119f)));
            float k=Mathf.Min(Screen.width/1280f,Screen.height/720f);
            var p=new Vector2((v.x-Screen.width*.5f)/k+640,(Screen.height*.5f-v.y)/k+360);
            var r=new Rect(p.x-88,p.y-88,176,176);
            if(GUI.Button(r,"",GUIStyle.none))Dial22(i);
        }
        if(Action24("E   Prüfen",533,642,164))CheckTotal24();
        if(Action24("Esc   Zurück",749,642,182))LeaveDial26(false);
    }
    void GateQuestion24(){
        ReadyInk19();
        Wash25(true,.936f);
        Letterhead19("Durchgang "+page[3],640,538,44,493,ivory,true);
        Text("Die Schleuse verriegelt hinter mir. Diesen Weg nehmen?",640,578,23,ivory,false,true);
        if(Action24("Eingabe   Weiter",517,640,206))Choice22(0,false,true,false);
        if(Action24("E   Zurück",765,640,156))Open("");
    }
}
