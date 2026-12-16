# HU-27 — Ajuste: indicar cómo informar el comprobante de pago

**Orden de ejecución:** 27 · **Prioridad:** Must · **Depende de:** HU-20, HU-24
**Fuentes:** Prototipo `fenonutricion_landing.html` (16/12) (sección Material incluido) · Spec 01 nota 3

## Historia

**Como** persona que eligió un plan, **quiero** saber cómo y a quién informar el comprobante después de pagar, **para** que confirmen mi pago y me envíen el programa.

## Criterios de aceptación

- **CA-01** — **Dado** que elegí un plan, **cuando** veo las instrucciones de pago, **entonces** aparece un paso explícito "Informá tu comprobante" con el canal definido (correo o WhatsApp del equipo) y qué datos incluir (nombre, correo usado en el test y plan).
- **CA-02** — **Dado** las instrucciones, **cuando** las leo, **entonces** queda claro que el programa llega en 24–48 hs hábiles **después** de que el equipo confirme el pago.
- **CA-03** — **Dado** que la administradora recibe el comprobante por ese canal, **cuando** lo verifica, **entonces** registra el pago en el Portal como en la HU-06 (sin guardar el comprobante).

## Notas

- **Decisión abierta:** canal para el comprobante (correo, WhatsApp o un formulario de carga). Si se elige un formulario de carga, es una funcionalidad nueva: el modelo V5.0 no guarda comprobantes (se eliminó `Pago`).
- El canal y los datos de contacto salen de configuración, igual que los datos bancarios.

## Fuera de alcance

- Carga del comprobante como archivo en el sistema (salvo que se decida lo contrario).

## Definición de terminado

- Cumple todos los criterios de aceptación, validados en el servidor cuando corresponde.
- Los cambios que afectan a un cliente quedan en `RegistroActividad`.
- Probado en escritorio y en celular (360 px).
