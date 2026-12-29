using UnityEngine;
using V=UnityEngine.Vector3;

public partial class Survey {
    public Mesh[] gurt106;
}

static partial class Werk61 {
    public static void Riemen100(Mesh[] parts,Material surface){
        var root=GameObject.Find("Tragriemen – Rückgabe").transform;
        var sign=root.GetComponentInChildren<TextMesh>();
        sign.transform.SetParent(root,true);
        foreach(Transform old in root)if(old!=sign.transform)old.gameObject.SetActive(false);
        root.SetPositionAndRotation(new V(17.1245f,-1.535f,10.47f),Quaternion.Euler(0,90,0));
        root.localScale=V.one;
        sign.transform.SetLocalPositionAndRotation(new V(0,.069f,.026f),Quaternion.Euler(0,180,0));
        sign.color=new Color32(219,200,163,255);
        Cast(root,"Bohle",V.zero,parts[0],surface);
        Cast(root,"Schlaufen",V.zero,parts[1],surface);
    }
}