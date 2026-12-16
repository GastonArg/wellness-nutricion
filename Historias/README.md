# Historias de usuario — Wellness Nutrición · Etapa 1

**Fuentes:** `intent.md`, specs 01 (v1.4), 02 (v1.4) y 03 (v1.2), `modelo_datos_V5.0.md` y prototipos (landing v3, `test_efca.html`, `Administracion_WN`).

El número de cada historia indica el **orden de ejecución sugerido**: respeta las dependencias y permite tener primero el Portal operativo (el equipo ya puede cargar clientes a mano) y después la captura automática desde la web.

Las historias **HU-23 a HU-29** son ajustes por el cambio de nombre del programa a **Fenonutrición** y por los textos nuevos de los prototipos del 16/12. Si la historia de la que dependen todavía no se construyó, el ajuste se hace dentro de ella; si ya se construyó, se ejecutan como historias propias.

Prioridad MoSCoW: **Must** = imprescindible para salir; **Should** = importante, puede ir justo después.

## Base

| # | Historia | Prioridad | Depende de |
|---|---|---|---|
| HU-01 | [Catálogos y estructura de datos base](HU-01_catalogos_y_datos_base.md) | Must | — |
| HU-02 | [Ingreso de las administradoras al Portal](HU-02_ingreso_administradoras.md) | Must | HU-01 |

## Portal de Administración

| # | Historia | Prioridad | Depende de |
|---|---|---|---|
| HU-03 | [Grilla de clientes con indicadores, búsqueda y filtros](HU-03_grilla_de_clientes.md) | Must | HU-01, HU-02 |
| HU-04 | [Alta manual de cliente](HU-04_alta_manual_cliente.md) | Must | HU-03 |
| HU-05 | [Detalle y edición de cliente (solapa Principal)](HU-05_detalle_y_edicion_cliente.md) | Must | HU-03 |
| HU-06 | [Registro manual de pago](HU-06_registro_manual_de_pago.md) | Must | HU-05 |
| HU-07 | [Cambio de estado del cliente con reglas](HU-07_cambio_de_estado.md) | Must | HU-06 |
| HU-08 | [Programar la próxima acción de seguimiento](HU-08_programar_proxima_accion.md) | Must | HU-05 |
| HU-09 | [Marcar una acción como realizada](HU-09_marcar_accion_realizada.md) | Must | HU-08 |
| HU-10 | [Historial de acciones y actividad (solapa Historial)](HU-10_historial_y_auditoria.md) | Must | HU-09 |
| HU-11 | [Eliminar cliente](HU-11_eliminar_cliente.md) | Should | HU-05 |

## Sitio web y test EFCA

| # | Historia | Prioridad | Depende de |
|---|---|---|---|
| HU-12 | [Landing informativa del programa](HU-12_landing_informativa.md) | Must | — |
| HU-13 | [Planes y precios desde el catálogo](HU-13_planes_y_precios.md) | Must | HU-01, HU-12 |
| HU-14 | [Responder el test EFCA](HU-14_responder_test_efca.md) | Must | HU-01 |
| HU-15 | [Datos de contacto y consentimiento informado](HU-15_datos_contacto_y_consentimiento.md) | Must | HU-14 |
| HU-16 | [Cálculo y pantalla de resultado del fenotipo](HU-16_calculo_y_resultado.md) | Must | HU-15 |
| HU-17 | [Registro o vinculación del cliente al completar el test](HU-17_registro_cliente_desde_test.md) | Must | HU-16 |

## Elección de plan y pago

| # | Historia | Prioridad | Depende de |
|---|---|---|---|
| HU-18 | [Elegir plan después del test](HU-18_eleccion_plan_despues_del_test.md) | Must | HU-13, HU-17 |
| HU-19 | [Elegir plan sin haber hecho el test](HU-19_eleccion_plan_sin_test.md) | Should | HU-13 |
| HU-20 | [Confirmación de plan e instrucciones de pago manual](HU-20_instrucciones_de_pago_manual.md) | Must | HU-18 o HU-19 |
| HU-21 | [Enlace de acceso inválido o vencido](HU-21_enlace_de_acceso_vencido.md) | Should | HU-17 |

## Integración web → Portal

| # | Historia | Prioridad | Depende de |
|---|---|---|---|
| HU-22 | [Identificar en el Portal a los clientes nuevos desde la web](HU-22_clientes_nuevos_desde_la_web.md) | Should | HU-03, HU-17 |

## Ajustes por el nuevo nombre: Fenonutrición

| # | Historia | Prioridad | Depende de |
|---|---|---|---|
| HU-23 | [Ajuste: nuevo nombre "Fenonutrición" en la landing](HU-23_nombre_fenonutricion_en_landing.md) | Must | HU-12 |
| HU-24 | [Ajuste: textos de la landing (hero y material incluido)](HU-24_textos_landing_fenonutricion.md) | Must | HU-12 |
| HU-25 | [Ajuste: nuevo nombre "Fenonutrición" en el test EFCA](HU-25_nombre_fenonutricion_en_test.md) | Must | HU-14, HU-23 |
| HU-26 | [Ajuste: nueva versión del consentimiento informado (v2.0)](HU-26_consentimiento_version_2.md) | Must | HU-01, HU-15 |
| HU-27 | [Ajuste: indicar cómo informar el comprobante de pago](HU-27_informar_comprobante_de_pago.md) | Must | HU-20, HU-24 |
| HU-28 | [Ajuste: textos del resultado del test alineados con el pago](HU-28_textos_resultado_test.md) | Must | HU-16 |
| HU-29 | [Ajuste: nuevo nombre en el Portal de Administración](HU-29_nombre_fenonutricion_en_portal.md) | Should | HU-02, HU-23 |

## Decisiones abiertas que bloquean o condicionan historias

| Historia | Decisión pendiente |
|---|---|
| HU-01 | Migrar las tablas actuales del repo al modelo V5.0 |
| HU-02 | Mecanismo de ingreso de las administradoras |
| HU-04 | ¿El alta manual en estado Activo exige pago? |
| HU-11 | Baja física o lógica |
| HU-20 | Medio de pago y canal del comprobante; precios |
| HU-21 | Plazo de vencimiento del token |
| HU-22 | Cómo se marca un cliente como revisado |
| HU-23 | Relación entre Wellness Nutrición (equipo) y Fenonutrición (programa); el logo de la barra y el del pie quedan distintos |
| HU-27 | Canal para informar el comprobante (correo, WhatsApp o formulario de carga) |
