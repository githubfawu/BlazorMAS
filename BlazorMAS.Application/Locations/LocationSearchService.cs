using BlazorMAS.Domain.Locations;
using Microsoft.Extensions.Logging;

namespace BlazorMAS.Application.Locations;

/// <summary>
/// Use case UC-01: search locations by place name or postal code.
/// Validates the raw search text via <see cref="LocationQuery.Create"/> and delegates
/// the lookup to the <see cref="ILocationProvider"/>.
/// </summary>
public sealed class LocationSearchService(ILocationProvider locationProvider, ILogger<LocationSearchService> logger) : ILocationSearchService
{
    /// <inheritdoc />
    public async Task<IReadOnlyList<Location>> SearchLocationAsync(string? searchText, CancellationToken cancellationToken = default)
    {
        var query = LocationQuery.Create(searchText);
        if (query is null)
        {
            // EC-01a: query shorter than MIN_LENGTH — no provider call, no result list.
            logger.LogDebug("Location search skipped: query shorter than {MinLength} characters.", LocationQuery.MIN_LENGTH);
            return [];
        }

        // Decision 5: provider exceptions (incl. OperationCanceledException) are not caught here.
        var locations = await locationProvider.FindLocationsAsync(query, cancellationToken);

        // Decision 6: never log the raw search text — only its length and the result count.
        logger.LogInformation(
            "Location search for query of length {QueryLength} returned {ResultCount} location(s).",
            query.Value.Length,
            locations.Count);

        // EC-01b: the provider returns an empty list when nothing matches.
        return locations;
    }
}
