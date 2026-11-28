package com.coopwallet.app.util;

import java.math.BigDecimal;
import java.text.DecimalFormat;
import java.text.DecimalFormatSymbols;
import java.util.Locale;

public final class Money {
    private static final DecimalFormat FORMAT;
    static {
        DecimalFormatSymbols symbols = new DecimalFormatSymbols(new Locale("es", "EC"));
        symbols.setCurrencySymbol("$");
        symbols.setDecimalSeparator(',');
        symbols.setGroupingSeparator('.');
        FORMAT = new DecimalFormat("$ #,##0.00", symbols);
    }
    private Money() { }
    public static String format(double value) { return FORMAT.format(value); }
    public static String format(BigDecimal value) { return FORMAT.format(value); }
    public static Double parse(String input) {
        if (input == null) return null;
        String value = input.replace("$", "").replace(" ", "").trim();
        if (value.isEmpty()) return null;
        int comma = value.lastIndexOf(',');
        int dot = value.lastIndexOf('.');
        if (comma >= 0 && dot >= 0) {
            value = comma > dot ? value.replace(".", "").replace(",", ".")
                    : value.replace(",", "");
        } else if (comma >= 0) value = value.replace(",", ".");
        try { return Double.valueOf(value); } catch (NumberFormatException e) { return null; }
    }
}
