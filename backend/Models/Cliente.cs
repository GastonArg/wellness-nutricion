using System.ComponentModel.DataAnnotations;
using WellnessNutricion.Api.Services;

namespace WellnessNutricion.Api.Models;

// Persona en cualquier punto de su recorrido (modelo V5.0, 2.1).
// Es la misma entidad para el sitio web y para el Portal.
public class Cliente
{
    public Guid Id { get; set; } = Guid.NewGuid();

    [MaxLength(150)]
    public string Nombre { get; set; } = string.Empty;

    // Único. Identifica a la persona.
    [MaxLength(150)]
    public string Email { get; set; } = string.Empty;

    // Normalizado en E.164, ej. +5493428999567 (regla 4.8, ver Services/Telefono.cs).
    [MaxLength(16)]
    public string Telefono { get; set; } = string.Empty;

    // Si se informa, debe ser de una persona de 18 años o más.
    public DateOnly? FechaNacimiento { get; set; }

    public int? ObjetivoId { get; set; }

    // Nulo = "Sin evaluar".
    public int? FenotipoId { get; set; }

    public int EstadoId { get; set; } = EstadoCliente.InscriptoId;

    // Nulo = "Sin definir". Un solo plan por cliente.
    public int? PlanId { get; set; }

    public DateOnly FechaInscripcion { get; set; }
        = FechaArgentina.Hoy();

    // Único registro del pago (no hay tabla de pagos en la V5.0).
    public bool PagoRecibido { get; set; }

    // Obligatoria solo si PagoRecibido = true.
    public DateOnly? FechaPago { get; set; }

    public string? Observacion { get; set; }

    // "test_efca" o "manual".
    [MaxLength(20)]
    public string Origen { get; set; } = OrigenCliente.Manual;

    // Token no adivinable para la pantalla de elección de plan (spec 01).
    [MaxLength(64)]
    public string? TokenAcceso { get; set; }

    public DateTime? TokenVenceEn { get; set; }

    public DateTime CreadoEn { get; set; } = DateTime.UtcNow;

    public DateTime? ActualizadoEn { get; set; }

    // Baja lógica (HU-11): con valor, no se ve en el Portal, pero se conservan sus datos, el
    // consentimiento y la auditoría. Su correo sigue ocupado: si vuelve, se la restaura.
    public DateTime? EliminadoEn { get; set; }

    // Cuándo la revisó el equipo (HU-22). Nulo = "Nuevo desde la web": llegó por el test o
    // eligiendo un plan. Las altas del Portal nacen revisadas. Repetir el test no lo borra.
    public DateTime? RevisadoEn { get; set; }

    public Objetivo? Objetivo { get; set; }

    public Fenotipo? Fenotipo { get; set; }

    public EstadoCliente Estado { get; set; } = null!;

    public Plan? Plan { get; set; }
}

public static class OrigenCliente
{
    public const string TestEfca = "test_efca";
    public const string Manual = "manual";
}
