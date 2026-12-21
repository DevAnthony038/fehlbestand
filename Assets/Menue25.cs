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
    static readonly int[] widths25={1920,2560,3840};
    static readonly string[] grains25={"Aus","Wenig","Normal","Stark"};
    void Sprung25(string next){
        if(next=="Title")titleFocusReady27=false;
        if(page==""&&next=="Pause"){
            pausedEye25=cam.transform.localPosition;pausedLook25=cam.transform.localRotation;
            pausedFov25=cam.fieldOfView;storedView25=true;pauseChoice25=0;
        }
        if(next=="Settings"){setting25=0;drag25=-1;System.Array.Clear(settingsGlow27,0,settingsGlow27.Length);settingsGlow27[0]=1;}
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
    void Pause19(){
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
            if(GUI.Button(r,"",GUIStyle.none)){ChoosePause25(i);return;}
        }
        if(saveError19!="")Text(saveError19,116,617,20,ivory,false,false,538);
        lastMouse=here;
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
    void MenuKeys25(bool enter){
        var delta=Input.GetKeyDown(KeyCode.UpArrow)?-1:Input.GetKeyDown(KeyCode.DownArrow)||Input.GetKeyDown(KeyCode.Tab)?1:0;
        if(page=="Pause"){
            pauseChoice25=(pauseChoice25+pauses25.Length+delta)%pauses25.Length;
            if(enter)ChoosePause25(pauseChoice25);
            return;
        }
        setting25=(setting25+14+delta)%14;
        int direction=Input.GetKeyDown(KeyCode.LeftArrow)?-1:Input.GetKeyDown(KeyCode.RightArrow)?1:0;
        if(direction!=0&&setting25<6){
            float d=direction*.02f;
            switch(setting25){
                case 0:sens=Mathf.Clamp(sens+direction*.1f,.45f,5);break;
                case 1:volume=Mathf.Clamp01(volume+d);break;
                case 2:music=Mathf.Clamp01(music+d);break;
                case 3:air=Mathf.Clamp01(air+d);break;
                case 4:effects=Mathf.Clamp01(effects+d);break;
                case 5:keyLevel=Mathf.Clamp01(keyLevel+d);break;
            }
        }else if(enter||direction!=0&&setting25>=6&&setting25<10)SelectSetting25(setting25);
    }
    void SelectSetting25(int i){
        switch(i){
            case 6:grain=(grain+1)%grains25.Length;break;
            case 7:typing=!typing;break;
            case 8:flicker=!flicker;break;
            case 9:reduced19=!reduced19;break;
            case 10:Open(back);break;
            case 11:case 12:case 13:
                int w=widths25[i-11];
                Screen.SetResolution(w,w*9/16,FullScreenMode.FullScreenWindow);break;
        }
    }
    bool OptionHot25(int i,Rect r){
        var mouse=Event.current.mousePosition;
        if(drag25<0&&!running&&(mouse-lastMouse).sqrMagnitude>.001f&&r.Contains(mouse))setting25=i;
        return setting25==i;
    }
    void Level25(int index,string label,ref float val,float min=0,float max=1){
        float y=index==0?178:240+(index-1)*38;
        const float left=394,width=372;
        var active=OptionHot25(index,new Rect(89,y-17,782,36));
        var track=new Rect(left-14,y-16,width+28,34);
        var ev=Event.current;
        if(ev.type==EventType.MouseDown&&ev.button==0&&track.Contains(ev.mousePosition)){
            drag25=index;setting25=index;
        }
        if(index==drag25&&(ev.type==EventType.MouseDown||ev.type==EventType.MouseDrag||ev.type==EventType.MouseUp)){
            val=Mathf.Lerp(min,max,Mathf.Clamp01((ev.mousePosition.x-left)/width));
            if(ev.type==EventType.MouseUp)drag25=-1;
            ev.Use();
        }
        float glow=SettingGlow27(index,active);
        if(glow>0)Brush25(45,y+3,333,.31f*glow);
        Text(label,96,y-11,25,active?paleGold25:ivory,false,false,290);
        float x=left+width*Mathf.InverseLerp(min,max,val);
        Box(left,y,width,1.3f,new Color(.796f,.65f,.405f,.45f));
        Box(left,y,x-left,1.6f,oldGold25);
        Box(x-2.5f,y-5.3f,5,12,active?paleGold25:oldGold25);
        Text(max==1?Mathf.RoundToInt(val*100)+"%":val.ToString("0.0",System.Globalization.CultureInfo.GetCultureInfo("de-DE")),833,y-13,24,ivory,false,true,96);
    }
    void Setting25(int i,string label,int x,int y,int width,string value=null,bool lit=false){
        var r=new Rect(x-12,y-8,width,48);
        bool hot=OptionHot25(i,r);
        float glow=Mathf.Max(lit?.24f:0,SettingGlow27(i,hot)*.41f);
        if(glow>0)Brush25(x-38,y+16,width+46,glow);
        var color=hot||lit?paleGold25:ivory;
        if(value!=null){
            Text(label,x,y,25,color,false,false,144);
            Text(value,x+(i==8?124:i==7?118:151),y,25,color,false,false,147);
        }else Text(label,x,y,i==10?29:25,color,false,false,width);
        if(GUI.Button(r,"",GUIStyle.none))SelectSetting25(i);
    }
    void Options(){
        ReadyInk19();
        Wash25(false,.75f);
        Box(-2000,-1200,5280,3120,new Color(.02f,.011f,.006f,.212f));
        Letterhead19("Einstellungen",89,64,55,478,ivory);
        Text("MAUS",96,132,15,oldGold25);
        Text("TON",96,199,15,oldGold25);
        Level25(0,"Mausempfindlichkeit",ref sens,.45f,5);
        Level25(1,"Gesamtlautstärke",ref volume);
        Level25(2,"Musik",ref music);
        Level25(3,"Lüftung",ref air);
        Level25(4,"Geräusche",ref effects);
        Level25(5,"Schreibmaschine",ref keyLevel);
        Text("ANZEIGE",96,429,15,oldGold25);
        Setting25(6,"Körnung",96,483,273,grains25[grain]);
        Setting25(7,"Schrift",438,483,224,typing?"Laufend":"Sofort");
        Setting25(8,"Flackern",770,483,195,flicker?"Ein":"Aus");
        Setting25(9,"Bewegung",96,532,296,reduced19?"reduziert":"normal");
        Text("Leertaste zeigt den ganzen Satz an.",582,545,18,ivory,false,false,494);
        Setting25(10,"Zurück",96,622,147);
        for(int i=0;i<3;i++){
            int w=widths25[i];Setting25(11+i,w+" × "+w*9/16,391+237*i,624,171,null,Screen.width==w&&Screen.height==w*9/16);
        }
        lastMouse=Event.current.mousePosition;
    }
}
