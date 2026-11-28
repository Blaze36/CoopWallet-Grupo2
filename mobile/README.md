# CoopWallet Android

Aplicación nativa Android en **Java + XML**, con arquitectura MVVM (`ViewModel` + `LiveData`), Retrofit/OkHttp, Gson y una interfaz en español.

- Package / applicationId: `com.coopwallet.app`
- Version: `1.0.0` (`versionCode 1`)
- minSdk 26 (Android 8.0), compileSdk/targetSdk **36** (Android 16)
- API por defecto: `https://coopwallet-api.onrender.com`

## Compilar

Requisitos: JDK 17, Android SDK Platform 36 y Build-Tools 36.0.0. Android Studio no es obligatorio.

```powershell
cd C:\Users\Oliver\Documents\CoopWallet\mobile
$env:JAVA_HOME = 'C:\Program Files\Microsoft\jdk-17.0.21.102-hotspot'
.\gradlew.bat testDebugUnitTest assembleDebug
```

`local.properties` apunta al SDK instalado en `C:\Users\Oliver\AppData\Local\Android\Sdk`. En otra máquina, edita esa ruta o usa `ANDROID_HOME`.

Artefactos:

- Debug APK: `app\build\outputs\apk\debug\app-debug.apk`
- Release APK: `app\build\outputs\apk\release\app-release.apk`
- Release AAB: `app\build\outputs\bundle\release\app-release.aab`

## Firma release configurable

No hay contraseñas, alias ni keystore por defecto en el repositorio. La configuración se activa únicamente cuando están presentes estas variables de entorno o propiedades Gradle:

- `COOPWALLET_KEYSTORE`
- `COOPWALLET_KEYSTORE_PASSWORD`
- `COOPWALLET_KEY_ALIAS`
- `COOPWALLET_KEY_PASSWORD`

Ejemplo para cargar el archivo local ignorado del padre sin mostrar secretos:

```powershell
Get-Content '..\signing\local-signing.env' | ForEach-Object {
    if ($_ -match '^([^#=]+)=(.*)$') {
        [Environment]::SetEnvironmentVariable($matches[1], $matches[2].Trim('"'), 'Process')
    }
}
.\gradlew.bat assembleRelease bundleRelease
```

Si falta alguna variable se genera un release **sin firmar**. `*.jks`, `*.keystore`, `local.properties` y `google-services.json` están ignorados.

## Funcionalidades

- Splash, login, registro con número de socio, verificación de correo, recuperación y restablecimiento.
- Tokens de acceso/refresh y preferencias de sesión cifrados con `EncryptedSharedPreferences`; no hay fallback en texto plano.
- OkHttp `Authenticator`: un único refresco por solicitud 401; segundo 401 cierra la sesión. Logout revoca el refresh token en el servidor.
- Inicio con saldos, selección de cuenta, acciones rápidas y últimos movimientos.
- Movimientos por cuenta con filtros de fechas.
- Transferencia en dos pasos: selección de cuenta, socio reciente o número de cuenta destino (por ejemplo, `001-000002`), monto, OTP y confirmación. La clave UUID de idempotencia se conserva entre reintentos y recreaciones del proceso.
- Historial de transferencias, comprobante oficial PDF y `ACTION_SEND` para compartir. Si el endpoint no entrega un PDF válido, se genera un PDF de respaldo con `PdfDocument`.
- Simulador prototipo: **personal 18% anual, 6–36 meses; consumo 15% anual, 6–24 meses**. Muestra cuota mensual, total estimado e intereses, sin comisiones. No constituye una oferta real de crédito.
- Solicitudes de préstamo y estado. Solo `OficialCreditos` puede aprobar/rechazar, con comentario obligatorio.
- `Administrador`: listado/búsqueda de socios, bloqueo/desbloqueo y reporte agregado de transacciones.
- Notificaciones locales del sistema y bandeja in-app inmediata después de operaciones exitosas.
- Desbloqueo con `BiometricPrompt`; permiso de notificaciones solicitado en Android 13+.
- Interfaz premium con ilustraciones vectoriales originales, tarjetas elevadas, estados vacíos, resumen financiero y navegación inferior según rol; el drawer queda como navegación secundaria.
- Icono adaptativo, colores de marca, etiquetas de accesibilidad y navegación según rol.
- La variante debug muestra **Usar demostración** para cargar el socio demo y la URL configurada; las credenciales demo no se incluyen en los recursos de release.

