namespace BlazorMAS.Domain.Exceptions;

/// <summary>
/// Raised when the external weather or geocoding provider cannot be reached,
/// times out or returns an error (EC-01c).
/// </summary>
public sealed class WeatherProviderUnavailableException(string message, Exception? innerException = null)
    : Exception(message, innerException);
