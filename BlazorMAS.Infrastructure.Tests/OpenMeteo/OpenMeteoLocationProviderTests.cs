using BlazorMAS.Application.Locations;
using BlazorMAS.Domain.Exceptions;
using BlazorMAS.Domain.Locations;
using BlazorMAS.Infrastructure.OpenMeteo;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.Net;
using System.Net.Http;
using System.Text.Json;

namespace BlazorMAS.Infrastructure.Tests.OpenMeteo;

[TestClass]
[DoNotParallelize]
public sealed class OpenMeteoLocationProviderTests
{
    private FakeHttpMessageHandler _fakeHttpHandler = null!;
    private HttpClient _httpClient = null!;
    private ILogger<OpenMeteoLocationProvider> _logger = null!;
    private OpenMeteoLocationProvider _provider = null!;

    [TestInitialize]
    public void Setup()
    {
        _fakeHttpHandler = new FakeHttpMessageHandler();
        _httpClient = new HttpClient(_fakeHttpHandler);
        _httpClient.BaseAddress = new Uri("https://geocoding-api.open-meteo.com/");
        _logger = NullLogger<OpenMeteoLocationProvider>.Instance;
        _provider = new OpenMeteoLocationProvider(_httpClient, _logger);
    }

    [TestMethod]
    public async Task OpenMeteo_EC01c_WhenProviderUnavailable_ThrowsWeatherProviderUnavailableException()
    {
        // Arrange
        var query = LocationQuery.Create("TestLocation")!;
        _fakeHttpHandler.StatusCode = HttpStatusCode.InternalServerError;
        _fakeHttpHandler.ResponseContent = "Internal Server Error";

        // Act & Assert
        await Assert.ThrowsExactlyAsync<WeatherProviderUnavailableException>(
            () => _provider.FindLocationsAsync(query, CancellationToken.None));
    }

    [TestMethod]
    public async Task OpenMeteo_EC01d_WhenNamesAreAmbiguous_IncludesRegionAndCountry()
    {
        // Arrange
        var query = LocationQuery.Create("Frankfurt")!;
        var jsonResponse = "{\"results\":[{\"name\":\"Frankfurt\",\"admin1\":\"Hessen\",\"country\":\"Germany\",\"latitude\":50.1109,\"longitude\":8.6821,\"timezone\":\"Europe/Berlin\"},{\"name\":\"Frankfurt\",\"admin1\":\"Oder\",\"country\":\"Poland\",\"latitude\":52.3452,\"longitude\":14.5558,\"timezone\":\"Europe/Warsaw\"}]}";
        _fakeHttpHandler.StatusCode = HttpStatusCode.OK;
        _fakeHttpHandler.ResponseContent = jsonResponse;

        // Act
        var result = await _provider.FindLocationsAsync(query, CancellationToken.None);

        // Assert
        Assert.IsNotNull(result);
        Assert.HasCount(2, result);
        
        // Verify that both locations have different regions and countries
        Assert.AreEqual("Hessen", result[0].Region);
        Assert.AreEqual("Germany", result[0].Country);
        Assert.AreEqual("Oder", result[1].Region);
        Assert.AreEqual("Poland", result[1].Country);
    }
}

public sealed class FakeHttpMessageHandler : HttpMessageHandler
{
    public HttpStatusCode StatusCode { get; set; } = HttpStatusCode.OK;
    public string ResponseContent { get; set; } = "{\"results\":[]}";

    protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        var response = new HttpResponseMessage(StatusCode);
        response.Content = new StringContent(ResponseContent);
        return await Task.FromResult(response);
    }
}