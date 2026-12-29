using UnityEngine;
using V=UnityEngine.Vector3;
using Q=UnityEngine.Quaternion;
using P=UnityEngine.Vector2;

public partial class Survey {
    public Mesh[] zeichen108;
    Transform left108,right108;
    float match108;
    void Install108(){
        // Only the upper archive. The other desk and the working F 34 stay intact.
        var upper=drawers24[4].parent;
        var old=upper.Find("Schaltertisch23/Pauskasten23");
        old.gameObject.SetActive(false);
        var legend=upper.Find("Pausplan");
        foreach(var s in legend.GetComponentsInChildren<TextMesh>(true))
            if(s.text.Contains("HOFSTIEGE"))s.text="HOFSTIEGE                         EINLASS";
        var bed=Werk61.Cast(null,"Zeichenunterlage",new V(24.7f,5.931f,38.801f),zeichen108[0],werk80);
        left108=Werk61.Cast(bed,"Links",new V(-.531f,.0225f,-.014f),zeichen108[1],werk80);
        right108=Werk61.Cast(bed,"Rechts",new V(.531f,.0225f,-.014f),zeichen108[2],werk80);
        Werk61.Cast(bed,"Maßstab",new V(0,.0072f,.26f),zeichen108[3],werk80);
        Werk61.Pick(bed,"Plan22",new V(0,.009f,0),new V(1.34f,.014f,.575f));
        board85=Werk61.Part(bed,"Pläne",V.zero,Q.Euler(90,0,0));
    }
    V Paper108(P p){
        float d=P.Distance(p,Local61(board85,rest85));
        if(P.Distance(p,Local61(board85,slotA85))<d)return slotA85;
        if(P.Distance(p,Local61(board85,slotB85))<d)return slotB85;
        return rest85;
    }
    void Move108(float dt){
        bool active=view61==View61.Compare;
        float t=active?approach92:0;
        float open=Ease24(t,0,.25f)*(1-Ease24(t,.72f,.99f));
        left108.localRotation=Q.Euler(0,0,28*open);
        right108.localRotation=Q.Euler(0,0,-28*open);
        if(!active)return;
        float u=1-Ease24(t,.25f,.72f);
        original85.localPosition=slotA85+new V(.12f,-.08f,0)*u;
        decoy85.localPosition=slotB85+new V(-.12f,-.08f,0)*u;
        if(match108>0){
            chart85.localPosition=V.MoveTowards(chart85.localPosition,slotB85+V.back*.0021f,dt*.68f);
            match108=Mathf.Max(0,match108-dt);
            if(match108==0)FinishCompare108();
        }else if(match108<0)match108=Mathf.Min(0,match108+dt);
        else if(grab61!=Grab61.Overlay)
            chart85.localPosition=V.MoveTowards(chart85.localPosition,rest85,dt*1.12f);
    }
}