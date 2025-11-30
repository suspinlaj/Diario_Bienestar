using Microsoft.Extensions.Logging;

namespace DiarioBienestar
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
                    fonts.AddFont("titulos.otf", "titulos");
                    fonts.AddFont("letra.ttf", "letra");
                    fonts.AddFont("escritura.ttf", "escritura");
                });

#if DEBUG
    		builder.Logging.AddDebug();
#endif

            return builder.Build();
        }
    }
}
