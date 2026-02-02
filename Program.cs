using Serilog;
using Zadanie.Data;
using Zadanie.Services;

Log.Logger = new LoggerConfiguration()
    .MinimumLevel.Information()
    .WriteTo.Console()
    .WriteTo.File("Storage/Logs/logs.txt", rollingInterval: RollingInterval.Day)
    .CreateLogger();

try
{
    Log.Information("Aplikácia sa spúšťa...");

    var builder = WebApplication.CreateBuilder(args);

    builder.Host.UseSerilog();

    // ===== 1. Registrácia MVC služieb =====
    builder.Services.AddControllersWithViews();

    // ===== 2. Registrácia Session =====
    builder.Services.AddDistributedMemoryCache(); // Potrebné pre Session
    builder.Services.AddSession(options =>
    {
        options.IdleTimeout = TimeSpan.FromMinutes(30); // Session timeout 30 minút
        options.Cookie.HttpOnly = true;                 // Bezpečnosť - cookie len cez HTTP
        options.Cookie.IsEssential = true;              // Nutné pre GDPR compliance
    });

    // ===== 3. Dependency Injection - Repositories =====
    // Singleton - jedna inštancia pre celú aplikáciu (config.xml sa načíta raz)
    builder.Services.AddSingleton<IConfigurationRepository>(provider =>
        new XmlConfigurationRepository("Storage/config.xml"));

    // Scoped - nová inštancia pre každý HTTP request
    builder.Services.AddScoped<IProjectRepository>(provider =>
    {
        var configRepo = provider.GetRequiredService<IConfigurationRepository>();
        var projectsFilePath = configRepo.GetProjectsFilePath();
        return new XmlProjectRepository(projectsFilePath);
    });

    // ===== 4. Dependency Injection - Services =====
    // Scoped - nová inštancia pre každý HTTP request
    builder.Services.AddScoped<IAuthenticationService, AuthenticationService>();
    builder.Services.AddScoped<IProjectService, ProjectService>();

    // ===== 5. Build aplikácie =====
    var app = builder.Build();

    // ===== 6. Middleware Pipeline (PORADIE JE DÔLEŽITÉ!) =====
    if (!app.Environment.IsDevelopment())
    {
        app.UseExceptionHandler("/Home/Error");
        app.UseHsts();
    }

    app.UseHttpsRedirection();
    app.UseStaticFiles();

    app.UseRouting();

    // SESSION MUSÍ BYŤ PRED UseAuthorization
    app.UseSession();

    app.UseAuthorization();

    // ===== 7. Routing =====
    app.MapControllerRoute(
        name: "default",
        pattern: "{controller=Login}/{action=Login}/{id?}");
        // ↑ Defaultná stránka je teraz Login/Login namiesto Home/Index

    app.Run();
}
catch (Exception ex)
{
    Log.Fatal(ex, "Aplikácia zlyhala pri štarte!");
}
finally
{
    Log.CloseAndFlush();
}