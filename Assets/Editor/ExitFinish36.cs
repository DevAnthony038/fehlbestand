using System;
using System.Linq;
using UnityEngine;
public static partial class Production19 {
    public static void ExitFinish36()=>Pass29(()=>{
        var leaf=game.exit22;
        var shell=leaf.parent;
        var plate=shell.Find("Emailschild Schleuse");
        if(!plate)throw new InvalidOperationException("Old enamel sign not found");
        var caption=plate.GetComponentInChildren<TextMesh>();
        if(!caption||caption.text!="Schleuse")throw new InvalidOperationException("Wrong sign");
        caption.text="Notausgang";
        plate.name="Emailschild Notausgang";
        caption.gameObject.name="Schrift – Notausgang";
        caption.characterSize*=.97f;
        caption.characterSize*=Mathf.Min(1,.928f/Mathf.Max(.001f,caption.GetComponent<Renderer>().bounds.size.x));
        var duplicate=shell.GetComponentsInChildren<TextMesh>(true).Single(t=>t.transform.parent==shell&&t.text=="NOTAUSGANG");
        duplicate.gameObject.SetActive(false);

        var art36=leaf.GetComponentsInChildren<Transform>().Single(t=>t.parent==leaf&&t.name=="Schwere Bunkertür – Blender");
        art36.localScale=P(1.075f,1.036f,1);
        var coat=Lack30("Schleusenblech36",1,new Color32(68,77,64,255));
        art36.Find("Notausgang – 0").GetComponent<Renderer>().sharedMaterial=coat;
        art36.Find("Notausgang – 2").GetComponent<Renderer>().sharedMaterial=stock["Stahl"];
        // Fixed dark sealing returns behind the leaf, not extra collision in its swing.
        foreach(float x in new[]{.063f,1.356f})
            Box(shell,"Schwarz",P(x,1.119f,.111f),P(.077f,2.218f,.081f));
        Box(shell,"Schwarz",P(.71f,2.218f,.105f),P(1.31f,.079f,.109f));
        Debug.Log("FB36 one readable Fraktur sign; painted leaf fills opening");
    });
}
