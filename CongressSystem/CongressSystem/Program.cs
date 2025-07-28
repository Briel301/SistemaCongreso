using CongressSystem.Models;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();


builder.Services.AddDbContext<CongressSystemContext>(options =>
        options.UseSqlServer(builder.Configuration.GetConnectionString("cadenaSQL")));



// Add services to the Compilation.
builder.Services.AddControllersWithViews()
    .AddRazorRuntimeCompilation();

// servicio MVC con vistas y runtime compilation
builder.Services.AddControllersWithViews()
    .AddRazorRuntimeCompilation();



var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
}
app.UseRouting();

app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=HomePage}/{action=Index}/{id?}")
    .WithStaticAssets();


app.Run();
