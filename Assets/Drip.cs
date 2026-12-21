using UnityEngine;
using V=UnityEngine.Vector3;

public partial class Survey {
 public Transform drop,ripple;
 float lastFall=-6,nextDrop=1.1f;
 int splashes;
 static readonly V leak28=new V(-1.47f,2.565f,8.32f);
 static readonly V water28=new V(-1.47f,.1905f,8.32f);
 static readonly float fallDuration28=Mathf.Sqrt(2*(2.565f-.1905f)/9.81f);
 readonly Transform[] secondary28=new Transform[4];
 Renderer ripple28;
 Collider bucket28;
 Material waterFx28;
 MaterialPropertyBlock impactBlock28;
 V fallOffset28,fallPoint28;
 float dropScale28=.0065f,impactSeed28;
 void PrepareDrop28(){
  if(!drop||!ripple)return;
  Shader shader=Resources.Load<Shader>("Tropfen28");
  if(!shader||!shader.isSupported)throw new System.InvalidOperationException("Water effect shader missing");
  waterFx28=new Material(shader);
  impactBlock28=new MaterialPropertyBlock();
  var bucket=drop.parent.Find("Zinc bucket");
  if(!bucket)throw new System.InvalidOperationException("Bucket model missing");
  bucket28=bucket.GetComponent<Collider>();
  if(!bucket28){
   var rounded=bucket.gameObject.AddComponent<CapsuleCollider>();
   rounded.center=new V(0,.176f,0);rounded.radius=.177f;rounded.height=.354f;bucket28=rounded;
  }
  ripple.gameObject.SetActive(false);
  var sample=GameObject.CreatePrimitive(PrimitiveType.Sphere);
  sample.SetActive(false);
  var shape=sample.GetComponent<MeshFilter>().sharedMesh;
  Destroy(sample);
  drop.GetComponent<MeshFilter>().sharedMesh=shape;
  drop.GetComponent<Renderer>().sharedMaterial=waterFx28;
  for(int i=0;i<secondary28.Length;i++){
   var go=new GameObject("Spritzwasser");
   go.transform.SetParent(drop.parent,false);
   go.AddComponent<MeshFilter>().sharedMesh=shape;
   go.AddComponent<MeshRenderer>().sharedMaterial=waterFx28;
   secondary28[i]=go.transform;
  }
  var ring=new Mesh{name="Wasserringe im Eimer"};
  ring.vertices=new[]{new V(-.143f,0,-.143f),new V(-.143f,0,.143f),new V(.143f,0,-.143f),new V(.143f,0,.143f)};
  ring.uv=new[]{Vector2.zero,Vector2.up,Vector2.right,Vector2.one};
  ring.triangles=new[]{0,1,2,2,1,3};ring.RecalculateNormals();
  var surface=new GameObject("Wellen auf dem Eimerwasser");
  surface.transform.SetParent(drop.parent,false);surface.transform.position=water28;
  surface.AddComponent<MeshFilter>().sharedMesh=ring;
  ripple28=surface.AddComponent<MeshRenderer>();ripple28.sharedMaterial=waterFx28;
  ResetDrop28();
 }
 void ResetDrop28(){
  lastFall=-6;fallOffset28=fallPoint28=V.zero;dropScale28=.0065f;
  if(ripple28)DrawDrop28(-1,-1);
 }
 void InitImpact28(float seed){impactSeed28=seed;fallPoint28=fallOffset28;}
 void DrawDrop28(float t,float age){
  drop.gameObject.SetActive(t>=0);
  if(t>=0){
   float speed=9.81f*t;
   float stretch=1+Mathf.Min(.63f,speed*.08f);
   float round=dropScale28/Mathf.Sqrt(stretch);
   drop.localScale=new V(round,dropScale28*stretch,round);
   drop.position=leak28-V.up*(4.905f*t*t)+fallOffset28*(t/fallDuration28);
  }
  bool waves=age>=0&&age<.54f;
  ripple28.gameObject.SetActive(waves);
  if(waves){
   impactBlock28.SetFloat("_RippleAge",age);
   impactBlock28.SetVector("_ImpactXZ",water28+fallPoint28);
   ripple28.SetPropertyBlock(impactBlock28);
  }
  for(int i=0;i<secondary28.Length;i++){
   float vy=.53f+.074f*i+.05f*impactSeed28;
   bool visible=age>=0&&age<2*vy/9.81f;
   var bead=secondary28[i];
   bead.gameObject.SetActive(visible);
   if(!visible)continue;
   float a=impactSeed28*6.28f+i*2.39996f;
   V side=new V(Mathf.Cos(a),0,Mathf.Sin(a));
   bead.position=water28+fallPoint28+side*(.022f+age*(.19f+.047f*i))+V.up*(.002f+vy*age-4.905f*age*age);
   bead.localScale=V.one*(.0032f+i*.00042f)*(1-age*3);
  }
 }
 void Drip(){
  if(!ripple28)return;
  float t=clock-nextDrop;
  if(t>=fallDuration28){
   lastFall=clock;InitImpact28(Random.value);
   nextDrop=clock+Random.Range(.48f,1.95f);splashes++;
   Sound(14,water28+fallPoint28);
   if(running&&splashes<4)Debug.Log("Bucket impact "+splashes+" t="+clock);
   var scatter=Random.insideUnitCircle*.012f;fallOffset28=new V(scatter.x,0,scatter.y);
   dropScale28=Random.Range(.0051f,.0073f);t=-1;
  }
  DrawDrop28(t,clock-lastFall);
 }
}
