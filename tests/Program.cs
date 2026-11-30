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
Console.WriteLine($"{checks} ellenőrzés sikeres.");
