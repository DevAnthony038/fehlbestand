using UnityEngine;
using V=UnityEngine.Vector3;
using Q=UnityEngine.Quaternion;

public partial class Survey {
    public Transform ledger26,ledgerCover26,ledgerLeaf26;
    const float EndTurn26=2.49f;
    bool InBook26=>Cover26!=null;
    bool BookTurning24=>InBook26&&(book24<EndTurn26||withdraw26>0);
    Transform Cover26,Page26;
    Renderer[] ink26;
    MaterialPropertyBlock curl26;
    static readonly int turn26=Shader.PropertyToID("_Turning26");
    static readonly int from26=Shader.PropertyToID("_FromPage26");
    static readonly int to26=Shader.PropertyToID("_ToPage26");
    float withdraw26,readZoom26,readPan26;
    Transform carbonSlip26;
    bool TakingCarbon26=>takeBook26&&page=="Carbon";
    const float DeskCloseRelease26=1.60f,DeskCloseEnd26=1.96f;
    float BookExitEnd26=>takeBook26?1.67f:DeskCloseEnd26;
    float BookShut26=>TakingCarbon26?Ease24(withdraw26,1.08f,1.63f):
        Ease24(withdraw26,.16f,.86f);
    float DeskClosePose26(){
        // Close the loose leaf first, then reach across to the binding.
        float leaf=Mathf.Lerp(book24,Mathf.Min(book24,1.493f),Ease24(withdraw26,.22f,.83f));
        return Mathf.Lerp(leaf,Mathf.Min(leaf,.445f),Ease24(withdraw26,.87f,1.52f));
    }
    void Slip26(){
        if(carbonSlip26)return;
        var surface=Page26.GetComponent<Renderer>();
        if(!surface||!surface.sharedMaterial)return;
        var slip=GameObject.CreatePrimitive(PrimitiveType.Cube);
        var hit=slip.GetComponent<Collider>();
        hit.enabled=false;Destroy(hit);
        slip.name="Loser Durchschlag";
        carbonSlip26=slip.transform;
        carbonSlip26.SetParent(Cover26.parent,false);
        carbonSlip26.localScale=new V(.124f,.0018f,.064f);
        var surfaceSlip=slip.GetComponent<Renderer>();
        surfaceSlip.sharedMaterial=surface.sharedMaterial;
        var paper=new MaterialPropertyBlock();
        paper.SetFloat("_Mode",9);
        paper.SetColor("_Color",new Color(.859f,.8f,.635f));
        surfaceSlip.SetPropertyBlock(paper);
    }
    void RemoveSlip26(){
        if(!carbonSlip26)return;
        carbonSlip26.gameObject.SetActive(false);
        Destroy(carbonSlip26.gameObject);carbonSlip26=null;
    }
    void MoveSlip26(){
        if(!carbonSlip26)return;
        bool visible=book24>2&&!copy;
        carbonSlip26.gameObject.SetActive(visible&&(!TakingCarbon26||withdraw26<1.17f));
        float pull=TakingCarbon26?Ease24(withdraw26,.24f,.72f):0;
        float lift=TakingCarbon26?Ease24(withdraw26,.65f,1.17f):0;
        carbonSlip26.SetLocalPositionAndRotation(new V(.121f,.044f+.132f*lift,-.114f-.057f*pull-.163f*lift),
            Q.Euler(-22*lift,-8-11*pull,9*lift));
    }
    bool takeBook26,copyPage26,alreadyRead26;
    V lowerSeat26;
    Q lowerDir26;
    readonly System.Collections.Generic.HashSet<Transform> typeset26=new();
    void AlignBookRows26(string id){
        var body=Cover26.parent;
        if(!typeset26.Add(body))return;
        bool ledger=id=="Ledger"||id=="Liste22";
        // Ruled meshes: the page and book block have slightly different marks.
        void SetRows(Transform pageSide,float topRule){
            if(!pageSide)return;
            foreach(Transform row in pageSide){
                if(!row.TryGetComponent<TextMesh>(out var label))continue;
                var p=row.localPosition;
                if(p.z<-.128f||p.z>.085f)continue; // Headings and footer.
                float origin=ledger?.0641f:.080f;
                float interval=ledger?.0206f:.024f;
                int index=Mathf.RoundToInt((origin-p.z)/interval);
                if(index<0||index>=9||Mathf.Abs(p.z-(origin-index*interval))>.001f)continue;
                var ink=label.GetComponent<Renderer>();
                // Leave a clear strip above and below the ink, even for tall capitals.
                var glyphs=ink.localBounds;
                float fit=Mathf.Min(.90f,.0138f/Mathf.Max(.001f,glyphs.size.y*row.localScale.y));
                row.localScale*=fit;
                p.z=topRule-index*.0206f-glyphs.min.y*row.localScale.y+.0017f;
                row.localPosition=p;
            }
        }
        SetRows(Page26.Find("Rückseite"),ledger?.0536f:.0742f);
        SetRows(body,ledger?.0534f:.0740f);
    }
    void BookPose26(Transform cover,Transform leaf,float f,bool moving){
        if(!cover||!leaf)return;
        float swing=Ease24(f,.445f,1.261f);
        float turn=Ease24(f,1.493f,2.273f);
        cover.localRotation=Q.Euler(0,0,189.24f*swing);
        leaf.localPosition=V.up*(.04195f+.00912f*Ease24(turn,.36f,.766f));
        leaf.localRotation=Q.Euler(0,0,189.02f*turn);
        if(moving&&ink26!=null){
            float bow=turn>0&&turn<1?Mathf.Sin(Mathf.PI*turn):0;
            curl26.SetFloat(turn26,bow);
            curl26.SetMatrix(from26,leaf.localToWorldMatrix);
            curl26.SetMatrix(to26,leaf.worldToLocalMatrix);
            foreach(var r in ink26)r.SetPropertyBlock(bow>0?curl26:null);
        }
    }
    void ResetBooks26(bool fromSave){
        if(!ledger26)return;
        if(!fromSave){
            if(lowerSeat26==V.zero){lowerSeat26=ledger26.position;lowerDir26=ledger26.rotation;}
            ledger26.SetPositionAndRotation(lowerSeat26,lowerDir26);
        }
        if(ink26!=null)foreach(var r in ink26)if(r)r.SetPropertyBlock(null);
        RestoreWatch29();
        RemoveSlip26();
        if(InBook26)BookPose26(Cover26,Page26,0,false);
        Cover26=Page26=null;
        ink26=null;withdraw26=readZoom26=readPan26=0;takeBook26=copyPage26=false;
        BookPose26(binding24,folio24,0,false);
        BookPose26(ledgerCover26,ledgerLeaf26,0,false);
        ledger26.gameObject.SetActive(!fromSave||!collected);
    }
    void StartList24()=>OpenBook26("Liste22",binding24,folio24);
    void OpenBook26(string id,Transform cover,Transform leaf){
        Cover26=cover;Page26=leaf;
        AlignBookRows26(id);
        oldEye24=cam.transform.localPosition;oldLook24=cam.transform.localRotation;
        withdraw26=readZoom26=readPan26=book24=0;takeBook26=copyPage26=false;
        reachTime26=reachLength26;
        if(id=="Record")WatchSide29();
        Open(id);
        ink26=Page26.GetComponentsInChildren<Renderer>();
        if(id=="Carbon"&&!copy){Slip26();MoveSlip26();}
        curl26??=new MaterialPropertyBlock();
        alreadyRead26=Q.Angle(Cover26.localRotation,Q.identity)>60;
        if(!reverse29)Foley26("Blatt",Cover26.position,.54f,true);
    }
    bool ReadChoice26(bool escape,bool press,bool enter){
        if(!InBook26)return false;
        if(withdraw26>0)return true;
        copyPage26=!running&&!BookTurning24&&(Input.GetKey(KeyCode.Space)||Input.GetMouseButton(1));
        if(escape||!BookTurning24&&(press||enter)){
            takeBook26=!escape&&(page=="Ledger"||page=="Carbon"&&!copy);
            copyPage26=false;
            withdraw26=.0001f;
            if(takeBook26)Foley26("Blatt",Cover26.position,.53f,true);
        }
        return true;
    }
    void BookTick26(float dt){
        if(!InBook26)return;
        if(withdraw26>0){
            float before=withdraw26;
            withdraw26+=dt*(reduced19&&takeBook26?3.24f:1);
            if(!takeBook26&&book24>.445f&&before<1.52f&&withdraw26>=1.52f)
                Foley26("Blatt",Cover26.position,.47f,true);
            if(reverse29&&(withdraw26>=DeskCloseRelease26||book24==0))
                MoveWatch29(-dt*(reduced19?3.24f:1.69f));
            if(withdraw26>=BookExitEnd26&&(!reverse29||deskTime29<=0)){
                if(page=="Ledger"){
                    ledger26.SetPositionAndRotation(lowerSeat26,lowerDir26);
                    if(takeBook26)ledger26.gameObject.SetActive(false);
                }
                BookPose26(Cover26,Page26,0,true);
                cam.transform.SetLocalPositionAndRotation(oldEye24,oldLook24);
                withdraw26=0;
                RestoreWatch29();
                RemoveSlip26();
                Cover26=Page26=null;
                if(takeBook26&&page=="Ledger")TakeLedger();
                else if(takeBook26)TakeCarbon29();
                else Open("");
                RequestStand();return;
            }
        }else if(reverse29&&deskTime29<watchReady29){
            MoveWatch29(dt*(reduced19?2.36f:1));
            if(deskTime29==watchReady29)Foley26("Blatt",Cover26.position,.54f,true);
        }else{
            float old=book24;
            book24=Mathf.Min(EndTurn26,book24+dt*(reduced19?2.36f:1));
            if(!alreadyRead26&&old<1.486f&&book24>=1.486f)Foley26("Blatt",Page26.position,.63f,true);
            if(alreadyRead26&&book24>.623f)book24=EndTurn26;
        }
        if(withdraw26>0){
            float pose=takeBook26?Mathf.Lerp(book24,0,BookShut26):DeskClosePose26();
            BookPose26(Cover26,Page26,pose,true);
            if(takeBook26&&page=="Ledger"){
                float lift=Ease24(withdraw26,.89f,1.62f);
                ledger26.SetPositionAndRotation(lowerSeat26+lowerDir26*new V(-.133f*lift,.186f*lift,-.573f*lift),
                    lowerDir26*Q.Euler(31*lift,14*lift,-18*lift));
            }
        }else if(!alreadyRead26)BookPose26(Cover26,Page26,book24,true);
        MoveSlip26();
        var book=Cover26.parent;
        float end=BookExitEnd26;
        float back=1-Ease24(withdraw26,takeBook26?end*.74f:DeskCloseRelease26,end);
        float u=(reverse29?Ease24(deskTime29,0,.81f):Ease24(book24,0,.644f))*back;
        if(!running&&!BookTurning24&&!copyPage26){
            float Axis(KeyCode neg,KeyCode neg2,KeyCode pos,KeyCode pos2)=>
                (Input.GetKey(pos)||Input.GetKey(pos2)?1:0)-(Input.GetKey(neg)||Input.GetKey(neg2)?1:0);
            readZoom26=Mathf.Clamp01(readZoom26+Axis(KeyCode.S,KeyCode.DownArrow,KeyCode.W,KeyCode.UpArrow)*dt*1.65f);
            readPan26=Mathf.Clamp(readPan26+Axis(KeyCode.A,KeyCode.LeftArrow,KeyCode.D,KeyCode.RightArrow)*dt*2.15f,-1,1);
        }
        float side=Mathf.SmoothStep(0,1,Mathf.Abs(readPan26))*Mathf.Sign(readPan26);
        var seat=reverse29?bookHome29:page=="Ledger"?lowerSeat26:book.position;
        var q=reverse29?bookDir29*Q.Euler(0,180,0):page=="Ledger"?lowerDir26:book.rotation;
        var dest=seat+q*new V(side*.118f,.536f,-.099f)*book.lossyScale.x;
        var look=seat+q*new V(side*.115f,.04f,-.013f)*book.lossyScale.x;
        var camera=cam.transform;
        camera.localPosition=V.Lerp(oldEye24,camera.parent.InverseTransformPoint(dest),u);
        if(page=="Record"&&oldEye24.y<1)camera.localPosition+=V.up*(.45f*Mathf.Sin(Mathf.PI*u));
        var want=Q.LookRotation(look-camera.position,q*V.forward);
        camera.localRotation=Q.Slerp(oldLook24,Q.Inverse(camera.parent.rotation)*want,u);
        cam.fieldOfView=Mathf.Lerp(68,Mathf.Max(44.9f,58/Mathf.Max(1,cam.aspect))-10.5f*Mathf.SmoothStep(0,1,readZoom26),u);
    }
    void BookHand26(){
        if(reverse29&&deskTime29<watchReady29&&(withdraw26==0||withdraw26>=DeskCloseRelease26||book24==0)){
            TurnWatchByHand29();return;
        }
        bool cover=book24<1.26f;
        float u=cover?Ease24(book24,.143f,.437f)*(1-Ease24(book24,.847f,1.224f)):
            Ease24(book24,1.287f,1.522f)*(1-Ease24(book24,1.894f,2.31f));
        if(alreadyRead26||withdraw26>0)u=0;
        if(TakingCarbon26&&withdraw26<1.18f&&carbonSlip26){
            u=Ease24(withdraw26,.018f,.24f)*(1-Ease24(withdraw26,.93f,1.18f));
            reach26.gameObject.SetActive(u>.008f);
            if(u>.008f)ReachPose26(carbonSlip26.TransformPoint(new V(.42f,0,-.4f)),u,.67f,12,-24);
            return;
        }
        if(withdraw26>0&&!takeBook26){
            float leaf=book24>1.49f?Ease24(withdraw26,.025f,.20f)*(1-Ease24(withdraw26,.80f,.99f)):0;
            float binding=book24>.445f?Ease24(withdraw26,.77f,.87f)*(1-Ease24(withdraw26,1.54f,1.83f)):0;
            float weight=Mathf.Max(leaf,binding);
            reach26.gameObject.SetActive(weight>.008f);
            if(weight>.008f){
                var leafGrip=Page26.TransformPoint(new V(.207f,.005f,-.109f));
                var coverGrip=Cover26.TransformPoint(new V(.212f,.005f,-.109f));
                ReachPose26(V.Lerp(leafGrip,coverGrip,binding/(leaf+binding)),weight,.55f,16,-26);
            }
            return;
        }
        if(withdraw26>0){
            u=TakingCarbon26?Ease24(withdraw26,1.14f,1.25f)*(1-Ease24(withdraw26,1.49f,1.66f)):
                Ease24(withdraw26,.018f,.19f)*(1-Ease24(withdraw26,1.43f,1.65f));
            cover=true;
        }
        reach26.gameObject.SetActive(u>.008f);
        if(u<=.008f)return;
        var pos=(cover?Cover26:Page26).TransformPoint(new V(cover?.212f:.207f,.005f,-.109f));
        float angle=cover?Ease24(book24,.445f,1.261f):Ease24(book24,1.493f,2.273f);
        ReachPose26(pos,u,Mathf.Lerp(.29f,.732f,angle),32*angle,-26);
    }
    bool BookHud26(){
        if(!InBook26||copyPage26)return false;
        if(BookTurning24)return true;
        string action=page=="Ledger"?"E  Bestandsbuch mitnehmen":page=="Carbon"&&!copy?"E  Durchschlag mitnehmen   Esc  Liegen lassen":"E  Schließen";
        string tips=action+"      WASD / Pfeiltasten  Ansicht      Leertaste  Abschrift";
        Text(tips,641,683,19,new Color(.035f,.028f,.02f),false,true);
        Text(tips,640,682,19,ivory,false,true);
        return true;
    }
}
