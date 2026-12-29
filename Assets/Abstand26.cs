using UnityEngine;
using V=UnityEngine.Vector3;

public partial class Survey {
    // Retreat along the drawer runners. Keep the requested handle in sight and let the
    // character controller check the entire motion, including a crouched approach.
    string stepTarget26;
    RaycastHit stepHit26;
    float stepFrom26,stepEnd26,stepAge26,stepDuration26;
    bool Stepping26=>stepTarget26!=null;
    bool ClearForUse26(RaycastHit hit){
        var at=transform.position;
        float z;
        if(target.StartsWith("Lade24")||target=="Auszug22"&&(records22&1)!=0){
            int i=target=="Auszug22"?4:target[6]-'0';
            var slide=drawers24[i];
            if(Unlatched24(i)||drawerBusy24||Mathf.Abs(at.x-slide.position.x)>.669f||at.z<=slide.position.z-.907f)return true;
            z=slide.position.z-1.024f;
        }else if(target.StartsWith("Fach")&&target.Length==5&&BinPrompt19()!=""&&!drawerOpen19){
            if(at.z>=13.313f||at.z<12.5f)return true;
            z=13.426f;
        }else if(target=="File"&&collected&&!filing){
            if(at.z<=19.668f||at.z>20.3f)return true;
            z=19.495f;
        }else if(target=="TorA22"||target=="TorB22"||target=="Schaltwerk121"){
            if(stair22||records22!=7||at.z<=38.985f||at.z>=40.912f)return true;
            z=38.897f;
        }else return true;
        stepTarget26=target;stepHit26=hit;stepAge26=0;
        stepFrom26=at.z;stepEnd26=z;
        stepDuration26=.176f+Mathf.Abs(z-at.z)/1.572f;
        dash26=0;target="";
        if(running)Debug.Log("FB26 step start "+stepTarget26+" "+stepFrom26+" to "+stepEnd26);
        return false;
    }
    void StepClear26(float dt){
        float t=stepAge26+=dt;
        float u=Ease24(t,0,stepDuration26);
        var p=transform.position;
        float offset=Mathf.Lerp(stepFrom26,stepEnd26,u)-p.z;
        float dz=Mathf.Clamp(offset,-2.16f*dt,2.16f*dt);
        motor.Move(new V(0,-3*dt,dz));
        Step24(dt,transform.position-p);
        var r=Quaternion.LookRotation(stepHit26.point-eye).eulerAngles;
        yaw=Mathf.MoveTowardsAngle(yaw,r.y,dt*103);
        pitch=Mathf.Clamp(Mathf.MoveTowardsAngle(pitch,Mathf.DeltaAngle(0,r.x),dt*111),-82,82);
        Look();
        if(t<stepDuration26)return;
        string key=stepTarget26;
        stepTarget26=null;
        if(Mathf.Abs(transform.position.z-stepEnd26)>.021f||!stepHit26.collider||!stepHit26.collider.enabled){
            QueueWords19("Hier ist zu wenig Platz. Ich muss von der Seite heran.",3.1f);
            if(running)Debug.Log("FB26 step stopped "+key);
            return;
        }
        if(running)Debug.Log("FB26 step clear "+key+" "+transform.position+" moved="+Mathf.Abs(transform.position.z-stepFrom26));
        target=key;RequestStand();AimReach26(stepHit26);Use(stepHit26.collider);
    }
}
