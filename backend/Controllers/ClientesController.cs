using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WellnessNutricion.Api.Data;
using WellnessNutricion.Api.Models;
using WellnessNutricion.Api.Services;

namespace WellnessNutricion.Api.Controllers;

// Clientes en el Portal (spec 03). Pide sesión por la política general (HU-02).
[ApiController]
[Route("api/clientes")]
public class ClientesController(ApplicationDbContext db) : ControllerBase
{
    // GET: api/clientes
    // Panel completo: indicadores, estados para el filtro y todos los clientes (HU-03).
    // Son decenas de clientes: la búsqueda y el filtro se resuelven en la pantalla.
    [HttpGet]
    public async Task<PanelClientesRespuesta> GetPanel(CancellationToken ct)
    {
        var filas = await db.Clientes
            .AsNoTracking()
            .OrderByDescending(c => c.FechaInscripcion)
            .ThenByDescending(c => c.CreadoEn)
            .Select(c => new
            {
                c.Id,
                c.Nombre,
                c.Email,
                c.Telefono,
                c.EstadoId,
                c.PagoRecibido,
                Fenotipo = c.Fenotipo == null ? null : c.Fenotipo.Descripcion,
                Plan = c.Plan == null ? null : c.Plan.Nombre,
                Ultima = db.HistorialAcciones
                    .Where(h => h.ClienteId == c.Id && h.FechaRealizada != null)
                    .OrderByDescending(h => h.FechaRealizada)
                    .ThenByDescending(h => h.CreadoEn)
                    .Select(h => new AccionRespuesta(h.Accion.Descripcion, h.FechaRealizada))
                    .FirstOrDefault(),
                Proxima = db.HistorialAcciones
                    .Where(h => h.ClienteId == c.Id && h.FechaRealizada == null)
                    .Select(h => new AccionRespuesta(h.Accion.Descripcion, h.FechaProgramada))
                    .FirstOrDefault(),
            })
            .ToListAsync(ct);

        var estados = await db.EstadosCliente
            .AsNoTracking()
            .OrderBy(e => e.Orden)
            .Select(e => new EstadoRespuesta(e.Id, e.Descripcion))
            .ToListAsync(ct);

        // Como en el prototipo, quien finalizó sin pagar no suma como pago pendiente.
        var indicadores = new IndicadoresRespuesta(
            filas.Count,
            filas.Count(c => c.EstadoId == EstadoCliente.ActivoId),
            filas.Count(c => c.EstadoId == EstadoCliente.InscriptoId),
            filas.Count(c => !c.PagoRecibido && c.EstadoId != EstadoCliente.FinalizadoId));

        return new PanelClientesRespuesta(
            indicadores,
            estados,
            filas.Select(c => new ClienteFilaRespuesta(
                c.Id, c.Nombre, c.Fenotipo, c.Email, c.Telefono, c.Plan, c.EstadoId,
                EstadoVisible.Calcular(c.PagoRecibido, c.EstadoId), c.Ultima, c.Proxima)).ToList());
    }
}

public record PanelClientesRespuesta(
    IndicadoresRespuesta Indicadores,
    List<EstadoRespuesta> Estados,
    List<ClienteFilaRespuesta> Clientes);

public record IndicadoresRespuesta(int Total, int Activos, int Inscriptos, int PagoPendiente);

public record EstadoRespuesta(int Id, string Descripcion);

public record ClienteFilaRespuesta(
    Guid Id,
    string Nombre,
    string? Fenotipo,
    string Email,
    string Telefono,
    string? Plan,
    int EstadoId,
    string EstadoVisible,
    AccionRespuesta? UltimaAccion,
    AccionRespuesta? ProximaAccion);

// Fecha: la realizada (última acción) o la programada (próxima).
public record AccionRespuesta(string Descripcion, DateOnly? Fecha);
