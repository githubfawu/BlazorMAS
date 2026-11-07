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
/// <see cref="IWeatherForecastProvider"/> implementation backed by the Open-Meteo forecast API (UC-02).
/// </summary>
public sealed class OpenMeteoWeatherForecastProvider(HttpClient httpClient, ILogger<OpenMeteoWeatherForecastProvider> logger)
    : IWeatherForecastProvider
{
    /// <summary>Base address of the Open-Meteo forecast API (HTTPS only).</summary>
    public const string BASE_ADDRESS = "https://api.open-meteo.com/";

    /// <summary>Daily fields requested from the provider (decision 1).</summary>
    public const string DAILY_FIELDS =
        "temperature_2m_max,temperature_2m_min,cloud_cover_mean,wind_speed_10m_max,wind_gusts_10m_max,uv_index_max";

    /// <summary>HTTP timeout applied to the typed client.</summary>
    public static readonly TimeSpan Timeout = TimeSpan.FromSeconds(10);

    /// <inheritdoc />
    public async Task<WeatherForecast> GetWeatherForecastAsync(Location location, CancellationToken cancellationToken)
    {
        // SECURITY: review required — coordinates are formatted culture-invariant into an HTTPS URL.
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
            // EC-02a: provider timeout (caller cancellation propagates unchanged, decision 4).
            throw new WeatherProviderUnavailableException("Forecast request timed out.", ex);
        }
        catch (Exception ex) when (ex is HttpRequestException or JsonException)
        {
            // EC-02a: provider unreachable or returned an error / invalid response (decision 4).
            throw new WeatherProviderUnavailableException("Forecast request failed.", ex);
        }

        return MapForecast(location, body);
    }

    /// <summary>
    /// Maps the provider response to a validated <see cref="WeatherForecast"/>; an incomplete,
    /// malformed or domain-invalid response maps to <see cref="WeatherProviderUnavailableException"/>
    /// (EC-02a, decisions 2 and 3).
    /// </summary>
    private WeatherForecast MapForecast(Location location, ForecastResponse? body)
    {
        var current = body?.Current;
        var daily = body?.Daily;
        if (current?.Temperature2m is not double currentTemperature
            || daily is null
            || !HasCompleteDailyData(daily))
        {
            // EC-02a / decision 2: missing values or wrong array lengths — never log the location.
            logger.LogWarning("The forecast response from the provider is incomplete or malformed.");
            throw new WeatherProviderUnavailableException("The weather provider returned an invalid response.");
        }

        var currentConditions = new CurrentConditions(new Temperature(currentTemperature));
        var dailyForecasts = new List<DailyForecast>(WeatherForecast.DAY_COUNT);

        try
        {
            for (var i = 0; i < WeatherForecast.DAY_COUNT; i++)
            {
                dailyForecasts.Add(MapDailyForecast(daily, i));
            }

            return new WeatherForecast(location, currentConditions, dailyForecasts);
        }
        catch (Exception ex) when (ex is ArgumentException or FormatException)
        {
            // Decision 2: domain validation failure or unparsable date → invalid response (EC-02a).
            logger.LogWarning("The forecast response from the provider failed validation.");
            throw new WeatherProviderUnavailableException("The weather provider returned an invalid response.", ex);
        }
    }

    /// <summary>
    /// Maps one entry of the provider's daily arrays to a <see cref="DailyForecast"/> (decision 3).
    /// Invalid values surface as <see cref="ArgumentException"/> or <see cref="FormatException"/>
    /// and are mapped by <see cref="MapForecast"/>.
    /// </summary>
    private static DailyForecast MapDailyForecast(DailyPayload daily, int i)
    {
        var date = DateOnly.ParseExact(daily.Time![i], "yyyy-MM-dd", CultureInfo.InvariantCulture);
        return new DailyForecast(
            date,
            new Temperature(daily.TemperatureMin![i]!.Value),
            new Temperature(daily.TemperatureMax![i]!.Value),
            // Decision 3: the domain expects an integer percent, rounded away from zero.
            new CloudCover((int)Math.Round(daily.CloudCoverMean![i]!.Value, MidpointRounding.AwayFromZero)),
            new WindSpeed(daily.WindSpeedMax![i]!.Value),
            new WindSpeed(daily.WindGustsMax![i]!.Value),
            // Decision 3 / EC-02b: a missing or null uv_index_max stays a null UvIndex.
            daily.UvIndexMax is null || daily.UvIndexMax[i] is not double uvValue
                ? null
                : new UvIndex(uvValue));
    }

    /// <summary>
    /// Decision 1 / decision 2: every daily array must have exactly <see cref="WeatherForecast.DAY_COUNT"/>
    /// entries and no null values, except <c>uv_index_max</c>, which may be missing or null (EC-02b).
    /// </summary>
    private static bool HasCompleteDailyData(DailyPayload daily)
        => IsComplete(daily.Time)
            && IsComplete(daily.TemperatureMax)
            && IsComplete(daily.TemperatureMin)
            && IsComplete(daily.CloudCoverMean)
            && IsComplete(daily.WindSpeedMax)
            && IsComplete(daily.WindGustsMax)
            // EC-02b: uv_index_max may be missing entirely, but if present must have DAY_COUNT entries
            // (individual nulls are allowed and mapped to a null UvIndex).
            && daily.UvIndexMax is null or { Length: WeatherForecast.DAY_COUNT };

    /// <summary>
    /// Decision 2: an array is complete only with exactly <see cref="WeatherForecast.DAY_COUNT"/>
    /// non-null entries.
    /// </summary>
    private static bool IsComplete<T>(T[]? values)
        => values is { Length: WeatherForecast.DAY_COUNT } && values.All(static value => value is not null);

    private sealed record ForecastResponse(
        [property: JsonPropertyName("current")] CurrentPayload? Current,
        [property: JsonPropertyName("daily")] DailyPayload? Daily);

    private sealed record CurrentPayload(
        [property: JsonPropertyName("temperature_2m")] double? Temperature2m);

    private sealed record DailyPayload(
        [property: JsonPropertyName("time")] string[]? Time,
        [property: JsonPropertyName("temperature_2m_max")] double?[]? TemperatureMax,
        [property: JsonPropertyName("temperature_2m_min")] double?[]? TemperatureMin,
        [property: JsonPropertyName("cloud_cover_mean")] double?[]? CloudCoverMean,
        [property: JsonPropertyName("wind_speed_10m_max")] double?[]? WindSpeedMax,
        [property: JsonPropertyName("wind_gusts_10m_max")] double?[]? WindGustsMax,
        [property: JsonPropertyName("uv_index_max")] double?[]? UvIndexMax);
}
