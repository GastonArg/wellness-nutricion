using System.Text.RegularExpressions;
using PhoneNumbers;

namespace WellnessNutricion.Api.Services;

// Formato del teléfono (modelo V5.0, regla 4.8): se carga en dos campos, se asume
// celular y se guarda en E.164, ej. 342 + 8999567 => +5493428999567.
public static partial class Telefono
{
    public const string MensajeVacio = "Ingresá el WhatsApp o teléfono.";
    public const string MensajeInvalido = "Revisá el código de área y el número (sin 0 ni 15)";

    // Total de dígitos de código de área + número en Argentina.
    private const int Digitos = 10;

    public static string MensajeError(string? codigoArea, string? numero) =>
        string.IsNullOrWhiteSpace(codigoArea) && string.IsNullOrWhiteSpace(numero)
            ? MensajeVacio
            : MensajeInvalido;

    // Devuelve el teléfono normalizado, o null si no es válido.
    public static string? Normalizar(string? codigoArea, string? numero)
    {
        var area = Separadores().Replace(codigoArea ?? string.Empty, string.Empty);
        var local = Separadores().Replace(numero ?? string.Empty, string.Empty);

        if (area.StartsWith('0'))
        {
            area = area[1..];
        }

        if (area.Length + local.Length == Digitos + 2 && local.StartsWith("15", StringComparison.Ordinal))
        {
            local = local[2..];
        }

        if (!SoloDigitos().IsMatch(area + local)
            || area.Length is < 2 or > 4
            || area.Length + local.Length != Digitos)
        {
            return null;
        }

        // "Posible" y no "válido": la tabla de rangos de la librería rechaza números que
        // HU-15 CA-04 pide aceptar (342 8999567) y no coincide con la del navegador.
        var e164 = $"+549{area}{local}";
        var libreria = PhoneNumberUtil.GetInstance();
        return libreria.IsPossibleNumber(libreria.Parse(e164, null)) ? e164 : null;
    }

    [GeneratedRegex(@"[\s\-.()]")]
    private static partial Regex Separadores();

    [GeneratedRegex(@"^[0-9]+\z")]
    private static partial Regex SoloDigitos();
}
