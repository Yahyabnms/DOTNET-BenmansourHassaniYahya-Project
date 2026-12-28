using BenmansourHassaniYahya_MVC.Data;
using BenmansourHassaniYahya_MVC.Entities;
using BenmansourHassaniYahya_MVC.Security;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddRazorPages();
builder.Services.AddControllersWithViews();
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));
builder.Services.AddScoped<IPasswordHasher<Utilisateur>, PasswordHasher<Utilisateur>>();
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/Auth/Login";
        options.AccessDeniedPath = "/Auth/AccessDenied";
        options.Cookie.Name = ".PharmaManager.Auth";
        options.Cookie.HttpOnly = true;
        options.Cookie.SameSite = SameSiteMode.Lax;
        options.Cookie.SecurePolicy = CookieSecurePolicy.SameAsRequest;
        options.ExpireTimeSpan = TimeSpan.FromHours(8);
        options.SlidingExpiration = true;
        options.Events.OnSigningIn = async context =>
        {
            var db = context.HttpContext.RequestServices.GetRequiredService<ApplicationDbContext>();
            var configuredHours = await db.ParametresSysteme
                .Where(setting => setting.Cle == "Security.SessionDurationHours")
                .Select(setting => setting.Valeur)
                .SingleOrDefaultAsync();
            if (int.TryParse(configuredHours, out var hours) && hours is >= 1 and <= 24)
            {
                context.Properties.ExpiresUtc = DateTimeOffset.UtcNow.AddHours(hours);
            }
        };
        options.Events.OnValidatePrincipal = async context =>
        {
            var userId = context.Principal?.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
            var role = context.Principal?.FindFirst(System.Security.Claims.ClaimTypes.Role)?.Value;
            var db = context.HttpContext.RequestServices.GetRequiredService<ApplicationDbContext>();
            var userIsActiveWithCurrentRole = int.TryParse(userId, out var id) &&
                await db.Utilisateurs.AnyAsync(user => user.Id == id && user.Actif && user.Role == role);
            if (!userIsActiveWithCurrentRole)
            {
                context.RejectPrincipal();
                await context.HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            }
        };
    });
builder.Services.AddAuthorization(options =>
{
    options.AddPolicy(AppPolicies.ManageUsers, policy => policy.RequireRole(AppRoles.Admin));
    options.AddPolicy(AppPolicies.ManageMedicaments, policy =>
        policy.RequireRole(AppRoles.Admin, AppRoles.Pharmacien));
    options.AddPolicy(AppPolicies.ManageCategories, policy =>
        policy.RequireRole(AppRoles.Admin, AppRoles.Pharmacien));
    options.AddPolicy(AppPolicies.SearchCategories, policy =>
        policy.RequireRole(AppRoles.Admin, AppRoles.Pharmacien));
    options.AddPolicy(AppPolicies.SearchMedicaments, policy =>
        policy.RequireRole(AppRoles.Admin, AppRoles.Pharmacien, AppRoles.Employe));
    options.AddPolicy(AppPolicies.PerformSales, policy =>
        policy.RequireRole(AppRoles.Admin, AppRoles.Pharmacien, AppRoles.Employe));
    options.AddPolicy(AppPolicies.ManageStock, policy =>
        policy.RequireRole(AppRoles.Admin, AppRoles.Pharmacien));
    options.AddPolicy(AppPolicies.ViewStock, policy =>
        policy.RequireRole(AppRoles.Admin, AppRoles.Pharmacien, AppRoles.Employe));
    options.AddPolicy(AppPolicies.ManageSuppliers, policy =>
        policy.RequireRole(AppRoles.Admin, AppRoles.Pharmacien));
    options.AddPolicy(AppPolicies.ViewReports, policy =>
        policy.RequireRole(AppRoles.Admin, AppRoles.Pharmacien));
    options.AddPolicy(AppPolicies.ManageSettings, policy => policy.RequireRole(AppRoles.Admin));
});

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
    await db.Database.MigrateAsync();
}
await BootstrapAdminSeeder.SeedAsync(app.Services, builder.Configuration);
if (app.Environment.IsDevelopment())
{
    await DemoCatalogSeeder.SeedAsync(app.Services);
    await DemoOperationsSeeder.SeedAsync(app.Services);
}

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();

app.MapStaticAssets();
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Dashboard}/{action=Index}/{id?}");
app.MapRazorPages()
   .WithStaticAssets();

app.Run();
