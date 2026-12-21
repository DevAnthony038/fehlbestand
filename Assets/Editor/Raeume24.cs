using System;
using System.Linq;
using UnityEditor;
using UnityEngine;
using V=UnityEngine.Vector3;

public static partial class Production19 {
    // Props are real prefab instances. Keep puzzle transforms, room colliders and their references in the scene.
    static void Kit24(Transform root){
        string dir=art+"Prefabs";
        if(!AssetDatabase.IsValidFolder(dir))AssetDatabase.CreateFolder(art.TrimEnd('/'),"Prefabs");
        var prefab=PrefabUtility.SaveAsPrefabAssetAndConnect(root.gameObject,dir+"/"+root.name+".prefab",InteractionMode.AutomatedAction,out bool ok);
        if(!ok||!prefab)throw new Exception("Prefab "+root.name);
    }
    static void RoomShell24(string room,string lower){
        var t=Root(room);
        foreach(var r in inherited.Where(r=>r&&r.enabled&&r.transform.IsChildOf(t))){
            if(r.name=="Floor")Finish(r.transform,"Estrich");
            if(r.name is "Lime" or "CastWall" or "Plank"){
                if(r.bounds.center.y>2.96f)Finish(r.transform,"Decke");
                else if(r.bounds.size.y>2.4f)Finish(r.transform,lower);
            }
        }
    }
    static void ClearDesk24(string room,float x,float z){
        var old=Root(room);
        Trim(old,(r,p)=>r.name=="Paper"&&p.y>.869f&&p.y<.91f&&Mathf.Abs(p.z-z)<1.07f);
        foreach(var hit in old.GetComponentsInChildren<Collider>())
            if(hit.name=="Wood"&&hit.bounds.center.y<.86f)hit.enabled=false;
        foreach(var r in inherited.Where(r=>r&&r.enabled)){
            var p=r.bounds.center;
            if(Mathf.Abs(p.x-x)<1.08f&&Mathf.Abs(p.z-z)<1.12f&&
               r.name is "Pult_oak" or "Fernsprecher" or "Tasse" or "Buch_oxblood") Hide(r);
        }
    }
    static void Office24(){
        RoomShell24("01 / Watch","Kalk");
        ClearDesk24("01 / Watch",-6.48f,5);
        var furniture=Root("Watch furniture");
        foreach(var hit in furniture.GetComponentsInChildren<Collider>())if(hit.name!="Record")hit.enabled=false;
        foreach(var r in inherited.Where(r=>r&&r.enabled)){
            V p=r.bounds.center;
            if(p.x< -2&&p.x> -7&&p.z>=5.87f&&p.z<7.7f&&r.name is "Stuhl" or "Bett")Hide(r);
        }
        var room=Node("Wachstube24",null,P(-4.5f,0,5));
        var desk=Model(room,"Annahme24",P(-1.155f,0,.117f),-87);
        Hit(desk,"Empfang",P(0,.728f,0),P(2.025f,.221f,.835f));
        foreach(float x in new[]{-.68f,.68f})Hit(desk,"Sockel",P(x,.317f,0),P(.537f,.634f,.692f));
        Druckschrift19(desk,"Anmeldung",P(0,.608f,-.35f),.067f,.482f,"ECE1C5");
        Mark(desk,"Dunkel",P(0,.002f,0),2.52f,1.36f);
        Mark(desk,"Abrieb",P(.124f,.002f,-.642f),1.959f,.63f,-9);
        Mark(desk,"Abdruck",P(-.72f,.838f,.044f),.369f,.41f);
        var phone=Model(desk,"Fernruf24",P(-.724f,.837f,.039f),-6);
        Model(phone,"Hoerer24",V.zero);
        var dial=Sign(phone,"17",P(0,.1117f,-.05675f),0,.0125f,.033f,"201A16");
        dial.localRotation=Quaternion.Euler(50.9f,0,0);
        var book=Model(desk,"Kontobuch",P(-.074f,.841f,-.016f),-8);
        Printed(book,"Wachbuch",P(-.148f,.0584f,.139f),.025f,.179f,"382C21",true);
        Printed(book,"20. April 1945",P(.148f,.0584f,.139f),.019f,.196f);
        Printed(book,"22.10     Elf Marken",P(.147f,.0584f,.063f),.014f,.19f);
        Printed(book,"22.15     ein Mantel",P(.147f,.0584f,.029f),.014f,.19f);
        Printed(book,"Kind ohne Marke",P(.154f,.0585f,-.076f),.016f,.185f,"832625");
        Printed(book,"J. Reuter",P(.204f,.0585f,-.128f),.012f,.099f);
        Hit(book,"Record",P(0,.033f,.012f),P(.597f,.068f,.407f));
        Model(book,"Federhalter",P(-.15f,.065f,-.04f),23);
        Model(desk,"Tintenfass24",P(.387f,.841f,.178f),-12);
        Model(desk,"Gelenkleuchte",P(.778f,.837f,.126f),-11);
        Model(desk,"Taschenuhr24",P(.573f,.837f,-.228f),-22);
        Mark(desk,"Abdruck",P(.771f,.8379f,.126f),.356f,.35f);
        Mark(desk,"Feucht",P(.372f,.8415f,-.115f),.173f,.17f);
        Model(desk,"Umschlag",P(.807f,.837f,-.18f),8).localScale=V.one*.81f;
        var chair=Model(room,"Lehnstuhl",P(-1.997f,0,.096f),79);
        Hit(chair,"Stuhl",P(0,.46f,0),P(.477f,.908f,.487f));
        Mark(chair,"Abdruck",P(0,.002f,0),.846f,.81f);
        Mark(room,"Abrieb",P(-1.957f,.002f,-.224f),.925f,.653f,19);
        var mail=Model(room,"Postfaecher24",P(-2.499f,1.078f,-1.778f),90);
        for(int i=0;i<4;i++)for(int j=0;j<3;j++)
            Sign(mail,(3*i+j+1).ToString("00"),P((j-1)*.466f,.174f+i*.199f,.4165f),180,.021f,.088f,"432D20");
        Hit(mail,"Postfächer",P(0,.5f,.21f),P(1.46f,1.042f,.42f));
        Clock19(room,P(-2.497f,2.31f,1.159f),90);
        var bank=Model(room,"Sammelbank23",P(.419f,0,2.268f));
        Hit(bank,"Wartebank",P(0,.241f,0),P(2.39f,.48f,.468f));
        Hit(bank,"Lehne",P(0,.739f,.177f),P(2.392f,.476f,.069f));
        Mark(bank,"Dunkel",P(0,.002f,0),2.827f,1.062f);
        var hooks=Model(room,"Hutleiste24",P(.397f,1.864f,2.699f),180);
        Model(hooks,"Wollschal24",P(.528f,0,0));
        Model(bank,"Buendel",P(.847f,.474f,-.014f),-7);
        Model(bank,"Umschlag",P(.828f,.61f,-.019f),12);
        Sign24(room,"Fundsachen",P(.397f,2.254f,2.672f),0,1.14f,.094f);
        // Grow the file stock irregularly, without crossing the existing archive rack frame.
        var box=Model(room,"Archivkarton",P(-.42f,1.598f,-2.324f),2);
        Sign(box,"Zugang",P(0,.164f,.210f),180,.022f,.152f,"352621");
        for(int j=0;j<5;j++)Model(room,"Mappe"+(j%4),P(.137f+.079f*j,1.601f,-2.243f+j*.006f));
        var plant=Model(room,"Schusterpalme24",P(.539f,2.0905f,-2.251f),-51);
        Mark(plant,"Rostrand",P(0,.001f,0),.291f,.288f);
        Kit24(room);
    }

