using System.ComponentModel.DataAnnotations;

namespace WellnessNutricion.Api.Models;

// Fenotipos del test EFCA (subescalas), umbrales y textos del resultado (modelo V5.0, 2.7).
public class Fenotipo
{
    public int Id { get; set; }

    // Único: desorganizado, hedonico, compulsivo, emocional, hiperfagico.
    [MaxLength(30)]
    public string Codigo { get; set; } = string.Empty;

    // Nombre corto usado en el Portal.
    [MaxLength(60)]
    public string Descripcion { get; set; } = string.Empty;

    // Nombre mostrado en el resultado del test.
    [MaxLength(60)]
    public string NombreResultado { get; set; } = string.Empty;

    [MaxLength(10)]
    public string? Icono { get; set; }

    // Puntaje <= UmbralBajo => bajo.
    public int? UmbralBajo { get; set; }

    // Puntaje <= UmbralMedio => medio; mayor => alto.
    public int? UmbralMedio { get; set; }

    public int? PuntajeMax { get; set; }

    public string? TextoBajo { get; set; }

    public string? TextoMedio { get; set; }

    public string? TextoAlto { get; set; }

    public bool EstaActivo { get; set; } = true;
}
