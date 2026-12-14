using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WellnessNutricion.Api.Data;

namespace WellnessNutricion.Api.Controllers;

// Planes y precios de la landing (HU-13), todo desde el catálogo.
[ApiController]
[AllowAnonymous]
[Route("api/planes")]
public class PlanesController : ControllerBase
{
    private readonly ApplicationDbContext _db;

    public PlanesController(ApplicationDbContext db)
    {
        _db = db;
    }

    // GET: api/planes
    [HttpGet]
    public async Task<ActionResult<List<PlanRespuesta>>> GetPlanes(CancellationToken ct)
    {
        var planes = await _db.Planes
            .AsNoTracking()
            .Where(p => p.EstaActivo)
            .OrderBy(p => p.Orden ?? int.MaxValue).ThenBy(p => p.Id)
            .Select(p => new
            {
                Plan = p,
                Prestaciones = p.Detalles
                    .Where(d => d.EstaActivo && d.DetallePlan.EstaActivo)
                    .OrderBy(d => d.Orden ?? int.MaxValue).ThenBy(d => d.Id)
                    .Select(d => new { d.DetallePlanId, d.DetallePlan.Nombre })
                    .ToList(),
            })
            .ToListAsync(ct);

        var respuesta = new List<PlanRespuesta>();
        for (var i = 0; i < planes.Count; i++)
        {
            var (plan, prestaciones) = (planes[i].Plan, planes[i].Prestaciones);

            // Si trae todo lo del plan anterior, se resume ("Todo lo del plan Esencial")
            // y se listan solo las prestaciones que agrega.
            string? incluyePlan = null;
            if (i > 0 && planes[i - 1].Prestaciones.Count > 0)
            {
                var anteriores = planes[i - 1].Prestaciones.Select(p => p.DetallePlanId).ToHashSet();
                if (anteriores.IsSubsetOf(prestaciones.Select(p => p.DetallePlanId)))
                {
                    incluyePlan = planes[i - 1].Plan.Nombre;
                    prestaciones = prestaciones.Where(p => !anteriores.Contains(p.DetallePlanId)).ToList();
                }
            }

            respuesta.Add(new PlanRespuesta(
                plan.Codigo,
                plan.Nombre,
                plan.Subtitulo,
                plan.Precio,
                plan.Moneda,
                plan.LeyendaPeriodo,
                plan.EsDestacado,
                incluyePlan,
                prestaciones.Select(p => p.Nombre).ToList()));
        }

        return respuesta;
    }
}

// Precio nulo = a definir ("Consultar").
public record PlanRespuesta(
    string Codigo,
    string Nombre,
    string? Subtitulo,
    decimal? Precio,
    string? Moneda,
    string? Leyenda,
    bool EsDestacado,
    string? IncluyePlan,
    List<string> Prestaciones);
