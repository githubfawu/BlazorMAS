using BlazorMAS.Application.Locations;
using BlazorMAS.Application.WeatherForecasts;
using Microsoft.Extensions.DependencyInjection;

namespace BlazorMAS.Application;

public static class DependencyInjection
{
    /// <summary>
    /// Registers the Application layer services (use case services).
    /// </summary>
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<ILocationSearchService, LocationSearchService>();
        services.AddScoped<IWeatherForecastService, WeatherForecastService>();
        return services;
    }
}
