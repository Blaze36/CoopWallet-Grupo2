package com.coopwallet.app.data.model;

public class OtpResult {
    public String message = "";
    public String transferId = "";
    public String demoOtp = "";

    public OtpResult(String message, String transferId, String demoOtp) {
        this.message = message;
        this.transferId = transferId;
        this.demoOtp = demoOtp;
    }
}
