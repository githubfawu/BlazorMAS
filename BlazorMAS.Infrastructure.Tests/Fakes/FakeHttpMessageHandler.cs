using System.Net;
using System.Text;

namespace BlazorMAS.Infrastructure.Tests.Fakes;

/// <summary>
/// Hand-written <see cref="HttpMessageHandler"/> that either returns a canned JSON response
/// or throws a configured exception, and records the URIs it was called with.
/// </summary>
internal sealed class FakeHttpMessageHandler : HttpMessageHandler
{
    /// <summary>Status code of the canned response (default 200 OK).</summary>
    public HttpStatusCode StatusCode { get; set; } = HttpStatusCode.OK;

    /// <summary>Body of the canned response.</summary>
    public string ResponseBody { get; set; } = "{}";

    /// <summary>When set, the handler throws this exception instead of responding.</summary>
    public Exception? ThrowException { get; set; }

    /// <summary>The absolute URIs the handler was called with, in order.</summary>
    public List<string> RequestedUris { get; } = [];

    protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        RequestedUris.Add(request.RequestUri!.ToString());

        if (ThrowException is not null)
        {
            return Task.FromException<HttpResponseMessage>(ThrowException);
        }

        return Task.FromResult(new HttpResponseMessage(StatusCode)
        {
            Content = new StringContent(ResponseBody, Encoding.UTF8, "application/json"),
        });
    }
}
