using BlazorMAS.Application.Locations;
using BlazorMAS.Application.WeatherForecasts;
using Microsoft.Extensions.DependencyInjection;

namespace BlazorMAS.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<ILocationSearchService, LocationSearchService>();
        services.AddScoped<IWeatherForecastService, WeatherForecastService>();
        return services;
    }
}
