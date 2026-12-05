# HU-03 — Grilla de clientes con indicadores, búsqueda y filtros

**Orden de ejecución:** 3 · **Prioridad:** Must · **Depende de:** HU-01, HU-02
**Fuentes:** Spec 03 (flujo A y B, CA-01, CA-03, CA-04) · Modelo 2.1 (datos derivados) y 4.1 · Prototipo `Administracion_WN`

## Historia

**Como** administradora, **quiero** ver a todos los clientes en una grilla con sus datos clave, buscar y filtrar, **para** saber en menos de dos clics en qué está cada cliente y qué tengo que hacer.

## Criterios de aceptación

- **CA-01** — **Dado** que ingresé al Portal, **cuando** se carga el panel, **entonces** veo los indicadores Total registrados, Programa activo, Inscriptos sin iniciar y Pago pendiente.
- **CA-02** — **Dado** clientes cargados, **cuando** veo la grilla, **entonces** aparecen las columnas Cliente (nombre y fenotipo), Email, Tel, Plan, Estado visible, Última acción, Próxima acción, Fecha Programada y menú ⋮, ordenadas por fecha de inscripción descendente.
- **CA-03** — **Dado** que no hay clientes o la búsqueda no encuentra nada, **cuando** veo la grilla, **entonces** las columnas siguen visibles y aparece "No hay clientes para mostrar".
- **CA-04** — **Dado** un cliente sin pago, **cuando** veo su fila, **entonces** el estado visible es "Pago pendiente"; con pago e Inscripto es "Pago realizado"; Activo o Pausado es "Programa en proceso"; Finalizado es "Programa finalizado".
- **CA-05** — **Dado** que escribo "walter" en la búsqueda, **cuando** se aplica, **entonces** solo veo clientes cuyo nombre contiene "walter", sin distinguir mayúsculas.
- **CA-06** — **Dado** que filtro por estado (Inscripto, Activo, Pausado o Finalizado), **cuando** se aplica, **entonces** solo veo los clientes en ese estado; no existe un filtro por "Pago pendiente".
- **CA-07** — **Dado** un cliente sin plan o sin fenotipo, **cuando** veo su fila, **entonces** se muestra "Sin definir" o "Sin evaluar".

## Notas

- Se eliminó el filtro "Pago pendiente" (decisión del 05/12). El indicador "Pago pendiente" y el estado visible de cada fila se mantienen.
- Última y próxima acción se derivan de `HistorialAccion`; no se guardan en `Cliente`.

## Fuera de alcance

- Exportación de la grilla.

## Definición de terminado

- Cumple todos los criterios de aceptación, validados en el servidor cuando corresponde.
- Los cambios que afectan a un cliente quedan en `RegistroActividad`.
- Probado en escritorio y en celular (360 px).
