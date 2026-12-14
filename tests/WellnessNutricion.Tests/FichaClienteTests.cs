using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WellnessNutricion.Api.Controllers;
using WellnessNutricion.Api.Models;

namespace WellnessNutricion.Tests;

// HU-05: detalle y edición de cliente.
public sealed class FichaClienteTests : IDisposable
{
    private const string Marilina = "marilina@pendiente.local";

    private readonly AppDePrueba _app = new();
    private readonly Guid _id = Guid.NewGuid();

    public FichaClienteTests()
    {
        _app.ConBase(db =>
        {
            db.Clientes.AddRange(
                new Cliente
                {
                    RevisadoEn = DateTime.UtcNow,
                    Id = _id, Nombre = "Ana Walter", Email = "ana@ejemplo.com", Telefono = "+5493428999567",
                    FechaInscripcion = new DateOnly(2026, 11, 1), CreadoEn = DateTime.UtcNow.AddDays(-1),
                },
                new Cliente
                {
                    RevisadoEn = DateTime.UtcNow,
                    Nombre = "Pedro Paz", Email = "pedro@ejemplo.com", Telefono = "+5491155551234",
                });
            db.SaveChanges();
        });
    }

    [Fact]
    public async Task SinSesion_NoSeVeNiSeEdita()
    {
        Assert.Equal(HttpStatusCode.Unauthorized, (await _app.Cliente.GetAsync(Ruta)).StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized,
            (await _app.Cliente.PutAsJsonAsync(Ruta, new { })).StatusCode);
    }

    [Fact]
    public async Task CA01_LaFichaTraeLosDatosDelCliente()
    {
        var ficha = await Abrir();

        Assert.Equal("Ana Walter", ficha.Nombre);
        Assert.Equal("Inscripto", ficha.Estado);
        Assert.Equal("Pago pendiente", ficha.EstadoVisible);
        Assert.Null(ficha.Plan);
    }

    [Fact]
    public async Task CA02_CambiarElPlan_GuardaYAuditaConQuienLoHizo()
    {
        var ficha = await Abrir(Marilina);
        Assert.Equal(HttpStatusCode.NoContent, (await Guardar(Edicion(ficha) with { PlanId = 3 })).StatusCode);

        Assert.Equal("Premium", (await Abrir()).Plan!.Descripcion);
        Assert.Equal([("Marilina", "Plan: Sin definir → Premium")], Auditoria());
    }

    [Fact]
    public async Task CadaCampoQueCambiaQuedaAuditado()
    {
        var edicion = Edicion(await Abrir()) with
        {
            Nombre = "Ana W", Email = "ANA.W@ejemplo.com", NumeroTelefono = "8999568", FenotipoId = 4, ObjetivoId = 1,
            FechaInscripcion = new DateOnly(2026, 11, 2), FechaNacimiento = new DateOnly(1990, 5, 10),
            Observacion = "Dato sensible",
        };
        await Guardar(edicion);

        var textos = Auditoria().Select(a => a.Texto).ToList();
        Assert.Equal(8, textos.Count);
        Assert.Contains("Nombre: Ana Walter → Ana W", textos);
        Assert.Contains("Correo: ana@ejemplo.com → ana.w@ejemplo.com", textos);
        Assert.Contains("Teléfono: +5493428999567 → +5493428999568", textos);
        Assert.Contains("Fenotipo: Sin evaluar → Emocional / Picoteador", textos);
        Assert.Contains("Fecha de inscripción: 01/11/2026 → 02/11/2026", textos);
        Assert.Contains("Fecha de nacimiento: Sin dato → 10/05/1990", textos);
        Assert.Contains("Modificó las observaciones", textos);
    }

    [Fact]
    public async Task SinCambios_NoAuditaNada()
    {
        // El mismo teléfono escrito de otra forma no es un cambio (regla 4.8).
        var edicion = Edicion(await Abrir()) with { CodigoArea = "0342", NumeroTelefono = "15 899-9567" };

        Assert.Equal(HttpStatusCode.NoContent, (await Guardar(edicion)).StatusCode);
        Assert.Empty(Auditoria());
    }

