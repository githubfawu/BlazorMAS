using BlazorMAS.Domain.Locations;
using Microsoft.Extensions.Logging;

namespace BlazorMAS.Application.Locations;

/// <summary>
/// Searches for locations by place name or postal code (UC-01).
/// </summary>
public sealed class LocationSearchService(
    ILocationProvider locationProvider,
    ILogger<LocationSearchService> logger) : ILocationSearchService
{
    /// <inheritdoc />
    public async Task<IReadOnlyList<Location>> SearchLocationAsync(string? searchText, CancellationToken cancellationToken = default)
    {
        var query = LocationQuery.Create(searchText);

        if (query is null)
        {
            logger.LogDebug("Search skipped: input too short (length {InputLength}).", searchText?.Length ?? 0);
            return [];
        }

        var locations = await locationProvider.FindLocationsAsync(query, cancellationToken);

        logger.LogInformation(
            "Location search completed: {ResultCount} result(s) for query of length {QueryLength}.",
            locations.Count,
            query.Value.Length);

        return locations;
    }
}
