# HU-20 — Confirmación de plan e instrucciones de pago manual

**Orden de ejecución:** 20 · **Prioridad:** Must · **Depende de:** HU-18 o HU-19
**Fuentes:** Spec 01 (flujo 6–7, CA-05, notas 2 y 3) · Modelo 4.7

## Historia

**Como** persona que eligió un plan, **quiero** ver cuánto pagar y cómo hacerlo, **para** completar la contratación.

## Criterios de aceptación

- **CA-01** — **Dado** que elegí un plan, **cuando** veo la confirmación, **entonces** aparecen el precio con su moneda (o "Consultar"), las instrucciones de pago (datos bancarios o alias, referencia, a quién enviar el comprobante) y el plazo "24–48 hs hábiles de confirmado el pago".
- **CA-02** — **Dado** un plan sin precio, **cuando** veo la confirmación, **entonces** dice que el equipo me informará el monto.

## Notas

- Los datos bancarios se leen de configuración, no del código.
- **Pendiente:** medio de pago y canal para el comprobante (nota 3 de la spec 01).

## Fuera de alcance

- Confirmación automática del pago.

## Definición de terminado

- Cumple todos los criterios de aceptación, validados en el servidor cuando corresponde.
- Los cambios que afectan a un cliente quedan en `RegistroActividad`.
- Probado en escritorio y en celular (360 px).