    [Fact]
    public async Task CA03_CorreoOTelefonoInvalidos_NoGuarda()
    {
        var edicion = Edicion(await Abrir()) with { Nombre = "Otro" };

        Assert.Equal("Email", await CampoConError(edicion with { Email = "" }));
        Assert.Equal("Telefono", await CampoConError(edicion with { CodigoArea = "", NumeroTelefono = "" }));
        Assert.Equal("Telefono", await CampoConError(edicion with { NumeroTelefono = "899" }));
        Assert.Equal("FechaInscripcion", await CampoConError(edicion with { FechaInscripcion = null }));
        Assert.Equal("Ana Walter", (await Abrir()).Nombre);
    }

    [Fact]
    public async Task CorreoDeOtroCliente_AvisaDeQuienEs()
    {
        var respuesta = await Guardar(Edicion(await Abrir()) with { Email = "Pedro@ejemplo.com" });

        Assert.Equal(HttpStatusCode.Conflict, respuesta.StatusCode);
        Assert.Equal("Pedro Paz",
            (await respuesta.Content.ReadFromJsonAsync<ClienteExistenteRespuesta>())!.Nombre);
    }

    [Fact]
    public async Task CA05_SiOtraLoModifico_AvisaQueCambioYPermiteGuardarIgual()
    {
        var abiertaPorSofia = Edicion(await Abrir());
        await Guardar(Edicion(await Abrir(Marilina)) with { PlanId = 3 });

        await _app.Ingresar(AppDePrueba.Sofia);
        var edicion = abiertaPorSofia with { Nombre = "Ana W" };
        var respuesta = await Guardar(edicion);

        Assert.Equal(HttpStatusCode.PreconditionFailed, respuesta.StatusCode);
        var aviso = await respuesta.Content.ReadFromJsonAsync<ClienteModificadoRespuesta>();
        Assert.Equal([new CambioRespuesta("Marilina", "Plan: Sin definir → Premium")], aviso!.Cambios);
        Assert.Equal("Ana Walter", (await Abrir()).Nombre);

        Assert.Equal(HttpStatusCode.NoContent, (await Guardar(edicion with { Forzar = true })).StatusCode);
        Assert.Equal("Ana W", (await Abrir()).Nombre);
    }

    [Fact]
    public async Task ClienteInexistente_Devuelve404()
    {
        var edicion = Edicion(await Abrir());
        var ruta = $"/api/clientes/{Guid.NewGuid()}";

        Assert.Equal(HttpStatusCode.NotFound, (await _app.Cliente.GetAsync(ruta)).StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, (await _app.Cliente.PutAsJsonAsync(ruta, edicion)).StatusCode);
    }

    public void Dispose() => _app.Dispose();

    private string Ruta => $"/api/clientes/{_id}";

    private async Task<ClienteDetalleRespuesta> Abrir(string como = AppDePrueba.Sofia)
    {
        await _app.Ingresar(como);
        return (await _app.Cliente.GetFromJsonAsync<ClienteDetalleRespuesta>(Ruta))!;
    }

    private Task<HttpResponseMessage> Guardar(EdicionClienteSolicitud edicion) =>
        _app.Cliente.PutAsJsonAsync(Ruta, edicion);

    private async Task<string> CampoConError(EdicionClienteSolicitud edicion)
    {
        var respuesta = await Guardar(edicion);
        Assert.Equal(HttpStatusCode.BadRequest, respuesta.StatusCode);
        return Assert.Single((await respuesta.Content.ReadFromJsonAsync<ValidationProblemDetails>())!.Errors).Key;
    }

    private static EdicionClienteSolicitud Edicion(ClienteDetalleRespuesta c) => new(
        c.Nombre, c.Email, "342", "8999567", c.Fenotipo?.Id, c.Plan?.Id, c.FechaInscripcion,
        c.FechaNacimiento, c.Objetivo?.Id, c.Observacion, c.PagoRecibido, c.FechaPago, c.EstadoId,
        c.ProximaAccion?.Id, c.ProximaAccion?.Fecha, c.Version);

    private List<(string? Autor, string Texto)> Auditoria()
    {
        List<(string?, string)> textos = [];
        _app.ConBase(db => textos = db.RegistrosActividad.Include(r => r.Administrador)
            .Where(r => r.ClienteId == _id).AsEnumerable()
            .Select(r => (r.Administrador?.Nombre, r.Descripcion)).ToList());
        return textos;
    }
}
