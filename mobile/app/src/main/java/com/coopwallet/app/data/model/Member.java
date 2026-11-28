package com.coopwallet.app.data.model;

public class Member {
    public String id = "";
    public String numeroSocio = "";
    public String nombre = "";
    public String email = "";
    public String cuentaId = "";
    public String rol = "Socio";
    public boolean bloqueado;
    public double saldo;

    public String getDisplayName() {
        return nombre == null || nombre.trim().isEmpty() ? email : nombre;
    }

    public String getInitials() {
        String value = getDisplayName().trim();
        if (value.isEmpty()) return "SC";
        String[] parts = value.split("\\s+");
        return (parts[0].substring(0, 1) + (parts.length > 1 ? parts[parts.length - 1].substring(0, 1) : "")).toUpperCase();
    }
}
