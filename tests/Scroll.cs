using System;
using System.IO;
using System.Drawing;
using System.Windows.Forms;
using System.Diagnostics;
using System.Threading;
using System.Runtime.InteropServices;
partial class Snibble {
 [DllImport("user32.dll")] static extern bool SetForegroundWindow(IntPtr w);
 public static void Regression(){
  int w=480,h=600;
  var a=new byte[w*h*4];var b=new byte[a.Length];
  new Random(7).NextBytes(a);
  foreach(int shift in new[]{1,57,180,299}){
   Array.Clear(b,0,b.Length);
   Array.Copy(a,shift*w*4,b,0,(h-shift)*w*4);
   Array.Copy(a,b,w*74*4);
   for(int y=180;y<420;y++)Array.Clear(b,(w*y+390)*4,90*4);
   if(Overlap(a,b,w,h)!=h-shift)throw new Exception("Bad shift "+shift);
  }
  if(Overlap(a,a,w,h)!=h)throw new Exception("Unchanged");
  new Random(9).NextBytes(b);
  if(Overlap(a,b,w,h)!=0)throw new Exception("False match");
  Console.WriteLine("MATCH fixed header, animation, short and long shifts passed");
  SetProcessDpiAwarenessContext(new IntPtr(-4));
  string url=new Uri(Path.GetFullPath(@"tests\long.html")).AbsoluteUri;
  Process.Start(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles),"Google\\Chrome\\Application\\chrome.exe"),"--no-first-run --no-default-browser-check --disable-default-apps --disable-search-engine-choice-screen --force-renderer-accessibility --user-data-dir=\""+Path.Combine(Path.GetTempPath(),Guid.NewGuid().ToString())+"\" --start-maximized "+url);
  IntPtr win=IntPtr.Zero;
  for(int i=0;i<30&&win==IntPtr.Zero;i++){
   Thread.Sleep(500);
   foreach(var proc in Process.GetProcessesByName("chrome"))
    if(proc.MainWindowTitle.StartsWith("Snibble scroll fixture"))win=proc.MainWindowHandle;
  }
  if(win==IntPtr.Zero)throw new Exception("Missing fixture window");
  SetForegroundWindow(win);
  Thread.Sleep(1600);
  var area=BrowserArea(win);
  Console.WriteLine("BROWSER "+area+" foreground="+(win==GetForegroundWindow()));
  if(area.IsEmpty||win!=GetForegroundWindow())throw new Exception("Detection failed");
  using(var app=new Snibble()){
   app.folder=Path.Combine(Path.GetTempPath(),Guid.NewGuid().ToString());
   Directory.CreateDirectory(app.folder);
   app.delay=450;app.limit=80;
   Cursor.Position=new Point(area.Left+area.Width/2,area.Top+area.Height/2);
   var run=app.ScrollPage(area,win,Path.Combine(app.folder,"20261228-120000-001"));
   while(!run.IsCompleted){Application.DoEvents();Thread.Sleep(10);}
   Console.WriteLine("SCROLL "+run.Result+" count="+app.files.Count);
   int rows=0;
   foreach(string f in app.files)using(var img=new Bitmap(f))rows+=img.Height;
   using(var last=new Bitmap(app.files[app.files.Count-1])){
    var c=last.GetPixel(last.Width/2,last.Height-2);
    Console.WriteLine("FOOTER "+c+" total rows="+rows);
    if(c.R!=213||c.G!=21||c.B!=173)throw new Exception("Footer missing");
    if(Math.Abs(rows-8126)>1)throw new Exception("Unexpected stitched height");
   }
   Pdf.Write(Path.Combine(app.folder,"test.pdf"),app.files);
   if(!run.Result.StartsWith("No further movement")||app.files.Count<=15)throw new Exception("End test failed");
  }
 }
}
class ScrollTest {
 [STAThread] static int Main(){
  try{Snibble.Regression();return 0;}catch(Exception ex){Console.WriteLine("FAIL "+ex);return 1;}
 }
}
