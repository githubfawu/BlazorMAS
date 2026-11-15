using System.Net;
using System.Net.Http;

namespace BlazorMAS.Infrastructure.Tests.Fakes;

/// <summary>
/// Hand-written fake for <see cref="HttpMessageHandler"/> that returns a configurable
/// <see cref="Response"/> and records every request it receives. No real HTTP calls are made.
/// </summary>
internal sealed class FakeHttpMessageHandler : HttpMessageHandler
{
    /// <summary>Creates a fake that returns an empty <see cref="HttpStatusCode.OK"/> response.</summary>
    public FakeHttpMessageHandler()
        : this(new HttpResponseMessage(HttpStatusCode.OK))
    {
    }

    /// <summary>Creates a fake that returns the given <paramref name="response"/> for every request.</summary>
    /// <param name="response">The response returned for every request.</param>
    public FakeHttpMessageHandler(HttpResponseMessage response) => Response = response;

    /// <summary>The response returned for every request.</summary>
    public HttpResponseMessage Response { get; set; }

    /// <summary>
    /// When set, <see cref="SendAsync"/> throws this exception instead of returning
    /// <see cref="Response"/> (simulates an unreachable provider).
    /// </summary>
    public Exception? Failure { get; set; }

    /// <summary>All requests received by this handler, in order.</summary>
    public List<HttpRequestMessage> Requests { get; } = [];

    /// <inheritdoc />
    protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        Requests.Add(request);
        if (Failure is { } failure)
        {
            throw failure;
        }

        return Task.FromResult(Response);
    }
}
