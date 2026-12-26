using UnityEngine;
public static partial class Production19 {
    public static void PortalFinish59()=>Pass29(()=>{
        var shell=game.exit22.parent;
        foreach(Transform t in shell){
            if(t.name=="Schleusenrahmen23"||t.name=="Torangel26"||t.name=="Messing"||(t.name=="Schwarz"&&t.localPosition.x<0)){
                var r=t.GetComponent<Renderer>();if(r)r.enabled=false;
            }
        }
        var fill=shell.Find("Stillgelegter Einlass");
        fill.localPosition=P(-.718f,1.18f,.018f);
        fill.localScale=P(1.48f,2.36f,.208f);
        Box(shell,"Kalk",P(0,2.378f,.03f),P(2.94f,.16f,.23f),"Sturz Notausgang");
        var sign=shell.Find("Emailschild Notausgang");
        sign.localPosition=P(.708f,sign.localPosition.y,sign.localPosition.z);
        Debug.Log("FB59 single framed emergency exit, former entrance integrated into masonry");
    });
}