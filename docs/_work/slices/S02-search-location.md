# S02-search-location — UC-01 SearchLocation
plan_id: 20261125-weather-forecast | wave: 2 | review batch: R1 | depends on: S00-setup, S01-wx-model | security-sensitive: yes — Freitext des Nutzers geht in eine externe URL (URL-Encoding/Injection); keine personenbezogenen Daten
context: UC-01 | EC-01a | Location, WeatherServiceException | tests: UC-01, EC-01a
skeleton: 1252 chars | critical: 758 chars | TODOs: 3

## Scope
Vollständiger UC-01: Suchfeld mit Debounce, Vorschlagsliste (max. 10), Auswahl eines `Location`.
Die Such-Regeln (Mindestlänge, max. 10, kein Aufruf bei zu kurzer Eingabe) liegen in einem
testbaren Dienst, nicht im Component — der Component enthält nur Debounce/Abbruch/Rendering.
Auswahl wird nur als Callback gemeldet; das Laden der Daten passiert in S05.

## Decisions
1. Zwei Typen in `BlazorMAS/Services/`: `IGeocodingService` (schmaler HTTP-Port, nur
   `SearchAsync(query, ct)`) und `LocationSearchService` (Anwendungslogik: Trim, Mindestlänge,
   `Take(MAX_RESULTS))`). Der Test-Fake implementiert `IGeocodingService`.
2. EC-01a: `LocationSearchService` gibt bei zu kurzer Eingabe eine leere Liste zurück und ruft
   `IGeocodingService` nicht auf. Der Hinweistext "Bitte mindestens 2 Zeichen eingeben" steht im
   Component, der `LocationSearchService.MIN_LENGTH` auswertet.
3. Geocoding-URL exakt aus UC-01 Schritt 4; Query-Parameter mit `Uri.EscapeDataString`.
   JSON-Antwort (`results[]`) mit `System.Text.Json` in `Location`-Records mappen; fehlende
   Felder → `null`. Leere/fehlende `results` → leere Liste (kein Werfen).
4. DI in `Program.cs`: `AddHttpClient(nameof(GeocodingService), c => c.Timeout = TimeSpan.FromSeconds(10))`
   + `AddScoped<IGeocodingService, GeocodingService>()` + `AddScoped<LocationSearchService>()`.
5. HTTP-Fehler im Geocoding → `WeatherServiceException` (EC-02a-Muster); die Suche zeigt dann nur
   eine leere Liste, die Seite bricht nicht ab.

## Files per Layer
- application: `BlazorMAS/Services/IGeocodingService.cs` (new), `BlazorMAS/Services/LocationSearchService.cs` (new)
- infrastructure: `BlazorMAS/Services/GeocodingService.cs` (new — HTTP + JSON), `BlazorMAS/Program.cs` (change: DI + AddHttpClient)
- ui: `BlazorMAS/Components/Weather/LocationSearch.razor` (new — Suchfeld, Debounce, Dropdown, Tastatur)
- tests: `BlazorMAS.Tests/Services/LocationSearchServiceTests.cs` (new), `BlazorMAS.Tests/Fakes/FakeGeocodingService.cs` (new)

## Reference (one existing file per layer to copy the pattern from)
- application: none | infrastructure: none | ui: `BlazorMAS/Components/Pages/Weather.razor` (bestehender Component-Stil) | tests: none

## Uses (real files from earlier slices — paths only)
- S01: `BlazorMAS/Weather/Location.cs` (Location), `BlazorMAS/Weather/WeatherServiceException.cs` (WeatherServiceException)

## Skeleton (contracts only)
### `BlazorMAS/Services/IGeocodingService.cs` (application)
```csharp
namespace BlazorMAS.Services;

public interface IGeocodingService
{
    Task<IReadOnlyList<BlazorMAS.Weather.Location>> SearchAsync(string query, CancellationToken cancellationToken);
}
```
### `BlazorMAS/Services/LocationSearchService.cs` (application)
```csharp
namespace BlazorMAS.Services;

public sealed class LocationSearchService
{
    public const int MIN_LENGTH = 2;
    public const int MAX_RESULTS = 10;

    public LocationSearchService(IGeocodingService geocoding) { }

    public Task<IReadOnlyList<BlazorMAS.Weather.Location>> SearchAsync(string? input, CancellationToken cancellationToken)
        => throw new NotImplementedException(); // TODO: UC-01, EC-01a; decisions 1, 2
}
```
### `BlazorMAS/Services/GeocodingService.cs` (infrastructure)
```csharp
namespace BlazorMAS.Services;

public sealed class GeocodingService : IGeocodingService
{
    public GeocodingService(IHttpClientFactory httpClientFactory) { }
    public Task<IReadOnlyList<BlazorMAS.Weather.Location>> SearchAsync(string query, CancellationToken cancellationToken)
        => throw new NotImplementedException(); // TODO: UC-01 Schritt 4–5, EC-02a; decisions 3, 5
}
```
### `BlazorMAS/Components/Weather/LocationSearch.razor` (ui)
```razor
@inject LocationSearchService Search
@implements IDisposable

@code {
    [Parameter] public EventCallback<BlazorMAS.Weather.Location> OnLocationSelected { get; set; }
    // TODO: UC-01 Schritt 1–6, EC-01a; decision 2
}
```

## Critical code
`BlazorMAS/Components/Weather/LocationSearch.razor` — Debounce + Abbruch laufender Suchen (UC-01 Schritt 3):
```csharp
private CancellationTokenSource? _debounceCts;

private async Task OnInputAsync(string value)
{
    _debounceCts?.Cancel();
    _debounceCts?.Dispose();
    _debounceCts = new CancellationTokenSource();
    var ct = _debounceCts.Token;
    await Task.Delay(300, ct);
    if (ct.IsCancellationRequested) { return; }
    _candidates = await Search.SearchAsync(value, ct);
    await InvokeAsync(StateHasChanged);
}

public void Dispose() => _debounceCts?.Dispose();
```
`BlazorMAS/Services/GeocodingService.cs` — URL-Bau und Fehlerabbildung (decisions 3, 5):
```csharp
var url = $"https://geocoding-api.open-meteo.com/v1/search?name={Uri.EscapeDataString(query)}&count={LocationSearchService.MAX_RESULTS}&language=de&format=json";
// TaskCanceledException nur bei externem ct weiterreichen; Timeout der HttpClient → WeatherServiceException (EC-02a)
```
