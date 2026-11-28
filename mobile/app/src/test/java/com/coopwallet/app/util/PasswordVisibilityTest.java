package com.coopwallet.app.util;

import static org.junit.Assert.assertEquals;
import static org.junit.Assert.assertFalse;
import static org.junit.Assert.assertTrue;

import android.text.InputType;

import org.junit.Test;

public class PasswordVisibilityTest {
    @Test public void repeatedlyTogglesBetweenHiddenAndVisible() {
        int hidden = InputType.TYPE_CLASS_TEXT | InputType.TYPE_TEXT_VARIATION_PASSWORD;
        int visible = PasswordVisibility.toggleInputType(hidden);
        assertTrue(PasswordVisibility.isVisible(visible));
        int hiddenAgain = PasswordVisibility.toggleInputType(visible);
        assertFalse(PasswordVisibility.isVisible(hiddenAgain));
        assertEquals(hidden, hiddenAgain);
        assertTrue(PasswordVisibility.isVisible(PasswordVisibility.toggleInputType(hiddenAgain)));
    }

    @Test public void cursorAlwaysStaysAtEnd() {
        assertEquals(0, PasswordVisibility.cursorAtEnd(null));
        assertEquals(0, PasswordVisibility.cursorAtEnd(""));
        assertEquals(12, PasswordVisibility.cursorAtEnd("Socio123!abc"));
    }
}
