using UnityEngine;
using V=UnityEngine.Vector3;

static partial class Werk61 {
    // Folded backing, gasket and side-entry armoured conduits on the fixed reveal.
    public static void Cabinet121(Transform p){
        Plate(p,"Montageplatte",new V(0,0,.129f),new V(.61f,.483f,.025f),Black,.012f);
        Plate(p,"Schaltkasten",new V(0,0,.055f),new V(.594f,.457f,.133f),Green,.024f);
        Plate(p,"Dichtung",new V(0,0,-.013f),new V(.567f,.426f,.012f),Black,.011f);
        Plate(p,"Falz",new V(0,0,-.021f),new V(.56f,.417f,.012f),Steel,.012f);
        Plate(p,"Front",new V(0,0,-.028f),new V(.549f,.408f,.011f),Green,.014f);
        for(int side=-1;side<=1;side+=2){
            for(int j=-1;j<=1;j+=2){
                var pos=new V(.251f*side,j*.184f,-.036f);
                Disc(p,"Scheibe",pos,.013f,.004f,Black);
                Screw(p,pos.x,pos.y,-.041f,.0095f);
            }
            float y=side*.044f;
            V start=new V(.29f,y,.071f);
            Rod(p,"Durchlass",start,start+V.right*.048f,.028f,Black);
            Rod(p,"Mutter",start+V.right*.014f,start+V.right*.03f,.032f,Brass);
            V a=start+V.right*.045f, b=new V(.421f,y,.071f);
            Rod(p,"Stahlrohr",a,b,.015f,Steel);
            Rod(p,"Rohrbogen",b-V.right*.006f,b+new V(.031f,0,.039f),.015f,Steel);
            Rod(p,"Rohrbogen",b+new V(.031f,0,.039f),b+new V(.031f,0,.176f),.015f,Steel);
            Disc(p,"Rosette",b+new V(.031f,0,.133f),.035f,.078f,Black);
        }
        Plate(p,"Schelle",new V(.374f,0,.062f),new V(.021f,.164f,.018f),Steel,.005f);
        for(int j=-1;j<=1;j+=2){
            Screw(p,.374f,.07f*j,.048f,.007f);
            Rod(p,"Scharnier",new V(-.281f,.122f*j-.042f,-.018f),
                new V(-.281f,.122f*j+.042f,-.018f),.014f,Steel);
            Plate(p,"Lasche",new V(-.259f,.122f*j,-.036f),new V(.044f,.058f,.01f),Green,.003f);
        }
        Plate(p,"Emailleschild",new V(0,.177f,-.037f),new V(.388f,.048f,.009f),Black,.007f);
        Plate(p,"Legende",new V(0,-.174f,-.038f),new V(.442f,.043f,.009f),Black,.005f);
        var hit=p.gameObject.AddComponent<BoxCollider>();
        hit.center=new V(0,0,.024f);hit.size=new V(.594f,.458f,.247f);
    }
}
public partial class Survey {
    void Wall121(){
        panel86.name="Schaltwerk121";
        panel86.SetParent(exit22.parent,true);
        panel86.SetPositionAndRotation(new V(20.179f,5.948f,40.27f),Quaternion.identity);
        Werk61.Cabinet121(panel86);
        var ivory=new Color(.964f,.89f,.709f);
        Stamp78(panel86,"HOFSTIEGE   /   STEUERUNG",new V(0,.177f,-.042f),.00274f,ivory);
        Stamp78(panel86,"DIENST          ZUG          WARTUNG",new V(0,-.174f,-.043f),.00255f,ivory);
    }
    void View121(float f){
        // Keep the entire transfer from the cabinet to the handwheel visible.
        var centre=new V(20.769f,6.091f,40.407f);
        var eye=new V(20.514f,6.254f,38.165f);
        float focus=Ease24(zoom61,1,1.56f);
        // Use the wheel for close inspection of the cut key. Return to the door as the pin seats.
        var detail=V.Lerp(panel86.position+V.left*.04f,exitHandle24.position,seatPin94);
        centre=V.Lerp(centre,detail,focus);
        var gaze=Quaternion.LookRotation(centre-eye);
        cam.transform.SetPositionAndRotation(V.Lerp(from92,eye,f),Quaternion.Slerp(gaze92,gaze,f));
        cam.fieldOfView=Mathf.Lerp(oldFov61,34/Mathf.Clamp(zoom61,.89f,1.56f),f);
    }
}
