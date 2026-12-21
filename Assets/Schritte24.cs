using UnityEngine;
using V=UnityEngine.Vector3;

public partial class Survey {
    public Transform jacket24;
    public Transform[] thighs24=new Transform[2],shins24=new Transform[2],boots24=new Transform[2];
    public Transform[] sleeve25=new Transform[2],cuff25=new Transform[2],rest25=new Transform[2];
    bool sprintKey26;
    float dash26;
    float StepLength26=>Mathf.Lerp(.754f,.435f,duck19)+.182f*dash26;
    float StepSpeed26=>Mathf.Lerp(2.06f,1.19f,duck19)+1.582f*dash26;
    void Sleeve25(int i,bool show){
        if(!sleeve25[i])return;
        sleeve25[i].gameObject.SetActive(show);cuff25[i].gameObject.SetActive(show);rest25[i].gameObject.SetActive(show);
    }
    void RestingArm25(int i,float low,float gait){
        if(!sleeve25[i])return;
        bool show=i==0?!reach26||!reach26.gameObject.activeSelf:!glove.gameObject.activeSelf;
        Sleeve25(i,show);
        if(!show)return;
        float side=i==0?-1:1;
        V shoulder=jacket24.localPosition+jacket24.localRotation*new V(side*.196f,.419f*jacket24.localScale.y,.043f);
        float shift=reduced19?0:-Mathf.Lerp(.228f+.245f*dash26,.098f,low)*gait*stride24.z;
        V wrist=new V(side*Mathf.Lerp(.261f,.296f,low),Mathf.Lerp(.856f,.399f,low)+.114f*dash26+.055f*Mathf.Abs(shift),
            Mathf.Lerp(-.049f,.084f,low)+.199f*dash26+shift);
        // Hinge behind the arm. Keep the elbow outboard as the knees come up.
        var axis=wrist-shoulder;
        const float upper=.282f,forearm=.25f;
        float span=Mathf.Clamp(axis.magnitude,.112f,upper+forearm-.003f);
        axis.Normalize();
        var pole=V.ProjectOnPlane(new V(side*(.31f+low*.37f),-.45f,-1),axis).normalized;
        float u=(upper*upper-forearm*forearm+span*span)/(2*span);
        V elbow=shoulder+axis*u+pole*Mathf.Sqrt(Mathf.Max(.000001f,upper*upper-u*u));
        wrist=shoulder+axis*span;
        sleeve25[i].localScale=new V(1,upper/.317f,1);
        cuff25[i].localScale=new V(1,forearm/.281f,1);
        sleeve25[i].localPosition=shoulder;sleeve25[i].localRotation=Quaternion.FromToRotation(V.down,elbow-shoulder);
        cuff25[i].localPosition=elbow;cuff25[i].localRotation=Quaternion.FromToRotation(V.down,wrist-elbow);
        rest25[i].localPosition=wrist;
        rest25[i].localRotation=Quaternion.Euler(-15-51*low-52*shift-46*dash26,-side*(14+low*5),side*(2+low*19));
    }
    void WakeSleeve27(int i,V center,V wrist){
        Sleeve25(i,true);rest25[i].gameObject.SetActive(false);
        float side=i==0?-1:1;
        V shoulder=center+V.right*(side*.19f),delta=wrist-shoulder;
        float d=delta.magnitude;
        V axis=delta/Mathf.Max(.001f,d);
        float upper=Mathf.Max(.282f,(d+.014f)*.529f),forearm=Mathf.Max(.25f,(d+.014f)*.471f);
        V pole=V.ProjectOnPlane(new V(side*.84f,-.36f,-.26f),axis).normalized;
        float u=(upper*upper-forearm*forearm+d*d)/(2*Mathf.Max(.001f,d));
        V elbow=shoulder+axis*u+pole*Mathf.Sqrt(Mathf.Max(.000001f,upper*upper-u*u));
        sleeve25[i].localPosition=shoulder;sleeve25[i].localRotation=Quaternion.FromToRotation(V.down,elbow-shoulder);
        cuff25[i].localPosition=elbow;cuff25[i].localRotation=Quaternion.FromToRotation(V.down,wrist-elbow);
        sleeve25[i].localScale=new V(1,(elbow-shoulder).magnitude/.317f,1);
        cuff25[i].localScale=new V(1,(wrist-elbow).magnitude/(i==0?.24f:.281f),1);
    }
    V stride24;
    int foot24;
    void ResetFeet24(){
        foot24=0;stride24=V.zero;Sleeve25(0,false);Sleeve25(1,false);
        if(!jacket24)return;
        jacket24.gameObject.SetActive(false);
        foreach(var t in thighs24)t.gameObject.SetActive(false);
        foreach(var t in shins24)t.gameObject.SetActive(false);
        foreach(var t in boots24)t.gameObject.SetActive(false);
    }
    void Step24(float dt,V delta){
        delta.y=0;
        var local=transform.InverseTransformDirection(delta);
        var length=StepLength26;
        var speed=StepSpeed26;
        stride24=V.MoveTowards(stride24,V.ClampMagnitude(local/Mathf.Max(.001f,speed*dt),1),dt*8.15f);
        travel+=delta.magnitude;
        if(travel>=length&&motor.isGrounded){
            travel%=length;foot24=1-foot24;
            Sound(1,transform.position+transform.right*(foot24==0?-.104f:.104f));
        }
    }
    void Sway26(){
        if(wake<5||page!=""||search19||ride>0&&ride<1||ascending)return;
        float low=Mathf.SmoothStep(0,1,duck19);
        var at=V.up*Mathf.Lerp(1.59f,.73f,low);
        if(!reduced19){
            float g=stride24.magnitude;
            float a=(foot24+travel/StepLength26)*Mathf.PI;
            at.x+=Mathf.Sin(a)*g*Mathf.Lerp(.0065f+.009f*dash26,.011f,low);
            at.y-=Mathf.Cos(2*a)*g*Mathf.Lerp(.008f+.01f*dash26,.0036f,low);
        }
        cam.transform.localPosition=at;
    }
    void Feet24(){
        if(!jacket24)return;
        bool show=page==""&&wake>=4.96f&&!search19&&blackout<=0&&cam.transform.forward.y<-.305f&&(eye-transform.position).sqrMagnitude<3.41f;
        if(show!=jacket24.gameObject.activeSelf){
            jacket24.gameObject.SetActive(show);
            foreach(var t in thighs24)t.gameObject.SetActive(show);
            foreach(var t in shins24)t.gameObject.SetActive(show);
            foreach(var t in boots24)t.gameObject.SetActive(show);
        }
        if(!show){Sleeve25(0,false);Sleeve25(1,false);return;}
        float low=Mathf.SmoothStep(0,1,duck19),length=StepLength26;
        float phase=Mathf.Clamp01(travel/length),weight=stride24.magnitude;
        float h=Mathf.Lerp(.842f,.404f,low)-weight*(1-low)*.064f*Mathf.Abs(2*phase-1);
        float load=reduced19?0:low*weight;
        float sway=load*.025f*Mathf.Sin(Mathf.PI*(foot24+phase));
        var seat=new V(sway,h+load*.012f*Mathf.Cos(2*Mathf.PI*phase),Mathf.Lerp(-.204f,-.352f,low));
        // Shift the shoulders behind the eye line as the player looks down.
        jacket24.localRotation=Quaternion.Euler(Mathf.Lerp(-17f,-7f,low),0,-sway*76);
        jacket24.localPosition=seat;
        jacket24.localScale=new V(1,Mathf.Lerp(1,.647f,low),1);
        for(int i=0;i<2;i++){
            int side=2*i-1;
            var hip=seat+V.right*(side*.103f);
            float gait=i==foot24?.5f-phase:Mathf.SmoothStep(-.5f,.5f,phase);
            RestingArm25(i,low,gait);
            float lift=i==foot24?0:Mathf.Sin(Mathf.PI*phase)*weight;
            var ankle=new V(side*Mathf.Lerp(.12f,.163f,low),.106f,Mathf.Lerp(-.088f,-.116f,low)+side*.023f)+stride24*(length*.788f)*gait;
            ankle.x=Mathf.Clamp(ankle.x*side,.087f,.224f)*side;
            var above=transform.TransformPoint(new V(ankle.x,.292f,ankle.z));
            if(Physics.Raycast(above,V.down,out var ground,.546f,~0,QueryTriggerInteraction.Ignore)&&ground.normal.y>.65f&&ground.collider!=motor){
                var floor=ground.point.y-transform.position.y;
                if(Mathf.Abs(floor)<.204f)ankle.y+=floor;
            }
            ankle.y+=lift*Mathf.Lerp(.087f+dash26*.041f,.042f,low);
            V axis=ankle-hip;
            // Keep both boot soles on the tread even when the planted foot is below the other one.
            float d=Mathf.Clamp(axis.magnitude,.088f,.7685f);
            axis.Normalize();
            var outwards=V.ProjectOnPlane(new V(side*(.117f+.348f*low),0,1),axis).normalized;
            float u=(.408f*.408f-.361f*.361f+d*d)/(2*d);
            V knee=hip+axis*u+outwards*Mathf.Sqrt(Mathf.Max(.000001f,.408f*.408f-u*u));
            var a=thighs24[i];var b=shins24[i];var c=boots24[i];
            a.localPosition=hip;a.localRotation=Quaternion.FromToRotation(V.down,knee-hip);
            b.localPosition=knee;b.localRotation=Quaternion.FromToRotation(V.down,ankle-knee);
            b.localScale=new V(1,Mathf.Max(1,(ankle-knee).magnitude/.361f),1);
            c.localPosition=ankle;c.localRotation=Quaternion.Euler((9+dash26*9-6*low)*lift,side*(7+9*low),side*lift*low*4);
        }
    }
}
