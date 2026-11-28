# CoopWallet — Guía de despliegue y operación

**Estado:** borrador operativo. Repositorio confirmado: https://github.com/Blaze36/CoopWallet-Grupo2.  
**API LIVE:** https://coopwallet-api.onrender.com  
**Swagger LIVE:** https://coopwallet-api.onrender.com/swagger/index.html  
**Release v1.0.0:** https://github.com/Blaze36/CoopWallet-Grupo2/releases/tag/v1.0.0  
**Responsable:** Grupo 2 — Proyecto CoopWallet (prototipo académico), Honduras. Contacto: oliveravila3w@gmail.com.  
**Objetivo:** definir una secuencia reproducible y reversible. La entrega académica usará APK firmado y GitHub Release público; no se creará cuenta de Google Play por el fee obligatorio de US$25. Play es opcional y futura, y no se afirma aprobación.

## 1. Ambientes

| Ambiente | Propósito | Datos | Acceso |
|---|---|---|---|
| Desarrollo | Construcción y pruebas locales | Sintéticos | Equipo |
| Pruebas / staging | Integración, seguridad, usabilidad y demo | Sintéticos | Restringido |
| Producción | Servicio aprobado | Reales, tras autorización | Mínimo y auditado |

URL, dominios, regiones y responsables operativos: `[COMPLETAR]`. SQLite con EF Core 10 se utiliza en la demostración. PostgreSQL se recomienda para producción y su proveedor debe integrarse y validarse. No reutilizar secretos ni keystores entre ambientes.

## 2. Prerrequisitos

- Repositorio y solución reales: `[COMPLETAR RUTA INTERNA]`.
- SDK y runtime .NET 10 compatibles: `[COMPLETAR PARCHE EXACTO]`.
- Java 17, Gradle y Android SDK con `compileSdk 36`, `targetSdk 36`, `minSdk 26`; Google Play exige target API 36.
- SQLite con EF Core 10 para la demostración; suite portable sin presentarlo como destino de producción.
- PostgreSQL recomendado para producción: `[COMPLETAR PROVEEDOR, VERSIÓN Y HERRAMIENTAS]`.
- Certificado TLS y cadena de confianza válidas.
- Proveedor OTP aprobado y credenciales de prueba.
- Gestor de secretos y servicio de logs/métricas.
- Dispositivo Android de referencia: `[COMPLETAR MODELO Y VERSIÓN]`.
- Keystore de release y custodia: `[COMPLETAR RESPONSABLE]`.

## 3. Configuración y secretos

| Clave | Descripción | Valor |
|---|---|---|
| `ConnectionStrings__Primary` | SQLite demo o PostgreSQL producción | `[COMPLETAR EN GESTOR DE SECRETOS]` |
| `Jwt__Issuer` | Emisor esperado | `[COMPLETAR]` |
| `Jwt__Audience` | Audiencia esperada | `[COMPLETAR]` |
| `Jwt__SigningKey` | Clave privada de firma | `[COMPLETAR EN GESTOR DE SECRETOS]` |
| `Jwt__AccessTokenMinutes` | Debe ser 15 | `15` |
| `Otp__Provider` | SMTP configurable para OTP | `[COMPLETAR]` |
| `Otp__Secret` | Credencial SMTP | `[COMPLETAR EN GESTOR DE SECRETOS]` |
| `DemoMode__Enabled` | Exposición académica de códigos | `false` en producción |
| `Fcm__Enabled` | Notificaciones push opcionales | `[COMPLETAR]` |
| `Fcm__ProjectId` / token | Proyecto y credencial de servicio | `[COMPLETAR EN GESTOR DE SECRETOS]` |
| `Coop__TimeZone` | Zona del día cooperativo | `[COMPLETAR]` |
| `Coop__DailyFreeLimit` | Límite en Lps | `10000.00` |
| `Storage__Region` | Región de datos y respaldos | `[COMPLETAR]` |
| `Cors__AllowedOrigins` | Orígenes explícitos | `[COMPLETAR]` |

Nunca guardar estos valores en el repositorio, en documentación pública, en capturas ni en logs.

## 4. Base de datos

