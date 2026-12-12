using System.ComponentModel.DataAnnotations;
using System.Text.RegularExpressions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.EntityFrameworkCore;
using WellnessNutricion.Api.Data;
using WellnessNutricion.Api.Models;
using WellnessNutricion.Api.Services;

namespace WellnessNutricion.Api.Controllers;

// Test EFCA público (spec 02): formulario, envío y resultado.
[ApiController]
[AllowAnonymous]
[Route("api/test-efca")]
public partial class TestEfcaController : ControllerBase
{
    public const string PoliticaEnvio = "envio-test-efca";

    private readonly ApplicationDbContext _db;
    private readonly RegistroTestEfca _registro;

    public TestEfcaController(ApplicationDbContext db, RegistroTestEfca registro)
    {
        _db = db;
        _registro = registro;
    }

    // GET: api/test-efca/formulario
    // Preguntas, objetivos y consentimiento vigente, todo desde el catálogo.
    [HttpGet("formulario")]
    public async Task<ActionResult<FormularioTestRespuesta>> GetFormulario(CancellationToken ct)
    {
        var preguntas = await _db.Preguntas
            .AsNoTracking()
            .Where(p => p.EstaActivo)
            .OrderBy(p => p.Orden)
            .Select(p => new PreguntaRespuesta(p.Id, p.Orden, p.Texto))
            .ToListAsync(ct);

        var objetivos = await _db.Objetivos
            .AsNoTracking()
            .Where(o => o.EstaActivo)
            .OrderBy(o => o.Orden)
            .Select(o => new ObjetivoRespuesta(o.Id, o.Descripcion))
            .ToListAsync(ct);

        var consentimiento = await _db.TextosConsentimiento
            .AsNoTracking()
            .Where(t => t.EstaActivo)
            .Select(t => new ConsentimientoRespuesta(t.Id, t.Version, t.Titulo, t.Contenido))
            .SingleOrDefaultAsync(ct);

        if (consentimiento is null)
        {
            return Problem("No hay un consentimiento vigente configurado.", statusCode: 500);
        }

        return new FormularioTestRespuesta(preguntas, objetivos, consentimiento);
    }

    // POST: api/test-efca
    // Valida, calcula en el servidor y guarda todo. Si se reenvía el mismo IdEnvio
    // (doble clic o reintento) devuelve el resultado ya guardado sin duplicar.
    [HttpPost]
    [EnableRateLimiting(PoliticaEnvio)]
    public async Task<ActionResult<ResultadoTestRespuesta>> EnviarTest(
        EnvioTestSolicitud envio, CancellationToken ct)
    {
        var yaGuardado = await ResultadoPorIdEnvioAsync(envio.IdEnvio, ct);
        if (yaGuardado is not null)
        {
            return yaGuardado;
        }

        var preguntas = await _db.Preguntas
            .AsNoTracking()
            .Where(p => p.EstaActivo)
            .Select(p => new PreguntaCalculo(p.Id, p.FenotipoId, p.Invertida))
            .ToListAsync(ct);

        var fenotipos = await _db.Fenotipos
            .AsNoTracking()
            .Where(f => f.EstaActivo)
            .ToListAsync(ct);

        var consentimientoVigenteId = await _db.TextosConsentimiento
            .Where(t => t.EstaActivo)
            .Select(t => (int?)t.Id)
            .SingleOrDefaultAsync(ct);

        var datos = await ValidarAsync(envio, preguntas, consentimientoVigenteId, ct);
        if (datos is null)
        {
            return ValidationProblem(ModelState);
        }

        var calculo = CalculadoraEfca.Calcular(
            preguntas,
            fenotipos.Select(ParaCalculo).ToList(),
            envio.Respuestas.ToDictionary(r => r.PreguntaId, r => r.Valor));

        var ip = HttpContext.Connection.RemoteIpAddress?.ToString();
        if (ip is { Length: > 45 })
        {
            ip = ip[..45];
        }

        try
        {
            await _registro.RegistrarAsync(datos, calculo, consentimientoVigenteId!.Value, ip, ct);
        }
        catch (DbUpdateException)
        {
            // Dos envíos simultáneos: el mismo IdEnvio (doble clic) o el mismo correo.
            _db.ChangeTracker.Clear();

            var guardado = await ResultadoPorIdEnvioAsync(envio.IdEnvio, ct);
            if (guardado is not null)
            {
                return guardado;
            }

            // Mismo correo creado en paralelo: se reintenta una vez, ahora lo encuentra.
            await _registro.RegistrarAsync(datos, calculo, consentimientoVigenteId!.Value, ip, ct);
        }

        return (await ResultadoPorIdEnvioAsync(envio.IdEnvio, ct))!;
    }

