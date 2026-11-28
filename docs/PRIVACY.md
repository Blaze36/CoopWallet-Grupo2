# CoopWallet — Política de privacidad (borrador)

> **BORRADOR PARA REVISIÓN.** Este texto es una base redactada para una aplicación financiera pública. No constituye asesoría legal ni debe publicarse hasta completar la identidad del responsable, jurisdicción, finalidades, bases legales, plazos, proveedores, canales de derechos y aprobación. No describe funciones que ya estén implementadas.

**Versión:** `[COMPLETAR VERSIÓN]`  
**Fecha de vigencia:** `[COMPLETAR FECHA]`  
**Responsable del prototipo:** Grupo 2 — Proyecto CoopWallet (prototipo académico), Honduras  
**Entidad beneficiaria prevista:** Cooperativa Mixta La Esperanza — `[COMPLETAR RAZÓN SOCIAL EXACTA Y DOMICILIO]`  
**Contacto público de soporte y privacidad:** oliveravila3w@gmail.com  
**Página de privacidad:** https://blaze36.github.io/CoopWallet-Grupo2/privacy.html  
**Delegado o responsable de protección de datos:** `[COMPLETAR SI APLICA]`  
**Jurisdicción aplicable:** `[COMPLETAR TRAS REVISIÓN]`

## 1. Propósito y alcance

CoopWallet es una billetera Android destinada a miembros de la Cooperativa Mixta La Esperanza. Su finalidad prevista es facilitar la consulta de cuentas y aportaciones, transferencias, solicitud y seguimiento de préstamos, comprobantes y atención del personal autorizado.

Esta política se aplica a la app, la API y los servicios de soporte que traten datos personales. No se aplica a sitios o servicios de terceros que tengan políticas propias. `[COMPLETAR LISTA DE SERVICIOS DE TERCEROS REALMENTE UTILIZADOS]`.

## 2. Datos que se proponen tratar

| Categoría | Ejemplos | Finalidad prevista |
|---|---|---|
| Identidad y membresía | Nombre, documento de identidad, número de socio, estado de membresía | Vincular al Socio, prestar el servicio y cumplir obligaciones aprobadas |
| Contacto | Teléfono, correo, canal de notificación | OTP, avisos de servicio y atención |
| Cuenta y aportaciones | Cuenta interna, saldo, moneda, historial de aportaciones | Consulta y registro autorizado |
| Transferencias | Cuentas internas, monto, fecha, estado, referencia | Ejecutar, conciliar y emitir comprobantes |
| Crédito | Solicitud, producto, monto, tasa, plazo, plan, decisión y pagos | Evaluación, administración y seguimiento crediticio |
| Seguridad | Eventos de acceso, dispositivo, IP cuando sea necesaria, retos y sesión | Prevenir fraude y proteger la cuenta |
| Biometría local | Resultado de autenticación del dispositivo | Desbloqueo local; no se propone enviar plantillas biométricas al servidor |
| Soporte | Consulta, respuesta y evidencia mínima | Atender incidencias sin solicitar secretos |

No se solicita intencionalmente información financiera no necesaria, contraseñas de otros servicios, códigos OTP por chat ni plantillas biométricas. La app no debe pedir al Socio que comparta credenciales con terceros.

## 3. Finalidades y bases legales

Las finalidades concretas son: identificar y autenticar; mostrar información del Socio; ejecutar transferencias; administrar solicitudes y pagos; generar comprobantes; prevenir fraude; atender soporte; y cumplir obligaciones legales, contables o regulatorias que correspondan.

**Base legal por finalidad:** `[COMPLETAR TRAS REVISIÓN JURÍDICA: CONTRATO, OBLIGACIÓN LEGAL, CONSENTIMIENTO U OTRA BASE VÁLIDA]`. No se presumirá que una única base cubre todo el tratamiento. El consentimiento, cuando se requiera, será específico, informado y separable de la aceptación del servicio. Su retiro no afectará la licitud del tratamiento anterior.

## 4. Autenticación, OTP y biometría

- El acceso utiliza credenciales y, según la política aprobada, un código OTP de un solo uso.
- El código tiene caducidad e intentos limitados y no debe registrarse ni solicitarse al personal de soporte. SMTP es configurable; `DemoMode` puede exponer códigos solo cuando se activa explícitamente para la demostración académica y nunca debe habilitarse en producción.
- La biometría se procesa en el dispositivo mediante mecanismos del sistema operativo y se almacena, si corresponde, protegida por el Keystore.
- CoopWallet no propone recibir ni almacenar imágenes o plantillas biométricas.
- El Socio debe poder usar un método alternativo, como PIN o contraseña, si no desea o no puede usar biometría.
- El Socio puede activar o desactivar el desbloqueo local según `[COMPLETAR RUTA EN LA APP]`.

## 5. Uso compartido y destinatarios

Los datos solo se comparten cuando sean necesarios y esté aprobado: personal autorizado de la cooperativa, proveedores de infraestructura, mensajería OTP, soporte y autoridades competentes ante requerimiento legal válido.

| Destinatario | Datos mínimos | Condiciones |
|---|---|---|
| SMTP configurable | Correo y reto mínimo | No se afirma entrega sin configuración; contrato y seguridad por verificar |
| FCM configurable | Token de dispositivo y notificación mínima | Solo si se habilita; proveedor, región y controles por completar |
| `[COMPLETAR PROVEEDOR DE NUBE / ALOJAMIENTO]` | Datos necesarios para operar | Región, contrato y controles por completar |
| Autoridades | Información legalmente requerida | Solicitud válida y registro de la entrega |

