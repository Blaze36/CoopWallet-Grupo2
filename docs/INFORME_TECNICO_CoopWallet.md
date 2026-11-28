# CoopWallet — Informe técnico

> PMO-0602 Programación Móvil I · Grupo 2 · Proyecto 8 · Código 4972050-39243000


---

## Página 1. Portada

![Logotipo UTH autorizado](assets/universidad-uth.png) ![Logotipo CoopWallet](assets/logo.png)

*Logotipo autorizado de la Universidad Tecnológica de Honduras (UTH) y logotipo de proyecto CoopWallet.*

**INFORME TÉCNICO**

# CoopWallet

Billetera digital nativa para la Cooperativa Mixta La Esperanza

| Dato académico | Valor |
| --- | --- |
| Carrera | Ingeniería en Computación |
| Curso | PMO-0602 Programación Móvil I |
| Grupo / Proyecto | Grupo 2 · Proyecto 8 |
| Código de fuente | 4972050-39243000 |
| Estudiante(s) | Oliver Claudio Avila Castillo; Ovidio Isai Castillo Mejía |
| Número(s) de cuenta | [COMPLETAR NÚMERO(S) DE CUENTA] |
| Docente | [COMPLETAR NOMBRE DEL DOCENTE] |
| Universidad | Universidad Tecnológica de Honduras (UTH) |
| Fecha | [COMPLETAR FECHA] |

> **Nota:** Los campos entre corchetes son obligatorios para la entrega final. El logo UTH procede de la fuente autorizada de la asignación. No se han inventado nombres, fechas, otros logotipos, cuentas, capturas ni enlaces públicos.


---

## Página 2. Resumen ejecutivo

*CoopWallet propone un canal móvil seguro y comprensible para 3,500 miembros de la Cooperativa Mixta La Esperanza.*

El proyecto integra consulta de cuentas y aportaciones, transferencias en lempiras, solicitud y seguimiento de préstamos, comprobantes PDF y administración por roles. La solución combina una aplicación Android nativa en Java 17 con ViewBinding y MVVM, y una API ASP.NET Core 10 organizada con Clean Architecture. EF Core 10 utiliza SQLite en la demostración; PostgreSQL es el proveedor recomendado para producción y su integración debe validarse.

La autenticación utiliza acceso JWT de 15 minutos, tokens de renovación rotativos, verificación OTP y desbloqueo biométrico local. Las operaciones financieras incorporan propiedad del recurso, idempotencia, validación de reglas en el servidor y auditoría. El informe es un diseño técnico y un plan de verificación: la existencia del código no sustituye pruebas ejecutadas ni autorización de publicación.

| Parámetro | Valor de requerimiento |
| --- | --- |
| Población objetivo | 3,500 miembros |
| Transferencias | Hasta HNL 10,000 por cuenta origen y día UTC; exceso rechazado con daily_limit_exceeded |
| Préstamo personal | Tasa anual máxima 18%; plazo máximo 36 meses |
| Préstamo de consumo | Tasa anual máxima 15%; plazo máximo 24 meses |
| Roles | Socio · OficialCreditos · Administrador |
| Sesión | Access token 15 min + refresh rotativo + OTP; biometría local opcional |

### Declaración de uso de inteligencia artificial

Se utilizó IA generativa para asistir la codificación, la documentación y la configuración de despliegue, además de apoyar la redacción, la estructuración, los diagramas originales y los ejemplos de código. El grupo debe revisar, comprender y validar todo el código, la configuración y las evidencias, completar los marcadores y conservar evidencia propia. La IA no sustituye las decisiones de negocio de la cooperativa ni la aprobación académica, técnica o legal.

| Control | Estado |
| --- | --- |
| Versión del documento | Borrador técnico 1.0 |
| Responsable de revisión | [COMPLETAR RESPONSABLE] |
| Aprobación académica | [COMPLETAR ESTADO DE APROBACIÓN] |
| Repositorio público | https://github.com/Blaze36/CoopWallet-Grupo2 |
| Página de privacidad | https://blaze36.github.io/CoopWallet-Grupo2/privacy.html |
| API LIVE / Swagger | https://coopwallet-api.onrender.com · https://coopwallet-api.onrender.com/swagger/index.html |
| Evidencia de implementación | [COMPLETAR RUTA INTERNA DE EVIDENCIA] |


---

## Página 3. Contenido

*Índice editorial de las 24 páginas del informe. Los títulos también están disponibles en el panel de navegación del DOCX.*

| Sección | Página |
| --- | --- |
| 1. Portada | 1 |
| 2. Resumen ejecutivo y declaración de IA | 2 |
| 3. Contenido | 3 |
| 4. Introducción, objetivos y metodología | 4 |
| 5. Problema, justificación y alcance | 5 |
| 6. Actores, roles y reglas de negocio | 6 |
| 7. Requisitos funcionales | 7 |
| 8. Requisitos no funcionales | 8 |
| 9. Casos de uso | 9 |
| 10. Arquitectura general | 10 |
| 11. Diseño Android MVVM | 11 |
| 12. Modelo de datos ER | 12 |
| 13. API y contratos | 13 |
| 14. JWT, refresh, OTP y biometría | 14 |
| 15. Integridad de operaciones | 15 |
| 16. Modelo de amenazas y seguridad | 16 |
| 17. UI, maquetas e índice de imágenes | 17 |
| 18. Bibliotecas y compatibilidad | 18 |
| 19. Código representativo documentado | 19 |
| 20. Pruebas unitarias e integrales | 20 |
| 21. Despliegue y operación | 21 |
| 22. Cronograma, resultados y validación | 22 |
| 23. Conclusiones y bibliografía APA | 23 |
| 24. Glosario y anexos | 24 |

### Cómo leer este documento

- Los diagramas SVG/PNG son recursos originales del proyecto y se identifican como «diagrama de proyecto».
- Las maquetas Android son conceptuales; no son capturas de una aplicación ejecutada.
- Las tablas de pruebas describen casos previstos. Los resultados reales deben anexarse sin reemplazar los marcadores por valores supuestos.
- Los documentos API.md, PRIVACY.md, DATA_SECURITY.md, DEPLOYMENT.md, DEMO_CHECKLIST.md y ENTREGA.md amplían el contenido operativo.


---

## Página 4. Introducción, objetivos y metodología

*La transformación digital de una cooperativa debe conservar claridad, control y confianza; no basta con trasladar formularios a una pantalla.*

### 1.1 Contexto