    // GET: api/test-efca/resultado/{token}
    // Último resultado del cliente dueño del token (para recargar la pantalla).
    [HttpGet("resultado/{token}")]
    public async Task<ActionResult<ResultadoTestRespuesta>> GetResultado(string token, CancellationToken ct)
    {
        var ahora = DateTime.UtcNow;

        var testId = await _db.TestsEfca
            .AsNoTracking()
            .Where(t => t.Cliente.TokenAcceso == token && t.Cliente.TokenVenceEn > ahora)
            .OrderByDescending(t => t.RealizadoEn)
            .Select(t => (Guid?)t.Id)
            .FirstOrDefaultAsync(ct);

        if (testId is null)
        {
            return NotFound(new { mensaje = "El enlace no es válido o venció." });
        }

        return (await ResultadoPorIdEnvioAsync(testId.Value, ct))!;
    }

    private async Task<DatosTest?> ValidarAsync(
        EnvioTestSolicitud envio,
        IReadOnlyCollection<PreguntaCalculo> preguntas,
        int? consentimientoVigenteId,
        CancellationToken ct)
    {
        if (!envio.AceptaConsentimiento)
        {
            ModelState.AddModelError(nameof(envio.AceptaConsentimiento),
                "Aceptá el consentimiento informado para continuar.");
        }
        else if (consentimientoVigenteId is null || envio.TextoConsentimientoId != consentimientoVigenteId)
        {
            ModelState.AddModelError(nameof(envio.TextoConsentimientoId),
                "El texto del consentimiento se actualizó. Recargá la página para leer la versión vigente.");
        }

        if (envio.Respuestas.GroupBy(r => r.PreguntaId).Any(g => g.Count() > 1))
        {
            ModelState.AddModelError(nameof(envio.Respuestas), "Hay preguntas respondidas más de una vez.");
        }
        else
        {
            var respuestas = envio.Respuestas.ToDictionary(r => r.PreguntaId, r => r.Valor);
            var faltantes = CalculadoraEfca.PreguntasSinRespuestaValida(preguntas, respuestas);
            if (faltantes.Count > 0)
            {
                var cuantas = faltantes.Count == 1 ? "Te falta 1 pregunta" : $"Te faltan {faltantes.Count} preguntas";
                ModelState.AddModelError(nameof(envio.Respuestas),
                    $"{cuantas}: {string.Join(", ", faltantes)}.");
            }
        }

        var telefono = envio.Telefono.Trim();
        if (!TelefonoValido().IsMatch(telefono) || telefono.Count(char.IsDigit) < 6)
        {
            ModelState.AddModelError(nameof(envio.Telefono),
                "Ingresá un teléfono válido (solo números, espacios, +, - o paréntesis).");
        }

        if (envio.FechaNacimiento is { } nacimiento)
        {
            var hoy = DateOnly.FromDateTime(DateTime.UtcNow);
            if (nacimiento > hoy)
            {
                ModelState.AddModelError(nameof(envio.FechaNacimiento), "La fecha de nacimiento no puede ser futura.");
            }
            else if (nacimiento.AddYears(18) > hoy)
            {
                ModelState.AddModelError(nameof(envio.FechaNacimiento),
                    "El programa es para personas adultas (18 años o más).");
            }
        }

        if (envio.ObjetivoId is { } objetivoId
            && !await _db.Objetivos.AnyAsync(o => o.Id == objetivoId && o.EstaActivo, ct))
        {
            ModelState.AddModelError(nameof(envio.ObjetivoId), "El objetivo elegido no es válido.");
        }

        if (!ModelState.IsValid)
        {
            return null;
        }

        return new DatosTest(
            envio.IdEnvio,
            envio.Nombre.Trim(),
            envio.Email.Trim().ToLowerInvariant(),
            telefono,
            envio.FechaNacimiento,
            envio.ObjetivoId);
    }

