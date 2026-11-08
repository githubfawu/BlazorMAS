using System;
using System.Threading.Tasks;
using Bunit;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using BlazorMAS.Domain.Locations;
using BlazorMAS.Domain.WeatherForecasts;
using BlazorMAS.Application.Locations;
using BlazorMAS.Application.WeatherForecasts;
using BlazorMAS.Domain.Exceptions;
using BlazorMAS.Tests.Fakes;

namespace BlazorMAS.Tests.Components.Pages;

[TestClass]
public class WeatherPageTests : Bunit.TestContext
{
    [TestMethod]
    public async Task WeatherForecast_UC03_WhenLocationChanged_LoadsForecastOfNewLocation()
    {
        // Arrange
        var fakeLocationSearchService = new FakeLocationSearchService();
        var fakeWeatherForecastService = new FakeWeatherForecastService();
        var locationA = new Location("Location A", "Region A", "Country A", 10.0, 20.0, "Europe/Berlin");
        var locationB = new Location("Location B", "Region B", "Country B", 30.0, 40.0, "Europe/Paris");
        
        this.Services.AddSingleton<ILocationSearchService>(fakeLocationSearchService);
        this.Services.AddSingleton<IWeatherForecastService>(fakeWeatherForecastService);
        
        var cut = this.Render<BlazorMAS.Components.Pages.Weather>();
        
        // Create a valid WeatherForecast for location A with distinguishable data
        var forecastA = new WeatherForecast(
            locationA,
            new CurrentConditions(new Temperature(15.0), new WindSpeed(5.0), new GustSpeed(10.0)),
            new List<DailyForecast>
            {
                new DailyForecast(DateOnly.FromDateTime(DateTime.Now), new Temperature(10.0), new Temperature(20.0), new CloudCover(30), new WindSpeed(3.0), new GustSpeed(8.0), null),
                new DailyForecast(DateOnly.FromDateTime(DateTime.Now.AddDays(1)), new Temperature(8.0), new Temperature(18.0), new CloudCover(40), new WindSpeed(4.0), new GustSpeed(9.0), null),
                new DailyForecast(DateOnly.FromDateTime(DateTime.Now.AddDays(2)), new Temperature(7.0), new Temperature(17.0), new CloudCover(50), new WindSpeed(5.0), new GustSpeed(10.0), null),
                new DailyForecast(DateOnly.FromDateTime(DateTime.Now.AddDays(3)), new Temperature(9.0), new Temperature(19.0), new CloudCover(60), new WindSpeed(6.0), new GustSpeed(11.0), null),
                new DailyForecast(DateOnly.FromDateTime(DateTime.Now.AddDays(4)), new Temperature(11.0), new Temperature(21.0), new CloudCover(70), new WindSpeed(7.0), new GustSpeed(12.0), null)
            }
        );
        
        // Create a valid WeatherForecast for location B with distinguishable data
        var forecastB = new WeatherForecast(
            locationB,
            new CurrentConditions(new Temperature(20.0), new WindSpeed(8.0), new GustSpeed(12.0)),
            new List<DailyForecast>
            {
                new DailyForecast(DateOnly.FromDateTime(DateTime.Now), new Temperature(15.0), new Temperature(25.0), new CloudCover(30), new WindSpeed(6.0), new GustSpeed(11.0), null),
                new DailyForecast(DateOnly.FromDateTime(DateTime.Now.AddDays(1)), new Temperature(13.0), new Temperature(23.0), new CloudCover(40), new WindSpeed(7.0), new GustSpeed(12.0), null),
                new DailyForecast(DateOnly.FromDateTime(DateTime.Now.AddDays(2)), new Temperature(12.0), new Temperature(22.0), new CloudCover(50), new WindSpeed(8.0), new GustSpeed(13.0), null),
                new DailyForecast(DateOnly.FromDateTime(DateTime.Now.AddDays(3)), new Temperature(14.0), new Temperature(24.0), new CloudCover(60), new WindSpeed(9.0), new GustSpeed(14.0), null),
                new DailyForecast(DateOnly.FromDateTime(DateTime.Now.AddDays(4)), new Temperature(16.0), new Temperature(26.0), new CloudCover(70), new WindSpeed(10.0), new GustSpeed(15.0), null)
            }
        );

        // Act - Select location A first
        await cut.InvokeAsync(() => cut.FindComponent<LocationSearch>().Instance.OnLocationSelected.InvokeAsync(locationA));
        fakeWeatherForecastService.CompleteLocationLoad(locationA, forecastA);
        await Task.Delay(10); // Allow async processing to complete

        // Assert - Verify location A's data is shown
        Assert.IsTrue(cut.Markup.Contains("Location A"), "Markup should contain Location A name");
        Assert.IsFalse(cut.Markup.Contains("Location B"), "Markup should not contain Location B name");

        // Act - Now select location B
        await cut.InvokeAsync(() => cut.FindComponent<LocationSearch>().Instance.OnLocationSelected.InvokeAsync(locationB));
        fakeWeatherForecastService.CompleteLocationLoad(locationB, forecastB);
        await Task.Delay(10); // Allow async processing to complete

        // Assert - Verify location B's data is shown (not A's)
        Assert.IsTrue(cut.Markup.Contains("Location B"), "Markup should contain Location B name");
        Assert.IsFalse(cut.Markup.Contains("Location A"), "Markup should not contain Location A name");
    }

