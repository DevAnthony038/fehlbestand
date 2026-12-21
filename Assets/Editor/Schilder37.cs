using System;
using UnityEngine;

public static partial class Production19 {
    public static void Schilder37()=>Pass29(Runde37);
    static void Runde37(){
        Boilers37Assets();
        var upper=Root("Umladung / Schutzraum");
        foreach(var m in upper.GetComponentsInChildren<TextMesh>(true)){
            if(m.transform.parent!=upper||(m.text!="Sammelstelle"&&m.text!="Luftschutzleitung"))continue;
            var old=m.transform;var text=m.text;int side=text=="Sammelstelle"?-1:1;
            var p=old.localPosition;
            old.gameObject.SetActive(false);
            Sign24(upper,text,P(side*1.352f,p.y,p.z),side*90,1.58f,.076f);
        }
        var a=upper.Find("Emailschild Sammelstelle");
        var b=upper.Find("Emailschild Luftschutzleitung");
        if(!a||!b)throw new InvalidOperationException("Both upper enamel signs must exist");
        Debug.Log("FB37 Sammmelstelle and Luftschutzleitung fraktur enamel signs");
    }
    public static void Korrektur44()=>Pass29(()=>{
        var upper=Root("Umladung / Schutzraum");
        int removed=0,kept=0,restored=0;
        for(int i=upper.childCount-1;i>=0;i--){
            var sign=upper.GetChild(i);
            if(sign.name!="Emailschild Sammelstelle"&&sign.name!="Emailschild Luftschutzleitung")continue;
            if(sign.localPosition.y<2f){UnityEngine.Object.DestroyImmediate(sign.gameObject);removed++;}
            else kept++;
        }
        foreach(var text in upper.GetComponentsInChildren<TextMesh>(true)){
            if(text.transform.parent==upper||text.gameObject.activeSelf||text.text!="Sammelstelle")continue;
            text.gameObject.SetActive(true);restored++;
        }
        if(kept!=2)throw new InvalidOperationException("Expected two upper door signs");
        Debug.Log($"FB44 removed {removed} floor signs and restored {restored} book/document headings; {kept} door signs retained");
    });
}
