using Bunit;
using BlazorMAS.Application.Locations;
using BlazorMAS.Application.WeatherForecasts;
using BlazorMAS.Components.Pages;
using BlazorMAS.Components.Weather;
using BlazorMAS.Domain.Exceptions;
using BlazorMAS.Domain.Locations;
using BlazorMAS.Domain.WeatherForecasts;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;

namespace BlazorMAS.Tests.Components.Pages;

/// <summary>
/// Hand-written fake for <see cref="IWeatherForecastService"/> (UC-03 / EC-03a / EC-03b):
/// one <see cref="TaskCompletionSource{TResult}"/> per location lets the test complete
/// each load in a controlled order; <see cref="FailNext"/> makes the next load fail with
/// <see cref="WeatherProviderUnavailableException"/>.
/// </summary>
internal sealed class FakeWeatherForecastService : IWeatherForecastService
{
    private readonly Dictionary<Location, TaskCompletionSource<WeatherForecast>> _pendingLoads = new();

    /// <summary>When true, the next load fails with <see cref="WeatherProviderUnavailableException"/>.</summary>
    public bool FailNext { get; set; }

    /// <summary>Number of loads that were started.</summary>
    public int StartedLoadCount { get; private set; }

    /// <summary>Number of loads that were cancelled before completing.</summary>
    public int CancelledLoadCount { get; private set; }

    /// <summary>Starts a load for <paramref name="location"/>; completes it via <see cref="CompleteLoad"/>.</summary>
    public Task<WeatherForecast> ViewForecastAsync(Location location, CancellationToken cancellationToken = default)
    {
        StartedLoadCount++;
        var tcs = new TaskCompletionSource<WeatherForecast>(TaskCreationOptions.RunContinuationsAsynchronously);
        _pendingLoads[location] = tcs;

        if (FailNext)
        {
            FailNext = false;
            tcs.TrySetException(new WeatherProviderUnavailableException("provider unavailable"));
            return tcs.Task;
        }

        cancellationToken.Register(() =>
        {
            CancelledLoadCount++;
            tcs.TrySetCanceled(cancellationToken);
        });

        return tcs.Task;
    }

    /// <summary>Completes the pending load for <paramref name="location"/> with <paramref name="forecast"/>.</summary>
    public void CompleteLoad(Location location, WeatherForecast forecast)
    {
        _pendingLoads[location].TrySetResult(forecast);
    }
}

/// <summary>
/// Hand-written fake for <see cref="ILocationSearchService"/> (UC-03): returns the
/// configured locations for any search text.
/// </summary>
internal sealed class FakeLocationSearchService : ILocationSearchService
{
    /// <summary>The locations the fake returns for any search text.</summary>
    public IReadOnlyList<Location> LocationsToReturn { get; set; } = [];

    public Task<IReadOnlyList<Location>> SearchLocationAsync(string? searchText, CancellationToken cancellationToken = default)
        => Task.FromResult(LocationsToReturn);
}

[TestClass]
public sealed class WeatherPageTests : Bunit.BunitContext
{
    private FakeWeatherForecastService _weatherForecastService = null!;
    private FakeLocationSearchService _locationSearchService = null!;

    [TestInitialize]
    public void Setup()
    {
        _weatherForecastService = new FakeWeatherForecastService();
        _locationSearchService = new FakeLocationSearchService();
        Services.AddSingleton<IWeatherForecastService>(_weatherForecastService);
        Services.AddSingleton<ILocationSearchService>(_locationSearchService);
        Services.AddSingleton<ILogger<Weather>>(NullLogger<Weather>.Instance);
        Services.AddSingleton<ILogger<LocationSearch>>(NullLogger<LocationSearch>.Instance);
    }

    // UC-03: selecting a different location loads and displays its forecast.
    [TestMethod]
    public async Task WeatherForecast_UC03_WhenLocationChanged_LoadsForecastOfNewLocation()
    {
        // Arrange
        var previous = new Location("Berlin", null, "Germany", 52.52, 13.405, "Europe/Berlin");
        var next = new Location("Munich", "Bavaria", "Germany", 48.1351, 11.582, "Europe/Berlin");
        var cut = Render<Weather>();
        await SelectLocationAsync(cut, previous);
        _weatherForecastService.CompleteLoad(previous, CreateForecast(previous, 10));
        await cut.WaitForAssertionAsync(() => Assert.IsTrue(cut.Markup.Contains("Berlin, Germany")));

        // Act
        await SelectLocationAsync(cut, next);
        _weatherForecastService.CompleteLoad(next, CreateForecast(next, 20));

        // Assert
        await cut.WaitForAssertionAsync(() => Assert.IsTrue(cut.Markup.Contains("Munich, Bavaria, Germany")));
        Assert.IsTrue(cut.Markup.Contains("20"));
        Assert.IsFalse(cut.Markup.Contains("Berlin, Germany"));
    }