La Cooperativa Mixta La Esperanza atiende a 3,500 miembros y gestiona relaciones que incluyen cuentas, aportaciones, transferencias y crédito. CoopWallet se plantea como una interfaz móvil para acercar estos servicios al Socio y como una herramienta de trabajo para el personal crediticio y administrativo. El alcance se limita al canal Android y a una API segura; no se propone reemplazar el sistema contable ni la toma de decisiones crediticias.

### 1.2 Objetivo general

Diseñar y documentar una solución Android nativa en Java 17 con MVVM, API .NET 10 y EF Core 10, usando SQLite para la demo y PostgreSQL recomendado para producción, con controles de identidad, autorización, integridad, privacidad y trazabilidad adecuados para una aplicación financiera cooperativa.

### 1.3 Objetivos específicos

- Definir actores, permisos y reglas de negocio verificables para los tres roles requeridos.
- Especificar cuentas, aportaciones, transferencias, préstamos, pagos, comprobantes y eventos de auditoría.
- Establecer contratos REST versionados y una estrategia de autenticación con JWT, refresh rotativo, OTP y biometría.
- Aplicar MVVM y flujo unidireccional de estado para separar interfaz, reglas y acceso a datos.
- Documentar pruebas, despliegue, privacidad, seguridad y una demostración reproducible.

### 1.4 Metodología propuesta

Se emplea una metodología iterativa y centrada en riesgos: levantamiento con usuarios [COMPLETAR ENTREVISTAS],priorización MoSCoW, prototipado de baja fidelidad, definición de contratos, construcción por vertical slices y verificación continua. Cada entrega debe incluir criterios de aceptación y evidencia. La falta de entrevistas o mediciones se marca explícitamente; no se sustituye por suposiciones presentadas como hechos.

### 1.5 Audiencia

El informe se dirige al equipo de desarrollo, docencia, personal de la cooperativa y revisores de seguridad o privacidad. La terminología financiera se explica en el glosario y las decisiones pendientes se concentran en docs/ENTREGA.md.


---

## Página 5. Problema, justificación y alcance

*El problema no es únicamente la falta de una app: es la necesidad de operar con reglas consistentes, evidencia y acceso según responsabilidad.*

| Síntoma o riesgo | Impacto potencial | Evidencia por completar |
| --- | --- | --- |
| Consulta de saldo y aportaciones fragmentada | Dudas y reprocesos del Socio | [COMPLETAR ENTREVISTA O REGISTRO] |
| Transferencias sin límite visible | Costos inesperados y errores de monto | [COMPLETAR POLÍTICA VIGENTE] |
| Solicitudes crediticias sin trazabilidad | Decisiones inconsistentes | [COMPLETAR PROCEDIMIENTO] |
| Credenciales o sesiones compartidas | Riesgo de suplantación | [COMPLETAR EVALUACIÓN] |
| Comprobantes dispersos | Dificultad de conciliación | [COMPLETAR MUESTRA] |
| Acceso administrativo amplio | Exposición innecesaria de datos | [COMPLETAR MATRIZ ACTUAL] |

### 2.1 Justificación

Para 3,500 miembros, un canal bien diseñado puede reducir consultas repetitivas, mejorar la comprensión de saldos y facilitar el seguimiento de solicitudes. El valor no se mide solo por funcionalidades: depende de que el Socio entienda el límite gratuito, que el OficialCreditos vea expedientes completos y que el Administrador pueda auditar cambios sin editar silenciosamente operaciones financieras. La justificación cuantitativa definitiva requiere una línea base y mediciones propias [COMPLETAR INDICADORES].

| Dentro del alcance | Fuera del alcance inicial |
| --- | --- |
| Android nativo; cuentas y aportaciones; transferencias; simulación, solicitud y seguimiento de préstamos; PDF; roles; auditoría | Banca por web, cajeros, pagos con tarjeta, contabilidad general, nómina, seguros, marketplace |
| API REST .NET 10; EF Core 10; SQLite para la demo; PostgreSQL recomendado para producción | Migración completa del sistema legado sin inventario aprobado |
| OTP y biometría local; panel de demostración; documentación y guion | Biometría en servidor, aprobación crediticia automática, publicación pública no autorizada |

> **Nota:** Regla verificada en la API: HNL 10,000 acumulados por cuenta origen y día UTC. El exceso se rechaza con daily_limit_exceeded; no se inventa una comisión. El tratamiento de reversiones sobre el acumulado sigue [COMPLETAR].

### 2.2 Criterios de éxito propuestos

Que un Socio consulte saldo, transferir dentro del límite, simular un préstamo y descargar un comprobante sin ayuda; que el OficialCreditos registre una decisión trazable; que un Administrador gestione roles sin modificar historiales; y que ninguna prueba de autorización o duplicación pendiente quede sin resolver. Las metas de tiempo y adopción se completarán tras una medición real.


---

## Página 6. Actores, roles y reglas de negocio

*La autorización se evalúa en cada recurso: rol, propiedad, estado y propósito de la operación.*

| Actor | Permisos previstos | Restricciones |
| --- | --- | --- |
| Socio | Ver cuentas y aportaciones propias; transferir desde cuenta propia; simular y solicitar préstamos; consultar pagos y comprobantes propios | No consultar ni operar recursos de otro miembro; no aprobar sus solicitudes |
| OficialCreditos | Revisar expedientes asignados; simular; registrar decisión motivada; consultar plan de pagos | No cambiar tasa/plazo fuera de catálogo; no alterar transferencias o saldos |
| Administrador | Gestionar miembros, usuarios, roles, catálogos y parámetros; consultar auditoría | No editar directamente saldos o historiales; correcciones por asientos reversibles |
| Proveedor OTP | Entregar un código al canal previamente validado | No recibe contraseñas, biometría ni historial financiero |
| Operador / servicio | Ejecutar respaldos, monitoreo y recuperación autorizada | Acceso mínimo, registro y aprobación para acciones sensibles |

### 3.1 Algoritmo de autorización

- Autenticar al usuario y validar access token, firma, audiencia, emisor y caducidad.
- Cargar rol y estado del usuario desde el servidor; no confiar en el rol enviado por Android.
- Verificar la propiedad del recurso o una asignación crediticia explícita.
- Validar el estado de la entidad y las reglas de transición antes de modificar datos.
- Registrar actor, acción, recurso, resultado y correlación sin secretos ni montos innecesarios en logs.

### 3.2 Reglas de negocio

