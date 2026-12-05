namespace WellnessNutricion.Api.Services;

// Cálculo del resultado del test EFCA (spec 02 "Reglas de cálculo" y modelo V5.0, 4.5).
// No usa la base: recibe el catálogo y las respuestas, así se puede probar aislado.
public static class CalculadoraEfca
{
    public const int ValorMinimo = 1;
    public const int ValorMaximo = 5;

    public static ResultadoCalculo Calcular(
        IReadOnlyCollection<PreguntaCalculo> preguntas,
        IReadOnlyCollection<FenotipoCalculo> fenotipos,
        IReadOnlyDictionary<int, int> respuestas)
    {
        var faltantes = PreguntasSinRespuestaValida(preguntas, respuestas);
        if (faltantes.Count > 0)
        {
            throw new ArgumentException(
                $"Faltan respuestas válidas para las preguntas {string.Join(", ", faltantes)}.");
        }

        // Puntaje de un fenotipo = suma de sus preguntas; las invertidas valen 6 − valor.
        var puntajes = fenotipos.ToDictionary(f => f.Id, _ => 0);
        foreach (var pregunta in preguntas)
        {
            var valor = respuestas[pregunta.Id];
            if (pregunta.Invertida)
            {
                valor = ValorMinimo + ValorMaximo - valor;
            }

            puntajes[pregunta.FenotipoId] += valor;
        }

        // Predominante: mayor puntaje / máximo. Ante un empate gana el de id menor
        // (orden: desorganizado, hedónico, compulsivo, emocional, hiperfágico).
        FenotipoCalculo? predominante = null;
        var mayorProporcion = -1m;
        foreach (var fenotipo in fenotipos.OrderBy(f => f.Id))
        {
            var proporcion = (decimal)puntajes[fenotipo.Id] / fenotipo.PuntajeMax;
            if (proporcion > mayorProporcion)
            {
                mayorProporcion = proporcion;
                predominante = fenotipo;
            }
        }

        var resultados = fenotipos
            .OrderBy(f => f.Id)
            .Select(f => new PuntajeFenotipo(
                f.Id,
                puntajes[f.Id],
                Nivel(f, puntajes[f.Id]),
                f.Id == predominante!.Id))
            .ToList();

        var ganador = resultados.Single(r => r.EsPredominante);

        return new ResultadoCalculo(resultados, ganador.FenotipoId, ganador.Nivel);
    }

    // Nivel: <= umbral bajo ⇒ bajo; <= umbral medio ⇒ medio; si no, alto.
    public static string Nivel(FenotipoCalculo fenotipo, int puntaje)
    {
        if (puntaje <= fenotipo.UmbralBajo) return "bajo";
        if (puntaje <= fenotipo.UmbralMedio) return "medio";
        return "alto";
    }

    // Ids de las preguntas sin respuesta o con un valor fuera de 1 a 5.
    public static List<int> PreguntasSinRespuestaValida(
        IEnumerable<PreguntaCalculo> preguntas,
        IReadOnlyDictionary<int, int> respuestas)
    {
        return preguntas
            .Where(p => !respuestas.TryGetValue(p.Id, out var valor)
                        || valor < ValorMinimo
                        || valor > ValorMaximo)
            .Select(p => p.Id)
            .OrderBy(id => id)
            .ToList();
    }
}

public record PreguntaCalculo(int Id, int FenotipoId, bool Invertida);

public record FenotipoCalculo(int Id, int UmbralBajo, int UmbralMedio, int PuntajeMax);

public record PuntajeFenotipo(int FenotipoId, int Puntaje, string Nivel, bool EsPredominante);

public record ResultadoCalculo(
    IReadOnlyList<PuntajeFenotipo> Puntajes,
    int FenotipoPredominanteId,
    string NivelPredominante);
