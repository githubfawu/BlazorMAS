namespace BlazorMAS.Weather;

/// <summary>
/// Einziges Fehlersignal für alle Beschaffungsprobleme des Wetterdienstes
/// (Ort nicht gefunden, Dienst nicht erreichbar, ungültige Antwort) — siehe Entscheidung 5.
/// </summary>
public sealed class WeatherServiceException : Exception
{
    public WeatherServiceException(string message) : base(message) { }

    public WeatherServiceException(string message, Exception inner) : base(message, inner) { }
}
