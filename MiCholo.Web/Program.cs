using Microsoft.AspNetCore.Http;
using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Authorization;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using MiCholo.Datos;
using MiCholo.Negocio;
using MiCholo.Web.Seguridad;

var builder = WebApplication.CreateBuilder(args);

// ---------- Base de datos (EF Core + SQL Server) ----------
string conexion = builder.Configuration.GetConnectionString("ConexionMiCholo");
builder.Services.AddDbContext<MiCholoContext>(o => o.UseSqlServer(conexion));

// ---------- Capa de negocio ----------
var opciones = builder.Configuration.GetSection("Negocio").Get<NegocioOpciones>() ?? new NegocioOpciones();
builder.Services.AddSingleton(opciones);
builder.Services.AddSingleton(new ControlIntentos(5, 10)); // 5 fallos = 10 minutos de bloqueo
builder.Services.AddScoped<AutenticacionService>();
builder.Services.AddScoped<UsuarioService>();
builder.Services.AddScoped<CatalogoService>();
builder.Services.AddScoped<InventarioService>();
builder.Services.AddScoped<VentaService>();
builder.Services.AddScoped<CompraService>();
builder.Services.AddScoped<ReporteService>();

// ---------- Seguridad: cookie de sesion, antiforgery y permisos por rol ----------
builder.Services
    .AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(o =>
    {
        o.LoginPath = "/Login";
        o.AccessDeniedPath = "/Login/AccesoDenegado";
        o.Cookie.Name = "MiCholo.Sesion";
        o.Cookie.HttpOnly = true;
        o.Cookie.SameSite = SameSiteMode.Lax;
        o.Cookie.SecurePolicy = CookieSecurePolicy.SameAsRequest;
        o.ExpireTimeSpan = TimeSpan.FromMinutes(30);
        o.SlidingExpiration = true;
    });
builder.Services.AddAntiforgery(o => o.HeaderName = "RequestVerificationToken");

builder.Services.AddControllersWithViews(o =>
{
    o.Filters.Add(new AuthorizeFilter());                       // todo requiere sesion, salvo [AllowAnonymous]
    o.Filters.Add<PermisoControladorFilter>();                  // RF-17: el rol debe tener permiso sobre el controlador
    o.Filters.Add(new AutoValidateAntiforgeryTokenAttribute()); // proteccion CSRF en todos los POST
})
.AddJsonOptions(o => o.JsonSerializerOptions.PropertyNamingPolicy = null); // se conserva PascalCase en el JSON

var app = builder.Build();

// ---------- Datos iniciales (solo si la base ya fue creada con Update-Database y esta vacia) ----------
using (var scope = app.Services.CreateScope())
{
    var log = scope.ServiceProvider.GetRequiredService<ILogger<Program>>();
    try
    {
        var db = scope.ServiceProvider.GetRequiredService<MiCholoContext>();
        if (await db.Database.CanConnectAsync() && (await db.Database.GetAppliedMigrationsAsync()).Count() > 0)
            await InicializadorDatos.EjecutarAsync(db);
        else
            log.LogWarning("La base de datos no esta creada. Ejecute en la Consola del Administrador de paquetes: Update-Database");
    }
    catch (Exception ex)
    {
        log.LogError(ex, "No se pudieron cargar los datos iniciales. Revise la cadena de conexion y ejecute Update-Database.");
    }
}

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.Use(async (context, next) =>
{
    // cabeceras de seguridad (RNF-06)
    context.Response.Headers["X-Content-Type-Options"] = "nosniff";
    context.Response.Headers["X-Frame-Options"] = "SAMEORIGIN";
    context.Response.Headers["Referrer-Policy"] = "same-origin";
    await next();
});

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();

app.MapControllerRoute(name: "default", pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
