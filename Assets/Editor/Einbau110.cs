using System;
using System.Linq;
using UnityEngine;
using V=UnityEngine.Vector3;

public static partial class Production19 {
    public static void Kessel110()=>Pass29(()=>{
        if(groups.Any(g=>g.name=="Luftwache - Armaturen"))throw new InvalidOperationException("r20 already present");
        var root=Node("Luftwache - Armaturen",null,V.zero);
        for(int i=-1;i<=1;i++){
            var at=new V(19.45f+1.38f*i,-3,21.81f);
            if(!inherited.Any(m=>m.name=="Kessel"&&V.Distance(m.transform.position,at+V.up*1.31f)<.0001f))
                throw new InvalidOperationException("Missing boiler "+at);
            var stand=Model(root,"Luft80-Guss",at);
            var dial=Model(stand,"Luft80-Instrument",new V(0,1.69f,.56f));
            Sign(dial,"mm WS",new V(0,-.053f,.0055f),180,.014f,.073f,"3C3026");
            var needle=Model(stand,"Luft80-Zeiger",new V(0,1.69f,.567f));
            needle.localRotation=Quaternion.Euler(0,0,i==1?-123.3f:i==0?-124.3f:-125);
        }
    });
}
