using UnityEngine;
using V=UnityEngine.Vector3;
using Q=UnityEngine.Quaternion;
public partial class Survey {
    public Mesh[] tuch91;
    public Material hof91;
    public Vector4[] pose91;
    Transform shot89,cloth111,brace111;
    readonly Transform[] arms111=new Transform[2],hands111=new Transform[2];
    float near91;
    void HideShot89(){
        if(!shot89||!shot89.gameObject.activeSelf)return;
        Lift123(0);shot89.gameObject.SetActive(false);cam.nearClipPlane=near91;
    }
    void Stage89(){
        shot89=Werk61.Part(cam.transform,"Blickfeld · 17");
        cloth111=Werk61.Part(shot89,"Leinen rechts");
        // Let the unsupported edge hang. Keep the stitched folds fixed at the right glove.
        var linen=Instantiate(tuch91[0]);
        var points=linen.vertices;
        for(int i=0;i<points.Length;i++){
            float loose=1-Ease24(points[i].x,-.13f,.106f);
            points[i]+=new V(.057f,-.089f,.036f)*loose;
        }
        linen.vertices=points;linen.RecalculateNormals();linen.RecalculateBounds();
        Werk61.Cast(cloth111,"Leinen",V.zero,linen,hof91);
        Werk61.Cast(cloth111,"Rechts",new V(.202f,-.041f,-.078f),tuch91[2],hof91);
        brace111=Werk61.Cast(shot89,"Links",V.zero,tuch91[1],hof91);
        for(int i=0;i<2;i++){
            arms111[i]=Werk61.Cast(shot89,"Manschette",V.zero,cuff25[i].GetComponent<MeshFilter>().sharedMesh,hof91);
            if(i==0)hands111[i]=Werk61.Cast(shot89,"Scout",V.zero,rest25[i].GetComponent<MeshFilter>().sharedMesh,hof91);
        }
        upper123=Werk61.Cast(shot89,"Oberarm",V.zero,sleeve25[1].GetComponent<MeshFilter>().sharedMesh,hof91);
        upper123.localScale=new V(1,.282f/.317f,1);
        var hand=WakePalm27(reach26,-.008f);
        hand.name="Scout rechts";
        hand.SetParent(shot89,false);
        hand.localScale=new V(-1,1,1);
        hand.gameObject.SetActive(true);
        foreach(var r in hand.GetComponentsInChildren<MeshRenderer>(true))r.sharedMaterial=hof91;
        hands111[1]=hand;
        for(int i=0;i<4;i++){
            // Keep the shared wake meshes pristine. Two bends wrap the pads under the bar.
            fingers123[i]=hand.GetChild(i).GetComponent<MeshFilter>().mesh;
            fingerRest123[i]=fingers123[i].vertices;
            bent123[i]=new V[fingerRest123[i].Length];
        }
        lid123=yard79.Find("Anlauf65-Deckel");
        shut123=lid123.localPosition;
        flat123=lid123.localRotation;
        foreach(var p in shot89.GetComponentsInChildren<Transform>(true))p.gameObject.layer=outdoorLayer79;
        shot89.gameObject.SetActive(false);
    }
    // Each pose is the rigid carrier's local XYZ and roll. Only the right grip travels with the cloth.
    static readonly float[] keys91={.78f,.944f,1.087f,1.353f,1.946f,2.785f,3.84f};
    // Monotone cubic between the captured poses. Stop a component at a change of direction.
    Vector4 Speed117(int i){
        if(i==0||i==6)return Vector4.zero;
        var before=(pose91[i]-pose91[i-1])/(keys91[i]-keys91[i-1]);
        var after=(pose91[i+1]-pose91[i])/(keys91[i+1]-keys91[i]);
        var v=Vector4.zero;
        for(int j=0;j<4;j++)if(before[j]*after[j]>0)v[j]=2*before[j]*after[j]/(before[j]+after[j]);
        return v;
    }
    Vector4 Linen117(float t){
        int i=1;
        while(i<6&&t>keys91[i])i++;
        float d=keys91[i]-keys91[i-1],s=Mathf.Clamp01((t-keys91[i-1])/d);
        return Vector4.Lerp(pose91[i-1],pose91[i],s*s*(3-2*s))+
            d*s*(1-s)*((1-s)*Speed117(i-1)-s*Speed117(i));
    }

