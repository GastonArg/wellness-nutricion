
namespace WellnessNutricion.Api.Models;

// Fuera de alcance por ahora: el modelo V5.0 registra el pago solo con
// Cliente.PagoRecibido y Cliente.FechaPago. No está en el DbContext ni en la
// base (migración QuitarPago); se conserva como referencia para una etapa futura.

public class Pago
{
    public Guid Id { get; set; } = Guid.NewGuid();

    public Guid ClienteId { get; set; }

    public int PlanId { get; set; }

    public Guid? TestEfcaId { get; set; }

    public string MetodoRegistro { get; set; } = "manual";

    public string Estado { get; set; } = "pendiente";

    public decimal Monto { get; set; }

    public string Moneda { get; set; } = "ARS";

    public string? ComprobanteUrl { get; set; }

    public string? Notas { get; set; }

    public int? RegistradoPor { get; set; }

    public DateTime CreadoEn { get; set; } = DateTime.UtcNow;

    public DateTime? ConfirmadoEn { get; set; }

    public Cliente Cliente { get; set; } = null!;

    public Plan Plan { get; set; } = null!;

    public TestEfca? TestEfca { get; set; }

    public Administrador? Administrador { get; set; }
}
