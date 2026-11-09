using Bunit;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using BlazorMAS.Application.WeatherForecasts;
using BlazorMAS.Application.Locations;
using BlazorMAS.Domain.Locations;
using BlazorMAS.Domain.WeatherForecasts;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.Threading.Tasks;
using BlazorMAS.Tests.Fakes;
using BlazorMAS.Domain.Exceptions;
using Weather = BlazorMAS.Components.Pages.Weather;
using LocationSearch = BlazorMAS.Components.Weather.LocationSearch;

namespace BlazorMAS.Tests.Components.Pages
{
    [TestClass]
    public sealed class WeatherPageTests : BunitContext
    {
        private FakeWeatherForecastService _fakeWeatherForecastService = null!;
        private FakeLocationSearchService _fakeLocationSearchService = null!;
        
        [TestInitialize]
        public void Setup()
        {
            _fakeWeatherForecastService = new FakeWeatherForecastService();
            _fakeLocationSearchService = new FakeLocationSearchService();
            
            Services.AddSingleton<IWeatherForecastService>(_fakeWeatherForecastService);
            Services.AddSingleton<ILocationSearchService>(_fakeLocationSearchService);
            Services.AddLogging();
        }
        
        [TestMethod]
        public async Task WeatherForecast_UC03_WhenLocationChanged_LoadsForecastOfNewLocation()
        {
            // Arrange
            var cut = Render<Weather>();
            var berlin = new Location("Berlin", "Berlin", "Germany", 52.5200, 13.4050, "Europe/Berlin");
            var munich = new Location("Munich", "Bavaria", "Germany", 48.1351, 11.5820, "Europe/Berlin");
            
            // Act: Select Berlin
            var t1 = cut.InvokeAsync(() => cut.FindComponent<LocationSearch>().Instance.OnLocationSelected.InvokeAsync(berlin));
            _fakeWeatherForecastService.CompleteWith(0, ForecastFactory.CreateBerlinForecast());
            await t1;
            
            // Assert: Berlin data shown
            Assert.Contains("Berlin", cut.Markup);
            var cards = cut.FindAll(".card");
            Assert.HasCount(5, cards);
            
            // Act: Select Munich
            var t2 = cut.InvokeAsync(() => cut.FindComponent<LocationSearch>().Instance.OnLocationSelected.InvokeAsync(munich));
            _fakeWeatherForecastService.CompleteWith(1, ForecastFactory.CreateMunichForecast());
            await t2;
            
            // Assert: Munich data shown, Berlin data gone
            Assert.Contains("Munich", cut.Markup);
            Assert.DoesNotContain("Berlin", cut.Markup);
            cards = cut.FindAll(".card");
            Assert.HasCount(5, cards);
            
            // Assert: Munich-specific value (higher temp)
            var munichCard = cut.FindAll(".card")[0];
            Assert.Contains("20", munichCard.TextContent);
        }
        
        [TestMethod]
        public async Task WeatherForecast_EC03a_WhenSuperseded_DiscardsStaleResponse()
        {
            // Arrange
            var cut = Render<Weather>();
            var berlin = new Location("Berlin", "Berlin", "Germany", 52.5200, 13.4050, "Europe/Berlin");
            var munich = new Location("Munich", "Bavaria", "Germany", 48.1351, 11.5820, "Europe/Berlin");
            
            // Act: Select Berlin (pending #0)
            var t1 = cut.InvokeAsync(() => cut.FindComponent<LocationSearch>().Instance.OnLocationSelected.InvokeAsync(berlin));
            
            // Act: Select Munich (pending #1)
            var t2 = cut.InvokeAsync(() => cut.FindComponent<LocationSearch>().Instance.OnLocationSelected.InvokeAsync(munich));
            
            // Act: Complete Munich first (pending #1)
            _fakeWeatherForecastService.CompleteWith(1, ForecastFactory.CreateMunichForecast());
            await t2;
            
            // Assert: Munich data shown
            Assert.Contains("Munich", cut.Markup);
            Assert.DoesNotContain("Berlin", cut.Markup);
            
            // Act: Complete Berlin afterwards (pending #0)
            _fakeWeatherForecastService.CompleteWith(0, ForecastFactory.CreateBerlinForecast());
            await t1;
            
            // Assert: Munich data still shown, Berlin data not shown (stale response discarded)
            Assert.Contains("Munich", cut.Markup);
            Assert.DoesNotContain("Berlin", cut.Markup);
            
            // Assert: Loading text is gone
            Assert.DoesNotContain("Wetterdaten werden geladen", cut.Markup);
        }
        
        [TestMethod]
        public async Task WeatherForecast_EC03b_WhenLoadFails_ShowsErrorAndKeepsPreviousData()
        {
            // Arrange
            var cut = Render<Weather>();
            var berlin = new Location("Berlin", "Berlin", "Germany", 52.5200, 13.4050, "Europe/Berlin");
            var munich = new Location("Munich", "Bavaria", "Germany", 48.1351, 11.5820, "Europe/Berlin");
            
            // Act: Select Berlin
            var t1 = cut.InvokeAsync(() => cut.FindComponent<LocationSearch>().Instance.OnLocationSelected.InvokeAsync(berlin));
            _fakeWeatherForecastService.CompleteWith(0, ForecastFactory.CreateBerlinForecast());
            await t1;
            
            // Assert: Berlin data shown
            Assert.Contains("Berlin", cut.Markup);
            var cards = cut.FindAll(".card");
            Assert.HasCount(5, cards);
            
            // Act: Select Munich and fail
            var t2 = cut.InvokeAsync(() => cut.FindComponent<LocationSearch>().Instance.OnLocationSelected.InvokeAsync(munich));
            _fakeWeatherForecastService.FailWith(1, new WeatherProviderUnavailableException("Provider unavailable"));
            await t2;
            
            // Assert: Error shown
            Assert.Contains("nicht verfügbar", cut.Markup);
            
            // Assert: Berlin data still shown
            Assert.Contains("Berlin", cut.Markup);
            cards = cut.FindAll(".card");
            Assert.HasCount(5, cards);
        }
    }
}