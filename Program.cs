using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.HttpOverrides;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using SistemaTesis.Data;
using SistemaTesis.Models;
using SistemaTesis.Services;

// 1. Activar el comportamiento heredado de timestamps para PostgreSQL (evita error UTC con DateTime)
AppContext.SetSwitch("Npgsql.EnableLegacyTimestampBehavior", true);

var builder = WebApplication.CreateBuilder(args);

// 2. Configurar DbContext usando "PostgresConnection" y la convención snake_case para PostgreSQL
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("PostgresConnection"))
           .UseSnakeCaseNamingConvention());

// 3. Registrar Servicios
builder.Services.AddScoped<ITesisService, TesisService>();
builder.Services.AddControllersWithViews();

// 4. Configurar Autenticación con Cookies nativa de ASP.NET Core
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/Cuenta/Login";
        options.LogoutPath = "/Cuenta/Logout";
        options.AccessDeniedPath = "/Cuenta/AccesoDenegado";
        options.ExpireTimeSpan = TimeSpan.FromHours(8);
        options.SlidingExpiration = true;
        options.Cookie.HttpOnly = true;
        options.Cookie.SameSite = SameSiteMode.Lax;
        options.Cookie.SecurePolicy = CookieSecurePolicy.SameAsRequest;
    });

// 5. Configurar soporte para Proxy Inverso (Nginx / IIS / Apache en hosting institucional)
builder.Services.Configure<ForwardedHeadersOptions>(options =>
{
    options.ForwardedHeaders = ForwardedHeaders.XForwardedFor | ForwardedHeaders.XForwardedProto;
    options.KnownIPNetworks.Clear();
    options.KnownProxies.Clear();
});

var app = builder.Build();

// 6. Creación automática y seeder seguro de usuarios (Admin y Consulta)
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    try
    {
        var context = services.GetRequiredService<ApplicationDbContext>();

        const string sqlCrearTabla = @"
            CREATE TABLE IF NOT EXISTS usuario (
                id_usuario SERIAL PRIMARY KEY,
                nombre_completo VARCHAR(150) NOT NULL,
                correo VARCHAR(150) NOT NULL,
                password_hash TEXT NOT NULL,
                rol VARCHAR(30) NOT NULL,
                activo BOOLEAN NOT NULL DEFAULT TRUE,
                fecha_creacion TIMESTAMP WITHOUT TIME ZONE NOT NULL DEFAULT CURRENT_TIMESTAMP
            );
            CREATE UNIQUE INDEX IF NOT EXISTS ix_usuario_correo_lower ON usuario (LOWER(correo));
        ";
        context.Database.ExecuteSqlRaw(sqlCrearTabla);

        if (!context.Usuarios.Any())
        {
            var hasher = new PasswordHasher<Usuario>();
            var seedSection = builder.Configuration.GetSection("SeedUsers");

            var admin = new Usuario
            {
                Correo = seedSection["AdminEmail"] ?? "admin@ejemplo.edu",
                NombreCompleto = seedSection["AdminName"] ?? "Administrador Demo",
                Rol = "Admin",
                Activo = true,
                FechaCreacion = DateTime.Now
            };
            admin.PasswordHash = hasher.HashPassword(admin, seedSection["AdminPassword"] ?? "AdminDemo2026!");

            var consulta = new Usuario
            {
                Correo = seedSection["ConsultaEmail"] ?? "consulta@ejemplo.edu",
                NombreCompleto = seedSection["ConsultaName"] ?? "Usuario Consulta Demo",
                Rol = "Consulta",
                Activo = true,
                FechaCreacion = DateTime.Now
            };
            consulta.PasswordHash = hasher.HashPassword(consulta, seedSection["ConsultaPassword"] ?? "ConsultaDemo2026!");

            context.Usuarios.AddRange(admin, consulta);
            context.SaveChanges();

            var logger = services.GetRequiredService<ILogger<Program>>();
            logger.LogInformation("Tabla 'usuario' verificada y cuentas iniciales creadas exitosamente.");
        }
    }
    catch (Exception ex)
    {
        var logger = services.GetRequiredService<ILogger<Program>>();
        logger.LogWarning(ex, "No se pudo inicializar la tabla 'usuario' o el seeder en PostgreSQL. Verifique los permisos o la conexión.");
    }
}

// 7. Configurar el pipeline HTTP
app.UseForwardedHeaders();

// Soporte opcional si el host institucional aloja la app en una subruta (ej. /sistematesis)
var pathBase = builder.Configuration["PathBase"];
if (!string.IsNullOrWhiteSpace(pathBase))
{
    app.UsePathBase(pathBase);
}

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();