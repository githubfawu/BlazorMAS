# S06-forecast-provider — UC-02 ViewForecast (service + Open-Meteo forecast)
plan_id: 20261107-weather-forecast | wave: 5 | review batch: R3 | depends on: S02-search-location-ui, S05-forecast-aggregate | security-sensitive: yes — outbound HTTP (HTTPS only, timeout, response validation, coordinates in URL)
context: UC-02 | EC-02a | WeatherForecast, CurrentConditions, DailyForecast, Location, WeatherProviderUnavailableException | tests: UC-02 (happy), UC-02 (today), EC-02a
skeleton: 1 290 chars | critical: 560 chars | TODOs: 2

<!-- context:begin -->
### Use case
### UC-02: ViewForecast
- **Actor:** Anonymous User
- **Precondition:** User has selected a Location (UC-01)
- **Steps:**
  1. System loads the WeatherForecast for the Location (server-side cache, about 10 minutes per Location)
  2. System shows for today: current temperature in °C plus min/max, cloud cover icon with label, wind peak and gust peak in km/h, UV index with sunscreen recommendation
  3. System shows the next 4 days in the same form, except that no current temperature is shown (min/max only)
- **Success:** 5 day cards (today + 4) are visible with all values; days are calendar days in the Location's time zone

### Edge cases
| ID | Use Case | Condition | Expected Result |
|----|----------|-----------|-----------------|
| EC-02a | UC-02 | Provider unreachable / timeout / error | Throw WeatherProviderUnavailableException; UI shows understandable German error |

### Glossary
| Term | Meaning in this system | DDD Type |
|------|------------------------|----------|
| Location | Selectable place (name, region, country, latitude, longitude, time zone) found by place name or postal code | Value Object |
| WeatherForecast | Weather data of one Location: current conditions plus 5 daily forecasts (today + next 4 days) | Aggregate Root |
| CurrentConditions | Current temperature in °C of the selected Location | Value Object |
| DailyForecast | Forecast for one calendar day: min/max temperature, cloud cover, wind peak, gust peak, UV index | Entity |
| WeatherProviderUnavailableException | Raised when the external provider cannot be reached, times out or returns an error | Domain Exception |

### Tests
- `WeatherForecast_UC02_ForSelectedLocation_ReturnsFiveDailyForecasts`
- `WeatherForecast_UC02_Today_IncludesCurrentTemperatureInCelsius`
- `WeatherForecast_EC02a_WhenProviderUnavailable_ThrowsWeatherProviderUnavailableException`
<!-- context:end -->

## Scope
UC-02 part 3 of 4: Application service + Open-Meteo forecast provider, no cache (S07), no UI (S08). EC-02a UI message is rendered in S08.

## Decisions
1. Request per critical code; JSON `current.temperature_2m` and `daily.{time, DAILY_FIELDS}` arrays mapped with private response records (`[JsonPropertyName]`, numeric arrays as `double?[]`).
2. Missing/`null` value other than `uv_index_max`, array length ≠ `DAY_COUNT`, or domain validation failure (`ArgumentException`) → `WeatherProviderUnavailableException` (invalid response).
3. `uv_index_max` `null` → `UvIndex` `null` (EC-02b). Cloud cover: `(int)Math.Round(value, MidpointRounding.AwayFromZero)`.
4. Error mapping (timeout vs. caller cancellation, `HttpRequestException`, `JsonException`) exactly as in `OpenMeteoLocationProvider` (Reference).
5. `WeatherForecastService` (`public sealed`, primary ctor `(IWeatherForecastProvider, ILogger<WeatherForecastService>)`): null location → `ArgumentNullException`; delegates to provider; registered scoped in `AddApplication`.
6. Tests: hand-written `FakeHttpMessageHandler` (reuse from S02 tests) with an inline 5-day JSON fixture; EC-02a with status 500.

## Files per Layer
- domain: none
- application: `BlazorMAS.Application/WeatherForecasts/IWeatherForecastProvider.cs` (new), `BlazorMAS.Application/WeatherForecasts/IWeatherForecastService.cs` (new), `BlazorMAS.Application/WeatherForecasts/WeatherForecastService.cs` (new — no block; TODO: UC-02; decision 5), `BlazorMAS.Application/DependencyInjection.cs` (change: register service)
- infrastructure: `BlazorMAS.Infrastructure/OpenMeteo/OpenMeteoWeatherForecastProvider.cs` (new), `BlazorMAS.Infrastructure/DependencyInjection.cs` (change: typed client) | migration: none
- ui: none (S08)
- tests: `BlazorMAS.Infrastructure.Tests/OpenMeteo/OpenMeteoWeatherForecastProviderTests.cs` (new)

