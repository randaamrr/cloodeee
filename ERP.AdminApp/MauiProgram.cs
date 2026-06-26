using Microsoft.Extensions.Logging;
using Microsoft.EntityFrameworkCore;
using ERP.AdminApp.Data;
using ERP.AdminApp.Services;
using ERP.AdminApp.Views;

namespace ERP.AdminApp;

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

        var dbPath = Path.Combine(FileSystem.AppDataDirectory, "erp.db");
        builder.Services.AddDbContext<LocalDbContext>(options =>
            options.UseSqlite($"Data Source={dbPath}"));

        // ─── Services ────────────────────────────────────────────────
        builder.Services.AddSingleton<ProductService>();
        builder.Services.AddSingleton<CategoryService>();   // جديد
        builder.Services.AddTransient<AuthService>();

        // ─── Views ───────────────────────────────────────────────────
        builder.Services.AddTransient<LoginPage>();
        builder.Services.AddTransient<ProductsPage>();
        builder.Services.AddTransient<AddProductPage>();
        builder.Services.AddTransient<EditProductPage>();   // جديد
        builder.Services.AddTransient<CategoriesPage>();    // جديد

        var app = builder.Build();

        using (var scope = app.Services.CreateScope())
        {
            var context = scope.ServiceProvider.GetRequiredService<LocalDbContext>();
            context.SeedAsync().GetAwaiter().GetResult();
        }

        return app;
    }
}