    const float lead123=1.25f;
    Transform lid123,upper123;
    V shut123;
    Q flat123;
    readonly Mesh[] fingers123=new Mesh[4];
    readonly V[][] fingerRest123=new V[4][],bent123=new V[4][];
    static readonly V hinge123=new(0,.162f,-.792f),bar123=new(0,.244f,-.247f),palm123=new(0,-.029f,.077f);
    static readonly float[] root123={10,18,6,2};
    void Lift123(float amount){
        var rotation=Q.AngleAxis(-3.2f*amount,V.right);
        lid123.SetLocalPositionAndRotation(shut123+flat123*(hinge123-rotation*hinge123),flat123*rotation);
    }
    void Curl123(float time,float block){
        var hand=hands111[1];
        for(int i=0;i<4;i++){
            float hold=Ease24(time,1.20f+.026f*i,1.44f+.024f*i)*(1-Ease24(time,1.87f+.014f*i,2.067f+.014f*i));
            float bend=hold+.16f*block;
            var middle=Q.AngleAxis((i==3?41:57)*bend,V.right);
            var distal=Q.AngleAxis((i==3?16:25)*bend,V.right);
            V a=new(0,-.001f,.026f),b=new(0,-.003f,.049f);
            var original=fingerRest123[i];var target=bent123[i];
            for(int j=0;j<original.Length;j++){
                var p=original[j];
                if(p.z>b.z)p=b+distal*(p-b);
                if(p.z>a.z)p=a+middle*(p-a);
                target[j]=p;
            }
            fingers123[i].vertices=target;
            fingers123[i].RecalculateNormals();
            hand.GetChild(i).localRotation=Q.Euler(Mathf.Lerp(-8+block*(4+i*4),root123[i],hold),block*(1.5f-i)*4,0);
        }
        float thumb=Ease24(time,1.025f,1.24f)*(1-Ease24(time,2.045f,2.257f));
        hand.GetChild(4).localRotation=Q.Euler(-14+43*thumb,8-32*thumb,-26*thumb);
    }
    void Reach123(float time,V defense,Q open,float block){
        float reach=Ease24(time,.678f,1.28f);
        float free=Ease24(time,1.97f,2.394f);
        float strain=Ease24(time,1.526f,1.823f)*(1-Ease24(time,1.913f,2.043f));
        Lift123(strain);
        var hand=hands111[1];
        var grip=lid123.rotation*Q.Euler(24-5*strain,180,0);
        var contact=lid123.TransformPoint(bar123)-grip*palm123;
        var view=shot89;
        var wrist=V.Lerp(view.TransformPoint(.237f,-.44f,.24f),contact,reach);
        wrist+=new V(-.048f,.126f,-.048f)*Mathf.Sin(reach*Mathf.PI);
        wrist=V.Lerp(wrist,view.TransformPoint(defense),free)+new V(-.052f,.119f,.024f)*Mathf.Sin(free*Mathf.PI);
        var turn=Q.Slerp(Q.Euler(52,146,29),grip,reach);
        turn=Q.Slerp(turn,view.rotation*open,free);
        hand.SetPositionAndRotation(wrist,turn);
        Curl123(time,block);
        // Keep the elbow outboard while the shoulder rolls forward into the lift.
        var shoulder=view.position+new V(-.196f+.037f*reach,-.202f+.036f*strain,.04f-.081f*reach);
        var axis=(wrist-shoulder).normalized;
        var pole=V.ProjectOnPlane(new V(-1,-.28f,.42f),axis).normalized;
        float d=Mathf.Clamp(V.Distance(shoulder,wrist),.1f,.529f);
        float u=(.282f*.282f-.25f*.25f+d*d)/(2*d);
        var elbow=shoulder+axis*u+pole*Mathf.Sqrt(Mathf.Max(0,.282f*.282f-u*u));
        var back=V.Lerp((elbow-wrist).normalized,view.TransformDirection(.43f,-.87f,-.14f),free).normalized;
        elbow=wrist+back*.25f;
        var upper=V.Lerp(shoulder,view.TransformPoint(.237f,-.58f,-.02f),free);
        upper=elbow+(upper-elbow).normalized*.282f;
        upper123.SetPositionAndRotation(upper,Q.FromToRotation(V.down,elbow-upper));
        arms111[1].SetPositionAndRotation(elbow,Q.FromToRotation(V.down,-back));
        arms111[1].localScale=new V(1,.25f/.281f,1);
    }

    void ShotPose89(float t,float struggle){
        if(t+lead123<.62f||t>keys91[6]){HideShot89();return;}
        if(!shot89)Stage89();
        if(!shot89.gameObject.activeSelf){
            near91=cam.nearClipPlane;cam.nearClipPlane=.035f;shot89.gameObject.SetActive(true);
        }
        bool entering=t>=keys91[0];
        cloth111.gameObject.SetActive(entering);
        brace111.gameObject.SetActive(entering);
        arms111[0].gameObject.SetActive(entering);
        hands111[0].gameObject.SetActive(entering);
        float lift=Ease24(t,.78f,1.08f)*(1-Ease24(t,1.63f,2.38f));
        float pull=reduced19?0:struggle*(Ease24(t,.87f,1.08f)-1.52f*Ease24(t,1.08f,1.34f)
            +1.31f*Ease24(t,1.34f,1.65f)-1.04f*Ease24(t,1.65f,2.1f));
        float block=Ease24(t,.908f,1.165f)*(1-Ease24(t,1.514f,2.117f));
        float turn=Ease24(t,1.13f,1.56f)*(1-Ease24(t,1.87f,2.27f));
        var wrist=new V(-.131f+.012f*pull,-.395f+.232f*lift+.014f*pull,.331f-.016f*pull);
        brace111.SetLocalPositionAndRotation(wrist+new V(-.109f,-.002f,-.119f),Q.Euler(-6,18,-22+4*pull));
        var elbow=wrist+(new V(-.187f,-.477f,.252f)-wrist).normalized*.25f;
        arms111[0].SetLocalPositionAndRotation(elbow,Q.FromToRotation(V.down,wrist-elbow));
        arms111[0].localScale=new V(1,.25f/.267f,1);
        hands111[0].SetLocalPositionAndRotation(wrist,Q.Euler(-154+9*lift+7*pull,18+9*turn,-31+6*lift-8*turn));
        var defense=new V(.178f-.109f*block-.019f*pull,-.429f+.264f*block-.017f*pull,.412f-.052f*turn);
        Reach123(t+lead123,defense,Q.Euler(-36-24*block+9*pull,-14-21*block,11+25*block-13*turn),block);
        if(!entering)return;
        var pose=Linen117(t);
        pose.x+=.014f*pull;
        pose.w+=3.8f*pull;
        cloth111.SetLocalPositionAndRotation((V)pose+new V(.027f,.009f,0),Q.Euler(0,0,pose.w-9));
    }
}