| ID | Regla |
| --- | --- |
| RN-01 | Una transferencia debita una cuenta perteneciente al Socio autenticado y acredita una cuenta destino válida; ambas en Lps. |
| RN-02 | El acumulado de transferencias completadas por cuenta origen y día UTC determina el límite de HNL 10,000; el exceso se rechaza. |
| RN-03 | La API verifica el límite al crear el OTP y de nuevo al confirmar; el tratamiento de reversiones sobre el acumulado está [COMPLETAR]. |
| RN-04 | Préstamo personal: tasa anual ≤ 18% y plazo ≤ 36 meses. Consumo: tasa anual ≤ 15% y plazo ≤ 24 meses. |
| RN-05 | La simulación es informativa; la aprobación requiere decisión del OficialCreditos y no se infiere de la elegibilidad. |
| RN-06 | Montos decimales; no se usan punto flotante. El saldo no puede quedar negativo en una operación atómica. |
| RN-07 | Los estados y eventos financieros son inmutables; se corrigen con reversión o ajuste auditado. |

> **Nota:** Si una persona posee más de un rol, los permisos se combinan explícitamente. Ser Administrador no concede automáticamente acceso a operar como Socio sobre cualquier cuenta.


---

## Página 7. Requisitos funcionales

*Cada requisito incluye una condición observable para poder convertirse en prueba de aceptación.*

| ID | Requisito | Prioridad | Aceptación resumida |
| --- | --- | --- | --- |
| RF-01 | Vincular Socio y usuario | Alta | Solo Administrador crea/activa; el Socio no elige su membresía |
| RF-02 | Inicio de sesión con OTP | Alta | Credenciales válidas más reto OTP; códigos con caducidad e intentos |
| RF-03 | Sesión y biometría | Alta | JWT 15 min, refresh rotativo, reuso detectado; biometría solo local |
| RF-04 | Consultar cuentas | Alta | Solo cuentas propias; saldo y moneda visibles |
| RF-05 | Consultar aportaciones | Alta | Historial propio con filtros y detalle; registros administrativos auditados |
| RF-06 | Transferir | Alta | Validar cuenta, saldo, límite y confirmación; ejecución atómica |
| RF-07 | Historial de transferencias | Alta | Estados, referencia interna y filtros; nunca datos de otros Socios |
| RF-08 | Simular préstamo | Alta | Monto, tasa y plazo; cuota y total informativos |
| RF-09 | Solicitar préstamo personal | Alta | Tasa ≤ 18%, plazo ≤ 36; solicitud queda pendiente |
| RF-10 | Solicitar préstamo de consumo | Alta | Tasa ≤ 15%, plazo ≤ 24; solicitud queda pendiente |
| RF-11 | Revisar solicitud crediticia | Alta | OficialCreditos registra aprobar/rechazar con motivo |
| RF-12 | Plan y pagos de préstamo | Media | Cronograma coherente; pago registrado con trazabilidad |
| RF-13 | Comprobante PDF | Alta | Solo propietario/rol autorizado; contenido mínimo y descarga segura |
| RF-14 | Administrar usuarios y roles | Alta | Cambios de rol auditados; sesiones afectadas se revocan |
| RF-15 | Auditoría | Alta | Eventos consultables por Administrador; sin secretos |
| RF-16 | Manejo de errores y caché | Media | Mensajes comprensibles; lectura offline solo si se aprueba y protege |

### 4.1 Priorización

El primer vertical entregable cubre RF-02 a RF-07 y RF-13. El segundo incorpora el expediente crediticio RF-08 a RF-12. RF-14 y RF-15 son transversales y deben existir antes de una demostración con datos que no sean de prueba. RF-16 no permite encolar transferencias o pagos offline: una operación sensible requiere confirmación del servidor.


---

## Página 8. Requisitos no funcionales

*Las metas siguientes son propuestas de diseño y deben validarse en el entorno y dispositivos aprobados.*

| Categoría | Requisito / meta propuesta | Verificación |
| --- | --- | --- |
| Seguridad | TLS; JWT validado; refresh rotativo; OTP; autorización por recurso; secretos fuera del repositorio | Pruebas de abuso y revisión de configuración |
| Privacidad | Minimización, finalidad explícita, retención aprobada y ejercicio de derechos | Revisión de PRIVACY.md y inventario de datos |
| Integridad | Transacciones atómicas, idempotencia, precisión decimal y conciliación | Pruebas de concurrencia y reversión |
| Rendimiento | Referencia propuesta: lecturas p95 < 500 ms y escrituras p95 < 1.5 s bajo carga [COMPLETAR CARGA] | Prueba de carga y entorno documentado |
| Experiencia móvil | Arranque en frío ≤ 2 s en [COMPLETAR DISPOSITIVO DE REFERENCIA]; estados de carga y error | Medición en dispositivo físico |
| Disponibilidad | Objetivo y ventana de mantenimiento [COMPLETAR SLA] | Monitoreo y simulacro |
| Compatibilidad | Java 17; compileSdk/targetSdk 36; minSdk 26; Google Play exige target API 36 | Matriz de dispositivos y pruebas |
| Accesibilidad | Contraste, objetivos táctiles, texto escalable y descripciones; objetivo WCAG 2.2 AA | Revisión manual y TalkBack |
| Mantenibilidad | MVVM, Clean Architecture, contratos tipados, análisis estático y revisiones | Inspección de dependencias y cobertura |
| Auditoría | Eventos de seguridad y negocio correlacionados, protegidos y con retención aprobada | Consulta de muestra y prueba de inmutabilidad |
| Portabilidad | SQLite para demo; PostgreSQL recomendado y pendiente de integrar/validar | Suite y comparación de proveedores |
| Observabilidad | Logs estructurados, métricas, trazas y alertas sin tokens, OTP ni datos sensibles | Revisión de logs y tablero |

### 5.1 Puertas de calidad

- No publicar con vulnerabilidades críticas o altas abiertas; el resto requiere tratamiento y responsable aprobado.
- Toda operación financiera debe tener pruebas de propiedad, límite, duplicado y estado inválido.
- La aplicación no debe registrar tokens, contraseñas, OTP ni plantillas biométricas.
- Toda afirmación de rendimiento o cobertura debe incluir ambiente, carga, dispositivo y evidencia [COMPLETAR].


---

## Página 9. Casos de uso

*Los casos priorizan el resultado del actor y hacen explícitos los caminos alternos de seguridad.*

| Caso | Actor principal | Resultado esperado |
| --- | --- | --- |
| CU-01 Iniciar sesión | Socio / personal | Sesión válida tras credenciales y OTP |
| CU-02 Consultar cuentas | Socio | Cuentas y saldo propios visibles |
| CU-03 Transferir | Socio | Débito/crédito atómico o rechazo explicado |
| CU-04 Consultar aportaciones | Socio | Historial propio y detalle |
| CU-05 Simular préstamo | Socio / OficialCreditos | Cuota y total sin crear aprobación |
| CU-06 Solicitar préstamo | Socio | Expediente pendiente con términos |
| CU-07 Decidir solicitud | OficialCreditos | Decisión motivada y auditada |
| CU-08 Descargar comprobante | Socio | PDF autorizado de operación propia |
| CU-09 Gestionar roles | Administrador | Permisos actualizados y sesiones revisadas |
| CU-10 Consultar auditoría | Administrador | Eventos relevantes sin secretos |

