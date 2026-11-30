using System.Text.Json;
namespace Difer;
public record Item(string Name, int Max=1, int Min=0);
public record Skill(string Name, Item[] Items, int[] Starts, int Page) {
 public int Max => Items.Sum(i=>i.Max);
 public string Level(double points) => Scoring.Level(points, Starts);
}
public static class Scoring {
 public static readonly string[] Levels={"Előkészítő","Kezdő","Haladó","Befejező","Optimum"};
 public static string Level(double points,int[] starts) => Levels[starts.Count(s=>points>=s)];
 public static double Percent(Skill s,int?[] values) => 100.0*values.Sum(v=>v??0)/s.Max;
 public static bool Complete(int?[] values) => values.All(v=>v.HasValue);
 public static double Index(int?[][] values) => Catalog.Skills.Select((s,i)=>Percent(s,values[i])).Average();
}
public static class Catalog {
 static Item[] Binary(IEnumerable<string> names)=>names.Select(n=>new Item(n)).ToArray();
 static IEnumerable<string> Numbered(string prefix,int n)=>Enumerable.Range(1,n).Select(i=>$"{prefix} {i}");
 public static readonly Skill[] Skills={
 new("Írásmozgás-koordináció",Binary(Enumerable.Range(1,8).SelectMany(i=>new[]{"Tartalom","Elhelyezés","Méret"}.Select(t=>$"{i}. rajz – {t}"))),new[]{6,12,17,22},28),
 new("Beszédhanghallás",Binary(Numbered("Feladat",60)),new[]{31,42,48,54},30),
 new("Relációszókincs",Binary("A B C D E F G H I J K L M N O P R S T U V X Y Z".Split(' ').Select(s=>$"{s} feladat")),new[]{12,17,20,22},31),
 new("Elemi számolás",new[]{new Item("Számlálás 0–21",21)}.Concat(Binary(new[]{"30","40","50","100","500"}.Select((s,i)=>$"Számkörátlépés {(char)('A'+i)} – {s}"))).Concat(Binary(new[]{"2→0","3→1","6→3","11→8","21→18","51→48","101→98","501→498"}.Select((s,i)=>$"Visszafelé {(char)('A'+i)} – {s}"))).Concat(Binary(new[]{"1","3","5","6","10","12","15","20","4 csoport","16","rendezés"}.Select((s,i)=>$"Pálcikák {(char)('A'+i)} – {s}"))).Concat(Binary("A B C D E F G H I".Split(' ').Select(s=>$"Számképfelismerés {s}"))).Concat(Binary("A B C D".Split(' ').Select(s=>$"Számolvasás {s}"))).ToArray(),new[]{29,41,47,53},32),
 new("Tapasztalati következtetés",Binary(Numbered("Feladat",32)),new[]{10,16,23,28},33),
 new("Tapasztalati összefüggés-megértés",Binary(new[]{"Megbotlás","Forint","Eső","Sérülés","Radír","Kör","Felhő","Alma"}.SelectMany((n,i)=>new[]{"N/C – feltétel","!/? – szükségszerűség","O/E – okság","M/N – gyakoriság"}.Select(t=>$"{i+1}. {n}: {t}"))),new[]{10,17,23,28},34),
 new("Szocialitás",new[]{"Társas feladat – társakhoz való viszony","Társas feladat – késleltetett utasítás","Kapcsolatfelvétel – 1. vizsgálat","Kapcsolatfelvétel – 2. vizsgálat","Kapcsolatfelvétel – 3. vizsgálat"}.Concat(new[]{"Sanyi","Jutka","Jancsi","Mari","Laci"}.Select(n=>$"Erkölcsi érzék – {n}")).Concat(new[]{"Összefüggés-megértés","Beszédhanghallás","Következtetés","Relációszókincs","Elemi számolás"}.Select(n=>$"Feladatvállalás – {n}")).Concat(Enumerable.Range(1,3).SelectMany(i=>new[]{"Kitartás","Érzelmi viszonyulás","Koncentrálás"}.Select(t=>$"Feladattartás {i}. vizsgálat – {t}"))).Select(n=>new Item(n,5,1)).ToArray(),new[]{60,78,90,103},35)
 };
 public static int?[][] Blank()=>Skills.Select(s=>new int?[s.Items.Length]).ToArray();
}
public class Measurement {
 public int Version {get;set;}=1;
 public string Child {get;set;}="";
 public string Group {get;set;}="";
 public string Examiner {get;set;}="";
 public DateTime Date {get;set;}=DateTime.Today;
 public string Notes {get;set;}="";
 public int?[][] Values {get;set;}=Catalog.Blank();
 public void Validate(){
  if(Version!=1||Values==null||Values.Length!=Catalog.Skills.Length)throw new Exception("Nem támogatott mérési fájl.");
  for(int s=0;s<Values.Length;s++){
   if(Values[s]==null||Values[s].Length!=Catalog.Skills[s].Items.Length)throw new Exception("Hibás tételszám.");
   for(int i=0;i<Values[s].Length;i++)if(Values[s][i] is int v && (v<Catalog.Skills[s].Items[i].Min||v>Catalog.Skills[s].Items[i].Max))throw new Exception("Érvénytelen pontszám.");
  }
  for(int i=0;i<24;i+=3){var a=Values[0];if(a[i]==0&&(a[i+1]>0||a[i+2]>0)||a[i+1]==0&&a[i+2]>0)throw new Exception("Ellentmondásos írásmozgás-értékelés.");}
 }
 public string Json()=>JsonSerializer.Serialize(this,new JsonSerializerOptions{WriteIndented=true});
}
