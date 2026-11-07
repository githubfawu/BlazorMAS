# S02-search-location-ui — UC-01 SearchLocation (Open-Meteo geocoding + search UI)
plan_id: 20261107-weather-forecast | wave: 3 | review batch: R1 | depends on: S01-search-location | security-sensitive: yes — free text sent to external API (URL encoding, HTTPS, timeout, response validation)
context: UC-01 | EC-01b, EC-01c, EC-01d | Location, LocationQuery, WeatherProviderUnavailableException | tests: EC-01c, EC-01d
skeleton: 1 180 chars | critical: 985 chars | TODOs: 2

<!-- context:begin -->
### Use case
### UC-01: SearchLocation
- **Actor:** Anonymous User
- **Precondition:** Weather page is open
- **Steps:**
  1. User types a place name or postal code (any country) into the search field
  2. After a debounce and at least 2 characters, the system queries the geocoding provider
  3. System shows a result list with name, region and country per Location
- **Success:** Matching Locations are listed and one can be selected

### Edge cases
| ID | Use Case | Condition | Expected Result |
|----|----------|-----------|-----------------|
| EC-01b | UC-01 | Provider returns no match | German hint "Kein Ort gefunden" |
| EC-01c | UC-01 | Provider unreachable / timeout / error | Throw WeatherProviderUnavailableException; UI shows understandable German error |
| EC-01d | UC-01 | Same place name exists several times | Result list shows region and country to disambiguate |

### Glossary
| Term | Meaning in this system | DDD Type |
|------|------------------------|----------|
| Location | Selectable place (name, region, country, latitude, longitude, time zone) found by place name or postal code | Value Object |
| LocationQuery | User-entered search text (place name or postal code, any country) | Value Object |
| WeatherProviderUnavailableException | Raised when the external provider cannot be reached, times out or returns an error | Domain Exception |

### Tests
- `LocationSearch_EC01c_WhenProviderUnavailable_ThrowsWeatherProviderUnavailableException`
- `LocationSearch_EC01d_WhenNamesAreAmbiguous_IncludesRegionAndCountry`
<!-- context:end -->

## Scope
UC-01 infrastructure + UI. EC-01b here = UI hint only (empty result tested in S01).

## Decisions
1. Geocoding JSON: `results` array, missing when no match → empty list. Map `name`, `admin1` → Region, `country`, `latitude`, `longitude`, `timezone`. Private response records with `[JsonPropertyName]`.
2. Result entries that fail `Location` validation are skipped (log warning), not thrown.
3. Typed client registered in `AddInfrastructure` (block below); HTTPS base address only, timeout 10 s.
4. Component: `@oninput`, debounce per critical code; `Dispose()` cancels and disposes the CTS. Result list = buttons `Name, Region, Country` (Region omitted if empty) — EC-01d; click → `OnLocationSelected`, list cleared.
5. German texts: placeholder "Ort oder Postleitzahl"; EC-01b "Kein Ort gefunden" (only after a search with ≥ 2 chars returned empty); EC-01c "Die Ortssuche ist derzeit nicht verfügbar. Bitte versuchen Sie es später erneut."
6. Component catches `WeatherProviderUnavailableException` only (log warning, no search text in log).
7. `Weather.razor`: replace template completely; `@rendermode InteractiveServer`, no `[StreamRendering]`; title/heading "Wetter"; hosts `LocationSearch` and shows the selected Location name (forecast follows in S07).
8. Tests: hand-written `FakeHttpMessageHandler` (status 500 / throws `HttpRequestException`) for EC-01c; JSON with two "Frankfurt" entries (different `admin1`/`country`) for EC-01d.

## Files per Layer
- domain: `BlazorMAS.Domain/Exceptions/WeatherProviderUnavailableException.cs` (new)
- application: none
- infrastructure: `BlazorMAS.Infrastructure/OpenMeteo/OpenMeteoLocationProvider.cs` (new), `BlazorMAS.Infrastructure/DependencyInjection.cs` (change: typed client) | migration: none
- ui: `BlazorMAS/Components/Weather/LocationSearch.razor` (new), `BlazorMAS/Components/Pages/Weather.razor` (change: replace template), `BlazorMAS/Components/_Imports.razor` (change: `@using BlazorMAS.Components.Weather`, `BlazorMAS.Domain.Locations`, `BlazorMAS.Application.Locations`)
- tests: `BlazorMAS.Infrastructure.Tests/BlazorMAS.Infrastructure.Tests.csproj` (new — MSTest.Sdk, refs Infrastructure), `BlazorMAS.Infrastructure.Tests/OpenMeteo/OpenMeteoLocationProviderTests.cs` (new), `BlazorMAS.slnx` (change: add test project)

