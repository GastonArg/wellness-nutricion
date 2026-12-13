using WellnessNutricion.Api.Models;

namespace WellnessNutricion.Api.Services;

// Datos de un cliente ya validados y normalizados (HU-04 y HU-05).
public record DatosCliente(
    string Nombre,
    string Email,
    string Telefono,
    Fenotipo? Fenotipo,
    Plan? Plan,
    Objetivo? Objetivo,
    DateOnly FechaInscripcion,
    DateOnly? FechaNacimiento,
    string? Observacion);

public static class EdicionCliente
{
    // Aplica los datos nuevos y devuelve el texto de auditoría de cada campo que cambió.
    // El cliente tiene que venir con Fenotipo, Plan y Objetivo cargados.
    public static List<string> Aplicar(Cliente cliente, DatosCliente datos)
    {
        var cambios = new List<string>();

        void Comparar(string campo, string? anterior, string? nuevo, string vacio = "Sin dato")
        {
            if (anterior != nuevo)
            {
                cambios.Add($"{campo}: {anterior ?? vacio} → {nuevo ?? vacio}");
            }
        }

        Comparar("Nombre", cliente.Nombre, datos.Nombre);
        Comparar("Correo", cliente.Email, datos.Email);
        Comparar("Teléfono", cliente.Telefono, datos.Telefono);
        Comparar("Fenotipo", cliente.Fenotipo?.Descripcion, datos.Fenotipo?.Descripcion, "Sin evaluar");
        Comparar("Plan", cliente.Plan?.Nombre, datos.Plan?.Nombre, "Sin definir");
        Comparar("Objetivo", cliente.Objetivo?.Descripcion, datos.Objetivo?.Descripcion, "Sin definir");
        Comparar("Fecha de inscripción", Fecha(cliente.FechaInscripcion), Fecha(datos.FechaInscripcion));
        Comparar("Fecha de nacimiento", Fecha(cliente.FechaNacimiento), Fecha(datos.FechaNacimiento));

        // Puede ser un texto largo y sensible: se deja constancia, sin copiarlo.
        if (cliente.Observacion != datos.Observacion)
        {
            cambios.Add("Modificó las observaciones");
        }

        cliente.Nombre = datos.Nombre;
        cliente.Email = datos.Email;
        cliente.Telefono = datos.Telefono;
        cliente.FenotipoId = datos.Fenotipo?.Id;
        cliente.PlanId = datos.Plan?.Id;
        cliente.ObjetivoId = datos.Objetivo?.Id;
        cliente.FechaInscripcion = datos.FechaInscripcion;
        cliente.FechaNacimiento = datos.FechaNacimiento;
        cliente.Observacion = datos.Observacion;

        return cambios;
    }

    // Registro manual del pago (HU-06). Sin fecha usa la del día; al desmarcarlo se borra.
    // Devuelve el texto de auditoría, o null si no cambió nada.
    public static string? AplicarPago(Cliente cliente, bool recibido, DateOnly? fecha, DateOnly hoy)
    {
        var (antesRecibido, antesFecha) = (cliente.PagoRecibido, cliente.FechaPago);
        cliente.PagoRecibido = recibido;
        cliente.FechaPago = recibido ? fecha ?? hoy : null;

        return (antesRecibido, recibido) switch
        {
            (false, true) => $"Marcó: Pago recibido ({Fecha(cliente.FechaPago)})",
            (true, false) => "Desmarcó: Pago recibido",
            (true, true) when antesFecha != cliente.FechaPago =>
                $"Fecha de pago: {Fecha(antesFecha)} → {Fecha(cliente.FechaPago)}",
            _ => null,
        };
    }

    // Programar, reprogramar, reemplazar o quitar la próxima acción (HU-08).
    public static string TextoProximaAccion(
        Accion? anterior, DateOnly? fechaAnterior, Accion? nueva, DateOnly? fechaNueva)
    {
        static string Texto(Accion? accion, DateOnly? fecha) =>
            accion is null ? "Sin programar" : $"{accion.Descripcion} ({Fecha(fecha) ?? "sin fecha"})";

        return $"Próxima acción: {Texto(anterior, fechaAnterior)} → {Texto(nueva, fechaNueva)}";
    }

    public static string TextoAccionRealizada(Accion accion, DateOnly fecha) =>
        $"Acción realizada: {accion.Descripcion} ({Fecha(fecha)})";

    private static string? Fecha(DateOnly? fecha) => fecha?.ToString("dd'/'MM'/'yyyy");
}
