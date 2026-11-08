using System.Text.Json.Serialization;
using System.Net.Http.Json;
using System.Text.Json;
using BlazorMAS.Application.Locations;
using BlazorMAS.Domain.Locations;
using BlazorMAS.Domain.Exceptions;
using Microsoft.Extensions.Logging;

namespace BlazorMAS.Infrastructure.OpenMeteo;

public sealed class OpenMeteoLocationProvider(HttpClient httpClient, ILogger<OpenMeteoLocationProvider> logger) : ILocationProvider
{
    public const string BASE_ADDRESS = "https://geocoding-api.open-meteo.com/";
    public const int MAX_RESULTS = 10;
    public static readonly TimeSpan Timeout = TimeSpan.FromSeconds(10);

    public async Task<IReadOnlyList<Location>> FindLocationsAsync(LocationQuery query, CancellationToken cancellationToken)
    {
        if (query == null)
            throw new ArgumentNullException(nameof(query));

        var uri = $"v1/search?name={Uri.EscapeDataString(query.Value)}&count={MAX_RESULTS}&language=de&format=json";
        GeocodingResponse? body = null;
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

        if (body?.Results is null)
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
            catch (ArgumentException ex)
            {
                logger.LogWarning(ex, "Skipping invalid location result: {ResultName}", result.Name);
            }
        }

        return locations;
    }

    private sealed record GeocodingResponse(
        [property: JsonPropertyName("results")]
        IReadOnlyList<GeocodingResult>? Results
    );

    private sealed record GeocodingResult(
        [property: JsonPropertyName("name")]
        string Name,
        
        [property: JsonPropertyName("admin1")]
        string? Admin1,
        
        [property: JsonPropertyName("country")]
        string Country,
        
        [property: JsonPropertyName("latitude")]
        double Latitude,
        
        [property: JsonPropertyName("longitude")]
        double Longitude,
        
        [property: JsonPropertyName("timezone")]
        string? Timezone
    );
}