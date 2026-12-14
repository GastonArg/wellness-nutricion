using System.ComponentModel.DataAnnotations;

namespace WellnessNutricion.Api.Models;

// Puntaje y nivel de un fenotipo en un test (modelo V5.0, 2.15). 5 filas por test.
public class ResultadoFenotipo
{
    public Guid Id { get; set; } = Guid.NewGuid();

    public Guid TestEfcaId { get; set; }

    public int FenotipoId { get; set; }

    public int Puntaje { get; set; }

    // "bajo" / "medio" / "alto".
    [MaxLength(10)]
    public string Nivel { get; set; } = string.Empty;

    // true solo para el fenotipo ganador del test.
    public bool EsPredominante { get; set; }

    public TestEfca TestEfca { get; set; } = null!;

    public Fenotipo Fenotipo { get; set; } = null!;
}
