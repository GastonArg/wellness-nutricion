using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Metadata;
using WellnessNutricion.Api.Data;
using WellnessNutricion.Api.Models;

namespace WellnessNutricion.Tests;

// Verifica que los datos iniciales del catálogo coincidan con la spec 02.
// Lee el modelo de EF sin conectarse a la base.
public class DatosInicialesTests
{
    private static IReadOnlyList<IDictionary<string, object?>> Semilla<T>()
    {
        var opciones = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseNpgsql("Host=localhost") // no se abre ninguna conexión
            .Options;
        using var contexto = new ApplicationDbContext(opciones);

        var modelo = contexto.GetService<IDesignTimeModel>().Model;
        return modelo.FindEntityType(typeof(T))!.GetSeedData().ToList();
    }

    [Theory]
    // Codigo, preguntas (la 9 invertida), máximo, umbral bajo, umbral medio
    [InlineData("desorganizado", new[] { 9, 11, 16 }, 15, 4, 7)]
    [InlineData("hedonico", new[] { 5, 8, 12, 14 }, 20, 11, 15)]
    [InlineData("compulsivo", new[] { 13, 15 }, 10, 3, 7)]
    [InlineData("emocional", new[] { 2, 4, 7, 10 }, 20, 8, 13)]
    [InlineData("hiperfagico", new[] { 1, 3, 6 }, 15, 5, 9)]
    public void FenotiposYPreguntasCoincidenConLaSpec(
        string codigo, int[] preguntasEsperadas, int maximo, int bajo, int medio)
    {
        var fenotipo = Semilla<Fenotipo>().Single(f => (string)f["Codigo"]! == codigo);
        var fenotipoId = (int)fenotipo["Id"]!;

        Assert.Equal(maximo, fenotipo["PuntajeMax"]);
        Assert.Equal(bajo, fenotipo["UmbralBajo"]);
        Assert.Equal(medio, fenotipo["UmbralMedio"]);

        var preguntas = Semilla<Pregunta>()
            .Where(p => (int)p["FenotipoId"]! == fenotipoId)
            .Select(p => (int)p["Id"]!)
            .OrderBy(id => id);
        Assert.Equal(preguntasEsperadas.OrderBy(id => id), preguntas);

        // El máximo es la cantidad de preguntas × 5.
        Assert.Equal(preguntasEsperadas.Length * 5, maximo);
    }

    [Fact]
    public void SoloLaPregunta9EsInvertida()
    {
        var invertidas = Semilla<Pregunta>()
            .Where(p => (bool)p["Invertida"]!)
            .Select(p => (int)p["Id"]!);

        Assert.Equal(new[] { 9 }, invertidas);
    }

    [Fact]
    public void ElOrdenDeIdsEsElOrdenDeDesempate()
    {
        var codigos = Semilla<Fenotipo>()
            .OrderBy(f => (int)f["Id"]!)
            .Select(f => (string)f["Codigo"]!);

        Assert.Equal(
            new[] { "desorganizado", "hedonico", "compulsivo", "emocional", "hiperfagico" },
            codigos);
    }
}
