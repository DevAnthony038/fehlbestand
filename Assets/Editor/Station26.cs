using UnityEngine;
using V=UnityEngine.Vector3;

public static partial class Production19 {
    static partial void Ward26(){
        // Retain the structural walls and the three individually tested reserve pipes.
        Root("Transportliste").gameObject.SetActive(false);
        var old=Root("Notlager");
        foreach(Transform t in old){
            if(t.name is "Concrete032" or "Slag")Finish(t,"Blau");
            else t.gameObject.SetActive(false);
        }
        var room=Node("Notlager  ·  Station U 1",null,P(19,-3,6));
        Box(room,"Blau",P(2.893f,1.5f,2.573f),P(.018f,3,5.142f));
        Box(room,"Estrich",P(.5f,-.004f,2.602f),P(4.786f,.011f,5.208f));
        Box(room,"Decke",P(.5f,3.008f,2.58f),P(4.798f,.021f,5.155f));
        foreach(float side in new[]{-1.882f,2.871f})
            Box(room,"Feld",P(side,.057f,2.57f),P(.033f,.11f,5.14f));
        var desk=Model(room,"Schreibplatz26",V.zero);
        Hit(desk,"Schreibtisch",P(0,.964f,.294f),P(2.811f,.117f,.59f));
        Hit(desk,"Schreibwand",P(0,1.68f,.04f),P(2.718f,1.383f,.073f));
        Mark(room,"Dunkel",P(0,.0036f,.37f),3.12f,1.081f);
        Mark(room,"Abrieb",P(.165f,.0037f,1.174f),1.393f,1.396f,6);
        Druckschrift19(desk,"Transportstelle   ·   U 1",P(0,2.18f,.108f),.103f,1.477f,"ECDDB7",180);
        for(int i=0;i<3;i++)Sign(desk,new[]{"Abgang","Rücklauf","Station"}[i],P(.615f+i*.254f,1.052f,.355f),180,.016f,.105f,"382F23");

        var frame=Model(desk,"Markenrahmen26",P(.995f,1.56f,.084f));
        Sign(frame,"Transportmarken",P(0,.259f,.162f),180,.062f,.537f,"33271B");
        Sign(frame,"Zum Aufzug    /    Rot stellen",P(0,-.297f,.155f),180,.029f,.466f);
        game.tagsI=new Transform[4];
        for(int i=0;i<4;i++){
            float x=.255f-.17f*i;
            var tag=game.tagsI[i]=Model(frame,"Transportmarke26",P(x,-.04f,.244f));
            var id="ABCD".Substring(i,1);
            Sign(tag,id,P(0,.017f,.0206f),180,.09f,.096f,"2B271D");
            Sign(tag,id,P(0,.017f,-.0206f),0,.09f,.096f,"F5E9BF");
            Sign(tag,"Nr.  "+(271+i),P(0,-.084f,.0207f),180,.0145f,.088f,"392414");
            Sign(tag,"Abgang",P(0,-.084f,-.0207f),0,.0155f,.094f,"F5DFB7");
            Hit(frame,"Trage"+i,P(x,-.04f,.244f),P(.161f,.324f,.142f));
        }
        var box=Model(desk,"Lastwerk26",P(0,1.572f,.083f));
        game.loadNeedle26=Model(box,"Lastzeiger26",P(0,.177f,.271f));
        game.loadNeedle26.localRotation=Quaternion.Euler(0,0,-75);
        game.tripH=Model(desk,"Abzughebel26",P(0,1.494f,.344f));
        Hit(box,"Freigabe",P(0,-.039f,.286f),P(.648f,.849f,.284f));
        Sign(box,"Freigabe    /    Zug",P(0,-.365f,.259f),180,.028f,.255f,"2E251B");
        for(int j=0;j<=4;j++){
            float a=(j-2)*37.5f*Mathf.Deg2Rad;
            Sign(box,j.ToString(),P(-.093f*Mathf.Sin(a),.177f+.093f*Mathf.Cos(a),.264f),180,.03f,.032f,j==3?"8A3122":"231D19");
        }
        Sign(box,"Tragen",P(0,.129f,.264f),180,.023f,.164f,"231D19");
        var card=Model(desk,"Krankenblatt26",P(-.858f,1.571f,.084f));
        Hit(card,"Schein",P(0,0,.043f),P(.673f,.807f,.103f));
        Druckschrift19(card,"Krankenschein",P(0,.212f,.0589f),.059f,.421f,"4D2B1F",180);
        Sign(card,"Station U 1      /      18. IV. 45",P(0,.106f,.059f),180,.024f,.418f,"392F23");
        for(int j=0;j<4;j++){
            float y=.03f-.052f*j;
            Sign(card,"ABCD".Substring(j,1),P(.189f,y,.059f),180,.029f,.061f,"2B2116");
            Sign(card,new[]{"18.20    Klein","19.05    Lenz","21.30    Maas","00.40    Ebert"}[j],P(.06f,y,.059f),180,.023f,.167f,"352A1F");
            Sign(card,j==1?"zurück":"zum Aufzug",P(-.128f,y,.059f),180,.022f,.152f,j==1?"762217":"2F3129");
        }
        Sign(card,"U   /   1",P(-.13f,-.25f,.059f),180,.025f,.123f,"74271B");
        var tube=Model(desk,"Verbanddose26",P(-1.087f,1.018f,.258f),5);
        Sign(tube,"Mull",P(0,.081f,.13f),180,.022f,.076f,"293F42");
        for(int i=0;i<3;i++)Model(desk,"Arznei26",P(-.836f+.114f*i,1.027f,.22f+.055f*(i%2)),19*i);
        Model(desk,"Federhalter",P(-.482f,1.034f,.381f),31);
        Model(desk,"Stempelkissen",P(.281f,1.028f,.344f),-10);
        Model(room,"Krankentrage26",P(-1.453f,.213f,2.77f));
        Hit(room,"Tragbahre",P(-1.453f,.135f,2.77f),P(.617f,.269f,2.18f));
        Mark(room,"Dunkel",P(-1.453f,.004f,2.77f),.94f,2.502f);
        Model(room,"Deckenrolle26",P(-1.453f,.208f,3.383f));
        Model(room,"Hutleiste24",P(-1.891f,1.744f,2.77f),90);
        Model(room,"Waeschekorb24",P(-1.47f,.003f,4.35f),13);
        Hit(room,"Korb",P(-1.47f,.207f,4.35f),P(.803f,.414f,.563f));
        Model(room,"Leinenpaket24",P(-1.47f,.273f,4.35f),13);
        var rack=Model(room,"Leinenregal24",P(2.556f,.002f,2.914f),-90);
        Hit(rack,"Lager",P(0,1.021f,0),P(1.945f,2.04f,.578f));
        Mark(rack,"Dunkel",P(0,.004f,0),2.279f,.96f);
        for(int i=0;i<5;i++){
            float h=.18f+.434f*i;
            Sign(rack,new[]{"Tragriemen","Mullbinden","Wolldecken","Verbandzeug","Rückgabe"}[i],P(0,h-.027f,.288f),180,.032f,.27f,"362619");
            for(int j=-1;j<2;j++){
                if(i==2||i==4&&j>=0||i==1&&j==-1)continue;
                if(i==1||i==4){
                    var can=Model(rack,"Verbanddose26",P(.536f*j,h+.022f,0));
                    Sign(can,i==1?"Mull":"Leer",P(0,.081f,.13f),180,.021f,.081f,"343225");
                    Model(rack,"Arznei26",P(.536f*j-.2f,h+.022f,.066f));
                }else Model(rack,i==0?"Deckenrolle26":"Leinenpaket24",P(.562f*j,h+.022f,.016f*j),i+j*3);
            }
        }
        Sign24(room,"Notlager",P(2.858f,2.398f,2.914f),90,.903f,.086f);
        Mark(room,"Feucht",P(1.984f,.004f,.789f),1.436f,1.477f,17);
    }
}
