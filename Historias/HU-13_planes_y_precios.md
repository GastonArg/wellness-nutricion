# HU-13 — Planes y precios desde el catálogo

**Orden de ejecución:** 13 · **Prioridad:** Must · **Depende de:** HU-01, HU-12
**Fuentes:** Spec 01 (CA-02, edge "Precio no definido") · Modelo 2.2 a 2.4 y 3

## Historia

**Como** persona interesada, **quiero** ver qué incluye cada plan y cuánto cuesta, **para** elegir el que me conviene.

## Criterios de aceptación

- **CA-01** — **Dado** planes activos en el catálogo, **cuando** veo "Planes y precios", **entonces** aparecen solo los activos, ordenados, con subtítulo, precio con moneda, leyenda y prestaciones activas.
- **CA-02** — **Dado** el plan Completo marcado como destacado, **cuando** veo la sección, **entonces** muestra la insignia "Más elegido".
- **CA-03** — **Dado** un plan sin precio cargado, **cuando** veo su tarjeta, **entonces** dice "Consultar".
- **CA-04** — **Dado** un plan inactivo, **cuando** veo la sección, **entonces** no aparece.

## Notas

- Nada hardcodeado: todo sale de `Plan`, `PlanDetallePlan` y `DetallePlan`.
- Precios definitivos pendientes (`XX.XXX` en el prototipo).

## Definición de terminado

- Cumple todos los criterios de aceptación, validados en el servidor cuando corresponde.
- Los cambios que afectan a un cliente quedan en `RegistroActividad`.
- Probado en escritorio y en celular (360 px).
