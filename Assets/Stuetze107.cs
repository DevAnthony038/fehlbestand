using UnityEngine;
using V=UnityEngine.Vector3;
using Q=UnityEngine.Quaternion;

public partial class Survey {
    // Angles for the Scout64 digit pivots when the heel of the palm carries the weight.
    static readonly float[] flat107={1.8f,-2.3f,-3.15f,.56f,-18.6f};
    float ground107;
    V Plant107(V shoulders,float release){
        V seat=new V(-.204f,0,.285f);
        if(Physics.Raycast(transform.TransformPoint(seat+V.up*.21f),V.down,out var hit,.42f,~0,QueryTriggerInteraction.Ignore))
            ground107=transform.InverseTransformPoint(hit.point).y;
        float plant=TakeLamp27(wake,1.74f,2.64f);
        float load=TakeLamp27(wake,2.36f,3.12f);
        float lift=TakeLamp27(wake,3.78f,4.31f);
        seat+=new V(-.037f,.051f,-.072f)*(1-plant)+V.up*(ground107+.03855f);
        var palm=V.Lerp(seat,shoulders+new V(-.228f,-.34f,.083f),release)+V.up*(.099f*lift*(1-release));
        var pose=Q.Euler(4-12*(1-plant)+18*release,9+15*release,-17*(1-plant)-35*release);
        wakeLeft27.gameObject.SetActive(true);
        wakeLeft27.SetLocalPositionAndRotation(palm,pose);
        for(int i=0;i<5;i++){
            float spread=1-TakeLamp27(wake,2.32f+i*.068f,2.79f+i*.07f);
            float curl=TakeLamp27(wake,3.85f+i*.033f,4.42f+i*.044f);
            float fold=flat107[i]-(8+i)*spread+(i==4?16:23+4*i)*curl;
            float yaw=i==4?-10*load+11*curl:(1.5f-i)*(1+4*load-4*curl);
            wakeLeft27.GetChild(i).localRotation=Q.Euler(fold,yaw,0);
        }
        // Seat the gathered cuff behind the wrist. Its fabric is thicker than the palm.
        return palm+pose*new V(0,(.033f+.021f*TakeLamp27(wake,3.24f,3.64f))*(1-release),-.021f);
    }
    V contact107;
    float minimum107=999,at107;
    void CheckFabric107(){
        DrawHands19(1/60f);
        var m=cuff25[0].localToWorldMatrix;
        float floor=transform.position.y+ground107;
        foreach(V v in cuff25[0].GetComponent<MeshFilter>().sharedMesh.vertices){
            float y=m.MultiplyPoint3x4(v).y-floor;
            if(y<minimum107){minimum107=y;at107=wake;}
        }
    }
    void FloorTest107(bool rising){
        var p=wakeLeft27.position;
        if(rising)Expect61(V.Distance(contact107,p)<.002f,"palm stays planted through rise");
        contact107=p;
        float floor=transform.TransformPoint(V.up*ground107).y;
        float clearance(Transform part){
            Mesh m=part.GetComponent<MeshFilter>().sharedMesh;
            var verts=m.vertices;
            float y=999;
            foreach(int n in m.triangles)y=Mathf.Min(y,part.TransformPoint(verts[n]).y-floor);
            return y*1000;
        }
        float heel=clearance(wakeLeft27),lo=999,hi=-999;
        for(int i=0;i<5;i++){
            float h=clearance(wakeLeft27.GetChild(i));
            lo=Mathf.Min(lo,h);hi=Mathf.Max(hi,h);
            Debug.Log("FB107 digit "+i+" clearance mm "+h);
        }
        Debug.Log($"FB107 palm {heel} cuff {clearance(cuff25[0])} mm floor {floor} lift {cam.transform.localPosition.y}");
        Expect61(heel>=-.1f&&heel<=2&&lo>=-.1f&&hi<4.5f,"planted palm and five fingers");
    }
}