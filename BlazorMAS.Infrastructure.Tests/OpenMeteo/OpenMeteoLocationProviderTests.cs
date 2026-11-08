using System.Net;
using BlazorMAS.Domain.Exceptions;
using BlazorMAS.Domain.Locations;
using BlazorMAS.Infrastructure.OpenMeteo;
using BlazorMAS.Infrastructure.Tests.Fakes;
using Microsoft.Extensions.Logging.Abstractions;

namespace BlazorMAS.Infrastructure.Tests.OpenMeteo;

[TestClass]
public sealed class OpenMeteoLocationProviderTests
{
	private const string TWO_FRANKFURTS_JSON = """
		{"results":[
			{"name":"Frankfurt am Main","admin1":"Hessen","country":"Deutschland","latitude":50.11,"longitude":8.68,"timezone":"Europe/Berlin"},
			{"name":"Frankfurt (Oder)","admin1":"Brandenburg","country":"Deutschland","latitude":52.34,"longitude":14.55,"timezone":"Europe/Berlin"},
			{"name":"Frankfurt","admin1":"Kentucky","country":"USA","latitude":38.2,"longitude":-84.87,"timezone":"America/New_York"}
		]}
		""";

	private static OpenMeteoLocationProvider CreateProvider(FakeHttpMessageHandler handler) =>
		new(
			new HttpClient(handler) { BaseAddress = new Uri(OpenMeteoLocationProvider.BASE_ADDRESS) },
			NullLogger<OpenMeteoLocationProvider>.Instance);

	// EC-01c: Provider returns an error status
	[TestMethod]
	public async Task LocationSearch_EC01c_WhenProviderUnavailable_ThrowsWeatherProviderUnavailableException()
	{
		// Arrange
		var provider = CreateProvider(FakeHttpMessageHandler.WithStatus(HttpStatusCode.InternalServerError));
		var query = LocationQuery.Create("Berlin")!;

		// Act & Assert
		await Assert.ThrowsExactlyAsync<WeatherProviderUnavailableException>(
			() => provider.FindLocationsAsync(query, CancellationToken.None));
	}

	// EC-01c: Provider unreachable
	[TestMethod]
	public async Task LocationSearch_EC01c_WhenProviderUnreachable_ThrowsWeatherProviderUnavailableException()
	{
		// Arrange
		var provider = CreateProvider(FakeHttpMessageHandler.Throwing(new HttpRequestException("unreachable")));
		var query = LocationQuery.Create("Berlin")!;

		// Act & Assert
		await Assert.ThrowsExactlyAsync<WeatherProviderUnavailableException>(
			() => provider.FindLocationsAsync(query, CancellationToken.None));
	}

	// EC-01c: Timeout (not caused by the caller's token)
	[TestMethod]
	public async Task LocationSearch_EC01c_WhenRequestTimesOut_ThrowsWeatherProviderUnavailableException()
	{
		// Arrange
		var provider = CreateProvider(FakeHttpMessageHandler.Throwing(new TaskCanceledException("timeout")));
		var query = LocationQuery.Create("Berlin")!;

		// Act & Assert
		await Assert.ThrowsExactlyAsync<WeatherProviderUnavailableException>(
			() => provider.FindLocationsAsync(query, CancellationToken.None));
	}

	// EC-01c: Invalid JSON body
	[TestMethod]
	public async Task LocationSearch_EC01c_WhenResponseIsNotJson_ThrowsWeatherProviderUnavailableException()
	{
		// Arrange
		var provider = CreateProvider(FakeHttpMessageHandler.WithJson("not json"));
		var query = LocationQuery.Create("Berlin")!;

		// Act & Assert
		await Assert.ThrowsExactlyAsync<WeatherProviderUnavailableException>(
			() => provider.FindLocationsAsync(query, CancellationToken.None));
	}

	// Caller cancellation must not be mapped to a provider failure
	[TestMethod]
	public async Task LocationSearch_EC01c_WhenCallerCancels_ThrowsOperationCanceledException()
	{
		// Arrange
		var provider = CreateProvider(FakeHttpMessageHandler.WithJson("{}"));
		var query = LocationQuery.Create("Berlin")!;
		using var cts = new CancellationTokenSource();
		await cts.CancelAsync();

		// Act & Assert
		await Assert.ThrowsAsync<OperationCanceledException>(
			() => provider.FindLocationsAsync(query, cts.Token));
	}

	// EC-01d: Ambiguous names keep region and country
	[TestMethod]
	public async Task LocationSearch_EC01d_WhenNamesAreAmbiguous_IncludesRegionAndCountry()
	{
		// Arrange
		var provider = CreateProvider(FakeHttpMessageHandler.WithJson(TWO_FRANKFURTS_JSON));
		var query = LocationQuery.Create("Frankfurt")!;

		// Act
		var result = await provider.FindLocationsAsync(query, CancellationToken.None);

		// Assert
		Assert.HasCount(3, result);
		Assert.AreEqual("Hessen", result[0].Region);
		Assert.AreEqual("Deutschland", result[0].Country);
		Assert.AreEqual("Brandenburg", result[1].Region);
		Assert.AreEqual("Kentucky", result[2].Region);
		Assert.AreEqual("USA", result[2].Country);
	}

	// EC-01b: Missing results array maps to an empty list
	[TestMethod]
	public async Task LocationSearch_EC01b_WhenNoResultsProperty_ReturnsEmptyList()
	{
		// Arrange
		var provider = CreateProvider(FakeHttpMessageHandler.WithJson("{}"));
		var query = LocationQuery.Create("Zzzzzz")!;

		// Act
		var result = await provider.FindLocationsAsync(query, CancellationToken.None);

		// Assert
		Assert.IsEmpty(result);
	}

	// Decision 2: invalid entries are skipped
	[TestMethod]
	public async Task LocationSearch_UC01_WhenEntryIsInvalid_SkipsEntry()
	{
		// Arrange
		const string json = """
			{"results":[
				{"name":"","country":"Deutschland","latitude":50,"longitude":8},
				{"name":"Berlin","admin1":"Berlin","country":"Deutschland","latitude":52.52,"longitude":13.41,"timezone":"Europe/Berlin"}
			]}
			""";
		var provider = CreateProvider(FakeHttpMessageHandler.WithJson(json));
		var query = LocationQuery.Create("Berlin")!;

		// Act
		var result = await provider.FindLocationsAsync(query, CancellationToken.None);

		// Assert
		Assert.HasCount(1, result);
		Assert.AreEqual("Berlin", result[0].Name);
	}

	// UC-01: Search text is URL-encoded in the request
	[TestMethod]
	public async Task LocationSearch_UC01_WhenQueryHasSpecialCharacters_UrlEncodesQuery()
	{
		// Arrange
		var handler = FakeHttpMessageHandler.WithJson("{}");
		var provider = CreateProvider(handler);
		var query = LocationQuery.Create("a&b=c d")!;

		// Act
		await provider.FindLocationsAsync(query, CancellationToken.None);

		// Assert
		Assert.HasCount(1, handler.RequestUris);
		Assert.Contains("name=a%26b%3Dc%20d&", handler.RequestUris[0]!.AbsoluteUri);
	}
}
