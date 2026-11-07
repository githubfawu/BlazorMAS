using System.Net;
using System.Net.Http.Json;
using BlazorMAS.Domain.Exceptions;
using BlazorMAS.Domain.Locations;
using BlazorMAS.Infrastructure.OpenMeteo;
using BlazorMAS.Infrastructure.Tests.Fakes;
using Microsoft.Extensions.Logging.Abstractions;

namespace BlazorMAS.Infrastructure.Tests.OpenMeteo;

/// <summary>
/// EC-01c / EC-01d of UC-01 SearchLocation against <see cref="OpenMeteoLocationProvider"/>,
/// using a hand-written <see cref="FakeHttpMessageHandler"/> instead of a real HTTP call (decision 8).
/// </summary>
[TestClass]
public sealed class OpenMeteoLocationProviderTests
{
    private FakeHttpMessageHandler _handler = null!;
    private HttpClient _httpClient = null!;
    private OpenMeteoLocationProvider _provider = null!;

    [TestInitialize]
    public void Setup()
    {
        _handler = new FakeHttpMessageHandler();
        _httpClient = new HttpClient(_handler)
        {
            BaseAddress = new Uri(OpenMeteoLocationProvider.BASE_ADDRESS),
        };
        _provider = new OpenMeteoLocationProvider(_httpClient, NullLogger<OpenMeteoLocationProvider>.Instance);
    }

    [TestCleanup]
    public void Cleanup() => _httpClient.Dispose();

    // EC-01c: the provider answers with a server error → WeatherProviderUnavailableException.
    [TestMethod]
    public async Task LocationSearch_EC01c_WhenProviderUnavailable_ThrowsWeatherProviderUnavailableException()
    {
        // Arrange
        _handler.StatusCode = HttpStatusCode.InternalServerError;
        var query = LocationQuery.Create("Berlin")!;

        // Act & Assert
        var exception = await Assert.ThrowsExactlyAsync<WeatherProviderUnavailableException>(
            () => _provider.FindLocationsAsync(query, CancellationToken.None));
        Assert.IsInstanceOfType(exception.InnerException, typeof(HttpRequestException));
    }

    // EC-01c: the provider is unreachable (transport failure) → WeatherProviderUnavailableException.
    [TestMethod]
    public async Task LocationSearch_EC01c_WhenProviderThrowsHttpRequestException_ThrowsWeatherProviderUnavailableException()
    {
        // Arrange
        _handler.ThrowException = new HttpRequestException("Connection refused");
        var query = LocationQuery.Create("Berlin")!;

        // Act & Assert
        var exception = await Assert.ThrowsExactlyAsync<WeatherProviderUnavailableException>(
            () => _provider.FindLocationsAsync(query, CancellationToken.None));
        Assert.IsInstanceOfType(exception.InnerException, typeof(HttpRequestException));
    }

    // EC-01c: the provider times out (HttpClient throws TaskCanceledException although the
    // caller's token is not cancelled) → WeatherProviderUnavailableException.
    [TestMethod]
    public async Task LocationSearch_EC01c_WhenProviderTimesOut_ThrowsWeatherProviderUnavailableException()
    {
        // Arrange — a timeout surfaces as OperationCanceledException with a TimeoutException inner.
        _handler.ThrowException = new TaskCanceledException("timeout", new TimeoutException());
        var query = LocationQuery.Create("Berlin")!;

        // Act & Assert
        var exception = await Assert.ThrowsExactlyAsync<WeatherProviderUnavailableException>(
            () => _provider.FindLocationsAsync(query, CancellationToken.None));
        Assert.IsInstanceOfType(exception.InnerException, typeof(TaskCanceledException));
    }

    // EC-01d: the same place name exists several times → region and country are carried for disambiguation.
    [TestMethod]
    public async Task LocationSearch_EC01d_WhenNamesAreAmbiguous_IncludesRegionAndCountry()
    {
        // Arrange — two "Frankfurt" entries with different admin1/country (decision 8).
        _handler.ResponseBody = /*lang=json,strict*/ """
            {
              "results": [
                { "name": "Frankfurt", "admin1": "Hessen", "country": "Deutschland", "latitude": 50.11667, "longitude": 8.68333, "timezone": "Europe/Berlin" },
                { "name": "Frankfurt", "admin1": "Brandenburg", "country": "Deutschland", "latitude": 52.34855, "longitude": 14.55114, "timezone": "Europe/Berlin" }
              ]
            }
            """;
        var query = LocationQuery.Create("Frankfurt")!;

        // Act
        var result = await _provider.FindLocationsAsync(query, CancellationToken.None);

        // Assert
        Assert.HasCount(2, result);
        Assert.AreEqual("Frankfurt", result[0].Name);
        Assert.AreEqual("Hessen", result[0].Region);
        Assert.AreEqual("Deutschland", result[0].Country);
        Assert.AreEqual("Frankfurt", result[1].Name);
        Assert.AreEqual("Brandenburg", result[1].Region);
        Assert.AreEqual("Deutschland", result[1].Country);
    }
}
