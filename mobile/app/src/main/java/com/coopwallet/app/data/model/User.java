package com.coopwallet.app.data.model;

public class User {
    public String id = "";
    public String nombre = "";
    public String email = "";
    public String rol = "Socio";
    public String numeroSocio = "";

    public String getDisplayName() {
        return nombre == null || nombre.trim().isEmpty() ? email : nombre;
    }

    public String getInitials() {
        String value = getDisplayName().trim();
        if (value.isEmpty()) return "SC";
        String[] parts = value.split("\\s+");
        String initials = parts[0].substring(0, 1);
        if (parts.length > 1) initials += parts[parts.length - 1].substring(0, 1);
        return initials.toUpperCase();
    }
}
