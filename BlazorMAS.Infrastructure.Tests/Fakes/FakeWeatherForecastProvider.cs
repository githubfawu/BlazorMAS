using BlazorMAS.Application.WeatherForecasts;
using BlazorMAS.Domain.Locations;
using BlazorMAS.Domain.WeatherForecasts;

namespace BlazorMAS.Infrastructure.Tests.Fakes;

/// <summary>
/// Hand-written <see cref="IWeatherForecastProvider"/> that counts how often it was called
/// and with which locations (S07 decision 6), returns whatever <see cref="Result"/> the
/// test puts into it, and optionally throws a configured exception.
/// </summary>
internal sealed class FakeWeatherForecastProvider : IWeatherForecastProvider
{
    /// <summary>Number of times the provider was called.</summary>
    public int CallCount { get; private set; }

    /// <summary>The locations the provider was called with, in order.</summary>
    public List<Location> RequestedLocations { get; } = [];

    /// <summary>The forecast returned to the caller.</summary>
    public WeatherForecast? Result { get; set; }

    /// <summary>When set, the provider throws this exception instead of returning a forecast.</summary>
    public Exception? ThrowException { get; set; }

    /// <inheritdoc />
    public Task<WeatherForecast> GetWeatherForecastAsync(Location location, CancellationToken cancellationToken)
    {
        CallCount++;
        RequestedLocations.Add(location);

        if (ThrowException is not null)
        {
            return Task.FromException<WeatherForecast>(ThrowException);
        }

        return Task.FromResult(Result ?? throw new InvalidOperationException("FakeWeatherForecastProvider.Result is not set."));
    }
}
