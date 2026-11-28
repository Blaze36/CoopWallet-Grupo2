package com.coopwallet.app.util;

import static org.junit.Assert.assertEquals;
import static org.junit.Assert.assertTrue;

import org.junit.Test;

import java.util.HashSet;
import java.util.Set;

public class IdempotencyKeyFactoryTest {
    @Test public void keysAreUniqueAcrossOperations() {
        Set<String> keys = new HashSet<>();
        for (int i = 0; i < 5000; i++) keys.add(IdempotencyKeyFactory.newKey());
        assertEquals(5000, keys.size());
    }

    @Test public void keysHaveExpectedHeaderSafeFormat() {
        String key = IdempotencyKeyFactory.newKey();
        assertTrue(key.startsWith("coop-"));
        assertTrue(key.matches("coop-[a-f0-9-]{36}"));
    }
}
