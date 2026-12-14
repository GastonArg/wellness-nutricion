using System.Security.Cryptography;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using WellnessNutricion.Api.Data;
using WellnessNutricion.Api.Models;

namespace WellnessNutricion.Api.Services;

// Guarda un test EFCA completado (spec 02, flujo principal, paso 6, y modelo V5.0, 4.6):
// crea o vincula el cliente, guarda test, resultados y consentimiento,
// y deja todo en la auditoría. Todo en un solo SaveChanges (transaccional).
public class RegistroTestEfca
{
    private readonly ApplicationDbContext _db;
    private readonly OpcionesTokenAcceso _opcionesToken;

    public RegistroTestEfca(ApplicationDbContext db, IOptions<OpcionesTokenAcceso> opcionesToken)
    {
        _db = db;
        _opcionesToken = opcionesToken.Value;
    }

    public async Task<Cliente> RegistrarAsync(
        DatosTest datos,
        ResultadoCalculo calculo,
        int textoConsentimientoId,
        string? ipOrigen,
        CancellationToken ct)
    {
        var ahora = DateTime.UtcNow;
        var fenotipos = await _db.Fenotipos.AsNoTracking().ToDictionaryAsync(f => f.Id, ct);
        var objetivos = await _db.Objetivos.AsNoTracking().ToDictionaryAsync(o => o.Id, ct);

        var cliente = await _db.Clientes.SingleOrDefaultAsync(c => c.Email == datos.Email, ct);
        var auditoria = new List<string>();

        if (cliente is null)
        {
            cliente = new Cliente
            {
                Email = datos.Email,
                Nombre = datos.Nombre,
                Telefono = datos.Telefono,
                FechaNacimiento = datos.FechaNacimiento,
                ObjetivoId = datos.ObjetivoId,
                Origen = OrigenCliente.TestEfca,
                EstadoId = EstadoCliente.InscriptoId,
                PagoRecibido = false,
                CreadoEn = ahora,
            };
            _db.Clientes.Add(cliente);
            auditoria.Add("Persona agregada desde el test EFCA");
        }
        else
        {
            // Correo existente: se vincula y se actualizan sus datos. Un opcional vacío
            // no borra lo guardado. No cambian estado, plan, pago, observaciones ni origen.
            if (cliente.EliminadoEn is not null)
            {
                auditoria.Add("Persona restaurada: volvió a completar el test EFCA");
                cliente.EliminadoEn = null;
            }

            auditoria.Add("Completó nuevamente el test EFCA");

            if (cliente.Nombre != datos.Nombre)
            {
                auditoria.Add($"Nombre: {cliente.Nombre} → {datos.Nombre}");
                cliente.Nombre = datos.Nombre;
            }

            if (cliente.Telefono != datos.Telefono)
            {
                auditoria.Add($"Teléfono: {cliente.Telefono} → {datos.Telefono}");
                cliente.Telefono = datos.Telefono;
            }

            if (datos.FechaNacimiento is { } fecha && cliente.FechaNacimiento != fecha)
            {
                auditoria.Add($"Fecha de nacimiento: {Fecha(cliente.FechaNacimiento)} → {Fecha(fecha)}");
                cliente.FechaNacimiento = fecha;
            }

            if (datos.ObjetivoId is { } objetivoId && cliente.ObjetivoId != objetivoId)
            {
                var anterior = cliente.ObjetivoId is { } id ? objetivos[id].Descripcion : "Sin definir";
                auditoria.Add($"Objetivo: {anterior} → {objetivos[objetivoId].Descripcion}");
                cliente.ObjetivoId = objetivoId;
            }

            cliente.ActualizadoEn = ahora;
        }

        // El fenotipo del cliente pasa a ser el del último test inicial.
        if (cliente.FenotipoId != calculo.FenotipoPredominanteId)
        {
            if (cliente.FenotipoId is { } anteriorId)
            {
                auditoria.Add(
                    $"Fenotipo: {fenotipos[anteriorId].Descripcion} → {fenotipos[calculo.FenotipoPredominanteId].Descripcion}");
            }

            cliente.FenotipoId = calculo.FenotipoPredominanteId;
        }

        // Siempre uno nuevo: si otra persona hizo antes un test con este correo, su enlace
        // deja de servir y no puede ver este resultado.
        _opcionesToken.Renovar(cliente, ahora);

        var test = new TestEfca
        {
            Id = datos.IdEnvio,
            Cliente = cliente,
            Momento = MomentoTest.Inicial,
            FenotipoPredominanteId = calculo.FenotipoPredominanteId,
            NivelPredominante = calculo.NivelPredominante,
            RealizadoEn = ahora,
            Consentimiento = new Consentimiento
            {
                TextoConsentimientoId = textoConsentimientoId,
                Aceptado = true,
                AceptadoEn = ahora,
                IpOrigen = ipOrigen,
            },
        };

        // Solo el resultado: las 16 respuestas no se guardan.
        foreach (var puntaje in calculo.Puntajes)
        {
            test.Resultados.Add(new ResultadoFenotipo
            {
                FenotipoId = puntaje.FenotipoId,
                Puntaje = puntaje.Puntaje,
                Nivel = puntaje.Nivel,
                EsPredominante = puntaje.EsPredominante,
            });
        }

        _db.TestsEfca.Add(test);

        foreach (var descripcion in auditoria)
        {
            _db.RegistrosActividad.Add(new RegistroActividad
            {
                Cliente = cliente,
                AdministradorId = null, // lo generó el sistema
                Descripcion = descripcion,
                CreadoEn = ahora,
            });
        }

        await _db.SaveChangesAsync(ct);

        return cliente;
    }

    private static string Fecha(DateOnly? fecha) =>
        fecha?.ToString("dd/MM/yyyy") ?? "Sin dato";
}

// Datos personales ya validados y normalizados.
public record DatosTest(
    Guid IdEnvio,
    string Nombre,
    string Email,
    string Telefono,
    DateOnly? FechaNacimiento,
    int? ObjetivoId);

public class OpcionesTokenAcceso
{
    public const string Seccion = "TokenAcceso";

    // Plazo del enlace de elección de plan (spec 01, nota 9: se sugieren 7 días).
    public int DiasVigencia { get; set; } = 7;

    // Reemplaza el enlace: el anterior deja de funcionar.
    public void Renovar(Cliente cliente, DateTime ahora)
    {
        cliente.TokenAcceso = NuevoToken();
        cliente.TokenVenceEn = ahora.AddDays(DiasVigencia);
    }

    // Extiende el enlace vigente; si no hay o venció, genera uno nuevo.
    public void AsegurarVigente(Cliente cliente, DateTime ahora)
    {
        if (cliente.TokenAcceso is null || cliente.TokenVenceEn is null || cliente.TokenVenceEn <= ahora)
        {
            Renovar(cliente, ahora);
        }

        cliente.TokenVenceEn = ahora.AddDays(DiasVigencia);
    }

    // 32 bytes aleatorios en base64 apto para URL (43 caracteres): no adivinable.
    private static string NuevoToken() =>
        Convert.ToBase64String(RandomNumberGenerator.GetBytes(32))
            .TrimEnd('=')
            .Replace('+', '-')
            .Replace('/', '_');
}
