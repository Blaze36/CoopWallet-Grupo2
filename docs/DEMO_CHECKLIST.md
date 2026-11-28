# CoopWallet — Lista de verificación para la demostración

**Duración objetivo:** 3–5 minutos.  
**Relacionado:** `DEMO_STORYBOARD.md`.  
**Regla:** usar únicamente datos sintéticos y cuentas de prueba aprobadas. No mostrar credenciales reales, OTP reales, documentos, números completos de cuenta, tokens ni plantillas biométricas.

## 1. Preparación

- [ ] APK de demostración y API de pruebas disponibles. API planificada: https://coopwallet-api.onrender.com `[PENDIENTE DE VERIFICACIÓN]`.
- [ ] Versión del artefacto: `[COMPLETAR]`.
- [ ] Ambiente: `[COMPLETAR]`.
- [ ] Dispositivo: `[COMPLETAR MODELO Y VERSIÓN ANDROID]`.
- [ ] Usuario Socio de prueba: `[COMPLETAR ALIAS NO REAL]`.
- [ ] Usuario OficialCreditos de prueba: `[COMPLETAR ALIAS NO REAL]`.
- [ ] Usuario Administrador de prueba: `[COMPLETAR ALIAS NO REAL]`.
- [ ] Cuentas internas de prueba: `[COMPLETAR IDs INTERNOS SINTÉTICOS]`.
- [ ] Límite diario reiniciado en el día cooperativo de prueba.
- [ ] Saldo suficiente y datos de aportaciones sintéticos.
- [ ] Producto personal configurado a 18% y 36 meses máximo.
- [ ] Producto consumo configurado a 15% y 24 meses máximo.
- [ ] SMTP en modo prueba o `DemoMode` activado explícitamente, sin envíos a personas reales; registrar cuál se usa.
- [ ] `DemoMode` desactivado en producción; FCM declarado y probado solo si está configurado.
- [ ] Biometría local configurada en dispositivo de demostración.
- [ ] PDF y descarga probados.
- [ ] Modo avión y error de red probados sin encolar operaciones. Android Java 17, targetSdk 36, minSdk 26.
- [ ] Capturas o video: `[COMPLETAR RUTA INTERNA SI SE AUTORIZA]`.

## 2. Guion rápido

| Tiempo | Acción | Resultado que debe verse |
|---:|---|---|
| 0:00–0:20 | Presentar problema, 3,500 miembros y alcance | Propósito claro; no afirmar resultados reales |
| 0:20–0:50 | Login con OTP y desbloqueo biométrico | OTP obligatorio; biometría local |
| 0:50–1:15 | Consultar cuentas y aportaciones | Datos sintéticos del Socio |
| 1:15–2:05 | Transferencia dentro del límite y doble envío | Una sola operación; comisión Lps. 0.00 |
| 2:05–2:45 | Transferencia que excede remanente | Rechazo explicado según política conservadora |
| 2:45–3:25 | Simular personal y consumo | 18%/36 y 15%/24; no es aprobación |
| 3:25–4:05 | Decisión crediticia y PDF | Rol OficialCreditos y comprobante autorizado |
| 4:05–4:30 | Cerrar con seguridad, pruebas y pendientes | Evidencias por completar y bloqueos visibles |

## 3. Verificaciones por caso

### 3.1 Login y biometría

- [ ] Credenciales inválidas no crean sesión.
- [ ] OTP incorrecto/vencido no emite tokens.
- [ ] Access token configurado a 15 minutos.
- [ ] Refresh rota; el reuso revoca la familia.
- [ ] La app muestra biometría como desbloqueo local.
- [ ] Existe alternativa PIN/contraseña.
- [ ] No se muestra el token ni el OTP en pantalla.

### 3.2 Cuentas y aportaciones

- [ ] Solo se ven cuentas del Socio de prueba.
- [ ] Se muestra moneda Lps y saldo sintético.
- [ ] El historial de aportaciones tiene filtros y detalle.
- [ ] No se muestran datos de otros miembros.

