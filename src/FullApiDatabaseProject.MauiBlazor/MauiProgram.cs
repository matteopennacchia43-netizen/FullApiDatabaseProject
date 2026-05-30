using FullApiDatabaseProject.MauiBlazor.Services;
using Microsoft.Extensions.Logging;

namespace FullApiDatabaseProject.MauiBlazor;

public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        MauiAppBuilder builder = MauiApp.CreateBuilder();
        builder.UseMauiApp<App>();

        builder.Services.AddMauiBlazorWebView();
        builder.Services.AddSingleton<SessionState>();
        builder.Services.AddSingleton(new HttpClient { BaseAddress = new Uri("http://localhost:5168/") });
        builder.Services.AddSingleton<ApiClient>();

#if DEBUG
        builder.Services.AddBlazorWebViewDeveloperTools();
        builder.Logging.AddDebug();
#endif

        return builder.Build();
    }
}
