using System.Drawing.Drawing2D;
namespace Difer;

public class CalculatorForm:Form {
 static readonly Color Background=Color.FromArgb(20,35,35),CardColor=Color.FromArgb(30,49,49),Ink=Color.FromArgb(239,248,247),Muted=Color.FromArgb(172,197,195),Mint=Color.FromArgb(116,224,202),Line=Color.FromArgb(64,89,88),InputColor=Color.FromArgb(55,65,65),ErrorColor=Color.FromArgb(255,167,156);
 CalculatorMeasurement model=new();bool loading;float compactScale=1;
 readonly ComboBox variant=new(){DropDownStyle=ComboBoxStyle.DropDownList};
 readonly CheckBox whole=new(){Text="Egész %p (a mintakép számítása)",AutoSize=true};
 readonly TextBox name=new(),group=new();readonly DateTimePicker date=new(){Format=DateTimePickerFormat.Short};
 readonly TableLayoutPanel cards=new(){Dock=DockStyle.Fill,ColumnCount=3,RowCount=1,AutoSize=false};
 readonly ToolTip tips=new();
 readonly Icon? applicationIcon=LoadApplicationIcon();
 readonly List<TextBox> inputs=new();readonly List<Label> leftStates=new(),rightStates=new();readonly List<Meter> meters=new();
 public CalculatorForm(){
  Text="DIFER – Kalkulátor 1.3";Font=UiFont(9.5f);BackColor=Background;ForeColor=Ink;AutoScaleMode=AutoScaleMode.Dpi;
  if(applicationIcon!=null)Icon=applicationIcon;
  AutoScaleDimensions=new SizeF(96,96);ClientSize=new Size(1000,660);FormBorderStyle=FormBorderStyle.FixedSingle;MaximizeBox=false;StartPosition=FormStartPosition.CenterScreen;AutoScroll=false;
  var root=new TableLayoutPanel{Dock=DockStyle.Fill,AutoSize=false,ColumnCount=1,RowCount=5,Padding=new Padding(16),Margin=Padding.Empty,BackColor=Background};root.ColumnStyles.Add(new ColumnStyle(SizeType.Percent,100));
  foreach(float size in new float[]{5,5,6,77,7})root.RowStyles.Add(new RowStyle(SizeType.Percent,size));Controls.Add(root);
  var title=Label("DIFER  ·  Próbaszámítás",17,FontStyle.Bold);title.Margin=Padding.Empty;title.Dock=DockStyle.Fill;root.Controls.Add(title,0,0);
  var meta=new TableLayoutPanel{Dock=DockStyle.Fill,ColumnCount=6,RowCount=1,Margin=Padding.Empty};for(int i=0;i<6;i++)meta.ColumnStyles.Add(new ColumnStyle(SizeType.Percent,i%2==0?10:23.333f));
  void Field(string text,Control control,int col){var label=Label(text,9.5f);label.Dock=DockStyle.Fill;label.TextAlign=ContentAlignment.MiddleLeft;meta.Controls.Add(label,col,0);control.Dock=DockStyle.Fill;control.Margin=new Padding(3,2,10,2);meta.Controls.Add(control,col+1,0);}
  Field("Név / kód",name,0);Field("Csoport",group,2);Field("Mérés napja",date,4);StyleInput(name);StyleInput(group);root.Controls.Add(meta,0,1);
  var mode=new FlowLayoutPanel{Dock=DockStyle.Fill,AutoSize=false,WrapContents=false,Margin=Padding.Empty};var modeLabel=Label("Mérési változat:",9.5f);modeLabel.Margin=new Padding(0,6,8,0);mode.Controls.Add(modeLabel);
  variant.Items.AddRange(new object[]{"Teljes DIFER","Rövid DIFER"});variant.Width=150;variant.Margin=new Padding(0,2,0,0);variant.BackColor=InputColor;variant.ForeColor=Ink;variant.FlatStyle=FlatStyle.Flat;mode.Controls.Add(variant);whole.Margin=new Padding(16,5,0,0);whole.ForeColor=Muted;mode.Controls.Add(whole);root.Controls.Add(mode,0,2);
  cards.Margin=Padding.Empty;cards.ColumnStyles.Add(new ColumnStyle(SizeType.Percent,48));cards.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute,12));cards.ColumnStyles.Add(new ColumnStyle(SizeType.Percent,52));cards.RowStyles.Add(new RowStyle(SizeType.Percent,100));root.Controls.Add(cards,0,3);
  var footer=new TableLayoutPanel{Dock=DockStyle.Fill,ColumnCount=2,RowCount=1,Margin=new Padding(0,6,0,0)};footer.ColumnStyles.Add(new ColumnStyle(SizeType.Percent,68));footer.ColumnStyles.Add(new ColumnStyle(SizeType.Percent,32));
  var hint=Label("Az üres mező nem nulla pont.",9,FontStyle.Regular,Muted);hint.Dock=DockStyle.Fill;hint.TextAlign=ContentAlignment.MiddleLeft;footer.Controls.Add(hint,0,0);
  var export=new Button{Text="Jelentés mentése PDF-be",Dock=DockStyle.Fill,Margin=new Padding(0),FlatStyle=FlatStyle.Flat,BackColor=CardColor,ForeColor=Ink,Cursor=Cursors.Hand};export.FlatAppearance.BorderColor=Mint;export.Click+=(_,_)=>Safe(Export);footer.Controls.Add(export,1,0);root.Controls.Add(footer,0,4);
  variant.SelectedIndexChanged+=(_,_)=>{if(loading)return;model.ShortForm=variant.SelectedIndex==1;BuildCards();RefreshResults();};
  whole.CheckedChanged+=(_,_)=>{if(loading)return;model.WholePercent=whole.Checked;RefreshResults();};
  name.TextChanged+=(_,_)=>{if(!loading)Title();};
  Populate();
 }
 Font UiFont(float size,FontStyle style=FontStyle.Regular)=>new("Segoe UI",size*compactScale,style);
 Label Label(string text,float size,FontStyle style=FontStyle.Regular,Color? color=null)=>new(){Text=text,AutoSize=false,Font=UiFont(size,style),ForeColor=color??Ink,Margin=Padding.Empty,TextAlign=ContentAlignment.MiddleLeft};
 static Icon? LoadApplicationIcon(){
  using var stream=typeof(CalculatorForm).Assembly.GetManifestResourceStream("Difer.ApplicationIcon");
  if(stream==null)return null;using var source=new Icon(stream);return (Icon)source.Clone();
 }
 protected override void Dispose(bool disposing){if(disposing)tips.Dispose();base.Dispose(disposing);if(disposing)applicationIcon?.Dispose();}
 protected override void OnLoad(EventArgs e){
  base.OnLoad(e);
  // Keep the window fixed, but choose a size that fits the current screen and DPI.
  var area=Screen.FromHandle(Handle).WorkingArea;float dpi=DeviceDpi/96f;
  int chromeWidth=Width-ClientSize.Width,chromeHeight=Height-ClientSize.Height;
  ClientSize=new Size(Math.Min((int)Math.Round(1000*dpi),Math.Max(1,area.Width-chromeWidth-24)),Math.Min((int)Math.Round(660*dpi),Math.Max(1,area.Height-chromeHeight-24)));
  float scale=Math.Min(1f,Math.Min(ClientSize.Width/(1000*dpi),ClientSize.Height/(660*dpi)));
  if(scale<1){
   var fonts=new List<(Control Control,float Size,FontStyle Style)>();
   void Capture(Control c){fonts.Add((c,c.Font.SizeInPoints,c.Font.Style));foreach(Control child in c.Controls)Capture(child);}
   Capture(this);compactScale=scale;foreach(var entry in fonts)entry.Control.Font=new Font("Segoe UI",entry.Size*scale,entry.Style);
  }
  Location=new Point(area.Left+(area.Width-Width)/2,area.Top+(area.Height-Height)/2);
 }
 static void StyleInput(TextBox t){t.BackColor=InputColor;t.ForeColor=Ink;t.BorderStyle=BorderStyle.FixedSingle;}
 void BuildCards(){
  loading=true;foreach(Control c in cards.Controls.Cast<Control>().ToArray()){cards.Controls.Remove(c);c.Dispose();}inputs.Clear();leftStates.Clear();rightStates.Clear();meters.Clear();
  var fields=Calculator.Fields(model.ShortForm);
  var left=new RoundCard{Dock=DockStyle.Fill,BackColor=CardColor,Margin=Padding.Empty,Padding=new Padding(12)};var right=new RoundCard{Dock=DockStyle.Fill,BackColor=CardColor,Margin=Padding.Empty,Padding=new Padding(12)};cards.Controls.Add(left,0,0);cards.Controls.Add(right,2,0);
  var leftLayout=new TableLayoutPanel{Dock=DockStyle.Fill,ColumnCount=1,RowCount=2,Margin=Padding.Empty};leftLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent,100));leftLayout.RowStyles.Add(new RowStyle(SizeType.Percent,8));leftLayout.RowStyles.Add(new RowStyle(SizeType.Percent,92));left.Controls.Add(leftLayout);
  var heading=Label("Nyerspontok",12,FontStyle.Bold);heading.Dock=DockStyle.Fill;leftLayout.Controls.Add(heading,0,0);
  var entries=new TableLayoutPanel{Dock=DockStyle.Fill,ColumnCount=1,RowCount=7,Margin=Padding.Empty};entries.ColumnStyles.Add(new ColumnStyle(SizeType.Percent,100));for(int i=0;i<7;i++)entries.RowStyles.Add(new RowStyle(SizeType.Percent,100f/7));leftLayout.Controls.Add(entries,0,1);
  for(int i=0;i<fields.Length;i++){
   int slot=i;var field=fields[i];var row=new TableLayoutPanel{Dock=DockStyle.Fill,Margin=new Padding(0,2,0,2),ColumnCount=2,RowCount=2};row.ColumnStyles.Add(new ColumnStyle(SizeType.Percent,80));row.ColumnStyles.Add(new ColumnStyle(SizeType.Percent,20));row.RowStyles.Add(new RowStyle(SizeType.Percent,55));row.RowStyles.Add(new RowStyle(SizeType.Percent,45));
   var title=Label(field.Name,9.5f,FontStyle.Bold);title.Dock=DockStyle.Fill;row.Controls.Add(title,0,0);
   var status=Label("Nincs értékelve",9);status.Dock=DockStyle.Fill;row.Controls.Add(status,0,1);leftStates.Add(status);
   var input=new TextBox{Text=model.Scores[i]?.ToString()??"",Dock=DockStyle.Fill,Font=UiFont(11),Margin=new Padding(4,8,0,0),AccessibleName=field.Name,MaxLength=8};StyleInput(input);row.Controls.Add(input,1,0);row.SetRowSpan(input,2);inputs.Add(input);
   input.TextChanged+=(_,_)=>{if(loading)return;ReadInput(slot);RefreshResults();};entries.Controls.Add(row,0,i);
   tips.SetToolTip(input,$"{field.Min}–{field.Max} pont. {field.Help}");
  }
  var rightLayout=new TableLayoutPanel{Dock=DockStyle.Fill,ColumnCount=1,RowCount=3,Margin=Padding.Empty};rightLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent,100));foreach(float height in new float[]{17,73,10})rightLayout.RowStyles.Add(new RowStyle(SizeType.Percent,height));right.Controls.Add(rightLayout);
  var indexHeader=new TableLayoutPanel{Dock=DockStyle.Fill,ColumnCount=1,RowCount=3,Margin=Padding.Empty};indexHeader.ColumnStyles.Add(new ColumnStyle(SizeType.Percent,100));foreach(float height in new float[]{25,48,27})indexHeader.RowStyles.Add(new RowStyle(SizeType.Percent,height));rightLayout.Controls.Add(indexHeader,0,0);
  var header=Label("DIFER-index",11,FontStyle.Bold);header.Dock=DockStyle.Fill;indexHeader.Controls.Add(header,0,0);
  indexValueLocal=Label("— %p",22,FontStyle.Bold);indexValueLocal.Dock=DockStyle.Fill;indexHeader.Controls.Add(indexValueLocal,0,1);
  indexLevelLocal=Label("",9.5f,FontStyle.Bold,Mint);indexLevelLocal.Dock=DockStyle.Fill;indexHeader.Controls.Add(indexLevelLocal,0,2);
  var results=new TableLayoutPanel{Dock=DockStyle.Fill,ColumnCount=1,RowCount=7,Margin=Padding.Empty};results.ColumnStyles.Add(new ColumnStyle(SizeType.Percent,100));for(int i=0;i<7;i++)results.RowStyles.Add(new RowStyle(SizeType.Percent,100f/7));rightLayout.Controls.Add(results,0,1);
  for(int i=0;i<fields.Length;i++){
   var row=new TableLayoutPanel{Dock=DockStyle.Fill,ColumnCount=1,RowCount=3,Margin=new Padding(0,1,0,3)};row.ColumnStyles.Add(new ColumnStyle(SizeType.Percent,100));foreach(float height in new float[]{47,43,10})row.RowStyles.Add(new RowStyle(SizeType.Percent,height));
   var t=Label(fields[i].Name,9.5f,FontStyle.Bold);t.Dock=DockStyle.Fill;row.Controls.Add(t,0,0);
   var state=Label("Nincs értékelve",9);state.Dock=DockStyle.Fill;row.Controls.Add(state,0,1);rightStates.Add(state);
   var bar=new Meter{Dock=DockStyle.Fill,Margin=Padding.Empty,BackColor=CardColor};row.Controls.Add(bar,0,2);meters.Add(bar);results.Controls.Add(row,0,i);
  }
  noteLocal=Label("",8.5f,FontStyle.Regular,Muted);noteLocal.Dock=DockStyle.Fill;rightLayout.Controls.Add(noteLocal,0,2);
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
   leftStates[i].Text=ok?$"{fields[i].Min}–{fields[i].Max} pont · {state.Replace("Fejlettségi szint · ", "")}":state;
   rightStates[i].Text=!ok?"Érvénytelen pontszám":p is null?"Nincs értékelve":!model.ShortForm?$"{Calculator.Level(i,p.Value)} · {p} / {fields[i].Max} pont · {Calculator.Number(percent,model.WholePercent?0:1)} %p":i==0?$"{Calculator.Level(0,p.Value)} · {p} / 24 pont":i==3?$"{p} / 24 helyes → {p*5} súlyozott pont":$"{p} / {fields[i].Max} pont · részmutató";
   meters[i].Value=percent;
  }
  if(valid&&model.Complete){indexValueLocal.Text=Calculator.Number(model.Index)+" %p";indexLevelLocal.Text="Fejlettségi szint · "+model.Level;}
  else {indexValueLocal.Text="— %p";indexLevelLocal.Text=valid?"A számításhoz töltsd ki az összes pontszámot.":"Javítsd a megjelölt pontszámot.";}
  noteLocal.Text=model.ShortForm?(model.Complete&&valid?$"Összpont: {Calculator.ShortTotal(model.Scores.Select(p=>p!.Value).ToArray())} / 204. ":"")+"Átváltás: a rövid DIFER táblázatával, köztes pontoknál lineáris becsléssel.":model.WholePercent?"A hét, egészre lefelé kerekített százalékpont átlaga (mintakép).":"A hét készség kerekítetlen százalékos eredményének átlaga.";Title();
 }
 void Title()=>Text="DIFER – Kalkulátor 1.3"+(string.IsNullOrWhiteSpace(name.Text)?"":" · "+name.Text);
 void Populate(){loading=true;name.Text=model.Child;group.Text=model.Group;date.Value=model.Date;variant.SelectedIndex=model.ShortForm?1:0;whole.Checked=model.WholePercent;BuildCards();loading=false;RefreshResults();}
 void Sync(){if(!InputsValid())throw new Exception("Mentés előtt javítsd a megjelölt pontszámokat.");model.Child=name.Text;model.Group=group.Text;model.Date=date.Value.Date;model.Validate();}
 void Export(){
  Sync();using var dialog=new SaveFileDialog{Filter="PDF jelentés (*.pdf)|*.pdf",DefaultExt="pdf",AddExtension=true,FileName="DIFER-eredmenylap-"+date.Value.ToString("yyyy-MM-dd")+".pdf"};
  if(dialog.ShowDialog(this)!=DialogResult.OK)return;
  byte[] pdf=PdfReport.Create(model);string temporary=dialog.FileName+"."+Guid.NewGuid().ToString("N")+".tmp";
  try{File.WriteAllBytes(temporary,pdf);File.Move(temporary,dialog.FileName,true);}finally{if(File.Exists(temporary))File.Delete(temporary);}
 }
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
