// Textos de la landing (prototipo v3, enfoque reeducación).

// Las del menú; el id es el ancla.
export const SECCIONES = [
  {
    id: 'quienes',
    titulo: 'Para quién',
  },
  {
    id: 'test',
    titulo: 'Test EFCA',
  },
  {
    id: 'fenotipos',
    titulo: 'Fenotipos',
  },
  {
    id: 'material',
    titulo: 'Material',
  },
  {
    id: 'equipo',
    titulo: 'Equipo',
  },
  {
    id: 'precios',
    titulo: 'Precios',
  },
  {
    id: 'faq',
    titulo: 'Preguntas',
  },
]

export const SITUACIONES = [
  {
    icono: '🍫',
    titulo: 'Picoteo constante',
    texto:
      'Comés entre comidas aunque no tenés hambre real, especialmente cuando estás ansiosa/o, aburrida/o o estresada/o.',
  },
  {
    icono: '⏰',
    titulo: 'Desorganización alimentaria',
    texto: 'Saltás comidas, pasás horas sin comer y después comés de más o cualquier cosa.',
  },
  {
    icono: '🧠',
    titulo: 'Comer emocional',
    texto:
      'La comida es tu refugio ante el estrés, la tristeza o el aburrimiento y después sentís culpa.',
  },
  {
    icono: '👁️',
    titulo: 'Hambre visual o compulsiva',
    texto: 'No podés resistir comer cuando ves o huele algo rico, aunque acabés de comer.',
  },
  {
    icono: '🌱',
    titulo: 'Querés reeducar tus hábitos, no hacer otra dieta',
    texto:
      'Buscás un cambio de fondo y sostenible, no una dieta más que abandonarás en dos semanas.',
  },
]

export const PASOS = [
  {
    icono: '📋',
    titulo: 'Hacés el test EFCA',
    texto:
      'Respondés la encuesta de fenotipo de comportamiento alimentario. Tarda entre 3 y 5 minutos. Es gratuito.',
  },
  {
    icono: '💳',
    titulo: 'Elegís tu plan',
    texto:
      'Seleccionás el plan que mejor te acompaña (Esencial, Completo o Premium) y confirmás el pago.',
  },
  {
    icono: '🔍',
    titulo: 'Identificamos tu perfil',
    texto:
      'Procesamos tu fenotipo predominante: emocional, hedónico, compulsivo, desorganizado o hiperfágico.',
  },
  {
    icono: '✉️',
    titulo: 'Recibís tu programa',
    texto:
      'En 24–48 hs hábiles recibís el programa completo de reeducación alimentaria de 4 semanas, diseñado para tu fenotipo.',
  },
]

export const FENOTIPOS = [
  {
    icono: '🎭',
    titulo: 'Emocional / Picoteador',
    texto:
      'Come para aliviar emociones negativas o realiza ingestas pequeñas y frecuentes entre comidas principales.',
  },
  {
    icono: '🍔',
    titulo: 'Hiperfágico',
    texto: 'Consume porciones excesivas o más de una porción en una sola comida con frecuencia.',
  },
  {
    icono: '👁️',
    titulo: 'Comedor Hedónico',
    texto:
      'El deseo de comer se desencadena por estímulos visuales, olfativos o cognitivos, no por hambre real.',
  },
  {
    icono: '⏳',
    titulo: 'Desorganizado',
    texto:
      'Saltea comidas principales o pasa períodos de más de 5 horas sin comer de forma habitual.',
  },
  {
    icono: '⚡',
    titulo: 'Comedor Compulsivo',
    texto:
      'Ingiere rápido y en exceso en cortos períodos de tiempo, sin darse cuenta de la cantidad consumida.',
  },
]

export const MATERIALES = [
  {
    icono: '📖',
    titulo: 'Características de tu perfil',
    texto:
      'Descripción detallada de tu fenotipo, objetivos específicos y qué aspectos trabajarás en las 4 semanas.',
  },
  {
    icono: '🗓️',
    titulo: 'Menús y plan alimentario',
    texto:
      'Ejemplos de menú semanal y plan de 15 días con colaciones, adaptado a las recomendaciones de tu perfil.',
  },
  {
    icono: '🛒',
    titulo: 'Lista de compras saludable',
    texto:
      'Guía completa de alimentos recomendados: frutas, verduras, proteínas, legumbres, grasas saludables y snacks.',
  },
  {
    icono: '📊',
    titulo: 'Escalas y registros',
    texto:
      'Escala de hambre, planilla EHVA diaria y registro de hambre física vs. emocional para completar semana a semana.',
  },
  {
    icono: '🧘',
    titulo: 'Técnicas de Mindful Eating',
    texto:
      'Herramientas de alimentación consciente adaptadas a tu fenotipo: respiración, técnica EHVA, escaneo corporal y más.',
  },
  {
    icono: '🏆',
    titulo: 'Evaluación y certificado',
    texto:
      'Test inicial y final para medir tu progreso, informe de cierre personalizado y certificado de participación.',
  },
]

