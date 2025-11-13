using CrudApp.Models;
using CrudApp.Services;
using CrudApp.ViewModels;
using CrudApp.Views;
using Microsoft.Extensions.Logging;

namespace CrudApp;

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
                fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
            });

#if DEBUG
        builder.Logging.AddDebug();
#endif

        // Register Services
        string apiUrl;

#if ANDROID
        // Android emulator maps localhost 
        apiUrl = "https://localhost:5000";
#elif WINDOWS
        apiUrl = "https://localhost:5000";
#elif IOS
        apiUrl = "https://localhost:5000";
#else
        apiUrl = "https://localhost:5001";
#endif

        builder.Services.AddSingleton<IApiService<Product>>(
            sp => new ApiService<Product>(apiUrl, "api/products"));

        // Register ViewModels
        builder.Services.AddTransient<CrudViewModel<Product>>();
        builder.Services.AddTransient<EditViewModel<Product>>();

        // Register Pages
        builder.Services.AddTransient<MainPage>();
        builder.Services.AddTransient<EditPage>();

        return builder.Build();
    }
}
