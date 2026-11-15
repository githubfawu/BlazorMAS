# S06-forecast-provider — implementer report (infrastructure)

✅ LAYER COMPLETE — S06-forecast-provider / infrastructure

## Files created
- `BlazorMAS.Infrastructure/OpenMeteo/OpenMeteoWeatherForecastProvider.cs`

## Files changed
- `BlazorMAS.Infrastructure/DependencyInjection.cs` (typed client `OpenMeteoWeatherForecastProvider` + `IWeatherForecastProvider` transient registration)

## Migration needed
no

## Build check
✅ 0 errors, 0 warnings after 2 builds (`dotnet build BlazorMAS.Infrastructure/BlazorMAS.Infrastructure.csproj -nologo -v q`)

## Implementation notes
- Skeleton contract kept verbatim: `BASE_ADDRESS`, `DAILY_FIELDS`, `Timeout` (10 s), primary ctor `(HttpClient, ILogger<OpenMeteoWeatherForecastProvider>)`, `GetWeatherForecastAsync(Location, CancellationToken)`.
- Critical code copied verbatim: culture-safe `ToString("0.####", CultureInfo.InvariantCulture)` for coordinates, `Uri.EscapeDataString(location.TimeZone ?? "auto")`, `DateOnly.ParseExact(..., "yyyy-MM-dd", CultureInfo.InvariantCulture)`.
- Request: `v1/forecast?latitude=…&longitude=…&current=temperature_2m&daily={DAILY_FIELDS}&timezone=…&forecast_days=5&wind_speed_unit=kmh` (decision 1).
- Error mapping (decision 4, same as `OpenMeteoLocationProvider`):
  - `OperationCanceledException` with `!cancellationToken.IsCancellationRequested` (timeout) → `WeatherProviderUnavailableException`
  - `HttpRequestException` / `JsonException` (incl. non-success status) → `WeatherProviderUnavailableException`
  - caller cancellation rethrown as-is
- Invalid response (decision 2): missing `current.temperature_2m` or `daily`, any daily array length ≠ `DAY_COUNT`, missing/null daily value other than `uv_index_max`, unparseable date, or domain validation failure (`ArgumentException` from `Temperature`/`WindSpeed`/`CloudCover`/`UvIndex`/`DailyForecast`/`WeatherForecast`) → `WeatherProviderUnavailableException` (logged once at the boundary, `Warning`, no user input in the message).
- `uv_index_max` null → `UvIndex` null (decision 3, EC-02b); cloud cover rounded with `MidpointRounding.AwayFromZero`.
- Response records are private, `[JsonPropertyName]`-annotated, numeric arrays as `double?[]`.
- No inline magic strings beyond the skeleton constants; all numbers in the URL use invariant culture.

## Assumptions
- none

## Blockers
- none

## Next
tests
