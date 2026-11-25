# 📋 REVIEW REPORT — R3 (S05-forecast-display, S06-change-location)

Reviewer: reviewer-blazor (AI-generated report)
Plan: 20261125-weather-forecast
Datum: 2026-11-25

## Zusammenfassung
Gefundene Issues: 11 (🔴 0 kritisch / 🟠 1 hoch / 🟡 6 mittel / 🟢 4 niedrig)

## Schichtentrennung (Kontext D1)
**PASS.** Die Komponenten injizieren nur den Dienst `WeatherCache` aus der Application-Schicht. Kein Zugriff auf `DbContext`, `HttpClient` oder `IWeatherApi`. `WeatherCache.cs` hängt nur von `IMemoryCache` und `WeatherForecastService` ab. Die DI-Registrierung in `Program.cs` ist korrekt (`AddMemoryCache` + `AddScoped<WeatherCache>`; Scoped passt zum Scoped-Dienst `WeatherForecastService`).

## DDD-Namenskonsistenz
**PASS.** Die Begriffe `WeatherForecast`, `DailyWeather`, `WeatherCondition`, `Location`, `SunProtectionAdvice` und `WeatherServiceException` werden exakt verwendet. `GetOrLoadAsync`, `OnLocationSelectedAsync` und `LoadAsync` sind so in den Slice-Skeletons vorgegeben. Kein Befund.

## Clean Code / SOLID / KISS
- R3-02 🟡: Wechselt der Nutzer schnell den Ort oder klickt mehrfach auf „Erneut versuchen“, kann eine ältere, langsamere Antwort die neuere überschreiben.
- R3-03 🟡: `IsToday` wird mit der Serverzeit berechnet.
- R3-04 🟡: Die UV-Anzeige rundet anders als die Sonnenschutz-Ableitung.
- R3-06 🟡: Der Fallback-Pfad steht als Magic String im Markup.
- R3-08 🟢: Redundanter Code.
- R3-11 🟢: Cache-Key ohne Präfix im gemeinsamen `IMemoryCache`.

Methodenlänge, Komplexität, Verschachtelung und Konstruktor-Parameter liegen innerhalb der Grenzen.

## Testabdeckung (UC/EC-IDs)
| ID | Test | Status |
|----|------|--------|
| UC-03 (Cache-Treffer, gleicher Ort) | `WeatherCache_UC03_GetOrLoadAsync_WithCachedLocation_ReturnsCachedForecastWithoutSecondApiCall` | ✅ Vorhanden |
| UC-03 (Wechsel auf anderen Ort) | — | ⚠️ Lücke (R3-01) |
| EC-02a (Fehler nicht gecacht, Retry) | `WeatherCache_UC03_GetOrLoadAsync_AfterError_DoesNotCacheAndRetriesApi` | ✅ Deckt den Fall ab, Name ohne EC-ID (R3-07) |
| EC-02a (Service-Ebene) | `WeatherForecast_EC02a_*` (S03) | ✅ Vorhanden |
| S05 UI (UC-02 Schritt 6, UC-04 Schritt 3, EC-02a im UI) | — | ✅ Laut Plan keine Komponententests (bUnit bewusst nicht eingesetzt), kein Befund |

Kein `.Result` oder `.Wait()`. `MemoryCache` und `FakeWeatherApi` sind In-Memory-Abhängigkeiten, es gibt keine echten HTTP- oder DB-Zugriffe.

## OWASP-Grundlagen
- **XSS: PASS.** `@_forecast.Location.Name`, `@_loadError`, `alt` und `@Advice.Text` werden von Razor HTML-encodiert. `SymbolUrl` stammt aus einem festen Enum-Mapping, nicht aus Nutzereingaben.
- **Externe Links: PASS.** Die Footer-Links haben kein `target="_blank"`, daher ist kein `rel="noopener"` nötig.
- **CDN:** Es werden nur `<img>`-Ressourcen geladen, keine Skripte; SRI ist also nicht nötig. Der Befund R1-09 (unpinned `@latest`) bleibt bestätigt deferred (siehe R3-10).
- R3-05 🟡: Der Fehlertext ist ein Exception-Text (A02-nah).
- R3-09 🟢: `alt` doppelt den sichtbaren Text.
- R3-10 🟢: Inline-`onerror` und CDN-IP-Weitergabe.

## Issues-Liste

### Fix now (🔴 kritisch / 🟠 hoch)
| ID | Sev | Slice | Schicht | Fundstelle | Befund | Fix-Vorschlag |
|----|-----|-------|---------|-----------|--------|---------------|
| R3-01 | 🟠 | S06 | tests | `BlazorMAS.Tests/Services/WeatherCacheTests.cs` | Der Kern von UC-03 (Ortswechsel liefert die Prognose des *neuen* Orts) ist ungetestet. Ein konstanter Cache-Key (z. B. `"forecast"`) würde beide Tests bestehen und beim Ortswechsel die Daten des alten Orts liefern. | Test `WeatherCache_UC03_GetOrLoadAsync_WithDifferentLocation_LoadsNewForecast` ergänzen: zwei Orte nacheinander laden (z. B. `_location with { Name = "Hamburg", Latitude = 53.55, Longitude = 9.99 }`). Prüfen: `_api.Calls.Count == 2`, `second.Location == other`, `AreNotSame(first, second)`. |

