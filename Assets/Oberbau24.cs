using UnityEngine;
using V=UnityEngine.Vector3;

public partial class Survey {
    public Transform[] drawers24=new Transform[6];
    public Transform binding24,folio24,falseHandle24,exitHandle24;
    sealed partial class Stand19 { public int drawers; }
    int openMask24;
    float book24,gate24,drawerDelay26;
    bool entering24,drawerBusy24;
    V oldEye24;
    Quaternion oldLook24;
    bool GateMoving24=>(stair22||entering24)&&gate24<1;
    static float Ease24(float x,float a,float b)=>Mathf.SmoothStep(0,1,Mathf.InverseLerp(a,b,x));
    void SetGate24(bool watch,float t){
        var leaf=watch?false22:exit22;var handle=watch?falseHandle24:exitHandle24;
        if(!leaf||!handle)return;
        var side=watch?-1:1;
        handle.localRotation=Quaternion.Euler(0,0,!watch&&stair22?-92:(watch?180:0)+side*49*Ease24(t,0,.25f));
        // The stairs rise immediately behind B. Both leaves open out into the vestibule.
        var pivot=new V(1.308f*side,0,-.147f);
        float angle=87*Ease24(t,.19f,.963f)+1.2f*Mathf.Sin(Mathf.PI*Ease24(t,.828f,1));
        var rotation=Quaternion.Euler(0,-side*angle,0);
        leaf.localRotation=rotation;
        leaf.localPosition=pivot+rotation*(new V(side*.708f,0,-.024f)-pivot);
        leaf.gameObject.SetActive(true);
    }
    void Fit24(bool fromSave){
        book24=0;
        if(!fromSave)openMask24=0;
        ResetBooks26(fromSave);
        if(!exit22)return;
        gate24=stair22?1:0;entering24=false;
        SetGate24(true,0);SetGate24(false,gate24);
        drawerDelay26=0;SeatDrawers24(1);
    }
    bool Unlatched24(int i)=>(openMask24&(1<<i))!=0;
    void SeatDrawers24(float dt){
        if(drawerDelay26>0){drawerDelay26=Mathf.Max(0,drawerDelay26-dt);return;}
        drawerBusy24=false;
        for(int i=0;i<drawers24.Length;i++){
            var slide=drawers24[i];if(!slide)continue;
            var at=slide.localPosition;
            float z=(i<3?4.444f:8.444f)-(Unlatched24(i)?(i==4?.528f:.385f):0);
            if(at.z==z)continue;
            at.z=Mathf.MoveTowards(at.z,z,dt*(i==4?1.11f:.844f));
            slide.localPosition=at;
            drawerBusy24|=at.z!=z;
        }
    }
    bool ClearDrawer24(int index){
        var p=drawers24[index].InverseTransformPoint(transform.position);
        if(Mathf.Abs(p.x)>.625f||p.z<(index==4?-.939f:-.83f))return true;
        QueueWords19("Zum Aufziehen brauche ich einen Schritt Platz.",2);return false;
    }
    void ToggleDrawer24(int i){
        if(drawerBusy24||!Unlatched24(i)&&!ClearDrawer24(i))return;
        StartReach26(i==4?"Auszug22":"Lade24"+i,drawers24[i],new V(0,-.024f,-.161f),.813f);
        drawerDelay26=.176f;Foley26("Lade",drawers24[i].position);
        openMask24^=1<<i;
        drawerBusy24=true;
        if(Unlatched24(i)&&i!=4)QueueWords19(new[]{
            "Die Umschläge sind leer. Alle Marken sind fort.",
            "Auf jedem Blatt steht »unbelegt«.",
            "Kohlepapier. Die Namen sind noch zu lesen.",
            "Eingegangen, geprüft, abgelegt. Immer dieselbe Hand.",
            "","Am Brett fehlt der Schlüssel zur Hofstiege."
        }[i],3);
    }
    void MoveUpper24(float dt){
        if(page=="Pause"||page=="Settings"||!exit22)return;
        if(drawerBusy24)SeatDrawers24(dt);
        BookTick26(dt);
        if((entering24||stair22)&&gate24<1){
            float oldGate=gate24;
            gate24=Mathf.Min(1,gate24+dt/(entering24?1.32f:2.08f));
            if(oldGate<.20f&&gate24>=.20f)Foley26("Last",exitHandle24.position,.52f);
            if(oldGate<.94f&&gate24>=.94f)Sound(2,entering24?false22.position:exit22.position);
            SetGate24(entering24,gate24);
            if(gate24==1&&!entering24)RequestStand();
        }
    }

}
