using BlazorMAS.Application.Locations;
using BlazorMAS.Application.WeatherForecasts;
using Microsoft.Extensions.DependencyInjection;

namespace BlazorMAS.Application;

/// <summary>
/// Registers the Application layer services.
/// </summary>
public static class DependencyInjection
{
    /// <summary>
    /// Adds the Application layer services to the service collection.
    /// </summary>
    /// <param name="services">The service collection.</param>
    /// <returns>The same service collection.</returns>
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<ILocationSearchService, LocationSearchService>();
        services.AddScoped<IWeatherForecastService, WeatherForecastService>();
        return services;
    }
}
