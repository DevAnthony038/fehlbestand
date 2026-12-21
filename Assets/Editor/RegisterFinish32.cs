using System.Linq;
using UnityEngine;
public static partial class Production19 {
    public static void RegisterFinish32()=>Pass29(()=>{
        var sign=Root("Registratur / 1944").Find("ABLAGE – Wandschrift");
        sign.position=P(14.8f,-.196f,20.814f);
        var field=inherited.Single(r=>r.transform.parent==game.shutter&&r.name=="Grau"&&
            Mathf.Abs(r.bounds.center.x-16.662f)<.016f&&Mathf.Abs(r.bounds.center.y+1.84f)<.016f);
        field.sharedMaterial=stock["Altmetall26"];
        Debug.Log("FB32 final lettering above rail and painted-steel door face");
    });
}
