# DIFER – Mérési eredmények

Magyar nyelvű, helyben működő Windows-alkalmazás a pedagógus által felvett **teljes DIFER** eredményeinek rögzítésére és kiértékelésére.

## Letöltés

**[Letölthető Windows-változatok](https://github.com/matigyorgy/DIFER/releases/latest)**

- **[32 bites Windows 10 – letöltés](https://github.com/matigyorgy/DIFER/raw/refs/heads/main/downloads/DIFER-Windows-10-32bit.zip)**
- **[64 bites Windows 10 vagy Windows 11 – letöltés](https://github.com/matigyorgy/DIFER/raw/refs/heads/main/downloads/DIFER-Windows-10-11-64bit.zip)**

A fenti hivatkozásokkal vagy a kiadás leírásában lévő linkekkel a megfelelő ZIP-et töltsd le. Csomagold ki, majd indítsd el a `DIFER.exe` fájlt. Nincs szükség külön .NET telepítésére. A ZIP-ek használati útmutatót is tartalmaznak. A program nincs digitálisan aláírva.

A **Code → Download ZIP** a forráskódot tölti le; az indítható program a **Releases** részben található.

## Funkciók

- Hét készség, 234 beviteli mező, tételenkénti teljesítésértékelés.
- Készségenként pontszám, százalék és fejlettségi szint: előkészítő, kezdő, haladó, befejező, optimum.
- Összesített DIFER-index teljes mérés esetén.
- Hiányzó értékek és nulla pontos válaszok elkülönítése.
- Helyi JSON mentés és visszatöltés, részletes nyomtatható HTML-jelentés.

Az öt fejlettségi szint a készség egészére vonatkozik; egyetlen feladat mellett a teljesítés értékelése szerepel. A rövidített tesztváltozatok és a beszédhanghallás 15 tételes megállási szabálya nem támogatott.

**[Részletes használati útmutató és szinthatárok](docs/Hasznalati-utmutato.txt)**

## Fordítás

.NET 8 SDK szükséges. PowerShellből:

```powershell
./Build.ps1 -Runtime win-x64
./Build.ps1 -Runtime win-x86
```

A kimenet a `kiadas/win-x64` vagy `kiadas/win-x86` mappába kerül.

A számítások ellenőrzése külön is futtatható:

```sh
dotnet run --project tests/Tests.csproj
```

## Források és ellenőrzés

Az alkalmazás a felhasználó által rendelkezésre bocsátott `DIFER-rendszer.pdf` és `Difer-kiértékelése-1.pdf` alapján készült. Az eredeti PDF-eket ez a tároló nem tartalmazza. A vizsgálathoz az eredeti feladatlapokat és pedagógusi útmutatót kell használni.

Nem hivatalos DIFER-alkalmazás; nem ad BTMN/SNI diagnózist és nem dönt iskolaérettségről. A százalékokat matematikailag számítja, a készségek szintjét nyerspont alapján állapítja meg. A részletek az útmutatóban olvashatók.

A kiadáshoz 87 automatikus ellenőrzés tartozik. A Windows célplatformokra fordítás ellenőrizhető; tényleges Windows 10/11-es indítási és felületi teszt a készítéskor használt Linux-környezetben nem történt.

A mérési fájlokat ne töltsd fel a nyilvános tárolóba.
