using UnityEngine;
public static partial class Production19 {
    public static void PortalSchild60()=>Pass29(()=>{
        var shell=game.exit22.parent;
        var sign=shell.Find("Emailschild Notausgang");
        sign.localPosition=P(.30f,sign.localPosition.y-.055f,sign.localPosition.z);
        var fill=shell.Find("Stillgelegter Einlass");
        fill.localPosition=P(-.718f,1.235f,.018f);
        fill.localScale=P(1.48f,2.47f,.208f);
        var header=shell.Find("Sturz Notausgang");
        header.localPosition=P(.705f,2.378f,.03f);
        header.localScale=P(1.48f,.16f,.23f);
        Debug.Log("FB60 unobstructed exit sign");
    });
}