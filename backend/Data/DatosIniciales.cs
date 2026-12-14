using Microsoft.EntityFrameworkCore;
using WellnessNutricion.Api.Models;

namespace WellnessNutricion.Api.Data;

// Datos iniciales de los catálogos (modelo V5.0, sección 3).
// Se cargan con las migraciones: si cambia algo acá, hay que generar una migración nueva.
public static class DatosIniciales
{
    public static void Cargar(ModelBuilder modelBuilder)
    {
        CargarEstados(modelBuilder);
        CargarPlanes(modelBuilder);
        CargarFenotiposYPreguntas(modelBuilder);
        CargarAcciones(modelBuilder);
        CargarObjetivos(modelBuilder);
        CargarAdministradores(modelBuilder);
        CargarConsentimiento(modelBuilder);
    }

    private static void CargarEstados(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<EstadoCliente>().HasData(
            new EstadoCliente { Id = EstadoCliente.InscriptoId, Descripcion = "Inscripto", Orden = 1 },
            new EstadoCliente { Id = EstadoCliente.ActivoId, Descripcion = "Activo", Orden = 2 },
            new EstadoCliente { Id = EstadoCliente.PausadoId, Descripcion = "Pausado", Orden = 3 },
            new EstadoCliente { Id = EstadoCliente.FinalizadoId, Descripcion = "Finalizado", Orden = 4 });

        modelBuilder.Entity<TransicionEstado>().HasData(
            new TransicionEstado { Id = 1, EstadoOrigenId = EstadoCliente.InscriptoId, EstadoDestinoId = EstadoCliente.ActivoId, Evento = "Pago confirmado" },
            new TransicionEstado { Id = 2, EstadoOrigenId = EstadoCliente.ActivoId, EstadoDestinoId = EstadoCliente.PausadoId, Evento = "Solicita pausa" },
            new TransicionEstado { Id = 3, EstadoOrigenId = EstadoCliente.PausadoId, EstadoDestinoId = EstadoCliente.ActivoId, Evento = "Retoma el programa" },
            new TransicionEstado { Id = 4, EstadoOrigenId = EstadoCliente.ActivoId, EstadoDestinoId = EstadoCliente.FinalizadoId, Evento = "Completa las 4 semanas del programa" },
            new TransicionEstado { Id = 5, EstadoOrigenId = EstadoCliente.PausadoId, EstadoDestinoId = EstadoCliente.FinalizadoId, Evento = "Decide no continuar / no retoma en el plazo acordado" },
            new TransicionEstado { Id = 6, EstadoOrigenId = EstadoCliente.InscriptoId, EstadoDestinoId = EstadoCliente.FinalizadoId, Evento = "Se da de baja sin haber pagado (excepción)", RequiereConfirmacion = true });
    }

    private static void CargarPlanes(ModelBuilder modelBuilder)
    {
        // Precio pendiente de definir (la landing muestra "XX.XXX").
        modelBuilder.Entity<Plan>().HasData(
            new Plan { Id = 1, Nombre = "Esencial", Codigo = "esencial", Subtitulo = "Solo Materiales", LeyendaPeriodo = "pago único · acceso de por vida al material", DuracionSemanas = 4, Moneda = "ARS", Orden = 1 },
            new Plan { Id = 2, Nombre = "Completo", Codigo = "completo", Subtitulo = "Con Acompañamiento", LeyendaPeriodo = "pago único · 4 semanas de acompañamiento", DuracionSemanas = 4, EsDestacado = true, Moneda = "ARS", Orden = 2 },
            new Plan { Id = 3, Nombre = "Premium", Codigo = "premium", Subtitulo = "Experiencia Grupal", LeyendaPeriodo = "pago único · máximo acompañamiento y experiencia grupal virtual", DuracionSemanas = 4, Moneda = "ARS", Orden = 3 });

        var detalles = new[]
        {
            "Test EFCA + identificación de fenotipo",
            "Programa de reeducación alimentaria (4 semanas) por mail",
            "Menús y plan de 15 días personalizado",
            "Lista de compras saludable",
            "Escalas y registros en PDF",
            "Técnicas de Mindful Eating",
            "Test inicial y final de hábitos",
            "Consultas por mail semana a semana durante las 4 semanas",
            "Adaptaciones del plan según tu fenotipo",
            "Informe y devolución de cierre personalizado",
            "Consultas por mail personalizadas durante las 4 semanas",
            "Plan alimentario adaptado a tu rutina",
            "Experiencia grupal virtual: 1 encuentro con los profesionales y la comunidad",
            "Certificado de participación",
        };

        modelBuilder.Entity<DetallePlan>().HasData(
            detalles.Select((nombre, i) => new DetallePlan { Id = i + 1, Nombre = nombre }));

        // Qué detalles incluye cada plan: Esencial 1–7, Completo 1–10, Premium 1–14.
        var ultimoDetallePorPlan = new Dictionary<int, int> { [1] = 7, [2] = 10, [3] = 14 };
        var vinculos = new List<PlanDetallePlan>();
        foreach (var (planId, ultimo) in ultimoDetallePorPlan)
        {
            for (var detalleId = 1; detalleId <= ultimo; detalleId++)
            {
                vinculos.Add(new PlanDetallePlan
                {
                    Id = vinculos.Count + 1,
                    PlanId = planId,
                    DetallePlanId = detalleId,
                    Orden = detalleId,
                });
            }
        }

        modelBuilder.Entity<PlanDetallePlan>().HasData(vinculos);
    }

