using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Mvc;
using WellnessNutricion.Api.Controllers;
using WellnessNutricion.Api.Models;

namespace WellnessNutricion.Tests;

// HU-07: cambio de estado con reglas (modelo V5.0, 4.2).
public sealed class EstadoClienteTests : IDisposable
{
    private const int Inscripto = EstadoCliente.InscriptoId;
    private const int Activo = EstadoCliente.ActivoId;
    private const int Pausado = EstadoCliente.PausadoId;
    private const int Finalizado = EstadoCliente.FinalizadoId;

    private readonly AppDePrueba _app = new();
    private readonly Guid _id = Guid.NewGuid();

    [Theory]
    [InlineData(Inscripto)]
    [InlineData(Pausado)]
    [InlineData(Finalizado)]
    public async Task CA01_SinPago_NoSePuedeActivar_NiConfirmando(int origen)
    {
        await Crear(origen, pago: false);
        var respuesta = await Pasar(Activo, confirmar: true);

        Assert.Equal(HttpStatusCode.BadRequest, respuesta.StatusCode);
        var error = Assert.Single((await respuesta.Content.ReadFromJsonAsync<ValidationProblemDetails>())!.Errors);
        Assert.Equal("EstadoId", error.Key);
        Assert.Equal("Para pasar a Activo primero marcá Pago recibido.", Assert.Single(error.Value));
        await SinCambios(origen);
    }

    [Fact]
    public async Task CA02_ConPago_PasaAActivoYAuditaElEvento()
    {
        await Crear(Inscripto, pago: true);
        Assert.Equal(HttpStatusCode.NoContent, (await Pasar(Activo)).StatusCode);

        Assert.Equal("Programa en proceso", (await Abrir()).EstadoVisible);
        Assert.Equal(["Cambió estado: Inscripto → Activo (Pago confirmado)"], Auditoria());
    }

    [Fact]
    public async Task MarcarElPagoYActivar_EnElMismoGuardado()
    {
        await Crear(Inscripto, pago: false);
        Assert.Equal(HttpStatusCode.NoContent, (await Pasar(Activo, pago: true)).StatusCode);

        var auditoria = Auditoria();
        Assert.Equal(2, auditoria.Count);
        Assert.Contains(auditoria, t => t.StartsWith("Marcó: Pago recibido"));
        Assert.Contains("Cambió estado: Inscripto → Activo (Pago confirmado)", auditoria);
    }

    [Fact]
    public async Task DesmarcarElPagoYActivar_SeBloquea()
    {
        await Crear(Inscripto, pago: true);

        Assert.Equal(HttpStatusCode.BadRequest, (await Pasar(Activo, pago: false)).StatusCode);
        await SinCambios(Inscripto);
        Assert.True((await Abrir()).PagoRecibido);
    }

    [Fact]
    public async Task CA03_PausarYRetomar_GuardaLosDosEventos()
    {
        await Crear(Activo, pago: true);
        Assert.Equal(HttpStatusCode.NoContent, (await Pasar(Pausado)).StatusCode);
        Assert.Equal(HttpStatusCode.NoContent, (await Pasar(Activo)).StatusCode);

        var auditoria = Auditoria();
        Assert.Equal(2, auditoria.Count);
        Assert.Contains("Cambió estado: Activo → Pausado (Solicita pausa)", auditoria);
        Assert.Contains("Cambió estado: Pausado → Activo (Retoma el programa)", auditoria);
    }

    [Theory]
    [InlineData(Activo)]
    [InlineData(Pausado)]
    public async Task Finalizar_DesdeElFlujo_NoPideConfirmacion(int origen)
    {
        await Crear(origen, pago: true);

        Assert.Equal(HttpStatusCode.NoContent, (await Pasar(Finalizado)).StatusCode);
    }

    [Fact]
    public async Task CA04_ReabrirUnFinalizado_PideConfirmacion()
    {
        await Crear(Finalizado, pago: true);

        var respuesta = await Pasar(Activo);
        Assert.Equal(HttpStatusCode.PreconditionRequired, respuesta.StatusCode);
        Assert.Contains("no forma parte del flujo",
            (await respuesta.Content.ReadFromJsonAsync<ConfirmacionEstadoRespuesta>())!.Mensaje);
        await SinCambios(Finalizado);

        Assert.Equal(HttpStatusCode.NoContent, (await Pasar(Activo, confirmar: true)).StatusCode);
        Assert.Equal(["Cambió estado: Finalizado → Activo (cambio manual de estado)"], Auditoria());
    }

