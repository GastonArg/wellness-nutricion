# HU-25 — Ajuste: nuevo nombre "Fenonutrición" en el test EFCA

**Orden de ejecución:** 25 · **Prioridad:** Must · **Depende de:** HU-14, HU-23
**Fuentes:** Prototipo `test_efca.html` (16/12)

## Historia

**Como** persona que hace el test, **quiero** ver el mismo nombre de programa que en la landing, **para** saber que sigo en el mismo sitio.

## Criterios de aceptación

- **CA-01** — **Dado** que abro el test, **cuando** se carga, **entonces** la pestaña dice "Test EFCA – Conocé tu Fenotipo Alimentario · Fenonutrición".
- **CA-02** — **Dado** el encabezado del test, **cuando** lo veo, **entonces** el logo dice "Fenonutrición" con el mismo estilo que en la landing.
- **CA-03** — **Dado** el logo o "← Volver al programa", **cuando** hago clic, **entonces** vuelvo a la landing de Fenonutrición (no a una página vieja ni inexistente).

## Notas

- El prototipo anterior enlazaba a `wellness_nutricion_landing_v2.html`; en la aplicación los enlaces apuntan a la ruta de la landing, no a nombres de archivo.

## Definición de terminado

- Cumple todos los criterios de aceptación, validados en el servidor cuando corresponde.
- Los cambios que afectan a un cliente quedan en `RegistroActividad`.
- Probado en escritorio y en celular (360 px).
