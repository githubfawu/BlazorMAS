using BlazorMAS.Application.Locations;
using BlazorMAS.Domain.Locations;

namespace BlazorMAS.Application.Tests.Fakes;

/// <summary>
/// In-memory <see cref="ILocationProvider"/> that records how often it was called and with which query,
/// and returns whatever <see cref="Results"/> the test puts into it.
/// </summary>
internal sealed class FakeLocationProvider : ILocationProvider
{
    /// <summary>Number of times the provider was called.</summary>
    public int CallCount { get; private set; }

    /// <summary>The queries the provider was called with, in order.</summary>
    public List<LocationQuery> Queries { get; } = [];

    /// <summary>The locations returned to the caller.</summary>
    public List<Location> Results { get; } = [];

    public Task<IReadOnlyList<Location>> FindLocationsAsync(LocationQuery query, CancellationToken cancellationToken)
    {
        CallCount++;
        Queries.Add(query);

        return Task.FromResult<IReadOnlyList<Location>>(Results);
    }
}
