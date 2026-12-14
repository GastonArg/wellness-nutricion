using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WellnessNutricion.Api.Controllers;
using WellnessNutricion.Api.Models;
using WellnessNutricion.Api.Services;

namespace WellnessNutricion.Tests;

// HU-06: registro manual de pago.
public sealed class PagoClienteTests : IDisposable
{
    private static readonly DateOnly Hoy = FechaArgentina.Hoy();

    private readonly AppDePrueba _app = new();
    private readonly Guid _id = Guid.NewGuid();

    [Fact]
    public async Task CA01_MarcarSinFecha_UsaLaDelDiaYAudita()
    {
        await Crear(pago: null);
        Assert.Equal(HttpStatusCode.NoContent, (await Guardar(true, null)).StatusCode);

        var ficha = await Abrir();
        Assert.True(ficha.PagoRecibido);
        Assert.Equal(Hoy, ficha.FechaPago);
        Assert.Equal("Pago realizado", ficha.EstadoVisible);
        Assert.Equal([("Sofia", $"Marcó: Pago recibido ({Hoy:dd'/'MM'/'yyyy})")], Auditoria());
    }

    [Fact]
    public async Task MarcarConFecha_GuardaEsaFecha()
    {
        await Crear(pago: null);
        await Guardar(true, new DateOnly(2026, 9, 15));

        Assert.Equal(new DateOnly(2026, 9, 15), (await Abrir()).FechaPago);
        Assert.Equal("Marcó: Pago recibido (15/09/2026)", Assert.Single(Auditoria()).Texto);
    }

    [Theory]
    [InlineData(EstadoCliente.InscriptoId)]
    [InlineData(EstadoCliente.ActivoId)]
    public async Task CA02_Desmarcar_BorraLaFechaYAudita(int estadoId)
    {
        await Crear(pago: new DateOnly(2026, 9, 15), estadoId);

        // Aunque llegue una fecha, sin pago no se guarda.
        await Guardar(false, new DateOnly(2026, 9, 15));

        var ficha = await Abrir();
        Assert.False(ficha.PagoRecibido);
        Assert.Null(ficha.FechaPago);
        Assert.Equal("Pago pendiente", ficha.EstadoVisible);
        Assert.Equal([("Sofia", "Desmarcó: Pago recibido")], Auditoria());
    }

    [Fact]
    public async Task CorregirLaFecha_QuedaAuditado()
    {
        await Crear(pago: new DateOnly(2026, 9, 15));
        await Guardar(true, new DateOnly(2026, 9, 16));

        Assert.Equal("Fecha de pago: 15/09/2026 → 16/09/2026", Assert.Single(Auditoria()).Texto);
    }

    [Fact]
    public async Task SinCambiarElPago_NoAudita()
    {
        await Crear(pago: new DateOnly(2026, 9, 15));
        await Guardar(true, new DateOnly(2026, 9, 15));

        Assert.Empty(Auditoria());
    }

    [Fact]
    public async Task FechaFutura_NoGuarda()
    {
        await Crear(pago: null);

        await TieneError(await Guardar(true, Hoy.AddDays(1)), "FechaPago");
        Assert.False((await Abrir()).PagoRecibido);
    }

    [Fact]
    public async Task SiFaltaElDatoDelPago_NoLoDesmarca()
    {
        await Crear(pago: new DateOnly(2026, 9, 15));

        await TieneError(await Guardar(null, null), "PagoRecibido");
        Assert.True((await Abrir()).PagoRecibido);
    }

    public void Dispose() => _app.Dispose();

    private async Task Crear(DateOnly? pago, int estadoId = EstadoCliente.InscriptoId)
    {
        _app.ConBase(db =>
        {
            db.Clientes.Add(new Cliente
            {
                RevisadoEn = DateTime.UtcNow,
                Id = _id, Nombre = "Ana Walter", Email = "ana@ejemplo.com", Telefono = "+5493428999567",
                EstadoId = estadoId, PagoRecibido = pago is not null, FechaPago = pago,
            });
            db.SaveChanges();
        });
        await _app.Ingresar(AppDePrueba.Sofia);
    }

    private async Task<ClienteDetalleRespuesta> Abrir() =>
        (await _app.Cliente.GetFromJsonAsync<ClienteDetalleRespuesta>($"/api/clientes/{_id}"))!;

    private async Task<HttpResponseMessage> Guardar(bool? recibido, DateOnly? fecha)
    {
        var c = await Abrir();
        return await _app.Cliente.PutAsJsonAsync($"/api/clientes/{_id}", new EdicionClienteSolicitud(
            c.Nombre, c.Email, "342", "8999567", null, null, c.FechaInscripcion, null, null, null,
            recibido, fecha, c.EstadoId, null, null, c.Version));
    }

    private static async Task TieneError(HttpResponseMessage respuesta, string campo)
    {
        Assert.Equal(HttpStatusCode.BadRequest, respuesta.StatusCode);
        Assert.Equal(campo,
            Assert.Single((await respuesta.Content.ReadFromJsonAsync<ValidationProblemDetails>())!.Errors).Key);
    }

    private List<(string? Autor, string Texto)> Auditoria()
    {
        List<(string?, string)> textos = [];
        _app.ConBase(db => textos = db.RegistrosActividad.Include(r => r.Administrador)
            .Where(r => r.ClienteId == _id).AsEnumerable()
            .Select(r => (r.Administrador?.Nombre, r.Descripcion)).ToList());
        return textos;
    }
}
