package com.coopwallet.app.util;

import android.text.TextUtils;
import android.util.Patterns;

public final class FormValidators {
    private FormValidators() { }
    public static boolean email(String value) {
        return !TextUtils.isEmpty(value) && Patterns.EMAIL_ADDRESS.matcher(value.trim()).matches();
    }
    public static boolean password(String value) {
        return value != null && value.length() >= 8 && value.matches(".*[A-Za-z].*") && value.matches(".*[0-9].*");
    }
    public static boolean required(String value) { return value != null && !value.trim().isEmpty(); }
    public static boolean otp(String value) { return value != null && value.trim().matches("\\d{6}"); }
}
