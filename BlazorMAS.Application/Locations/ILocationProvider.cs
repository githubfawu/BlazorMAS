using BlazorMAS.Domain.Locations;

namespace BlazorMAS.Application.Locations;

/// <summary>
/// Abstraction over the geocoding provider used to resolve a <see cref="LocationQuery"/>
/// to matching <see cref="Location"/>s (UC-01).
/// </summary>
public interface ILocationProvider
{
    /// <summary>
    /// Queries the geocoding provider for locations matching the given query.
    /// </summary>
    /// <param name="query">The validated search query.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The matching locations; an empty list when nothing matches (EC-01b).</returns>
    Task<IReadOnlyList<Location>> FindLocationsAsync(LocationQuery query, CancellationToken cancellationToken);
}
