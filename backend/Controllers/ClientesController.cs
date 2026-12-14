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
            .Where(c => c.EliminadoEn == null)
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
                NuevoDesdeWeb = c.RevisadoEn == null,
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
                .Select(o => new OpcionRespuesta(o.Id, o.Descripcion)).ToListAsync(ct),
            await db.TransicionesEstado.AsNoTracking().Where(t => t.EstaActivo).OrderBy(t => t.Id)
                .Select(t => new TransicionRespuesta(
                    t.EstadoOrigenId, t.EstadoDestinoId, t.Evento, t.RequiereConfirmacion)).ToListAsync(ct),
            await db.Acciones.AsNoTracking().Where(a => a.EstaActivo).OrderBy(a => a.Orden)
                .Select(a => new OpcionRespuesta(a.Id, a.Descripcion)).ToListAsync(ct));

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
                EstadoVisible.Calcular(c.PagoRecibido, c.EstadoId), c.Ultima, c.Proxima, c.NuevoDesdeWeb)).ToList());
    }

    // GET: api/clientes/{id}
    // Ficha completa (HU-05).
    [HttpGet("{id:guid}")]
    public async Task<ActionResult<ClienteDetalleRespuesta>> GetDetalle(Guid id, CancellationToken ct)
    {
        var c = await db.Clientes.AsNoTracking()
            .Include(x => x.Estado)
            .Include(x => x.Fenotipo)
            .Include(x => x.Plan)
            .Include(x => x.Objetivo)
            .SingleOrDefaultAsync(x => x.Id == id && x.EliminadoEn == null, ct);
        var pendiente = await db.HistorialAcciones.AsNoTracking()
            .Where(h => h.ClienteId == id && h.FechaRealizada == null)
            .Select(h => new ProximaAccionRespuesta(h.AccionId, h.Accion.Descripcion, h.FechaProgramada))
            .SingleOrDefaultAsync(ct);
        var ultima = await db.HistorialAcciones.AsNoTracking()
            .Where(h => h.ClienteId == id && h.FechaRealizada != null)
            .OrderByDescending(h => h.FechaRealizada)
            .ThenByDescending(h => h.CreadoEn)
            .Select(h => new AccionRespuesta(h.Accion.Descripcion, h.FechaRealizada))
            .FirstOrDefaultAsync(ct);

        return c is null
            ? NotFound()
            : new ClienteDetalleRespuesta(
                c.Id, c.Nombre, c.Email, c.Telefono,
                Opcion(c.Fenotipo?.Id, c.Fenotipo?.Descripcion),
                Opcion(c.Plan?.Id, c.Plan?.Nombre),
                Opcion(c.Objetivo?.Id, c.Objetivo?.Descripcion),
                c.EstadoId, c.Estado.Descripcion,
                EstadoVisible.Calcular(c.PagoRecibido, c.EstadoId),
                c.PagoRecibido, c.FechaPago, c.FechaInscripcion, c.FechaNacimiento,
                c.Observacion, c.Origen, ultima, pendiente, Version(c),
                c.RevisadoEn is null);
    }

    // GET: api/clientes/{id}/historial
    // Acciones de seguimiento y auditoría completas, de lo más nuevo a lo más viejo (HU-10).
    // La auditoría es de solo inserción: no hay forma de editarla ni borrarla, y la base lo rechaza.
    [HttpGet("{id:guid}/historial")]
    public async Task<ActionResult<HistorialRespuesta>> GetHistorial(Guid id, CancellationToken ct)
    {
        if (!await db.Clientes.AnyAsync(c => c.Id == id && c.EliminadoEn == null, ct))
        {
            return NotFound();
        }

        // Primero la pendiente, si hay.
        var acciones = await db.HistorialAcciones.AsNoTracking()
            .Where(h => h.ClienteId == id)
            .OrderBy(h => h.FechaRealizada != null)
            .ThenByDescending(h => h.FechaRealizada)
            .ThenByDescending(h => h.CreadoEn)
            .Select(h => new AccionHistorialRespuesta(
                h.Id, h.Accion.Descripcion, h.FechaRealizada, h.FechaProgramada,
                h.Administrador == null ? null : h.Administrador.Nombre))
            .ToListAsync(ct);

        var actividad = await db.RegistrosActividad.AsNoTracking()
            .Where(r => r.ClienteId == id)
            .OrderByDescending(r => r.CreadoEn)
            .ThenBy(r => r.Id)
            .Select(r => new ActividadRespuesta(
                r.Id, r.Administrador == null ? null : r.Administrador.Nombre, r.Descripcion, r.CreadoEn))
            .ToListAsync(ct);

        return new HistorialRespuesta(acciones, actividad);
    }

    // POST: api/clientes
    // Alta manual (HU-04). El estado inicial es libre, aunque no haya pago (regla 4.2).
    [HttpPost]
    public async Task<ActionResult<ClienteCreadoRespuesta>> Crear(
        AltaClienteSolicitud alta, CancellationToken ct)
    {
        var estadoId = alta.EstadoId ?? EstadoCliente.InscriptoId;
        var estado = await db.EstadosCliente.AsNoTracking().SingleOrDefaultAsync(e => e.Id == estadoId, ct);
        if (estado is null)
        {
            ModelState.AddModelError(nameof(alta.EstadoId), "El estado elegido no es válido.");
        }

        var datos = await ValidarAsync(alta, alta.FechaInscripcion ?? FechaArgentina.Hoy(), null, ct);
        if (datos is null)
        {
            return ValidationProblem(ModelState);
        }

        if (await BuscarPorEmailAsync(datos.Email, ct) is { } existente)
        {
            return Conflict(existente);
        }

        var ahora = DateTime.UtcNow;
        var cliente = new Cliente
        {
            EstadoId = estadoId,
            Origen = OrigenCliente.Manual,
            CreadoEn = ahora,
            RevisadoEn = ahora,
        };
        EdicionCliente.Aplicar(cliente, datos);
        db.Clientes.Add(cliente);
        Auditar(cliente, $"Persona agregada (estado inicial: {estado!.Descripcion})", ahora);

        try
        {
            await db.SaveChangesAsync(ct);
        }
        catch (DbUpdateException)
        {
            // El mismo correo se pudo cargar en paralelo (otra administradora o el test).
            if (await CorreoTomadoAsync(datos.Email, ct) is { } cargadoRecien)
            {
                return Conflict(cargadoRecien);
            }

            throw;
        }

        return StatusCode(StatusCodes.Status201Created, new ClienteCreadoRespuesta(cliente.Id));
    }

    // PUT: api/clientes/{id}
    // Edición de los datos (HU-05), registro del pago (HU-06), cambio de estado (HU-07) y
    // acciones de seguimiento: programar (HU-08) y registrar las realizadas (HU-09).
    // 409: el correo es de otro cliente. 412: alguien lo modificó desde que se abrió la ficha;
    // se avisa sin bloquear, y con Forzar = true se guarda igual. 428: el cambio de estado es una
    // excepción y falta ConfirmarEstado = true.
    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Editar(Guid id, EdicionClienteSolicitud edicion, CancellationToken ct)
    {
        var cliente = await db.Clientes
            .Include(c => c.Estado)
            .Include(c => c.Fenotipo)
            .Include(c => c.Plan)
            .Include(c => c.Objetivo)
            .SingleOrDefaultAsync(c => c.Id == id && c.EliminadoEn == null, ct);
        if (cliente is null)
        {
            return NotFound();
        }

        if (edicion.FechaInscripcion is null)
        {
            ModelState.AddModelError(nameof(edicion.FechaInscripcion), "Ingresá la fecha de inscripción.");
        }

        var hoy = FechaArgentina.Hoy();
        if (edicion.PagoRecibido == true && edicion.FechaPago > hoy)
        {
            ModelState.AddModelError(nameof(edicion.FechaPago), "La fecha de pago no puede ser futura.");
        }

        var estado = await db.EstadosCliente.SingleOrDefaultAsync(e => e.Id == edicion.EstadoId, ct);
        if (estado is null)
        {
            ModelState.AddModelError(nameof(edicion.EstadoId), "El estado elegido no es válido.");
        }

        var pendiente = await db.HistorialAcciones
            .Include(h => h.Accion)
            .SingleOrDefaultAsync(h => h.ClienteId == id && h.FechaRealizada == null, ct);
        var accion = await ValidarProximaAccionAsync(edicion, pendiente, ct);
        var ultimaAccion = await ValidarUltimaAccionAsync(edicion, hoy, ct);

        var datos = await ValidarAsync(edicion, edicion.FechaInscripcion ?? default, cliente, ct);
        if (datos is null)
        {
            return ValidationProblem(ModelState);
        }

        if (!edicion.Forzar && edicion.Version != Version(cliente))
        {
            return await ModificadoPorOtraAsync(id, edicion.Version, ct);
        }

        // Después de la versión: si otra persona ya la marcó, primero se avisa qué cambió.
        if (edicion.MarcarRealizadaId is { } marcadaId && marcadaId != pendiente?.AccionId)
        {
            ModelState.AddModelError(nameof(edicion.MarcarRealizadaId), pendiente is null
                ? "No hay una acción programada para marcar."
                : "La acción programada cambió. Volvé a abrir la ficha.");
            return ValidationProblem(ModelState);
        }

        if (datos.Email != cliente.Email && await BuscarPorEmailAsync(datos.Email, ct) is { } existente)
        {
            return Conflict(existente);
        }

        ResultadoCambioEstado? cambioEstado = null;
        if (estado!.Id != cliente.EstadoId)
        {
            // Cuenta el pago que llega en esta misma edición.
            cambioEstado = CambioEstado.Evaluar(
                cliente.Estado,
                estado,
                edicion.PagoRecibido!.Value,
                await db.TransicionesEstado.AsNoTracking().SingleOrDefaultAsync(
                    t => t.EstadoOrigenId == cliente.EstadoId && t.EstadoDestinoId == estado.Id && t.EstaActivo, ct));

            if (cambioEstado.Bloqueo is { } bloqueo)
            {
                ModelState.AddModelError(nameof(edicion.EstadoId), bloqueo);
                return ValidationProblem(ModelState);
            }

            if (cambioEstado.Confirmacion is { } confirmacion && !edicion.ConfirmarEstado)
            {
                return StatusCode(
                    StatusCodes.Status428PreconditionRequired, new ConfirmacionEstadoRespuesta(confirmacion));
            }
        }

        var cambios = EdicionCliente.Aplicar(cliente, datos);
        if (EdicionCliente.AplicarPago(cliente, edicion.PagoRecibido!.Value, edicion.FechaPago, hoy) is { } pago)
        {
            cambios.Add(pago);
        }

        if (cambioEstado is not null)
        {
            cliente.EstadoId = estado.Id;
            cambios.Add(cambioEstado.Auditoria);
        }

        var ahora = DateTime.UtcNow;
        if (edicion.MarcarRealizadaId is not null)
        {
            // Conserva FechaProgramada. Deja de ser la pendiente y libera la próxima.
            pendiente!.FechaRealizada = edicion.FechaRealizada ?? hoy;
            pendiente.AdministradorId = User.AdministradorId();
            // Entre varias del mismo día, la última es la que se registró después.
            pendiente.CreadoEn = ahora;
            cambios.Add(EdicionCliente.TextoAccionRealizada(pendiente.Accion, pendiente.FechaRealizada.Value));
            pendiente = null;
        }

        if (ultimaAccion is not null)
        {
            // Se hizo sin haberla programado: fila nueva, sin FechaProgramada.
            var fecha = edicion.FechaUltimaAccion ?? hoy;
            db.HistorialAcciones.Add(new HistorialAccion
            {
                ClienteId = id,
                AccionId = ultimaAccion.Id,
                FechaRealizada = fecha,
                AdministradorId = User.AdministradorId(),
                CreadoEn = ahora,
            });
            cambios.Add(EdicionCliente.TextoAccionRealizada(ultimaAccion, fecha));
        }

        if (ProgramarAccion(cliente, pendiente, accion, edicion.FechaProgramada, ahora) is { } programada)
        {
            cambios.Add(programada);
        }

        // Guardar, aunque no cambie nada, cuenta como revisado (HU-22).
        var revisado = MarcarRevisado(cliente, ahora);
        if (cambios.Count == 0 && !revisado)
        {
            return NoContent();
        }

        var versionLeida = Version(cliente);
        if (cambios.Count > 0)
        {
            cliente.ActualizadoEn = ahora;
        }

        foreach (var cambio in cambios)
        {
            Auditar(cliente, cambio, ahora);
        }

        try
        {
            await db.SaveChangesAsync(ct);
        }
        catch (DbUpdateConcurrencyException)
        {
            // Alguien guardó justo entre la lectura y la escritura.
            db.ChangeTracker.Clear();
            return await ModificadoPorOtraAsync(id, edicion.Version, ct);
        }
        catch (DbUpdateException)
        {
            if (await CorreoTomadoAsync(datos.Email, ct) is { } cargadoRecien && cargadoRecien.Id != id)
            {
                return Conflict(cargadoRecien);
            }

            // Dos guardados a la vez programaron una acción: la base admite una sola pendiente.
            if (await db.Clientes.AnyAsync(
                c => c.Id == id && (c.ActualizadoEn ?? c.CreadoEn) != versionLeida, ct))
            {
                return await ModificadoPorOtraAsync(id, edicion.Version, ct);
            }

            throw;
        }

        return NoContent();
    }

    // POST: api/clientes/{id}/revisado
    // Quita la etiqueta "Nuevo desde la web" sin editar (HU-22). Si ya estaba, no cambia nada.
    [HttpPost("{id:guid}/revisado")]
    public async Task<IActionResult> Revisar(Guid id, CancellationToken ct)
    {
        for (var intento = 1; ; intento++)
        {
            var cliente = await db.Clientes.SingleOrDefaultAsync(c => c.Id == id && c.EliminadoEn == null, ct);
            if (cliente is null)
            {
                return NotFound();
            }

            if (!MarcarRevisado(cliente, DateTime.UtcNow))
            {
                return NoContent();
            }

            try
            {
                await db.SaveChangesAsync(ct);
                return NoContent();
            }
            catch (DbUpdateConcurrencyException) when (intento < 3)
            {
                // Alguien lo modificó o lo revisó justo ahora: se vuelve a mirar.
                db.ChangeTracker.Clear();
            }
        }
    }

    // No cambia ActualizadoEn: revisar no pisa los datos que otra administradora esté editando.
    private bool MarcarRevisado(Cliente cliente, DateTime ahora)
    {
        if (cliente.RevisadoEn is not null)
        {
            return false;
        }

        cliente.RevisadoEn = ahora;
        Auditar(cliente, "Marcada como revisada", ahora);
        return true;
    }

    // DELETE: api/clientes/{id}
    // Baja lógica (HU-11): deja de verse en el Portal y se conserva todo.
    [HttpDelete("{id:guid}")]
    public Task<IActionResult> Eliminar(Guid id, CancellationToken ct) => CambiarBajaAsync(id, true, ct);

    // POST: api/clientes/{id}/restaurar
    // Deshace la baja; si no estaba eliminado, no cambia nada.
    [HttpPost("{id:guid}/restaurar")]
    public Task<IActionResult> Restaurar(Guid id, CancellationToken ct) => CambiarBajaAsync(id, false, ct);

    private async Task<IActionResult> CambiarBajaAsync(Guid id, bool eliminar, CancellationToken ct)
    {
        for (var intento = 1; ; intento++)
        {
            var cliente = await db.Clientes.SingleOrDefaultAsync(c => c.Id == id, ct);
            if (cliente is null || (eliminar && cliente.EliminadoEn is not null))
            {
                return NotFound();
            }

            if (!eliminar && cliente.EliminadoEn is null)
            {
                return NoContent();
            }

            var ahora = DateTime.UtcNow;
            cliente.EliminadoEn = eliminar ? ahora : null;
            cliente.ActualizadoEn = ahora;
            Auditar(cliente, eliminar ? "Persona eliminada" : "Persona restaurada", ahora);

            try
            {
                await db.SaveChangesAsync(ct);
                return NoContent();
            }
            catch (DbUpdateConcurrencyException) when (intento < 3)
            {
                // Alguien lo modificó justo ahora: se aplica sobre los datos nuevos.
                db.ChangeTracker.Clear();
            }
        }
    }

    // La acción elegida, o null si no hay (o si no es válida: el error queda en ModelState).
    // Una acción dada de baja solo se acepta si ya era la pendiente.
    private async Task<Accion?> ValidarProximaAccionAsync(
        EdicionClienteSolicitud edicion, HistorialAccion? pendiente, CancellationToken ct)
    {
        if (edicion.ProximaAccionId is not { } accionId)
        {
            if (edicion.FechaProgramada is not null)
            {
                ModelState.AddModelError(nameof(edicion.ProximaAccionId), "Elegí la acción a programar.");
            }

            return null;
        }

        var actualId = pendiente?.AccionId;
        var accion = await db.Acciones.SingleOrDefaultAsync(
            a => a.Id == accionId && (a.EstaActivo || a.Id == actualId), ct);
        if (accion is null)
        {
            ModelState.AddModelError(nameof(edicion.ProximaAccionId), "La acción elegida no es válida.");
        }

        if (edicion.FechaProgramada is null)
        {
            ModelState.AddModelError(nameof(edicion.FechaProgramada), "Ingresá la fecha programada.");
        }

        return accion;
    }

    // Fechas de lo realizado (HU-09) y acción hecha sin programar, o null si no se cargó ninguna.
    private async Task<Accion?> ValidarUltimaAccionAsync(
        EdicionClienteSolicitud edicion, DateOnly hoy, CancellationToken ct)
    {
        const string futura = "La fecha en que se realizó no puede ser futura.";
        if (edicion.MarcarRealizadaId is not null && edicion.FechaRealizada > hoy)
        {
            ModelState.AddModelError(nameof(edicion.FechaRealizada), futura);
        }

        if (edicion.FechaUltimaAccion > hoy)
        {
            ModelState.AddModelError(nameof(edicion.FechaUltimaAccion), futura);
        }

        if (edicion.UltimaAccionId is not { } accionId)
        {
            if (edicion.FechaUltimaAccion is not null)
            {
                ModelState.AddModelError(nameof(edicion.UltimaAccionId), "Elegí la acción realizada.");
            }

            return null;
        }

        var accion = await db.Acciones.SingleOrDefaultAsync(a => a.Id == accionId && a.EstaActivo, ct);
        if (accion is null)
        {
            ModelState.AddModelError(nameof(edicion.UltimaAccionId), "La acción elegida no es válida.");
        }

        return accion;
    }

    // Deja como pendiente la acción indicada, o ninguna si es null. Reemplazar reutiliza la misma
    // fila, así nunca hay dos pendientes. Devuelve el texto de auditoría, o null si no cambió nada.
    private string? ProgramarAccion(
        Cliente cliente, HistorialAccion? pendiente, Accion? accion, DateOnly? fecha, DateTime momento)
    {
        if (pendiente?.AccionId == accion?.Id && pendiente?.FechaProgramada == fecha)
        {
            return null;
        }

        var texto = EdicionCliente.TextoProximaAccion(
            pendiente?.Accion, pendiente?.FechaProgramada, accion, fecha);

        if (accion is null)
        {
            db.HistorialAcciones.Remove(pendiente!);
            return texto;
        }

        if (pendiente is null)
        {
            pendiente = new HistorialAccion { ClienteId = cliente.Id };
            db.HistorialAcciones.Add(pendiente);
        }

        pendiente.AccionId = accion.Id;
        pendiente.FechaProgramada = fecha;
        pendiente.AdministradorId = User.AdministradorId();
        pendiente.CreadoEn = momento;
        return texto;
    }

    // Valida y normaliza. Si hay errores los deja en ModelState y devuelve null.
    // Un plan, fenotipo u objetivo dado de baja solo se acepta si el cliente ya lo tenía.
    private async Task<DatosCliente?> ValidarAsync(
        IDatosClienteSolicitud s, DateOnly fechaInscripcion, Cliente? actual, CancellationToken ct)
    {
        var telefono = Telefono.Normalizar(s.CodigoArea, s.NumeroTelefono);
        if (telefono is null)
        {
            ModelState.AddModelError(nameof(Telefono), Telefono.MensajeError(s.CodigoArea, s.NumeroTelefono));
        }

        if (FechaNacimiento.Validar(s.FechaNacimiento, FechaArgentina.Hoy()) is { } errorFecha)
        {
            ModelState.AddModelError(nameof(s.FechaNacimiento), errorFecha);
        }

        var (planActual, fenotipoActual, objetivoActual) =
            (actual?.PlanId, actual?.FenotipoId, actual?.ObjetivoId);

        var plan = await db.Planes.SingleOrDefaultAsync(
            p => p.Id == s.PlanId && (p.EstaActivo || p.Id == planActual), ct);
        if (s.PlanId is not null && plan is null)
        {
            ModelState.AddModelError(nameof(s.PlanId), "El plan elegido no es válido.");
        }

        var fenotipo = await db.Fenotipos.SingleOrDefaultAsync(
            f => f.Id == s.FenotipoId && (f.EstaActivo || f.Id == fenotipoActual), ct);
        if (s.FenotipoId is not null && fenotipo is null)
        {
            ModelState.AddModelError(nameof(s.FenotipoId), "El fenotipo elegido no es válido.");
        }

        var objetivo = await db.Objetivos.SingleOrDefaultAsync(
            o => o.Id == s.ObjetivoId && (o.EstaActivo || o.Id == objetivoActual), ct);
        if (s.ObjetivoId is not null && objetivo is null)
        {
            ModelState.AddModelError(nameof(s.ObjetivoId), "El objetivo elegido no es válido.");
        }

        return !ModelState.IsValid
            ? null
            : new DatosCliente(
                s.Nombre.Trim(),
                s.Email.Trim().ToLowerInvariant(),
                telefono!,
                fenotipo,
                plan,
                objetivo,
                fechaInscripcion,
                s.FechaNacimiento,
                string.IsNullOrWhiteSpace(s.Observacion) ? null : s.Observacion.Trim());
    }

    private void Auditar(Cliente cliente, string descripcion, DateTime momento) =>
        db.RegistrosActividad.Add(new RegistroActividad
        {
            Cliente = cliente,
            AdministradorId = User.AdministradorId(),
            Descripcion = descripcion,
            CreadoEn = momento,
        });

    // Qué cambió desde que se abrió la ficha y quién lo hizo.
    private async Task<IActionResult> ModificadoPorOtraAsync(Guid id, DateTime version, CancellationToken ct)
    {
        var cambios = await db.RegistrosActividad.AsNoTracking()
            .Where(r => r.ClienteId == id && r.CreadoEn > version)
            .OrderBy(r => r.CreadoEn)
            .Select(r => new CambioRespuesta(
                r.Administrador == null ? null : r.Administrador.Nombre, r.Descripcion))
            .ToListAsync(ct);

        return StatusCode(StatusCodes.Status412PreconditionFailed, new ClienteModificadoRespuesta(cambios));
    }

    private static DateTime Version(Cliente c) => c.ActualizadoEn ?? c.CreadoEn;

    private static OpcionRespuesta? Opcion(int? id, string? descripcion) =>
        id is null ? null : new OpcionRespuesta(id.Value, descripcion!);

    private Task<ClienteExistenteRespuesta?> CorreoTomadoAsync(string email, CancellationToken ct)
    {
        db.ChangeTracker.Clear();
        return BuscarPorEmailAsync(email, ct);
    }

    private Task<ClienteExistenteRespuesta?> BuscarPorEmailAsync(string email, CancellationToken ct) =>
        db.Clientes.AsNoTracking()
            .Where(c => c.Email == email)
            .Select(c => new ClienteExistenteRespuesta(c.Id, c.Nombre, c.EliminadoEn != null))
            .SingleOrDefaultAsync(ct);
}

