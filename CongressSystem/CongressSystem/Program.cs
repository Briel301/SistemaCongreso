using CongressSystem.Models;
using CongressSystem.Services;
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

var app = builder.Build();

// Aplicar migraciones pendientes automáticamente al iniciar la aplicación
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    try
    {
        var context = services.GetRequiredService<CongressSystemContext>();
        if (context.Database.GetPendingMigrations().Any())
        {
            context.Database.Migrate();
        }

        if (!context.Rols.Any())
        {
            context.Rols.Add(new Rol { NombreRol = "Administrador" });
            context.Rols.Add(new Rol { NombreRol = "Catedrático" });
            context.Rols.Add(new Rol { NombreRol = "Staff" });
            context.Rols.Add(new Rol { NombreRol = "Alumno" });
            context.SaveChanges();
        }

        // Solo crear credenciales dummy si estamos en entorno de Desarrollo local
        if (app.Environment.IsDevelopment())
        {
            if (!context.Tickets.Any(t => t.Ticket1 == "ADMIN-TICKET"))
            {
                context.Tickets.Add(new Ticket
                {
                    Ticket1 = "ADMIN-TICKET",
                    EstadoTicket = true,
                    FechaRegistro = DateTime.Now
                });
                context.SaveChanges();
            }

            var adminTicket = context.Tickets.FirstOrDefault(t => t.Ticket1 == "ADMIN-TICKET");

            if (!context.Personas.Any(p => p.UsuarioPersona == "admin"))
            {
                context.Personas.Add(new Persona
                {
                    NombresPersona = "Admin",
                    ApellidosPersona = "Local",
                    CorreoPersona = "admin@local.com",
                    UsuarioPersona = "admin",
                    PasswordPersona = CongressSystem.Utils.PasswordUtil.ConvertSHA3_512("admin"),
                    IdRol = 1, // Administrador
                    EstadoPersona = true,
                    CodigoTicket = adminTicket.CodigoTicket
                });
                context.SaveChanges();
            }
        }
        // --------------------------------
    }
    catch (Exception ex)
    {
        var logger = services.GetRequiredService<ILogger<Program>>();
        logger.LogError(ex, "Ocurrió un error al aplicar las migraciones a la base de datos.");
    }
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
