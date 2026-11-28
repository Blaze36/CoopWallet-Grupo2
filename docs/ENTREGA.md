# CoopWallet — Inventario y condiciones de entrega

**Proyecto:** 8 · **Grupo:** 2 · **Curso:** PMO-0602 Programación Móvil I · **Código:** 4972050-39243000.  
**Responsable del prototipo:** Grupo 2 — Proyecto CoopWallet (prototipo académico), Honduras.  
**Soporte y privacidad:** oliveravila3w@gmail.com.

## 1. Enlaces y stack confirmados

| Elemento | Valor / estado |
|---|---|
| Repositorio | https://github.com/Blaze36/CoopWallet-Grupo2 |
| Página de privacidad | https://blaze36.github.io/CoopWallet-Grupo2/privacy.html |
| API planificada | https://coopwallet-api.onrender.com `[PENDIENTE DE VERIFICACIÓN]` |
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
| Notas de presentación | Incrustadas en PPTX y `docs/PRESENTATION_SCRIPT.md` | 15 notas · 1,653 palabras · ~12,7 min a 130 ppm |
| Vista PDF de diapositivas | `deliverables/Presentacion_CoopWallet_review.pdf` | 15 páginas |
| Guion de demo | `docs/DEMO_STORYBOARD.md` | 4 min 30 s planificados |
| Checklist de demo | `docs/DEMO_CHECKLIST.md` | Incluido; evidencia [COMPLETAR] |
| Validación | `deliverables/VALIDACION.md` y `deliverables/validation.json` | Estructura, páginas, diapositivas y recursos |

## 3. Recursos visuales originales

En `docs/assets/` y copia en `deliverables/assets/`:

- `logo.svg` / `logo.png`: logotipo de **proyecto**, no universitario.
- `architecture.svg` / `.png`: arquitectura Java/MVVM + .NET 10 + EF Core 10.
- `mvvm.svg` / `.png`: flujo unidireccional Android.
- `auth-flow.svg` / `.png`: OTP, JWT, refresh rotativo y biometría local.
- `er-diagram.svg` / `.png`: modelo entidad-relación.
- `gantt.svg` / `.png`: cronograma relativo de 12 semanas.
- `mockup-login`, `mockup-home`, `mockup-transfer`, `mockup-loans`, `mockup-receipt` en SVG/PNG.

Todos se etiquetan como diagramas o maquetas de proyecto. No son capturas de pantalla ni logotipos institucionales.

## 4. Documentación técnica

| Archivo | Estado |
|---|---|
| `docs/API.md` | Borrador de contrato REST y errores |
| `docs/PRIVACY.md` | Borrador de política pública; revisión legal pendiente |
| `docs/DATA_SECURITY.md` | Controles y amenazas; evidencia [COMPLETAR] |
| `docs/DEPLOYMENT.md` | Guía operativa; API y publicación [COMPLETAR] |
| `docs/DEMO_CHECKLIST.md` | Lista de verificación; resultados [COMPLETAR] |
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
| Pruebas unitarias | Informe; resultados [COMPLETAR] |
| Gantt, resultados, conclusiones, APA, IA, glosario y anexos | Informe de 24 páginas |

## 6. Validación realizada

- PDF del informe leído con `pypdf`: 24 páginas.
- DOCX abierto con `python-docx` y exportado con Microsoft Word.
- PPTX abierto con `python-pptx`: 15 diapositivas, 16:9, 15 notas.
- PPTX exportado con Microsoft PowerPoint: PDF de revisión de 15 páginas.
- SVG analizados como XML; PNG abiertos con Pillow.
- Stack final coherente con ASP.NET Core 10, EF Core 10 y Android Java 17/MVVM.
- Inventario y hashes en `deliverables/validation.json`.

La validación de estructura no sustituye pruebas de software, seguridad, rendimiento ni usabilidad.

## 7. Bloqueos académicos

- [ ] `[COMPLETAR NOMBRE(S) DE ESTUDIANTES]`.
- [ ] `[COMPLETAR NOMBRE DEL DOCENTE]`.
- [ ] `[COMPLETAR NOMBRE DE LA UNIVERSIDAD]`.
- [ ] `[COMPLETAR FECHA]`.
- [ ] Añadir logotipo universitario solo si se autoriza; no se ha inventado.
- [ ] Incorporar fuentes institucionales realmente consultadas.
- [ ] Adjuntar resultados y evidencias de pruebas cuando el equipo las ejecute.

## 8. Bloqueos técnicos y de publicación

- [ ] Verificar `https://coopwallet-api.onrender.com`.
- [ ] Aprobar la política del exceso del límite diario gratuito.
- [ ] Configurar y verificar SMTP; declarar FCM solo si se habilita.
- [ ] Confirmar `DemoMode=false` en producción.
- [ ] Integrar y validar PostgreSQL para producción; no usar SQLite en el filesystem gratuito de Render como persistencia durable de datos reales.
- [ ] Completar jurisdicción, bases legales, retenciones, proveedores y derechos en privacidad.
- [ ] Ejecutar pruebas de autorización, idempotencia, concurrencia, refresh y PDF.
- [ ] Completar matriz de dispositivos y verificar target API 36.
- [ ] Resolver vulnerabilidades y adjuntar evidencia.
- [ ] Probar respaldo y restauración con RTO/RPO aprobados.
- [ ] Obtener aprobación técnica, legal y de negocio.
- [ ] Confirmar publicación en Google Play; no se afirma que ya exista.

## 9. Nota sobre Render

El sistema de archivos gratuito de Render puede reiniciarse cuando el servicio queda inactivo. Una base SQLite allí es aceptable para una demostración académica, pero no garantiza persistencia de datos financieros reales. Para producción se recomienda PostgreSQL gestionado, respaldos cifrados y pruebas de restauración.

## 10. Alcance de cambios

Esta tanda creó o actualizó archivos exclusivamente en `docs/` y `deliverables/`. No se modificaron `api/`, `mobile/` ni archivos raíz del proyecto. Los generadores están en `deliverables/` para reproducir los activos.

## 11. Criterio de aceptación final

La entrega académica está completa cuando los bloqueos académicos se cierran y los resultados se sustentan con evidencia. La publicación de una app financiera requiere además cerrar todos los bloqueos técnicos, legales y operativos; un DOCX, PDF o PPTX válido no equivale a autorización de producción.
