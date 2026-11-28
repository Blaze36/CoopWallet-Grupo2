package com.coopwallet.app.data.model;

public class TransferDraft {
    public String originId = "";
    public String destinationId = "";
    public double amount;
    public String recipientName = "";
    public String idempotencyKey = "";
    public long createdAt;
    public boolean otpRequested;
    public String transferId = "";
}
