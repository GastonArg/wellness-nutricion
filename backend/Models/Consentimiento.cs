using System.ComponentModel.DataAnnotations;

namespace WellnessNutricion.Api.Models;

// Consentimiento aceptado en un test (modelo V5.0, 2.14). Relación 1 a 1 con TestEfca.
public class Consentimiento
{
    public Guid Id { get; set; } = Guid.NewGuid();

    public Guid TestEfcaId { get; set; }

    // Versión exacta del texto que se mostró.
    public int TextoConsentimientoId { get; set; }

    public bool Aceptado { get; set; }

    public DateTime AceptadoEn { get; set; } = DateTime.UtcNow;

    [MaxLength(45)]
    public string? IpOrigen { get; set; }

    public TestEfca TestEfca { get; set; } = null!;

    public TextoConsentimiento TextoConsentimiento { get; set; } = null!;
}
