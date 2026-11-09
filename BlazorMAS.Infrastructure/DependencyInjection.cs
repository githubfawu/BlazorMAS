using BlazorMAS.Application.Locations;
using BlazorMAS.Application.WeatherForecasts;
using BlazorMAS.Infrastructure.WeatherForecasts;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.DependencyInjection;

namespace BlazorMAS.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services)
    {
        services.AddHttpClient<ILocationProvider, OpenMeteo.OpenMeteoLocationProvider>(client =>
        {
            client.BaseAddress = new Uri(OpenMeteo.OpenMeteoLocationProvider.BASE_ADDRESS);
            client.Timeout = OpenMeteo.OpenMeteoLocationProvider.Timeout;
        });

        services.AddHttpClient<OpenMeteo.OpenMeteoWeatherForecastProvider>(client =>
        {
            client.BaseAddress = new Uri(OpenMeteo.OpenMeteoWeatherForecastProvider.BASE_ADDRESS);
            client.Timeout = OpenMeteo.OpenMeteoWeatherForecastProvider.Timeout;
        });

        services.AddMemoryCache();
        services.AddSingleton(TimeProvider.System);
        services.AddTransient<IWeatherForecastProvider>(sp => new CachingWeatherForecastProvider(
            sp.GetRequiredService<OpenMeteo.OpenMeteoWeatherForecastProvider>(),
            sp.GetRequiredService<IMemoryCache>(),
            sp.GetRequiredService<TimeProvider>()));

        return services;
    }
}