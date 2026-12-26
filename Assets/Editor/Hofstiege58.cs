using System;
using System.Linq;
using UnityEngine;
using U=UnityEngine.Object;

public static partial class Production19 {
    public static void Hofstiege58()=>Pass29(ApplyHofstiege58);
    static void ApplyHofstiege58(){
        var leaf=game.exit22;
        var shell=leaf.parent;
        var old=leaf.Cast<Transform>().SingleOrDefault(t=>t.name.StartsWith("Schwere Bunker")&&t.name.EndsWith("Blender"));
        if(!old)throw new InvalidOperationException("Altes Notausgangsmodell fehlt");
        U.DestroyImmediate(old.gameObject);
        var coat=Lack30("Hofstiege58Lack",1,new Color32(73,82,69,255));
        var moving=Node("Notausgang - gekantetes Stahlblatt",leaf,P(0,1.12f,-.015f));
        Blender34(moving,"Hofstiege58Blatt","Türblatt",coat);
        FixWinding35("Hofstiege58Blatt");
        var fixedFrame=Node("Notausgang - Stahlzarge",shell,P(.708f,1.12f,-.039f));
        Blender34(fixedFrame,"Hofstiege58Zarge","Türzarge",coat);
        FixWinding35("Hofstiege58Zarge");
        game.exitHandle24.localPosition=P(.028f,1.10f,-.192f);
        Debug.Log("FB58 one emergency door, separate fixed steel frame and original exit trigger");
    }
}