    [TestMethod]
    public async Task WeatherForecast_EC03a_WhenSuperseded_DiscardsStaleResponse()
    {
        // Arrange
        var fakeLocationSearchService = new FakeLocationSearchService();
        var fakeWeatherForecastService = new FakeWeatherForecastService();
        var locationA = new Location("Location A", "Region A", "Country A", 10.0, 20.0, "Europe/Berlin");
        var locationB = new Location("Location B", "Region B", "Country B", 30.0, 40.0, "Europe/Paris");
        
        this.Services.AddSingleton<ILocationSearchService>(fakeLocationSearchService);
        this.Services.AddSingleton<IWeatherForecastService>(fakeWeatherForecastService);
        
        var cut = this.Render<BlazorMAS.Components.Pages.Weather>();
        
        // Create valid WeatherForecasts with distinguishable data
        var forecastA = new WeatherForecast(
            locationA,
            new CurrentConditions(new Temperature(15.0), new WindSpeed(5.0), new GustSpeed(10.0)),
            new List<DailyForecast>
            {
                new DailyForecast(DateOnly.FromDateTime(DateTime.Now), new Temperature(10.0), new Temperature(20.0), new CloudCover(30), new WindSpeed(3.0), new GustSpeed(8.0), null),
                new DailyForecast(DateOnly.FromDateTime(DateTime.Now.AddDays(1)), new Temperature(8.0), new Temperature(18.0), new CloudCover(40), new WindSpeed(4.0), new GustSpeed(9.0), null),
                new DailyForecast(DateOnly.FromDateTime(DateTime.Now.AddDays(2)), new Temperature(7.0), new Temperature(17.0), new CloudCover(50), new WindSpeed(5.0), new GustSpeed(10.0), null),
                new DailyForecast(DateOnly.FromDateTime(DateTime.Now.AddDays(3)), new Temperature(9.0), new Temperature(19.0), new CloudCover(60), new WindSpeed(6.0), new GustSpeed(11.0), null),
                new DailyForecast(DateOnly.FromDateTime(DateTime.Now.AddDays(4)), new Temperature(11.0), new Temperature(21.0), new CloudCover(70), new WindSpeed(7.0), new GustSpeed(12.0), null)
            }
        );
        
        var forecastB = new WeatherForecast(
            locationB,
            new CurrentConditions(new Temperature(20.0), new WindSpeed(8.0), new GustSpeed(12.0)),
            new List<DailyForecast>
            {
                new DailyForecast(DateOnly.FromDateTime(DateTime.Now), new Temperature(15.0), new Temperature(25.0), new CloudCover(30), new WindSpeed(6.0), new GustSpeed(11.0), null),
                new DailyForecast(DateOnly.FromDateTime(DateTime.Now.AddDays(1)), new Temperature(13.0), new Temperature(23.0), new CloudCover(40), new WindSpeed(7.0), new GustSpeed(12.0), null),
                new DailyForecast(DateOnly.FromDateTime(DateTime.Now.AddDays(2)), new Temperature(12.0), new Temperature(22.0), new CloudCover(50), new WindSpeed(8.0), new GustSpeed(13.0), null),
                new DailyForecast(DateOnly.FromDateTime(DateTime.Now.AddDays(3)), new Temperature(14.0), new Temperature(24.0), new CloudCover(60), new WindSpeed(9.0), new GustSpeed(14.0), null),
                new DailyForecast(DateOnly.FromDateTime(DateTime.Now.AddDays(4)), new Temperature(16.0), new Temperature(26.0), new CloudCover(70), new WindSpeed(10.0), new GustSpeed(15.0), null)
            }
        );

        // Act - Select location A first (but don't complete yet)
        await cut.InvokeAsync(() => cut.FindComponent<LocationSearch>().Instance.OnLocationSelected.InvokeAsync(locationA));

        // Act - Select location B (supersedes A) - but don't complete A yet
        await cut.InvokeAsync(() => cut.FindComponent<LocationSearch>().Instance.OnLocationSelected.InvokeAsync(locationB));

        // Complete B first (should win)
        fakeWeatherForecastService.CompleteLocationLoad(locationB, forecastB);
        await Task.Delay(10); // Allow async processing to complete

        // Assert - Verify location B's data is shown (not A's)
        Assert.IsTrue(cut.Markup.Contains("Location B"), "Markup should contain Location B name");
        Assert.IsFalse(cut.Markup.Contains("Location A"), "Markup should not contain Location A name");

        // Act - Now complete A (should be discarded)
        fakeWeatherForecastService.CompleteLocationLoad(locationA, forecastA);
        await Task.Delay(10); // Allow async processing to complete

        // Assert - Still show B's data (A was superseded)
        Assert.IsTrue(cut.Markup.Contains("Location B"), "Markup should still contain Location B name after A completes");
        Assert.IsFalse(cut.Markup.Contains("Location A"), "Markup should not contain Location A name after A completes (superseded)");
    }

