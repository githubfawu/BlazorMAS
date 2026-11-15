using BlazorMAS.Application.WeatherForecasts;
using BlazorMAS.Domain.Locations;
using BlazorMAS.Domain.WeatherForecasts;
using BlazorMAS.Infrastructure.WeatherForecasts;
using Microsoft.Extensions.Caching.Memory;

namespace BlazorMAS.Infrastructure.Tests.WeatherForecasts;

[TestClass]
public sealed class CachingWeatherForecastProviderTests
{
    private static readonly Location Berlin = new("Berlin", null, "Germany", 52.52, 13.405, "Europe/Berlin");
    private static readonly DateTimeOffset FixedNow = new(2026, 11, 15, 12, 0, 0, TimeSpan.Zero);

    private FakeWeatherForecastProvider _provider = null!;
    private FakeTimeProvider _time = null!;
    private CachingWeatherForecastProvider _sut = null!;

    [TestInitialize]
    public void Setup()
    {
        _provider = new FakeWeatherForecastProvider(() => CreateForecast(Berlin));
        _time = new FakeTimeProvider { UtcNow = FixedNow };
        _sut = new CachingWeatherForecastProvider(_provider, new MemoryCache(new MemoryCacheOptions()), _time);
    }

    // EC-02c: Same location requested again within the cache window — served from cache, no provider call.
    [TestMethod]
    public async Task WeatherForecast_EC02c_WhenCachedForLocation_DoesNotCallProviderAgain()
    {
        // Arrange
        _time.UtcNow = FixedNow;

        // Act
        var first = await _sut.GetWeatherForecastAsync(Berlin, CancellationToken.None);
        _time.UtcNow = FixedNow.AddMinutes(5); // still within the 10-minute cache window
        var second = await _sut.GetWeatherForecastAsync(Berlin, CancellationToken.None);

        // Assert
        Assert.AreEqual(1, _provider.CallCount);
        Assert.AreSame(first, second);
    }

    // EC-02d: Cache entry older than the cache window — data reloaded from the provider.
    [TestMethod]
    public async Task WeatherForecast_EC02d_WhenCacheExpired_LoadsFromProviderAgain()
    {
        // Arrange
        _time.UtcNow = FixedNow;

        // Act
        var first = await _sut.GetWeatherForecastAsync(Berlin, CancellationToken.None);
        _time.UtcNow = FixedNow.AddMinutes(11); // beyond the 10-minute cache window
        var second = await _sut.GetWeatherForecastAsync(Berlin, CancellationToken.None);

        // Assert
        Assert.AreEqual(2, _provider.CallCount);
        Assert.AreNotSame(first, second);
    }

    private static WeatherForecast CreateForecast(Location location)
    {
        var start = new DateOnly(2026, 11, 15);
        var daily = new List<DailyForecast>();
        for (var i = 0; i < WeatherForecast.DAY_COUNT; i++)
        {
            daily.Add(new DailyForecast(
                start.AddDays(i),
                new Temperature(5 + i),
                new Temperature(10 + i),
                new CloudCover(20),
                new WindSpeed(10),
                new WindSpeed(20),
                new UvIndex(3)));
        }

        return new WeatherForecast(location, new CurrentConditions(new Temperature(8)), daily);
    }

    /// <summary>
    /// Hand-written fake for <see cref="IWeatherForecastProvider"/> that counts calls
    /// and returns a fresh <see cref="WeatherForecast"/> from a factory on each call.
    /// </summary>
    private sealed class FakeWeatherForecastProvider : IWeatherForecastProvider
    {
        private readonly Func<WeatherForecast> _factory;

        /// <summary>Creates the fake with the factory used to build the forecast returned per call.</summary>
        /// <param name="factory">The factory invoked on every call; must not be <see langword="null"/>.</param>
        public FakeWeatherForecastProvider(Func<WeatherForecast> factory) => _factory = factory;

        /// <summary>The number of calls made to the fake.</summary>
        public int CallCount { get; private set; }

        /// <inheritdoc />
        public Task<WeatherForecast> GetWeatherForecastAsync(Location location, CancellationToken cancellationToken)
        {
            CallCount++;
            return Task.FromResult(_factory());
        }
    }

    /// <summary>
    /// Hand-written <see cref="TimeProvider"/> with a settable <see cref="UtcNow"/>
    /// so cache freshness can be controlled deterministically.
    /// </summary>
    private sealed class FakeTimeProvider : TimeProvider
    {
        /// <summary>The current UTC time returned by <see cref="GetUtcNow"/>.</summary>
        public DateTimeOffset UtcNow { get; set; }

        /// <inheritdoc />
        public override DateTimeOffset GetUtcNow() => UtcNow;
    }
}
