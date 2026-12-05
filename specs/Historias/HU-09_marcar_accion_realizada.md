# HU-09 — Marcar una acción como realizada

**Orden de ejecución:** 9 · **Prioridad:** Must · **Depende de:** HU-08
**Fuentes:** Spec 03 (flujo F, CA-10) · Modelo 2.9 y 4.3

## Historia

**Como** administradora, **quiero** registrar que hice la acción programada, **para** que quede como última acción y pueda programar la siguiente.

## Criterios de aceptación

- **CA-01** — **Dado** un cliente con "Mail Semana 1" programado para el 20/09, **cuando** uso "✓ Marcar como realizada" con fecha 21/09 y guardo, **entonces** la acción pasa a Última acción (21/09), la próxima queda vacía y el historial conserva "programada para 20/09".
- **CA-02** — **Dado** que no indico fecha, **cuando** marco como realizada, **entonces** se usa la fecha del día.
- **CA-03** — **Dado** un cliente sin acción programada, **cuando** abro la edición, **entonces** el botón no aparece.
- **CA-04** — **Dado** una acción que hice sin haberla programado, **cuando** la registro como última acción, **entonces** se guarda con fecha realizada y sin fecha programada.
- **CA-05** — **Dado** cualquier acción realizada, **cuando** se guarda, **entonces** la auditoría registra "Acción realizada: <acción> (fecha)".

## Definición de terminado

- Cumple todos los criterios de aceptación, validados en el servidor cuando corresponde.
- Los cambios que afectan a un cliente quedan en `RegistroActividad`.
- Probado en escritorio y en celular (360 px).
