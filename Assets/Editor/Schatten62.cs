using UnityEngine;
using UnityEngine.Rendering;

public static partial class Production19 {
    public static void Schatten62()=>Pass29(()=>{
        if(SystemInfo.graphicsDeviceType==GraphicsDeviceType.Null)
            throw new System.InvalidOperationException("Graphics device required for shadow refresh");
        if(!game.shadows19||game.shadows19.depth!=29)throw new System.InvalidOperationException("Schatten24 missing");
        // Only lamps facing the revised plasterwork. Movable parts stay outside the bake.
        Shadows(0,27);
        foreach(int i in new[]{0,27}){
            var d=game.shadows19.GetPixelData<ushort>(0,i);
            int changes=0;
            for(int j=1;j<d.Length;j++)if(d[j]!=d[j-1])changes++;
            if(changes<200)throw new System.InvalidOperationException("Blank shadow pass "+i);
            Debug.Log("FB62 shadow "+i+" changes="+changes);
        }
    });
}