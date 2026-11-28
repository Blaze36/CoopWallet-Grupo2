package com.coopwallet.app.ui.adapter;

import android.content.Context;
import android.view.View;
import android.view.ViewGroup;
import android.widget.ArrayAdapter;
import android.widget.TextView;

import androidx.annotation.NonNull;
import androidx.annotation.Nullable;

import com.coopwallet.app.data.model.Account;
import com.coopwallet.app.util.Money;

import java.util.List;

public class AccountSpinnerAdapter extends ArrayAdapter<Account> {
    public AccountSpinnerAdapter(@NonNull Context context, @NonNull List<Account> accounts) {
        super(context, android.R.layout.simple_spinner_item, accounts);
        setDropDownViewResource(android.R.layout.simple_spinner_dropdown_item);
    }
    @NonNull @Override public View getView(int position, @Nullable View convertView, @NonNull ViewGroup parent) {
        TextView view = (TextView) super.getView(position, convertView, parent);
        Account account = getItem(position);
        view.setText(account == null ? "Sin cuentas" : account.getDisplayName());
        view.setContentDescription(account == null ? "Sin cuentas disponibles" : account.getDisplayName() + ", saldo " + Money.format(account.saldo));
        return view;
    }
}
