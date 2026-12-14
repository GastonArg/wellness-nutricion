using System.Net;
using System.Net.Http.Json;
using WellnessNutricion.Api.Controllers;

namespace WellnessNutricion.Tests;

// Enlace personal que entrega el test (HU-17). El correo no se verifica: quien haga el test con
// uno ajeno no puede quedarse con un enlace que muestre los resultados posteriores de esa persona.
public sealed class EnlaceDelTestTests : IDisposable
{
    private readonly AppDePrueba _app = new();

    [Fact]
    public async Task CadaTest_EntregaUnEnlaceNuevo_YElAnteriorDejaDeFuncionar()
    {
        var primero = await Resultado(Guid.NewGuid());
        var segundo = await Resultado(Guid.NewGuid());

        Assert.NotEqual(primero.Token, segundo.Token);
        Assert.Equal(HttpStatusCode.NotFound, await Abrir(primero.Token));
        Assert.Equal(HttpStatusCode.OK, await Abrir(segundo.Token));
    }

    [Fact]
    public async Task ReenviarElMismoTest_DevuelveElMismoEnlace()
    {
        var envio = Guid.NewGuid();

        Assert.Equal((await Resultado(envio)).Token, (await Resultado(envio)).Token);
    }

    [Fact]
    public async Task ReenviarUnTestViejo_NoEntregaElEnlaceActual()
    {
        var viejo = Guid.NewGuid();
        await Resultado(viejo);
        var actual = await Resultado(Guid.NewGuid());

        var respuesta = await Enviar(viejo);

        Assert.Equal(HttpStatusCode.Conflict, respuesta.StatusCode);
        Assert.DoesNotContain(actual.Token, await respuesta.Content.ReadAsStringAsync());
    }

    private async Task<HttpStatusCode> Abrir(string token) =>
        (await _app.Cliente.GetAsync($"/api/test-efca/resultado/{token}")).StatusCode;

    private async Task<ResultadoTestRespuesta> Resultado(Guid idEnvio)
    {
        var respuesta = await Enviar(idEnvio);
        Assert.True(respuesta.IsSuccessStatusCode, await respuesta.Content.ReadAsStringAsync());
        return (await respuesta.Content.ReadFromJsonAsync<ResultadoTestRespuesta>())!;
    }

    private Task<HttpResponseMessage> Enviar(Guid idEnvio)
    {
        List<int> preguntas = [];
        _app.ConBase(db => preguntas = db.Preguntas.Select(p => p.Id).ToList());
        return _app.Cliente.PostAsJsonAsync("/api/test-efca", new
        {
            idEnvio,
            respuestas = preguntas.Select(p => new { preguntaId = p, valor = 3 }),
            nombre = "Ana", email = "ana@ejemplo.com", codigoArea = "342", numeroTelefono = "8999567",
            textoConsentimientoId = 1, aceptaConsentimiento = true,
        });
    }

    public void Dispose() => _app.Dispose();
}
