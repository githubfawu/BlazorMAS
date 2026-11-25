using System.Text.Json.Serialization;

namespace BlazorMAS.Services;

/// <summary>
/// JSON-DTOs für die Open-Meteo-Forecast-Antwort (Entscheidung 2): spiegeln exakt die
/// JSON-Struktur (<c>current</c> als Objekt, <c>daily</c> als parallele Arrays).
/// Wettercodes bleiben int — es wird kein <c>JsonStringEnumConverter</c> verwendet;
/// die Abbildung auf <see cref="Weather.WeatherCondition"/> erfolgt im <see cref="WeatherForecastService"/>.
/// Wird ausschließlich von <see cref="IWeatherApi"/> und <see cref="WeatherForecastService"/> gelesen.
/// </summary>
public sealed record OpenMeteoResponse
{
    /// <summary>Aktuelle Werte zum Abrufzeitpunkt; <see langword="null"/>, wenn das Feld fehlt.</summary>
    [JsonPropertyName("current")]
    public OpenMeteoCurrent? Current { get; init; }

    /// <summary>Tageswerte als parallele Arrays; fehlend/leer führt zu <see cref="Weather.WeatherServiceException"/> (EC-02a).</summary>
    [JsonPropertyName("daily")]
    public OpenMeteoDaily? Daily { get; init; }
}

/// <summary>Das <c>current</c>-Objekt der Antwort (UC-02 Schritt 3, Entscheidung 4).</summary>
public sealed record OpenMeteoCurrent
{
    /// <summary>Aktuelle Temperatur in °C; <see langword="null"/> bei fehlendem Wert → <c>CurrentTemperatureC = null</c>.</summary>
    [JsonPropertyName("temperature_2m")]
    public double? Temperature2m { get; init; }
}

/// <summary>
/// Das <c>daily</c>-Objekt der Antwort: alle Arrays sind gleich lang und werden per Index
/// mappen (Entscheidung 3). Nullable-Elementtypen, weil Open-Meteo einzeln fehlende Werte
/// als <c>null</c> liefert (z. B. <c>uv_index_max</c> in Polarnähe).
/// </summary>
public sealed record OpenMeteoDaily
{
    /// <summary>Datum je Tag als ISO-Datum (<c>yyyy-MM-dd</c>), lokal zum Ort (timezone=auto).</summary>
    [JsonPropertyName("time")]
    public IReadOnlyList<string>? Time { get; init; }

    /// <summary>WMO-Wettercode je Tag als Rohwert (int); fehlender Eintrag → <c>Unknown</c>.</summary>
    [JsonPropertyName("weather_code")]
    public IReadOnlyList<int?>? WeatherCode { get; init; }

    /// <summary>Tagesmaximum der Temperatur in °C je Tag.</summary>
    [JsonPropertyName("temperature_2m_max")]
    public IReadOnlyList<double?>? Temperature2mMax { get; init; }

    /// <summary>Tagesminimum der Temperatur in °C je Tag.</summary>
    [JsonPropertyName("temperature_2m_min")]
    public IReadOnlyList<double?>? Temperature2mMin { get; init; }

    /// <summary>Maximale Windgeschwindigkeit in 10 m Höhe in km/h je Tag.</summary>
    [JsonPropertyName("wind_speed_10m_max")]
    public IReadOnlyList<double?>? WindSpeed10mMax { get; init; }

    /// <summary>Maximale Böe in 10 m Höhe in km/h je Tag.</summary>
    [JsonPropertyName("wind_gusts_10m_max")]
    public IReadOnlyList<double?>? WindGusts10mMax { get; init; }

    /// <summary>Maximaler UV-Index je Tag; optional — fehlend → <c>UvIndexMax = null</c>.</summary>
    [JsonPropertyName("uv_index_max")]
    public IReadOnlyList<double?>? UvIndexMax { get; init; }
}
