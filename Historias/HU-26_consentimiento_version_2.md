# HU-26 — Ajuste: nueva versión del consentimiento informado (v2.0)

**Orden de ejecución:** 26 · **Prioridad:** Must · **Depende de:** HU-01, HU-15
**Fuentes:** Prototipo `test_efca.html` (16/12) · Modelo 2.14 y 2.17

## Historia

**Como** administradora, **quiero** que el consentimiento mencione el programa Fenonutrición y que quede registrado qué versión aceptó cada persona, **para** tener respaldo legal correcto de cada aceptación.

## Criterios de aceptación

- **CA-01** — **Dado** la versión 1.0 activa ("Programa Virtual de Alimentación Consciente"), **cuando** se carga la versión 2.0, **entonces** la 2.0 queda activa con `VigenteDesde` del día de publicación y la 1.0 queda inactiva (una sola versión activa a la vez).
- **CA-02** — **Dado** la versión 2.0 activa, **cuando** abro el consentimiento en el test, **entonces** el subtítulo dice "Programa Fenonutrición · Reeducación Alimentaria Nutricional según tu Fenotipo · Lectura requerida antes de continuar".
- **CA-03** — **Dado** el bloque 1 "Objetivo del programa", **cuando** lo leo, **entonces** dice "El presente programa (Fenonutrición) tiene como finalidad brindar educación, acompañamiento y estrategias prácticas de reeducación alimentaria nutricional según el fenotipo de comportamiento alimentario a población adulta sana…" y conserva en negrita "No reemplaza la atención médica ni nutricional personalizada en caso de enfermedad.".
- **CA-04** — **Dado** la casilla de aceptación, **cuando** la leo, **entonces** dice "…acepto participar de forma voluntaria en el programa Fenonutrición de reeducación alimentaria nutricional según mi fenotipo…".
- **CA-05** — **Dado** una persona que aceptó la 1.0, **cuando** se publica la 2.0, **entonces** su `Consentimiento` sigue apuntando a la 1.0 (no se modifica).
- **CA-06** — **Dado** una persona que completa el test después del cambio, **cuando** acepta, **entonces** su `Consentimiento` apunta a la 2.0.

## Notas

- Los bloques 2 a 5 y las firmas no cambiaron, pero se guardan completos en la versión 2.0 (`TextoConsentimiento.Contenido` es el texto entero).
- El texto legal no se cambia editando la versión vigente: siempre se crea una versión nueva.
- Actualizar en el modelo la descripción de `TextoConsentimiento`, que todavía menciona "Programa Virtual de Alimentación Consciente".

## Fuera de alcance

- Pedir una nueva aceptación a quienes aceptaron la 1.0 (no se pide salvo indicación legal).

## Definición de terminado

- Cumple todos los criterios de aceptación, validados en el servidor cuando corresponde.
- Los cambios que afectan a un cliente quedan en `RegistroActividad`.
- Probado en escritorio y en celular (360 px).
