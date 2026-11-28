package com.coopwallet.app.util;

import com.coopwallet.app.data.model.LoanQuote;

import java.math.BigDecimal;
import java.math.MathContext;
import java.math.RoundingMode;

/** French amortization for a clearly labeled prototype: personal 18% (6–36), consumption 15% (6–24). */
public final class LoanCalculator {
    public static final String PERSONAL = "PERSONAL";
    public static final String CONSUMO = "CONSUMO";
    private static final MathContext MC = new MathContext(34, RoundingMode.HALF_UP);
    private LoanCalculator() { }

    public static int defaultTermsFor(String type) { return CONSUMO.equalsIgnoreCase(type) ? 24 : 36; }
    public static int minTerms() { return 6; }
    public static int maxTermsFor(String type) { return CONSUMO.equalsIgnoreCase(type) ? 24 : 36; }
    public static BigDecimal annualRateFor(String type) {
        return CONSUMO.equalsIgnoreCase(type) ? new BigDecimal("0.15") : new BigDecimal("0.18");
    }

    public static LoanQuote calculate(String type, double amount, int months) {
        String normalized = CONSUMO.equalsIgnoreCase(type) ? CONSUMO : PERSONAL;
        if (months < minTerms() || months > maxTermsFor(normalized)) {
            throw new IllegalArgumentException("El plazo debe estar entre 6 y " + maxTermsFor(normalized) + " meses");
        }
        BigDecimal principal = BigDecimal.valueOf(amount).setScale(2, RoundingMode.HALF_UP);
        if (principal.signum() <= 0) throw new IllegalArgumentException("El monto debe ser mayor que cero");
        BigDecimal annual = annualRateFor(normalized);
        BigDecimal monthlyRate = annual.divide(BigDecimal.valueOf(12), MC);
        BigDecimal factor = BigDecimal.ONE.add(monthlyRate).pow(months, MC);
        BigDecimal payment = principal.multiply(monthlyRate, MC)
                .multiply(factor, MC).divide(factor.subtract(BigDecimal.ONE, MC), MC)
                .setScale(2, RoundingMode.HALF_UP);
        BigDecimal total = payment.multiply(BigDecimal.valueOf(months)).setScale(2, RoundingMode.HALF_UP);
        BigDecimal interest = total.subtract(principal).setScale(2, RoundingMode.HALF_UP);
        LoanQuote quote = new LoanQuote();
        quote.cuotaMensual = payment;
        quote.totalPagar = total;
        quote.intereses = interest;
        quote.tasaAnual = annual;
        quote.meses = months;
        quote.tipo = normalized;
        return quote;
    }
}
