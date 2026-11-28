# CoopWallet API

ASP.NET Core 10 / .NET 10 academic prototype for a cooperative wallet. It implements Clean Architecture, EF Core SQLite, JWT authentication, role-based authorization, account lockout, rotating refresh tokens, verified registration, OTP-protected transfers, idempotent ledger movements, simulated loans, officer review, administrator reports, PDF receipts, and persistent in-app notifications.

**This is a simulated academic prototype, not a bank or a real lending service. Loan results are not an offer, approval, or credit contract.**

## Projects

| Project | Responsibility | Dependencies |
|---|---|---|
| `CoopWallet.Domain` | Entities, enums, business constants | None |
| `CoopWallet.Application` | Use cases, DTOs, repository/service ports | Domain |
| `CoopWallet.Infrastructure` | EF Core SQLite, JWT, Identity password hasher, SMTP, FCM hook, PDF | Application |
| `CoopWallet.Api` | Controllers, middleware, DI composition, Swagger, health | Application + Infrastructure |
| `CoopWallet.Tests` | xUnit unit and HTTP integration tests | All projects |

Solution: `CoopWallet.slnx` (.NET 10 solution format).

## Requirements

- .NET SDK 10.0 or newer.
- Docker is optional.
- SQLite is embedded; no database server is required.

## Run locally

From `C:\Users\Oliver\Documents\CoopWallet\api`:

```powershell
dotnet restore CoopWallet.slnx
dotnet build CoopWallet.slnx
dotnet run --project CoopWallet.Api --urls http://localhost:5080
```

Open:

- Swagger: <http://localhost:5080/swagger>
- Liveness: <http://localhost:5080/health/live>
- Readiness: <http://localhost:5080/health/ready>

On first startup, EF migrations are applied automatically. If `Seed:Enabled=true` and the database contains no members, verified demo users are inserted. The default local database is `coopwallet.db` under the process working directory and is excluded by `.gitignore`.

In Development, an ephemeral random JWT signing key is generated in memory when `Jwt:Key` is empty. This avoids committing a secret but invalidates access tokens after restart. Production requires a configured key and fails fast without one.

### Configure a JWT key without committing it

PowerShell environment variable for the current process:

```powershell
$rng = [System.Security.Cryptography.RandomNumberGenerator]::Create()
$bytes = New-Object byte[] 32
$rng.GetBytes($bytes)
$env:Jwt__Key = [BitConverter]::ToString($bytes).Replace('-', '').ToLowerInvariant()
dotnet run --project CoopWallet.Api --urls http://localhost:5080
```

Alternatively use .NET user secrets:

```powershell
dotnet user-secrets init --project CoopWallet.Api
dotnet user-secrets set "Jwt:Key" "<random-value-at-least-32-characters>" --project CoopWallet.Api
```

`Jwt:AccessTokenMinutes` is constrained to 1–60 and defaults to 15. Refresh lifetime defaults to seven days.

## Test and smoke test

```powershell
dotnet test CoopWallet.slnx
.\scripts\smoke-test.ps1 -BaseUrl http://localhost:5080
```

The smoke script expects a running API with a freshly seeded database. It exercises the mobile-compatible aliases: authentication, paginated account items, filtered movements, loan simulation, two-call OTP transfer, idempotent confirmation, PDF comprobante, notifications, officer/admin aliases, transaction report, refresh rotation, and logout. It transfers HNL 100 between the two demo accounts.

With the API stopped, you can apply migrations explicitly:

```powershell
dotnet tool restore
dotnet ef database update --project CoopWallet.Infrastructure --startup-project CoopWallet.Api
```

To reset a local demo database, stop the API and delete `coopwallet.db` (plus `-wal`/`-shm` if present), then restart. Seeding is additive and non-destructive; it does not overwrite existing members.

## Seeded demo accounts

All demo users are verified.

| Role | Email | Password | Member number |
|---|---|---|---|
| Socio | `socio@coopwallet.test` | `Socio123!` | `SOC-0001` |
| Socio (destination) | `socio2@coopwallet.test` | `Socio123!` | `SOC-0002` |
| OficialCreditos | `oficial@coopwallet.test` | `Oficial123!` | `OFI-0001` |
| Administrador | `admin@coopwallet.test` | `Admin123!` | `ADM-0001` |

