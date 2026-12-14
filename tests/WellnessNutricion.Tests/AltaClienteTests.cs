using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WellnessNutricion.Api.Controllers;
using WellnessNutricion.Api.Models;
using WellnessNutricion.Api.Services;

namespace WellnessNutricion.Tests;

// HU-04: alta manual de cliente.
public sealed class AltaClienteTests : IDisposable
{
    private static readonly AltaClienteSolicitud Valida = new(
        "  Ana Walter ", "Ana@Ejemplo.com", "0342", "15 899-9567",
        null, null, null, null, null, null, null);

    private readonly AppDePrueba _app = new();

    [Fact]
    public async Task SinSesion_NoSePuedeDarDeAlta()
    {
        Assert.Equal(HttpStatusCode.Unauthorized,
            (await _app.Cliente.PostAsJsonAsync("/api/clientes", Valida)).StatusCode);
        Assert.Empty(Clientes());
    }

    [Fact]
    public async Task CA01_CA03_CA06_GuardaElClienteYLaAuditoriaConQuienLoCargo()
    {
        Assert.Equal(HttpStatusCode.Created, (await Enviar(Valida)).StatusCode);

        var cliente = Assert.Single(Clientes());
        Assert.Equal("Ana Walter", cliente.Nombre);
        Assert.Equal("ana@ejemplo.com", cliente.Email);
        Assert.Equal("+5493428999567", cliente.Telefono);
        Assert.Equal(OrigenCliente.Manual, cliente.Origen);
        Assert.Equal(EstadoCliente.InscriptoId, cliente.EstadoId);
        Assert.Equal(FechaArgentina.Hoy(), cliente.FechaInscripcion);
        Assert.False(cliente.PagoRecibido);

        _app.ConBase(db =>
        {
            var registro = Assert.Single(db.RegistrosActividad.Include(r => r.Administrador));
            Assert.Equal("Persona agregada (estado inicial: Inscripto)", registro.Descripcion);
            Assert.Equal("Sofia", registro.Administrador!.Nombre);
            Assert.Equal(cliente.Id, registro.ClienteId);
        });
    }

    [Fact]
    public async Task GuardaLosDatosOpcionales()
    {
        await Enviar(Valida with
        {
            FenotipoId = 4, PlanId = 3, ObjetivoId = 1, FechaInscripcion = new DateOnly(2026, 11, 5),
            FechaNacimiento = new DateOnly(1990, 5, 10), Observacion = " Llamó por teléfono ",
        });

        var cliente = Assert.Single(Clientes());
        Assert.Equal(
            (4, 3, 1, new DateOnly(2026, 11, 5), new DateOnly(1990, 5, 10), "Llamó por teléfono"),
            (cliente.FenotipoId, cliente.PlanId, cliente.ObjetivoId, cliente.FechaInscripcion,
                cliente.FechaNacimiento, cliente.Observacion));
    }

    public static TheoryData<string, AltaClienteSolicitud> Invalidas => new()
    {
        { "Nombre", Valida with { Nombre = "  " } },
        { "Email", Valida with { Email = "" } },
        { "Email", Valida with { Email = "ana.ejemplo.com" } },
        { "Telefono", Valida with { CodigoArea = "", NumeroTelefono = "" } },
        { "Telefono", Valida with { NumeroTelefono = "899956" } },
        { "FechaNacimiento", Valida with { FechaNacimiento = FechaArgentina.Hoy().AddYears(-17) } },
        { "EstadoId", Valida with { EstadoId = 99 } },
        { "PlanId", Valida with { PlanId = 99 } },
        { "FenotipoId", Valida with { FenotipoId = 99 } },
        { "ObjetivoId", Valida with { ObjetivoId = 99 } },
    };

    [Theory]
    [MemberData(nameof(Invalidas))]
    public async Task CA02_DatoInvalido_DevuelveElErrorDelCampoYNoGuarda(string campo, AltaClienteSolicitud alta)
    {
        var respuesta = await Enviar(alta);

        Assert.Equal(HttpStatusCode.BadRequest, respuesta.StatusCode);
        var problema = await respuesta.Content.ReadFromJsonAsync<ValidationProblemDetails>();
        Assert.Equal(campo, Assert.Single(problema!.Errors).Key);
        Assert.Empty(Clientes());
    }

    [Theory]
    [InlineData(EstadoCliente.InscriptoId, "Inscripto")]
    [InlineData(EstadoCliente.ActivoId, "Activo")]
    [InlineData(EstadoCliente.PausadoId, "Pausado")]
    [InlineData(EstadoCliente.FinalizadoId, "Finalizado")]
    public async Task CA04_GuardaConElEstadoInicialElegido(int estadoId, string estado)
    {
        await Enviar(Valida with { EstadoId = estadoId });

        Assert.Equal(estadoId, Assert.Single(Clientes()).EstadoId);
        _app.ConBase(db => Assert.Equal(
            $"Persona agregada (estado inicial: {estado})", db.RegistrosActividad.Single().Descripcion));
    }

    [Fact]
    public async Task CA05_CorreoExistente_AvisaQuienEsYNoDuplica()
    {
        await Enviar(Valida);
        var respuesta = await Enviar(Valida with { Nombre = "Otra persona", Email = "ANA@ejemplo.com " });

        Assert.Equal(HttpStatusCode.Conflict, respuesta.StatusCode);
        var existente = await respuesta.Content.ReadFromJsonAsync<ClienteExistenteRespuesta>();
        Assert.Equal(new ClienteExistenteRespuesta(Assert.Single(Clientes()).Id, "Ana Walter", false), existente);
    }

    [Theory]
    [InlineData("2026-12-13T02:30:00Z", "2026-12-12")] // 23:30 del 12 en Argentina
    [InlineData("2026-12-13T03:00:00Z", "2026-12-13")]
    public void CA06_LaFechaDelDiaEsLaDeArgentina(string momento, string esperada) =>
        Assert.Equal(DateOnly.Parse(esperada), FechaArgentina.De(DateTimeOffset.Parse(momento)));

    [Theory]
    [InlineData("2008-12-12", true)] // cumple 18 hoy
    [InlineData("2008-12-13", false)]
    [InlineData("2027-01-01", false)]
    public void FechaDeNacimiento_DesdeLos18(string fecha, bool valida) =>
        Assert.Equal(valida, FechaNacimiento.Validar(DateOnly.Parse(fecha), new DateOnly(2026, 12, 12)) is null);

    public void Dispose() => _app.Dispose();

    private async Task<HttpResponseMessage> Enviar(AltaClienteSolicitud alta)
    {
        await _app.Ingresar(AppDePrueba.Sofia);
        return await _app.Cliente.PostAsJsonAsync("/api/clientes", alta);
    }

    private List<Cliente> Clientes()
    {
        List<Cliente> clientes = [];
        _app.ConBase(db => clientes = db.Clientes.AsNoTracking().ToList());
        return clientes;
    }
}
