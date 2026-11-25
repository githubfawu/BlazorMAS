# Phase 5 — Deferred UI Fixes (mode=fix)

plan_id: 20261125-weather-forecast
Date: 2026-11-25
Scope: UI-Schicht (`BlazorMAS/Components/`) + eine erlaubte Ausnahme (`Services/GeocodingService.cs`)

## Status je Befund

| ID | Status | Datei | Umsetzung |
|----|--------|-------|-----------|
| R1-05 | fixed | `BlazorMAS/Components/Weather/LocationSearch.razor` | `case "Escape":` ruft jetzt zuerst `_debounceCts?.Cancel();` — eine laufende (Debounce-/Such-)Anfrage wird sofort abgebrochen; der bestehende `OperationCanceledException`-Zweig verwirft das Ergebnis still. |
| R1-08 | fixed | `BlazorMAS/Components/Weather/LocationSearch.razor` | `@inject ILogger<LocationSearch> Logger` ergänzt; im `catch (WeatherServiceException ex)` neu `Logger.LogWarning(ex, "Location search failed");`. Der Suchbegriff wird nicht geloggt (Datenschutz, Kommentar im Code). |
| R3-02 | fixed | `BlazorMAS/Components/Pages/Weather.razor` | `LoadAsync` erzeugt pro Ladevorgang eine `CancellationTokenSource` in `_loadCts`, cancelled/disposed die vorherige und übergibt `cts.Token` an `WeatherCache.GetOrLoadAsync`. Nach dem `await` wird `_forecast` nur zugewiesen, wenn `location != _selected` **nicht** gilt (Record-Value-Equality). `catch (OperationCanceledException)` bricht still ab; Fehler eines bereits ersetzten Ladevorgangs werden über `ReferenceEquals(cts, _loadCts)` verworfen, `_loading` im `finally` nur für den aktuellen Vorgang zurückgesetzt. Komponente `@implements IDisposable` mit `Dispose() => _loadCts?.Cancel();`. Retry-Button hat `disabled="@_loading"`. |
| R3-08 | fixed | `BlazorMAS/Components/Pages/Weather.razor` | Doppelte `_selected = location;` entfernt (setzt nur noch `OnLocationSelectedAsync`), redundantes `await InvokeAsync(StateHasChanged)` am Ende von `LoadAsync` gestrichen. Critical code UC-03 unverändert: `_selected` sofort im Event-Handler, `_forecast` erst nach Erfolg. |
| R3-03 | fixed | `BlazorMAS/Components/Pages/Weather.razor` | `IsToday` vergleicht nicht mehr gegen `DateTime.Now`, sondern gegen die neue Hilfs-Eigenschaft `ForecastToday => _forecast?.Days[0].Date` (erster Prognosetag = "heute"); `null` ohne Daten → keine Karte wird als heute markiert. |
| R3-04 | fixed | `BlazorMAS/Components/Weather/ForecastDayCard.razor` | UV-Anzeige nutzt jetzt `Math.Ceiling(Day.UvIndexMax.Value)` (Format `"0"`) — konsistent zur Ableitung in `SunProtectionAdvice.Derive` (`Math.Ceiling`, decision 1). Kommentar im Code aktualisiert. |
| R3-05 | fixed | `BlazorMAS/Components/Pages/Weather.razor` | `ex.Message` erscheint nicht mehr in der UI. Fester Text: „Wetterdaten konnten nicht geladen werden. Bitte erneut versuchen.“; `@inject ILogger<Weather> Logger` + `Logger.LogWarning(ex, "Forecast load failed");`. |
| R3-06 | fixed | `BlazorMAS/Components/Weather/ForecastDayCard.razor` | `onerror`-Fallback nutzt `this.src='@WeatherConditionInfo.FALLBACK_ICON_PATH';` statt des Magic String `/img/weather-unknown.svg`. |
| R3-09 | fixed | `BlazorMAS/Components/Weather/ForecastDayCard.razor` | `alt=""` auf dem Symbol-Bild (dekorativ; der Zustandstext steht sichtbar daneben), mit Kommentar. |
| Ausnahme | fixed | `BlazorMAS/Services/GeocodingService.cs` | Drei englische `WeatherServiceException`-Texte ins Deutsche übersetzt (Konsistenz zu `OpenMeteoWeatherApi`/R2-07): „Der Geocoding-Dienst hat einen Fehler oder eine ungültige Antwort zurückgegeben.“, „Die Anfrage an den Geocoding-Dienst hat das Zeitlimit überschritten.“, „Die Antwort des Geocoding-Dienstes enthält ein Pflichtfeld (name, latitude oder longitude) nicht.“ |

## Dateien geändert

- `BlazorMAS/Components/Pages/Weather.razor`
- `BlazorMAS/Components/Weather/LocationSearch.razor`
- `BlazorMAS/Components/Weather/ForecastDayCard.razor`
- `BlazorMAS/Services/GeocodingService.cs` (einzige erlaubte Nicht-UI-Datei)

Neue Dateien: nur dieser Report. Geänderte Dateien: die vier oben genannten. Testdateien: keine geändert.

## Build-Check

`dotnet build BlazorMAS/BlazorMAS.csproj -nologo -v q` → ✅ 0 Fehler, 0 Warnungen (1 Versuch, Exit 0).

## Annahmen

- R3-02: `location != _selected` nutzt die Record-Value-Equality von `Location` (wie in `WeatherCache`/R3-11 etabliert); identische Ortsdaten gelten als derselbe Ladevorgang-Ziel.
- R3-02: ein abgebrochener Ladevorgang setzt `_loading` nicht zurück, weil der nachfolgende `LoadAsync`-Aufruf es ohnehin tut; nur der jeweils aktuelle CTS darf `_loading` ändern.
- R3-04: Variante „`Math.Ceiling` + ganzzahlige Anzeige“ gewählt (schlanker als eine Nachkommastelle, identische Stufe wie die Empfehlung).
- R3-03: „heute“ = `Days[0].Date`; bei leerer `Days`-Liste (theoretisch) wird kein Tag markiert.

## Blockers

none

## Next

build-fixer / Review R4 (Phase-5-Deferred-Fixes abgeschlossen)
