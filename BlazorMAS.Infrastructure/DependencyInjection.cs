using BlazorMAS.Application.Locations;
using BlazorMAS.Application.WeatherForecasts;
using BlazorMAS.Infrastructure.OpenMeteo;
using BlazorMAS.Infrastructure.WeatherForecasts;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace BlazorMAS.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services)
    {
        services.AddHttpClient<ILocationProvider, OpenMeteoLocationProvider>(client =>
        {
            client.BaseAddress = new Uri(OpenMeteoLocationProvider.BASE_ADDRESS);
            client.Timeout = OpenMeteoLocationProvider.Timeout;
        });

        services.AddHttpClient<OpenMeteoWeatherForecastProvider>(client =>
        {
            client.BaseAddress = new Uri(OpenMeteoWeatherForecastProvider.BASE_ADDRESS);
            client.Timeout = OpenMeteoWeatherForecastProvider.Timeout;
        });
        services.AddMemoryCache();
        services.TryAddSingleton(TimeProvider.System);
        services.AddTransient<IWeatherForecastProvider>(sp => new CachingWeatherForecastProvider(
            sp.GetRequiredService<OpenMeteoWeatherForecastProvider>(),
            sp.GetRequiredService<IMemoryCache>(),
            sp.GetRequiredService<TimeProvider>()));

        return services;
    }
}
