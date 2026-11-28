package com.coopwallet.app.util;

import java.util.Locale;

public final class Roles {
    public static final String SOCIO = "SOCIO";
    public static final String OFICIAL = "OFICIAL_CREDITOS";
    public static final String ADMIN = "ADMINISTRADOR";
    private Roles() { }

    public static String normalize(String role) {
        String clean = role == null ? "" : role.toUpperCase(Locale.ROOT)
                .replace("Á", "A").replace("É", "E").replace("Í", "I")
                .replace("Ó", "O").replace("Ú", "U")
                .replaceAll("[^A-Z]", "");
        if (clean.contains("ADMIN")) return ADMIN;
        if (clean.contains("OFICIAL")) return OFICIAL;
        return SOCIO;
    }
    public static boolean isAdmin(String role) { return ADMIN.equals(normalize(role)); }
    public static boolean canReviewLoans(String role) { return OFICIAL.equals(normalize(role)); }
    public static String label(String role) {
        if (isAdmin(role)) return "Administrador";
        if (OFICIAL.equals(normalize(role))) return "Oficial de créditos";
        return "Socio";
    }
}
