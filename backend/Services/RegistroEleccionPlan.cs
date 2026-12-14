using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using WellnessNutricion.Api.Data;
using WellnessNutricion.Api.Models;

namespace WellnessNutricion.Api.Services;

// Elección de plan desde la web (modelo V5.0, 4.7): con el enlace personal (HU-18) o con
// los datos de contacto, sin haber hecho el test (HU-19). Nunca cambia el plan de quien ya pagó.
public class RegistroEleccionPlan
{
    private readonly ApplicationDbContext _db;
    private readonly OpcionesTokenAcceso _opcionesToken;

    public RegistroEleccionPlan(ApplicationDbContext db, IOptions<OpcionesTokenAcceso> opcionesToken)
    {
        _db = db;
        _opcionesToken = opcionesToken.Value;
    }

    public Task<Cliente?> ClientePorTokenAsync(string token, CancellationToken ct)
    {
        var ahora = DateTime.UtcNow;
        return _db.Clientes
            .Include(c => c.Plan)
            .SingleOrDefaultAsync(
                c => c.TokenAcceso == token && c.TokenVenceEn > ahora && c.EliminadoEn == null, ct);
    }

    public Task<(ResultadoEleccion Resultado, Plan? Plan)> ElegirConTokenAsync(string token, string codigoPlan, CancellationToken ct) =>
        GuardarAsync(codigoPlan, async plan =>
        {
            var cliente = await ClientePorTokenAsync(token, ct);
            if (cliente is null)
            {
                return ResultadoEleccion.EnlaceInvalido;
            }

            if (cliente.PagoRecibido)
            {
                return ResultadoEleccion.YaPago;
            }

            Auditar(cliente, CambiarPlan(cliente, plan), DateTime.UtcNow);
            return ResultadoEleccion.Guardado;
        }, ct);

    public Task<(ResultadoEleccion Resultado, Plan? Plan)> ElegirConDatosAsync(DatosContacto datos, string codigoPlan, CancellationToken ct) =>
        GuardarAsync(codigoPlan, async plan =>
        {
            var ahora = DateTime.UtcNow;
            var cliente = await _db.Clientes.Include(c => c.Plan).SingleOrDefaultAsync(c => c.Email == datos.Email, ct);

            // No se comprobó que el correo sea suyo: a quien ya pagó no se le toca ningún dato.
            if (cliente is { PagoRecibido: true })
            {
                return ResultadoEleccion.YaPago;
            }

            var cambios = new List<string>();
            if (cliente is null)
            {
                cliente = new Cliente
                {
                    Nombre = datos.Nombre,
                    Email = datos.Email,
                    Telefono = datos.Telefono,
                    Origen = OrigenCliente.Manual,
                    EstadoId = EstadoCliente.InscriptoId,
                    CreadoEn = ahora,
                };
                _db.Clientes.Add(cliente);
                cambios.Add("Persona agregada desde la web (elección de plan)");
            }
            else
            {
                if (cliente.EliminadoEn is not null)
                {
                    cliente.EliminadoEn = null;
                    cambios.Add("Persona restaurada: eligió un plan desde la web");
                }

                if (cliente.Nombre != datos.Nombre)
                {
                    cambios.Add($"Nombre: {cliente.Nombre} → {datos.Nombre}");
                    cliente.Nombre = datos.Nombre;
                }

                if (cliente.Telefono != datos.Telefono)
                {
                    cambios.Add($"Teléfono: {cliente.Telefono} → {datos.Telefono}");
                    cliente.Telefono = datos.Telefono;
                }
            }

            cambios.AddRange(CambiarPlan(cliente, plan));
            _opcionesToken.AsegurarVigente(cliente, ahora);
            Auditar(cliente, cambios, ahora);
            return ResultadoEleccion.Guardado;
        }, ct);

    private async Task<(ResultadoEleccion, Plan?)> GuardarAsync(
        string codigoPlan, Func<Plan, Task<ResultadoEleccion>> aplicar, CancellationToken ct)
    {
        for (var intento = 1; ; intento++)
        {
            var plan = await _db.Planes.SingleOrDefaultAsync(p => p.Codigo == codigoPlan && p.EstaActivo, ct);
            if (plan is null)
            {
                return (ResultadoEleccion.PlanNoDisponible, null);
            }

            var resultado = await aplicar(plan);
            if (resultado != ResultadoEleccion.Guardado)
            {
                return (resultado, null);
            }

            try
            {
                await _db.SaveChangesAsync(ct);
                return (resultado, plan);
            }
            catch (DbUpdateException) when (intento < 3)
            {
                // Otro guardado justo ahora (el equipo registró el pago, o el mismo correo llegó
                // dos veces): se vuelve a evaluar con los datos nuevos.
                _db.ChangeTracker.Clear();
            }
        }
    }

    // Elegir el mismo plan otra vez no cambia ni audita nada.
    private static List<string> CambiarPlan(Cliente cliente, Plan plan)
    {
        if (cliente.PlanId == plan.Id)
        {
            return [];
        }

        var cambio = $"Plan: {cliente.Plan?.Nombre ?? "Sin definir"} → {plan.Nombre}";
        cliente.Plan = plan;
        return [cambio];
    }

    private void Auditar(Cliente cliente, List<string> cambios, DateTime ahora)
    {
        if (cambios.Count > 0 && _db.Entry(cliente).State != EntityState.Added)
        {
            cliente.ActualizadoEn = ahora;
        }

        _db.RegistrosActividad.AddRange(cambios.Select(descripcion => new RegistroActividad
        {
            Cliente = cliente,
            AdministradorId = null, // lo hizo la persona desde la web
            Descripcion = descripcion,
            CreadoEn = ahora,
        }));
    }
}

// Ya validados y normalizados.
public record DatosContacto(string Nombre, string Email, string Telefono);

public enum ResultadoEleccion
{
    Guardado,
    EnlaceInvalido,
    YaPago,
    PlanNoDisponible,
}
