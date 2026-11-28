# Seguridad

CoopWallet es un prototipo académico con datos simulados. No se deben cargar datos personales o financieros reales.

## Reporte responsable

Para reportar una vulnerabilidad, escribe a **[COMPLETAR CORREO DEL GRUPO]** e incluye pasos de reproducción, impacto y versión. No publiques credenciales, tokens ni datos personales en issues públicos.

## Secretos

Nunca publiques contraseñas SMTP, claves JWT, cadenas PostgreSQL, claves de firma Android ni archivos `google-services.json`. Usa variables de entorno del proveedor de nube y `.env.example` como guía. La clave de carga de Android debe conservarse fuera del repositorio; perderla impide publicar actualizaciones con la misma identidad.

## Demostración

El modo de demostración muestra OTP para facilitar la evaluación. Debe estar desactivado en producción. Un sistema financiero real requiere además auditoría, monitoreo, recuperación ante desastres, conciliación, KYC/AML, soporte y certificación de seguridad.
