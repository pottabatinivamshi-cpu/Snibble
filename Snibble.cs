using System;
using System.IO;
using System.Text;
using System.Linq;
using System.Drawing;
using System.Drawing.Imaging;
using System.Drawing.Drawing2D;
using System.Collections.Generic;
using System.Windows.Forms;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using System.Diagnostics;

[assembly:System.Reflection.AssemblyVersion("1.2.0.0")]
[assembly:System.Reflection.AssemblyProduct("Snibble")]
[assembly:System.Reflection.AssemblyTitle("Snibble for Windows")]
partial class Snibble : Form {
 NotifyIcon tray;
 bool capturing;
 void RestoreTool(){
  if(capturing||!Enabled)return;
  Show();WindowState=FormWindowState.Normal;Activate();
 }
 void InstallTray(){
  var menu=new ContextMenuStrip();
  menu.Items.Add("Open Snibble",null,(s,e)=>RestoreTool());
  menu.Items.Add("Snip Snap",null,(s,e)=>CaptureArea(false));
  menu.Items.Add("Scrollzilla",null,(s,e)=>CaptureArea(true));
  menu.Items.Add("Open saved captures",null,(s,e)=>OpenFolder());
  menu.Items.Add(new ToolStripSeparator());
  menu.Items.Add("Exit Snibble",null,(s,e)=>{if(!capturing&&Enabled)Close();});
  tray=new NotifyIcon{Icon=Icon,Text="Snibble",ContextMenuStrip=menu,Visible=true};
  tray.DoubleClick+=(s,e)=>RestoreTool();
  Resize+=(s,e)=>{if(WindowState==FormWindowState.Minimized)Hide();};
  FormClosed+=(s,e)=>{tray.Visible=false;tray.Dispose();menu.Dispose();};
 }

