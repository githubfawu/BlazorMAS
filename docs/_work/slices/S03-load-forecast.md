# S03-load-forecast — UC-02 LoadWeatherForecast (Aggregat + Mapping)
plan_id: 20261125-weather-forecast | wave: 2 | review batch: R1 | depends on: S00-setup, S01-wx-model | security-sensitive: yes — ausgehender HTTPS-Aufruf zu open-meteo.com mit nutzer gewählten Koordinaten
context: UC-02 | EC-02a | WeatherForecast, DailyWeather, WeatherCondition, Location, WeatherServiceException | tests: UC-02, EC-02a
skeleton: 1489 chars | critical: 646 chars | TODOs: 2

## Scope
Aggregat `WeatherForecast` mit fünf `DailyWeather`, Open-Meteo-Forecast-Abruf und JSON→Modell-Mapping
(UC-02 Schritte 1–4). Der In-Memory-Cache (Schritt 5) und das Rendern (Schritt 6) sind S04/S05.
`SunProtectionAdvice` (Schritt 4) ist S04 — hier bleibt die UV-Ablebung zunächst offen.
Der Unit-Tester schreibt die drei in requirements genannten UC-02-Tests gegen einen Fake hinter
`IWeatherApi` (vorgegebener Payload, kein HttpMessageHandler).

## Decisions
1. Zweistufig: `IWeatherApi` (schmal, nur `GetAsync(Location, ct)` → `OpenMeteoResponse`-DTO) und
   `WeatherForecastService` (baut URL-Parameter, mappt DTO → `WeatherForecast`). Tests injizieren
   einen Fake für `IWeatherApi`.
2. `OpenMeteoResponse`-DTOs spiegeln die JSON-Struktur (time, current, daily als parallele Arrays);
   `JsonStringEnumConverter` nicht nutzen — Wettercodes manuell als int mappen.
3. Mapping: `daily.time[i]` → `DateOnly.Parse(..., CultureInfo.InvariantCulture)`; `weather_code` →
   `WeatherCondition` (S01); fehlender/unbekannter Code → `Unknown`.
4. "Jetzt"-Temperatur (Schritt 3): `current.temperature_2m` als `CurrentTemperatureC?` auf dem
   heutigen `DailyWeather`; fehlt das Feld → `null`.
5. EC-02a: HTTP-Fehler, Timeout oder fehlende/leere `daily`-Felder → `WeatherServiceException`
   (InnerException behalten). Kein Retry.
6. DI in `Program.cs`: `AddHttpClient(nameof(OpenMeteoWeatherApi), c => c.Timeout = TimeSpan.FromSeconds(10))`
   + `AddScoped<IWeatherApi, OpenMeteoWeatherApi>()` + `AddScoped<WeatherForecastService>()`.
   (Bestehende Registrierungen aus S02 ergänzen.)

## Files per Layer
- domain: `BlazorMAS/Weather/WeatherForecast.cs` (new — Aggregat), `BlazorMAS/Weather/DailyWeather.cs` (new — Entity)
- application: `BlazorMAS/Services/IWeatherApi.cs` (new), `BlazorMAS/Services/OpenMeteoResponse.cs` (new — JSON-DTO-Records), `BlazorMAS/Services/WeatherForecastService.cs` (new — Mapping)
- infrastructure: `BlazorMAS/Services/OpenMeteoWeatherApi.cs` (new — HTTP + Deserialisierung), `BlazorMAS/Program.cs` (change: DI)
- tests: `BlazorMAS.Tests/Services/WeatherForecastServiceTests.cs` (new), `BlazorMAS.Tests/Fakes/FakeWeatherApi.cs` (new)

## Reference (one existing file per layer to copy the pattern from)
- application: `BlazorMAS/Services/LocationSearchService.cs` (S02) | infrastructure: `BlazorMAS/Services/GeocodingService.cs` (S02) | domain: `BlazorMAS/Weather/Location.cs` (S01) | tests: `BlazorMAS.Tests/Services/LocationSearchServiceTests.cs` (S02)