### Deferred auf Phase 5 (🟡 mittel / 🟢 niedrig)
| ID | Sev | Slice | Schicht | Fundstelle | Befund | Fix-Vorschlag |
|----|-----|-------|---------|-----------|--------|---------------|
| R3-02 | 🟡 | S05/S06 | ui | `Weather.razor` L67–87 | Race Condition: Eine ältere, langsamere Antwort kann die neuere überschreiben; `_forecast` passt dann nicht zu `_selected`. Retry-Button ist während des Ladens aktiv; kein Abbruch beim Dispose (`CancellationToken.None`). | Pro Ladevorgang eine `CancellationTokenSource` anlegen und die vorherige abbrechen. Nach `await` nur zuweisen, wenn `location == _selected`. Button `disabled="@_loading"`, Komponente `IDisposable` mit `_cts?.Cancel()`. |
| R3-03 | 🟡 | S05 | ui | `Weather.razor` L39 | `DateTime.Now` ist die lokale Zeit des Servers, nicht die des Orts. „Heute“ kann auf dem falschen Tag stehen. | Als „heute“ `_forecast.Days[0].Date` verwenden (die API liefert ab dem lokalen Tag des Orts). |
| R3-04 | 🟡 | S05 | ui | `ForecastDayCard.razor` L41 | Anzeige nutzt `Math.Round` (Banker's Rounding), Ableitung nutzt `Math.Ceiling`. Beispiel UV 2,4: Anzeige „2“, aber Empfehlung „SPF 30“ (Stufe 3–5) — widersprüchlich. | Anzeige mit `ToString("0.0", CultureInfo.CurrentCulture)` oder konsistent `Math.Ceiling`. |
| R3-05 | 🟡 | S05 | ui | `Weather.razor` L80 | `ex.Message` wird direkt gerendert — kann englische Infra-Texte oder interne API-Feldnamen anzeigen. Fehler wird nicht geloggt. | Festen deutschen Text anzeigen (`"Wetterdaten konnten nicht geladen werden."`) und `ILogger<Weather>` mit `LogWarning(ex, ...)` injizieren. |
| R3-06 | 🟡 | S05 | ui | `ForecastDayCard.razor` L19 | `'/img/weather-unknown.svg'` dupliziert `WeatherConditionInfo.FALLBACK_ICON_PATH`. | `onerror` mit `WeatherConditionInfo.FALLBACK_ICON_PATH` bauen. |
| R3-07 | 🟡 | S06 | tests | `WeatherCacheTests.cs` L82 | Der EC-02a-Test trägt die ID `UC03` statt `EC02a` — nicht nach Konvention `{Aggregate}_{ECid}_…` nachvollziehbar. | Umbenennen in `WeatherCache_EC02a_WhenLoadFails_DoesNotCacheAndRetryHitsApi`. |
| R3-08 | 🟢 | S06 | ui | `Weather.razor` L69 | `_selected = location;` steht doppelt (L62 und L69). `await InvokeAsync(StateHasChanged)` (L87) ist im Event-Handler redundant. | L69 und L87 entfernen. |
| R3-09 | 🟢 | S05 | ui | `ForecastDayCard.razor` L18 | `alt` wiederholt den direkt daneben stehenden Text — Screenreader-Lesung doppelt. | `alt=""` setzen (Bild ist dekorativ). |
| R3-10 | 🟢 | S05 | ui | `ForecastDayCard.razor` L19 | Inline-`onerror` ist mit künftiger CSP ohne `unsafe-inline` nicht kompatibel; CDN-Laden gibt Client-IP an jsDelivr weiter (DSGVO). Bestätigt R1-09 (`@latest` unpinned) als deferred. | In Phase 5 gemeinsam mit R1-09 entscheiden: Version pinnen oder Icons lokal unter `wwwroot/img` ausliefern. |
| R3-11 | 🟢 | S06 | application | `WeatherCache.cs` L46 | Roher `Location`-Record als Key im app-weit geteilten `IMemoryCache` — Kollisionsrisiko. `MemoryCache` im Test wird nicht disposed. | Key `(nameof(WeatherCache), location)`; im Test `[TestCleanup]` mit `Dispose()`. |

Bestätigt deferred (nicht neu eingebracht): R1-09 (siehe R3-10), R1-04/R2-08 (Infra-Tests mit `HttpMessageHandler`-Stubs, in diesem Batch nicht betroffen).

**Gesamtempfehlung: fix.** Ein 🟠-Befund (R3-01) ist offen. Alle übrigen Befunde lassen sich auf Phase 5 verschieben.

---
⚠️ STATUS: PENDING HUMAN APPROVAL (Gate 3)
