# OpenAPI and client integration notes

- Swagger UI: `GET /swagger`; OpenAPI JSON: `GET /swagger/v1/swagger.json`.
- Click **Authorize** and paste the `accessToken` returned by `POST /api/auth/login`. Swagger uses the HTTP `bearer` security scheme.
- Access tokens expire after 15 minutes. Call `POST /api/auth/refresh` with the current refresh token and replace both stored tokens. Refresh tokens rotate and are revoked on logout, password reset, administrator block, or detected reuse.
- All protected endpoints require `Authorization: Bearer {{accessToken}}`.
- Existing Spanish routes are preserved. Assignment/mobile aliases include `/api/auth/register`, `/verify-email`, `/forgot-password`, `/reset-password`, paginated `GET /api/cuentas`, `GET /api/cuentas/{id}/movimientos`, root `POST /api/transferencias`, `/comprobante`, `POST /api/prestamos/simular`, role-aware `GET+POST /api/prestamos/solicitudes`, officer-only `PATCH /api/prestamos/solicitudes/{id}`, `/api/admin/socios`, `/api/admin/transacciones`, and `GET /api/notificaciones`.
- `GET /api/cuentas` returns a paginated JSON object with an `items` array for compatibility with the installed APK's `Call<JsonObject>` expectation; it does not return a raw array. Each item's mobile account `id` is the account number, while the GUID is exposed as `accountId`. Movement and transfer account identifiers accept either the own account GUID or account number.
- Mobile auth responses include both `member` and `user`, each with `id`, `numeroSocio`, `fullName`, `nombre`, `email`, `role`, and `rol`.
- Enum JSON values are camel-case strings, e.g. `personal`, `consumo`, `pending`, `transferDebit`.
- Dates are UTC ISO-8601 values. Monetary values use decimal JSON numbers with at most two fractional digits.
- List endpoints return `items`, `pageNumber`, `pageSize`, `totalItems`, `totalPages`, `hasPreviousPage`, and `hasNextPage`. `pageSize` is capped at 100.
- Transfer confirmation requires an `Idempotency-Key` header (3–128 letters, digits, `-`, or `_`). Repeating the same key for the same transfer returns the original receipt without another debit. Generate a new key for every new transfer.
- Mobile `POST /api/transferencias` accepts `cuentaOrigenId`, `cuentaDestinoId`, `monto`, `otp`, and `idempotencyKey`. The body key must match the header. Without `transferId`, the latest matching unexpired pending OTP is used.
- Loan application aliases expose `estado` as `Pendiente`, `Aprobada`, or `Rechazada`; `meses` and `plazoMeses` are both present. `PATCH /api/prestamos/solicitudes/{id}` is restricted to OficialCreditos even though the original officer decision route also permits Administrador.
- Loan simulations are prototype-only. Personal loans allow 6–36 months at 18% fixed annual interest; consumption loans allow 6–24 months at 15%. `comisiones` is always zero. `costoTotal` is principal plus interest, not an offer or approval.
- DemoMode is explicit and defaults on for the academic template. With DemoMode enabled, registration returns `demoVerificationCode`, and transfer OTP creation returns `demoOtp`. Password-reset demo codes are available in the member's in-app notifications and logs. Never enable DemoMode in a real financial service.
- Errors use `{ "error": { "code", "message", "details?" }, "traceId" }`. Do not branch on translated message text; branch on `error.code`.
- `API_BASE_URL` is intentionally not hard-coded. Set the Postman environment `baseUrl`/`apiBaseUrl` when the deployed URL is supplied.
- The FCM adapter is an HTTP v1 integration hook. It requires a project ID and externally provisioned short-lived OAuth access token. A 2xx response only means FCM accepted the request; the API does not claim that a device displayed the notification.