### 6.1 CU-03 Transferir · flujo principal

- Precondición: Socio autenticado con cuenta activa y saldo suficiente.
- El Socio selecciona cuenta origen, destino y monto; la app muestra remanente gratuito y comisión.
- El Socio confirma; la app genera una Idempotency-Key por intento y la reutiliza al reintentar.
- La API valida token, propiedad, estado, saldo y límite dentro de una transacción.
- La API registra transferencia, movimientos y auditoría; devuelve referencia interna y estado.
- La app muestra resultado y permite descargar el comprobante cuando corresponda.

### 6.2 Alternos y CU-07 Decisión crediticia

En CU-03, saldo insuficiente, cuenta inválida, sesión caducada o límite excedido producen un error estable sin débito parcial. Una clave repetida con la misma solicitud devuelve el resultado original; con carga distinta devuelve conflicto. En CU-07, el OficialCreditos abre un expediente asignado, revisa términos e historial autorizado, selecciona aprobar o rechazar, escribe un motivo y confirma. La API congela la versión revisada; un cambio posterior exige nueva revisión.


---

## Página 10. Arquitectura general

*La separación por capas permite probar reglas sin interfaz y cambiar el proveedor de persistencia sin reescribir el dominio.*

![Figura 2. Arquitectura de proyecto: Android Java/MVVM, API .NET 10 Clean Architecture y EF Core 10.](assets/architecture.png)

*Figura 2. Arquitectura de proyecto: Android Java/MVVM, API .NET 10 Clean Architecture y EF Core 10.*

### 7.1 Decisiones

- Android usa Java 17, XML/Views, ViewBinding, ViewModel y LiveData con flujo unidireccional; la lógica financiera no reside en vistas.
- La API expone contratos REST bajo /api; Application coordina casos de uso y Domain contiene reglas sin dependencias de frameworks.
- Infrastructure implementa EF Core, JWT, OTP, PDF y logging. Las dependencias apuntan hacia Domain.
- SQLite se usa en la demostración mediante EF Core 10; PostgreSQL se recomienda para producción. El proveedor PostgreSQL y la paridad de rendimiento siguen por validar.
- Toda escritura financiera pasa por una transacción y una comprobación de idempotencia del lado servidor.

| Componente | Responsabilidad |
| --- | --- |
| API / Controllers | Autenticar, validar contrato, autorizar y devolver errores estables |
| Application | Orquestar reglas, unidades de trabajo y resultados tipados |
| Domain | Entidades, valores, límites, estados y excepciones de negocio |
| Infrastructure | EF Core, proveedores, seguridad técnica, comprobantes y observabilidad |
| Android | Experiencia de Socio y personal; caché y biometría local |


---

## Página 11. Diseño Android MVVM

*La interfaz observa estado inmutable; las acciones del usuario viajan al ViewModel y luego al dominio.*

![Figura 3. Diagrama de proyecto del flujo unidireccional MVVM en Android.](assets/mvvm.png)

*Figura 3. Diagrama de proyecto del flujo unidireccional MVVM en Android.*

### 8.1 Estado, eventos y efectos

Cada pantalla expone un UiState con datos, carga, error y habilitación de acciones mediante LiveData. Los eventos one-shot, como navegación o mensajes, se encapsulan para no repetirse al recrear la vista. El ViewModel no conoce Context ni vistas; recibe casos de uso y sobrevive a cambios de configuración. Activities y Fragments usan ViewBinding para observar estado y emitir intenciones, sin calcular límites ni cuotas.

**Listado 1. Estado de transferencia en Java; fragmento ilustrativo.**

```text
// Java 17: estado inmutable observado mediante LiveData.
final class TransferUiState {
    final String destination;
    final BigDecimal amount;
    final boolean submitting;
    final String error;

    TransferUiState(String destination, BigDecimal amount,
                    boolean submitting, String error) {
        this.destination = destination;
        this.amount = amount;
        this.submitting = submitting;
        this.error = error;
    }
}
```

### 8.2 Persistencia y ciclo de vida

- Retrofit y Gson encapsulan REST; los repositorios convierten DTO a modelos de dominio y propagan errores tipados.
- Las preferencias sensibles usan almacenamiento cifrado de AndroidX Security cuando corresponda; no se guardan tokens en texto plano.
- El acceso token se mantiene en memoria y el refresh se serializa para evitar rotaciones simultáneas.
- La app limpia credenciales al cerrar sesión o detectar revocación; no encola operaciones financieras offline.


---

## Página 12. Modelo de datos ER

*El modelo separa identidad, membresía, operaciones, crédito y evidencia de seguridad.*

![Figura 4. Diagrama ER de proyecto; claves foráneas y cardinalidades propuestas.](assets/er-diagram.png)

*Figura 4. Diagrama ER de proyecto; claves foráneas y cardinalidades propuestas.*

| Grupo | Entidades y propósito |
| --- | --- |
| Identidad | USUARIO, MIEMBRO: credenciales, rol, estado y datos de membresía |
| Cuentas | CUENTA, APORTACION: saldo, moneda e historial de aportes |
| Transferencias | TRANSFERENCIA: origen, destino, monto, comisión, estado e idempotencia |
| Crédito | PRESTAMO, PAGO_PRESTAMO: tipo, tasa, plazo, saldo y cuotas |
| Seguridad | OTP_CHALLENGE, REFRESH_TOKEN: retos hash y familias de renovación |
| Evidencia | COMPROBANTE, IDEMPOTENCIA, EVENTO_AUDITORIA: trazabilidad técnica y de negocio |

> **Nota:** Invariantes: money se representa con decimal(18,2); moneda Lps; identificadores internos opacos; fechas UTC con presentación local; estados finitos; claves idempotentes únicas por usuario y endpoint; refresh/OTP solo hash; ningún campo de biometría en servidor.


---

## Página 13. API y contratos

*La API es la autoridad de negocio. Android nunca decide por sí sola un límite, tasa, propiedad o estado financiero.*

