using System.Net.Http.Json;
using WellnessNutricion.Api.Controllers;

namespace WellnessNutricion.Tests;

// HU-13: planes y precios desde el catálogo (modelo V5.0, 2.2 a 2.4).
public sealed class PlanesTests : IDisposable
{
    private readonly AppDePrueba _app = new();

    [Fact]
    public async Task CA01_PlanesOrdenados_ConTodosSusDatos()
    {
        _app.ConBase(db =>
        {
            db.Planes.Single(p => p.Codigo == "esencial").Precio = 25000.50m;
            db.Planes.Single(p => p.Codigo == "premium").Orden = 0;
            db.SaveChanges();
        });

        var planes = await Planes();

        Assert.Equal(["premium", "esencial", "completo"], planes.Select(p => p.Codigo));
        var esencial = planes[1];
        Assert.Equal(
            ("Esencial", "Solo Materiales", 25000.50m, "ARS", "pago único · acceso de por vida al material"),
            (esencial.Nombre, esencial.Subtitulo, esencial.Precio, esencial.Moneda, esencial.Leyenda));
        Assert.Equal(7, esencial.Prestaciones.Count);
        Assert.Equal("Test EFCA + identificación de fenotipo", esencial.Prestaciones[0]);
    }

    [Fact]
    public async Task CA01_SinOrden_VaAlFinal()
    {
        _app.ConBase(db =>
        {
            db.Planes.Single(p => p.Codigo == "esencial").Orden = null;
            db.SaveChanges();
        });

        Assert.Equal(["completo", "premium", "esencial"], (await Planes()).Select(p => p.Codigo));
    }

    [Fact]
    public async Task CA01_SoloPrestacionesActivas()
    {
        _app.ConBase(db =>
        {
            db.DetallesPlan.Single(d => d.Id == 1).EstaActivo = false;
            db.PlanesDetallePlan.Single(v => v.PlanId == 1 && v.DetallePlanId == 2).EstaActivo = false;
            db.SaveChanges();
        });

        var planes = await Planes();

        Assert.Equal(5, planes[0].Prestaciones.Count);
        Assert.Equal("Menús y plan de 15 días personalizado", planes[0].Prestaciones[0]);
        // Completo conserva la prestación 2: el vínculo inactivo era solo el de Esencial.
        Assert.Equal("Programa de reeducación alimentaria (4 semanas) por mail", planes[1].Prestaciones[0]);
    }

    [Fact]
    public async Task CA02_SoloCompletoEsDestacado()
    {
        Assert.Equal("completo", Assert.Single(await Planes(), p => p.EsDestacado).Codigo);
    }

    [Fact]
    public async Task CA03_SinPrecio_LlegaNulo()
    {
        Assert.All(await Planes(), p => Assert.Null(p.Precio));
    }

    [Fact]
    public async Task CA04_PlanInactivo_NoAparece_NiSeLoNombra()
    {
        _app.ConBase(db =>
        {
            db.Planes.Single(p => p.Codigo == "completo").EstaActivo = false;
            db.SaveChanges();
        });

        var planes = await Planes();

        Assert.Equal(["esencial", "premium"], planes.Select(p => p.Codigo));
        Assert.Equal("Esencial", planes[1].IncluyePlan);
        Assert.Equal(7, planes[1].Prestaciones.Count);
    }

    [Fact]
    public async Task ResumeLoDelPlanAnterior()
    {
        var planes = await Planes();

        Assert.Equal([null, "Esencial", "Completo"], planes.Select(p => p.IncluyePlan));
        Assert.Equal([7, 3, 4], planes.Select(p => p.Prestaciones.Count));
    }

    [Fact]
    public async Task SiNoTraeTodoLoDelAnterior_ListaCompleta()
    {
        _app.ConBase(db =>
        {
            db.PlanesDetallePlan.Remove(db.PlanesDetallePlan.Single(v => v.PlanId == 2 && v.DetallePlanId == 4));
            db.SaveChanges();
        });

        var completo = (await Planes())[1];

        Assert.Null(completo.IncluyePlan);
        Assert.Equal(9, completo.Prestaciones.Count);
    }

    // Sin sesión: la landing es pública.
    private async Task<List<PlanRespuesta>> Planes() =>
        (await _app.Cliente.GetFromJsonAsync<List<PlanRespuesta>>("/api/planes"))!;

    public void Dispose() => _app.Dispose();
}