    private async Task<ResultadoTestRespuesta?> ResultadoPorIdEnvioAsync(Guid testId, CancellationToken ct)
    {
        var test = await _db.TestsEfca
            .AsNoTracking()
            .Include(t => t.Cliente)
            .Include(t => t.FenotipoPredominante)
            .Include(t => t.Resultados).ThenInclude(r => r.Fenotipo)
            .SingleOrDefaultAsync(t => t.Id == testId, ct);

        if (test is null)
        {
            return null;
        }

        var predominante = test.FenotipoPredominante;
        var descripcion = test.NivelPredominante switch
        {
            NivelFenotipo.Bajo => predominante.TextoBajo,
            NivelFenotipo.Medio => predominante.TextoMedio,
            _ => predominante.TextoAlto,
        };

        return new ResultadoTestRespuesta(
            test.Cliente.TokenAcceso!,
            test.Cliente.Email,
            new PredominanteRespuesta(
                predominante.Codigo,
                predominante.NombreResultado,
                predominante.Icono,
                test.NivelPredominante,
                descripcion ?? string.Empty),
            test.Resultados
                .OrderBy(r => r.FenotipoId)
                .Select(r => new PuntajeRespuesta(
                    r.Fenotipo.Codigo,
                    r.Fenotipo.Descripcion,
                    r.Puntaje,
                    r.Fenotipo.PuntajeMax ?? 0,
                    r.Nivel,
                    r.EsPredominante))
                .ToList());
    }

    private static FenotipoCalculo ParaCalculo(Fenotipo f) => new(
        f.Id,
        f.UmbralBajo ?? throw FaltaUmbral(f),
        f.UmbralMedio ?? throw FaltaUmbral(f),
        f.PuntajeMax ?? throw FaltaUmbral(f));

    private static InvalidOperationException FaltaUmbral(Fenotipo f) =>
        new($"El fenotipo '{f.Codigo}' no tiene umbrales o puntaje máximo cargados.");

    [GeneratedRegex(@"^[0-9+\-() ]{6,30}$")]
    private static partial Regex TelefonoValido();
}

// ── Lo que se recibe ──

public record EnvioTestSolicitud(
    // Lo genera el navegador una vez por test: evita duplicados por doble clic o reintento.
    [Required(ErrorMessage = "Falta el identificador del envío.")]
    Guid IdEnvio,

    [Required(ErrorMessage = "Faltan las respuestas.")]
    List<RespuestaSolicitud> Respuestas,

    [Required(ErrorMessage = "Ingresá tu nombre y apellido.")]
    [MaxLength(150, ErrorMessage = "El nombre es demasiado largo.")]
    string Nombre,

    [Required(ErrorMessage = "Ingresá tu correo electrónico.")]
    [EmailAddress(ErrorMessage = "Ingresá un correo electrónico válido.")]
    [MaxLength(150, ErrorMessage = "El correo es demasiado largo.")]
    string Email,

    [Required(ErrorMessage = "Ingresá tu WhatsApp o teléfono.")]
    [MaxLength(30, ErrorMessage = "El teléfono es demasiado largo.")]
    string Telefono,

    DateOnly? FechaNacimiento,
    int? ObjetivoId,
    int TextoConsentimientoId,
    bool AceptaConsentimiento);

public record RespuestaSolicitud(int PreguntaId, int Valor);

// ── Lo que se devuelve ──

public record FormularioTestRespuesta(
    List<PreguntaRespuesta> Preguntas,
    List<ObjetivoRespuesta> Objetivos,
    ConsentimientoRespuesta Consentimiento);

public record PreguntaRespuesta(int Id, int Orden, string Texto);

public record ObjetivoRespuesta(int Id, string Descripcion);

public record ConsentimientoRespuesta(int Id, string Version, string Titulo, string Contenido);

public record ResultadoTestRespuesta(
    string Token,
    string Email,
    PredominanteRespuesta Predominante,
    List<PuntajeRespuesta> Fenotipos);

public record PredominanteRespuesta(
    string Codigo,
    string Nombre,
    string? Icono,
    string Nivel,
    string Descripcion);

public record PuntajeRespuesta(
    string Codigo,
    string Nombre,
    int Puntaje,
    int PuntajeMax,
    string Nivel,
    bool EsPredominante);
