# HU-10 — Historial de acciones y actividad (solapa Historial)

**Orden de ejecución:** 10 · **Prioridad:** Must · **Depende de:** HU-09
**Fuentes:** Spec 03 (flujo F paso 13, CA-11) · Modelo 2.9 y 2.10 · Prototipo (solapa Historial)

## Historia

**Como** administradora, **quiero** ver todas las acciones hechas con un cliente y quién cambió qué, **para** entender su recorrido completo.

## Criterios de aceptación

- **CA-01** — **Dado** un cliente con historial, **cuando** abro la solapa Historial, **entonces** veo las acciones realizadas ordenadas por fecha descendente con fecha realizada, fecha programada y quién la registró, más la acción pendiente si hay.
- **CA-02** — **Dado** la misma solapa, **cuando** bajo, **entonces** veo la actividad reciente: autor, descripción y fecha y hora.
- **CA-03** — **Dado** una entrada de auditoría, **cuando** intento editarla o borrarla, **entonces** no es posible (solo inserción).

## Notas

- En producción la auditoría no se recorta a 15 entradas (el prototipo sí).

## Definición de terminado

- Cumple todos los criterios de aceptación, validados en el servidor cuando corresponde.
- Los cambios que afectan a un cliente quedan en `RegistroActividad`.
- Probado en escritorio y en celular (360 px).