1. Verificar compatibilidad de migraciones con SQLite y PostgreSQL.
2. Ejecutar respaldo y registrar restaurativo previo.
3. Aplicar migraciones con una identidad de migración separada de la identidad de ejecución.
4. Para cambios destructivos, usar estrategia expand/contract: añadir, migrar lecturas/escrituras, validar y solo después retirar.
5. Ejecutar verificaciones de integridad y conciliación.
6. Registrar versión de esquema, migración, resultado y correlación.

No borrar historiales financieros para facilitar un rollback. Una reversión de aplicación no revierte automáticamente una migración destructiva.

## 5. Construcción y pruebas

Ejecutar desde la solución real, no desde `docs` ni desde `deliverables`:

```bash
dotnet restore <SOLUCION>
dotnet build <SOLUCION> -c Release
dotnet test <SOLUCION>
dotnet ef database update --project <INFRA> --startup-project <API> --environment <AMBIENTE>
dotnet publish <API> -c Release -o <ARTEFACTOS>
```

Android, desde el módulo real:

```bash
./gradlew test<variante>UnitTest
./gradlew connected<variante>AndroidTest
./gradlew lint<variante>
./gradlew assemble<variante>
```

`<SOLUCION>`, `<API>`, `<INFRA>`, `<AMBIENTE>`, `<ARTEFACTOS>` y las variantes son marcadores que deben sustituirse por rutas reales. No se afirma que estos comandos ya se hayan ejecutado.

Puertas mínimas:

- [ ] Unitarias e integrales aprobadas.
- [ ] Pruebas de rol/recurso, idempotencia, límite y concurrencia.
- [ ] Análisis estático y escaneo de secretos/dependencias.
- [ ] Logs sin datos sensibles.
- [ ] Migraciones validadas en ambos proveedores.
- [ ] Resultados y defectos registrados.

## 6. Publicación de la API

1. Empaquetar el artefacto inmutable y registrar checksum.
2. Inyectar configuración por ambiente desde el gestor de secretos.
3. Configurar TLS, timeouts, rate limits, CORS y health checks.
4. Ejecutar migración aprobada.
5. Desplegar con estrategia gradual o blue/green si la infraestructura lo permite.
6. Verificar `/health/live` y `/health/ready` sin exponer datos.
7. Ejecutar prueba de humo y observar errores/latencia.
8. Registrar versión, responsable, hora y plan de reversión.

Infraestructura/plataforma: `[COMPLETAR CONTENEDOR, ORQUESTADOR O SERVIDOR]`. No se presupone una tecnología de nube específica.

## 7. Aplicación Android

- Definir `applicationId`, versión, nombre y permisos reales: `[COMPLETAR]`.
- Compilar en release con Java 17, `compileSdk/targetSdk 36`, `minSdk 26`, ofuscación y configuración segura. Verificar el requisito target API 36 de Google Play.
- Firmar con keystore custodiado; nunca incluir contraseñas en el repositorio.
- Verificar que el APK/AAB no contenga secretos, URLs privadas ni datos de prueba.
- Probar instalación, actualización, login, OTP, biometría, transferencia, préstamo y PDF en dispositivos físicos.
- Revisar política de datos de la tienda y permisos declarados. FCM se incluye solo si existe `google-services.json` y configuración aprobada.
- Canal de distribución académico público: APK v1.0.0 https://github.com/Blaze36/CoopWallet-Grupo2/releases/download/v1.0.0/CoopWallet-v1.0.0.apk y Release https://github.com/Blaze36/CoopWallet-Grupo2/releases/tag/v1.0.0.
- No se creará una cuenta de Google Play por el fee obligatorio de US$25. Play es opcional y futura; no es requisito de la asignación y no se afirma aprobación.

## 8. Prueba de humo y verificación ejecutada

Resultado público verificado: aprobaron autenticación, cuentas, movimientos, transferencia OTP + idempotencia, PDF, préstamos, notificaciones, administración, refresh y logout. `GET /api/cuentas` sin token devolvió 401; `GET /api/admin/socios` con Socio devolvió 403; OpenAPI expone 39 paths con los alias requeridos. `dotnet test` Release: 51/51; Android: 19/19; lint: 0 errores; Release: 0 advertencias/errores. Suite .NET fechada 2026-11-28 11:28 (UTC-06:00), máquina NZXT; SO/parche exactos y ambiente Android: `[COMPLETAR ENTORNO]`.

Pasos de reproducción:

