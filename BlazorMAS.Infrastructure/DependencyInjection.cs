using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.DependencyInjection.Extensions;
using BlazorMAS.Application.Locations;
using BlazorMAS.Application.WeatherForecasts;
using BlazorMAS.Infrastructure.OpenMeteo;
using BlazorMAS.Infrastructure.WeatherForecasts;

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
            client.MaxResponseContentBufferSize = 1_048_576;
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