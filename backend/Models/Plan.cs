using System.ComponentModel.DataAnnotations;

namespace WellnessNutricion.Api.Models;

// Catálogo de planes comerciales (modelo V5.0, 2.2).
public class Plan
{
    public int Id { get; set; }

    [MaxLength(60)]
    public string Nombre { get; set; } = string.Empty;

    // Único: esencial / completo / premium.
    [MaxLength(20)]
    public string Codigo { get; set; } = string.Empty;

    [MaxLength(80)]
    public string? Subtitulo { get; set; }

    [MaxLength(150)]
    public string? LeyendaPeriodo { get; set; }

    public int? DuracionSemanas { get; set; }

    // Plan con la insignia "Más elegido".
    public bool EsDestacado { get; set; }

    // Nulo = precio a definir ("Consultar").
    public decimal? Precio { get; set; }

    [MaxLength(10)]
    public string? Moneda { get; set; }

    public int? Orden { get; set; }

    public bool EstaActivo { get; set; } = true;

    public ICollection<PlanDetallePlan> Detalles { get; set; }
        = new List<PlanDetallePlan>();
}
