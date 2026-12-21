using UnityEngine;
using UnityEditor;
using System.Collections.Generic;
using V=UnityEngine.Vector3;

public static partial class Construct{
 static void Leak(){
  Group("Intake / failed pipe gasket");
  const float x=-1.47f,z=8.32f;
  Tube("Bronze",P(x,2.77f,z-.06f),P(x,2.77f,z+.06f),.265f);
  B("Rust",x,2.622f,z,.062f,.068f,.061f,false,"",true);
  Tube("Water",P(x,2.593f,z),P(x,2.577f,z),.022f);
  for(int j=0;j<2;j++)Tube("Iron",P(x,2.77f,z-.074f+j*.14f),P(x,2.77f,z-.064f+j*.14f),.277f);
  Mesh lathe=AssetDatabase.LoadAssetAtPath<Mesh>("Assets/Pail.asset");
  if(!lathe){lathe=new Mesh();AssetDatabase.CreateAsset(lathe,"Assets/Pail.asset");}
  List<V> points=new();List<int> faces=new();List<Vector2> map=new();
  float[] ys={.013f,.02f,.045f,.055f,.065f,.304f,.312f,.321f,.333f,.349f,.353f,.34f,.158f};
  float[] radii={.126f,.136f,.133f,.139f,.137f,.178f,.184f,.18f,.18f,.19f,.174f,.171f,.14f};
  for(int j=0;j<ys.Length;j++){
   for(int i=0;i<=40;i++){
    float a=i*Mathf.PI/20f;float r=radii[j]*(1-.062f*Mathf.Pow(Mathf.Max(0,Mathf.Cos(a-.7f)),46));
    points.Add(P(r*Mathf.Cos(a),ys[j],r*Mathf.Sin(a)));map.Add(new Vector2(i/40f,ys[j]*2.7f));
    if(i>0&&j>0){int k=points.Count-1;faces.AddRange(new[]{k-42,k-1,k,k-42,k,k-41});}
   }
  }
  lathe.Clear();lathe.SetVertices(points);lathe.SetUVs(0,map);lathe.SetTriangles(faces,0);lathe.RecalculateNormals();lathe.RecalculateBounds();EditorUtility.SetDirty(lathe);
  var p=new GameObject("Zinc bucket");p.transform.SetParent(root);p.transform.position=P(x,0,z);
  p.AddComponent<MeshFilter>().sharedMesh=lathe;p.AddComponent<MeshRenderer>().sharedMaterial=mats["Zinc"];
  V Bail(float a)=>P(x+.185f*Mathf.Sin(a),.292f-.153f*Mathf.Sin(a),z+.188f*Mathf.Cos(a));
  for(int i=0;i<18;i++)Tube("Iron",Bail(Mathf.PI*i/18),Bail(Mathf.PI*(i+1)/18),.011f);
  foreach(int i in new[]{-1,1})Tube("Bronze",P(x,.292f,z+.17f*i),P(x,.292f,z+.207f*i),.037f);
  B("Ink",x,.178f,z,.296f,.016f,.296f,false,"",true);
  B("Water",x,.187f,z,.283f,.003f,.283f,false,"",true);
  game.drop=B("Milk",x,2.57f,z,.012f,.056f,.012f,false,"Condensation",true);
  game.ripple=Group("Impact ripples");
  for(int i=0;i<22;i++){
   float a=2*Mathf.PI*i/22,b=2*Mathf.PI*(i+1)/22;
   Tube("Paper",P(Mathf.Cos(a),0,Mathf.Sin(a)),P(Mathf.Cos(b),0,Mathf.Sin(b)),.024f);
  }
  game.ripple.position=P(x,.19f,z);game.ripple.localScale=V.zero;
 }
}
