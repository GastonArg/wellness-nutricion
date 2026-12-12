using System.ComponentModel.DataAnnotations;
using System.Globalization;
using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using WellnessNutricion.Api.Data;

namespace WellnessNutricion.Api.Services;

public class OpcionesSesionPortal
{
    public const string Seccion = "SesionPortal";

    // HU-02 CA-04: tiempo sin actividad después del cual la sesión vence.
    [Range(1, 1440)]
    public int MinutosInactividad { get; set; } = 30;
}

// Sesión de las administradoras: cookie HttpOnly con vencimiento por inactividad (HU-02).
public static class SesionPortal
{
    public static IServiceCollection AddSesionPortal(
        this IServiceCollection services, IConfiguration configuracion, bool esDesarrollo)
    {
        services.AddOptions<OpcionesGoogle>()
            .Bind(configuracion.GetSection(OpcionesGoogle.Seccion))
            .ValidateDataAnnotations()
            .ValidateOnStart();
        services.AddOptions<OpcionesSesionPortal>()
            .Bind(configuracion.GetSection(OpcionesSesionPortal.Seccion))
            .ValidateDataAnnotations()
            .ValidateOnStart();
        services.AddSingleton<IVerificadorGoogle, VerificadorGoogle>();

        services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme).AddCookie();
        services.AddOptions<CookieAuthenticationOptions>(CookieAuthenticationDefaults.AuthenticationScheme)
            .Configure<IOptions<OpcionesSesionPortal>>((cookie, sesion) =>
            {
                cookie.Cookie.Name = "wn_portal";
                cookie.Cookie.HttpOnly = true;
                cookie.Cookie.SameSite = SameSiteMode.Strict;
                cookie.Cookie.SecurePolicy = esDesarrollo
                    ? CookieSecurePolicy.SameAsRequest
                    : CookieSecurePolicy.Always;
                cookie.ExpireTimeSpan = TimeSpan.FromMinutes(sesion.Value.MinutosInactividad);
                cookie.SlidingExpiration = true;

                // Es una API: responde con el código de error y la pantalla lleva al ingreso.
                cookie.Events.OnRedirectToLogin = c => Responder(c, StatusCodes.Status401Unauthorized);
                cookie.Events.OnRedirectToAccessDenied = c => Responder(c, StatusCodes.Status403Forbidden);

                // Por defecto solo se renueva pasada la mitad del plazo, y la sesión podría
                // vencer antes de cumplirse el tiempo de inactividad. Se renueva siempre.
                cookie.Events.OnCheckSlidingExpiration = c =>
                {
                    c.ShouldRenew = true;
                    return Task.CompletedTask;
                };

                cookie.Events.OnValidatePrincipal = RechazarSiNoEstaActiva;
            });

        // Todo pide sesión salvo lo marcado con [AllowAnonymous]: si alguien agrega un
        // endpoint y se olvida de protegerlo, queda cerrado.
        services.AddAuthorization(opciones =>
            opciones.FallbackPolicy = new AuthorizationPolicyBuilder().RequireAuthenticatedUser().Build());

        return services;
    }

    public static ClaimsPrincipal CrearIdentidad(int administradorId) =>
        new(new ClaimsIdentity(
            [new Claim(ClaimTypes.NameIdentifier, administradorId.ToString(CultureInfo.InvariantCulture))],
            CookieAuthenticationDefaults.AuthenticationScheme));

    // Autora de la acción, para RegistroActividad e HistorialAccion.
    public static int AdministradorId(this ClaimsPrincipal usuario) =>
        int.Parse(usuario.FindFirstValue(ClaimTypes.NameIdentifier)!, CultureInfo.InvariantCulture);

    private static Task Responder(RedirectContext<CookieAuthenticationOptions> contexto, int codigo)
    {
        contexto.Response.StatusCode = codigo;
        return Task.CompletedTask;
    }

    // Si se desactiva a una administradora, su sesión abierta deja de servir enseguida.
    private static async Task RechazarSiNoEstaActiva(CookieValidatePrincipalContext contexto)
    {
        var id = contexto.Principal!.AdministradorId();
        var db = contexto.HttpContext.RequestServices.GetRequiredService<ApplicationDbContext>();

        if (!await db.Administradores.AnyAsync(
                a => a.Id == id && a.EstaActivo, contexto.HttpContext.RequestAborted))
        {
            contexto.RejectPrincipal();
            await contexto.HttpContext.SignOutAsync();
        }
    }
}
