using System.ComponentModel.DataAnnotations;

namespace WellnessNutricion.Api.Models;

// Integrantes del equipo que operan el Portal (modelo V5.0, 2.11).
public class Administrador
{
    public int Id { get; set; }

    [MaxLength(150)]
    public string Nombre { get; set; } = string.Empty;

    [MaxLength(150)]
    public string? NombreCompleto { get; set; }

    [MaxLength(100)]
    public string? Titulo { get; set; }

    [MaxLength(30)]
    public string? Matricula { get; set; }

    // Único.
    [MaxLength(150)]
    public string Email { get; set; } = string.Empty;

    public bool EstaActivo { get; set; } = true;
}
