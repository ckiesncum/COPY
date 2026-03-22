using CommunityToolkit.Maui;
using CommunityToolkit.Maui.Core;
using MauiPageFullScreen;
using Microsoft.Extensions.Logging;
using RDCHIME.Services;


namespace RDCHIME
{
    public static class MauiProgram
    {
        public static MauiApp CreateMauiApp()
        {

            var builder = MauiApp.CreateBuilder();
            builder
                .UseMauiApp<App>()
                .UseMauiCommunityToolkit()
                .UseMauiCommunityToolkitMediaElement(isAndroidForegroundServiceEnabled: false)
                .UseFullScreen()
                .ConfigureFonts(fonts =>
                {
                    fonts.AddFont("Montserrat-Regular.ttf", "MontserratRegular");
                    fonts.AddFont("Archive-Regular.otf", "Archive");
                    fonts.AddFont("Poppins-Regular.ttf", "Poppins");
                });

#if DEBUG
    		builder.Logging.AddDebug();
#endif      
            builder.UseMauiApp<App>().UseMauiCommunityToolkitCore();
            builder.Services.AddSingleton<FirestoreService>();


            return builder.Build();
        }
    }
}
