using BlazorMAS.Application.Locations;
using BlazorMAS.Domain.Locations;

namespace BlazorMAS.Application.Tests.Fakes;

internal sealed class FakeLocationProvider : ILocationProvider
{
    public IReadOnlyList<Location> Result { get; set; } = [];

    public int CallCount { get; private set; }

    public LocationQuery? LastQuery { get; private set; }

    public Task<IReadOnlyList<Location>> FindLocationsAsync(LocationQuery query, CancellationToken cancellationToken)
    {
        CallCount++;
        LastQuery = query;
        return Task.FromResult(Result);
    }
}
