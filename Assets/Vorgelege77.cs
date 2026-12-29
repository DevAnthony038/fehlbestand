using UnityEngine;
using V=UnityEngine.Vector3;

static partial class Werk61 {
    // In cabinet coordinates the underside of the existing lever is at y=.686.
    public static Transform Catch77(Transform t){
        Disc(t,"Bundlager",new V(0,.463f,.004f),.083f,.064f,Black);
        Plate(t,"Gleitbett",new V(0,.556f,.114f),new V(1.05f,.095f,.117f),Green,.02f);
        foreach(int side in new[]{-1,1}){
            Plate(t,"Wange",new V(side*.482f,.552f,-.041f),new V(.066f,.078f,.204f),Black,.012f);
            Plate(t,"Schuh",new V(side*.482f,.520f,-.168f),new V(.066f,.034f,.089f),Steel,.006f);
            Screw(t,side*.482f,.52f,-.215f,.018f);
        }
        Plate(t,"Laufschiene",new V(0,.595f,-.130f),new V(1.034f,.03f,.08f),Steel,.007f);
        var rack=Part(t,"Schubriegel");
        const float pitch=2*Mathf.PI*.069f/12;
        Plate(rack,"Stange",new V(.232f,.561f,-.17f),new V(.61f,.043f,.047f),Steel,.008f);
        for(int k=-1;k<15;k++)
            Plate(rack,"Zahn",new V(k*pitch,.533f,-.17f),new V(.014f,.021f,.039f),Brass,.004f);
        Plate(rack,"Klaue",new V(0,.611f,-.178f),new V(.077f,.106f,.044f),Black,.009f);
        Plate(rack,"Sperre",new V(0,.654f,-.101f),new V(.082f,.059f,.187f),Steel,.01f);
        Plate(rack,"Lack",new V(0,.62f,-.202f),new V(.077f,.023f,.005f),Red,.002f);
        Screw(rack,0,.568f,-.204f,.016f);
        return rack;
    }
}