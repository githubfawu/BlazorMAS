using BlazorMAS.Application.WeatherForecasts;
using BlazorMAS.Domain.Locations;
using BlazorMAS.Domain.WeatherForecasts;

namespace BlazorMAS.Infrastructure.Tests.Fakes;

public sealed class FakeWeatherForecastProvider : IWeatherForecastProvider
{
	public int CallCount { get; private set; }

	public Task<WeatherForecast> GetWeatherForecastAsync(Location location, CancellationToken cancellationToken)
	{
		CallCount++;

		var start = new DateOnly(2026, 11, 8);
		var days = Enumerable.Range(0, WeatherForecast.DAY_COUNT)
			.Select(offset => new DailyForecast(
				start.AddDays(offset),
				new Temperature(5),
				new Temperature(15),
				new CloudCover(50),
				new WindSpeed(10),
				new WindSpeed(20),
				new UvIndex(3)))
			.ToList();

		return Task.FromResult(new WeatherForecast(location, new CurrentConditions(new Temperature(10)), days));
	}
}
