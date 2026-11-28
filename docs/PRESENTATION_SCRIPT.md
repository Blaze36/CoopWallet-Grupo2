# CoopWallet — Guion de presentación

**Duración estimada:** 12–15 minutos.  
**Palabras del guion integrado:** 1729.  
**Diapositivas:** 15, formato 16:9.  
**Nota:** las notas también están incrustadas en el PPTX.

> Completar cuentas, docente, fecha y evidencias. No afirmar resultados ni aprobación de Google Play.

## 01. Portada · 0:45

Buenos días. Somos Oliver Claudio Avila Castillo y Ovidio Isai Castillo Mejía, y presentamos CoopWallet, Proyecto 8 del Grupo 2. Es una billetera Android para 3,500 miembros de la Cooperativa Mixta La Esperanza. La propuesta usa Java 17 y MVVM en el móvil, ASP.NET Core 10 con Clean Architecture en la API y EF Core 10 para persistencia. El responsable del prototipo es Grupo 2 — Proyecto CoopWallet, Honduras. Distinguiré requerimientos, diseño y evidencias pendientes. Las maquetas no son capturas y no presentaremos pruebas no ejecutadas. La idea central es que una billetera debe proteger la propiedad de los datos, aplicar reglas consistentes y dejar trazabilidad.

## 02. El reto · 1:00

El punto de partida es una cooperativa con 3,500 miembros y servicios de cuentas, aportaciones, transferencias y crédito. El problema no es solo tener una app: también aparecen información fragmentada, reglas difíciles de explicar y accesos o decisiones sin trazabilidad. Estas afirmaciones requieren entrevistas y mediciones, por eso la línea base queda como [COMPLETAR]. La propuesta muestra saldo y opciones con claridad, pero deja en la API la validación de propiedad, límites, tasas, plazos y estados. Así el Socio no depende únicamente de un cálculo local. Esperamos menos reproceso y mayor claridad, pero no afirmaremos ahorros ni satisfacción hasta medirlos.

## 03. Actores y roles · 1:05

La autorización usa tres roles. El Socio opera solo sus recursos. El OficialCreditos revisa solicitudes asignadas y registra decisiones motivadas, sin cambiar saldos. El Administrador gestiona miembros, roles y auditoría, pero no edita historiales: corrige mediante reversión o ajuste. En cada operación, la API comprueba rol, propiedad o asignación, estado y propósito. Ocultar un botón no protege un endpoint. Si una persona combina funciones, cada permiso se evalúa por separado y no obtiene acceso automático a cuentas ajenas. Las pruebas negativas deben demostrar un rechazo controlado para cada acción no permitida.

## 04. Alcance y reglas · 0:55

El alcance prioriza acceso, cuentas, transferencia y comprobante; después incorpora crédito y administración. Las reglas conocidas son: acumulado diario gratuito de hasta 10,000 lempiras; préstamo personal al 18% anual y 36 meses máximo; consumo al 15% y 24 meses; access token de 15 minutos. No reemplazamos la contabilidad general, no emitimos tarjetas ni aprobamos crédito automáticamente. Tampoco enviamos biometría al servidor. La API verifica un límite de HNL 10,000 por cuenta origen y día UTC, tanto al crear el OTP como al confirmar. El exceso se rechaza con daily_limit_exceeded; no se inventa una comisión. El tratamiento de reversaciones sigue pendiente.

## 05. Arquitectura · 1:10

La arquitectura separa presentación, reglas y persistencia. Android usa Java 17, ViewBinding, ViewModel y LiveData. La API organiza controllers, Application, Domain e Infrastructure; las dependencias apuntan al dominio. Así una regla financiera puede probarse sin una vista. Infrastructure implementa EF Core 10, JWT, SMTP, PDF y notificaciones configurables. SQLite se usa para la demostración; PostgreSQL se recomienda para producción y aún debe integrarse y validarse. No suponemos igual rendimiento entre proveedores. La comunicación usa HTTPS y REST versionado. Toda escritura financiera pasa por una transacción y una comprobación de idempotencia. La seguridad combina transporte, identidad, autorización, integridad y auditoría. SMTP y FCM son configurables: no se afirma entrega de correo o push si están deshabilitados. La demostración usa SQLite; el sistema de archivos gratuito de Render puede reiniciarse al quedar inactivo, por lo que PostgreSQL y respaldos son necesarios para datos reales.

## 06. Android MVVM · 1:00