| Account | Owner | Opening seeded balance |
|---|---|---:|
| `001-000001` | Socio | HNL 4,000.00 |
| `001-000002` | Socio 2 | HNL 3,000.00 |

The seed also contains four sample movements, one pending HNL 5,000 personal loan over 12 months, and a welcome notification. Credit/admin staff have user records but no member account.

## DemoMode and external delivery

`DemoMode:Enabled=true` is the academic default in `appsettings.json` and is explicitly enabled by the Render template. The API logs a prominent warning at startup.

When enabled:

- `POST /api/auth/registro` returns `demoVerificationCode`.
- `POST /api/transferencias/otp` returns `demoOtp`.
- Demo verification/transfer codes are also persisted as in-app notifications.
- Password-reset codes are written to logs and the member's in-app notifications; the forgot-password response remains generic.
- No SMTP or Firebase credential is required for the demo flow.

When disabled:

- Registration and reset responses do not expose codes.
- SMTP is used only when `Smtp:Host` and `Smtp:FromAddress` are configured.
- Without SMTP, the logging email sender records that mail was **not sent**.
- In-app notifications are still persisted.

**Never enable DemoMode for real users. Do not interpret log/SMTP/FCM messages as proof of final email or device delivery.**

## Endpoint table

Public demo API: `https://coopwallet-api.onrender.com`. Swagger: `https://coopwallet-api.onrender.com/swagger/index.html`. Set `API_BASE_URL`/Postman `baseUrl` to this URL for the deployed environment. All business routes use `/api`.

| Method | Endpoint | Auth | Purpose / key input |
|---|---|---|---|
| GET | `/` | Public | Service name, version, Swagger link |
| GET | `/health/live` | Public | Process liveness |
| GET | `/health/ready` | Public | SQLite readiness; 503 when unavailable |
| GET | `/swagger` | Public | Swagger UI |
| GET | `/swagger/v1/swagger.json` | Public | OpenAPI document with Bearer scheme |
| POST | `/api/auth/registro` | Public | `memberNumber`, `fullName`, `email`, `password` |
| POST | `/api/auth/verificar` | Public | `email`, six-digit `code`; creates a zero-balance account |
| POST | `/api/auth/login` | Public + rate limit | `email`, `password`; returns access/refresh tokens |
| POST | `/api/auth/refresh` | Public | `refreshToken`; rotates and revokes previous token |
| POST | `/api/auth/olvidar-contrasena` | Public | `email`; always generic response |
| POST | `/api/auth/restablecer-contrasena` | Public | `email`, `code`, `newPassword`; revokes sessions |
| POST | `/api/auth/logout` | Public | `refreshToken`; idempotent revocation; 204 |
| GET | `/api/cuentas/mia` | Socio | Current member account and balance |
| GET | `/api/cuentas/mis-movimientos` | Socio | Paginated/filterable own movements |
| POST | `/api/transferencias/otp` | Socio | `destinationAccountNumber`, `amount`, `description` |
| POST | `/api/transferencias/{transferId}/confirmar` | Socio | Body `otp`; required `Idempotency-Key` header |
| GET | `/api/transferencias/{transferId}/recibo.pdf` | Socio | PDF receipt for own completed transfer |
| GET | `/api/prestamos/simulacion` | Any authenticated role | `amount`, `termMonths`, `tipoPrestamo` |
| POST | `/api/prestamos/solicitudes` | Socio | `amount`, `termMonths`, `tipoPrestamo`, `purpose` |
| GET | `/api/prestamos/mis-solicitudes` | Socio | Paginated own applications |
| GET | `/api/creditos/pendientes` | OficialCreditos / Administrador | Paginated pending loans |
| POST | `/api/creditos/solicitudes/{loanId}/decision` | OficialCreditos / Administrador | `approved`, required `comment` |
| GET | `/api/admin/miembros` | Administrador | Search/filter/paginated members |
| POST | `/api/admin/miembros/{memberId}/bloqueo` | Administrador | `isBlocked`, required `reason`; revokes sessions |
| GET | `/api/admin/reportes/transacciones` | Administrador | Filtered/paginated ledger report |
| GET | `/api/notificaciones/mias` | Any authenticated role | Paginated in-app notifications |
| POST | `/api/notificaciones/{notificationId}/leida` | Any authenticated role | Mark own notification read; 204 |

