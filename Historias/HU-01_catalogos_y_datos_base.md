# HU-01 — Catálogos y estructura de datos base

**Orden de ejecución:** 1 · **Prioridad:** Must · **Depende de:** —
**Fuentes:** Modelo V5.0 secciones 2 y 3

## Historia

**Como** equipo técnico, **quiero** crear la base de datos con todas las tablas del modelo y cargar los catálogos iniciales, **para** que el sitio web y el Portal trabajen sobre una única base y con los valores reales del negocio.

## Criterios de aceptación

- **CA-01** — **Dado** una base vacía, **cuando** se ejecutan las migraciones, **entonces** existen las 17 tablas del modelo V5.0 (`Cliente`, `Plan`, `DetallePlan`, `PlanDetallePlan`, `EstadoCliente`, `TransicionEstado`, `Fenotipo`, `Accion`, `HistorialAccion`, `RegistroActividad`, `Administrador`, `Pregunta`, `TestEfca`, `Consentimiento`, `ResultadoFenotipo`, `Objetivo`, `TextoConsentimiento`) con sus claves, restricciones de unicidad y valores por defecto.
- **CA-02** — **Dado** las migraciones aplicadas, **cuando** se carga la semilla, **entonces** existen 4 estados, 3 planes, 14 detalles y sus asignaciones, 5 fenotipos con umbrales y textos, 16 preguntas (la 9 invertida), 12 acciones, 6 transiciones, 5 objetivos, 2 administradoras y la versión 1.0 del consentimiento.
- **CA-03** — **Dado** un cliente con una acción pendiente, **cuando** se intenta registrar una segunda acción pendiente, **entonces** la base lo rechaza (índice único parcial sobre `HistorialAccion.ClienteId` con `FechaRealizada` nula).
- **CA-04** — **Dado** un cliente con un correo, **cuando** se intenta crear otro con el mismo correo, **entonces** la base lo rechaza (`Cliente.Email` único).

## Notas

- El repo actual tiene tablas de una versión anterior (`Pago`, `TestRespuesta`, `TestSesion`, `CatalogoFenotipo`, `HistorialActividad`): hay que migrarlas al modelo V5.0.
- Si se usa PostgreSQL, revisar la nota 10 del modelo (PascalCase entre comillas).

## Fuera de alcance

- Pantallas para editar catálogos (en la Etapa 1 se cargan por semilla).

## Definición de terminado

- Cumple todos los criterios de aceptación, validados en el servidor cuando corresponde.
- Los cambios que afectan a un cliente quedan en `RegistroActividad`.
- Probado en escritorio y en celular (360 px).
