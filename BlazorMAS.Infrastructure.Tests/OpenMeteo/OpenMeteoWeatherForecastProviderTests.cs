using System.Globalization;
using System.Net;
using BlazorMAS.Domain.Exceptions;
using BlazorMAS.Domain.Locations;
using BlazorMAS.Infrastructure.OpenMeteo;
using BlazorMAS.Infrastructure.Tests.Fakes;
using Microsoft.Extensions.Logging.Abstractions;

namespace BlazorMAS.Infrastructure.Tests.OpenMeteo;

[TestClass]
public sealed class OpenMeteoWeatherForecastProviderTests
{
	private const string FIVE_DAYS_JSON = """
		{
			"current": {"temperature_2m": 18.4},
			"daily": {
				"time": ["2026-11-08","2026-11-09","2026-11-10","2026-11-11","2026-11-12"],
				"temperature_2m_max": [19.1, 17.0, 16.5, 15.2, 14.0],
				"temperature_2m_min": [9.3, 8.1, 7.7, 6.0, 5.5],
				"cloud_cover_mean": [12.5, 40, 75, 95, 100],
				"wind_speed_10m_max": [14.2, 20.0, 25.5, 30.1, 11.0],
				"wind_gusts_10m_max": [28.0, 35.5, 40.0, 52.3, 22.0],
				"uv_index_max": [3.2, 2.0, 1.1, 0.5, 4.0]
			}
		}
		""";

	private static readonly Location _berlin = new("Berlin", "Berlin", "Deutschland", 52.52, 13.405, "Europe/Berlin");

	private static OpenMeteoWeatherForecastProvider CreateProvider(FakeHttpMessageHandler handler) =>
		new(
			new HttpClient(handler) { BaseAddress = new Uri(OpenMeteoWeatherForecastProvider.BASE_ADDRESS) },
			NullLogger<OpenMeteoWeatherForecastProvider>.Instance);

	// UC-02: Happy path
	[TestMethod]
	public async Task WeatherForecast_UC02_ForSelectedLocation_ReturnsFiveDailyForecasts()
	{
		// Arrange
		var provider = CreateProvider(FakeHttpMessageHandler.WithJson(FIVE_DAYS_JSON));

		// Act
		var forecast = await provider.GetWeatherForecastAsync(_berlin, CancellationToken.None);

		// Assert
		Assert.HasCount(5, forecast.DailyForecasts);
		Assert.AreEqual(new DateOnly(2026, 11, 8), forecast.DailyForecasts[0].Date);
		Assert.AreEqual(new DateOnly(2026, 11, 12), forecast.DailyForecasts[4].Date);
		Assert.AreEqual(_berlin, forecast.Location);
		Assert.AreEqual(9.3, forecast.DailyForecasts[0].MinTemperature.Celsius);
		Assert.AreEqual(19.1, forecast.DailyForecasts[0].MaxTemperature.Celsius);
		Assert.AreEqual(14.2, forecast.DailyForecasts[0].WindPeak.KilometersPerHour);
		Assert.AreEqual(28.0, forecast.DailyForecasts[0].GustPeak.KilometersPerHour);
		Assert.AreEqual(3.2, forecast.DailyForecasts[0].UvIndex!.Value);
	}

	// UC-02: Today with current temperature
	[TestMethod]
	public async Task WeatherForecast_UC02_Today_IncludesCurrentTemperatureInCelsius()
	{
		// Arrange
		var provider = CreateProvider(FakeHttpMessageHandler.WithJson(FIVE_DAYS_JSON));

		// Act
		var forecast = await provider.GetWeatherForecastAsync(_berlin, CancellationToken.None);

		// Assert
		Assert.AreEqual(18.4, forecast.CurrentConditions.Temperature.Celsius);
	}

	// UC-02: Cloud cover is rounded away from zero
	[TestMethod]
	public async Task WeatherForecast_UC02_CloudCoverWithFraction_RoundsAwayFromZero()
	{
		// Arrange
		var provider = CreateProvider(FakeHttpMessageHandler.WithJson(FIVE_DAYS_JSON));

		// Act
		var forecast = await provider.GetWeatherForecastAsync(_berlin, CancellationToken.None);

		// Assert
		Assert.AreEqual(13, forecast.DailyForecasts[0].CloudCover.Percent);
	}

	// UC-02: Request URL is culture-invariant and targets the Location
	[TestMethod]
	public async Task WeatherForecast_UC02_RequestUrl_UsesInvariantCoordinatesAndTimeZone()
	{
		// Arrange
		var handler = FakeHttpMessageHandler.WithJson(FIVE_DAYS_JSON);
		var provider = CreateProvider(handler);
		var previous = CultureInfo.CurrentCulture;
		CultureInfo.CurrentCulture = new CultureInfo("de-DE");

		try
		{
			// Act
			await provider.GetWeatherForecastAsync(_berlin, CancellationToken.None);
		}
		finally
		{
			CultureInfo.CurrentCulture = previous;
		}

		// Assert
		var uri = handler.RequestUris.Single()!.ToString();
		StringAssert.Contains(uri, "latitude=52.52");
		StringAssert.Contains(uri, "longitude=13.405");
		StringAssert.Contains(uri, "timezone=Europe%2FBerlin");
		StringAssert.Contains(uri, "forecast_days=5");
		StringAssert.Contains(uri, "wind_speed_unit=kmh");
	}

