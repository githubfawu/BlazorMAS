using BlazorMAS.Domain.Locations;
using BlazorMAS.Domain.WeatherForecasts;
using System;
using System.Collections.Generic;

namespace BlazorMAS.Tests.Fakes
{
    public static class ForecastFactory
    {
        public static WeatherForecast CreateValidForecast(Location location, int baseTemp = 20)
        {
            var currentConditions = new CurrentConditions(new Temperature(baseTemp));
            
            var dailyForecasts = new List<DailyForecast>();
            var today = DateOnly.FromDateTime(DateTime.Today);
            
            for (int i = 0; i < 5; i++)
            {
                var date = today.AddDays(i);
                var minTemp = baseTemp - 5 + i;
                var maxTemp = baseTemp + 5 + i;
                
                dailyForecasts.Add(new DailyForecast(
                    date,
                    new Temperature(minTemp),
                    new Temperature(maxTemp),
                    new CloudCover((int)CloudCoverLevel.Fair),
                    new WindSpeed(10),
                    new WindSpeed(15),
                    new UvIndex(3)
                ));
            }
            
            return new WeatherForecast(location, currentConditions, dailyForecasts);
        }
        
        public static WeatherForecast CreateBerlinForecast()
        {
            var location = new Location("Berlin", "Berlin", "Germany", 52.5200, 13.4050, "Europe/Berlin");
            return CreateValidForecast(location, 15);
        }
        
        public static WeatherForecast CreateMunichForecast()
        {
            var location = new Location("Munich", "Bavaria", "Germany", 48.1351, 11.5820, "Europe/Berlin");
            return CreateValidForecast(location, 20);
        }
    }
}