using BlazorMAS.Domain.Locations;
using Microsoft.Extensions.Logging;

namespace BlazorMAS.Application.Locations;

/// <summary>
/// UC-01 SearchLocation: validates the user search text and delegates to the geocoding provider.
/// </summary>
/// <remarks>
/// The raw search text is never logged (privacy, decision 6) — only its length and the result count.
/// Provider exceptions, including <see cref="OperationCanceledException"/>, are not caught (decision 5).
/// </remarks>
public sealed class LocationSearchService(ILocationProvider locationProvider, ILogger<LocationSearchService> logger)
    : ILocationSearchService
{
    /// <summary>
    /// Searches locations for the given raw search text (UC-01).
    /// Returns an empty list without calling the provider when the text is too short (EC-01a),
    /// and an empty list when the provider finds no match (EC-01b).
    /// </summary>
    public async Task<IReadOnlyList<Location>> SearchLocationAsync(string? searchText, CancellationToken cancellationToken = default)
    {
        // EC-01a: an invalid or too-short query must not reach the provider.
        var query = LocationQuery.Create(searchText);
        if (query is null)
        {
            logger.LogInformation(
                "SearchLocation skipped: search text too short or empty (length {SearchTextLength}).",
                searchText?.Length ?? 0);
            return [];
        }

        var locations = await locationProvider.FindLocationsAsync(query, cancellationToken);

        // EC-01b: no match is an empty result; the "Kein Ort gefunden" hint is rendered in S02.
        logger.LogInformation(
            "SearchLocation finished: query length {QueryLength}, result count {ResultCount}.",
            query.Value.Length,
            locations.Count);

        return locations;
    }
}
