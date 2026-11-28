# CoopWallet — Diseño de seguridad de datos

**Estado:** borrador de control; describe medidas que deben implementarse y verificarse.  
**Alcance:** app Android Java 17/MVVM, API ASP.NET Core 10 LIVE en https://coopwallet-api.onrender.com, EF Core 10 SQLite para demo, PostgreSQL recomendado para producción, SMTP/FCM configurables, PDF, logs y respaldos.  
**Responsable:** Grupo 2 — Proyecto CoopWallet (prototipo académico), Honduras.  
**Contacto público:** oliveravila3w@gmail.com.  
**Relacionados:** `PRIVACY.md`, `API.md`, `DEPLOYMENT.md`, `ENTREGA.md`.

## 1. Objetivos y activos

| Activo | Impacto de una exposición o alteración |
|---|---|
| Credenciales y OTP | Suplantación y acceso no autorizado |
| Tokens de sesión | Uso indebido de cuentas y operaciones |
| Datos personales y de membresía | Privacidad, fraude y cumplimiento |
| Saldos y movimientos | Pérdida económica e inconsistencia contable |
| Historial y decisiones crediticias | Discriminación, errores y responsabilidad |
| Comprobantes PDF | Evidencia alterada o fuga de datos |
| Claves de firma y secretos | Falsificación de tokens o compromiso de servicios |
| Logs y respaldos | Exposición masiva o recuperación insegura |

Objetivos: confidencialidad, integridad, disponibilidad, trazabilidad, minimización y capacidad de recuperación. Ninguna medida se declara cumplida sin evidencia.

## 2. Clasificación de datos

| Nivel | Ejemplos | Tratamiento mínimo |
|---|---|---|
| Público | Material académico autorizado y diagramas sin datos reales | Revisión de publicación |
| Interno | Diseño, contratos y configuración no sensible | Acceso de equipo |
| Confidencial | Datos de miembros, saldos, crédito y comprobantes | Cifrado, autorización, auditoría y retención aprobada |
| Secreto | Contraseñas hash, claves JWT, secretos OTP/DB, material de firma Android | Gestor de secretos, mínimo acceso, rotación y nunca en logs/repositorio |

No se almacenan plantillas biométricas en el servidor. Los tokens y OTP nunca deben aparecer en capturas de demostración.

## 3. Fronteras de confianza

1. **Dispositivo Android:** parcialmente confiable; puede estar rooteado, compartido o comprometido.
2. **Red:** no confiable; se exige TLS validado y no se admiten secretos en URL.
3. **API:** frontera de autenticación, autorización y validación de negocio.
4. **Base de datos:** acceso restringido; consultas parametrizadas y migraciones controladas.
5. **Proveedores externos:** reciben solo datos mínimos y deben tener contrato y evaluación.
6. **Operación y respaldos:** acceso privilegiado, aprobación y evidencia.

## 4. Identidad y sesión

### 4.1 Contraseñas

- Hash adaptativo aprobado por seguridad; nunca texto plano ni cifrado reversible.
- Política de longitud, brechas conocidas, bloqueo y recuperación: `[COMPLETAR POLÍTICA]`.
- No registrar contraseñas, ni siquiera parcialmente, en errores o trazas.
- Cambio de contraseña invalida sesiones según política aprobada.

### 4.2 JWT

- Access token con vigencia máxima de 15 minutos.
- Validar firma, emisor, audiencia, caducidad, `jti` y algoritmo permitido.
- Clave privada en gestor de secretos; rotación con ventana controlada.
- Claims mínimos; no incluir datos financieros ni personales innecesarios.
- Token en memoria en Android y nunca en almacenamiento público, logs o deep links.

### 4.3 Refresh rotativo

- Token aleatorio opaco; almacenar solo hash.
- Familia de sesión, expiración y estado de revocación.
- Una rotación válida invalida el token anterior.
- Reutilización de un token rotado revoca toda la familia y genera alerta.
- Renovación serializada en Android para evitar carreras.
- Logout, desactivación, cambio de rol sensible y recuperación revocan según `[COMPLETAR MATRIZ]`.

### 4.4 OTP

