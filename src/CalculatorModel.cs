using System.Globalization;
using System.Net;
using System.Text;
using System.Text.Json;
namespace Difer;

public record ScoreField(string Name, int Min, int Max, string Help);
public static class Calculator {
 public static readonly CultureInfo Hu=CultureInfo.GetCultureInfo("hu-HU");
 public static readonly ScoreField[] FullFields=Catalog.Skills.Select((s,i)=>new ScoreField(s.Name,i==6?24:0,s.Max,"A teljes teszt összpontszáma")).ToArray();
 // Seven observed social items, each scored 1–5: legal minimum is 7.
 public static readonly ScoreField[] ShortFields={
  new("Írásmozgás-koordináció",0,24,"A teljes írásmozgás-teszt pontszáma"),
  new("Rövid szocialitás",7,35,"7 értékelés összege, egyenként 1–5 pont"),
  new("Rövid számlálás",0,25,"Számlálás 0–21 + négy 0/1 pontos feladat"),
  new("A–Z feladatok",0,24,"A 24 feladat helyes megoldásainak száma; a program ötszörözi")
 };
 public static readonly int[] ShortPoints={5,20,40,60,80,102,103,113,123,133,134,143,153,154,164,174,175,185,195,204};
 public static readonly int[] ShortPercents={0,10,20,30,40,50,51,55,60,65,66,70,75,76,81,85,86,90,95,100};
 public static ScoreField[] Fields(bool shortForm)=>shortForm?ShortFields:FullFields;
 public static bool TryScore(string text,ScoreField field,out int? value,out string error){
  value=null;error="";if(string.IsNullOrWhiteSpace(text))return true;
  if(!int.TryParse(text,NumberStyles.Integer,Hu,out int n)||n<field.Min||n>field.Max){error=$"{field.Min}–{field.Max} közötti egész szám szükséges.";return false;}
  value=n;return true;
 }
 public static double Percent(int i,int points,bool whole)=>whole?Math.Floor(100.0*points/FullFields[i].Max):100.0*points/FullFields[i].Max;
 public static double FullIndex(int[] points,bool whole)=>points.Select((p,i)=>Percent(i,p,whole)).Average();
 public static int ShortTotal(int[] points)=>points[0]+points[1]+points[2]+points[3]*5;
 public static string ShortLevel(int points)=>Scoring.Level(points,new[]{103,134,154,175});
 public static double ShortIndex(int total){
  if(total<5||total>204)throw new ArgumentOutOfRangeException(nameof(total));
  for(int i=1;i<ShortPoints.Length;i++)if(total<=ShortPoints[i])return ShortPercents[i-1]+(total-ShortPoints[i-1])*1.0/(ShortPoints[i]-ShortPoints[i-1])*(ShortPercents[i]-ShortPercents[i-1]);
  return 100;
 }
 public static string Number(double n,int digits=1)=>n.ToString(digits==0?"0":"0.0",Hu);
 public static string Level(int i,int points)=>Catalog.Skills[i].Level(points);
}
public class CalculatorMeasurement {
 public string Format {get;set;}="difer-calculator";
 public int Version {get;set;}=1;
 public bool ShortForm {get;set;}
 public bool WholePercent {get;set;}
 public string Child {get;set;}="";
 public string Group {get;set;}="";
 public DateTime Date {get;set;}=DateTime.Today;
 public int?[] FullScores {get;set;}=new int?[7];
 public int?[] ShortScores {get;set;}=new int?[4];
 public int?[] Scores=>ShortForm?ShortScores:FullScores;
 public bool Complete=>Scores.All(p=>p.HasValue);
 public double Index=>!Complete?throw new InvalidOperationException("Hiányos mérés."):ShortForm?Calculator.ShortIndex(Calculator.ShortTotal(Scores.Select(p=>p!.Value).ToArray())):Calculator.FullIndex(Scores.Select(p=>p!.Value).ToArray(),WholePercent);
 public string Level=>ShortForm?Calculator.ShortLevel(Calculator.ShortTotal(Scores.Select(p=>p!.Value).ToArray())):Scoring.Level(Index,new[]{50,65,75,85});
 public void Validate(){
  if(Format!="difer-calculator"||Version!=1||FullScores==null||ShortScores==null||FullScores.Length!=7||ShortScores.Length!=4)throw new Exception("Nem támogatott kalkulátorfájl.");
  for(int k=0;k<2;k++){var fields=Calculator.Fields(k==1);var scores=k==1?ShortScores:FullScores;for(int i=0;i<scores.Length;i++)if(scores[i] is int p&&(p<fields[i].Min||p>fields[i].Max))throw new Exception($"Érvénytelen pontszám: {fields[i].Name}.");}
  if(Date.Year<1900||Date.Year>9998)throw new Exception("Érvénytelen dátum.");
 }
 public string Json()=>JsonSerializer.Serialize(this,new JsonSerializerOptions{WriteIndented=true,IgnoreReadOnlyProperties=true});
 public static CalculatorMeasurement Read(string json){
  using var doc=JsonDocument.Parse(json);
  if(doc.RootElement.TryGetProperty("Format",out _)){var m=JsonSerializer.Deserialize<CalculatorMeasurement>(json)??throw new Exception("Üres fájl.");m.Validate();return m;}
  if(!doc.RootElement.TryGetProperty("Values",out _))throw new Exception("Ismeretlen mérési fájl.");
  var old=JsonSerializer.Deserialize<Measurement>(json)??throw new Exception("Üres fájl.");old.Validate();
  var result=new CalculatorMeasurement{Child=old.Child,Group=old.Group,Date=old.Date,FullScores=old.Values.Select(v=>Scoring.Complete(v)?(int?)v.Sum(p=>p??0):null).ToArray()};result.Validate();return result;
 }
 public string Report(){
  Validate();string E(string? s)=>WebUtility.HtmlEncode(s??"");
  var b=new StringBuilder("<!doctype html><html lang='hu'><meta charset='utf-8'><title>DIFER eredménylap</title><style>body{font:16px system-ui;color:#183132;max-width:960px;margin:35px auto}table{border-collapse:collapse;width:100%}td,th{border-bottom:1px solid #ccdada;padding:12px;text-align:left}th{background:#eef6f4}button{padding:10px}@media print{button{display:none}}</style><button onclick='window.print()'>Nyomtatás / Mentés PDF-ként</button><h1>DIFER eredménylap</h1>");
  b.Append($"<p>{(ShortForm?"Rövid DIFER":"Teljes DIFER")} · {Date:yyyy.MM.dd.}<br>Név / kód: {E(Child)} · Csoport: {E(Group)}</p><h2>DIFER-index: {(Complete?Calculator.Number(Index)+" %p · "+Level:"Hiányos mérés")}</h2>");
  b.Append("<table><tr><th>Terület</th><th>Nyerspont</th><th>Eredmény / fejlettségi szint</th></tr>");var fields=Calculator.Fields(ShortForm);
  for(int i=0;i<fields.Length;i++){var p=Scores[i];string state=p is null?"Nincs értékelve":!ShortForm?$"{Calculator.Number(Calculator.Percent(i,p.Value,WholePercent),WholePercent?0:1)} %p · {Calculator.Level(i,p.Value)}":i==0?Calculator.Level(0,p.Value):"Rövid részmutató; önálló szintbesorolás nélkül";b.Append($"<tr><td>{E(fields[i].Name)}</td><td>{(p?.ToString()??"—")} / {fields[i].Max}</td><td>{state}</td></tr>");}b.Append("</table>");
  b.Append(ShortForm?"<p>Összpont = írásmozgás + szocialitás + számlálás + A–Z × 5. Átváltás a DIFER-rendszer.pdf 27. oldalának táblázatával; a megadott pontok között lineáris köztes becsléssel. A szint a nyers összpontból számítódik.</p>":$"<p>A DIFER-index a hét készség {(WholePercent?"egészre lefelé kerekített":"kerekítetlen")} százalékos eredményének átlaga. A készségszintek nyerspontból számítódnak.</p>");
  b.Append("<p>Az összpontszámos adatbevitelből tételenkénti teljesítés nem állapítható meg. Nem hivatalos alkalmazás; a pedagógus által felvett mérés értékelését segíti.</p></html>");return b.ToString();
 }
}
