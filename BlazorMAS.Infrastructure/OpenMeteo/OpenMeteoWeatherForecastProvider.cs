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
    /// <summary>HTTPS base address of the Open-Meteo forecast API.</summary>
    public const string BASE_ADDRESS = "https://api.open-meteo.com/";

    /// <summary>Daily fields requested from the forecast API (decision 1).</summary>
    public const string DAILY_FIELDS =
        "temperature_2m_max,temperature_2m_min,cloud_cover_mean,wind_speed_10m_max,wind_gusts_10m_max,uv_index_max";

    /// <summary>Request timeout (decision 4).</summary>
    public static readonly TimeSpan Timeout = TimeSpan.FromSeconds(10);

    /// <inheritdoc />
    public async Task<WeatherForecast> GetWeatherForecastAsync(Location location, CancellationToken cancellationToken)
    {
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
            throw new WeatherProviderUnavailableException("Weather forecast timed out.", ex);
        }
        catch (Exception ex) when (ex is HttpRequestException or JsonException)
        {
            throw new WeatherProviderUnavailableException("Weather forecast failed.", ex);
        }

        try
        {
            return MapForecast(location, body);
        }
        catch (Exception ex) when (ex is ArgumentException or FormatException)
        {
            logger.LogWarning(ex, "Weather forecast response was invalid.");
            throw new WeatherProviderUnavailableException("Weather forecast returned an invalid response.", ex);
        }
    }

    private WeatherForecast MapForecast(Location location, ForecastResponse? body)
    {
        if (body?.Current?.Temperature2M is not { } currentTemperature
            || body?.Daily is not { } daily
            || daily.Time is not { Length: WeatherForecast.DAY_COUNT }
            || daily.Temperature2MMax is not { Length: WeatherForecast.DAY_COUNT }
            || daily.Temperature2MMin is not { Length: WeatherForecast.DAY_COUNT }
            || daily.CloudCoverMean is not { Length: WeatherForecast.DAY_COUNT }
            || daily.WindSpeed10mMax is not { Length: WeatherForecast.DAY_COUNT }
            || daily.WindGusts10mMax is not { Length: WeatherForecast.DAY_COUNT }
            || daily.UvIndexMax is not { Length: WeatherForecast.DAY_COUNT })
        {
            throw new WeatherProviderUnavailableException("Weather forecast returned an invalid response.");
        }

        var dailyForecasts = new List<DailyForecast>(WeatherForecast.DAY_COUNT);
        for (var i = 0; i < WeatherForecast.DAY_COUNT; i++)
        {
            var dateValue = daily.Time[i];
            if (dateValue is null)
            {
                throw new ArgumentException("Missing value for 'time'.", nameof(daily));
            }

            var date = DateOnly.ParseExact(dateValue, "yyyy-MM-dd", CultureInfo.InvariantCulture);
            var uvIndex = daily.UvIndexMax[i] is { } uv ? new UvIndex(uv) : null;
            dailyForecasts.Add(new DailyForecast(
                date,
                new Temperature(RequireValue(daily.Temperature2MMin[i], "temperature_2m_min")),
                new Temperature(RequireValue(daily.Temperature2MMax[i], "temperature_2m_max")),
                new CloudCover((int)Math.Round(RequireValue(daily.CloudCoverMean[i], "cloud_cover_mean"), MidpointRounding.AwayFromZero)),
                new WindSpeed(RequireValue(daily.WindSpeed10mMax[i], "wind_speed_10m_max")),
                new WindSpeed(RequireValue(daily.WindGusts10mMax[i], "wind_gusts_10m_max")),
                uvIndex));
        }

        return new WeatherForecast(location, new CurrentConditions(new Temperature(currentTemperature)), dailyForecasts);
    }

    private static double RequireValue(double? value, string field)
    {
        if (value is null)
        {
            throw new ArgumentException($"Missing value for '{field}'.", nameof(value));
        }

        return value.Value;
    }

    private sealed record ForecastResponse
    {
        [JsonPropertyName("current")]
        public CurrentResponse? Current { get; init; }

        [JsonPropertyName("daily")]
        public DailyResponse? Daily { get; init; }
    }

    private sealed record CurrentResponse
    {
        [JsonPropertyName("temperature_2m")]
        public double? Temperature2M { get; init; }
    }

    private sealed record DailyResponse
    {
        [JsonPropertyName("time")]
        public string?[]? Time { get; init; }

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
