using System.Globalization;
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
    public const string DAILY_FIELDS =
        "temperature_2m_max,temperature_2m_min,cloud_cover_mean,wind_speed_10m_max,wind_gusts_10m_max,uv_index_max";
    public static readonly TimeSpan Timeout = TimeSpan.FromSeconds(10);
    
    private static readonly JsonSerializerOptions JsonSerializerOptions = new()
    {
        PropertyNameCaseInsensitive = true
    };

    public async Task<WeatherForecast> GetWeatherForecastAsync(Location location, CancellationToken cancellationToken)
    {
        if (location == null)
            throw new ArgumentNullException(nameof(location));

        var latitude = location.Latitude.ToString("0.####", CultureInfo.InvariantCulture);
        var longitude = location.Longitude.ToString("0.####", CultureInfo.InvariantCulture);
        var timeZone = Uri.EscapeDataString(location.TimeZone ?? "auto");
        var uri = $"v1/forecast?latitude={latitude}&longitude={longitude}&current=temperature_2m"
            + $"&daily={DAILY_FIELDS}&timezone={timeZone}&forecast_days={WeatherForecast.DAY_COUNT}&wind_speed_unit=kmh";

        try
        {
            using var response = await httpClient.GetAsync(uri, cancellationToken);
            
            // Handle HTTP errors
            if (!response.IsSuccessStatusCode)
            {
                var ex = new WeatherProviderUnavailableException($"Weather provider returned status code {response.StatusCode}");
                logger.LogWarning(ex, "Weather provider returned status code {StatusCode}", response.StatusCode);
                throw ex;
            }

            var json = await response.Content.ReadAsStringAsync(cancellationToken);
            var responseBody = JsonSerializer.Deserialize<WeatherResponse>(json, JsonSerializerOptions);

            if (responseBody == null)
            {
                var ex = new WeatherProviderUnavailableException("Failed to deserialize weather response.");
                logger.LogWarning(ex, "Failed to deserialize weather response");
                throw ex;
            }

            // Validate response structure
            if (responseBody.Daily?.Time == null || responseBody.Daily.Temperature2mMin == null ||
                responseBody.Daily.Temperature2mMax == null || responseBody.Daily.CloudCoverMean == null ||
                responseBody.Daily.WindSpeed10mMax == null || responseBody.Daily.WindGusts10mMax == null ||
                responseBody.Daily.UvIndexMax == null)
            {
                var ex = new WeatherProviderUnavailableException("Weather response is missing required data.");
                logger.LogWarning(ex, "Weather response is missing required data");
                throw ex;
            }

            // Validate array lengths
            var daily = responseBody.Daily;
            var expectedLength = WeatherForecast.DAY_COUNT;
            if (daily.Time.Length != expectedLength ||
                daily.Temperature2mMin.Length != expectedLength ||
                daily.Temperature2mMax.Length != expectedLength ||
                daily.CloudCoverMean.Length != expectedLength ||
                daily.WindSpeed10mMax.Length != expectedLength ||
                daily.WindGusts10mMax.Length != expectedLength ||
                daily.UvIndexMax.Length != expectedLength)
            {
                var ex = new WeatherProviderUnavailableException("Weather response has incorrect array lengths.");
                logger.LogWarning(ex, "Weather response has incorrect array lengths");
                throw ex;
            }

            // Parse current conditions
            var currentTemp = responseBody.Current?.Temperature2m;
            if (!currentTemp.HasValue)
            {
                var ex = new WeatherProviderUnavailableException("Current temperature is missing from weather response.");
                logger.LogWarning(ex, "Current temperature is missing from weather response");
                throw ex;
            }

            var currentConditions = new CurrentConditions(
                new Temperature(currentTemp.Value),
                new WindSpeed(0), 
                new GustSpeed(0));

            // Parse daily forecasts
            var dailyForecasts = new List<DailyForecast>();
            for (int i = 0; i < expectedLength; i++)
            {
                var date = DateOnly.ParseExact(daily.Time[i], "yyyy-MM-dd", CultureInfo.InvariantCulture);
                
                // Handle nullable values
                var minTemp = new Temperature(daily.Temperature2mMin[i]);
                var maxTemp = new Temperature(daily.Temperature2mMax[i]);
                var cloudCoverValue = (int)Math.Round(daily.CloudCoverMean[i], MidpointRounding.AwayFromZero);
                var cloudCover = new CloudCover(cloudCoverValue);
                var windPeak = new WindSpeed(daily.WindSpeed10mMax[i]);
                var gustPeak = new WindSpeed(daily.WindGusts10mMax[i]);
                
                // UV index can be null
                UvIndex? uvIndex = null;
                if (daily.UvIndexMax[i] != null)
                {
                    uvIndex = new UvIndex(daily.UvIndexMax[i]!.Value);
                }

                var dailyForecast = new DailyForecast(
                    date,
                    minTemp,
                    maxTemp,
                    cloudCover,
                    windPeak,
                    gustPeak,
                    uvIndex
                );

                dailyForecasts.Add(dailyForecast);
            }

            return new WeatherForecast(location, currentConditions, dailyForecasts);
        }
        catch (OperationCanceledException ex) when (!cancellationToken.IsCancellationRequested)
        {
            var ex2 = new WeatherProviderUnavailableException("Weather provider timed out.", ex);
            logger.LogWarning(ex2, "Weather provider timed out");
            throw ex2;
        }
        catch (Exception ex) when (ex is HttpRequestException or JsonException)
        {
            var ex2 = new WeatherProviderUnavailableException("Weather provider failed.", ex);
            logger.LogWarning(ex2, "Weather provider failed: {ExceptionMessage}", ex.Message);
            throw ex2;
        }
    }

    private sealed record WeatherResponse(
        [property: JsonPropertyName("current")]
        CurrentWeather? Current,

        [property: JsonPropertyName("daily")]
        DailyWeather? Daily
    );

    private sealed record CurrentWeather(
        [property: JsonPropertyName("temperature_2m")]
        double? Temperature2m
    );

    private sealed record DailyWeather(
        [property: JsonPropertyName("time")]
        string[] Time,

        [property: JsonPropertyName("temperature_2m_min")]
        double[] Temperature2mMin,

        [property: JsonPropertyName("temperature_2m_max")]
        double[] Temperature2mMax,

        [property: JsonPropertyName("cloud_cover_mean")]
        double[] CloudCoverMean,

        [property: JsonPropertyName("wind_speed_10m_max")]
        double[] WindSpeed10mMax,

        [property: JsonPropertyName("wind_gusts_10m_max")]
        double[] WindGusts10mMax,

        [property: JsonPropertyName("uv_index_max")]
        double?[] UvIndexMax
    );
}