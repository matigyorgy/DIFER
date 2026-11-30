using System.Diagnostics;
using System.Net;
using System.Text;
using System.Text.Json;
namespace Difer;
static class Program {
 [STAThread] static void Main(){ApplicationConfiguration.Initialize();System.Globalization.CultureInfo.CurrentCulture=Calculator.Hu;System.Globalization.CultureInfo.CurrentUICulture=Calculator.Hu;Application.Run(new CalculatorForm());}
}
public class MainForm:Form {
 Measurement model=new(); bool dirty=false,loading=false; string? path;
 TextBox child=new(),group=new(),examiner=new(),notes=new(); DateTimePicker date=new(){Format=DateTimePickerFormat.Short};
 TabControl tabs=new(){Dock=DockStyle.Fill,Multiline=true};
 List<ComboBox[]> inputs=new(); List<Label[]> outcomes=new(); List<Label> totals=new();
 DataGridView summary=new(){Dock=DockStyle.Fill,ReadOnly=true,AllowUserToAddRows=false,AllowUserToDeleteRows=false,RowHeadersVisible=false,AutoSizeColumnsMode=DataGridViewAutoSizeColumnsMode.Fill,BackgroundColor=Color.White};
 Label index=new(){Dock=DockStyle.Top,Height=65,Font=new Font("Segoe UI",14,FontStyle.Bold),Padding=new Padding(12)};
 public MainForm(){
  Text="DIFER – Mérési eredmények";Size=new Size(1200,820);MinimumSize=new Size(950,650);Font=new Font("Segoe UI",10);StartPosition=FormStartPosition.CenterScreen;
  var tools=new FlowLayoutPanel{Dock=DockStyle.Top,Height=48,Padding=new Padding(6)};
  void Button(string t,Action a){var b=new Button{Text=t,AutoSize=true,Height=32};b.Click+=(_,_)=>Safe(a);tools.Controls.Add(b);}
  Button("Új mérés",()=>{if(!Confirm())return;model=new();path=null;Populate();});Button("Megnyitás",Open);Button("Mentés",()=>Save(false));Button("Mentés másként",()=>Save(true));Button("Nyomtatható jelentés",Export);Button("Útmutató",Help);
  var identity=new TableLayoutPanel{Dock=DockStyle.Top,Height=125,ColumnCount=6,RowCount=3,Padding=new Padding(10)};
  for(int c=0;c<6;c++)identity.ColumnStyles.Add(new ColumnStyle(SizeType.Percent,c%2==0?10:23.333f));
  void Field(string t,Control c,int col,int row){identity.Controls.Add(new Label{Text=t,AutoSize=true,Anchor=AnchorStyles.Left},col,row);c.Dock=DockStyle.Fill;identity.Controls.Add(c,col+1,row);}
  Field("Név / kód",child,0,0);Field("Csoport",group,2,0);Field("Mérés napja",date,4,0);Field("Vizsgáló",examiner,0,1);Field("Megjegyzés",notes,2,1);identity.SetColumnSpan(notes,3);
  var hint=new Label{Text="Teljes DIFER • Az üres mező: még nem értékelt. A 0 / ? rögzített sikertelen teljesítés. Minden készség külön szintbesorolást kap.",AutoSize=true};identity.Controls.Add(hint,0,2);identity.SetColumnSpan(hint,6);
  var overview=new TabPage("Összesítés");summary.Columns.Add("skill","Készség");summary.Columns.Add("done","Rögzített tételek");summary.Columns.Add("points","Pontszám");summary.Columns.Add("percent","Eredmény");summary.Columns.Add("level","Fejlettségi szint");overview.Controls.Add(summary);overview.Controls.Add(index);tabs.TabPages.Add(overview);
  for(int s=0;s<Catalog.Skills.Length;s++)BuildSkill(s);
  Controls.Add(tabs);Controls.Add(identity);Controls.Add(tools);
  foreach(var t in new[]{child,group,examiner,notes})t.TextChanged+=(_,_)=>Changed();date.ValueChanged+=(_,_)=>Changed();
  FormClosing+=(_,e)=>{if(!Confirm())e.Cancel=true;};Populate();
 }
 void Safe(Action a){try{a();}catch(Exception e){MessageBox.Show(this,e.Message,"A művelet nem sikerült",MessageBoxButtons.OK,MessageBoxIcon.Warning);}}
 void BuildSkill(int s){
  var skill=Catalog.Skills[s];var page=new TabPage(skill.Name);var top=new Label{Dock=DockStyle.Top,Height=75,Padding=new Padding(10),Font=new Font(Font,FontStyle.Bold)};totals.Add(top);
  var panel=new TableLayoutPanel{Dock=DockStyle.Top,AutoSize=true,ColumnCount=3,Padding=new Padding(10)};panel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent,55));panel.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute,220));panel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent,45));
  var scroll=new Panel{Dock=DockStyle.Fill,AutoScroll=true};scroll.Controls.Add(panel);page.Controls.Add(scroll);page.Controls.Add(top);
  var combos=new ComboBox[skill.Items.Length];var labels=new Label[skill.Items.Length];
  for(int i=0;i<skill.Items.Length;i++){
   int item=i;var spec=skill.Items[i];var combo=new ComboBox{DropDownStyle=ComboBoxStyle.DropDownList,Dock=DockStyle.Fill};combo.Items.Add("— Nincs értékelve —");
   for(int v=spec.Min;v<=spec.Max;v++)combo.Items.Add(spec.Max==1?(v==0?"0 – ? Még nem működik":"1 – ✓ Működik"):spec.Max==5?$"{v} – {Social(v)}":$"{v} pont");
   combos[i]=combo;labels[i]=new Label{AutoSize=true,Anchor=AnchorStyles.Left};panel.Controls.Add(new Label{Text=spec.Name,AutoSize=true,Anchor=AnchorStyles.Left,Margin=new Padding(3,9,3,9)},0,i);panel.Controls.Add(combo,1,i);panel.Controls.Add(labels[i],2,i);
   combo.SelectedIndexChanged+=(_,_)=>{if(loading)return;model.Values[s][item]=combo.SelectedIndex<=0?null:spec.Min+combo.SelectedIndex-1;
    if(s==0)EnforceWriting(item);Changed();};
  }
  inputs.Add(combos);outcomes.Add(labels);tabs.TabPages.Add(page);
 }
 static string Social(int v)=>v switch{1=>"Még hibásan működik",2=>"Még nem működik",3=>"Működik",4=>"Jól működik",5=>"Nagyon jól működik",_=>""};
 void EnforceWriting(int item){
  int b=item/3*3;var a=model.Values[0];loading=true;
  if(item%3>0&&a[item]==1){a[b]=1;if(item%3==2)a[b+1]=1;}
  if(a[b]==0){a[b+1]=0;a[b+2]=0;}else if(a[b+1]==0)a[b+2]=0;
  for(int j=b;j<b+3;j++)inputs[0][j].SelectedIndex=a[j].HasValue?a[j]!.Value+1:0;loading=false;
 }
 void Changed(){if(loading)return;dirty=true;RefreshResults();}
 void Populate(){loading=true;child.Text=model.Child;group.Text=model.Group;examiner.Text=model.Examiner;notes.Text=model.Notes;date.Value=model.Date;
  for(int s=0;s<inputs.Count;s++)for(int i=0;i<inputs[s].Length;i++)inputs[s][i].SelectedIndex=model.Values[s][i] is int v?v-Catalog.Skills[s].Items[i].Min+1:0;
  loading=false;dirty=false;RefreshResults();
 }
 string Result(int s){var v=model.Values[s];return Scoring.Complete(v)?Catalog.Skills[s].Level(v.Sum(x=>x??0)):"Hiányos mérés";}
 void RefreshResults(){summary.Rows.Clear();
  for(int s=0;s<Catalog.Skills.Length;s++){
   var sk=Catalog.Skills[s];var vals=model.Values[s];int n=vals.Count(v=>v.HasValue),p=vals.Sum(v=>v??0);bool complete=Scoring.Complete(vals);string percent=complete?$"{Scoring.Percent(sk,vals):0.0} %":"—";
   summary.Rows.Add(sk.Name,$"{n} / {vals.Length}",$"{p} / {sk.Max}"+(complete?"":" (részleges)"),percent,Result(s));
   totals[s].Text=$"{sk.Name}: {Result(s)}    •    {p} / {sk.Max} pont    •    {percent}\nRögzítve: {n}/{vals.Length}. Forrás: DIFER-rendszer.pdf, {sk.Page}. PDF-oldal. A szint a készség egészére vonatkozik.";
   for(int i=0;i<vals.Length;i++){var v=vals[i];outcomes[s][i].Text=v is null?"Nincs értékelve":sk.Items[i].Max==1?(v==1?"✓ Működik":"? Még nem működik"):sk.Items[i].Max==5?Social(v.Value):$"{v} / {sk.Items[i].Max} pont";outcomes[s][i].ForeColor=v is null?Color.DimGray:v==0?Color.Firebrick:Color.DarkSlateGray;}
  }
  bool full=model.Values.All(Scoring.Complete);double ix=Scoring.Index(model.Values);index.Text=full?$"DIFER-index: {ix:0.0} % – {Scoring.Level(ix,new[]{50,65,75,85})}":"DIFER-index: még nem számítható – mind a hét készséget ki kell tölteni.";
  Text="DIFER – "+(string.IsNullOrWhiteSpace(child.Text)?"Új mérés":child.Text)+(dirty?" *":"");
 }
 void Sync(){model.Child=child.Text;model.Group=group.Text;model.Examiner=examiner.Text;model.Notes=notes.Text;model.Date=date.Value.Date;}
 bool Save(bool other){Sync();model.Validate();if(other||path==null){using var d=new SaveFileDialog{Filter="DIFER mérés (*.difer.json)|*.difer.json",FileName="meres-"+date.Value.ToString("yyyy-MM-dd")+".difer.json"};if(d.ShowDialog()!=DialogResult.OK)return false;path=d.FileName;}
  var tmp=path+".tmp";File.WriteAllText(tmp,model.Json(),Encoding.UTF8);File.Move(tmp,path,true);dirty=false;RefreshResults();return true;
 }
 bool Confirm(){if(!dirty)return true;var r=MessageBox.Show(this,"Mented a módosításokat?","DIFER",MessageBoxButtons.YesNoCancel,MessageBoxIcon.Question);if(r==DialogResult.Cancel)return false;if(r==DialogResult.No)return true;try{return Save(false);}catch(Exception e){MessageBox.Show(e.Message);return false;}}
 void Open(){if(!Confirm())return;using var d=new OpenFileDialog{Filter="DIFER mérés (*.difer.json)|*.difer.json"};if(d.ShowDialog()!=DialogResult.OK)return;var m=JsonSerializer.Deserialize<Measurement>(File.ReadAllText(d.FileName))??throw new Exception("Üres fájl.");m.Validate();if(m.Date<date.MinDate||m.Date>date.MaxDate)throw new Exception("Érvénytelen dátum.");model=m;path=d.FileName;Populate();}
 void Export(){Sync();using var d=new SaveFileDialog{Filter="Nyomtatható jelentés (*.html)|*.html",FileName="DIFER-jelentes.html"};if(d.ShowDialog()!=DialogResult.OK)return;File.WriteAllText(d.FileName,Report.Create(model),Encoding.UTF8);Process.Start(new ProcessStartInfo(d.FileName){UseShellExecute=true});}
 void Help(){MessageBox.Show(this,"A program a TELJES DIFER pedagógus által felvett eredményeit értékeli.\n\nA feladatokhoz és az értékelési útmutatóhoz használd a mellékelt PDF-et. A feladatsor számozása a PDF fejlődési mutatóját követi.\n\nMinden tételt külön rögzíts. Üres mező nem jelent 0 pontot. Hiányos készséghez nincs szintbesorolás.\n\nÍrásmozgás: hibás tartalom esetén az elhelyezés és méret is 0, hibás elhelyezés esetén a méret is 0.\n\nA DIFER-index a hét készség százalékos eredményének számtani átlaga. A besorolás a kerekítetlen értékekből történik.\n\nMentés: helyi JSON fájl; minden mérési alkalmat külön fájlba ments. A jelentés böngészőből nyomtatható vagy PDF-ként menthető.\n\nNem hivatalos kiértékelő alkalmazás. Nem ad BTMN/SNI diagnózist. A részleteket és a szinthatárokat a Használati útmutató.txt tartalmazza.","DIFER – Útmutató");}
}