| Método y ruta | Rol / propiedad | Propósito |
| --- | --- | --- |
| POST /api/auth/register · verify-email | Público | Registro y verificación móvil |
| POST /api/auth/login · refresh · logout | Público / token | Sesión, rotación y revocación |
| GET /api/cuentas | Socio | Arreglo de cuentas propias |
| GET /api/cuentas/{id}/movimientos | Socio | Movimientos por GUID o número |
| POST /api/transferencias/otp | Socio | Crear reto OTP de transferencia |
| POST /api/transferencias | Socio | Confirmar con OTP e Idempotency-Key |
| GET /api/transferencias/{id}/comprobante | Socio | PDF de operación propia |
| GET /api/prestamos/simulacion | Autenticado | Ruta original de simulación |
| POST /api/prestamos/simular | Autenticado | Alias móvil de simulación |
| GET · POST /api/prestamos/solicitudes | Socio / Oficial | Listar o crear solicitudes |
| PATCH /api/prestamos/solicitudes/{loanId} | OficialCreditos | Decisión y comentario |
| GET /api/admin/socios | Administrador | Miembros con alias español |
| PATCH /api/admin/socios/{memberId}/bloqueo | Administrador | Bloqueo y revocación |
| GET /api/admin/transacciones | Administrador | Reporte financiero |
| GET /api/notificaciones | Autenticado | Notificaciones in-app |
| GET /health/live · /health/ready | Público | Liveness y readiness |

### 10.1 Convenciones

API LIVE: https://coopwallet-api.onrender.com. Swagger: https://coopwallet-api.onrender.com/swagger/index.html. Repositorio: https://github.com/Blaze36/CoopWallet-Grupo2. Rutas bajo /api; autorización Bearer. OpenAPI expone 39 paths con los alias requeridos; las plantillas pueden usar loanId o memberId. El error real contiene error.code, error.message y traceId. docs/API.md documenta rutas originales y alias.

