# S05-forecast-display — UC-02 LoadWeatherForecast (Schritt 6: Anzeige)
plan_id: 20261125-weather-forecast | wave: 3 | review batch: R3 | depends on: S02-search-location, S03-load-forecast, S04-sun-advice | security-sensitive: yes — Seite ist öffentlich erreichbar und rendert nutzer gewählte Freitext-/Ortsdaten (Attribution enthalten)
context: UC-02, UC-04 | EC-02a | WeatherForecast, DailyWeather, WeatherCondition, Location, SunProtectionAdvice, WeatherServiceException | tests: -
skeleton: 636 chars | critical: 562 chars | TODOs: 2

## Scope
Nur UC-02 Schritt 6 (plus UC-04 Schritt 3): `Weather.razor` wird von Zufallsdaten auf das echte
Feature umgestellt — Suche einbinden, 5 Tageskarten rendern, Fehlerfall mit "Erneut versuchen",
Attribution. Ortswechsel/Cache (UC-03) ist S06; hier wird direkt `WeatherForecastService` aufgerufen.
Keine neuen Tests (keine bUnit-Tests vereinbart).

## Decisions
1. `Weather.razor` verliert `[StreamRendering]` und den privaten Demo-`WeatherForecast`-Typ und
   bekommt `@rendermode InteractiveServer` (ohne Interactive-Rendermode funktionieren Debounce und
   Klicks nicht). NavMenu-Eintrag "Weather" existiert bereits — keine Änderung.
2. `_Imports.razor` ergänzt `@using BlazorMAS.Weather` und `@using BlazorMAS.Components.Weather`
   (einmalig, damit S06 keine Duplikate braucht).
3. EC-02a im UI: `try/catch (WeatherServiceException)` um den Ladeaufruf; Fehlermeldung auf Deutsch
   + `<button>` "Erneut versuchen", der denselben Ladeaufruf für den zuletzt gewählten `Location`
   wiederholt. Bereits angezeigte Daten bleiben stehen (`_forecast` im Fehlerfall nicht überschreiben).
4. Tageskarte: Datum (deutsch, `DateOnly.ToString("d", CultureInfo.CurrentCulture)`), Min/Max °C,
   `<img>` mit `WeatherConditionInfo.SymbolPath()` (relativ zu `WeatherIcons.BASE_URL`), Wind-/Böenspitze
   km/h, UV-Index oder "k/A", Sonnencreme-Empfehlung nur wenn `UvIndexMax != null` (S04 decision 2).
   "Jetzt"-Temperatur nur auf der heutigen Karte, wenn `CurrentTemperatureC` gesetzt ist.
5. Attribution sichtbar im Footer der Seite: Datenquelle Open-Meteo + Link, Icons `open-meteo/icons`
   (Lizenzbedingung aus requirements).
6. Layout: Bootstrap (bereits vorhanden), Karten in `row`/`col` — kein zusätzliches CSS-Projekt;
   bei Bedarf `Weather.razor.css` als Scope-Datei.

## Files per Layer
- ui: `BlazorMAS/Components/Pages/Weather.razor` (change: ersetzt Demo-Inhalt), `BlazorMAS/Components/Weather/ForecastDayCard.razor` (new — Tageskarte), `BlazorMAS/Components/_Imports.razor` (change: two @using)

## Reference (one existing file per layer to copy the pattern from)
- ui: `BlazorMAS/Components/Weather/LocationSearch.razor` (S02 — Component mit @inject/@Parameter), `BlazorMAS/Components/Pages/Weather.razor` (bestehende Seitenstruktur)

## Uses (real files from earlier slices — paths only)
- S01: `BlazorMAS/Weather/WeatherCondition.cs` (WeatherConditionInfo, WeatherIcons), `BlazorMAS/Weather/Location.cs` (Location), `BlazorMAS/Weather/WeatherServiceException.cs` (WeatherServiceException)
- S02: `BlazorMAS/Components/Weather/LocationSearch.razor` (LocationSearch, OnLocationSelected)
- S03: `BlazorMAS/Weather/WeatherForecast.cs` (WeatherForecast), `BlazorMAS/Weather/DailyWeather.cs` (DailyWeather), `BlazorMAS/Services/WeatherForecastService.cs` (WeatherForecastService)
- S04: `BlazorMAS/Weather/SunProtectionAdvice.cs` (SunProtectionAdvice)

## Skeleton (contracts only)
### `BlazorMAS/Components/Weather/ForecastDayCard.razor` (ui)
```razor
@using BlazorMAS.Weather

@code {
    [Parameter] public required DailyWeather Day { get; set; }
    [Parameter] public bool IsToday { get; set; }
    // TODO: UC-02 Schritt 6, UC-04 Schritt 3; decisions 4, 5
}
```
### `BlazorMAS/Components/Pages/Weather.razor` (ui)
```razor
@page "/weather"
@rendermode InteractiveServer
@inject WeatherForecastService ForecastService

@code {
    private BlazorMAS.Weather.Location? _selected;
    private BlazorMAS.Weather.WeatherForecast? _forecast;
    private string? _loadError;

    private Task LoadAsync(BlazorMAS.Weather.Location location)
        => throw new NotImplementedException(); // TODO: UC-02 Schritt 6, EC-02a; decisions 1, 3
}
```

## Critical code
`BlazorMAS/Components/Pages/Weather.razor` — EC-02a: alte Daten bleiben, Retry nutzt denselben Ort:
```csharp
try
{
    var fresh = await ForecastService.LoadForecastAsync(location, CancellationToken.None);
    _forecast = fresh;          // erst nach Erfolg zuweisen
    _loadError = null;
}
catch (WeatherServiceException ex)
{
    _loadError = $"Wetterdaten konnten nicht geladen werden. ({ex.Message})";
    // _forecast bewusst unverändert
}
await InvokeAsync(StateHasChanged);
```
`BlazorMAS/Components/Weather/ForecastDayCard.razor` — Symbol-URL + Fallback, UV "k/A":
```csharp
<img src="@($"{WeatherIcons.BASE_URL}{Day.Condition.SymbolPath()}")" alt="@Day.Condition.Description()"
     onerror="this.onerror=null;this.src='/img/weather-unknown.svg';" />
```
