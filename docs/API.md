# CoopWallet — Contrato de API

**Estado:** borrador técnico; la API planificada aún debe verificarse.  
**Curso:** PMO-0602 Programación Móvil I · Grupo 2 · Proyecto 8.  
**Repositorio:** https://github.com/Blaze36/CoopWallet-Grupo2  
**Privacidad:** https://blaze36.github.io/CoopWallet-Grupo2/privacy.html  
**Base URL planificada:** `https://coopwallet-api.onrender.com` `[PENDIENTE DE VERIFICACIÓN]`  
**Stack:** Android Java 17 + MVVM · ASP.NET Core 10 · EF Core 10 SQLite para demo; PostgreSQL recomendado para producción.  
**Versión de contrato:** `/api/v1`

> La API es la autoridad de negocio. Android puede mostrar un cálculo informativo, pero nunca sustituye la validación de propiedad, límites, tasas, plazos, saldo o estados que realiza el servidor.

## 1. Convenciones generales

- Formato JSON UTF-8; importes como cadenas o números JSON con precisión decimal acordada. No usar `double` para dinero.
- Moneda funcional: `LPS` en contratos; presentación: `Lps.`.
- Fechas ISO 8601 en UTC; el día cooperativo y su zona horaria se configuran con `[COMPLETAR ZONA HORARIA Y REGLA DE CORTE]`.
- Identificadores internos opacos; no se aceptan ni devuelven números de cuenta completos salvo que una política aprobada lo requiera.
- Autorización: `Authorization: Bearer <access_token>`.
- Correlación: `X-Correlation-ID`; el servidor lo genera o valida y lo devuelve.
- POST financieros: `Idempotency-Key` obligatoria. La clave pertenece al usuario y endpoint.
- Respuestas de error estables; no revelar si un recurso pertenece a otro usuario.
- Paginación por cursor en historiales. Tamaño propuesto: 20, máximo 50; confirmar en implementación.

## 2. Autenticación y roles

| Elemento | Regla |
|---|---|
| Access token | JWT firmado, vigencia de 15 minutos |
| Refresh token | Opaco, hash en servidor, rotación y revocación por familia |
| OTP | SMTP configurable; sin SMTP, `DemoMode` explícito solo para demo. Hash, propósito, expiración e intentos; parámetros `[COMPLETAR]` |
| Biometría | Local en Android; no se envía plantilla biométrica al servidor |
| Roles | `Socio`, `OficialCreditos`, `Administrador` |

| Operación | Socio | OficialCreditos | Administrador |
|---|---:|---:|---:|
| Cuentas/aportaciones propias | Sí | Solo si también es Socio y es propietario | No implícito |
| Transferencia | Cuenta propia | No por rol crediticio | No implícito |
| Solicitud/simulación de préstamo | Sí | Sí | No implícito |
| Decisión crediticia | No | Asignada | No por rol administrativo |
| Gestión de miembros/roles | No | No | Sí |
| Auditoría | No | Eventos de su función si se aprueba | Sí |

> Una persona puede tener varias funciones, pero cada permiso se evalúa de forma independiente. El rol enviado por el cliente no se utiliza como autoridad.

## 3. Endpoints

### 3.1 Autenticación

| Método | Ruta | Acceso | Descripción |
|---|---|---|---|
| POST | `/api/v1/auth/login` | Público | Credenciales; devuelve reto OTP, no tokens definitivos |
| POST | `/api/v1/auth/otp/verify` | Público + reto | Verifica OTP y emite pareja de tokens |
| POST | `/api/v1/auth/refresh` | Refresh token | Rota refresh y emite access nuevo |
| POST | `/api/v1/auth/logout` | Sesión | Revoca refresh actual |
| POST | `/api/v1/auth/logout-all` | Sesión | Revoca todas las sesiones del usuario |
| POST | `/api/v1/auth/biometric/challenge` | Autenticado | Reto corto para desbloqueo local |
| POST | `/api/v1/auth/biometric/verify` | Autenticado + reto | Verifica prueba local; no recibe biometría |
| GET | `/api/v1/me` | Autenticado | Perfil mínimo, roles y estado |

### 3.2 Cuentas y aportaciones

| Método | Ruta | Acceso | Descripción |
|---|---|---|---|
| GET | `/api/v1/accounts` | Socio/propietario | Cuentas del usuario autenticado |
| GET | `/api/v1/accounts/{accountId}` | Propietario | Detalle y saldo |
| GET | `/api/v1/accounts/{accountId}/contributions` | Propietario | Historial paginado |
| GET | `/api/v1/accounts/{accountId}/contributions/{contributionId}` | Propietario | Detalle |
| POST | `/api/v1/admin/contributions` | Administrador | Registra aportación con evidencia y auditoría |

### 3.3 Transferencias

| Método | Ruta | Acceso | Descripción |
|---|---|---|---|
| POST | `/api/v1/transfers` | Socio/cuenta propia | Ejecuta de forma idempotente |
| GET | `/api/v1/transfers` | Socio/propietario | Historial |
| GET | `/api/v1/transfers/{transferId}` | Propietario | Detalle y estado |
| GET | `/api/v1/transfers/{transferId}/receipt.pdf` | Propietario | Comprobante autorizado |
| POST | `/api/v1/admin/transfers/{transferId}/reversal` | Administrador | Solicita reversión motivada; no edita historial |

