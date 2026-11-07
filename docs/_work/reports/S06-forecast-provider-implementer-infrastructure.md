✅ LAYER COMPLETE — S06-forecast-provider / infrastructure
Files created: BlazorMAS.Infrastructure/OpenMeteo/OpenMeteoWeatherForecastProvider.cs
Files changed: BlazorMAS.Infrastructure/DependencyInjection.cs (typed client + IWeatherForecastProvider forwarding, per skeleton)
Migration needed: no
Build check: ✅ 0 errors after 2 builds
Assumptions: none — EC-02a/UC-02 and decisions 1–4 implemented as specified:
- Decision 1: private response records with [JsonPropertyName]; `current.temperature_2m` as `double?`, daily arrays as `double?[]`; DAILY_FIELDS constant exactly as in the skeleton.
- Decision 2: missing/null value (other than uv_index_max), array length ≠ DAY_COUNT, or domain ArgumentException / date FormatException → WeatherProviderUnavailableException("The weather provider returned an invalid response.").
- Decision 3: cloud cover `(int)Math.Round(value, MidpointRounding.AwayFromZero)`; null/missing uv_index_max entry → null UvIndex (EC-02b).
- Decision 4: error mapping identical to OpenMeteoLocationProvider — OperationCanceledException with `!cancellationToken.IsCancellationRequested` → timeout mapping, caller cancellation propagates; HttpRequestException/JsonException → provider-unavailable mapping.
- Critical code copied verbatim (culture-safe coordinate formatting, Uri.EscapeDataString on time zone, DateOnly.ParseExact "yyyy-MM-dd" InvariantCulture).
- No location/user data logged; only generic warnings.
Issues: none
Blockers: none
Next: build-fixer
