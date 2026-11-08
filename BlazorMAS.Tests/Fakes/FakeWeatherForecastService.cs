using BlazorMAS.Domain.Locations;
using BlazorMAS.Domain.WeatherForecasts;
using BlazorMAS.Application.WeatherForecasts;
using BlazorMAS.Domain.Exceptions;
using System.Collections.Generic;

namespace BlazorMAS.Tests.Fakes;

public class FakeWeatherForecastService : IWeatherForecastService
{
    private readonly Dictionary<Location, TaskCompletionSource<WeatherForecast>> _completionSources = new();
    private readonly Dictionary<Location, TaskCompletionSource<WeatherForecast>> _exceptionSources = new();

    public Task<WeatherForecast> ViewForecastAsync(Location location, CancellationToken cancellationToken = default)
    {
        // Check if we have a completion source for this location (used for controlling completion order)
        if (_completionSources.TryGetValue(location, out var tcs))
        {
            // Return the task that will complete when we manually set it
            return tcs.Task;
        }
        else if (_exceptionSources.TryGetValue(location, out var exceptionTcs))
        {
            // Return the task that will throw an exception when set
            return exceptionTcs.Task;
        }
        else
        {
            // Create a new completion source for this location with RunContinuationsAsynchronously option and return its task
            var newTcs = new TaskCompletionSource<WeatherForecast>(TaskCreationOptions.RunContinuationsAsynchronously);
            _completionSources[location] = newTcs;
            return newTcs.Task;
        }
    }

    public void CompleteLocationLoad(Location location, WeatherForecast forecast)
    {
        if (_completionSources.TryGetValue(location, out var tcs))
        {
            tcs.SetResult(forecast);
            _completionSources.Remove(location);
        }
        else
        {
            // If no pending TCS, create one and set it to complete immediately
            var newTcs = new TaskCompletionSource<WeatherForecast>(TaskCreationOptions.RunContinuationsAsynchronously);
            newTcs.SetResult(forecast);
            _completionSources[location] = newTcs;
        }
    }

    public void FailLocationLoad(Location location, Exception exception)
    {
        if (_exceptionSources.TryGetValue(location, out var tcs))
        {
            tcs.SetException(exception);
            _exceptionSources.Remove(location);
        }
        else
        {
            var newTcs = new TaskCompletionSource<WeatherForecast>(TaskCreationOptions.RunContinuationsAsynchronously);
            newTcs.SetException(exception);
            _exceptionSources[location] = newTcs;
        }
    }

    public void CancelLocationLoad(Location location)
    {
        if (_completionSources.TryGetValue(location, out var tcs))
        {
            tcs.SetCanceled();
            _completionSources.Remove(location);
        }
    }

    public void ClearPendingTasks()
    {
        _completionSources.Clear();
        _exceptionSources.Clear();
    }
}