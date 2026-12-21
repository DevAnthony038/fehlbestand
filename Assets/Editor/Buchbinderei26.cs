using UnityEngine;
using V=UnityEngine.Vector3;

public static partial class Production19 {
    static partial void Library26(){
        game.bails26=new Transform[3];
        for(int i=0;i<game.bookPins19.Length;i++){
            var pin=game.bookPins19[i];
            foreach(var r in pin.GetComponentsInChildren<Renderer>())Hide(r);
            Model(pin,"Schliessband26"+i,V.zero);
            Sign(pin,new[]{"I","II","III"}[i],P(0,.189f,.02745f),180,.023f,.047f,"432715");
            Sign(pin,"U 1",P(0,.151f,.02745f),180,.011f,.041f,"694C32");
            game.bails26[i]=Aged26(pin,"Buchring26",P(0,.104f,.035f));
            var hit=pin.GetComponentInChildren<BoxCollider>();
            hit.size=P(.152f,.29f,.137f);
            hit.transform.localPosition=P(0,.146f,.045f);
        }
        var block=game.binding24.parent;
        foreach(Transform child in block)child.gameObject.SetActive(false);
        Mesh26(block,"Buchblock26");
        block.name="Abgangsbuch  ·  Sammelstelle";
        block.localPosition=P(-.035f,.9039f,.301f);
        var lower=game.ledger26=Model(null,"Buchblock26",P(16.158f,-2.1211f,19.077f));
        lower.name="Bestandsbuch  ·  Registratur";
        foreach(var r in inherited){
            if(!r)continue;
            var t=r.transform;var p=t.position;
            if(r.name=="Buch_oxblood"&&p.x>15&&p.z>18&&p.z<20||
                (t.root.name=="Balance"||t.root.name=="Ledger bindings")&&p.x>15.7f&&p.x<16.48f&&p.z>18.52f&&p.z<19.46f&&p.y>-2.134f&&p.y< -1.952f)
                t.gameObject.SetActive(false);
        }
        foreach(var b in Root("Balance").GetComponentsInChildren<BoxCollider>(true))if(b.name=="Ledger")b.gameObject.SetActive(false);
        Bind26(block,true);
        Bind26(lower,false);
        lower.localRotation=Quaternion.Euler(0,86,0);
        lower.localScale=V.one*1.215f;
    }
    static void Bind26(Transform block,bool upper){
        var cover=Model(block,upper?"Dienstdecke26":"Registerdecke26",P(0,.0448f,0));
        var sheet=Model(block,"Umschlagblatt26",P(0,.04195f,0));
        if(upper){game.binding24=cover;game.folio24=sheet;}
        else{game.ledgerCover26=cover;game.ledgerLeaf26=sheet;}
        Hit(block,upper?"Liste22":"Ledger",P(0,.043f,0),P(.49f,.096f,.345f));
        const string ink="2C2925",rust="83322A",faded="5E5040",gold="D4BC7A";
        Printed(cover,upper?"Abgangsbuch":"Bestandsbuch",P(.128f,.00537f,.051f),.022f,.119f,ink,true);
        Printed(cover,upper?"Sammelstelle":"Registratur",P(.128f,.00537f,.021f),.0118f,.107f,rust);
        Printed(cover,"BAU 17     ·     1945",P(.128f,.00398f,-.076f),.0123f,.116f,gold);
        var pocket=Node("Innentasche",cover,V.zero);
        pocket.localRotation=Quaternion.Euler(0,0,180);
        Printed(pocket,upper?"Übergabe":"Nachtdienst",P(-.12f,.00447f,.073f),.017f,.107f,ink,true);
        Printed(pocket,"K. Merten",P(-.12f,.00448f,.039f),.0121f,.087f,rust);
        Printed(pocket,upper?"Blatt 7":"Band II",P(-.12f,.00526f,-.063f),.015f,.086f,gold);
        Printed(sheet,"Bau 17",P(.111f,.00092f,.116f),.021f,.112f,ink,true);
        Printed(sheet,upper?"Sammelstelle":"Untergeschoß",P(.111f,.00092f,.042f),.017f,.157f);
        Printed(sheet,"18. IV. 1945",P(.111f,.00092f,.007f),.0127f,.119f,rust);
        Printed(sheet,"Reuter",P(.143f,.00092f,-.079f),.014f,.082f);
        var left=Node("Rückseite",sheet,V.zero);
        left.localRotation=Quaternion.Euler(0,0,180);
        void Header(Transform p,float x,float y,string title,string sub){
            Printed(p,title,P(x,y,.124f),.023f,.164f,ink,true);
            Printed(p,sub,P(x,y,.095f),.0108f,.173f,faded);
        }
        void Row(bool first,int n,string s,string color=ink,float size=.0133f){
            Printed(first?left:block,s,P(first?-.115f:.123f,first?.00098f:.04068f,.0641f-.0206f*n),size,first?.149f:.162f,color);
        }
        void Foot(bool first,string s){
            Printed(first?left:block,s,P(first?-.115f:.124f,first?.00098f:.04068f,-.138f),.0095f,.152f,faded);
        }
        if(upper){
            Header(left,-.115f,.00098f,"Sammelstelle","21. IV. 1945     /     Blatt 7");
            Row(true,0,"04.05     Abgang",faded);
            Row(true,2,"Elf Erwachsene",ink,.016f);
            Row(true,3,"mit Marke abgegangen.");
            Row(true,5,"04.10     Nachgetragen",rust);
            Row(true,6,"Emilie Winter",rust,.0167f);
            Row(true,7,"Kind, ohne Marke",rust,.0143f);
            Foot(true,"NACHTDIENST     ·     7");
            Header(block,.123f,.04068f,"Berichtigung","21. IV. 1945     /     04.10");
            Row(false,0,"Emilie ging zwischen den");
            Row(false,1,"anderen, auf meinen Arm");
            Row(false,2,"gestützt.");
            Row(false,4,"Jeden Kopf zählen.",rust,.015f);
            Row(false,5,"Die Marken reichen nicht aus.");
            Row(false,7,"Mittleres Schubfach");
            Row(false,8,"der Leitung.     J. Reuter");
            Foot(false,"ABGANG     ·     BAU 17");
        }else{
            Header(left,-.115f,.00098f,"Belegung","18. IV. 1945     /     16 Uhr");
            Row(true,0,"Untergeschoß");
            Row(true,2,"Zwölf Betten",ink,.016f);
            Row(true,3,"Zwölf Decken",ink,.016f);
            Row(true,5,"Raum leer.",rust,.015f);
            Row(true,6,"Abgang bestätigt.",rust);
            Row(true,8,"K. Merten",ink,.0146f);
            Foot(true,"BESTAND     ·     BAND II");
            Header(block,.123f,.04068f,"Ausgabe","20. IV. 1945     /     Nachtrag");
            Row(false,0,"Verbandszeug an Bett 7");
            Row(false,1,"ausgegeben.     J. R.");
            Row(false,3,"Gesondertes Blatt");
            Row(false,4,"Durchschrift in Fach 13",rust,.015f);
            Row(false,6,"Nordwand");
            Row(false,7,"Mit der Rückenklammer");
            Row(false,8,"ziehen.");
            Foot(false,"REGISTRATUR     ·     BAU 17");
        }
    }
}