Android sigue un flujo unidireccional: la vista observa UiState mediante LiveData y emite intenciones. El ViewModel valida, invoca casos de uso y publica datos, carga, error y habilitación. Los mensajes o la navegación se encapsulan como efectos one-shot. Retrofit y Gson quedan detrás de repositorios y las preferencias sensibles se protegen. El dominio no conoce Android ni EF Core. Esto permite probar monto inválido o sesión caducada sin pantalla. El estado de carga evita el doble toque y la idempotencia protege el servidor. No se encolan operaciones financieras offline. Los tokens están en memoria, el refresh se serializa y la biometría solo desbloquea material local.

## 07. Modelo ER · 1:05

El modelo separa identidad y membresía de operaciones y evidencia. Usuario y Miembro administran credenciales y roles. Cuenta y Aportación conservan saldo e historial. Transferencia registra origen, destino, monto, comisión, estado e idempotencia. Préstamo y Pago mantienen tasa, plazo, saldo y cuotas. OTP y refresh se guardan como hashes. Comprobante, Idempotencia y Auditoría conservan trazabilidad. El dinero usa decimal de dos posiciones y moneda Lps; las fechas se guardan en UTC; los estados son finitos. La clave idempotente es única por usuario y endpoint. El historial se corrige con reversión, no edición. No existe un campo de biometría en servidor.

## 08. Autenticación · 1:15

La autenticación se construye por capas. El Socio presenta credenciales y la API crea un reto OTP con propósito, caducidad e intentos. SMTP es configurable; sin él, DemoMode puede exponer códigos solo con activación explícita para la demostración. DemoMode nunca se habilita en producción y los códigos no se registran. Tras verificar, el servidor emite un JWT de 15 minutos y un refresh opaco. El refresh se rota; si se reutiliza uno antiguo, se revoca toda la familia. Android serializa la renovación. La biometría desbloquea credenciales locales con BiometricPrompt y Keystore, no viaja al servidor ni reemplaza automáticamente el OTP. Debe existir PIN o contraseña alternativa. El OTP de transferencia dura cinco minutos y permite cinco intentos incorrectos. El logout, el cambio de contraseña y la desactivación revocan sesiones según la política implementada. Un error de renovación se recupera una sola vez; si falla, se limpia la sesión sin bucles de reintentos.

## 09. Transferencias · 1:15

La pantalla es una maqueta conceptual. Antes de confirmar muestra monto, destino y remanente. El cliente conserva una Idempotency-Key al reintentar la misma intención. La API devuelve el resultado original si la solicitud coincide y conflicto si cambió. Saldo, propiedad, día UTC y límite se validan con tokens de concurrencia y una transacción. Débito, crédito, movimientos e idempotencia se confirman juntos. El límite es HNL 10,000 por cuenta y día UTC; el exceso devuelve daily_limit_exceeded. Después se muestra el estado y el PDF. Las pruebas clave son doble envío y concurrencia, y el smoke público aprobó OTP e idempotencia.

## 10. Préstamos · 1:05

Préstamos separa simulación de aprobación. Personal admite 18% anual y 36 meses; consumo, 15% y 24 meses. La app muestra cuota y total informativo, pero la API valida tasa y plazo contra el catálogo. El cliente no puede manipularlos. La solicitud queda pendiente. Un OficialCreditos asignado revisa la versión y aprueba o rechaza con motivo; si el expediente cambió, hay conflicto y nueva revisión. Luego se genera el plan y los pagos son idempotentes. La interfaz debe aclarar que simular no significa aprobación. Los límites de prueba incluyen 36/37 y 24/25 meses, tasas superiores y redondeo de cuotas.

## 11. API · 1:00

La API está LIVE en https://coopwallet-api.onrender.com y su Swagger en /swagger/index.html. Usa rutas /api, Bearer JWT, OTP e Idempotency-Key. Conserva rutas originales en español y alias móviles para registro, cuentas, movimientos, transferencias, préstamos, administración y notificaciones. El smoke público aprobó autenticación, cuentas, movimientos, OTP e idempotencia, PDF, préstamos, notificaciones, admin, refresh y logout. OpenAPI expone 39 paths con los alias requeridos; los nombres de plantilla pueden usar loanId o memberId. Los errores tienen código, mensaje y traceId. La captura real del Swagger es evidencia directa; su fecha de captura queda [COMPLETAR FECHA DE CAPTURA]. SQLite se usa en la demo; PostgreSQL sigue recomendado para producción.

## 12. Seguridad y privacidad · 1:05

