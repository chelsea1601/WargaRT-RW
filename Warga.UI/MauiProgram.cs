using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using System.Reflection;
using Warga.UI.Services;
using Warga.UI.Shared.Lib;
using Warga.UI.Shared.Services;

namespace Warga.UI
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
                });

            // Add device-specific services used by the Warga.UI.Shared project
            builder.Services.AddSingleton<IFormFactor, FormFactor>();

            builder.Services.AddMauiBlazorWebView();
            builder.Services.AddTelerikBlazor();
            builder.Services.AddScoped<ApiLib>();
            // attach config json.
            var appAssembly = Assembly.GetExecutingAssembly();
            using var stream = appAssembly.GetManifestResourceStream("Warga.UI.appsettings.json");
            var config = new ConfigurationBuilder()
                        .AddJsonStream(stream!)
                        .Build();
            builder.Configuration.AddConfiguration(config);
            //builder.Services.AddScoped(s => new HttpClient
            //{
            //    BaseAddress = new Uri(builder.Configuration["AppSettings:BackEndUrl"] ?? "https://localhost:7265/")
            //});
            builder.Services.AddScoped(sp =>
            {
                var handler = new HttpClientHandler();
                handler.ServerCertificateCustomValidationCallback =
                   HttpClientHandler.DangerousAcceptAnyServerCertificateValidator;
                return new HttpClient(handler)
                {
                    BaseAddress = new Uri(builder.Configuration["AppSettings:BackEndUrl"] ?? "http://localhost:5125/") //new Uri("https://YOUR_PUBLIC_IP")
                };
            });

#if DEBUG
            builder.Services.AddBlazorWebViewDeveloperTools();
            builder.Logging.AddDebug();
#endif

            return builder.Build();
        }
    }
}
