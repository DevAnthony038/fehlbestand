using UnityEngine;
using UnityEditor;
using V=UnityEngine.Vector3;

public static partial class Production19 {
 static Transform Printed(Transform parent,string text,V p,float size,float width,string hex="372C21",bool fraktur=false){
   var t=Sign(parent,text,p,0,size,width,hex);
   t.localRotation=Quaternion.Euler(90,0,0);
   if(fraktur){
    var m=t.GetComponent<TextMesh>();m.font=game.blackletter;m.fontSize=108;m.characterSize*=.765f;
    var r=t.GetComponent<MeshRenderer>();r.sharedMaterial=game.frakturInk;
    m.characterSize*=Mathf.Min(1,width/Mathf.Max(.001f,r.bounds.size.x));
   }
   return t;
 }
 static Transform Book19(Transform parent,V pos,float yaw=0){
  var obj=Model(parent,"Kontobuch",pos,yaw);
  Printed(obj,"Belegung",P(-.148f,.0584f,.139f),.024f,.174f,"382C21",true);
  Printed(obj,"18. April 1945",P(.148f,.0584f,.139f),.019f,.198f);
  Printed(obj,"KEIN ABGANG",P(.172f,.0585f,-.076f),.015f,.187f,"873527");
  Printed(obj,"gez. Merten",P(.213f,.0584f,-.132f),.009f,.097f);
  return obj;
 }
 static Transform Order19(Transform parent,V pos,float yaw){
  var file=Model(parent,"BeschlagnahmteAkte",pos,yaw);
  Printed(file,"Verschlußsache",P(.015f,.0564f,.119f),.021f,.164f,"462B1E",true);
  Printed(file,"Räumungsbefehl",P(.015f,.0564f,.058f),.015f,.161f);
  Printed(file,"18. IV. 1945",P(.015f,.0564f,.019f),.013f,.141f);
  Printed(file,"Merten",P(-.032f,.0564f,-.03f),.012f,.070f,"6C2A1D");
  return file;
 }
 static void Frontispiece(){
  game.blackletter=Asset<Font>("Assets/R19/UnifrakturMaguntia-Book.ttf");
  var path=art+"Materials/Fraktur.mat";
  var type=AssetDatabase.LoadAssetAtPath<Material>(path);
  if(!type){type=new Material(game.stencil);AssetDatabase.CreateAsset(type,path);}
  type.mainTexture=game.blackletter.material.mainTexture;EditorUtility.SetDirty(type);game.frakturInk=type;
  Trim(Root("Isolated title set"),(r,p)=>true);
  var title=Node("Titel  ·  Nachtbuch",null,P(40,0,4.76f));
  Box(title,"Kalk",P(0,1.5f,1.474f),P(4.81f,3,.18f));
  Box(title,"Kalk",P(2.256f,1.5f,0),P(.18f,3,3.8f));
  Box(title,"Kalk",P(-2.256f,1.5f,0),P(.18f,3,3.8f));
  Box(title,"Estrich",P(0,-.071f,0),P(5,.142f,4.5f));
  Model(title,"Schreibpult",V.zero,180);
  Model(title,"Schieberegal",P(.58f,0,.969f),180);
  for(int j=0;j<6;j++){
   var y=.126f+j*.385f;
   for(int k=0;k<4;k++){
    var x=-.036f+k*.412f;
    if((j+2*k)%3==0)for(int m=0;m<5;m++)Model(title,"Mappe"+((m+k)%4),P(x+.079f*(m-2),y,.837f),180);
    else Model(title,"Archivkarton",P(x,y,.987f+.018f*((j+k)%3)),180);
   }
  }
  Model(title,"Karteikasten",P(-.117f,.959f,.211f),180);
  Model(title,"Umschlag",P(.292f,.959f,-.103f),29);
  Model(title,"Umschlag",P(.438f,.967f,-.036f),-19);
  Model(title,"Buendel",P(.932f,.96f,.109f),-14);
  Model(title,"Gelenkleuchte",P(.585f,.959f,.279f),196).localScale=V.one*1.07f;
  Model(title,"Umschlag",P(.144f,.966f,-.156f),-11);
  var ledger=Book19(title,P(.337f,.976f,-.144f),-16);
  Model(ledger,"Federhalter",P(.102f,.066f,-.049f),42);
  var glasspath=art+"Materials/Leseglas.mat";
  var glass=AssetDatabase.LoadAssetAtPath<Material>(glasspath);
  if(!glass){glass=new Material(Asset<Shader>(art+"Fensterglas.shader"));AssetDatabase.CreateAsset(glass,glasspath);}
  var lensShader=Asset<Shader>(art+"Fensterglas.shader");
  if(!lensShader || UnityEditor.ShaderUtil.ShaderHasError(lensShader))throw new System.Exception("Invalid Fensterglas shader");
  if(glass.shader!=lensShader){glass.shader=lensShader;EditorUtility.SetDirty(glass);}
  stock["Leseglas"]=glass;
  var optik=Node("Drahtbrille",ledger,P(-.132f,.05776f,-.062f),-19);
  var front=P(0,0.028928731f,0.002525176f);
  Model(optik,"Brillenfassung",front).localRotation=Quaternion.Euler(-67,0,0);
  Model(optik,"Leseglaeser",P(0,0.029108731f,0.002525176f),0,null,"Leseglas").localRotation=Quaternion.Euler(-67,0,0);
  for(int s=-1;s<=1;s+=2){
    Model(optik,"Brillenbuegel"+(s<0?"L":"R"),P(s*.0614f,0.029108731f,0.003525176f)).localRotation=Quaternion.Euler(8.70f,0,0);
  }
  Model(title,"Buntschluessel",P(.647f,.969f,-.282f),-19).Rotate(90,0,0);
  Model(title,"Stempelkissen",P(-.174f,.96f,-.128f),-21);
  Model(title,"Umschlag",P(-.55f,.969f,-.237f),17);
  Model(title,"Postkorb",P(.879f,.96f,-.251f),173);
  Mark(title,"Dunkel",P(.344f,.961f,-.116f),.994f,.654f,-14);
  Mark(title,"Dunkel",P(.587f,.962f,.284f),.411f,.462f);
  Mark(title,"Feucht",P(.067f,.961f,.03f),.32f,.368f);
  Mark(title,"Feucht",P(.611f,.961f,-.349f),.232f,.198f);
  Mark(title,"Leck",P(1.751f,1.441f,1.378f),.604f,2.788f,0,0);
 }
}
