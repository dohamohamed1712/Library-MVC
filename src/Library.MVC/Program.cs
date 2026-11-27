using System.Globalization;
using Library.MVC.Data;
using Library.MVC.Data.Seeding;
using Library.MVC.Extensions;
using Library.MVC.Filters;
using Library.MVC.Middleware;
using Microsoft.EntityFrameworkCore;

// Keep dates, numbers and currency in English across the whole site.
var culture = CultureInfo.GetCultureInfo("en-US");
CultureInfo.DefaultThreadCurrentCulture = culture;
CultureInfo.DefaultThreadCurrentUICulture = culture;

var builder = WebApplication.CreateBuilder(args);

// ---------------------------------------------------------------------------
// Services
// ---------------------------------------------------------------------------
builder.Services.AddControllersWithViews(options =>
{
    // Global filters: request timing header + friendly error page.
    options.Filters.Add<TimingActionFilter>();
    options.Filters.Add<GlobalExceptionFilter>();
});

builder.Services.AddScoped<TimingActionFilter>();
builder.Services.AddScoped<GlobalExceptionFilter>();

// DbContext, AutoMapper, repositories, services and session live in one extension.
builder.Services.AddApplicationServices(builder.Configuration);

var app = builder.Build();

// ---------------------------------------------------------------------------
// Database: migrate + seed on first run so the catalogue is never empty.
// ---------------------------------------------------------------------------
using (var scope = app.Services.CreateScope())
{
    var logger = scope.ServiceProvider.GetRequiredService<ILogger<Program>>();

    try
    {
        var db = scope.ServiceProvider.GetRequiredService<LibraryDbContext>();
        await db.Database.MigrateAsync();
        await DbSeeder.SeedAsync(db, logger);
    }
    catch (Exception ex)
    {
        // A missing SQL Server instance should not prevent the UI from starting.
        logger.LogError(ex, "Could not initialise the library database. Check the DefaultConnection string.");
    }
}

// ---------------------------------------------------------------------------
// Pipeline
// ---------------------------------------------------------------------------
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseMiddleware<RequestLoggingMiddleware>();

app.UseStaticFiles();
app.UseRouting();

app.UseSession();
app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

app.Run();
