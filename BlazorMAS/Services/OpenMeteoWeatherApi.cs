using System.Globalization;
using System.Text.Json;
using BlazorMAS.Weather;

namespace BlazorMAS.Services;

/// <summary>
/// Infrastructure-Implementierung von <see cref="IWeatherApi"/>: baut die Open-Meteo-Forecast-URL
/// (UC-02 Schritt 1) und deserialisiert die JSON-Antwort auf <see cref="OpenMeteoResponse"/>
/// (Entscheidungen 2, 5 und 6). Das Mapping auf die Wetter-Modelle erfolgt im <see cref="WeatherForecastService"/>.
/// </summary>
public sealed class OpenMeteoWeatherApi : IWeatherApi
{
    private readonly IHttpClientFactory _httpClientFactory;

    public OpenMeteoWeatherApi(IHttpClientFactory httpClientFactory)
    {
        ArgumentNullException.ThrowIfNull(httpClientFactory);
        _httpClientFactory = httpClientFactory;
    }

    /// <inheritdoc />
    /// <remarks>
    /// HTTP-Fehler, Timeout und ungültige Antworten werden als <see cref="WeatherServiceException"/>
    /// abgebildet (Entscheidung 5, EC-02a); Abbruch des Aufrufenden wird weitergereicht.
    /// Fehlende oder leere <c>daily</c>-Felder bleiben im DTO und werden von <see cref="WeatherForecastService"/> bewertet.
    /// </remarks>
    public async Task<OpenMeteoResponse> GetAsync(Location location, CancellationToken ct)
    {
        // SECURITY: review required — Koordinaten stammen aus dem Geocoding-Dienst und treten nur invariant-kodiert in die externe URL ein.
        var url = "https://api.open-meteo.com/v1/forecast"
            + $"?latitude={location.Latitude.ToString(CultureInfo.InvariantCulture)}"
            + $"&longitude={location.Longitude.ToString(CultureInfo.InvariantCulture)}"
            + "&current=temperature_2m"
            + "&daily=weather_code,temperature_2m_max,temperature_2m_min,wind_speed_10m_max,wind_gusts_10m_max,uv_index_max"
            + "&forecast_days=5&timezone=auto&wind_speed_unit=kmh";

        var client = _httpClientFactory.CreateClient(nameof(OpenMeteoWeatherApi));
        try
        {
            using var response = await client.GetAsync(url, ct);
            response.EnsureSuccessStatusCode();

            await using var contentStream = await response.Content.ReadAsStreamAsync(ct);
            var payload = await JsonSerializer.DeserializeAsync<OpenMeteoResponse>(contentStream, cancellationToken: ct);
            if (payload is null)
            {
                throw new WeatherServiceException("Der Wetterdienst hat eine leere Antwort zurückgegeben.");
            }

            return payload;
        }
        catch (Exception ex) when (ex is HttpRequestException or JsonException)
        {
            // HTTP-Fehler oder ungültige JSON-Antwort (Entscheidung 5).
            throw new WeatherServiceException("Der Wetterdienst hat einen Fehler oder eine ungültige Antwort zurückgegeben.", ex);
        }
        catch (OperationCanceledException ex) when (!ct.IsCancellationRequested)
        {
            // TaskCanceledException nur bei externem ct weiterreichen; Timeout der HttpClient → WeatherServiceException (EC-02a).
            throw new WeatherServiceException("Die Anfrage an den Wetterdienst hat das Zeitlimit überschritten.", ex);
        }
    }
}
