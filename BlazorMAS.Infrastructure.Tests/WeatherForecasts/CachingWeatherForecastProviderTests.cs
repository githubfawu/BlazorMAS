using BlazorMAS.Domain.Locations;
using BlazorMAS.Domain.WeatherForecasts;
using BlazorMAS.Infrastructure.Tests.Fakes;
using BlazorMAS.Infrastructure.WeatherForecasts;
using Microsoft.Extensions.Caching.Memory;

namespace BlazorMAS.Infrastructure.Tests.WeatherForecasts;

/// <summary>
/// EC-02c / EC-02d of UC-02 ViewForecast against <see cref="CachingWeatherForecastProvider"/>:
/// a real <see cref="MemoryCache"/> plus the hand-written <see cref="FakeTimeProvider"/> and
/// <see cref="FakeWeatherForecastProvider"/> (decision 6) — no HTTP call, no real clock.
/// Freshness is decided by the injected <see cref="TimeProvider"/>, so the cache window can be
/// crossed deterministically (decision 3).
/// </summary>
[TestClass]
public sealed class CachingWeatherForecastProviderTests
{
    private MemoryCache _memoryCache = null!;
    private FakeTimeProvider _timeProvider = null!;
    private FakeWeatherForecastProvider _inner = null!;
    private CachingWeatherForecastProvider _provider = null!;

    private static Location Berlin() =>
        new("Berlin", "Berlin", "Deutschland", 52.52, 13.405, "Europe/Berlin");

    /// <summary>A structurally valid forecast whose current temperature marks which load it came from.</summary>
    private static WeatherForecast ForecastFor(Location location, double currentCelsius)
    {
        var firstDay = new DateOnly(2026, 11, 07);
        var days = new List<DailyForecast>(WeatherForecast.DAY_COUNT);
        for (var i = 0; i < WeatherForecast.DAY_COUNT; i++)
        {
            days.Add(new DailyForecast(
                firstDay.AddDays(i),
                new Temperature(1.0 + i),
                new Temperature(9.0 + i),
                new CloudCover(10 + (i * 10)),
                new WindSpeed(10.0 + i),
                new WindSpeed(20.0 + i),
                new UvIndex(1.0 + i)));
        }

        return new WeatherForecast(location, new CurrentConditions(new Temperature(currentCelsius)), days);
    }

    [TestInitialize]
    public void Setup()
    {
        // Decision 6: a real MemoryCache (its own expiration is memory cleanup only, decision 3)
        // and a fake clock the test controls.
        _memoryCache = new MemoryCache(new MemoryCacheOptions());
        _timeProvider = new FakeTimeProvider();
        _inner = new FakeWeatherForecastProvider { Result = ForecastFor(Berlin(), 7.4) };
        _provider = new CachingWeatherForecastProvider(_inner, _memoryCache, _timeProvider);
    }

    [TestCleanup]
    public void Cleanup() => _memoryCache.Dispose();

    // EC-02c: the same Location is requested again inside the cache window → served from the
    // cache, the inner provider is not called a second time. The cache key is built from the
    // coordinates only (decision 2), so an equal-but-distinct Location instance also hits it.
    [TestMethod]
    public async Task WeatherForecast_EC02c_WhenCachedForLocation_DoesNotCallProviderAgain()
    {
        // Arrange
        var location = Berlin();
        var first = await _provider.GetWeatherForecastAsync(location, CancellationToken.None);
        Assert.AreEqual(1, _inner.CallCount);

        // Act — same coordinates, still inside the 10-minute window (one minute later).
        _timeProvider.Advance(TimeSpan.FromMinutes(1));
        var second = await _provider.GetWeatherForecastAsync(Berlin(), CancellationToken.None);

        // Assert
        Assert.AreEqual(1, _inner.CallCount);
        Assert.AreSame(first, second);
        Assert.AreEqual(7.4, second.CurrentConditions.Temperature.Celsius);
    }

    // EC-02d: the cached entry is older than the cache window → the data is reloaded from the
    // provider and the fresh entry replaces the stale one. Exactly CacheDuration is already
    // stale, because freshness requires the age to be strictly below the window.
    [TestMethod]
    public async Task WeatherForecast_EC02d_WhenCacheExpired_LoadsFromProviderAgain()
    {
        // Arrange
        var location = Berlin();
        await _provider.GetWeatherForecastAsync(location, CancellationToken.None);

        // Act — the clock passes the cache window, and the provider now returns new data.
        _timeProvider.Advance(CachingWeatherForecastProvider.CacheDuration);
        _inner.Result = ForecastFor(Berlin(), 12.1);
        var reloaded = await _provider.GetWeatherForecastAsync(location, CancellationToken.None);

        // Assert
        Assert.AreEqual(2, _inner.CallCount);
        Assert.AreEqual(12.1, reloaded.CurrentConditions.Temperature.Celsius);
    }
}
