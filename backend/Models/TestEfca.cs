using System.ComponentModel.DataAnnotations;

namespace WellnessNutricion.Api.Models;

// Test EFCA completado (modelo V5.0, 2.13).
// Solo se guarda el resultado: las respuestas individuales no se almacenan
// y no existe un test "en progreso".
public class TestEfca
{
    public Guid Id { get; set; } = Guid.NewGuid();

    public Guid ClienteId { get; set; }

    // "inicial" / "final".
    [MaxLength(10)]
    public string Momento { get; set; } = MomentoTest.Inicial;

    public int FenotipoPredominanteId { get; set; }

    // "bajo" / "medio" / "alto".
    [MaxLength(10)]
    public string NivelPredominante { get; set; } = string.Empty;

    public DateTime RealizadoEn { get; set; } = DateTime.UtcNow;

    public Cliente Cliente { get; set; } = null!;

    public Fenotipo FenotipoPredominante { get; set; } = null!;

    public Consentimiento? Consentimiento { get; set; }

    public ICollection<ResultadoFenotipo> Resultados { get; set; }
        = new List<ResultadoFenotipo>();
}

public static class MomentoTest
{
    public const string Inicial = "inicial";
    public const string Final = "final";
}

public static class NivelFenotipo
{
    public const string Bajo = "bajo";
    public const string Medio = "medio";
    public const string Alto = "alto";
}
