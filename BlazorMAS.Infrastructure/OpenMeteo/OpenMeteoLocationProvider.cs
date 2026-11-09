using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;
using BlazorMAS.Application.Locations;
using BlazorMAS.Domain.Exceptions;
using BlazorMAS.Domain.Locations;
using Microsoft.Extensions.Logging;

namespace BlazorMAS.Infrastructure.OpenMeteo;

public sealed class OpenMeteoLocationProvider(HttpClient httpClient, ILogger<OpenMeteoLocationProvider> logger) : ILocationProvider
{
    public const string BASE_ADDRESS = "https://geocoding-api.open-meteo.com/";
    public const int MAX_RESULTS = 10;
    public static readonly TimeSpan Timeout = TimeSpan.FromSeconds(10);

    private const string API_VERSION = "v1";
    private const string SEARCH_ENDPOINT = "search";

    public async Task<IReadOnlyList<Location>> FindLocationsAsync(LocationQuery query, CancellationToken cancellationToken)
    {
        if (query is null)
        {
            throw new ArgumentNullException(nameof(query));
        }

        var uri = $"{API_VERSION}/{SEARCH_ENDPOINT}?name={Uri.EscapeDataString(query.Value)}&count={MAX_RESULTS}&language=de&format=json";

        try
        {
            using var response = await httpClient.GetAsync(uri, cancellationToken);
            response.EnsureSuccessStatusCode();

            var body = await response.Content.ReadFromJsonAsync<GeocodingResponse>(cancellationToken);

            if (body?.Results is null || body.Results.Length == 0)
            {
                return Array.Empty<Location>();
            }

            var locations = new List<Location>();

            foreach (var result in body.Results)
            {
                try
                {
                    var location = new Location(
                        name: result.Name,
                        region: result.Admin1,
                        country: result.Country,
                        latitude: result.Latitude,
                        longitude: result.Longitude,
                        timeZone: result.Timezone
                    );

                    locations.Add(location);
                }
                catch (Exception ex)
                {
                    logger.LogWarning(ex, "Failed to create Location from geocoding result. Skipping this result.");
                }
            }

            return locations.AsReadOnly();
        }
        catch (OperationCanceledException ex) when (!cancellationToken.IsCancellationRequested)
        {
            throw new WeatherProviderUnavailableException("Geocoding timed out.", ex);
        }
        catch (Exception ex) when (ex is HttpRequestException or JsonException)
        {
            throw new WeatherProviderUnavailableException("Geocoding failed.", ex);
        }
    }

    private sealed class GeocodingResponse
    {
        [JsonPropertyName("results")]
        public GeocodingResult[] Results { get; set; } = Array.Empty<GeocodingResult>();
    }

    private sealed class GeocodingResult
    {
        [JsonPropertyName("name")]
        public string Name { get; set; } = string.Empty;

        [JsonPropertyName("admin1")]
        public string? Admin1 { get; set; }

        [JsonPropertyName("country")]
        public string Country { get; set; } = string.Empty;

        [JsonPropertyName("latitude")]
        public double Latitude { get; set; }

        [JsonPropertyName("longitude")]
        public double Longitude { get; set; }

        [JsonPropertyName("timezone")]
        public string? Timezone { get; set; }
    }
}