export const EQUIPO = [
  {
    nombre: 'Lic. Sofía Alurralde',
    matricula: 'MP 1440/2 · Licenciada en Nutrición',
    texto:
      'Alta trayectoria en el tratamiento nutricional de personas con sobrepeso y obesidad. Especialista en reeducación alimentaria e intervención conductual según fenotipo.',
  },
  {
    nombre: 'Lic. Marilina Borras',
    matricula: 'MP 1512/2 · Licenciada en Nutrición',
    texto:
      'Alta trayectoria en el tratamiento de trastornos alimentarios y reeducación alimentaria. Especialista en alimentación consciente y abordaje desde el fenotipo conductual.',
  },
]

// Provisorio: con HU-13 los planes, precios y prestaciones salen del catálogo.
export const PLANES = [
  {
    codigo: 'esencial',
    nombre: 'Esencial',
    subtitulo: 'Solo Materiales',
    leyenda: 'pago único · acceso de por vida al material',
    destacado: false,
    prestaciones: [
      'Test EFCA + identificación de fenotipo',
      'Programa de reeducación alimentaria (4 semanas) por mail',
      'Menús y plan de 15 días personalizado',
      'Lista de compras saludable',
      'Escalas y registros en PDF',
      'Técnicas de Mindful Eating',
      'Test inicial y final de hábitos',
    ],
  },
  {
    codigo: 'completo',
    nombre: 'Completo',
    subtitulo: 'Con Acompañamiento',
    leyenda: 'pago único · 4 semanas de acompañamiento',
    destacado: true,
    prestaciones: [
      'Todo lo del plan Esencial',
      'Consultas por mail semana a semana durante las 4 semanas',
      'Adaptaciones del plan según tu fenotipo',
      'Informe y devolución de cierre personalizado',
    ],
  },
  {
    codigo: 'premium',
    nombre: 'Premium',
    subtitulo: 'Experiencia Grupal',
    leyenda: 'pago único · máximo acompañamiento y experiencia grupal virtual',
    destacado: false,
    prestaciones: [
      'Todo lo del plan Completo',
      'Consultas por mail personalizadas durante las 4 semanas',
      'Plan alimentario adaptado a tu rutina',
      'Experiencia grupal virtual: 1 encuentro con los profesionales y la comunidad',
      'Certificado de participación',
    ],
  },
]

export const PREGUNTAS = [
  {
    titulo: '¿Qué es el test EFCA y por qué es el punto de partida?',
    texto:
      'La EFCA (Escala de Fenotipo de Comportamiento Alimentario) es una herramienta validada que categoriza tu conducta alimentaria en 5 perfiles. Reeducar un hábito requiere primero entenderlo: al identificar tu fenotipo dominante, el programa que recibís por mail reeduca específicamente tus patrones, no los de "todos por igual".',
  },
  {
    titulo: '¿Cuándo recibo el programa después de hacer el test?',
    texto:
      'El test EFCA es completamente gratuito. Una vez que lo completás, podés elegir tu plan de acompañamiento (Esencial, Completo o Premium) y confirmar el pago. Dentro de las 24 a 48 horas hábiles de confirmado el pago, recibís el programa completo de 4 semanas personalizado según tu fenotipo.',
  },
  {
    titulo: '¿El test es gratuito para todos?',
    texto:
      'Sí. El test EFCA es completamente gratuito y podés hacerlo sin ningún compromiso de compra. Conocer tu fenotipo es el primer paso. Para recibir el programa personalizado de 4 semanas necesitás elegir un plan y confirmar el pago. Podés hacer el test primero y decidir después.',
  },
  {
    titulo: '¿El programa sirve si no tengo sobrepeso?',
    texto:
      '¡Absolutamente! El programa está dirigido a personas adultas sanas que quieren mejorar su relación con la comida, reducir el picoteo, manejar la ansiedad al comer e incorporar hábitos saludables sostenibles. No es un programa de adelgazamiento.',
  },
  {
    titulo: '¿Hay dietas o restricciones en el programa?',
    texto:
      'No. Esto no es una dieta, es un proceso de reeducación alimentaria: se basa en sumar y transformar hábitos, no en restringir. Trabajamos desde la alimentación consciente: más conciencia, más placer, más autonomía. Sin listas de alimentos prohibidos ni planes rígidos.',
  },
  {
    titulo: '¿El programa reemplaza la consulta nutricional individual?',
    texto:
      'No. Este programa complementa pero no reemplaza el tratamiento nutricional individualizado ni la consulta médica. Está dirigido a adultos sanos. Si tenés una condición médica o un trastorno alimentario diagnosticado, consultá con tu profesional antes de comenzar.',
  },
]
