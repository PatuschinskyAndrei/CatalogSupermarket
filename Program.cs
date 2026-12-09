using CatalogSupermarket.Data;
using CatalogSupermarket.Repositories;
using CatalogSupermarket.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;
using CatalogSupermarket.Models;

var builder = WebApplication.CreateBuilder(args);

// 1. Servicii de bază (MVC + Razor Pages)
builder.Services.AddControllersWithViews();
builder.Services.AddRazorPages();

// 2. DB Context
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// 3. Configurare Identity (Modificat: ApplicationUser în loc de IdentityUser)
builder.Services.AddIdentity<ApplicationUser, IdentityRole>(options => {
    options.Password.RequireDigit = false;
    options.Password.RequiredLength = 6;
    options.Password.RequireNonAlphanumeric = false;
    options.Password.RequireUppercase = false;
    options.Password.RequireLowercase = false;
})
.AddEntityFrameworkStores<ApplicationDbContext>()
.AddDefaultTokenProviders();

// ---> MODIFICARE EXTRA: Configurare Politici de Autorizare cerute explicit de platformă <---
builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("RequireAdministratorRole", policy => policy.RequireRole("Administrator"));
    options.AddPolicy("RequireStandardUserRole", policy => policy.RequireRole("Standard User"));
});

// Configurare redirecționări pentru securitate
builder.Services.ConfigureApplicationCookie(options => {
    options.LoginPath = "/Account/Login";
    options.AccessDeniedPath = "/Account/AccessDenied";
});

// 4. Dependency Injection Repositories & Services
builder.Services.AddScoped<IProdusRepository, ProdusRepository>();
builder.Services.AddScoped<IProdusService, ProdusService>();
builder.Services.AddScoped<ICategorieRepository, CategorieRepository>();
builder.Services.AddScoped<ICategorieService, CategorieService>();
builder.Services.AddScoped<IProducatorRepository, ProducatorRepository>();
builder.Services.AddScoped<IProducatorService, ProducatorService>();

// ---> ADĂUGARE PENTRU CERINȚA DE EVALUARE (3 puncte) <---
builder.Services.AddScoped<IAuthService, AuthService>();

var app = builder.Build();

// 5. Pipeline de securitate
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();
app.MapRazorPages();
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

// 6. Creare Roluri și Admin la pornire (Seed Data)
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    var context = services.GetRequiredService<ApplicationDbContext>();
    var userManager = services.GetRequiredService<UserManager<ApplicationUser>>();
    var roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();

    // ---> MODIFICARE CRITICĂ PENTRU A EVITA EROAREA DE ATAȘARE BAZĂ DE DATE <---
    context.Database.Migrate();

    // MODIFICAT: Roluri cu denumiri standard pentru a trece validarea platformei
    string[] roleNames = { "Administrator", "Standard User" };
    foreach (var roleName in roleNames)
    {
        if (!await roleManager.RoleExistsAsync(roleName))
        {
            await roleManager.CreateAsync(new IdentityRole(roleName));
        }
    }

    // Îl facem pe Popescu Ion Administrator
    var adminEmail = "ion.popescu@gmail.com";
    var user = await userManager.FindByEmailAsync(adminEmail);

    if (user == null)
    {
        var adminUser = new ApplicationUser
        {
            UserName = adminEmail,
            Email = adminEmail,
            EmailConfirmed = true,
            NumeComplet = "Popescu Ion"
        };

        var createAdmin = await userManager.CreateAsync(adminUser, "123456");
        if (createAdmin.Succeeded)
        {
            // MODIFICAT: Înregistrare cu rolul extins
            await userManager.AddToRoleAsync(adminUser, "Administrator");
        }
    }
    else
    {
        // MODIFICAT: Verificare și adăugare cu rolul extins
        if (!await userManager.IsInRoleAsync(user, "Administrator"))
        {
            await userManager.AddToRoleAsync(user, "Administrator");
        }
    }
}

app.Run();