# CoopWallet — Documentación

Prototipo académico del **Grupo 2 — Proyecto CoopWallet**, Honduras.  
Curso: **PMO-0602 Programación Móvil I · Proyecto 8** · Código **4972050-39243000**.  
Estudiantes: **Oliver Claudio Avila Castillo; Ovidio Isai Castillo Mejía**.  
Soporte y privacidad: **oliveravila3w@gmail.com**.

## Enlaces confirmados

- Repositorio: https://github.com/Blaze36/CoopWallet-Grupo2
- Privacidad: https://blaze36.github.io/CoopWallet-Grupo2/privacy.html
- API LIVE: https://coopwallet-api.onrender.com
- Swagger LIVE: https://coopwallet-api.onrender.com/swagger/index.html
- Release v1.0.0: https://github.com/Blaze36/CoopWallet-Grupo2/releases/tag/v1.0.0
- APK v1.0.0: https://github.com/Blaze36/CoopWallet-Grupo2/releases/download/v1.0.0/CoopWallet-v1.0.0.apk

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

Resultados verificados: API LIVE y smoke público aprobado; `dotnet test` Release **51/51**; Android **19/19**; lint **0 errores**; Release **0 advertencias/errores**; APK v1.0.0 firmado v2/v3, alineado a 16 KB y público. OpenAPI tiene **39 paths**; se verificaron **401** sin token y **403** para Socio en ruta administrativa. La suite .NET consta en `docs/evidence/api-tests.trx` con fecha **2026-11-28 11:28 (UTC-06:00)** y máquina NZXT; SO/parche exactos y ambiente Android quedan `[COMPLETAR ENTORNO]`. La captura real de Swagger está en `docs/evidence/swagger-public.png` con fecha de captura `[COMPLETAR FECHA DE CAPTURA]`. No se reporta cobertura ni evidencia en dispositivo. La entrega académica usa **APK firmado + GitHub Release público**. Google Play no se creará por el fee de **US$25** y queda opcional/futura. Las maquetas siguen siendo conceptuales. Render es efímero: SQLite sirve para demo, no para datos financieros reales.
