namespace BlazorMAS.Weather;

/// <summary>
/// Aggregat Root einer Wetterprognose (UC-02): der prognostizierte Ort zusammen mit
/// den täglichen Prognosewerten aus Open-Meteo (fünf Tage, Entscheidung des Abrufs).
/// Reines Datenmodell — Invarianten werden beim Mapping in <c>WeatherForecastService</c> geprüft.
/// </summary>
public sealed class WeatherForecast
{
    /// <summary>Der Ort, für den die Prognose gilt (S01-Typ, auch späterer Cache-Key in S04).</summary>
    public required Location Location { get; init; }

    /// <summary>Die täglichen Prognosewerte, aufsteigend nach Datum sortiert.</summary>
    public required IReadOnlyList<DailyWeather> Days { get; init; }
}
