using System;
using System.Linq;
using UnityEngine;
using V=UnityEngine.Vector3;

public static partial class Production19 {
    // Only change props over actual horizontal triangles. This also works for rotated racks
    // and preserves the local pivot used by the moving numbered bands.
    public static void Auflagen63()=>Pass29(()=>{
        var live=inherited.Where(r=>r.gameObject.activeInHierarchy && r.enabled).ToArray();
        var supports=live.Where(r=>r.name is "Regal" or "Spindrahmen" or "Schieberegal").ToList();
        var props=live.Where(r=>r.name.StartsWith("Buch_")||r.name.StartsWith("Kiste_")||
                    r.name.StartsWith("Mappe")||r.name is "Archivkarton" or "Buendel" or "Umschlag" or "PaulsDecke")
                      .OrderBy(r=>r.bounds.min.y).ToArray();
        int hits=0,books=0;
        foreach(var prop in props){
            V p=prop.bounds.center;p.y=prop.bounds.min.y;
            float top=float.NegativeInfinity;
            Renderer support=null;
            foreach(var r in supports){
                var b=r.bounds;
                if(p.x<b.min.x||p.x>b.max.x||p.z<b.min.z||p.z>b.max.z||p.y<b.min.y-.02f||p.y>b.max.y+.08f)continue;
                // Rack centre runs down the gap between two wooden boards. Sample one plank.
                var sample=p;
                if(r.name=="Regal")sample+=r.transform.right*.048f;
                if(r.name=="Buendel"&&Mathf.Abs(b.max.y-p.y)<.075f){
                    if(b.max.y>top){top=b.max.y;support=r;}
                    continue;
                }
                var mesh=r.GetComponent<MeshFilter>().sharedMesh;
                var verts=mesh.vertices;var ix=mesh.triangles;
                var world=r.transform.localToWorldMatrix;
                for(int j=0;j<verts.Length;j++)verts[j]=world.MultiplyPoint3x4(verts[j]);
                for(int j=0;j<ix.Length;j+=3){
                    V a=verts[ix[j]],u=verts[ix[j+1]]-a,v=verts[ix[j+2]]-a,q=sample-a;
                    if(Mathf.Abs(u.y)+Mathf.Abs(v.y)>.002f||q.y<-.014f||q.y>.072f||a.y<=top)continue;
                    float det=u.x*v.z-u.z*v.x;
                    if(det>=-1e-7f)continue;
                    float k=(q.x*v.z-q.z*v.x)/det,l=(q.z*u.x-q.x*u.z)/det;
                    if(k<0||l<0||k+l>1)continue;
                    top=a.y+k*u.y+l*v.y;support=r;
                }
            }
            if(!support)continue;
            float gap=p.y-top;
            prop.transform.position-=V.up*gap;
            if(Mathf.Abs(prop.bounds.min.y-top)>.0001f)throw new InvalidOperationException("Contact "+prop.name);
            if(prop.name.StartsWith("Buch_"))books++;
            if(prop.name.StartsWith("Buch_")||prop.name=="Buendel")supports.Add(prop);
            hits++;
            Debug.Log($"CONTACT63 {prop.name} {p} on {support.name} gap {gap*1000:F2}mm");
        }
        if(hits<113||books!=12)throw new InvalidOperationException("Insufficient shelf contacts "+hits+" books "+books);
        Debug.Log($"CONTACT63 OK {hits}");
    });
}