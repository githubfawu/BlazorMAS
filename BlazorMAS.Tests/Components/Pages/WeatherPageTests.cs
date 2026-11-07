using BlazorMAS.Application.Locations;
using BlazorMAS.Application.WeatherForecasts;
using BlazorMAS.Components.Pages;
using BlazorMAS.Components.Weather;
using BlazorMAS.Domain.Exceptions;
using BlazorMAS.Domain.Locations;
using BlazorMAS.Domain.WeatherForecasts;
using BlazorMAS.Tests.Fakes;
using Bunit;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;

namespace BlazorMAS.Tests.Components.Pages;

/// <summary>
/// UC-03 ChangeLocation and its edge cases EC-03a / EC-03b against the <see cref="Weather"/> page (bUnit).
/// Selections are triggered through the <see cref="LocationSearch"/> child's <c>OnLocationSelected</c>
/// callback (S09 decision 6); the fake forecast service keeps one <see cref="TaskCompletionSource{TResult}"/>
/// per Location so the test controls the order in which loads complete.
/// </summary>
[TestClass]
public sealed class WeatherPageTests : BunitContext
{
    // Mirrors the German error text the page shows when the provider is unavailable (S08 decision 1).
    private const string ERROR_MESSAGE =
        "Die Wetterdaten sind derzeit nicht verfügbar. Bitte versuchen Sie es später erneut.";

    private static readonly Location Berlin = new("Berlin", "Berlin", "Deutschland", 52.52, 13.405, "Europe/Berlin");
    private static readonly Location Potsdam = new("Potsdam", "Brandenburg", "Deutschland", 52.3906, 13.0645, "Europe/Berlin");

    private FakeWeatherForecastService _forecastService = null!;
    private IRenderedComponent<Weather> _page = null!;

    [TestInitialize]
    public void Setup()
    {
        _forecastService = new FakeWeatherForecastService();
        Services.AddSingleton<ILocationSearchService>(new FakeLocationSearchService());
        Services.AddSingleton<IWeatherForecastService>(_forecastService);
        Services.AddSingleton<ILogger<Weather>>(NullLogger<Weather>.Instance);
        Services.AddSingleton<ILogger<LocationSearch>>(NullLogger<LocationSearch>.Instance);

        _page = Render<Weather>();
    }

    // UC-03: selecting a different location replaces the displayed forecast with the new location's data.
    [TestMethod]
    public async Task WeatherForecast_UC03_WhenLocationChanged_LoadsForecastOfNewLocation()
    {
        // Arrange — precondition: the Berlin forecast is displayed.
        var berlinCompletion = _forecastService.Script(Berlin);
        var berlinLoad = SelectLocationAsync(Berlin);
        berlinCompletion.SetResult(CreateForecast(Berlin, currentCelsius: 21, minCelsius: 9));
        await berlinLoad;
        WaitForHeading("Berlin, Berlin, Deutschland");

        // Act — the user selects Potsdam instead (UC-03 steps 1-2).
        var potsdamCompletion = _forecastService.Script(Potsdam);
        var potsdamLoad = SelectLocationAsync(Potsdam);
        potsdamCompletion.SetResult(CreateForecast(Potsdam, currentCelsius: 5, minCelsius: -2));
        await potsdamLoad;

        // Assert — only the newly selected location's data is shown.
        WaitForHeading("Potsdam, Brandenburg, Deutschland");
        CollectionAssert.AreEqual(new List<Location> { Berlin, Potsdam }, _forecastService.RequestedLocations);
        Assert.Contains("Aktuell 5", _page.Markup);
        Assert.DoesNotContain("Berlin", _page.Markup);
    }

