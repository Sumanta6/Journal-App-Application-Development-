using Journalix.Data;
using Journalix.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;


namespace Journalix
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
                });
            builder.Services.AddMauiBlazorWebView();
            var dbPath = Path.Combine(FileSystem.AppDataDirectory, "journalix.db");

            builder.Services.AddSingleton<AuthState>();

            builder.Services.AddSingleton<PdfExportService>();



            builder.Services.AddDbContext<JournalDbContext>(options =>
                options.UseSqlite($"Filename={dbPath}")
            );
            builder.Services.AddScoped<JournalService>();
            builder.Services.AddDbContext<JournalDbContext>(options =>
    options.UseSqlite($"Filename={dbPath}")
);

            builder.Services.AddScoped<JournalService>();


#if DEBUG
            builder.Services.AddBlazorWebViewDeveloperTools();
    		builder.Logging.AddDebug();
#endif

            return builder.Build();
        }
    }
}