	// EC-02b: Unknown UV index is mapped to null
	[TestMethod]
	public async Task WeatherForecast_EC02b_WhenUvIndexIsNull_ReturnsForecastWithoutUvIndex()
	{
		// Arrange
		var json = FIVE_DAYS_JSON.Replace("[3.2, 2.0, 1.1, 0.5, 4.0]", "[null, 2.0, 1.1, 0.5, 4.0]");
		var provider = CreateProvider(FakeHttpMessageHandler.WithJson(json));

		// Act
		var forecast = await provider.GetWeatherForecastAsync(_berlin, CancellationToken.None);

		// Assert
		Assert.IsNull(forecast.DailyForecasts[0].UvIndex);
		Assert.IsNotNull(forecast.DailyForecasts[1].UvIndex);
	}

	// EC-02a: Provider returns an error status
	[TestMethod]
	public async Task WeatherForecast_EC02a_WhenProviderUnavailable_ThrowsWeatherProviderUnavailableException()
	{
		// Arrange
		var provider = CreateProvider(FakeHttpMessageHandler.WithStatus(HttpStatusCode.InternalServerError));

		// Act & Assert
		await Assert.ThrowsExactlyAsync<WeatherProviderUnavailableException>(
			() => provider.GetWeatherForecastAsync(_berlin, CancellationToken.None));
	}

	// EC-02a: Provider unreachable
	[TestMethod]
	public async Task WeatherForecast_EC02a_WhenProviderUnreachable_ThrowsWeatherProviderUnavailableException()
	{
		// Arrange
		var provider = CreateProvider(FakeHttpMessageHandler.Throwing(new HttpRequestException("unreachable")));

		// Act & Assert
		await Assert.ThrowsExactlyAsync<WeatherProviderUnavailableException>(
			() => provider.GetWeatherForecastAsync(_berlin, CancellationToken.None));
	}

	// EC-02a: Timeout (not caused by the caller's token)
	[TestMethod]
	public async Task WeatherForecast_EC02a_WhenRequestTimesOut_ThrowsWeatherProviderUnavailableException()
	{
		// Arrange
		var provider = CreateProvider(FakeHttpMessageHandler.Throwing(new TaskCanceledException("timeout")));

		// Act & Assert
		await Assert.ThrowsExactlyAsync<WeatherProviderUnavailableException>(
			() => provider.GetWeatherForecastAsync(_berlin, CancellationToken.None));
	}

	// EC-02a: Invalid JSON body
	[TestMethod]
	public async Task WeatherForecast_EC02a_WhenResponseIsNotJson_ThrowsWeatherProviderUnavailableException()
	{
		// Arrange
		var provider = CreateProvider(FakeHttpMessageHandler.WithJson("not json"));

		// Act & Assert
		await Assert.ThrowsExactlyAsync<WeatherProviderUnavailableException>(
			() => provider.GetWeatherForecastAsync(_berlin, CancellationToken.None));
	}

	// EC-02a: Array length differs from the expected day count
	[TestMethod]
	public async Task WeatherForecast_EC02a_WhenDailyArraysHaveWrongLength_ThrowsWeatherProviderUnavailableException()
	{
		// Arrange
		var json = """
			{"current":{"temperature_2m":10},
			 "daily":{"time":["2026-11-08"],"temperature_2m_max":[12],"temperature_2m_min":[5],
			 "cloud_cover_mean":[50],"wind_speed_10m_max":[10],"wind_gusts_10m_max":[20],"uv_index_max":[1]}}
			""";
		var provider = CreateProvider(FakeHttpMessageHandler.WithJson(json));

		// Act & Assert
		await Assert.ThrowsExactlyAsync<WeatherProviderUnavailableException>(
			() => provider.GetWeatherForecastAsync(_berlin, CancellationToken.None));
	}

	// EC-02a: Missing current temperature
	[TestMethod]
	public async Task WeatherForecast_EC02a_WhenCurrentTemperatureIsMissing_ThrowsWeatherProviderUnavailableException()
	{
		// Arrange
		var json = FIVE_DAYS_JSON.Replace("\"current\": {\"temperature_2m\": 18.4},", string.Empty);
		var provider = CreateProvider(FakeHttpMessageHandler.WithJson(json));

		// Act & Assert
		await Assert.ThrowsExactlyAsync<WeatherProviderUnavailableException>(
			() => provider.GetWeatherForecastAsync(_berlin, CancellationToken.None));
	}

	// EC-02a: Domain validation failure (cloud cover > 100) is an invalid response
	[TestMethod]
	public async Task WeatherForecast_EC02a_WhenValuesViolateDomainRules_ThrowsWeatherProviderUnavailableException()
	{
		// Arrange
		var json = FIVE_DAYS_JSON.Replace("[12.5, 40, 75, 95, 100]", "[120, 40, 75, 95, 100]");
		var provider = CreateProvider(FakeHttpMessageHandler.WithJson(json));

		// Act & Assert
		await Assert.ThrowsExactlyAsync<WeatherProviderUnavailableException>(
			() => provider.GetWeatherForecastAsync(_berlin, CancellationToken.None));
	}

	// Caller cancellation must not be mapped to a provider failure
	[TestMethod]
	public async Task WeatherForecast_EC02a_WhenCallerCancels_ThrowsOperationCanceledException()
	{
		// Arrange
		var provider = CreateProvider(FakeHttpMessageHandler.WithJson(FIVE_DAYS_JSON));
		using var cts = new CancellationTokenSource();
		await cts.CancelAsync();

		// Act & Assert
		await Assert.ThrowsAsync<OperationCanceledException>(
			() => provider.GetWeatherForecastAsync(_berlin, cts.Token));
	}
}
