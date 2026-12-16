# HU-29 — Ajuste: nuevo nombre en el Portal de Administración

**Orden de ejecución:** 29 · **Prioridad:** Should · **Depende de:** HU-02, HU-23
**Fuentes:** Prototipo `Administracion_WN` (sin actualizar)

## Historia

**Como** administradora, **quiero** ver en el Portal el nombre actual del programa, **para** que todo el sistema use la misma marca.

## Criterios de aceptación

- **CA-01** — **Dado** la pantalla de ingreso al Portal, **cuando** la veo, **entonces** dice "Acceso interno para el seguimiento de clientes de Fenonutrición" (hoy dice "ReConectá con Vos").
- **CA-02** — **Dado** el encabezado del Portal, **cuando** lo veo, **entonces** dice "Fenonutrición · Portal del equipo" y la pestaña "Portal del equipo · Fenonutrición".
- **CA-03** — **Dado** todo el Portal, **cuando** busco "ReConectá", **entonces** no aparece en ningún texto visible.

## Notas

- El prototipo del Portal no se actualizó con el nuevo nombre; esta historia lo incorpora.
- Las claves internas del prototipo (`reconecta_user`, `reconecta_wn_people_v1`) no se trasladan a la aplicación real.

## Definición de terminado

- Cumple todos los criterios de aceptación, validados en el servidor cuando corresponde.
- Los cambios que afectan a un cliente quedan en `RegistroActividad`.
- Probado en escritorio y en celular (360 px).
