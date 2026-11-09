using System.Net;
using BlazorMAS.Domain.Exceptions;
using BlazorMAS.Domain.Locations;
using BlazorMAS.Infrastructure.OpenMeteo;
using Microsoft.Extensions.Logging.Abstractions;

namespace BlazorMAS.Infrastructure.Tests.OpenMeteo;

/// <summary>
/// Hand-written fake for <see cref="HttpMessageHandler"/> that returns a preconfigured
/// response or throws a preconfigured exception (EC-01c, EC-01d).
/// </summary>
internal sealed class FakeHttpMessageHandler : HttpMessageHandler
{
    /// <summary>Response to return when <see cref="ExceptionToThrow"/> is null.</summary>
    public HttpResponseMessage? Response { get; set; }

    /// <summary>Exception to throw from <see cref="SendAsync"/> instead of returning a response.</summary>
    public Exception? ExceptionToThrow { get; set; }

    /// <summary>The last request sent through the fake.</summary>
    public HttpRequestMessage? LastRequest { get; private set; }

    /// <inheritdoc />
    protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        LastRequest = request;

        if (ExceptionToThrow is not null)
        {
            throw ExceptionToThrow;
        }

        return Task.FromResult(Response ?? new HttpResponseMessage(HttpStatusCode.OK) { Content = new StringContent("{}") });
    }
}

[TestClass]
public sealed class OpenMeteoLocationProviderTests
{
    private FakeHttpMessageHandler _handler = null!;
    private HttpClient _httpClient = null!;
    private OpenMeteoLocationProvider _sut = null!;

    [TestInitialize]
    public void Setup()
    {
        _handler = new FakeHttpMessageHandler();
        _httpClient = new HttpClient(_handler)
        {
            BaseAddress = new Uri(OpenMeteoLocationProvider.BASE_ADDRESS)
        };
        _sut = new OpenMeteoLocationProvider(_httpClient, NullLogger<OpenMeteoLocationProvider>.Instance);
    }

    [TestCleanup]
    public void Cleanup()
    {
        _httpClient.Dispose();
    }

    // EC-01c: provider returns an error status — WeatherProviderUnavailableException.
    [TestMethod]
    public async Task LocationSearch_EC01c_WhenProviderUnavailable_ThrowsWeatherProviderUnavailableException()
    {
        // Arrange
        _handler.Response = new HttpResponseMessage(HttpStatusCode.InternalServerError)
        {
            Content = new StringContent("Internal Server Error")
        };
        var query = LocationQuery.Create("Frankfurt")!;

        // Act & Assert
        await Assert.ThrowsExactlyAsync<WeatherProviderUnavailableException>(
            () => _sut.FindLocationsAsync(query, CancellationToken.None));
    }

    // EC-01c: provider unreachable (network failure) — WeatherProviderUnavailableException.
    [TestMethod]
    public async Task LocationSearch_EC01c_WhenNetworkFails_ThrowsWeatherProviderUnavailableException()
    {
        // Arrange
        _handler.ExceptionToThrow = new HttpRequestException("Connection refused.");
        var query = LocationQuery.Create("Frankfurt")!;

        // Act & Assert
        await Assert.ThrowsExactlyAsync<WeatherProviderUnavailableException>(
            () => _sut.FindLocationsAsync(query, CancellationToken.None));
    }

    // EC-01d: same place name exists several times — region and country disambiguate.
    [TestMethod]
    public async Task LocationSearch_EC01d_WhenNamesAreAmbiguous_IncludesRegionAndCountry()
    {
        // Arrange
        const string json = """
            {
              "results": [
                { "name": "Frankfurt", "admin1": "Hessen", "country": "Deutschland", "latitude": 50.1109, "longitude": 8.6821, "timezone": "Europe/Berlin" },
                { "name": "Frankfurt", "admin1": "Oxford", "country": "Vereinigtes Königreich", "latitude": 51.8373, "longitude": -1.2076, "timezone": "Europe/London" }
              ]
            }
            """;
        _handler.Response = new HttpResponseMessage(HttpStatusCode.OK) { Content = new StringContent(json) };
        var query = LocationQuery.Create("Frankfurt")!;

        // Act
        var result = await _sut.FindLocationsAsync(query, CancellationToken.None);

        // Assert
        Assert.AreEqual(2, result.Count);
        Assert.AreEqual("Frankfurt", result[0].Name);
        Assert.AreEqual("Hessen", result[0].Region);
        Assert.AreEqual("Deutschland", result[0].Country);
        Assert.AreEqual("Frankfurt", result[1].Name);
        Assert.AreEqual("Oxford", result[1].Region);
        Assert.AreEqual("Vereinigtes Königreich", result[1].Country);
    }
}