El modelo de amenazas analiza suplantación, reuso de tokens, acceso a objetos ajenos, manipulación, duplicados y fugas. Cada amenaza tiene control y evidencia. Para IDOR se intenta acceder a un recurso ajeno y debe rechazarse sin datos. Para concurrencia, dos transferencias compiten por el remanente. Para refresh replay, se reutiliza un token rotado y se revoca la familia. Los logs no contienen contraseñas, OTP, tokens, documentos ni cuentas completas. La privacidad usa minimización, retención y derechos. Faltan jurisdicción, proveedores, región y aprobación legal. El responsable es Grupo 2 — Proyecto CoopWallet, Honduras; el contacto es oliveravila3w@gmail.com. Enumerar controles no demuestra seguridad productiva: la API tiene pruebas y verificaciones públicas, pero faltan evidencia en dispositivo y endurecimiento operativo. SMTP y FCM deben declararse como proveedores solo si se habilitan. La política publicada debe coincidir con el inventario real de datos, permisos, región y retenciones; el contacto de soporte no sustituye la revisión legal.

## 13. UI/UX · 0:55

Estas maquetas no son capturas. Inicio combina credenciales, OTP y biometría local; el panel muestra saldo y acciones; el comprobante no incluye secretos. Antes de confirmar deben verse monto, destino, remanente y estado. Incluimos carga, éxito, error y reintento, y bloqueamos la confirmación durante el envío. La accesibilidad requiere contraste, texto escalable, objetivos táctiles y alternativa a biometría. El plan reserva revisión con TalkBack y matriz de dispositivos. La demo puede explicar el flujo con maquetas, pero la usabilidad necesita personas y evidencia real.

## 14. Calidad y cronograma · 1:00

Las suites Release verificadas dieron 51 de 51 en API y 19 de 19 en Android; lint tuvo cero errores y el build Release, cero advertencias y errores. El smoke público aprobó autenticación, cuentas, movimientos, OTP e idempotencia, PDF, préstamos, notificaciones, administración, refresh y logout. Además, GET /api/cuentas sin token devolvió 401; GET /api/admin/socios con token de Socio devolvió 403; OpenAPI expone 39 paths con los alias requeridos. El APK v1.0.0 está firmado con v2 y v3, alineado a 16 KB y publicado en GitHub Releases. La suite .NET consta el 2026-11-28 a las 11:28 (UTC-06:00) en la máquina NZXT; SO/parche exactos y ambiente Android quedan [COMPLETAR]. No se reporta cobertura ni resultados en emulador o dispositivo físico; una captura no sustituye una prueba.

## 15. Conclusiones · 1:00

La propuesta tiene una base técnica coherente. MVVM y Clean Architecture separan interfaz, reglas y persistencia. JWT corto, refresh rotativo, OTP y biometría local se complementan. Idempotencia y transacciones evitan duplicados y saldos inconsistentes. Roles, propiedad y auditoría deben probarse por recurso. Las maquetas explican diseño, no resultados. La API está LIVE y el smoke público pasó. El APK v1.0.0 firmado y el GitHub Release ya están públicos: https://github.com/Blaze36/CoopWallet-Grupo2/releases/tag/v1.0.0. No se creará una cuenta de Google Play por el fee de US$25; Play es opcional y futuro, sin afirmar aprobación. Para operación real faltan tratamiento de reversaciones, privacidad y jurisdicción, matriz de dispositivos, evidencias en dispositivo y endurecimiento productivo. El responsable es Grupo 2 — Proyecto CoopWallet, Honduras; soporte: oliveravila3w@gmail.com. Cuentas, docente y fecha siguen como [COMPLETAR]. Muchas gracias.

## Preparación

- Revisar docs/DEMO_CHECKLIST.md.
- Usar datos sintéticos.
- Completar [COMPLETAR NÚMERO(S) DE CUENTA], [COMPLETAR DOCENTE] y [COMPLETAR FECHA].
- Responsable: Grupo 2 — Proyecto CoopWallet (prototipo académico), Honduras.
- Soporte y privacidad: oliveravila3w@gmail.com.
- Repositorio: https://github.com/Blaze36/CoopWallet-Grupo2.
- API LIVE: https://coopwallet-api.onrender.com; Swagger: https://coopwallet-api.onrender.com/swagger/index.html.
- Release v1.0.0: https://github.com/Blaze36/CoopWallet-Grupo2/releases/tag/v1.0.0.
- APK: https://github.com/Blaze36/CoopWallet-Grupo2/releases/download/v1.0.0/CoopWallet-v1.0.0.apk. Google Play opcional/futuro por fee de US$25; no se creará cuenta.
- No mostrar secretos, tokens, OTP, números completos de cuenta ni datos reales.
