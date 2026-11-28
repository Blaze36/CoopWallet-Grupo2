# CoopWallet — API verificada y contratos móviles

**Estado:** API pública **LIVE** y smoke test aprobado.  
**Base URL:** https://coopwallet-api.onrender.com  
**Swagger UI:** https://coopwallet-api.onrender.com/swagger/index.html  
**OpenAPI:** https://coopwallet-api.onrender.com/swagger/v1/swagger.json  
**Repositorio:** https://github.com/Blaze36/CoopWallet-Grupo2  
**Responsable:** Grupo 2 — Proyecto CoopWallet (prototipo académico), Honduras.  
**Soporte:** oliveravila3w@gmail.com.

> Prototipo académico simulado. No es un banco ni un servicio crediticio real. Los resultados de préstamos no constituyen oferta, aprobación ni contrato.

## 1. Stack y autenticación

- ASP.NET Core 10 / .NET 10 con Clean Architecture.
- EF Core 10 y SQLite en la demostración pública.
- JWT con access token de 15 minutos y refresh rotativo.
- Verificación de correo, bloqueo de cuenta y autorización por rol.
- Roles: `Socio`, `OficialCreditos`, `Administrador`.
- Rutas de negocio bajo `/api`, sin prefijo de versión.
- Moneda de respuesta: `HNL`; presentación local: Lps.
- `DemoMode` es explícito en el ambiente académico y no debe habilitarse con usuarios reales.

## 2. Rutas originales en español

Estas rutas se conservan y corresponden a la tabla publicada en `api/README.md`.

| Método | Endpoint | Acceso | Propósito / entrada principal |
|---|---|---|---|
| GET | `/` | Público | Nombre, versión y enlace de Swagger |
| GET | `/health/live` | Público | Liveness del proceso |
| GET | `/health/ready` | Público | Readiness SQLite; 503 si no está disponible |
| GET | `/swagger` | Público | Swagger UI |
| GET | `/swagger/v1/swagger.json` | Público | OpenAPI con esquema Bearer |
| POST | `/api/auth/registro` | Público | `memberNumber`, `fullName`, `email`, `password` |
| POST | `/api/auth/verificar` | Público | `email`, `code`; crea cuenta con saldo cero |
| POST | `/api/auth/login` | Público + rate limit | `email`, `password`; access/refresh tokens |
| POST | `/api/auth/refresh` | Público | `refreshToken`; rota y revoca el anterior |
| POST | `/api/auth/olvidar-contrasena` | Público | `email`; respuesta siempre genérica |
| POST | `/api/auth/restablecer-contrasena` | Público | `email`, `code`, `newPassword`; revoca sesiones |
| POST | `/api/auth/logout` | Público | `refreshToken`; revocación idempotente; 204 |
| GET | `/api/cuentas/mia` | Socio | Cuenta actual y saldo |
| GET | `/api/cuentas/mis-movimientos` | Socio | Movimientos propios paginados/filtrados |
| POST | `/api/transferencias/otp` | Socio | `destinationAccountNumber`, `amount`, `description` |
| POST | `/api/transferencias/{transferId}/confirmar` | Socio | Body `otp`; header `Idempotency-Key` obligatorio |
| GET | `/api/transferencias/{transferId}/recibo.pdf` | Socio | PDF de transferencia propia completada |
| GET | `/api/prestamos/simulacion` | Autenticado | `amount`, `termMonths`, `tipoPrestamo` |
| POST | `/api/prestamos/solicitudes` | Socio | `amount`, `termMonths`, `tipoPrestamo`, `purpose` |
| GET | `/api/prestamos/mis-solicitudes` | Socio | Solicitudes propias paginadas |
| GET | `/api/creditos/pendientes` | OficialCreditos / Administrador | Préstamos pendientes paginados |
| POST | `/api/creditos/solicitudes/{loanId}/decision` | OficialCreditos / Administrador | `approved`, `comment` obligatorio |
| GET | `/api/admin/miembros` | Administrador | Miembros con búsqueda/filtro/paginación |
| POST | `/api/admin/miembros/{memberId}/bloqueo` | Administrador | `isBlocked`, `reason` obligatorio; revoca sesiones |
| GET | `/api/admin/reportes/transacciones` | Administrador | Reporte de movimientos filtrado/paginado |
| GET | `/api/notificaciones/mias` | Autenticado | Notificaciones in-app paginadas |
| POST | `/api/notificaciones/{notificationId}/leida` | Autenticado | Marca notificación propia como leída; 204 |

