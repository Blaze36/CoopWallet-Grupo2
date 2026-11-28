# CoopWallet — Guion de presentación

**Duración estimada:** 12–15 minutos.  
**Palabras del guion integrado:** 1653.  
**Diapositivas:** 15, formato 16:9.  
**Nota:** las notas también están incrustadas en el PPTX.

> Completar nombres, docente, fecha y evidencias. No afirmar resultados ni publicación no verificados.

## 01. Portada · 0:45

Buenos días. Mi nombre es [COMPLETAR NOMBRE] y presento CoopWallet, Proyecto 8 del Grupo 2. Es una billetera Android para 3,500 miembros de la Cooperativa Mixta La Esperanza. La propuesta usa Java 17 y MVVM en el móvil, ASP.NET Core 10 con Clean Architecture en la API y EF Core 10 para persistencia. El responsable del prototipo es Grupo 2 — Proyecto CoopWallet, Honduras. Distinguiré requerimientos, diseño y evidencias pendientes. Las maquetas no son capturas y no presentaremos pruebas no ejecutadas. La idea central es que una billetera debe proteger la propiedad de los datos, aplicar reglas consistentes y dejar trazabilidad.

## 02. El reto · 1:00

El punto de partida es una cooperativa con 3,500 miembros y servicios de cuentas, aportaciones, transferencias y crédito. El problema no es solo tener una app: también aparecen información fragmentada, reglas difíciles de explicar y accesos o decisiones sin trazabilidad. Estas afirmaciones requieren entrevistas y mediciones, por eso la línea base queda como [COMPLETAR]. La propuesta muestra saldo y opciones con claridad, pero deja en la API la validación de propiedad, límites, tasas, plazos y estados. Así el Socio no depende únicamente de un cálculo local. Esperamos menos reproceso y mayor claridad, pero no afirmaremos ahorros ni satisfacción hasta medirlos.

## 03. Actores y roles · 1:05

La autorización usa tres roles. El Socio opera solo sus recursos. El OficialCreditos revisa solicitudes asignadas y registra decisiones motivadas, sin cambiar saldos. El Administrador gestiona miembros, roles y auditoría, pero no edita historiales: corrige mediante reversión o ajuste. En cada operación, la API comprueba rol, propiedad o asignación, estado y propósito. Ocultar un botón no protege un endpoint. Si una persona combina funciones, cada permiso se evalúa por separado y no obtiene acceso automático a cuentas ajenas. Las pruebas negativas deben demostrar un rechazo controlado para cada acción no permitida.

## 04. Alcance y reglas · 0:55

El alcance prioriza acceso, cuentas, transferencia y comprobante; después incorpora crédito y administración. Las reglas conocidas son: acumulado diario gratuito de hasta 10,000 lempiras; préstamo personal al 18% anual y 36 meses máximo; consumo al 15% y 24 meses; access token de 15 minutos. No reemplazamos la contabilidad general, no emitimos tarjetas ni aprobamos crédito automáticamente. Tampoco enviamos biometría al servidor. La frase límite diario gratuito requiere precisar el tratamiento del exceso. No inventaremos una comisión: el MVP bloqueará la operación que supere el remanente hasta que la cooperativa apruebe la política. Este punto bloquea la publicación.

## 05. Arquitectura · 1:10

La arquitectura separa presentación, reglas y persistencia. Android usa Java 17, ViewBinding, ViewModel y LiveData. La API organiza controllers, Application, Domain e Infrastructure; las dependencias apuntan al dominio. Así una regla financiera puede probarse sin una vista. Infrastructure implementa EF Core 10, JWT, SMTP, PDF y notificaciones configurables. SQLite se usa para la demostración; PostgreSQL se recomienda para producción y aún debe integrarse y validarse. No suponemos igual rendimiento entre proveedores. La comunicación usa HTTPS y REST versionado. Toda escritura financiera pasa por una transacción y una comprobación de idempotencia. La seguridad combina transporte, identidad, autorización, integridad y auditoría. SMTP y FCM son configurables: no se afirma entrega de correo o push si están deshabilitados. La demostración usa SQLite; el sistema de archivos gratuito de Render puede reiniciarse al quedar inactivo, por lo que PostgreSQL y respaldos son necesarios para datos reales.

