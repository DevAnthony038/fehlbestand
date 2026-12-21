using UnityEngine;
using V=UnityEngine.Vector3;
using Q=UnityEngine.Quaternion;

public partial class Survey {
    enum EntryStage38 { Off, Up, Hatch, Try, Down }
    EntryStage38 entry38;
    float entryTime38,entryYaw38,entryPitch38;
    V entryEye38,entryLocal38;
    Transform entryLeft38;
    static readonly V hatchGrip38=new V(-.16f,5.168f,-2.18f);
    bool EntryActive38=>entry38!=EntryStage38.Off;
    string EntryPrompt38(){
        if(entry38==EntryStage38.Hatch)return "E Luke prüfen  ·  S Absteigen";
        if(EntryActive38)return "";
        return target=="Eingangsleiter38"&&EntryCanClimb38()?"E Leiter hochsteigen":"";
    }
    bool EntryCanClimb38(){
        var p=transform.position;
        return duck19<.18f&&p.y<.34f&&p.y>-.2f&&p.z>=-2.02f&&p.z<1.52f&&Mathf.Abs(p.x)<.47f;
    }
    bool TryEntry38(Collider c){
        if(!c||c.name!="Eingangsleiter38")return false;
        if(!EntryCanClimb38())return true;
        Relax26();
        entryLocal38=cam.transform.localPosition;entryEye38=eye;
        entryYaw38=yaw;entryPitch38=pitch;
        entry38=EntryStage38.Up;entryTime38=0;
        if(running)Debug.Log("FB38 ladder begin");
        return true;
    }
    void ResetEntry38(){
        entry38=EntryStage38.Off;entryTime38=0;
        if(entryLeft38)entryLeft38.gameObject.SetActive(false);
    }
    bool MoveEntry38(float dt,Vector2 move,bool press){
        if(!EntryActive38)return false;
        entryTime38+=dt;
        if(entry38==EntryStage38.Hatch){
            if(move.y<-.3f){entry38=EntryStage38.Down;entryTime38=0;}
            else if(press){entry38=EntryStage38.Try;entryTime38=0;}
        }
        if(entry38==EntryStage38.Try){
            if(entryTime38>=.46f&&entryTime38-dt<.46f)Sound(7,hatchGrip38);
            if(entryTime38>=1.15f){
                if(running)Debug.Log("FB38 welded hatch contact");
                Say("Die Luke ist zugeschweißt.",2.4f);
                Say("Die haben mich hier unten eingeschlossen. Ich muss einen anderen Ausgang finden.",3.9f);
                entry38=EntryStage38.Hatch;entryTime38=0;
            }
        }
        float time=entry38==EntryStage38.Up?entryTime38:entry38==EntryStage38.Down?3.5f-entryTime38:3.5f;
        float approach=Ease24(time,0,1.18f),rise=Ease24(time,1.22f,3.5f);
        yaw=Mathf.LerpAngle(entryYaw38,180,approach);pitch=Mathf.Lerp(entryPitch38,-24,rise);Look();
        // Move only the first-person view on this sealed inspection. Checkpoint and player collision remain on the floor.
        cam.transform.position=V.Lerp(V.Lerp(entryEye38,new V(.012f,entryEye38.y,-1.91f),approach),new V(.012f,4.94f,-1.91f),rise);
        if(entry38==EntryStage38.Up&&entryTime38>=3.5f){entry38=EntryStage38.Hatch;entryTime38=0;}
        if(entry38==EntryStage38.Down&&entryTime38>=3.5f){
            cam.transform.localPosition=entryLocal38;Relax26();ResetEntry38();
            if(running)Debug.Log("FB38 returned to original floor pose");
        }
        return true;
    }
    bool DrawEntry38(){
        if(!EntryActive38||page!=""||!reach26||!glove||!jacket24||!sleeve25[0]||!sleeve25[1]){
            if(entryLeft38)entryLeft38.gameObject.SetActive(false);
            return false;
        }
        if(!entryLeft38){
            entryLeft38=Instantiate(reach26,cam.transform);
            entryLeft38.name="Linke Leiterhand";
        }
        HideWakeRig27();
        foreach(var t in new[]{glove,support,otherHand,torchBody})if(t)t.gameObject.SetActive(false);
        if(acquired&&uvTool19)uvTool19.gameObject.SetActive(false);
        foreach(var t in thighs24)if(t)t.gameObject.SetActive(false);
        foreach(var t in shins24)if(t)t.gameObject.SetActive(false);
        foreach(var t in boots24)if(t)t.gameObject.SetActive(false);
        float t38=entryTime38;
        bool tryHatch=entry38==EntryStage38.Try;
        float pull=tryHatch?Ease24(t38,.08f,.45f)*(1-Ease24(t38,.76f,1.14f)):0;
        float fade=entry38==EntryStage38.Up?Ease24(t38,1.12f,1.43f):entry38==EntryStage38.Down?1-Ease24(t38,2.07f,2.38f):1;
        if(fade<=.001f){reach26.gameObject.SetActive(false);entryLeft38.gameObject.SetActive(false);return true;}
        float work=entry38==EntryStage38.Up?t38:entry38==EntryStage38.Down?3.5f-t38:0;
        float leftY=entry38==EntryStage38.Hatch||tryHatch?4.862f:.222f+.29f*Mathf.Clamp(Mathf.Round((eye.y-.184f-.222f)/.29f),3,17);
        float rightY=entry38==EntryStage38.Hatch||tryHatch?4.862f:.222f+.29f*Mathf.Clamp(Mathf.Round((eye.y+.027f-.222f)/.29f),4,17);
        V leftGrip=new V(.19f,leftY,-2.359f);
        if(work>0)leftGrip.z+=.05f*Mathf.Pow(Mathf.Max(0,Mathf.Sin(work*11)),2);
        V rightGrip=V.Lerp(new V(-.173f,rightY,-2.359f),hatchGrip38,pull);
        reach26.gameObject.SetActive(true);
        var rightLocal=cam.transform.InverseTransformPoint(rightGrip);
        Q rightSpin=Q.Euler(-22-24*pull,12,8-11*pull);
        V rightWrist=rightLocal-rightSpin*new V(.015f,-.044f,.137f);
        reach26.SetLocalPositionAndRotation(V.Lerp(new V(.255f,-.446f,.233f),rightWrist,fade),rightSpin);
        reach26.localScale=V.one;
        for(int i=0;i<4;i++)fingers26[i].localRotation=Q.Euler(Mathf.Lerp(39+i*5,13+i*3,pull),0,0);
        fingers26[4].localRotation=Q.Euler(-8,18,-8);
        V local=cam.transform.InverseTransformPoint(leftGrip);
        Q spin=Q.Euler(-22,-17,-8);
        V wrist=local-spin*new V(-.015f,-.049f,.145f);
        entryLeft38.SetLocalPositionAndRotation(V.Lerp(new V(-.275f,-.46f,.218f),wrist,fade),spin);
        entryLeft38.localScale=new V(-1,1,1);
        entryLeft38.gameObject.SetActive(true);
        for(int i=0;i<Mathf.Min(4,entryLeft38.childCount);i++)entryLeft38.GetChild(i).localRotation=Q.Euler(38+i*5,0,0);
        if(entryLeft38.childCount>4)entryLeft38.GetChild(4).localRotation=Q.Euler(-8,-18,8);
        var shoulders=transform.InverseTransformPoint(eye)+new V(0,-.294f,-.172f);
        jacket24.gameObject.SetActive(true);jacket24.localScale=V.one;
        var chest=Q.Euler(-12,0,0);
        jacket24.SetLocalPositionAndRotation(shoulders-chest*new V(0,.419f,.043f),chest);
        WakeSleeve27(0,shoulders,transform.InverseTransformPoint(entryLeft38.position));
        WakeSleeve27(1,shoulders,transform.InverseTransformPoint(reach26.position));
        return true;
    }
}


