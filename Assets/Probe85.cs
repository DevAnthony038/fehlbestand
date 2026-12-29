using System.Collections;
using UnityEngine;
using V=UnityEngine.Vector3;
using P=UnityEngine.Vector2;
using Q=UnityEngine.Quaternion;
public partial class Survey {
    void Face85(V aim){
        var rot=Q.LookRotation(aim-eye).eulerAngles;
        yaw=rot.y;pitch=Mathf.DeltaAngle(0,rot.x);Look();Physics.SyncTransforms();
        Control(1/60f,P.zero,P.zero,false,false);
    }
    void ArchiveTest85(){
        void Drawer(){
            Face85(drawers24[4].position+new V(0,-.025f,-.073f));
            Capture61(Unlatched24(4)?"planarchiv-auf":"planarchiv-zu");
            Select61("Auszug22");
            for(int i=0;i<62;i++)Control(1/60f,P.zero,P.zero,false,false);
        }
        void Box(){
            Face85(case85.position+V.up*.042f);
            Capture61("planarchiv-kassette");
            Expect61(target=="Kassette85"||target=="Auszug22","archive in reach");
            Select61(target);
            Expect61(view61==View61.Archive,"archive opens");
        }
        Drawer();Expect61(Unlatched24(4)&&!drawerBusy24,"drawer clear");
        Box();Capture61("kassette-zu");
        void Visible96(Transform point,string name){
            var face=drawers24[4];
            var a=face.InverseTransformPoint(cam.transform.position);
            var b=face.InverseTransformPoint(point.position);
            var line=new Ray(a,(b-a).normalized);
            var bounds=new Bounds(V.zero,new V(.692f,.33f,.046f));
            var pix=Project61(point.position);
            Expect61((!bounds.IntersectRay(line,out float d)||d>V.Distance(a,b))&&pix.x>150&&pix.x<1210&&pix.y>94&&pix.y<642,"unobstructed "+name+" "+pix);
        }
        Visible96(cam85,"turn");Visible96(strap85,"bolt");Visible96(grab85,"tab");
        PointerInput61(P.zero,false,false,false,false,3,.02f);Capture61("kassette-detail");
        Visible96(strap85,"zoom");DefaultView61();
        Drag61(Project61(strap85.position),P.right*179,Grab61.Strap);Expect61(!parts61.archiveBolt,"locked cam");
        Ring61(cam85,26,Grab61.Guard,95);
        Expect61(parts61.archiveCam,"cam released");
        ResetPuzzle61();Expect61(!parts61.archiveCam,"cam resets");
        Ring61(cam85,27,Grab61.Guard,95);
        Drag61(Project61(strap85.position),P.right*184,Grab61.Strap);
        Expect61(parts61.archiveBolt,"bolt clear");Reload61("archive bolt");
        crouch19=true;
        Box();Capture61("kassette-riegel");Visible96(grab85,"after reload");Drag61(Project61(grab85.position),P.up*66,Grab61.CaseLid);
        Expect61(!parts61.archiveLid,"short pull yields");
        Drag61(Project61(grab85.position),P.up*188,Grab61.CaseLid);Pause61(.53f);
        Expect61(parts61.archiveLid,"case open");Capture61("kassette-inhalt");
        Visible96(decoy85,"contents");
        Exit61();Box();Capture61("kassette-wieder");Visible96(decoy85,"reopened");
        Reload61("cassette open");crouch19=true;Box();Visible96(decoy85,"contents on load");
        Click61(Project61(decoy85.position),Grab61.Dossier);
        Expect61(records22==3&&!AtBench61,"documents acquired");
        Drawer();Expect61(!Unlatched24(4),"drawer stowed");Reload61("archive collected");
    }
    void EvidenceTest85(){
        var work=board85.TransformPoint(rest85);
        Face85(work);Capture61("zeichentisch");Select61("Plan22");Pause61(.23f);Capture61("plankontrolle");
        Expect61(Fixed92&&!table61.gameObject.activeSelf&&!chart85.gameObject.activeSelf&&V.Distance(work,board85.TransformPoint(rest85))<.0001f,"r19 real desk with two sheets, no chosen solution");
        Expect61(Mathf.Abs(decoy85.position.y-5.93767f)<.0002f&&Mathf.Abs(original85.position.x-24.335f)<.0002f&&Q.Angle(left108.localRotation,Q.identity)<.1f,"r19 physical page and clamp contact");
        Bag92(View61.Map,Project61(work));Expect61(parts61.map&&!chart85.gameObject.activeSelf&&!Evidence85,"registry plan retained");
        Bag92(View61.Chart,Project61(work));Pause61(.13f);Capture61("marschblatt");
        Expect61(chart85.gameObject.activeInHierarchy&&chart85.localPosition==rest85,"scout chart on desk by hand");
        void Overlay(V dest){
            var origin=Project61(chart85.position);
            Drag61(origin,Local61(board85,dest)-origin,Grab61.Overlay);
            Capture61(dest.x<0?"druck-original":"druck-kopie");
            Pause61(.69f);
        }
        Overlay(slotA85);Expect61(!Evidence85&&chart85.localPosition==rest85,"different paper returns");
        Overlay(slotB85);Expect61(Evidence85&&view61==View61.Order,"equal flaw identified");
        Capture61("freigabe");Reload61("documents compared");
        Expect61(Evidence85&&parts61.peg&&parts61.map&&parts61.report,"complete evidence retained");
    }
    IEnumerator Check85(){
        yield return null;Load19();images19=true;
        Expect61(ride==1&&records22==7&&parts61.peg&&parts61.archiveLid,"81 upper checkpoint migration");
        // Fresh archive controls on the saved landing. The purposefully unread list must not gate play.
        records22=count22=openMask24=0;parts61.archiveCam=parts61.archiveBolt=parts61.archiveLid=false;
        Fit24(true);Reset85();Animate61(0);
        Arrive61(new V(24.7f,5.015f,37.34f),drawers24[4].position);
        crouch19=true;
        for(int i=0;i<70;i++)Control(1/60f,P.zero,P.zero,false,false);
        yield return null;ArchiveTest85();yield return null;
        crouch19=false;
        for(int i=0;i<65;i++)Control(1/60f,P.zero,P.zero,false,false);
        Arrive61(new V(24.7f,5.015f,37),new V(24.7f,6.51f,39.2f));
        EvidenceTest85();
        Inspect61(View61.Report);Capture61("meldungsnotiz");Exit61();
    }
}