package com.coopwallet.app.data.dto;

import com.google.gson.annotations.SerializedName;

public class LoanDecisionRequest {
    @SerializedName("decision") public String decision;
    @SerializedName("comentario") public String comentario;

    public LoanDecisionRequest(String decision, String comentario) {
        this.decision = decision;
        this.comentario = comentario;
    }
}
