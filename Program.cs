using Microsoft.EntityFrameworkCore;
using CatalogSupermarket.Data;

var builder = WebApplication.CreateBuilder(args);

// Adăugăm suport pentru ambele tipuri de pagini
builder.Services.AddRazorPages(); // Pentru site-ul tău inițial (banner, branduri)
builder.Services.AddControllersWithViews(); // Pentru CRUD-ul cu baze de date

builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();
app.UseAuthorization();

// CONFIGURARE RUTE:
// 1. Aceasta linie caută automat Index.cshtml din folderul Pages la pornire:
app.MapRazorPages();

// 2. Aceasta linie permite accesul la tabelul de Produse când scrii /Produse în browser:
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();