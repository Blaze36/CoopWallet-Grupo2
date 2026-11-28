package com.coopwallet.app.data.model;

import java.math.BigDecimal;

public class LoanQuote {
    public BigDecimal cuotaMensual = BigDecimal.ZERO;
    public BigDecimal totalPagar = BigDecimal.ZERO;
    public BigDecimal intereses = BigDecimal.ZERO;
    public BigDecimal tasaAnual = BigDecimal.ZERO;
    public int meses;
    public String tipo = "PERSONAL";
}
