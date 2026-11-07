using BlazorMAS.Application.WeatherForecasts;
using BlazorMAS.Domain.Locations;
using BlazorMAS.Domain.WeatherForecasts;

namespace BlazorMAS.Tests.Fakes;

/// <summary>
/// Hand-written <see cref="IWeatherForecastService"/> with one <see cref="TaskCompletionSource{TResult}"/>
/// per Location (S09 decision 6): the test controls exactly when each load completes,
/// which lets it simulate a stale response arriving after a newer selection (EC-03a).
/// </summary>
internal sealed class FakeWeatherForecastService : IWeatherForecastService
{
    private readonly Dictionary<Location, TaskCompletionSource<WeatherForecast>> _scripted = [];

    /// <summary>The locations the page requested forecasts for, in call order.</summary>
    public List<Location> RequestedLocations { get; } = [];

    /// <summary>Registers a manually completed load for the given location and returns its completion source.</summary>
    public TaskCompletionSource<WeatherForecast> Script(Location location)
    {
        var completionSource = new TaskCompletionSource<WeatherForecast>(TaskCreationOptions.RunContinuationsAsynchronously);
        _scripted[location] = completionSource;
        return completionSource;
    }

    public Task<WeatherForecast> ViewForecastAsync(Location location, CancellationToken cancellationToken)
    {
        RequestedLocations.Add(location);

        if (_scripted.TryGetValue(location, out var completionSource))
        {
            return completionSource.Task;
        }

        // A location without a scripted result is a test bug — fail loudly instead of hanging.
        return Task.FromException<WeatherForecast>(
            new InvalidOperationException($"No scripted weather forecast for location '{location.Name}'."));
    }
}
