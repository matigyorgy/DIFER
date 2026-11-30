using System.Net;
using System.Text;
namespace Difer;
public static class Report {
 public static string Create(Measurement m){
  string E(string? s)=>WebUtility.HtmlEncode(s??"");var b=new StringBuilder("<!doctype html><html lang='hu'><meta charset='utf-8'><title>DIFER jelentés</title><style>body{font:15px system-ui;max-width:1050px;margin:40px auto;color:#182d3b}table{width:100%;border-collapse:collapse;margin-bottom:25px}td,th{padding:9px;border:1px solid #ccd5dd;text-align:left}th{background:#edf3f6}h2{margin-top:35px}@media print{button{display:none}body{margin:0}tr{break-inside:avoid}}</style><button onclick='window.print()'>Nyomtatás / Mentés PDF-ként</button><h1>DIFER – Mérési eredmények</h1>");
  b.Append($"<p>Név / kód: <b>{E(m.Child)}</b> · Csoport: {E(m.Group)}<br>Mérés: {m.Date:yyyy.MM.dd.} · Vizsgáló: {E(m.Examiner)}</p><p>{E(m.Notes)}</p>");
  if(m.Values.All(Scoring.Complete)){double x=Scoring.Index(m.Values);b.Append($"<h2>DIFER-index: {x:0.0} % – {Scoring.Level(x,new[]{50,65,75,85})}</h2>");}else b.Append("<h2>DIFER-index: hiányos mérés</h2>");
  b.Append("<table><tr><th>Készség</th><th>Pont</th><th>Eredmény</th><th>Szint</th></tr>");
  for(int s=0;s<Catalog.Skills.Length;s++){var sk=Catalog.Skills[s];var v=m.Values[s];bool full=Scoring.Complete(v);b.Append($"<tr><td>{E(sk.Name)}</td><td>{v.Sum(x=>x??0)} / {sk.Max}{(full?"":" (részleges)")}</td><td>{(full?$"{Scoring.Percent(sk,v):0.0} %":"—")}</td><td>{(full?sk.Level(v.Sum(x=>x??0)):"Hiányos mérés")}</td></tr>");}b.Append("</table>");
  for(int s=0;s<Catalog.Skills.Length;s++){var sk=Catalog.Skills[s];b.Append($"<h2>{E(sk.Name)}</h2><table><tr><th>Tétel</th><th>Pont</th><th>Értékelés</th></tr>");for(int i=0;i<sk.Items.Length;i++){var v=m.Values[s][i];var item=sk.Items[i];string state=v is null?"Nincs értékelve":item.Max==1?(v==1?"Működik":"Még nem működik"):item.Max==5?new[]{"","Még hibásan működik","Még nem működik","Működik","Jól működik","Nagyon jól működik"}[v.Value]:"Számlálás";b.Append($"<tr><td>{E(item.Name)}</td><td>{(v is null?"—":v.ToString())} / {item.Max}</td><td>{state}</td></tr>");}b.Append("</table>");}
  b.Append("<p>Teljes DIFER. A szint készségenként értelmezett; a tételek mellett a teljesítés értékelése szerepel. A százalékok számított értékek, egy tizedesre kerekítve; a besorolás a nyerspontokból történik. Forrás: a mellékelt DIFER-rendszer.pdf, 26., 28–35. PDF-oldal. Nem hivatalos alkalmazás; nem diagnózis.</p></html>");return b.ToString();
 }
}
