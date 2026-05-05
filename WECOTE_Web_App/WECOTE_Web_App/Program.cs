using BuisnessLogic.Data;
using BuisnessLogic.Services;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.AspNetCore.HttpOverrides;

// --- 0. NETZWERK-FIXES ---
// Deaktiviert IPv6 für Npgsql, falls es zu Netzwerk-Verzögerungen auf Railway kommt
AppContext.SetSwitch("Npgsql.EnableIPv6Support", false);

var builder = WebApplication.CreateBuilder(args);

// --- 1. CONNECTION STRING LOGIK ---
string connectionString;
if (builder.Environment.IsProduction())
{
    var host = Environment.GetEnvironmentVariable("PGHOST") ?? Environment.GetEnvironmentVariable("POSTGRES_HOST");
    var port = Environment.GetEnvironmentVariable("PGPORT") ?? Environment.GetEnvironmentVariable("POSTGRES_PORT") ?? "5432";
    var database = Environment.GetEnvironmentVariable("PGDATABASE") ?? Environment.GetEnvironmentVariable("POSTGRES_DB");
    var user = Environment.GetEnvironmentVariable("PGUSER") ?? Environment.GetEnvironmentVariable("POSTGRES_USER");
    var password = Environment.GetEnvironmentVariable("PGPASSWORD") ?? Environment.GetEnvironmentVariable("POSTGRES_PASSWORD");

    // SICHERHEIT: Falls Railway fälschlicherweise 8080 in PGPORT injiziert, korrigieren wir das auf den DB-Standard
    if (port == "8080") port = "5432";

    if (string.IsNullOrEmpty(host))
    {
        throw new InvalidOperationException("Datenbank-Variablen fehlen! Prüfe die Railway-Einstellungen.");
    }

    connectionString = $"Host={host};Port={port};Database={database};Username={user};Password={password};SSL Mode=Require;Trust Server Certificate=true";
}
else
{
    connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
        ?? throw new InvalidOperationException("Lokal: Connection string 'DefaultConnection' fehlt in appsettings.json.");
}

// --- 2. SERVICES KONFIGURATION ---

// FIX: Forwarded Headers für Railway (Reverse Proxy)
// Damit die App weiß, dass sie trotz internem Port 8080 eigentlich über HTTPS (443) läuft
builder.Services.Configure<ForwardedHeadersOptions>(options =>
{
    options.ForwardedHeaders = ForwardedHeaders.XForwardedFor | ForwardedHeaders.XForwardedProto;
    options.KnownNetworks.Clear();
    options.KnownProxies.Clear();
});

builder.Services.AddDbContext<ApplicationDbContext>(options =>
{
    if (builder.Environment.IsProduction())
    {
        options.UseNpgsql(connectionString);
    }
    else
    {
        options.UseSqlServer(connectionString);
    }
    options.ConfigureWarnings(w => w.Ignore(RelationalEventId.PendingModelChangesWarning));
});

builder.Services.AddDatabaseDeveloperPageExceptionFilter();

builder.Services.AddDefaultIdentity<IdentityUser>(options => {
    options.SignIn.RequireConfirmedAccount = false;
    options.Lockout.AllowedForNewUsers = false;
})
.AddEntityFrameworkStores<ApplicationDbContext>();

builder.Services.AddControllersWithViews();
builder.Services.AddScoped<ParkingGarageService>();
builder.Services.AddScoped<ParkingSpaceService>();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// --- 3. MIDDLEWARE PIPELINE ---

// WICHTIG: Muss ganz oben stehen, um Proxy-Header (HTTPS) korrekt zu verarbeiten
app.UseForwardedHeaders();

// Automatische Migrationen
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
    db.Database.Migrate();
}

if (app.Environment.IsDevelopment())
{
    app.UseMigrationsEndPoint();
    app.UseHttpsRedirection(); // Lokal okay
}
else
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
    // HINWEIS: In Production KEIN app.UseHttpsRedirection().
    // Railway terminiert SSL auf dem Proxy. Die App intern läuft auf HTTP.
}

app.UseStaticFiles();
app.UseRouting();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");
app.MapRazorPages();

app.Run();