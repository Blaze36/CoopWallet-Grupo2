# CoopWallet — Documentación

Prototipo académico del **Grupo 2 — Proyecto CoopWallet**, Honduras.  
Curso: **PMO-0602 Programación Móvil I · Proyecto 8** · Código **4972050-39243000**.  
Soporte y privacidad: **oliveravila3w@gmail.com**.

## Enlaces confirmados

- Repositorio: https://github.com/Blaze36/CoopWallet-Grupo2
- Privacidad: https://blaze36.github.io/CoopWallet-Grupo2/privacy.html
- API planificada: https://coopwallet-api.onrender.com `[PENDIENTE DE VERIFICACIÓN]`

## Stack documentado

- Android nativo: **Java 17**, XML/Views, ViewBinding, MVVM, ViewModel y LiveData.
- `compileSdk 36`, `targetSdk 36`, `minSdk 26`; Google Play exige target API 36.
- API: **ASP.NET Core 10** con Clean Architecture.
- Persistencia: **EF Core 10 + SQLite para la demo**; PostgreSQL recomendado para producción.
- JWT de 15 minutos, refresh rotativo, OTP, biometría local, idempotencia y PDF.
- SMTP y FCM configurables; `DemoMode` explícito y desactivado en producción.

## Documentos principales

| Archivo | Contenido |
|---|---|
| `INFORME_TECNICO_CoopWallet.md` | Fuente Markdown del informe técnico |
| `API.md` | Endpoints, contratos, errores, idempotencia y préstamos |
| `PRIVACY.md` | Borrador de política de privacidad para app financiera |
| `DATA_SECURITY.md` | Amenazas, controles, sesiones, datos y respuesta a incidentes |
| `DEPLOYMENT.md` | Ambientes, configuración, SQLite/PostgreSQL, Render, Android y operación |
| `DEMO_STORYBOARD.md` | Guion de demostración de 3–5 minutos |
| `DEMO_CHECKLIST.md` | Preparación, verificaciones y evidencia de la demo |
| `PRESENTATION_SCRIPT.md` | Guion de 12–15 minutos; también incrustado en el PPTX |
| `PLACEHOLDERS.md` | Datos y decisiones que el equipo debe completar |
| `ENTREGA.md` | Inventario, requisitos y bloqueos de publicación |
| `assets/` | Logotipo, diagramas y maquetas originales en SVG/PNG |

## Entregables finales

En `deliverables/`:

- `Informe_Tecnico_CoopWallet.docx` — informe editable.
- `Informe_Tecnico_CoopWallet.pdf` — **24 páginas validadas**.
- `Presentacion_CoopWallet.pptx` — **15 diapositivas 16:9**, notas en todas.
- `Presentacion_CoopWallet_review.pdf` — vista de revisión de 15 páginas.
- `assets/` — copia de los recursos visuales.
- `VALIDACION.md` y `validation.json` — comprobaciones de estructura y contenido.
- `build_*.py`, `render_assets.cjs` — generadores reproducibles.

## Estado y límites

El código puede existir sin que las pruebas académicas o la publicación estén verificadas. No se inventan resultados, capturas, nombres, fechas ni cuentas. Las maquetas se etiquetan como conceptuales. El sistema de archivos gratuito de Render puede reiniciarse al quedar inactivo: SQLite sirve para la demostración, no como persistencia durable de datos financieros reales.
