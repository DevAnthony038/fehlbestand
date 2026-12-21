using System.Linq;
using UnityEngine;
using V=UnityEngine.Vector3;

public static partial class Production19 {
    static void Equipment24(){
        RoomShell24("GERÄTELAGER","Grau");
        RoomShell24("MANNSCHAFT","Ocker");
        var room=Node("Ausgabe24",null,P(4.5f,0,5));
        foreach(var r in inherited.Where(r=>r&&r.enabled)){
            var p=r.bounds.center;
            // Hide the five inherited hammer heads and shafts in front of the textile shelf.
            if(Mathf.Abs(p.z-7.01f)<.001f&&p.x>=3.62f&&p.x<=4.92f&&
               Mathf.Abs((p.x-3.63f)/.32f-Mathf.Round((p.x-3.63f)/.32f))<.005f&&
               (r.name=="Iron"&&Mathf.Abs(p.y-1.38f)<.001f||r.name=="Brass"&&Mathf.Abs(p.y-1.61f)<.001f))Hide(r);
            if(p.x>3.5f&&p.x<5.55f&&p.z>6.91f&&p.z<7.58f&&
               (r.name=="Regal"||r.name.StartsWith("Kiste_")||r.name.StartsWith("Buch_")))Hide(r);
            if(p.x>3.54f&&p.x<5.53f&&p.z<3.12f&&p.z>2.43f&&r.name.StartsWith("Buch_"))Hide(r);
            if(r.GetComponent<TextMesh>()&&p.y>2.76f&&Mathf.Abs(p.x)<2.01f&&
               r.name is "KRANKENSTUBE" or "GERÄTELAGER" or "MANNSCHAFT")Hide(r);
            if(r.TryGetComponent<TextMesh>(out var text)&&
                (text.text.Contains("1991")||text.text.Contains("1968"))){
                text.text=text.text.Replace("14. XI. 1991","21. IV. 1945").Replace("1968","1943");
                text.name=text.text.Replace("\n"," ");
            }
        }
        foreach(var hit in UnityEngine.Object.FindObjectsByType<Collider>()){
            var p=hit.bounds.center;
            if(hit.transform.root.name=="Archive rack"&&Mathf.Abs(p.z-7.229f)<.025f&&p.x>3)hit.enabled=false;
        }
        LinenShelf24(room,P(.023f,0,2.346f),180);
        Model(room,"Mullrollen24",P(.214f,.621f,-2.186f),180);
        Model(room,"Leinenpaket24",P(-.217f,1.111f,-2.231f),-1).localScale=V.one*.744f;
        Model(room,"Waeschekorb24",P(.55f,1.599f,-2.21f)).localScale=V.one*.923f;
        Model(room,"Leinenpaket24",P(1.848f,.88f,.109f),-88).localScale=V.one*.811f;
        Model(room,"Mullrollen24",P(1.886f,1.015f,.144f),89);
        Model(room,"Stempelkissen",P(2.094f,.88f,1.091f),-87);
        Mark(room,"Dunkel",P(1.878f,.002f,.78f),1.512f,2.495f);
        Mark(room,"Abdruck",P(2.051f,.002f,-1.144f),1.13f,1.123f);
        Mark(room,"Abrieb",P(1.18f,.002f,-.616f),1.49f,.65f,-57);
        var board=Model(room,"Postfaecher24",P(-2.399f,.934f,1.695f),90);
        Hit(board,"Gerätefächer",P(0,.47f,.227f),P(1.441f,1.075f,.427f));
        for(int i=0;i<4;i++)for(int j=0;j<3;j++)
            Sign(board,"S "+(i*3+j+1).ToString("00"),P((j-1)*.466f,.174f+i*.199f,.4165f),180,.021f,.088f,"392716");
        Sign24(room,"Ausgabescheine",P(-2.37f,2.128f,1.698f),-90,1.238f,.089f);
        Kit24(room);
        var bunk=Node("Schlafstube24",null,P(-4.5f,0,19));
        Model(bunk,"Hutleiste24",P(2.398f,1.769f,1.773f),-90).localScale=P(.726f,1,1);
        Model(bunk,"Wollschal24",P(2.398f,1.769f,2.154f),-90);
        var basket=Model(bunk,"Waeschekorb24",P(1.772f,0,1.988f),83);
        Hit(basket,"Korb",P(0,.201f,0),P(.745f,.427f,.428f));
        Model(basket,"Leinenpaket24",P(0,.273f,.001f),-6).localScale=V.one*.88f;
        Mark(basket,"Dunkel",P(0,.002f,0),.945f,.783f);
        var shelf=Model(bunk,"Postfaecher24",P(1.754f,1.126f,-2.697f));
        shelf.localScale=P(.713f,.878f,.894f);
        Hit(shelf,"Feldpostablage",P(0,.509f,.205f),P(1.466f,1.04f,.41f));
        Sign24(bunk,"Feldpost",P(1.755f,2.218f,-2.671f),180);
        Mark(bunk,"Abrieb",P(-1.35f,.004f,.067f),.831f,2.398f,6);
        Kit24(bunk);
        // Retire each old number plate together with its bronze back and four studs.
        var passage=Root("Intake / corridor");
        foreach(var r in inherited){
            if(!r||!r.enabled||!r.transform.IsChildOf(passage))continue;
            var p=r.bounds.center;
            if(Mathf.Abs(Mathf.Abs(p.x)-1.86f)>.068f||Mathf.Abs(p.y-2.57f)>.143f)continue;
            if(r.name.StartsWith("Bay")||r.name=="Bronze"||r.name=="Brass")DisablePart25(r);
        }
        for(int i=0;i<6;i++){
            int side=i%2==0?-1:1;
            var z=5+i/2*7;
            var word=new[]{"Wache","Gerätelager","Krankenstube","Wartung","Mannschaft","Verteilung"}[i];
            // Keep the shutter's absence legible in the comparison photograph.
            if(i==3)continue;
            Sign24(null,"0"+(i+1)+"   "+word,P(side*1.873f,2.55f,z),side*90,1.376f,.1f);
        }
    }
}
