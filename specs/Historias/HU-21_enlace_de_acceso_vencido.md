# HU-21 — Enlace de acceso inválido o vencido

**Orden de ejecución:** 21 · **Prioridad:** Should · **Depende de:** HU-17
**Fuentes:** Spec 01 (edge "Enlace inválido o vencido", CA-11, nota 9) · Modelo 2.1 (`TokenAcceso`, `TokenVenceEn`), nota 23

## Historia

**Como** persona interesada, **quiero** poder continuar aunque mi enlace haya vencido, **para** no tener que hacer todo de nuevo.

## Criterios de aceptación

- **CA-01** — **Dado** un enlace con token vencido o inexistente, **cuando** lo abro, **entonces** veo un aviso, no veo datos de ninguna persona y puedo ingresar mi correo para continuar o volver al test.
- **CA-02** — **Dado** que ingreso un correo existente, **cuando** continúo, **entonces** se renueva mi token y llego a la elección de plan.

## Notas

- **Pendiente:** plazo de vencimiento (se sugiere 7 días, configurable).
- Al pedir el correo no se revela si existe o no (evitar enumeración de correos).

## Definición de terminado

- Cumple todos los criterios de aceptación, validados en el servidor cuando corresponde.
- Los cambios que afectan a un cliente quedan en `RegistroActividad`.
- Probado en escritorio y en celular (360 px).
