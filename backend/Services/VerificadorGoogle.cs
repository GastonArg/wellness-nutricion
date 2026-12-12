using System.ComponentModel.DataAnnotations;
using Google.Apis.Auth;
using Microsoft.Extensions.Options;

namespace WellnessNutricion.Api.Services;

public class OpcionesGoogle
{
    public const string Seccion = "Google";

    // Identifica a nuestra aplicación ante Google. No es secreto.
    [Required]
    public string ClientId { get; set; } = string.Empty;
}

public interface IVerificadorGoogle
{
    // Devuelve el email verificado de la cuenta, o null si el comprobante no es válido.
    Task<string?> ObtenerEmailAsync(string credencial);
}

public class VerificadorGoogle(IOptions<OpcionesGoogle> opciones) : IVerificadorGoogle
{
    public async Task<string?> ObtenerEmailAsync(string credencial)
    {
        try
        {
            // Comprueba firma de Google, vencimiento y que sea para nuestra aplicación.
            var datos = await GoogleJsonWebSignature.ValidateAsync(
                credencial,
                new GoogleJsonWebSignature.ValidationSettings
                {
                    Audience = [opciones.Value.ClientId],
                });

            return datos.EmailVerified ? datos.Email : null;
        }
        // Con un comprobante mal armado la librería lanza errores de formato o de JSON.
        catch (Exception error) when (error is InvalidJwtException or FormatException
            or ArgumentException or Newtonsoft.Json.JsonException)
        {
            return null;
        }
    }
}
