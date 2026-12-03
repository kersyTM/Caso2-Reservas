
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Reservas.Abstracciones;
using Reservas.Datos;
using Reservas.Flujo;
using Reservas.Web.Seguridad;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();

// Identificador único para esta ejecución de la aplicación.
var appInstance = new AppInstance();
builder.Services.AddSingleton(appInstance);

builder.Services
    .AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(o =>
    {
        o.LoginPath = "/Cuenta/Ingresar";
        o.AccessDeniedPath = "/Cuenta/Denegado";

        o.ExpireTimeSpan = TimeSpan.FromMinutes(30);
        o.SlidingExpiration = false;

        o.Cookie.HttpOnly = true;
        o.Cookie.SameSite = SameSiteMode.Lax;

        // Rechazar cookies creadas por ejecuciones anteriores.
        o.Events.OnValidatePrincipal = async context =>
        {
            var instanciaCookie = context.Principal?
                .FindFirst("AppInstance")?.Value;

            if (instanciaCookie != appInstance.Id)
            {
                context.RejectPrincipal();

                await context.HttpContext.SignOutAsync(
                    CookieAuthenticationDefaults.AuthenticationScheme);
            }
        };
    });

builder.Services.AddAuthorization(o =>
    o.FallbackPolicy = new AuthorizationPolicyBuilder()
        .RequireAuthenticatedUser()
        .Build());

builder.Services.AddDatos();
builder.Services.AddFlujo();

var app = builder.Build();

// Usuarios de demostración.
using (var alcance = app.Services.CreateScope())
{
    var cuentas = alcance.ServiceProvider.GetRequiredService<IServicioCuentas>();

    cuentas.Registrar(
        "admin@reservas.local",
        "Administrador",
        app.Configuration["Semilla:ClaveAdmin"]!,
        RolUsuario.Admin);

    cuentas.Registrar(
        "ana@reservas.local",
        "Ana Estudiante",
        app.Configuration["Semilla:ClaveEstudiante"]!,
        RolUsuario.Estudiante);

    cuentas.Registrar(
        "luis@reservas.local",
        "Luis Estudiante",
        app.Configuration["Semilla:ClaveEstudiante"]!,
        RolUsuario.Estudiante);
}

app.UseDeveloperExceptionPage();

app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Salas}/{action=Index}/{id?}");

app.Run();
