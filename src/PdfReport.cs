using PdfSharp.Drawing;
using PdfSharp.Fonts;
using PdfSharp.Pdf;
namespace Difer;

public static class PdfReport {
 static readonly object FontLock=new();
 public static byte[] Create(CalculatorMeasurement measurement){
  measurement.Validate();
  lock(FontLock){if(GlobalFontSettings.FontResolver==null)GlobalFontSettings.FontResolver=new EmbeddedFonts();}
  using var document=new PdfDocument();document.Info.Title="DIFER – Mérési eredménylap";document.Info.Author="DIFER Kalkulátor";
  using(var page=new Layout(document)){
   page.Paragraph("DIFER",11,true,accent:true);page.Paragraph("Mérési eredménylap",23,true);page.Space(6);
   page.Paragraph(measurement.ShortForm?"Rövid DIFER":"Teljes DIFER",12,true);
   page.Paragraph("Mérés napja: "+measurement.Date.ToString("yyyy.MM.dd."),10);
   page.Paragraph("Név / kód: "+(string.IsNullOrWhiteSpace(measurement.Child)?"—":measurement.Child),10);
   page.Paragraph("Csoport: "+(string.IsNullOrWhiteSpace(measurement.Group)?"—":measurement.Group),10);page.Space(15);
   page.Paragraph(measurement.Complete?"DIFER-index: "+Calculator.Number(measurement.Index)+" %p":"DIFER-index: hiányos mérés",20,true,accent:true);
   page.Paragraph(measurement.Complete?"Fejlettségi szint: "+measurement.Level:"A hiányzó mezők nincsenek nulla pontként értékelve.",11,true);page.Space(15);
   var fields=Calculator.Fields(measurement.ShortForm);
   for(int i=0;i<fields.Length;i++){
    var p=measurement.Scores[i];string value=p.HasValue?$"{p} / {fields[i].Max} pont":"Nincs értékelve";double? percent=null;
    if(p.HasValue){
     if(!measurement.ShortForm){percent=Calculator.Percent(i,p.Value,measurement.WholePercent);value+=$"   ·   {Calculator.Number(percent.Value,measurement.WholePercent?0:1)} %p   ·   {Calculator.Level(i,p.Value)}";}
     else {percent=100.0*p.Value/fields[i].Max;value+=i==0?"   ·   "+Calculator.Level(0,p.Value):i==3?$"   →   {p*5} súlyozott pont":"   ·   Rövid részmutató";}
    }
    page.Result(fields[i].Name,value,percent);
   }
   page.Space(12);
   if(measurement.ShortForm){
    if(measurement.Complete)page.Paragraph($"Rövid DIFER nyers összpont: {Calculator.ShortTotal(measurement.Scores.Select(p=>p!.Value).ToArray())} / 204.",10,true);
    page.Paragraph("Összpont = írásmozgás + szocialitás + számlálás + A–Z × 5. Átváltás a DIFER-rendszer.pdf 27. oldalának táblázatával; a táblázat köztes pontjai között lineáris becsléssel. A fejlettségi szint a nyers összpontból számítódik.",9);
    page.Paragraph("Az írásmozgás kivételével a rövid részmutatókhoz nincs önálló készségszint-besorolás. A sávok a megadott nyerspont és a részmutató maximumának arányát jelzik.",9);
   }else page.Paragraph("Számítás: a hét készség "+(measurement.WholePercent?"egészre lefelé kerekített":"kerekítetlen")+" százalékos eredményének átlaga. A készségek fejlettségi szintje a nyerspontszám alapján számítódik.",9);
   page.Paragraph("Nem hivatalos DIFER-alkalmazás. A pedagógus által felvett mérés értékelését segíti. Az összpontszámokból tételenkénti teljesítés nem állapítható meg.",9);
  }
  using var stream=new MemoryStream();document.Save(stream,false);return stream.ToArray();
 }
 sealed class EmbeddedFonts:IFontResolver {
  public FontResolverInfo? ResolveTypeface(string familyName,bool bold,bool italic)=>new(bold?"DiferBold":"DiferRegular");
  public byte[]? GetFont(string faceName){string suffix=faceName=="DiferBold"?".Fonts.DejaVuSans-Bold.ttf":".Fonts.DejaVuSans.ttf";var assembly=typeof(PdfReport).Assembly;var name=assembly.GetManifestResourceNames().Single(n=>n.EndsWith(suffix,StringComparison.Ordinal));using var source=assembly.GetManifestResourceStream(name)!;using var data=new MemoryStream();source.CopyTo(data);return data.ToArray();}
 }
 sealed class Layout:IDisposable {
  readonly PdfDocument document;XGraphics graphics=null!;PdfPage page=null!;double y;int number;
  const double Margin=42,Bottom=58;readonly XBrush ink=new XSolidBrush(XColor.FromArgb(28,50,52)),accent=new XSolidBrush(XColor.FromArgb(30,121,105)),muted=new XSolidBrush(XColor.FromArgb(88,107,109));
  public Layout(PdfDocument document){this.document=document;NewPage();}
  XFont Font(double size,bool bold)=>new("DIFER",size,bold?XFontStyleEx.Bold:XFontStyleEx.Regular,new XPdfFontOptions(PdfFontEncoding.Unicode));
  void NewPage(){if(graphics!=null){Footer();graphics.Dispose();}page=document.AddPage();page.Size=PdfSharp.PageSize.A4;graphics=XGraphics.FromPdfPage(page);y=Margin;number++;}
  void Footer(){graphics.DrawString("DIFER – Mérési eredménylap",Font(8,false),muted,new XPoint(Margin,page.Height.Point-27));graphics.DrawString(number.ToString(),Font(8,false),muted,new XPoint(page.Width.Point-Margin-10,page.Height.Point-27));}
  double Width=>page.Width.Point-2*Margin;
  void Ensure(double height){if(y+height>page.Height.Point-Bottom)NewPage();}
  // Hard wrapping also handles identifiers with no spaces, without clipping the right edge.
  string[] Wrap(string text,XFont font){
   var lines=new List<string>();
   foreach(string paragraph in text.Replace("\r","").Replace('\t',' ').Split('\n')){
    string line="";
    foreach(char c in paragraph){if(line.Length>0&&graphics.MeasureString(line+c,font).Width>Width){int split=line.LastIndexOf(' ');if(split>0){lines.Add(line[..split]);line=line[(split+1)..]+c;}else{lines.Add(line);line=c.ToString();}}else line+=c;}
    lines.Add(line);
   }
   return lines.ToArray();
  }
  public void Paragraph(string text,double size,bool bold=false,bool accent=false){var font=Font(size,bold);double lineHeight=size*1.45;foreach(var line in Wrap(text,font)){Ensure(lineHeight);graphics.DrawString(line,font,accent?this.accent:ink,new XRect(Margin,y,Width,lineHeight),XStringFormats.TopLeft);y+=lineHeight;}y+=4;}
  public void Space(double space){y+=space;}
  public void Result(string title,string value,double? percent){
   var titleFont=Font(10.5,true);var valueFont=Font(10,false);var titleLines=Wrap(title,titleFont);var valueLines=Wrap(value,valueFont);Ensure(titleLines.Length*16+valueLines.Length*15+22);
   Paragraph(title,10.5,true);Paragraph(value,10);
   graphics.DrawRectangle(new XSolidBrush(XColor.FromArgb(224,235,232)),Margin,y,Width,3);
   if(percent.HasValue)graphics.DrawRectangle(accent,Margin,y,Width*Math.Clamp(percent.Value,0,100)/100,3);y+=14;
  }
  public void Dispose(){if(graphics!=null){Footer();graphics.Dispose();}}
 }
}
