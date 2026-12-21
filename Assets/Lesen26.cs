using UnityEngine;
using V=UnityEngine.Vector3;
using Q=UnityEngine.Quaternion;

public partial class Survey {
    public Transform ledger26,ledgerCover26,ledgerLeaf26;
    const float EndTurn26=2.49f;
    bool InBook26=>page=="Liste22"||page=="Ledger";
    bool BookTurning24=>InBook26&&(book24<EndTurn26||withdraw26>0);
    Transform Cover26=>page=="Liste22"?binding24:ledgerCover26;
    Transform Page26=>page=="Liste22"?folio24:ledgerLeaf26;
    Renderer[] ink26;
    MaterialPropertyBlock curl26;
    static readonly int turn26=Shader.PropertyToID("_Turning26");
    static readonly int from26=Shader.PropertyToID("_FromPage26");
    static readonly int to26=Shader.PropertyToID("_ToPage26");
    float withdraw26,readZoom26;
    bool takeBook26,copyPage26,alreadyRead26;
    V lowerSeat26;
    Q lowerDir26;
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
        ink26=null;withdraw26=readZoom26=0;takeBook26=copyPage26=false;
        BookPose26(binding24,folio24,fromSave&&(records22&1)!=0?EndTurn26:0,false);
        BookPose26(ledgerCover26,ledgerLeaf26,0,false);
        ledger26.gameObject.SetActive(!fromSave||!collected);
    }
    void StartList24()=>OpenBook26(true);
    void OpenBook26(bool upper){
        oldEye24=cam.transform.localPosition;oldLook24=cam.transform.localRotation;
        withdraw26=readZoom26=book24=0;takeBook26=copyPage26=false;
        reachTime26=reachLength26;
        Open(upper?"Liste22":"Ledger");
        ink26=Page26.GetComponentsInChildren<Renderer>();
        curl26??=new MaterialPropertyBlock();
        alreadyRead26=Q.Angle(Cover26.localRotation,Q.identity)>60;
        Foley26("Blatt",Cover26.position,.54f,true);
    }
    bool ReadChoice26(bool escape,bool press,bool enter){
        if(!InBook26)return false;
        if(withdraw26>0)return true;
        copyPage26=!running&&!BookTurning24&&(Input.GetKey(KeyCode.Space)||Input.GetMouseButton(1));
        if(escape||!BookTurning24&&(press||enter)){
            takeBook26=page=="Ledger"&&!escape;
            copyPage26=false;
            withdraw26=.0001f;
            Foley26("Blatt",Cover26.position,.53f,true);
        }
        return true;
    }
    void BookTick26(float dt){
        if(!InBook26)return;
        if(withdraw26>0){
            withdraw26+=dt*(reduced19?3.24f:1);
            if(withdraw26>=.618f){
                if(page=="Ledger"){
                    ledger26.SetPositionAndRotation(lowerSeat26,lowerDir26);
                    if(takeBook26)ledger26.gameObject.SetActive(false);
                }
                BookPose26(Cover26,Page26,page=="Liste22"?EndTurn26:0,true);
                cam.transform.SetLocalPositionAndRotation(oldEye24,oldLook24);
                withdraw26=0;
                if(takeBook26)TakeLedger();else Open("");
                RequestStand();return;
            }
        }else{
            float old=book24;
            book24=Mathf.Min(EndTurn26,book24+dt*(reduced19?2.36f:1));
            if(!alreadyRead26&&old<1.486f&&book24>=1.486f)Foley26("Blatt",Page26.position,.63f,true);
            if(alreadyRead26&&book24>.623f)book24=EndTurn26;
        }
        if(withdraw26>0&&page=="Ledger"){
            float shut=Ease24(withdraw26,.011f,.361f);
            BookPose26(Cover26,Page26,Mathf.Lerp(book24,0,shut),true);
            if(takeBook26){
                float lift=Ease24(withdraw26,.319f,.618f);
                ledger26.SetPositionAndRotation(lowerSeat26+lowerDir26*new V(-.133f*lift,.186f*lift,-.573f*lift),
                    lowerDir26*Q.Euler(31*lift,14*lift,-18*lift));
            }
        }else if(!alreadyRead26)BookPose26(Cover26,Page26,book24,true);
        var book=Cover26.parent;
        float u=Ease24(book24,0,.644f)*(1-Ease24(withdraw26,0,.608f));
        float zoom=!running&&!BookTurning24&&!copyPage26?(Input.GetKey(KeyCode.LeftArrow)?-1:Input.GetKey(KeyCode.RightArrow)?1:0):0;
        readZoom26=Mathf.MoveTowards(readZoom26,zoom,dt*4.4f);
        float side=Mathf.SmoothStep(0,1,Mathf.Abs(readZoom26))*Mathf.Sign(readZoom26);
        var seat=page=="Ledger"?lowerSeat26:book.position;
        var q=page=="Ledger"?lowerDir26:book.rotation;
        var dest=seat+q*new V(side*.118f,.536f,-.099f)*book.lossyScale.x;
        var look=seat+q*new V(side*.115f,.04f,-.013f)*book.lossyScale.x;
        var camera=cam.transform;
        camera.localPosition=V.Lerp(oldEye24,camera.parent.InverseTransformPoint(dest),u);
        var want=Q.LookRotation(look-camera.position,q*V.forward);
        camera.localRotation=Q.Slerp(oldLook24,Q.Inverse(camera.parent.rotation)*want,u);
        cam.fieldOfView=Mathf.Lerp(68,Mathf.Max(44.9f,58/Mathf.Max(1,cam.aspect))-6.38f*Mathf.Abs(side),u);
    }
    void BookHand26(){
        bool cover=book24<1.26f;
        float u=cover?Ease24(book24,.143f,.437f)*(1-Ease24(book24,.847f,1.224f)):
            Ease24(book24,1.287f,1.522f)*(1-Ease24(book24,1.894f,2.31f));
        if(alreadyRead26||withdraw26>0)u=0;
        if(withdraw26>0&&page=="Ledger"){
            u=Ease24(withdraw26,.008f,.104f)*(1-Ease24(withdraw26,.463f,.617f));cover=true;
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
        string action=page=="Ledger"?"E   Bestandsbuch mitnehmen":"E   Schließen";
        Box(204,662,872,41,new Color(.047f,.035f,.023f,.765f));
        Text(action+"          Pfeiltasten   Näher ansehen          Leertaste   Abschrift",640,671,20,ivory,false,true,857);
        return true;
    }
}
