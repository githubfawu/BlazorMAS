using BlazorMAS.Components;
using BlazorMAS.Services;

namespace BlazorMAS
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            builder.Services.AddRazorComponents()
                .AddInteractiveServerComponents();

            // SECURITY: review required — phase-5 security fix (S02/S03): the weather pages are anonymous,
            // so every circuit could trigger unlimited calls to api.open-meteo.com / geocoding-api.open-meteo.com
            // from the server IP. Open-Meteo's free tier allows ~600 calls/min per IP; exceeding it breaks the
            // feature for ALL users (DoS / insecure design, OWASP A06). One process-wide FixedWindowRateLimiter
            // (see RateLimitedHandler) caps our own outbound rate below that quota for BOTH named clients.
            // The limiter is a static singleton and is disposed with the host; the handler itself must be
            // transient because IHttpClientFactory rejects a reused/cached DelegatingHandler instance.
            builder.Services.AddTransient<RateLimitedHandler>();

            // Weather feature (S02, decision 4): named HttpClient with timeout + geocoding/search services.
            builder.Services.AddHttpClient(nameof(GeocodingService), client => client.Timeout = TimeSpan.FromSeconds(10))
                .AddHttpMessageHandler(sp => sp.GetRequiredService<RateLimitedHandler>());
            builder.Services.AddScoped<IGeocodingService, GeocodingService>();
            builder.Services.AddScoped<LocationSearchService>();

            // Weather feature (S03, decision 6): named HttpClient with timeout + forecast API and service.
            builder.Services.AddHttpClient(nameof(OpenMeteoWeatherApi), client => client.Timeout = TimeSpan.FromSeconds(10))
                .AddHttpMessageHandler(sp => sp.GetRequiredService<RateLimitedHandler>());
            builder.Services.AddScoped<IWeatherApi, OpenMeteoWeatherApi>();
            builder.Services.AddScoped<WeatherForecastService>();

            // Weather feature (S06, decision 5): in-memory cache for UC-03 ChangeLocation.
            builder.Services.AddMemoryCache();
            builder.Services.AddScoped<WeatherCache>();

            var app = builder.Build();

            // RateLimitedHandler holds its FixedWindowRateLimiter statically (shared by every HttpClient
            // instance of the factory), so DI cannot dispose it — release it when the host shuts down.
            app.Lifetime.ApplicationStopping.Register(RateLimitedHandler.Limiter.Dispose);

            // Configure the HTTP request pipeline.
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Error");
                // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
                app.UseHsts();
            }

            app.UseStatusCodePagesWithReExecute("/not-found", createScopeForStatusCodePages: true);
            app.UseHttpsRedirection();

            app.UseAntiforgery();

            app.MapStaticAssets();
            app.MapRazorComponents<App>()
                .AddInteractiveServerRenderMode();

            app.Run();
        }
    }
}
