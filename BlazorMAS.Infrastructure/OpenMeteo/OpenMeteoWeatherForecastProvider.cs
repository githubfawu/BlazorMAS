using System.Globalization;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;
using BlazorMAS.Application.WeatherForecasts;
using BlazorMAS.Domain.Exceptions;
using BlazorMAS.Domain.Locations;
using BlazorMAS.Domain.WeatherForecasts;
using Microsoft.Extensions.Logging;

namespace BlazorMAS.Infrastructure.OpenMeteo;

/// <summary>Loads WeatherForecasts from the Open-Meteo forecast API.</summary>
public sealed class OpenMeteoWeatherForecastProvider(HttpClient httpClient, ILogger<OpenMeteoWeatherForecastProvider> logger)
    : IWeatherForecastProvider
{
    public const string BASE_ADDRESS = "https://api.open-meteo.com/";
    public const string DAILY_FIELDS =
        "temperature_2m_max,temperature_2m_min,cloud_cover_mean,wind_speed_10m_max,wind_gusts_10m_max,uv_index_max";
    public static readonly TimeSpan Timeout = TimeSpan.FromSeconds(10);

    /// <inheritdoc />
    /// <exception cref="WeatherProviderUnavailableException">The provider is unreachable, times out or returns an error.</exception>
    public async Task<WeatherForecast> GetWeatherForecastAsync(Location location, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(location);

        var latitude = location.Latitude.ToString("0.####", CultureInfo.InvariantCulture);
        var longitude = location.Longitude.ToString("0.####", CultureInfo.InvariantCulture);
        var timeZone = Uri.EscapeDataString(location.TimeZone ?? "auto");
        var uri = $"v1/forecast?latitude={latitude}&longitude={longitude}&current=temperature_2m"
            + $"&daily={DAILY_FIELDS}&timezone={timeZone}&forecast_days={WeatherForecast.DAY_COUNT}&wind_speed_unit=kmh";

        ForecastResponse? body;
        try
        {
            using var response = await httpClient.GetAsync(uri, cancellationToken);
            response.EnsureSuccessStatusCode();
            body = await response.Content.ReadFromJsonAsync<ForecastResponse>(cancellationToken);
        }
        catch (OperationCanceledException ex) when (!cancellationToken.IsCancellationRequested)
        {
            throw new WeatherProviderUnavailableException("Forecast request timed out.", ex);
        }
        catch (Exception ex) when (ex is HttpRequestException or JsonException)
        {
            throw new WeatherProviderUnavailableException("Forecast request failed.", ex);
        }

        try
        {
            return MapForecast(location, body);
        }
        catch (Exception ex) when (ex is ArgumentException or FormatException)
        {
            logger.LogWarning(ex, "The forecast response was invalid.");
            throw new WeatherProviderUnavailableException("Forecast response was invalid.", ex);
        }
    }

    private static WeatherForecast MapForecast(Location location, ForecastResponse? body)
    {
        if (body?.Current?.Temperature is not { } currentTemperature || body.Daily is not { } daily)
        {
            throw new WeatherProviderUnavailableException("Forecast response was incomplete.");
        }

        var count = WeatherForecast.DAY_COUNT;
        var times = RequireDays(daily.Time);
        var maxTemperatures = RequireDays(daily.MaxTemperature);
        var minTemperatures = RequireDays(daily.MinTemperature);
        var cloudCovers = RequireDays(daily.CloudCover);
        var windPeaks = RequireDays(daily.WindPeak);
        var gustPeaks = RequireDays(daily.GustPeak);
        var uvIndexes = RequireDays(daily.UvIndex);

        var days = new List<DailyForecast>(count);
        for (var i = 0; i < count; i++)
        {
            var date = DateOnly.ParseExact(Require(times[i]), "yyyy-MM-dd", CultureInfo.InvariantCulture);
            days.Add(new DailyForecast(
                date,
                new Temperature(Require(minTemperatures[i])),
                new Temperature(Require(maxTemperatures[i])),
                new CloudCover((int)Math.Round(Require(cloudCovers[i]), MidpointRounding.AwayFromZero)),
                new WindSpeed(Require(windPeaks[i])),
                new WindSpeed(Require(gustPeaks[i])),
                uvIndexes[i] is { } uv ? new UvIndex(uv) : null));
        }

        return new WeatherForecast(location, new CurrentConditions(new Temperature(currentTemperature)), days);
    }

    private static T[] RequireDays<T>(T[]? values)
        => values is { } array && array.Length == WeatherForecast.DAY_COUNT
            ? array
            : throw new WeatherProviderUnavailableException("Forecast response has unexpected daily data.");

    private static double Require(double? value)
        => value ?? throw new WeatherProviderUnavailableException("Forecast response contains missing values.");

    private static string Require(string? value)
        => value ?? throw new WeatherProviderUnavailableException("Forecast response contains missing values.");

    private sealed record ForecastResponse(
        [property: JsonPropertyName("current")] CurrentResponse? Current,
        [property: JsonPropertyName("daily")] DailyResponse? Daily);

    private sealed record CurrentResponse(
        [property: JsonPropertyName("temperature_2m")] double? Temperature);

    private sealed record DailyResponse(
        [property: JsonPropertyName("time")] string?[]? Time,
        [property: JsonPropertyName("temperature_2m_max")] double?[]? MaxTemperature,
        [property: JsonPropertyName("temperature_2m_min")] double?[]? MinTemperature,
        [property: JsonPropertyName("cloud_cover_mean")] double?[]? CloudCover,
        [property: JsonPropertyName("wind_speed_10m_max")] double?[]? WindPeak,
        [property: JsonPropertyName("wind_gusts_10m_max")] double?[]? GustPeak,
        [property: JsonPropertyName("uv_index_max")] double?[]? UvIndex);
}