    static Transform Medicine24(Transform root,int i,V p,float yaw=0){
        int kind=i%3;
        var item=Model(root,"Apotheke24"+kind,p,yaw);
        Sign(item,new[]{"Jod","Salbe","Äther"}[kind],P(0,new[]{.067f,.052f,.073f}[kind],-new[]{.0448f,.0388f,.0418f}[kind]),0,.011f,.046f,"422215");
        return item;
    }
    static void Ward24(){
        RoomShell24("KRANKENSTUBE","Blau");
        var room=Node("Krankenstube24",null,P(-4.5f,0,12));
        var basin=Model(room,"Waschstaender24",P(-1.805f,0,-1.799f),-67);
        Hit(basin,"Waschständer",P(0,.419f,-.024f),P(.513f,.836f,.56f));
        Model(basin,"Wassereimer24",P(0,.257f,0),17);
        Mark(basin,"Dunkel",P(0,.002f,0),.924f,.912f);
        Mark(basin,"Feucht",P(.042f,.0026f,-.205f),.984f,1.203f,34);
        var kit=Model(room,"Arzneischrank24",P(-2.499f,1.611f,-1.904f),90);
        Hit(kit,"Wandschrank",P(0,0,.112f),P(1.251f,.729f,.223f));
        for(int i=0;i<5;i++){
            Medicine24(kit,i,P(-.54f+i*.108f,-.3245f,.113f),5*i+180);
            if(i!=1)Medicine24(kit,i/2,P(.069f+i*.115f,.0155f,.117f),164+i*6);
        }
        for(int i=0;i<2;i++){
            Model(kit,"Mullrollen24",P(.166f+.243f*i,-.3245f,.114f),180);
            Model(kit,"Mullrollen24",P(-.435f+.244f*i,.0155f,.104f),180);
        }
        Druckschrift19(kit,"Verbandstoffe",P(-.301f,.001f,.225f),.029f,.408f,"303628",180);
        Druckschrift19(kit,"Arznei",P(.325f,.001f,.225f),.029f,.414f,"303628",180);
        var cart=Model(room,"Visitenwagen24",P(1.762f,0,1.958f),84);
        Hit(cart,"Verbandswagen",P(0,.48f,0),P(.721f,.954f,.449f));
        Mark(cart,"Dunkel",P(0,.002f,0),1.14f,.858f);
        Model(cart,"PaulsDecke",P(0,.192f,0)).localScale=V.one*.953f;
        Model(cart,"Mullrollen24",P(-.147f,.535f,0),7);
        Model(cart,"Mullrollen24",P(.096f,.535f,-.034f),-6);
        Medicine24(cart,2,P(.205f,.852f,.119f),-4);
        Medicine24(cart,0,P(.097f,.852f,.079f),13);
        Model(cart,"Mullrollen24",P(-.195f,.852f,.086f),6);
        Model(cart,"Verbandrest24",P(-.009f,.852f,-.041f),-17);
        Model(room,"Sichtschutz24",P(.79f,2.58f,-1.273f),-1);
        Hit(room,"Vorhang",P(.783f,1.559f,-1.268f),P(1.072f,2.043f,.132f));
        // A missing pillow, one used strip and crossed-out assignment on the other cot.
        var note=Model(room,"Umschlag",P(-.594f,.618f,2.007f),29);
        note.localScale=V.one*.771f;
        Printed(note,"Abgeholt",P(.015f,.0095f,0),.028f,.19f,"823A24");
        Mark(room,"Leck",P(-2.495f,1.521f,-2.14f),.687f,2.493f,-90,0);
        Kit24(room);
    }
    static void Shop24(){
        RoomShell24("04 / Service","Grau");
        ClearDesk24("04 / Service",6.43f,12);
        var room=Node("Schlosserei24",null,P(4.5f,0,12));
        var bench=Model(room,"Werkbank24",P(2.089f,0,-1.016f),90);
        Hit(bench,"Werkbank",P(0,.442f,0),P(2.78f,.882f,.819f));
        var vise=Model(bench,"Schraubstock24",P(.838f,.894f,-.206f));
        Hit(vise,"Schraubstock",P(0,.123f,-.071f),P(.207f,.246f,.484f));
        Model(bench,"Dichtungssatz24",P(-.31f,.888f,.052f),-7);
        Model(bench,"Oelkanne",P(-1.159f,.888f,.172f),-24);
        Model(bench,"Teilekiste",P(-.818f,.3235f,.016f),4);
        Model(bench,"Rohrstapel",P(.589f,.324f,0));
        Model(bench,"Rohrstapel",P(.898f,.324f,-.076f));
        for(int i=0;i<2;i++)Model(bench,"Oelkanne",P(-.382f+.209f*i,.324f,-.054f),i*37-3);
        Mark(bench,"Dunkel",P(0,.002f,0),3.372f,1.393f);
        Mark(bench,"Abrieb",P(.226f,.0025f,-.661f),2.086f,.471f,-8);
        Mark(bench,"Feucht",P(-.89f,.889f,-.103f),.361f,.41f);
        Mark(bench,"Abdruck",P(.838f,.895f,-.206f),.352f,.339f);
        var valve=Model(room,"Ueberdruck24",P(2.2f,0,2.14f),90);
        Hit(valve,"Überdruck",P(0,1.5f,0),P(.163f,2.992f,.179f));
        Hit(valve,"Sicherheitsventil",P(-.19f,1.46f,-.132f),P(.724f,.367f,.581f));
        Druckschrift19(valve,"Überdruck",P(0,1.877f,-.1f),.038f,.263f);
        Mark(valve,"Rostrand",P(0,.002f,0),.563f,.529f);
        Mark(valve,"Leck",P(0,1.31f,.296f),.569f,2.27f,0,0);
        Kit24(room);
    }
    static void Rooms24(){ Office24(); Ward24(); Shop24(); Economy24(); Equipment24(); }
}
