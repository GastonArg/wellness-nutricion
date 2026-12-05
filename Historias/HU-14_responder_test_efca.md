# HU-14 — Responder el test EFCA

**Orden de ejecución:** 14 · **Prioridad:** Must · **Depende de:** HU-01
**Fuentes:** Spec 02 (flujo 1–2, CA-01, CA-03) · Modelo 2.12 · Prototipo `test_efca.html`

## Historia

**Como** persona interesada, **quiero** responder las 16 preguntas viendo mi avance, **para** conocer mi fenotipo alimentario.

## Criterios de aceptación

- **CA-01** — **Dado** que abro el test, **cuando** se carga, **entonces** veo la introducción (16 preguntas, 3 a 5 minutos) y las preguntas del catálogo con la escala Nunca a Siempre.
- **CA-02** — **Dado** el test abierto, **cuando** respondo la pregunta 1, **entonces** el progreso muestra "1 / 16" y la tarjeta queda marcada como respondida.
- **CA-03** — **Dado** 15 de 16 preguntas respondidas, **cuando** intento enviar, **entonces** veo qué pregunta falta, la pantalla me lleva a ella y no se guarda nada.

## Notas

- Las preguntas salen de `Pregunta` (no constantes).

## Fuera de alcance

- Guardado parcial: si recargo, pierdo lo respondido.

## Definición de terminado

- Cumple todos los criterios de aceptación, validados en el servidor cuando corresponde.
- Los cambios que afectan a un cliente quedan en `RegistroActividad`.
- Probado en escritorio y en celular (360 px).