## 06. Android MVVM · 1:00

Android sigue un flujo unidireccional: la vista observa UiState mediante LiveData y emite intenciones. El ViewModel valida, invoca casos de uso y publica datos, carga, error y habilitación. Los mensajes o la navegación se encapsulan como efectos one-shot. Retrofit y Gson quedan detrás de repositorios y las preferencias sensibles se protegen. El dominio no conoce Android ni EF Core. Esto permite probar monto inválido o sesión caducada sin pantalla. El estado de carga evita el doble toque y la idempotencia protege el servidor. No se encolan operaciones financieras offline. Los tokens están en memoria, el refresh se serializa y la biometría solo desbloquea material local.

## 07. Modelo ER · 1:05

El modelo separa identidad y membresía de operaciones y evidencia. Usuario y Miembro administran credenciales y roles. Cuenta y Aportación conservan saldo e historial. Transferencia registra origen, destino, monto, comisión, estado e idempotencia. Préstamo y Pago mantienen tasa, plazo, saldo y cuotas. OTP y refresh se guardan como hashes. Comprobante, Idempotencia y Auditoría conservan trazabilidad. El dinero usa decimal de dos posiciones y moneda Lps; las fechas se guardan en UTC; los estados son finitos. La clave idempotente es única por usuario y endpoint. El historial se corrige con reversión, no edición. No existe un campo de biometría en servidor.

## 08. Autenticación · 1:15

La autenticación se construye por capas. El Socio presenta credenciales y la API crea un reto OTP con propósito, caducidad e intentos. SMTP es configurable; sin él, DemoMode puede exponer códigos solo con activación explícita para la demostración. DemoMode nunca se habilita en producción y los códigos no se registran. Tras verificar, el servidor emite un JWT de 15 minutos y un refresh opaco. El refresh se rota; si se reutiliza uno antiguo, se revoca toda la familia. Android serializa la renovación. La biometría desbloquea credenciales locales con BiometricPrompt y Keystore, no viaja al servidor ni reemplaza automáticamente el OTP. Debe existir PIN o contraseña alternativa. Los parámetros finales requieren aprobación y pruebas. El logout, el cambio de contraseña y la desactivación deben revocar sesiones según una matriz aprobada. Un error de renovación se recupera una sola vez; si falla, se limpia la sesión sin bucles de reintentos.

## 09. Transferencias · 1:15

La pantalla es una maqueta conceptual. Antes de confirmar muestra monto, destino y remanente. El cliente conserva una Idempotency-Key al reintentar la misma intención. La API devuelve el resultado original si la solicitud coincide y conflicto si cambió. Saldo, propiedad, día cooperativo y límite se validan en una transacción protegida contra concurrencia. Débito, crédito, registro y auditoría se confirman juntos; no queda un débito parcial. Después se muestra el estado y se permite un PDF autorizado. El límite de 10,000 lempiras es acumulado diario. Hasta aprobar el exceso, se bloquea y se explica. Las pruebas clave son doble envío y dos solicitudes compitiendo por el remanente.

## 10. Préstamos · 1:05

Préstamos separa simulación de aprobación. Personal admite 18% anual y 36 meses; consumo, 15% y 24 meses. La app muestra cuota y total informativo, pero la API valida tasa y plazo contra el catálogo. El cliente no puede manipularlos. La solicitud queda pendiente. Un OficialCreditos asignado revisa la versión y aprueba o rechaza con motivo; si el expediente cambió, hay conflicto y nueva revisión. Luego se genera el plan y los pagos son idempotentes. La interfaz debe aclarar que simular no significa aprobación. Los límites de prueba incluyen 36/37 y 24/25 meses, tasas superiores y redondeo de cuotas.

## 11. API · 1:00

La API usa /api/v1, Bearer JWT, clave idempotente y correlación. La dirección planificada es https://coopwallet-api.onrender.com, pendiente de verificación. Cubre login, cuentas, transferencias, préstamos, decisiones, PDF y auditoría. Los errores tienen código estable, mensaje y correlación; no revelan si una cuenta pertenece a otra persona. 401 indica sesión, 403 permiso, 409 estado o conflicto y 422 una regla de negocio. La app debe mostrar mensajes claros. API.md incluye ejemplos sin datos reales y pruebas para SQLite demo; PostgreSQL se probará cuando se integre para producción.

