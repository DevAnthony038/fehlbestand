using UnityEngine;
using V=UnityEngine.Vector3;

public static partial class Production19 {
    static void Counter24(Transform hall,int i,float x,float z){
        var r=Node(i==0?"Sammelstelle24":"Luftschutzleitung24",hall,V.zero);
        var t=Model(r,"Schaltertisch23",P(x,.008f,z+1.388f));
        Hit(t,"Schalter",P(0,.419f,.439f),P(2.385f,.838f,.745f));
        Hit(t,"Schreibplatte",P(0,.87f,.43f),P(2.416f,.068f,.86f));
        Mark(r,"Dunkel",P(x,.009f,z+1.789f),2.79f,1.215f);
        Mark(r,"Abrieb",P(x,.009f,z+.828f),1.832f,.684f,7);
        for(int j=-1;j<=1;j++){
            int index=3*i+j+1;
            var drawer=Model(r,"Schalterlade23",P(x+j*.754f,.611f,z+1.444f),0,"Schubkasten "+index);
            Hit(drawer,index==4?"Auszug22":"Lade24"+index,P(0,0,-.041f),P(.693f,.331f,.129f));
            Sign(drawer,new[]{"Marken","Vordrucke","Rückgabe","Ablage","Kopfzahl","Schlüssel"}[index],P(0,.038f,-.0494f),0,.017f,.18f,"372D21");
            game.drawers24[index]=drawer;
            if(index==4)game.slide22=drawer;
            if(index==2||index==5)continue;
            var file=Node("Schubfachinhalt",drawer,P(-.035f,-.1095f,.215f),index==1?6:-4);
            for(int k=0;k<4;k++)Box(file,"Papier",P(k*.004f,.0009f+.0013f*k,.0015f*k),P(.266f,.0012f,.32f),null,1-k*1.6f);
            Printed(file,index==4?"Nachtrag":"Sammelstelle",P(0,.0063f,.095f),.021f,.209f,"382F22",true);
            Printed(file,index==4?"21. IV. 45":"Nr.  "+(57+index*14),P(.01f,.0063f,.047f),.017f,.19f);
        }
        // Three-sided board fitted to the wall. The two entrances to the same clue remain reachable.
        var board=Node(i==0?"Aushang":"Pausplan",r,P(x,1.61f,z+2.248f));
        Box(board,"Nuss",P(0,0,-.021f),P(1.63f,.848f,.042f));
        Box(board,"Papier",P(0,0,-.046f),P(1.537f,.753f,.011f),i==0?"Liste22":"Plan22");
        foreach(float side in new[]{-1f,1f}){
            Box(board,"Brett",P(side*.785f,0,-.051f),P(.056f,.797f,.042f));
            Box(board,"Brett",P(0,side*.4f,-.05f),P(1.627f,.049f,.042f));
            foreach(float h in new[]{.322f,-.322f})Box(board,"Messing",P(side*.706f,h,-.054f),P(.013f,.013f,.006f));
        }
        Druckschrift19(board,i==0?"Abgang":"Lageplan",P(0,.227f,-.053f),.115f,1.33f,"422817");
        Box(board,"Hartholz",P(0,.115f,-.052f),P(1.33f,.006f,.001f));
        if(i==0){
            var bench=Model(r,"Sammelbank23",P(x,.005f,z-2.006f),180);
            Hit(bench,"Sitzbank",P(0,.265f,0),P(2.382f,.535f,.478f));
            Mark(r,"Dunkel",P(x,.009f,z-1.969f),2.674f,.788f);
            Model(bench,"Leinenpaket24",P(.81f,.473f,-.031f),-5).localScale=V.one*.81f;
            Model(bench,"Emailletasse",P(.427f,.472f,-.115f),57);
            var rack=Model(r,"Hutleiste24",P(x,1.862f,z-2.248f));
            Model(rack,"Wollschal24",P(-.616f,0,0));
            Sign24(r,"Abholung",P(x,1.369f,z-2.222f),180,.79f,.076f);
            Sign(board,"Wer keine Marke trägt, wird einzeln eingetragen.\n\nKopfzahl ins Abgangsbuch.",P(0,-.115f,-.054f),0,.055f,1.39f,"463729");
            var book=Model(t,"Abgangsbuch23",P(-.048f,.9032f,.291f),-6);
            game.binding24=Model(book,"Abgangsdeckel23",P(0,.044f,0));
            game.folio24=Model(book,"Abgangsblatt23",P(0,.0416f,0));
            Hit(book,"Liste22",P(.047f,.051f,0),P(.518f,.107f,.36f));
            Printed(game.binding24,"Abgangsbuch",P(.123f,.0037f,.053f),.024f,.156f,"E9CA8F",true);
            Printed(game.binding24,"1945",P(.123f,.0037f,-.034f),.014f,.094f,"E9CA8F");
            Printed(book,"21. April",P(.125f,.0406f,.113f),.019f,.161f,"382B1A",true);
            Printed(book,"11    Erwachsene",P(.113f,.0406f,.041f),.013f,.153f);
            Printed(book,"+    E. Winter",P(.11f,.0406f,-.032f),.0127f,.156f,"752619");
            Model(t,"Tintenfass24",P(.396f,.903f,.496f),3);
            Model(t,"Federhalter",P(.301f,.911f,.257f),-68);
            Model(t,"Stempelkissen",P(-.523f,.903f,.377f),8);
            var box=Model(t,"Archivkarton",P(.94f,.898f,.504f),177);
            Sign(box,"Anträge",P(0,.164f,.21f),180,.023f,.157f,"3A2820");
            Model(t,"Buendel",P(-.91f,.901f,.379f),-9);
        }else{
            Sign(board,"HOFSTIEGE                          WACHRAUM\n       A                                         B",P(0,-.079f,-.054f),0,.069f,1.36f,"394249");
            Sign(board,"Abschrift    /    18. IV. 45",P(.34f,-.293f,-.054f),0,.031f,.73f,"642821");
            var table=Model(t,"Pauskasten23",P(0,.9032f,.415f));
            Hit(table,"Plan22",P(0,.099f,0),P(1.343f,.198f,.795f));
            var paper=Node("Lichtpause",table,P(0,.186f,0));
            Box(paper,"Papier",V.zero,P(.845f,.001f,.464f));
            Printed(paper,"Hofstiege                     Wachraum",P(0,.0013f,.127f),.048f,.717f,"342C21",true);
            Printed(paper,"A                                B",P(0,.0013f,.033f),.041f,.708f);
            Box(paper,"Feld",P(0,.0009f,-.05f),P(.449f,.0006f,.006f));
            foreach(float side in new[]{-1f,1f})Box(paper,"Feld",P(side*.221f,.0009f,-.025f),P(.006f,.0006f,.049f));
            Box(paper,"Feld",P(0,.0009f,-.108f),P(.006f,.0006f,.111f));
            Printed(paper,"Zugang",P(0,.0013f,-.187f),.033f,.375f);
            Model(t,"Karteikasten",P(-.933f,.9f,.487f),-1f).localScale=V.one*.78f;
            Model(t,"Federhalter",P(.832f,.908f,.318f),-74);
            Model(t,"Tintenfass24",P(.986f,.9f,.562f),2);
            var shelf=Node("Registratur",r,P(x,.008f,z-1.978f));
            Hit(shelf,"Ablage",P(0,1.076f,0),P(2.59f,2.152f,.541f));
            Mark(shelf,"Dunkel",P(0,.001f,0),2.73f,.78f);
            foreach(float side in new[]{-1.262f,0,1.262f})Box(shelf,"Nuss",P(side,1.096f,0),P(.053f,2.19f,.528f));
            Box(shelf,"Hartholz",P(0,1.096f,-.267f),P(2.572f,2.19f,.024f));
            for(int j=0;j<=5;j++){
                float h=.124f+.411f*j;
                Box(shelf,"Brett",P(0,h,0),P(2.575f,.044f,.53f));
                if(j==5)break;
                for(int s=-1;s<=1;s+=2){
                    float cx=s*.633f;
                    if((j+3*s)%3==0||j==4&&s==1){
                        for(int k=0;k<2;k++){
                            var box=Model(shelf,"Archivkarton",P(cx-.245f+.475f*k,h+.0195f,.023f),k==0?-2:1);
                            Sign(box,(1938+j+k)+"   /   "+(s==-1?"Hof":"Nord"),P(0,.164f,.21f),180,.024f,.168f,"382415");
                        }
                    }else{
                        for(int k=-6;k<=6;k++){
                            if((k==6||k==-6)&&(j+k+s)%2==0)continue;
                            Model(shelf,"Mappe"+((k+10+j+s)%4),P(cx+k*.083f,h+.022f,.089f+.007f*((j+3*k)%4)));
                        }
                    }
                    Sign(shelf,(s==-1?"Abgänge":"Zugänge")+"  /  "+(j+1),P(cx,h,.266f),180,.025f,.49f);
                }
            }
        }
        Kit24(r);
    }
    static void Gates24(Transform root){
        var g=Node("Schleuse24",root,P(0,.003f,10.8f));
        Model(g,"Schleusenrahmen23",V.zero);
        Hit(g,"Mittelpfosten",P(0,1.15f,0),P(.086f,2.3f,.216f));
        for(int i=0;i<2;i++){
            int s=i*2-1;
            string id=i==0?"A":"B";
            var leaf=Model(g,"Schleuse"+id+"23",P(.708f*s,0,0),0,"Tor "+id);
            Hit(leaf,"Tor"+id+"22",P(0,1.124f,-.032f),P(1.334f,2.224f,.19f));
            var lever=Model(leaf,"Schleusengriff23",P(-s*.387f,1.068f,-.072f),0,"Griff "+id);
            if(i==0)lever.localRotation=Quaternion.Euler(0,0,180);
            if(i==0){game.false22=leaf;game.falseHandle24=lever;}
            else {game.exit22=leaf;game.exitHandle24=lever;}
            Sign(leaf,id,P(0,1.603f,-.0533f),0,.159f,.285f,"292B26");
            Hit(g,"Torrahmen",P(s*1.417f,1.15f,0),P(.091f,2.3f,.211f));
        }
        Sign24(g,"Schleuse",P(0,2.564f,-.146f),0,1.06f,.096f);
        Kit24(g);
    }
}
