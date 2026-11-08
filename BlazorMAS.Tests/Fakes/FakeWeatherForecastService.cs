using System.Collections.Concurrent;
using BlazorMAS.Application.WeatherForecasts;
using BlazorMAS.Domain.Exceptions;
using BlazorMAS.Domain.Locations;
using BlazorMAS.Domain.WeatherForecasts;

namespace BlazorMAS.Tests.Fakes;

internal sealed class FakeWeatherForecastService : IWeatherForecastService
{
    private readonly ConcurrentDictionary<Location, TaskCompletionSource<WeatherForecast>> _pending = new();

    public Task<WeatherForecast> ViewForecastAsync(Location location, CancellationToken cancellationToken = default)
        => PendingFor(location).Task;

    public bool WasRequested(Location location) => _pending.ContainsKey(location);

    public void Complete(Location location, WeatherForecast forecast) => PendingFor(location).SetResult(forecast);

    public void Fail(Location location)
        => PendingFor(location).SetException(new WeatherProviderUnavailableException("Provider unavailable."));

    private TaskCompletionSource<WeatherForecast> PendingFor(Location location)
        => _pending.GetOrAdd(location, _ => new TaskCompletionSource<WeatherForecast>(TaskCreationOptions.RunContinuationsAsynchronously));
}
