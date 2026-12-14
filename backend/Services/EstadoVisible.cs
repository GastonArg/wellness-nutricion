using WellnessNutricion.Api.Models;

namespace WellnessNutricion.Api.Services;

// Estado que ve el equipo en la grilla; no se guarda (modelo V5.0, regla 4.1).
public static class EstadoVisible
{
    public const string PagoPendiente = "Pago pendiente";
    public const string PagoRealizado = "Pago realizado";
    public const string ProgramaEnProceso = "Programa en proceso";
    public const string ProgramaFinalizado = "Programa finalizado";

    public static string Calcular(bool pagoRecibido, int estadoId) => (pagoRecibido, estadoId) switch
    {
        (false, _) => PagoPendiente,
        (_, EstadoCliente.InscriptoId) => PagoRealizado,
        (_, EstadoCliente.ActivoId or EstadoCliente.PausadoId) => ProgramaEnProceso,
        (_, EstadoCliente.FinalizadoId) => ProgramaFinalizado,
        _ => throw new ArgumentOutOfRangeException(nameof(estadoId), estadoId, "Estado desconocido."),
    };
}
