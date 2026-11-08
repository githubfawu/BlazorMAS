using BlazorMAS.Domain.Locations;
using Microsoft.Extensions.Logging;

namespace BlazorMAS.Application.Locations;

public sealed class LocationSearchService(ILocationProvider locationProvider, ILogger<LocationSearchService> logger) : ILocationSearchService
{
    public async Task<IReadOnlyList<Location>> SearchLocationAsync(string? searchText, CancellationToken cancellationToken = default)
    {
        logger.LogDebug("Searching locations for text: {SearchTextLength} characters", searchText?.Length ?? 0);

        var query = LocationQuery.Create(searchText);
        
        // EC-01a: If query is null (too short or null/whitespace), return empty list without calling provider
        if (query == null)
        {
            logger.LogDebug("Query is null (too short or null/whitespace), returning empty list");
            return [];
        }

        var locations = await locationProvider.FindLocationsAsync(query, cancellationToken);
        
        logger.LogDebug("Found {LocationCount} locations", locations.Count);
        
        return locations;
    }
}