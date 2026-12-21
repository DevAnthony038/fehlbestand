using UnityEngine;
using V=UnityEngine.Vector3;

public static partial class Production19 {
    static void Feeder25(){
        var room=Root("06 / Distribution");var bank=Root("Relay cabinets");
        foreach(var r in inherited){
            if(!r||!r.enabled)continue;
            var t=r.transform;var p=r.bounds.center;
            if(t.IsChildOf(room)){
                if(r.name=="Chalk")Finish(t,p.y>3?"Decke":"Blau");
                else if(r.name=="Floor")Finish(t,"Estrich");
                else if(r.name=="Iron"&&(p.y>2.51f||p.x>6.645f))Finish(t,"Eisen");
                else if(r.name=="Jamb")Finish(t,"Schwarz");
                else Hide(r);
            }else if(t.IsChildOf(bank)){
                if(r.name=="Iron"&&r.GetComponent<Collider>())r.GetComponent<Collider>().enabled=false;
                Hide(r);
            }else if(t.IsChildOf(game.panel)){
                if(r.name=="Wartungsfeld")t.name="Alte Blende";
                if(t==game.catchBar)DisablePart25(r);else Hide(r);
            }else if(r.name=="Wartungsfeld"&&Mathf.Abs(p.z-19)<1.9f&&Mathf.Abs(p.x-6.48f)<.1f)Hide(r);
            else if(t.root.name=="Return duct"&&Mathf.Abs(p.z-19)<.29f&&p.x>5.4f&&p.x<7)Hide(r);
        }
        // Keep the original three leaves' collision hulls, pocket, rear handle and threshold travel.
        var fixedUnit=Node("Schaltraum25",null,V.zero);
        for(int i=0;i<3;i++){
            float z=17.32f+i*1.68f;
            var screen=Model(i==1?game.panel:fixedUnit,"Verteilerfront25",P(6.48f,1.25f,z),0,"Wartungsfeld");
            Sign(screen,"E – "+(i+1),P(-.1227f,.39f,0),90,.123f,.396f,"F5E9C9");
            if(i==1){
                Model(screen,"Riegellager25",P(-.102f,-.05f,-.52f));
                var latch=game.catchBar=Model(screen,"Messingriegel25",P(-.199f,-.05f,-.52f));
                Hit(latch,"Catch",P(-.01f,0,0),P(.105f,.361f,.088f));
                Model(screen,"Feldgriff25",P(.083f,-.07f,.53f),180);
                // The socket bears the two countermarks described on the section and evacuation slip.
                Sign(screen,"04",P(-.143f,.053f,-.576f),90,.021f,.037f,"E3D09F");
                Sign(screen,"06",P(-.143f,-.154f,-.458f),90,.021f,.037f,"E3D09F");
            }else{
                Model(screen,"Feldgriff25",P(-.091f,-.05f,-.52f));
                for(int d=-1;d<=1;d+=2)if(i!=2||d<0)Model(screen,"Halterung25",P(-.096f,-.08f+.718f*d,.657f));
            }
        }
        Model(fixedUnit,"Halterung25",P(6.355f,1.327f,18.16f));
        Model(fixedUnit,"Halterung25",P(6.355f,1.327f,19.84f));
        // Recesses overlap the returns beyond the field of view of a crouched player.
        foreach(float z in new[]{18.16f,19.84f})Box(fixedUnit,"Schwarz",P(6.365f,1.246f,z),P(.025f,2.426f,.058f));
        foreach(float y in new[]{.031f,2.48f}){
            Box(fixedUnit,"Eisen",P(6.358f,y,19),P(.132f,.062f,5.06f));
            Box(fixedUnit,"Stahl",P(6.293f,y,19),P(.016f,.019f,4.987f));
        }
        Box(fixedUnit,"Blau",P(6.627f,2.768f,19),P(.546f,.476f,5.346f));
        foreach(float z in new[]{16.395f,21.605f})Box(fixedUnit,"Blau",P(6.633f,1.256f,z),P(.56f,2.512f,.214f));
        Sign24(fixedUnit,"Verteilung   /   06",P(6.337f,2.721f,20.68f),90,1.404f,.111f);
        Model(fixedUnit,"Rueckleitung25",P(6.354f,2.76f,19));
        Sign24(fixedUnit,"V  /  2",P(6.337f,2.716f,18.525f),90,.457f,.067f);
        var sheet=Node("Prüfkarte",fixedUnit,P(6.322f,1.56f,21.22f),90);
        Box(sheet,"Nuss",P(0,0,.027f),P(.523f,.841f,.059f));
        Box(sheet,"Papier",P(0,0,-.007f),P(.468f,.779f,.012f));
        Druckschrift19(sheet,"Prüfung",P(0,.27f,-.015f),.078f,.39f,"4C2919");
        Sign(sheet,"04     /     06\n\nDruck halten\n\nRücklauf prüfen\n\n14. VI. 43",P(0,-.057f,-.015f),0,.046f,.405f,"392E21");
        for(int j=0;j<4;j++){
            float x=2.86f+.85f*j;
            var bay=Model(fixedUnit,"Kraftfeld25",P(x,0,16.303f));
            Hit(bay,"Schalttafel",P(0,1.148f,.471f),P(.839f,2.298f,.944f));
            Sign(bay,new[]{"Licht","Lüftung","Pumpen","Aufzug"}[j],P(0,2.032f,.829f),180,.075f,.459f);
            Sign(bay,"Nr.  "+(315+j),P(0,.657f,.831f),180,.028f,.154f,"332719");
            for(int i=0;i<2;i++){
                var dial=Model(bay,"Messwerk25",P(i==0?-.169f:.169f,1.688f,.805f));
                Model(dial,"Messzeiger25",P(0,-.04f,.116f)).localRotation=Quaternion.Euler(0,0,new[]{-14,18,33,-29,52,29,-45,49}[2*j+i]);
                Sign(dial,i==1?"V":"A",P(0,.018f,.106f),180,.029f,.054f,"211F17");
                Sign(dial,"0            "+(i==1?250:10),P(0,-.003f,.106f),180,.013f,.18f,"211F17");
            }
        }
        Model(fixedUnit,"Gummimatte25",P(4.147f,.001f,18.078f));
        Mark(fixedUnit,"Dunkel",P(4.15f,.003f,16.886f),4.231f,1.549f);
        Mark(fixedUnit,"Abrieb",P(4.765f,.003f,19.679f),1.362f,1.864f,7);
        Model(fixedUnit,"Sicherungsfach25",P(3.164f,1.525f,21.697f),180);
        Hit(fixedUnit,"Ersatzfach",P(3.164f,1.483f,21.513f),P(1.206f,1.224f,.371f));
        Model(fixedUnit,"Messleitung25",P(4.437f,1.893f,21.694f),180);
        Sign24(fixedUnit,"Ersatz",P(3.164f,2.285f,21.679f),0,.769f,.083f);
        var rules=Node("Sicherheit",fixedUnit,P(5.478f,1.613f,21.696f));
        Box(rules,"Brett",P(0,0,-.02f),P(.922f,1.058f,.044f));
        Box(rules,"Papier",P(0,0,-.045f),P(.849f,.984f,.009f));
        Druckschrift19(rules,"Vorsicht",P(0,.318f,-.052f),.113f,.739f,"772A16");
        Box(rules,"Rot",P(0,.178f,-.051f),P(.739f,.009f,.001f));
        Sign(rules,"Starkstrom\n\nVor dem Öffnen abschalten.\n\nNur für den Schaltwart.\n\nWerkluftschutz   /   17",P(0,-.132f,-.052f),0,.052f,.784f,"3A281E");
        Kit24(fixedUnit);
    }
}
