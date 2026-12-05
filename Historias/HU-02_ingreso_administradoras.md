# HU-02 — Ingreso de las administradoras al Portal

**Orden de ejecución:** 2 · **Prioridad:** Must · **Depende de:** HU-01
**Fuentes:** Spec 03 (acceso, CA-15, nota 1) · Modelo `Administrador`

## Historia

**Como** administradora (Sofía o Marilina), **quiero** ingresar al Portal con mi usuario, **para** que solo el equipo vea los datos de los clientes y que cada cambio quede a mi nombre.

## Criterios de aceptación

- **CA-01** — **Dado** que no inicié sesión, **cuando** intento abrir el Portal o llamar a su API, **entonces** el acceso es rechazado y se me lleva al ingreso.
- **CA-02** — **Dado** credenciales válidas de una administradora activa, **cuando** ingreso, **entonces** veo el panel de clientes y mi nombre en el encabezado.
- **CA-03** — **Dado** una administradora con `EstaActivo = false`, **cuando** intenta ingresar, **entonces** el acceso es rechazado.
- **CA-04** — **Dado** una sesión iniciada, **cuando** pasa el tiempo de inactividad configurado, **entonces** la sesión vence y debo volver a ingresar.

## Notas

- **Decisión abierta (nota 1 de la spec 03, nota 7 del modelo):** mecanismo de ingreso (usuario y contraseña, enlace por correo o Google). El modelo no tiene campo de contraseña: se agrega según la decisión.
- Toda acción posterior registra el `AdministradorId` de la sesión.

## Fuera de alcance

- Roles diferenciados: las dos administradoras tienen los mismos permisos.

## Definición de terminado

- Cumple todos los criterios de aceptación, validados en el servidor cuando corresponde.
- Los cambios que afectan a un cliente quedan en `RegistroActividad`.
- Probado en escritorio y en celular (360 px).