    // EC-03a: a response of an already superseded selection is discarded — the latest selection wins.
    [TestMethod]
    public async Task WeatherForecast_EC03a_WhenSuperseded_DiscardsStaleResponse()
    {
        // Arrange — both selections are started before either load completes (decision 6).
        var berlinCompletion = _forecastService.Script(Berlin);
        var potsdamCompletion = _forecastService.Script(Potsdam);
        var berlinLoad = SelectLocationAsync(Berlin);
        var potsdamLoad = SelectLocationAsync(Potsdam);

        // Act — the newer selection (Potsdam) completes first, then the stale Berlin response arrives.
        potsdamCompletion.SetResult(CreateForecast(Potsdam, currentCelsius: 5, minCelsius: -2));
        await potsdamLoad;
        berlinCompletion.SetResult(CreateForecast(Berlin, currentCelsius: 21, minCelsius: 9));
        await berlinLoad;

        // Assert — the stale response did not overwrite the latest selection.
        WaitForHeading("Potsdam, Brandenburg, Deutschland");
        Assert.Contains("Aktuell 5", _page.Markup);
        Assert.DoesNotContain("Berlin", _page.Markup);
    }

    // EC-03b: loading the new location fails — the error is shown and the previous data stays.
    [TestMethod]
    public async Task WeatherForecast_EC03b_WhenLoadFails_ShowsErrorAndKeepsPreviousData()
    {
        // Arrange — precondition: the Berlin forecast is displayed.
        var berlinCompletion = _forecastService.Script(Berlin);
        var berlinLoad = SelectLocationAsync(Berlin);
        berlinCompletion.SetResult(CreateForecast(Berlin, currentCelsius: 21, minCelsius: 9));
        await berlinLoad;
        WaitForHeading("Berlin, Berlin, Deutschland");

        // Act — the load for the newly selected Potsdam fails.
        var potsdamCompletion = _forecastService.Script(Potsdam);
        var potsdamLoad = SelectLocationAsync(Potsdam);
        potsdamCompletion.SetException(new WeatherProviderUnavailableException("The weather provider is unavailable."));
        await potsdamLoad;

        // Assert — error shown above the still visible previous data (decision 4); heading stays consistent (decision 3).
        _page.WaitForState(() => _page.FindAll("[role=alert]").Count > 0);
        Assert.Contains(ERROR_MESSAGE, _page.Find("[role=alert]").TextContent);
        Assert.AreEqual("Berlin, Berlin, Deutschland", _page.Find("h2").TextContent);
        Assert.Contains("Aktuell 21", _page.Markup);
    }

    /// <summary>
    /// Triggers a location selection through the <see cref="LocationSearch"/> child on the renderer's
    /// sync context. The returned task completes when the page's load handler for this selection finishes.
    /// </summary>
    private Task SelectLocationAsync(Location location) =>
        _page.InvokeAsync(async () => await _page.FindComponent<LocationSearch>().Instance.OnLocationSelected.InvokeAsync(location));

    /// <summary>
    /// Waits until the location heading shows the expected text (renders are queued on the renderer's dispatcher).
    /// </summary>
    private void WaitForHeading(string expected) =>
        _page.WaitForState(() => _page.FindAll("h2").SingleOrDefault()?.TextContent == expected);

    /// <summary>
    /// Builds a valid <see cref="WeatherForecast"/> whose card content is unique per location:
    /// the current temperature (rendered on the "Heute" card only) identifies it in assertions.
    /// </summary>
    private static WeatherForecast CreateForecast(Location location, double currentCelsius, double minCelsius)
    {
        var today = new DateOnly(2026, 11, 7);
        List<DailyForecast> dailyForecasts = [];
        for (var day = 0; day < WeatherForecast.DAY_COUNT; day++)
        {
            dailyForecasts.Add(new DailyForecast(
                today.AddDays(day),
                new Temperature(minCelsius),
                new Temperature(minCelsius + 4),
                new CloudCover(30),
                new WindSpeed(12),
                new WindSpeed(25),
                uvIndex: null));
        }

        return new WeatherForecast(location, new CurrentConditions(new Temperature(currentCelsius)), dailyForecasts);
    }
}
