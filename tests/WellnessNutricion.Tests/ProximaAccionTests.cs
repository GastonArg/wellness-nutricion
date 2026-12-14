using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Mvc;
using WellnessNutricion.Api.Controllers;
using WellnessNutricion.Api.Models;

namespace WellnessNutricion.Tests;

// HU-08: programar la próxima acción de seguimiento (modelo V5.0, 2.9 y 4.3).
public sealed class ProximaAccionTests : IDisposable
{
    private static readonly DateOnly Fecha = new(2026, 9, 20);
    private static readonly DateOnly OtraFecha = new(2026, 9, 27);

    private readonly AppDePrueba _app = new();
    private readonly Guid _id = Guid.NewGuid();

    [Fact]
    public async Task CA01_Programar_SeVeEnLaGrillaYEnLaFicha()
    {
        var acciones = await Crear();
        var semana1 = acciones.Single(a => a.Descripcion == "Mail Semana 1");

        Assert.Equal(HttpStatusCode.NoContent, (await Programar(semana1.Id, Fecha)).StatusCode);

        var fila = Assert.Single((await Panel()).Clientes);
        Assert.Equal(new AccionRespuesta("Mail Semana 1", Fecha), fila.ProximaAccion);
        Assert.Null(fila.UltimaAccion);
        Assert.Equal(
            new ProximaAccionRespuesta(semana1.Id, "Mail Semana 1", Fecha), (await Abrir()).ProximaAccion);
        Assert.NotNull(Assert.Single(Historial()).AdministradorId);
        Assert.Equal(["Próxima acción: Sin programar → Mail Semana 1 (20/09/2026)"], Auditoria());
    }

    [Fact]
    public async Task CA02_ProgramarOtra_ReemplazaALaPendiente()
    {
        var acciones = await Crear();
        await Programar(acciones[5].Id, Fecha);
        Assert.Equal(HttpStatusCode.NoContent, (await Programar(acciones[6].Id, OtraFecha)).StatusCode);

        var pendiente = Assert.Single(Historial());
        Assert.Equal((acciones[6].Id, (DateOnly?)OtraFecha), (pendiente.AccionId, pendiente.FechaProgramada));
        Assert.Contains(
            "Próxima acción: Mail Semana 1 (20/09/2026) → Mail Semana 2 (27/09/2026)", Auditoria());
    }

    [Fact]
    public async Task CA03_ElCatalogoTraeLas12ActivasEnOrden()
    {
        var acciones = await Crear();
        Assert.Equal(
            [
                "Mail de Bienvenida", "Mail programa completo", "Mail con Menu", "Consulta Recibida",
                "Mail de Respuesta a Consulta", "Mail Semana 1", "Mail Semana 2", "Mail Semana 3",
                "Mail Semana 4", "Informe Personalizado", "Encuentro Agendado",
                "Mail Certificado Participación",
            ],
            acciones.Select(a => a.Descripcion));

        DarDeBaja(acciones[0].Id);
        Assert.Equal(11, (await Panel()).Catalogos.Acciones.Count);
    }

    [Fact]
    public async Task Reprogramar_AuditaLasDosFechas_YSinCambiosNoAudita()
    {
        var acciones = await Crear();
        await Programar(acciones[5].Id, Fecha);
        await Programar(acciones[5].Id, Fecha);
        Assert.Single(Auditoria());

        await Programar(acciones[5].Id, OtraFecha);
        Assert.Contains(
            "Próxima acción: Mail Semana 1 (20/09/2026) → Mail Semana 1 (27/09/2026)", Auditoria());
    }

    [Fact]
    public async Task Quitar_DejaSinProgramar()
    {
        var acciones = await Crear();
        await Programar(acciones[5].Id, Fecha);
        Assert.Equal(HttpStatusCode.NoContent, (await Programar(null, null)).StatusCode);

        Assert.Empty(Historial());
        Assert.Null((await Abrir()).ProximaAccion);
        Assert.Contains("Próxima acción: Mail Semana 1 (20/09/2026) → Sin programar", Auditoria());
    }

