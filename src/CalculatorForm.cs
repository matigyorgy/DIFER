using System.Diagnostics;
using System.Drawing.Drawing2D;
using System.Text;
namespace Difer;

public class CalculatorForm:Form {
 static readonly Color Background=Color.FromArgb(20,35,35),CardColor=Color.FromArgb(30,49,49),Ink=Color.FromArgb(239,248,247),Muted=Color.FromArgb(172,197,195),Mint=Color.FromArgb(116,224,202),Line=Color.FromArgb(64,89,88),InputColor=Color.FromArgb(55,65,65),ErrorColor=Color.FromArgb(255,167,156);
 CalculatorMeasurement model=new();bool loading,dirty;string? path;
 readonly ComboBox variant=new(){DropDownStyle=ComboBoxStyle.DropDownList};
 readonly CheckBox whole=new(){Text="Egész %p (a mintakép számítása)",AutoSize=true};
 readonly TextBox name=new(),group=new();readonly DateTimePicker date=new(){Format=DateTimePickerFormat.Short};
 readonly TableLayoutPanel cards=new(){Dock=DockStyle.Top,ColumnCount=3,AutoSize=true};
 readonly List<TextBox> inputs=new();readonly List<Label> leftStates=new(),rightStates=new();readonly List<Meter> meters=new();
 public CalculatorForm(){
  Text="DIFER – Kalkulátor 1.1";Font=new Font("Segoe UI",10);BackColor=Background;ForeColor=Ink;AutoScaleMode=AutoScaleMode.Dpi;
  Size=new Size(1060,960);MinimumSize=new Size(890,660);StartPosition=FormStartPosition.CenterScreen;
  var scroll=new Panel{Dock=DockStyle.Fill,AutoScroll=true};var root=new TableLayoutPanel{Dock=DockStyle.Top,AutoSize=true,ColumnCount=1,Padding=new Padding(22),BackColor=Background};root.ColumnStyles.Add(new ColumnStyle(SizeType.Percent,100));scroll.Controls.Add(root);Controls.Add(scroll);
  root.Controls.Add(Label("DIFER",11,FontStyle.Bold,Mint),0,0);root.Controls.Add(Label("Próbaszámítás",21,FontStyle.Bold),0,1);
  var toolbar=new FlowLayoutPanel{Dock=DockStyle.Top,AutoSize=true,WrapContents=true,Margin=new Padding(0,10,0,10)};
  void Tool(string text,Action action){var b=new Button{Text=text,AutoSize=true,FlatStyle=FlatStyle.Flat,BackColor=CardColor,ForeColor=Ink,Padding=new Padding(9,5,9,5),Margin=new Padding(0,0,8,5),Cursor=Cursors.Hand};b.FlatAppearance.BorderColor=Line;b.Click+=(_,_)=>Safe(action);toolbar.Controls.Add(b);}
  Tool("Új mérés",()=>{if(!Confirm())return;model=new();path=null;Populate();});Tool("Megnyitás",Open);Tool("Mentés",()=>Save(false));Tool("Mentés másként",()=>Save(true));Tool("Jelentés / PDF",Export);Tool("Mintapélda",Example);Tool("Tételes felvétel",()=>new MainForm().Show(this));Tool("Útmutató",Help);root.Controls.Add(toolbar,0,2);
  var meta=new TableLayoutPanel{Dock=DockStyle.Top,ColumnCount=6,AutoSize=true,Margin=new Padding(0,0,0,10)};for(int i=0;i<6;i++)meta.ColumnStyles.Add(new ColumnStyle(SizeType.Percent,i%2==0?10:23.333f));
  void Field(string text,Control control,int col){meta.Controls.Add(Label(text,10),col,0);control.Dock=DockStyle.Fill;control.Margin=new Padding(3,2,12,4);meta.Controls.Add(control,col+1,0);}
  Field("Név / kód",name,0);Field("Csoport",group,2);Field("Mérés napja",date,4);StyleInput(name);StyleInput(group);root.Controls.Add(meta,0,3);
  root.Controls.Add(Label("Mérési változat",10,FontStyle.Bold),0,4);
  var mode=new FlowLayoutPanel{Dock=DockStyle.Top,AutoSize=true,WrapContents=true,Margin=new Padding(0,4,0,14)};variant.Items.AddRange(new object[]{"Teljes DIFER","Rövid DIFER"});variant.Width=180;variant.BackColor=InputColor;variant.ForeColor=Ink;variant.FlatStyle=FlatStyle.Flat;mode.Controls.Add(variant);whole.Margin=new Padding(20,8,0,0);whole.ForeColor=Muted;mode.Controls.Add(whole);root.Controls.Add(mode,0,5);
  cards.ColumnStyles.Add(new ColumnStyle(SizeType.Percent,48));cards.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute,14));cards.ColumnStyles.Add(new ColumnStyle(SizeType.Percent,52));root.Controls.Add(cards,0,6);
  var footer=Label("Az üres mező nem nulla pont. A teljes mérésből számított index csak az összes mező kitöltése után jelenik meg.",9,FontStyle.Regular,Muted);footer.Margin=new Padding(0,14,0,0);root.Controls.Add(footer,0,7);
  variant.SelectedIndexChanged+=(_,_)=>{if(loading)return;model.ShortForm=variant.SelectedIndex==1;BuildCards();dirty=true;RefreshResults();};
  whole.CheckedChanged+=(_,_)=>{if(loading)return;model.WholePercent=whole.Checked;dirty=true;RefreshResults();};
  foreach(var t in new[]{name,group})t.TextChanged+=(_,_)=>{if(!loading){dirty=true;Title();}};date.ValueChanged+=(_,_)=>{if(!loading){dirty=true;Title();}};
  FormClosing+=(_,e)=>{if(!Confirm())e.Cancel=true;};Populate();
 }
 static Label Label(string text,float size,FontStyle style=FontStyle.Regular,Color? color=null)=>new(){Text=text,AutoSize=true,Font=new Font("Segoe UI",size,style),ForeColor=color??Ink,Margin=new Padding(0,2,0,4),Anchor=AnchorStyles.Left};
 static void StyleInput(TextBox t){t.BackColor=InputColor;t.ForeColor=Ink;t.BorderStyle=BorderStyle.FixedSingle;}
 void BuildCards(){
  loading=true;foreach(Control c in cards.Controls.Cast<Control>().ToArray()){cards.Controls.Remove(c);c.Dispose();}inputs.Clear();leftStates.Clear();rightStates.Clear();meters.Clear();
  var fields=Calculator.Fields(model.ShortForm);int leftHeight=52+fields.Length*89,rightHeight=145+fields.Length*77+80;
  var left=new RoundCard{Dock=DockStyle.Top,Height=Math.Max(leftHeight,rightHeight),BackColor=CardColor,Margin=Padding.Empty};var right=new RoundCard{Dock=DockStyle.Top,Height=left.Height,BackColor=CardColor,Margin=Padding.Empty};cards.Controls.Add(left,0,0);cards.Controls.Add(right,2,0);
  var heading=Label("Nyerspontok",14,FontStyle.Bold);heading.Location=new Point(18,16);left.Controls.Add(heading);
  for(int i=0;i<fields.Length;i++){
   int slot=i;var field=fields[i];var row=new TableLayoutPanel{Location=new Point(18,55+i*89),Height=86,Width=left.Width-36,Anchor=AnchorStyles.Left|AnchorStyles.Top|AnchorStyles.Right,ColumnCount=2,RowCount=3};row.ColumnStyles.Add(new ColumnStyle(SizeType.Percent,100));row.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute,80));row.RowStyles.Add(new RowStyle(SizeType.Absolute,35));row.RowStyles.Add(new RowStyle(SizeType.Absolute,21));row.RowStyles.Add(new RowStyle(SizeType.Absolute,27));
   var title=Label(field.Name,10,FontStyle.Bold);title.AutoSize=false;title.Dock=DockStyle.Fill;title.TextAlign=ContentAlignment.BottomLeft;row.Controls.Add(title,0,0);
   var range=Label($"{field.Min}–{field.Max} pont",9,FontStyle.Regular,Muted);row.Controls.Add(range,0,1);
   var status=Label("Nincs értékelve",9);status.AutoSize=false;status.Dock=DockStyle.Fill;row.Controls.Add(status,0,2);leftStates.Add(status);
   var input=new TextBox{Text=model.Scores[i]?.ToString()??"",Width=76,Font=new Font("Segoe UI",12),Margin=new Padding(3,12,0,0),AccessibleName=field.Name,MaxLength=8};StyleInput(input);row.Controls.Add(input,1,0);row.SetRowSpan(input,2);inputs.Add(input);
   input.TextChanged+=(_,_)=>{if(loading)return;ReadInput(slot);dirty=true;RefreshResults();};left.Controls.Add(row);
   var tip=new ToolTip();tip.SetToolTip(input,field.Help); // retained by the control's event handlers
  }
  var header=Label("DIFER-index",14,FontStyle.Bold);header.Location=new Point(18,16);right.Controls.Add(header);
  // New labels on each rebuild: a variant switch disposes the previous card tree.
  indexValueLocal=Label("— %p",29,FontStyle.Bold);indexValueLocal.Location=new Point(18,47);right.Controls.Add(indexValueLocal);
  indexLevelLocal=Label("",10,FontStyle.Bold,Mint);indexLevelLocal.Location=new Point(18,101);right.Controls.Add(indexLevelLocal);
  for(int i=0;i<fields.Length;i++){
   int top=142+i*77;var t=Label(fields[i].Name,10,FontStyle.Bold);t.AutoSize=false;t.SetBounds(18,top,right.Width-36,24);t.Anchor=AnchorStyles.Top|AnchorStyles.Left|AnchorStyles.Right;right.Controls.Add(t);
   var state=Label("Nincs értékelve",9);state.AutoSize=false;state.SetBounds(18,top+26,right.Width-36,22);state.Anchor=AnchorStyles.Top|AnchorStyles.Left|AnchorStyles.Right;right.Controls.Add(state);rightStates.Add(state);
   var bar=new Meter{Location=new Point(18,top+53),Width=right.Width-36,Height=6,Anchor=AnchorStyles.Top|AnchorStyles.Left|AnchorStyles.Right,BackColor=CardColor};right.Controls.Add(bar);meters.Add(bar);
  }
  noteLocal=Label("",9,FontStyle.Regular,Muted);noteLocal.AutoSize=false;noteLocal.SetBounds(18,142+fields.Length*77,right.Width-36,70);noteLocal.Anchor=AnchorStyles.Top|AnchorStyles.Left|AnchorStyles.Right;right.Controls.Add(noteLocal);
  whole.Enabled=!model.ShortForm;loading=false;
 }
 Label indexValueLocal=null!,indexLevelLocal=null!,noteLocal=null!;
 void ReadInput(int i){Calculator.TryScore(inputs[i].Text,Calculator.Fields(model.ShortForm)[i],out int? value,out _);model.Scores[i]=value;}
 bool InputsValid(){var fields=Calculator.Fields(model.ShortForm);for(int i=0;i<inputs.Count;i++)if(!Calculator.TryScore(inputs[i].Text,fields[i],out _,out _))return false;return true;}
 void RefreshResults(){
  var fields=Calculator.Fields(model.ShortForm);bool valid=true;
  for(int i=0;i<inputs.Count;i++){
   bool ok=Calculator.TryScore(inputs[i].Text,fields[i],out var p,out string error);valid&=ok;inputs[i].ForeColor=ok?Ink:ErrorColor;
   string state;double percent=0;
   if(!ok){state=error;leftStates[i].ForeColor=ErrorColor;}
   else if(p is null){state="Nincs értékelve";leftStates[i].ForeColor=Muted;}
   else if(!model.ShortForm){percent=Calculator.Percent(i,p.Value,model.WholePercent);state="Fejlettségi szint · "+Calculator.Level(i,p.Value);leftStates[i].ForeColor=Ink;}
   else {percent=100.0*p.Value/fields[i].Max;state=i==0?"Fejlettségi szint · "+Calculator.Level(0,p.Value):"Rövid részmutató";leftStates[i].ForeColor=Ink;}
   leftStates[i].Text=state;
   rightStates[i].Text=!ok?"Érvénytelen pontszám":p is null?"Nincs értékelve":!model.ShortForm?$"{Calculator.Level(i,p.Value)} · {p} / {fields[i].Max} pont · {Calculator.Number(percent,model.WholePercent?0:1)} %p":i==0?$"{Calculator.Level(0,p.Value)} · {p} / 24 pont":i==3?$"{p} / 24 helyes → {p*5} súlyozott pont":$"{p} / {fields[i].Max} pont · részmutató";
   meters[i].Value=percent;
  }
  if(valid&&model.Complete){indexValueLocal.Text=Calculator.Number(model.Index)+" %p";indexLevelLocal.Text="Fejlettségi szint · "+model.Level;}
  else {indexValueLocal.Text="— %p";indexLevelLocal.Text=valid?"A számításhoz töltsd ki az összes pontszámot.":"Javítsd a megjelölt pontszámot.";}
  noteLocal.Text=model.ShortForm?(model.Complete&&valid?$"Összpont: {Calculator.ShortTotal(model.Scores.Select(p=>p!.Value).ToArray())} / 204. ":"")+"Átváltás: a rövid DIFER táblázatával, köztes pontoknál lineáris becsléssel.":model.WholePercent?"A hét, egészre lefelé kerekített százalékpont átlaga (mintakép).":"A hét készség kerekítetlen százalékos eredményének átlaga.";Title();
 }
 void Title()=>Text="DIFER – Kalkulátor 1.1"+(string.IsNullOrWhiteSpace(name.Text)?"":" · "+name.Text)+(dirty?" *":"");
 void Populate(){loading=true;name.Text=model.Child;group.Text=model.Group;date.Value=model.Date;variant.SelectedIndex=model.ShortForm?1:0;whole.Checked=model.WholePercent;BuildCards();loading=false;dirty=false;RefreshResults();}
 void Sync(){if(!InputsValid())throw new Exception("Mentés előtt javítsd a megjelölt pontszámokat.");model.Child=name.Text;model.Group=group.Text;model.Date=date.Value.Date;model.Validate();}
 bool Save(bool another){Sync();string? chosen=path;if(another||chosen==null){using var dialog=new SaveFileDialog{Filter="DIFER kalkulátor (*.difer-calc.json)|*.difer-calc.json",FileName="DIFER-"+date.Value.ToString("yyyy-MM-dd")+".difer-calc.json"};if(dialog.ShowDialog(this)!=DialogResult.OK)return false;chosen=dialog.FileName;}File.WriteAllText(chosen+".tmp",model.Json(),Encoding.UTF8);File.Move(chosen+".tmp",chosen,true);path=chosen;dirty=false;Title();return true;}
 bool Confirm(){if(!dirty)return true;var r=MessageBox.Show(this,"Mented a módosításokat?","DIFER",MessageBoxButtons.YesNoCancel,MessageBoxIcon.Question);if(r==DialogResult.No)return true;if(r==DialogResult.Cancel)return false;try{return Save(false);}catch(Exception e){MessageBox.Show(this,e.Message);return false;}}
 void Open(){if(!Confirm())return;using var dialog=new OpenFileDialog{Filter="DIFER mérés (*.json)|*.json"};if(dialog.ShowDialog(this)!=DialogResult.OK)return;var m=CalculatorMeasurement.Read(File.ReadAllText(dialog.FileName));model=m;path=dialog.FileName.EndsWith(".difer-calc.json",StringComparison.OrdinalIgnoreCase)?dialog.FileName:null;Populate();}
 void Export(){Sync();using var dialog=new SaveFileDialog{Filter="Nyomtatható jelentés (*.html)|*.html",FileName="DIFER-eredmenylap.html"};if(dialog.ShowDialog(this)!=DialogResult.OK)return;File.WriteAllText(dialog.FileName,model.Report(),Encoding.UTF8);Process.Start(new ProcessStartInfo(dialog.FileName){UseShellExecute=true});}
 void Example(){if(!Confirm())return;model=new CalculatorMeasurement{FullScores=new int?[]{19,56,19,50,27,25,103},WholePercent=true,Child="Mintapélda"};path=null;Populate();dirty=true;Title();}
 void Help()=>MessageBox.Show(this,"Teljes DIFER: a hét készség összpontszámát írd be. Minden készség mellett megjelenik a saját fejlettségi szintje.\n\nRövid DIFER: négy összetevőt rögzíts a mellékelt eredeti PDF 27. oldala alapján. Összpont = írásmozgás + rövid szocialitás + rövid számlálás + A–Z × 5. A rövid összetevőkhöz a forrás nem ad külön készségszinteket; csak az írásmozgáshoz és az összesített indexhez jelenik meg szint. A rövid index táblázatának köztes pontjai lineáris becsléssel számítódnak.\n\nA szocialitás rövid változatában hét 1–5 pontos értékelés van, így a megengedett összeg 7–35. A PDF képletében szereplő 5-ös minimum eltér ettől.\n\nAz Egész %p kapcsoló a teljes mérésben lefelé kerekített részszázalékokat átlagol, ahogyan a mintaképen. Kikapcsolva a pontos százalékok átlagát kapod.\n\nAz összpontszámok nem alakíthatók vissza tételenkénti válaszokká. A Tételes felvétel külön ablakban nyitja meg a korábbi részletes rögzítőt.\n\nA jelentés böngészőből nyomtatható vagy PDF-ként menthető. A mentés helyi JSON-fájl. Nem hivatalos alkalmazás.","DIFER – Útmutató");
 void Safe(Action action){try{action();}catch(Exception e){MessageBox.Show(this,e.Message,"A művelet nem sikerült",MessageBoxButtons.OK,MessageBoxIcon.Warning);}}
 sealed class RoundCard:Panel {
  public RoundCard(){DoubleBuffered=true;}
  protected override void OnPaint(PaintEventArgs e){base.OnPaint(e);e.Graphics.SmoothingMode=SmoothingMode.AntiAlias;using var path=new GraphicsPath();int d=24,w=Width-1,h=Height-1;path.AddArc(0,0,d,d,180,90);path.AddArc(w-d,0,d,d,270,90);path.AddArc(w-d,h-d,d,d,0,90);path.AddArc(0,h-d,d,d,90,90);path.CloseFigure();using var pen=new Pen(Line);e.Graphics.DrawPath(pen,path);}
 }
 sealed class Meter:Control {
  double value;public double Value{get=>value;set{this.value=Math.Clamp(value,0,100);Invalidate();}}
  public Meter(){DoubleBuffered=true;}
  protected override void OnPaint(PaintEventArgs e){e.Graphics.Clear(BackColor);using var track=new SolidBrush(Line);e.Graphics.FillRectangle(track,0,0,Width,Height);using var fill=new SolidBrush(Mint);e.Graphics.FillRectangle(fill,0,0,(float)(Width*value/100),Height);}
 }
}
