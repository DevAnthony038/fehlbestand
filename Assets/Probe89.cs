using UnityEngine;
using V=UnityEngine.Vector3;
using P=UnityEngine.Vector2;
public partial class Survey {
    void CheckCover105(string name,Ziel105 goal){
        Expect61(ziel105==goal&&Loading105&&!applied105,"started "+name);
        int count=0;
        Vector4 before=default;
        for(int i=0;i<100&&Loading105;i++){
            Control(1/60f,P.one,P.one,true,true,true,true);
            var v=Shader.GetGlobalVector(load105);
            if(Loading105&&v.y>.96f){
                if(v.x<.999f||Save19())throw new System.InvalidOperationException("uncovered activation "+name);
                if(!applied105&&count==0){
                    before=v;count++;Capture61(name+"-laden");
                }else if(applied105&&count==1&&Vector4.Distance(v,before)>.48f){
                    count++;Capture61(name+"-wechsel");
                }
            }
            if(i==14&&goal!=Ziel105.Indoor)Capture61(name+"-aus");
            if(i==61&&goal!=Ziel105.Indoor)Capture61(name+"-ein");
        }
        Expect61(count==2&&applied105&&!Loading105&&Shader.GetGlobalVector(load105)==Vector4.zero,"covered, rotating and settled "+name);
    }
    bool ApproachTest89(float dt,bool precise){
        if(precise&&Loading105)CheckCover105("innen",Ziel105.Indoor);
        if(landed105){
            landed105=false;
            Expect61(Mathf.Abs(cam.nearClipPlane-.043f)<.0001f&&motor.enabled&&wake==0&&clock==0&&Eyelid()==1&&!yard79.gameObject.activeSelf&&!shot89.gameObject.activeSelf,"black transfer into original wake");
            return true;
        }
        if(!outside89)throw new System.InvalidOperationException("New game did not enter the yard");
        void Render(string id){if(precise||images19)Capture61(id);}
        if(age89==0){
            Expect61(page==""&&yard79.gameObject.activeSelf&&transform.position==start89&&cam.cullingMask==1<<outdoorLayer79,"actual exterior start");
            Render("hof");
            Expect61(!Save19()&&!motor.enabled,"no entry autosave or bunker collision");
            if(precise){
                var glance=new P(-64,17);
                Control(0,P.zero,glance,false,false);Render("baeckerei");
                Control(0,P.zero,-glance,false,false);
                Control(0,P.zero,P.zero,false,false,true);
                Expect61(page=="Pause","exterior pause");
                Control(0,P.zero,P.zero,false,false,true);
                Chart89();Render("marschskizze");
                Expect61(AtBench61&&!yard79.gameObject.activeSelf&&display61==chart85,"real field map");
                Control(0,P.zero,P.zero,false,false,true);
                Expect61(page==""&&outside89&&cam.cullingMask==1<<outdoorLayer79,"map returns to yard");
            }
            Control(dt,P.zero,P.zero,true,false);
            Expect61(!approach89&&transform.position==start89,"no trigger at a distance");
        }
        if(!approach89){
            float z=transform.position.z;
            var goal=z>31.04f?new V(12.2f,7.24f,31):z>20.04f?new V(1.2f,5.48f,20):z>14.04f?new V(1.2f,5.48f,14):mark89;
            var step=transform.InverseTransformDirection((goal-transform.position).normalized);
            bool use=z<.47f;
            float heading=180+45*(1-Ease24(z,31,34))*Ease24(z,19,22);
            var look=new P(Mathf.Clamp(Mathf.DeltaAngle(yaw,heading),-65*dt,65*dt),0);
            Control(dt,use?P.zero:new P(step.x,step.z),look,use,use);
            if(precise&&z>=40&&transform.position.z<40){
                var turn=new P(-yaw,pitch+12);
                Control(0,P.zero,turn,false,false);
                Render("wasserturm");
                Control(0,P.zero,-turn,false,false);
            }
            if(z>=36&&transform.position.z<36)Render("werkstrasse");
            if(z>=30&&transform.position.z<30)Render("kalkwerk");
            if(z>=25&&transform.position.z<25){
                Expect61(Mathf.Abs(transform.position.y-6.28f)<.03f&&Mathf.Abs(transform.position.x-6.2f)<.20f,"walking the quarry ramp");
                Render("steinbruch");
            }
            if(z>=17&&transform.position.z<17)Render("zugang");
            if(z>=6&&transform.position.z<6)Render("hof-weg");
            if(use)Expect61(approach89&&boots89>=65,"walk to hatch with footsteps");
            return false;
        }
        var before=scene89;
        Control(dt,P.zero,P.zero,false,false);
        if(Vector3.Dot(cam.transform.forward,(hatch89-eye).normalized)<.6f)
            throw new System.InvalidOperationException("Camera left hatch axis");
        if(precise&&film123)Still19(System.IO.Path.Combine(folder,"intro-"+(++frame123).ToString("0000")+".png"),480);
        void At(float at,string name){if(before<at&&scene89>=at)Render(name);}
        At(.66f,"luke");At(1.115f,"luke-ausholen");At(1.46f,"luke-greifen");
        if(precise&&before<1.78f&&scene89>=1.78f){
            Expect61(lid123.TransformPoint(bar123).y>5.75f&&!cloth111.gameObject.activeSelf,"lift before cloth");
            Expect61(V.Distance(lid123.TransformPoint(bar123),hands111[1].TransformPoint(palm123))<.001f,"palm against rising grip");
            for(int i=0;i<5;i++){
                var finger=hands111[1].GetChild(i);
                var local=lid123.worldToLocalMatrix*finger.localToWorldMatrix;
                float gap=1;
                foreach(var vertex in finger.GetComponent<MeshFilter>().sharedMesh.vertices){
                    var point=local.MultiplyPoint3x4(vertex)-bar123;
                    point.x-=Mathf.Clamp(point.x,-.067f,.067f);
                    gap=Mathf.Min(gap,point.magnitude-.013f);
                }
                Expect61(gap>=-.0001f&&gap<.002f,"finger "+i+" against grip, mm "+gap*1000);
            }
        }
        At(1.78f,"luke-heben");At(2.07f,"luke-fallen");
        At(lead123+1.06f,"tuch-ein");At(lead123+1.18f,"abwehr");At(lead123+1.35f,"tuch");
        At(lead123+1.56f,"loslassen");At(lead123+1.91f,"vorn");At(lead123+2.54f,"lider");
        At(lead123+3.36f,"blende");At(lead123+4.08f,"schwarz");
        return false;
    }
    void Limits89(){
        Start89();
        P Walk(V world){var v=transform.InverseTransformDirection(world);return new P(v.x,v.z);}
        void Hold(V d,int n){for(int i=0;i<n;i++)Control(.02f,Walk(d),P.zero,false,false);}
        Hold(V.forward,36);Hold(V.right,90);
        Expect61(transform.position.z<=46.5f&&transform.position.x<=14.26f,"street boundary");
        Hold(V.back,1380);
        Expect61(Mathf.Abs(transform.position.y-5.48f)<.002f,"back on yard pavement");
        Expect61(AtHatch89&&Mathf.Abs(transform.position.x)<.93f,"right side clear of masonry");
        Capture61("hof-seite");
        Control(.02f,P.zero,new P(170,0),true,true);
        Expect61(!approach89,"no trigger facing out");
        Control(.02f,P.zero,new P(-170,0),false,false);
        Hold(V.left,56);
        Expect61(transform.position.x>-.93f&&Facing89,"left side and automatic sight line");
        Capture61("hof-links");
        Control(.02f,P.zero,P.zero,true,true);
        Expect61(approach89,"side entry");
        for(int j=0;j<45;j++)Control(.02f,P.zero,new P(220,160),false,false);
        Expect61(Vector3.Dot(cam.transform.forward,(hatch89-eye).normalized)>.99f,"hatch stays in view during sequence");
        Control(0,P.zero,P.zero,false,false,true);
        float pauseTime=scene89;
        Control(.05f,P.zero,P.zero,false,false);
        Expect61(scene89==pauseTime&&page=="Pause","sequence paused");
        Open("Title");
        Expect61(!outside89&&motor.enabled&&cam.cullingMask!=1<<outdoorLayer79&&Shader.GetGlobalVector("_Eye89")==Vector4.zero,"title restores camera and clears fade");
    }
    // Evaluate only referenced vertices of the trimmed hand meshes. No per-frame mesh readback.
    void WakeClearance118(){
        float originalWake=wake;
        bool originalReduced=reduced19;
        var samples=new System.Collections.Generic.Dictionary<Mesh,V[]>();
        V[] Visible(Mesh mesh){
            if(!samples.TryGetValue(mesh,out var points)){
                var all=mesh.vertices;
                var indices=new System.Collections.Generic.HashSet<int>(mesh.triangles);
                var used=new System.Collections.Generic.List<V>(indices.Count);
                foreach(int i in indices)used.Add(all[i]);
                samples.Add(mesh,points=used.ToArray());
            }
            return points;
        }
        try{
            for(int mode=0;mode<2;mode++){
                reduced19=mode==1;
                float min=999,at=0,rest=0;
                string part="";
                var lows=new System.Collections.Generic.Dictionary<string,(float val,float time)>();

                void Scan(Transform tr,bool lamp=false){
                    if(!tr.gameObject.activeInHierarchy)return;
                    var m=tr.localToWorldMatrix;
                    float low=999;
                    foreach(var p in Visible(tr.GetComponent<MeshFilter>().sharedMesh))
                        low=Mathf.Min(low,m.m10*p.x+m.m11*p.y+m.m12*p.z+m.m13);
                    low-=transform.position.y+ground107;
                    if(lamp&&wake<2.88f)rest=Mathf.Max(rest,low);
                    string id=tr.parent.name+"/"+tr.name;
                    if(!lows.TryGetValue(id,out var old)||old.val>low)lows[id]=(low,wake);
                    if(low<min){min=low;at=wake;part=tr.name;}
                    foreach(Transform digit in tr)if(digit.TryGetComponent<MeshFilter>(out _))Scan(digit);
                }
                for(int sample=78;sample<299;sample++){
                    wake=sample/60f;
                    Wake(0);DrawHands19(0);
                    Scan(cuff25[0]);Scan(cuff25[1]);Scan(torchBody,true);
                    Scan(wakeFinger27);Scan(wakeGrip27);Scan(wakeLeft27);
                    if(sample==184&&mode==1)Capture61("griff-ruhig");
                }
                foreach(var k in lows)if(k.Value.val<.004f)Debug.Log($"FB118 low {k.Key} {k.Value.val*1000} at {k.Value.time}");
                Debug.Log($"FB118 reduced={reduced19} min={min*1000} mm {part} at {at}, lamp gap={rest*1000}");
                Expect61(min>=-.0001f&&rest<.0015f,"both hands, sleeves and lamp clear ground during wake "+mode);
            }
        }finally{
            reduced19=originalReduced;wake=originalWake;Wake(0);DrawHands19(0);
        }
    }
    bool film123;
    int frame123;
    void VerifyEntry89(){
        film123=System.Array.IndexOf(System.Environment.GetCommandLineArgs(),"-film123")>=0&&SilentDiagnostics49;
        bool done=false;
        for(int i=0;i<2050&&!done;i++)done=ApproachTest89(1/60f,true);
        Expect61(done,"outside time bounded");
        Expect61(lid123.localPosition==shut123&&lid123.localRotation==flat123,"hatch seated after transfer");
        WakeClearance118();
        for(int i=0;i<510&&wake<5;i++){
            var prior=wake;
            Control(1/60f,P.zero,P.zero,false,false);
            if(wake>=1.7f&&wake<4.41f)CheckFabric107();
            if(prior<2.34f&&wake>=2.34f)Capture61("hand-setzen");
            if(prior<2.73f&&wake>=2.73f)Capture61("greifen");
            if(prior<3.01f&&wake>=3.01f)Capture61("hand-haken");
            if(prior<3.09f&&wake>=3.09f)Capture61("hand-griff");
            if(prior<3.22f&&wake>=3.22f){Capture61("hand-last");FloorTest107(false);}
            if(prior<3.72f&&wake>=3.72f){Capture61("hand-druck");FloorTest107(true);}
            if(prior<4.15f&&wake>=4.15f)Capture61("hand-loesen");
            if(prior<3.44f&&wake>=3.44f)Capture61("aufstehen");
        }
        Debug.Log($"FB107 min sleeve {minimum107*1000} mm at {at107}");
        Expect61(minimum107>=0,"sleeve above floor");
        Expect61(wake==5&&torch&&drawn19==1&&wakeScrapes27==2&&clock>6.4f&&clock<8.5f,"unmodified underground wake and flashlight");
        Expect61(caption=="Wo bin ich?"&&pending.Count>0,"wake dialogue");
        Capture61("wach");
    }
}