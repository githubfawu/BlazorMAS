using System.Globalization;
using System.Text.Json;
using BlazorMAS.Weather;

namespace BlazorMAS.Services;

/// <summary>
/// Anwendungslogik für UC-02 <c>LoadWeatherForecast</c> (Schritte 2–4): holt die rohe
/// Open-Meteo-Antwort über <see cref="IWeatherApi"/> und mappt sie auf das Aggregat
/// <see cref="WeatherForecast"/> (Entscheidungen 1, 3–5). Die URL-Parameter baut die
/// Infrastructure; Cache (Schritt 5) und Rendern (Schritt 6) sind S04/S05.
/// </summary>
public sealed class WeatherForecastService
{
    private readonly IWeatherApi _api;

    public WeatherForecastService(IWeatherApi api)
    {
        ArgumentNullException.ThrowIfNull(api);
        _api = api;
    }

    /// <summary>
    /// Lädt die Fünf-Tage-Prognose für einen Ort und mappt die parallelen
    /// <c>daily</c>-Arrays indexweise auf <see cref="DailyWeather"/> (Entscheidung 3).
    /// Die "Jetzt"-Temperatur aus <c>current.temperature_2m</c> wird dem heutigen Tag —
    /// dem ersten Eintrag der Antwort, da die Anfrage ohne Startdatum beginnt —
    /// als <see cref="DailyWeather.CurrentTemperatureC"/> zugeordnet; fehlt das Feld,
    /// bleibt er <see langword="null"/> (Entscheidung 4).
    /// </summary>
    /// <param name="location">Der gewählte Ort aus UC-01.</param>
    /// <param name="cancellationToken">Wird an <see cref="IWeatherApi.GetAsync"/> weitergereicht.</param>
    /// <returns>Das Prognose-Aggregat mit den Tagen aufsteigend nach Datum.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="location"/> ist <see langword="null"/>.</exception>
    /// <exception cref="WeatherServiceException">Abruffehler oder fehlende/leere <c>daily</c>-Felder (EC-02a, Entscheidung 5). Kein Retry.</exception>
    public async Task<WeatherForecast> LoadForecastAsync(Location location, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(location);

        // SECURITY: review required — nutzer gewählte Koordinaten gehen über IWeatherApi an open-meteo.com (Absicherung in OpenMeteoWeatherApi).
        var response = await FetchAsync(location, cancellationToken);

        var dayCount = ValidateDaily(response.Daily);

        var currentTemperature = response.Current?.Temperature2m;
        var days = new List<DailyWeather>(dayCount);
        for (var index = 0; index < dayCount; index++)
        {
            days.Add(MapDay(response.Daily!, index, currentTemperature));
        }

        return new WeatherForecast { Location = location, Days = days };
    }

    /// <summary>
    /// Prüft die parallelen <c>daily</c>-Arrays der Antwort auf Vollständigkeit und auf
    /// gleiche Länge (EC-02a, Entscheidung 5) und gibt die Anzahl der Tage zurück.
    /// </summary>
    /// <param name="daily">Das <c>daily</c>-Objekt der Antwort, ggf. <see langword="null"/>.</param>
    /// <returns>Die gemeinsame Länge aller Tages-Arrays.</returns>
    /// <exception cref="WeatherServiceException">Das <c>daily</c>-Objekt fehlt, ein Array fehlt oder ist leer, oder die Arrays sind unterschiedlich lang.</exception>
    private static int ValidateDaily(OpenMeteoDaily? daily)
    {
        int?[] counts =
        [
            daily?.Time?.Count,
            daily?.WeatherCode?.Count,
            daily?.Temperature2mMax?.Count,
            daily?.Temperature2mMin?.Count,
            daily?.WindSpeed10mMax?.Count,
            daily?.WindGusts10mMax?.Count,
        ];

        if (counts.Any(count => count is null or 0))
        {
            throw new WeatherServiceException("Die Antwort des Wetterdienstes enthält keine vollständigen Tageswerte.");
        }

        if (counts.Distinct().Count() > 1)
        {
            throw new WeatherServiceException("Die Tageswerte der Antwort des Wetterdienstes sind unterschiedlich lang.");
        }

        return counts[0]!.Value;
    }

