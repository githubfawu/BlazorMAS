✅ LAYER COMPLETE — S06-forecast-provider / infrastructure (mode=fix)
Files created: none
Files changed: BlazorMAS.Infrastructure/OpenMeteo/OpenMeteoWeatherForecastProvider.cs
Migration needed: no
Build check: ✅ 0 errors after 1 builds
Issues:
- R3-01: fixed — loop body of `MapForecast` extracted into `private static DailyForecast MapDailyForecast(DailyPayload daily, int i)`; `HasCompleteDailyData` rewritten to call the generic `private static bool IsComplete<T>(T[]? values) => values is { Length: WeatherForecast.DAY_COUNT } && values.All(static value => value is not null);` once per array; `uv_index_max` keeps its own check (`is null or { Length: DAY_COUNT }`) so individual nulls stay allowed (EC-02b). Critical code (URL construction, `DateOnly.ParseExact`) kept verbatim; decision 2 invalid-response mapping and the try/catch around the loop are unchanged.
Assumptions:
- R3-01: an empty-string `time` entry previously failed `HasCompleteDailyData` directly; it now passes the null check and fails at `DateOnly.ParseExact` (FormatException), which `MapForecast` maps to the same `WeatherProviderUnavailableException` — observable behavior unchanged.
Blockers: none
Next: build-fixer
