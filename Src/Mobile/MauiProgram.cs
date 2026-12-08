using Client;
using Client.Auth;
using Microsoft.Extensions.Logging;
using UI;

namespace Mobile;

public static class MauiProgram
{
    // Where the Api lives. "localhost" only works when the Api runs on this same machine (e.g. Windows dev builds).
    // Android emulator: "http://10.0.2.2:5080/". Physical device: your machine LAN IP, or the deployed HTTPS URL.
    private static readonly Uri ApiBaseAddress = new("http://localhost:5080/");

    public static MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder();

        builder
            .UseMauiApp<App>()
            .ConfigureFonts(fonts =>
            {
                fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
            });

        builder.Services.AddMauiBlazorWebView();

        builder.Services.AddSingleton<ITokenStore, SecureStorageTokenStore>();
        builder.Services.AddHttpDispatcher(ApiBaseAddress);
        builder.Services.AddUI();

#if DEBUG
        builder.Services.AddBlazorWebViewDeveloperTools();
		builder.Logging.AddDebug();
#endif

        return builder.Build();
    }
}