    // Ids de los fenotipos. El orden de los ids es el orden de desempate del
    // fenotipo predominante: desorganizado, hedónico, compulsivo, emocional, hiperfágico.
    public const int Desorganizado = 1;
    public const int Hedonico = 2;
    public const int Compulsivo = 3;
    public const int Emocional = 4;
    public const int Hiperfagico = 5;

    private static void CargarFenotiposYPreguntas(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Fenotipo>().HasData(
            new Fenotipo
            {
                Id = Desorganizado, Codigo = "desorganizado", Descripcion = "Desorganización", NombreResultado = "Comedor Desorganizado", Icono = "⏳",
                UmbralBajo = 4, UmbralMedio = 7, PuntajeMax = 15,
                TextoBajo = "No tendés a saltear comidas habitualmente. Mantener este orden es una gran fortaleza.",
                TextoMedio = "Salteas comidas en ocasiones de urgencia aunque no es de tu agrado. Hay oportunidad de mejorar la estructura.",
                TextoAlto = "Salteas al menos 1 comida principal al día y pasás períodos de ayuno de más de 5 horas. Estructurar tus comidas es tu objetivo central.",
            },
            new Fenotipo
            {
                Id = Hedonico, Codigo = "hedonico", Descripcion = "Hedónico / Sensorial", NombreResultado = "Comedor Hedónico", Icono = "👁️",
                UmbralBajo = 11, UmbralMedio = 15, PuntajeMax = 20,
                TextoBajo = "Te regís principalmente por el hambre real para comer y pensás poco en la comida entre momentos de ingesta.",
                TextoMedio = "Comés cuando sentís olores o ves comida sin sentir hambre. Los estímulos sensoriales tienen influencia sobre tus elecciones.",
                TextoAlto = "Pensás en tu próxima comida apenas terminás de comer y no podés evitar comer cuando sentís olores o ves comida que te gusta.",
            },
            new Fenotipo
            {
                Id = Compulsivo, Codigo = "compulsivo", Descripcion = "Compulsivo", NombreResultado = "Comedor Compulsivo", Icono = "⚡",
                UmbralBajo = 3, UmbralMedio = 7, PuntajeMax = 10,
                TextoBajo = "Tendés a comer en tiempos prudentes que facilitan la digestión.",
                TextoMedio = "Cuando tenés hambre, no lográs controlar del todo comer rápido y en mayor cantidad.",
                TextoAlto = "Comés excesivamente rápido en todas las comidas y en cantidades abusivas sin darte cuenta.",
            },
            new Fenotipo
            {
                Id = Emocional, Codigo = "emocional", Descripcion = "Emocional / Picoteador", NombreResultado = "Emocional / Picoteador", Icono = "🎭",
                UmbralBajo = 8, UmbralMedio = 13, PuntajeMax = 20,
                TextoBajo = "Tenés períodos en que reconocés necesitar colaciones por ansiedad, pero que desaparecen con el tiempo.",
                TextoMedio = "Reconocés que en ocasiones comés por ansiedad y realizás pequeñas ingestas más frecuentes durante el día.",
                TextoAlto = "Comés para compensar angustia, aburrimiento, miedo o cansancio. Siempre encontrás una excusa para comer por emociones, incluyendo colaciones de noche.",
            },
            new Fenotipo
            {
                Id = Hiperfagico, Codigo = "hiperfagico", Descripcion = "Hiperfágico", NombreResultado = "Hiperfágico", Icono = "🍔",
                UmbralBajo = 5, UmbralMedio = 9, PuntajeMax = 15,
                TextoBajo = "Solés mantener las porciones de alimentos de preferencia en gran parte de tus comidas.",
                TextoMedio = "En ocasiones especiales o festivas solés aumentar la porción y repetir.",
                TextoAlto = "Generalmente consumís doble ración y cantidades excesivas de alimentos en las comidas.",
            });

        var preguntas = new (int FenotipoId, string Texto, bool Invertida)[]
        {
            (Hiperfagico, "Como hasta sentirme muy lleno/a.", false),
            (Emocional, "Calmo mis emociones con comida.", false),
            (Hiperfagico, "Pido más comida cuando termino mi plato.", false),
            (Emocional, "Tengo la costumbre de picotear (realizar pequeñas ingestas entre las comidas principales sin medir la cantidad).", false),
            (Hedonico, "Cuando empiezo a comer algo que me gusta mucho, me cuesta detenerme.", false),
            (Hiperfagico, "Suelo comer más de un plato en las comidas principales.", false),
            (Emocional, "Picoteo entre comidas por ansiedad, aburrimiento, soledad, miedo, enojo, tristeza y/o cansancio.", false),
            (Hedonico, "Me siento tentado/a de comer cuando veo o huelo comida que me gusta, o cuando paso frente a un kiosco, panadería o fast food.", false),
            (Desorganizado, "Desayuno todos los días.", true),
            (Emocional, "Como en los momentos en que estoy aburrido/a, ansioso/a, nervioso/a, triste, cansado/a, enojado/a y/o solo/a.", false),
            (Desorganizado, "Salteo alguna o al menos una de las comidas principales (desayuno, almuerzo, merienda o cena).", false),
            (Hedonico, "Cuando estoy frente a comida que me gusta mucho, aunque no tenga hambre, termino comiéndola.", false),
            (Compulsivo, "Como mucha comida en poco tiempo.", false),
            (Hedonico, "Cuando como algo que me gusta, finalizo toda la porción.", false),
            (Compulsivo, "Cuando como algo que me gusta, lo como muy rápido.", false),
            (Desorganizado, "Paso más de 5 horas en el día sin comer.", false),
        };

        modelBuilder.Entity<Pregunta>().HasData(
            preguntas.Select((p, i) => new Pregunta
            {
                Id = i + 1,
                Orden = i + 1,
                FenotipoId = p.FenotipoId,
                Texto = p.Texto,
                Invertida = p.Invertida,
            }));
    }