1. Login con datos sintéticos y OTP.
2. Refresh antes y después de 15 minutos; reuso de token.
3. Consulta de cuentas/aportaciones propias.
4. Transferencia dentro del límite con `Idempotency-Key`.
5. Segundo POST con la misma clave; verificar una sola operación.
6. Transferencia que excede HNL 10,000 por cuenta/día UTC; verificar `daily_limit_exceeded`.
7. Simulación personal 18%/36 y consumo 15%/24.
8. Decisión crediticia por OficialCreditos asignado.
9. Descarga de PDF propio y denegación de PDF ajeno.
10. Logs y auditoría sin secretos.

Evidencia .NET: `docs/evidence/api-tests.trx`. Captura real de Swagger: `docs/evidence/swagger-public.png`; URL https://coopwallet-api.onrender.com/swagger/index.html; fecha de captura `[COMPLETAR FECHA DE CAPTURA]`. Fecha del smoke `[COMPLETAR FECHA DEL SMOKE]`.

## 9. Observabilidad

- Logs estructurados con correlación, no cuerpos sensibles.
- Métricas: latencia, errores 4xx/5xx, tasa de login fallido, refresh reutilizado, OTP rechazado, transferencias y conciliación.
- Alertas con responsable y umbral: `[COMPLETAR]`.
- Trazas distribuidas solo si se aprueba y se eliminan datos sensibles.
- Reloj sincronizado y retención de logs `[COMPLETAR]`.

## 10. Respaldos y continuidad

| Parámetro | Valor |
|---|---|
| Frecuencia | `[COMPLETAR]` |
| Retención | `[COMPLETAR]` |
| Ubicación/región | `[COMPLETAR]` |
| Cifrado y custodia | `[COMPLETAR]` |
| RTO | `[COMPLETAR]` |
| RPO | `[COMPLETAR]` |
| Responsable | `[COMPLETAR]` |
| Última prueba de restauración | `[COMPLETAR FECHA Y EVIDENCIA]` |

Una restauración debe validar integridad, permisos, tokens, conciliación y conexión con proveedores antes de reanudar operaciones. El sistema de archivos gratuito de Render puede reiniciarse cuando el servicio queda inactivo; una base SQLite allí sirve para la demo, pero no garantiza persistencia de datos financieros reales. Para producción se recomienda PostgreSQL gestionado y respaldos verificables.

## 11. Reversión

- Aplicación: restaurar artefacto anterior compatible con el esquema.
- Base de datos: no usar `down` destructivo sin plan expand/contract.
- Android: retirar distribución o publicar corrección; no se puede revocar fácilmente una app instalada.
- Secretos: rotar ante compromiso y registrar incidente.
- Decisión de rollback: `[COMPLETAR RESPONSABLE Y CRITERIOS]`.

## 12. Lista go-live

- [x] API LIVE https://coopwallet-api.onrender.com y Swagger verificados; smoke público aprobado.
- [ ] `DemoMode` desactivado; SMTP/FCM declarados según configuración real.
- [ ] Política del límite y día cooperativo aprobados.
- [ ] Privacidad, jurisdicción, retenciones y proveedores revisados.
- [ ] Roles y matriz de autorización aprobados.
- [ ] Pruebas de seguridad y concurrencia sin defectos críticos/altos.
- [ ] Rendimiento y dispositivos medidos con evidencia.
- [ ] Respaldo y restauración comprobados.
- [ ] Runbook, monitoreo y contacto de incidentes listos.
- [ ] Demo y documentación académica completas.
- [ ] Aprobación técnica, legal y de negocio: `[COMPLETAR]`.

## 13. Estado de publicación y bloqueos operativos

La entrega académica cuenta con un APK v1.0.0 firmado y un GitHub Release público. No se creará una cuenta de Google Play por el fee obligatorio de US$25; Play es opcional y futura, no requerida, y no se afirma aprobación. La API y Swagger están LIVE.

Para una operación financiera real, no publicar mientras `DemoMode` pueda activarse en producción, falten `[COMPLETAR POLÍTICA]`, `[COMPLETAR PROVEEDOR]`, `[COMPLETAR JURISDICCIÓN]` o evidencia crítica. Repositorio y privacidad ya tienen URL confirmadas. El inventario final está en `ENTREGA.md`.
