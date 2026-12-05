using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WellnessNutricion.Api.Data;
using WellnessNutricion.Api.Models;

namespace WellnessNutricion.Api.Controllers;

// CRUD básico de clientes. PROVISORIO: las reglas de la spec 03
// (estados, pago, auditoría, login) se agregan en la etapa del Portal.
[ApiController]
[Route("api/[controller]")]
public class ClientesController : ControllerBase
{
    private readonly ApplicationDbContext _context;

    public ClientesController(ApplicationDbContext context)
    {
        _context = context;
    }

    // GET: api/Clientes
    [HttpGet]
    public async Task<ActionResult<IEnumerable<ClienteRespuesta>>> GetClientes()
    {
        return await _context.Clientes
            .AsNoTracking()
            .OrderByDescending(c => c.FechaInscripcion)
            .Select(c => ClienteRespuesta.Desde(c))
            .ToListAsync();
    }

    // GET: api/Clientes/{id}
    [HttpGet("{id:guid}")]
    public async Task<ActionResult<ClienteRespuesta>> GetCliente(Guid id)
    {
        var cliente = await _context.Clientes.FindAsync(id);

        if (cliente == null)
        {
            return NotFound();
        }

        return ClienteRespuesta.Desde(cliente);
    }

    // POST: api/Clientes
    [HttpPost]
    public async Task<ActionResult<ClienteRespuesta>> CrearCliente(ClienteSolicitud datos)
    {
        if (await _context.Clientes.AnyAsync(c => c.Email == datos.Email))
        {
            return Conflict("Ya existe un cliente con ese correo.");
        }

        var cliente = new Cliente { Origen = OrigenCliente.Manual };
        datos.AplicarA(cliente);

        _context.Clientes.Add(cliente);
        await _context.SaveChangesAsync();

        return CreatedAtAction(
            nameof(GetCliente),
            new { id = cliente.Id },
            ClienteRespuesta.Desde(cliente));
    }

    // PUT: api/Clientes/{id}
    [HttpPut("{id:guid}")]
    public async Task<IActionResult> ActualizarCliente(Guid id, ClienteSolicitud datos)
    {
        var cliente = await _context.Clientes.FindAsync(id);

        if (cliente == null)
        {
            return NotFound();
        }

        if (await _context.Clientes.AnyAsync(c => c.Email == datos.Email && c.Id != id))
        {
            return Conflict("Ya existe otro cliente con ese correo.");
        }

        datos.AplicarA(cliente);
        cliente.ActualizadoEn = DateTime.UtcNow;

        await _context.SaveChangesAsync();

        return NoContent();
    }

    // DELETE: api/Clientes/{id}
    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> EliminarCliente(Guid id)
    {
        var cliente = await _context.Clientes.FindAsync(id);

        if (cliente == null)
        {
            return NotFound();
        }

        _context.Clientes.Remove(cliente);
        await _context.SaveChangesAsync();

        return NoContent();
    }
}

// Datos que se reciben para crear o editar un cliente.
public record ClienteSolicitud(
    [Required, MaxLength(150)] string Nombre,
    [Required, EmailAddress, MaxLength(150)] string Email,
    [Required, MaxLength(30)] string Telefono,
    DateOnly? FechaNacimiento,
    int? ObjetivoId,
    int? FenotipoId,
    int EstadoId,
    int? PlanId,
    DateOnly? FechaInscripcion,
    bool PagoRecibido,
    DateOnly? FechaPago,
    string? Observacion)
{
    public void AplicarA(Cliente cliente)
    {
        cliente.Nombre = Nombre.Trim();
        cliente.Email = Email.Trim().ToLowerInvariant();
        cliente.Telefono = Telefono.Trim();
        cliente.FechaNacimiento = FechaNacimiento;
        cliente.ObjetivoId = ObjetivoId;
        cliente.FenotipoId = FenotipoId;
        cliente.EstadoId = EstadoId == 0 ? EstadoCliente.InscriptoId : EstadoId;
        cliente.PlanId = PlanId;
        cliente.FechaInscripcion = FechaInscripcion ?? cliente.FechaInscripcion;
        cliente.PagoRecibido = PagoRecibido;
        // Fecha de pago: hoy por defecto si hay pago; se borra si no lo hay.
        cliente.FechaPago = PagoRecibido
            ? FechaPago ?? DateOnly.FromDateTime(DateTime.UtcNow)
            : null;
        cliente.Observacion = Observacion;
    }
}

// Datos que se devuelven de un cliente (sin el token de acceso).
public record ClienteRespuesta(
    Guid Id,
    string Nombre,
    string Email,
    string Telefono,
    DateOnly? FechaNacimiento,
    int? ObjetivoId,
    int? FenotipoId,
    int EstadoId,
    int? PlanId,
    DateOnly FechaInscripcion,
    bool PagoRecibido,
    DateOnly? FechaPago,
    string? Observacion,
    string Origen,
    DateTime CreadoEn,
    DateTime? ActualizadoEn)
{
    public static ClienteRespuesta Desde(Cliente c) => new(
        c.Id, c.Nombre, c.Email, c.Telefono, c.FechaNacimiento, c.ObjetivoId,
        c.FenotipoId, c.EstadoId, c.PlanId, c.FechaInscripcion, c.PagoRecibido,
        c.FechaPago, c.Observacion, c.Origen, c.CreadoEn, c.ActualizadoEn);
}
