namespace WellnessNutricion.Api.Models;

// Acción de seguimiento de un cliente, programada y/o realizada (modelo V5.0, 2.9).
// FechaRealizada nula = acción pendiente (como máximo una por cliente).
public class HistorialAccion
{
    public Guid Id { get; set; } = Guid.NewGuid();

    public Guid ClienteId { get; set; }

    public int AccionId { get; set; }

    public DateOnly? FechaProgramada { get; set; }

    public DateOnly? FechaRealizada { get; set; }

    // Quién la registró o la marcó como realizada.
    public int? AdministradorId { get; set; }

    public DateTime CreadoEn { get; set; } = DateTime.UtcNow;

    public Cliente Cliente { get; set; } = null!;

    public Accion Accion { get; set; } = null!;

    public Administrador? Administrador { get; set; }
}