    [Fact]
    public async Task LasRealizadas_NoSeTocan()
    {
        var acciones = await Crear();
        _app.ConBase(db =>
        {
            db.HistorialAcciones.Add(new HistorialAccion
            {
                ClienteId = _id, AccionId = acciones[0].Id, FechaRealizada = new DateOnly(2026, 9, 1),
            });
            db.SaveChanges();
        });

        await Programar(acciones[5].Id, Fecha);
        Assert.Equal(2, Historial().Count);
        await Programar(null, null);

        Assert.Equal(acciones[0].Id, Assert.Single(Historial()).AccionId);
        Assert.Equal("Mail de Bienvenida", Assert.Single((await Panel()).Clientes).UltimaAccion!.Descripcion);
    }

    [Fact]
    public async Task DatosIncompletosOInvalidos_NoGuardan()
    {
        var acciones = await Crear();

        await TieneError(await Programar(acciones[5].Id, null), "FechaProgramada");
        await TieneError(await Programar(null, Fecha), "ProximaAccionId");
        await TieneError(await Programar(999, Fecha), "ProximaAccionId");
        DarDeBaja(acciones[5].Id);
        await TieneError(await Programar(acciones[5].Id, Fecha), "ProximaAccionId");

        Assert.Empty(Historial());
        Assert.Empty(Auditoria());
    }

    [Fact]
    public async Task AccionDadaDeBaja_SiYaEraLaPendiente_SeConserva()
    {
        var acciones = await Crear();
        await Programar(acciones[5].Id, Fecha);
        DarDeBaja(acciones[5].Id);

        Assert.Equal(HttpStatusCode.NoContent, (await Programar(acciones[5].Id, OtraFecha)).StatusCode);
        Assert.Equal(OtraFecha, (await Abrir()).ProximaAccion!.Fecha);
    }

    public void Dispose() => _app.Dispose();

    private async Task<List<OpcionRespuesta>> Crear()
    {
        _app.ConBase(db =>
        {
            db.Clientes.Add(new Cliente
            {
                RevisadoEn = DateTime.UtcNow,
                Id = _id, Nombre = "Ana Walter", Email = "ana@ejemplo.com", Telefono = "+5493428999567",
                EstadoId = EstadoCliente.InscriptoId,
            });
            db.SaveChanges();
        });
        await _app.Ingresar(AppDePrueba.Sofia);
        return (await Panel()).Catalogos.Acciones;
    }

    private async Task<PanelClientesRespuesta> Panel() =>
        (await _app.Cliente.GetFromJsonAsync<PanelClientesRespuesta>("/api/clientes"))!;

    private async Task<ClienteDetalleRespuesta> Abrir() =>
        (await _app.Cliente.GetFromJsonAsync<ClienteDetalleRespuesta>($"/api/clientes/{_id}"))!;

    private async Task<HttpResponseMessage> Programar(int? accionId, DateOnly? fecha)
    {
        var c = await Abrir();
        return await _app.Cliente.PutAsJsonAsync($"/api/clientes/{_id}", new EdicionClienteSolicitud(
            c.Nombre, c.Email, "342", "8999567", null, null, c.FechaInscripcion, null, null, null,
            c.PagoRecibido, c.FechaPago, c.EstadoId, accionId, fecha, c.Version));
    }

    private static async Task TieneError(HttpResponseMessage respuesta, string campo)
    {
        Assert.Equal(HttpStatusCode.BadRequest, respuesta.StatusCode);
        Assert.Equal(campo,
            Assert.Single((await respuesta.Content.ReadFromJsonAsync<ValidationProblemDetails>())!.Errors).Key);
    }

    private void DarDeBaja(int accionId) => _app.ConBase(db =>
    {
        db.Acciones.Single(a => a.Id == accionId).EstaActivo = false;
        db.SaveChanges();
    });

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
