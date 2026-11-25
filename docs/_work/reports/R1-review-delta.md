# Review-Bericht R1 (Delta) — plan 20261125-weather-forecast

> Hinweis: reviewer-blazor kann im eigenen Modus keine Dateien schreiben; dieser Bericht
> wurde vom Orchestrator aus der Reviewer-Ausgabe übernommen.

- **Modus:** delta (Prüfung der Fix-now-Korrekturen aus R1-review.md)
- **Datum:** 2026-11-25
- **Ergebnis Delta:** R1-01 teilweise (hintlässt R1-12), R1-02 NICHT behoben (R1-13), R1-03 behoben.

## Nachprüfung der Fix-now-Items
| ID | Status | Anmerkung |
|----|--------|-----------|
| R1-01 | teilweise behoben | `OnInputAsync` jetzt ≈ 2; aber neues `RunDebouncedSearchAsync` ≈ 6 → R1-12 |
| R1-02 | NICHT behoben | nur Wrap-around-Arithmetik extrahiert; cases + `when`-Guards unverändert ≈ 8 → R1-13 |
| R1-03 | behoben | `MapResults` ≈ 2, `ToLocation` ≈ 3; Fehlerabbildung/URL-Encoding unverändert |

## Verhaltensprüfung (keine Regression)
Unverändert: Debounce 300 ms, Cancel/Dispose der Vorhersuche, beide Stale-Checks
(`ReferenceEquals`), EC-01a-Hinweis + Listenleerung, Leer-Eingabe-Hinweis,
`WeatherServiceException`-Hinweis, Wrap-around. Kleine Differenz: bei Cancel/Stale läuft
`StateHasChanged` einmal mehr (rendert nur bereits aktuellen Stand → funktional gleich).

## Neue Issues
| ID | Schwere | Slice | Datei:Zeile | Thema | Empfehlung |
|----|---------|-------|-------------|-------|-----------|
| R1-12 | 🟠 | S02 | `LocationSearch.razor:108` | `RunDebouncedSearchAsync` Komplexität ≈ 6 | redundantes `if (ct.IsCancellationRequested) return;` entfernen (`Task.Delay(…, ct)` wirft bereits OCE; Stale-Check deckt Rest ab) → ≈ 5 |
| R1-13 | 🟠 | S02 | `LocationSearch.razor:126` | R1-02 nicht behoben (cases/Guards unverändert) | Guards aus `OnKeyDownAsync` ziehen: `MoveActiveIndex` beginnt mit `if (_candidates.Count == 0) return;`; Enter → `SelectActiveAsync()` mit Index-Grenzprüfung → ≈ 5 |
| R1-14 | 🟢 | S02 | `LocationSearch.razor:79` | ungenutzte lokale Variable `var ct = cts.Token;` | entfernen (Phase 5) |

## Verdict
Nicht alle Fix-now-Items gelöst. R1-03 fertig, R1-01 fertig aber mit R1-12, R1-02 offen (R1-13).
Batch R1 erst nach Behebung von R1-12 und R1-13 sign-off-reif. Deferred R1-04..R1-11 unverändert auf Phase-5-Liste.

## Gate-Entscheidung
Der Nutzer hatte für R1 bereits "fix" gewählt. R1-12/R1-13 sind die verbliebenen Reste derselben
Fix-now-Items (R1-01/R1-02) → Orchestrator behebt sie direkt (kein neues Gate), danach erneute Delta-Prüfung.
