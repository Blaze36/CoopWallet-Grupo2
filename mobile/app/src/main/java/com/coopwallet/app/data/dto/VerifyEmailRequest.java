package com.coopwallet.app.data.dto;

import com.google.gson.annotations.SerializedName;

public class VerifyEmailRequest {
    @SerializedName("email") public String email;
    @SerializedName("codigo") public String codigo;
    @SerializedName("token") public String token;

    public VerifyEmailRequest(String email, String codigo) {
        this.email = email;
        this.codigo = codigo;
        this.token = codigo;
    }
}
