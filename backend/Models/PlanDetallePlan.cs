namespace WellnessNutricion.Api.Models;

// Qué prestaciones incluye cada plan (modelo V5.0, 2.4).
public class PlanDetallePlan
{
    public int Id { get; set; }

    public int PlanId { get; set; }

    public int DetallePlanId { get; set; }

    public int? Orden { get; set; }

    public bool EstaActivo { get; set; } = true;

    public Plan Plan { get; set; } = null!;

    public DetallePlan DetallePlan { get; set; } = null!;
}
