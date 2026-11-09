using BlazorMAS.Application.WeatherForecasts;
using BlazorMAS.Domain.Locations;
using BlazorMAS.Domain.WeatherForecasts;
using BlazorMAS.Infrastructure.WeatherForecasts;
using Microsoft.Extensions.Caching.Memory;

namespace BlazorMAS.Infrastructure.Tests.WeatherForecasts;

/// <summary>
/// Tests for <see cref="CachingWeatherForecastProvider"/> (UC-02, EC-02c/EC-02d).
/// Uses a real <see cref="MemoryCache"/>, a hand-written <see cref="FakeTimeProvider"/>
/// (decision 3) and a call-counting <see cref="FakeWeatherForecastProvider"/> (decision 6).
/// </summary>
[TestClass]
public sealed class CachingWeatherForecastProviderTests
{
    private static readonly DateTimeOffset BaseUtcNow = new(2026, 11, 9, 12, 0, 0, TimeSpan.Zero);

    private FakeWeatherForecastProvider _inner = null!;
    private FakeTimeProvider _timeProvider = null!;
    private MemoryCache _memoryCache = null!;
    private CachingWeatherForecastProvider _sut = null!;
    private Location _location = null!;

    [TestInitialize]
    public void Setup()
    {
        _inner = new FakeWeatherForecastProvider();
        _timeProvider = new FakeTimeProvider(BaseUtcNow);
        _memoryCache = new MemoryCache(new MemoryCacheOptions());
        _sut = new CachingWeatherForecastProvider(_inner, _memoryCache, _timeProvider);
        _location = new Location("Frankfurt", "Hessen", "Deutschland", 50.1109, 8.6821, "Europe/Berlin");
    }

    [TestCleanup]
    public void Cleanup()
    {
        _memoryCache.Dispose();
    }

    // EC-02c: same location requested again within the cache window — served from cache, no provider call.
    [TestMethod]
    public async Task WeatherForecast_EC02c_WhenCachedForLocation_DoesNotCallProviderAgain()
    {
        // Arrange
        _inner.ForecastFactory = CreateForecast;

        // Act
        var initial = await _sut.GetWeatherForecastAsync(_location, CancellationToken.None);
        _timeProvider.UtcNow = BaseUtcNow.AddMinutes(5);
        var repeated = await _sut.GetWeatherForecastAsync(_location, CancellationToken.None);

        // Assert
        Assert.AreEqual(1, _inner.CallCount);
        Assert.AreSame(initial, repeated);
    }

    // EC-02d: cache entry older than the cache window — data reloaded from the provider.
    [TestMethod]
    public async Task WeatherForecast_EC02d_WhenCacheExpired_LoadsFromProviderAgain()
    {
        // Arrange
        _inner.ForecastFactory = CreateForecast;

        // Act
        var initial = await _sut.GetWeatherForecastAsync(_location, CancellationToken.None);
        _timeProvider.UtcNow = BaseUtcNow.Add(CachingWeatherForecastProvider.CacheDuration);
        var reloaded = await _sut.GetWeatherForecastAsync(_location, CancellationToken.None);

        // Assert
        Assert.AreEqual(2, _inner.CallCount);
        Assert.AreNotSame(initial, reloaded);
    }

    /// <summary>
    /// Builds a valid <see cref="WeatherForecast"/> with five consecutive calendar days.
    /// </summary>
    private static WeatherForecast CreateForecast()
    {
        var daily = new List<DailyForecast>(WeatherForecast.DAY_COUNT);
        for (var i = 0; i < WeatherForecast.DAY_COUNT; i++)
        {
            daily.Add(new DailyForecast(
                new DateOnly(2026, 11, 9).AddDays(i),
                new Temperature(5.0 + i),
                new Temperature(15.0 + i),
                new CloudCover(40),
                new WindSpeed(20.0),
                new WindSpeed(35.0),
                null));
        }

        return new WeatherForecast(
            new Location("Frankfurt", "Hessen", "Deutschland", 50.1109, 8.6821, "Europe/Berlin"),
            new CurrentConditions(new Temperature(12.5)),
            daily);
    }
}

/// <summary>
/// Hand-written fake of <see cref="IWeatherForecastProvider"/> that counts calls and
/// returns a configurable forecast (decision 6).
/// </summary>
internal sealed class FakeWeatherForecastProvider : IWeatherForecastProvider
{
    /// <summary>Number of calls to <see cref="GetWeatherForecastAsync"/>.</summary>
    public int CallCount { get; private set; }

    /// <summary>
    /// Factory for the forecast returned by <see cref="GetWeatherForecastAsync"/>;
    /// a fresh instance is created per call, like a real provider.
    /// </summary>
    public Func<WeatherForecast> ForecastFactory { get; set; } = null!;

    /// <inheritdoc />
    public Task<WeatherForecast> GetWeatherForecastAsync(Location location, CancellationToken cancellationToken)
    {
        CallCount++;
        return Task.FromResult(ForecastFactory());
    }
}

/// <summary>
/// Hand-written <see cref="TimeProvider"/> with a settable <see cref="UtcNow"/> so cache
/// freshness (decision 3) is testable without real time.
/// </summary>
internal sealed class FakeTimeProvider(DateTimeOffset utcNow) : TimeProvider
{
    /// <summary>The current UTC time; settable by tests.</summary>
    public DateTimeOffset UtcNow
    {
        get => utcNow;
        set => utcNow = value;
    }

    /// <inheritdoc />
    public override DateTimeOffset GetUtcNow() => UtcNow;
}
