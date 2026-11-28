package com.coopwallet.app.data.dto;

import com.google.gson.annotations.SerializedName;

public class TransferRequest {
    @SerializedName("cuentaOrigenId") public String cuentaOrigenId;
    @SerializedName("cuentaDestinoId") public String cuentaDestinoId;
    @SerializedName("monto") public double monto;
    @SerializedName("otp") public String otp;
    @SerializedName("idempotencyKey") public String idempotencyKey;

    public TransferRequest(String origen, String destino, double monto, String otp, String key) {
        this.cuentaOrigenId = origen;
        this.cuentaDestinoId = destino;
        this.monto = monto;
        this.otp = otp;
        this.idempotencyKey = key;
    }
}
