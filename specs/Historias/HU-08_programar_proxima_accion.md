# HU-08 — Programar la próxima acción de seguimiento

**Orden de ejecución:** 8 · **Prioridad:** Must · **Depende de:** HU-05
**Fuentes:** Spec 03 (flujo F, catálogo de acciones) · Modelo 2.8, 2.9 y 4.3

## Historia

**Como** administradora, **quiero** programar qué tengo que hacer con un cliente y cuándo, **para** no olvidarme de ningún mail, consulta o encuentro.

## Criterios de aceptación

- **CA-01** — **Dado** un cliente sin acción pendiente, **cuando** elijo "Mail Semana 1" con fecha 20/09 y guardo, **entonces** la grilla muestra Próxima acción "Mail Semana 1" y Fecha Programada 20/09.
- **CA-02** — **Dado** un cliente con una acción pendiente, **cuando** programo otra, **entonces** la nueva reemplaza a la pendiente (nunca hay dos).
- **CA-03** — **Dado** el selector de acciones, **cuando** lo abro, **entonces** veo las 12 acciones activas en el orden del catálogo.

## Notas

- Una sola acción pendiente por cliente (restricción en base de datos).

## Fuera de alcance

- Recordatorios o avisos de acciones vencidas.

## Definición de terminado

- Cumple todos los criterios de aceptación, validados en el servidor cuando corresponde.
- Los cambios que afectan a un cliente quedan en `RegistroActividad`.
- Probado en escritorio y en celular (360 px).
