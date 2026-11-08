using System.Net;
using System.Text;

namespace BlazorMAS.Infrastructure.Tests.Fakes;

public sealed class FakeHttpMessageHandler(Func<HttpRequestMessage, HttpResponseMessage> responder) : HttpMessageHandler
{
	public List<Uri?> RequestUris { get; } = [];

	public static FakeHttpMessageHandler WithJson(string json, HttpStatusCode status = HttpStatusCode.OK) =>
		new(_ => new HttpResponseMessage(status)
		{
			Content = new StringContent(json, Encoding.UTF8, "application/json")
		});

	public static FakeHttpMessageHandler WithStatus(HttpStatusCode status) =>
		new(_ => new HttpResponseMessage(status));

	public static FakeHttpMessageHandler Throwing(Exception exception) =>
		new(_ => throw exception);

	protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
	{
		RequestUris.Add(request.RequestUri);
		cancellationToken.ThrowIfCancellationRequested();

		return Task.FromResult(responder(request));
	}
}