### Mobile/assignment-compatible aliases

The original routes remain available. The following exact aliases accept the Android/assignment field names and are covered by dedicated integration tests:

| Method | Endpoint | Auth | Mobile request / response |
|---|---|---|---|
| POST | `/api/auth/register` | Public | `nombre`, `email`, `password`, `numeroSocio` |
| POST | `/api/auth/verify-email` | Public | `email`, `codigo` or `token` |
| POST | `/api/auth/login` | Public + rate limit | `email`, `password`; response includes `member` and `user` |
| POST | `/api/auth/refresh` | Public | `refreshToken` or `token` |
| POST | `/api/auth/forgot-password` | Public | `email` or `correo` |
| POST | `/api/auth/reset-password` | Public | `email`/`correo`, `codigo`/`token`, `nuevaPassword`/`password` |
| POST | `/api/auth/logout` | Public | `refreshToken` or `token`; 204 |
| GET | `/api/cuentas` | Socio | Paginated object with `items`: each account has `id` (account number), `numeroCuenta`, `saldo`, `tipoCuenta=Ahorros`, `moneda=HNL`, `accountId` |
| GET | `/api/cuentas/{id}/movimientos` | Socio | `id` may be own GUID or account number; `desde`, `hasta`, pagination |
| POST | `/api/transferencias/otp` | Socio | `cuentaOrigenId`, `cuentaDestinoId`, `monto`; returns `transferId`, `demoOtp`, Spanish account aliases |
| POST | `/api/transferencias` | Socio | `cuentaOrigenId`, `cuentaDestinoId`, `monto`, `otp`, `idempotencyKey`; required matching `Idempotency-Key` header |
| GET | `/api/transferencias/{id}/comprobante` | Socio | PDF receipt alias |
| POST | `/api/prestamos/simular` | Authenticated | `tipo`, `monto`, `meses` |
| GET | `/api/prestamos/solicitudes` | Socio / OficialCreditos | Socio: own applications; OficialCreditos: pending applications |
| POST | `/api/prestamos/solicitudes` | Socio | `tipo`, `monto`, `meses`; purpose defaults when omitted |
| PATCH | `/api/prestamos/solicitudes/{id}` | **OficialCreditos only** | `decision=Aprobada/Rechazada`, `comentario` |
| GET | `/api/admin/socios` | Administrador | Paginated members with Spanish aliases |
| PATCH | `/api/admin/socios/{id}/bloqueo` | Administrador | `bloqueado`; reason defaults when omitted |
| GET | `/api/admin/transacciones` | Administrador | Filtered/paginated transaction report |
| GET | `/api/notificaciones` | Authenticated | Paginated in-app notifications |

#### Mobile response aliases

- Auth `member` and `user`: `id`, `numeroSocio`, `fullName`, `nombre`, `email`, `role`, `rol`.
- Accounts: `GET /api/cuentas` returns `{ items, pageNumber, pageSize, totalItems, totalPages, hasPreviousPage, hasNextPage }`, not a raw array. Within `items`, `id` is the account number and can be reused in movement/transfer calls; `accountId` is also provided as the GUID.
- Movements: `id`, `monto`, `fecha`, `tipo`, `descripcion`, `estado=Completado`, `transferId`, plus existing English fields.
- Transfers: `transferId`, `monto`, `cuentaOrigenId`, `cuentaDestinoId`, `demoOtp`, and receipt fields.
- Loans: `id`, `tipo`, `tipoPrestamo`, `monto`, `meses`, `plazoMeses`, `estado` (`Pendiente`, `Aprobada`, `Rechazada`), `comentario`, `cuotaMensual`, `costoTotal`.
- Notifications: `title`, `mensaje`, `isRead`, `leida`, `createdAtUtc`, `fecha`.
- Admin members: `id`, `numeroSocio`, `fullName`, `nombre`, `email`, `role`, `accountNumber`, `cuentaId`, `balance`, `isBlocked`, `bloqueado`.

