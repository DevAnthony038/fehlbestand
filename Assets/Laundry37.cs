using UnityEngine;

public partial class Survey {
    public Transform laundryCloth37;
    bool LinenReady37 => hem24==2 && arc24==0;

    Mesh laundryMesh37;
    Vector3[] laundryRest37,laundryNormals37,laundryVertices37,laundryLitNormals37;
    Vector3 laundryStampRest37;
    Quaternion laundryStampRotation37;
    float lastClothFeed37=-1,lastClothFall37=-1;
    bool checkedDrape37;

    // Board surface from the local vertex bounds of Mesh/Mangel24.asset:
    // top y=1.0305; board extends from z=.1235 to z=.5495.
    const float linenBoardY37=1.0305f, linenBoardBack37=.1235f, linenBoardFront37=.5495f;

    static Vector3 HangLaundry37(Vector3 p,float feed,float fall,out Quaternion tilt){
        const float nip=-.066f,radius=.094f;
        p.z+=.104f*feed*Mathf.SmoothStep(0,1,Mathf.InverseLerp(nip,.255f,p.z));
        float bridge=Mathf.SmoothStep(0,1,Mathf.InverseLerp(nip,linenBoardBack37,p.z));
        float crease=Mathf.Clamp(p.y-1.05f,-.008f,.010f);
        float restingY=linenBoardY37+.015f+crease;
        p.y=Mathf.Lerp(p.y,restingY,bridge*fall);
        // The existing fabric already spans the board before turning. Never send an in-flight
        // vertex through the planks when that span advances during the animation.
        if(p.z>=linenBoardBack37&&p.z<=linenBoardFront37)
            p.y=Mathf.Max(p.y,Mathf.Lerp(linenBoardY37+.004f,restingY,fall));
        float loose=Mathf.Max(0,p.z-linenBoardFront37);
        float angle=Mathf.Min(loose/radius,Mathf.PI*.5f);
        if(angle>0){
            p.y-=fall*(radius*(1-Mathf.Cos(angle))+Mathf.Max(0,loose-angle*radius));
            p.z=Mathf.Lerp(p.z,linenBoardFront37+radius*Mathf.Sin(angle),fall);
        }
        tilt=Quaternion.Euler(angle*fall*Mathf.Rad2Deg,0,0);
        return p;
    }

    void PoseLaundry37(){
        if(!laundryCloth37)return;
        float time=hem24==2?180-arc24:0;
        float feed=Ease24(time,22,144);
        float fall=Ease24(time,49,180);
        if(!LinenReady37)checkedDrape37=false;
        if(feed==lastClothFeed37&&fall==lastClothFall37&&!(running&&LinenReady37&&!checkedDrape37))return;
        lastClothFeed37=feed;lastClothFall37=fall;
        if(!laundryMesh37){
            laundryMesh37=laundryCloth37.GetComponent<MeshFilter>().mesh;
            laundryMesh37.MarkDynamic();
            laundryRest37=laundryMesh37.vertices;
            laundryNormals37=laundryMesh37.normals;
            laundryVertices37=new Vector3[laundryRest37.Length];
            laundryLitNormals37=new Vector3[laundryNormals37.Length];
            laundryStampRest37=new Vector3(0,1.060f,.306f);
            laundryStampRotation37=stamp24.localRotation;
            // Keep the clue readable in ordinary sight: numbers and letters, not ornament.
            stamp24.localScale=new Vector3(.84f,1,.95f);
            var mark=stamp24.GetComponentInChildren<TextMesh>(true);
            mark.font=printFace;
            mark.fontSize=84;
            mark.characterSize=.0062f;
            mark.color=new Color(.14f,.095f,.061f);
            mark.transform.localPosition=Vector3.up*.0055f;
            mark.GetComponent<Renderer>().sharedMaterial=stencil;
        }
        for(int i=0;i<laundryVertices37.Length;i++){
            laundryVertices37[i]=HangLaundry37(laundryRest37[i],feed,fall,out var tilt);
            laundryLitNormals37[i]=tilt*laundryNormals37[i];
        }
        laundryMesh37.vertices=laundryVertices37;
        laundryMesh37.normals=laundryLitNormals37;
        laundryMesh37.RecalculateBounds();
        stamp24.localPosition=HangLaundry37(laundryStampRest37,feed,fall,out var stampTilt)+stampTilt*Vector3.up*.012f;
        stamp24.localRotation=stampTilt*laundryStampRotation37;
        stamp24.gameObject.SetActive(hem24==2&&fall>.84f);
        if(running&&LinenReady37&&!checkedDrape37){
            checkedDrape37=true;
            var pinned=new Vector3(0,1.10f,-.066f);
            var tail=HangLaundry37(new Vector3(0,1.04f,.63f),feed,fall,out _);
            bool throughBoard=false;
            foreach(var v in laundryVertices37)
                if(v.z>=linenBoardBack37&&v.z<=linenBoardFront37&&v.y<linenBoardY37-.001f){throughBoard=true;break;}
            var mark=stamp24.localPosition;
            if((HangLaundry37(pinned,feed,fall,out _)-pinned).sqrMagnitude>1e-6f||
                throughBoard||tail.y>=linenBoardY37||tail.z<=linenBoardFront37||
                mark.z<linenBoardBack37||mark.z>linenBoardFront37||mark.y<linenBoardY37||
                Vector3.Dot(stamp24.localRotation*Vector3.up,Vector3.up)<.96f||!stamp24.gameObject.activeSelf)
                Debug.LogError("FB37 laundry board/label clearance failed");
            else Debug.Log("FB37 laundry rests above board and curls beyond front edge; visible mark faces up");
        }
    }

    bool LaundryPrompt37(ref string action){
        if(!laundryCloth37)return false;
        switch(target){
            case "Wäschekarte": action="Anweisung lesen"; break;
            case "Mangelrad": action=hem24!=2?"Walzenlager untersuchen":""; break;
            case "Mangeltuch": action=arc24>0?"":LinenReady37?(parts61.tag?"Wäschestempel lesen":"Ausgabemarke nehmen"):"Tuch prüfen"; break;
            case "Leinen37": action=found24?"Ausgabeliste lesen":"Leinenfach prüfen"; break;
            default: return false;
        }
        return true;
    }

    bool LaundryUse37(){
        if(!laundryCloth37)return false;
        switch(target){
            case "Wäschekarte": QueueWords19("Eingeklemmtes Tuch herauskurbeln. Stempel lesen. Im Leinenregal das Fach mit demselben Zeichen suchen.",5); break;
            case "Mangelrad":
                if(arc24==0&&hem24!=2){
                    Inspect61(View61.Mangle);
                    if(!parts61.crank)Note61("Der Vierkant liegt blank.");
                }
                break;
            case "Mangeltuch":
                if(arc24!=0)break;
                if(!LinenReady37){QueueWords19("Der Stoff sitzt zwischen den Walzen fest.",3);break;}
                if(!parts61.tag){
                    parts61.tag=true;Foley26("Griff",stamp24.position,.51f);
                    Inspect61(View61.Tag);RequestStand();
                }else QueueWords19("07 / L. Dasselbe Zeichen wie auf der Marke.",2);
                break;
            case "Leinen37":
                if(found24)Open("Saum24");
                else Inspect61(View61.Issue);
                break;
            default: return false;
        }
        return true;
    }
}
