# S02-search-location — unit-tester

✅ TESTS COMPLETE — S02-search-location

Test matrix coverage (`LocationSearchService`, application-Schicht, namespace `BlazorMAS.Services`; Slice-Entscheidungen 1–2):

| ID | Scenario | Test Name | Status |
|----|----------|-----------|--------|
| UC-01 | Suche mit gültiger Eingabe → Kandidatenliste; Query nach Trim delegiert, Treffer auf `MAX_RESULTS` = 10 begrenzt (12 Treffer vom Fake) | `Location_UC01_SearchLocation_WithValidName_ReturnsCandidateList` | ✅ |
| EC-01a | Eingabe nach Trim kürzer als `MIN_LENGTH` → leere Liste, `IGeocodingService` wird nicht aufgerufen | `Location_EC01a_WhenQueryTooShort_GeocodingFakeIsNotCalled` | ✅ 5 DataRows (`null`, `""`, `"   "`, `" B"`, `"1"`) |

Results: 51/51 passed  |  0 failed  |  0 skipped
(`BlazorMAS.Tests` gesamt; davon 6 neue Tests aus S02 — 1 + 5 DataRows. Vorheriger Stand S01: 45.)

## Files

- `BlazorMAS.Tests/Fakes/FakeGeocodingService.cs` (new) — handgeschriebener Fake für `IGeocodingService` (Slice decision 1): gibt vorbereitete `Results` zurück und protokolliert jede übergebene Query in `Queries`; `WasCalled` für die EC-01a-Assertion. Kein Mock-Framework, kein `HttpMessageHandler`-Stub, kein HTTP.
- `BlazorMAS.Tests/Services/LocationSearchServiceTests.cs` (new) — `[TestInitialize]` erzeugt pro Test einen frischen Fake + SUT (keine geteilten Zustände). UC-01 prüft beides: Normalisierung (`"  Berlin  "` → `"Berlin"` an den Port) und Begrenzung (12 Treffer → 10, Reihenfolge erhalten). EC-01a als `[DataTestMethod]` mit fünf zu kurzen Eingaben inkl. `null` und nur Leerzeichen.

Test-Projekt `BlazorMAS.Tests` existierte bereits (referenziert `BlazorMAS/BlazorMAS.csproj`, MSTest 3.9.3) — keine Projektanlage nötig. Explizite `using Microsoft.VisualStudio.TestTools.UnitTesting;` erforderlich (keine Global-Usings im Projekt).

## Run

`dotnet test BlazorMAS.Tests/BlazorMAS.Tests.csproj --nologo -v q --logger "console;verbosity=minimal"`

- Iteration 1: `Fehler: 0, erfolgreich: 51, übersprungen: 0` — auf Anhieb grün. Implementation unverändert gelassen, kein Test angepasst, kein `[Ignore]`.

## Notes für reviewer-blazor

- Die Begrenzung wird gegen den Fake getestet, weil laut Slice decision 1 die Anwendungsregeln (`MIN_LENGTH`, `Take(MAX_RESULTS)`) in `LocationSearchService` liegen und `IGeocodingService` bewusst ungefiltert liefert. Der HTTP-Port selbst (`GeocodingService`, URL-Bau/JSON/`WeatherServiceException`) gehört laut Slice zu Infrastructure und ist hier nicht abgedeckt — kein UC-/EC-Test der Slice-Datei verlangt ihn.
- EC-01a prüft explizit die Anzahl der Port-Aufrufe (`Queries.Count == 0`), nicht nur das leere Ergebnis — das ist der unterscheidende Teil der Anforderung ("IGeocodingService wird NICHT aufgerufen").
- `LocationSearchService` wirft bei `null`-Geocoding im Konstruktor `ArgumentNullException`; nicht getestet, da kein UC/EC der Slice es verlangt.
- Der Hinweistext "Bitte mindestens 2 Zeichen eingeben" liegt im Component (decision 2) und wird über `LocationSearchService.MIN_LENGTH` gesteuert — UI-Tests (bUnit) sind in dieser Slice nicht vorgesehen.

Ready for reviewer-blazor.

---

# S02-search-location — unit-tester (mode=run, nach Review-Fix R1)

✅ TESTS COMPLETE — S02-search-location (regression run, no new tests)

Anlass: R1-01/R1-02 (`BlazorMAS/Components/Weather/LocationSearch.razor`) und R1-03 (`BlazorMAS/Services/GeocodingService.cs`) — reine Refactorings, kein Verhaltenswechsel beabsichtigt.

## Run

`dotnet test BlazorMAS.Tests/BlazorMAS.Tests.csproj --nologo -v q --logger "console;verbosity=minimal"`

Iteration 1: `Fehler: 0, erfolgreich: 51, übersprungen: 0, gesamt: 51` — **grün, ohne Anpassung**.

Results: 51/51 passed  |  0 failed  |  0 skipped — identisch zum Stand vor R1 (S01 45 + S02 6). Keine Testdatei geändert, kein `[Ignore]`, keine Implementation geändert.

## Abdeckung des Runs

| Suite | ID | Status |
|-------|----|--------|
| `Weather/WeatherConditionTests.cs` | S01 (UC/EC des WX-Modells) | ✅ |
| `Weather/LocationTests.cs` | S01 (UC/EC des WX-Modells) | ✅ |
| `Services/LocationSearchServiceTests.cs` | UC-01, EC-01a | ✅ |

