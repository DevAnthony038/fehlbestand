using UnityEngine;
using V=UnityEngine.Vector3;

public static partial class Production19 {
    static void Casting25(){
        // Leave the original examine target in place. The replacement uses the same patch of wall.
        foreach(var r in inherited){
            if(!r||!r.enabled)continue;
            var p=r.bounds.center;
            if(r.name=="1943 / damaged wall casting"||
              (r.transform.root.name=="Enamel and water damage"&&Mathf.Abs(p.x)<1.17f&&p.z>22.71f&&p.z<22.89f&&
              (r.name=="Bronze"||r.name=="Graphite"||r.name=="Ink")))Hide(r);
        }
        var casting=Node("Wandguss25",null,P(0,1.759f,22.891f));
        Model(casting,"Amtsguss25",V.zero);
        foreach(float x in new[]{-.817f,.817f,0f})
            Box(casting,"Eisen",P(x,x==0?-.31f:.324f,.002f),P(.044f,.044f,.031f));
        Kit24(casting);
    }
    static void Spind25(){
        var bank=game.locker;
        var unit=Node("Schrankbeschlag25",bank,V.zero);
        Model(unit,"Spindwangen25",P(1.42f,0,12));
        foreach(var r in bank.GetComponentsInChildren<Renderer>()){
            if(r.name.StartsWith("Face")||r.name=="Locker")Finish(r.transform,"Kasten");
        }
        for(int i=0;i<3;i++){
            var p=P(1.084f,1.39f,11.43f+i*.57f);
            Model(unit,"Stellfassung25",p);
            game.steller25[i]=Model(unit,"Steller25",p);
            Hit(game.steller25[i],"Dial"+i,P(-.042f,0,0),P(.096f,.225f,.225f));
        }
        Model(unit,"Hebellager25",P(1.074f,1.13f,12));
        var test=game.pruefer25=Model(unit,"Pruefhebel25",P(1.009f,1.13f,12));
        Hit(test,"Test",P(0,-.076f,0),P(.079f,.201f,.085f));
        Hit(test,"Test",P(0,-.151f,0),P(.073f,.074f,.276f));
        // Brush strips follow the carriage. The rail clearance remains behind folded end caps.
        foreach(float d in new[]{-1f,1f}){
            Box(unit,"Schwarz",P(1.818f,1.163f,12+d*.846f),P(.012f,2.316f,.038f));
            Box(unit,"Eisen",P(1.788f,1.156f,12+d*.865f),P(.048f,2.311f,.011f));
        }
        Box(unit,"Schwarz",P(1.793f,2.3f,12),P(.062f,.019f,1.728f));
        // The fixed returns start behind the travelling gasket. The tag hangs under the lintel behind the closed bank.
        foreach(var r in inherited)if(r&&r.name=="Graphite"&&(r.bounds.center-P(1.803f,2.32f,12)).sqrMagnitude<.00001f)Hide(r);
        var jamb=Node("Wartungsfalz",null,P(1.866f,0,12));
        foreach(float side in new[]{-1f,1f}){
            Box(jamb,"Schwarz",P(0,1.123f,side*.828f),P(.077f,2.246f,.051f));
            Box(jamb,"Eisen",P(.008f,1.121f,side*.803f),P(.061f,2.242f,.01f));
        }
        var plate=Sign24(jamb,"04    Wartung",P(.006f,2.189f,0),90,.694f,.078f);
        plate.localScale=P(1,.572f,1);
        Kit24(jamb);
        Kit24(unit);
    }
}
