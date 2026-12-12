using System.ComponentModel.DataAnnotations;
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
    // Panel completo: indicadores, catálogos y todos los clientes (HU-03).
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

        var catalogos = new CatalogosRespuesta(
            await db.EstadosCliente.AsNoTracking().OrderBy(e => e.Orden)
                .Select(e => new OpcionRespuesta(e.Id, e.Descripcion)).ToListAsync(ct),
            await db.Planes.AsNoTracking().Where(p => p.EstaActivo).OrderBy(p => p.Orden)
                .Select(p => new OpcionRespuesta(p.Id, p.Nombre)).ToListAsync(ct),
            await db.Fenotipos.AsNoTracking().Where(f => f.EstaActivo).OrderBy(f => f.Id)
                .Select(f => new OpcionRespuesta(f.Id, f.Descripcion)).ToListAsync(ct),
            await db.Objetivos.AsNoTracking().Where(o => o.EstaActivo).OrderBy(o => o.Orden)
                .Select(o => new OpcionRespuesta(o.Id, o.Descripcion)).ToListAsync(ct));

        // Como en el prototipo, quien finalizó sin pagar no suma como pago pendiente.
        var indicadores = new IndicadoresRespuesta(
            filas.Count,
            filas.Count(c => c.EstadoId == EstadoCliente.ActivoId),
            filas.Count(c => c.EstadoId == EstadoCliente.InscriptoId),
            filas.Count(c => !c.PagoRecibido && c.EstadoId != EstadoCliente.FinalizadoId));

        return new PanelClientesRespuesta(
            indicadores,
            catalogos,
            filas.Select(c => new ClienteFilaRespuesta(
                c.Id, c.Nombre, c.Fenotipo, c.Email, c.Telefono, c.Plan, c.EstadoId,
                EstadoVisible.Calcular(c.PagoRecibido, c.EstadoId), c.Ultima, c.Proxima)).ToList());
    }

    // POST: api/clientes
    // Alta manual (HU-04). El estado inicial es libre, aunque no haya pago (regla 4.2).
    [HttpPost]
    public async Task<ActionResult<ClienteCreadoRespuesta>> Crear(
        AltaClienteSolicitud alta, CancellationToken ct)
    {
        var telefono = Telefono.Normalizar(alta.CodigoArea, alta.NumeroTelefono);
        if (telefono is null)
        {
            ModelState.AddModelError(nameof(Telefono), Telefono.MensajeError(alta.CodigoArea, alta.NumeroTelefono));
        }

        if (FechaNacimiento.Validar(alta.FechaNacimiento, FechaArgentina.Hoy()) is { } errorFecha)
        {
            ModelState.AddModelError(nameof(alta.FechaNacimiento), errorFecha);
        }

        var estadoId = alta.EstadoId ?? EstadoCliente.InscriptoId;
        var estado = await db.EstadosCliente.AsNoTracking().SingleOrDefaultAsync(e => e.Id == estadoId, ct);
        if (estado is null)
        {
            ModelState.AddModelError(nameof(alta.EstadoId), "El estado elegido no es válido.");
        }

        if (alta.PlanId is { } planId && !await db.Planes.AnyAsync(p => p.Id == planId && p.EstaActivo, ct))
        {
            ModelState.AddModelError(nameof(alta.PlanId), "El plan elegido no es válido.");
        }

        if (alta.FenotipoId is { } fenotipoId
            && !await db.Fenotipos.AnyAsync(f => f.Id == fenotipoId && f.EstaActivo, ct))
        {
            ModelState.AddModelError(nameof(alta.FenotipoId), "El fenotipo elegido no es válido.");
        }

        if (alta.ObjetivoId is { } objetivoId
            && !await db.Objetivos.AnyAsync(o => o.Id == objetivoId && o.EstaActivo, ct))
        {
            ModelState.AddModelError(nameof(alta.ObjetivoId), "El objetivo elegido no es válido.");
        }

        if (!ModelState.IsValid)
        {
            return ValidationProblem(ModelState);
        }

        var email = alta.Email.Trim().ToLowerInvariant();
        if (await BuscarPorEmailAsync(email, ct) is { } existente)
        {
            return Conflict(existente);
        }

        var ahora = DateTime.UtcNow;
        var cliente = new Cliente
        {
            Nombre = alta.Nombre.Trim(),
            Email = email,
            Telefono = telefono!,
            FechaNacimiento = alta.FechaNacimiento,
            ObjetivoId = alta.ObjetivoId,
            FenotipoId = alta.FenotipoId,
            PlanId = alta.PlanId,
            EstadoId = estadoId,
            FechaInscripcion = alta.FechaInscripcion ?? FechaArgentina.Hoy(),
            Observacion = string.IsNullOrWhiteSpace(alta.Observacion) ? null : alta.Observacion.Trim(),
            Origen = OrigenCliente.Manual,
            CreadoEn = ahora,
        };
        db.Clientes.Add(cliente);
        db.RegistrosActividad.Add(new RegistroActividad
        {
            Cliente = cliente,
            AdministradorId = User.AdministradorId(),
            Descripcion = $"Persona agregada (estado inicial: {estado!.Descripcion})",
            CreadoEn = ahora,
        });

        try
        {
            await db.SaveChangesAsync(ct);
        }
        catch (DbUpdateException)
        {
            // El mismo correo se pudo cargar en paralelo (otra administradora o el test).
            db.ChangeTracker.Clear();
            if (await BuscarPorEmailAsync(email, ct) is { } cargadoRecien)
            {
                return Conflict(cargadoRecien);
            }

            throw;
        }

        return StatusCode(StatusCodes.Status201Created, new ClienteCreadoRespuesta(cliente.Id));
    }

    private Task<ClienteExistenteRespuesta?> BuscarPorEmailAsync(string email, CancellationToken ct) =>
        db.Clientes.AsNoTracking()
            .Where(c => c.Email == email)
            .Select(c => new ClienteExistenteRespuesta(c.Id, c.Nombre))
            .SingleOrDefaultAsync(ct);
}

