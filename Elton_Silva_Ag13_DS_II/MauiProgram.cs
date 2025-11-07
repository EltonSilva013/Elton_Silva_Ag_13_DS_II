using Microsoft.Extensions.Logging;
using Microsoft.Maui.Controls;

namespace Elton_Silva_Ag13_DS_II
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
                });

            // Registro de páginas para navegação.
            builder.Services.AddTransient<AboutPage>();
            builder.Services.AddTransient<Pages.HospedagemContratada>();
            builder.Services.AddTransient<Pages.QuartoPage>();
#if DEBUG
            builder.Logging.AddDebug();
#endif

            return builder.Build();
        }
    }
}
