using CongressSystem.Models;
using CongressSystem.Services;
using CongressSystem.Utils;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

builder.Services.AddDbContext<CongressSystemContext>(options =>
        options.UseSqlServer(builder.Configuration.GetConnectionString("cadenaSQL")));

// Servicios de Autenticación
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/Access/Login";
        options.ExpireTimeSpan = TimeSpan.FromHours(1.5);
        options.AccessDeniedPath = "/HomePage/Denied";
    });

// Add services to the session
builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromHours(1.5);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});

// Add services to the Compilation.
builder.Services.AddControllersWithViews()
    .AddRazorRuntimeCompilation();

// Configurar antiforgery
builder.Services.AddAntiforgery(options =>
{
    options.HeaderName = "X-CSRF-TOKEN";
});

// Servicio de correos
builder.Services.AddSingleton<EmailService>();

// Servicio de metadata de base de datos
builder.Services.AddSingleton<DbMetadataService>();

var app = builder.Build();

if (args.Contains("--simulate-registration"))
{
    using (var scope = app.Services.CreateScope())
    {
        var services = scope.ServiceProvider;
        var db = services.GetRequiredService<CongressSystemContext>();
        var emailService = services.GetRequiredService<EmailService>();
        var env = services.GetRequiredService<IWebHostEnvironment>();
        
        await SimulationRunner.RunAsync(db, emailService, env);
    }
    return;
}

if (args.Contains("--simulate-catedratico"))
{
    using (var scope = app.Services.CreateScope())
    {
        var services = scope.ServiceProvider;
        var db = services.GetRequiredService<CongressSystemContext>();
        var emailService = services.GetRequiredService<EmailService>();
        var env = services.GetRequiredService<IWebHostEnvironment>();
        string targetEmail = "alanstyb@gmail.com";
        int emailIdx = Array.IndexOf(args, "--simulate-catedratico") + 1;
        if (emailIdx < args.Length && !args[emailIdx].StartsWith("--"))
        {
            targetEmail = args[emailIdx];
        }
        await SimulationRunner.RunCatedraticoAsync(db, emailService, env, targetEmail);
    }
    return;
}

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
}
app.UseStaticFiles();

app.UseRouting();

app.UseSession();

// Evitar que el navegador cachee las páginas después del logout
app.Use(async (context, next) =>
{
    context.Response.Headers["Cache-Control"] = "no-cache, no-store, must-revalidate";
    context.Response.Headers["Pragma"] = "no-cache";
    context.Response.Headers["Expires"] = "0";
    await next();
});

app.UseAuthentication();
app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=HomePage}/{action=Index}/{id?}")
    .WithStaticAssets();

app.Run();
