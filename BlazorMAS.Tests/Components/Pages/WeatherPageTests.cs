using BlazorMAS.Application.Locations;
using BlazorMAS.Application.WeatherForecasts;
using BlazorMAS.Components.Pages;
using BlazorMAS.Components.Weather;
using BlazorMAS.Domain.Exceptions;
using BlazorMAS.Domain.Locations;
using BlazorMAS.Domain.WeatherForecasts;
using Bunit;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;

namespace BlazorMAS.Tests.Components.Pages;

[TestClass]
public sealed class WeatherPageTests : BunitContext
{
    private const string ERROR_MESSAGE = "Die Wetterdaten sind derzeit nicht verfügbar. Bitte versuchen Sie es später erneut.";

    private FakeWeatherForecastService _weatherForecastService = null!;
    private FakeLocationSearchService _locationSearchService = null!;

    [TestInitialize]
    public void Setup()
    {
        _weatherForecastService = new FakeWeatherForecastService();
        _locationSearchService = new FakeLocationSearchService();
        Services.Add(ServiceDescriptor.Singleton<IWeatherForecastService>(_weatherForecastService));
        Services.Add(ServiceDescriptor.Singleton<ILocationSearchService>(_locationSearchService));
        Services.Add(ServiceDescriptor.Singleton<ILogger<Weather>>(NullLogger<Weather>.Instance));
        Services.Add(ServiceDescriptor.Singleton<ILogger<LocationSearch>>(NullLogger<LocationSearch>.Instance));
    }

    [TestCleanup]
    public void Cleanup() => Dispose();

    // UC-03: Selecting a new location loads and displays its forecast.
    [TestMethod]
    public async Task WeatherForecast_UC03_WhenLocationChanged_LoadsForecastOfNewLocation()
    {
        // Arrange
        var location = new Location("München", "Bayern", "Deutschland", 48.14, 11.58, "Europe/Berlin");
        var cut = Render<Weather>();

        // Act
        SelectLocation(cut, location);
        _weatherForecastService.CompleteAsync(location);

        // Assert
        Assert.AreEqual(1, _weatherForecastService.RequestedLocations.Count);
        Assert.AreEqual(location, _weatherForecastService.RequestedLocations[0]);
        await cut.WaitForAssertionAsync(() =>
        {
            Assert.AreEqual("München, Bayern, Deutschland", cut.Find("h2.mt-3").TextContent.Trim());
            Assert.AreEqual(5, cut.FindAll("div.card").Count);
            Assert.AreEqual(0, cut.FindAll("div.alert").Count);
        });
    }

    // EC-03a: A newer selection supersedes an older one — the stale response is discarded.
    [TestMethod]
    public async Task WeatherForecast_EC03a_WhenSuperseded_DiscardsStaleResponse()
    {
        // Arrange
        var oldLocation = new Location("Berlin", "Berlin", "Deutschland", 52.52, 13.405, "Europe/Berlin");
        var newLocation = new Location("Hamburg", "Hamburg", "Deutschland", 53.55, 9.99, "Europe/Berlin");
        var cut = Render<Weather>();

        // Act: start both selections before either load finishes, then complete the newer one first.
        SelectLocation(cut, oldLocation);
        SelectLocation(cut, newLocation);
        _weatherForecastService.CompleteAsync(newLocation);
        _weatherForecastService.CompleteAsync(oldLocation);

        // Assert: only the latest selection is displayed, the stale response was discarded.
        Assert.AreEqual(2, _weatherForecastService.RequestedLocations.Count);
        await cut.WaitForAssertionAsync(() =>
        {
            Assert.AreEqual("Hamburg, Hamburg, Deutschland", cut.Find("h2.mt-3").TextContent.Trim());
            Assert.AreEqual(5, cut.FindAll("div.card").Count);
            Assert.AreEqual(0, cut.FindAll("div.alert").Count);
        });
    }

