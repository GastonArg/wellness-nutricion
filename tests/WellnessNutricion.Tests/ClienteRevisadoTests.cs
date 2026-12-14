using System.Net;
using System.Net.Http.Json;
using WellnessNutricion.Api.Controllers;
using WellnessNutricion.Api.Models;

namespace WellnessNutricion.Tests;

// HU-22: etiqueta "Nuevo desde la web" hasta que el equipo revisa a la persona.
public sealed class ClienteRevisadoTests : IDisposable
{
    private const string Marca = "Marcada como revisada";
    private readonly AppDePrueba _app = new();

    [Fact]
    public async Task CA01_QuienHizoElTest_SeVeInscriptaConFenotipoYEtiqueta()
    {
        await HacerTest();
        await _app.Ingresar(AppDePrueba.Sofia);

        var fila = await Fila();
        Assert.True(fila.NuevoDesdeWeb);
        Assert.Equal(EstadoCliente.InscriptoId, fila.EstadoId);
        Assert.NotNull(fila.Fenotipo);
        Assert.True((await Ficha(fila.Id)).NuevoDesdeWeb);
    }

    [Fact]
    public async Task QuienEligioPlanSinTest_TambienTieneLaEtiqueta()
    {
        await _app.Cliente.PostAsJsonAsync("/api/eleccion-plan", new
        {
            plan = "completo", nombre = "Ana", email = "ana@ejemplo.com",
            codigoArea = "342", numeroTelefono = "8999567",
        });
        await _app.Ingresar(AppDePrueba.Sofia);

        Assert.True((await Fila()).NuevoDesdeWeb);
    }

    [Fact]
    public async Task AltaDelPortal_NoTieneLaEtiqueta()
    {
        await _app.Ingresar(AppDePrueba.Sofia);
        var respuesta = await _app.Cliente.PostAsJsonAsync("/api/clientes", new
        {
            nombre = "Ana Walter", email = "ana@ejemplo.com", codigoArea = "342", numeroTelefono = "8999567",
        });
        Assert.Equal(HttpStatusCode.Created, respuesta.StatusCode);

        Assert.False((await Fila()).NuevoDesdeWeb);
    }

    [Fact]
    public async Task CA02_MarcarRevisado_QuitaLaEtiqueta_YAuditaUnaSolaVez()
    {
        await HacerTest();
        await _app.Ingresar(AppDePrueba.Sofia);
        var id = (await Fila()).Id;
        var abierta = await Ficha(id);

        Assert.Equal(HttpStatusCode.NoContent, (await Revisar(id)).StatusCode);
        Assert.Equal(HttpStatusCode.NoContent, (await Revisar(id)).StatusCode);

        Assert.False((await Fila()).NuevoDesdeWeb);
        _app.ConBase(db => Assert.NotNull(
            db.RegistrosActividad.Single(r => r.Descripcion == Marca).AdministradorId));
        // La ficha que ya estaba abierta se puede guardar sin aviso de "lo modificaron".
        Assert.Equal(HttpStatusCode.NoContent, (await Guardar(abierta, "Ana María")).StatusCode);
    }

    [Theory]
    [InlineData("Ana")] // sin cambios
    [InlineData("Ana María")]
    public async Task CA02_AbrirYGuardar_QuitaLaEtiqueta(string nombre)
    {
        await HacerTest();
        await _app.Ingresar(AppDePrueba.Sofia);

        var respuesta = await Guardar(await Ficha((await Fila()).Id), nombre);

        Assert.Equal(HttpStatusCode.NoContent, respuesta.StatusCode);
        Assert.False((await Fila()).NuevoDesdeWeb);
        _app.ConBase(db => Assert.Single(db.RegistrosActividad, r => r.Descripcion == Marca));
    }

    [Fact]
    public async Task RepetirElTest_NoVuelveAPonerLaEtiqueta()
    {
        await HacerTest();
        await _app.Ingresar(AppDePrueba.Sofia);
        await Revisar((await Fila()).Id);

        await HacerTest();

        Assert.False((await Fila()).NuevoDesdeWeb);
    }

    [Fact]
    public async Task SinSesionInexistenteOEliminado_NoSePuedeRevisar()
    {
        await HacerTest();
        Assert.Equal(HttpStatusCode.Unauthorized, (await Revisar(Guid.NewGuid())).StatusCode);

        await _app.Ingresar(AppDePrueba.Sofia);
        Assert.Equal(HttpStatusCode.NotFound, (await Revisar(Guid.NewGuid())).StatusCode);
        var id = (await Fila()).Id;
        await _app.Cliente.DeleteAsync($"/api/clientes/{id}");
        Assert.Equal(HttpStatusCode.NotFound, (await Revisar(id)).StatusCode);
    }

    private Task<HttpResponseMessage> Revisar(Guid id) =>
        _app.Cliente.PostAsync($"/api/clientes/{id}/revisado", null);

    private async Task<ClienteFilaRespuesta> Fila() =>
        Assert.Single((await _app.Cliente.GetFromJsonAsync<PanelClientesRespuesta>("/api/clientes"))!.Clientes);

    private async Task<ClienteDetalleRespuesta> Ficha(Guid id) =>
        (await _app.Cliente.GetFromJsonAsync<ClienteDetalleRespuesta>($"/api/clientes/{id}"))!;

    private Task<HttpResponseMessage> Guardar(ClienteDetalleRespuesta c, string nombre) =>
        _app.Cliente.PutAsJsonAsync($"/api/clientes/{c.Id}", new
        {
            nombre, c.Email, codigoArea = "342", numeroTelefono = "8999567",
            fenotipoId = c.Fenotipo?.Id, planId = c.Plan?.Id, objetivoId = c.Objetivo?.Id,
            c.FechaInscripcion, c.PagoRecibido, c.EstadoId, c.Version,
        });

    private async Task HacerTest()
    {
        List<int> preguntas = [];
        _app.ConBase(db => preguntas = db.Preguntas.Select(p => p.Id).ToList());
        var respuesta = await _app.Cliente.PostAsJsonAsync("/api/test-efca", new
        {
            idEnvio = Guid.NewGuid(),
            respuestas = preguntas.Select(p => new { preguntaId = p, valor = 3 }),
            nombre = "Ana", email = "ana@ejemplo.com", codigoArea = "342", numeroTelefono = "8999567",
            textoConsentimientoId = 1, aceptaConsentimiento = true,
        });
        Assert.True(respuesta.IsSuccessStatusCode, await respuesta.Content.ReadAsStringAsync());
    }

    public void Dispose() => _app.Dispose();
}
