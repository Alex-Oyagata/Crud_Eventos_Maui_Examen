using Microsoft.Extensions.Logging;
using Crud_Eventos_Maui_Prueba.Services;
using Crud_Eventos_Maui_Prueba.ViewModels;
using Crud_Eventos_Maui_Prueba.Views;

namespace Crud_Eventos_Maui_Prueba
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

#if DEBUG
    		builder.Logging.AddDebug();
#endif

            builder.Services.AddSingleton<DatabaseService>();
            builder.Services.AddTransient<EventosViewModel>();
            builder.Services.AddTransient<EventosPage>();

            return builder.Build();
        }
    }
}
