using System.Collections;
using UnityEngine;
using V=UnityEngine.Vector3;
using P=UnityEngine.Vector2;

public partial class Survey {
    IEnumerator CheckLift88(){
        yield return null;
        Load19();
        Expect61(ride==1&&records22==7&&Evidence85,"upper checkpoint with evidence");
        void WalkTo(float z){
            for(int i=0;i<240&&Mathf.Abs(transform.position.z-z)>.09f;i++){
                var d=transform.InverseTransformDirection(V.forward*Mathf.Sign(z-transform.position.z));
                Control(1/60f,new P(d.x,d.z),P.zero,false,false);
            }
            Expect61(Mathf.Abs(transform.position.z-z)<.1f,"walk through open gate to "+z);
        }
        void Travel(bool down){
            Face85(call25.position);
            Expect61(target=="Ascent"&&Prompt()!="","ride button available");
            Select61("Ascent");
            Expect61(ascending&&descending25==down,"start direction");
            for(int i=0;i<500&&ascending;i++){
                Control(1/60f,P.zero,P.zero,false,false);
                ExpectFloor();
            }
            Expect61(!ascending&&ride==(down?0:1)&&Mathf.Abs(transform.position.y-(down?-3:5))<.09f,"arrived at requested floor");
            Expect61(gateStop25[0].enabled!=down&&gateStop25[1].enabled==down,"correct gate open");
        }
        void ExpectFloor(){if(Mathf.Abs(transform.position.y-(car.position.y-3))>.10f)throw new System.Exception("controller detached from lift floor "+transform.position+" / "+car.position);}
        Arrive61(new V(20.85f,5.015f,29.4f),new V(20.85f,6.6f,27.55f));
        WalkTo(27.55f);Travel(true);Capture61("unten");WalkTo(25.95f);
        Expect61(Save19()&&Read19() is {upper:false,upperRecords:7},"save lower with upper evidence");
        Load19();
        Expect61(ride==0&&records22==7&&Evidence85&&Mathf.Abs(transform.position.y+3)<.09f,"reload lower retains evidence");
        WalkTo(27.55f);Travel(false);Capture61("oben");WalkTo(29.4f);
        Expect61(Save19()&&Read19() is {upper:true,upperRecords:7},"save upper after return");
        Load19();Expect61(ride==1&&records22==7&&Evidence85,"reload upper after repeat trip");
    }
}