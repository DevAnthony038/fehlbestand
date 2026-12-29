using System;
using UnityEngine;
using V=UnityEngine.Vector3;

public static partial class Production19 {
    public static void Turm114()=>Pass29(()=>{
        var night=game.yard79.Find("Anlauf65-Silhouette");
        var dawn=Root("Umladung / Schutzraum").Find("Morgenhof24");
        void Place(Transform parent,Material paint,int layer){
            const string id="Turm82-Speicher";
            if(parent.Find(id)||!paint)throw new InvalidOperationException("Check water tower");
            var tower=Node(id,null,new V(12.22f,6.79f,66.68f));
            tower.SetParent(parent,true);
            tower.gameObject.layer=layer;
            tower.gameObject.AddComponent<MeshFilter>().sharedMesh=meshes[id];
            tower.gameObject.AddComponent<MeshRenderer>().sharedMaterial=paint;
        }
        Place(night,night.GetComponent<Renderer>().sharedMaterial,30);
        Place(dawn,stock["Morgen24"],dawn.gameObject.layer);
    });
}
