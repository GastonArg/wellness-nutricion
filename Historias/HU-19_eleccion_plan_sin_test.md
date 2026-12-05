# HU-19 — Elegir plan sin haber hecho el test

**Orden de ejecución:** 19 · **Prioridad:** Should · **Depende de:** HU-13
**Fuentes:** Spec 01 (edge "Entra a elegir plan sin test", CA-06, CA-07, CA-10) · Modelo 4.7, nota 2

## Historia

**Como** persona interesada, **quiero** elegir un plan directamente desde la landing, **para** contratar sin pasar por el test.

## Criterios de aceptación

- **CA-01** — **Dado** un botón "Elegir Completo" de la landing, **cuando** hago clic, **entonces** llego a la elección con Completo preseleccionado (`?plan=completo`) y se me piden nombre, correo y teléfono (en dos campos, código de área y número, como en HU-15).
- **CA-02** — **Dado** un correo nuevo y datos válidos, **cuando** confirmo, **entonces** se crea un cliente Inscripto con `Origen = manual`, el plan elegido, su `TokenAcceso` y la auditoría "Persona agregada desde la web (elección de plan)", y se me invita a hacer el test.
- **CA-03** — **Dado** un correo que ya existe y un cliente sin pago, **cuando** confirmo, **entonces** se vincula al existente, se actualizan nombre y teléfono y el plan pasa a ser el elegido.
- **CA-04** — **Dado** datos de contacto incompletos o un correo inválido, **cuando** intento continuar, **entonces** veo el error y no se crea nada.

## Definición de terminado

- Cumple todos los criterios de aceptación, validados en el servidor cuando corresponde.
- Los cambios que afectan a un cliente quedan en `RegistroActividad`.
- Probado en escritorio y en celular (360 px).
