using BlazorMAS.Weather;

namespace BlazorMAS.Services;

/// <summary>
/// Schmales Port zum Open-Meteo-Prognose-Endpunkt (Entscheidung 1). Die Implementierung
/// (Infrastructure, <c>OpenMeteoWeatherApi</c>) baut die URL-Parameter und deserialisiert
/// das JSON; Unit-Tests injizieren einen Fake hinter diesem Interface.
/// </summary>
public interface IWeatherApi
{
    /// <summary>
    /// Ruft die rohe Prognose-Antwort für einen Ort ab (UC-02 Schritt 1).
    /// HTTP-Fehler, Timeout oder ungültige Antwort werden als
    /// <see cref="WeatherServiceException"/> gemeldet (Entscheidung 5).
    /// </summary>
    /// <param name="location">Ort mit Zielkoordinaten.</param>
    /// <param name="ct">Wird an den HTTP-Aufruf weitergereicht.</param>
    Task<OpenMeteoResponse> GetAsync(Location location, CancellationToken ct);
}
