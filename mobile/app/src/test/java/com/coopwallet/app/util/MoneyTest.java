package com.coopwallet.app.util;

import static org.junit.Assert.assertEquals;

import org.junit.Test;

public class MoneyTest {
    @Test public void parsesSpanishAndEnglishAmounts() {
        assertEquals(1234.56, Money.parse("1.234,56"), 0.001);
        assertEquals(1234.56, Money.parse("1,234.56"), 0.001);
        assertEquals(42.5, Money.parse("$ 42,50"), 0.001);
        assertEquals(42.5, Money.parse("L 42,50"), 0.001);
        assertEquals("L 1.234,56", Money.format(1234.56));
    }
}
