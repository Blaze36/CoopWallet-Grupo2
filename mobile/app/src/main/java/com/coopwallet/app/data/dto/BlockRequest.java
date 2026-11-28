package com.coopwallet.app.data.dto;

import com.google.gson.annotations.SerializedName;

public class BlockRequest {
    @SerializedName("bloqueado") public boolean bloqueado;
    public BlockRequest(boolean bloqueado) { this.bloqueado = bloqueado; }
}
