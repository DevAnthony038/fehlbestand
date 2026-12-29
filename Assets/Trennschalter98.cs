using UnityEngine;
using V=UnityEngine.Vector3;
using Q=UnityEngine.Quaternion;

static partial class Werk61 {
    public static Transform Service98(int i,V p,Q q,out Transform grip,out Transform flag){
        var root=Part(null,"Trennschalter "+i,p,q);
        Plate(root,"Gusskasten",V.zero,new V(.395f,.521f,.134f),Green,.029f);
        Plate(root,"Deckel",V.back*.068f,new V(.374f,.498f,.024f),Enamel,.019f);
        Plate(root,"Emailschild",new V(0,.183f,-.084f),new V(.33f,.081f,.008f),Ink,.004f);
        foreach(int side in new[]{-1,1}){
            Screw(root,.167f*side,.218f,-.082f,.009f);Screw(root,.167f*side,-.218f,-.082f,.009f);
            Plate(root,"Lager",new V(.063f*side,-.041f,-.116f),new V(.025f,.122f,.086f),Brass,.006f);
        }
        Plate(root,"Sichtfenster",new V(0,.101f,-.083f),new V(.156f,.052f,.01f),Black,.003f);
        flag=Part(root,"Anzeige",new V(0,.101f,-.091f));
        Plate(flag,"Kontakt",V.zero,new V(.139f,.042f,.006f),Ink,.002f);
        grip=Part(root,"Handschalter",new V(0,-.041f,-.132f));
        Rod(grip,"Lagerachse",V.left*.085f,V.right*.085f,.026f,Steel);
        Rod(grip,"Schaft",V.zero,V.back*.154f,.018f,Brass);
        Rod(grip,"Griff",new V(-.086f,0,-.15f),new V(.086f,0,-.15f),.027f,Black);
        Pick(root,"Lift"+i,V.back*.154f,new V(.398f,.53f,.267f));
        return root;
    }
}

public partial class Survey {
    readonly Transform[] stations98=new Transform[3],indicators98=new Transform[3];
    static readonly string[] service98={"Fernsprecher","Verladung","Luftwache"};
    readonly float[] lever98=new float[3];
    int lines98;
    float cut98;
    V savedEye98;
    Q savedRot98;
    float savedFov98;
    bool shown98;
    sealed partial class Stand19 { public int supply98; }
    bool Live98(int i)=>(lines98&(1<<i))!=0;
    void Install98(){
        // Keep the existing elevator, screen, guides and three boilers in their own hierarchy.
        var rack=GameObject.Find("R17 assembly").transform;
        foreach(Transform t in rack){
            if(t.name is "Supply" or "Spare" or "Blind" or "KUPPLUNG" or "MOTOR" or "BREMSE" or "RESERVE" or "ZULUFT" or "Lift0" or "Lift1" or "Lift2"||int.TryParse(t.name,out _))
                t.gameObject.SetActive(false);
        }
        V[] sites={new V(21.835f,-1.46f,15.59f),new V(21.816f,-1.432f,7.32f),new V(17.168f,-1.497f,25.123f)};
        for(int i=0;i<3;i++){
            var t=stations98[i]=Werk61.Service98(i,sites[i],Q.Euler(0,i<2?90:-90,0),out contactHandles[i],out indicators98[i]);
            Stamp78(t,"Bühne  ·  "+new[]{"Ruf","Last","Antrieb"}[i],new V(0,.183f,-.089f),.00309f,new Color(.126f,.086f,.04f));
            Stamp78(indicators98[i],"EIN",V.back*.004f,.00274f,new Color(.073f,.126f,.068f));
        }
    }
    void Restore98(int mask,int count){
        cut98=0;shown98=false;
        // Pre-Strom saves only recorded the number of engaged contacts.
        int bits=(mask&1)+((mask>>1)&1)+((mask>>2)&1);
        lines98=mask>=0&&mask<8&&bits==count?mask:(1<<count)-1;
        contacts=0;
        for(int i=0;i<3;i++){lever98[i]=Live98(i)?1:0;if(Live98(i))contacts++;}
        reveal=contacts==3?1:0;
        ContactPoses();
    }
    void ContactPoses(){
        for(int i=0;i<3;i++){
            if(!indicators98[i])continue;
            contactHandles[i].localRotation=Q.Euler(Mathf.Lerp(-53,53,Ease24(lever98[i],0,1)),0,0);
            indicators98[i].gameObject.SetActive(lever98[i]>.88f);
        }
    }
    string Missing98(){
        var list="";
        for(int i=0;i<3;i++)if(!Live98(i))list+=(list==""?"":" · ")+service98[i];
        return list;
    }
    void LiftContact(int n){
        if(Live98(n)||cut98>0)return;
        lines98|=1<<n;contacts++;hintLevel=0;
        Foley26("Schalter",stations98[n].position,.71f);
        if(contacts<3){
            Say("Noch ohne Strom. "+Missing98()+".",2.64f);RequestStand();return;
        }
        reveal=1;cut98=.001f;
        savedEye98=cam.transform.localPosition;savedRot98=cam.transform.localRotation;
        savedFov98=cam.fieldOfView;
    }
    void Power98(float dt){
        for(int i=0;i<3;i++)lever98[i]=Mathf.MoveTowards(lever98[i],Live98(i)?1:0,dt*3.56f);
        ContactPoses();
    }
    void Cut98(float dt){
        Power98(dt);cut98+=dt;
        float t=cut98;
        float fade=Ease24(t,.32f,.65f)*(1-Ease24(t,.71f,1.02f))+Ease24(t,3.21f,3.55f)*(1-Ease24(t,3.61f,3.96f));
        Shader.SetGlobalFloat("_Black86",fade);
        if(t>=.68f&&t<3.58f){
            var view=new V(20.18f,-1.42f,23.43f);
            cam.transform.SetPositionAndRotation(view,Q.LookRotation(new V(20.85f,-1.638f,26.18f)-view));
            cam.fieldOfView=57;
            if(t>=1.04f){
                if(opening==0)Sound(3,liftScreen.position);
                opening=Mathf.Min(1,opening+dt*.53f);
                liftScreen.position=screenHome+V.left*1.74f*Mathf.SmoothStep(0,1,opening);
                if(running&&!shown98&&opening>=.94f){shown98=true;Capture61("buehne-frei");}
            }
        }else if(t>=3.58f){
            cam.transform.SetLocalPositionAndRotation(savedEye98,savedRot98);cam.fieldOfView=savedFov98;
            if(t>=3.96f){
                cut98=0;Shader.SetGlobalFloat("_Black86",0);RequestStand();
                if(running)Expect61(opening==1&&cam.transform.localPosition==savedEye98&&Q.Angle(cam.transform.localRotation,savedRot98)<.08f,"power cut returns to player");
            }
        }
    }
}
