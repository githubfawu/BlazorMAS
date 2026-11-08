using BlazorMAS.Domain.Locations;
using Microsoft.Extensions.Logging;

namespace BlazorMAS.Application.Locations;

/// <summary>Implements UC-01 SearchLocation on top of <see cref="ILocationProvider"/>.</summary>
public sealed class LocationSearchService(
    ILocationProvider locationProvider,
    ILogger<LocationSearchService> logger) : ILocationSearchService
{
    /// <inheritdoc />
    public async Task<IReadOnlyList<Location>> SearchLocationAsync(
        string? searchText,
        CancellationToken cancellationToken = default)
    {
        var query = LocationQuery.Create(searchText);
        if (query is null)
        {
            logger.LogDebug("Location search skipped: query too short");
            return [];
        }

        var locations = await locationProvider.FindLocationsAsync(query, cancellationToken);
        logger.LogInformation(
            "Location search with query length {QueryLength} returned {ResultCount} results",
            query.Value.Length,
            locations.Count);
        return locations;
    }
}