![Evidencia E1. Captura real de Swagger público: https://coopwallet-api.onrender.com/swagger/index.html · Fecha: [COMPLETAR FECHA DE CAPTURA].](evidence/swagger-public.png)

*Evidencia E1. Captura real de Swagger público: https://coopwallet-api.onrender.com/swagger/index.html · Fecha: [COMPLETAR FECHA DE CAPTURA].*

> **Nota:** Anexo contractual: 401 sesión inválida; 403 permiso denegado; 404 recurso no visible; 409 estado/conflicto/idempotencia; 422 regla de negocio; 429 límite de intentos. No devolver existencia de cuentas ajenas. El detalle completo está en docs/API.md.


---

## Página 14. JWT, refresh, OTP y biometría

*Una sesión corta reduce exposición; la rotación y la revocación por familia limitan el abuso de tokens robados.*

![Figura 5. Diagrama de proyecto de autenticación y renovación.](assets/auth-flow.png)

*Figura 5. Diagrama de proyecto de autenticación y renovación.*

| Elemento | Diseño |
| --- | --- |
| Access token | JWT firmado; 15 min; issuer, audience, subject, roles y jti; validación estricta |
| Refresh token | Opaco y aleatorio; hash en servidor; familia, expiración, rotación y revocación |
| OTP | Transferencia: 5 minutos y 5 intentos; SMTP configurable; DemoMode solo académico y desactivado en producción |
| Biometría | BiometricPrompt + Android Keystore; desbloqueo local; no reemplaza OTP ni se envía al servidor |

### 11.1 Renovación

- Android serializa llamadas de refresh para evitar consumir dos veces el mismo token.
- La API valida hash, familia, expiración y estado; si es válido, revoca el anterior y emite uno nuevo.
- Si se reutiliza un token ya rotado, se revoca toda la familia y se exige nuevo login.
- Logout, cambio de contraseña, desactivación o cambio sensible de rol invalidan sesiones según política aprobada.
- Los errores 401 provocan una sola recuperación controlada; si falla, se limpia la sesión sin bucle de reintentos.


---

## Página 15. Integridad de operaciones

*Las operaciones financieras necesitan protección contra duplicados, condiciones de carrera y evidencia incompleta.*

### 12.1 Idempotencia

Antes de ejecutar, la API busca la clave en el contexto del usuario y endpoint. Si existe y el hash canónico coincide, devuelve la respuesta original; si difiere, responde 409. Si no existe, reserva la clave y ejecuta dentro de una transacción. Las claves vencidas se limpian sin alterar la transferencia. El cliente conserva la misma clave al reintentar la misma intención y genera una nueva para una operación distinta.

### 12.2 Límite diario y concurrencia

El remanente se calcula con operaciones completadas por cuenta origen y día UTC, y se protege con tokens de concurrencia EF Core y transacción. La validación y el débito ocurren en la misma transacción. Una transferencia revertida no recupera automáticamente el límite hasta que la política lo autorice. Las pruebas deben simular dos solicitudes simultáneas para el mismo remanente.

### 12.3 OTP y biometría

- OTP de transferencia: cinco minutos y cinco intentos incorrectos. SMTP es configurable; sin SMTP puede usarse DemoMode explícito y solo en demostración. Nunca habilitar DemoMode en producción.
- Biometría: solo desbloquea una credencial local protegida por Keystore; se ofrecen PIN/contraseña como alternativa accesible.
- La biometría fallida no destruye datos; los reintentos y bloqueos se controlan sin filtrar información de cuenta.

### 12.4 Comprobantes PDF

El servidor genera el PDF para impedir que el cliente invente su contenido. Incluye identificación del documento, cooperativa, operación, fecha/hora, monto en Lps, origen/destino enmascarados, estado y referencia interna. No incluye contraseñas, tokens, OTP ni biometría. La descarga exige autorización, usa nombres seguros, encabezados de no almacenamiento cuando corresponda y registra la emisión.

> **Nota:** Conciliación: cada transferencia completada debe tener movimientos de débito y crédito que cuadren, y un evento de auditoría correlacionado. Las inconsistencias se detectan y se corrigen con un proceso auditable, nunca editando el historial.


---

## Página 16. Modelo de amenazas y seguridad

*El modelo STRIDE se aplica a las fronteras de confianza: dispositivo, red, API, base de datos y proveedores.*

| Amenaza | Ejemplo | Control propuesto |
| --- | --- | --- |
| Suplantación | Credenciales robadas o fuerza bruta | OTP, throttling, bloqueo progresivo, alerta y revisión de sesiones |
| Intercepción | Tráfico modificado o token expuesto | TLS validado; sin secretos en URL; endurecimiento de transporte |
| Refresh replay | Reutilizar token antiguo | Rotación, hash, familia y revocación ante reuso |
| IDOR / BOLA | Cambiar id para ver cuenta ajena | Consulta con propietario/autorización por recurso y pruebas negativas |
| Tampering | Modificar tasa, monto o destino | Validación servidor, contratos tipados, firma de configuración |
| Duplicado / carrera | Doble toque o dos pagos simultáneos | Idempotency-Key, restricción única y transacción/bloqueo |
| Escalamiento | Socio intenta rol Administrador | Roles desde servidor, mínimos privilegios y auditoría |
| Inyección / PDF | Entrada maliciosa o HTML en comprobante | Consultas parametrizadas, validación, escape y generador PDF |
| Fuga de datos | Logs, caché o backup con secretos | Minimización, cifrado, retención, control de acceso y sanitización |
| Denegación | Reenvío masivo de OTP o peticiones | Rate limit por cuenta/IP/dispositivo, backoff y monitoreo |
| Dispositivo comprometido | Root/debug o pantalla capturada | Endurecimiento, FLAG_SECURE selectiva, Keystore y revocación |
| Proveedor externo | SMS comprometido o indisponible | Contrato mínimo, contingencia aprobada y pruebas de entrega |

### 13.1 Fronteras y activos

Activos: credenciales, tokens, datos personales, saldos, historial crediticio y comprobantes. El dispositivo se considera parcialmente confiable; la red no es confiable; la API y la base de datos requieren control administrativo. La clave privada de firma JWT, credenciales de base de datos y secretos del proveedor OTP se gestionan fuera del código y se rotan según política.

### 13.2 Respuesta a incidentes

Ante sospecha: contener sesiones/tokens, preservar evidencia, evaluar alcance, notificar a Grupo 2 — Proyecto CoopWallet (prototipo académico), Honduras, mediante oliveravila3w@gmail.com, corregir, validar y documentar lecciones. Los plazos legales de notificación se completarán tras revisión jurídica; no se inventan obligaciones específicas.


---

## Página 17. UI, maquetas e índice de imágenes

*Las maquetas priorizan jerarquía, confirmación y lenguaje claro; son conceptuales y no evidencian una app ejecutada.*

![Maqueta conceptual](assets/mockup-login.png)
![Maqueta conceptual](assets/mockup-home.png)
![Maqueta conceptual](assets/mockup-transfer.png)
![Maqueta conceptual](assets/mockup-loans.png)
![Maqueta conceptual](assets/mockup-receipt.png)

### 14.1 Lineamientos de experiencia

- Mostrar siempre moneda Lps, remanente gratuito y consecuencia antes de confirmar una transferencia.
- Usar carga, éxito, error y reintento; no dejar botones activos ante doble envío.
- Distinguir simulación de aprobación crediticia y explicar plazos/tasas sin prometer elegibilidad.
- Ofrecer alternativa a biometría, texto escalable, contraste y navegación accesible.

| Figura | Recurso original | Página |
| --- | --- | --- |
| — | universidad-uth.png · logotipo UTH autorizado | 1 |
| E1 | evidence/swagger-public.png · captura real de Swagger | 13 |
| 1 | logo.svg / logo.png · logotipo de proyecto | 1 |
| 2 | architecture.svg / architecture.png | 10 |
| 3 | mvvm.svg / mvvm.png | 11 |
| 4 | er-diagram.svg / er-diagram.png | 12 |
| 5 | auth-flow.svg / auth-flow.png | 14 |
| 6 | gantt.svg / gantt.png | 22 |
| 7–11 | mockup-login, home, transfer, loans, receipt (SVG/PNG) | 17 |


---

## Página 18. Bibliotecas y compatibilidad

*La selección favorece mantenimiento y seguridad. Las versiones siguientes reflejan la configuración leída del repositorio y deben reevaluarse al actualizar.*

| Área | Biblioteca / componente | Uso |
| --- | --- | --- |
| Android | Java 17 · ViewBinding · Material Components | XML/Views y MVVM |
| Android | Lifecycle ViewModel + LiveData 2.8.7 | Estado y ciclo de vida |
| Android | Retrofit 2.11 + Gson 2.11 + OkHttp 4.12 | REST, TLS y JSON |
| Android | Biometric 1.1.0 + security-crypto | Biometría y preferencias protegidas |
| API | ASP.NET Core 10 / .NET 10 | REST, autenticación y middleware |
| API | EF Core SQLite 10.0.15 | Demo, mapeo y migraciones |
| API | JWT Bearer 10.0.15 + SMTP configurable | Tokens y entrega OTP por correo |
| API | QuestPDF 2026.9.2 + FCM configurable | Comprobantes y notificaciones |
| API | Swashbuckle 10.3.1 | Documentación OpenAPI |
| Pruebas | xUnit 2.9.3 + JUnit 4.13.2 | Unitarias e integrales; resultados [COMPLETAR] |

### 15.1 Compatibilidad y actualizaciones

La configuración actual usa Java 17, compileSdk 36, targetSdk 36 y minSdk 26; Google Play exige target API 36. Deben completarse la matriz de dispositivos y Gradle. Cada actualización exige suite, análisis de vulnerabilidades y prueba manual de login, transferencia, préstamo y PDF; no se presume compatibilidad por compilar.

### 15.2 Alternativas consideradas

Se descartan saldo solo en el dispositivo, límite validado solo en la app y biometría enviada al servidor. SQLite con EF Core sirve para la demostración; PostgreSQL se recomienda para producción y requiere integración y validación. El sistema de archivos gratuito de Render puede reiniciarse al quedar inactivo, por lo que no es adecuado como almacenamiento durable de datos financieros reales.


---

## Página 19. Código representativo documentado

*Los fragmentos ilustran decisiones; no son una implementación completa ni evidencia de compilación.*

**Listado 2. Confirmación Java; el límite se revalida en la API.**

```text
// Java 17: ViewModel con LiveData; el caso de uso conserva la clave.
public void confirmTransfer(String destination, String rawAmount) {
    BigDecimal amount;
    try { amount = new BigDecimal(rawAmount); }
    catch (NumberFormatException e) { emitError("invalid_amount"); return; }
    if (amount.signum() <= 0) { emitError("invalid_amount"); return; }

    state.setValue(new TransferUiState(destination, amount, true, null));
    transferUseCase.confirm(destination, amount, new TransferCallback() {
        @Override public void onCompleted(String id) {
            state.setValue(new TransferUiState(destination, amount, false, null));
            event.setValue(new ShowReceipt(id));
        }
        @Override public void onFailed(String code) {
            state.setValue(new TransferUiState(destination, amount, false, code));
        }
    });
}
```

**Listado 3. Bosquejo de control de duplicado y límite; requiere bloqueo/concurrencia real.**

```text
// API .NET 10: validación idempotente dentro de la transacción.
var key = await db.IdempotencyKeys.SingleOrDefaultAsync(x =>
    x.UserId == userId && x.Endpoint == "transfers", ct);
var requestHash = HashCanonical(command);
if (key is not null && key.RequestHash != requestHash)
    return Conflict(ErrorCode.IdempotencyMismatch);
if (key is not null) return Stored(key.Response);

await using var tx = await db.Database.BeginTransactionAsync(ct);
var used = await db.Transfers
    .Where(t => t.SourceId == command.SourceId && t.IsDailyFreeUsage)
    .Where(t => t.CooperativeDay == day)
    .SumAsync(t => t.Amount, ct);
if (command.Amount > FreeDailyLimit - used)
    throw new BusinessRuleException("daily_limit_exceeded");

await transferService.ExecuteAtomicAsync(command, requestHash, ct);
await tx.CommitAsync(ct);
return Ok(transferService.LastResult);
```

> **Nota:** Antes de reutilizar el Listado 3 se debe implementar reserva de clave, bloqueo adecuado al proveedor, manejo de conflictos de unicidad, rollback y prueba de dos solicitudes simultáneas. Nunca se debe confiar solo en una consulta previa sin protección transaccional.


---

## Página 20. Pruebas ejecutadas y casos unitarios

*Se distinguen los resultados Release verificados de las pruebas en emulador o dispositivo que aún requieren evidencia.*

| ID | Caso unitario | Resultado esperado |
| --- | --- | --- |
| UT-01 | Monto nulo, cero o negativo en transferencia | Rechazo; sin llamada de red |
| UT-02 | Acumulado diario 9,900 y monto 100 | Permitido; remanente 0 |
| UT-03 | Acumulado 10,000 y monto 0.01 | Rechazo daily_limit_exceeded |
| UT-04 | Plazo personal 36 | Aceptado si tasa ≤ 18% |
| UT-05 | Plazo personal 37 | Rechazo |
| UT-06 | Plazo consumo 24 / 25 | 24 aceptado; 25 rechazo |
| UT-07 | Refresh válido dos veces | Primera rotación válida; segunda revoca familia |
| UT-08 | OTP vencido o intentos agotados | Rechazo; no emite tokens |
| UT-09 | Cálculo de cuota con tasa/plazo límite | Coincide con fórmula y precisión decimal |
| UT-10 | Redondeo y suma de cuotas | Total cuadra sin diferencias no explicadas |

| Verificación | Resultado ejecutado | Estado |
| --- | --- | --- |
| API .NET Release | dotnet test: 51/51 aprobados | Verificado |
| Android unitarias | JUnit: 19/19 aprobadas | Verificado |
| Android lint | 0 errores | Verificado |
| Android Release | 0 advertencias y 0 errores | Verificado |
| APK v1.0.0 | Firma v2/v3 y alineación 16 KB | Verificado |
| Smoke API público | Auth, cuentas, movimientos, OTP+idempotencia, PDF, préstamos, notificaciones, admin, refresh y logout | Aprobado |
| Autorización HTTP | GET /api/cuentas sin token: HTTP 401; GET /api/admin/socios con Socio: HTTP 403 | Verificado |
| OpenAPI público | 39 paths; alias de negocio requeridos presentes | Verificado |
| Emulador / dispositivo | Evidencia de interfaz, biometría y rendimiento | [COMPLETAR] |

### 17.1 Fecha, ambiente y evidencia

Suite .NET: 2026-11-28, 11:28 (UTC-06:00), según docs/evidence/api-tests.trx; máquina NZXT. SO y parche .NET exactos: [COMPLETAR]. Fecha y entorno Android: [COMPLETAR]. API de humo: https://coopwallet-api.onrender.com; fecha del smoke: [COMPLETAR]. No se reporta cobertura porcentual. Resultados en emulador/dispositivo físico: [COMPLETAR].


---

## Página 21. Despliegue y operación

*El despliegue debe ser reproducible, reversible y compatible con una política de datos y continuidad aprobada.*

| Entorno | Propósito | Datos |
| --- | --- | --- |
| Desarrollo | Construcción y pruebas locales | Sintéticos, sin datos de miembros |
| Pruebas / staging | Integración, seguridad y demostración | Sintéticos; acceso restringido |
| Producción | Servicio autorizado | Reales solo tras aprobación legal, técnica y operativa |

### 18.1 Secuencia

- API LIVE https://coopwallet-api.onrender.com y Swagger https://coopwallet-api.onrender.com/swagger/index.html; conservar health checks y configuración segura. DemoMode es académico y debe estar desactivado en producción.
- Ejecutar migraciones EF Core con respaldo previo; validar disponibilidad del proveedor y extensiones requeridas.
- Publicar API con configuración segura, TLS y health checks; verificar logs, métricas y alertas.
- Compilar Android con keystore de release custodiado [COMPLETAR RESPONSABLE]; validar firma y permisos.
- Realizar prueba de humo: login OTP, saldo, transferencia idempotente, simulación, decisión y PDF.
- APK Release v1.0.0 público, firmado v2/v3 y alineado a 16 KB: https://github.com/Blaze36/CoopWallet-Grupo2/releases/download/v1.0.0/CoopWallet-v1.0.0.apk. Release: https://github.com/Blaze36/CoopWallet-Grupo2/releases/tag/v1.0.0. Google Play no se creará por el fee de US$25; es opcional y futuro.

**Listado 4. Secuencia ilustrativa; rutas y comandos se adaptan al repositorio.**

```text
# Ilustrativo; ejecutar desde la solución real, no desde la raíz de documentos.
dotnet restore <SOLUCION>
dotnet test <SOLUCION>
dotnet ef database update --project <INFRA> --startup-project <API>
dotnet publish <API> -c Release -o <ARTEFACTOS>

# Android: ./gradlew assembleRelease y pruebas de la variante aprobada.
```

### 18.2 Continuidad

SQLite con EF Core se usa para la demo; PostgreSQL se recomienda para producción. El sistema de archivos gratuito de Render puede reiniciarse al quedar inactivo: no se debe confiar en él para datos reales. Respaldos, retención, RTO/RPO y restauración: [COMPLETAR]. Una migración destructiva exige expand/contract; nunca se borra evidencia para simplificar un rollback. Detalles en docs/DEPLOYMENT.md y docs/DATA_SECURITY.md.


---

## Página 22. Cronograma, resultados y validación

*El cronograma es una propuesta relativa. No contiene fechas reales ni afirma tareas terminadas.*

![Figura 6. Diagrama Gantt de proyecto con 12 semanas relativas y fechas por completar.](assets/gantt.png)

*Figura 6. Diagrama Gantt de proyecto con 12 semanas relativas y fechas por completar.*

| Resultado por verificar | Indicador / evidencia | Estado |
| --- | --- | --- |
| Acceso seguro | Smoke público: auth, refresh y logout aprobados | Verificado |
| Cuentas y movimientos | Smoke público aprobado | Verificado |
| Transferencias | OTP + idempotencia aprobadas en smoke | Verificado |
| Préstamos y admin | Simulación, notificaciones y admin aprobados | Verificado |
| Comprobantes | PDF aprobado en smoke | Verificado |
| Calidad Release | 51/51 API; 19/19 Android; lint 0; build 0/0 | Verificado |
| Demo y dispositivo | APK/Release públicos; evidencia de dispositivo | Parcial / [COMPLETAR] |

### 19.1 Limitaciones

La API y el smoke público están verificados, y las suites Release tienen resultados ejecutados. No se han reportado cobertura, tiempos de respuesta, satisfacción ni pruebas en dispositivo físico; esas evidencias siguen pendientes. Para operación financiera real aún deben cerrarse tratamiento de reversaciones, retención, jurisdicción, proveedores y SLA.


---

## Página 23. Conclusiones y bibliografía APA

*La arquitectura propuesta es coherente con el alcance, pero la entrega académica no equivale a autorización de producción.*

### 20.1 Conclusiones técnicas

- MVVM y Clean Architecture separan presentación, reglas y persistencia; esta frontera es esencial para probar límites y autorización.
- JWT de 15 minutos debe complementarse con refresh rotativo, revocación, OTP y protección local; ninguno de estos controles funciona aislado.
- La idempotencia y las transacciones son requisitos de integridad, no mejoras opcionales en una billetera.
- El modelo ER conserva historial y evidencia; los roles no deben convertirse en acceso global implícito.
- Las maquetas y diagramas comunican diseño, pero las decisiones pendientes y las pruebas reales determinan si el sistema puede publicarse.

### 20.2 Recomendaciones

Cerrar primero el tratamiento de reversaciones y los requisitos legales; después mantener el vertical de autenticación–transferencia–comprobante y ejecutar pruebas adversarias. Incorporar el expediente crediticio con segregación de funciones. Mantener una matriz de evidencias y completar docs/ENTREGA.md antes de cualquier distribución pública.

### 20.3 Bibliografía APA

Google. (s. f.). Guía de arquitectura de Android. https://developer.android.com/topic/architecture
Google. (s. f.). BiometricPrompt. https://developer.android.com/training/sign-in/biometric-auth
Microsoft. (s. f.). Documentación de ASP.NET Core. https://learn.microsoft.com/aspnet/core/
Microsoft. (s. f.). Documentación de Entity Framework Core. https://learn.microsoft.com/ef/core/
Jones, M., Bradley, J., & Sakimura, N. (2015). RFC 7519: JSON Web Token (JWT). https://www.rfc-editor.org/rfc/rfc7519
Hardt, D. (2012). RFC 6749: The OAuth 2.0 authorization framework. https://www.rfc-editor.org/rfc/rfc6749
National Institute of Standards and Technology. (2020). Digital identity guidelines: Authentication and lifecycle management (NIST SP 800-63B-3). https://doi.org/10.6028/NIST.SP.800-63B-3
OWASP Foundation. (s. f.). OWASP Mobile Top 10. https://owasp.org/www-project-mobile-top-10/
OWASP Foundation. (s. f.). OWASP API Security Top 10. https://owasp.org/www-project-api-security/
PostgreSQL Global Development Group. (s. f.). PostgreSQL documentation. https://www.postgresql.org/docs/
Sommerville, I. (2016). Software engineering (10.ª ed.). Pearson.
Cooperativa Mixta La Esperanza. (s. f.). [COMPLETAR TÍTULO DEL DOCUMENTO INSTITUCIONAL CONSULTADO].

> **Nota:** Las referencias institucionales deben sustituirse por documentos realmente consultados. Los enlaces oficiales listados son fuentes públicas generales; no son URL del proyecto ni del repositorio.


---

## Página 24. Glosario y matriz de completitud

*El anexo identifica lo que falta para cerrar la entrega sin ocultar decisiones ni evidencias.*

| Término | Definición |
| --- | --- |
| Access token | Credencial de acceso de corta duración; en este diseño, JWT de 15 minutos. |
| Refresh token | Credencial opaca de renovación que se rota y puede revocarse por familia. |
| OTP | Código de un solo uso con propósito, caducidad e intentos limitados. |
| Idempotencia | Propiedad de repetir una intención sin producir una segunda operación. |
| MVVM | Modelo–Vista–Modelo de vista; separa UI, estado y lógica de presentación. |
| Clean Architecture | Organización con dominio independiente y dependencias hacia el interior. |
| EF Core | ORM de .NET para mapeo, migraciones y acceso a datos. |
| Lps | Símbolo monetario de lempiras; la moneda funcional del proyecto. |
| Tasa anual | Rendimiento/costo anualizado del crédito; no equivale a costo total. |
| Amortización | Distribución de pagos que reduce capital e intereses. |
| SLA | Acuerdo de nivel de servicio; metas y ventanas aún por aprobar. |
| STRIDE | Taxonomía de amenazas: suplantación, manipulación, repudio, revelación, denegación y elevación. |

### Anexo A. Matriz de completitud académica y técnica

| Elemento | Responsable / evidencia | Estado |
| --- | --- | --- |
| Estudiantes, docente y fecha | [COMPLETAR] | [COMPLETAR] |
| Límite HNL 10,000 por cuenta/día UTC | API README y smoke | Verificado |
| Tratamiento de reversaciones | [COMPLETAR APROBACIÓN] | [COMPLETAR] |
| Entrevistas o fuentes institucionales | [COMPLETAR DOCUMENTOS] | [COMPLETAR] |
| Versiones Android/.NET y dispositivo | [COMPLETAR MATRIZ] | [COMPLETAR] |
| Resultados de pruebas y defectos | [COMPLETAR INFORME] | [COMPLETAR] |
| Privacidad, retención y jurisdicción | [COMPLETAR REVISIÓN] | [COMPLETAR] |
| Repositorio y privacidad | URLs confirmadas en página 2 | Incluido |
| Entrega académica | APK v1.0.0 + GitHub Release v1.0.0 públicos; Google Play opcional por US$25 | Verificado |
| Demo, guion y evidencias | docs/DEMO_CHECKLIST.md | [COMPLETAR] |
| Inventario de entrega y bloqueos | docs/ENTREGA.md | Incluido |

Anexo B. Los contratos completos, errores y ejemplos de solicitud se encuentran en docs/API.md. La guía de demostración y los campos de evidencia se encuentran en docs/DEMO_CHECKLIST.md y docs/DEMO_STORYBOARD.md. Estos documentos forman parte del paquete técnico.