// Campos que se cargan igual en el alta y en la edición.
public interface IDatosClienteSolicitud
{
    string Nombre { get; }
    string Email { get; }
    string? CodigoArea { get; }
    string? NumeroTelefono { get; }
    int? FenotipoId { get; }
    int? PlanId { get; }
    DateOnly? FechaNacimiento { get; }
    int? ObjetivoId { get; }
    string? Observacion { get; }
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
    string? Observacion) : IDatosClienteSolicitud;

public record EdicionClienteSolicitud(
    [Required(ErrorMessage = "Ingresá el nombre y apellido.")]
    [MaxLength(150, ErrorMessage = "El nombre es demasiado largo.")]
    string Nombre,

    [Required(ErrorMessage = "Ingresá el correo electrónico.")]
    [EmailAddress(ErrorMessage = "Ingresá un correo electrónico válido.")]
    [MaxLength(150, ErrorMessage = "El correo es demasiado largo.")]
    string Email,

    string? CodigoArea,
    string? NumeroTelefono,
    int? FenotipoId,
    int? PlanId,
    DateOnly? FechaInscripcion,
    DateOnly? FechaNacimiento,
    int? ObjetivoId,

    [MaxLength(4000, ErrorMessage = "Las observaciones son demasiado largas.")]
    string? Observacion,

    // Obligatorio: si faltara, no se puede tomar como "no pagó".
    [Required(ErrorMessage = "Indicá si el pago está recibido.")]
    bool? PagoRecibido,
    DateOnly? FechaPago,

    [Required(ErrorMessage = "Elegí el estado.")]
    int? EstadoId,

    // Van juntas (HU-08). Sin acción, el cliente queda sin nada programado.
    int? ProximaAccionId,
    DateOnly? FechaProgramada,

    // La que vino en la ficha: permite saber si alguien lo modificó mientras tanto.
    DateTime Version,
    bool Forzar = false,
    bool ConfirmarEstado = false,

    // Acciones realizadas (HU-09); sin fecha, la del día.
    // MarcarRealizadaId: la acción que se veía programada, para no marcar otra por error.
    // ProximaAccionId pasa a ser la siguiente.
    int? MarcarRealizadaId = null,
    DateOnly? FechaRealizada = null,
    // Una que se hizo sin haberla programado.
    int? UltimaAccionId = null,
    DateOnly? FechaUltimaAccion = null) : IDatosClienteSolicitud;

