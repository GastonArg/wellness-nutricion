using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using WellnessNutricion.Api.Data;
using WellnessNutricion.Api.Models;
using WellnessNutricion.Api.Services;

namespace WellnessNutricion.Api.Controllers;

// Ingreso de las administradoras al Portal con su cuenta de Google (HU-02).
[ApiController]
[Route("api/sesion")]
public class SesionController(
    ApplicationDbContext db,
    IVerificadorGoogle google,
    IOptions<OpcionesGoogle> opcionesGoogle,
    IOptions<OpcionesSesionPortal> opcionesSesion) : ControllerBase
{
    public const string PoliticaIngreso = "ingreso-portal";

    // Lo que necesita la pantalla de ingreso para mostrar el botón de Google.
    [AllowAnonymous]
    [HttpGet("configuracion")]
    public ConfiguracionIngresoRespuesta ObtenerConfiguracion() =>
        new(opcionesGoogle.Value.ClientId);

    [HttpGet]
    public async Task<SesionRespuesta> Obtener(CancellationToken ct)
    {
        var id = User.AdministradorId();
        return Respuesta(await db.Administradores.AsNoTracking().SingleAsync(a => a.Id == id, ct));
    }

    [AllowAnonymous]
    [EnableRateLimiting(PoliticaIngreso)]
    [HttpPost("google")]
    public async Task<ActionResult<SesionRespuesta>> IngresarConGoogle(
        IngresoGoogleSolicitud solicitud, CancellationToken ct)
    {
        var email = await google.ObtenerEmailAsync(solicitud.Credencial);
        if (email is null)
        {
            return Unauthorized(new { mensaje = "No pudimos verificar tu cuenta de Google. Probá de nuevo." });
        }

        var emailNormalizado = email.ToLowerInvariant();
        var administrador = await db.Administradores.AsNoTracking()
            .SingleOrDefaultAsync(a => a.EstaActivo && a.Email.ToLower() == emailNormalizado, ct);

        // Mismo mensaje si no existe o está inactiva: no se revela quién integra el equipo.
        if (administrador is null)
        {
            return StatusCode(StatusCodes.Status403Forbidden,
                new { mensaje = "Esta cuenta de Google no tiene acceso al Portal." });
        }

        await HttpContext.SignInAsync(SesionPortal.CrearIdentidad(administrador.Id));
        return Respuesta(administrador);
    }

    [AllowAnonymous]
    [HttpDelete]
    public async Task<IActionResult> Cerrar()
    {
        await HttpContext.SignOutAsync();
        return NoContent();
    }

    private SesionRespuesta Respuesta(Administrador a) =>
        new(a.Nombre, a.NombreCompleto, a.Matricula, opcionesSesion.Value.MinutosInactividad);
}

public record IngresoGoogleSolicitud([Required] string Credencial);

public record ConfiguracionIngresoRespuesta(string GoogleClientId);

public record SesionRespuesta(
    string Nombre, string? NombreCompleto, string? Matricula, int MinutosInactividad);
