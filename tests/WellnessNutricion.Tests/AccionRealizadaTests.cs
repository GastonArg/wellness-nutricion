using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Mvc;
using WellnessNutricion.Api.Controllers;
using WellnessNutricion.Api.Models;
using WellnessNutricion.Api.Services;

namespace WellnessNutricion.Tests;

// HU-09: marcar una acción como realizada (modelo V5.0, 2.9 y 4.3).
public sealed class AccionRealizadaTests : IDisposable
{
    private static readonly DateOnly Programada = new(2026, 9, 20);
    private static readonly DateOnly Hecha = new(2026, 9, 21);

    private readonly AppDePrueba _app = new();
    private readonly Guid _id = Guid.NewGuid();
    private int _semana1;
    private int _semana2;

    [Fact]
    public async Task CA01_Marcar_PasaAUltimaYLiberaLaProxima()
    {
        await Crear(conPendiente: true);
        await Guardar(e => e with { MarcarRealizadaId = _semana1, FechaRealizada = Hecha, ProximaAccionId = null, FechaProgramada = null });

        var fila = Assert.Single((await Panel()).Clientes);
        Assert.Equal(new AccionRespuesta("Mail Semana 1", Hecha), fila.UltimaAccion);
        Assert.Null(fila.ProximaAccion);
        Assert.Equal(fila.UltimaAccion, (await Abrir()).UltimaAccion);

        var accion = Assert.Single(Historial());
        Assert.Equal((Programada, Hecha), (accion.FechaProgramada, accion.FechaRealizada));
        Assert.NotNull(accion.AdministradorId);
        // CA-05: un solo evento, sin otro por la próxima que se libera.
        Assert.Equal(["Acción realizada: Mail Semana 1 (21/09/2026)"], Auditoria());
    }

    [Fact]
    public async Task CA02_SinFecha_UsaLaDelDia()
    {
        await Crear(conPendiente: true);
        await Guardar(e => e with { MarcarRealizadaId = _semana1, ProximaAccionId = null, FechaProgramada = null });

        Assert.Equal(FechaArgentina.Hoy(), Assert.Single(Historial()).FechaRealizada);
    }

    [Fact]
    public async Task MarcarYProgramarLaSiguiente_EnElMismoGuardado()
    {
        await Crear(conPendiente: true);
        await Guardar(e => e with
        {
            MarcarRealizadaId = _semana1, FechaRealizada = Hecha,
            ProximaAccionId = _semana2, FechaProgramada = new DateOnly(2026, 9, 27),
        });

        var fila = Assert.Single((await Panel()).Clientes);
        Assert.Equal("Mail Semana 1", fila.UltimaAccion!.Descripcion);
        Assert.Equal("Mail Semana 2", fila.ProximaAccion!.Descripcion);
        Assert.Equal(2, Historial().Count);
        Assert.Contains("Próxima acción: Sin programar → Mail Semana 2 (27/09/2026)", Auditoria());
    }

    [Fact]
    public async Task CA04_HechaSinProgramar_NoTieneFechaProgramadaNiTocaLaPendiente()
    {
        await Crear(conPendiente: true);
        await Guardar(e => e with { UltimaAccionId = _semana2, FechaUltimaAccion = Hecha });

        var accion = Assert.Single(Historial(), h => h.FechaRealizada != null);
        Assert.Equal((_semana2, null, Hecha), (accion.AccionId, accion.FechaProgramada, accion.FechaRealizada));
        Assert.Equal("Mail Semana 1", (await Abrir()).ProximaAccion!.Descripcion);
        Assert.Equal(["Acción realizada: Mail Semana 2 (21/09/2026)"], Auditoria());
    }

    [Fact]
    public async Task HechaSinProgramar_SinFecha_UsaLaDelDia()
    {
        await Crear(conPendiente: false);
        await Guardar(e => e with { UltimaAccionId = _semana2 });

        Assert.Equal(FechaArgentina.Hoy(), Assert.Single(Historial()).FechaRealizada);
    }

    [Fact]
    public async Task RegistrarUnaMasVieja_NoReemplazaLaUltima()
    {
        await Crear(conPendiente: false);
        await Guardar(e => e with { UltimaAccionId = _semana2, FechaUltimaAccion = Hecha });
        await Guardar(e => e with { UltimaAccionId = _semana1, FechaUltimaAccion = Programada });

        Assert.Equal("Mail Semana 2", (await Abrir()).UltimaAccion!.Descripcion);
        Assert.Equal(2, Historial().Count);
    }

    [Fact]
    public async Task EntreVariasDelMismoDia_LaUltimaEsLaQueSeRegistroDespues()
    {
        await Crear(conPendiente: true);
        await Guardar(e => e with { UltimaAccionId = _semana2, FechaUltimaAccion = Hecha });
        await Guardar(e => e with { MarcarRealizadaId = _semana1, FechaRealizada = Hecha, ProximaAccionId = null, FechaProgramada = null });

        Assert.Equal("Mail Semana 1", (await Abrir()).UltimaAccion!.Descripcion);
    }

