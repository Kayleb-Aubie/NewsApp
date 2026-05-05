// Programmeur : Kayleb Aubie Boudreau
// Date de création : 30 avril 2026
// But : Créer une application de nouvelles en utilisant .NET MAUI et newsapi.org pour récupérer les dernières actualités et les afficher dans une interface utilisateur.

using Microsoft.Extensions.Logging;
using Microsoft.Extensions.DependencyInjection;
using NewsApp.Services;
using NewsApp.ViewModels;

namespace NewsApp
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
            builder.Services.AddSingleton(new HttpClient
            {
                Timeout = TimeSpan.FromSeconds(20) // Parce que sa prenait trop de temps pour charger les nouvelles
            });
            builder.Services.AddTransient<NewsApiService>();
            builder.Services.AddTransient<NewsViewModel>();
            builder.Services.AddTransient<MainPage>();

            return builder.Build();
        }
    }
}