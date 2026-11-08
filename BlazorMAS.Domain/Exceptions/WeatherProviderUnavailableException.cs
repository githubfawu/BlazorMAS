namespace BlazorMAS.Domain.Exceptions;

public sealed class WeatherProviderUnavailableException(string message, Exception? innerException = null)
    : Exception(message, innerException);