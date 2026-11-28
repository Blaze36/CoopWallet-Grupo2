package com.coopwallet.app.util;

import android.text.InputType;

/** Pure input-type/cursor helpers shared by password controls and unit tests. */
public final class PasswordVisibility {
    private PasswordVisibility() { }

    public static int toggleInputType(int currentInputType) {
        boolean showing = isVisible(currentInputType);
        return InputType.TYPE_CLASS_TEXT | (showing
                ? InputType.TYPE_TEXT_VARIATION_PASSWORD : InputType.TYPE_TEXT_VARIATION_VISIBLE_PASSWORD);
    }

    public static int cursorAtEnd(CharSequence value) {
        return value == null ? 0 : value.length();
    }

    public static boolean isVisible(int inputType) {
        return (inputType & InputType.TYPE_MASK_VARIATION) == InputType.TYPE_TEXT_VARIATION_VISIBLE_PASSWORD;
    }
}
