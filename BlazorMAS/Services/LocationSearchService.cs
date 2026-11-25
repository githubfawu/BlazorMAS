using BlazorMAS.Weather;

namespace BlazorMAS.Services;

/// <summary>
/// Anwendungslogik für UC-01 <c>SearchLocation</c>: normalisiert die Sucheingabe,
/// erzwingt die Mindestlänge und begrenzt die Vorschläge (Entscheidungen 1–2).
/// Der Component enthält nur Debounce/Abbruch/Rendering, nicht diese Regeln.
/// </summary>
public sealed class LocationSearchService
{
    /// <summary>Mindestlänge der Eingabe nach <see cref="string.Trim()"/> (UC-01 Schritt 2, EC-01a).</summary>
    public const int MIN_LENGTH = 2;

    /// <summary>Höchstzahl der Vorschläge (UC-01 Schritt 5).</summary>
    public const int MAX_RESULTS = 10;

    private static readonly IReadOnlyList<Location> EmptyResults = [];

    private readonly IGeocodingService _geocoding;

    public LocationSearchService(IGeocodingService geocoding)
    {
        ArgumentNullException.ThrowIfNull(geocoding);
        _geocoding = geocoding;
    }

    /// <summary>
    /// Führt UC-01 Schritt 2 und 5 aus: bei Eingaben, die nach Trim kürzer als
    /// <see cref="MIN_LENGTH"/> sind (auch <see langword="null"/> oder nur Leerzeichen),
    /// wird eine leere Liste ohne Aufruf von <see cref="IGeocodingService"/> zurückgegeben (EC-01a).
    /// Sonst werden höchstens <see cref="MAX_RESULTS"/> Vorschläge geliefert.
    /// </summary>
    /// <param name="input">Rohe Benutzereingabe aus dem Suchfeld.</param>
    /// <param name="cancellationToken">Wird an <see cref="IGeocodingService.SearchAsync"/> weitergereicht (UC-01 Schritt 3).</param>
    /// <returns>Die Vorschlagsliste; leer bei zu kurzer Eingabe oder ohne Treffer.</returns>
    /// <exception cref="WeatherServiceException">Wird von <see cref="IGeocodingService"/> durchgereicht (Entscheidung 5).</exception>
    public async Task<IReadOnlyList<Location>> SearchAsync(string? input, CancellationToken cancellationToken)
    {
        var query = input?.Trim() ?? string.Empty;
        if (query.Length < MIN_LENGTH)
        {
            return EmptyResults;
        }

        // SECURITY: review required — Freitext des Nutzers wird an den externen Suchdienst weitergereicht (URL-Encoding in GeocodingService).
        var results = await _geocoding.SearchAsync(query, cancellationToken);
        return results.Take(MAX_RESULTS).ToList();
    }
}
