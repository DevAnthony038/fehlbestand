using UnityEngine;
using V=UnityEngine.Vector3;

public partial class Survey {
    public Transform[] taps26,streams26,knives26,meters26,flags26;
    public Transform washMark26;
    sealed partial class Stand19 { public bool rinsed; public int switchCount; }

    static readonly int[] circuits26={0,2,1,3};
    static readonly string[] loads26={"Licht","Lüftung","Pumpen","Aufzug"};
    static readonly int[] dialStops26={-14,18,33,-29,52,29,-45,49};
    readonly float[] knifePose26=new float[4];
    int runningTap26=-1,gridStep26,trip26=-1;
    float washTime26,tripHold26,gridTime26;
    bool washed26;
    bool ServiceBusy26=>runningTap26>=0||gridTime26>0;
    bool Energised26(int i){
        for(int j=0;j<gridStep26;j++)if(circuits26[j]==i)return true;
        return false;
    }
    void ResetService26(){
        washed26=false;gridStep26=0;trip26=runningTap26=-1;
        gridTime26=tripHold26=washTime26=0;
        PoseService26(1);
    }
    void StoreService26(Stand19 s,bool restore){
        if(!restore){s.rinsed=washed26;s.switchCount=gridStep26;return;}
        washed26=s.rinsed||!laundryCloth37&&s.mangle;
        gridStep26=s.phase>=6?4:Mathf.Clamp(s.switchCount,0,4);
        PoseService26(1);
    }
    void PoseService26(float dt){
        if(!washMark26)return;
        washMark26.gameObject.SetActive(washed26&&!laundryCloth37);
        for(int i=0;i<3;i++){
            float u=runningTap26==i?Ease24(washTime26,0,.24f)*(1-Ease24(washTime26,.72f,1.016f)):0;
            taps26[i].localRotation=Quaternion.Euler(0,83*u,0);
            float stream=runningTap26==i?Ease24(washTime26,.14f,.34f)*(1-Ease24(washTime26,.836f,1.035f)):0;
            streams26[i].gameObject.SetActive(stream>.015f);
            if(stream>0){
                float flow=.907f+.067f*Mathf.Sin(48*washTime26);
                streams26[i].localScale=new V(flow*stream,Mathf.Min(1,stream*1.1f),flow*stream);
            }
        }
        for(int i=0;i<4;i++){
            bool on=Energised26(i);
            float next=on?1:trip26==i?.79f:0;
            float f=knifePose26[i]=Mathf.MoveTowards(knifePose26[i],next,dt*(on?2.54f:3.26f));
            var u=Ease24(f,0,1);
            knives26[i].localRotation=Quaternion.Euler(-100*u,0,0);
            flags26[i].gameObject.SetActive(on&&f>.832f);
            for(int j=2*i;j<2*i+2;j++){
                float needle=Ease24(f,.39f,.985f);
                meters26[j].localRotation=Quaternion.Euler(0,0,Mathf.Lerp(-59,dialStops26[j],needle));
            }
        }
    }
    void MoveService26(float dt){
        if(!ServiceBusy26)return;
        if(runningTap26>=0){
            washTime26+=dt;
            if(!laundryCloth37&&washTime26>=.62f&&washTime26-dt<.62f){
                if(runningTap26==1){
                    washed26=true;
                    QueueWords19("Bett 7. Zwei Striche im blauen Saum. Zurück zur Mangel.",4);
                }else QueueWords19("Nur klares Wasser. Welches Bett hatte den blauen Saum?",3);
            }
            if(washTime26>=1.05f){runningTap26=-1;RequestStand();}
        }
        if(gridTime26>0){
            gridTime26=Mathf.Max(0,gridTime26-dt);
            if(trip26>=0&&(tripHold26-=dt)<=0){
                Foley26("Last",knives26[trip26].position,.58f);
                trip26=-1;gridStep26=0;
            }
            if(gridTime26==0){
                if(gridStep26==4){
                    Sound(12,catchBar.position);
                    QueueWords19("Vier Zeigerpaare. Der Riegel an der Rückleitung hat angezogen.",4);
                }
                RequestStand();
            }
        }
        PoseService26(dt);
    }
    string ServicePrompt26(){
        if(!washMark26||target.Length!=5&&target.Length!=6)return "";
        if(target.StartsWith("Hahn")&&target.Length==5){
            int i=target[4]-48;
            return runningTap26<0?"Hahn aufdrehen   /   Bett "+(i*2+5):"";
        }
        if(target.StartsWith("Kreis")&&target.Length==6){
            int i=target[5]-48;
            return gridTime26>0||i<0||i>=4||gridStep26>=4?"":loads26[i]+(Energised26(i)?"   /   eingeschaltet":" zuschalten");
        }
        return "";
    }
    bool UseService26(){
        if(ServicePrompt26()=="")return false;
        if(target.StartsWith("Hahn")){
            runningTap26=target[4]-48;washTime26=0;
            Foley26("Hahn",taps26[runningTap26].position,.72f);
            return true;
        }
        int i=target[5]-48;
        if(Energised26(i)){QueueWords19("Der Schalter hält.",1.4f);return true;}
        Foley26("Last",knives26[i].position,.63f);
        if(circuits26[gridStep26]==i){
            gridStep26++;gridTime26=.45f;
        }else{
            trip26=i;tripHold26=.27f;gridTime26=.666f;
            QueueWords19("Die Sicherung fällt. Auf der Prüfkarte gegenüber steht, was zuerst Strom braucht.",3.5f);
        }
        if(running)Debug.Log("FB26 "+loads26[i]+" step="+gridStep26+" trip="+(trip26>=0));
        return true;
    }
}