## Reference
- domain: none | application: `BlazorMAS.Application/Locations/LocationSearchService.cs` | infrastructure: `BlazorMAS.Infrastructure/OpenMeteo/OpenMeteoLocationProvider.cs` | ui: none | tests: `BlazorMAS.Infrastructure.Tests/OpenMeteo/OpenMeteoLocationProviderTests.cs`

## Uses
- S01: `BlazorMAS.Domain/Locations/Location.cs` (Location), `BlazorMAS.Application/DependencyInjection.cs` (AddApplication)
- S02: `BlazorMAS.Domain/Exceptions/WeatherProviderUnavailableException.cs` (WeatherProviderUnavailableException), `BlazorMAS.Infrastructure/DependencyInjection.cs` (AddInfrastructure), `BlazorMAS.Infrastructure.Tests/BlazorMAS.Infrastructure.Tests.csproj`
- S03: `BlazorMAS.Domain/WeatherForecasts/UvIndex.cs` (UvIndex)
- S04: `BlazorMAS.Domain/WeatherForecasts/Temperature.cs` (Temperature), `.../WindSpeed.cs` (WindSpeed), `.../CloudCover.cs` (CloudCover)
- S05: `BlazorMAS.Domain/WeatherForecasts/WeatherForecast.cs` (WeatherForecast), `.../DailyForecast.cs` (DailyForecast), `.../CurrentConditions.cs` (CurrentConditions)

## Skeleton (contracts only)
### `BlazorMAS.Application/WeatherForecasts/IWeatherForecastProvider.cs` + `IWeatherForecastService.cs` (application)
```csharp
namespace BlazorMAS.Application.WeatherForecasts;

public interface IWeatherForecastProvider
{
    Task<WeatherForecast> GetWeatherForecastAsync(Location location, CancellationToken cancellationToken);
}

public interface IWeatherForecastService
{
    Task<WeatherForecast> ViewForecastAsync(Location location, CancellationToken cancellationToken = default);
}
```

### `BlazorMAS.Infrastructure/OpenMeteo/OpenMeteoWeatherForecastProvider.cs` (infrastructure)
```csharp
namespace BlazorMAS.Infrastructure.OpenMeteo;

public sealed class OpenMeteoWeatherForecastProvider(HttpClient httpClient, ILogger<OpenMeteoWeatherForecastProvider> logger)
    : IWeatherForecastProvider
{
    public const string BASE_ADDRESS = "https://api.open-meteo.com/";
    public const string DAILY_FIELDS =
        "temperature_2m_max,temperature_2m_min,cloud_cover_mean,wind_speed_10m_max,wind_gusts_10m_max,uv_index_max";
    public static readonly TimeSpan Timeout = TimeSpan.FromSeconds(10);

    public Task<WeatherForecast> GetWeatherForecastAsync(Location location, CancellationToken cancellationToken)
        => throw new NotImplementedException(); // TODO: UC-02, EC-02a; decisions 1-4
}
```

### `BlazorMAS.Infrastructure/DependencyInjection.cs` (infrastructure, inside `AddInfrastructure`)
```csharp
services.AddHttpClient<OpenMeteoWeatherForecastProvider>(client =>
{
    client.BaseAddress = new Uri(OpenMeteoWeatherForecastProvider.BASE_ADDRESS);
    client.Timeout = OpenMeteoWeatherForecastProvider.Timeout;
});
services.AddTransient<IWeatherForecastProvider>(sp => sp.GetRequiredService<OpenMeteoWeatherForecastProvider>());
```

## Critical code
### `OpenMeteoWeatherForecastProvider` — culture-safe URL and date parsing
```csharp
var latitude = location.Latitude.ToString("0.####", CultureInfo.InvariantCulture);
var longitude = location.Longitude.ToString("0.####", CultureInfo.InvariantCulture);
var timeZone = Uri.EscapeDataString(location.TimeZone ?? "auto");
var uri = $"v1/forecast?latitude={latitude}&longitude={longitude}&current=temperature_2m"
    + $"&daily={DAILY_FIELDS}&timezone={timeZone}&forecast_days={WeatherForecast.DAY_COUNT}&wind_speed_unit=kmh";
var date = DateOnly.ParseExact(daily.Time[i], "yyyy-MM-dd", CultureInfo.InvariantCulture);
```
