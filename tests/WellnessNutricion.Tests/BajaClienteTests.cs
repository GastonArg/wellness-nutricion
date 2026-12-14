using System.Net;
using System.Net.Http.Json;
using WellnessNutricion.Api.Controllers;
using WellnessNutricion.Api.Models;

namespace WellnessNutricion.Tests;

// HU-11: eliminar cliente (baja lógica) y restaurarlo.
public sealed class BajaClienteTests : IDisposable
{
    private readonly AppDePrueba _app = new();
    private readonly Guid _id = Guid.NewGuid();

    private string Ruta => $"/api/clientes/{_id}";

    [Fact]
    public async Task CA01_Eliminado_NoSeVeNiSeEdita_PeroSeConserva()
    {
        await Crear();
        var edicion = Edicion((await _app.Cliente.GetFromJsonAsync<ClienteDetalleRespuesta>(Ruta))!);
        Assert.Equal(HttpStatusCode.NoContent, (await _app.Cliente.DeleteAsync(Ruta)).StatusCode);

        var panel = await Panel();
        Assert.Empty(panel.Clientes);
        Assert.Equal(new IndicadoresRespuesta(0, 0, 0, 0), panel.Indicadores);
        Assert.Equal(HttpStatusCode.NotFound, (await _app.Cliente.GetAsync(Ruta)).StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, (await _app.Cliente.GetAsync($"{Ruta}/historial")).StatusCode);
        Assert.Equal(HttpStatusCode.NotFound,
            (await _app.Cliente.PutAsJsonAsync(Ruta, edicion with { Forzar = true })).StatusCode);

        _app.ConBase(db =>
        {
            Assert.NotNull(db.Clientes.Single().EliminadoEn);
            Assert.Single(db.HistorialAcciones);
            var registro = db.RegistrosActividad.Single();
            Assert.Equal("Persona eliminada", registro.Descripcion);
            Assert.NotNull(registro.AdministradorId);
        });
    }

    [Fact]
    public async Task EliminarInexistenteODosVeces_Da404_YNoAuditaDeNuevo()
    {
        await Crear();
        await _app.Cliente.DeleteAsync(Ruta);

        Assert.Equal(HttpStatusCode.NotFound, (await _app.Cliente.DeleteAsync(Ruta)).StatusCode);
        Assert.Equal(HttpStatusCode.NotFound,
            (await _app.Cliente.DeleteAsync($"/api/clientes/{Guid.NewGuid()}")).StatusCode);
        Assert.Single(Auditoria());
    }

    [Fact]
    public async Task SinSesion_NoSePuedeEliminarNiRestaurar()
    {
        Assert.Equal(HttpStatusCode.Unauthorized, (await _app.Cliente.DeleteAsync(Ruta)).StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized,
            (await _app.Cliente.PostAsync($"{Ruta}/restaurar", null)).StatusCode);
    }

    [Fact]
    public async Task CargarElCorreoDeUnEliminado_LoAvisa_YSePuedeRestaurar()
    {
        await Crear();
        await _app.Cliente.DeleteAsync(Ruta);

        var alta = await _app.Cliente.PostAsJsonAsync("/api/clientes", new AltaClienteSolicitud(
            "Ana", "ANA@ejemplo.com", "342", "8999567", null, null, null, null, null, null, null));
        Assert.Equal(HttpStatusCode.Conflict, alta.StatusCode);
        Assert.Equal(new ClienteExistenteRespuesta(_id, "Ana Walter", true),
            await alta.Content.ReadFromJsonAsync<ClienteExistenteRespuesta>());

        for (var i = 0; i < 2; i++)
        {
            Assert.Equal(HttpStatusCode.NoContent,
                (await _app.Cliente.PostAsync($"{Ruta}/restaurar", null)).StatusCode);
        }

        var fila = Assert.Single((await Panel()).Clientes);
        Assert.Equal("Mail Semana 1", fila.ProximaAccion!.Descripcion);
        // La segunda vez no había nada que restaurar.
        Assert.Equal(["Persona eliminada", "Persona restaurada"], Auditoria().Order());
    }

    [Fact]
    public async Task SiVuelveAHacerElTest_SeRestauraSola()
    {
        await Crear();
        await _app.Cliente.DeleteAsync(Ruta);

        List<int> preguntas = [];
        _app.ConBase(db => preguntas = db.Preguntas.Select(p => p.Id).ToList());
        var respuesta = await _app.Cliente.PostAsJsonAsync("/api/test-efca", new
        {
            idEnvio = Guid.NewGuid(),
            respuestas = preguntas.Select(p => new { preguntaId = p, valor = 3 }),
            nombre = "Ana Walter", email = "ana@ejemplo.com",
            codigoArea = "342", numeroTelefono = "8999567",
            textoConsentimientoId = 1, aceptaConsentimiento = true,
        });
        Assert.True(respuesta.IsSuccessStatusCode, await respuesta.Content.ReadAsStringAsync());

        Assert.Equal(_id, Assert.Single((await Panel()).Clientes).Id);
        Assert.Contains("Persona restaurada: volvió a completar el test EFCA", Auditoria());
    }

    [Fact]
    public async Task ElEnlaceDeUnEliminado_DejaDeFuncionar()
    {
        await Crear();
        _app.ConBase(db =>
        {
            var cliente = db.Clientes.Single();
            (cliente.TokenAcceso, cliente.TokenVenceEn) = ("token", DateTime.UtcNow.AddDays(1));
            db.TestsEfca.Add(new TestEfca
            {
                Cliente = cliente, Momento = MomentoTest.Inicial, FenotipoPredominanteId = 1,
                NivelPredominante = NivelFenotipo.Bajo, RealizadoEn = DateTime.UtcNow,
            });
            db.SaveChanges();
        });
        const string enlace = "/api/test-efca/resultado/token";
        Assert.Equal(HttpStatusCode.OK, (await _app.Cliente.GetAsync(enlace)).StatusCode);

        await _app.Cliente.DeleteAsync(Ruta);
        Assert.Equal(HttpStatusCode.NotFound, (await _app.Cliente.GetAsync(enlace)).StatusCode);
    }

    public void Dispose() => _app.Dispose();

    private async Task Crear()
    {
        _app.ConBase(db =>
        {
            db.Clientes.Add(new Cliente
            {
                Id = _id, Nombre = "Ana Walter", Email = "ana@ejemplo.com", Telefono = "+5493428999567",
                EstadoId = EstadoCliente.InscriptoId,
            });
            db.HistorialAcciones.Add(new HistorialAccion
            {
                ClienteId = _id, FechaProgramada = new DateOnly(2026, 9, 20),
                AccionId = db.Acciones.Single(a => a.Descripcion == "Mail Semana 1").Id,
            });
            db.SaveChanges();
        });
        await _app.Ingresar(AppDePrueba.Sofia);
    }

    private static EdicionClienteSolicitud Edicion(ClienteDetalleRespuesta c) => new(
        c.Nombre, c.Email, "342", "8999567", null, null, c.FechaInscripcion, null, null, null,
        c.PagoRecibido, c.FechaPago, c.EstadoId, null, null, c.Version);

    private async Task<PanelClientesRespuesta> Panel() =>
        (await _app.Cliente.GetFromJsonAsync<PanelClientesRespuesta>("/api/clientes"))!;

    private List<string> Auditoria()
    {
        List<string> textos = [];
        _app.ConBase(db => textos = db.RegistrosActividad
            .Where(r => r.ClienteId == _id).Select(r => r.Descripcion).ToList());
        return textos;
    }
}
