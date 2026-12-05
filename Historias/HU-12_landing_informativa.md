# HU-12 — Landing informativa del programa

**Orden de ejecución:** 12 · **Prioridad:** Must · **Depende de:** —
**Fuentes:** Spec 01 (alcance, CA-01, CA-03, CA-08, CA-09) · Prototipo landing v3

## Historia

**Como** persona interesada, **quiero** entender rápido qué es el programa, para quién es y quiénes lo dan, **para** decidir si hago el test.

## Criterios de aceptación

- **CA-01** — **Dado** que entro al sitio, **cuando** se carga, **entonces** veo Hero, Para quién, Test EFCA, Fenotipos, Material, Equipo, Planes, FAQ, CTA y pie, y el menú lleva a cada sección.
- **CA-02** — **Dado** cualquier botón "Hacer el test", **cuando** hago clic, **entonces** llego al inicio del test.
- **CA-03** — **Dado** la FAQ, **cuando** hago clic en una pregunta, **entonces** se despliega su respuesta y se pliega la anterior.
- **CA-04** — **Dado** un celular de 360 px, **cuando** recorro la página, **entonces** no hay scroll horizontal ni texto cortado.
- **CA-05** — **Dado** JavaScript deshabilitado o lento, **cuando** cargo la página, **entonces** el contenido se lee igual (las animaciones no ocultan texto).

## Notas

- Mantener enfoque "reeducación, no dieta" y el aviso de que no reemplaza la consulta.
- Usar "Premium", nunca "VIP".

## Fuera de alcance

- Blog, chat, formularios de contacto adicionales.

## Definición de terminado

- Cumple todos los criterios de aceptación, validados en el servidor cuando corresponde.
- Los cambios que afectan a un cliente quedan en `RegistroActividad`.
- Probado en escritorio y en celular (360 px).
