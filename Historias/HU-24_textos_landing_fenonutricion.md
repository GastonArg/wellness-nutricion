# HU-24 — Ajuste: textos de la landing (hero y material incluido)

**Orden de ejecución:** 24 · **Prioridad:** Must · **Depende de:** HU-12
**Fuentes:** Prototipo `fenonutricion_landing.html` (16/12)

## Historia

**Como** persona interesada, **quiero** leer una descripción del programa y del proceso de contratación que coincida con lo que realmente pasa, **para** saber qué tengo que hacer para recibir el programa.

## Criterios de aceptación

- **CA-01** — **Dado** el hero, **cuando** lo leo, **entonces** el texto dice "No es una dieta más. Es un programa de reeducación alimentaria nutricional según tu fenotipo de comportamiento alimentario, con técnicas de mindfulness.".
- **CA-02** — **Dado** la sección "Material incluido", **cuando** la leo, **entonces** dice "Una vez identificado tu perfil, elegís tu plan, realizás el pago e informás el comprobante. Con el pago confirmado, recibís por mail el programa completo de reeducación alimentaria de 4 semanas con todo el material personalizado.".
- **CA-03** — **Dado** la landing completa, **cuando** la recorro, **entonces** ningún texto dice que el programa llega antes de confirmar el pago.

## Notas

- El nuevo texto de "Material incluido" agrega un paso: **informar el comprobante**. Ver HU-27.

## Definición de terminado

- Cumple todos los criterios de aceptación, validados en el servidor cuando corresponde.
- Los cambios que afectan a un cliente quedan en `RegistroActividad`.
- Probado en escritorio y en celular (360 px).