    // EC-03b: A failed load shows the error and keeps the previously displayed data.
    [TestMethod]
    public async Task WeatherForecast_EC03b_WhenLoadFails_ShowsErrorAndKeepsPreviousData()
    {
        // Arrange
        var firstLocation = new Location("Berlin", "Berlin", "Deutschland", 52.52, 13.405, "Europe/Berlin");
        var secondLocation = new Location("Köln", "Nordrhein-Westfalen", "Deutschland", 50.94, 6.96, "Europe/Berlin");
        var cut = Render<Weather>();

        // Load the first location successfully.
        SelectLocation(cut, firstLocation);
        _weatherForecastService.CompleteAsync(firstLocation);
        await cut.WaitForAssertionAsync(() =>
            Assert.AreEqual("Berlin, Berlin, Deutschland", cut.Find("h2.mt-3").TextContent.Trim()));

        // Act: change to a second location whose load fails.
        SelectLocation(cut, secondLocation);
        _weatherForecastService.FailAsync(secondLocation);

        // Assert: error is shown, the previous location and its data stay displayed.
        await cut.WaitForAssertionAsync(() =>
        {
            var alert = cut.Find("div.alert");
            Assert.AreEqual(ERROR_MESSAGE, alert.TextContent.Trim());
            Assert.AreEqual("Berlin, Berlin, Deutschland", cut.Find("h2.mt-3").TextContent.Trim());
            Assert.AreEqual(5, cut.FindAll("div.card").Count);
        });
    }

    // Triggers the OnLocationSelected callback (fire-and-forget: the load stays pending
    // until the fake completes or fails it).
    private static void SelectLocation(IRenderedComponent<Weather> cut, Location location)
    {
        var search = cut.FindComponent<LocationSearch>();
        _ = cut.InvokeAsync(() => search.Instance.OnLocationSelected.InvokeAsync(location));
    }

    private sealed class FakeWeatherForecastService : IWeatherForecastService
    {
        private readonly Dictionary<Location, TaskCompletionSource<WeatherForecast>> _pending = new();

        public List<Location> RequestedLocations { get; } = [];

        public Task<WeatherForecast> ViewForecastAsync(Location location, CancellationToken cancellationToken = default)
        {
            RequestedLocations.Add(location);
            var tcs = new TaskCompletionSource<WeatherForecast>(TaskCreationOptions.RunContinuationsAsynchronously);
            _pending[location] = tcs;
            cancellationToken.Register(() => tcs.TrySetCanceled(cancellationToken));
            return tcs.Task;
        }

        public void CompleteAsync(Location location)
        {
            if (_pending.Remove(location, out var tcs))
            {
                tcs.TrySetResult(CreateForecast(location));
            }
        }

        public void FailAsync(Location location)
        {
            if (_pending.Remove(location, out var tcs))
            {
                tcs.TrySetException(new WeatherProviderUnavailableException("The weather provider is unavailable."));
            }
        }

        private static WeatherForecast CreateForecast(Location location)
        {
            var start = DateOnly.FromDateTime(DateTime.Today);
            var dailyForecasts = new List<DailyForecast>();
            for (var i = 0; i < WeatherForecast.DAY_COUNT; i++)
            {
                dailyForecasts.Add(new DailyForecast(
                    start.AddDays(i),
                    new Temperature(5 + i),
                    new Temperature(10 + i),
                    new CloudCover(20),
                    new WindSpeed(10),
                    new WindSpeed(20),
                    new UvIndex(3)));
            }

            return new WeatherForecast(location, new CurrentConditions(new Temperature(8)), dailyForecasts);
        }
    }

    private sealed class FakeLocationSearchService : ILocationSearchService
    {
        public Task<IReadOnlyList<Location>> SearchLocationAsync(string? searchText, CancellationToken cancellationToken = default)
            => Task.FromResult<IReadOnlyList<Location>>([]);
    }
}
