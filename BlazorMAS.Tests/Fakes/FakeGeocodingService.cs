using BlazorMAS.Services;
using BlazorMAS.Weather;

namespace BlazorMAS.Tests.Fakes;

/// <summary>
/// Handgeschriebener Fake für <see cref="IGeocodingService"/> (S02 Entscheidung 1):
/// liefert vorbereitete Treffer und protokolliert jede Anfrage, damit Tests prüfen können,
/// ob der Suchdienst überhaupt aufgerufen wurde (EC-01a) und welcher Query-String
/// normalisiert weitergegeben wurde (UC-01 Schritt 2). Kein Mock-Framework, kein HTTP.
/// </summary>
internal sealed class FakeGeocodingService : IGeocodingService
{
    /// <summary>Die Treffer, die der nächste Aufruf zurückgibt (ohne Anwendungsfilterung).</summary>
    public List<Location> Results { get; set; } = [];

    /// <summary>Die Query-Strings aller Aufrufe, in Aufrufreihenfolge.</summary>
    public List<string> Queries { get; } = [];

    /// <summary>True, sobald <see cref="SearchAsync"/> mindestens einmal aufgerufen wurde.</summary>
    public bool WasCalled => Queries.Count > 0;

    public Task<IReadOnlyList<Location>> SearchAsync(string query, CancellationToken cancellationToken)
    {
        Queries.Add(query);
        return Task.FromResult<IReadOnlyList<Location>>(Results);
    }
}
