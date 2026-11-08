using BlazorMAS.Application.Locations;
using BlazorMAS.Application.WeatherForecasts;
using BlazorMAS.Components.Weather;
using BlazorMAS.Domain.Locations;
using BlazorMAS.Domain.WeatherForecasts;
using BlazorMAS.Tests.Fakes;
using Bunit;
using Microsoft.Extensions.DependencyInjection;
using WeatherPage = BlazorMAS.Components.Pages.Weather;

namespace BlazorMAS.Tests.Components.Pages;

[TestClass]
public sealed class WeatherPageTests : BunitContext
{
    private static readonly Location _berlin = new("Berlin", "Berlin", "Deutschland", 52.52, 13.41, "Europe/Berlin");
    private static readonly Location _hamburg = new("Hamburg", "Hamburg", "Deutschland", 53.55, 9.99, "Europe/Berlin");

    private FakeWeatherForecastService _forecastService = null!;

    [TestInitialize]
    public void Setup()
    {
        _forecastService = new FakeWeatherForecastService();
        Services.AddSingleton<IWeatherForecastService>(_forecastService);
        Services.AddSingleton<ILocationSearchService>(new FakeLocationSearchService());
    }

    // UC-03: Happy path
    [TestMethod]
    public async Task WeatherForecast_UC03_WhenLocationChanged_LoadsForecastOfNewLocation()
    {
        // Arrange
        var cut = Render<WeatherPage>();
        var firstSelection = SelectAsync(cut, _berlin);
        await CompleteAsync(_berlin, CreateForecast(_berlin, 11), firstSelection);

        // Act
        var secondSelection = SelectAsync(cut, _hamburg);
        await CompleteAsync(_hamburg, CreateForecast(_hamburg, 22), secondSelection);

        // Assert
        cut.WaitForAssertion(() => Assert.Contains("Aktuell 22 °C", cut.Markup));
        Assert.Contains("Hamburg", cut.Find("h2").TextContent);
        Assert.DoesNotContain("Aktuell 11 °C", cut.Markup);
        Assert.DoesNotContain("Berlin", cut.Markup);
    }

    // EC-03a: Superseded load
    [TestMethod]
    public async Task WeatherForecast_EC03a_WhenSuperseded_DiscardsStaleResponse()
    {
        // Arrange
        var cut = Render<WeatherPage>();
        var olderSelection = SelectAsync(cut, _berlin);
        var newerSelection = SelectAsync(cut, _hamburg);
        cut.WaitForState(() => _forecastService.WasRequested(_berlin) && _forecastService.WasRequested(_hamburg));

        // Act
        _forecastService.Complete(_hamburg, CreateForecast(_hamburg, 22));
        await newerSelection;
        _forecastService.Complete(_berlin, CreateForecast(_berlin, 11));
        await olderSelection;

        // Assert
        cut.WaitForAssertion(() => Assert.Contains("Aktuell 22 °C", cut.Markup));
        Assert.Contains("Hamburg", cut.Find("h2").TextContent);
        Assert.DoesNotContain("Aktuell 11 °C", cut.Markup);
    }

    // EC-03b: Load fails
    [TestMethod]
    public async Task WeatherForecast_EC03b_WhenLoadFails_ShowsErrorAndKeepsPreviousData()
    {
        // Arrange
        var cut = Render<WeatherPage>();
        var firstSelection = SelectAsync(cut, _berlin);
        await CompleteAsync(_berlin, CreateForecast(_berlin, 11), firstSelection);

        // Act
        var secondSelection = SelectAsync(cut, _hamburg);
        cut.WaitForState(() => _forecastService.WasRequested(_hamburg));
        _forecastService.Fail(_hamburg);
        await secondSelection;

        // Assert
        cut.WaitForAssertion(() => Assert.IsNotNull(cut.Find(".alert-danger")));
        Assert.Contains("Aktuell 11 °C", cut.Markup);
        Assert.Contains("Berlin", cut.Find("h2").TextContent);
    }

    private static Task SelectAsync(IRenderedComponent<WeatherPage> cut, Location location)
    {
        var search = cut.FindComponent<LocationSearch>();
        return cut.InvokeAsync(() => search.Instance.OnLocationSelected.InvokeAsync(location));
    }

    private async Task CompleteAsync(Location location, WeatherForecast forecast, Task selection)
    {
        _forecastService.Complete(location, forecast);
        await selection;
    }

    private static WeatherForecast CreateForecast(Location location, double currentCelsius)
    {
        var today = new DateOnly(2026, 11, 8);
        var days = Enumerable.Range(0, WeatherForecast.DAY_COUNT)
            .Select(offset => new DailyForecast(today.AddDays(offset), new Temperature(5), new Temperature(15),
                new CloudCover(30), new WindSpeed(10), new WindSpeed(20), new UvIndex(3)))
            .ToList();

        return new WeatherForecast(location, new CurrentConditions(new Temperature(currentCelsius)), days);
    }
}
