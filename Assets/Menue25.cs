using UnityEngine;
using V=UnityEngine.Vector3;

public partial class Survey {
    Texture2D shadeSide25,shadeBase25;
    Texture2D[] pauseMarks25;
    readonly float[] settingsGlow27=new float[14];
    float SettingGlow27(int index,bool active){
        if(Event.current.type==EventType.Repaint)
            settingsGlow27[index]=reduced19?(active?1:0):Mathf.MoveTowards(settingsGlow27[index],active?1:0,Time.unscaledDeltaTime/.14f);
        return Mathf.SmoothStep(0,1,settingsGlow27[index]);
    }
    int pauseChoice25,setting25,drag25=-1;
    V pausedEye25;
    Quaternion pausedLook25;
    float pausedFov25;
    bool storedView25;
    readonly Color oldGold25=new Color(.843f,.643f,.38f);
    readonly Color paleGold25=new Color(1,.848f,.603f);
    static readonly string[] pauses25={"Weiterspielen","Speichern","Einstellungen","Hauptmenü"};
    
    static readonly string[] grains25={"Aus","Wenig","Normal","Stark"};
    void Sprung25(string next){
        if(next=="Title")titleFocusReady27=false;
        menuHoverId25=-1;menuHoverCandidate25=-1;
        if(page==""&&next=="Pause"){
            pausedEye25=cam.transform.localPosition;pausedLook25=cam.transform.localRotation;
            pausedFov25=cam.fieldOfView;storedView25=true;pauseChoice25=0;
        }
        if(next=="Settings"){category25=0;categoryFade25=1;setting25=-1;drag25=-1;System.Array.Clear(settingsGlow27,0,settingsGlow27.Length);PrepareResolutions25();}
        // Keep the eye, hands, mechanism pose and the game camera intact in both pause pages.
        bool freeze=next=="Pause"||(next=="Settings"&&back=="Pause");
        if(!running)Time.timeScale=freeze?0:1;
        if(!freeze&&storedView25){
            if(next==""){
                cam.transform.localPosition=pausedEye25;cam.transform.localRotation=pausedLook25;cam.fieldOfView=pausedFov25;
            }
            storedView25=false;
        }
    }
    void Wash25(bool bottom=false,float opacity=.91f){
        // A single, bilinearly filtered alpha ramp also avoids hairlines at fractional UI scales.
        if(!shadeSide25){
            const int n=1024;
            shadeSide25=new Texture2D(n,1,TextureFormat.RGBA32,false);
            shadeBase25=new Texture2D(1,n,TextureFormat.RGBA32,false);
            var side=new Color32[n];var foot=new Color32[n];
            for(int j=0;j<n;j++){
                float u=j/(n-1f);
                side[j]=new Color32(255,255,255,(byte)Mathf.RoundToInt(255*(1-Ease24(u,.41f,.936f))));
                foot[j]=new Color32(255,255,255,(byte)Mathf.RoundToInt(255*(1-Ease24(u,.526f,.975f))));
            }
            shadeSide25.wrapMode=shadeBase25.wrapMode=TextureWrapMode.Clamp;
            shadeSide25.SetPixels32(side);shadeSide25.Apply(false,true);
            shadeBase25.SetPixels32(foot);shadeBase25.Apply(false,true);
        }
        var c=new Color(.012f,.009f,.006f,opacity);
        if(bottom)Tint19(new Rect(-2000,428,5280,564),shadeBase25,c);
        else Tint19(new Rect(-932,-1200,2250,3120),shadeSide25,c);
    }
    void Brush25(float x,float y,float width,float alpha=.54f){
        ReadyInk19();
        Tint19(new Rect(x,y-37,width,74),washInk19,new Color(.805f,.531f,.225f,alpha));
    }
    int menuHoverId25=-1,menuHoverCandidate25=-1;
    void BeginMenuHover25(){if(Event.current.type==EventType.Repaint)menuHoverCandidate25=-1;}
    void TrackMenuHover25(int id,Rect hit){
        if(!running&&menuPointerInside27&&Event.current.type==EventType.Repaint&&hit.Contains(Event.current.mousePosition))
            menuHoverCandidate25=id;
    }
    bool MenuHoverChanged25(int target){
        bool changed=target>=0&&target!=menuHoverId25;
        menuHoverId25=target;return changed;
    }
    void FinishMenuHover25(){
        if(!running&&Event.current.type==EventType.Repaint&&MenuHoverChanged25(menuHoverCandidate25))TitleHoverSound27();
    }
    bool SoundButton25(int id,Rect hit){
        TrackMenuHover25(id,hit);
        bool clicked=GUI.Button(hit,"",GUIStyle.none);
        if(clicked&&!running)MenuKey27(true);
        return clicked;
    }

