using System;
using System.IO;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;

class Reticle:Form {
 public Bitmap art;
 protected override bool ShowWithoutActivation {get{return true;}}
 protected override CreateParams CreateParams {get{var c=base.CreateParams;c.ExStyle|=0x80000|0x20|0x80|0x08000000;return c;}}
 public Reticle(){
  FormBorderStyle=FormBorderStyle.None;ShowInTaskbar=false;TopMost=true;StartPosition=FormStartPosition.Manual;
  BackColor=TransparencyKey=Color.FromArgb(1,2,3);ClientSize=new Size(129,129);
 }
 protected override void OnPaint(PaintEventArgs a){if(art!=null)a.Graphics.DrawImageUnscaled(art,0,0);}
}
class Sightline:Form {
 [DllImport("user32.dll")]static extern bool SetProcessDpiAwarenessContext(IntPtr v);
 [DllImport("user32.dll")]static extern bool RegisterHotKey(IntPtr h,int id,uint mods,uint key);
 [DllImport("user32.dll")]static extern bool UnregisterHotKey(IntPtr h,int id);
 [DllImport("user32.dll")]static extern IntPtr GetForegroundWindow();
 [DllImport("user32.dll",CharSet=CharSet.Unicode)]static extern int GetWindowText(IntPtr h,StringBuilder name,int n);
 [DllImport("user32.dll")]static extern bool GetClientRect(IntPtr h,out Rectangle r);
 [DllImport("user32.dll")]static extern bool ClientToScreen(IntPtr h,ref Point p);
 [DllImport("user32.dll")]static extern bool SetWindowPos(IntPtr h,IntPtr order,int x,int y,int w,int ht,uint flags);
 Reticle layer=new Reticle();
 Bitmap png;
 Color ink=Color.FromArgb(61,255,86);
 PictureBox preview=new PictureBox();
 ComboBox mode=new ComboBox();
 CheckBox edge=new CheckBox(),only=new CheckBox();
 Button toggle,colour;
 Label state,sizeLabel,sizeValue;
 TrackBar size,gap,width;
 bool on=true,ready;
 string file=Path.Combine(AppDomain.CurrentDomain.BaseDirectory,"Sightline.settings");
 System.Windows.Forms.Timer timer=new System.Windows.Forms.Timer();
 T Put<T>(T c,int x,int y,int w,int h,string t) where T:Control{
  c.SetBounds(x,y,w,h);c.Text=t;c.ForeColor=ForeColor;Controls.Add(c);return c;
 }
 Label LabelAt(int x,int y,int w,string s){return Put(new Label(),x,y,w,24,s);}
 Button ActionAt(int x,int y,int w,string s,EventHandler click){
  Button b=Put(new Button(),x,y,w,36,s);b.FlatStyle=FlatStyle.Flat;b.FlatAppearance.BorderSize=0;
  b.BackColor=Color.FromArgb(39,57,79);b.Click+=click;b.Cursor=Cursors.Hand;return b;
 }
 TrackBar Slider(int y,string name,int low,int high,int val){
  var label=LabelAt(22,y+5,91,name);if(y==256)sizeLabel=label;Label n=LabelAt(344,y+5,56,"");
  if(y==256)sizeValue=n;
  TrackBar b=Put(new TrackBar(),112,y,228,32,"");b.TickStyle=TickStyle.None;b.AutoSize=false;
  b.Minimum=low;b.Maximum=high;b.Value=val;b.ValueChanged+=delegate{n.Text=(size==b && mode.SelectedIndex==4?b.Value*4+1:b.Value)+" px";Draw();};
  n.Text=val+" px";return b;
 }
 public Sightline(){
  Text="Sightline  |  CS 1.6  |  A project by MA";StartPosition=FormStartPosition.CenterScreen;
  ClientSize=new Size(406,567);FormBorderStyle=FormBorderStyle.FixedSingle;MaximizeBox=false;
  AutoScaleMode=AutoScaleMode.None;Font=new Font("Segoe UI",10);BackColor=Color.FromArgb(13,21,32);ForeColor=Color.WhiteSmoke;
  var title=Put(new Label(),22,15,175,34,"Sightline");title.Font=new Font("Segoe UI",18,FontStyle.Bold);
  LabelAt(228,24,160,"A project by MA").ForeColor=Color.Aquamarine;
  state=LabelAt(23,54,368,"");
  Put(preview,22,83,362,113,"");preview.BackColor=Color.FromArgb(26,41,57);preview.SizeMode=PictureBoxSizeMode.CenterImage;
  preview.Paint+=delegate(object sender,PaintEventArgs e){e.Graphics.DrawString("3x preview",Font,Brushes.LightSteelBlue,9,7);};
  Put(mode,22,210,220,32,"");mode.DropDownStyle=ComboBoxStyle.DropDownList;mode.BackColor=Color.FromArgb(39,57,79);
  mode.Items.AddRange(new string[]{"Cross + dot","Solid cross","Dot","Ring + dot","Custom PNG"});mode.SelectedIndex=0;
  ActionAt(252,206,132,"Import PNG",delegate{Import();});
  size=Slider(256,"Arm length",1,24,5);gap=Slider(297,"Gap",0,16,3);width=Slider(338,"Thickness",1,6,1);
  colour=ActionAt(22,380,114,"Color",delegate{using(var c=new ColorDialog()){c.Color=ink;c.FullOpen=true;if(c.ShowDialog()==DialogResult.OK){ink=c.Color;Draw();}}});
  Put(edge,154,380,100,36,"Outline");edge.Checked=true;
  ActionAt(270,380,114,"Reset",delegate{mode.SelectedIndex=0;ink=Color.FromArgb(61,255,86);size.Value=5;gap.Value=3;width.Value=1;edge.Checked=true;only.Checked=true;on=true;Draw();});
  Put(only,22,424,365,31,"Only show over Counter-Strike 1.6");only.Checked=true;
  toggle=ActionAt(22,465,202,"",delegate{on=!on;Draw();});toggle.BackColor=Color.FromArgb(24,97,181);
  ActionAt(235,465,149,"Exit",delegate{Close();});
  var help=Put(new Label(),22,512,365,50,"Minimize to keep playing. Close to remove the overlay. Use windowed mode if needed.");help.ForeColor=Color.LightSteelBlue;
  try{
   var v=File.ReadAllLines(file);if(v.Length==7){
    size.Value=int.Parse(v[1]);gap.Value=int.Parse(v[2]);width.Value=int.Parse(v[3]);edge.Checked=bool.Parse(v[4]);ink=Color.FromArgb(int.Parse(v[5]));
    int m=int.Parse(v[0]);if(m==4)LoadPng(v[6]);mode.SelectedIndex=m;
   }
  }catch{mode.SelectedIndex=0;}
  mode.SelectedIndexChanged+=delegate{if(mode.SelectedIndex==4&&png==null){mode.SelectedIndex=0;Import();}Draw();};
  edge.CheckedChanged+=delegate{Draw();};only.CheckedChanged+=delegate{Draw();};
  Shown+=delegate{bool key=RegisterHotKey(Handle,1,0x4003,0x58);
   if(!key)help.Text="Ctrl+Alt+X is busy. Use the toggle button instead. Close to exit.";
   ready=true;Draw();timer.Interval=180;timer.Tick+=delegate{Place();};timer.Start();};
  FormClosed+=delegate{timer.Stop();UnregisterHotKey(Handle,1);layer.Close();
   try{File.WriteAllLines(file,new string[]{mode.SelectedIndex.ToString(),size.Value.ToString(),gap.Value.ToString(),width.Value.ToString(),edge.Checked.ToString(),ink.ToArgb().ToString(),path});}catch{}};
 }
 string path="";
 void LoadPng(string f){
  if(new FileInfo(f).Length>8388608)throw new IOException();
  using(var a=Image.FromFile(f)){
   if(a.RawFormat.Guid!=System.Drawing.Imaging.ImageFormat.Png.Guid||a.Width>2048||a.Height>2048)throw new IOException();
   Bitmap next=new Bitmap(a);if(png!=null)png.Dispose();png=next;path=f;
  }
 }
 void Import(){
  using(var d=new OpenFileDialog()){d.Filter="PNG image|*.png";if(d.ShowDialog()!=DialogResult.OK)return;
   try{LoadPng(d.FileName);mode.SelectedIndex=4;Draw();}catch{MessageBox.Show("Choose a valid PNG up to 2048 x 2048 and 8 MB.");}}
 }
 void Shape(Graphics g,Color c,int border){
  int w=width.Value,l=size.Value,h=gap.Value,m=mode.SelectedIndex,b=64-w/2;
  using(var brush=new SolidBrush(c)){
   if(m==0||m==1){
    int a=m==1?0:h;
    foreach(int x in new int[]{b-a-l,b+w+a}){
     g.FillRectangle(brush,x-border,b-border,l+2*border,w+2*border);
     g.FillRectangle(brush,b-border,x-border,w+2*border,l+2*border);
    }
   }
   if(m==3){int r=h+l;using(var pen=new Pen(c,w+2*border))g.DrawEllipse(pen,64-r,64-r,2*r,2*r);}
   g.FillRectangle(brush,b-border,b-border,w+2*border,w+2*border);
  }
 }
 void Draw(){
  if(!ready)return;
  bool custom=mode.SelectedIndex==4;
  width.Enabled=edge.Enabled=colour.Enabled=!custom;gap.Enabled=mode.SelectedIndex==0||mode.SelectedIndex==3;size.Enabled=mode.SelectedIndex!=2;
  sizeValue.Text=(custom?size.Value*4+1:size.Value)+" px";
  sizeLabel.Text=custom?"PNG scale":"Arm length";
  colour.ForeColor=ink;toggle.Text=(on?"Hide":"Show")+"  Ctrl+Alt+X";
  Bitmap a=new Bitmap(129,129);
  using(var g=Graphics.FromImage(a)){
   if(custom&&png!=null){
    float scale=(size.Value*4+1f)/Math.Max(png.Width,png.Height);
    int w=Math.Max(1,(int)Math.Round(scale*png.Width)),h=Math.Max(1,(int)Math.Round(scale*png.Height));
    g.DrawImage(png,64-w/2,64-h/2,w,h);
   }else{if(edge.Checked)Shape(g,Color.Black,1);Shape(g,ink,0);}
  }
  Bitmap zoom=new Bitmap(387,387);using(var g=Graphics.FromImage(zoom)){g.InterpolationMode=InterpolationMode.NearestNeighbor;g.PixelOffsetMode=PixelOffsetMode.Half;g.DrawImage(a,0,0,387,387);}
  var old=preview.Image;preview.Image=zoom;if(old!=null)old.Dispose();
  old=layer.art;layer.art=a;layer.Invalidate();if(old!=null)old.Dispose();Place();
 }
 void Place(){
  var h=GetForegroundWindow();var name=new StringBuilder(256);GetWindowText(h,name,256);
  bool cs=name.ToString()=="Counter-Strike";var bounds=Screen.PrimaryScreen.Bounds;
  Point p=new Point(bounds.Left+bounds.Width/2,bounds.Top+bounds.Height/2);Rectangle rc;
  if(cs&&GetClientRect(h,out rc)){p=new Point(rc.Width/2,rc.Height/2);ClientToScreen(h,ref p);}
  bool visible=on&&(!only.Checked||cs);
  state.Text=!on?"Hidden":visible?"Active  /  Click-through":"Ready  /  Switch to Counter-Strike";
  state.ForeColor=on?Color.Aquamarine:Color.Silver;
  if(!visible){layer.Hide();return;}
  if(!layer.Visible){layer.Location=new Point(p.X-64,p.Y-64);layer.Show();}
  SetWindowPos(layer.Handle,new IntPtr(-1),p.X-64,p.Y-64,0,0,0x11);
 }
 protected override void WndProc(ref Message m){if(m.Msg==0x312&&m.WParam.ToInt32()==1){on=!on;Draw();}base.WndProc(ref m);}
 [STAThread] static int Main(string[] args){
  try{SetProcessDpiAwarenessContext(new IntPtr(-4));}catch{}
  Application.EnableVisualStyles();
  if(args.Length>0&&args[0]=="--test"){
   using(var s=new Sightline()){
    s.ready=true;s.on=false;s.png=new Bitmap(9,9);s.png.SetPixel(4,4,Color.Red);
    for(int i=0;i<5;i++){s.mode.SelectedIndex=i;s.Draw();if(s.layer.art.GetPixel(64,64).A==0)return 5;}
    s.mode.SelectedIndex=0;s.size.Value=5;s.width.Value=1;s.gap.Value=2;s.edge.Checked=false;s.Draw();
    if(s.layer.art.GetPixel(65,64).A!=0||s.layer.art.GetPixel(67,64).A==0)return 6;
    s.only.Checked=false;s.on=true;s.Draw();Application.DoEvents();if(!s.layer.Visible)return 7;s.layer.Close();
   }return 0;
  }
  bool first;using(var mutex=new Mutex(true,"Local\\SightlineCS16",out first)){if(!first)return 1;Application.Run(new Sightline());}return 0;
 }
}


