using Microsoft.Maui.Controls.Maps;

namespace HeatMapTracker;

public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder();

        builder.UseMauiApp<App>()
               .UseMauiMaps();

        builder.Services.AddSingleton<LocationService>();
        builder.Services.AddSingleton<MainPage>();

        return builder.Build();
    }
}