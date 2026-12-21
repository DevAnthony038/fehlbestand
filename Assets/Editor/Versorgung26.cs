using System.Linq;
using UnityEngine;
using V=UnityEngine.Vector3;

public static partial class Production19 {
    static partial void Utilities26(){
        var bank=Old26("Kraftfeld25").OrderBy(r=>r.bounds.center.x).ToArray();
        if(bank.Length!=4)throw new System.Exception("Expected four switch cabinets");
        game.knives26=new Transform[4];game.meters26=new Transform[8];game.flags26=new Transform[4];
        for(int i=0;i<4;i++){
            var bay=bank[i].transform;
            Mesh26(bay,"Kraftfeld26","Altmetall26");
            game.knives26[i]=Aged26(bay,"Trenner26",P(0,1.17f,.911f));
            Hit(bay,"Kreis"+i,P(0,1.168f,1.007f),P(.366f,.532f,.256f));
            int j=i*2;
            foreach(var m in bay.GetComponentsInChildren<Transform>().Where(t=>t.name=="Messzeiger25").OrderBy(t=>t.position.x))
               game.meters26[j++]=m;
            if(j!=2*i+2)throw new System.Exception("Missing pointer");
            var tab=game.flags26[i]=Node("Schauloch",bay,P(0,1.436f,.873f));
            Box(tab,"Messing",V.zero,P(.103f,.042f,.018f));
            Box(tab,"Schwarz",P(0,0,.011f),P(.094f,.034f,.009f));
            Sign(tab,"Ein",P(0,0,.0165f),180,.023f,.069f,"FFE495");
            tab.gameObject.SetActive(false);
        }
        // Keep the blind E-3 field clear. Read the inspection card on the opposite wall.
        var room=bank[0].transform.parent;
        room.Find("Prüfkarte").gameObject.SetActive(false);
        var notice=room.Find("Sicherheit");
        foreach(var title in notice.GetComponentsInChildren<TextMesh>()){
            if(title.text=="Vorsicht")title.text="Prüfung";
            else title.text="Zuerst das Licht.\nVor der Lüftung abpumpen.\nDen Aufzug zuletzt zuschalten.\n\n04 offen halten.   V / 2";
        }
        var card=UntaggedHit26("Plant");
        // The old primitive's only remaining job was to receive the interaction.
        card.enabled=false;
        Hit(notice,"Plant",P(0,0,-.045f),P(.915f,1.05f,.04f));
        var basin=Old26("Waschrinne24").Single().transform;
        Mesh26(basin,"Waschrinne26");
        var solid=basin.Find("Waschrinne").GetComponent<BoxCollider>();
        solid.transform.localPosition=P(0,.61f,.345f);solid.size=P(2.42f,.541f,.729f);
        Model(basin,"Kennziffer26",P(.208f,0,0));
        game.taps26=new Transform[3];game.streams26=new Transform[3];
        for(int i=0;i<3;i++){
            float x=.753f*(i-1);
            game.taps26[i]=Model(basin,"Hahn26",P(x,1.298f,.21f));
            game.streams26[i]=Model(basin,"Strahl26",P(x,1.065f,.39f));
            game.streams26[i].gameObject.SetActive(false);
            Sign(basin,"Bett  "+(5+2*i),P(x+.208f,1.004f,.735f),180,.027f,.116f,"2B271F");
            Hit(basin,"Hahn"+i,P(x,1.157f,.248f),P(.354f,.467f,.34f));
        }
        var cloth=Model(basin,"Waschstreifen26",V.zero);
        game.washMark26=Node("Wäschestempel",cloth,P(0,.711f,.413f),180);
        Printed(game.washMark26,"E. Winter    /    7",P(0,0,.035f),.048f,.41f,"22344A",true);
        Printed(game.washMark26,"Blauer Saum    II",P(0,0,-.047f),.031f,.374f,"263955");
        game.washMark26.gameObject.SetActive(false);
        foreach(var sign in UTexts26(game.crank24.root)){
            if(sign.text.StartsWith("Blauer Saum"))sign.text="Erst auswaschen.\nHahn nach Bettnummer.\n\nDann den Saum\nnach vorn drehen,\nzwei Stiche fehlen.";
        }
    }
    static TextMesh[] UTexts26(Transform root)=>root.GetComponentsInChildren<TextMesh>(true);
    static BoxCollider UntaggedHit26(string name)=>UnityEngine.Object.FindObjectsByType<BoxCollider>().Single(c=>c.name==name);
}
