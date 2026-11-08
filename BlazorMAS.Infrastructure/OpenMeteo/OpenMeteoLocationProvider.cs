using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;
using BlazorMAS.Application.Locations;
using BlazorMAS.Domain.Exceptions;
using BlazorMAS.Domain.Locations;
using Microsoft.Extensions.Logging;

namespace BlazorMAS.Infrastructure.OpenMeteo;

/// <summary>Looks up Locations at the Open-Meteo geocoding API.</summary>
public sealed class OpenMeteoLocationProvider(HttpClient httpClient, ILogger<OpenMeteoLocationProvider> logger) : ILocationProvider
{
    public const string BASE_ADDRESS = "https://geocoding-api.open-meteo.com/";
    public const int MAX_RESULTS = 10;
    public static readonly TimeSpan Timeout = TimeSpan.FromSeconds(10);

    /// <inheritdoc />
    /// <exception cref="WeatherProviderUnavailableException">The provider is unreachable, times out or returns an error.</exception>
    public async Task<IReadOnlyList<Location>> FindLocationsAsync(LocationQuery query, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(query);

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

        if (body is null)
        {
            throw new WeatherProviderUnavailableException("Geocoding returned an empty response.");
        }

        return MapLocations(body.Results);
    }

    private List<Location> MapLocations(List<GeocodingResult?>? results)
    {
        var locations = new List<Location>();
        foreach (var result in results ?? [])
        {
            if (result is null)
            {
                continue;
            }

            try
            {
                locations.Add(new Location(
                    result.Name ?? string.Empty,
                    result.Region,
                    result.Country ?? string.Empty,
                    result.Latitude,
                    result.Longitude,
                    result.TimeZone));
            }
            catch (ArgumentException ex)
            {
                logger.LogWarning(ex, "Skipped an invalid geocoding result.");
            }
        }

        return locations;
    }

    private sealed record GeocodingResponse(
        [property: JsonPropertyName("results")] List<GeocodingResult?>? Results);

    private sealed record GeocodingResult(
        [property: JsonPropertyName("name")] string? Name,
        [property: JsonPropertyName("admin1")] string? Region,
        [property: JsonPropertyName("country")] string? Country,
        [property: JsonPropertyName("latitude")] double Latitude,
        [property: JsonPropertyName("longitude")] double Longitude,
        [property: JsonPropertyName("timezone")] string? TimeZone);
}
