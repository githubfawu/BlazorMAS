using BlazorMAS.Domain.Locations;

namespace BlazorMAS.Application.Locations;

/// <summary>Looks up Locations at an external geocoding provider.</summary>
public interface ILocationProvider
{
    /// <summary>Finds Locations matching the query.</summary>
    /// <param name="query">The validated search text.</param>
    /// <param name="cancellationToken">Cancels the lookup.</param>
    /// <returns>The matching Locations; empty when nothing matches.</returns>
    Task<IReadOnlyList<Location>> FindLocationsAsync(LocationQuery query, CancellationToken cancellationToken);
}
