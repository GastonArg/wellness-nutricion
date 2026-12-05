# HU-07 — Cambio de estado del cliente con reglas

**Orden de ejecución:** 7 · **Prioridad:** Must · **Depende de:** HU-06
**Fuentes:** Spec 03 (flujos E y G, reglas, CA-07, CA-09) · Modelo 2.5, 2.6, 3 (TransicionEstado) y 4.2

## Historia

**Como** administradora, **quiero** cambiar el estado de un cliente siguiendo el flujo del programa, **para** reflejar en qué etapa está y no activar a nadie sin pago.

## Criterios de aceptación

- **CA-01** — **Dado** un cliente Inscripto sin pago, **cuando** intento pasarlo a Activo, **entonces** se bloquea con "Para pasar a Activo primero marcá Pago recibido".
- **CA-02** — **Dado** un cliente Inscripto con pago, **cuando** lo paso a Activo, **entonces** se guarda y la auditoría registra "Cambió estado: Inscripto → Activo (Pago confirmado)".
- **CA-03** — **Dado** un cliente Activo, **cuando** lo paso a Pausado y luego a Activo, **entonces** ambos cambios se guardan con sus eventos.
- **CA-04** — **Dado** un cliente Finalizado, **cuando** intento volver a Activo, **entonces** se me pide confirmación por ser una excepción; si confirmo se guarda y se audita, si cancelo no cambia nada.
- **CA-05** — **Dado** un cliente Inscripto, **cuando** lo paso a Finalizado, **entonces** se me pide confirmación (baja sin pago) y queda auditado.
- **CA-06** — **Dado** el Portal abierto, **cuando** elijo "Ver flujo de estados", **entonces** veo las transiciones y el evento de cada una.

## Notas

- Las reglas se validan en el servidor, no solo en pantalla.
- Falta `Cliente.FechaInicioPrograma` (nota 14 del modelo) para controlar las 4 semanas; hoy el paso a Finalizado es manual.

## Fuera de alcance

- Cambios de estado automáticos por fecha.

## Definición de terminado

- Cumple todos los criterios de aceptación, validados en el servidor cuando corresponde.
- Los cambios que afectan a un cliente quedan en `RegistroActividad`.
- Probado en escritorio y en celular (360 px).
