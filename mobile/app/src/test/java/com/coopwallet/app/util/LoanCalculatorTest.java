package com.coopwallet.app.util;

import static org.junit.Assert.assertEquals;
import static org.junit.Assert.assertThrows;

import com.coopwallet.app.data.model.LoanQuote;

import org.junit.Test;

import java.math.BigDecimal;

public class LoanCalculatorTest {
    @Test public void personalLoanUses18PercentAndFrenchAmortization() {
        LoanQuote quote = LoanCalculator.calculate("PERSONAL", 1000, 36);
        assertEquals(new BigDecimal("36.15"), quote.cuotaMensual);
        assertEquals(new BigDecimal("1301.40"), quote.totalPagar);
        assertEquals(new BigDecimal("301.40"), quote.intereses);
        assertEquals(new BigDecimal("0.18"), quote.tasaAnual);
        assertEquals(36, quote.meses);
    }

    @Test public void consumptionLoanUses15Percent() {
        LoanQuote quote = LoanCalculator.calculate("CONSUMO", 5000, 24);
        assertEquals(new BigDecimal("242.43"), quote.cuotaMensual);
        assertEquals(new BigDecimal("5818.32"), quote.totalPagar);
        assertEquals(new BigDecimal("818.32"), quote.intereses);
    }

    @Test public void longerTermReducesMonthlyInstallment() {
        LoanQuote shortTerm = LoanCalculator.calculate("PERSONAL", 1200, 6);
        LoanQuote longTerm = LoanCalculator.calculate("PERSONAL", 1200, 36);
        assertEquals(-1, longTerm.cuotaMensual.compareTo(shortTerm.cuotaMensual));
    }

    @Test public void personalAllowsSixThrough36Months() {
        assertEquals(6, LoanCalculator.calculate("PERSONAL", 1000, 6).meses);
        assertEquals(36, LoanCalculator.calculate("PERSONAL", 1000, 36).meses);
        assertThrows(IllegalArgumentException.class, () -> LoanCalculator.calculate("PERSONAL", 1000, 5));
        assertThrows(IllegalArgumentException.class, () -> LoanCalculator.calculate("PERSONAL", 1000, 37));
    }

    @Test public void consumptionRejectsMoreThan24Months() {
        assertEquals(24, LoanCalculator.calculate("CONSUMO", 1000, 24).meses);
        assertThrows(IllegalArgumentException.class, () -> LoanCalculator.calculate("CONSUMO", 1000, 25));
    }

    @Test public void simulationExcludesFeesAndRejectsNonPositivePrincipal() {
        LoanQuote quote = LoanCalculator.calculate("PERSONAL", 1000, 12);
        assertEquals(quote.totalPagar, quote.cuotaMensual.multiply(BigDecimal.valueOf(12)));
        assertThrows(IllegalArgumentException.class, () -> LoanCalculator.calculate("PERSONAL", 0, 12));
    }
}
