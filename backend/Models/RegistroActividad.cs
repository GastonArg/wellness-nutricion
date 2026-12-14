namespace WellnessNutricion.Api.Models;

// Auditoría de cambios (modelo V5.0, 2.10). Solo se inserta: no se edita ni se borra.
public class RegistroActividad
{
    public Guid Id { get; set; } = Guid.NewGuid();

    public Guid ClienteId { get; set; }

    // Nulo si lo generó el sistema (por ejemplo, el alta desde el test).
    public int? AdministradorId { get; set; }

    // Texto legible, ej. "Cambió estado: Inscripto → Activo (Pago confirmado)".
    public string Descripcion { get; set; } = string.Empty;

    public DateTime CreadoEn { get; set; } = DateTime.UtcNow;

    public Cliente Cliente { get; set; } = null!;

    public Administrador? Administrador { get; set; }
}