- Propósito explícito (`LOGIN`, recuperación u otro aprobado).
- Hash, expiración, límite de intentos y reenvío limitado.
- Un solo uso; invalidación al emitir uno nuevo cuando corresponda.
- Rate limit por cuenta, IP y dispositivo con señales de abuso.
- SMTP es configurable; si no está disponible no se afirma entrega por correo.
- `DemoMode` solo puede exponer códigos con activación explícita para la demostración académica; debe estar desactivado en producción y no debe usarse con datos reales.
- No registrar el código ni el destino completo.
- OTP de transferencia verificado: cinco minutos de vigencia y cinco intentos incorrectos.

### 4.5 Biometría

- `BiometricPrompt` y `Android Keystore` para desbloqueo local.
- No enviar plantillas biométricas al servidor.
- Ofrecer PIN/contraseña alternativa.
- Revocar material local al cerrar sesión o ante invalidación del dispositivo.
- No presentar biometría como sustituto de OTP sin una evaluación aprobada.

## 5. Autorización

- Roles desde el servidor: `Socio`, `OficialCreditos`, `Administrador`.
- Autorización por recurso, propiedad y estado, no solo por endpoint.
- Prevenir IDOR/BOLA: verificar dueño o asignación en cada consulta y mutación.
- OficialCreditos solo decide solicitudes asignadas; Administrador no modifica historiales.
- Cambios de rol auditados y revisión de sesiones activas.
- Pruebas negativas para cada rol y cada recurso ajeno.

## 6. Integridad de operaciones

- Dinero con `decimal(18,2)` y moneda explícita; nunca `float`/`double`.
- Transacción atómica para validación, débito, crédito, registro y auditoría.
- Idempotencia por usuario + endpoint + clave; hash canónico; restricción única.
- Protección de concurrencia para saldo y acumulado diario.
- Historial inmutable; correcciones mediante reversión o ajuste motivado.
- Conciliación de movimientos y eventos; alertas ante diferencias.
- Límite verificado de HNL 10,000 por cuenta origen y día UTC; el exceso devuelve `daily_limit_exceeded`.

## 7. Aplicación Android

- Java 17; `compileSdk 36`, `targetSdk 36`, `minSdk 26`; Google Play exige target API 36.
- Permisos mínimos y justificación documentada.
- Almacenamiento privado; caché sensible cifrada si se aprueba.
- Preferencias protegidas con AndroidX Security cuando corresponda; tokens en memoria; refresh serializado.
- Desactivar logs de depuración en release y revisar librerías de terceros.
- `FLAG_SECURE` selectiva para pantallas sensibles, sin afirmar que evita todo riesgo.
- Validación de certificados TLS del sistema; pinning solo si se diseña rotación y recuperación.
- Detección de compromiso como señal auxiliar, no como único control.
- Backups Android: definir exclusión de secretos y prueba de restauración.
- Deep links y exportaciones no deben filtrar identificadores o datos.

## 8. API y servidor

- HTTPS/TLS; redirección y validación de certificados.
- Contratos versionados, límites de tamaño, validación de entradas y errores seguros.
- Consultas EF Core parametrizadas; evitar SQL dinámico no controlado.
- CORS restringido a orígenes aprobados; no `*` con credenciales.
- CSRF no aplica a Bearer API, pero se protege cualquier cookie de sesión futura.
- Rate limiting, timeouts, límites de paginación y protección contra abuso.
- Cabeceras de seguridad y política de caché para endpoints sensibles.
- PDF generado en servidor con escape de texto, permisos de acceso y auditoría.
- Health checks sin datos personales ni secretos.

## 9. Base de datos y respaldos

- Cuentas técnicas de mínimo privilegio; separar migración, aplicación y lectura si se justifica.
- Cifrado en reposo según plataforma y política `[COMPLETAR]`.
- SQLite con EF Core para la demostración; PostgreSQL recomendado para producción e integración pendiente de validar.
- Migraciones revisadas y respaldo previo; estrategia expand/contract para cambios destructivos.
- Respaldo cifrado, acceso restringido y ubicación `[COMPLETAR REGIÓN]`.
- Frecuencia, retención, RTO y RPO: `[COMPLETAR]`.
- Prueba de restauración periódica con evidencia; nunca usar datos reales en ambientes no autorizados.

