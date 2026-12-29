using UnityEngine;

public partial class Survey {
    enum Ziel105 { None, NewGame, Resume, Indoor }
    Ziel105 ziel105;
    bool Loading105=>ziel105!=Ziel105.None;
    bool applied105,landed105;
    float since105,fade105;
    const float dark105=.46f,open105=dark105+.31f;
    static readonly int load105=Shader.PropertyToID("_Load105");

    void Begin105(Ziel105 next){
        if(Loading105)return;
        ziel105=next;landed105=applied105=false;
        // The approach has already closed the eyelids.
        since105=next==Ziel105.Indoor?dark105:0;
        DrawFade105();
    }
    void DrawFade105(){
        bool wakeCut=ziel105==Ziel105.Indoor;
        fade105=Ease24(since105,0,dark105)*(wakeCut?1:1-Ease24(since105,open105,open105+.54f));
        float ring=Ease24(since105,dark105,dark105+.07f)*(1-Ease24(since105,open105-.075f,open105));
        float angle=(since105-dark105)*(reduced19?3.3f:7.2f);
        Shader.SetGlobalVector(load105,new Vector4(fade105,ring,Mathf.Cos(angle),Mathf.Sin(angle)));
    }
    void Tick105(float dt){
        since105+=Mathf.Min(.05f,dt);
        DrawFade105();
        // Assets share a Unity scene. Present the covered frame before restoring its real state once.
        if(!applied105&&since105>=dark105+.115f){
            applied105=true;
            newConfirm19=false;
            switch(ziel105){
                case Ziel105.NewGame:Start89();break;
                case Ziel105.Resume:Load19();break;
                case Ziel105.Indoor:ResetGame();break;
            }
            Physics.SyncTransforms();
            if(running||artTest79||SilentDiagnostics49)Debug.Log($"FB105 loaded {ziel105} under cover, page={page} position={transform.position}");
        }
        if(since105<open105+(ziel105==Ziel105.Indoor?.045f:.54f))return;
        landed105=ziel105==Ziel105.Indoor;
        ziel105=Ziel105.None;fade105=0;
        Shader.SetGlobalVector(load105,Vector4.zero);
        ignoreClick19=Time.frameCount+1;
        if(!running&&!windowFocused35&&page==""){autoFocusPause35=true;Open("Pause");}
    }
    void Cover105(){
        if(Event.current.type!=EventType.Repaint||fade105>=.999f||!InTitle)return;
        ReadFrame19();
        Box(-3000,-3000,8000,8000,new Color(0,0,0,fade105));
    }
}