## 12. Seguridad y privacidad · 1:05

El modelo de amenazas analiza suplantación, reuso de tokens, acceso a objetos ajenos, manipulación, duplicados y fugas. Cada amenaza tiene control y evidencia. Para IDOR se intenta acceder a un recurso ajeno y debe rechazarse sin datos. Para concurrencia, dos transferencias compiten por el remanente. Para refresh replay, se reutiliza un token rotado y se revoca la familia. Los logs no contienen contraseñas, OTP, tokens, documentos ni cuentas completas. La privacidad usa minimización, retención y derechos. Faltan jurisdicción, proveedores, región y aprobación legal. El responsable es Grupo 2 — Proyecto CoopWallet, Honduras; el contacto es oliveravila3w@gmail.com. Enumerar controles no demuestra seguridad: faltan pruebas y configuración verificada. SMTP y FCM deben declararse como proveedores solo si se habilitan. La política publicada debe coincidir con el inventario real de datos, permisos, región y retenciones; el contacto de soporte no sustituye la revisión legal.

## 13. UI/UX · 0:55

Estas maquetas no son capturas. Inicio combina credenciales, OTP y biometría local; el panel muestra saldo y acciones; el comprobante no incluye secretos. Antes de confirmar deben verse monto, destino, remanente y estado. Incluimos carga, éxito, error y reintento, y bloqueamos la confirmación durante el envío. La accesibilidad requiere contraste, texto escalable, objetivos táctiles y alternativa a biometría. El plan reserva revisión con TalkBack y matriz de dispositivos. La demo puede explicar el flujo con maquetas, pero la usabilidad necesita personas y evidencia real.

## 14. Calidad y cronograma · 1:00

Las pruebas unitarias cubren montos, límite, plazos 36/37 y 24/25, refresh, OTP y redondeo. Las integrales comprueban recursos ajenos, idempotencia, concurrencia y PDF. El cronograma es relativo y no afirma fechas ni tareas terminadas. La demo dura tres a cinco minutos con datos sintéticos y registra ejecutor, ambiente, dispositivo y evidencia. Cobertura y defectos quedan [COMPLETAR]. SQLite sirve para la demo; PostgreSQL se recomienda para producción. El sistema de archivos gratuito de Render puede reiniciarse al quedar inactivo, así que no debe almacenar datos reales. Una captura no sustituye una prueba. Cada resultado debe conservar versión, ambiente, dispositivo, ejecutor, fecha y defectos abiertos. Tampoco se debe publicar con vulnerabilidades críticas o altas sin tratamiento y aprobación documentada.

## 15. Conclusiones · 1:00

La propuesta tiene una base técnica coherente. MVVM y Clean Architecture separan interfaz, reglas y persistencia. JWT corto, refresh rotativo, OTP y biometría local se complementan. Idempotencia y transacciones evitan duplicados y saldos inconsistentes. Roles, propiedad y auditoría deben probarse por recurso. Las maquetas explican diseño, no resultados. Antes de publicar faltan política del exceso, privacidad y jurisdicción, matriz de dispositivos, pruebas de seguridad, verificación de la API y aprobación de Google Play. Repositorio y privacidad ya tienen URL confirmadas. El responsable es Grupo 2 — Proyecto CoopWallet, Honduras; soporte: oliveravila3w@gmail.com. El paquete incluye informe de 24 páginas y documentación técnica. Los datos de estudiantes, universidad y docente siguen como [COMPLETAR] y deben cerrarse antes de la entrega académica. Muchas gracias.

## Preparación

- Revisar docs/DEMO_CHECKLIST.md.
- Usar datos sintéticos.
- Completar [COMPLETAR NOMBRE(S)], [COMPLETAR DOCENTE] y [COMPLETAR FECHA].
- Responsable: Grupo 2 — Proyecto CoopWallet (prototipo académico), Honduras.
- Soporte y privacidad: oliveravila3w@gmail.com.
- Repositorio: https://github.com/Blaze36/CoopWallet-Grupo2.
- API planificada: https://coopwallet-api.onrender.com [PENDIENTE DE VERIFICACIÓN].
- No mostrar secretos, tokens, OTP, números completos de cuenta ni datos reales.
