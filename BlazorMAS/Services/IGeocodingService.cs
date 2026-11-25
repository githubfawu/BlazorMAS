using BlazorMAS.Weather;

namespace BlazorMAS.Services;

/// <summary>
/// Schmaler HTTP-Port zur Geocoding-Suche (UC-01 Schritt 4, Entscheidung 1).
/// Implementiert in <see cref="GeocodingService"/> (Infrastructure); die Tests verwenden
/// eine handgeschriebene Fake-Implementierung.
/// </summary>
public interface IGeocodingService
{
    /// <summary>
    /// Sucht Orte passend zu <paramref name="query"/> und liefert die rohen Treffer
    /// ohne Anwendungsfilterung (Begrenzung/Mindestlänge liegen in <see cref="LocationSearchService"/>).
    /// </summary>
    /// <param name="query">Suchbegriff (Ortsname oder PLZ), bereits normalisiert.</param>
    /// <param name="cancellationToken">Bricht die laufende Anfrage ab (UC-01 Schritt 3).</param>
    /// <returns>Die Treffer des Suchdienstes; leere Liste, wenn der Dienst keine Treffer liefert.</returns>
    /// <exception cref="WeatherServiceException">Der Dienst ist nicht erreichbar oder liefert eine ungültige Antwort (EC-02a-Muster, Entscheidung 5).</exception>
    Task<IReadOnlyList<Location>> SearchAsync(string query, CancellationToken cancellationToken);
}
