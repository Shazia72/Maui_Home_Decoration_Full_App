using CommunityToolkit.Maui;
using MauiHomeDecor.Apis;
using MauiHomeDecor.Services;
using Microsoft.Extensions.Logging;
using Refit;

namespace MauiHomeDecor
{
    public static class MauiProgram
    {
        public static MauiApp CreateMauiApp()
        {
            var builder = MauiApp.CreateBuilder();
            builder
                .UseMauiApp<App>()
                .ConfigureFonts(fonts =>
                {
                    fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                })
                .UseMauiCommunityToolkit();

            builder.Services.AddMauiBlazorWebView();

#if DEBUG
    		builder.Services.AddBlazorWebViewDeveloperTools();
    		builder.Logging.AddDebug();
#endif
            builder.Services.AddSingleton<AppState>();
            builder.Services.AddSingleton<AuthState>();
            builder.Services.AddSingleton<CartService>();
            //builder.Services.AddSingleton<DatabaseService>();
            builder.Services.AddSingleton<ApiCaller>();

            ConfigureRefit(builder.Services);
            return builder.Build();
        }

        private static void ConfigureRefit(IServiceCollection services) 
        {
            const string baseApiUrl = "https://kz7ln289-7254.use.devtunnels.ms/";
            services.AddRefitClient<IProductApi>()
                .ConfigureHttpClient(SetHttpClient);

            services.AddRefitClient<IAuthApi>()
                .ConfigureHttpClient(SetHttpClient);
                //.AddHttpMessageHandler(() => new LoggingHandler());

            services.AddRefitClient<IOrderApi>(GetRefitSetting)
                .ConfigureHttpClient(SetHttpClient);

            services.AddRefitClient<IUserApi>(GetRefitSetting)
                .ConfigureHttpClient(SetHttpClient);

            static void SetHttpClient(HttpClient httpClient) =>
                httpClient.BaseAddress = new Uri(baseApiUrl);

            static RefitSettings GetRefitSetting(IServiceProvider sp)
            {
                var settings = new RefitSettings();
                settings.AuthorizationHeaderValueGetter = (_, __) => Task.FromResult("TOKEN");
                return settings;
            }
        }
    }
}
