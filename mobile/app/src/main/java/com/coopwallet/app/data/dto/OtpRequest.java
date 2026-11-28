package com.coopwallet.app.data.dto;

import com.google.gson.annotations.SerializedName;

public class OtpRequest {
    @SerializedName("cuentaOrigenId") public String cuentaOrigenId;
    @SerializedName("cuentaDestinoId") public String cuentaDestinoId;
    @SerializedName("monto") public double monto;

    public OtpRequest(String origen, String destino, double monto) {
        this.cuentaOrigenId = origen;
        this.cuentaDestinoId = destino;
        this.monto = monto;
    }
}