 [DllImport("user32.dll")] static extern bool SetProcessDPIAware();
 [DllImport("user32.dll")] static extern bool SetProcessDpiAwarenessContext(IntPtr context);
 [DllImport("user32.dll")] static extern short GetAsyncKeyState(int k);
 [DllImport("user32.dll")] static extern IntPtr GetForegroundWindow();
 [DllImport("user32.dll")] static extern void mouse_event(uint flags,uint x,uint y,int delta,UIntPtr extra);
 [STAThread] static void Main(){
  try{if(!SetProcessDpiAwarenessContext(new IntPtr(-4)))SetProcessDPIAware();} catch(EntryPointNotFoundException){SetProcessDPIAware();}
  Application.EnableVisualStyles();
  Application.SetCompatibleTextRenderingDefault(false);
  Application.ThreadException+=(s,e)=>{if(Environment.GetCommandLineArgs().Contains("--self-test"))Environment.Exit(4);else MessageBox.Show(e.Exception.Message,"Snibble");};
  string[] args=Environment.GetCommandLineArgs();
  bool fresh;
  using(var wake=new System.Threading.EventWaitHandle(false,System.Threading.EventResetMode.AutoReset,@"Local\Snibble.Activate.1",out fresh)){
   if(!fresh){if(!args.Contains("--tray"))wake.Set();return;}
   using(var app=new Snibble())
   using(var timer=new System.Windows.Forms.Timer{Interval=400}){
    timer.Tick+=(s,e)=>{if(wake.WaitOne(0))app.RestoreTool();};
    timer.Start();
    if(args.Contains("--tray"))app.WindowState=FormWindowState.Minimized;
    app.Shown+=(s,e)=>{
     if(args.Contains("--tray"))app.Hide();
     if(args.Contains("--self-test")){
      if(!app.tray.Visible)Environment.Exit(2);
      string test=Path.Combine(Path.GetTempPath(),"snibble-"+Guid.NewGuid()+".pdf");
      try{Pdf.Write(test,new List<string>{asset("mascot.png"),asset("snap.png")});
       if(new FileInfo(test).Length<500)Environment.Exit(3);
      }finally{File.Delete(test);}
      app.BeginInvoke(new Action(app.Close));
     }
    };

    Application.Run(app);
   }
  }
 }
 static string asset(string name){return Path.Combine(Application.StartupPath,"assets",name);}
 string folder=Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyPictures),"Snibble");
 int limit=200, delay=850;
 Color blue=Color.FromArgb(58,28,229);
 Label status=new Label();
 ListBox stack=new ListBox();
 List<string> files=new List<string>();
 PictureBox preview=new PictureBox();
 Button action(string text,int x,int y,int width,Action click){
  Button b=new Button{Text=text,Bounds=new Rectangle(x,y,width,36),BackColor=blue,ForeColor=Color.White,FlatStyle=FlatStyle.Flat};
  b.FlatAppearance.BorderSize=0;b.Cursor=Cursors.Hand;b.Click+=(s,e)=>click();Controls.Add(b);return b;
 }
 Label caption(string text,int x,int y,int w,int h,int size){
  Label l=new Label{Text=text,Bounds=new Rectangle(x,y,w,h),Font=new Font("Segoe UI",size*1.3f,FontStyle.Bold,GraphicsUnit.Pixel),BackColor=Color.Transparent};
  Controls.Add(l);return l;
 }
 Snibble(){
  Text="Snibble   /   Windows beta";Icon=new Icon(asset("Snibble.ico"));
  StartPosition=FormStartPosition.CenterScreen;FormBorderStyle=FormBorderStyle.FixedSingle;MaximizeBox=false;
  AutoScaleMode=AutoScaleMode.None;ClientSize=new Size(680,620);AutoScroll=true;
  Font=new Font("Segoe UI",14,FontStyle.Regular,GraphicsUnit.Pixel);
  BackgroundImage=Image.FromFile(asset("paper.png"));BackColor=Color.FloralWhite;
  var head=new PictureBox{Image=Image.FromFile(asset("mascot.png")),Bounds=new Rectangle(20,6,86,86),SizeMode=PictureBoxSizeMode.Zoom,BackColor=Color.Transparent,Cursor=Cursors.Hand};
  Controls.Add(head);head.Click+=(s,e)=>CaptureArea(false);
  caption("Snibble",114,10,360,50,24).ForeColor=blue;
  caption("Scrollzilla detects your browser page automatically",117,60,525,30,10);
  string[] names={"Snip Snap","Scrollzilla","PDF Press","Stack Attack","Snip Stash","Knob Lab"};
  string[] sub={"Capture an area","Auto-scroll + capture","Export stack to PDF","Add PNG or JPG","Open saved shots","Capture settings"};
  string[] icons={"snap","long","page","belly","book","settings"};
  string[] colors={"#fff1bb","#d7f7c5","#ffdadd","#ffdebd","#d3edff","#e7dcff"};
  Action[] actions={()=>CaptureArea(false),()=>CaptureArea(true),Export,Import,OpenFolder,Settings};
  for(int i=0;i<6;i++){
   int j=i;
   var b=new Button{Bounds=new Rectangle(20+i%3*216,100+i/3*108,207,98),BackColor=ColorTranslator.FromHtml(colors[i]),FlatStyle=FlatStyle.Flat,Cursor=Cursors.Hand,AccessibleName=names[i]+" "+sub[i]};
   var image=Image.FromFile(asset(icons[i]+".png"));
   b.Paint+=(s,e)=>{
    e.Graphics.InterpolationMode=InterpolationMode.HighQualityBicubic;
    e.Graphics.DrawImage(image,83,5,41,41);
    using(var f=new Font("Segoe UI",18,FontStyle.Bold,GraphicsUnit.Pixel))
     TextRenderer.DrawText(e.Graphics,names[j],f,new Rectangle(0,46,207,25),Color.Black,TextFormatFlags.HorizontalCenter);
    TextRenderer.DrawText(e.Graphics,sub[j],Font,new Rectangle(0,71,207,24),Color.Black,TextFormatFlags.HorizontalCenter);
   };
   b.Click+=(s,e)=>actions[j]();Controls.Add(b);
  }
  caption("PDF stack",20,320,220,33,13);
  stack.Bounds=new Rectangle(20,356,341,145);stack.IntegralHeight=false;stack.HorizontalScrollbar=true;
  stack.SelectedIndexChanged+=(s,e)=>ShowShot();Controls.Add(stack);
  preview.Bounds=new Rectangle(375,356,284,145);preview.SizeMode=PictureBoxSizeMode.Zoom;preview.BackColor=Color.White;Controls.Add(preview);
  action("Up",20,515,60,()=>Shift(-1));action("Down",86,515,70,()=>Shift(1));
  action("Remove",162,515,95,()=>{int i=stack.SelectedIndex;if(i>=0){files.RemoveAt(i);RefreshList(i);}});
  action("Clear stack",263,515,115,()=>{files.Clear();RefreshList(-1);});
  action("Save PDF",486,515,173,Export);
  status=caption("Minimize to tray   /   Double-click the tray mascot to reopen",20,566,641,50,10);
  InstallTray();
 }
 void ShowShot(){
  var old=preview.Image;preview.Image=null;if(old!=null)old.Dispose();
  if(stack.SelectedIndex<0)return;
  try{using(var src=Image.FromFile(files[stack.SelectedIndex]))preview.Image=new Bitmap(src);}catch{status.Text="Cannot preview that file";}
 }
 void Shift(int n){
  int i=stack.SelectedIndex,j=i+n;if(i<0||j<0||j>=files.Count)return;
  var path=files[i];files.RemoveAt(i);files.Insert(j,path);RefreshList(j);
 }
 void RefreshList(int index){
  stack.Items.Clear();foreach(string f in files)stack.Items.Add(Path.GetFileName(f));
  stack.SelectedIndex=Math.Min(index,files.Count-1);ShowShot();
  status.Text=files.Count+" images in stack  /  Removing a row keeps the file on disk";
 }
 void OpenFolder(){Directory.CreateDirectory(folder);Process.Start("explorer.exe","\""+folder+"\"");}
 void Import(){
  using(var d=new OpenFileDialog{Multiselect=true,Filter="Pictures|*.png;*.jpg;*.jpeg"}){
   if(d.ShowDialog()==DialogResult.OK){files.AddRange(d.FileNames);RefreshList(files.Count-1);}
  }
 }
 void Settings(){
  using(var f=new Form{Text="Knob Lab",ClientSize=new Size(360,175),StartPosition=FormStartPosition.CenterParent,Font=Font,FormBorderStyle=FormBorderStyle.FixedDialog}){
   var count=new NumericUpDown{Left=235,Top=18,Width=90,Minimum=2,Maximum=500,Value=limit};
   var wait=new NumericUpDown{Left=235,Top=60,Width=90,Minimum=400,Maximum=4000,Increment=100,Value=delay};
   var done=new Button{Text="Apply",Bounds=new Rectangle(215,112,110,38),DialogResult=DialogResult.OK};
   f.Controls.AddRange(new Control[]{count,wait,done,new Label{Left=15,Top=18,Width=210,Text="Maximum frames per run"},new Label{Left=15,Top=60,Width=210,Text="Scroll delay (ms)"}});
   if(f.ShowDialog(this)==DialogResult.OK){limit=(int)count.Value;delay=(int)wait.Value;}
  }
 }
 void Export(){
  if(files.Count==0){Import();if(files.Count==0)return;}
  Directory.CreateDirectory(folder);
  using(var d=new SaveFileDialog{InitialDirectory=folder,Filter="PDF|*.pdf",FileName="Snibble-"+DateTime.Now.ToString("yyyyMMdd-HHmmss")+".pdf"}){
   if(d.ShowDialog()!=DialogResult.OK)return;
   string temp=d.FileName+"."+Guid.NewGuid()+".tmp";
   try{UseWaitCursor=true;Pdf.Write(temp,files);if(File.Exists(d.FileName))File.Replace(temp,d.FileName,null);else File.Move(temp,d.FileName);status.Text="Saved "+d.FileName;}
   finally{UseWaitCursor=false;if(File.Exists(temp))File.Delete(temp);}
  }
 }
 static Bitmap Grab(Rectangle r){
  var b=new Bitmap(r.Width,r.Height,PixelFormat.Format32bppRgb);
  using(var g=Graphics.FromImage(b))g.CopyFromScreen(r.Location,Point.Empty,r.Size);
  return b;
 }
 static bool StopRequested(Rectangle r,IntPtr win){
  return GetForegroundWindow()!=win||!r.Contains(Cursor.Position)||GetAsyncKeyState(27)<0||GetAsyncKeyState(17)<0||GetAsyncKeyState(16)<0||GetAsyncKeyState(18)<0;
 }
 [StructLayout(LayoutKind.Sequential)] struct BoundsRect {public int Left,Top,Right,Bottom;}
 delegate bool EnumWindow(IntPtr hwnd,IntPtr param);
 [DllImport("user32.dll")] static extern bool EnumChildWindows(IntPtr hwnd,EnumWindow callback,IntPtr param);
 [DllImport("user32.dll")] static extern bool IsWindowVisible(IntPtr hwnd);
 [DllImport("user32.dll")] static extern bool GetWindowRect(IntPtr hwnd,out BoundsRect rect);
 [DllImport("user32.dll",CharSet=CharSet.Unicode)] static extern int GetClassName(IntPtr hwnd,StringBuilder name,int size);
 [DllImport("user32.dll")] static extern IntPtr GetAncestor(IntPtr hwnd,uint flags);
 [DllImport("user32.dll")] static extern IntPtr WindowFromPoint(Point p);
 static string WindowClass(IntPtr hwnd){
  var name=new StringBuilder(256);GetClassName(hwnd,name,name.Capacity);return name.ToString();
 }
 static Rectangle WindowBox(IntPtr hwnd){
  BoundsRect r;
  return GetWindowRect(hwnd,out r)?Rectangle.FromLTRB(r.Left,r.Top,r.Right,r.Bottom):Rectangle.Empty;
 }
 internal static Rectangle BrowserArea(IntPtr win){
  string cls=WindowClass(win);
  if(!cls.StartsWith("Chrome_WidgetWin_")&&cls!="MozillaWindowClass")return Rectangle.Empty;
  var outer=Rectangle.Intersect(WindowBox(win),Screen.FromHandle(win).WorkingArea);
  Rectangle best=Rectangle.Empty;
  EnumChildWindows(win,(hwnd,param)=>{
   if(IsWindowVisible(hwnd)&&WindowClass(hwnd)=="Chrome_RenderWidgetHostHWND"){
    var b=Rectangle.Intersect(WindowBox(hwnd),outer);
    if(b.Width*b.Height>best.Width*best.Height)best=b;
   }
   return true;
  },IntPtr.Zero);
  if(best.Width<200||best.Height<300){
   // Read only the visible document boundary, never the page contents.
   var el=System.Windows.Automation.AutomationElement.FromPoint(new System.Windows.Point(outer.Left+outer.Width/2,outer.Top+outer.Height/2));
   for(int i=0;el!=null&&i<40;i++,el=System.Windows.Automation.TreeWalker.ControlViewWalker.GetParent(el)){
    if(el.Current.NativeWindowHandle==win.ToInt32())break;
    if(el.Current.ControlType!=System.Windows.Automation.ControlType.Document)continue;
    var b=el.Current.BoundingRectangle;
    if(!b.IsEmpty)best=Rectangle.Intersect(outer,Rectangle.FromLTRB((int)Math.Ceiling(b.Left),(int)Math.Ceiling(b.Top),(int)b.Right,(int)b.Bottom));
   }
  }
  if(best.Height<300||best.Width<200)return Rectangle.Empty;
  best.Width-=Math.Max(16,SystemInformation.VerticalScrollBarWidth);
  return best;
 }
 static async Task<bool> WaitCapture(int ms,Rectangle r,IntPtr win){
  for(int t=0;t<ms;t+=50){
   await Task.Delay(Math.Min(50,ms-t));
   if(StopRequested(r,win))return false;
  }
  return true;
 }
 async void CaptureArea(bool scroll){
  if(capturing||!Enabled)return;
  capturing=true;stripIndex=0;Hide();int first=files.Count;string result="Cancelled";
  try{
   await Task.Delay(350);
   Rectangle r,auto=Rectangle.Empty;
   var target=GetForegroundWindow();
   if(scroll){
    var lookup=Task.Run(()=>BrowserArea(target));
    if(await Task.WhenAny(lookup,Task.Delay(1600))==lookup&&lookup.Status==TaskStatus.RanToCompletion)auto=lookup.Result;
    if(GetForegroundWindow()!=target)auto=Rectangle.Empty;
   }
   using(var pick=new Picker(auto,scroll)){if(pick.ShowDialog()!=DialogResult.OK)return;r=pick.Area;}
   await Task.Delay(350);
   if(scroll&&(r.Height<300||r.Width<150)){result="Choose an area at least 150 x 300 pixels";return;}
   Directory.CreateDirectory(folder);
   var win=GetForegroundWindow();
   string path=Path.Combine(folder,DateTime.Now.ToString("yyyyMMdd-HHmmss-fff"));
   if(!scroll){using(var b=Grab(r))SaveStrip(b,0,path);result="Shot saved";return;}
   Point center=new Point(r.Left+r.Width/2,r.Top+r.Height/2);
   if(win!=target||win==IntPtr.Zero||GetAncestor(WindowFromPoint(center),2)!=win){
    result="Window changed. Bring the page forward and try again";return;
   }
   Cursor.Position=center;
   if(!await WaitCapture(300,r,win)){result="Stopped";return;}
   result=await ScrollPage(r,win,path);
  }catch(Exception e){result=e.Message;}
  finally{capturing=false;RestoreTool();RefreshList(files.Count-1);status.Text=result+"  /  "+(files.Count-first)+" new images";}
 }
 void SaveStrip(Bitmap frame,int cut,string path){
  string file=path+"-"+(++stripIndex).ToString("D3")+".png";
  using(var part=frame.Clone(new Rectangle(0,cut,frame.Width,frame.Height-cut),PixelFormat.Format32bppRgb))part.Save(file,ImageFormat.Png);
  files.Add(file);
 }
 int stripIndex;
 async Task<string> ScrollPage(Rectangle r,IntPtr win,string path){
  int normal=Math.Max(1,Math.Min(3,r.Height/300)),step=normal;
  int idle=0,uncertain=0,weak=0;
  byte[] prev;
  using(var frame=Grab(r)){prev=Pixels(frame);SaveStrip(frame,0,path);}
  string reason="Frame limit reached";
  while(stripIndex<limit){
   if(StopRequested(r,win)){reason="Stopped";break;}
   mouse_event(0x800,0,0,-120*step,UIntPtr.Zero);
   if(!await WaitCapture(delay,r,win))return "Stopped";
   int cut=0;
   // Retry the same position before sending another wheel event.
   for(int attempt=0;attempt<2;attempt++){
    using(var frame=Grab(r)){
     byte[] data=Pixels(frame);
     cut=await Task.Run(()=>Overlap(prev,data,r.Width,r.Height));
     if(StopRequested(r,win))return "Stopped";
     if(cut>0&&cut<r.Height||attempt==1){
      if(cut!=r.Height){SaveStrip(frame,cut,path);prev=data;}
      break;
     }
    }
    if(!await WaitCapture(Math.Max(350,delay/2),r,win))return "Stopped";
   }
   if(cut==r.Height){
    if(++idle>=2){reason="No further movement detected";break;}
    step=1;continue;
   }
   idle=0;
   if(cut==0){
    uncertain++;weak++;step=1;
    if(weak>=5){reason="No reliable movement after 5 retries";break;}
   }else{weak=0;step=normal;}
  }
  return reason+(uncertain==0?"":" / Review "+uncertain+" full frames");
 }
 static byte[] Pixels(Bitmap b){
  var bits=b.LockBits(new Rectangle(0,0,b.Width,b.Height),ImageLockMode.ReadOnly,PixelFormat.Format32bppRgb);
  try{byte[] data=new byte[b.Width*b.Height*4];Marshal.Copy(bits.Scan0,data,0,data.Length);return data;}finally{b.UnlockBits(bits);}
 }
 static int Diff(byte[] a,int j,byte[] b,int k){
  return Math.Abs(a[j]-b[k])+Math.Abs(a[j+1]-b[k+1])+Math.Abs(a[j+2]-b[k+2]);
 }
 // Vote with changed pixels so fixed toolbars and uniform backgrounds can't win.
 internal static int Overlap(byte[] a,byte[] b,int w,int h){
  int dx=Math.Max(1,w/55),dy=Math.Max(1,h/84);
  int changed=0,total=0;
  for(int y=2;y<h-2;y+=dy)
  for(int x=w/30;x<w-w/30;x+=dx){
   int k=4*(y*w+x);total++;
   if(Diff(a,k,b,k)>30)changed++;
  }
  if(changed<=Math.Max(2,total/1000))return h;
  double best=0;int shift=0;
  for(int d=1;d<=h*9/10;d++){
   int votes=0,eligible=0,rows=0,all=0,good=0;
   for(int y=2;y<h-d-2;y+=dy){
    int hits=0;
    for(int x=w/30;x<w-w/30;x+=dx){
     int k=4*(y*w+x),j=k+4*d*w;
     int delta=Diff(a,j,b,k);
     all++;
     if(delta<30)good++;
     if(Diff(a,k,b,k)<=30)continue;
     eligible++;
     if(delta<24)hits++;
    }
    votes+=hits;
    if(hits>=2)rows++;
   }
   if(rows<3||votes<12||good<all*.48)continue;
   double ratio=(double)votes/(eligible+8);
   double score=ratio*Math.Sqrt(votes);
   if(ratio>.36&&score>best){best=score;shift=d;}
  }
  if(shift>0)return h-shift;
  // Small isolated animations at the end of a page shouldn't produce endless copies.
  return changed<total*.016?h:0;
 }

}
class Picker:Form{
 public Rectangle Area;
 Point anchor;bool dragging;
 Rectangle suggested;
 bool scrollMode;
 public Picker(Rectangle auto,bool scroll){
  scrollMode=scroll;
  suggested=auto;
  if(!suggested.IsEmpty)suggested.Offset(-SystemInformation.VirtualScreen.Left,-SystemInformation.VirtualScreen.Top);
  StartPosition=FormStartPosition.Manual;FormBorderStyle=FormBorderStyle.None;Bounds=SystemInformation.VirtualScreen;
  TopMost=true;ShowInTaskbar=false;Cursor=Cursors.Cross;BackColor=Color.Black;Opacity=scroll ? .64 : .36;DoubleBuffered=true;
  KeyDown+=(s,e)=>{if(e.KeyCode==Keys.Escape)DialogResult=DialogResult.Cancel;else if(e.KeyCode==Keys.Enter&&!suggested.IsEmpty)AcceptPage();};
  MouseDown+=(s,e)=>{if(e.Button==MouseButtons.Left){Area=Rectangle.Empty;anchor=e.Location;dragging=true;Capture=true;}else DialogResult=DialogResult.Cancel;};
  MouseMove+=(s,e)=>{if(dragging){Area=Rectangle.FromLTRB(Math.Min(anchor.X,e.X),Math.Min(anchor.Y,e.Y),Math.Max(anchor.X,e.X),Math.Max(anchor.Y,e.Y));Invalidate();}};
  MouseUp+=(s,e)=>{if(!dragging)return;Capture=false;dragging=false;if(Area.Width<6&&Area.Height<6&&suggested.Contains(e.Location)){AcceptPage();return;}Area.Offset(Left,Top);DialogResult=Area.Width>=8&&Area.Height>=8?DialogResult.OK:DialogResult.Cancel;};
 }
 void AcceptPage(){Area=suggested;Area.Offset(Left,Top);DialogResult=DialogResult.OK;}
 protected override void OnPaint(PaintEventArgs e){
  if(!dragging&&scrollMode){
   if(!suggested.IsEmpty){
    e.Graphics.FillRectangle(Brushes.SteelBlue,suggested);
    using(var border=new Pen(Color.Cyan,6))e.Graphics.DrawRectangle(border,suggested);
   }
   var at=PointToClient(Screen.FromPoint(Cursor.Position).WorkingArea.Location);
   string msg=suggested.IsEmpty?"Drag over the scrolling area":"Click the highlighted page or press Enter   /   Drag for a custom area";
   using(var font=new Font("Segoe UI",12,FontStyle.Bold)){
    var rect=new Rectangle(at.X+10,at.Y+10,660,75);
    e.Graphics.FillRectangle(Brushes.Black,rect);
    e.Graphics.DrawString(msg+"\nAuto-scroll saves visible pixels to Pictures\\Snibble. Esc stops.",font,Brushes.White,rect);
   }
  }
  if(dragging){e.Graphics.FillRectangle(Brushes.White,Area);e.Graphics.DrawRectangle(Pens.Blue,Area);}
 }
}

