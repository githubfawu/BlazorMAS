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

/// <summary>
/// Weather forecast provider backed by the Open-Meteo forecast API (UC-02).
/// </summary>
public sealed class OpenMeteoWeatherForecastProvider(HttpClient httpClient, ILogger<OpenMeteoWeatherForecastProvider> logger)
    : IWeatherForecastProvider
{
    /// <summary>The HTTPS base address of the Open-Meteo forecast API.</summary>
    public const string BASE_ADDRESS = "https://api.open-meteo.com/";

    /// <summary>The daily fields requested from the provider.</summary>
    public const string DAILY_FIELDS =
        "temperature_2m_max,temperature_2m_min,cloud_cover_mean,wind_speed_10m_max,wind_gusts_10m_max,uv_index_max";

    /// <summary>The request timeout applied to the typed client.</summary>
    public static readonly TimeSpan Timeout = TimeSpan.FromSeconds(10);

    /// <inheritdoc />
    public async Task<WeatherForecast> GetWeatherForecastAsync(Location location, CancellationToken cancellationToken)
    {
        var uri = BuildRequestUri(location);

        ForecastResponse? body;
        try
        {
            using var response = await httpClient.GetAsync(uri, cancellationToken);
            response.EnsureSuccessStatusCode();
            body = await response.Content.ReadFromJsonAsync<ForecastResponse>(cancellationToken);
        }
        catch (OperationCanceledException ex) when (!cancellationToken.IsCancellationRequested)
        {
            throw new WeatherProviderUnavailableException("The weather forecast request timed out.", ex);
        }
        catch (Exception ex) when (ex is HttpRequestException or JsonException)
        {
            throw new WeatherProviderUnavailableException("The weather forecast request failed.", ex);
        }

        try
        {
            return MapForecast(location, body);
        }
        catch (Exception ex) when (ex is ArgumentException or FormatException)
        {
            logger.LogWarning(ex, "The weather provider returned an invalid response.");
            throw new WeatherProviderUnavailableException("The weather provider returned an invalid response.", ex);
        }
    }

    private static string BuildRequestUri(Location location)
    {
        var latitude = location.Latitude.ToString("0.####", CultureInfo.InvariantCulture);
        var longitude = location.Longitude.ToString("0.####", CultureInfo.InvariantCulture);
        var timeZone = Uri.EscapeDataString(location.TimeZone ?? "auto");

        return $"v1/forecast?latitude={latitude}&longitude={longitude}&current=temperature_2m"
            + $"&daily={DAILY_FIELDS}&timezone={timeZone}&forecast_days={WeatherForecast.DAY_COUNT}&wind_speed_unit=kmh";
    }

    private static WeatherForecast MapForecast(Location location, ForecastResponse? body)
    {
        if (body?.Current?.Temperature2M is not { } currentTemperature || body.Daily is not { } daily)
        {
            throw new ArgumentException("The weather provider response is missing required values.", nameof(body));
        }

        var dailyForecasts = new List<DailyForecast>(WeatherForecast.DAY_COUNT);
        for (var i = 0; i < WeatherForecast.DAY_COUNT; i++)
        {
            dailyForecasts.Add(MapDailyForecast(i, daily));
        }

        return new WeatherForecast(location, new CurrentConditions(new Temperature(currentTemperature)), dailyForecasts);
    }

    private static DailyForecast MapDailyForecast(int index, DailyValues daily)
    {
        if (!HasValidDailyArrays(daily))
        {
            throw new ArgumentException("The weather provider response has an invalid daily array.", nameof(daily));
        }

        var date = DateOnly.ParseExact(daily.Time![index], "yyyy-MM-dd", CultureInfo.InvariantCulture);
        var (minTemperature, maxTemperature, cloudCover, windPeak, gustPeak) = GetDailyValues(index, daily);
        var uvIndex = daily.UvIndexMax![index] is { } uvValue ? new UvIndex(uvValue) : null;

        return new DailyForecast(
            date,
            new Temperature(minTemperature),
            new Temperature(maxTemperature),
            new CloudCover((int)Math.Round(cloudCover, MidpointRounding.AwayFromZero)),
            new WindSpeed(windPeak),
            new WindSpeed(gustPeak),
            uvIndex);
    }

    private static bool HasValidDailyArrays(DailyValues daily)
    {
        int?[] counts =
        [
            daily.Time?.Count,
            daily.Temperature2MMax?.Length,
            daily.Temperature2MMin?.Length,
            daily.CloudCoverMean?.Length,
            daily.WindSpeed10mMax?.Length,
            daily.WindGusts10mMax?.Length,
            daily.UvIndexMax?.Length
        ];

        return counts.All(count => count == WeatherForecast.DAY_COUNT);
    }

    private static (double MinTemperature, double MaxTemperature, double CloudCover, double WindPeak, double GustPeak)
        GetDailyValues(int index, DailyValues daily)
    {
        double?[] values =
        [
            daily.Temperature2MMin![index],
            daily.Temperature2MMax![index],
            daily.CloudCoverMean![index],
            daily.WindSpeed10mMax![index],
            daily.WindGusts10mMax![index]
        ];

        if (values.Any(value => value is null))
        {
            throw new ArgumentException("The weather provider response is missing daily values.", nameof(daily));
        }

        return (values[0]!.Value, values[1]!.Value, values[2]!.Value, values[3]!.Value, values[4]!.Value);
    }

    private sealed record ForecastResponse
    {
        [JsonPropertyName("current")]
        public CurrentValues? Current { get; init; }

        [JsonPropertyName("daily")]
        public DailyValues? Daily { get; init; }
    }

    private sealed record CurrentValues
    {
        [JsonPropertyName("temperature_2m")]
        public double? Temperature2M { get; init; }
    }

    private sealed record DailyValues
    {
        [JsonPropertyName("time")]
        public List<string>? Time { get; init; }

        [JsonPropertyName("temperature_2m_max")]
        public double?[]? Temperature2MMax { get; init; }

        [JsonPropertyName("temperature_2m_min")]
        public double?[]? Temperature2MMin { get; init; }

        [JsonPropertyName("cloud_cover_mean")]
        public double?[]? CloudCoverMean { get; init; }

        [JsonPropertyName("wind_speed_10m_max")]
        public double?[]? WindSpeed10mMax { get; init; }

        [JsonPropertyName("wind_gusts_10m_max")]
        public double?[]? WindGusts10mMax { get; init; }

        [JsonPropertyName("uv_index_max")]
        public double?[]? UvIndexMax { get; init; }
    }
}