    /// <summary>
    /// Bildet Abruffehler der Wetter-API (<see cref="HttpRequestException"/>,
    /// <see cref="System.Text.Json.JsonException"/>, Timeout) zu
    /// <see cref="WeatherServiceException"/> ab und behält die
    /// <see cref="Exception.InnerException"/> bei; Abbrüche der UI (abgebrochenes
    /// <paramref name="cancellationToken"/>) werden unverändert durchgereicht
    /// (Entscheidung 5, kein Retry). Ein <see cref="OperationCanceledException"/> bei nicht
    /// abgebrochenem Token ist der HttpClient-Timeout und wird ebenfalls abgebildet.
    /// Alle anderen Ausnahmen sind Programmierfehler und werden nicht verdeckt (R2-06).
    /// </summary>
    private async Task<OpenMeteoResponse> FetchAsync(Location location, CancellationToken cancellationToken)
    {
        try
        {
            return await _api.GetAsync(location, cancellationToken);
        }
        catch (OperationCanceledException ex) when (!cancellationToken.IsCancellationRequested)
        {
            throw new WeatherServiceException("Die Wetterprognose konnte nicht abgerufen werden.", ex);
        }
        catch (Exception ex) when (ex is HttpRequestException or JsonException)
        {
            throw new WeatherServiceException("Die Wetterprognose konnte nicht abgerufen werden.", ex);
        }
    }

    /// <summary>
    /// Mappt einen Index der parallelen <c>daily</c>-Arrays auf ein <see cref="DailyWeather"/>
    /// (Entscheidung 3): Datum invariant geparst, Wettercode via
    /// <see cref="WeatherConditionInfo.FromWmoCode"/> (fehlend/unbekannt → <see cref="WeatherCondition.Unknown"/>),
    /// <c>uv_index_max</c> optional. Der erste Tag (Index 0) erhält die "Jetzt"-Temperatur (Entscheidung 4).
    /// </summary>
    private static DailyWeather MapDay(OpenMeteoDaily daily, int index, double? currentTemperature)
    {
        return new DailyWeather
        {
            Date = ParseDate(daily.Time![index]),
            Condition = daily.WeatherCode![index] is int wmoCode
                ? WeatherConditionInfo.FromWmoCode(wmoCode)
                : WeatherCondition.Unknown,
            TemperatureMinC = RequireValue(daily.Temperature2mMin!, index, nameof(OpenMeteoDaily.Temperature2mMin)),
            TemperatureMaxC = RequireValue(daily.Temperature2mMax!, index, nameof(OpenMeteoDaily.Temperature2mMax)),
            WindSpeedMaxKmh = RequireValue(daily.WindSpeed10mMax!, index, nameof(OpenMeteoDaily.WindSpeed10mMax)),
            WindGustsMaxKmh = RequireValue(daily.WindGusts10mMax!, index, nameof(OpenMeteoDaily.WindGusts10mMax)),
            CurrentTemperatureC = index == 0 ? currentTemperature : null,
            UvIndexMax = OptionalValue(daily.UvIndexMax, index),
        };
    }

    /// <summary>Parst ein Datums-String der Antwort invariant; ein ungültiger Wert gilt als fehlerhafte Antwort (EC-02a).</summary>
    private static DateOnly ParseDate(string? text)
    {
        try
        {
            return DateOnly.Parse(text!, CultureInfo.InvariantCulture);
        }
        catch (Exception ex) when (ex is FormatException or ArgumentNullException)
        {
            throw new WeatherServiceException($"Das Datum '{text}' in der Antwort des Wetterdienstes ist ungültig.", ex);
        }
    }

    /// <summary>Optionalwert eines <c>daily</c>-Arrays an einem Index; ein fehlendes Array oder ein Index außerhalb liefert <see langword="null"/>.</summary>
    private static double? OptionalValue(IReadOnlyList<double?>? values, int index) =>
        values is not null && index < values.Count ? values[index] : null;

    /// <summary>Pflichtwert eines <c>daily</c>-Arrays an einem Index; ein <see langword="null"/>-Eintrag gilt als fehlendes Feld (EC-02a).</summary>
    private static double RequireValue(IReadOnlyList<double?> values, int index, string fieldName) =>
        values[index] ?? throw new WeatherServiceException($"Der Tageswert '{fieldName}' fehlt in der Antwort des Wetterdienstes.");
}