    // EC-03a: a location changed before the previous load finished — the stale response is discarded.
    [TestMethod]
    public async Task WeatherForecast_EC03a_WhenSuperseded_DiscardsStaleResponse()
    {
        // Arrange
        var first = new Location("Berlin", null, "Germany", 52.52, 13.405, "Europe/Berlin");
        var second = new Location("Munich", "Bavaria", "Germany", 48.1351, 11.582, "Europe/Berlin");
        var cut = Render<Weather>();
        await SelectLocationAsync(cut, first);
        await SelectLocationAsync(cut, second); // supersedes the first load

        // Act: complete the newer load first, then the stale one
        _weatherForecastService.CompleteLoad(second, CreateForecast(second, 20));
        await cut.WaitForAssertionAsync(() => Assert.IsTrue(cut.Markup.Contains("Munich, Bavaria, Germany")));
        _weatherForecastService.CompleteLoad(first, CreateForecast(first, 10));

        // Assert: the stale response was discarded, the latest selection wins
        await cut.WaitForAssertionAsync(() => Assert.IsTrue(cut.Markup.Contains("Munich, Bavaria, Germany")));
        Assert.IsFalse(cut.Markup.Contains("Berlin, Germany"));
        Assert.AreEqual(1, _weatherForecastService.CancelledLoadCount);
    }

    // EC-03b: loading the new location fails — the error is shown and the previous data stays.
    [TestMethod]
    public async Task WeatherForecast_EC03b_WhenLoadFails_ShowsErrorAndKeepsPreviousData()
    {
        // Arrange
        var previous = new Location("Berlin", null, "Germany", 52.52, 13.405, "Europe/Berlin");
        var next = new Location("Munich", "Bavaria", "Germany", 48.1351, 11.582, "Europe/Berlin");
        var cut = Render<Weather>();
        await SelectLocationAsync(cut, previous);
        _weatherForecastService.CompleteLoad(previous, CreateForecast(previous, 10));
        await cut.WaitForAssertionAsync(() => Assert.IsTrue(cut.Markup.Contains("Berlin, Germany")));
        _weatherForecastService.FailNext = true;

        // Act
        await SelectLocationAsync(cut, next);

        // Assert: error shown, previous heading and data stay
        await cut.WaitForAssertionAsync(() => Assert.IsTrue(cut.Markup.Contains("Die Wetterdaten sind derzeit nicht verfügbar.")));
        Assert.IsTrue(cut.Markup.Contains("Berlin, Germany"));
        Assert.IsFalse(cut.Markup.Contains("Munich, Bavaria, Germany"));
        Assert.IsTrue(cut.Markup.Contains("10"));
    }

    /// <summary>
    /// Selects <paramref name="location"/> in the rendered <see cref="LocationSearch"/>
    /// (decision 6). Starts the resulting load but does NOT await its completion: the load
    /// only finishes when the test calls <see cref="FakeWeatherForecastService.CompleteLoad"/>,
    /// so awaiting it here would deadlock.
    /// </summary>
    private static Task SelectLocationAsync(Bunit.IRenderedComponent<Weather> cut, Location location)
    {
        var search = cut.FindComponent<LocationSearch>();
        return cut.InvokeAsync(() =>
        {
            _ = search.Instance.OnLocationSelected.InvokeAsync(location);
            return Task.CompletedTask;
        });
    }

    /// <summary>
    /// Creates a valid <see cref="WeatherForecast"/> for <paramref name="location"/> with
    /// five consecutive days, all temperatures at <paramref name="celsius"/>.
    /// </summary>
    private static WeatherForecast CreateForecast(Location location, double celsius)
    {
        var start = new DateOnly(2026, 11, 9);
        var dailyForecasts = new List<DailyForecast>(WeatherForecast.DAY_COUNT);
        for (var i = 0; i < WeatherForecast.DAY_COUNT; i++)
        {
            dailyForecasts.Add(new DailyForecast(
                start.AddDays(i),
                new Temperature(celsius),
                new Temperature(celsius),
                new CloudCover(0),
                new WindSpeed(0),
                new WindSpeed(0),
                null));
        }

        return new WeatherForecast(location, new CurrentConditions(new Temperature(celsius)), dailyForecasts);
    }
}
