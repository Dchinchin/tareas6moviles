using Microsoft.Extensions.Logging;
using S5dchinchin.Repositorios;
using S5dchinchin.Utils;

namespace S5dchinchin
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

            String dbPath = FileAccessHelper.GetFolderPath("personaDB.db3");
            builder.Services.AddSingleton<PersonRepository>
                (s => ActivatorUtilities.CreateInstance<PersonRepository>(s, dbPath));

#if DEBUG
    		builder.Logging.AddDebug();
#endif

            return builder.Build();
        }
    }
}
