using Journalix.Data;
using Journalix.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Journalix;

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

#if DEBUG
        builder.Services.AddBlazorWebViewDeveloperTools();
        builder.Logging.AddDebug();
#endif

        // ✅ DEFINE dbPath FIRST
        var dbPath = Path.Combine(
            FileSystem.AppDataDirectory,
            "journalix.db"
        );

        // ✅ DbContext (SCOPED – correct)
        builder.Services.AddDbContext<JournalDbContext>(options =>
            options.UseSqlite($"Filename={dbPath}")
        );

        // ✅ AuthState MUST be SCOPED (NOT singleton)
        builder.Services.AddScoped<AuthState>();

        // ✅ JournalService depends on AuthState → SCOPED
        builder.Services.AddScoped<JournalService>();

        // ✅ PdfExport can be singleton (no user state)
        builder.Services.AddSingleton<PdfExportService>();
        builder.Services.AddSingleton<UIService>();
        builder.Services.AddScoped<InactivityService>();

        return builder.Build();
    }
}
