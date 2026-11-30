# DIFER – Kalkulátor 1.1

Magyar nyelvű Windows-alkalmazás **teljes és rövid DIFER** eredmények kiértékelésére. Sötét, kétoszlopos felület: bal oldalon összpontszámok, jobb oldalon azonnal frissülő DIFER-index és eredménysávok.

## Letöltés

- **[32 bites Windows 10 – letöltés](https://github.com/matigyorgy/DIFER/raw/refs/heads/main/downloads/DIFER-Windows-10-32bit.zip)**
- **[64 bites Windows 10 / Windows 11 – letöltés](https://github.com/matigyorgy/DIFER/raw/refs/heads/main/downloads/DIFER-Windows-10-11-64bit.zip)**

Csomagold ki a ZIP-et, majd indítsd el a **DIFER.exe** fájlt. Külön .NET-telepítés nem szükséges. A program nincs digitálisan aláírva.

[Legfrissebb kiadás](https://github.com/matigyorgy/DIFER/releases/latest) · [Részletes használati útmutató és pontozási szabályok](docs/Hasznalati-utmutato.txt)

## Használat

1. Válaszd ki a **Teljes DIFER** vagy **Rövid DIFER** mérési változatot.
2. Add meg az összpontszámokat. Az üres mező nem nulla pont; az érvénytelen értéket jelzi a program.
3. Olvasd le a frissülő eredményt. A teljes mérésben mind a hét készség saját szintbesorolást kap. A rövid mérés a PDF rövid indexét számolja a négy összetevőből.
4. Mentsd a mérést helyi JSON-fájlba, vagy készíts nyomtatható jelentést a **Jelentés / PDF** gombbal.

A **Mintapélda** a felhasználó referenciaképének pontjait tölti be. A pontos százalékok átlaga 83,7 %p; az **Egész %p** kapcsolóval a mintaképnek megfelelő 83,4 %p adódik. A jelentés feltünteti a számítási módot.

A **Tételes felvétel** megnyitja a korábbi, 234 beviteli mezős részletes rögzítőt. Az összpontszámos kalkulátor és a részletes rögzítő külön adatokat kezel. Korábbi tételes mentés a kalkulátorba is beolvasható, a kitöltött készségek összpontszámainak átvételével.

## A rövid mérés értelmezése

Nyers összpont = írásmozgás (0–24) + hét rövid szocialitásértékelés összege (7–35) + rövid számlálás (0–25) + A–Z helyes válaszok (0–24) × 5.

Az index a `DIFER-rendszer.pdf` 27. oldalának táblázatából adódik. A táblázat pontjai között lineáris becslést használ, a szintet közvetlenül a nyers összpontból állapítja meg. A rövid részmutatókhoz nem talál ki önálló készségszinteket. A PDF képletében megadott 5-ös szocialitásminimum helyett a hét darab 1–5 pontos megfigyelésből következő 7-es minimumot ellenőrzi. Részletek az útmutatóban.

## Fordítás és ellenőrzés

.NET 8 SDK és PowerShell:

```powershell
./Build.ps1 -Runtime win-x64
./Build.ps1 -Runtime win-x86
```

Kimenet: `kiadas/win-x64` vagy `kiadas/win-x86`.

```sh
dotnet run --project tests/Tests.csproj
```

344 ellenőrzés: készségszintek, teljes/rövid index, táblázati határértékek, beviteli tartományok, JSON-mentés, korábbi fájlok importja és HTML-jelentés.

A Windows-célplatformokra fordítás ellenőrzött; tényleges Windows 10/11-es felületi teszt a készítéskor használt Linux-környezetben nem történt.

## Források

A felhasználó által rendelkezésre bocsátott `DIFER-rendszer.pdf` és `Difer-kiértékelése-1.pdf`. Az eredeti dokumentumok nem részei a nyilvános tárolónak. A pedagógusi vizsgálathoz az eredeti feladatlapokat és útmutatót kell használni.

Nem hivatalos DIFER-alkalmazás; nem ad BTMN/SNI diagnózist, nem dönt iskolaérettségről. A mérési fájlokat ne töltsd fel a nyilvános tárolóba.
