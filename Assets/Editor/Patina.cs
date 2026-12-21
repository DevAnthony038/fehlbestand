using UnityEngine;
using UnityEditor;
using System.Collections.Generic;
using V=UnityEngine.Vector3;

public static partial class Construct {
 static void Face(string mat,V p,float yaw,float w,float h){
  var o=GameObject.CreatePrimitive(PrimitiveType.Quad);
  Object.DestroyImmediate(o.GetComponent<Collider>());
  o.name=mat;o.transform.SetParent(root);o.transform.position=p;o.transform.localScale=P(w,h,1);o.transform.rotation=Quaternion.Euler(0,yaw,0);
  o.GetComponent<Renderer>().sharedMaterial=mats[mat];
 }
 static void Plaque(string mat,V p,float yaw){
  Quaternion q=Quaternion.Euler(0,yaw,0);
  var trim=B("Zinc",p.x,p.y,p.z,.97f,.272f,.048f);trim.rotation=q;
  Face(mat,p-q*V.forward*.026f,yaw,.94f,.244f);
  for(int i=-1;i<=1;i+=2)for(int j=-1;j<=1;j+=2){
   V a=p+q*P(.438f*i,.094f*j,-.027f);
   Tube("Brass",a,a-q*V.forward*.008f,.016f);
  }
 }
 // A low cast relief assembled from individually ridged facets. The broken tip is asymmetric.
 static void Relief(bool meshOnly=false){
  List<V> pts=new();List<int> tris=new();
  void Tri(V a,V b,V c){
   if(V.Cross(b-a,c-a).z>0)(b,c)=(c,b);
   foreach(V p in new[]{a,b,c}){tris.Add(pts.Count);pts.Add(p);}
  }
  void Facet(float side,float depth,params float[] path){
   var loop=new List<V>();V center=V.zero;
   for(int i=0;i<path.Length;i+=2){
    V p=P(side*path[i],path[i+1],-depth);loop.Add(p);center+=p;
   }
   center=center/loop.Count-V.forward*(.008f+.07f*depth);
   for(int i=0;i<loop.Count;i++){
    V a=loop[i],b=loop[(i+1)%loop.Count],r=a+V.forward*depth,t=b+V.forward*depth;
    Tri(center,a,b);Tri(a,b,t);Tri(t,r,a);
   }
  }
  foreach(int s in new[]{-1,1}){
   // Cast wings. The reference has five overlapping courses and a two-tier fan at the shoulder.
   Facet(s,.022f,.05f,.236f,.394f,.333f,1.32f,.326f,1.16f,-.161f,.426f,-.17f,.128f,-.274f);
   float[] span={1.51f,1.466f,1.398f,1.301f,1.176f};
   for(int j=0;j<5;j++){
    float y=.342f-.104f*j,x=span[j];
    float taper=.024f*j;
    float missing=s>0&&j==2?.09f:0;
    Facet(s,.045f-.003f*j,.332f,y,x-missing,y-taper,x-.009f-missing,y-.048f-taper,x-.039f-missing,y-.084f,x-.091f-missing,y-.101f-taper,.317f,y-.101f);
   }
   for(int row=0;row<2;row++){
    for(int j=0;j<7;j++){
     float u=j/7f,v=(j+1)/7f;
     V Fan(float a,float k)=>P(.155f+.116f*a+.51f*k*Mathf.Sin(1.48f*a),.233f-.509f*k*Mathf.Cos(1.56f*a),0);
     float reach=row==0?1:.64f;
     V a=Fan(u,.09f),b=Fan(v,.09f),c=Fan(v,reach-.049f),d=Fan((u+v)*.5f,reach),e=Fan(u,reach-.024f);
     Facet(s,.053f+.016f*row,a.x,a.y,b.x,b.y,c.x,c.y,d.x,d.y,e.x,e.y);
    }
   }
   Facet(s,.075f,.002f,.328f,.18f,.18f,.202f,-.274f,.128f,-.397f,.015f,-.364f);
   for(int i=0;i<3;i++){
    float x=i*.061f,y=-.345f+.036f*i;
    Facet(s,.087f,x,.12f,x+.052f,.192f,x+.077f,y+.043f,x+.034f,y-.052f,x,y);
   }
  }
  Facet(1,.096f,-.139f,.183f,-.057f,.434f,.006f,.524f,.086f,.49f,.118f,.31f,.19f,.19f,.008f,.052f);
  Facet(1,.104f,-.158f,.468f,-.132f,.512f,-.076f,.534f,.035f,.531f,.08f,.511f,.072f,.439f,-.034f,.412f,-.133f,.444f);
  Facet(1,.111f,-.155f,.486f,-.069f,.468f,-.101f,.443f,-.136f,.441f,-.151f,.416f,-.161f,.446f);
  for(int j=0;j<4;j++){
   float y=.292f-j*.119f;
   Facet(1,.107f,-.056f,y,.001f,y+.055f,.054f,y,.001f,y-.099f);
  }
  var mesh=AssetDatabase.LoadAssetAtPath<Mesh>("Assets/Remnant.asset");
  if(!mesh){mesh=new Mesh();AssetDatabase.CreateAsset(mesh,"Assets/Remnant.asset");}
  mesh.Clear();mesh.SetVertices(pts);mesh.SetTriangles(tris,0);mesh.RecalculateNormals();
  var creases=new List<Vector2>();
  for(int i=0;i<pts.Count;i++){
   bool ridge=i%9<3;
   creases.Add(new Vector2(ridge?(i%9==0?1:0):0,0));
  }
  mesh.SetUVs(1,creases);
  mesh.SetUVs(0,pts.ConvertAll(v=>new Vector2(v.x*.34f+.5f,v.y*.72f+.5f)));EditorUtility.SetDirty(mesh);
  if(meshOnly)return;
  var obj=Group("1943 / damaged wall casting").gameObject;
  obj.AddComponent<MeshFilter>().sharedMesh=mesh;obj.AddComponent<MeshRenderer>().sharedMaterial=mats["Casting"];
  obj.transform.position=P(0,1.72f,22.882f);
 }
 static void Atmosphere(){
  Relief();Group("Enamel and water damage");
  Tube("Ink",P(-.054f,2.211f,22.758f),P(-.054f,2.211f,22.78f),.022f);
  B("Ink",0,1.62f,22.81f,2.76f,1.29f,.22f,true,"Casting").GetComponent<Renderer>().enabled=false;
  foreach(int side in new[]{-1,1}){
   foreach(float x in new[]{.867f}){
    Tube("Graphite",P(side*x,2.013f,22.817f),P(side*x,2.013f,22.88f),.039f);
    Tube("Bronze",P(side*x,2.013f,22.816f),P(side*x,2.013f,22.819f),.022f);
   }
   B("Bronze",side*.427f,1.836f,22.862f,.063f,.091f,.059f);
  }
  Face("Mineral1",P(-.54f,1.324f,22.891f),0,1.86f,1.65f);
  Face("Mineral0",P(-1.892f,1.39f,3.98f),-90,.43f,2.69f);
  Face("Mineral1",P(1.893f,1.49f,3.22f),90,1.86f,2.92f);
  Face("Mineral0",P(-1.892f,1.11f,10.43f),-90,1.31f,2.17f);
  // Porcelain carriers, dark junction covers and two runs of steel conduit.
  for(int j=0;j<2;j++){
   float y=2.24f+.113f*j;
   Tube("Graphite",P(1.815f,y,.19f),P(1.815f,y,3.89f),.039f);
   Tube("Graphite",P(1.815f,1.22f,3.73f+j*.14f),P(1.815f,y,3.73f+j*.14f),.039f);
   for(int i=0;i<4;i++){
    float z=.45f+i*.935f;
    Tube("Paper",P(1.862f,y,z),P(1.901f,y,z),.106f);
    Tube("Bronze",P(1.796f,y,z),P(1.866f,y,z),.054f);
   }
  }
  B("Wood",1.866f,1.43f,3.81f,.068f,.71f,.54f,true,"Fuseboard");
  B("Graphite",1.782f,1.5f,3.81f,.114f,.433f,.411f,true,"Fuseboard");
  for(int j=0;j<2;j++)for(int i=0;i<3;i++){
   float y=1.42f+.174f*j,z=3.68f+.13f*i;
   Tube("Bronze",P(1.719f,y,z),P(1.752f,y,z),.12f);
   Tube("Paper",P(1.657f,y,z),P(1.723f,y,z),.093f);
   Tube("Ink",P(1.651f,y,z),P(1.658f,y,z),.038f);
  }
  Tube("Bronze",P(1.829f,1.19f,3.81f),P(1.78f,1.19f,3.81f),.178f);
  Tube("Paper",P(1.78f,1.19f,3.81f),P(1.744f,1.19f,3.81f),.144f);
  B("Ink",1.735f,1.19f,3.81f,.024f,.085f,.08f,true,"Toggle");
  game.toggle=B("Graphite",1.687f,1.19f,3.81f,.116f,.044f,.047f,true,"Toggle");
  Label("BAU  17    /    1943",1.874f,1.85f,2.76f,90,.126f,"433F34");
  Label("LUFTZUFUHR",1.871f,1.51f,9.78f,90,.113f,"484237");

  Plaque("WatchPlate",P(-1.862f,1.75f,6.53f),-90);
  Plaque("StoresPlate",P(1.862f,1.71f,6.52f),90);
  Plaque("ExitPlate",P(0,1.67f,.21f),180);
  Face("Seep1",P(-1.895f,1.61f,8.74f),-90,2.7f,2.75f);
  Face("Seep0",P(1.895f,1.85f,15.92f),90,3.54f,2.29f);
  Face("Seep2",P(.71f,1.55f,22.894f),0,2.07f,2.89f);
  Face("Seep1",P(-6.3f,1.52f,7.694f),0,1.37f,2.95f);
  Face("Seep0",P(5.96f,1.52f,14.693f),0,1.98f,2.95f);
  Face("Seep2",P(15.1f,-1.47f,20.813f),0,3.26f,2.91f);
  for(int i=0;i<3;i++){
   Tube("Zinc",P(-1.819f,2.31f+i*.056f,6.07f),P(-1.819f,2.31f+i*.056f,11.02f),.027f);
   Tube("Zinc",P(-1.819f,1.12f,10.88f+i*.06f),P(-1.819f,2.31f+i*.056f,10.88f+i*.06f),.027f);
  }
  for(int i=0;i<5;i++)B("Graphite",-1.838f,2.367f,6.12f+i*1.14f,.104f,.174f,.039f);
  B("Graphite",-1.82f,1.23f,10.91f,.156f,.44f,.42f);
  B("Zinc",-1.738f,1.23f,10.91f,.021f,.404f,.382f);
  Label("1943",-1.714f,1.24f,10.91f,-90,.073f,"29281F");
  Group("Isolated title set");
  B("Floor",40,-.12f,4,5,.24f,9);B("Plank",40,3.12f,4,5,.24f,9);
  B("Lime",40,1.5f,7.52f,5,3,.24f);
  Face("Seep2",P(40.61f,1.5f,7.39f),0,3.47f,3);
  foreach(int s in new[]{-1,1}){
   B("Slag",40+s*2.35f,1.5f,4,.26f,3,8);
   B("Graphite",40+s*.966f,1.25f,7.2f,.17f,2.5f,.39f);
   B("Plank",40+s*1.94f,1.5f,4.4f,.63f,3,.57f);
   Tube("Iron",P(40+s*1.35f,2.63f,0),P(40+s*1.35f,2.63f,7.39f),.21f);
   for(int k=0;k<4;k++)Tube("Bronze",P(40+s*1.35f,2.63f,k*2),P(40+s*1.35f,2.63f,k*2+.09f),.25f);
   Tube("Rust",P(40+s*1.28f,0,6.9f),P(40+s*1.28f,2.62f,6.9f),.112f);
  }
  B("Graphite",40,2.43f,7.2f,2,.19f,.43f);
  B("HatchSteel",40,1.17f,7.26f,1.75f,2.34f,.16f);
  for(int i=0;i<3;i++){
   B("Graphite",40,.24f+i*.9f,7.15f,1.74f,.067f,.065f);
   B("Bronze",40.84f,.24f+i*.9f,7.07f,.084f,.22f,.084f,false,"",true);
  }
  B("Ochre",40,1.59f,7.151f,.68f,.212f,.024f);
  Label("GESPERRT",40,1.59f,7.13f,0,.078f,"34271F",.57f);
  Tube("Brass",P(39.43f,.87f,7.047f),P(39.43f,1.33f,7.047f),.055f);
  Lamp(40,2.72f,6.37f);
 }
}
