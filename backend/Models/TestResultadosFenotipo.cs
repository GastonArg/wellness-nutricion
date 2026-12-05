
namespace WellnessNutricion.Api.Models;

public class TestResultadosFenotipo
{
    public Guid Id { get; set; } = Guid.NewGuid();

    public Guid TestEfcaId { get; set; }

    public string FenotipoCodigo { get; set; } = string.Empty;

    public int Puntaje { get; set; }

    public string Nivel { get; set; } = string.Empty;

    public bool EsPredominante { get; set; }

    // Relación con el test.
    public TestEfca TestEfca { get; set; } = null!;

    // Relación con el catálogo de fenotipos.
    public CatalogoFenotipo Fenotipo { get; set; } = null!;
}
