using Microsoft.Extensions.Logging;
using ExploradorJuegos.Services;
using ExploradorJuegos.ViewModels;
using ExploradorJuegos.Views;
using SQLite;
using ExploradorJuegos.Repositories;

namespace ExploradorJuegos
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
            builder.Services.AddHttpClient<IApiService, ApiService>(client =>
            {
                client.Timeout = TimeSpan.FromSeconds(30);
            });
#if DEBUG
            builder.Logging.AddDebug();
#endif
            var ruta = Path.Combine(
     FileSystem.AppDataDirectory, "favoritos.db3");

            builder.Services.AddSingleton<SQLiteAsyncConnection>(
                new SQLiteAsyncConnection(ruta));

            builder.Services.AddSingleton<IFavoritoRepository, FavoritoRepository>();
            builder.Services.AddTransient<FavoritoService>();
            builder.Services.AddSingleton<MainViewModel>();
            builder.Services.AddSingleton<MainPage>();
            builder.Services.AddTransient<DetalleJuegoViewModel>();
            builder.Services.AddTransient<DetalleJuegoPage>();
            builder.Services.AddTransient<FavoritosViewModel>();
            builder.Services.AddTransient<FavoritosPage>();
            builder.Services.AddTransient<CamaraService>();
            builder.Services.AddTransient<VibracionService>();
            return builder.Build();
        }
    }
}
