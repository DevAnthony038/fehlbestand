using UnityEngine;
using V=UnityEngine.Vector3;

public partial class Survey {
    const string heading122="Verloren";
    const string cause122="Die Best\u00e4tigung hat den Bunker abgeriegelt.";
    const string effect122="Der Notausgang blieb verschlossen.";
    Texture2D paint122;
    // Two passes of a broad, nearly dry brush. The irregular ends follow each bristle.
    Texture2D Brush122(){
        if(paint122)return paint122;
        const int w=920,h=220;
        var pixels=new Color32[w*h];
        var random=new System.Random(354);
        float R()=> (float)random.NextDouble();
        for(int pass=0;pass<2;pass++){
            for(int i=0;i<690;i++){
                float strand=R()-.5f;
                float lo=pass==0?.024f+.15f*R():.082f+.19f*R();
                float hi=pass==0?.894f+.10f*R():.83f+.139f*R();
                float press=.63f+.37f*R(),shade=R();
                float offset=(pass==0?78:133)+strand*90;
                float slope=(pass==0?41:22)+12*R(),bend=1+R()*3;
                for(int x=(int)(w*lo);x<w*hi;x++){
                    float u=(float)x/w;
                    float dry=Ease24(u,hi-.22f,hi);
                    if(R()<dry*.57f+.04f)continue;
                    float y=offset+slope*(u-.5f)+bend*Mathf.Sin(7*u+strand);
                    int at=(int)y*w+x;
                    float cover=press*(1-.83f*dry)*(.8f+.2f*R());
                    if(pixels[at].a>cover*255)continue;
                    pixels[at]=new Color32((byte)(108+53*shade+18*u),(byte)(4+9*shade),(byte)(9+7*shade),(byte)(255*cover));
                }
            }
        }
        paint122=new Texture2D(w,h,TextureFormat.RGBA32,true){name="Karmin",wrapMode=TextureWrapMode.Clamp};
        paint122.SetPixels32(pixels);paint122.Apply(true,true);
        return paint122;
    }
    void Card122(){
        float t=defeat26;
        if(t<3.51f||t>8.38f)return;
        float a=Ease24(t,3.54f,4.14f)*(1-Ease24(t,7.56f,8.35f));
        float w=Ease24(t,3.54f,4.11f);
        var was=GUI.color;
        if(w>0){
            GUI.color=new Color(1,1,1,a);
            GUI.DrawTextureWithTexCoords(new Rect(365,197,550*w,144),Brush122(),new Rect(0,0,w,1));
            GUI.color=was;
        }
        var cream=new Color(1,.944f,.843f,a);
        Text(heading122,640,229,69,cream,false,true,640);
        cream.a*=Ease24(t,4.28f,4.88f);
        Text(cause122,640,370,26,cream,false,true,950);
        Text(effect122,640,409,26,cream,false,true,950);
    }
    V sealEye122;
    Quaternion sealLook122;
    float sealLens122;
    void BeginSeal122(){
        sealEye122=cam.transform.position;sealLook122=cam.transform.rotation;sealLens122=cam.fieldOfView;
        sealed86=true;Exit61();
        defeat26=0;Open("Verloren");
        Closure122(0);
    }
    void Closure122(float t){
        float turn=Ease24(t,0,.68f),away=Ease24(t,1.10f,3.46f);
        float shock=reduced19?0:Ease24(t,.82f,.855f)*(1-Ease24(t,.86f,1.14f));
        V eye=V.Lerp(sealEye122,new V(21.316f,6.237f,39.312f),turn);
        eye=V.Lerp(eye,new V(20.815f,6.445f,38.04f),away);
        V at=V.Lerp(new V(21.513f,6.151f,40.602f),new V(21.273f,6.189f,40.701f),away);
        var q=Quaternion.Slerp(sealLook122,Quaternion.LookRotation(at-eye),turn);
        cam.transform.SetPositionAndRotation(eye,q*Quaternion.Euler(.58f*shock,0,-.32f*shock));
        cam.fieldOfView=Mathf.Lerp(Mathf.Lerp(sealLens122,43,turn),61,away);
    }
}
