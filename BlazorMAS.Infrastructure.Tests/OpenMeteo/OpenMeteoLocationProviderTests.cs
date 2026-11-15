using System.Net;
using System.Net.Http;
using BlazorMAS.Domain.Exceptions;
using BlazorMAS.Domain.Locations;
using BlazorMAS.Infrastructure.OpenMeteo;
using BlazorMAS.Infrastructure.Tests.Fakes;
using Microsoft.Extensions.Logging.Abstractions;

namespace BlazorMAS.Infrastructure.Tests.OpenMeteo;

[TestClass]
public sealed class OpenMeteoLocationProviderTests
{
    private FakeHttpMessageHandler _handler = null!;
    private OpenMeteoLocationProvider _sut = null!;

    [TestInitialize]
    public void Setup()
    {
        _handler = new FakeHttpMessageHandler();
        _sut = CreateProvider();
    }

    private OpenMeteoLocationProvider CreateProvider()
    {
        var client = new HttpClient(_handler)
        {
            BaseAddress = new Uri(OpenMeteoLocationProvider.BASE_ADDRESS),
            Timeout = OpenMeteoLocationProvider.Timeout,
        };
        return new OpenMeteoLocationProvider(client, NullLogger<OpenMeteoLocationProvider>.Instance);
    }

    // EC-01c: Provider returns an error status — WeatherProviderUnavailableException is thrown.
    [TestMethod]
    public async Task LocationSearch_EC01c_WhenProviderUnavailable_ThrowsWeatherProviderUnavailableException()
    {
        // Arrange
        _handler.Response = new HttpResponseMessage(HttpStatusCode.InternalServerError);
        var query = LocationQuery.Create("Berlin")!;

        // Act & Assert
        await Assert.ThrowsExactlyAsync<WeatherProviderUnavailableException>(
            () => _sut.FindLocationsAsync(query, CancellationToken.None));
    }

    // EC-01c: Provider unreachable (network failure) — WeatherProviderUnavailableException is thrown.
    [TestMethod]
    public async Task LocationSearch_EC01c_WhenProviderUnreachable_ThrowsWeatherProviderUnavailableException()
    {
        // Arrange
        _handler.Failure = new HttpRequestException("Connection refused.");
        var query = LocationQuery.Create("Berlin")!;

        // Act & Assert
        await Assert.ThrowsExactlyAsync<WeatherProviderUnavailableException>(
            () => _sut.FindLocationsAsync(query, CancellationToken.None));
    }

    // EC-01d: Same place name exists several times — region and country are included to disambiguate.
    [TestMethod]
    public async Task LocationSearch_EC01d_WhenNamesAreAmbiguous_IncludesRegionAndCountry()
    {
        // Arrange
        const string json = """
            {
              "results": [
                { "name": "Frankfurt", "admin1": "Hessen", "country": "Germany", "latitude": 50.11, "longitude": 8.68, "timezone": "Europe/Berlin" },
                { "name": "Frankfurt", "admin1": "Main", "country": "USA", "latitude": 39.83, "longitude": -88.88, "timezone": "America/Chicago" }
              ]
            }
            """;
        _handler.Response = new HttpResponseMessage(HttpStatusCode.OK)
        {
            Content = new StringContent(json, System.Text.Encoding.UTF8, "application/json"),
        };
        var query = LocationQuery.Create("Frankfurt")!;

        // Act
        var result = await _sut.FindLocationsAsync(query, CancellationToken.None);

        // Assert
        Assert.AreEqual(2, result.Count);
        Assert.AreEqual("Frankfurt", result[0].Name);
        Assert.AreEqual("Hessen", result[0].Region);
        Assert.AreEqual("Germany", result[0].Country);
        Assert.AreEqual("Frankfurt", result[1].Name);
        Assert.AreEqual("Main", result[1].Region);
        Assert.AreEqual("USA", result[1].Country);
    }
}