### 3.4 Préstamos

| Método | Ruta | Acceso | Descripción |
|---|---|---|---|
| GET | `/api/v1/loans/products` | Autenticado | Catálogo y reglas vigentes |
| POST | `/api/v1/loans/simulations` | Socio/OficialCreditos | Simula sin crear aprobación |
| POST | `/api/v1/loans` | Socio | Crea solicitud idempotente |
| GET | `/api/v1/loans` | Socio/propietario | Solicitudes propias |
| GET | `/api/v1/loans/{loanId}` | Propietario/asignado | Expediente y plan |
| GET | `/api/v1/loan-workqueue` | OficialCreditos | Bandeja asignada |
| POST | `/api/v1/loans/{loanId}/decision` | OficialCreditos | Aprueba/rechaza con motivo y versión |
| POST | `/api/v1/loans/{loanId}/payments` | Socio/propietario | Registra pago idempotente |

### 3.5 Administración y operación

| Método | Ruta | Acceso | Descripción |
|---|---|---|---|
| GET | `/api/v1/admin/members` | Administrador | Miembros y estado |
| PATCH | `/api/v1/admin/members/{memberId}/roles` | Administrador | Cambio de roles auditado |
| GET | `/api/v1/admin/audit-events` | Administrador | Auditoría paginada |
| GET | `/health/live` | Operador | Proceso vivo |
| GET | `/health/ready` | Operador | Dependencias listas; sin datos sensibles |

## 4. Login, OTP y refresh

### 4.1 Solicitud de login

```http
POST /api/v1/auth/login
Content-Type: application/json
X-Correlation-ID: [COMPLETAR CORRELACIÓN]
```

```json
{
  "username": "[COMPLETAR USUARIO DE PRUEBA]",
  "password": "[COMPLETAR CONTRASEÑA DE PRUEBA]",
  "deviceId": "[COMPLETAR IDENTIFICADOR DE DISPOSITIVO]"
}
```

Respuesta propuesta:

```json
{
  "challengeId": "[COMPLETAR]",
  "purpose": "LOGIN",
  "expiresInSeconds": 0,
  "maskedDestination": "[COMPLETAR CANAL ENMASCARADO]",
  "resendAfterSeconds": 0
}
```

Los valores de expiración y reenvío se fijan en `[COMPLETAR PARÁMETROS APROBADOS]`. SMTP es configurable y no se afirma entrega si no está configurado. `DemoMode` puede exponer códigos únicamente con activación explícita para la demostración académica; debe permanecer desactivado en producción. No registrar contraseñas, OTP ni destino completo.

### 4.2 Verificación y tokens

```json
{
  "challengeId": "[COMPLETAR]",
  "code": "[COMPLETAR OTP DE PRUEBA]"
}
```

```json
{
  "accessToken": "[COMPLETAR]",
  "accessTokenExpiresIn": 900,
  "refreshToken": "[COMPLETAR]",
  "tokenType": "Bearer"
}
```

- El access token contiene `sub`, `iss`, `aud`, `exp`, `iat`, `jti` y roles mínimos.
- El refresh token no se decodifica en el cliente; se trata como opaco.
- Una rotación válida revoca el refresh anterior. Un reuso revoca toda la familia.
- Android serializa las renovaciones para evitar consumir el mismo token en paralelo.
- Logout, cambio de contraseña, desactivación y cambios sensibles de rol invalidan sesiones según `[COMPLETAR POLÍTICA DE REVOCACIÓN]`.

## 5. Transferencias

### 5.1 Solicitud

```http
POST /api/v1/transfers
Authorization: Bearer [COMPLETAR]
Idempotency-Key: [COMPLETAR CLAVE ÚNICA DEL INTENTO]
X-Correlation-ID: [COMPLETAR]
Content-Type: application/json
```

```json
{
  "sourceAccountId": "[COMPLETAR ID INTERNO]",
  "destinationAccountId": "[COMPLETAR ID INTERNO]",
  "amount": "0.00",
  "currency": "LPS",
  "note": "[COMPLETAR CONCEPTO OPCIONAL]"
}
```

Reglas:

1. La cuenta origen pertenece al Socio autenticado y está activa.
2. La cuenta destino existe, está activa y admite transferencias.
3. El monto es positivo, tiene precisión permitida y no supera el saldo disponible.
4. El acumulado diario gratuito es hasta `Lps. 10,000.00`.
5. La API calcula el día cooperativo, el acumulado y el remanente. El cliente solo despliega el resultado.
6. La comisión dentro del límite es `Lps. 0.00`. No se inventa una tarifa para el exceso.
7. Decisión conservadora propuesta: si la operación excede el remanente, se rechaza con `DAILY_FREE_LIMIT` hasta aprobar la política de exceso.
8. La validación, reserva idempotente, débito, crédito y auditoría ocurren en una transacción protegida contra concurrencia.

