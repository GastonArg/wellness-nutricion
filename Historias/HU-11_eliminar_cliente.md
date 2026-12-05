# HU-11 — Eliminar cliente

**Orden de ejecución:** 11 · **Prioridad:** Should · **Depende de:** HU-05
**Fuentes:** Spec 03 (CA-14, nota 6) · Modelo nota 8

## Historia

**Como** administradora, **quiero** eliminar a un cliente cargado por error, **para** mantener la lista limpia.

## Criterios de aceptación

- **CA-01** — **Dado** un cliente, **cuando** elijo Eliminar y confirmo, **entonces** deja de aparecer en la grilla.
- **CA-02** — **Dado** el diálogo de confirmación, **cuando** cancelo, **entonces** no cambia nada.

## Notas

- **Decisión abierta:** baja física o lógica. Se recomienda lógica por el consentimiento y la auditoría; requiere un campo nuevo (ej. `EliminadoEn`) que el modelo todavía no tiene.

## Definición de terminado

- Cumple todos los criterios de aceptación, validados en el servidor cuando corresponde.
- Los cambios que afectan a un cliente quedan en `RegistroActividad`.
- Probado en escritorio y en celular (360 px).
