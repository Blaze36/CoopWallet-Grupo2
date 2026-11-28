package com.coopwallet.app.data.model;

public class Movement {
    public String id = "";
    public double monto;
    public String fecha = "";
    public String tipo = "";
    public String descripcion = "";
    public String estado = "Completada";
    public String cuentaOrigenId = "";
    public String cuentaDestinoId = "";
    public String referencia = "";
    public String socioNombre = "";

    public boolean isTransfer() {
        String value = (tipo + " " + descripcion + " " + referencia).toLowerCase();
        return value.contains("transfer") || value.contains("envio") || value.contains("envío");
    }

    public String getTitle() {
        if (descripcion != null && !descripcion.trim().isEmpty()) return descripcion;
        return tipo == null || tipo.trim().isEmpty() ? "Movimiento" : tipo;
    }
}
