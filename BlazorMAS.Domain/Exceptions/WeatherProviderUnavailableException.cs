namespace BlazorMAS.Domain.Exceptions;

/// <summary>
/// Raised when the external weather provider cannot be reached, times out, or returns an error.
/// </summary>
public sealed class WeatherProviderUnavailableException(string message, Exception? innerException = null)
    : Exception(message, innerException);
