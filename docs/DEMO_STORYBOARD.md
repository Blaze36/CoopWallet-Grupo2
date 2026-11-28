# CoopWallet — Guion de demostración (3–5 minutos)

**Duración planificada:** 4 minutos 30 segundos.  
**Datos:** exclusivamente sintéticos.  
**Objetivo:** mostrar el recorrido del Socio y el control del OficialCreditos, sin presentar maquetas como capturas ni diseño como producto publicado.

## Guion plano

| Tiempo | Pantalla / acción | Narración | Evidencia esperada |
|---:|---|---|---|
| 0:00–0:20 | Portada y diagrama de arquitectura | “CoopWallet es un canal Android para 3,500 miembros de la Cooperativa Mixta La Esperanza. Hoy mostramos un recorrido con datos sintéticos; la API y el smoke están verificados, y la evidencia en dispositivo se completará aparte.” | Alcance y estado honestos |
| 0:20–0:50 | Login → OTP → biometría | “El Socio inicia con credenciales y un código de un solo uso. La sesión de acceso dura 15 minutos y el refresh rota. La biometría desbloquea credenciales locales; la plantilla no viaja al servidor.” | Reto OTP, acceso y método alternativo |
| 0:50–1:15 | Panel y aportaciones | “El panel muestra saldo en lempiras y acciones principales. El Socio consulta únicamente sus cuentas y aportaciones.” | Propiedad y moneda visibles |
| 1:15–2:05 | Transferencia dentro del límite | “Seleccionamos una cuenta de prueba, escribimos un monto dentro del acumulado gratuito y confirmamos. La API valida saldo, propiedad y límite. La misma clave idempotente impide que un doble toque genere otra transferencia.” | Comisión Lps. 0.00 y una sola operación |
| 2:05–2:45 | Exceso del remanente | “La API limita HNL 10,000 por cuenta y día UTC; si se excede, devuelve daily_limit_exceeded y no debita.” | `daily_limit_exceeded`; sin débito |
| 2:45–3:25 | Simulación personal y consumo | “El préstamo personal admite hasta 18% anual y 36 meses; el de consumo, 15% y 24 meses. La simulación muestra cuota y total, pero no constituye aprobación.” | Tasa/plazo y fórmula |
| 3:25–4:05 | OficialCreditos + PDF | “El OficialCreditos abre una solicitud asignada y registra una decisión motivada. El Socio descarga un comprobante generado por el servidor; solo el propietario puede obtenerlo.” | Rol, auditoría y PDF |
| 4:05–4:30 | Cierre | “La API y Swagger están LIVE; el smoke pasó y el APK v1.0.0 está en GitHub Releases. Play es opcional por US$25. La evidencia en dispositivo queda pendiente.” | URL pública y ENTREGA.md |

## Guion narrativo continuo

**0:00–0:20 — Apertura.**  
“CoopWallet es un canal Android para 3,500 miembros de la Cooperativa Mixta La Esperanza. El reto no es solo mostrar un saldo: es hacer que cuentas, aportaciones, transferencias y crédito se operen con reglas claras y permisos adecuados. Esta demostración usa datos sintéticos y distingue el diseño de los resultados todavía por verificar.”

**0:20–0:50 — Acceso.**  
“Comenzamos con credenciales de prueba y un código de un solo uso. El acceso JWT dura 15 minutos; el token de renovación rota y, si se reutiliza, se revoca la familia. La biometría que vemos desbloquea material local en el dispositivo. No se envía una plantilla biométrica al servidor y existe una alternativa con PIN o contraseña.”

**0:50–1:15 — Consulta.**  
“Ya dentro, el Socio ve saldo en lempiras, acciones y aportaciones. La consulta está limitada a sus propios recursos. Esta propiedad se comprueba en la API, no solo ocultando botones en la pantalla.”

**1:15–2:05 — Transferencia.**  
“Ahora transferimos a una cuenta sintética dentro del acumulado gratuito. El sistema muestra remanente y confirma una comisión de cero lempiras. Después repetimos la misma intención con la misma clave idempotente. La respuesta puede repetirse, pero la operación financiera se ejecuta una sola vez.”

**2:05–2:45 — Límite.**  
“Si intentamos superar el remanente, el servidor bloquea la operación y explica el motivo. No hemos inventado una tarifa para el exceso; esa decisión de negocio debe aprobarse. Este rechazo conservador evita cobrar o permitir una operación con una política indefinida.”

**2:45–3:25 — Crédito.**  
“En préstamos, el producto personal tiene una tasa anual máxima de 18 por ciento y 36 meses; el de consumo, 15 por ciento y 24 meses. La app calcula una cuota informativa con amortización fija. El Socio entiende que simular no significa estar aprobado.”

**3:25–4:05 — OficialCreditos y comprobante.**  
“El OficialCreditos revisa una solicitud asignada y registra aprobar o rechazar con un motivo. Después, el Socio descarga el comprobante PDF generado por el servidor. El documento no incluye credenciales, tokens, OTP ni biometría, y el acceso se autoriza por propiedad.”

**4:05–4:30 — Cierre.**  
“La API está LIVE, Swagger expone 39 paths y el smoke público aprobó los flujos principales, incluidos 401 sin token y 403 para Socio en administración. El APK v1.0.0 firmado y el GitHub Release ya son públicos. Google Play queda opcional por el fee de US$25; no afirmamos aprobación. La evidencia en dispositivo sigue pendiente. Gracias.”

## Notas de presentación

- Si una función no está implementada, mostrar la maqueta y decir “maqueta conceptual”; no simular un resultado real.
- Si falla OTP, no revelar el código ni usar datos reales; pasar a la evidencia de prueba o repetir con datos sintéticos.
- Si falla la transferencia, mostrar que no hubo débito parcial y explicar el error estable.
- No mostrar tokens, secretos, números completos de cuenta ni documentos de miembros.
- Mantener el tiempo: el PDF y el cierre son indispensables; acortar la explicación de crédito si hay retraso.

## Recursos

- Presentación: `deliverables/Presentacion_CoopWallet.pptx`.
- Maquetas: `docs/assets/mockup-*.svg` y `.png`.
- Diagramas: `docs/assets/architecture.svg`, `auth-flow.svg`, `er-diagram.svg`, `mvvm.svg`, `gantt.svg`.
- Repositorio: https://github.com/Blaze36/CoopWallet-Grupo2.
- API LIVE: https://coopwallet-api.onrender.com; Swagger: https://coopwallet-api.onrender.com/swagger/index.html.
- APK: https://github.com/Blaze36/CoopWallet-Grupo2/releases/download/v1.0.0/CoopWallet-v1.0.0.apk.
- Release: https://github.com/Blaze36/CoopWallet-Grupo2/releases/tag/v1.0.0. Google Play opcional/futuro por US$25; no se creará cuenta.
- Evidencia real: `docs/evidence/swagger-public.png` (fecha `[COMPLETAR FECHA DE CAPTURA]`) y `docs/evidence/api-tests.trx`.
- Verificación: `docs/DEMO_CHECKLIST.md`.
