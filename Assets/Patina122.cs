using UnityEngine;
using V=UnityEngine.Vector3;

public partial class Survey {
    bool settled122;
    void Patina122(){
        if(settled122)return;
        var pivot=new V(.008f,.11f,.015f);
        var neck=new V(.069f,.546f,.067f);
        var slump=Quaternion.Euler(0,0,22);
        var lean=Quaternion.Euler(-17,9,-9);
        // Keep both boots planted. The shoulders settle against the left return, clear of the cabinet.
        foreach(string name in new[]{"Nachhall66-Feldanzug","Nachhall66-Gebeine"}){
            var cast=aged79.Find(name).GetComponent<MeshFilter>().mesh;
            var points=cast.vertices;
            for(int i=0;i<points.Length;i++){
                var p=points[i];
                if(name=="Nachhall66-Gebeine"&&p.y>.49f)p=neck+lean*(p-neck)+new V(.004f,-.009f,-.01f);
                float weight=Ease24(p.y,.12f,.4f)*Ease24(p.z,-.45f,-.13f);
                points[i]=V.Lerp(p,pivot+slump*(p-pivot),weight);
            }
            cast.vertices=points;cast.RecalculateNormals();cast.RecalculateBounds();
        }
        aged79.position=new V(19.875f,5.028f,40.193f);
        Werk61.Lime122(aged79);
        settled122=true;
    }
}
static partial class Werk61 {
    public static void Lime122(Transform scene){
        var holder=Part(scene,"Abplatzungen");
        holder.SetPositionAndRotation(new V(20.85f,5.029f,40.61f),Quaternion.identity);
        var rng=new System.Random(1903);
        float R()=> (float)rng.NextDouble();
        var v=new System.Collections.Generic.List<V>();
        var t=new System.Collections.Generic.List<int>();
        // Loose chips below the damp seam and smaller fragments scattered around the boots.
        for(int k=0;k<280;k++){
            float z=R(),x=R();
            var centre=new V((x-.5f)*2.65f,0,-.013f-z*z*1.72f);
            float r=.004f+R()*R()*.044f;
            int first=v.Count;
            v.Add(centre+V.up*r*(.1f+.19f*R()));
            for(int j=0;j<5;j++){
                float angle=(j+.26f*R())*1.256637f;
                v.Add(centre+new V(Mathf.Cos(angle),0,Mathf.Sin(angle)*.67f)*r*(.43f+R()));
                t.Add(first);t.Add(first+(j+1)%5+1);t.Add(first+j+1);
            }
        }
        Finish(holder,Felt,v,t);
    }
}
