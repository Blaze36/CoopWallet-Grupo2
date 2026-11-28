package com.coopwallet.app.data.dto;

import com.google.gson.annotations.SerializedName;

public class ResetPasswordRequest {
    @SerializedName("email") public String email;
    @SerializedName("token") public String token;
    @SerializedName("codigo") public String codigo;
    @SerializedName("password") public String password;
    @SerializedName("nuevaPassword") public String nuevaPassword;

    public ResetPasswordRequest(String email, String code, String password) {
        this.email = email;
        this.token = code;
        this.codigo = code;
        this.password = password;
        this.nuevaPassword = password;
    }
}
