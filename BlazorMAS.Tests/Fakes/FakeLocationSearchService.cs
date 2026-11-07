using BlazorMAS.Application.Locations;
using BlazorMAS.Domain.Locations;

namespace BlazorMAS.Tests.Fakes;

/// <summary>
/// Hand-written <see cref="ILocationSearchService"/> needed by the <c>LocationSearch</c> child component.
/// The S09 tests trigger the selection directly via <c>OnLocationSelected</c>, so the search
/// itself only has to return whatever the test puts into <see cref="Results"/>.
/// </summary>
internal sealed class FakeLocationSearchService : ILocationSearchService
{
    /// <summary>The locations returned for any search text.</summary>
    public List<Location> Results { get; } = [];

    public Task<IReadOnlyList<Location>> SearchLocationAsync(string? searchText, CancellationToken cancellationToken)
        => Task.FromResult<IReadOnlyList<Location>>(Results);
}
