# CoopWallet — Inventario y condiciones de entrega

**Proyecto:** 8 · **Grupo:** 2 · **Curso:** PMO-0602 Programación Móvil I · **Código:** 4972050-39243000.  
**Responsable del prototipo:** Grupo 2 — Proyecto CoopWallet (prototipo académico), Honduras.  
**Estudiantes:** Oliver Claudio Avila Castillo; Ovidio Isai Castillo Mejía.  
**Soporte y privacidad:** oliveravila3w@gmail.com.

## 1. Enlaces y stack confirmados

| Elemento | Valor / estado |
|---|---|
| Repositorio | https://github.com/Blaze36/CoopWallet-Grupo2 |
| Página de privacidad | https://blaze36.github.io/CoopWallet-Grupo2/privacy.html |
| Universidad | Universidad Tecnológica de Honduras (UTH); logotipo autorizado incorporado |
| Estudiantes | Oliver Claudio Avila Castillo; Ovidio Isai Castillo Mejía |
| Entrega académica | APK v1.0.0 firmado + GitHub Release v1.0.0 públicos |
| Google Play | No se creará cuenta por el fee obligatorio de US$25; opcional y futura, no requerida |
| API LIVE | https://coopwallet-api.onrender.com |
| Swagger LIVE | https://coopwallet-api.onrender.com/swagger/index.html |
| Android | Java 17 · XML/Views · ViewBinding · MVVM · ViewModel/LiveData |
| SDK Android | compileSdk 36 · targetSdk 36 · minSdk 26; Google Play exige target API 36 |
| Backend | ASP.NET Core 10 · Clean Architecture · EF Core 10 |
| Persistencia | SQLite para demo; PostgreSQL recomendado para producción |
| Entrega configurable | SMTP y FCM; `DemoMode` explícito y desactivado en producción |

## 2. Entregables académicos

| Elemento | Ruta | Validación |
|---|---|---|
| Informe editable | `deliverables/Informe_Tecnico_CoopWallet.docx` | DOCX válido |
| Informe PDF | `deliverables/Informe_Tecnico_CoopWallet.pdf` | **24 páginas** |
| Fuente del informe | `docs/INFORME_TECNICO_CoopWallet.md` | Texto editable |
| Presentación | `deliverables/Presentacion_CoopWallet.pptx` | **15 diapositivas 16:9** |
| Notas de presentación | Incrustadas en PPTX y `docs/PRESENTATION_SCRIPT.md` | 15 notas · 1,729 palabras · ~13,3 min a 130 ppm |
| Vista PDF de diapositivas | `deliverables/Presentacion_CoopWallet_review.pdf` | 15 páginas |
| APK firmado v1.0.0 | https://github.com/Blaze36/CoopWallet-Grupo2/releases/download/v1.0.0/CoopWallet-v1.0.0.apk | Público; v2/v3; 16 KB alineado |
| GitHub Release v1.0.0 | https://github.com/Blaze36/CoopWallet-Grupo2/releases/tag/v1.0.0 | Público |
| Guion de demo | `docs/DEMO_STORYBOARD.md` | 4 min 30 s planificados |
| Checklist de demo | `docs/DEMO_CHECKLIST.md` | Incluido; evidencia de dispositivo [COMPLETAR] |
| Evidencia .NET | `docs/evidence/api-tests.trx` | 51/51; 2026-11-28 11:28 UTC-06:00 |
| Evidencia Swagger | `docs/evidence/swagger-public.png` | Captura real; fecha [COMPLETAR FECHA DE CAPTURA] |
| Validación | `deliverables/VALIDACION.md` y `deliverables/validation.json` | Estructura, páginas, diapositivas y recursos |

## 3. Recursos visuales originales

En `docs/assets/` y copia en `deliverables/assets/`:

- `universidad-uth.png`: logotipo institucional UTH autorizado, procedente de la asignación.
- `logo.svg` / `logo.png`: logotipo de **proyecto** CoopWallet.
- `architecture.svg` / `.png`: arquitectura Java/MVVM + .NET 10 + EF Core 10.
- `mvvm.svg` / `.png`: flujo unidireccional Android.
- `auth-flow.svg` / `.png`: OTP, JWT, refresh rotativo y biometría local.
- `er-diagram.svg` / `.png`: modelo entidad-relación.
- `gantt.svg` / `.png`: cronograma relativo de 12 semanas.
- `mockup-login`, `mockup-home`, `mockup-transfer`, `mockup-loans`, `mockup-receipt` en SVG/PNG.

Los diagramas y maquetas se etiquetan como recursos de proyecto y no son capturas. El logo UTH es el único recurso institucional y cuenta con autorización de la fuente de la asignación.

## 4. Documentación técnica

| Archivo | Estado |
|---|---|
| `docs/API.md` | Contrato verificado; rutas originales y alias móviles |
| `docs/PRIVACY.md` | Borrador de política pública; revisión legal pendiente |
| `docs/DATA_SECURITY.md` | Controles y amenazas; evidencia [COMPLETAR] |
| `docs/DEPLOYMENT.md` | API y Release LIVE; operación productiva [COMPLETAR] |
| `docs/DEMO_CHECKLIST.md` | Smoke aprobado; evidencia de dispositivo [COMPLETAR] |
| `docs/ENTREGA.md` | Este inventario |
| `docs/PLACEHOLDERS.md` | Lista consolidada de campos pendientes |
| `docs/README.md` | Índice general |

## 5. Cobertura de requerimientos