## 3. Alias móviles y de asignatura

Las rutas originales siguen disponibles. Los siguientes alias aceptan los nombres de campos usados por Android y la asignatura, y cuentan con pruebas de integración dedicadas. En OpenAPI, los nombres de plantilla pueden aparecer como `{loanId}` o `{memberId}` en lugar de `{id}`; representan el mismo parámetro de ruta.

| Método | Endpoint | Acceso | Solicitud / respuesta móvil |
|---|---|---|---|
| POST | `/api/auth/register` | Público | `nombre`, `email`, `password`, `numeroSocio` |
| POST | `/api/auth/verify-email` | Público | `email`, `codigo` o `token` |
| POST | `/api/auth/login` | Público + rate limit | `email`, `password`; respuesta con `member` y `user` |
| POST | `/api/auth/refresh` | Público | `refreshToken` o `token` |
| POST | `/api/auth/forgot-password` | Público | `email` o `correo` |
| POST | `/api/auth/reset-password` | Público | `email`/`correo`, `codigo`/`token`, `nuevaPassword`/`password` |
| POST | `/api/auth/logout` | Público | `refreshToken` o `token`; 204 |
| GET | `/api/cuentas` | Socio | Arreglo JSON con `id`, `numeroCuenta`, `saldo`, `tipoCuenta=Ahorros`, `moneda=HNL`, `accountId` |
| GET | `/api/cuentas/{id}/movimientos` | Socio | `id` puede ser GUID propio o número de cuenta; `desde`, `hasta`, paginación |
| POST | `/api/transferencias/otp` | Socio | `cuentaOrigenId`, `cuentaDestinoId`, `monto`; devuelve `transferId`, `demoOtp` y alias en español |
| POST | `/api/transferencias` | Socio | `cuentaOrigenId`, `cuentaDestinoId`, `monto`, `otp`, `idempotencyKey`; header `Idempotency-Key` coincidente |
| GET | `/api/transferencias/{id}/comprobante` | Socio | Alias PDF del comprobante |
| POST | `/api/prestamos/simular` | Autenticado | `tipo`, `monto`, `meses` |
| GET | `/api/prestamos/solicitudes` | Socio / OficialCreditos | Socio: propias; OficialCreditos: pendientes |
| POST | `/api/prestamos/solicitudes` | Socio | `tipo`, `monto`, `meses`; propósito por defecto si se omite |
| PATCH | `/api/prestamos/solicitudes/{id}` | **Solo OficialCreditos** | `decision=Aprobada/Rechazada`, `comentario` |
| GET | `/api/admin/socios` | Administrador | Miembros paginados con alias en español |
| PATCH | `/api/admin/socios/{id}/bloqueo` | Administrador | `bloqueado`; motivo por defecto si se omite |
| GET | `/api/admin/transacciones` | Administrador | Reporte de transacciones filtrado/paginado |
| GET | `/api/notificaciones` | Autenticado | Notificaciones in-app paginadas |

### 3.1 Alias de respuesta

- Auth `member` y `user`: `id`, `numeroSocio`, `fullName`, `nombre`, `email`, `role`, `rol`.
- Cuentas: `id` es el número de cuenta y puede reutilizarse; `accountId` es el GUID.
- Movimientos: `id`, `monto`, `fecha`, `tipo`, `descripcion`, `estado=Completado`, `transferId`, además de campos originales.
- Transferencias: `transferId`, `monto`, `cuentaOrigenId`, `cuentaDestinoId`, `demoOtp` y campos del recibo.
- Préstamos: `id`, `tipo`, `tipoPrestamo`, `monto`, `meses`, `plazoMeses`, `estado`, `comentario`, `cuotaMensual`, `costoTotal`.
- Notificaciones: `title`, `mensaje`, `isRead`, `leida`, `createdAtUtc`, `fecha`.
- Administración: `id`, `numeroSocio`, `fullName`, `nombre`, `email`, `role`, `accountNumber`, `cuentaId`, `balance`, `isBlocked`, `bloqueado`.

## 4. Transferencia móvil en dos llamadas

Primero se crea el reto OTP:

```http
POST https://coopwallet-api.onrender.com/api/transferencias/otp
Authorization: Bearer [COMPLETAR ACCESS TOKEN]
Content-Type: application/json
```