public record AltaClienteSolicitud(
    [Required(ErrorMessage = "Ingresá el nombre y apellido.")]
    [MaxLength(150, ErrorMessage = "El nombre es demasiado largo.")]
    string Nombre,

    [Required(ErrorMessage = "Ingresá el correo electrónico.")]
    [EmailAddress(ErrorMessage = "Ingresá un correo electrónico válido.")]
    [MaxLength(150, ErrorMessage = "El correo es demasiado largo.")]
    string Email,

    // Se validan juntos (regla 4.8); el error vuelve en "telefono".
    string? CodigoArea,
    string? NumeroTelefono,

    int? FenotipoId,
    int? PlanId,
    int? EstadoId,
    DateOnly? FechaInscripcion,
    DateOnly? FechaNacimiento,
    int? ObjetivoId,

    [MaxLength(4000, ErrorMessage = "Las observaciones son demasiado largas.")]
    string? Observacion);

public record ClienteCreadoRespuesta(Guid Id);

// Ya hay un cliente con ese correo: la pantalla ofrece abrirlo.
public record ClienteExistenteRespuesta(Guid Id, string Nombre);

public record PanelClientesRespuesta(
    IndicadoresRespuesta Indicadores,
    CatalogosRespuesta Catalogos,
    List<ClienteFilaRespuesta> Clientes);

public record IndicadoresRespuesta(int Total, int Activos, int Inscriptos, int PagoPendiente);

public record CatalogosRespuesta(
    List<OpcionRespuesta> Estados,
    List<OpcionRespuesta> Planes,
    List<OpcionRespuesta> Fenotipos,
    List<OpcionRespuesta> Objetivos);

public record OpcionRespuesta(int Id, string Descripcion);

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