    [TestMethod]
    public async Task WeatherForecast_EC03b_WhenLoadFails_ShowsErrorAndKeepsPreviousData()
    {
        // Arrange
        var fakeLocationSearchService = new FakeLocationSearchService();
        var fakeWeatherForecastService = new FakeWeatherForecastService();
        var locationA = new Location("Location A", "Region A", "Country A", 10.0, 20.0, "Europe/Berlin");
        var locationB = new Location("Location B", "Region B", "Country B", 30.0, 40.0, "Europe/Paris");
        
        this.Services.AddSingleton<ILocationSearchService>(fakeLocationSearchService);
        this.Services.AddSingleton<IWeatherForecastService>(fakeWeatherForecastService);
        
        var cut = this.Render<BlazorMAS.Components.Pages.Weather>();
        
        // Create a valid WeatherForecast for location A with distinguishable data
        var forecastA = new WeatherForecast(
            locationA,
            new CurrentConditions(new Temperature(15.0), new WindSpeed(5.0), new GustSpeed(10.0)),
            new List<DailyForecast>
            {
                new DailyForecast(DateOnly.FromDateTime(DateTime.Now), new Temperature(10.0), new Temperature(20.0), new CloudCover(30), new WindSpeed(3.0), new GustSpeed(8.0), null),
                new DailyForecast(DateOnly.FromDateTime(DateTime.Now.AddDays(1)), new Temperature(8.0), new Temperature(18.0), new CloudCover(40), new WindSpeed(4.0), new GustSpeed(9.0), null),
                new DailyForecast(DateOnly.FromDateTime(DateTime.Now.AddDays(2)), new Temperature(7.0), new Temperature(17.0), new CloudCover(50), new WindSpeed(5.0), new GustSpeed(10.0), null),
                new DailyForecast(DateOnly.FromDateTime(DateTime.Now.AddDays(3)), new Temperature(9.0), new Temperature(19.0), new CloudCover(60), new WindSpeed(6.0), new GustSpeed(11.0), null),
                new DailyForecast(DateOnly.FromDateTime(DateTime.Now.AddDays(4)), new Temperature(11.0), new Temperature(21.0), new CloudCover(70), new WindSpeed(7.0), new GustSpeed(12.0), null)
            }
        );

        // Act - First select and load location A
        await cut.InvokeAsync(() => cut.FindComponent<LocationSearch>().Instance.OnLocationSelected.InvokeAsync(locationA));
        fakeWeatherForecastService.CompleteLocationLoad(locationA, forecastA);
        await Task.Delay(10); // Allow async processing to complete

        // Assert - Verify location A's data is shown initially
        Assert.IsTrue(cut.Markup.Contains("Location A"), "Markup should contain Location A name initially");

        // Act - Now select location B and fail loading it
        await cut.InvokeAsync(() => cut.FindComponent<LocationSearch>().Instance.OnLocationSelected.InvokeAsync(locationB));
        fakeWeatherForecastService.FailLocationLoad(locationB, new WeatherProviderUnavailableException("Test failure"));
        await Task.Delay(10); // Allow async processing to complete

        // Assert - Should show error message and still show location A's data (not B)
        Assert.IsTrue(cut.Markup.Contains("Die Wetterdaten sind derzeit nicht verfügbar"), "Should show error message");
        Assert.IsTrue(cut.Markup.Contains("Location A"), "Should still show Location A data after error");
        Assert.IsFalse(cut.Markup.Contains("Location B"), "Should not show Location B data after error");
    }
}
