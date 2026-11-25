using BlazorMAS.Services;
using BlazorMAS.Weather;

namespace BlazorMAS.Tests.Fakes;

/// <summary>
/// Handgeschriebener Fake für <see cref="IWeatherApi"/> (S03 Entscheidung 1): liefert einen
/// vorbereiteten <see cref="OpenMeteoResponse"/>-Payload oder wirft eine vorbereitete Ausnahme,
/// und zeichnet jeden Aufruf samt übergebenem <see cref="Location"/> auf. Kein Mock-Framework,
/// kein <c>HttpMessageHandler</c> — die HTTP-Schicht liegt hinter dem Fake.
/// </summary>
internal sealed class FakeWeatherApi : IWeatherApi
{
    /// <summary>Die Antwort, die der nächste erfolgreiche Aufruf zurückgibt.</summary>
    public OpenMeteoResponse Response { get; set; } = new();

    /// <summary>Eine Ausnahme, die der nächste Aufruf stattdessen wirft (EC-02a); <see langword="null"/> = Erfolg.</summary>
    public Exception? Error { get; set; }

    /// <summary>Die <see cref="Location"/> aller Aufrufe, in Aufrufreihenfolge.</summary>
    public List<Location> Calls { get; } = [];

    /// <summary>True, sobald <see cref="GetAsync"/> mindestens einmal aufgerufen wurde.</summary>
    public bool WasCalled => Calls.Count > 0;

    public Task<OpenMeteoResponse> GetAsync(Location location, CancellationToken cancellationToken)
    {
        Calls.Add(location);
        if (Error is not null)
        {
            throw Error;
        }

        return Task.FromResult(Response);
    }
}