#### Two-call mobile transfer

```json
POST /api/transferencias/otp
{
  "cuentaOrigenId": "001-000001",
  "cuentaDestinoId": "001-000002",
  "monto": 100
}
```

Use the returned `demoOtp` in DemoMode, then:

```json
POST /api/transferencias
Idempotency-Key: mobile-transfer-0001
{
  "cuentaOrigenId": "001-000001",
  "cuentaDestinoId": "001-000002",
  "monto": 100,
  "otp": "123456",
  "idempotencyKey": "mobile-transfer-0001"
}
```

If `transferId` is omitted, the API resolves the latest unexpired pending OTP matching the member, source, destination, and amount. The origin must belong to the authenticated Socio. Destination IDs may be GUIDs or account numbers. Replaying the same idempotency key returns the original receipt without another debit.

### Movement/report filters

`GET /api/cuentas/mis-movimientos` accepts:

- `pageNumber` (default 1), `pageSize` (default 20, maximum 100)
- `type` (`deposit`, `debit`, `credit`, `transferDebit`, `transferCredit`, `loanDisbursement`, `adjustment`)
- `fromUtc`, `toUtc` (inclusive ISO-8601 range; `fromUtc <= toUtc`)

The admin transaction report also accepts `memberNumber` and `accountNumber`. Admin member filtering accepts `search`, `blocked`, and `role`.

### Loan policy

| Type | Terms | Fixed annual rate | Fees |
|---|---:|---:|---:|
| `personal` | 6–36 months | 18% | HNL 0 |
| `consumo` | 6–24 months | 15% | HNL 0 |

Amount range: HNL 500–100,000. Simulation responses include `tipoPrestamo`, `plazoMeses`, `tasaInteresAnual`, `comisiones`, `cuotaMensual`, `costoTotal`, `totalIntereses`, `schedule`, and a Spanish prototype warning. `costoTotal` equals principal plus interest. Approval records an atomic loan-disbursement credit and ledger movement.

### Transfer rules

- Amount: HNL 0.01–50,000 with at most two decimals.
- Completed outgoing transfers are limited to HNL 10,000 per source account per UTC day. The limit is checked when the OTP is created and again atomically at confirmation.
- OTP expires after five minutes; five wrong attempts fail the transfer.
- Sender and destination balances use EF concurrency tokens. Both debits/credits, ledger rows, status, and idempotency record are saved in one SQLite transaction with bounded concurrency retries.
- `Idempotency-Key` is scoped to the sender. Replaying the same key for the same transfer returns the stored receipt; reusing it for another transfer returns 409.
- Receipts retain the balances at confirmation time, even after later transfers.

## Authentication and errors

Roles: `Socio`, `OficialCreditos`, `Administrador`.

Passwords use ASP.NET Identity's PBKDF2 password hasher (V3 format). Registration requires at least eight characters with uppercase, lowercase, digit, and special character. Five failed logins lock an account for 15 minutes. Email verification is required before login.

JWT events re-check member existence, blocked state, verification state, and current role on each request. Administrator blocking and password reset revoke refresh sessions.

Standard error body:

```json
{
  "error": {
    "code": "insufficient_balance",
    "message": "Saldo insuficiente para la transferencia."
  },
  "traceId": "00-..."
}
```

Common codes: `validation_error` (400), `unauthorized` (401), `invalid_credentials` (401), `invalid_otp` (401), `forbidden` (403), `email_not_verified` (403), `not_found` (404), `idempotency_key_reused` (409), `concurrency_conflict` (409), `insufficient_balance` (422), `daily_limit_exceeded` (422), `rate_limited` (429), `internal_error` (500).

Login is limited to five attempts per minute per remote IP in addition to account lockout. Global API traffic is limited to 120 requests per minute per remote IP.

## Configuration reference

See `appsettings.json`, `appsettings.Development.json`, `appsettings.Production.json`, and `.env.example`. No real secrets are included.

