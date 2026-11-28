package com.coopwallet.app.util;

import java.text.ParseException;
import java.text.SimpleDateFormat;
import java.util.Calendar;
import java.util.Date;
import java.util.Locale;

public final class DateUtils {
    private DateUtils() { }
    public static String today() { return new SimpleDateFormat("yyyy-MM-dd", Locale.ROOT).format(new Date()); }
    public static String monthAgo() {
        Calendar calendar = Calendar.getInstance();
        calendar.add(Calendar.MONTH, -1);
        return new SimpleDateFormat("yyyy-MM-dd", Locale.ROOT).format(calendar.getTime());
    }
    public static String api(String value) {
        if (value == null || value.isEmpty()) return today();
        return value.length() >= 10 ? value.substring(0, 10) : value;
    }
    public static String display(String value) {
        if (value == null || value.trim().isEmpty()) return "Sin fecha";
        String[] patterns = {"yyyy-MM-dd'T'HH:mm:ss", "yyyy-MM-dd'T'HH:mm", "yyyy-MM-dd HH:mm:ss", "yyyy-MM-dd"};
        for (String pattern : patterns) {
            try {
                String input = value.length() > 23 ? value.substring(0, 23) : value;
                Date date = new SimpleDateFormat(pattern, Locale.ROOT).parse(input);
                if (date != null) return new SimpleDateFormat("dd MMM yyyy · HH:mm", new Locale("es", "EC")).format(date);
            } catch (ParseException ignored) { }
        }
        try {
            long millis = Long.parseLong(value);
            if (millis < 10_000_000_000L) millis *= 1000;
            return new SimpleDateFormat("dd MMM yyyy · HH:mm", new Locale("es", "EC")).format(new Date(millis));
        } catch (NumberFormatException ignored) { }
        return value;
    }
}
