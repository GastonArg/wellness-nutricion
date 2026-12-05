# HU-06 — Registro manual de pago

**Orden de ejecución:** 6 · **Prioridad:** Must · **Depende de:** HU-05
**Fuentes:** Spec 03 (flujo E, CA-08) · Modelo 2.1 (`PagoRecibido`, `FechaPago`) y nota 3

## Historia

**Como** administradora, **quiero** marcar que un cliente pagó y en qué fecha, **para** habilitar el inicio de su programa.

## Criterios de aceptación

- **CA-01** — **Dado** un cliente sin pago, **cuando** marco "Pago recibido" sin indicar fecha y guardo, **entonces** queda `PagoRecibido = true` con la fecha del día, la grilla muestra "Pago realizado" y la auditoría registra "Marcó: Pago recibido (fecha)".
- **CA-02** — **Dado** un cliente con pago, **cuando** desmarco "Pago recibido" y guardo, **entonces** se borra la fecha de pago, el estado visible pasa a "Pago pendiente" y queda en la auditoría.
- **CA-03** — **Dado** un cliente Activo, **cuando** desmarco el pago, **entonces** se me advierte antes de guardar que quedará con "Pago pendiente".

## Notas

- No se guardan monto, comprobante ni medio de pago (tabla `Pago` eliminada en V5.0).
- Al confirmar el pago, el equipo programa `mail_programa` (HU-08).

## Fuera de alcance

- Pasarela de pago, conciliación, cuotas.

## Definición de terminado

- Cumple todos los criterios de aceptación, validados en el servidor cuando corresponde.
- Los cambios que afectan a un cliente quedan en `RegistroActividad`.
- Probado en escritorio y en celular (360 px).
