using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;
using BlazorMAS.Application.Locations;
using BlazorMAS.Domain.Exceptions;
using BlazorMAS.Domain.Locations;
using Microsoft.Extensions.Logging;

namespace BlazorMAS.Infrastructure.OpenMeteo;

/// <summary>
/// Geocoding provider backed by the Open-Meteo geocoding API (UC-01).
/// </summary>
public sealed class OpenMeteoLocationProvider(HttpClient httpClient, ILogger<OpenMeteoLocationProvider> logger) : ILocationProvider
{
    /// <summary>HTTPS base address of the Open-Meteo geocoding API.</summary>
    public const string BASE_ADDRESS = "https://geocoding-api.open-meteo.com/";

    /// <summary>Maximum number of results requested per search.</summary>
    public const int MAX_RESULTS = 10;

    /// <summary>Request timeout (decision 3).</summary>
    public static readonly TimeSpan Timeout = TimeSpan.FromSeconds(10);

    /// <inheritdoc />
    public async Task<IReadOnlyList<Location>> FindLocationsAsync(LocationQuery query, CancellationToken cancellationToken)
    {
        var uri = $"v1/search?name={Uri.EscapeDataString(query.Value)}&count={MAX_RESULTS}&language=de&format=json";
        GeocodingResponse? body;
        try
        {
            using var response = await httpClient.GetAsync(uri, cancellationToken);
            response.EnsureSuccessStatusCode();
            body = await response.Content.ReadFromJsonAsync<GeocodingResponse>(cancellationToken);
        }
        catch (OperationCanceledException ex) when (!cancellationToken.IsCancellationRequested)
        {
            throw new WeatherProviderUnavailableException("Geocoding timed out.", ex);
        }
        catch (Exception ex) when (ex is HttpRequestException or JsonException)
        {
            throw new WeatherProviderUnavailableException("Geocoding failed.", ex);
        }

        if (body?.Results is not { Count: > 0 })
        {
            return [];
        }

        var locations = new List<Location>(body.Results.Count);
        foreach (var entry in body.Results)
        {
            if (entry.Latitude is null || entry.Longitude is null)
            {
                logger.LogWarning("Skipping geocoding result with missing coordinates.");
                continue;
            }

            if (string.IsNullOrWhiteSpace(entry.Name) || string.IsNullOrWhiteSpace(entry.Country))
            {
                logger.LogWarning("Skipping geocoding result with missing name or country.");
                continue;
            }

            try
            {
                locations.Add(new Location(entry.Name, entry.Admin1, entry.Country, entry.Latitude.Value, entry.Longitude.Value, entry.TimeZone));
            }
            catch (ArgumentException ex)
            {
                logger.LogWarning(ex, "Skipping geocoding result that failed Location validation.");
            }
        }

        return locations;
    }

    private sealed record GeocodingResponse
    {
        [JsonPropertyName("results")]
        public List<GeocodingResult>? Results { get; init; }
    }

    private sealed record GeocodingResult
    {
        [JsonPropertyName("name")]
        public string? Name { get; init; }

        [JsonPropertyName("admin1")]
        public string? Admin1 { get; init; }

        [JsonPropertyName("country")]
        public string? Country { get; init; }

        [JsonPropertyName("latitude")]
        public double? Latitude { get; init; }

        [JsonPropertyName("longitude")]
        public double? Longitude { get; init; }

        [JsonPropertyName("timezone")]
        public string? TimeZone { get; init; }
    }
}
