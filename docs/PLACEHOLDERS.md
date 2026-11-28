# CoopWallet — Placeholders y decisiones pendientes

Este archivo consolida los campos que no deben inventarse. Un marcador se sustituye únicamente con información o evidencia verificada.

## 1. Identidad académica

- `[COMPLETAR NOMBRE(S) DEL(LOS) ESTUDIANTE(S)]`
- `[COMPLETAR NOMBRE DEL DOCENTE]`
- `[COMPLETAR NOMBRE DE LA UNIVERSIDAD]`
- `[COMPLETAR FECHA]`
- Logotipo universitario: **no creado ni incluido**. Añadir solo si la institución lo autoriza.

Datos ya conocidos: Ingeniería en Computación; PMO-0602 Programación Móvil I; Grupo 2; Proyecto 8; código 4972050-39243000.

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

Pendientes:

- `[VERIFICAR https://coopwallet-api.onrender.com]`
- `[COMPLETAR ESTADO DE PUBLICACIÓN EN GOOGLE PLAY]`
- `[COMPLETAR APROBADOR TÉCNICO, LEGAL Y DE NEGOCIO]`

No crear una URL de repositorio, demo o API alternativa.

## 4. Reglas de negocio

- `[COMPLETAR POLÍTICA DEL EXCESO DE Lps. 10,000]`: bloquear, cobrar u otra opción aprobada.
- `[COMPLETAR ZONA HORARIA Y CORTE DEL DÍA COOPERATIVO]`.
- `[COMPLETAR TRATAMIENTO DE REVERSACIONES EN EL LÍMITE]`.
- `[COMPLETAR POLÍTICA DE ELEGIBILIDAD CREDITICIA]`.
- `[COMPLETAR PARÁMETROS OTP: VIGENCIA, INTENTOS, REENVÍO Y BLOQUEO]`.

La posición conservadora documentada es bloquear la operación que excede el remanente hasta aprobar la política. No se inventa una comisión.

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

- `[COMPLETAR EJECUTOR Y FECHA DE PRUEBAS]`.
- `[COMPLETAR AMBIENTE, DISPOSITIVO Y VERSIÓN DEL ARTEFACTO]`.
- `[COMPLETAR RESULTADOS UNITARIOS E INTEGRALES]`.
- `[COMPLETAR COBERTURA]`.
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
