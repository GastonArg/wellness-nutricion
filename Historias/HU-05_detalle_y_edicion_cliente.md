# HU-05 — Detalle y edición de cliente (solapa Principal)

**Orden de ejecución:** 5 · **Prioridad:** Must · **Depende de:** HU-03
**Fuentes:** Spec 03 (flujos B y D, CA-12, CA-13) · Modelo 2.1 y 4.4 · Prototipo (modal con solapas)

## Historia

**Como** administradora, **quiero** ver la ficha completa de un cliente y corregir sus datos, **para** tener la información al día.

## Criterios de aceptación

- **CA-01** — **Dado** un cliente en la grilla, **cuando** elijo ⋮ → Ver detalle, **entonces** se abre el modal en la solapa Principal con todos los campos en solo lectura y un botón para pasar a Editar.
- **CA-02** — **Dado** el modal en modo edición, **cuando** cambio el plan de Sin definir a Premium y guardo, **entonces** se guarda y la auditoría registra "Plan: Sin definir → Premium".
- **CA-03** — **Dado** el modal en modo edición, **cuando** dejo vacío el correo o el teléfono, o el teléfono es inválido, **entonces** no se guarda y veo el error.
- **CA-04** — **Dado** un cliente con teléfono `+5493428999567`, **cuando** abro la edición, **entonces** veo el código de área `342` y el número `8999567` en sus dos campos.
- **CA-05** — **Dado** que otra administradora modificó el cliente después de que lo abrí, **cuando** guardo, **entonces** se me avisa que el registro cambió.
- **CA-06** — **Dado** un error de red al guardar, **cuando** guardo, **entonces** veo un mensaje y el modal queda abierto con mis datos.

## Notas

- Un solo plan por cliente; el cambio de plan siempre se audita.
- Concurrencia: avisar sin bloquear (nota 4 de la spec 03, pendiente de confirmar).

## Fuera de alcance

- Historial de planes (no se modela como tabla).

## Definición de terminado

- Cumple todos los criterios de aceptación, validados en el servidor cuando corresponde.
- Los cambios que afectan a un cliente quedan en `RegistroActividad`.
- Probado en escritorio y en celular (360 px).
