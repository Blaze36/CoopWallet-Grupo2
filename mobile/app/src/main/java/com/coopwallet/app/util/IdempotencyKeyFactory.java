package com.coopwallet.app.util;

import java.util.UUID;

public final class IdempotencyKeyFactory {
    private IdempotencyKeyFactory() { }
    public static String newKey() { return "coop-" + UUID.randomUUID().toString(); }
}
