using System;
using UnityEngine;
#if UNITY_STANDALONE_WIN && !UNITY_EDITOR
using System.Runtime.InteropServices;
using System.Text;
#endif

public partial class Survey {
 bool menuPointerInside27=true;
 void SyncPointer27(){
  if(running){if(NativeWindow27.Proof)NativeWindow27.Window();return;}
  bool owned=Application.isFocused;
  var p=Input.mousePosition;
  bool inside=owned&&p.x>=0&&p.y>=0&&p.x<Screen.width&&p.y<Screen.height;
  if(Cursor.lockState==CursorLockMode.Locked&&owned)inside=true;
  else if(owned&&NativeWindow27.TryClient(out var nativeInside))inside=nativeInside;
  menuPointerInside27=inside;
  if(Cursor.visible==inside)Cursor.visible=!inside;
 }

 static class NativeWindow27 {
#if UNITY_STANDALONE_WIN && !UNITY_EDITOR
  public static readonly bool Proof=Array.IndexOf(Environment.GetCommandLineArgs(),"-captionProof27")>=0;
  [StructLayout(LayoutKind.Sequential)] struct Point {public int x,y;}
  [StructLayout(LayoutKind.Sequential)] struct Bounds {public int left,top,right,bottom;}
  delegate bool EnumProc(IntPtr hwnd,IntPtr data);
  [DllImport("user32.dll")] static extern bool EnumWindows(EnumProc cb,IntPtr data);
  [DllImport("user32.dll")] static extern uint GetWindowThreadProcessId(IntPtr hwnd,out uint pid);
  [DllImport("user32.dll",CharSet=CharSet.Unicode)] static extern int GetClassName(IntPtr hwnd,StringBuilder name,int limit);
  [DllImport("user32.dll")] static extern bool IsWindow(IntPtr hwnd);
  [DllImport("user32.dll")] static extern bool GetCursorPos(out Point p);
  [DllImport("user32.dll")] static extern bool ScreenToClient(IntPtr hwnd,ref Point p);
  [DllImport("user32.dll")] static extern bool GetClientRect(IntPtr hwnd,out Bounds rect);
  [DllImport("kernel32.dll")] static extern uint GetCurrentProcessId();
  [DllImport("dwmapi.dll")] static extern int DwmSetWindowAttribute(IntPtr hwnd,int attribute,ref uint value,int size);
  [DllImport("dwmapi.dll")] static extern int DwmGetWindowAttribute(IntPtr hwnd,int attribute,out uint value,int size);
  static IntPtr cached;
  static float retry;
  static FullScreenMode appliedMode;
  public static IntPtr Window(){
   if(cached!=IntPtr.Zero&&IsWindow(cached)){
    if(appliedMode!=Screen.fullScreenMode)Apply(cached);
    return cached;
   }
   if(Time.unscaledTime<retry)return IntPtr.Zero;
   retry=Time.unscaledTime+.55f;
   cached=IntPtr.Zero;
   uint pid=GetCurrentProcessId();
   var name=new StringBuilder(70);
   EnumWindows((hwnd,unused)=>{
    GetWindowThreadProcessId(hwnd,out var owner);
    if(owner!=pid)return true;
    name.Length=0;
    GetClassName(hwnd,name,name.Capacity);
    if(!name.ToString().StartsWith("UnityWndClass",StringComparison.Ordinal))return true;
    cached=hwnd;return false;
   },IntPtr.Zero);
   if(cached!=IntPtr.Zero)Apply(cached);
   return cached;
  }
  static void Apply(IntPtr hwnd){
   // DWM styles only this game's native caption, never the system theme.
   uint dark=1,black=0,ivory=0x00dce7f1;
   DwmSetWindowAttribute(hwnd,20,ref dark,4);
   int caption=DwmSetWindowAttribute(hwnd,35,ref black,4);
   DwmSetWindowAttribute(hwnd,36,ref ivory,4);
   appliedMode=Screen.fullScreenMode;
   if(Proof){
    int query=DwmGetWindowAttribute(hwnd,35,out uint current,4);
    Debug.Log($"FB27 native caption set={caption} get={query} color={current:X6}");
   }
  }
  public static bool TryClient(out bool inside){
   inside=false;var hwnd=Window();
   if(hwnd==IntPtr.Zero||!GetCursorPos(out var p)||!ScreenToClient(hwnd,ref p)||!GetClientRect(hwnd,out var r))return false;
   inside=p.x>=r.left&&p.x<r.right&&p.y>=r.top&&p.y<r.bottom;
   return true;
  }
#else
  public const bool Proof=false;
  public static IntPtr Window()=>IntPtr.Zero;
  public static bool TryClient(out bool inside){inside=false;return false;}
#endif
 }
}
