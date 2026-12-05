# HU-22 — Identificar en el Portal a los clientes nuevos desde la web

**Orden de ejecución:** 22 · **Prioridad:** Should · **Depende de:** HU-03, HU-17
**Fuentes:** Spec 03 (flujo D, CA-02, nota 11)

## Historia

**Como** administradora, **quiero** ver destacados a los clientes que llegaron solos por la web y todavía no revisé, **para** contactarlos rápido.

## Criterios de aceptación

- **CA-01** — **Dado** que una persona completó el test, **cuando** abro la grilla, **entonces** la veo como Inscripta, con su fenotipo y la etiqueta "Nuevo desde la web".
- **CA-02** — **Dado** un cliente con la etiqueta, **cuando** lo abro y guardo, o lo marco como revisado, **entonces** la etiqueta desaparece.

## Notas

- **Decisión abierta:** el modelo no tiene un campo para "revisado". Opciones: agregar `Cliente.RevisadoEn` o derivarlo (`Origen = test_efca` y ninguna entrada de auditoría hecha por una administradora).
- Los que eligieron plan sin test entran con `Origen = manual` y no se distinguen por ese campo.

## Definición de terminado

- Cumple todos los criterios de aceptación, validados en el servidor cuando corresponde.
- Los cambios que afectan a un cliente quedan en `RegistroActividad`.
- Probado en escritorio y en celular (360 px).
