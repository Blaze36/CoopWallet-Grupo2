package com.coopwallet.app.data.model;

public class AuthResult {
    public User user;
    public String accessToken;
    public String refreshToken;
    public AuthResult(User user, String accessToken, String refreshToken) {
        this.user = user;
        this.accessToken = accessToken;
        this.refreshToken = refreshToken;
    }
}