// Combine consecutive strips from one scroll run. Independent images start new pages.
class Pdf {
 Stream output;
 List<long> offsets=new List<long>{0,0,0};
 List<int> pages=new List<int>();
 void Text(string s){byte[] bytes=Encoding.ASCII.GetBytes(s);output.Write(bytes,0,bytes.Length);}
 void Begin(int n){
  if(n==offsets.Count)offsets.Add(0);
  offsets[n]=output.Position;Text(n+" 0 obj\n");
 }
 void Page(Bitmap image,int used){
  int width=image.Width;
  int height=Math.Max(1,(int)Math.Round(595.0*used/width));
  int id=offsets.Count;pages.Add(id);
  Begin(id);Text("<< /Type /Page /Parent 2 0 R /MediaBox [0 0 595 "+height+"] /Resources << /XObject << /Im "+(id+1)+" 0 R >> >> /Contents "+(id+2)+" 0 R >>\nendobj\n");
  Begin(id+1);
  using(var crop=image.Clone(new Rectangle(0,0,width,used),PixelFormat.Format24bppRgb))
  using(var mem=new MemoryStream()){
   crop.Save(mem,ImageFormat.Jpeg);
   Text("<< /Type /XObject /Subtype /Image /Width "+width+" /Height "+used+" /ColorSpace /DeviceRGB /BitsPerComponent 8 /Filter /DCTDecode /Length "+mem.Length+" >>\nstream\n");
   mem.WriteTo(output);Text("\nendstream\nendobj\n");
  }
  string draw="q 595 0 0 "+height+" 0 0 cm /Im Do Q\n";
  Begin(id+2);Text("<< /Length "+draw.Length+" >>\nstream\n"+draw+"endstream\nendobj\n");
 }
 static string Group(string path){
  string key=Path.GetFileNameWithoutExtension(path);
  if(System.Text.RegularExpressions.Regex.IsMatch(key,@"^\d{8}-\d{6}-\d{3}-\d{2,3}$"))return Path.Combine(Path.GetDirectoryName(path),key.Substring(0,key.LastIndexOf('-')));
  return null;
 }
 void Render(List<string> files){
  Text("%PDF-1.4\n");
  int i=0;
  while(i<files.Count){
   string group=Group(files[i]);
   int width;
   using(var img=Image.FromFile(files[i]))width=Math.Min(4096,img.Width);
   int capacity=Math.Max(1,(int)(width*1.414));
   using(var page=new Bitmap(width,capacity,PixelFormat.Format24bppRgb))
   using(var g=Graphics.FromImage(page)){
    int used=0;
    do{
     using(var src=Image.FromFile(files[i++])){
      int full=Math.Max(1,(int)Math.Round(src.Height*(double)width/src.Width));
      for(int y=0;y<full;){
       int rows=Math.Min(capacity-used,full-y);
       g.FillRectangle(Brushes.White,0,used,width,rows);
       g.DrawImage(src,new Rectangle(0,used,width,rows),0f,(float)y*src.Height/full,(float)src.Width,(float)rows*src.Height/full,GraphicsUnit.Pixel);
       y+=rows;used+=rows;
       if(used==capacity){g.Flush();Page(page,used);used=0;}
      }
     }
    }while(group!=null&&i<files.Count&&Group(files[i])==group);
    if(used>0){g.Flush();Page(page,used);}
   }
  }
  Begin(1);Text("<< /Type /Catalog /Pages 2 0 R >>\nendobj\n");
  Begin(2);Text("<< /Type /Pages /Count "+pages.Count+" /Kids [");
  foreach(int p in pages)Text(p+" 0 R ");
  Text("] >>\nendobj\n");
  long pos=output.Position;
  Text("xref\n0 "+offsets.Count+"\n0000000000 65535 f \n");
  for(int j=1;j<offsets.Count;j++)Text(offsets[j].ToString("D10")+" 00000 n \n");
  Text("trailer\n<< /Size "+offsets.Count+" /Root 1 0 R >>\nstartxref\n"+pos+"\n%%EOF\n");
 }
 public static void Write(string path,List<string> files){
  using(var stream=File.Create(path)){Pdf writer=new Pdf();writer.output=stream;writer.Render(files);}
 }
}