public record ClienteDetalleRespuesta(
    Guid Id,
    string Nombre,
    string Email,
    string Telefono,
    OpcionRespuesta? Fenotipo,
    OpcionRespuesta? Plan,
    OpcionRespuesta? Objetivo,
    int EstadoId,
    string Estado,
    string EstadoVisible,
    bool PagoRecibido,
    DateOnly? FechaPago,
    DateOnly FechaInscripcion,
    DateOnly? FechaNacimiento,
    string? Observacion,
    string Origen,
    AccionRespuesta? UltimaAccion,
    ProximaAccionRespuesta? ProximaAccion,
    DateTime Version,
    bool NuevoDesdeWeb);

public record ProximaAccionRespuesta(int Id, string Descripcion, DateOnly? Fecha);

public record HistorialRespuesta(List<AccionHistorialRespuesta> Acciones, List<ActividadRespuesta> Actividad);

// FechaRealizada nula: es la pendiente.
public record AccionHistorialRespuesta(
    Guid Id, string Descripcion, DateOnly? FechaRealizada, DateOnly? FechaProgramada, string? Autor);

// Autor nulo: no lo hizo una administradora (por ejemplo, el alta desde el test).
public record ActividadRespuesta(Guid Id, string? Autor, string Descripcion, DateTime Fecha);

