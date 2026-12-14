namespace WellnessNutricion.Api.Services;

// Datos para pagar por transferencia y canal de contacto del equipo (HU-20). Los valores
// reales van en la configuración del servidor (user-secrets o variables), no en el repositorio.
public class OpcionesPagoManual
{
    public const string Seccion = "PagoManual";

    public string? Alias { get; set; }
    public string? Cbu { get; set; }
    public string? Titular { get; set; }
    public string? Banco { get; set; }

    // A dónde mandar el comprobante. WhatsApp en formato internacional, ej. +5493425551234.
    public string? WhatsApp { get; set; }
    public string? Correo { get; set; }

    // Nulo si no hay ningún canal cargado.
    public ContactoRespuesta? Contacto()
    {
        var digitos = new string((WhatsApp ?? "").Where(char.IsAsciiDigit).ToArray());
        var whatsApp = digitos.Length > 0 ? $"+{digitos}" : null;
        return whatsApp is null && Limpio(Correo) is null ? null : new(whatsApp, Limpio(Correo));
    }

    // Nulo si falta algo necesario: a medias no se muestra, para que nadie transfiera sin
    // poder comprobar el titular o sin saber a dónde mandar el comprobante.
    public DatosPagoRespuesta? DatosPago() =>
        (Limpio(Alias) ?? Limpio(Cbu)) is null || Limpio(Titular) is null || Contacto() is null
            ? null
            : new(Limpio(Alias), Limpio(Cbu), Limpio(Titular)!, Limpio(Banco));

    private static string? Limpio(string? valor) => string.IsNullOrWhiteSpace(valor) ? null : valor.Trim();
}

public record ContactoRespuesta(string? WhatsApp, string? Correo);

public record DatosPagoRespuesta(string? Alias, string? Cbu, string Titular, string? Banco);