```json
{
  "cuentaOrigenId": "[COMPLETAR CUENTA DE PRUEBA]",
  "cuentaDestinoId": "[COMPLETAR CUENTA DE PRUEBA]",
  "monto": 0.01
}
```

Después se confirma con el código y la clave idempotente:

```http
POST https://coopwallet-api.onrender.com/api/transferencias
Authorization: Bearer [COMPLETAR ACCESS TOKEN]
Idempotency-Key: [COMPLETAR CLAVE DEL INTENTO]
Content-Type: application/json
```

```json
{
  "cuentaOrigenId": "[COMPLETAR CUENTA DE PRUEBA]",
  "cuentaDestinoId": "[COMPLETAR CUENTA DE PRUEBA]",
  "monto": 0.01,
  "otp": "[COMPLETAR OTP DE PRUEBA]",
  "idempotencyKey": "[COMPLETAR CLAVE DEL INTENTO]"
}
```

- Si se omite `transferId`, la API resuelve el OTP pendiente no vencido que coincide con miembro, origen, destino y monto.
- El origen debe pertenecer al Socio autenticado.
- Destino admite GUID o número de cuenta.
- Repetir la misma clave devuelve el recibo original sin otro débito.

## 5. Reglas reales de transferencia

- Monto: HNL 0,01–50.000,00, máximo dos decimales.
- Límite: HNL 10.000 acumulados por cuenta origen y día UTC; se comprueba al crear el OTP y de nuevo atómicamente al confirmar.
- OTP: expira a los cinco minutos; cinco intentos incorrectos fallan la transferencia.
- Saldos con tokens de concurrencia EF Core.
- Débito, crédito, movimientos, estado e idempotencia se guardan en una transacción SQLite con reintentos de concurrencia acotados.
- `Idempotency-Key` pertenece al remitente; reutilizarla para otra transferencia devuelve 409.
- Los comprobantes conservan los saldos del momento de confirmación.

## 6. Filtros de movimientos y reportes

`GET /api/cuentas/mis-movimientos` acepta:

- `pageNumber` por defecto 1; `pageSize` por defecto 20, máximo 100.
- `type`: `deposit`, `debit`, `credit`, `transferDebit`, `transferCredit`, `loanDisbursement`, `adjustment`.
- `fromUtc`, `toUtc`: rango ISO-8601 inclusivo; `fromUtc <= toUtc`.

El reporte administrativo también acepta `memberNumber` y `accountNumber`. El filtro de miembros acepta `search`, `blocked` y `role`.

## 7. Préstamos

| Tipo | Plazo | Tasa anual fija | Comisión |
|---|---:|---:|---:|
| `personal` | 6–36 meses | 18% | HNL 0 |
| `consumo` | 6–24 meses | 15% | HNL 0 |

- Monto: HNL 500–100.000.
- La simulación devuelve `tipoPrestamo`, `plazoMeses`, `tasaInteresAnual`, `comisiones`, `cuotaMensual`, `costoTotal`, `totalIntereses`, `schedule` y una advertencia de prototipo.
- `costoTotal` = capital + intereses.
- La aprobación registra un crédito de desembolso y su movimiento contable de forma atómica.

## 8. Autenticación y errores

- Contraseñas con PBKDF2 de ASP.NET Identity, formato V3.
- Registro exige al menos ocho caracteres, mayúscula, minúscula, dígito y carácter especial.
- Cinco logins fallidos bloquean la cuenta durante 15 minutos.
- Se exige verificación de correo antes del login.
- Cada solicitud JWT vuelve a comprobar existencia, bloqueo, verificación y rol actual.
- Bloqueo administrativo y restablecimiento de contraseña revocan sesiones refresh.
- Login: cinco intentos por minuto por IP; tráfico global: 120 solicitudes por minuto por IP.

Cuerpo de error estándar:

```json
{
  "error": {
    "code": "insufficient_balance",
    "message": "Saldo insuficiente para la transferencia."
  },
  "traceId": "[COMPLETAR TRACE ID]"
}
```

| HTTP | Código | Uso |
|---:|---|---|
| 400 | `validation_error` | Entrada inválida |
| 401 | `unauthorized` / `invalid_credentials` | Sesión o credenciales |
| 401 | `invalid_otp` | OTP inválido |
| 403 | `forbidden` / `email_not_verified` | Permiso o verificación |
| 404 | `not_found` | Recurso no encontrado |
| 409 | `idempotency_key_reused` / `concurrency_conflict` | Conflicto de clave o concurrencia |
| 422 | `insufficient_balance` / `daily_limit_exceeded` | Regla financiera |
| 429 | `rate_limited` | Límite de solicitudes |
| 500 | `internal_error` | Error interno controlado |