## Reference
- domain: none | application: none | infrastructure: `BlazorMAS.Infrastructure/DependencyInjection.cs` | ui: `BlazorMAS/Components/Pages/Counter.razor`

## Uses
- S01: `BlazorMAS.Domain/Locations/Location.cs` (Location), `BlazorMAS.Domain/Locations/LocationQuery.cs` (LocationQuery), `BlazorMAS.Application/Locations/ILocationProvider.cs` (ILocationProvider), `BlazorMAS.Application/Locations/ILocationSearchService.cs` (ILocationSearchService)
- S00: `BlazorMAS.Infrastructure/DependencyInjection.cs` (AddInfrastructure)

## Skeleton (contracts only)
### `BlazorMAS.Domain/Exceptions/WeatherProviderUnavailableException.cs` (domain)
```csharp
namespace BlazorMAS.Domain.Exceptions;

public sealed class WeatherProviderUnavailableException(string message, Exception? innerException = null)
    : Exception(message, innerException);
```

### `BlazorMAS.Infrastructure/OpenMeteo/OpenMeteoLocationProvider.cs` (infrastructure)
```csharp
namespace BlazorMAS.Infrastructure.OpenMeteo;

public sealed class OpenMeteoLocationProvider(HttpClient httpClient, ILogger<OpenMeteoLocationProvider> logger) : ILocationProvider
{
    public const string BASE_ADDRESS = "https://geocoding-api.open-meteo.com/";
    public const int MAX_RESULTS = 10;
    public static readonly TimeSpan Timeout = TimeSpan.FromSeconds(10);

    public Task<IReadOnlyList<Location>> FindLocationsAsync(LocationQuery query, CancellationToken cancellationToken)
        => throw new NotImplementedException(); // TODO: EC-01b, EC-01c, EC-01d; decisions 1-2
}
```

### `BlazorMAS.Infrastructure/DependencyInjection.cs` (infrastructure, inside `AddInfrastructure`)
```csharp
services.AddHttpClient<ILocationProvider, OpenMeteoLocationProvider>(client =>
{
    client.BaseAddress = new Uri(OpenMeteoLocationProvider.BASE_ADDRESS);
    client.Timeout = OpenMeteoLocationProvider.Timeout;
});
```

### `BlazorMAS/Components/Weather/LocationSearch.razor` (ui)
```razor
@implements IDisposable
@code {
    public const int DEBOUNCE_MILLISECONDS = 300;
    [Parameter] public EventCallback<Location> OnLocationSelected { get; set; }
    // TODO: UC-01, EC-01b, EC-01c, EC-01d; decisions 4-6
}
```

## Critical code
### `OpenMeteoLocationProvider` — URL and error mapping
```csharp
var uri = $"v1/search?name={Uri.EscapeDataString(query.Value)}&count={MAX_RESULTS}&language=de&format=json";
try
{
    using var response = await httpClient.GetAsync(uri, cancellationToken);
    response.EnsureSuccessStatusCode();
    body = await response.Content.ReadFromJsonAsync<GeocodingResponse>(cancellationToken);
}
catch (OperationCanceledException ex) when (!cancellationToken.IsCancellationRequested)
{
    throw new WeatherProviderUnavailableException("Geocoding timed out.", ex);
}
catch (Exception ex) when (ex is HttpRequestException or JsonException)
{
    throw new WeatherProviderUnavailableException("Geocoding failed.", ex);
}
```

### `LocationSearch.razor` — debounce (handler of `@oninput`)
```csharp
_searchCts?.Cancel();
_searchCts?.Dispose();
_searchCts = new CancellationTokenSource();
var token = _searchCts.Token;
try
{
    await Task.Delay(DEBOUNCE_MILLISECONDS, token);
    _locations = await LocationSearchService.SearchLocationAsync(text, token);
}
catch (OperationCanceledException) when (token.IsCancellationRequested) { return; }
```
