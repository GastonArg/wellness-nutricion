# HU-15 — Datos de contacto y consentimiento informado

**Orden de ejecución:** 15 · **Prioridad:** Must · **Depende de:** HU-14
**Fuentes:** Spec 02 (flujo 3–5, CA-02, CA-04, edge de fecha) · Modelo 2.1, 2.14, 2.16, 2.17

## Historia

**Como** persona interesada, **quiero** dejar mis datos y aceptar el consentimiento, **para** recibir mi resultado y que el equipo pueda contactarme.

## Criterios de aceptación

- **CA-01** — **Dado** el formulario de datos, **cuando** completo nombre, correo válido y teléfono, **entonces** puedo continuar (fecha de nacimiento y objetivo son opcionales).
- **CA-02** — **Dado** un correo inválido o el teléfono vacío, **cuando** envío, **entonces** veo el error en ese campo y no se guarda nada.
- **CA-03** — **Dado** el campo de teléfono, **cuando** lo veo, **entonces** tiene el prefijo `+54` fijo y dos campos, "Código de área (sin 0)" y "Número (sin 15)", y en el celular se abre el teclado numérico.
- **CA-04** — **Dado** que escribo `0342` y `15 899-9567`, **cuando** envío, **entonces** se limpia el 0, el 15, los espacios y guiones, se acepta y se guarda como `+5493428999567`.
- **CA-05** — **Dado** un código de área + número que no suman 10 dígitos, **cuando** envío, **entonces** veo "Revisá el código de área y el número (sin 0 ni 15)" y no se guarda.
- **CA-06** — **Dado** una fecha de nacimiento futura o de alguien menor de 18, **cuando** la ingreso, **entonces** se rechaza con el aviso de que el programa es para adultos.
- **CA-07** — **Dado** que no marqué el consentimiento, **cuando** miro el botón "Ver mi fenotipo", **entonces** está deshabilitado con la leyenda "Aceptá el consentimiento informado para continuar".
- **CA-08** — **Dado** el consentimiento, **cuando** lo despliego, **entonces** veo los 5 bloques y las firmas de la versión vigente.

## Notas

- El prototipo pide "Edad"; debe pedir fecha de nacimiento.
- El teléfono es obligatorio (el prototipo lo tiene como opcional y en un solo campo libre).
- Formato del teléfono: regla 4.8 del modelo. Validar en el navegador con `libphonenumber-js` y de nuevo en el servidor con `libphonenumber-csharp`.
- Se asume celular (WhatsApp) y se guarda con el 9; si hiciera falta distinguir fijos, ver la nota 1 del modelo.

## Definición de terminado

- Cumple todos los criterios de aceptación, validados en el servidor cuando corresponde.
- Los cambios que afectan a un cliente quedan en `RegistroActividad`.
- Probado en escritorio y en celular (360 px).
