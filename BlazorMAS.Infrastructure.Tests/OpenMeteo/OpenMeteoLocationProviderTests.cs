using System.Net;
using System.Text;
using BlazorMAS.Application.Locations;
using BlazorMAS.Domain.Exceptions;
using BlazorMAS.Domain.Locations;
using BlazorMAS.Infrastructure.OpenMeteo;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace BlazorMAS.Infrastructure.Tests.OpenMeteo;

[TestClass]
public sealed class OpenMeteoLocationProviderTests
{
    private readonly ILogger<OpenMeteoLocationProvider> _logger = NullLogger<OpenMeteoLocationProvider>.Instance;

    [TestMethod]
    public async Task LocationSearch_EC01c_WhenProviderUnavailable_ThrowsWeatherProviderUnavailableException()
    {
        // Arrange
        var handler = new FakeHttpMessageHandler(HttpStatusCode.InternalServerError);
        var httpClient = new HttpClient(handler)
        {
            BaseAddress = new Uri(OpenMeteoLocationProvider.BASE_ADDRESS)
        };
        var provider = new OpenMeteoLocationProvider(httpClient, _logger);

        var query = LocationQuery.Create("Berlin")!;

        // Act & Assert
        await Assert.ThrowsExceptionAsync<WeatherProviderUnavailableException>(
            () => provider.FindLocationsAsync(query, CancellationToken.None));
    }

    [TestMethod]
    public async Task LocationSearch_EC01d_WhenNamesAreAmbiguous_IncludesRegionAndCountry()
    {
        // Arrange
        var json = """
            {
                "results": [
                    {
                        "name": "Frankfurt",
                        "admin1": "Hesse",
                        "country": "Germany",
                        "latitude": 50.112,
                        "longitude": 8.684,
                        "timezone": "Europe/Berlin"
                    },
                    {
                        "name": "Frankfurt",
                        "admin1": "Ohio",
                        "country": "United States",
                        "latitude": 39.7817,
                        "longitude": -84.0378,
                        "timezone": "America/New_York"
                    }
                ]
            }
            """;
        
        var handler = new FakeHttpMessageHandler(json);
        var httpClient = new HttpClient(handler)
        {
            BaseAddress = new Uri(OpenMeteoLocationProvider.BASE_ADDRESS)
        };
        var provider = new OpenMeteoLocationProvider(httpClient, _logger);

        var query = LocationQuery.Create("Frankfurt")!;

        // Act
        var result = await provider.FindLocationsAsync(query, CancellationToken.None);

        // Assert
        Assert.AreEqual(2, result.Count);
        Assert.AreEqual("Frankfurt", result[0].Name);
        Assert.AreEqual("Hesse", result[0].Region);
        Assert.AreEqual("Germany", result[0].Country);
        Assert.AreEqual("Frankfurt", result[1].Name);
        Assert.AreEqual("Ohio", result[1].Region);
        Assert.AreEqual("United States", result[1].Country);
    }
}

/// <summary>
/// A fake HTTP message handler for testing purposes.
/// </summary>
public class FakeHttpMessageHandler : HttpMessageHandler
{
    private readonly HttpStatusCode _statusCode;
    private readonly string _responseBody;

    public FakeHttpMessageHandler(HttpStatusCode statusCode)
    {
        _statusCode = statusCode;
        _responseBody = string.Empty;
    }

    public FakeHttpMessageHandler(string responseBody)
    {
        _statusCode = HttpStatusCode.OK;
        _responseBody = responseBody;
    }

    protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        var response = new HttpResponseMessage(_statusCode)
        {
            Content = new StringContent(_responseBody, Encoding.UTF8, "application/json")
        };

        return response;
    }
}