using BlazorMAS.Application.Locations;
using BlazorMAS.Domain.Locations;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace BlazorMAS.Tests.Fakes
{
    public class FakeLocationSearchService : ILocationSearchService
    {
        public Task<IReadOnlyList<Location>> SearchLocationAsync(string? searchText, CancellationToken cancellationToken = default)
        {
            var tcs = new TaskCompletionSource<IReadOnlyList<Location>>();
            tcs.SetResult(new List<Location>());
            return tcs.Task;
        }
    }
}