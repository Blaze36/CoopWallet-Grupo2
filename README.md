# CoopWallet — Grupo 2, Proyecto 8

Billetera digital académica para los socios de la **Cooperativa Mixta La Esperanza**. Proyecto de **PMO-0602 Programación Móvil I**, carrera de Ingeniería en Computación de la **Universidad Tecnológica de Honduras (UTH)**.

**Grupo 2:** Oliver Claudio Avila Castillo y Ovidio Isai Castillo Mejía.

> **Entorno de demostración:** esta implementación está orientada a la evaluación académica. No procesa dinero real ni sustituye el sistema financiero oficial de una cooperativa. Los datos, correos, OTP y notificaciones de la demostración están aislados.

## Componentes

| Carpeta | Tecnología | Contenido |
|---|---|---|
| `mobile/` | Android nativo, Java, MVVM | App para socio, oficial de créditos y administrador |
| `api/` | ASP.NET Core, Clean Architecture, EF Core | API REST, JWT, roles, reglas financieras y pruebas |
| `docs/` | DOCX, PDF, PPTX, diagramas | Informe, presentación y documentación de seguridad |
| `deliverables/` | APK/AAB y paquete de entrega | Artefactos finales para el aula |
| `store-listing.md` | Google Play | Textos y declaraciones para la ficha de la tienda |

## Funcionalidades

- Registro, verificación de correo, inicio/cierre de sesión y recuperación de contraseña.
- Bloqueo temporal después de cinco intentos fallidos y desbloqueo biométrico.
- Consulta de cuentas de ahorro y aportaciones; movimientos con filtro de fechas.
- Transferencias con OTP, validación de saldo, límite diario de **L 10,000**, idempotencia y débito/crédito atómico.
- Simulación y solicitud de préstamos personales (18 % anual, 36 meses) y de consumo (15 % anual, 24 meses).
- Aprobación o rechazo de solicitudes por el oficial de créditos.
- Gestión de socios, bloqueos y reporte de transacciones por el administrador.
- Comprobante PDF y notificaciones dentro de la app; integración push preparada para Firebase Cloud Messaging.

## Seguridad

- Access token JWT de 15 minutos y refresh token rotativo y revocable.
- Autorización por roles y validación de propiedad de cuentas.
- Contraseñas con hash mediante ASP.NET Core Identity.
- Tokens cifrados en Android con `EncryptedSharedPreferences`.
- Secretos fuera del repositorio, HTTPS, rate limiting y respuestas de error estandarizadas.
- En la demostración pública, `DemoMode` permite verificar el flujo sin proveedor SMTP. **Debe desactivarse en un entorno financiero real.**

## Inicio rápido

### API

Requisitos: .NET SDK 10.

```powershell
cd api
dotnet restore CoopWallet.slnx
dotnet build CoopWallet.slnx
dotnet test CoopWallet.Tests
dotnet run --project CoopWallet.Api
```

Swagger: `https://localhost:7001/swagger` (el puerto exacto se muestra en consola).

### Android

Requisitos: Android Studio, JDK 17, Android SDK 36.

1. Abrir `mobile/` en Android Studio.
2. Configurar la URL pública de la API en `mobile/app/build.gradle` o desde la pantalla de acceso.
3. Compilar con Gradle: `mobile\gradlew.bat assembleDebug`.
4. Instalar el APK generado en `mobile/app/build/outputs/apk/debug/`.

Las instrucciones detalladas están en `mobile/README.md` y `api/README.md`.

## Usuarios de demostración

| Rol | Correo | Contraseña |
|---|---|---|
| Socio | `socio@coopwallet.test` | `Socio123!` |
| Oficial de créditos | `oficial@coopwallet.test` | `Oficial123!` |
| Administrador | `admin@coopwallet.test` | `Admin123!` |

## Estado de entrega

- API pública: https://coopwallet-api.onrender.com
- Swagger público: https://coopwallet-api.onrender.com/swagger/index.html
- Repositorio: https://github.com/Blaze36/CoopWallet-Grupo2
- Descarga pública del APK: https://github.com/Blaze36/CoopWallet-Grupo2/releases/download/v1.0.0/CoopWallet-v1.0.0.apk
- Release completa: https://github.com/Blaze36/CoopWallet-Grupo2/releases/tag/v1.0.0
- Google Play: no publicado; es opcional y exige una cuenta de desarrollador de US$25.
- APK firmado: `deliverables/CoopWallet-v1.0.0.apk`
- AAB preparado para una futura publicación: `deliverables/CoopWallet-v1.0.0.aab`

La instalación directa del APK y el repositorio público cumplen la entrega académica sin costo. Google Play se reserva como opción futura porque su cuenta de desarrollador tiene un pago único obligatorio de US$25 y añade declaraciones, revisión y requisitos de probadores.

## Trabajo en equipo y defensa

Cada integrante debe comprender y poder explicar su código. Las pruebas, los diagramas y la documentación permiten preparar la defensa individual. El uso de asistentes de IA se declara en los anexos del informe.

## Licencia y datos

Proyecto académico. No se incluyen datos personales reales de socios ni secretos de servicios. La licencia definitiva debe ser definida por el grupo y la institución antes de una explotación comercial.
