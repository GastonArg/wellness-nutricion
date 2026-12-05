# HU-18 — Elegir plan después del test

**Orden de ejecución:** 18 · **Prioridad:** Must · **Depende de:** HU-13, HU-17
**Fuentes:** Spec 01 (flujo 3–5, CA-04, CA-10) · Modelo 4.7

## Historia

**Como** persona que hizo el test, **quiero** elegir un plan desde mi resultado, **para** avanzar con la contratación.

## Criterios de aceptación

- **CA-01** — **Dado** mi resultado en pantalla, **cuando** hago clic en "Ver planes y confirmar pago", **entonces** llego a la elección de plan identificada por mi `TokenAcceso`, sin volver a cargar datos.
- **CA-02** — **Dado** que todavía no pagué, **cuando** elijo Completo, **entonces** `Cliente.PlanId` queda en Completo y la auditoría registra "Plan: Sin definir → Completo".
- **CA-03** — **Dado** que ya había elegido otro plan y no pagué, **cuando** elijo uno distinto, **entonces** se reemplaza y queda en la auditoría.
- **CA-04** — **Dado** que mi pago ya fue registrado, **cuando** intento cambiar de plan, **entonces** no cambia y se me indica que lo gestione con el equipo.

## Fuera de alcance

- Pago en línea.

## Definición de terminado

- Cumple todos los criterios de aceptación, validados en el servidor cuando corresponde.
- Los cambios que afectan a un cliente quedan en `RegistroActividad`.
- Probado en escritorio y en celular (360 px).
