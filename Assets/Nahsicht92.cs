using UnityEngine;
using P=UnityEngine.Vector2;
using V=UnityEngine.Vector3;
using Q=UnityEngine.Quaternion;

public partial class Survey {
    Renderer linens92,rolls92;
    void ArrangeStores92(){
        // Geraete24 also places a second, identically named set on the opposite shelf.
        foreach(Transform item in GameObject.Find("Ausgabe24").transform){
            if(!item.TryGetComponent<Renderer>(out var mesh))continue;
            var c=mesh.bounds.center;
            if(item.name=="Leinenpaket24"&&V.Distance(c,new V(6.346f,.947f,5.115f))<.025f)linens92=mesh;
            if(item.name=="Mullrollen24"&&V.Distance(c,new V(6.39f,1.1f,5.146f))<.025f)rolls92=mesh;
            if(item.name=="Stempelkissen"&&V.Distance(c,new V(6.534f,.951f,6.065f))<.025f)item.position+=V.forward*.162f;
        }
        if(linens92&&rolls92){
            // Pruefschrank has a bevel at .975 and a flat deck at .980. The two
            // textiles have slightly different pivot heights and meet on their mesh.
            linens92.transform.position=new V(6.536f,.981216f,3.86f);
            rolls92.transform.position=new V(6.574f,1.116518f,3.895f);
        }else Debug.LogError("Ausgabe 02: Tischwäsche nicht eindeutig zugeordnet.");
        foreach(Transform item in GameObject.Find("GERÄTELAGER").transform){
            if(item.name!="Paper")continue;
            var c=item.position;
            if(c.x>6&&c.x<6.8f&&c.z>5.5f&&c.z<5.9f&&Mathf.Abs(c.y-.89f)<.03f)item.position+=V.forward*.16f;
        }
    }

    bool lit94,filter94;
    bool Fixed92=>view61 is View61.Lamp or View61.Chest or View61.Socket or View61.Locker
        or View61.Mangle or View61.Issue or View61.Panel or View61.Dispatch or View61.NightBoard or View61.Track
        or View61.Store or View61.Transport or View61.Index or View61.Archive or View61.Compare or View61.Release;
    P slideAxis92;
    float slideLength92,approach92;
    V from92;
    Q gaze92;

    // Keep the object and all its children on their actual supports. The inverse of the
    // inspection angle places the eye in front of the work, even as a lid swings up.
    void Frame92(V centre,float unit){
        float f=Mathf.SmoothStep(0,1,approach92);
        if(view61==View61.Release){View121(f);return;}
        Q aim=(parent61?parent61.rotation*pose61:pose61)*Q.Inverse(angle61);
        float metres=display61.lossyScale.x/unit;
        if(view61==View61.Socket)centre.x=.084f+(parts61.secured?.255f*(1-Ease24(depth61,0,1)):0);
        if(view61==View61.Mangle&&parts61.crank)centre.x=.084f+.544f*(1-Ease24(seat76,0,1));
        var to=origin61+aim*((V.back*2.7f-centre/zoom61)*metres);
        float lens=2*Mathf.Atan(Mathf.Tan(17*Mathf.Deg2Rad)/zoom61)*Mathf.Rad2Deg;
        var eye92=V.Lerp(from92,to,f);
        if(view61==View61.Archive||view61==View61.Compare){
            // Lift over the drawer face before leaning forward, even out of a crouch.
            eye92.y+=.152f*4*f*(1-f);
        }
        cam.transform.SetPositionAndRotation(eye92,Q.Slerp(gaze92,aim,f));
        cam.fieldOfView=Mathf.Lerp(oldFov61,lens,f);
    }
}
