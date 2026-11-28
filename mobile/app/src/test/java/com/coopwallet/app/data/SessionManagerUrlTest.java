package com.coopwallet.app.data;

import static org.junit.Assert.assertEquals;
import static org.junit.Assert.assertThrows;
import static org.junit.Assert.assertTrue;

import org.junit.Test;

public class SessionManagerUrlTest {
    @Test public void addsHttpsSchemeAndTrailingSlash() {
        assertEquals("https://api.coopwallet.test/", SessionManager.normalizeUrl("api.coopwallet.test"));
    }

    @Test public void rejectsHttpInsideSessionNormalizer() {
        assertThrows(IllegalArgumentException.class, () -> SessionManager.normalizeUrl("http://10.0.2.2:8080"));
    }

    @Test public void rejectsMalformedHttpsUrl() {
        assertThrows(IllegalArgumentException.class, () -> SessionManager.normalizeUrl("https://"));
        assertTrue(SessionManager.normalizeUrl("").startsWith("https://"));
    }
}
