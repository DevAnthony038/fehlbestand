using UnityEngine;
using P=UnityEngine.Vector2;
using V=UnityEngine.Vector3;
using Q=UnityEngine.Quaternion;

public partial class Survey {
    readonly Texture2D[] icons61=new Texture2D[11];
    readonly View61[] bag61=new View61[6];
    int Slots61(){
        int n=0;
        if(parts61.watch)bag61[n++]=View61.Watch;
        if(parts61.key)bag61[n++]=View61.Key;
        if(LooseGear61)bag61[n++]=View61.Gear;
        if(LooseAxle61)bag61[n++]=View61.Axle;
        if(HasDrive61)bag61[n++]=View61.Drive;
        return n;
    }
    void Icons61(){
        var view=new GameObject("Inventarabbild").AddComponent<Camera>();
        view.enabled=false;view.clearFlags=CameraClearFlags.SolidColor;
        view.backgroundColor=new Color(0,0,0,0);view.nearClipPlane=.1f;view.farClipPlane=4;
        view.orthographic=true;
        var rt=RenderTexture.GetTemporary(144,144,24,RenderTextureFormat.ARGB32,RenderTextureReadWrite.Default,4);
        var old=RenderTexture.active;
        var point=Studio61+V.right*23;
        view.transform.position=point+V.back*2;
        void Make(Transform model,View61 id,Q rotation,float width){
            model.SetPositionAndRotation(point,rotation);view.orthographicSize=width;
            view.Render();RenderTexture.active=rt;
            var icon=new Texture2D(144,144,TextureFormat.RGBA32,true);
            icon.ReadPixels(new Rect(0,0,144,144),0,0);icon.Apply(true,true);icons61[(int)id]=icon;
            model.gameObject.SetActive(false);Destroy(model.gameObject);
        }
        try{
            view.targetTexture=rt;
            Make(Watch61.Create(null),View61.Watch,Q.Euler(0,-16,11),.772f);
            Make(Watch61.Key(null),View61.Key,Q.Euler(0,0,45)*Q.Euler(0,90,0),.315f);
            Make(Watch61.Gear(null),View61.Gear,Q.Euler(-7,-17,0),.449f);
            Make(Watch61.Axle(null),View61.Axle,Q.Euler(0,0,45)*Q.Euler(0,82,0),.384f);
            var pair=Watch61.Gear(null);Watch61.Axle(pair);Werk61.Fastener(pair).localPosition=V.back*.136f;
            Make(pair,View61.Drive,Q.Euler(19,-41,0),.495f);
        }finally{
            RenderTexture.active=old;view.targetTexture=null;RenderTexture.ReleaseTemporary(rt);Destroy(view.gameObject);
        }
    }
    static Rect Slot61(int i)=>new Rect(43,142+i*91,87,83);
    static readonly Rect exit61=new Rect(1093,33,145,54),reset61=new Rect(1032,636,203,51);
    bool BagClick61(P mouse){
        var at=new P(mouse.x,720-mouse.y);
        if(exit61.Contains(at)){Exit61();return true;}
        if(reset61.Contains(at)){ResetPuzzle61();return true;}
        for(int i=0;i<Slots61();i++){
            if(!Slot61(i).Contains(at))continue;
            var slot=bag61[i];
            if(slot==View61.Key&&view61==View61.Watch&&!parts61.lid){
                if(V.Dot(watch61.forward,cam.transform.forward)>-.39f)Note61("Vorn sehe ich nur das Zifferblatt.");
                else if(!keyIn61)StartGrip61(Grab61.Lock,mouse);
            }else if(slot==View61.Drive&&view61==View61.Socket)Note61("Die Achse in der Mitte greifen und zur Buchse ziehen.");
            else if(PairReady61&&(slot==View61.Axle||slot==View61.Gear))Inspect61(View61.Pair);
            else Inspect61(slot);
            return true;
        }
        return false;
    }
    string Action61(Grab61 g)=>g switch{
        Grab61.Switch=>parts61.lit?"Ausschalten":"Einschalten",Grab61.Sleeve=>"Hülse verschieben",
        Grab61.Key=>"Schlüssel nehmen",Grab61.Lock=>keyIn61?"Schlüssel drehen":parts61.key?"Schlüssel ansetzen":"Schloss untersuchen",
        Grab61.A or Grab61.B=>"Lasche verschieben",Grab61.Axle=>"Achse nehmen",
        Grab61.Pin=>"Stift bewegen",Grab61.Left or Grab61.Right=>"Riegel verschieben",Grab61.Lid=>"Deckel anheben",
        Grab61.Gear=>"Messingrad nehmen",Grab61.UV=>"Prüflampe nehmen",Grab61.Align=>"Messingrad drehen",
        Grab61.Join=>"Achse einsetzen",Grab61.Secure=>"Sicherung festdrehen",Grab61.Insert=>"Antrieb einsetzen",
        Grab61.Turn=>parts61.inserted?"Antrieb drehen":"Welle prüfen",Grab61.Spin=>"Ansicht drehen",_=>""
    };
    string Guide61(){
        var s=parts61;
        if(view61==View61.Socket){
            if(s.turned)return "Die Kupplung greift.";
            if(s.inserted)return depth61<1?"Die Achse gleitet ins Lager.":"Eingerastet   ·   Linke Maustaste am Zahnkranz halten und im Bogen ziehen";
            if(HasDrive61)return grab61==Grab61.Insert?(travel61>=.74f?"Loslassen zum Einrasten":"Die Achse zur Buchse ziehen"):
                "Linke Maustaste auf der Achse halten und zur Buchse ziehen";
            if(PairReady61)return "Die Teile liegen lose im Gepäck.";
            if(LooseGear61)return "Die Nabe ist leer. Das Messingrad allein findet keinen Halt.";
            return "In der Mitte der Buchse ist eine Nut.";
        }
        if(view61==View61.Gear&&!s.axle)return "Die Nabe ist leer. Das Rad braucht eine passende Achse.";
        if(view61==View61.Drive)return "Reglerantrieb   ·   Bereit für die Aufnahme am Schrank";
        if(view61==View61.Pair)return s.joined?"Die Sicherung mit der linken Maustaste drehen":
            s.aligned?"Die Achse mit gedrückter linker Maustaste ins Rad ziehen":"Linke Maustaste am Zahnkranz halten und im Bogen ziehen";
        return Action61(grab61==Grab61.None?hover61:grab61);
    }
    void GripMarks61(Color gold){
        if(view61!=View61.Socket||!HasDrive61||grab61==Grab61.Spin||V.Dot(socket61.forward,cam.transform.forward)<.53f)return;
        bool pulling=grab61==Grab61.Insert;
        var c=pulling?Project61(socket61.position):Local61(pair61,Head61);
        float r=Mathf.Max(32,Radius61(pulling?socket61:pair61,.119f));
        var tint=hover61==Grab61.Insert&&!pulling||pulling&&travel61>=.74f?Color.white:gold;
        for(int x=-1;x<=1;x+=2)for(int y=-1;y<=1;y+=2){
            float a=c.x+x*r,b=720-c.y+y*r;
            Box(a-(x>0?11:0),b,13,2,tint);
            Box(a,b-(y>0?11:0),2,13,tint);
        }
    }
    void BenchHud61(){
        var m=Event.current.mousePosition;
        var gold=new Color(.91f,.731f,.43f);
        Box(42,82,1195,1,new Color(.72f,.635f,.46f,.48f));
        Text(Name61(view61),48,34,32,ivory,false,false,750);
        Text("Zurück   Esc",1163,43,23,exit61.Contains(m)?Color.white:ivory,false,true,162);
        int n=Slots61();
        if(n>0)Text("Gepäck",48,104,22,gold,false,false,115);
        GripMarks61(gold);
        string info=noticeTime61>0?notice61:Guide61();
        for(int i=0;i<n;i++){
            var rect=Slot61(i);var v=bag61[i];
            bool hot=rect.Contains(m),on=v==view61||view61==View61.Pair&&(v==View61.Axle||v==View61.Gear);
            if(on||hot)Box(rect.x,rect.y+4,2,70,hot?Color.white:gold);
            if(hot&&!on&&view61!=View61.Socket)info=Name61(v);
            Tint19(new Rect(rect.x+9,rect.y+3,74,74),icons61[(int)v],hot?Color.white:new Color(1,1,1,on?1:.86f));
        }
        if(info!=""){
            Box(215,580,852,49,new Color(.036f,.039f,.034f,.84f));
            Text(info,640,589,23,ivory,false,true,831);
        }
        Box(42,645,1195,1,new Color(.72f,.635f,.46f,.48f));
        Text("Links   greifen / ziehen      Rechts   Ansicht drehen      Rad   Zoom      Leertaste   Zentrieren      H   Hinweis",48,661,19,ivory,false,false,942);
        Text("R   Zurücksetzen",1145,661,19,reset61.Contains(m)?Color.white:gold,false,true,191);
    }
    void PocketHud61(){
        if(EntryActive38||search19||comparing||ascending||wake<5)return;
        if(InBag61){
            int n=Slots61();
            var icon=icons61[(int)bag61[0]];
            Tint19(new Rect(38,33,54,54),icon,new Color(1,1,1,.92f));
            Text("Tab",65,87,17,ivory,false,true,72);
        }
        string action=Prompt61();
        if(action!=""){
            style.fontSize=21;
            float w=style.CalcSize(new GUIContent(action)).x+72;
            Box(640-w*.5f,397,w,37,new Color(.021f,.024f,.018f,.74f));
            Text("E    "+action,640,401,21,ivory,false,true,w);
        }
    }
}