    private static void CargarAcciones(ModelBuilder modelBuilder)
    {
        var acciones = new (string Codigo, string Descripcion)[]
        {
            ("mail_bienvenida", "Mail de Bienvenida"),
            ("mail_programa", "Mail programa completo"),
            ("mail_menu", "Mail con Menu"),
            ("consulta_recibida", "Consulta Recibida"),
            ("mail_respuesta", "Mail de Respuesta a Consulta"),
            ("mail_semana1", "Mail Semana 1"),
            ("mail_semana2", "Mail Semana 2"),
            ("mail_semana3", "Mail Semana 3"),
            ("mail_semana4", "Mail Semana 4"),
            ("informe_personalizado", "Informe Personalizado"),
            ("encuentro_agendado", "Encuentro Agendado"),
            ("mail_certificado", "Mail Certificado Participación"),
        };

        modelBuilder.Entity<Accion>().HasData(
            acciones.Select((a, i) => new Accion
            {
                Id = i + 1,
                Orden = i + 1,
                Codigo = a.Codigo,
                Descripcion = a.Descripcion,
            }));
    }

    private static void CargarObjetivos(ModelBuilder modelBuilder)
    {
        var objetivos = new (string Codigo, string Descripcion)[]
        {
            ("mejorar_relacion", "Mejorar mi relación con la comida"),
            ("reducir_ansiedad", "Reducir la ansiedad al comer"),
            ("habitos_saludables", "Incorporar hábitos saludables"),
            ("bajar_peso", "Acompañar un proceso de bajada de peso"),
            ("otro", "Otro"),
        };

        modelBuilder.Entity<Objetivo>().HasData(
            objetivos.Select((o, i) => new Objetivo
            {
                Id = i + 1,
                Orden = i + 1,
                Codigo = o.Codigo,
                Descripcion = o.Descripcion,
            }));
    }

