using System;
using UnityEngine;
using V=UnityEngine.Vector3;

public static partial class Production19 {
    public static void Gasse117()=>Pass29(()=>{
        var back=game.yard79.Find("Anlauf65-Silhouette");
        var street=back.Find("Berlin81-Strasse");
        var ramp=back.Find("Berlin81-Rampe").GetComponent<MeshFilter>();
        if(ramp.sharedMesh!=meshes["Berlin81-Rampe"] || back.Find("Gasse83-Fassaden") ||
           street.localPosition!=V.zero || street.localScale!=V.one || street.localRotation!=Quaternion.identity ||
           street.gameObject.layer!=30)throw new InvalidOperationException("Unexpected r21 street");
        ramp.sharedMesh=meshes["Bruch84-Rampe"];
        var front=Node("Gasse83-Fassaden",back,V.zero);
        front.gameObject.layer=street.gameObject.layer;
        front.gameObject.AddComponent<MeshFilter>().sharedMesh=meshes["Gasse83-Fassaden"];
        front.gameObject.AddComponent<MeshRenderer>().sharedMaterial=street.GetComponent<MeshRenderer>().sharedMaterial;
    });
}
