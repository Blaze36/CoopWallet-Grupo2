package com.coopwallet.app.data.dto;

import com.google.gson.annotations.SerializedName;

public class LoanRequestDto {
    @SerializedName("tipo") public String tipo;
    @SerializedName("monto") public double monto;
    @SerializedName("meses") public int meses;

    public LoanRequestDto(String tipo, double monto, int meses) {
        this.tipo = tipo;
        this.monto = monto;
        this.meses = meses;
    }
}
