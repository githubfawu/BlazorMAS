# S01-wx-model — unit-tester

✅ TESTS COMPLETE — S01-wx-model

Test matrix coverage (UC-02 mapping context, decisions 2 und 3; `Location` decision 4):

| ID | Scenario | Test Name | Status |
|----|----------|-----------|--------|
| UC-02 | FromWmoCode, alle 28 definierten WMO-Codes (0,1,2,3,45,48,51,53,55,56,57,61,63,65,66,67,71,73,75,77,80,81,82,85,86,95,96,99) | `WeatherCondition_UC02_FromWmoCode_WithKnownCode_ReturnsMappedCondition` | ✅ 28 DataRows |
| EC-02b | FromWmoCode mit unbekanntem Code (4, 100, -5) → `Unknown` | `WeatherCondition_EC02b_FromWmoCode_WithUnknownCode_ReturnsUnknown` | ✅ 3 DataRows |
| UC-02 | SymbolPath jedes definierten Members: Pfad relativ zu `WeatherIcons.BASE_URL`, kein `svg/`-Präfix, kein führender `/`, `.svg` | `WeatherCondition_UC02_SymbolPath_WithDefinedCondition_ReturnsCdnRelativePath` | ✅ |
| UC-02 | SymbolPath-Stichproben konkreter Dateinamen (sunny, partly-cloudy, cloudy, fog, pouring, snowy-heavy, lightning, lightning-rainy) | `WeatherCondition_UC02_SymbolPath_WithKnownConditions_ReturnsExpectedIconFile` | ✅ 8 DataRows |
| EC-02b | SymbolPath(`Unknown`) → `/img/weather-unknown.svg` (app-relativ, = `FALLBACK_ICON_PATH`) | `WeatherCondition_EC02b_SymbolPath_WhenUnknown_ReturnsLocalFallbackPath` | ✅ |
| UC-02 | Description jedes definierten Members: nicht leer, nicht `"unbekannt"` | `WeatherCondition_UC02_Description_WithDefinedCondition_ReturnsGermanText` | ✅ |
| EC-02b | Description(`Unknown`) → `"unbekannt"` | `WeatherCondition_EC02b_Description_WhenUnknown_ReturnsUnbekannt` | ✅ |
| UC-01 | Location: identische Werte → gleich, gleicher Hash (Cache-Key, decision 4) | `Location_UC01_Equals_WithIdenticalValues_ReturnsTrue` | ✅ |
| UC-01 | Location: unterschiedliche PLZ bei sonst gleichen Werten → ungleich | `Location_UC01_Equals_WithDifferentPostalCode_ReturnsFalse` | ✅ |

Results: 45/45 passed  |  0 failed  |  0 skipped

## Files

- `BlazorMAS.Tests/Weather/WeatherConditionTests.cs` (new) — hand-written MSTest, `[DataTestMethod]`/`[DataRow]` für die Code-Mapping-Tabelle. Kein HTTP-Stub, kein bUnit, keine Mocking-Bibliothek, keine Fakes nötig (reine Mapping-Funktionen ohne Abhängigkeiten).
- `BlazorMAS.Tests/Weather/LocationTests.cs` (new) — Value-Equality des Records (== und `GetHashCode`), getrennte Datei, damit die Testklassen den Klassen unter test entsprechen (`{ClassUnderTest}Tests`).

Test-Projekt `BlazorMAS.Tests` existierte bereits (referenziert `BlazorMAS/BlazorMAS.csproj`, MSTest 3.9.3) — keine Projektanlage nötig. Beide Dateien brauchen explizite `using Microsoft.VisualStudio.TestTools.UnitTesting;` (kein Global-Using im Projekt).

## Run

`dotnet test BlazorMAS.Tests/BlazorMAS.Tests.csproj --nologo -v q --logger "console;verbosity=minimal"`

- Iteration 1: Build-Fehler CS0246 (`TestMethod`/`DataRow` nicht gefunden) → fehlende using-Direktive in den Testdateien, korrigiert.
- Iteration 2: `Fehler: 0, erfolgreich: 45, übersprungen: 0` — Implementation unverändert gelassen, kein Test `[Ignore]`.

## Notes für reviewer-blazor

- Die Tests codieren die in decision 3 getroffene Icon-Quelle: `SymbolPath` liefert Dateinamen **ohne** `svg/`-Präfix, weil `WeatherIcons.BASE_URL` bereits auf `.../MaterialDesign@latest/svg/` endet. Der in `S01-wx-model-implementer-domain.md` gemeldete Blocker (open-meteo/icons = 404) ist damit behoben; die Tests prüfen diese Konsistenz strukturell (kein doppeltes Präfix) und exemplarisch (8 konkrete Dateinamen).
- `SymbolPath` für `Unknown` wird bewusst app-relativ (`/img/...`) getestet — der UI-Layer muss CDN-Pfade (ohne führenden `/`) mit `BASE_URL` kombinieren, sonst direkt verwenden. Diese Konvention ist durch die beiden SymbolPath-Tests festgeschrieben.
- Die drei in requirements.md genannten UC-02-Tests (`WeatherForecast_EC02a_WhenApiFails_…`) gehören laut Slice zu S03 und wurden hier nicht erzeugt.

Ready for reviewer-blazor.
