package com.coopwallet.app.data.model;

public class LoanRequest {
    public String id = "";
    public String tipo = "PERSONAL";
    public double monto;
    public int meses;
    public String estado = "Pendiente";
    public String fechaSolicitud = "";
    public String comentario = "";
    public String socioNombre = "";

    public String getLoanLabel() {
        return "CONSUMO".equalsIgnoreCase(tipo) ? "Préstamo de consumo" : "Préstamo personal";
    }
}
