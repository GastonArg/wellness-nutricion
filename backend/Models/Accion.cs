using System.ComponentModel.DataAnnotations;

namespace WellnessNutricion.Api.Models;

// Acciones de seguimiento que el equipo programa y realiza (modelo V5.0, 2.8).
public class Accion
{
    public int Id { get; set; }

    // Único. Ej. mail_bienvenida.
    [MaxLength(40)]
    public string Codigo { get; set; } = string.Empty;

    [MaxLength(80)]
    public string Descripcion { get; set; } = string.Empty;

    public int? Orden { get; set; }

    public bool EstaActivo { get; set; } = true;
}
