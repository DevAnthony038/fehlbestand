using UnityEngine;
using P=UnityEngine.Vector2;
using V=UnityEngine.Vector3;
public partial class Survey {
    bool Stroke94(float metres){
        if(V.Distance(retainer94.position,catchAt94)>.0005f)return false;
        for(int i=0;i<4;i++){
            var want=rest94[i]+V.right*(i%2==0?metres:-metres);
            if(V.Distance(bolts94[i].localPosition,want)>.0001f)return false;
        }
        return true;
    }
    void ScreenProof122(string id){
        if(!SilentDiagnostics49||string.IsNullOrEmpty(folder))return;
        bool old=proof24;
        try{
            proof24=true;
            BeginStill24(System.IO.Path.Combine(folder,id+".png"));
        }finally{
            proof24=old;
            if(still24)FreeStill24();
        }
    }
    void BranchTest86(){
        void OpenDoor(){
            Face85(panel86.position);Capture61("hof-nah");Select61("Schaltwerk121");
            Expect61(AtBench61&&view61==View61.Release&&!armed86&&!cover86,"panel and predecision save");
            Expect61(!seal85.gameObject.activeSelf&&!pin83.gameObject.activeSelf,"both choices remain packed");
            foreach(var t in new[]{lock86,seal86,flap86,exitHandle24}){
                var p=Project61(t.position);
                Expect61(p.x>162&&p.x<1111&&p.y>135&&p.y<589,"visible "+t.name+" at "+p);
            }
            Expect61(Read19() is {upperRecords:7,serviceOpen:false},"valid checkpoint before choice");
        }
        void Arm(){
            Bag92(View61.Seal,Project61(lock86.position));
            Pause61(.33f);
            Expect61(V.Dot(-seal85.up,panel86.forward)>.999f&&V.Distance(seal85.position,panel86.TransformPoint(keyAt86))<.001f,"service key aligned and seated");
            var tip=seal85.TransformPoint(V.down*.047f);
            Expect61(panel86.InverseTransformPoint(tip).z>lock86.localPosition.z-.034f,"teeth behind the lock face");
            Capture61("hof-bart");
            Expect61(key86&&!armed86,"key seated is reversible");
            Ring61(lock86,46,Grab61.Authorize,82);
            Expect61(armed86&&!sealed86,"warning before separate gesture");
        }
        OpenDoor();Capture61("hof-regler");
        V box=panel86.position;
        Expect61(!panel86.IsChildOf(exit22)&&box.x<20.5f&&Mathf.Abs(box.z+.14f-40.41f)<.002f,"control box on fixed reveal");
        if(System.Array.IndexOf(bag61,View61.Dietz,0,Slots61())>=0){
            Bag92(View61.Dietz,Project61(lock86.position));
            Expect61(!key86&&!armed86&&OwnKey101(0),"desk key cannot authorize closure");
        }
        Bag92(View61.Peg,Project61(lock86.position));
        Expect61(!pin86&&!key86&&!armed86&&parts61.peg,"incorrect pin returned from key slot");
        Ring61(exitHandle24,72,Grab61.Unbolt,96);Expect61(!stair22,"wheel interlock");
        PointerInput61(Project61(lock86.position),false,false,false,false,7,0);
        Arm();Capture61("hof-warnung");ScreenProof122("warnung");
        Drag61(Project61(seal86.position),P.down*174,Grab61.Seal);
        Expect61(!sealed86,"no closure during warning");
        Pause61(1.2f);Drag61(Project61(seal86.position),P.down*46,Grab61.Seal);
        Expect61(!sealed86,"short pull cancels");
        Click61(Project61(lock86.position),Grab61.Withdraw);
        Expect61(!armed86&&!key86,"key withdrawal");
        PointerInput61(Project61(lock86.position),false,false,false,false,-6.75f,0);
        Arm();Exit61();Load19();Expect61(!armed86&&!sealed86&&!stair22&&parts61.peg,"leave armed and reload");
        OpenDoor();Arm();Pause61(1.3f);
        Drag61(Project61(seal86.position),P.down*163,Grab61.Seal);
        Expect61(page=="Verloren"&&sealed86&&!stair22,"closure committed by hand");
        Expect61(horn99&&horn99.clip==alarm99&&alarm99.samples==154350&&AudioListener.volume==0,"alarm source triggered on commitment only");
        for(int j=0;j<Mathf.CeilToInt((retryAt86+.68f)*60);j++){
            Control(1/60f,P.zero,P.zero,false,false,false,j==82);
            if(j==4){
                Expect61(Stroke94(.106f),"bolts poised at warning");
                Expect61(seal85.gameObject.activeInHierarchy&&seal85.parent==panel86&&V.Distance(seal85.localPosition,keyAt86)<.002f,"key retained after closure");
            }
            if(j==29){
                Expect61(!Stroke94(0)&&!Stroke94(.106f),"bolts moving under load");
                Capture61("hof-zu");
            }
            if(j==56){
                Expect61(Stroke94(0)&&Shader.GetGlobalFloat("_Red99")>.65f,"all four seated during red alarm");
                Capture61("hof-rot");
            }
            if(j==207)Expect61(Shader.GetGlobalFloat("_Red99")<.001f,"alarm fades before years");
            if(j==344){
                Expect61(!aged79.gameObject.activeSelf&&Shader.GetGlobalFloat("_Black86")>.99f,"blackout before time jump");
                ScreenProof122("verloren");
            }
            if(j==604){
                var hit=panel86.GetComponent<BoxCollider>().bounds;
                hit.Expand(.02f);
                foreach(var name in new[]{"Nachhall66-Gebeine","Nachhall66-Feldanzug"}){
                    var piece=aged79.Find(name);
                    foreach(var vertex in piece.GetComponent<MeshFilter>().sharedMesh.vertices){
                        var point=piece.TransformPoint(vertex);
                        if(hit.Contains(point)||point.z>40.41f||point.x<19.409f)
                            throw new System.InvalidOperationException("Epilogue intersects wall "+name+" "+point);
                    }
                }
                Expect61(aged79.gameObject.activeSelf,"epilogue clear of cabinet and wall");
            }
            if(j==370||j==550||j==604||j==739||j==850||j==1008||j==1105)Capture61("epilog-"+j);
        }
        ScreenProof122("folgen");
        Expect61(aged79.gameObject.activeSelf&&defeat26>retryAt86&&!Save19(),"aged scene and protected checkpoint");
        Control(1/60f,P.zero,P.zero,false,false,false,true);
        Expect61(!horn99&&Shader.GetGlobalFloat("_Red99")==0,"alarm cleared on checkpoint");
        Expect61(!aged79.gameObject.activeSelf&&page==""&&!stair22&&Evidence85&&parts61.peg,"retry restores present with evidence");
        OpenDoor();
        void Cover(){Drag61(Local61(flap86,V.left*.075f),P.right*143,Grab61.Flap);}
        Cover();Expect61(cover86&&!key86&&!pin83.gameObject.activeSelf,"cover reveals only socket");
        ResetPuzzle61();Expect61(!cover86&&!pin86,"maintenance reset");
        Cover();Capture61("hof-wartung");
        Bag92(View61.Peg,Local61(panel86,pinAt86));
        Pause61(.33f);
        Expect61(V.Dot(-pin83.up,panel86.forward)>.999f&&V.Distance(pin83.position,panel86.TransformPoint(pinAt86))<.001f,"maintenance peg aligned and seated");
        Expect61(pin86&&!stair22,"pin alone cannot open stair");Capture61("hof-stift");
        Ring61(exitHandle24,75,Grab61.Unbolt,46);
        Expect61(Stroke94(0)&&!stair22,"four bolts return");
        Ring61(exitHandle24,78,Grab61.Unbolt,98);
        Expect61(stair22&&!AtBench61&&Stroke94(.156f),"four bolts clear before swing");
        Expect61(V.Distance(box,panel86.position)<.001f,"cabinet stays on wall");
        Capture61("hof-riegel");
    }
}