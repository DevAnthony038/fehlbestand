using UnityEngine;
using V=UnityEngine.Vector3;
using Q=UnityEngine.Quaternion;

static partial class Werk61 {
    public static Transform Tag78(){
        var t=Part(null,"Ausgabemarke · 07 L");
        Plate(t,"Brünierung",V.zero,new V(.115f,.067f,.0045f),Brass,.013f);
        Plate(t,"Prägefeld",new V(.008f,0,-.0024f),new V(.083f,.05f,.0006f),Gold,.005f);
        Disc(t,"Öse",new V(-.044f,0,0),.009f,.0058f,Steel,Q.identity,.005f);
        Disc(t,"Loch",new V(-.044f,0,0),.005f,.0051f,Black);
        Plate(t,"Kerbe",new V(.034f,.031f,0),new V(.009f,.006f,.0046f),Black,.001f);
        return t;
    }
}
