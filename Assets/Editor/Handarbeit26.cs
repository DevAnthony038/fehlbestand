using UnityEngine;
using V=UnityEngine.Vector3;

public static partial class Production19 {
    static partial void Hands26(){
        Mesh26(game.glove,"Griff26","Handwerk");
        game.glove.name="Griff26";
        game.thumb26=Model(game.glove,"Daumen26",V.zero,0,null,"Handwerk");
        game.reach26=Model(game.cam.transform,"Zughand26",V.zero,0,null,"Handwerk");
        var joints=new[]{P(.032f,.001f,.077f),P(.01f,.001f,.083f),P(-.012f,.001f,.079f),P(-.032f,.001f,.069f),P(.027f,-.004f,.032f)};
        game.fingers26=new Transform[joints.Length];
        for(int i=0;i<joints.Length;i++)game.fingers26[i]=Model(game.reach26,"Zugfinger26"+i,joints[i],0,null,"Handwerk");
        game.reach26.gameObject.SetActive(false);
    }
}
