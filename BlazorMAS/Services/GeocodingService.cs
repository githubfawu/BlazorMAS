using System.Text.Json;
using System.Text.Json.Serialization;
using BlazorMAS.Weather;

namespace BlazorMAS.Services;

/// <summary>
/// Infrastructure-Implementierung von <see cref="IGeocodingService"/>: ruft den
/// Open-Meteo-Geocoding-Dienst auf (UC-01 Schritt 4) und mappt die JSON-Antwort
/// auf <see cref="Location"/>-Records (Entscheidungen 3 und 5).
/// </summary>
public sealed class GeocodingService : IGeocodingService
{
    private const string SEARCH_URL = "https://geocoding-api.open-meteo.com/v1/search";
    private const string LANGUAGE = "de";

    private readonly IHttpClientFactory _httpClientFactory;

    public GeocodingService(IHttpClientFactory httpClientFactory)
    {
        ArgumentNullException.ThrowIfNull(httpClientFactory);
        _httpClientFactory = httpClientFactory;
    }

    /// <inheritdoc />
    /// <remarks>
    /// Leere oder fehlende <c>results</c> liefern eine leere Liste (kein Werfen, Entscheidung 3).
    /// HTTP-Fehler, Timeout und ungültige Antworten werden als <see cref="WeatherServiceException"/>
    /// abgebildet (Entscheidung 5, EC-02a-Muster); Abbruch des Aufrufenden wird weitergereicht.
    /// </remarks>
    public async Task<IReadOnlyList<Location>> SearchAsync(string query, CancellationToken cancellationToken)
    {
        // SECURITY: review required — Freitext des Nutzers tritt nur Uri.EscapeDataString-kodiert in die externe URL ein (Entscheidung 3).
        var url = $"{SEARCH_URL}?name={Uri.EscapeDataString(query)}&count={LocationSearchService.MAX_RESULTS}&language={LANGUAGE}&format=json";

        var client = _httpClientFactory.CreateClient(nameof(GeocodingService));
        try
        {
            using var response = await client.GetAsync(url, cancellationToken);
            response.EnsureSuccessStatusCode();

            await using var contentStream = await response.Content.ReadAsStreamAsync(cancellationToken);
            var payload = await JsonSerializer.DeserializeAsync<GeocodingResponse>(contentStream, cancellationToken: cancellationToken);
            return MapResults(payload);
        }
        catch (Exception ex) when (ex is HttpRequestException or JsonException)
        {
            // HTTP-Fehler oder ungültige JSON-Antwort (Entscheidung 5); der Suchbegriff wird nicht geloggt.
            throw new WeatherServiceException("Der Geocoding-Dienst hat einen Fehler oder eine ungültige Antwort zurückgegeben.", ex);
        }
        catch (OperationCanceledException ex)
        {
            // TaskCanceledException nur bei externem ct weiterreichen; Timeout der HttpClient → WeatherServiceException (EC-02a).
            if (cancellationToken.IsCancellationRequested)
            {
                throw;
            }

            throw new WeatherServiceException("Die Anfrage an den Geocoding-Dienst hat das Zeitlimit überschritten.", ex);
        }
    }

    /// <summary>
    /// Bildet die JSON-Treffer auf <see cref="Location"/> ab: optionale Felder fehlen → <see langword="null"/>,
    /// leere/fehlende <c>results</c> → leere Liste (Entscheidung 3). Fehlen Pflichtfelder
    /// (name/latitude/longitude), gilt die Antwort als ungültig (Entscheidung 5).
    /// </summary>
    private static IReadOnlyList<Location> MapResults(GeocodingResponse? payload)
        => payload?.Results is { Count: > 0 } results ? results.Select(ToLocation).ToList() : [];

    /// <summary>
    /// Bildet einen einzelnen <c>results[]</c>-Eintrag auf <see cref="Location"/> ab.
    /// Fehlen Pflichtfelder (name/latitude/longitude), gilt die Antwort als ungültig (Entscheidung 5).
    /// </summary>
    private static Location ToLocation(GeocodingResult result)
    {
        if (result.Name is null || result.Latitude is null || result.Longitude is null)
        {
            throw new WeatherServiceException("Die Antwort des Geocoding-Dienstes enthält ein Pflichtfeld (name, latitude oder longitude) nicht.");
        }

        return new Location
        {
            Name = result.Name,
            Region = result.Admin1,
            Country = result.Country,
            PostalCode = result.PostalCode,
            Latitude = result.Latitude.Value,
            Longitude = result.Longitude.Value,
        };
    }

    /// <summary>JSON-Hülle der Open-Meteo-Geocoding-Antwort (UC-01 Schritt 4).</summary>
    private sealed record GeocodingResponse(
        [property: JsonPropertyName("results")] IReadOnlyList<GeocodingResult>? Results);

    /// <summary>Ein Eintrag des <c>results[]</c>-Arrays; alle Felder nullable, damit fehlende Werte zu <see langword="null"/> werden.</summary>
    private sealed record GeocodingResult(
        [property: JsonPropertyName("name")] string? Name,
        [property: JsonPropertyName("latitude")] double? Latitude,
        [property: JsonPropertyName("longitude")] double? Longitude,
        [property: JsonPropertyName("admin1")] string? Admin1,
        [property: JsonPropertyName("country")] string? Country,
        [property: JsonPropertyName("postal_code")] string? PostalCode);
}
