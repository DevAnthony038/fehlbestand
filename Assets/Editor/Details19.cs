using UnityEngine;
using UnityEditor;
using U=UnityEngine.Object;
using V=UnityEngine.Vector3;

public static partial class Production19 {
 static Material Marking(string name,int type,float coverage){
  string path=art+"Materials/"+name+".mat";var m=AssetDatabase.LoadAssetAtPath<Material>(path);
  if(!m){m=new Material(Asset<Shader>(art+"Spuren.shader"));AssetDatabase.CreateAsset(m,path);}
  m.SetFloat("_Type",type);m.SetFloat("_Alpha",coverage);
  m.SetTexture("_Layer",Asset<Texture2D>(art+"Textures/Wood035_Color.jpg"));
  m.SetTexture("_Marks",Asset<Texture2D>(art+"Textures/PaintedMetal006_Color.jpg"));
  stock[name]=m;EditorUtility.SetDirty(m);return m;
 }
 static Transform Mark(Transform parent,string name,V p,float w,float h,float yaw=0,float tilt=90){
  var o=GameObject.CreatePrimitive(PrimitiveType.Quad);
  U.DestroyImmediate(o.GetComponent<MeshCollider>());
  o.name=name;
  var t=o.transform;t.SetParent(parent,false);t.localPosition=p;t.localScale=P(w,h,1);
  t.localRotation=Quaternion.Euler(tilt,yaw,0);
  o.GetComponent<MeshRenderer>().sharedMaterial=stock[name];
  return t;
 }
 static void Traces(){
  Marking("Dunkel",0,.49f);Marking("Abdruck",0,.78f);Marking("Leck",1,.71f);Marking("Rostrand",2,.82f);
  Marking("Abrieb",3,.57f);Marking("Feucht",4,.82f);
 }
 static void Clock19(Transform parent,V pos,float yaw){
  var clock=Model(parent,"Amtsuhr",pos,yaw);
  for(int j=1;j<=12;j++){
   var a=j*Mathf.PI/6;
   Sign(clock,j.ToString(),P(-.12f*Mathf.Sin(a),.12f*Mathf.Cos(a),.073f),180,.023f,.047f,"281C11");
  }
  Sign(clock,"BAU 17",P(0,-.055f,.073f),180,.013f,.064f,"443126");
 }
 static void OnDesk(Transform root){
  Model(root,"Leuchtenkabel",P(1.015f,.977f,-.104f));
  Model(root,"Steckdose",P(.925f,1.102f,-.715f));
  Model(root,"Aufputzrohr",P(.925f,.519f,-.715f)).localScale=P(1,.532f,1);
  Model(root,"Abzweig",P(.925f,.481f,-.715f));
  Model(root,"Stempelkissen",P(1.036f,.959f,.281f),-21);
  Model(root,"Emailletasse",P(.976f,.959f,.144f),118);
  Model(root,"Umschlag",P(.521f,.959f,-.212f),-9);
  Model(root,"Buendel",P(-.524f,.959f,-.222f),8);
  Model(root,"Umschlag",P(-.185f,.959f,-.15f),17);
  Model(root,"Umschlag",P(.318f,.001f,.945f),-22);
  Model(root,"Umschlag",P(-.62f,.001f,.687f),-63);
  Mark(root,"Dunkel",P(0,.002f,0),3.29f,1.92f);
  for(int i=-1;i<=1;i+=2)for(int j=-1;j<=1;j+=2){
    Mark(root,"Abdruck",P(i*1.033f,.003f,j*.454f),.297f,.28f);
    Mark(root,"Abdruck",P(-1.39f+i*.29f,.003f,.91f+j*.013f),.172f,.159f);
  }
  Mark(root,"Dunkel",P(-1.39f,.002f,.91f),.87f,.848f,42);
  Mark(root,"Abrieb",P(-.823f,.002f,1.071f),1.46f,.474f,43);
  Mark(root,"Feucht",P(.811f,.96f,-.127f),.26f,.248f);
  Mark(root,"Abdruck",P(1.015f,.96f,-.046f),.314f,.314f);
  Mark(root,"Dunkel",P(0,.96f,.239f),2.35f,.628f);
  Mark(root,"Feucht",P(-.43f,.96f,.497f),.142f,.122f);
  Mark(root,"Leck",P(1.555f,1.927f,-.716f),.78f,2.095f,0,0);
  Mark(root,"Leck",P(-1.489f,1.869f,-.716f),.574f,2.221f,0,0);
  Clock19(root,P(-1.563f,2.144f,-.717f),0);
 }
 static void AtShelf(Transform shelf){
  var t=Node("Schiene mit Konsolen",null,P(16.899f,-3,15.066f),-90);
  Model(t,"Wandschiene",V.zero);
  Model(shelf,"Gleitlager",P(16.539f,-3,14.15f),-90);
  Mark(shelf,"Abdruck",P(16.53f,-2.998f,14.15f),1.184f,2.305f);
  Mark(t,"Abrieb",P(0,.001f,.486f),3.776f,.298f);
  Mark(t,"Dunkel",P(0,2.696f,.002f),3.719f,.461f,0,0);
 }
}
