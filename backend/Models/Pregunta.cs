namespace WellnessNutricion.Api.Models;

// Preguntas del test EFCA (modelo V5.0, 2.12). No tiene respuestas asociadas:
// las respuestas se usan para calcular y se descartan.
public class Pregunta
{
    // 1 a 16, cargado a mano.
    public int Id { get; set; }

    public string Texto { get; set; } = string.Empty;

    public int FenotipoId { get; set; }

    // true solo para la pregunta 9 (se puntúa 6 − valor).
    public bool Invertida { get; set; }

    public int Orden { get; set; }

    public bool EstaActivo { get; set; } = true;

    public Fenotipo Fenotipo { get; set; } = null!;
}
