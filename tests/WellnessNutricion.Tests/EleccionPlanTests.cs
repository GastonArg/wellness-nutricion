using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Mvc;
using WellnessNutricion.Api.Controllers;
using WellnessNutricion.Api.Models;

namespace WellnessNutricion.Tests;

// HU-18: elegir plan después del test (modelo V5.0, 4.7).
public sealed class EleccionPlanTests : IDisposable
{
    private const string Token = "token-de-prueba";

    private readonly AppDePrueba _app = new();
    private readonly Guid _id = Guid.NewGuid();

    [Fact]
    public async Task CA01_ConElToken_VeSuEleccion()
    {
        Crear();

        var eleccion = await _app.Cliente.GetFromJsonAsync<EleccionPlanRespuesta>(Ruta(Token));

        Assert.Equal(new EleccionPlanRespuesta(null, null, false), eleccion);
    }

    [Fact]
    public async Task CA02_SinPago_GuardaElPlanYAudita()
    {
        Crear();

        var respuesta = await Elegir("completo");

        Assert.Equal(HttpStatusCode.NoContent, respuesta.StatusCode);
        Assert.Equal(
            new EleccionPlanRespuesta("completo", "Completo", false),
            await _app.Cliente.GetFromJsonAsync<EleccionPlanRespuesta>(Ruta(Token)));
        Assert.Equal(2, Guardado().PlanId);
        Assert.Equal(["Plan: Sin definir → Completo"], Auditoria());
    }

    [Fact]
    public async Task CA03_OtroPlan_ReemplazaYAudita()
    {
        Crear(planId: 2);

        await Elegir("premium");

        Assert.Equal(3, Guardado().PlanId);
        Assert.Equal(["Plan: Completo → Premium"], Auditoria());
    }

    [Fact]
    public async Task ElMismoPlan_NoRepiteLaAuditoria()
    {
        Crear(planId: 2);

        Assert.Equal(HttpStatusCode.NoContent, (await Elegir("completo")).StatusCode);
        Assert.Empty(Auditoria());
        Assert.Null(Guardado().ActualizadoEn);
    }

    [Fact]
    public async Task CA04_ConPago_NoCambiaYAvisa()
    {
        Crear(planId: 1, pago: true);

        var respuesta = await Elegir("completo");

        Assert.Equal(HttpStatusCode.Conflict, respuesta.StatusCode);
        Assert.Contains("comunicate con el equipo", await respuesta.Content.ReadAsStringAsync());
        Assert.Equal(1, Guardado().PlanId);
        Assert.Empty(Auditoria());
    }

    [Theory]
    [InlineData("vip")]
    [InlineData("premium")] // dado de baja
    [InlineData("")]
    [InlineData(null)]
    public async Task PlanInexistenteOInactivo_NoSeGuarda(string? codigo)
    {
        Crear();
        _app.ConBase(db =>
        {
            db.Planes.Single(p => p.Codigo == "premium").EstaActivo = false;
            db.SaveChanges();
        });

        var respuesta = await Elegir(codigo);

        Assert.Equal(HttpStatusCode.BadRequest, respuesta.StatusCode);
        Assert.Contains("Plan", (await respuesta.Content.ReadFromJsonAsync<ValidationProblemDetails>())!.Errors.Keys);
        Assert.Null(Guardado().PlanId);
    }

    [Theory]
    [InlineData("otro", 1, false)]
    [InlineData(Token, -1, false)] // vencido
    [InlineData(Token, 1, true)] // cliente eliminado
    public async Task EnlaceInvalido_NoMuestraNiCambiaNada(string token, int dias, bool eliminado)
    {
        Crear(dias: dias, eliminado: eliminado);

        Assert.Equal(HttpStatusCode.NotFound, (await _app.Cliente.GetAsync(Ruta(token))).StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, (await Elegir("completo", token)).StatusCode);
        Assert.Null(Guardado().PlanId);
        Assert.Empty(Auditoria());
    }

    private static string Ruta(string token) => $"/api/eleccion-plan/{token}";

    private Task<HttpResponseMessage> Elegir(string? plan, string token = Token) =>
        _app.Cliente.PutAsJsonAsync(Ruta(token), new { plan });

    private void Crear(int? planId = null, bool pago = false, int dias = 1, bool eliminado = false) =>
        _app.ConBase(db =>
        {
            db.Clientes.Add(new Cliente
            {
                Id = _id, Nombre = "Ana", Email = "ana@ejemplo.com", Telefono = "+5493428999567",
                PlanId = planId, PagoRecibido = pago, FechaPago = pago ? new(2026, 9, 1) : null,
                TokenAcceso = Token, TokenVenceEn = DateTime.UtcNow.AddDays(dias),
                EliminadoEn = eliminado ? DateTime.UtcNow : null,
            });
            db.SaveChanges();
        });

    private Cliente Guardado()
    {
        Cliente? cliente = null;
        _app.ConBase(db => cliente = db.Clientes.Single(c => c.Id == _id));
        return cliente!;
    }

    private List<string> Auditoria()
    {
        List<string> textos = [];
        _app.ConBase(db => textos = db.RegistrosActividad
            .Where(r => r.ClienteId == _id && r.AdministradorId == null)
            .OrderBy(r => r.CreadoEn).Select(r => r.Descripcion).ToList());
        return textos;
    }

    public void Dispose() => _app.Dispose();
}
