✅ LAYER COMPLETE — S03-load-forecast / infrastructure
Files created: BlazorMAS/Services/OpenMeteoWeatherApi.cs
Files changed: BlazorMAS/Program.cs
Migration needed: no
Build check: ✅ 0 errors after 1 builds
Assumptions: none — URL exakt aus Critical code (InvariantCulture, current=…, daily=…, forecast_days=5&timezone=auto&wind_speed_unit=kmh); Client-Name nameof(OpenMeteoWeatherApi), Timeout 10 s (Decision 6); Fehlerabbildung wie GeocodingService S02: HttpRequestException/JsonException → WeatherServiceException (InnerException behalten), Timeout der HttpClient → WeatherServiceException, externer ct → OperationCanceledException durchgereicht; leere Deserialisierung (null-Payload) → WeatherServiceException (EC-02a "ungültige Antwort"); fehlende/leere daily-Felder bleiben im DTO und werden vom WeatherForecastService (Application) bewertet (Decision 5, dortiger TODO). AddMemoryCache bewusst NICHT ergänzt (erst S06).
Blockers: none
Next: build-fixer
