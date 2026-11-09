using BlazorMAS.Domain.Locations;
using Microsoft.Extensions.Logging;

namespace BlazorMAS.Application.Locations;

public sealed class LocationSearchService(ILocationProvider locationProvider, ILogger<LocationSearchService> logger) : ILocationSearchService
{
    public async Task<IReadOnlyList<Location>> SearchLocationAsync(string? searchText, CancellationToken cancellationToken = default)
    {
        // TODO: EC-01a, EC-01b; decision 1, 6
        var query = LocationQuery.Create(searchText);
        
        if (query is null)
        {
            logger.LogInformation("Search text is too short or empty. Length: {Length}", searchText?.Length ?? 0);
            return Array.Empty<Location>();
        }
        
        logger.LogInformation("Searching for location with query length: {Length}", query.Value.Length);
        
        var results = await locationProvider.FindLocationsAsync(query, cancellationToken);
        
        logger.LogInformation("Found {Count} locations for query", results.Count);
        
        return results;
    }
}