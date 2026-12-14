using System.ComponentModel.DataAnnotations;

namespace WellnessNutricion.Api.Models;

// Opciones de "¿Cuál es tu objetivo principal?" del test (modelo V5.0, 2.16).
public class Objetivo
{
    public int Id { get; set; }

    [MaxLength(30)]
    public string Codigo { get; set; } = string.Empty;

    [MaxLength(100)]
    public string Descripcion { get; set; } = string.Empty;

    public int? Orden { get; set; }

    public bool EstaActivo { get; set; } = true;
}
