using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WellnessNutricion.Api.Data;
using WellnessNutricion.Api.Models;

namespace WellnessNutricion.Api.Controllers;

// Elección de plan desde la web (HU-18, modelo V5.0, 4.7). La persona se identifica solo con
// su TokenAcceso vigente, y la respuesta no incluye datos personales.
[ApiController]
[AllowAnonymous]
[Route("api/eleccion-plan/{token}")]
public class EleccionPlanController : ControllerBase
{
    private readonly ApplicationDbContext _db;

    public EleccionPlanController(ApplicationDbContext db)
    {
        _db = db;
    }

    // GET: api/eleccion-plan/{token}
    [HttpGet]
    public async Task<ActionResult<EleccionPlanRespuesta>> GetEleccion(string token, CancellationToken ct)
    {
        var cliente = await ClientePorTokenAsync(token, ct);
        return cliente is null ? EnlaceInvalido() : Respuesta(cliente);
    }

    // PUT: api/eleccion-plan/{token}
    // Guarda el plan si todavía no pagó. Elegir el mismo otra vez no cambia ni audita nada.
    [HttpPut]
    public async Task<ActionResult<EleccionPlanRespuesta>> Elegir(
        string token, EleccionPlanSolicitud eleccion, CancellationToken ct)
    {
        for (var intento = 1; ; intento++)
        {
            var cliente = await ClientePorTokenAsync(token, ct);
            if (cliente is null)
            {
                return EnlaceInvalido();
            }

            if (cliente.PagoRecibido)
            {
                return Conflict(new
                {
                    mensaje = "Tu pago ya está registrado. Para cambiar de plan, comunicate con el equipo.",
                });
            }

            var plan = await _db.Planes.SingleOrDefaultAsync(p => p.Codigo == eleccion.Plan && p.EstaActivo, ct);
            if (plan is null)
            {
                ModelState.AddModelError(nameof(eleccion.Plan), "Ese plan ya no está disponible. Elegí otro.");
                return ValidationProblem(ModelState);
            }

            if (cliente.PlanId == plan.Id)
            {
                return Respuesta(cliente);
            }

            var ahora = DateTime.UtcNow;
            _db.RegistrosActividad.Add(new RegistroActividad
            {
                ClienteId = cliente.Id,
                AdministradorId = null, // lo hizo la persona desde la web
                Descripcion = $"Plan: {cliente.Plan?.Nombre ?? "Sin definir"} → {plan.Nombre}",
                CreadoEn = ahora,
            });
            cliente.Plan = plan;
            cliente.ActualizadoEn = ahora;

            try
            {
                await _db.SaveChangesAsync(ct);
                return Respuesta(cliente);
            }
            catch (DbUpdateConcurrencyException) when (intento < 3)
            {
                // El equipo lo modificó justo ahora (quizás registró el pago): se vuelve a evaluar.
                _db.ChangeTracker.Clear();
            }
        }
    }

    private Task<Cliente?> ClientePorTokenAsync(string token, CancellationToken ct)
    {
        var ahora = DateTime.UtcNow;
        return _db.Clientes
            .Include(c => c.Plan)
            .SingleOrDefaultAsync(
                c => c.TokenAcceso == token && c.TokenVenceEn > ahora && c.EliminadoEn == null, ct);
    }

    private NotFoundObjectResult EnlaceInvalido() =>
        NotFound(new { mensaje = "El enlace no es válido o venció." });

    private static EleccionPlanRespuesta Respuesta(Cliente c) =>
        new(c.Plan?.Codigo, c.Plan?.Nombre, c.PagoRecibido);
}

public record EleccionPlanSolicitud(
    [Required(ErrorMessage = "Elegí un plan.")]
    string Plan);

// Plan nulo = todavía sin definir.
public record EleccionPlanRespuesta(string? PlanCodigo, string? PlanNombre, bool PagoRecibido);
