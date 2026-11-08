using System.Collections.Concurrent;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using BlazorMAS.Application.WeatherForecasts;
using BlazorMAS.Domain.Locations;
using BlazorMAS.Domain.WeatherForecasts;
using BlazorMAS.Infrastructure.WeatherForecasts;

namespace BlazorMAS.Infrastructure.Tests.WeatherForecasts;

[TestClass]
public class CachingWeatherForecastProviderTests
{
    [TestMethod]
    public async Task WeatherForecast_EC02c_WhenCachedForLocation_DoesNotCallProviderAgain()
    {
        // Arrange
        var fakeInnerProvider = new FakeWeatherForecastProvider();
        var memoryCache = new MemoryCache(new MemoryCacheOptions());
        var fakeTimeProvider = new FakeTimeProvider();
        
        var location = new Location("Test City", null, "Test Country", 40.7128, -74.2060, "America/New_York");
        var dailyForecasts = CreateDailyForecasts();
        var forecast = new WeatherForecast(location, new CurrentConditions(new Temperature(20), new WindSpeed(0), new GustSpeed(0)), dailyForecasts);
        
        // Put data in cache
        var key = $"forecast:{location.Latitude:F4}:{location.Longitude:F4}";
        fakeTimeProvider.SetTime(DateTimeOffset.UtcNow);
        var cachedData = new CachingWeatherForecastProvider.CachedForecast(forecast, fakeTimeProvider.GetUtcNow());
        memoryCache.Set(key, cachedData, TimeSpan.FromMinutes(10));
        
        var provider = new CachingWeatherForecastProvider(fakeInnerProvider, memoryCache, fakeTimeProvider);
        
        // Act
        var result = await provider.GetWeatherForecastAsync(location, CancellationToken.None);
        
        // Assert
        Assert.AreEqual(forecast, result);
        Assert.AreEqual(0, fakeInnerProvider.CallCount); // Should not have called the inner provider
    }

    [TestMethod]
    public async Task WeatherForecast_EC02d_WhenCacheExpired_LoadsFromProviderAgain()
    {
        // Arrange
        var fakeInnerProvider = new FakeWeatherForecastProvider();
        var memoryCache = new MemoryCache(new MemoryCacheOptions());
        var fakeTimeProvider = new FakeTimeProvider();
        
        var location = new Location("Test City", null, "Test Country", 40.7128, -74.2060, "America/New_York");
        var dailyForecasts = CreateDailyForecasts();
        var forecast = new WeatherForecast(location, new CurrentConditions(new Temperature(20), new WindSpeed(0), new GustSpeed(0)), dailyForecasts);
        var dailyForecasts2 = CreateDailyForecasts(25); // Different temperature
        var forecast2 = new WeatherForecast(location, new CurrentConditions(new Temperature(25), new WindSpeed(0), new GustSpeed(0)), dailyForecasts2);
        
        // Put expired data in cache (simulate expired by setting loaded time far in the past)
        var key = $"forecast:{location.Latitude:F4}:{location.Longitude:F4}";
        var expiredTime = fakeTimeProvider.GetUtcNow().Subtract(TimeSpan.FromMinutes(15)); // Expired
        var cachedData = new CachingWeatherForecastProvider.CachedForecast(forecast, expiredTime);
        memoryCache.Set(key, cachedData, TimeSpan.FromMinutes(10));
        
        // Setup inner provider to return different data
        fakeInnerProvider.ReturnValue = forecast2;
        
        var provider = new CachingWeatherForecastProvider(fakeInnerProvider, memoryCache, fakeTimeProvider);
        
        // Act
        var result = await provider.GetWeatherForecastAsync(location, CancellationToken.None);
        
        // Assert
        Assert.AreEqual(forecast2, result); // Should return data from provider
        Assert.AreEqual(1, fakeInnerProvider.CallCount); // Should have called the inner provider
    }
    
    private static List<DailyForecast> CreateDailyForecasts(int baseTemperature = 20)
    {
        var dailyForecasts = new List<DailyForecast>();
        for (int i = 0; i < 5; i++)
        {
            dailyForecasts.Add(new DailyForecast(
                new DateOnly(2024, 1, 1 + i),
                new Temperature(baseTemperature + i),
                new Temperature(baseTemperature + i + 5),
                new CloudCover(50),
                new WindSpeed(10.0),
                new WindSpeed(15.0),
                new UvIndex(3.0)
            ));
        }
        return dailyForecasts;
    }
}

// Fake time provider for testing
public class FakeTimeProvider : TimeProvider
{
    private DateTimeOffset _currentTime = DateTimeOffset.UtcNow;
    
    public override DateTimeOffset GetUtcNow() => _currentTime;
    
    public void SetTime(DateTimeOffset time) => _currentTime = time;
}

// Fake weather forecast provider that counts calls
public class FakeWeatherForecastProvider : IWeatherForecastProvider
{
    public int CallCount { get; private set; } = 0;
    public WeatherForecast? ReturnValue { get; set; }
    
    public Task<WeatherForecast> GetWeatherForecastAsync(Location location, CancellationToken cancellationToken)
    {
        CallCount++;
        if (ReturnValue != null)
        {
            return Task.FromResult(ReturnValue);
        }
        
        // Return a dummy forecast for testing
        var dummyForecast = new WeatherForecast(location, new CurrentConditions(new Temperature(0), new WindSpeed(0), new GustSpeed(0)), new List<DailyForecast>());
        return Task.FromResult(dummyForecast);
    }
}