## 9. Configuración relevante

| Clave | Valor por defecto | Nota |
|---|---|---|
| `Jwt:Key` | vacío | Obligatoria en Production; mínimo 32 caracteres |
| `Jwt:Issuer` | `CoopWallet` | Emisor |
| `Jwt:Audience` | `CoopWalletClient` | Audiencia |
| `Jwt:AccessTokenMinutes` | 15 | Rango 1–60 |
| `Jwt:RefreshTokenDays` | 7 | Rango 1–90 |
| `ConnectionStrings:Sqlite` | vacío | Sobrescribe `Database:Path` |
| `Database:Path` | `coopwallet.db` | Docker usa `/tmp/coopwallet.db` |
| `DemoMode:Enabled` | true | Comportamiento académico explícito |
| `Seed:Enabled` | true | Siembra solo si no hay miembros |
| `Smtp:*` | vacío | SMTP opcional |
| `Fcm:Enabled` | false | Hook HTTP FCM opcional |
| `Cors:AllowedOrigins` | orígenes locales | Configurar orígenes reales |
| `Swagger:Enabled` | true | Swagger UI y JSON |

Las variables de entorno usan doble guion bajo, por ejemplo `DemoMode__Enabled=false`.

## 10. DemoMode, SMTP y FCM

Con `DemoMode=true`, el ambiente académico puede devolver `demoVerificationCode` y `demoOtp`, y persiste códigos de demostración como notificaciones in-app. No se requiere SMTP ni Firebase para ese flujo.

Con `DemoMode=false`, no se exponen códigos. SMTP solo se usa con host y remitente configurados; sin SMTP se registra que el correo **no fue enviado**. FCM requiere `ProjectId`, un token OTP de corta duración preemitido y `FcmToken` en el miembro. No se afirma entrega final de correo ni visualización del push.

**Nunca habilitar DemoMode con usuarios reales.**

## 11. Verificación realizada

- API pública LIVE: https://coopwallet-api.onrender.com.
- Swagger LIVE: https://coopwallet-api.onrender.com/swagger/index.html.
- Smoke test público aprobado: autenticación, cuentas, movimientos, transferencia OTP + idempotencia, PDF, préstamos, notificaciones, administración, refresh y logout.
- `GET /api/cuentas` sin token: **HTTP 401** verificado.
- `GET /api/admin/socios` con token válido de Socio: **HTTP 403** verificado.
- OpenAPI público: **39 paths**, con todos los alias de negocio requeridos.
- `dotnet test` en Release: **51/51 aprobados**.
- Android: **19/19** pruebas unitarias aprobadas; lint **0 errores**; Release **0 advertencias/errores**.
- APK v1.0.0 firmado con v2/v3 y alineación de 16 KB.
- Suite .NET ejecutada el **2026-11-28 a las 11:28 (UTC-06:00)** en la máquina NZXT, según `docs/evidence/api-tests.trx`.
- SO y parche exacto de .NET: `[COMPLETAR]`; fecha y entorno de las pruebas Android: `[COMPLETAR]`.
- Fecha del smoke público: `[COMPLETAR FECHA DEL SMOKE]`.
- Captura real de Swagger: `docs/evidence/swagger-public.png`; URL https://coopwallet-api.onrender.com/swagger/index.html; fecha de captura `[COMPLETAR FECHA DE CAPTURA]`.
- Cobertura: no reportada; no se inventará un porcentaje.
- Evidencia en emulador/dispositivo físico: `[COMPLETAR]`.

## 12. Distribución pública

- Release v1.0.0: https://github.com/Blaze36/CoopWallet-Grupo2/releases/tag/v1.0.0
- APK: https://github.com/Blaze36/CoopWallet-Grupo2/releases/download/v1.0.0/CoopWallet-v1.0.0.apk
- Google Play: no se creará cuenta por el fee obligatorio de US$25; es opcional y futura, no requerida para la asignación.

## 13. Límites operativos

Render puede iniciar en frío tras inactividad y el filesystem/SQLite es efímero ante redespliegues o reemplazo de instancias. Esta configuración es adecuada para la demo académica, no para almacenamiento durable de datos financieros reales. Producción recomendada: PostgreSQL gestionado, secretos administrados, SMTP/push aprobados, respaldos, monitoreo y auditoría.