    private static void CargarAdministradores(ModelBuilder modelBuilder)
    {
        // PENDIENTE: los emails son provisorios hasta definir el login del Portal.
        modelBuilder.Entity<Administrador>().HasData(
            new Administrador
            {
                Id = 1, Nombre = "Sofia", NombreCompleto = "Lic. Ana Sofía Alurralde",
                Titulo = "Licenciada en Nutrición", Matricula = "MP 1440/2",
                Email = "sofia@pendiente.local",
            },
            new Administrador
            {
                Id = 2, Nombre = "Marilina", NombreCompleto = "Lic. Marilina Borras",
                Titulo = "Licenciada en Nutrición", Matricula = "MP 1512/2",
                Email = "marilina@pendiente.local",
            });
    }

    private static void CargarConsentimiento(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<TextoConsentimiento>().HasData(new TextoConsentimiento
        {
            Id = 1,
            Version = "1.0",
            Titulo = "Consentimiento Informado · Programa Virtual de Alimentación Consciente",
            VigenteDesde = new DateOnly(2026, 11, 23),
            Contenido = TextoConsentimientoV1,
        });
    }

    // Texto del consentimiento del prototipo test_efca.html: 5 bloques, firmas
    // y el texto de la casilla de aceptación.
    private const string TextoConsentimientoV1 =
        """
        1. Objetivo del programa
        El presente programa tiene como finalidad brindar educación, acompañamiento y estrategias prácticas de alimentación consciente a población adulta sana, promoviendo hábitos alimentarios más equilibrados y una mejor relación con la comida. No reemplaza la atención médica ni nutricional personalizada en caso de enfermedad.

        2. Modalidad
        El programa se desarrollará en formato virtual, autogestionado, mediante materiales digitales enviados por correo electrónico con frecuencia semanal para desarrollarse en un período de 4 semanas. Incluye herramientas de educación alimentaria, recomendaciones nutricionales, recetarios, lista de compras, ejercicios prácticos y técnicas de mindfulness. La participación es voluntaria, pudiendo el/la participante retirarse en cualquier momento sin consecuencias.

        3. Alcances y limitaciones
        Dirigido exclusivamente a personas adultas sanas. No está destinado a personas con enfermedades diagnosticadas (ej. diabetes, enfermedad renal, cáncer, trastornos de la conducta alimentaria, etc.) sin supervisión médica y nutricional específica. El/la profesional a cargo no realiza diagnóstico médico ni indica tratamientos farmacológicos.

        4. Confidencialidad y protección de datos
        Toda la información personal compartida será tratada con confidencialidad y respeto a la privacidad, conforme a la Ley de Protección de Datos Personales N° 25.326 (Argentina) o normativa equivalente en el país de residencia. Los datos recolectados se utilizarán únicamente para fines relacionados con el programa y no serán compartidos con terceros sin consentimiento expreso.

        5. Riesgos y beneficios
        Beneficios: aprendizaje de herramientas para mejorar la relación con la alimentación según tu fenotipo de comportamiento alimentario, mayor conciencia en la elección y registro de los alimentos, con la finalidad de lograr hábitos alimentarios saludables y sostenibles.
        Riesgos: malestar emocional leve al explorar experiencias personales con la comida o frustración ante cambios de hábitos.

        Lic. Alurralde Ana Sofía · Licenciada en Nutrición · MP 1440/2
        Lic. Marilina Borras · Licenciada en Nutrición · MP 1512/2

        He leído y comprendido el consentimiento informado. Declaro ser mayor de 18 años, ser una persona adulta sana y acepto participar de forma voluntaria en el Programa Virtual de Alimentación Consciente. Autorizo el uso de mis datos de manera confidencial y exclusivamente para el desarrollo del programa.
        """;
}
