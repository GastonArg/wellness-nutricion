using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using WellnessNutricion.Api.Controllers;
using WellnessNutricion.Api.Data;
using WellnessNutricion.Api.Services;

namespace WellnessNutricion.Tests;

// HU-02: ingreso de las administradoras al Portal.
public sealed class IngresoPortalTests : IDisposable
{
    private const string Sofia = "sofia@pendiente.local";

    private readonly RelojDePrueba _reloj = new();
    private readonly WebApplicationFactory<Program> _app;
    private readonly HttpClient _cliente;

    public IngresoPortalTests()
    {
        var nombreBase = Guid.NewGuid().ToString();

        _app = new WebApplicationFactory<Program>().WithWebHostBuilder(host =>
        {
            host.UseSetting("Google:ClientId", "id-de-prueba");
            host.UseSetting("SesionPortal:MinutosInactividad", "30");
            host.ConfigureTestServices(servicios =>
            {
                servicios.RemoveAll<DbContextOptions<ApplicationDbContext>>();
                servicios.AddDbContext<ApplicationDbContext>(o => o.UseInMemoryDatabase(nombreBase));
                servicios.AddSingleton<IVerificadorGoogle, GoogleDePrueba>();
                servicios.PostConfigure<CookieAuthenticationOptions>(
                    CookieAuthenticationDefaults.AuthenticationScheme, o => o.TimeProvider = _reloj);
            });
        });
        _cliente = _app.CreateClient();

        ConBase(db => db.Database.EnsureCreated());
    }

    [Fact]
    public async Task CA01_SinSesion_LaApiRechaza()
    {
        Assert.Equal(HttpStatusCode.Unauthorized, (await _cliente.GetAsync("/api/sesion")).StatusCode);
    }

    [Fact]
    public async Task CA01_UnaRutaCualquieraDelPortal_PideSesionPorDefecto()
    {
        Assert.Equal(HttpStatusCode.Unauthorized, (await _cliente.GetAsync("/api/clientes")).StatusCode);
    }

    [Fact]
    public async Task ElTestEfca_SigueSiendoPublico()
    {
        Assert.Equal(HttpStatusCode.OK, (await _cliente.GetAsync("/api/test-efca/formulario")).StatusCode);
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

        var sesion = await _cliente.GetFromJsonAsync<SesionRespuesta>("/api/sesion");
        Assert.Equal("Sofia", sesion!.Nombre);
    }

    [Fact]
    public async Task CA03_AdministradoraInactiva_EsRechazada()
    {
        Desactivar(Sofia);

        Assert.Equal(HttpStatusCode.Forbidden, (await Ingresar(Sofia)).StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, (await _cliente.GetAsync("/api/sesion")).StatusCode);
    }

    [Fact]
    public async Task CA03_SiSeDesactivaConLaSesionAbierta_DejaDeServir()
    {
        await Ingresar(Sofia);
        Desactivar(Sofia);

        Assert.Equal(HttpStatusCode.Unauthorized, (await _cliente.GetAsync("/api/sesion")).StatusCode);
    }

    [Fact]
    public async Task CuentaDeGoogleAjenaAlEquipo_EsRechazada()
    {
        Assert.Equal(HttpStatusCode.Forbidden, (await Ingresar("otra@ejemplo.com")).StatusCode);
    }

    [Fact]
    public async Task ComprobanteInvalido_EsRechazado()
    {
        Assert.Equal(HttpStatusCode.Unauthorized, (await Ingresar(GoogleDePrueba.Invalido)).StatusCode);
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
        _reloj.Avanzar(TimeSpan.FromMinutes(31));

        Assert.Equal(HttpStatusCode.Unauthorized, (await _cliente.GetAsync("/api/sesion")).StatusCode);
    }

    [Fact]
    public async Task CA04_ConActividad_ElPlazoSeRenuevaEnCadaUso()
    {
        await Ingresar(Sofia);

        // Uso temprano (minuto 10) y después 29 minutos quieta: todavía no venció.
        _reloj.Avanzar(TimeSpan.FromMinutes(10));
        Assert.Equal(HttpStatusCode.OK, (await _cliente.GetAsync("/api/sesion")).StatusCode);
        _reloj.Avanzar(TimeSpan.FromMinutes(29));
        Assert.Equal(HttpStatusCode.OK, (await _cliente.GetAsync("/api/sesion")).StatusCode);
    }

    [Fact]
    public async Task CerrarSesion_CortaElAcceso()
    {
        await Ingresar(Sofia);
        await _cliente.DeleteAsync("/api/sesion");

        Assert.Equal(HttpStatusCode.Unauthorized, (await _cliente.GetAsync("/api/sesion")).StatusCode);
    }

    public void Dispose()
    {
        _cliente.Dispose();
        _app.Dispose();
    }

    private Task<HttpResponseMessage> Ingresar(string email) =>
        _cliente.PostAsJsonAsync("/api/sesion/google", new { credencial = email });

    private void Desactivar(string email) => ConBase(db =>
    {
        db.Administradores.Single(a => a.Email == email).EstaActivo = false;
        db.SaveChanges();
    });

    private void ConBase(Action<ApplicationDbContext> accion)
    {
        using var alcance = _app.Services.CreateScope();
        accion(alcance.ServiceProvider.GetRequiredService<ApplicationDbContext>());
    }

    // Simula a Google: la "credencial" es directamente el email de la cuenta.
    private sealed class GoogleDePrueba : IVerificadorGoogle
    {
        public const string Invalido = "invalido";

        public Task<string?> ObtenerEmailAsync(string credencial) =>
            Task.FromResult(credencial == Invalido ? null : credencial);
    }

    private sealed class RelojDePrueba : TimeProvider
    {
        private DateTimeOffset _ahora = DateTimeOffset.UtcNow;

        public override DateTimeOffset GetUtcNow() => _ahora;

        public void Avanzar(TimeSpan tiempo) => _ahora += tiempo;
    }
}
