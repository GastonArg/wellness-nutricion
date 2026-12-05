# HU-17 — Registro o vinculación del cliente al completar el test

**Orden de ejecución:** 17 · **Prioridad:** Must · **Depende de:** HU-16
**Fuentes:** Spec 02 (flujo 6, CA-08 a CA-12) · Modelo 4.6, nota 2, 22 y 23

## Historia

**Como** administradora, **quiero** que cada persona que completa el test quede guardada con su resultado y consentimiento, **para** poder contactarla y acompañarla.

## Criterios de aceptación

- **CA-01** — **Dado** un correo nuevo, **cuando** la persona completa el test, **entonces** se crean en una sola transacción el `Cliente` (Inscripto, sin pago, `Origen = test_efca`), el `TestEfca`, el `Consentimiento` con la versión vigente y 5 `ResultadoFenotipo`; no se guardan las 16 respuestas.
- **CA-02** — **Dado** un correo que ya existe, **cuando** la persona completa el test con otro teléfono, **entonces** no se duplica el cliente: se actualizan nombre y teléfono, el fenotipo pasa al del nuevo test, estado, plan y pago no cambian, y la auditoría registra "Teléfono: anterior → nuevo".
- **CA-03** — **Dado** el guardado exitoso, **cuando** termina, **entonces** se genera o renueva `TokenAcceso` con su vencimiento; si el cliente es nuevo, la auditoría registra "Persona agregada desde el test EFCA".
- **CA-04** — **Dado** una falla al guardar, **cuando** se muestra el error, **entonces** conservo mis respuestas y puedo reintentar; no se muestra un resultado no guardado.
- **CA-05** — **Dado** que ya envié, **cuando** hago doble clic o recargo, **entonces** no se crean registros duplicados.

## Notas

- Desde el punto de vista del usuario final, esta historia es invisible: es lo que hace que el test "sirva" para el equipo.

## Fuera de alcance

- Envío automático del resultado por correo.

## Definición de terminado

- Cumple todos los criterios de aceptación, validados en el servidor cuando corresponde.
- Los cambios que afectan a un cliente quedan en `RegistroActividad`.
- Probado en escritorio y en celular (360 px).
