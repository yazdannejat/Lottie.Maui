using Lottie.Maui;
#if ANDROID
using Lottie.Maui.Platforms.Android;
#endif
using Microsoft.Extensions.Logging;

namespace Lottie.Sample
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
                    fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
                })
                .ConfigureMauiHandlers(handlers =>
                {
                    #if ANDROID
                    handlers.AddHandler(typeof(AnimationView), typeof(AnimationViewRenderer));
                    #endif
                });

#if DEBUG
            builder.Logging.AddDebug();
#endif

            return builder.Build();
        }
    }
}
