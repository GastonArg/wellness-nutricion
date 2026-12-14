using System.Net;
using System.Net.Http.Json;
using WellnessNutricion.Api.Controllers;
using WellnessNutricion.Api.Models;

namespace WellnessNutricion.Tests;

// HU-10: historial de acciones y actividad del cliente (modelo V5.0, 2.9 y 2.10).
public sealed class HistorialClienteTests : IDisposable
{
    private readonly AppDePrueba _app = new();
    private readonly Guid _id = Guid.NewGuid();

    [Fact]
    public async Task CA01_AccionesPorFechaDescendente_ConLaPendientePrimero()
    {
        await Crear();
        _app.ConBase(db =>
        {
            db.HistorialAcciones.AddRange(
                Accion(1, programada: null, realizada: new(2026, 9, 10)),
                Accion(7, programada: new(2026, 9, 27), realizada: null),
                Accion(6, programada: new(2026, 9, 20), realizada: new(2026, 9, 21)));
            db.SaveChanges();
        });

        var acciones = (await Historial()).Acciones;

        Assert.Equal(["Mail Semana 2", "Mail Semana 1", "Mail de Bienvenida"], acciones.Select(a => a.Descripcion));
        Assert.Null(acciones[0].FechaRealizada);
        Assert.Equal(new DateOnly(2026, 9, 20), acciones[1].FechaProgramada);
        Assert.Equal(new DateOnly(2026, 9, 21), acciones[1].FechaRealizada);
        Assert.Null(acciones[2].FechaProgramada);
        Assert.All(acciones, a => Assert.Equal("Sofia", a.Autor));
    }

    [Fact]
    public async Task CA02_ActividadCompleta_DeLaMasNuevaALaMasVieja()
    {
        await Crear();
        var inicio = new DateTime(2026, 9, 1, 12, 0, 0, DateTimeKind.Utc);
        _app.ConBase(db =>
        {
            db.RegistrosActividad.AddRange(Enumerable.Range(0, 40).Select(i => new RegistroActividad
            {
                ClienteId = _id, AdministradorId = i == 0 ? null : 1,
                Descripcion = $"Cambio {i}", CreadoEn = inicio.AddHours(i),
            }));
            db.SaveChanges();
        });

        var actividad = (await Historial()).Actividad;

        // No se recorta, como en el prototipo.
        Assert.Equal(40, actividad.Count);
        Assert.Equal(("Sofia", "Cambio 39", inicio.AddHours(39)),
            (actividad[0].Autor, actividad[0].Descripcion, actividad[0].Fecha));
        Assert.Equal(("Cambio 0", null), (actividad[^1].Descripcion, actividad[^1].Autor));
    }

    [Fact]
    public async Task SoloTraeLoDeEseCliente()
    {
        await Crear();
        _app.ConBase(db =>
        {
            var otro = new Cliente
            {
                Nombre = "Otra", Email = "otra@ejemplo.com", Telefono = "+5493428999568",
                EstadoId = EstadoCliente.InscriptoId,
            };
            db.Clientes.Add(otro);
            db.RegistrosActividad.Add(new RegistroActividad { Cliente = otro, Descripcion = "Ajeno" });
            db.SaveChanges();
        });

        var historial = await Historial();
        Assert.Empty(historial.Acciones);
        Assert.Empty(historial.Actividad);
    }

    [Theory]
    [InlineData("PUT")]
    [InlineData("PATCH")]
    [InlineData("DELETE")]
    public async Task CA03_NoHayFormaDeEditarNiBorrar(string metodo)
    {
        await Crear();
        var respuesta = await _app.Cliente.SendAsync(
            new HttpRequestMessage(new HttpMethod(metodo), $"/api/clientes/{_id}/historial"));

        Assert.Equal(HttpStatusCode.MethodNotAllowed, respuesta.StatusCode);
    }

    [Fact]
    public async Task ClienteInexistente_Da404_YSinSesion_401()
    {
        Assert.Equal(HttpStatusCode.Unauthorized,
            (await _app.Cliente.GetAsync($"/api/clientes/{_id}/historial")).StatusCode);
        await Crear();
        Assert.Equal(HttpStatusCode.NotFound,
            (await _app.Cliente.GetAsync($"/api/clientes/{Guid.NewGuid()}/historial")).StatusCode);
    }

    public void Dispose() => _app.Dispose();

    private HistorialAccion Accion(int accionId, DateOnly? programada, DateOnly? realizada) => new()
    {
        ClienteId = _id, AccionId = accionId, AdministradorId = 1,
        FechaProgramada = programada, FechaRealizada = realizada,
    };

    private async Task Crear()
    {
        _app.ConBase(db =>
        {
            db.Clientes.Add(new Cliente
            {
                Id = _id, Nombre = "Ana Walter", Email = "ana@ejemplo.com", Telefono = "+5493428999567",
                EstadoId = EstadoCliente.InscriptoId,
            });
            db.SaveChanges();
        });
        await _app.Ingresar(AppDePrueba.Sofia);
    }

    private async Task<HistorialRespuesta> Historial() =>
        (await _app.Cliente.GetFromJsonAsync<HistorialRespuesta>($"/api/clientes/{_id}/historial"))!;
}
