using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Mvc;
using WellnessNutricion.Api.Models;

namespace WellnessNutricion.Tests;

// HU-19: elegir plan sin haber hecho el test (modelo V5.0, 4.7 y nota 2).
public sealed class EleccionSinTestTests : IDisposable
{
    private const string Alta = "Persona agregada desde la web (elección de plan)";

    private readonly AppDePrueba _app = new();

    [Fact]
    public async Task CA02_CorreoNuevo_CreaInscriptoConPlanTokenYAuditoria()
    {
        var respuesta = await Elegir(email: " Ana@Ejemplo.com ", nombre: " Ana Paz ");

        Assert.Equal(HttpStatusCode.OK, respuesta.StatusCode);
        var ana = Assert.Single(Clientes());
        Assert.Equal(("Ana Paz", "ana@ejemplo.com", "+5493428999567"), (ana.Nombre, ana.Email, ana.Telefono));
        Assert.Equal((OrigenCliente.Manual, EstadoCliente.InscriptoId, 2), (ana.Origen, ana.EstadoId, ana.PlanId));
        Assert.False(ana.PagoRecibido);
        Assert.NotNull(ana.TokenAcceso);
        Assert.True(ana.TokenVenceEn > DateTime.UtcNow);
        Assert.Equal([Alta, "Plan: Sin definir → Completo"], Auditoria());
    }

    [Fact]
    public async Task CA03_CorreoExistenteSinPago_VinculaYActualiza()
    {
        Crear(c => (c.PlanId, c.Origen, c.Observacion) = (1, OrigenCliente.TestEfca, "Nota"));

        await Elegir();

        var ana = Assert.Single(Clientes());
        Assert.Equal(("Ana Paz", "+5493428999567", 2), (ana.Nombre, ana.Telefono, ana.PlanId));
        Assert.Equal((OrigenCliente.TestEfca, "Nota"), (ana.Origen, ana.Observacion));
        Assert.NotNull(ana.TokenAcceso);
        Assert.NotNull(ana.ActualizadoEn);
        Assert.Equal(
            ["Nombre: Ana → Ana Paz", "Plan: Esencial → Completo", "Teléfono: +541145678901 → +5493428999567"],
            Auditoria().Order());
    }

