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

public sealed class OpenMeteoWeatherForecastProvider(HttpClient httpClient, ILogger<OpenMeteoWeatherForecastProvider> logger)
    : IWeatherForecastProvider
{
    public const string BASE_ADDRESS = "https://api.open-meteo.com/";
    public const string DAILY_FIELDS = "temperature_2m_max,temperature_2m_min,cloud_cover_mean,wind_speed_10m_max,wind_gusts_10m_max,uv_index_max";
    public static readonly TimeSpan Timeout = TimeSpan.FromSeconds(10);

    public async Task<WeatherForecast> GetWeatherForecastAsync(Location location, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(location);

        var latitude = location.Latitude.ToString("0.####", CultureInfo.InvariantCulture);
        var longitude = location.Longitude.ToString("0.####", CultureInfo.InvariantCulture);
        var timeZone = Uri.EscapeDataString(location.TimeZone ?? "auto");
        var uri = $"v1/forecast?latitude={latitude}&longitude={longitude}&current=temperature_2m"
            + $"&daily={DAILY_FIELDS}&timezone={timeZone}&forecast_days={WeatherForecast.DAY_COUNT}&wind_speed_unit=kmh";

        try
        {
            using var response = await httpClient.GetAsync(uri, cancellationToken);
            response.EnsureSuccessStatusCode();

            var body = await response.Content.ReadFromJsonAsync<ForecastResponse>(cancellationToken);

            if (body?.Current?.Temperature2m is null || body.Daily?.Time is null)
            {
                throw new WeatherProviderUnavailableException("Invalid response from OpenMeteo API.");
            }

            var currentConditions = new CurrentConditions(new Temperature(body.Current.Temperature2m));

            var dailyForecasts = new List<DailyForecast>();
            for (int i = 0; i < body.Daily.Time.Length; i++)
            {
                var date = DateOnly.ParseExact(body.Daily.Time[i], "yyyy-MM-dd", CultureInfo.InvariantCulture);
                var minTemp = new Temperature(body.Daily.Temperature2mMin[i] ?? throw new WeatherProviderUnavailableException("Missing min temperature."));
                var maxTemp = new Temperature(body.Daily.Temperature2mMax[i] ?? throw new WeatherProviderUnavailableException("Missing max temperature."));
                var cloudCover = new CloudCover((int)Math.Round(body.Daily.CloudCoverMean[i] ?? throw new WeatherProviderUnavailableException("Missing cloud cover."), MidpointRounding.AwayFromZero));
                var windPeak = new WindSpeed(body.Daily.WindSpeed10mMax[i] ?? throw new WeatherProviderUnavailableException("Missing wind speed."));
                var gustPeak = new WindSpeed(body.Daily.WindGusts10mMax[i] ?? throw new WeatherProviderUnavailableException("Missing wind gusts."));
                var uvIndex = body.Daily.UvIndexMax[i] is not null ? new UvIndex(body.Daily.UvIndexMax[i] ?? 0) : null;

                dailyForecasts.Add(new DailyForecast(date, minTemp, maxTemp, cloudCover, windPeak, gustPeak, uvIndex));
            }

            return new WeatherForecast(location, currentConditions, dailyForecasts);
        }
        catch (OperationCanceledException ex) when (!cancellationToken.IsCancellationRequested)
        {
            throw new WeatherProviderUnavailableException("Forecast request timed out.", ex);
        }
        catch (Exception ex) when (ex is HttpRequestException or JsonException)
        {
            logger.LogError(ex, "Forecast request failed.");
            throw new WeatherProviderUnavailableException("Forecast request failed.", ex);
        }
    }

    private sealed class ForecastResponse
    {
        [JsonPropertyName("current")]
        public CurrentConditionsResponse? Current { get; set; }

        [JsonPropertyName("daily")]
        public DailyForecastResponse? Daily { get; set; }
    }

    private sealed class CurrentConditionsResponse
    {
        [JsonPropertyName("temperature_2m")]
        public double Temperature2m { get; set; }
    }

    private sealed class DailyForecastResponse
    {
        [JsonPropertyName("time")]
        public string[] Time { get; set; } = Array.Empty<string>();

        [JsonPropertyName("temperature_2m_max")]
        public double?[] Temperature2mMax { get; set; } = Array.Empty<double?>();

        [JsonPropertyName("temperature_2m_min")]
        public double?[] Temperature2mMin { get; set; } = Array.Empty<double?>();

        [JsonPropertyName("cloud_cover_mean")]
        public double?[] CloudCoverMean { get; set; } = Array.Empty<double?>();

        [JsonPropertyName("wind_speed_10m_max")]
        public double?[] WindSpeed10mMax { get; set; } = Array.Empty<double?>();

        [JsonPropertyName("wind_gusts_10m_max")]
        public double?[] WindGusts10mMax { get; set; } = Array.Empty<double?>();

        [JsonPropertyName("uv_index_max")]
        public double?[] UvIndexMax { get; set; } = Array.Empty<double?>();
    }
}