| Requisito | Dónde se documenta |
|---|---|
| 3,500 miembros, cuentas y aportaciones | Informe, API y demo |
| Transferencias y límite gratuito Lps. 10,000 | Informe, API, mockup y pruebas |
| Préstamo personal 18% / 36 meses | Informe, API, mockup y pruebas |
| Préstamo consumo 15% / 24 meses | Informe, API, mockup y pruebas |
| Roles Socio/OficialCreditos/Administrador | Informe, matriz de permisos y seguridad |
| Android MVVM | Arquitectura, MVVM, bibliotecas y presentación |
| ASP.NET Core 10 Clean Architecture | Arquitectura, bibliotecas y despliegue |
| EF Core 10 SQLite/PostgreSQL-ready | ER, arquitectura y despliegue |
| JWT 15 min + refresh rotativo + OTP | Auth-flow, API y seguridad |
| Idempotencia | API, código, pruebas y demo |
| Biometría | Auth-flow, seguridad y mockup |
| PDF | API, seguridad, mockup y demo |
| Pruebas unitarias | API 51/51; Android 19/19; lint 0; Release 0/0 |
| Gantt, resultados, conclusiones, APA, IA, glosario y anexos | Informe de 24 páginas |

## 6. Validación realizada

- PDF del informe leído con `pypdf`: 24 páginas.
- DOCX abierto con `python-docx` y exportado con Microsoft Word.
- PPTX abierto con `python-pptx`: 15 diapositivas, 16:9, 15 notas.
- PPTX exportado con Microsoft PowerPoint: PDF de revisión de 15 páginas.
- SVG analizados como XML; PNG abiertos con Pillow.
- Stack final coherente con ASP.NET Core 10, EF Core 10 y Android Java 17/MVVM.
- API LIVE y smoke público aprobado; OpenAPI con 39 paths y alias requeridos.
- GET `/api/cuentas` sin token: 401; GET `/api/admin/socios` con Socio: 403.
- `dotnet test` Release: 51/51; Android: 19/19; lint: 0 errores; Release: 0 advertencias/errores.
- Suite .NET fechada 2026-11-28 11:28 (UTC-06:00), máquina NZXT; SO/parche exactos y ambiente Android `[COMPLETAR ENTORNO]`; cobertura no reportada.
- Inventario y hashes en `deliverables/validation.json`.

La validación de estructura no sustituye pruebas de software, seguridad, rendimiento ni usabilidad.

## 7. Bloqueos académicos

- [ ] `[COMPLETAR NÚMERO(S) DE CUENTA]`.
- [ ] `[COMPLETAR NOMBRE DEL DOCENTE]`.
- [ ] `[COMPLETAR FECHA]`.
- [ ] Incorporar fuentes institucionales realmente consultadas.
- [ ] Completar fecha y detalle del entorno de las pruebas verificadas.
- [ ] Adjuntar evidencia de emulador/dispositivo y el informe del smoke público.

## 8. Estado de publicación y bloqueos operativos

La entrega académica ya cuenta con un **APK v1.0.0 firmado** y un **GitHub Release público**. La API y Swagger están LIVE. No se creará una cuenta de desarrollador de Google Play porque exige un fee obligatorio de **US$25**. La publicación en Play es opcional y futura; no es un requisito de la asignación y no se afirma aprobación ni disponibilidad.

- [x] APK firmado y GitHub Release público disponibles.
- [x] API y Swagger LIVE verificados.
- [x] Límite verificado: HNL 10,000 por cuenta/día UTC; exceso rechazado por la API.
- [ ] Configurar y verificar SMTP; declarar FCM solo si se habilita.
- [ ] Confirmar `DemoMode=false` en producción.
- [ ] Integrar y validar PostgreSQL para producción; no usar SQLite en el filesystem gratuito de Render como persistencia durable de datos reales.
- [ ] Completar jurisdicción, bases legales, retenciones, proveedores y derechos en privacidad.
- [x] Smoke público: autorización, idempotencia, refresh, PDF y flujos principales aprobados; evidencia de dispositivo pendiente.
- [ ] Completar matriz de dispositivos y verificar target API 36.
- [ ] Resolver vulnerabilidades y adjuntar evidencia.
- [ ] Probar respaldo y restauración con RTO/RPO aprobados.
- [ ] Obtener aprobación técnica, legal y de negocio.
- [ ] Google Play no se creará por decisión de costo; si se decide publicar en el futuro, requerirá cuenta, fee de US$25 y revisión propia de la tienda.

## 9. Nota sobre Render

El sistema de archivos gratuito de Render puede reiniciarse cuando el servicio queda inactivo. Una base SQLite allí es aceptable para una demostración académica, pero no garantiza persistencia de datos financieros reales. Para producción se recomienda PostgreSQL gestionado, respaldos cifrados y pruebas de restauración.

## 10. Alcance de cambios

Esta tanda creó o actualizó archivos exclusivamente en `docs/` y `deliverables/`. No se modificaron `api/`, `mobile/` ni archivos raíz del proyecto. Los generadores están en `deliverables/` para reproducir los activos.

## 11. Criterio de aceptación final

La entrega académica cuenta con los documentos, el APK firmado y el GitHub Release público. Faltan cerrar cuentas, docente, fecha y evidencia de dispositivo; Google Play no es requisito. La operación de una app financiera real exige cerrar los bloqueos técnicos, legales y operativos; ningún artefacto académico equivale por sí solo a autorización de producción financiera.