### 5.2 Respuesta

```json
{
  "transferId": "[COMPLETAR]",
  "status": "COMPLETED",
  "amount": "0.00",
  "fee": "0.00",
  "currency": "LPS",
  "completedAt": "[COMPLETAR FECHA ISO]",
  "receiptAvailable": true
}
```

Estados propuestos: `PENDING`, `COMPLETED`, `FAILED`, `REVERSED`. Solo `COMPLETED` genera comprobante definitivo y consume el límite, salvo reversión aprobada.

### 5.3 Idempotencia

- Misma clave + mismo hash canónico: devuelve la respuesta almacenada.
- Misma clave + cuerpo distinto: `409 IDEMPOTENCY_MISMATCH`.
- Clave vencida: se elimina la reserva técnica, nunca la transferencia.
- Retención inicial de reserva: 24 horas, sujeta a `[COMPLETAR RETENCIÓN APROBADA]`.
- El cliente conserva la clave al reintentar la misma intención y crea una nueva para otra operación.

## 6. Préstamos

| Producto | Tasa anual máxima | Plazo máximo |
|---|---:|---:|
| Personal | 18% | 36 meses |
| Consumo | 15% | 24 meses |

Simulación informativa con amortización fija propuesta:

```text
tasaMensual = tasaAnual / 12
cuota = monto * tasaMensual / (1 - (1 + tasaMensual)^(-plazoMeses))
```

- Si `tasaMensual = 0`, la cuota es `monto / plazoMeses`.
- Se usa precisión decimal y se documenta la política de redondeo de la última cuota.
- El total incluye intereses; no se presenta como aprobación ni como costo único sin explicación.
- La solicitud queda `PENDING_REVIEW`.
- La decisión del OficialCreditos incluye `expectedVersion`, decisión y motivo; una versión obsoleta devuelve conflicto.
- Tasa/plazo se validan contra el catálogo del servidor; el cliente no puede modificarlos para eludir reglas.

## 7. Errores

```json
{
  "code": "BUSINESS_RULE_VIOLATION",
  "message": "Mensaje comprensible para el usuario",
  "fieldErrors": {
    "amount": ["Monto inválido"]
  },
  "correlationId": "[COMPLETAR]"
}
```

| HTTP | Código | Uso |
|---:|---|---|
| 400 | `INVALID_REQUEST` | JSON o contrato inválido |
| 401 | `AUTHENTICATION_REQUIRED` | Token ausente/inválido |
| 401 | `OTP_INVALID` | Código incorrecto o vencido |
| 403 | `FORBIDDEN` | Rol no permitido |
| 404 | `RESOURCE_NOT_FOUND` | Recurso inexistente o no visible |
| 409 | `IDEMPOTENCY_MISMATCH` | Clave reutilizada con otra carga |
| 409 | `STATE_CONFLICT` | Estado no permite la transición |
| 409 | `VERSION_CONFLICT` | Expediente modificado |
| 422 | `DAILY_FREE_LIMIT` | Excede remanente bajo política conservadora |
| 422 | `INSUFFICIENT_FUNDS` | Saldo insuficiente |
| 422 | `LOAN_TERM_NOT_ALLOWED` | Plazo fuera del máximo |
| 422 | `LOAN_RATE_NOT_ALLOWED` | Tasa fuera del máximo |
| 429 | `RATE_LIMITED` | Demasiados intentos |

## 8. Comprobante PDF

- Generado por la API; el cliente no construye evidencia financiera.
- Incluye cooperativa, tipo de operación, fecha/hora, monto, moneda, origen/destino enmascarados, estado y referencia interna.
- No incluye tokens, contraseñas, OTP ni datos biométricos.
- Tipo MIME `application/pdf`; nombre de archivo seguro.
- Se autoriza por propiedad y se audita la emisión.
- Política de caché y retención: `[COMPLETAR]`.

## 9. Pruebas de contrato mínimas

- [ ] Login responde reto, no access token antes del OTP.
- [ ] Refresh rotativo y reuso de token.
- [ ] Socio no accede a recursos ajenos.
- [ ] Transferencia idempotente y límite con dos solicitudes concurrentes.
- [ ] Plazos 36/37 y 24/25; tasas 18% y 15%.
- [ ] Decisión crediticia con versión y motivo.
- [ ] PDF propio permitido y ajeno denegado.
- [ ] Errores no filtran existencia de cuentas ni secretos.
- [ ] Suite documentada en SQLite para demo y en PostgreSQL cuando el proveedor de producción esté integrado.

## 10. Pendientes de publicación

`[VERIFICAR https://coopwallet-api.onrender.com]`, `[COMPLETAR EMISOR JWT]`, `[COMPLETAR AUDIENCIA]`, `[COMPLETAR ZONA HORARIA]`, `[COMPLETAR PARÁMETROS OTP]`, `[COMPLETAR POLÍTICA DEL EXCESO]`, `[COMPLETAR RETENCIONES]` y `[COMPLETAR EVIDENCIA DE CONTRATO]`.
