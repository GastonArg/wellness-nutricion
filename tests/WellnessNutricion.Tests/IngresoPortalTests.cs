using System.Net;
using System.Net.Http.Json;
using WellnessNutricion.Api.Controllers;
using WellnessNutricion.Api.Services;

namespace WellnessNutricion.Tests;

// HU-02: ingreso de las administradoras al Portal.
public sealed class IngresoPortalTests : IDisposable
{
    private const string Sofia = AppDePrueba.Sofia;

    private readonly AppDePrueba _app = new();
    private HttpClient Cliente => _app.Cliente;

    [Fact]
    public async Task CA01_SinSesion_LaApiRechaza()
    {
        Assert.Equal(HttpStatusCode.Unauthorized, (await Cliente.GetAsync("/api/sesion")).StatusCode);
    }

    [Fact]
    public async Task CA01_UnaRutaCualquieraDelPortal_PideSesionPorDefecto()
    {
        Assert.Equal(HttpStatusCode.Unauthorized, (await Cliente.GetAsync("/api/clientes")).StatusCode);
    }

    [Fact]
    public async Task ElTestEfca_SigueSiendoPublico()
    {
        Assert.Equal(HttpStatusCode.OK, (await Cliente.GetAsync("/api/test-efca/formulario")).StatusCode);
    }

    [Theory]
    [InlineData(Sofia)]
    [InlineData("SOFIA@Pendiente.Local")]
    public async Task CA02_AdministradoraActiva_IngresaYVeSuNombre(string email)
    {
        var ingreso = await Ingresar(email);
        Assert.Equal(HttpStatusCode.OK, ingreso.StatusCode);

        var cookie = Assert.Single(ingreso.Headers.GetValues("Set-Cookie"));
        Assert.Contains("httponly", cookie);
        Assert.Contains("samesite=strict", cookie);

        var sesion = await Cliente.GetFromJsonAsync<SesionRespuesta>("/api/sesion");
        Assert.Equal("Sofia", sesion!.Nombre);
    }

    [Fact]
    public async Task CA03_AdministradoraInactiva_EsRechazada()
    {
        Desactivar(Sofia);

        Assert.Equal(HttpStatusCode.Forbidden, (await Ingresar(Sofia)).StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, (await Cliente.GetAsync("/api/sesion")).StatusCode);
    }

    [Fact]
    public async Task CA03_SiSeDesactivaConLaSesionAbierta_DejaDeServir()
    {
        await Ingresar(Sofia);
        Desactivar(Sofia);

        Assert.Equal(HttpStatusCode.Unauthorized, (await Cliente.GetAsync("/api/sesion")).StatusCode);
    }

    [Fact]
    public async Task CuentaDeGoogleAjenaAlEquipo_EsRechazada()
    {
        Assert.Equal(HttpStatusCode.Forbidden, (await Ingresar("otra@ejemplo.com")).StatusCode);
    }

    [Fact]
    public async Task ComprobanteInvalido_EsRechazado()
    {
        Assert.Equal(HttpStatusCode.Unauthorized, (await Ingresar(AppDePrueba.CredencialInvalida)).StatusCode);
    }

    [Theory]
    [InlineData("esto-no-es-un-comprobante")]
    [InlineData("a.b.c")]
    [InlineData("YWJj.YWJj.YWJj")]
    [InlineData("e30.e30.e30")]
    public async Task ElVerificadorReal_RechazaUnComprobanteInventado(string credencial)
    {
        var verificador = new VerificadorGoogle(
            Microsoft.Extensions.Options.Options.Create(new OpcionesGoogle { ClientId = "id-de-prueba" }));

        Assert.Null(await verificador.ObtenerEmailAsync(credencial));
    }

    [Fact]
    public async Task CA04_SinActividad_LaSesionVence()
    {
        await Ingresar(Sofia);
        _app.AvanzarReloj(TimeSpan.FromMinutes(31));

        Assert.Equal(HttpStatusCode.Unauthorized, (await Cliente.GetAsync("/api/sesion")).StatusCode);
    }

    [Fact]
    public async Task CA04_ConActividad_ElPlazoSeRenuevaEnCadaUso()
    {
        await Ingresar(Sofia);

        // Uso temprano (minuto 10) y después 29 minutos quieta: todavía no venció.
        _app.AvanzarReloj(TimeSpan.FromMinutes(10));
        Assert.Equal(HttpStatusCode.OK, (await Cliente.GetAsync("/api/sesion")).StatusCode);
        _app.AvanzarReloj(TimeSpan.FromMinutes(29));
        Assert.Equal(HttpStatusCode.OK, (await Cliente.GetAsync("/api/sesion")).StatusCode);
    }

    [Fact]
    public async Task CerrarSesion_CortaElAcceso()
    {
        await Ingresar(Sofia);
        await Cliente.DeleteAsync("/api/sesion");

        Assert.Equal(HttpStatusCode.Unauthorized, (await Cliente.GetAsync("/api/sesion")).StatusCode);
    }

    public void Dispose() => _app.Dispose();

    private Task<HttpResponseMessage> Ingresar(string email) => _app.Ingresar(email);

    private void Desactivar(string email) => _app.ConBase(db =>
    {
        db.Administradores.Single(a => a.Email == email).EstaActivo = false;
        db.SaveChanges();
    });
}
