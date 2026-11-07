using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;
using BlazorMAS.Application.Locations;
using BlazorMAS.Domain.Exceptions;
using BlazorMAS.Domain.Locations;
using Microsoft.Extensions.Logging;

namespace BlazorMAS.Infrastructure.OpenMeteo;

/// <summary>
/// <see cref="ILocationProvider"/> implementation backed by the Open-Meteo geocoding API.
/// </summary>
public sealed class OpenMeteoLocationProvider(HttpClient httpClient, ILogger<OpenMeteoLocationProvider> logger) : ILocationProvider
{
    /// <summary>Base address of the Open-Meteo geocoding API (HTTPS only, decision 3).</summary>
    public const string BASE_ADDRESS = "https://geocoding-api.open-meteo.com/";

    /// <summary>Maximum number of results requested from the provider.</summary>
    public const int MAX_RESULTS = 10;

    /// <summary>HTTP timeout applied to the typed client (decision 3).</summary>
    public static readonly TimeSpan Timeout = TimeSpan.FromSeconds(10);

    /// <inheritdoc />
    public async Task<IReadOnlyList<Location>> FindLocationsAsync(LocationQuery query, CancellationToken cancellationToken)
    {
        // SECURITY: review required — user free text is URL-encoded before leaving the system.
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
            // EC-01c: provider timeout (caller cancellation propagates unchanged).
            throw new WeatherProviderUnavailableException("Geocoding timed out.", ex);
        }
        catch (Exception ex) when (ex is HttpRequestException or JsonException)
        {
            // EC-01c: provider unreachable or returned an error / invalid response.
            throw new WeatherProviderUnavailableException("Geocoding failed.", ex);
        }

        // EC-01b: the provider omits "results" when nothing matches — empty list, no throw.
        if (body?.Results is not { Count: > 0 })
        {
            return [];
        }

        return MapResults(body.Results);
    }

    /// <summary>
    /// Maps geocoding results to <see cref="Location"/> values, skipping entries that fail validation (decision 2).
    /// </summary>
    private List<Location> MapResults(IReadOnlyList<GeocodingResult> results)
    {
        var locations = new List<Location>(results.Count);
        for (var index = 0; index < results.Count; index++)
        {
            var result = results[index];
            try
            {
                // EC-01d: region and country are carried so duplicate names stay distinguishable.
                // Location's constructor validates name/country/coordinates (decision 2).
                locations.Add(new Location(
                    result.Name ?? string.Empty,
                    result.Admin1,
                    result.Country ?? string.Empty,
                    result.Latitude,
                    result.Longitude,
                    result.TimeZone));
            }
            catch (ArgumentException)
            {
                // Decision 2: skip entries failing Location validation; never log the search text.
                logger.LogWarning(
                    "Skipping geocoding result at index {Index}: incomplete or invalid location data.",
                    index);
            }
        }

        return locations;
    }

    private sealed record GeocodingResponse(
        [property: JsonPropertyName("results")] IReadOnlyList<GeocodingResult>? Results);

    private sealed record GeocodingResult(
        [property: JsonPropertyName("name")] string? Name,
        [property: JsonPropertyName("admin1")] string? Admin1,
        [property: JsonPropertyName("country")] string? Country,
        [property: JsonPropertyName("latitude")] double Latitude,
        [property: JsonPropertyName("longitude")] double Longitude,
        [property: JsonPropertyName("timezone")] string? TimeZone);
}
