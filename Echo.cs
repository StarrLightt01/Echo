using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Reflection;

class Echo : Form {
 [StructLayout(LayoutKind.Sequential)] struct Input { public uint size,time; }
 [StructLayout(LayoutKind.Sequential,Pack=1)] struct Blend { public byte op,flags,alpha,format; }
 [DllImport("user32")] static extern bool GetLastInputInfo(ref Input info);
 [DllImport("user32")] static extern bool SetProcessDPIAware();
 [DllImport("user32",SetLastError=true)] static extern bool UpdateLayeredWindow(IntPtr w,IntPtr dc,ref Point dst,ref Size sz,IntPtr src,ref Point origin,uint key,ref Blend blend,uint flags);
 [DllImport("gdi32")] static extern IntPtr CreateCompatibleDC(IntPtr dc);
 [DllImport("gdi32")] static extern IntPtr SelectObject(IntPtr dc,IntPtr obj);
 [DllImport("gdi32")] static extern bool DeleteObject(IntPtr obj);
 [DllImport("gdi32")] static extern bool DeleteDC(IntPtr dc);
 protected override CreateParams CreateParams { get { var p=base.CreateParams;p.ExStyle|=0x08080080;return p;} }
 protected override bool ShowWithoutActivation {get{return true;}}
 readonly System.IO.Stream stream=Assembly.GetExecutingAssembly().GetManifestResourceStream("Echo.png");
 Bitmap sheet;
 readonly Stopwatch clock=Stopwatch.StartNew();
 readonly Timer timer=new Timer{Interval=25};
 readonly Random rng=new Random();
 readonly ContextMenuStrip menu=new ContextMenuStrip();
 NotifyIcon tray;
 double x,y,gx,gy;
 long last,changed=-10000,next,action=-10000;
 int width=120, reaction=3,clicks,shown=-1;
 bool follow=true,paused,held,drag;
 Point mouse,down,offset;
 int H {get{return width*13/12;}}
 static uint Idle(){
  var i=new Input{size=8};
  return GetLastInputInfo(ref i)?unchecked((uint)Environment.TickCount-i.time):0;
 }
 static int Gaze(double dx,double dy){
  int a=((int)Math.Round(Math.Atan2(dx,-dy)*8/Math.PI)+16)%16;
  return 72+a;
 }
 static double Bound(double n,double lo,double hi){return Math.Max(lo,Math.Min(hi,n));}
 void Place(Rectangle r){
  x=Bound(x,r.Left,r.Right-width);y=Bound(y,r.Top,r.Bottom-H);
 }
 void Home(){
  var r=Screen.FromPoint(Cursor.Position).WorkingArea;
  x=r.Right-width-40;y=r.Bottom-H-12;Place(r);
  gx=x;gy=y;next=clock.ElapsedMilliseconds+1600;mouse=Cursor.Position;changed=-10000;
  shown=-1;Draw(0,0);
 }
 Echo(){
  sheet=new Bitmap(stream);Text="Echo";FormBorderStyle=FormBorderStyle.None;
  ShowInTaskbar=false;TopMost=true;StartPosition=FormStartPosition.Manual;
  AutoScaleMode=AutoScaleMode.None;Icon=Icon.ExtractAssociatedIcon(Application.ExecutablePath);
  var f=new ToolStripMenuItem("Follow cursor"){Checked=true,CheckOnClick=true};
  f.Click+=delegate{follow=f.Checked;gx=x;gy=y;changed=clock.ElapsedMilliseconds;};
  var p=new ToolStripMenuItem("Stay in place"){CheckOnClick=true};
  p.Click+=delegate{paused=p.Checked;gx=x;gy=y;};
  menu.Items.Add(f);menu.Items.Add(p);
  var sizes=new ToolStripMenuItem("Size");
  foreach(int n in new[]{84,120,168,216}){
   int v=n;var item=new ToolStripMenuItem(n+" px"){Checked=n==width};
   item.Click+=delegate{foreach(ToolStripMenuItem t in sizes.DropDownItems)t.Checked=t==item;
    x+=(width-v)/2.0;y+=H;width=v;y-=H;gx=x;gy=y;shown=-1;};
   sizes.DropDownItems.Add(item);
  }
  menu.Items.Add(sizes);menu.Items.Add("Bring Echo here",null,delegate{Home();});
  menu.Items.Add(new ToolStripSeparator());menu.Items.Add("Exit Echo",null,delegate{Close();});
  tray=new NotifyIcon{Icon=Icon,Text="Echo  •  Right-click for options",ContextMenuStrip=menu};
  tray.DoubleClick+=delegate{Home();};
  MouseDown+=delegate(object o,MouseEventArgs e){
   if(e.Button==MouseButtons.Right){menu.Show(Cursor.Position);return;}
   if(e.Button!=MouseButtons.Left)return;
   held=true;drag=false;down=Cursor.Position;offset=e.Location;Capture=true;
  };
  MouseMove+=delegate{if(held)MovePet(Cursor.Position);};
  MouseUp+=delegate(object o,MouseEventArgs e){if(held&&e.Button==MouseButtons.Left)ReleasePet();};
  MouseCaptureChanged+=delegate{if(!Capture&&held)ReleasePet();};
  timer.Tick+=delegate{Step(clock.ElapsedMilliseconds,Cursor.Position,Idle());};
 }
 void MovePet(Point m){
  if(Math.Abs(m.X-down.X)+Math.Abs(m.Y-down.Y)>5)drag=true;
  if(!drag)return;x=m.X-offset.X;y=m.Y-offset.Y;Place(Screen.FromPoint(m).WorkingArea);
  Draw(6*8+2,0);
 }
 void ReleasePet(){
  held=false;Capture=false;
  if(!drag){reaction=new[]{3,4,8,4}[clicks++%4];action=clock.ElapsedMilliseconds;}
  gx=x;gy=y;next=clock.ElapsedMilliseconds+3000;mouse=Cursor.Position;changed=-10000;
 }
 void Step(long now,Point m,uint idle){
  double dt=Math.Min(0.08,Math.Max(0,now-last)/1000.0);last=now;
  if(held||menu.Visible)return;
  var r=Screen.FromPoint(new Point((int)x+width/2,(int)y+H/2)).WorkingArea;
  Place(r);
  if(m!=mouse){mouse=m;changed=now;next=now+4800;gx=x;gy=y;}
  long elapsed=now-action;
  if(elapsed>=0&&elapsed<(reaction==3?700:reaction==4?840:1000)){
   int count=reaction==3?4:reaction==4?5:6;
   Draw(reaction*8+Math.Min(count-1,(int)(elapsed/(reaction==8?150:140))),0);return;
  }
  if(idle>=60000){
   gx=x;gy=y;next=now+2000;Draw(43,(int)Math.Round(2+2*Math.Sin(now/560.0)));return;
  }
  bool chasing=follow&&now-changed<3800;
  double dx=m.X-x-width/2,dy=m.Y-y-H*.52;
  double dist=Math.Sqrt(dx*dx+dy*dy);
  if(chasing){
   double gap=width*.85+28;
   if(dist>gap+3){gx=m.X-width/2-dx*gap/dist;gy=m.Y-H*.52-dy*gap/dist;}
   else{gx=x;gy=y;}
  }else if(now>=next){
   gx=r.Left+rng.Next(Math.Max(1,r.Width-width));gy=r.Bottom-H-rng.Next(0,45);
   next=now+rng.Next(6500,12500);
  }
  gx=Bound(gx,r.Left,r.Right-width);gy=Bound(gy,r.Top,r.Bottom-H);
  double vx=gx-x,vy=gy-y,len=Math.Sqrt(vx*vx+vy*vy);
  if(!paused&&len>2){
   double step=Math.Min(len,dt*(chasing?Math.Min(560,120+len*1.3):93));
   x+=vx*step/len;y+=vy*step/len;
   Draw((vx<0?16:8)+(int)(now/(chasing?88:119)%8),0);
  }else if(chasing&&dist>12)Draw(Gaze(dx,dy),0);
  else{
   int t=(int)(now%3400);Draw(t<2400?0:t<2560?1:t<2660?2:t<2750?3:t<2890?4:5,0);
  }
 }
 void Draw(int frame,int breath){
  var pos=new Point((int)Math.Round(x),(int)Math.Round(y));
  int key=frame*10+breath;
  if(shown==key){if(Location!=pos)Location=pos;return;}
  var size=new Size(width,H);var origin=new Point();
  var blend=new Blend{alpha=255,format=1};
  using(var b=new Bitmap(width,H,PixelFormat.Format32bppPArgb)){
   using(var g=Graphics.FromImage(b)){
    g.InterpolationMode=InterpolationMode.HighQualityBicubic;
    g.DrawImage(sheet,new Rectangle(0,breath,width,H-breath),new Rectangle(frame%8*192,frame/8*208,192,208),GraphicsUnit.Pixel);
   }
   IntPtr dc=CreateCompatibleDC(IntPtr.Zero),bmp=b.GetHbitmap(Color.FromArgb(0)),old=SelectObject(dc,bmp);
   try{if(!UpdateLayeredWindow(Handle,IntPtr.Zero,ref pos,ref size,dc,ref origin,0,ref blend,2))
     throw new System.ComponentModel.Win32Exception(Marshal.GetLastWin32Error());shown=key;}
   finally{SelectObject(dc,old);DeleteObject(bmp);DeleteDC(dc);}
  }
 }
 protected override void OnLoad(EventArgs e){base.OnLoad(e);Home();tray.Visible=true;timer.Start();}
 protected override void Dispose(bool disposing){
  if(disposing){timer.Dispose();tray.Dispose();menu.Dispose();sheet.Dispose();stream.Dispose();}
  base.Dispose(disposing);
 }
 void Test(){
  Home();var m=mouse;double start=x;
  gx=x-120;Step(500,m,0);if(x>=start)throw new Exception("Walk "+start+" to "+x);
  double beforeFollow=x;m=new Point((int)x-300,(int)y);Step(600,m,0);if(shown/10!=22 || x>=beforeFollow)throw new Exception("Follow frame "+shown+" position "+x+","+y);
  Step(700,m,60001);if(shown/10!=43)throw new Exception("Sleep");
  held=true;ReleasePet();Step(action+10,m,0);if(shown/10!=24)throw new Exception("Wave");
  ReleasePet();Step(action+290,m,0);if(shown/10!=34)throw new Exception("Jump");
  for(int i=0;i<16;i++)Draw(72+i,0);
  if(Gaze(0,-1)!=72||Gaze(-1,0)!=84||Gaze(1,0)!=76||Gaze(0,1)!=80)throw new Exception("Gaze");
 }
 [STAThread] static int Main(string[] args){
  SetProcessDPIAware();Application.EnableVisualStyles();
  if(args.Length==1&&args[0]=="--test"){
   try{using(var app=new Echo())app.Test();return 0;}
   catch(Exception e){System.IO.File.WriteAllText("Echo-test.log",e.ToString());return 1;}
  }
  bool first;
  using(var mutex=new System.Threading.Mutex(true,@"Local\EchoDesktopMoth_6b2df7f5",out first)){
   if(first)using(var app=new Echo()) Application.Run(app);
  }
  return 0;
 }
}


