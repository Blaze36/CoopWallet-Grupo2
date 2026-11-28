# CoopWallet — Placeholders y decisiones pendientes

Este archivo consolida los campos que no deben inventarse. Un marcador se sustituye únicamente con información o evidencia verificada.

## 1. Identidad académica

- `[COMPLETAR NÚMERO(S) DE CUENTA]`
- `[COMPLETAR NOMBRE DEL DOCENTE]`
- `[COMPLETAR FECHA]`

Datos ya conocidos: Universidad Tecnológica de Honduras (UTH); Oliver Claudio Avila Castillo; Ovidio Isai Castillo Mejía; Ingeniería en Computación; PMO-0602 Programación Móvil I; Grupo 2; Proyecto 8; código 4972050-39243000. El logotipo UTH autorizado está incorporado desde `docs/assets/universidad-uth.png`.

## 2. Contacto y responsabilidad

Completados:

- Responsable del prototipo: **Grupo 2 — Proyecto CoopWallet (prototipo académico), Honduras**.
- Soporte y privacidad: **oliveravila3w@gmail.com**.

Pendientes:

- `[COMPLETAR RAZÓN SOCIAL EXACTA Y DOMICILIO DE LA COOPERATIVA]`
- `[COMPLETAR JURISDICCIÓN Y REVISIÓN LEGAL]`
- `[COMPLETAR DELEGADO O RESPONSABLE DE PROTECCIÓN DE DATOS SI APLICA]`
- `[COMPLETAR TELÉFONO SI SE AUTORIZA PUBLICAR]`

## 3. URL y publicación

Completados:

- Repositorio: https://github.com/Blaze36/CoopWallet-Grupo2
- Privacidad: https://blaze36.github.io/CoopWallet-Grupo2/privacy.html
- API LIVE: https://coopwallet-api.onrender.com; Swagger: https://coopwallet-api.onrender.com/swagger/index.html
- APK: https://github.com/Blaze36/CoopWallet-Grupo2/releases/download/v1.0.0/CoopWallet-v1.0.0.apk
- Release: https://github.com/Blaze36/CoopWallet-Grupo2/releases/tag/v1.0.0
- Cuenta de Google Play: **no se creará** por el fee obligatorio de US$25; publicación opcional y futura, no requerida para la asignación.

Pendientes:

- `[COMPLETAR FECHA DEL SMOKE PÚBLICO]`
- `[COMPLETAR FECHA DE CAPTURA DE SWAGGER]`
- `[COMPLETAR APROBADOR TÉCNICO, LEGAL Y DE NEGOCIO PARA OPERACIÓN REAL]`

La entrega académica se cumple con **APK firmado + GitHub Release público**. No se afirmará aprobación ni disponibilidad en Google Play.

No crear una URL de repositorio, demo o API alternativa.

## 4. Reglas de negocio

- `[COMPLETAR TRATAMIENTO DE REVERSACIONES EN EL LÍMITE]`.
- `[COMPLETAR POLÍTICA DE ELEGIBILIDAD CREDITICIA]`.

Regla verificada de la API: HNL 10,000 acumulados por cuenta origen y día UTC; el exceso se rechaza con `daily_limit_exceeded`. OTP de transferencia: cinco minutos y cinco intentos incorrectos. No se inventa una comisión.

## 5. Seguridad y configuración

- `[COMPLETAR EMISOR Y AUDIENCIA JWT]`.
- `[COMPLETAR MATRIZ DE REVOCACIÓN DE SESIONES]`.
- `[COMPLETAR CUSTODIA Y ROTACIÓN DE SECRETOS]`.
- `[COMPLETAR KEYSTORE ANDROID Y RESPONSABLE]`.
- `[COMPLETAR CONFIGURACIÓN SMTP]`.
- `[COMPLETAR CONFIGURACIÓN FCM SI SE HABILITA]`.
- `[COMPLETAR PROVEEDOR POSTGRESQL, REGIÓN Y HERRAMIENTAS]`.
- `[COMPLETAR SLA, RTO, RPO, RETENCIÓN Y FRECUENCIA DE RESPALDO]`.

`DemoMode` debe permanecer desactivado en producción. SMTP y FCM no se consideran activos sin configuración y evidencia.

## 6. Privacidad y proveedores

- `[COMPLETAR INVENTARIO REAL DE DATOS Y PERMISOS ANDROID]`.
- `[COMPLETAR BASES LEGALES POR FINALIDAD]`.
- `[COMPLETAR PLAZOS DE CONSERVACIÓN Y ELIMINACIÓN]`.
- `[COMPLETAR PROVEEDORES, PAÍSES Y TRANSFERENCIAS INTERNACIONALES]`.
- `[COMPLETAR PROCEDIMIENTO DE DERECHOS Y PLAZO LEGAL]`.
- `[COMPLETAR POLÍTICA DE MENORES Y ELEGIBILIDAD]`.
- `[COMPLETAR AUTORIDAD DE CONTROL SI APLICA]`.

## 7. Pruebas y evidencias

No rellenar con valores supuestos:

- Suite .NET verificada en `docs/evidence/api-tests.trx`: 51/51, 2026-11-28 11:28 (UTC-06:00), máquina NZXT.
- `[COMPLETAR SO Y PARCHE .NET EXACTOS]`.
- `[COMPLETAR FECHA Y ENTORNO DE PRUEBAS ANDROID]`.
- `[COMPLETAR DISPOSITIVO Y EVIDENCIA DE INTERFAZ DEL APK v1.0.0]`.
- `[COMPLETAR INFORME DEL SMOKE PÚBLICO]`.
- Cobertura: no reportada; no inventar un porcentaje.
- `[COMPLETAR DEFECTOS ABIERTOS Y TRATAMIENTO]`.
- `[COMPLETAR EVIDENCIA DE RENDIMIENTO Y ACCESIBILIDAD]`.
- `[COMPLETAR CAPTURAS O VIDEO SOLO SI SE AUTORIZAN]`.
- `[COMPLETAR INFORME DE VULNERABILIDADES]`.
- `[COMPLETAR PRUEBA DE RESTAURACIÓN DE RESPALDO]`.

## 8. Matriz técnica

Configuración confirmada: Java 17; `compileSdk 36`; `targetSdk 36`; `minSdk 26`; ASP.NET Core 10; EF Core 10 SQLite demo.

Pendientes:

- `[COMPLETAR PARCHE .NET 10 Y GRADLE]`.
- `[COMPLETAR MATRIZ DE DISPOSITIVOS ANDROID]`.
- `[COMPLETAR VERSIÓN Y PROVEEDOR POSTGRESQL]`.
- `[COMPLETAR RESULTADO DE COMPARACIÓN SQLITE/POSTGRESQL]`.

## 9. Regla de cierre

Cada placeholder debe tener un responsable, una fuente y evidencia. Si no existe evidencia, se deja el marcador y se registra como bloqueo en `ENTREGA.md`.
