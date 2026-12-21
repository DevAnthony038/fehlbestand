using UnityEngine;
using V=UnityEngine.Vector3;

public static partial class Production19 {
    static void DisablePart25(Renderer r){
        Hide(r);
        foreach(var c in r.GetComponents<Collider>())c.enabled=false;
    }
    static void Elevator25(){
        var original=game.car;
        foreach(var r in inherited){
            if(!r||!r.enabled)continue;
            var p=r.bounds.center;
            if(r.transform.IsChildOf(original)){DisablePart25(r);continue;}
            if(p.x<19.1f||p.x>22.35f||p.z<26.2f||p.z>29.01f)continue;
            if(r.transform.root.name=="Lift commissioning"&&r.name is "Iron" or "Graphite"||
               r.transform.root.name=="R17 assembly"&&r.name is "Iron" or "Graphite" or "Floor"&&p.z>=26.25f){
                if(p.z<26.39f&&p.y<0)continue;
                DisablePart25(r);
            }
        }
        // The entire shaft is closed around the car. Only the two landings interrupt the skin.
        var shaft=Node("Schacht25",null,P(20.85f,-3,27.63f));
        foreach(float d in new[]{-1f,1f}){
            Box(shaft,"Grau",P(d*1.126f,5.304f,0),P(.236f,10.864f,2.669f),"Schachtwand");
            Box(shaft,"Eisen",P(d*.983f,5.29f,0),P(.053f,10.789f,.106f));
            Box(shaft,"Stahl",P(d*.952f,5.29f,0),P(.012f,10.789f,.039f));
            for(int j=0;j<12;j++)Box(shaft,"Eisen",P(d*.999f,.275f+j*.9f,0),P(.03f,.167f,.38f));
            // Jamb returns butt into the existing walls at z = 29.
            Box(shaft,"Blau",P(d*1.247f,9.394f,1.321f),P(.647f,2.808f,.22f),"Laibung");
            Box(shaft,"Eisen",P(d*1.43f,9.392f,1.478f),P(.039f,2.809f,.167f));
        }
        Box(shaft,"Decke",P(0,10.855f,.555f),P(3.21f,.14f,3.682f),"Schachtdecke");
        Box(shaft,"Grau",P(0,6.572f,-1.34f),P(2.478f,8.52f,.215f),"Rückwand");
        Box(shaft,"Grau",P(0,3.931f,1.341f),P(2.409f,8.102f,.179f),"Stirnwand");
        Box(shaft,"Blau",P(0,10.553f,1.333f),P(1.862f,.505f,.205f),"Sturz");
        Box(shaft,"Estrich",P(0,7.939f,1.294f),P(2.111f,.123f,.182f),"Schwelle");
        Box(shaft,"Estrich",P(0,8.001f,1.864f),P(2.914f,.016f,1.012f));
        Box(shaft,"Eisen",P(0,8.001f,1.222f),P(1.81f,.013f,.104f));
        Model(shaft,"Schachtfassung25",P(0,8.004f,1.424f));
        Sign24(shaft,"Lastenaufzug",P(0,10.657f,1.604f),180,1.218f,.094f);
        for(int j=0;j<8;j++){
            float y=.528f+j*.94f;
            Box(shaft,"Eisen",P(0,y,1.237f),P(1.959f,.052f,.026f));
            if(j>2)Box(shaft,"Eisen",P(0,y,-1.225f),P(1.959f,.052f,.026f));
        }
        Kit24(shaft);
        var cage=Node("Lastenaufzug25",original,P(20.85f,-3,27.63f));
        Model(cage,"Fahrkorb25",V.zero);
        Hit(cage,"Bühnenboden",P(0,-.076f,0),P(1.834f,.152f,2.416f));
        foreach(float d in new[]{-1f,1f}){
            Hit(cage,"Kabine",P(d*.858f,1.156f,0),P(.159f,2.34f,2.367f));
            Hit(cage,"Schachtpfosten",P(d*.773f,1.118f,1.094f),P(.189f,2.255f,.16f));
            Hit(cage,"Schachtpfosten",P(d*.773f,1.118f,-1.094f),P(.189f,2.255f,.16f));
        }
        Model(cage,"Schutzkorb23",P(0,2.337f,0));
        Sign(cage,"Lastenbühne    3",P(-.818f,1.742f,.164f),-90,.056f,.518f,"2B281D");
        Sign(cage,"Höchstlast   450 kg\nTüren schließen sich selbsttätig.",P(-.818f,1.583f,.164f),-90,.042f,.523f,"352C1F");
        Model(cage,"Fahrschalter25",P(.795f,1.463f,-.08f));
        game.call25=Model(cage,"Fahrtaste25",P(.666f,1.45f,-.08f));
        Sign(cage,"FAHRT",P(.689f,1.606f,-.08f),90,.041f,.154f,"181915");
        Hit(cage,"Ascent",P(.714f,1.469f,-.08f),P(.186f,.534f,.304f));
        for(int j=0;j<2;j++){
            var gate=Node(j==0?"Einstieg":"Ausstieg",cage,P(0,0,j==0?-1.108f:1.108f),j==0?0:180);
            game.gateGrid25[j]=Model(gate,"Scherenband25",V.zero);
            game.gateEdge25[j]=Model(gate,"Griffkante25",P(.712f,0,0));
            for(int i=0;i<8;i++)game.gateBars25[j*8+i]=Model(gate,"Scherengitter25",P(-.712f+.178f*i,0,0));
            game.gateStop25[j]=Hit(gate,"Scherengitter",P(0,1.08f,0),P(1.521f,2.169f,.087f)).GetComponent<BoxCollider>();
        }
        game.PoseLift25(0);
        Kit24(cage);
    }
}
