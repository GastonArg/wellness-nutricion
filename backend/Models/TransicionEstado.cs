using System.ComponentModel.DataAnnotations;

namespace WellnessNutricion.Api.Models;

// Flujo esperado entre estados y el evento que dispara cada cambio (modelo V5.0, 2.6).
public class TransicionEstado
{
    public int Id { get; set; }

    public int EstadoOrigenId { get; set; }

    public int EstadoDestinoId { get; set; }

    [MaxLength(150)]
    public string Evento { get; set; } = string.Empty;

    // true para las excepciones: el Portal pide confirmar.
    public bool RequiereConfirmacion { get; set; }

    public bool EstaActivo { get; set; } = true;

    public EstadoCliente EstadoOrigen { get; set; } = null!;

    public EstadoCliente EstadoDestino { get; set; } = null!;
}