    void Pause19(){
        BeginMenuHover25();
        ReadyInk19();
        if(pauseMarks25==null)pauseMarks25=new[]{DrawMark19(16),DrawMark19(17),titleMarks26[1],DrawMark19(18),titleMarks26[3]};
        Box(-2000,-1200,5280,3120,new Color(.018f,.012f,.008f,.255f));Wash25(false,.827f);
        Letterhead19("Pause",113,172,78,402,ivory);
        var here=Event.current.mousePosition;
        bool moved=(here-lastMouse).sqrMagnitude>.001f;
        if(moved&&!running){
            for(int i=0;i<pauses25.Length;i++)if(new Rect(93,261+i*56,317,49).Contains(here)){pauseChoice25=i;break;}
        }
        for(int i=0;i<pauses25.Length;i++){
            int y=285+i*56;
            var r=new Rect(93,y-24,317,49);
            bool selected=i==pauseChoice25;
            Tint19(new Rect(118,y-15,31,31),pauseMarks25[i],selected?ivory:new Color(.65f,.51f,.35f));
            Text(pauses25[i],187,y-17,26,selected?ivory:new Color(.71f,.65f,.55f),selected,false,280);
            if(SoundButton25(500+i,r)){ChoosePause25(i);return;}
        }
        if(saveError19!="")Text(saveError19,116,617,20,ivory,false,false,538);
        FinishMenuHover25();lastMouse=here;
    }
    void ChoosePause25(int i){
        switch(i){
            case 0:Open("");break;
            case 1:if(!Save19(true))saveError19="Erst den laufenden Vorgang beenden.";break;
            case 2:back="Pause";Open("Settings");break;
            case 3:
                if(!Save19()&&wake>=5){saveError19="Erst den laufenden Vorgang beenden.";return;}
                focusIndex=0;Open("Title");break;
        }
    }
    static readonly string[] categoryNames25={"Allgemein","Audio","Anzeige"};
    static readonly int[][] categoryRows25={new[]{-1,0,7,9,10},new[]{-1,1,2,3,4,5,10},new[]{-1,11,6,8,10}};
    int category25;
    float categoryFade25=1;
    void ChangeCategory25(int next){
        if(next==category25){setting25=-1;return;}
        category25=next;setting25=-1;drag25=-1;
        categoryFade25=reduced19?1:0;
        System.Array.Clear(settingsGlow27,0,settingsGlow27.Length);
    }
    Color CategoryInk25(Color c){c.a*=categoryFade25;return c;}
    void MenuKeys25(bool enter){
        var delta=Input.GetKeyDown(KeyCode.UpArrow)?-1:Input.GetKeyDown(KeyCode.DownArrow)?1:0;
        bool tab=Input.GetKeyDown(KeyCode.Tab);
        if(page=="Pause"){
            if(tab)delta=1;
            pauseChoice25=(pauseChoice25+pauses25.Length+delta)%pauses25.Length;
            if(delta!=0)TitleHoverSound27();
            if(enter){MenuKey27(true);ChoosePause25(pauseChoice25);}
            return;
        }
        if(tab){TitleHoverSound27();ChangeCategory25((category25+3+(Input.GetKey(KeyCode.LeftShift)||Input.GetKey(KeyCode.RightShift)?-1:1))%3);return;}
        int direction=Input.GetKeyDown(KeyCode.LeftArrow)?-1:Input.GetKeyDown(KeyCode.RightArrow)?1:0;
        var order=categoryRows25[category25];
        int at=System.Array.IndexOf(order,setting25);
        if(delta!=0){TitleHoverSound27();setting25=order[(Mathf.Max(0,at)+order.Length+delta)%order.Length];return;}
        if(setting25==-1){
            if(direction!=0){TitleHoverSound27();ChangeCategory25((category25+3+direction)%3);}
            else if(enter){MenuKey27(true);setting25=order[1];}
            return;
        }
        if(direction!=0&&setting25<6){
            MenuKey27(true);
            float d=direction*.02f;
            switch(setting25){
                case 0:sens=Mathf.Clamp(sens+direction*.1f,.45f,5);break;
                case 1:volume=Mathf.Clamp01(volume+d);break;
                case 2:music=Mathf.Clamp01(music+d);break;
                case 3:air=Mathf.Clamp01(air+d);break;
                case 4:effects=Mathf.Clamp01(effects+d);break;
                case 5:keyLevel=Mathf.Clamp01(keyLevel+d);break;
            }
        }else if(enter||(direction!=0&&setting25!=10)){MenuKey27(true);SelectSetting25(setting25,direction==0?1:direction);}
    }
    void SelectSetting25(int i,int direction=1){
        switch(i){
            case 6:grain=(grain+grains25.Length+direction)%grains25.Length;break;
            case 7:typing=!typing;break;
            case 8:flicker=!flicker;break;
            case 9:reduced19=!reduced19;break;
            case 10:Open(back);break;
            case 11:ChangeResolution25(direction);break;
        }
    }
    System.Collections.Generic.List<Vector2Int> resolutionModes25;
    Vector2Int selectedResolution25;
    void PrepareResolutions25(){
        resolutionModes25=new System.Collections.Generic.List<Vector2Int>();
        var desktop=Screen.currentResolution;
        void Add(int w,int h){
            var v=new Vector2Int(w,h);
            if(w>=960&&h>=540&&!resolutionModes25.Contains(v))resolutionModes25.Add(v);
        }
        foreach(var r in Screen.resolutions)if(r.width<=desktop.width&&r.height<=desktop.height)Add(r.width,r.height);
        foreach(int w in new[]{1280,1600,1920,2560,3840})if(w<=desktop.width&&w*9/16<=desktop.height)Add(w,w*9/16);
        Add(desktop.width,desktop.height);
        selectedResolution25=new Vector2Int(Screen.width,Screen.height);
        if(!resolutionModes25.Contains(selectedResolution25))resolutionModes25.Add(selectedResolution25);
        resolutionModes25.Sort((a,b)=>a.x==b.x?a.y.CompareTo(b.y):a.x.CompareTo(b.x));
    }
    void ChangeResolution25(int direction){
        if(resolutionModes25==null)PrepareResolutions25();
        int i=resolutionModes25.IndexOf(selectedResolution25);
        selectedResolution25=resolutionModes25[(Mathf.Max(i,0)+resolutionModes25.Count+direction)%resolutionModes25.Count];
        Screen.SetResolution(selectedResolution25.x,selectedResolution25.y,Screen.fullScreenMode);
    }
    bool OptionHot25(int i,Rect r){
        var mouse=Event.current.mousePosition;
        if(drag25<0&&!running&&(mouse-lastMouse).sqrMagnitude>.001f&&r.Contains(mouse))setting25=i;
        return setting25==i;
    }
    readonly Color muted25=new Color(.69f,.65f,.56f);
    Texture2D sliderDisc25;
    void SliderDisc25(float x,float y,float size,Color color){
        if(!sliderDisc25){
            const int n=32;
            sliderDisc25=new Texture2D(n,n,TextureFormat.RGBA32,false);
            var pixels=new Color32[n*n];
            for(int j=0;j<n;j++)for(int i=0;i<n;i++){
                float d=Vector2.Distance(new Vector2(i+.5f,j+.5f),new Vector2(16,16));
                pixels[j*n+i]=new Color32(255,255,255,(byte)Mathf.RoundToInt(255*Mathf.Clamp01(15.7f-d)));
            }
            sliderDisc25.SetPixels32(pixels);sliderDisc25.Apply(false,true);
            sliderDisc25.wrapMode=TextureWrapMode.Clamp;sliderDisc25.filterMode=FilterMode.Bilinear;
        }
        Tint19(new Rect(x-size/2,y-size/2,size,size),sliderDisc25,color);
    }
    float sliderNotch25,sliderTickTime25;
    bool SliderNotch25(float position,float now){
        if(Mathf.Abs(position-sliderNotch25)<.035f||now-sliderTickTime25<.12f)return false;
        sliderNotch25=position;sliderTickTime25=now;return true;
    }
    void SliderTick25(){
        if(!menuHover27||effects*keyLevel<=0)return;
        menuHover27.clip=Next26("Schalter");
        menuHover27.volume=effects*keyLevel*.52f;
        menuHover27.pitch=Random.Range(1.16f,1.23f);
        menuHover27.Play();
    }
    const float controlsLeft25=368,controlsRight25=641;
    void Level25(int index,string label,ref float val,int y,float min=0,float max=1){
        const float left=controlsLeft25+1.6f,width=controlsRight25-76-left;
        var active=OptionHot25(index,new Rect(107,y-24,567,50));
        var track=new Rect(left-13,y-22,width+26,44);
        TrackMenuHover25(600+index,track);
        var ev=Event.current;
        if(ev.type==EventType.MouseDown&&ev.button==0&&track.Contains(ev.mousePosition)){
            drag25=index;setting25=index;if(!running)MenuKey27(true);
        }
        if(index==drag25&&(ev.type==EventType.MouseDown||ev.type==EventType.MouseDrag||ev.type==EventType.MouseUp)){
            float position=Mathf.Clamp01((ev.mousePosition.x-left)/width);
            val=Mathf.Lerp(min,max,position);
            if(ev.type==EventType.MouseDown){sliderNotch25=position;sliderTickTime25=Time.unscaledTime;}
            else if(ev.type==EventType.MouseDrag&&!running&&SliderNotch25(position,Time.unscaledTime))SliderTick25();
            if(ev.type==EventType.MouseUp)drag25=-1;
            ev.Use();
        }
        float focus=SettingGlow27(index,active);
        Text(label,116,y-13,24,CategoryInk25(Color.Lerp(ivory,paleGold25,focus)),false,false,229);
        float x=left+width*Mathf.InverseLerp(min,max,val);
        var rail=CategoryInk25(new Color(.35f,.32f,.27f,.95f));
        Box(left,y-1.6f,width,3.2f,rail);
        SliderDisc25(left,y,3.2f,rail);SliderDisc25(left+width,y,3.2f,rail);
        var fill=CategoryInk25(Color.Lerp(new Color(.76f,.72f,.62f),oldGold25,focus));
        Box(left,y-1.6f,Mathf.Max(0,x-left),3.2f,fill);
        SliderDisc25(left,y,3.2f,fill);
        SliderDisc25(x,y,9+focus*3,CategoryInk25(Color.Lerp(ivory,paleGold25,focus)));
        string value=max==1?Mathf.RoundToInt(val*100)+" %":val.ToString("0.0",System.Globalization.CultureInfo.GetCultureInfo("de-DE"));
        style.fontSize=23;style.fontStyle=FontStyle.Normal;style.alignment=TextAnchor.UpperRight;
        style.normal.textColor=CategoryInk25(Color.Lerp(ivory,paleGold25,focus));style.wordWrap=false;
        GUI.Label(new Rect(controlsRight25-72,y-12,72,40),value,style);
    }
    void Arrow25(Rect r,bool right,bool hot,float fade=1){
        Color c=hot?paleGold25:muted25;c.a*=fade;
        float x=r.center.x,y=r.center.y;
        for(int p=0;p<6;p++){float dx=right?p:-p;Box(x+dx-2,y-5+p,1.8f,1.8f,c);Box(x+dx-2,y+5-p,1.8f,1.8f,c);}
    }
    void Selector25(int i,string label,int y,string value){
        bool hot=OptionHot25(i,new Rect(107,y-24,567,50));
        float focus=SettingGlow27(i,hot);
        Text(label,116,y-13,24,CategoryInk25(Color.Lerp(ivory,paleGold25,focus)),false,false,225);
        var a=new Rect(controlsLeft25+7-24,y-22,48,44);
        var b=new Rect(controlsRight25-5-24,y-22,48,44);
        var mid=new Rect(a.xMax,y-22,b.x-a.xMax,44);
        Arrow25(a,false,a.Contains(Event.current.mousePosition)||hot,categoryFade25);
        Arrow25(b,true,b.Contains(Event.current.mousePosition)||hot,categoryFade25);
        Text(value,mid.center.x,y-12,23,CategoryInk25(Color.Lerp(ivory,paleGold25,focus)),false,true,mid.width-8);
        bool prev=SoundButton25(200+i*3,a);
        bool next=SoundButton25(201+i*3,b);
        bool middle=SoundButton25(202+i*3,mid);
        if(prev||next||middle){setting25=i;SelectSetting25(i,prev?-1:1);}
    }
    void Options(){
        BeginMenuHover25();
        if(resolutionModes25==null)PrepareResolutions25();
        // Keep the original menu scene visible to the right, but give labels a dark reading field.
        Box(-2000,-1200,5280,3120,new Color(.018f,.015f,.011f,.34f));Wash25(false,.94f);
        Letterhead19("Einstellungen",89,98,49,478,ivory);
        for(int i=0;i<categoryNames25.Length;i++){
            var hit=new Rect(89+i*182,185,164,45);
            bool selected=i==category25,hover=hit.Contains(Event.current.mousePosition);
            Text(categoryNames25[i],98+i*182,197,24,selected?paleGold25:hover?ivory:muted25,selected,false,156);
            if(SoundButton25(100+i,hit))ChangeCategory25(i);
        }
        if(Event.current.type==EventType.Repaint)
            categoryFade25=reduced19?1:Mathf.MoveTowards(categoryFade25,1,Time.unscaledDeltaTime/.17f);
        const int step=62, contentCenter=418;
        int count=categoryRows25[category25].Length-2;
        int first=contentCenter-(count-1)*step/2;
        if(category25==0){
            Level25(0,"Mausempfindlichkeit",ref sens,first,.45f,5);
            Selector25(7,"Schrift",first+step,typing?"Laufend":"Sofort");
            Selector25(9,"Bewegung",first+2*step,reduced19?"Reduziert":"Normal");
        }else if(category25==1){
            Level25(1,"Gesamtlautstärke",ref volume,first);
            Level25(2,"Musik",ref music,first+step);
            Level25(3,"Lüftung",ref air,first+2*step);
            Level25(4,"Geräusche",ref effects,first+3*step);
            Level25(5,"Schreibmaschine",ref keyLevel,first+4*step);
        }else{
            Selector25(11,"Auflösung",first,selectedResolution25.x+" × "+selectedResolution25.y);
            Selector25(6,"Körnung",first+step,grains25[grain]);
            Selector25(8,"Flackern",first+2*step,flicker?"Ein":"Aus");
        }
        var backButton=new Rect(94,619,155,48);
        bool hot=OptionHot25(10,backButton);
        Arrow25(new Rect(93,619,26,48),false,hot);
        Text("Zurück",128,631,25,hot?paleGold25:ivory,false,false,107);
        if(SoundButton25(400,backButton))SelectSetting25(10);
        FinishMenuHover25();lastMouse=Event.current.mousePosition;
    }
    void CheckSettingsTabs66(string dest){
        // Isolated QA only; no physical display mode is changed.
        var prior=category25;
        int previousGrain=grain;bool previousFlicker=flicker,previousTyping=typing,previousMotion=reduced19;
        SelectSetting25(6,-1);if(grain!=(previousGrain+3)%4)throw new System.InvalidOperationException("Settings grain reverse");
        SelectSetting25(6,1);
        SelectSetting25(7);if(typing==previousTyping)throw new System.InvalidOperationException("Settings text toggle");SelectSetting25(7);
        SelectSetting25(8);if(flicker==previousFlicker)throw new System.InvalidOperationException("Settings flicker toggle");SelectSetting25(8);
        SelectSetting25(9);if(reduced19==previousMotion)throw new System.InvalidOperationException("Settings motion toggle");SelectSetting25(9);
        if(resolutionModes25==null||!resolutionModes25.Contains(selectedResolution25))throw new System.InvalidOperationException("Settings resolution current");
        for(int i=0;i<3;i++){ChangeCategory25(i);categoryFade25=1;Shot19(System.IO.Path.Combine(dest,"settings-"+i+".png"));}
        ChangeCategory25(prior);categoryFade25=1;
        menuHoverId25=-1;
        if(!MenuHoverChanged25(100)||MenuHoverChanged25(100)||MenuHoverChanged25(-1)||!MenuHoverChanged25(100)||!MenuHoverChanged25(101))throw new System.InvalidOperationException("Menu hover edge detection");
        menuHoverId25=-1;
        float oldKey=keyLevel,oldEffects=effects;keyLevel=effects=.5f;
        MenuKey27(false);if(!menuHover27.clip||!menuHover27.clip.name.StartsWith("Hover"))throw new System.InvalidOperationException("Menu hover clip");
        MenuKey27(true);if(!menuConfirm27.clip||!menuConfirm27.clip.name.StartsWith("Taste"))throw new System.InvalidOperationException("Menu click clip");
        sliderNotch25=.5f;sliderTickTime25=1f;
        if(SliderNotch25(.51f,1.2f)||SliderNotch25(.6f,1.05f)||!SliderNotch25(.6f,1.2f)||SliderNotch25(.6f,1.4f)||!SliderNotch25(.5f,1.4f))throw new System.InvalidOperationException("Slider detent gating");
        SliderTick25();if(!menuHover27.clip||!menuHover27.clip.name.StartsWith("Schalter"))throw new System.InvalidOperationException("Slider bright mechanical switch clip");
        Debug.Log("FB73 slider bright mechanical switch click, movement in both directions, no idle or rapid repeat passed");
        menuHover27.Stop();menuConfirm27.Stop();keyLevel=oldKey;effects=oldEffects;
        Debug.Log("FB68 main title hover/click clips and single hover-entry transitions passed");
        Debug.Log("FB66 all three setting categories, reversible switches and current resolution passed");
    }
}
