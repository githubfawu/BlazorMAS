namespace BlazorMAS.Weather;

/// <summary>
/// Prognosewerte für einen einzelnen Kalendertag (Teil von <see cref="WeatherForecast"/>).
/// Entsteht aus dem Mapping der parallelen Open-Meteo-<c>daily</c>-Arrays (Entscheidung 3).
/// </summary>
public sealed class DailyWeather
{
    /// <summary>Datum des Prognosetages (aus <c>daily.time[i]</c>, invariant geparst).</summary>
    public required DateOnly Date { get; init; }

    /// <summary>
    /// Tagesminimum der Temperatur in °C (aus <c>daily.temperature_2m_min</c>).
    /// </summary>
    public required double TemperatureMinC { get; init; }

    /// <summary>Tagesmaximum der Temperatur in °C (aus <c>daily.temperature_2m_max</c>).</summary>
    public required double TemperatureMaxC { get; init; }

    /// <summary>
    /// Aktuelle Temperatur in °C, nur auf dem heutigen Tag gesetzt (Entscheidung 4);
    /// <see langword="null"/>, wenn das Feld fehlt oder der Tag nicht heute ist.
    /// </summary>
    public double? CurrentTemperatureC { get; init; }

    /// <summary>Wetterzustand des Tages (aus <c>daily.weather_code</c>, Entscheidung 3; unbekannter Code → <see cref="WeatherCondition.Unknown"/>).</summary>
    public required WeatherCondition Condition { get; init; }

    /// <summary>Maximale Windgeschwindigkeit des Tages in km/h (aus <c>daily.wind_speed_10m_max</c>).</summary>
    public required double WindSpeedMaxKmh { get; init; }

    /// <summary>Maximale Böe des Tages in km/h (aus <c>daily.wind_gusts_10m_max</c>).</summary>
    public required double WindGustsMaxKmh { get; init; }

    /// <summary>Maximaler UV-Index des Tages (aus <c>daily.uv_index_max</c>); <see langword="null"/> bei fehlendem Wert. Auswertung folgt in S04.</summary>
    public double? UvIndexMax { get; init; }
}
