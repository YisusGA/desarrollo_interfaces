using GestorTareas.ViewModels;
using Microsoft.Extensions.Logging;

namespace GestorTareas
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

            // Unicidad de TareasViewModel en todo el programa. Esto sirve una MainPage al App.xaml.cs
            // Esto es inyección de dependencias, se debe hacer antes del return del builder
            builder.Services.AddSingleton<TareasViewModel>();
            builder.Services.AddTransient<MainPage>();
#if DEBUG
    		builder.Logging.AddDebug();
#endif

            return builder.Build();
        }
    }
}
