using DevoirN2.Data;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

// CONFIGURATION DB (Utilisation de In-Memory pour l'exercice sans SQL Server, sinon mettez UseSqlServer)
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseInMemoryDatabase("BanqueDb"));

var app = builder.Build();

// INITIALISATION DES DONNÉES (SEEDER)
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    var context = services.GetRequiredService<AppDbContext>();
    DbInitializer.Initialize(context); // Appel de la fonction pour créer les fausses données
}

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

// Route par défaut pointe vers Compte/Index
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Compte}/{action=Index}/{id?}");

app.Run();    