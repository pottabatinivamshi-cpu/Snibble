using System;
using System.Diagnostics;
using System.Linq;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Threading;
using System.Windows.Forms;

namespace SnibbleSupport {
 // Keyboard events are used only for cancellation and the double-Alt shortcut.
 // No keystrokes are stored or transmitted.
 public sealed class KeyActions {
  public bool Cancelled{get;private set;}
  public int Mode{get;private set;}
  public bool Active{get;private set;}
  bool altDown,chord;
  long lastAlt=-10000;
  public void Begin(){Active=true;Mode=1;Cancelled=false;altDown=chord=false;lastAlt=-10000;}
  public void Scroll(){Mode=2;}
  public void Linked(bool capture){Mode=capture?2:1;Cancelled=false;}
  public void LinkedIdle(){Mode=0;Cancelled=false;}
  public void End(){Active=false;Mode=0;Cancelled=false;altDown=chord=false;lastAlt=-10000;}
  public void Cancel(){if(Active)Cancelled=true;}
  public bool Key(int code,bool down,long ms){
   if(Active){if(down&&(Mode==2||Mode==1&&code==27))Cancelled=true;return false;}
   bool alt=code==18||code==164||code==165;
   if(!alt){if(down){chord=true;lastAlt=-10000;}return false;}
   if(down){if(!altDown){altDown=true;chord=false;}return false;}
   if(!altDown)return false;
   altDown=false;
   if(chord){lastAlt=-10000;return false;}
   bool result=ms-lastAlt<=600;lastAlt=result?-10000:ms;
   return result;
  }
 }
 public static class KeyboardTray {
  static readonly object gate=new object();
  static readonly KeyActions state=new KeyActions();
  static Form owner;
  static MethodInfo restore;
  static bool exiting,balloon;
  static IntPtr hook;
  static uint threadId;
  static HookProc callback;
  static Thread worker;
  static readonly Stopwatch clock=Stopwatch.StartNew();
  delegate IntPtr HookProc(int n,IntPtr msg,IntPtr data);
  [StructLayout(LayoutKind.Sequential)] struct Msg { public IntPtr hwnd;public uint message;public UIntPtr wParam;public IntPtr lParam;public uint time;public int x,y;public uint reserved; }
  [DllImport("user32.dll",SetLastError=true)] static extern IntPtr SetWindowsHookEx(int id,HookProc cb,IntPtr module,uint thread);
  [DllImport("user32.dll")] static extern bool UnhookWindowsHookEx(IntPtr h);
  [DllImport("user32.dll")] static extern IntPtr CallNextHookEx(IntPtr h,int n,IntPtr w,IntPtr l);
  [DllImport("user32.dll")] static extern int GetMessage(out Msg msg,IntPtr hwnd,uint min,uint max);
  [DllImport("user32.dll")] static extern bool PostThreadMessage(uint thread,uint message,UIntPtr w,IntPtr l);
  [DllImport("user32.dll")] static extern short GetAsyncKeyState(int key);
  [DllImport("kernel32.dll",CharSet=CharSet.Unicode)] static extern IntPtr GetModuleHandle(string name);
  [DllImport("kernel32.dll")] static extern uint GetCurrentThreadId();
  public static void Begin(){lock(gate)state.Begin();}
  public static void Scroll(){lock(gate)state.Scroll();}
  public static void Linked(bool capture){lock(gate)state.Linked(capture);}
  public static void LinkedIdle(){lock(gate)state.LinkedIdle();}
  public static void End(){lock(gate)state.End();}
  public static short KeyState(int key){lock(gate){if(key==27&&state.Cancelled)return short.MinValue;}return GetAsyncKeyState(key);}
  static bool Active(){lock(gate)return state.Active;}
  static void Cancel(){lock(gate)state.Cancel();}
  static void Open(){
   if(owner==null||owner.IsDisposed||!owner.IsHandleCreated)return;
   try{owner.BeginInvoke(new Action(()=>{if(!Active()&&!owner.IsDisposed)restore.Invoke(owner,null);}));}catch(InvalidOperationException){}
  }
  static IntPtr OnKey(int n,IntPtr message,IntPtr data){
   try{
    int m=message.ToInt32();
    if(n>=0&&(m==0x100||m==0x104||m==0x101||m==0x105)&&(Marshal.ReadInt32(data,8)&0x10)==0){
     bool open;
     lock(gate)open=state.Key(Marshal.ReadInt32(data),m==0x100||m==0x104,clock.ElapsedMilliseconds);
     if(open)Open();
    }
   }catch{}
   return CallNextHookEx(IntPtr.Zero,n,message,data);
  }
  static void RunHook(){
   threadId=GetCurrentThreadId();callback=OnKey;
   hook=SetWindowsHookEx(13,callback,GetModuleHandle(null),0);
   if(hook==IntPtr.Zero)return;
   try{Msg msg;while(GetMessage(out msg,IntPtr.Zero,0,0)>0){}}
   finally{UnhookWindowsHookEx(hook);hook=IntPtr.Zero;}
  }
  public static void Attach(Form form,NotifyIcon tray){
   owner=form;restore=form.GetType().GetMethod("RestoreTool",BindingFlags.Instance|BindingFlags.NonPublic);
   var menu=tray.ContextMenuStrip;
   var old=menu.Items.Cast<ToolStripItem>().FirstOrDefault(i=>i.Text=="Exit Snibble");
   if(old!=null){menu.Items.Remove(old);old.Dispose();}
   var stop=new ToolStripMenuItem("Stop capture",null,(s,e)=>Cancel());
   var exit=new ToolStripMenuItem("Exit Snibble",null,(s,e)=>{
    if(Active()){Cancel();tray.ShowBalloonTip(2500,"Snibble","Stop requested. Select Exit again when the capture finishes.",ToolTipIcon.Info);return;}
    exiting=true;owner.Close();
   });
   menu.Items.Add(stop);menu.Items.Add(exit);
   menu.Opening+=(s,e)=>stop.Enabled=Active();
   tray.Text="Snibble - double Alt to open";
   form.FormClosing+=(s,e)=>{
    if(exiting||e.CloseReason!=CloseReason.UserClosing||Environment.GetCommandLineArgs().Contains("--self-test"))return;
    e.Cancel=true;form.Hide();tray.Visible=true;
    if(!balloon){balloon=true;tray.ShowBalloonTip(2500,"Snibble is still running","Double-click the tray icon or tap Alt twice. Right-click to Exit.",ToolTipIcon.Info);}
   };
   form.FormClosed+=(s,e)=>{End();if(threadId!=0)PostThreadMessage(threadId,0x12,UIntPtr.Zero,IntPtr.Zero);};
   worker=new Thread(RunHook){IsBackground=true,Name="Snibble shortcut listener"};worker.Start();
  }
 }
}
