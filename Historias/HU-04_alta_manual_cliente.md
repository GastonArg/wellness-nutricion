# HU-04 — Alta manual de cliente

**Orden de ejecución:** 4 · **Prioridad:** Must · **Depende de:** HU-03
**Fuentes:** Spec 03 (flujo C, CA-05, CA-06) · Modelo 2.1, nota 1 y 4.2

## Historia

**Como** administradora, **quiero** cargar a mano a una persona que me contactó por fuera de la web, **para** gestionarla en el Portal igual que a los que vienen del test.

## Criterios de aceptación

- **CA-01** — **Dado** el formulario "+ Agregar persona", **cuando** completo nombre, correo válido, teléfono y guardo, **entonces** el cliente aparece en la grilla con `Origen = manual` y la auditoría registra "Persona agregada (estado inicial: X)" con mi nombre.
- **CA-02** — **Dado** el formulario de alta, **cuando** dejo vacío el nombre, el correo o el teléfono, pongo un correo inválido o un teléfono cuyo código de área + número no suman 10 dígitos, **entonces** veo el error en ese campo y no se crea el cliente.
- **CA-03** — **Dado** el formulario de alta, **cuando** cargo el teléfono en sus dos campos (código de área y número), **entonces** se guarda normalizado en E.164 y la grilla lo muestra legible, con enlace a WhatsApp.
- **CA-04** — **Dado** el formulario de alta, **cuando** elijo un estado inicial (Inscripto, Activo, Pausado o Finalizado), **entonces** se guarda con ese estado.
- **CA-05** — **Dado** un correo que ya pertenece a un cliente, **cuando** intento darlo de alta, **entonces** se me avisa y se me ofrece abrir el cliente existente.
- **CA-06** — **Dado** que no indico fecha de inscripción, **cuando** guardo, **entonces** se usa la fecha del día.

## Notas

- Campos opcionales: fenotipo, plan, fecha de nacimiento, objetivo, observaciones.
- Alta en estado Activo sin pago: el modelo dice que el alta manual permite el estado inicial libre (4.2), pero la regla de activación exige pago. Confirmar si el alta también se bloquea.

## Fuera de alcance

- Importación masiva.

## Definición de terminado

- Cumple todos los criterios de aceptación, validados en el servidor cuando corresponde.
- Los cambios que afectan a un cliente quedan en `RegistroActividad`.
- Probado en escritorio y en celular (360 px).
