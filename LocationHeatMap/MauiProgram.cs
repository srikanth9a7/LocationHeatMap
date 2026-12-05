using Microsoft.Extensions.Logging;
using Microsoft.Maui.Controls.Hosting;

namespace LocationHeatMap;

public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder();

        // Enable the native Maps component used by MainPage.
        builder.UseMauiApp<App>().UseMauiMaps();

#if DEBUG
        builder.Logging.AddDebug();
#endif

        return builder.Build();
    }
}