## Cuentas de demostración previstas

El backend debe sembrar estas cuentas para la demo (no se validan ni se incrustan en el APK):

| Rol | Usuario | Contraseña |
| --- | --- | --- |
| Socio | `socio@coopwallet.test` | `Socio123!` |
| Oficial de créditos | `oficial@coopwallet.test` | `Oficial123!` |
| Administrador | `admin@coopwallet.test` | `Admin123!` |

Si el backend usa otras credenciales, reemplázalas en la documentación de demostración del proyecto.

## API y URL de pruebas

La URL base se inyecta en `BuildConfig.API_BASE_URL`. Para cambiarla al compilar:

```powershell
$env:COOPWALLET_API_BASE_URL = 'https://tu-api.example.com/'
.\gradlew.bat assembleDebug
```

También se puede editar en la pantalla de login y se guarda cifrada. Todas las variantes exigen HTTPS; el tráfico cleartext está deshabilitado mediante `network_security_config` y `usesCleartextTraffic=false`.

Los endpoints implementados son los del contrato: autenticación, cuentas/movimientos, transferencias/OTP/comprobante, simulación/solicitudes de préstamo, administración y notificaciones. El mapeador acepta arrays JSON crudos, objetos directos y respuestas envueltas en `data`, `items`, `cuentas`, `accounts`, `movimientos`, `transacciones`, `socios`, `solicitudes` o `notificaciones`.

## Push real (FCM)

La compilación actual **no** incluye Firebase Messaging ni servicio push porque no se suministró `google-services.json`; la app compila sin el plugin de Google Services.

Para activarlo:

1. Crea un proyecto Firebase y registra `com.coopwallet.app` con los SHA-1 de debug y release.
2. Coloca `google-services.json` en `mobile\app\`.
3. Recompila. Gradle detecta el archivo, añade Firebase Messaging, genera los valores de recursos necesarios y compila/registra `CoopWalletMessagingService`; no se aplica un plugin que exija el archivo.
4. Implementa en el backend un endpoint autenticado para guardar tokens FCM por usuario y envía mensajes a esos tokens/tópicos.

`onNewToken` no sube el token automáticamente porque el contrato actual no define ese endpoint. Hasta configurarlo, las notificaciones push reales no funcionan; las notificaciones locales de operaciones sí.

## Limitaciones

- El contrato no incluye búsqueda global de socios. Para selección de destinatario se ofrecen los últimos socios usados y entrada manual del número de cuenta; la API de compatibilidad lo acepta como `cuentaDestinoId` y el servidor sigue validando propiedad y saldo.
- Los datos demo y el sembrado de usuarios dependen del backend.
- El simulador es un prototipo informativo, sin scoring, comisiones, seguros, originación ni motor real de originación de crédito.
- El pago de cuotas, alta de socios y edición de perfil no forman parte del contrato recibido.
- El PDF local de respaldo es informativo y no sustituye un comprobante oficial cuando el servidor puede emitirlo.
- Los permisos denegados se manejan sin bloquear la app; la bandeja local conserva los avisos.

## Pruebas

`app\src\test` cubre amortización francesa, tasas/plazos límite, exclusión de comisiones, parseo de montos, unicidad/formato de claves de idempotencia, arrays crudos y payloads envueltos, alias del backend, OTP demo y alternancia/cursor de contraseñas.
