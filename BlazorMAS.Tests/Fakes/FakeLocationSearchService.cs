using BlazorMAS.Application.Locations;
using BlazorMAS.Domain.Locations;

namespace BlazorMAS.Tests.Fakes;

internal sealed class FakeLocationSearchService : ILocationSearchService
{
    public Task<IReadOnlyList<Location>> SearchLocationAsync(string? searchText, CancellationToken cancellationToken = default)
        => Task.FromResult<IReadOnlyList<Location>>([]);
}
