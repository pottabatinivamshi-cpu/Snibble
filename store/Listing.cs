// Build-only harness. Render the real Windows form using generated sample notes.
using System;
using System.IO;
using System.Drawing;
using System.Drawing.Imaging;
using System.Windows.Forms;
using System.Collections.Generic;
using System.Reflection;

class Listing {
 const BindingFlags Private=BindingFlags.Instance|BindingFlags.NonPublic;
 [STAThread] static void Main(string[] args) {
  Application.EnableVisualStyles();
  Application.SetCompatibleTextRenderingDefault(false);
  using(var app=(Form)Activator.CreateInstance(typeof(Snibble),true)){
   app.Show();
   Application.DoEvents();
   Capture(app,args[0],"01-tools","Capture a region","or a long page","Pick Snip Snap for a single image.\nUse Scrollzilla for scrolling content.");
   var list=(List<string>)typeof(Snibble).GetField("files",Private).GetValue(app);
   string[] names={"Saturday walk","Picnic list","River route"};
   string[] notes={"Meet at the park at 10","Fruit, sandwiches and tea","Follow the trail to the lake"};
   for(int i=0;i<3;i++){
    string path=Path.Combine(Application.StartupPath,names[i]+".png");
    using(var b=new Bitmap(800,390))
    using(var g=Graphics.FromImage(b))
    using(var font=new Font("Segoe UI",50,FontStyle.Bold,GraphicsUnit.Pixel)){
     g.Clear(Color.FromArgb(255,242,208));
     g.DrawString(names[i],font,Brushes.MidnightBlue,39,84);
     g.DrawString(notes[i],font,Brushes.Black,39,194);
     b.Save(path,ImageFormat.Png);
    }
    list.Add(path);
   }
   typeof(Snibble).GetMethod("RefreshList",Private).Invoke(app,new object[]{1});
   app.Refresh();Application.DoEvents();
   Capture(app,args[0],"02-stack","Put your shots","in order","Preview each image, move it up or down,\nthen save the stack as one PDF.");
   app.Close();
  }
 }
 static void Capture(Form app,string dir,string file,string first,string second,string copy) {
  using(var image=new Bitmap(1366,768))
  using(var g=Graphics.FromImage(image))
  using(var ui=new Bitmap(app.Width,app.Height))
  using(var title=new Font("Segoe UI",57,FontStyle.Bold,GraphicsUnit.Pixel))
  using(var body=new Font("Segoe UI",24,GraphicsUnit.Pixel))
  using(var brand=new Font("Segoe UI",28,FontStyle.Bold,GraphicsUnit.Pixel))
  using(var ink=new SolidBrush(Color.FromArgb(41,38,31)))
  using(var blue=new SolidBrush(Color.FromArgb(20,63,240))){
   g.Clear(Color.FromArgb(247,242,234));
   g.TextRenderingHint=System.Drawing.Text.TextRenderingHint.AntiAliasGridFit;
   g.DrawString("Snibble",brand,blue,56,132);
   g.DrawString(first,title,ink,52,244);
   g.DrawString(second,title,ink,52,312);
   g.DrawString(copy,body,ink,56,428);
   app.DrawToBitmap(ui,new Rectangle(Point.Empty,app.Size));
   g.DrawImageUnscaled(ui,1366-ui.Width-46,(768-ui.Height)/2);
   image.Save(Path.Combine(dir,file+".png"),ImageFormat.Png);
  }
 }
}