No se venden datos personales. No se comparte información con fines publicitarios sin una base legal y una autorización específica `[COMPLETAR POLÍTICA PUBLICITARIA]`.

## 6. Transferencias internacionales

**País o región de almacenamiento:** `[COMPLETAR]`.  
**Transferencias internacionales:** `[COMPLETAR SI EXISTEN, PAÍS DESTINO Y GARANTÍAS]`.  
**Mecanismo de protección:** `[COMPLETAR TRAS REVISIÓN]`.

Antes de publicar, se debe confirmar la ubicación real de las copias de seguridad, registros y proveedores. No se afirmará que no existen transferencias internacionales sin verificarlo.

## 7. Conservación y eliminación

| Dato | Plazo propuesto | Criterio legal/operativo |
|---|---|---|
| Datos de membresía | `[COMPLETAR]` | Vigencia de la relación y obligaciones aplicables |
| Transferencias y comprobantes | `[COMPLETAR]` | Conciliación, defensa de derechos y obligaciones |
| Expedientes y pagos crediticios | `[COMPLETAR]` | Gestión del crédito y obligaciones aplicables |
| Retos OTP | Caducidad corta `[COMPLETAR]` | Seguridad; no conservar más de lo necesario |
| Refresh tokens | Vigencia y revocación `[COMPLETAR]` | Seguridad de sesión |
| Logs de seguridad | `[COMPLETAR]` | Prevención, investigación y cumplimiento |
| Caché del dispositivo | Sesión o política `[COMPLETAR]` | Minimización y protección local |

Cuando se autorice la eliminación, se aplicará a copias activas y respaldos según un ciclo documentado. Algunos registros pueden conservarse por obligación legal; se indicará el motivo y no se eliminará evidencia financiera para simplificar una solicitud.

## 8. Seguridad

Se proponen controles de cifrado en tránsito, secretos fuera del código, access token de 15 minutos, refresh rotativo, OTP, autorización por propiedad, idempotencia, auditoría, minimización de logs, respaldos cifrados y gestión de incidentes.

Ningún sistema es absolutamente seguro. Cualquier declaración pública sobre seguridad debe corresponder con controles implementados y evidenciados. El detalle técnico se encuentra en `DATA_SECURITY.md`; sus pendientes no deben ocultarse.

## 9. Derechos de las personas

Según la jurisdicción aplicable, el Socio podrá solicitar acceso, rectificación, actualización, eliminación cuando proceda, oposición, limitación, portabilidad o revocación de consentimiento, además de presentar una reclamación.

**Canal para ejercer derechos:** oliveravila3w@gmail.com.  
**Verificación de identidad:** `[COMPLETAR PROCEDIMIENTO PROPORCIONAL]`.  
**Plazo de respuesta:** `[COMPLETAR PLAZO LEGAL]`.  
**Autoridad de control:** `[COMPLETAR SI APLICA]`.

La verificación no debe solicitar contraseñas ni OTP por canales inseguros. Una solicitud se registrará y responderá sin exponer datos a terceros.

## 10. Menores y elegibilidad

CoopWallet se dirige a miembros que cumplan la política de elegibilidad de la cooperativa. **Edad mínima y tratamiento de menores:** `[COMPLETAR POLÍTICA]`. Si se detecta una cuenta de menor sin base válida, se debe seguir un procedimiento de revisión y protección aprobado.

## 11. Notificaciones, analítica y permisos

La versión de demostración no debe incluir rastreadores publicitarios ni analítica no declarada. **Permisos Android solicitados:** `[COMPLETAR LISTA REAL]`. **SDK de analítica o terceros:** `[COMPLETAR LISTA O INDICAR NINGUNO TRAS VERIFICAR]`. **Cookies o tecnologías similares en otros canales:** `[COMPLETAR SI APLICA]`.

Las notificaciones OTP y de servicio deben distinguirse de contenido promocional. El Socio podrá gestionar las opciones disponibles y retirar el consentimiento cuando corresponda.

## 12. Cambios en esta política

Los cambios se comunicarán por `[COMPLETAR CANAL]` con una versión y fecha actualizadas. Si un cambio requiera consentimiento, se solicitará antes de aplicar el nuevo tratamiento. El historial de versiones se conservará en `[COMPLETAR REPOSITORIO O ARCHIVO INTERNO]`.

## 13. Contacto

**Responsable del prototipo:** Grupo 2 — Proyecto CoopWallet, Honduras.  
**Entidad beneficiaria prevista:** Cooperativa Mixta La Esperanza.  
**Dirección:** `[COMPLETAR DOMICILIO DE LA ENTIDAD]`.  
**Correo de soporte y privacidad:** oliveravila3w@gmail.com.  
**Teléfono:** `[COMPLETAR SI SE AUTORIZA PUBLICAR]`.  
**Horario de atención:** `[COMPLETAR]`.

## 14. Lista de cierre antes de publicación

- [ ] Responsable del prototipo y correo público incluidos; razón social y domicilio de la entidad por verificar.
- [ ] Jurisdicción y autoridad de control definidas.
- [ ] Inventario real de datos, permisos y SDK completado.
- [ ] Bases legales revisadas por profesional competente.
- [ ] Proveedores, regiones y transferencias internacionales confirmados.
- [ ] Plazos de retención y eliminación aprobados.
- [ ] Canal oliveravila3w@gmail.com y procedimiento de derechos probados.
- [ ] Biometría local y alternativa accesible verificadas.
- [ ] Política de menores y elegibilidad aprobada.
- [ ] Versión, fecha y aprobación registradas.
