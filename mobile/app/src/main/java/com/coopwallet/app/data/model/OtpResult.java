package com.coopwallet.app.data.model;

public class OtpResult {
    public String message = "";
    public String transferId = "";

    public OtpResult(String message, String transferId) {
        this.message = message;
        this.transferId = transferId;
    }
}
