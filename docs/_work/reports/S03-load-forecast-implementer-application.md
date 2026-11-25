✅ LAYER COMPLETE — S03-load-forecast / application
Files created: BlazorMAS/Services/IWeatherApi.cs, BlazorMAS/Services/OpenMeteoResponse.cs, BlazorMAS/Services/WeatherForecastService.cs
Files changed: none
Migration needed: no
Build check: ✅ 0 errors after 2 builds
Assumptions:
- EC-02a: ein `null`-Eintrag in einem Pflicht-daily-Array (time/weather_code/temperature/wind) gilt als "fehlendes Feld" → `WeatherServiceException`; unterschiedlich lange Arrays ebenfalls → `WeatherServiceException`.
- Entscheidung 4 "heutiger Tag": die Antwort beginnt ohne Startdatum mit heute, daher erhält Index 0 die `CurrentTemperatureC`; fehlt `current.temperature_2m`, bleibt sie `null`.
- Entscheidung 5: `WeatherServiceException` aus `IWeatherApi` und `OperationCanceledException` (UI-Abbruch) werden unverändert durchgereicht, alle anderen Abruffehler (HTTP/Timeout/Deserialisierung) mit erhaltener InnerException umgewandelt.
- Ungültiges Datumsformat in `daily.time[i]` → `WeatherServiceException` mit erhaltener InnerException (wie EC-02a, fehlendes/leeres Feld).
- DTO-Records: Wettercodes als `int?`, Werte als `double?` (Open-Meteo liefert einzeln fehlende Werte als JSON-null); kein `JsonStringEnumConverter`.
Issues: none
Blockers: none
Next: infrastructure
