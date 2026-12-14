using WellnessNutricion.Api.Services;

namespace WellnessNutricion.Tests;

// Casos de la spec 02 (reglas de cálculo y CA-05, CA-06, CA-07).
// El catálogo se arma acá con los valores de la spec, a propósito: si alguien
// cambia los datos iniciales, DatosInicialesTests avisa la diferencia.
public class CalculadoraEfcaTests
{
    private const int Desorganizado = 1, Hedonico = 2, Compulsivo = 3, Emocional = 4, Hiperfagico = 5;

    private static readonly FenotipoCalculo[] Fenotipos =
    {
        new(Desorganizado, UmbralBajo: 4, UmbralMedio: 7, PuntajeMax: 15),
        new(Hedonico, UmbralBajo: 11, UmbralMedio: 15, PuntajeMax: 20),
        new(Compulsivo, UmbralBajo: 3, UmbralMedio: 7, PuntajeMax: 10),
        new(Emocional, UmbralBajo: 8, UmbralMedio: 13, PuntajeMax: 20),
        new(Hiperfagico, UmbralBajo: 5, UmbralMedio: 9, PuntajeMax: 15),
    };

    private static readonly PreguntaCalculo[] Preguntas =
    {
        new(1, Hiperfagico, false),
        new(2, Emocional, false),
        new(3, Hiperfagico, false),
        new(4, Emocional, false),
        new(5, Hedonico, false),
        new(6, Hiperfagico, false),
        new(7, Emocional, false),
        new(8, Hedonico, false),
        new(9, Desorganizado, true),
        new(10, Emocional, false),
        new(11, Desorganizado, false),
        new(12, Hedonico, false),
        new(13, Compulsivo, false),
        new(14, Hedonico, false),
        new(15, Compulsivo, false),
        new(16, Desorganizado, false),
    };

    private static Dictionary<int, int> Todas(int valor) =>
        Enumerable.Range(1, 16).ToDictionary(id => id, _ => valor);

    private static int Puntaje(ResultadoCalculo r, int fenotipoId) =>
        r.Puntajes.Single(p => p.FenotipoId == fenotipoId).Puntaje;

    [Fact]
    public void CA05_TodoSiempre_InvierteLaPregunta9()
    {
        var resultado = CalculadoraEfca.Calcular(Preguntas, Fenotipos, Todas(5));

        Assert.Equal(11, Puntaje(resultado, Desorganizado)); // 5 + 5 + 1
        Assert.Equal(20, Puntaje(resultado, Hedonico));
        Assert.Equal(10, Puntaje(resultado, Compulsivo));
        Assert.Equal(20, Puntaje(resultado, Emocional));
        Assert.Equal(15, Puntaje(resultado, Hiperfagico));
    }

    [Theory]
    [InlineData(11, "bajo")]
    [InlineData(12, "medio")]
    [InlineData(15, "medio")]
    [InlineData(16, "alto")] // CA-06: 16 sobre 20 supera el umbral medio de 15.
    public void CA06_NivelDeHedonico(int puntaje, string nivelEsperado)
    {
        var hedonico = Fenotipos.Single(f => f.Id == Hedonico);

        Assert.Equal(nivelEsperado, CalculadoraEfca.Nivel(hedonico, puntaje));
    }

    [Fact]
    public void CA07_EmpateTotal_GanaDesorganizado()
    {
        // Todo 5 y la 9 en 1 (invertida = 5): todos los fenotipos al 100 %.
        var respuestas = Todas(5);
        respuestas[9] = 1;

        var resultado = CalculadoraEfca.Calcular(Preguntas, Fenotipos, respuestas);

        Assert.Equal(Desorganizado, resultado.FenotipoPredominanteId);
        Assert.Single(resultado.Puntajes, p => p.EsPredominante);
    }

    [Fact]
    public void CA07_EmpateEntreCompulsivoYEmocional_GanaCompulsivo()
    {
        // Compulsivo 10/10 y Emocional 20/20; el resto bajo.
        var respuestas = Todas(1);
        respuestas[9] = 5; // invertida: suma 1
        foreach (var id in new[] { 13, 15, 2, 4, 7, 10 })
        {
            respuestas[id] = 5;
        }

        var resultado = CalculadoraEfca.Calcular(Preguntas, Fenotipos, respuestas);

        Assert.Equal(Compulsivo, resultado.FenotipoPredominanteId);
        Assert.Equal("alto", resultado.NivelPredominante);
    }

    [Fact]
    public void PredominanteEsElDeMayorProporcion_NoElDeMayorPuntaje()
    {
        // Hedónico 12/20 = 60 %; Compulsivo 8/10 = 80 % gana aunque suma menos.
        var respuestas = Todas(1);
        respuestas[9] = 5;
        respuestas[5] = 3; respuestas[8] = 3; respuestas[12] = 3; respuestas[14] = 3;
        respuestas[13] = 4; respuestas[15] = 4;

        var resultado = CalculadoraEfca.Calcular(Preguntas, Fenotipos, respuestas);

        Assert.Equal(Compulsivo, resultado.FenotipoPredominanteId);
        Assert.Equal("alto", resultado.NivelPredominante); // 8 > umbral medio 7
    }

    [Fact]
    public void DevuelveCincoResultadosConUnSoloPredominante()
    {
        var resultado = CalculadoraEfca.Calcular(Preguntas, Fenotipos, Todas(3));

        Assert.Equal(5, resultado.Puntajes.Count);
        Assert.Single(resultado.Puntajes, p => p.EsPredominante);
    }

    [Fact]
    public void FaltaUnaRespuesta_Falla()
    {
        var respuestas = Todas(3);
        respuestas.Remove(7);

        var error = Assert.Throws<ArgumentException>(
            () => CalculadoraEfca.Calcular(Preguntas, Fenotipos, respuestas));
        Assert.Contains("7", error.Message);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(6)]
    public void RespuestaFueraDeRango_Falla(int valor)
    {
        var respuestas = Todas(3);
        respuestas[1] = valor;

        Assert.Throws<ArgumentException>(
            () => CalculadoraEfca.Calcular(Preguntas, Fenotipos, respuestas));
    }

    [Fact]
    public void PreguntasSinRespuestaValida_ListaLasFaltantesOrdenadas()
    {
        var respuestas = Todas(3);
        respuestas.Remove(16);
        respuestas.Remove(2);
        respuestas[5] = 9;

        var faltantes = CalculadoraEfca.PreguntasSinRespuestaValida(Preguntas, respuestas);

        Assert.Equal(new[] { 2, 5, 16 }, faltantes);
    }
}
