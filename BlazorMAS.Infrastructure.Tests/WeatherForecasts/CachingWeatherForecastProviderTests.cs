using BlazorMAS.Domain.Locations;
using BlazorMAS.Infrastructure.Tests.Fakes;
using BlazorMAS.Infrastructure.WeatherForecasts;
using Microsoft.Extensions.Caching.Memory;

namespace BlazorMAS.Infrastructure.Tests.WeatherForecasts;

[TestClass]
public sealed class CachingWeatherForecastProviderTests
{
	private static readonly Location _berlin = new("Berlin", "Berlin", "Deutschland", 52.52, 13.405, "Europe/Berlin");

	private MemoryCache _memoryCache = null!;
	private FakeTimeProvider _timeProvider = null!;
	private FakeWeatherForecastProvider _inner = null!;
	private CachingWeatherForecastProvider _provider = null!;

	[TestInitialize]
	public void Setup()
	{
		_memoryCache = new MemoryCache(new MemoryCacheOptions());
		_timeProvider = new FakeTimeProvider(new DateTimeOffset(2026, 11, 8, 12, 0, 0, TimeSpan.Zero));
		_inner = new FakeWeatherForecastProvider();
		_provider = new CachingWeatherForecastProvider(_inner, _memoryCache, _timeProvider);
	}

	[TestCleanup]
	public void Cleanup() => _memoryCache.Dispose();

	// EC-02c: Same Location requested again within cache window
	[TestMethod]
	public async Task WeatherForecast_EC02c_WhenCachedForLocation_DoesNotCallProviderAgain()
	{
		// Arrange
		var first = await _provider.GetWeatherForecastAsync(_berlin, CancellationToken.None);
		_timeProvider.UtcNow += CachingWeatherForecastProvider.CacheDuration - TimeSpan.FromSeconds(1);

		// Act
		var second = await _provider.GetWeatherForecastAsync(_berlin, CancellationToken.None);

		// Assert
		Assert.AreEqual(1, _inner.CallCount);
		Assert.AreSame(first, second);
	}

	// EC-02d: Cache entry older than the cache window
	[TestMethod]
	public async Task WeatherForecast_EC02d_WhenCacheExpired_LoadsFromProviderAgain()
	{
		// Arrange
		var first = await _provider.GetWeatherForecastAsync(_berlin, CancellationToken.None);
		_timeProvider.UtcNow += CachingWeatherForecastProvider.CacheDuration;

		// Act
		var second = await _provider.GetWeatherForecastAsync(_berlin, CancellationToken.None);

		// Assert
		Assert.AreEqual(2, _inner.CallCount);
		Assert.AreNotSame(first, second);
	}
}
