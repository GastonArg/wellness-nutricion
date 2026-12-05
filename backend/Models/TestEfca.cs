
namespace WellnessNutricion.Api.Models;

// Test EFCA completado (modelo V5.0, 2.13).
// Solo se guarda el resultado: las respuestas individuales no se almacenan
// y no existe un test "en progreso".
public class TestEfca
{
    public Guid Id { get; set; } = Guid.NewGuid();

    public Guid ClienteId { get; set; }

    // "inicial" / "final".
    public string Momento { get; set; } = "inicial";

    public string FenotipoPredominante { get; set; } = string.Empty;

    // "bajo" / "medio" / "alto".
    public string NivelPredominante { get; set; } = string.Empty;

    public DateTime RealizadoEn { get; set; } = DateTime.UtcNow;

    // Relación con el cliente
    public Cliente Cliente { get; set; } = null!;

    public Consentimiento? Consentimiento { get; set; }
}
