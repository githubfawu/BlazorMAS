using BlazorMAS.Application.WeatherForecasts;
using BlazorMAS.Domain.Locations;
using BlazorMAS.Domain.WeatherForecasts;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace BlazorMAS.Tests.Fakes
{
    public class FakeWeatherForecastService : IWeatherForecastService
    {
        private readonly List<TaskCompletionSource<WeatherForecast>> _pendingRequests = new();
        private readonly List<Location> _requestedLocations = new();
        
        public IReadOnlyList<Location> RequestedLocations => _requestedLocations.AsReadOnly();
        
        public Task<WeatherForecast> ViewForecastAsync(Location location, CancellationToken cancellationToken = default)
        {
            var tcs = new TaskCompletionSource<WeatherForecast>();
            _pendingRequests.Add(tcs);
            _requestedLocations.Add(location);
            return tcs.Task;
        }
        
        public void CompleteWith(int callIndex, WeatherForecast forecast)
        {
            if (callIndex < 0 || callIndex >= _pendingRequests.Count)
            {
                throw new ArgumentOutOfRangeException(nameof(callIndex), "Call index out of range.");
            }
            _pendingRequests[callIndex].SetResult(forecast);
        }
        
        public void FailWith(int callIndex, Exception ex)
        {
            if (callIndex < 0 || callIndex >= _pendingRequests.Count)
            {
                throw new ArgumentOutOfRangeException(nameof(callIndex), "Call index out of range.");
            }
            _pendingRequests[callIndex].SetException(ex);
        }
        
        public void Clear()
        {
            _pendingRequests.Clear();
            _requestedLocations.Clear();
        }
    }
}