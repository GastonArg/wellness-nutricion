using System.Net;
using System.Net.Http.Json;
using WellnessNutricion.Api.Controllers;
using WellnessNutricion.Api.Models;
using WellnessNutricion.Api.Services;

namespace WellnessNutricion.Tests;

// HU-03: grilla de clientes con indicadores.
public sealed class PanelClientesTests : IDisposable
{
    private readonly AppDePrueba _app = new();

    [Fact]
    public async Task SinSesion_NoSeVenClientes()
    {
        Assert.Equal(HttpStatusCode.Unauthorized, (await _app.Cliente.GetAsync("/api/clientes")).StatusCode);
    }

    [Fact]
    public async Task CA03_SinClientes_DevuelveIndicadoresEnCeroYLosEstadosDelFiltro()
    {
        var panel = await ObtenerPanel();

        Assert.Equal(new IndicadoresRespuesta(0, 0, 0, 0), panel.Indicadores);
        Assert.Empty(panel.Clientes);
        Assert.Equal(
            ["Inscripto", "Activo", "Pausado", "Finalizado"],
            panel.Catalogos.Estados.Select(e => e.Descripcion));
    }

    [Fact]
    public async Task CA01_LosIndicadoresCuentanPorEstadoYPago()
    {
        Guardar(
            Nuevo("a", EstadoCliente.InscriptoId),
            Nuevo("b", EstadoCliente.InscriptoId, pago: true),
            Nuevo("c", EstadoCliente.ActivoId, pago: true),
            Nuevo("d", EstadoCliente.PausadoId),
            Nuevo("e", EstadoCliente.FinalizadoId));

        // Pago pendiente: a y d. El finalizado sin pago no suma (como en el prototipo).
        Assert.Equal(new IndicadoresRespuesta(5, 1, 2, 2), (await ObtenerPanel()).Indicadores);
    }

    [Fact]
    public async Task CA02_OrdenaPorFechaDeInscripcionDescendente()
    {
        Guardar(
            Nuevo("vieja", inscripcion: new DateOnly(2026, 9, 1)),
            Nuevo("nueva", inscripcion: new DateOnly(2026, 11, 1)),
            Nuevo("media", inscripcion: new DateOnly(2026, 10, 1)));

        Assert.Equal(["nueva", "media", "vieja"], (await ObtenerPanel()).Clientes.Select(c => c.Nombre));
    }

    [Fact]
    public async Task CA02_MuestraLaUltimaAccionRealizadaYLaProximaProgramada()
    {
        var cliente = Nuevo("ana");
        cliente.PlanId = 3;
        cliente.FenotipoId = 4;
        Guardar(cliente);
        _app.ConBase(db =>
        {
            db.HistorialAcciones.AddRange(
                new HistorialAccion { ClienteId = cliente.Id, AccionId = 2, FechaRealizada = new DateOnly(2026, 11, 20) },
                new HistorialAccion { ClienteId = cliente.Id, AccionId = 1, FechaRealizada = new DateOnly(2026, 11, 10) },
                new HistorialAccion { ClienteId = cliente.Id, AccionId = 3, FechaProgramada = new DateOnly(2026, 12, 20) });
            db.SaveChanges();
        });

        var fila = Assert.Single((await ObtenerPanel()).Clientes);

        Assert.Equal("Premium", fila.Plan);
        Assert.Equal("Emocional / Picoteador", fila.Fenotipo);
        Assert.Equal(new AccionRespuesta("Mail programa completo", new DateOnly(2026, 11, 20)), fila.UltimaAccion);
        Assert.Equal(new AccionRespuesta("Mail con Menu", new DateOnly(2026, 12, 20)), fila.ProximaAccion);
    }

    [Fact]
    public async Task CA07_SinPlanNiFenotipoNiAcciones_VienenVacios()
    {
        Guardar(Nuevo("ana"));

        var fila = Assert.Single((await ObtenerPanel()).Clientes);

        Assert.Null(fila.Plan);
        Assert.Null(fila.Fenotipo);
        Assert.Null(fila.UltimaAccion);
        Assert.Null(fila.ProximaAccion);
    }

    [Theory]
    [InlineData(false, EstadoCliente.InscriptoId, "Pago pendiente")]
    [InlineData(false, EstadoCliente.ActivoId, "Pago pendiente")]
    [InlineData(false, EstadoCliente.FinalizadoId, "Pago pendiente")]
    [InlineData(true, EstadoCliente.InscriptoId, "Pago realizado")]
    [InlineData(true, EstadoCliente.ActivoId, "Programa en proceso")]
    [InlineData(true, EstadoCliente.PausadoId, "Programa en proceso")]
    [InlineData(true, EstadoCliente.FinalizadoId, "Programa finalizado")]
    public void CA04_EstadoVisible(bool pago, int estadoId, string esperado) =>
        Assert.Equal(esperado, EstadoVisible.Calcular(pago, estadoId));

    public void Dispose() => _app.Dispose();

    private async Task<PanelClientesRespuesta> ObtenerPanel()
    {
        await _app.Ingresar(AppDePrueba.Sofia);
        return (await _app.Cliente.GetFromJsonAsync<PanelClientesRespuesta>("/api/clientes"))!;
    }

    private void Guardar(params Cliente[] clientes) => _app.ConBase(db =>
    {
        db.Clientes.AddRange(clientes);
        db.SaveChanges();
    });

    private static Cliente Nuevo(
        string nombre, int estadoId = EstadoCliente.InscriptoId, bool pago = false, DateOnly? inscripcion = null) => new()
    {
        Nombre = nombre,
        Email = $"{nombre}@ejemplo.com",
        Telefono = "+5493428999567",
        EstadoId = estadoId,
        PagoRecibido = pago,
        FechaPago = pago ? new DateOnly(2026, 11, 1) : null,
        FechaInscripcion = inscripcion ?? new DateOnly(2026, 11, 1),
    };
}