| Setting | Default | Notes |
|---|---|---|
| `Jwt:Key` | empty | Required in Production; minimum 32 characters |
| `Jwt:Issuer` | `CoopWallet` | JWT issuer |
| `Jwt:Audience` | `CoopWalletClient` | JWT audience |
| `Jwt:AccessTokenMinutes` | `15` | 1–60 |
| `Jwt:RefreshTokenDays` | `7` | 1–90 |
| `ConnectionStrings:Sqlite` | empty | Overrides `Database:Path` |
| `Database:Path` | `coopwallet.db` | Relative paths resolve from working directory; Docker uses `/tmp/coopwallet.db` |
| `DemoMode:Enabled` | `true` | Explicit academic demo behavior |
| `Seed:Enabled` | `true` | Seeds only an empty member table |
| `Smtp:*` | empty | Optional real SMTP settings |
| `Fcm:Enabled` | `false` | Optional FCM HTTP v1 hook |
| `Cors:AllowedOrigins` | local dev origins | Explicit origins; update for the supplied frontend URL |
| `Swagger:Enabled` | `true` | Swagger UI and JSON |

Environment variables use double underscores, e.g. `DemoMode__Enabled=false`, `Database__Path=/tmp/coopwallet.db`.

### SMTP and FCM limitations

- SMTP uses `SmtpClient` with TLS and configured credentials. The API logs SMTP acceptance, not guaranteed delivery.
- The FCM adapter posts to FCM HTTP v1 using `Fcm:ProjectId` and a **pre-issued short-lived OAuth access token** (`Fcm:AccessToken`). It does not implement service-account token minting. Provision the access token externally and keep it secret.
- A member must have `FcmToken` populated to receive a push attempt. This backend does not expose a public device-token registration endpoint; seed/integration provisioning is intentional for the prototype.
- Notifications are persisted before any push attempt. FCM failure never removes the in-app notification.

## Docker and Render

Build and run from this `api` directory:

```powershell
docker build -t coopwallet-api .
docker run --rm -p 8080:8080 -e Jwt__Key="<random-secret-at-least-32-characters>" coopwallet-api
```

The Dockerfile uses multi-stage `mcr.microsoft.com/dotnet/sdk:10.0` and `mcr.microsoft.com/dotnet/aspnet:10.0` images. It runs as the non-root `app` user on port 8080 with SQLite in `/tmp`.

`api/render.yaml` defines a free Docker web service with:

- `mcr.microsoft.com/dotnet/aspnet:10.0` via the Dockerfile;
- `/health/ready` health check;
- `Database__Path=/tmp/coopwallet.db`;
- explicit DemoMode and demo seed;
- a Render-generated `Jwt__Key` (`generateValue: true`), never a committed secret.

Point the Render blueprint at `api/render.yaml` and Docker context at `api`. Configure `Cors__AllowedOrigins__*` for the actual frontend when `API_BASE_URL` is supplied.

**Render free-tier limitations:** the service can cold-start after inactivity, and the local filesystem/SQLite database is ephemeral across redeploys or replacement instances. Do not treat this configuration as durable production storage. A real deployment needs PostgreSQL/SQL Server, persistent secrets, managed email/push credentials, backups, monitoring, and a formal financial audit.

## Postman

Import:

- `postman/CoopWallet.postman_collection.json`
- `postman/CoopWallet.postman_environment.json`

Set `baseUrl`/`apiBaseUrl`/`API_BASE_URL` to the running API. The collection includes a **Mobile-compatible aliases (assignment)** folder covering every exact mobile endpoint. Login, registration, OTP, loan, and refresh requests include scripts that save response variables for subsequent requests. Demo credentials are provided only for the seeded academic environment.

## Test coverage

The xUnit suite includes authentication/lockout, refresh reuse protection, password reset, demo registration, JWT claims, password hashing, PDF generation, disabled delivery adapters, role authorization, financial limits, insufficient funds, OTP expiry/attempts, ownership checks, idempotency, concurrency conflicts, historical receipts, loan policy/rates, loan disbursement, standardized HTTP errors, rate limiting, full HTTP flows, and a dedicated mobile-alias integration suite covering every assignment-compatible endpoint and Socio/OficialCreditos/Administrador role mapping.
