# HU-16 — Cálculo y pantalla de resultado del fenotipo

**Orden de ejecución:** 16 · **Prioridad:** Must · **Depende de:** HU-15
**Fuentes:** Spec 02 (reglas de cálculo, CA-05 a CA-07) · Modelo 2.7, 4.5

## Historia

**Como** persona interesada, **quiero** ver mi fenotipo predominante, su nivel y mis puntajes, **para** entender mi patrón alimentario.

## Criterios de aceptación

- **CA-01** — **Dado** que respondí todo "Siempre", **cuando** se calcula, **entonces** Desorganizado suma 11 (la pregunta 9 se invierte: 6 − 5 = 1).
- **CA-02** — **Dado** Hedónico con 16 sobre 20, **cuando** se asigna nivel, **entonces** es alto (supera el umbral medio de 15).
- **CA-03** — **Dado** dos fenotipos con la misma proporción máxima, **cuando** se elige el predominante, **entonces** gana el primero en el orden Desorganizado, Hedónico, Compulsivo, Emocional, Hiperfágico.
- **CA-04** — **Dado** el resultado calculado, **cuando** se muestra, **entonces** veo nombre e ícono del fenotipo, nivel, descripción del nivel, las 5 barras con puntaje y la aclaración de que el programa llega después de confirmar el pago.

## Notas

- El cálculo se hace (o se revalida) en el servidor con los umbrales de `Fenotipo`.
- Corregir el texto "VIP" y la tarjeta "Tu programa está en camino" del prototipo.

## Definición de terminado

- Cumple todos los criterios de aceptación, validados en el servidor cuando corresponde.
- Los cambios que afectan a un cliente quedan en `RegistroActividad`.
- Probado en escritorio y en celular (360 px).