## 10. Secretos y claves

- No commits de secretos, keystores, contraseñas ni `.env` con valores reales.
- Gestor de secretos por entorno; acceso por identidad y mínimo privilegio.
- Rotación de claves JWT, base de datos, proveedor OTP y firma Android.
- Custodia de keystore y contraseñas: `[COMPLETAR RESPONSABLE Y PROCEDIMIENTO]`.
- Ante sospecha de exposición: revocar, rotar, revisar logs y registrar incidente.

## 11. Logs, métricas y auditoría

Permitido: correlación, actor, acción, recurso, resultado, duración y código de error.  
Prohibido: contraseñas, OTP, tokens, números completos de cuenta, documentos, biometría o cargas crediticias innecesarias.

- Logs estructurados y sincronización de reloj.
- Auditoría de login fallido, cambio de rol, decisión crediticia, transferencia, reversión y descarga de PDF.
- Retención y acceso: `[COMPLETAR POLÍTICA]`.
- Alertas de reuso de refresh, picos de OTP, accesos denegados y diferencias de conciliación.
- No registrar cuerpos completos de solicitudes sensibles.

## 12. Ciclo de desarrollo seguro

1. Modelado de amenazas por vertical y revisión de requisitos.
2. Dependencias con licencia y vulnerabilidades evaluadas.
3. Análisis estático, secret scanning y revisión de código.
4. Pruebas unitarias, integrales, de autorización, concurrencia y abuso.
5. Pruebas en dispositivos físicos y matriz de Android aprobada.
6. Endurecimiento y configuración de producción.
7. Evidencia firmada y aprobación de publicación. Verificado: API 51/51, Android 19/19, lint 0, Release 0/0; fecha .NET 2026-11-28 11:28 (UTC-06:00), máquina NZXT; ambiente Android `[COMPLETAR]`.

## 13. Vulnerabilidades y respuesta

- Canal público de soporte y seguridad: oliveravila3w@gmail.com. Responsable: Grupo 2 — Proyecto CoopWallet (prototipo académico), Honduras.
- Triaje por impacto, explotabilidad y exposición.
- Contención: revocar sesiones/tokens, bloquear abuso y preservar evidencia.
- Corrección y verificación antes de restaurar servicio.
- Notificación legal y a afectados según `[COMPLETAR JURISDICCIÓN Y PLAZOS]`.
- Lecciones aprendidas y actualización de controles.

No se debe prometer recompensa, confidencialidad o plazo de respuesta hasta aprobar la política. SMTP y FCM son configurables y deben declararse en el inventario de proveedores antes de publicar.

## 14. Evidencia pública verificada

- `GET /api/cuentas` sin token: HTTP 401.
- `GET /api/admin/socios` con token válido de Socio: HTTP 403.
- OpenAPI público: 39 paths con alias de negocio requeridos.
- Captura real: `docs/evidence/swagger-public.png`; URL https://coopwallet-api.onrender.com/swagger/index.html; fecha `[COMPLETAR FECHA DE CAPTURA]`.
- Suite .NET: `docs/evidence/api-tests.trx`, 51/51, 2026-11-28 11:28 (UTC-06:00), máquina NZXT.

## 15. Evidencia mínima de cierre

| Control | Evidencia requerida | Estado |
|---|---|---|
| JWT/refresh | Prueba de rotación y reuso | `[COMPLETAR]` |
| OTP | Caducidad, intentos y no registro | `[COMPLETAR]` |
| Autorización | Matriz rol/recurso y pruebas negativas | `[COMPLETAR]` |
| Transferencia | Idempotencia, concurrencia y conciliación | `[COMPLETAR]` |
| Android | Release, permisos, almacenamiento y biometría local | `[COMPLETAR]` |
| Secretos | Escaneo, custodia y rotación | `[COMPLETAR]` |
| Logs | Muestra saneada y alertas | `[COMPLETAR]` |
| Respaldo | Restauración fechada | `[COMPLETAR]` |
| Vulnerabilidades | Informe y tratamiento | `[COMPLETAR]` |