    [Fact]
    public async Task CA05_BajaSinPago_PideConfirmacion()
    {
        await Crear(Inscripto, pago: false);

        var respuesta = await Pasar(Finalizado);
        Assert.Equal(HttpStatusCode.PreconditionRequired, respuesta.StatusCode);
        Assert.Contains("baja sin pago",
            (await respuesta.Content.ReadFromJsonAsync<ConfirmacionEstadoRespuesta>())!.Mensaje);
        await SinCambios(Inscripto);

        await Pasar(Finalizado, confirmar: true);
        Assert.Equal(
            ["Cambió estado: Inscripto → Finalizado (Se da de baja sin haber pagado (excepción))"], Auditoria());
    }

    [Fact]
    public async Task BajaDeQuienPago_NoDiceQueNoPago()
    {
        await Crear(Inscripto, pago: true);

        Assert.Equal(HttpStatusCode.PreconditionRequired, (await Pasar(Finalizado)).StatusCode);
        await Pasar(Finalizado, confirmar: true);
        Assert.Equal(["Cambió estado: Inscripto → Finalizado (cambio manual de estado)"], Auditoria());
    }

    [Theory]
    [InlineData(null)]
    [InlineData(99)]
    public async Task EstadoFaltanteOInexistente_NoGuarda(int? estadoId)
    {
        await Crear(Activo, pago: true);

        Assert.Equal(HttpStatusCode.BadRequest, (await Pasar(estadoId)).StatusCode);
        await SinCambios(Activo);
    }

    [Fact]
    public async Task CA06_ElPanelTraeElFlujoConSusEventos()
    {
        await Crear(Inscripto, pago: false);
        var panel = await _app.Cliente.GetFromJsonAsync<PanelClientesRespuesta>("/api/clientes");

        Assert.Equal(6, panel!.Catalogos.Transiciones.Count);
        Assert.Contains(new TransicionRespuesta(Activo, Pausado, "Solicita pausa", false),
            panel.Catalogos.Transiciones);
        Assert.Equal(Finalizado, Assert.Single(panel.Catalogos.Transiciones, t => t.RequiereConfirmacion).DestinoId);
    }

    public void Dispose() => _app.Dispose();

    private async Task Crear(int estadoId, bool pago)
    {
        _app.ConBase(db =>
        {
            db.Clientes.Add(new Cliente
            {
                RevisadoEn = DateTime.UtcNow,
                Id = _id, Nombre = "Ana Walter", Email = "ana@ejemplo.com", Telefono = "+5493428999567",
                EstadoId = estadoId, PagoRecibido = pago, FechaPago = pago ? new DateOnly(2026, 9, 15) : null,
            });
            db.SaveChanges();
        });
        await _app.Ingresar(AppDePrueba.Sofia);
    }

    private async Task<ClienteDetalleRespuesta> Abrir() =>
        (await _app.Cliente.GetFromJsonAsync<ClienteDetalleRespuesta>($"/api/clientes/{_id}"))!;

    private async Task<HttpResponseMessage> Pasar(int? estadoId, bool confirmar = false, bool? pago = null)
    {
        var c = await Abrir();
        return await _app.Cliente.PutAsJsonAsync($"/api/clientes/{_id}", new EdicionClienteSolicitud(
            c.Nombre, c.Email, "342", "8999567", null, null, c.FechaInscripcion, null, null, null,
            pago ?? c.PagoRecibido, c.FechaPago, estadoId, null, null, c.Version, ConfirmarEstado: confirmar));
    }

    private async Task SinCambios(int estadoId)
    {
        Assert.Equal(estadoId, (await Abrir()).EstadoId);
        Assert.Empty(Auditoria());
    }

    private List<string> Auditoria()
    {
        List<string> textos = [];
        _app.ConBase(db => textos = db.RegistrosActividad
            .Where(r => r.ClienteId == _id).Select(r => r.Descripcion).ToList());
        return textos;
    }
}
