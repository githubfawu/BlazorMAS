using BlazorMAS.Application.Locations;
using BlazorMAS.Application.WeatherForecasts;
using Microsoft.Extensions.DependencyInjection;

namespace BlazorMAS.Application;

/// <summary>
/// Composition-root extension registering the Application layer services.
/// </summary>
public static class DependencyInjection
{
    /// <summary>
    /// Registers the Application layer services in the service collection.
    /// </summary>
    /// <param name="services">The service collection to add services to.</param>
    /// <returns>The same service collection for chaining.</returns>
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<ILocationSearchService, LocationSearchService>();
        services.AddScoped<IWeatherForecastService, WeatherForecastService>();
        return services;
    }
}
