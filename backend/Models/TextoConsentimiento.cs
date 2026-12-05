using System.ComponentModel.DataAnnotations;

namespace WellnessNutricion.Api.Models;

// Versiones del texto del consentimiento informado (modelo V5.0, 2.17).
// Una sola versión activa a la vez.
public class TextoConsentimiento
{
    public int Id { get; set; }

    // Único. Ej. "1.0".
    [MaxLength(20)]
    public string Version { get; set; } = string.Empty;

    [MaxLength(150)]
    public string Titulo { get; set; } = string.Empty;

    public string Contenido { get; set; } = string.Empty;

    public DateOnly VigenteDesde { get; set; }

    public bool EstaActivo { get; set; } = true;
}
