✅ LAYER COMPLETE — S06-forecast-provider / application
Files created: BlazorMAS.Application/WeatherForecasts/IWeatherForecastProvider.cs, BlazorMAS.Application/WeatherForecasts/IWeatherForecastService.cs, BlazorMAS.Application/WeatherForecasts/WeatherForecastService.cs
Files changed: BlazorMAS.Application/DependencyInjection.cs (registered IWeatherForecastService → WeatherForecastService as Scoped in AddApplication)
Migration needed: no
Build check: ✅ 0 errors after 1 build
Assumptions: none — decision 5 implemented literally (null location → ArgumentNullException via ArgumentNullException.ThrowIfNull; provider exceptions incl. EC-02a WeatherProviderUnavailableException and OperationCanceledException are not caught, per the S02 reference pattern). Interfaces match the ## Skeleton signatures exactly (GetWeatherForecastAsync without default token; ViewForecastAsync with default token).
Notes:
- No DTOs introduced: the slice skeleton returns the domain aggregate WeatherForecast directly, consistent with the existing ILocationSearchService returning Location.
- Logging: only the location name and the day count are logged — coordinates and any user input are never logged.
- No cache here (S07), no UI (S08). Infrastructure (OpenMeteoWeatherForecastProvider) is the next wave-5 layer and depends on IWeatherForecastProvider as defined here.
Blockers: none
Next: infrastructure