### 3.3 Transferencia

- [ ] Dentro de Lps. 10,000 acumulados no hay comisión.
- [ ] Se muestra remanente y confirmación.
- [ ] Misma `Idempotency-Key` y mismo cuerpo no duplican.
- [ ] Misma clave y cuerpo distinto devuelve conflicto.
- [ ] Exceder remanente devuelve `DAILY_FREE_LIMIT` en la política conservadora.
- [ ] Saldo y movimientos cuadran.
- [ ] El comprobante pertenece a la operación completada.

### 3.4 Préstamos y roles

- [ ] Personal acepta 36 y rechaza 37 meses.
- [ ] Consumo acepta 24 y rechaza 25 meses.
- [ ] Tasas superiores a 18% y 15% se rechazan en servidor.
- [ ] Simulación no aprueba automáticamente.
- [ ] OficialCreditos decide solo expediente asignado.
- [ ] Administrador no edita saldo/historial directamente.
- [ ] Toda decisión y cambio de rol queda auditado.

### 3.5 PDF y privacidad

- [ ] Solo el propietario descarga su comprobante.
- [ ] PDF no contiene tokens, OTP, credenciales ni biometría.
- [ ] Origen/destino se muestran enmascarados.
- [ ] La app no solicita permisos innecesarios.
- [ ] No se usan datos reales en la demo.

## 4. Evidencia

| Caso | Fecha | Ejecutor | Resultado | Ruta de evidencia |
|---|---|---|---|---|
| Login/OTP | `[COMPLETAR]` | `[COMPLETAR]` | `[COMPLETAR]` | `[COMPLETAR]` |
| Refresh y biometría | `[COMPLETAR]` | `[COMPLETAR]` | `[COMPLETAR]` | `[COMPLETAR]` |
| Transferencia/idempotencia | `[COMPLETAR]` | `[COMPLETAR]` | `[COMPLETAR]` | `[COMPLETAR]` |
| Límite y concurrencia | `[COMPLETAR]` | `[COMPLETAR]` | `[COMPLETAR]` | `[COMPLETAR]` |
| Préstamos | `[COMPLETAR]` | `[COMPLETAR]` | `[COMPLETAR]` | `[COMPLETAR]` |
| Roles/auditoría | `[COMPLETAR]` | `[COMPLETAR]` | `[COMPLETAR]` | `[COMPLETAR]` |
| PDF | `[COMPLETAR]` | `[COMPLETAR]` | `[COMPLETAR]` | `[COMPLETAR]` |

No rellenar “aprobado” sin una ejecución registrada. Una captura no sustituye una prueba reproducible.

## 5. Reinicio después de la demo

- [ ] Cerrar sesión de los tres roles.
- [ ] Revocar tokens de prueba.
- [ ] Restaurar datos sintéticos o limpiar operaciones según procedimiento.
- [ ] Reiniciar acumulado diario y solicitudes.
- [ ] Confirmar que no quedó OTP activo ni refresh utilizable.
- [ ] Retirar PDF y capturas temporales de dispositivos compartidos.
- [ ] Registrar incidencias y defectos.

## 6. Bloqueos

La demostración no debe presentarse como producto publicado si falta alguno de estos elementos: APK/API verificada, datos sintéticos, SMTP o DemoMode explícito, pruebas de autorización, evidencia de idempotencia, política del límite, aprobación de privacidad o un presentador que distinga diseño de resultados. SQLite en el sistema de archivos gratuito de Render puede reiniciarse al quedar inactivo; no se debe usar como persistencia durable de datos reales.

## 7. Firma de verificación

- Presentador: `[COMPLETAR]`.
- Revisor técnico: `[COMPLETAR]`.
- Fecha: `[COMPLETAR]`.
- Resultado global: `[COMPLETAR]`.
- Defectos abiertos: `[COMPLETAR]`.
