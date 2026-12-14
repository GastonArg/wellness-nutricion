using System.ComponentModel.DataAnnotations;

namespace WellnessNutricion.Api.Models;

// Prestación que puede formar parte de uno o más planes (modelo V5.0, 2.3).
public class DetallePlan
{
    public int Id { get; set; }

    [MaxLength(100)]
    public string Nombre { get; set; } = string.Empty;

    public string? Descripcion { get; set; }

    public bool EstaActivo { get; set; } = true;
}
