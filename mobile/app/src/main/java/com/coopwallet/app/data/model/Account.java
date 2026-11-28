package com.coopwallet.app.data.model;

public class Account {
    public String id = "";
    public String accountId = "";
    public String numeroCuenta = "";
    public double saldo;
    public String tipoCuenta = "Ahorros";
    public String moneda = "HNL";
    public String titular = "";
    public String socioId = "";

    public String getDisplayName() {
        return tipoCuenta + (numeroCuenta.isEmpty() ? "" : " · " + numeroCuenta);
    }

    public static Account selected(Account account) {
        return account != null ? account : new Account();
    }
}
