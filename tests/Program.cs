using Difer;
using System.Text.Json;
int checks=0;
void Assert(bool ok,string name){checks++;if(!ok)throw new Exception(name);}
int[] maxes={24,60,24,58,32,32,120};
for(int s=0;s<7;s++){
 var sk=Catalog.Skills[s];Assert(sk.Max==maxes[s],$"Maximum {s}");
 for(int j=0;j<4;j++){int t=sk.Starts[j];Assert(sk.Level(t-1)==Scoring.Levels[j],$"Below boundary {s}/{t}");Assert(sk.Level(t)==Scoring.Levels[j+1],$"At boundary {s}/{t}");}
 Assert(sk.Level(sk.Max)=="Optimum",$"Optimum {s}");
}
var m=new Measurement();Assert(!m.Values.Any(Scoring.Complete),"Blank is incomplete");
for(int s=0;s<7;s++)for(int i=0;i<m.Values[s].Length;i++)m.Values[s][i]=Catalog.Skills[s].Items[i].Max;
m.Validate();Assert(Scoring.Index(m.Values)==100,"Perfect index");
var copy=JsonSerializer.Deserialize<Measurement>(m.Json())!;copy.Validate();Assert(copy.Values[6][23]==5,"JSON roundtrip");
copy.Values[0][0]=0;bool rejected=false;try{copy.Validate();}catch{rejected=true;}Assert(rejected,"Contradictory writing rejected");
copy=JsonSerializer.Deserialize<Measurement>(m.Json())!;copy.Values[6][0]=0;rejected=false;try{copy.Validate();}catch{rejected=true;}Assert(rejected,"Invalid social point rejected");
for(int j=0;j<4;j++){int t=new[]{50,65,75,85}[j];Assert(Scoring.Level(t-0.001,new[]{50,65,75,85})==Scoring.Levels[j],"Unrounded index below");Assert(Scoring.Level(t,new[]{50,65,75,85})==Scoring.Levels[j+1],"Index at boundary");}
m.Child="<script>alert(1)</script>";
string report=Report.Create(m);Assert(!report.Contains("<script>"),"HTML escaping");Assert(report.Contains("&lt;script&gt;"),"Escaped child name");Assert(report.Contains("100.0")||report.Contains("100,0"),"Report index");
Assert(report.Split("<tr>").Length-1==249,"Every summary and item row exported");
// Calculator: the reference screenshot uses averages of truncated percent points.
int[] sample={19,56,19,50,27,25,103};
Assert(Math.Abs(Calculator.FullIndex(sample,true)-83.42857142857143)<1e-9,"Screenshot calculation");
Assert(Calculator.Number(Calculator.FullIndex(sample,true))=="83,4","Hungarian decimal display");
Assert(Math.Abs(Calculator.FullIndex(sample,false)-83.74384236453201)<1e-9,"Precise calculation");
string[] expected={"Befejező","Optimum","Haladó","Befejező","Befejező","Befejező","Optimum"};
for(int i=0;i<7;i++)Assert(Calculator.Level(i,sample[i])==expected[i],"Screenshot skill "+i);
Assert(Calculator.TryScore("",Calculator.FullFields[0],out var blank,out _)&&blank==null,"Empty differs from zero");
Assert(Calculator.TryScore("0",Calculator.FullFields[0],out var zero,out _)&&zero==0,"Zero is valid");
foreach(string bad in new[]{"-1","25","1,5","abc","9999999999999999999"})Assert(!Calculator.TryScore(bad,Calculator.FullFields[0],out _,out _),"Invalid input "+bad);
Assert(!Calculator.TryScore("23",Calculator.FullFields[6],out _,out _),"Full social minimum");
Assert(!Calculator.TryScore("6",Calculator.ShortFields[1],out _,out _),"Short social minimum");
Assert(Calculator.ShortTotal(new[]{24,35,25,24})==204,"Maximum short total");
for(int i=0;i<Calculator.ShortPoints.Length;i++)Assert(Calculator.ShortIndex(Calculator.ShortPoints[i])==Calculator.ShortPercents[i],"Short table anchor "+i);
for(int t=6;t<=204;t++)Assert(Calculator.ShortIndex(t)>Calculator.ShortIndex(t-1),"Short monotonic "+t);
for(int j=0;j<4;j++){int t=new[]{103,134,154,175}[j];Assert(Calculator.ShortLevel(t-1)==Scoring.Levels[j],"Short below boundary");Assert(Calculator.ShortLevel(t)==Scoring.Levels[j+1],"Short boundary");}
var calc=new CalculatorMeasurement{FullScores=sample.Select(p=>(int?)p).ToArray(),WholePercent=true,Child="<script>bad</script>"};
calc.Validate();var restored=CalculatorMeasurement.Read(calc.Json());Assert(restored.FullScores.SequenceEqual(calc.FullScores)&&restored.WholePercent,"Calculator roundtrip");
Assert(!calc.Report().Contains("<script>"),"Calculator report escaping");Assert(calc.Report().Contains("83,4"),"Calculator report screenshot index");
calc.FullScores[0]=null;Assert(!calc.Complete,"Partial calculator");Assert(calc.Report().Contains("Hiányos mérés"),"Partial report");
var shortCalc=new CalculatorMeasurement{ShortForm=true,ShortScores=new int?[]{24,35,25,24}};shortCalc.Validate();Assert(shortCalc.Index==100&&shortCalc.Level=="Optimum","Short perfect");
var shortCopy=CalculatorMeasurement.Read(shortCalc.Json());Assert(shortCopy.ShortForm&&shortCopy.ShortScores.SequenceEqual(shortCalc.ShortScores),"Short JSON roundtrip");
Assert(shortCalc.Report().Contains("A–Z × 5"),"Short formula in report");
var imported=CalculatorMeasurement.Read(m.Json());Assert(imported.FullScores[0]==24&&imported.FullScores[6]==120,"Legacy import");
m.Values[0][0]=null;imported=CalculatorMeasurement.Read(m.Json());Assert(imported.FullScores[0]==null,"Legacy partial import");
// Exercise actual PDFs (font embedding, full/short/partial results and pagination).
var pdfFolder=Path.Combine(Path.GetTempPath(),"difer-pdf-tests");Directory.CreateDirectory(pdfFolder);
var fullPdfModel=new CalculatorMeasurement{Child="Őri Tünde – Árvíztűrő tükörfúrógép",Group="Óvodai csoport",FullScores=sample.Select(p=>(int?)p).ToArray(),WholePercent=true,Date=new DateTime(2026,11,30)};
foreach(var item in new[]{("teljes",fullPdfModel),("rovid",shortCalc),("hianyos",new CalculatorMeasurement()),("hosszu-nev",new CalculatorMeasurement{Child=new string('Ő',4000),FullScores=sample.Select(p=>(int?)p).ToArray()})}){
 byte[] pdf=PdfReport.Create(item.Item2);Assert(System.Text.Encoding.ASCII.GetString(pdf,0,5)=="%PDF-","PDF header "+item.Item1);Assert(pdf.Length>5000,"Embedded font PDF "+item.Item1);
 using var stream=new MemoryStream(pdf);using var parsed=PdfSharp.Pdf.IO.PdfReader.Open(stream,PdfSharp.Pdf.IO.PdfDocumentOpenMode.Import);Assert(parsed.PageCount>0,"PDF can be opened "+item.Item1);if(item.Item1=="hosszu-nev")Assert(parsed.PageCount>1,"Long name paginates");
 File.WriteAllBytes(Path.Combine(pdfFolder,item.Item1+".pdf"),pdf);
}
Console.WriteLine($"{checks} ellenőrzés sikeres.");