    [Fact]
    public async Task CA03_SinProgramada_NoSePuedeMarcar()
    {
        await Crear(conPendiente: false);

        await TieneError(e => e with { MarcarRealizadaId = _semana1 }, "MarcarRealizadaId");
        Assert.Empty(Historial());
    }

    [Fact]
    public async Task DatosInvalidos_NoGuardan()
    {
        await Crear(conPendiente: true);
        var futura = FechaArgentina.Hoy().AddDays(1);

        await TieneError(e => e with { MarcarRealizadaId = _semana1, FechaRealizada = futura }, "FechaRealizada");
        await TieneError(e => e with { MarcarRealizadaId = _semana2 }, "MarcarRealizadaId");
        await TieneError(e => e with { UltimaAccionId = _semana2, FechaUltimaAccion = futura }, "FechaUltimaAccion");
        await TieneError(e => e with { FechaUltimaAccion = Hecha }, "UltimaAccionId");
        await TieneError(e => e with { UltimaAccionId = 999 }, "UltimaAccionId");

        Assert.Null(Assert.Single(Historial()).FechaRealizada);
        Assert.Empty(Auditoria());
    }

    [Fact]
    public async Task SiOtraYaLaMarco_AvisaQueCambio_YNoLaMarcaDosVeces()
    {
        await Crear(conPendiente: true);
        var vieja = Edicion(await Abrir()) with { MarcarRealizadaId = _semana1, ProximaAccionId = null, FechaProgramada = null };
        Assert.Equal(HttpStatusCode.NoContent, (await Enviar(vieja)).StatusCode);

        Assert.Equal(HttpStatusCode.PreconditionFailed, (await Enviar(vieja)).StatusCode);
        Assert.Equal(HttpStatusCode.BadRequest, (await Enviar(vieja with { Forzar = true })).StatusCode);
        Assert.Single(Historial());
    }

    public void Dispose() => _app.Dispose();

    private async Task Crear(bool conPendiente)
    {
        _app.ConBase(db =>
        {
            _semana1 = db.Acciones.Single(a => a.Descripcion == "Mail Semana 1").Id;
            _semana2 = db.Acciones.Single(a => a.Descripcion == "Mail Semana 2").Id;
            db.Clientes.Add(new Cliente
            {
                RevisadoEn = DateTime.UtcNow,
                Id = _id, Nombre = "Ana Walter", Email = "ana@ejemplo.com", Telefono = "+5493428999567",
                EstadoId = EstadoCliente.InscriptoId,
            });
            if (conPendiente)
            {
                db.HistorialAcciones.Add(new HistorialAccion
                {
                    ClienteId = _id, AccionId = _semana1, FechaProgramada = Programada,
                });
            }

            db.SaveChanges();
        });
        await _app.Ingresar(AppDePrueba.Sofia);
    }

    private async Task<PanelClientesRespuesta> Panel() =>
        (await _app.Cliente.GetFromJsonAsync<PanelClientesRespuesta>("/api/clientes"))!;

    private async Task<ClienteDetalleRespuesta> Abrir() =>
        (await _app.Cliente.GetFromJsonAsync<ClienteDetalleRespuesta>($"/api/clientes/{_id}"))!;

    private static EdicionClienteSolicitud Edicion(ClienteDetalleRespuesta c) => new(
        c.Nombre, c.Email, "342", "8999567", null, null, c.FechaInscripcion, null, null, null,
        c.PagoRecibido, c.FechaPago, c.EstadoId, c.ProximaAccion?.Id, c.ProximaAccion?.Fecha, c.Version);

    private Task<HttpResponseMessage> Enviar(EdicionClienteSolicitud edicion) =>
        _app.Cliente.PutAsJsonAsync($"/api/clientes/{_id}", edicion);

    private async Task Guardar(Func<EdicionClienteSolicitud, EdicionClienteSolicitud> cambio) =>
        Assert.Equal(HttpStatusCode.NoContent, (await Enviar(cambio(Edicion(await Abrir())))).StatusCode);

    private async Task TieneError(Func<EdicionClienteSolicitud, EdicionClienteSolicitud> cambio, string campo)
    {
        var respuesta = await Enviar(cambio(Edicion(await Abrir())));
        Assert.Equal(HttpStatusCode.BadRequest, respuesta.StatusCode);
        Assert.Equal(campo,
            Assert.Single((await respuesta.Content.ReadFromJsonAsync<ValidationProblemDetails>())!.Errors).Key);
    }

    private List<HistorialAccion> Historial()
    {
        List<HistorialAccion> filas = [];
        _app.ConBase(db => filas = db.HistorialAcciones.Where(h => h.ClienteId == _id).ToList());
        return filas;
    }

    private List<string> Auditoria()
    {
        List<string> textos = [];
        _app.ConBase(db => textos = db.RegistrosActividad
            .Where(r => r.ClienteId == _id).Select(r => r.Descripcion).ToList());
        return textos;
    }
}