## Refactoring-Prüfung (statisch, gegen die Slice-Verträge)

- `LocationSearch.razor`: `OnInputAsync` ist in `TryHandleTooShortInput` (EC-01a-Hinweistext, `MIN_LENGTH`) und `RunDebouncedSearchAsync` (Debounce, Verwerfen veralteter Antworten via `ReferenceEquals(cts, _debounceCts)`, `WeatherServiceException` → Hinweis) zerlegt. Reihenfolge der Schritte (Cancel/Dispose → neue CTS → Kurz-Check → Debounce) unverändert; Contract des Components (`OnLocationSelected`, `IDisposable`) unverändert. Kein Test der Suite deckt das Component ab (bUnit ist in dieser Slice nicht vorgesehen) — daher kein Nachweis durch Tests, aber kein Contract-Bruch erkennbar.
- `GeocodingService.cs`: Mapping aus `SearchAsync` herausgelöst in `MapResults`/`ToLocation` (private statische Helper, JSON-Records unverändert). URL-Bau inkl. `Uri.EscapeDataString` (SECURITY-Hinweis vorhanden), Fehlerabbildung (`HttpRequestException`/`JsonException` → `WeatherServiceException`; `OperationCanceledException` nur bei externem `ct` weitergereicht, sonst Timeout → `WeatherServiceException`) unverändert. Zusätzlich `ArgumentNullException.ThrowIfNull(httpClientFactory)` im Konstruktor — defensive Härtung, kein UC/EC der Slice betroffen.
- `LocationSearchService` und `IGeocodingService` (die unter Test stehende Application-Schicht) wurden in R1 nicht angefasst — die 6 S02-Tests prüfen weiterhin Trim/`MIN_LENGTH`/`Take(MAX_RESULTS)` und "Port wird nicht aufgerufen".

## Fazit

Keine Implementation-Regression, keine Testanpassung nötig. Ready for reviewer-blazor.

---

# S02-search-location — unit-tester (mode=run, Regression Run 2 nach R1-12/R1-13/R1-14)

✅ TESTS COMPLETE — S02-search-location (regression run, no new tests)

Anlass: R1-12/R1-13/R1-14 (`BlazorMAS/Components/Weather/LocationSearch.razor`) — ausschließlich Komplexitäts-/Sauberkeitsrefactorings, kein Verhaltenswechsel beabsichtigt (Quelle: `R1-review-delta.md`, `S02-search-location-implementer-ui-fix.md`).

## Run

`dotnet test BlazorMAS.Tests/BlazorMAS.Tests.csproj --nologo -v q --logger "console;verbosity=minimal"`

Iteration 1: `Gesamtzahl Tests: 51, Bestanden: 51` — **grün, ohne Anpassung**. Exit-Code 0.

Results: 51/51 passed  |  0 failed  |  0 skipped — identisch zu Regression Run 1 und zum Stand vor R1 (S01 45 + S02 6). Keine Testdatei geändert, kein `[Ignore]`, keine Implementation geändert.

## Abdeckung des Runs

| Suite | ID | Status |
|-------|----|--------|
| `Weather/WeatherConditionTests.cs` | S01 (UC/EC des WX-Modells) | ✅ |
| `Weather/LocationTests.cs` | S01 (UC/EC des WX-Modells) | ✅ |
| `Services/LocationSearchServiceTests.cs` | UC-01, EC-01a | ✅ |

## Refactoring-Prüfung (statisch, gegen die Slice-Verträge)

- **R1-12** — `RunDebouncedSearchAsync`: das redundante `if (ct.IsCancellationRequested) { return; }` ist entfernt; Abbruch läuft allein über `Task.Delay(DebounceMs, ct)` → `OperationCanceledException`-Fang, das Verwerfen veralteter Antworten weiterhin über `ReferenceEquals(cts, _debounceCts)` nach `SearchAsync`. Reihenfolge Cancel/Dispose → neue CTS → Kurz-Check → Debounce unverändert; `WeatherServiceException` → leere Liste + Hinweis (Entscheidung 5) unverändert.
- **R1-13** — `OnKeyDownAsync` enthält nur noch vier blanke cases ohne `when`-Guards; der Leeren-Liste-Guard sitzt jetzt in `MoveActiveIndex` (`if (_candidates.Count == 0) { return; }`), Wrap-around-Arithmetik unverändert; Enter delegiert an `SelectActiveAsync()` mit Index-Grenzprüfung; Escape unverändert.
- **R1-14** — `var ct = cts.Token;` ist in `OnInputAsync` tatsächlich entfernt; in `RunDebouncedSearchAsync` vorhanden und in Gebrauch (`Task.Delay`, `SearchAsync`).
- Contract des Components unverändert: `[Parameter] OnLocationSelected`, `IDisposable`, `@implements IDisposable`. Keine Signatur von `LocationSearchService`/`IGeocodingService` berührt — die 6 S02-Tests prüfen weiterhin Trim/`MIN_LENGTH`/`Take(MAX_RESULTS)` und "Port wird nicht aufgerufen".

## Fazit

Keine Implementation-Regression, keine Testanpassung nötig. Hinweis wie bisher: kein Test der Suite deckt das Component selbst ab (bUnit ist in dieser Slice nicht vorgesehen) — die grünen Ergebnisse bestätigen, dass die Application-/Domain-Verträge unverändert sind, nicht das Verhalten des Components.

Ready for reviewer-blazor.