public record ConfirmacionEstadoRespuesta(string Mensaje);

public record ClienteModificadoRespuesta(List<CambioRespuesta> Cambios);

// Autor nulo: lo hizo el sistema (por ejemplo, la persona repitió el test).
public record CambioRespuesta(string? Autor, string Descripcion);

public record ClienteCreadoRespuesta(Guid Id);

// Ya hay un cliente con ese correo: la pantalla ofrece abrirlo, o restaurarlo si fue eliminado.
public record ClienteExistenteRespuesta(Guid Id, string Nombre, bool Eliminado);

public record PanelClientesRespuesta(
    IndicadoresRespuesta Indicadores,
    CatalogosRespuesta Catalogos,
    List<ClienteFilaRespuesta> Clientes);

public record IndicadoresRespuesta(int Total, int Activos, int Inscriptos, int PagoPendiente);

public record CatalogosRespuesta(
    List<OpcionRespuesta> Estados,
    List<OpcionRespuesta> Planes,
    List<OpcionRespuesta> Fenotipos,
    List<OpcionRespuesta> Objetivos,
    List<TransicionRespuesta> Transiciones,
    List<OpcionRespuesta> Acciones);

public record TransicionRespuesta(int OrigenId, int DestinoId, string Evento, bool RequiereConfirmacion);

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
    AccionRespuesta? ProximaAccion,
    bool NuevoDesdeWeb);

// Fecha: la realizada (última acción) o la programada (próxima).
public record AccionRespuesta(string Descripcion, DateOnly? Fecha);
