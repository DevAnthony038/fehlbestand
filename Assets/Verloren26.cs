using UnityEngine;
public partial class Survey {
    float defeat26;
    void Defeat26(){
        ReadyInk19();
        float t=defeat26,dim=Ease24(t,0,.87f),ink=Ease24(t,.22f,1.29f),back=Ease24(t,1.08f,1.76f);
        Box(-3000,-3000,8000,8000,new Color(.03f,.018f,.012f,dim*.755f));
        Wash25(true,.72f*dim);
        float y=339+(reduced19?0:11*(1-ink));
        // A struck entry in the register. The guard remains in the scene behind the wash.
        var red=new Color(.478f,.14f,.086f);
        float span=523*Ease24(t,.13f,.86f);
        if(span>1)Tint19(new Rect(640-span*.5f,y-49,span,115),washInk19,red*(new Color(1,1,1,.65f*ink)));
        Color gold=new Color(.866f,.705f,.46f,ink);
        for(int i=-1;i<=1;i+=2){
            float len=94*ink;
            Box(i<0?640-104-len:744,229,len,1.15f,new Color(gold.r,gold.g,gold.b,ink*.57f));
        }
        Text("BAU  17     /     21.  IV.  45",640,217,17,gold,false,true,242);
        Letterhead19("Verloren",640,y,99,515,new Color(.97f,.893f,.732f,ink),true);
        var button=new Rect(445,516,390,52);
        bool hot=button.Contains(Event.current.mousePosition);
        var c=hot?paleGold25:ivory;c.a=back;
        Text("Zurück zur Abzweigung",640,520,26,c,false,true,400);
        Text("EINGABE",640,563,15,new Color(gold.r,gold.g,gold.b,.86f*back),false,true,180);
        if(back>.22f&&GUI.Button(button,"",GUIStyle.none))Retry23();
    }
}
