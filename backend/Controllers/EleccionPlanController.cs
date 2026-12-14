using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.Extensions.Options;
using WellnessNutricion.Api.Models;
using WellnessNutricion.Api.Services;

namespace WellnessNutricion.Api.Controllers;

// Elección de plan desde la web (HU-18 y HU-19, modelo V5.0, 4.7).
[ApiController]
[AllowAnonymous]
[Route("api/eleccion-plan")]
public class EleccionPlanController : ControllerBase
{
    public const string PoliticaEnvio = "envio-eleccion-plan";

    private readonly RegistroEleccionPlan _registro;
    private readonly OpcionesPagoManual _pago;

    public EleccionPlanController(RegistroEleccionPlan registro, IOptionsSnapshot<OpcionesPagoManual> pago)
    {
        _registro = registro;
        _pago = pago.Value;
    }

    // GET: api/eleccion-plan/{token}
    // La persona se identifica solo con su TokenAcceso vigente. No devuelve datos personales.
    [HttpGet("{token}")]
    public async Task<ActionResult<EleccionPlanRespuesta>> GetEleccion(string token, CancellationToken ct)
    {
        var cliente = await _registro.ClientePorTokenAsync(token, ct);
        return cliente is null
            ? EnlaceInvalido()
            : new EleccionPlanRespuesta(cliente.Plan?.Codigo, cliente.Plan?.Nombre, cliente.PagoRecibido, _pago.Contacto());
    }

    // PUT: api/eleccion-plan/{token}
    [HttpPut("{token}")]
    public async Task<ActionResult<PlanConfirmadoRespuesta>> Elegir(string token, EleccionPlanSolicitud eleccion, CancellationToken ct) =>
        Responder(await _registro.ElegirConTokenAsync(token, eleccion.Plan, ct));

    // POST: api/eleccion-plan
    // Sin test: crea el cliente o lo vincula por correo. Como cualquiera puede escribir un correo
    // ajeno, no devuelve el token (permite ver el resultado del test) ni si la persona ya existía.
    [HttpPost]
    [EnableRateLimiting(PoliticaEnvio)]
    public async Task<ActionResult<PlanConfirmadoRespuesta>> ElegirSinTest(EleccionSinTestSolicitud eleccion, CancellationToken ct)
    {
        var telefono = Telefono.Normalizar(eleccion.CodigoArea, eleccion.NumeroTelefono);
        if (telefono is null)
        {
            ModelState.AddModelError(
                nameof(Telefono), Telefono.MensajeError(eleccion.CodigoArea, eleccion.NumeroTelefono));
            return ValidationProblem(ModelState);
        }

        var datos = new DatosContacto(
            eleccion.Nombre.Trim(), eleccion.Email.Trim().ToLowerInvariant(), telefono);
        return Responder(await _registro.ElegirConDatosAsync(datos, eleccion.Plan, ct));
    }

    private ActionResult<PlanConfirmadoRespuesta> Responder((ResultadoEleccion Resultado, Plan? Plan) eleccion)
    {
        switch (eleccion.Resultado)
        {
            case ResultadoEleccion.EnlaceInvalido:
                return EnlaceInvalido();
            case ResultadoEleccion.YaPago:
                return Conflict(new
                {
                    mensaje = "Tu pago ya está registrado. Para cambiar de plan, comunicate con el equipo.",
                    contacto = _pago.Contacto(),
                });
            case ResultadoEleccion.PlanNoDisponible:
                ModelState.AddModelError(
                    nameof(EleccionPlanSolicitud.Plan), "Ese plan ya no está disponible. Elegí otro.");
                return ValidationProblem(ModelState);
            default:
                var plan = eleccion.Plan!;
                // Sin precio todavía no sabe cuánto transferir: no se muestran los datos bancarios.
                return new PlanConfirmadoRespuesta(
                    plan.Nombre,
                    plan.Precio,
                    plan.Moneda,
                    plan.Precio is null ? null : _pago.DatosPago(),
                    _pago.Contacto());
        }
    }

    private NotFoundObjectResult EnlaceInvalido() =>
        NotFound(new { mensaje = "El enlace no es válido o venció." });
}

public record EleccionPlanSolicitud(
    [Required(ErrorMessage = "Elegí un plan.")]
    string Plan);

public record EleccionSinTestSolicitud(
    [Required(ErrorMessage = "Elegí un plan.")]
    string Plan,

    [Required(ErrorMessage = "Ingresá tu nombre y apellido.")]
    [MaxLength(150, ErrorMessage = "El nombre es demasiado largo.")]
    string Nombre,

    [Required(ErrorMessage = "Ingresá tu correo electrónico.")]
    [EmailAddress(ErrorMessage = "Ingresá un correo electrónico válido.")]
    [MaxLength(150, ErrorMessage = "El correo es demasiado largo.")]
    string Email,

    // Se validan juntos (regla 4.8); el error vuelve en "telefono".
    string? CodigoArea,
    string? NumeroTelefono);

// Plan nulo = todavía sin definir.
public record EleccionPlanRespuesta(
    string? PlanCodigo, string? PlanNombre, bool PagoRecibido, ContactoRespuesta? Contacto);

// Precio nulo = el equipo informa el monto. Pago nulo = el equipo coordina cómo pagar.
public record PlanConfirmadoRespuesta(
    string Plan, decimal? Precio, string? Moneda, DatosPagoRespuesta? Pago, ContactoRespuesta? Contacto);