## Uses (real files from earlier slices — paths only)
- S01: `BlazorMAS/Weather/Location.cs` (Location), `BlazorMAS/Weather/WeatherCondition.cs` (WeatherCondition, WeatherConditionInfo), `BlazorMAS/Weather/WeatherServiceException.cs` (WeatherServiceException)
- S02: `BlazorMAS/Services/LocationSearchService.cs` (MAX_RESULTS-Muster), `BlazorMAS/Services/GeocodingService.cs` (HTTP/JSON-Muster), `BlazorMAS/Program.cs` (DI-Registrierungen)

## Skeleton (contracts only)
### `BlazorMAS/Weather/WeatherForecast.cs` + `BlazorMAS/Weather/DailyWeather.cs` (domain)
```csharp
namespace BlazorMAS.Weather;

public sealed class WeatherForecast
{
    public required Location Location { get; init; }
    public required IReadOnlyList<DailyWeather> Days { get; init; }
}

public sealed class DailyWeather
{
    public required DateOnly Date { get; init; }
    public required double TemperatureMinC { get; init; }
    public required double TemperatureMaxC { get; init; }
    public double? CurrentTemperatureC { get; init; }
    public required WeatherCondition Condition { get; init; }
    public required double WindSpeedMaxKmh { get; init; }
    public required double WindGustsMaxKmh { get; init; }
    public double? UvIndexMax { get; init; }
}
```
### `BlazorMAS/Services/IWeatherApi.cs`, `WeatherForecastService.cs`, `OpenMeteoWeatherApi.cs` (application + infrastructure)
```csharp
using BlazorMAS.Weather;

namespace BlazorMAS.Services;

public interface IWeatherApi
{
    Task<OpenMeteoResponse> GetAsync(Location location, CancellationToken ct);
}

public sealed class WeatherForecastService
{
    public WeatherForecastService(IWeatherApi api) { }
    public Task<WeatherForecast> LoadForecastAsync(Location location, CancellationToken ct)
        => throw new NotImplementedException(); // TODO: UC-02 Schritt 1–3, EC-02a; decisions 1–5
}

public sealed class OpenMeteoWeatherApi : IWeatherApi
{
    public OpenMeteoWeatherApi(IHttpClientFactory httpClientFactory) { }
    public Task<OpenMeteoResponse> GetAsync(Location location, CancellationToken ct)
        => throw new NotImplementedException(); // TODO: UC-02 Schritt 1, EC-02a; decisions 2, 5, 6
}
```
`OpenMeteoResponse.cs` hat keinen Block — die DTO-Form folgt ausschliesslich decision 2 und wird nur
innerhalb dieser beiden Dateien gelesen.

## Critical code
`BlazorMAS/Services/OpenMeteoWeatherApi.cs` — Query gemäss UC-02 Schritt 1, Koordinaten invariant:
```csharp
var url = "https://api.open-meteo.com/v1/forecast"
    + $"?latitude={location.Latitude.ToString(CultureInfo.InvariantCulture)}"
    + $"&longitude={location.Longitude.ToString(CultureInfo.InvariantCulture)}"
    + "&current=temperature_2m,weather_code,wind_speed_10m"
    + "&daily=weather_code,temperature_2m_max,temperature_2m_min,wind_speed_10m_max,wind_gusts_10m_max,uv_index_max"
    + "&forecast_days=5&timezone=auto&wind_speed_unit=kmh";
```
`BlazorMAS/Services/WeatherForecastService.cs` — parallele Arrays + Fehlerabbildung (decisions 3, 5):
```csharp
// daily.time/.weather_code/.temperature_2m_max/... sind gleich lange Arrays -> per Index mappen
// fehlendes/leeres daily oder HTTP-Fehler/Timeout -> throw new WeatherServiceException(msg, ex)
```
