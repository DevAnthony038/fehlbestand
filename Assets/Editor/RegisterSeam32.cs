using System.Linq;
using UnityEngine;
public static partial class Production19 {
    public static void RegisterSeam32()=>Pass29(()=>{
        var stain=inherited.Single(r=>r.name=="Seep2"&&r.transform.root.name=="Enamel and water damage"&&
            Mathf.Abs(r.bounds.center.x-15.1f)<.016f&&Mathf.Abs(r.bounds.center.z-20.813f)<.016f);
        stain.enabled=false;
        Debug.Log("FB32 removed water decal across the passage aperture");
    });
}