    [Fact]
    public async Task MismosDatosDosVeces_NoDuplicaNiAuditaDeNuevo()
    {
        await Elegir();
        await Elegir();

        Assert.Single(Clientes());
        Assert.Equal(2, Auditoria().Count);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)] // además, eliminado
    public async Task ConPago_AvisaYNoTocaNada(bool eliminado)
    {
        Crear(c => (c.PlanId, c.PagoRecibido, c.FechaPago, c.EliminadoEn) =
            (1, true, new DateOnly(2026, 9, 1), eliminado ? DateTime.UtcNow : null));

        var respuesta = await Elegir();

        Assert.Equal(HttpStatusCode.Conflict, respuesta.StatusCode);
        var ana = Assert.Single(Clientes());
        Assert.Equal(("Ana", 1, eliminado), (ana.Nombre, ana.PlanId, ana.EliminadoEn is not null));
        Assert.Empty(Auditoria());
    }

    [Fact]
    public async Task Eliminado_SeRestaura()
    {
        Crear(c => c.EliminadoEn = DateTime.UtcNow);

        await Elegir();

        Assert.Null(Assert.Single(Clientes()).EliminadoEn);
        Assert.Contains("Persona restaurada: eligió un plan desde la web", Auditoria());
    }

    [Fact]
    public async Task NoDevuelveElEnlaceNiSiYaExistia()
    {
        Crear(c => (c.TokenAcceso, c.TokenVenceEn) = ("secreto", DateTime.UtcNow.AddDays(1)));

        var existente = await Elegir();
        var nueva = await Elegir(email: "otra@ejemplo.com");

        Assert.Equal(nueva.StatusCode, existente.StatusCode);
        var texto = await existente.Content.ReadAsStringAsync();
        Assert.Equal(await nueva.Content.ReadAsStringAsync(), texto);
        Assert.DoesNotContain("secreto", texto);
    }

    // HU-21: con el enlace vencido se continúa por acá, con el correo y los datos de contacto.
    [Fact]
    public async Task HU21_EnlaceVencido_AlConfirmarSeRenuevaPorUnoNuevo()
    {
        Crear(c => (c.TokenAcceso, c.TokenVenceEn) = ("vencido", DateTime.UtcNow.AddDays(-1)));

        await Elegir();

        var ana = Assert.Single(Clientes());
        Assert.NotEqual("vencido", ana.TokenAcceso);
        Assert.True(ana.TokenVenceEn > DateTime.UtcNow.AddDays(6));
        Assert.Equal(HttpStatusCode.NotFound, (await _app.Cliente.GetAsync("/api/eleccion-plan/vencido")).StatusCode);
        Assert.Equal(HttpStatusCode.OK, (await _app.Cliente.GetAsync($"/api/eleccion-plan/{ana.TokenAcceso}")).StatusCode);
    }

    [Theory]
    [InlineData("", "ana@ejemplo.com", "342", "8999567", "completo", "Nombre")]
    [InlineData("  ", "ana@ejemplo.com", "342", "8999567", "completo", "Nombre")]
    [InlineData("Ana", "", "342", "8999567", "completo", "Email")]
    [InlineData("Ana", "ana", "342", "8999567", "completo", "Email")]
    [InlineData("Ana", "ana@ejemplo.com", "", "", "completo", "Telefono")]
    [InlineData("Ana", "ana@ejemplo.com", "342", "12", "completo", "Telefono")]
    [InlineData("Ana", "ana@ejemplo.com", "342", "8999567", "", "Plan")]
    [InlineData("Ana", "ana@ejemplo.com", "342", "8999567", "vip", "Plan")]
    public async Task CA04_DatosInvalidos_MuestraElErrorYNoCreaNada(
        string nombre, string email, string codigoArea, string numero, string plan, string campo)
    {
        var respuesta = await Elegir(email, nombre, codigoArea, numero, plan);

        Assert.Equal(HttpStatusCode.BadRequest, respuesta.StatusCode);
        var problema = await respuesta.Content.ReadFromJsonAsync<ValidationProblemDetails>();
        Assert.Equal([campo], problema!.Errors.Keys);
        Assert.Empty(Clientes());
    }

    [Fact]
    public async Task MuchosEnviosSeguidos_SeLimitan()
    {
        for (var i = 0; i < 10; i++)
        {
            Assert.Equal(HttpStatusCode.OK, (await Elegir()).StatusCode);
        }

        Assert.Equal(HttpStatusCode.TooManyRequests, (await Elegir()).StatusCode);
    }

    private Task<HttpResponseMessage> Elegir(
        string email = "ana@ejemplo.com", string nombre = "Ana Paz",
        string codigoArea = "342", string numeroTelefono = "8999567", string plan = "completo") =>
        _app.Cliente.PostAsJsonAsync("/api/eleccion-plan", new { plan, nombre, email, codigoArea, numeroTelefono });

    private void Crear(Action<Cliente> ajustar) => _app.ConBase(db =>
    {
        var cliente = new Cliente { Nombre = "Ana", Email = "ana@ejemplo.com", Telefono = "+541145678901" };
        ajustar(cliente);
        db.Clientes.Add(cliente);
        db.SaveChanges();
    });

    private List<Cliente> Clientes()
    {
        List<Cliente> clientes = [];
        _app.ConBase(db => clientes = db.Clientes.ToList());
        return clientes;
    }

    private List<string> Auditoria()
    {
        List<string> textos = [];
        _app.ConBase(db => textos = db.RegistrosActividad
            .Where(r => r.AdministradorId == null).Select(r => r.Descripcion).ToList());
        return textos.Order().ToList();
    }

    public void Dispose() => _app.Dispose();
}
