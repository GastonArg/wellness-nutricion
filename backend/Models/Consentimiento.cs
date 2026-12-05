
namespace WellnessNutricion.Api.Models;

public class Consentimiento
{
    public Guid Id { get; set; } = Guid.NewGuid();

    public Guid TestEfcaId { get; set; }

    public string VersionTexto { get; set; } = string.Empty;

    public bool Aceptado { get; set; }

    public DateTime? AceptadoEn { get; set; }

    public string? IpOrigen { get; set; }

    public TestEfca TestEfca { get; set; } = null!;
}
