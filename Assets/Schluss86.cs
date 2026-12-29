using UnityEngine;
using V=UnityEngine.Vector3;
using Q=UnityEngine.Quaternion;
using P=UnityEngine.Vector2;

static partial class Werk61 {
    public static Transform Release86(out Transform flap,out Transform lock86,out Transform seal,out Transform warning){
        var panel=Part(null,"Freigabe · Hofstiege");
        Plate(panel,"Guss",new V(0,0,.02f),new V(.572f,.341f,.089f),Green,.022f);
        Plate(panel,"Kragen",V.back*.026f,new V(.554f,.319f,.018f),Steel,.019f);
        Plate(panel,"Lack",V.back*.035f,new V(.54f,.306f,.013f),Enamel);
        Plate(panel,"Dienstschild",new V(0,.091f,-.047f),new V(.481f,.091f,.016f),Brass,.009f);
        for(int d=-1;d<=1;d+=2){
            Screw(panel,.221f*d,.091f,-.056f,.009f);
            Screw(panel,.249f*d,-.128f,-.045f,.008f);
            Plate(panel,"Führung",new V(.006f,-.044f+.083f*d,-.053f),new V(.208f,.012f,.027f),Black,.003f);
        }
        lock86=Part(panel,"Dienstschloss",new V(-.164f,-.045f,-.062f));
        Disc(lock86,"Schlossring",V.zero,.066f,.041f,Black);
        Disc(lock86,"Schloss",V.back*.014f,.052f,.034f,Brass);
        Disc(lock86,"Kern",V.back*.032f,.034f,.004f,Steel,Q.identity,.032f);
        Disc(lock86,"Nuss",V.back*.033f,.012f,.004f,Black);
        Plate(lock86,"Schlüsselloch",new V(0,-.014f,-.034f),new V(.013f,.027f,.004f),Black,.002f);
        warning=Part(panel,"Stilllegung",new V(.003f,-.043f,-.054f));
        Plate(warning,"Warnblech",V.zero,new V(.185f,.132f,.018f),Red,.004f);
        Plate(panel,"Schlitz",new V(.014f,-.044f,-.073f),new V(.014f,.135f,.004f),Black,.002f);
        seal=Part(panel,"Zug",new V(.014f,.018f,-.09f));
        Plate(seal,"Sperrgriff",V.zero,new V(.141f,.032f,.041f),Brass,.007f);
        for(int i=-3;i<=3;i++)Plate(seal,"Rillen",new V(i*.016f,0,-.021f),new V(.003f,.028f,.002f),Felt,.001f);
        Disc(panel,"Pfanne",new V(.184f,-.046f,-.055f),.046f,.026f,Steel);
        Disc(panel,"Stiftbuchse",new V(.184f,-.046f,-.068f),.029f,.008f,Black,Q.identity,.014f);
        Plate(panel,"Nut",new V(.2f,-.046f,-.072f),new V(.022f,.01f,.003f),Brass,.001f);
        flap=Part(panel,"Wartungskappe",new V(.246f,-.044f,-.081f));
        Plate(flap,"Kappe",new V(-.062f,0,0),new V(.124f,.15f,.015f),Green,.007f);
        Plate(flap,"Griff",new V(-.117f,0,-.011f),new V(.021f,.062f,.012f),Brass,.004f);
        Rod(flap,"Band",V.up*.056f,V.down*.056f,.009f,Steel);
        for(int i=-1;i<=1;i+=2)Screw(flap,-.025f,.053f*i,-.01f,.006f);
        return panel;
    }
    public static Transform Shutter86(Transform panel){
        var t=Part(panel,"Sichtschutz");
        Plate(t,"Schieber",new V(0,0,-.123f),new V(.189f,.149f,.013f),Green,.004f);
        for(int j=-1;j<=1;j+=2)Screw(t,.074f*j,0,-.132f,.008f);
        return t;
    }
}
public partial class Survey {
    Transform panel86,flap86,lock86,seal86,warning86,guard86;
    readonly Transform[] bolts94=new Transform[4];
    readonly V[] rest94=new V[4];
    Transform retainer94;
    V catchAt94;
    float seatKey94,seatPin94;
    bool cover86,key86,pin86,armed86,sealed86;
    float warnAge86,ending86;
    static readonly V keyFrom86=new(-.421f,-.044f,-.134f), keyAt86=new(-.164f,-.045f,-.146f);
    static readonly V pinFrom86=new(.451f,-.046f,-.142f),pinAt86=new(.184f,-.046f,-.118f);
    static readonly V slider86=new(.014f,.018f,-.09f);
    void Install86(){
        panel86=Werk61.Release86(out flap86,out lock86,out seal86,out warning86);
        Wall121();
        var blade=exit22.Find("Notausgang - gekantetes Stahlblatt/Hof62-Blatt");
        string[] leaves={"VornL","VornR","HintenL","HintenR"};
        for(int i=0;i<4;i++){
            bolts94[i]=blade.Find("Riegel71-"+leaves[i]);
            rest94[i]=bolts94[i].localPosition;
        }
        retainer94=exit22.parent.Find("Notausgang - Stahlzarge/Riegel71-Fang");
        catchAt94=retainer94.position;
        guard86=Werk61.Shutter86(panel86);
        var ink=new Color(.086f,.067f,.038f);
        var paper=new Color(.973f,.905f,.699f);
        Stamp78(panel86,"Bau 17",new V(-.153f,.092f,-.0556f),.0033f,ink);
        Stamp78(panel86,"1943",new V(.153f,.092f,-.0556f),.0033f,ink);
        Stamp78(flap86,"W",new V(-.064f,0,-.0085f),.0043f,paper);
        Stamp78(guard86,"ABSCHLUSS",new V(0,0,-.1305f),.00259f,paper);
        Stamp78(warning86,"STILLLEGUNG\nENDGÜLTIG",new V(.003f,-.014f,-.024f),.00255f,paper);
    }
    void Clear86(){
        cover86=key86=pin86=armed86=false;
        warnAge86=seatKey94=seatPin94=0;
    }
    void Reset86(){
        Clear86();sealed86=false;ending86=defeat26=0;
        if(file114)file114.gameObject.SetActive(false);
        if(horn99&&horn99.clip==alarm99)horn99.Stop();
        horn99=null;Shader.SetGlobalFloat("_Red99",0);
        Shader.SetGlobalFloat("_Black86",0);
    }
    void Fit86(){
        if(view61!=View61.Release){Clear86();return;}
        Seat61(seal85,panel86,keyFrom86,Q.identity,1.23f);
        Seat61(pin83,panel86,pinFrom86,Q.identity,1.23f);
        seal85.gameObject.SetActive(!cover86&&(key86||offered92==View61.Seal));
        pin83.gameObject.SetActive(cover86&&(pin86||offered92==View61.Peg));
    }
    void Move86(float dt){
        bool bench=view61==View61.Release;
        if(bench&&armed86)warnAge86+=dt;
        float arm=sealed86?1:Amount61(Grab61.Authorize,armed86);
        float release=stair22?1:Amount61(Grab61.Unbolt,false);
        float pressure=sealed86?1:Amount61(Grab61.Seal,false);
        lock86.localRotation=Q.Euler(0,0,-78*arm);
        guard86.localPosition=new V(.003f,-.043f+.155f*arm,-.001f);
        seal86.localPosition=slider86+V.down*.122f*pressure;
        flap86.localRotation=Q.Euler(0,-117*Amount61(Grab61.Flap,cover86),0);
        // The two opposing shoes share one spindle. They leave the sockets before the door swings.
        float distance=.156f*release+.106f*arm*(sealed86?1-Ease24(defeat26,.19f,.82f):1);
        for(int i=0;i<4;i++)bolts94[i].localPosition=rest94[i]+V.right*((i%2==0?1:-1)*distance);
        if(bench){
            float key=Amount61(Grab61.SetKey,key86);
            seatKey94=Mathf.MoveTowards(seatKey94,key86?1:0,dt*3.7f);
            seal85.localPosition=V.Lerp(keyFrom86,keyAt86+V.back*.065f,key)+V.forward*(.065f*Ease24(seatKey94,0,1));
            // The shank points along local -Y. Align it to the bore (+Z) and the bit to the slot (-Y).
            seal85.localRotation=lock86.localRotation*Q.Slerp(Q.identity,Q.AngleAxis(-90,V.forward)*Q.AngleAxis(-90,V.right),Ease24(key,0,.81f));
            float pin=Amount61(Grab61.SetPin,pin86);
            seatPin94=Mathf.MoveTowards(seatPin94,pin86?1:0,dt*3.7f);
            pin83.localPosition=V.Lerp(pinFrom86,pinAt86+V.back*.074f,pin)+V.forward*(.074f*Ease24(seatPin94,0,1));
            pin83.localRotation=Q.Euler(-90*Ease24(pin,0,.81f),0,0);
            exitHandle24.localRotation=Q.Euler(0,0,-92*release);
        }else if(!stair22)exitHandle24.localRotation=Q.identity;
    }
    Grab61 Pick86(P p){
        bool Hit(Transform t,V local,float r)=>P.Distance(p,Local61(t,local))<r;
        if(armed86){
            if(Hit(seal86,V.zero,58))return Grab61.Seal;
            return Hit(lock86,V.zero,76)?Grab61.Withdraw:Grab61.None;
        }
        if(!cover86){
            if(!key86&&Hit(flap86,V.left*.076f,65))return Grab61.Flap;
            if(key86&&seatKey94==1&&Hit(lock86,V.zero,84))return Grab61.Authorize;
            if(!key86&&offered92==View61.Seal&&Hit(seal85,V.zero,79))return Grab61.SetKey;
        }else if(!pin86&&offered92==View61.Peg&&Hit(pin83,V.zero,79))return Grab61.SetPin;
        if(Hit(exitHandle24,V.zero,Mathf.Max(104,Radius61(exitHandle24,.195f))))return Grab61.Unbolt;
        return Grab61.None;
    }
    void Latch86(bool shut){
        if(shut){
            BeginSeal122();Klaxon99();Foley26("Last",panel86.position,.69f);
            Debug.Log("FB86 permanent closure");
        }else{
            stair22=true;gate24=0;Exit61();Sound(7,eye);
            Foley26("Klinke",panel86.position,.64f);
            StartReach26("TorB22",exitHandle24,new V(-.105f,0,-.119f),.674f);
            Debug.Log("FB86 emergency bolts clear");
        }
    }
}