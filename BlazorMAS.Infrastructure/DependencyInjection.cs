using BlazorMAS.Application.Locations;
using BlazorMAS.Application.WeatherForecasts;
using BlazorMAS.Infrastructure.OpenMeteo;
using BlazorMAS.Infrastructure.WeatherForecasts;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace BlazorMAS.Infrastructure;

/// <summary>
/// Composition-root extension registering the Infrastructure layer services.
/// </summary>
public static class DependencyInjection
{
    /// <summary>
    /// Registers the Infrastructure layer services in the service collection.
    /// </summary>
    /// <param name="services">The service collection to add services to.</param>
    /// <returns>The same service collection for chaining.</returns>
    public static IServiceCollection AddInfrastructure(this IServiceCollection services)
    {
        // Decision 3: typed client for the geocoding provider — HTTPS base address, 10 s timeout.
        services.AddHttpClient<ILocationProvider, OpenMeteoLocationProvider>(client =>
        {
            client.BaseAddress = new Uri(OpenMeteoLocationProvider.BASE_ADDRESS);
            client.Timeout = OpenMeteoLocationProvider.Timeout;
        });

        // S06 decision 4: typed client for the forecast provider — HTTPS base address, 10 s timeout.
        services.AddHttpClient<OpenMeteoWeatherForecastProvider>(client =>
        {
            client.BaseAddress = new Uri(OpenMeteoWeatherForecastProvider.BASE_ADDRESS);
            client.Timeout = OpenMeteoWeatherForecastProvider.Timeout;
        });

        // S07 decision 5: the caching decorator replaces the direct IWeatherForecastProvider
        // registration; EC-02c/EC-02d. MemoryCache expiration is memory cleanup only —
        // freshness is decided via TimeProvider inside the decorator (decision 3).
        services.AddMemoryCache();
        services.TryAddSingleton(TimeProvider.System);
        services.AddTransient<IWeatherForecastProvider>(sp => new CachingWeatherForecastProvider(
            sp.GetRequiredService<OpenMeteoWeatherForecastProvider>(),
            sp.GetRequiredService<IMemoryCache>(),
            sp.GetRequiredService<TimeProvider>()));

        return services;
    }
}
