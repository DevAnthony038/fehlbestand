using UnityEngine;
using V=UnityEngine.Vector3;
using Q=UnityEngine.Quaternion;

public partial class Survey {
    public Transform ledger26,ledgerCover26,ledgerLeaf26;
    const float CoverStart61=.32f,CoverOpen61=2.20f,LeafStart61=2.44f,LeafOpen61=4.26f,EndTurn26=4.45f;
    const float DeskCloseRelease26=2.16f,DeskCloseEnd26=2.60f;
    const float LeafDown61=.99f,BindingStart61=.91f,BindingDown61=1.94f,GripStart61=2.29f;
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
    bool TakingLedger61=>takeBook26&&page=="Ledger";
    float CloseTime61=>withdraw26-(TakingCarbon26?1.44f:0);
    float BookExitEnd26=>TakingLedger61?3.62f:DeskCloseEnd26;
    float CoverAngle61=>Ease24(book24,CoverStart61,CoverOpen61)*(1-Ease24(CloseTime61,BindingStart61,BindingDown61));
    float LeafAngle61=>Ease24(book24,LeafStart61,LeafOpen61)*(1-Ease24(CloseTime61,.14f,LeafDown61));
    bool draggingSlip61;
    float startPull61,pull61,grip61;
    void BookSound61(string key,float amount){
        Foley26(sounds26.ContainsKey(key)?key:"Griff",Cover26.position,amount,true);
    }
    bool TouchSlip61(){
        if(!carbonSlip26||!carbonSlip26.gameObject.activeSelf)return false;
        var ray=cam.ScreenPointToRay(Input.mousePosition);
        var plane=new Plane(carbonSlip26.up,carbonSlip26.position);
        if(!plane.Raycast(ray,out float d))return false;
        var hit=carbonSlip26.InverseTransformPoint(ray.GetPoint(d));
        return Mathf.Abs(hit.x)<.56f&&Mathf.Abs(hit.z)<.62f;
    }
    bool DragSlip61(){
        if(!Application.isFocused){draggingSlip61=false;return false;}
        if(Input.GetMouseButtonDown(0)&&Time.frameCount>ignoreClick19&&TouchSlip61()){
            draggingSlip61=true;startPull61=Input.mousePosition.y+pull61*Screen.height*.11f;
        }
        if(!draggingSlip61)return false;
        pull61=Mathf.Clamp01((startPull61-Input.mousePosition.y)/(Screen.height*.11f));
        MoveSlip26();
        if(Input.GetMouseButton(0))return false;
        draggingSlip61=false;
        return Input.GetMouseButtonUp(0)&&pull61>.45f;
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
        carbonSlip26.localScale=new V(.124f,.00030f,.064f);
        var surfaceSlip=slip.GetComponent<Renderer>();
        surfaceSlip.sharedMaterial=surface.sharedMaterial;
        var paper=new MaterialPropertyBlock();
        paper.SetFloat("_Mode",9);
        paper.SetColor("_Color",new Color(.859f,.8f,.635f));
        surfaceSlip.SetPropertyBlock(paper);
        Card61();
    }
    void RemoveSlip26(){
        if(!carbonSlip26)return;
        carbonSlip26.gameObject.SetActive(false);
        Destroy(carbonSlip26.gameObject);carbonSlip26=null;
    }
    void MoveSlip26(){
        if(!carbonSlip26)return;
        bool visible=!copy&&(!TakingCarbon26||withdraw26<1.43f);
        carbonSlip26.gameObject.SetActive(visible);
        float pull=TakingCarbon26?Mathf.Lerp(pull61,1,Ease24(withdraw26,.24f,.80f)):pull61;
        float lift=TakingCarbon26?Ease24(withdraw26,.71f,1.42f):0;
        carbonSlip26.SetLocalPositionAndRotation(new V(.121f-.039f*lift,.04084f+.0041f*pull+.132f*lift,-.114f-.057f*pull-.192f*lift),
            Q.Euler(-22*lift,-8-11*pull,9*lift));
    }
    bool takeBook26,copyPage26,alreadyRead26;
    V lowerSeat26;
    Q lowerDir26;
    readonly System.Collections.Generic.HashSet<Transform> typeset26=new();
    bool paperReady61;
    void BookPose26(Transform cover,Transform leaf,float swing=0,float turn=0,bool moving=false){
        if(!cover||!leaf)return;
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
        if(InBook26)BookPose26(Cover26,Page26);
        Cover26=Page26=null;
        ink26=null;withdraw26=readZoom26=readPan26=0;takeBook26=copyPage26=false;
        BookPose26(binding24,folio24);
        BookPose26(ledgerCover26,ledgerLeaf26);
        ledger26.gameObject.SetActive(!fromSave||!collected);
    }
    void StartList24()=>OpenBook26("Liste22",binding24,folio24);
    void OpenBook26(string id,Transform cover,Transform leaf){
        Cover26=cover;Page26=leaf;
        var body=cover.parent;
        paperReady61=typeset26.Contains(body)||Spread61(id);
        if(paperReady61)typeset26.Add(body);
        else Debug.LogError("Buchseiten fehlen für "+id);
        draggingSlip61=false;pull61=grip61=0;
        Transcript61(id);
        oldEye24=cam.transform.localPosition;oldLook24=cam.transform.localRotation;
        withdraw26=readZoom26=readPan26=book24=0;takeBook26=copyPage26=false;
        reachTime26=reachLength26;
        if(id=="Record")WatchSide29();
        Open(id);
        ink26=Page26.GetComponentsInChildren<Renderer>();
        if(id=="Carbon"&&!copy){Slip26();MoveSlip26();}
        curl26??=new MaterialPropertyBlock();
        alreadyRead26=Q.Angle(Cover26.localRotation,Q.identity)>60;
    }
    bool ReadChoice26(bool escape,bool press,bool enter){
        if(!InBook26)return false;
        if(withdraw26>0)return true;
        copyPage26=!running&&!BookTurning24&&!draggingSlip61&&(Input.GetKey(KeyCode.Space)||Input.GetMouseButton(1));
        if(!running&&!escape&&!BookTurning24&&!copyPage26&&paperReady61&&page=="Carbon"&&!copy)
            press|=DragSlip61();
        if(escape||!BookTurning24&&!copyPage26&&(press||enter)){
            takeBook26=!escape&&(page=="Ledger"&&!collected||page=="Carbon"&&!copy&&carbonSlip26);
            draggingSlip61=false;copyPage26=false;
            withdraw26=.0001f;
        }
        return true;
    }
    void BookTick26(float dt){
        if(!InBook26)return;
        if(!TakingCarbon26||withdraw26>.23f)grip61=Mathf.MoveTowards(grip61,draggingSlip61?1:0,dt*5);
        if(!draggingSlip61&&!TakingCarbon26)pull61=Mathf.MoveTowards(pull61,0,dt*3.84f);
        if(withdraw26>0){
            float before=CloseTime61;
            withdraw26+=dt*(reduced19?2.36f:1);
            float close=CloseTime61;
            if(TakingCarbon26&&before< -1.19f&&close>= -1.19f)Foley26("Blatt",carbonSlip26.position,.48f,true);
            if(book24>LeafStart61&&before<.18f&&close>=.18f)Foley26("Blatt",Page26.position,.54f,true);
            if(book24>CoverStart61&&before<BindingDown61&&close>=BindingDown61)BookSound61("BuchZu",.56f);
            if(TakingLedger61&&before<GripStart61&&close>=GripStart61)BookSound61("Griff",.48f);
            if(reverse29&&(close>=DeskCloseRelease26||book24==0))
                MoveWatch29(-dt*(reduced19?3.24f:1.69f));
            if(close>=BookExitEnd26&&(!reverse29||deskTime29<=0)){
                if(page=="Ledger"){
                    ledger26.SetPositionAndRotation(lowerSeat26,lowerDir26);
                    if(takeBook26)ledger26.gameObject.SetActive(false);
                }
                BookPose26(Cover26,Page26,0,0,true);
                cam.transform.SetLocalPositionAndRotation(oldEye24,oldLook24);
                withdraw26=0;
                RestoreWatch29();
                RemoveSlip26();
                Cover26=Page26=null;
                if(TakingLedger61)TakeLedger();
                else if(TakingCarbon26&&!copy)TakeCarbon29();
                else Open("");
                takeBook26=false;RequestStand();return;
            }
        }else if(reverse29&&deskTime29<watchReady29){
            MoveWatch29(dt*(reduced19?2.36f:1));
        }else{
            float old=book24;
            book24=Mathf.Min(EndTurn26,book24+dt*(reduced19?2.36f:1));
            if(!alreadyRead26){
                if(old<CoverStart61&&book24>=CoverStart61)BookSound61("BuchAuf",.55f);
                if(old<LeafStart61&&book24>=LeafStart61)Foley26("Blatt",Page26.position,.63f,true);
                if(old<EndTurn26&&book24==EndTurn26)BookPose26(Cover26,Page26,1,1,true);
            }else if(book24>.623f)book24=EndTurn26;
        }
        if(withdraw26>0||!alreadyRead26&&book24<EndTurn26)BookPose26(Cover26,Page26,CoverAngle61,LeafAngle61,true);
        if(TakingLedger61&&CloseTime61>GripStart61){
            float lift=Ease24(CloseTime61,GripStart61,3.38f);
            ledger26.SetPositionAndRotation(lowerSeat26+lowerDir26*new V(-.133f*lift,.186f*lift,-.573f*lift),
                lowerDir26*Q.Euler(31*lift,14*lift,-18*lift));
        }
        MoveSlip26();
        var book=Cover26.parent;
        float end=BookExitEnd26;
        float back=1-Ease24(CloseTime61,TakingLedger61?3.02f:DeskCloseRelease26,end);
        float u=(reverse29?Ease24(deskTime29,0,.81f):Ease24(book24,0,.644f))*back;
        if(!running&&!BookTurning24&&!copyPage26&&!draggingSlip61){
            float Axis(KeyCode neg,KeyCode neg2,KeyCode pos,KeyCode pos2)=>
                (Input.GetKey(pos)||Input.GetKey(pos2)?1:0)-(Input.GetKey(neg)||Input.GetKey(neg2)?1:0);
            readZoom26=Mathf.Clamp01(readZoom26+.20f*Input.mouseScrollDelta.y+Axis(KeyCode.S,KeyCode.DownArrow,KeyCode.W,KeyCode.UpArrow)*dt*1.65f);
            readPan26=Mathf.Clamp(readPan26+Axis(KeyCode.A,KeyCode.LeftArrow,KeyCode.D,KeyCode.RightArrow)*dt*2.15f,-1,1);
        }
        float focus=1-Ease24(withdraw26,0,.29f);
        float side=focus*Mathf.SmoothStep(0,1,Mathf.Abs(readPan26))*Mathf.Sign(readPan26);
        var seat=reverse29?bookHome29:page=="Ledger"?lowerSeat26:book.position;
        var q=reverse29?bookDir29*Q.Euler(0,180,0):page=="Ledger"?lowerDir26:book.rotation;
        var dest=seat+q*new V(side*.118f,.536f,-.099f)*book.lossyScale.x;
        var look=seat+q*new V(side*.115f,.04f,-.013f)*book.lossyScale.x;
        var camera=cam.transform;
        camera.localPosition=V.Lerp(oldEye24,camera.parent.InverseTransformPoint(dest),u);
        if(page=="Record"&&oldEye24.y<1)camera.localPosition+=V.up*(.45f*Mathf.Sin(Mathf.PI*u));
        var want=Q.LookRotation(look-camera.position,q*V.forward);
        camera.localRotation=Q.Slerp(oldLook24,Q.Inverse(camera.parent.rotation)*want,u);
        cam.fieldOfView=Mathf.Lerp(68,Mathf.Max(44.9f,58/Mathf.Max(1,cam.aspect))-9.2f*focus*Mathf.SmoothStep(0,1,readZoom26),u);
    }
    void BookHand26(){
        if(reverse29&&deskTime29<watchReady29&&(withdraw26==0||withdraw26>=DeskCloseRelease26||book24==0)){
            TurnWatchByHand29();return;
        }
        float close=CloseTime61;
        if(carbonSlip26&&(grip61>0||TakingCarbon26&&close<0)){
            float contact=TakingCarbon26?Ease24(withdraw26,.012f,.24f)*(1-Ease24(withdraw26,1.13f,1.43f)):0;
            float u=Mathf.Max(grip61,contact);
            reach26.gameObject.SetActive(u>.008f);
            if(u>.008f)ReachPose26(carbonSlip26.TransformPoint(new V(.37f,0,-.34f)),u,.67f,12,-24);
            return;
        }
        if(withdraw26>0){
            float sheet=book24>LeafStart61?Ease24(close,0,.14f)*(1-Ease24(close,.74f,1.02f)):0;
            float binding=book24>CoverStart61?Ease24(close,.78f,.98f)*(1-Ease24(close,1.95f,2.13f)):0;
            float pickup=TakingLedger61?Ease24(close,2.12f,GripStart61)*(1-Ease24(close,3.05f,3.41f)):0;
            float weight=Mathf.Max(Mathf.Max(sheet,binding),pickup);
            reach26.gameObject.SetActive(weight>.008f);
            if(weight>.008f){
                var leafGrip=Page26.TransformPoint(new V(.207f,-.002f,-.109f));
                var coverGrip=Cover26.TransformPoint(new V(.212f,.005f,-.109f));
                var point=pickup>0?Cover26.TransformPoint(new V(.021f,.005f,-.134f)):
                    V.Lerp(leafGrip,coverGrip,binding/(sheet+binding));
                ReachPose26(point,weight,pickup>0?.81f:.55f,pickup>0?-6:16,-26);
            }
            return;
        }
        bool cover=book24<2.22f;
        float reach=cover?Ease24(book24,.055f,CoverStart61)*(1-Ease24(book24,1.68f,2.19f)):
            Ease24(book24,2.22f,LeafStart61)*(1-Ease24(book24,3.80f,LeafOpen61));
        if(alreadyRead26)reach=0;
        reach26.gameObject.SetActive(reach>.008f);
        if(reach<=.008f)return;
        var pos=(cover?Cover26:Page26).TransformPoint(new V(cover?.212f:.207f,cover?.005f:.002f,-.109f));
        float angle=cover?CoverAngle61:LeafAngle61;
        ReachPose26(pos,reach,Mathf.Lerp(.29f,.732f,angle),32*angle,-26);
    }
    bool BookHud26(){
        if(!InBook26)return false;
        if(BookTurning24)return true;
        if(copyPage26||!paperReady61){
            DrawTranscript61();return true;
        }
        string action=page=="Ledger"?"E  Buch nehmen    Esc  Hierlassen":page=="Carbon"&&!copy?"Durchschlag ziehen oder E    Esc  Hierlassen":"E  Schließen";
        string tips=action+"       A / D  Seite       Mausrad  Zoom       Leertaste  Abschrift";
        Text(tips,641,683,19,new Color(.035f,.028f,.02f),false,true,1184);
        Text(tips,640,682,19,ivory,false,true,1184);
        return true;
    }
}
