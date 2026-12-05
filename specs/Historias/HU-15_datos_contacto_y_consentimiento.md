# HU-15 — Datos de contacto y consentimiento informado

**Orden de ejecución:** 15 · **Prioridad:** Must · **Depende de:** HU-14
**Fuentes:** Spec 02 (flujo 3–5, CA-02, CA-04, edge de fecha) · Modelo 2.1, 2.14, 2.16, 2.17

## Historia

**Como** persona interesada, **quiero** dejar mis datos y aceptar el consentimiento, **para** recibir mi resultado y que el equipo pueda contactarme.

## Criterios de aceptación

- **CA-01** — **Dado** el formulario de datos, **cuando** completo nombre, correo válido y teléfono, **entonces** puedo continuar (fecha de nacimiento y objetivo son opcionales).
- **CA-02** — **Dado** un correo inválido o el teléfono vacío, **cuando** envío, **entonces** veo el error en ese campo y no se guarda nada.
- **CA-03** — **Dado** una fecha de nacimiento futura o de alguien menor de 18, **cuando** la ingreso, **entonces** se rechaza con el aviso de que el programa es para adultos.
- **CA-04** — **Dado** que no marqué el consentimiento, **cuando** miro el botón "Ver mi fenotipo", **entonces** está deshabilitado con la leyenda "Aceptá el consentimiento informado para continuar".
- **CA-05** — **Dado** el consentimiento, **cuando** lo despliego, **entonces** veo los 5 bloques y las firmas de la versión vigente.

## Notas

- El prototipo pide "Edad"; debe pedir fecha de nacimiento.
- El teléfono es obligatorio (el prototipo lo tiene como opcional).

## Definición de terminado

- Cumple todos los criterios de aceptación, validados en el servidor cuando corresponde.
- Los cambios que afectan a un cliente quedan en `RegistroActividad`.
- Probado en escritorio y en celular (360 px).
