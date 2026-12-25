using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Reflection;

using System.IO;
using System.Collections.Generic;
using System.Linq;
[assembly: AssemblyTitle("Starlight Companions")]
[assembly: AssemblyProduct("Starlight Companions")]
[assembly: AssemblyVersion("0.3.0.0")]

class Companion : Form {
 const string Title="Starlight Companions";
 static string root=Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),"Starlight Companions");
 static string Library {get{return Path.Combine(root,"Pets");}}
 static readonly List<Companion> pets=new List<Companion>();
 static readonly Random rng=new Random();
 static readonly Icon mascot=Icon.ExtractAssociatedIcon(Application.ExecutablePath);
 static Form picker;
 static NotifyIcon tray;
 static bool exiting;
 string pet;
 // The pipe cannot appear in an imported Windows filename. Empty remains Echo for old sessions.
 static readonly string[] builtins={"","|Halo","|Sol","|Vesper"};
 static readonly string[] titles={"Echo","Halo","Sol","Vesper"};
 static readonly string[] kinds={"Original mascot","Moon rabbit","Sun axolotl","Foxfire guardian"};
 static string LabelFor(string name){
  int k=Array.IndexOf(builtins,name);
  if(k>=0)return titles[k];
  return titles.Contains(name,StringComparer.OrdinalIgnoreCase)?name+" (imported)":name;
 }
 static Bitmap ReadSheet(Stream source){
  byte[] header=new byte[24];
  if(source.Length>20*1024*1024 || source.Read(header,0,24)!=24 ||
     BitConverter.ToString(header,0,8)!="89-50-4E-47-0D-0A-1A-0A" ||
     BitConverter.ToString(header,12,8)!="49-48-44-52-00-00-06-00" ||
     (BitConverter.ToString(header,20,4)!="00-00-07-50" && BitConverter.ToString(header,20,4)!="00-00-08-F0"))
    throw new InvalidDataException("Choose a transparent PNG under 20 MiB, 1536 x 1872 or 1536 x 2288 pixels.");
  source.Position=0;
  using(var img=new Bitmap(source)){
   if(img.Width!=1536 || (img.Height!=1872 && img.Height!=2288))throw new InvalidDataException("Incorrect sheet size.");
   int[] counts={6,8,8,4,5,8,6,6,6,8,8};
   for(int row=0;row<img.Height/208;row++)for(int col=0;col<counts[row];col++){
    int visible=0,clear=0;
    for(int j=2;j<208;j+=6)for(int i=2;i<192;i+=6){
     int alpha=img.GetPixel(col*192+i,row*208+j).A;
     if(alpha>32)visible++;
     if(alpha==0)clear++;
    }
    if(visible<5 || clear<5)throw new InvalidDataException("Missing artwork or transparency in row "+(row+1)+", frame "+(col+1)+".");
   }
   return new Bitmap(img);
  }
 }
 static Bitmap LoadPet(string name){
  int k=Array.IndexOf(builtins,name);
  if(k>=0){
   using(var source=Assembly.GetExecutingAssembly().GetManifestResourceStream(titles[k]+".png"))
    return ReadSheet(source);
  }
  if(name==null||name!=Path.GetFileName(name)||name.IndexOfAny(Path.GetInvalidFileNameChars())>=0)throw new InvalidDataException("Invalid pet name.");
  using(Stream file=File.OpenRead(Path.Combine(Library,name+".png")))
   return ReadSheet(file);
 }
 static string Import(string file){
  Directory.CreateDirectory(Library);
  string stem=Path.GetFileNameWithoutExtension(file).Trim();
  if(stem.Length==0)stem="Pet";
  if(stem.Length>50)stem=stem.Substring(0,50);
  string name=stem;
  for(int i=2;titles.Contains(name,StringComparer.OrdinalIgnoreCase)||File.Exists(Path.Combine(Library,name+".png"));i++)name=stem+" ("+i+")";
  using(var input=File.OpenRead(file))
  using(var clean=ReadSheet(input)){
   string path=Path.Combine(Library,name+".png");
   using(var output=new FileStream(path,FileMode.CreateNew,FileAccess.Write))clean.Save(output,ImageFormat.Png);
  }
  return name;
 }
 static void SavePets(){
  if(exiting)return;
  try{Directory.CreateDirectory(root);File.WriteAllLines(Path.Combine(root,"desktop.txt"),pets.Select(a=>"+"+a.pet).ToArray());}
  catch(IOException){}catch(UnauthorizedAccessException){}
 }
 static void Report(Exception e){MessageBox.Show(picker,e.Message,Title,MessageBoxButtons.OK,MessageBoxIcon.Warning);}
 static Companion AddPet(string name){
  var c=new Companion(name);pets.Add(c);
  c.FormClosed+=delegate{pets.Remove(c);SavePets();};
  c.Show();SavePets();return c;
 }
 void Switch(string name){
  Bitmap b=LoadPet(name);var old=sheet;sheet=b;pet=name;Text=LabelFor(name)+" - "+Title;
  if(old!=null)old.Dispose();shown=-1;
  if(IsHandleCreated)Draw(0,0);
 }
 static void Quit(){SavePets();exiting=true;Application.Exit();}
 static Button ActionButton(string text,int left,int top,int w,bool primary){
  var b=new Button{Text=text,Left=left,Top=top,Width=w,Height=38,FlatStyle=FlatStyle.Flat,
    BackColor=primary?Color.FromArgb(145,238,228):Color.FromArgb(54,65,98),ForeColor=primary?Color.FromArgb(16,30,49):Color.White,Cursor=Cursors.Hand};
  b.FlatAppearance.BorderSize=0;return b;
 }
 static void Choose(Companion target){
  if(picker!=null){picker.Activate();return;}
  var f=new Form{Text=Title,ClientSize=new Size(536,416),StartPosition=FormStartPosition.CenterScreen,
   FormBorderStyle=FormBorderStyle.FixedDialog,MaximizeBox=false,MinimizeBox=false,TopMost=true,Icon=mascot,
   Font=new Font("Segoe UI",10),BackColor=Color.FromArgb(20,26,48),ForeColor=Color.White};
  picker=f;
  var heading=new Label{Text="Pet library",Left=20,Top=15,Width=300,Height=39,Font=new Font("Segoe UI",18,FontStyle.Bold)};
  var info=new Label{Text=pets.Count+" on desktop",Left=310,Top=26,Width=203,TextAlign=ContentAlignment.MiddleRight,ForeColor=Color.PaleTurquoise};
  var list=new ListBox{Left=22,Top=68,Width=220,Height=221,IntegralHeight=false,BorderStyle=BorderStyle.None,ItemHeight=53,
   DrawMode=DrawMode.OwnerDrawFixed,BackColor=Color.FromArgb(32,41,70),ForeColor=Color.White};
  var thumbs=new List<Bitmap>();
  foreach(string id in builtins)using(var img=LoadPet(id))thumbs.Add(img.Clone(new Rectangle(0,0,192,208),PixelFormat.Format32bppArgb));
  list.DrawItem+=delegate(object o,DrawItemEventArgs e){
   if(e.Index<0)return;
   using(var bg=new SolidBrush((e.State&DrawItemState.Selected)!=0?Color.FromArgb(62,85,119):list.BackColor))e.Graphics.FillRectangle(bg,e.Bounds);
   var box=e.Bounds;box.Inflate(-9,0);
   if(e.Index<thumbs.Count){
    e.Graphics.DrawImage(thumbs[e.Index],box.Left,box.Top+2,45,49);
    box.X+=54;box.Width-=54;
   }
   TextRenderer.DrawText(e.Graphics,list.Items[e.Index].ToString(),list.Font,box,Color.White,TextFormatFlags.VerticalCenter|TextFormatFlags.EndEllipsis|TextFormatFlags.NoPrefix);
  };
  var art=new PictureBox{Left=280,Top=64,Width=192,Height=208,SizeMode=PictureBoxSizeMode.Zoom};
  var caption=new Label{Left=251,Top=275,Width=263,Height=42,TextAlign=ContentAlignment.TopCenter,ForeColor=Color.PaleTurquoise};
  var import=ActionButton("Import PNG...",22,302,220,false);
  var hint=new Label{Text="1536 x 1872 or 1536 x 2288",Left=22,Top=347,Width=225,ForeColor=Color.LightSteelBlue};
  var change=ActionButton("Switch pet",256,350,122,false);
  var add=ActionButton("Add to desktop",386,350,128,true);
  f.Controls.AddRange(new Control[]{heading,info,list,art,caption,import,hint,change,add});
  var names=new List<string>(builtins);
  if(Directory.Exists(Library))names.AddRange(Directory.GetFiles(Library,"*.png").Select(a=>Path.GetFileNameWithoutExtension(a)).OrderBy(a=>a));
  foreach(string n in names)list.Items.Add(LabelFor(n));
  Bitmap preview=null;var anim=new Timer{Interval=210};int tick=0;
  anim.Tick+=delegate{
   if(preview==null)return;
   int frame=new[]{0,0,0,0,1,2,3,4,5,0}[tick++%10];
   var old=art.Image;art.Image=preview.Clone(new Rectangle(frame*192,0,192,208),PixelFormat.Format32bppArgb);
   if(old!=null)old.Dispose();
  };
  list.SelectedIndexChanged+=delegate{
   if(list.SelectedIndex<0)return;
   string n=names[list.SelectedIndex];
   if(preview!=null){preview.Dispose();preview=null;}
   if(art.Image!=null){art.Image.Dispose();art.Image=null;}
   try{
    preview=LoadPet(n);tick=0;int index=Array.IndexOf(builtins,n);caption.Text=index>=0?titles[index]+"  /  "+kinds[index]:(preview.Height==2288?"16 gaze directions":"Classic animation");
    change.Enabled=target!=null&&!target.IsDisposed&&target.pet!=n;add.Enabled=true;
   }catch(Exception e){change.Enabled=add.Enabled=false;caption.Text=e.Message;}
  };
  import.Click+=delegate{
   using(var d=new OpenFileDialog{Title="Import a pet sprite sheet",Filter="PNG sprite sheets|*.png",RestoreDirectory=true}){
    if(d.ShowDialog(f)!=DialogResult.OK)return;
    try{string n=Import(d.FileName);names.Add(n);list.Items.Add(n);list.SelectedIndex=names.Count-1;}catch(Exception ex){Report(ex);}
   }
  };
  add.Click+=delegate{try{AddPet(names[list.SelectedIndex]);f.Close();}catch(Exception ex){Report(ex);}};
  change.Click+=delegate{try{target.Switch(names[list.SelectedIndex]);SavePets();f.Close();}catch(Exception ex){Report(ex);}};
  f.FormClosed+=delegate{foreach(var thumb in thumbs)thumb.Dispose();anim.Dispose();if(preview!=null)preview.Dispose();if(art.Image!=null)art.Image.Dispose();picker=null;};
  list.SelectedIndex=Math.Max(0,names.IndexOf(target==null?"":target.pet));anim.Start();f.Show();
 }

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

 Bitmap sheet;
 readonly Stopwatch clock=Stopwatch.StartNew();
 readonly Timer timer=new Timer{Interval=25};

 readonly ContextMenuStrip menu=new ContextMenuStrip();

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
  int index=Math.Max(0,pets.IndexOf(this)),cols=Math.Max(1,(r.Width-40)/(width+16));
  x=r.Right-width-40-index%cols*(width+16);y=r.Bottom-H-12-index/cols*(H+10);Place(r);
  gx=x;gy=y;next=clock.ElapsedMilliseconds+1600;mouse=Cursor.Position;changed=-10000;
  shown=-1;Draw(0,0);
 }
 Companion(string name){
  Switch(name);FormBorderStyle=FormBorderStyle.None;
  ShowInTaskbar=false;TopMost=true;StartPosition=FormStartPosition.Manual;
  AutoScaleMode=AutoScaleMode.None;Icon=mascot;
  menu.Items.Add("Pet library...",null,delegate{Choose(this);});
  menu.Items.Add("Add another copy",null,delegate{try{AddPet(pet);}catch(Exception ex){Report(ex);}});
  menu.Items.Add(new ToolStripSeparator());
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
  menu.Items.Add(sizes);menu.Items.Add("Bring here",null,delegate{Home();});
  menu.Items.Add(new ToolStripSeparator());
  menu.Items.Add("Dismiss this pet",null,delegate{Close();});
  menu.Items.Add("Exit Starlight Companions",null,delegate{Quit();});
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
   if(pets.Count>1){
    double angle=2*Math.PI*pets.IndexOf(this)/pets.Count;
    gap=Math.Max(gap,(width+10)/(2*Math.Sin(Math.PI/pets.Count)));
    gx=m.X-width/2+gap*Math.Cos(angle);gy=m.Y-H*.52+gap*Math.Sin(angle);
   }else if(dist>gap+3){gx=m.X-width/2-dx*gap/dist;gy=m.Y-H*.52-dy*gap/dist;}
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
  if(frame>=72&&sheet.Height==1872)frame=0;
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
 protected override void OnLoad(EventArgs e){base.OnLoad(e);Home();timer.Start();}
 protected override void Dispose(bool disposing){
  if(disposing){timer.Dispose();menu.Dispose();if(sheet!=null)sheet.Dispose();}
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
   try{
    root=Path.Combine(Path.GetTempPath(),"Starlight-"+Guid.NewGuid().ToString("N"));
    using(var app=new Companion("")){
     app.Test();
     foreach(string id in builtins){
      app.Switch(id);
      if(app.sheet.Height!=2288||app.pet!=id)throw new Exception("Packaged sheet "+id);
      for(int j=72;j<88;j++)app.Draw(j,0);
     }
     app.Switch("");

     Directory.CreateDirectory(root);
     string path=Path.Combine(root,"Echo.png");
     app.sheet.Save(path,ImageFormat.Png);
     string n=Import(path);
     if(n!="Echo (2)"||Import(path)==n)throw new Exception("Duplicate names");
     app.Switch(n);
     using(var shortSheet=app.sheet.Clone(new Rectangle(0,0,1536,1872),PixelFormat.Format32bppArgb))shortSheet.Save(path,ImageFormat.Png);
     app.Switch(Import(path));app.Draw(80,0);if(app.shown!=0)throw new Exception("Classic sheet");
     using(var blank=new Bitmap(1536,1872))blank.Save(path,ImageFormat.Png);
     try{Import(path);throw new Exception("Accepted blank sheet");}catch(InvalidDataException){}
     File.WriteAllText(path,"Bad data");
     try{Import(path);throw new Exception("Accepted invalid PNG");}catch(InvalidDataException){}
     var a=AddPet("");var b=AddPet("|Vesper");
     if(a.Location==b.Location||pets.Count!=2||File.ReadAllLines(Path.Combine(root,"desktop.txt")).Length!=2)throw new Exception("Multi-pet layout");
     if(!File.ReadAllLines(Path.Combine(root,"desktop.txt")).Contains("+|Vesper"))throw new Exception("Saved fox");
     Choose(a);if(picker==null)throw new Exception("Library");
     var catalog=picker.Controls.OfType<ListBox>().Single();
     for(int j=0;j<4;j++){
      catalog.SelectedIndex=j;
      if(catalog.Items[j].ToString()!=titles[j]||!picker.Controls.OfType<Button>().Single(item=>item.Text=="Add to desktop").Enabled)throw new Exception("Selection");
     }
     picker.Controls.OfType<Button>().Single(item=>item.Text=="Switch pet").PerformClick();
     if(a.pet!="|Vesper"||picker!=null)throw new Exception("Switch pet");
     a.Close();if(pets.Count!=1||b.IsDisposed)throw new Exception("Dismiss");
     b.Close();
    }
    return 0;
   }
   catch(Exception e){System.IO.File.WriteAllText("Echo-test.log",e.ToString());return 1;}
  }
  bool first;
  using(var mutex=new System.Threading.Mutex(true,@"Local\EchoDesktopMoth_6b2df7f5",out first)){
   if(!first)return 0;
   using(var options=new ContextMenuStrip())
   using(tray=new NotifyIcon{Text=Title,Icon=mascot,ContextMenuStrip=options}){
    options.Items.Add("Pet library...",null,delegate{Choose(null);});
    options.Items.Add("Gather companions",null,delegate{foreach(var c in pets)c.Home();});
    options.Items.Add("Exit Starlight Companions",null,delegate{Quit();});
    tray.DoubleClick+=delegate{Choose(null);};
    tray.Visible=true;
    string[] saved=new string[0];
    try{saved=File.ReadAllLines(Path.Combine(root,"desktop.txt"));}catch(IOException){}catch(UnauthorizedAccessException){}
    foreach(var line in saved)if(line.StartsWith("+"))try{AddPet(line.Substring(1));}catch(Exception){continue;}
    if(pets.Count==0)AddPet("");
    Application.Run();
   }
  }
  return 0;
 }
}
