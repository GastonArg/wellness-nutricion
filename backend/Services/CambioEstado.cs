using WellnessNutricion.Api.Models;

namespace WellnessNutricion.Api.Services;

// Reglas para cambiar el estado de un cliente (modelo V5.0, regla 4.2).
public static class CambioEstado
{
    public const string FaltaPago = "Para pasar a Activo primero marcá Pago recibido.";

    private const string EventoManual = "cambio manual de estado";

    // transicion: la del catálogo entre esos dos estados, o null si no forma parte del flujo.
    public static ResultadoCambioEstado Evaluar(
        EstadoCliente origen, EstadoCliente destino, bool pagoRecibido, TransicionEstado? transicion)
    {
        // Sin pago no se activa a nadie: es un bloqueo, no una excepción.
        if (destino.Id == EstadoCliente.ActivoId && !pagoRecibido)
        {
            return new ResultadoCambioEstado(FaltaPago, null, string.Empty);
        }

        // El evento de esa baja es "sin haber pagado": si pagó, se trata como cambio manual.
        var esBaja = origen.Id == EstadoCliente.InscriptoId && destino.Id == EstadoCliente.FinalizadoId;
        if (esBaja && pagoRecibido)
        {
            transicion = null;
        }

        var confirmacion = transicion switch
        {
            null => $"El cambio de {origen.Descripcion} a {destino.Descripcion} no forma parte del flujo del programa.",
            { RequiereConfirmacion: true } when esBaja =>
                "Vas a finalizar a este cliente sin que haya pagado (baja sin pago).",
            { RequiereConfirmacion: true } =>
                $"El cambio de {origen.Descripcion} a {destino.Descripcion} es una excepción.",
            _ => null,
        };

        return new ResultadoCambioEstado(
            null,
            confirmacion,
            $"Cambió estado: {origen.Descripcion} → {destino.Descripcion} ({transicion?.Evento ?? EventoManual})");
    }
}

// Bloqueo: no se puede guardar. Confirmacion: se puede, si la administradora lo confirma.
public record ResultadoCambioEstado(string? Bloqueo, string? Confirmacion, string Auditoria);
