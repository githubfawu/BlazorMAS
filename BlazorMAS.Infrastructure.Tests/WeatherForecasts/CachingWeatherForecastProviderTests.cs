using BlazorMAS.Application.WeatherForecasts;
using BlazorMAS.Domain.Locations;
using BlazorMAS.Domain.WeatherForecasts;
using BlazorMAS.Infrastructure.WeatherForecasts;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Threading;

namespace BlazorMAS.Infrastructure.Tests.WeatherForecasts;

[TestClass]
public sealed class CachingWeatherForecastProviderTests
{
    private FakeWeatherForecastProvider _fakeProvider = null!;
    private IMemoryCache _memoryCache = null!;
    private FakeTimeProvider _timeProvider = null!;
    private CachingWeatherForecastProvider _cachingProvider = null!;
    private Location _testLocation = null!;

    [TestInitialize]
    public void Setup()
    {
        _fakeProvider = new FakeWeatherForecastProvider();
        _memoryCache = new MemoryCache(new MemoryCacheOptions());
        _timeProvider = new FakeTimeProvider();
        _cachingProvider = new CachingWeatherForecastProvider(
            _fakeProvider,
            _memoryCache,
            _timeProvider);
        _testLocation = new Location("Test", "Test", "Test", 52.5200, 13.4050, "Europe/Berlin");
    }

    [TestMethod]
    public async Task WeatherForecast_EC02c_WhenCachedForLocation_DoesNotCallProviderAgain()
    {
        // Arrange
        var forecast = CreateTestWeatherForecast();
        _fakeProvider.Setup(forecast);

        // Act - First call (should hit provider)
        var result1 = await _cachingProvider.GetWeatherForecastAsync(_testLocation, CancellationToken.None);
        Assert.AreEqual(1, _fakeProvider.CallCount);

        // Act - Second call (should use cache)
        var result2 = await _cachingProvider.GetWeatherForecastAsync(_testLocation, CancellationToken.None);
        Assert.AreEqual(1, _fakeProvider.CallCount, "Provider should not be called again for cached location");

        // Assert
        Assert.IsNotNull(result1);
        Assert.IsNotNull(result2);
        Assert.AreEqual(result1, result2);
    }

    [TestMethod]
    public async Task WeatherForecast_EC02d_WhenCacheExpired_LoadsFromProviderAgain()
    {
        // Arrange
        var forecast = CreateTestWeatherForecast();
        _fakeProvider.Setup(forecast);

        // Act - First call (should hit provider)
        var result1 = await _cachingProvider.GetWeatherForecastAsync(_testLocation, CancellationToken.None);
        Assert.AreEqual(1, _fakeProvider.CallCount);

        // Advance time past cache duration (10 minutes)
        _timeProvider.AdvanceTime(TimeSpan.FromMinutes(11));

        // Act - Second call (should reload from provider)
        var result2 = await _cachingProvider.GetWeatherForecastAsync(_testLocation, CancellationToken.None);
        Assert.AreEqual(2, _fakeProvider.CallCount, "Provider should be called again after cache expires");

        // Assert
        Assert.IsNotNull(result1);
        Assert.IsNotNull(result2);
        Assert.AreEqual(result1, result2);
    }

    private WeatherForecast CreateTestWeatherForecast()
    {
        var location = new Location("Test", "Test", "Test", 52.5200, 13.4050, "Europe/Berlin");
        var currentConditions = new CurrentConditions(new Temperature(20.5));
        var dailyForecasts = new List<DailyForecast>();
        for (int i = 0; i < 5; i++)
        {
            dailyForecasts.Add(new DailyForecast(
                DateOnly.FromDateTime(DateTime.UtcNow.AddDays(i)),
                new Temperature(18 + i),
                new Temperature(22 + i),
                new CloudCover(50 + i * 10),
                new WindSpeed(15 + i),
                new WindSpeed(20 + i),
                new UvIndex(5 + i)
            ));
        }
        return new WeatherForecast(location, currentConditions, dailyForecasts);
    }
}

public sealed class FakeWeatherForecastProvider : IWeatherForecastProvider
{
    private WeatherForecast? _forecast;
    public int CallCount { get; private set; }

    public void Setup(WeatherForecast forecast)
    {
        _forecast = forecast;
    }

    public Task<WeatherForecast> GetWeatherForecastAsync(Location location, CancellationToken cancellationToken)
    {
        CallCount++;
        return Task.FromResult(_forecast!);
    }
}

public sealed class FakeTimeProvider : TimeProvider
{
    private DateTimeOffset _currentTime = DateTimeOffset.UtcNow;

    public void AdvanceTime(TimeSpan duration)
    {
        _currentTime = _currentTime.Add(duration);
    }

    public override DateTimeOffset GetUtcNow() => _currentTime;
}