# HU-23 — Ajuste: nuevo nombre "Fenonutrición" en la landing

**Orden de ejecución:** 23 · **Prioridad:** Must · **Depende de:** HU-12
**Fuentes:** Prototipo `fenonutricion_landing.html` (16/12)

## Historia

**Como** persona interesada, **quiero** ver el programa con su nombre actual, Fenonutrición, **para** reconocer la propuesta con una marca clara y coherente en todo el sitio.

## Criterios de aceptación

- **CA-01** — **Dado** que entro a la landing, **cuando** se carga, **entonces** la pestaña del navegador dice "Fenonutrición – Reeducación Alimentaria Nutricional según tu Fenotipo".
- **CA-02** — **Dado** la barra de navegación, **cuando** la veo, **entonces** el logo dice "Fenonutrición", con "Feno" en verde salvia y "nutrición" en terracota itálica.
- **CA-03** — **Dado** el hero, **cuando** lo veo, **entonces** el antetítulo dice "Fenonutrición · 4 Semanas", el título "Fenonutrición" y el subtítulo en itálica "tu fenotipo, tu tratamiento".
- **CA-04** — **Dado** la tarjeta del hero, **cuando** la veo, **entonces** dice "Fenonutrición" y debajo "Programa de reeducación alimentaria nutricional según tu fenotipo".
- **CA-05** — **Dado** el pie de página, **cuando** lo veo, **entonces** el texto central dice © 2025 · Programa "Fenonutrición" · Reeducación Alimentaria Nutricional según tu Fenotipo, y el logo del pie sigue diciendo "Wellness Nutrición".
- **CA-06** — **Dado** todo el sitio, **cuando** busco "ReConectá con Vos", **entonces** no aparece en ningún texto visible ni en el título de la página.

## Notas

- Se interpreta que **Wellness Nutrición** es la marca del equipo (sigue en el pie) y **Fenonutrición** es el nombre del programa. **A confirmar**, porque el logo de la barra y el del pie quedan distintos.
- Conviene que el nombre del programa sea un dato de configuración (un solo lugar), no un texto repetido en cada pantalla.
- Si la HU-12 todavía no se construyó, este ajuste se hace dentro de ella.

## Fuera de alcance

- Cambio de dominio, logotipo gráfico o redes sociales.

## Definición de terminado

- Cumple todos los criterios de aceptación, validados en el servidor cuando corresponde.
- Los cambios que afectan a un cliente quedan en `RegistroActividad`.
- Probado en escritorio y en celular (360 px).
