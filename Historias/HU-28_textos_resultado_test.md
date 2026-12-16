# HU-28 — Ajuste: textos del resultado del test alineados con el pago

**Orden de ejecución:** 28 · **Prioridad:** Must · **Depende de:** HU-16
**Fuentes:** Prototipo `test_efca.html` (16/12) · Spec 02 nota 4 · Modelo nota 13

## Historia

**Como** persona que hizo el test, **quiero** que la pantalla de resultado no me prometa algo que no va a pasar, **para** entender que el programa llega después de pagar.

## Criterios de aceptación

- **CA-01** — **Dado** la pantalla de resultado, **cuando** veo los próximos pasos, **entonces** el paso 1 menciona "Esencial, Completo con acompañamiento o Premium con experiencia grupal" (ya corregido en el prototipo; nunca "VIP").
- **CA-02** — **Dado** la tarjeta de correo del resultado, **cuando** la leo, **entonces** ya no dice "¡Tu programa está en camino!" ni que llega en 24–48 hs tras el test: dice que para recibirlo hay que elegir plan y confirmar el pago, y que llega 24–48 hs hábiles después de confirmado.
- **CA-03** — **Dado** la introducción del test, **cuando** veo las etiquetas, **entonces** la etiqueta "Resultado por mail" se reemplaza por una que no prometa envío automático (por ejemplo "Resultado al instante").
- **CA-04** — **Dado** que acepté el consentimiento, **cuando** leo la nota bajo el botón, **entonces** no dice "Recibirás tu resultado y programa completo en tu casilla de correo"; dice algo como "Vas a ver tu resultado al instante".

## Notas

- El prototipo nuevo **solo** corrigió "VIP"; la tarjeta "¡Tu programa está en camino!", la etiqueta "Resultado por mail" y la nota del botón siguen con el texto viejo. Esta historia evita que se copien así en el desarrollo.
- El prototipo tampoco incorporó todavía la fecha de nacimiento ni el teléfono en dos campos: se mantienen los criterios de la HU-15.

## Fuera de alcance

- Envío automático del resultado por correo.

## Definición de terminado

- Cumple todos los criterios de aceptación, validados en el servidor cuando corresponde.
- Los cambios que afectan a un cliente quedan en `RegistroActividad`.
- Probado en escritorio y en celular (360 px).
