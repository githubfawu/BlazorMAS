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
    /// <summary>The HTTPS base address of the Open-Meteo geocoding API.</summary>
    public const string BASE_ADDRESS = "https://geocoding-api.open-meteo.com/";

    /// <summary>The maximum number of results requested from the provider.</summary>
    public const int MAX_RESULTS = 10;

    /// <summary>The request timeout applied to the typed client.</summary>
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

        return body?.Results is { } results ? MapResults(results) : [];
    }

    private IReadOnlyList<Location> MapResults(List<GeocodingResult> results)
    {
        var locations = new List<Location>(results.Count);
        foreach (var result in results)
        {
            if (TryCreateLocation(result) is { } location)
            {
                locations.Add(location);
            }
        }

        return locations;
    }

    private Location? TryCreateLocation(GeocodingResult result)
    {
        if (result.Latitude is not { } latitude || result.Longitude is not { } longitude)
        {
            logger.LogWarning("Skipping geocoding result '{Name}' with missing coordinates.", result.Name);
            return null;
        }

        try
        {
            // Null/whitespace values are rejected by the Location ctor (ArgumentException),
            // which is caught below and logged; the entry is then skipped.
            return new Location(result.Name!, result.Admin1, result.Country!, latitude, longitude, result.TimeZone);
        }
        catch (ArgumentException ex)
        {
            logger.LogWarning(ex, "Skipping geocoding result '{Name}' that failed validation.", result.Name);
            return null;
        }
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
