using System.ComponentModel.DataAnnotations;

namespace WellnessNutricion.Api.Models;

// Catálogo de estados del programa (modelo V5.0, 2.5).
public class EstadoCliente
{
    // Ids fijos cargados en los datos iniciales.
    public const int InscriptoId = 1;
    public const int ActivoId = 2;
    public const int PausadoId = 3;
    public const int FinalizadoId = 4;

    public int Id { get; set; }

    [MaxLength(60)]
    public string Descripcion { get; set; } = string.Empty;

    public int? Orden { get; set; }

    public bool EstaActivo { get; set; } = true;
}
