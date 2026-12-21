using System.Linq;
using UnityEngine;
using V=UnityEngine.Vector3;

public static partial class Production19 {
    static Transform Sign24(Transform root,string label,V p,float yaw,float w=.944f,float size=.079f) {
        var t=Node("Emailschild "+label,root,p,yaw);
        Box(t,"Eisen",P(0,0,.013f),P(w,.211f,.026f));
        Box(t,"Beige",P(0,0,-.001f),P(w-.016f,.192f,.006f));
        Box(t,"Kasten",P(0,0,-.005f),P(w-.037f,.168f,.005f));
        Druckschrift19(t,label,P(0,.005f,-.009f),size,w-.117f,"FAE4B7");
        foreach(float side in new[]{-1f,1f})Box(t,"Stahl",P(side*(w*.5f-.048f),0,-.008f),P(.011f,.011f,.005f));
        return t;
    }
    static void LinenShelf24(Transform t,V pos,float yaw){
        var rack=Model(t,"Leinenregal24",pos,yaw);
        Hit(rack,"Leinen",P(0,1.016f,0),P(1.943f,2.025f,.57f));
        Mark(rack,"Dunkel",P(0,.002f,0),2.27f,.986f);
        for(int i=0;i<5;i++){
            float y=.18f+.434f*i;
            Sign(rack,new[]{"Bettwäsche","Handtücher","Decken","Kittel","Rückgabe"}[i],P(0,y-.027f,.288f),180,.031f,.272f,"362619");
            for(int j=-1;j<2;j++){
                if(i==4||i==1&&j==-1||i==3&&j==0)continue;
                int n=(i+j+2)%2+1;
                for(int k=0;k<n;k++){
                    var packet=Model(rack,"Leinenpaket24",P(.582f*j,y+.021f+k*.168f,.021f*j),k*4-2*i+j);
                    Sign(packet,((i+1)*3+j).ToString("00")+"  /  L",P(.012f,.086f,.216f),180,.027f,.168f,"503426");
                }
            }
        }
        Model(rack,"Waeschekorb24",P(-.37f,1.916f+.015f,0));
    }
    static void Economy24(){
        var t=Node("Waschraum24",null,P(-9.92f,0,12));
        Model(t,"Schutzkorb23",P(0,3,0));
        var basin=Model(t,"Waschrinne24",P(-2.659f,0,-.106f),90);
        Hit(basin,"Waschrinne",P(0,.808f,.345f),P(2.42f,1.016f,.729f));
        Druckschrift19(basin,"Kein Trinkwasser",P(0,1.509f,.098f),.061f,.65f,"252921",180);
        Model(basin,"Waschrost24",P(0,0,1.173f));
        Mark(basin,"Feucht",P(-.117f,.0018f,1.159f),2.326f,2.038f,-13);
        Mark(basin,"Leck",P(.596f,.691f,.002f),.94f,1.366f,180,0);
        Model(t,"Trockenleine24",P(.037f,2.343f,-2.698f));
        var foot=Model(t,"Sammelbank23",P(.042f,0,-2.324f),180);
        Hit(foot,"Bank",P(0,.463f,0),P(2.395f,.92f,.466f));
        Mark(foot,"Dunkel",P(0,.002f,0),2.92f,.875f);
        Model(foot,"Leinenpaket24",P(.779f,.473f,-.019f),9);
        var used=Model(t,"Waeschekorb24",P(-1.691f,-.009f,1.998f),33);
        Hit(used,"Korb",P(0,.208f,0),P(.723f,.399f,.441f));
        Mark(used,"Abdruck",P(0,.011f,0),.88f,.562f);
        Model(t,"Hutleiste24",P(2.717f,1.75f,-.846f),-90);
        Sign24(t,"Waschraum",P(2.686f,2.573f,1.835f),90);
        Kit24(t);
        t=Node("Waeschekammer24",null,P(-9.92f,0,19));
        Model(t,"Schutzkorb23",P(0,3,0));
        LinenShelf24(t,P(.492f,0,2.372f),180);
        var m=Model(t,"Mangel24",P(-1.931f,0,-.137f),90);
        Hit(m,"Mangelgestell",P(0,.42f,0),P(1.38f,.84f,.648f));
        Hit(m,"Mangeltuch",P(0,1.132f,.178f),P(1.189f,.569f,1.037f));
        game.lowerRoll24=Model(m,"Walze24",P(0,.995f,-.066f));
        game.upperRoll24=Model(m,"Walze24",P(0,1.203f,-.066f));
        game.crank24=Model(m,"Mangelkurbel24",P(.622f,.995f,-.066f));
        Hit(m,"Mangelrad",P(.74f,.995f,-.066f),P(.306f,.574f,.561f));
        Model(m,"Mangeltuch24",V.zero);
        for(int i=0;i<4;i++){
            var drum=Node("Saum "+i,game.upperRoll24,V.zero);
            drum.localRotation=Quaternion.Euler(90*i,0,0);
            Box(drum,i==0||i==3?"Rot":"Marine",P(0,0,.101f),P(.525f,.043f,.004f));
            for(int j=-7;j<=7;j++){
                if(i==1&&j==0||(i==2||i==3)&&(j==0||j==1))continue;
                Box(drum,"Papier",P(j*.032f,0,.104f),P(.016f,.007f,.003f));
            }
        }
        Druckschrift19(m,"Wäschemangel",P(0,1.38f,.014f),.044f,.462f,"352917",180);
        game.stamp24=Node("Wäschezeichen",m,P(0,1.071f,.299f),180);
        Box(game.stamp24,"Karton",V.zero,P(.341f,.002f,.107f));
        Printed(game.stamp24,"E. W.   /   07",P(0,.002f,0),.029f,.283f,"213D66",true);
        Mark(m,"Dunkel",P(0,.002f,0),1.893f,1.48f);
        var card=Model(t,"Abgangsrahmen",P(-2.657f,1.71f,1.102f),-90);
        Druckschrift19(card,"Kennzeichen",P(0,.238f,-.032f),.072f,.56f);
        Sign(card,"Blauer Saum.\nZwei Stiche fehlen.\n\nDie richtige Naht\nnach vorn drehen,\ndann Tuch prüfen.",P(0,-.07f,-.033f),0,.05f,.554f,"402D20");
        Hit(card,"Wäschekarte",P(0,0,-.026f),P(.735f,.91f,.054f));
        var basket=Model(t,"Waeschekorb24",P(-2.01f,-.01f,1.169f),-11);
        Hit(basket,"Korb",P(0,.24f,0),P(.746f,.459f,.424f));
        Model(basket,"Leinenpaket24",P(0,.206f,0)).localScale=V.one*.81f;
        Model(basket,"Leinenpaket24",P(-.017f,.341f,.016f),4);
        Model(basket,"Kinderschuh24",P(.075f,.507f,.014f),-42);
        Model(t,"Wassereimer24",P(-2.283f,-.003f,1.917f));
        Mark(t,"Feucht",P(-2.279f,.002f,1.823f),.826f,.815f,13);
        Mark(t,"Abrieb",P(-.966f,.002f,-.247f),.702f,2.013f,19);
        Sign24(t,"Wäschekammer",P(2.686f,2.573f,1.453f),90);
        Kit24(t);
    }
}
