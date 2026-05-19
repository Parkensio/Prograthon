using Microsoft.EntityFrameworkCore;
using Prograthon_g5.Data;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();
// Enable Razor Pages (se añade para las páginas de Reservas)
builder.Services.AddRazorPages();

// Registrar repositorios en memoria
builder.Services.AddSingleton<Prograthon_g5.Repositories.InMemoryUserRepository>();
builder.Services.AddSingleton<Prograthon_g5.Repositories.InMemoryLaboratoryRepository>();
builder.Services.AddSingleton<Prograthon_g5.Repositories.InMemoryReservationRepository>();

// Configure DbContext with MySQL
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
if (!string.IsNullOrEmpty(connectionString))
{
    builder.Services.AddDbContext<AppDbContext>(options =>
        options.UseMySql(connectionString, ServerVersion.AutoDetect(connectionString)));
}

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();

app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

// Map Razor Pages routes
app.MapRazorPages();


app.Run();
