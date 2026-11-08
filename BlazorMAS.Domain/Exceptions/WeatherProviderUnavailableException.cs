namespace BlazorMAS.Domain.Exceptions;

/// <summary>Raised when the external weather provider cannot be reached, times out or returns an error.</summary>
/// <param name="message">Describes the failure.</param>
/// <param name="innerException">The underlying cause, if any.</param>
public sealed class WeatherProviderUnavailableException(string message, Exception? innerException = null)
    : Exception(message, innerException);
