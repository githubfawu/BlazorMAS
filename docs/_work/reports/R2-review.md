# Review-Bericht R2 — plan 20261125-weather-forecast

> Hinweis: reviewer-blazor kann im eigenen Modus keine Dateien schreiben; dieser Bericht
> wurde vom Orchestrator aus der Reviewer-Ausgabe übernommen.

- **Batch:** R2 (S03-load-forecast, S04-sun-advice)
- **Datum:** 2026-11-25
- **Ergebnis:** 0 🔴 / 5 🟠 / 3 🟡 / 2 🟢

## Layer Separation
PASS. Gemäß D1 keine Layer-Verletzungen. Ordnertrennung `Weather/` ↔ `Services/` eingehalten;
DI-Registrierung beschränkt auf Program.cs.

## DDD Naming Consistency
- S03: PASS. `LoadForecastAsync` weicht vom UC-Namen ab, folgt aber dem Skeleton → kein Issue.
- S04: Abweichung → R2-05 (Stufenzuordnung um eine Stufe verschoben).

## Clean Code / SOLID / KISS
Komplexität > 5 in R2-01, R2-02, R2-03. Keine Methode > 80 Zeilen, keine Verschachtelung > 3,
keine Konstruktoren > 5 Parameter, kein statischer Zustand.

## Timeout-Abbildung FetchAsync
Logik korrekt (Timeout bei intaktem Caller-Token → WeatherServiceException; echter Abbruch →
durchgereicht; WeatherServiceException → durchgereicht). Testabdeckung unvollständig → R2-04.
Hinweis: OpenMeteoWeatherApi bildet Timeout selbst ab; Service-Zweig = zweite Schutzschicht;
Produktionspfad ungetestet → R2-08.

## Testabdeckung UC/EC
UC-02 ✅ (3 Tests), EC-02a ✅ (5 Tests, ein Abbruch-Zweig fehlt → R2-04), UC-04 ✅ (4 Tests).
Kein `.Result`/`.Wait()`, handgeschriebener Fake, keine echte DB/HTTP.

## OWASP (S03 security-sensitive)
PASS. Koordinaten als double mit InvariantCulture, kein String-Input → kein Injection-Risiko;
festes HTTPS; Timeout 10 s; keine Secrets/Logs mit sensiblen Daten; keine internen Details in Fehlermeldungen.

## Fix now (🟠)
| ID | Slice | Layer | Datei:Zeile | Thema | Empfehlung |
|----|-------|-------|-------------|-------|-----------|
| R2-01 | S03 | application | WeatherForecastService.cs:42-66 | LoadForecastAsync Komplexität ≈ 20 (12× \|\| + 4× Längenprüfung) | Validierung in `ValidateDaily(OpenMeteoDaily?)` auslagern (counts-Array, Any null/0, Distinct>1) |
| R2-02 | S03 | application | WeatherForecastService.cs:108-138 | MapDay Komplexität ≈ 7 | `ParseDate(string?)` + `OptionalValue(values, index)` extrahieren |
| R2-03 | S03 | infrastructure | OpenMeteoWeatherApi.cs:58-66 | GetAsync Komplexität 6 (inneres if im catch) | `catch (OperationCanceledException ex) when (!ct.IsCancellationRequested)` → Komplexität 5 |
| R2-04 | S03 | tests | WeatherForecastServiceTests.cs:208-222 | Durchreich-Zweig bei Caller-Abbruch ungetestet | `WeatherForecast_EC02a_WhenCallerCancels_RethrowsOperationCanceledException` ergänzen |
| R2-05 | S04 | domain | SunProtectionAdvice.cs:9-27 | Stufenzuordnung WHO-widrig: 3–5→Low, 6–7→Moderate, 8–10→High; VeryHigh nie vergeben; Doku/Test inkonsistent | LevelFor neu zuordnen: ≤2 Low, ≤5 Moderate, ≤7 High, ≤10 VeryHigh, else Extreme; None reserviert; TextFor+Doku+DataRows+Testname anpassen |

## Zurückgestellt Phase 5 (🟡/🟢)
| ID | Schwere | Slice | Thema |
|----|---------|-------|-------|
| R2-06 | 🟡 | S03 | Catch-all `Exception` verdeckt Programmierfehler → Filter auf HttpRequestException/JsonException einengen |
| R2-07 | 🟡 | S03 | Exception-Texte in OpenMeteoWeatherApi englisch → deutsch |
| R2-08 | 🟡 | S03 | Infrastructure ungetestet (URL/InvariantCulture/Timeout) — optional Stub-HttpMessageHandler in Phase 5 |
| R2-09 | 🟢 | S03 | Doku-Wortwahl „abgestimmtes Token“ → „abgebrochenes Token“ |
| R2-10 | 🟢 | S03 | OpenMeteoCurrent.WeatherCode/WindSpeed10m ungenutzt (YAGNI) — nach S05 entscheiden |

## Verdict
Keine 🔴. 5 🟠 Fix-now offen (R2-01..R2-05). Abdeckung UC-02/EC-02a/UC-04 vorhanden, OWASP erfüllt.

## Gate-Entscheidung
Offen — wartet auf menschliche Entscheidung („ok“ / „fix“ / „fix: …“).
