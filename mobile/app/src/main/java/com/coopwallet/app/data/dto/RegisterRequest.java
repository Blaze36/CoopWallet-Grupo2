package com.coopwallet.app.data.dto;

import com.google.gson.annotations.SerializedName;

public class RegisterRequest {
    @SerializedName("nombre") public String nombre;
    @SerializedName("email") public String email;
    @SerializedName("password") public String password;
    @SerializedName("numeroSocio") public String numeroSocio;

    public RegisterRequest(String nombre, String email, String password, String numeroSocio) {
        this.nombre = nombre;
        this.email = email;
        this.password = password;
        this.numeroSocio = numeroSocio;
    }
}
