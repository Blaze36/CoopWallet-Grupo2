package com.coopwallet.app.ui.movements;

import android.app.DatePickerDialog;
import android.os.Bundle;
import android.view.View;
import android.widget.AdapterView;

import androidx.lifecycle.ViewModelProvider;
import androidx.recyclerview.widget.LinearLayoutManager;

import com.coopwallet.app.R;
import com.coopwallet.app.data.model.Account;
import com.coopwallet.app.data.model.Movement;
import com.coopwallet.app.databinding.ActivityMovementsBinding;
import com.coopwallet.app.ui.BaseActivity;
import com.coopwallet.app.ui.adapter.AccountSpinnerAdapter;
import com.coopwallet.app.ui.adapter.MovementAdapter;
import com.coopwallet.app.util.DateUtils;
import com.coopwallet.app.util.Money;
import com.coopwallet.app.util.Ui;
import com.coopwallet.app.util.UiState;

import java.util.Calendar;
import java.util.List;
import java.util.Locale;

public class MovementsActivity extends BaseActivity {
    private ActivityMovementsBinding binding;
    private MovementsViewModel viewModel;
    private MovementAdapter adapter;
    private AccountSpinnerAdapter accountAdapter;

    @Override protected void onCreate(Bundle savedInstanceState) {
        super.onCreate(savedInstanceState);
        binding = ActivityMovementsBinding.inflate(getLayoutInflater());
        setContentView(binding.getRoot());
        Ui.toolbar(this, binding.toolbarInclude.getRoot(), getString(R.string.movements));
        viewModel = new ViewModelProvider(this).get(MovementsViewModel.class);
        adapter = new MovementAdapter(null);
        binding.recycler.setLayoutManager(new LinearLayoutManager(this));
        binding.recycler.setAdapter(adapter);
        binding.fromDate.setText(DateUtils.monthAgo());
        binding.toDate.setText(DateUtils.today());
        binding.fromDate.setOnClickListener(view -> pickDate(true));
        binding.toDate.setOnClickListener(view -> pickDate(false));
        binding.fromLayout.setStartIconOnClickListener(view -> pickDate(true));
        binding.toLayout.setStartIconOnClickListener(view -> pickDate(false));
        binding.applyButton.setOnClickListener(view -> applyFilter());
        binding.clearButton.setOnClickListener(view -> {
            binding.fromDate.setText(DateUtils.monthAgo());
            binding.toDate.setText(DateUtils.today());
            applyFilter();
        });
        binding.accountSpinner.setOnItemSelectedListener(new AdapterView.OnItemSelectedListener() {
            @Override public void onItemSelected(AdapterView<?> parent, View view, int position, long id) {
                if (accountAdapter != null && position < accountAdapter.getCount()) applyFilter();
            }
            @Override public void onNothingSelected(AdapterView<?> parent) { }
        });
        observe();
        viewModel.loadAccounts();
    }

    private void pickDate(boolean from) {
        Calendar calendar = Calendar.getInstance();
        String current = text(from ? binding.fromDate : binding.toDate);
        try { calendar.setTime(new java.text.SimpleDateFormat("yyyy-MM-dd", Locale.ROOT).parse(current)); }
        catch (Exception ignored) { }
        DatePickerDialog dialog = new DatePickerDialog(this, (view, year, month, day) -> {
            String value = String.format(Locale.ROOT, "%04d-%02d-%02d", year, month + 1, day);
            (from ? binding.fromDate : binding.toDate).setText(value);
        }, calendar.get(Calendar.YEAR), calendar.get(Calendar.MONTH), calendar.get(Calendar.DAY_OF_MONTH));
        dialog.getDatePicker().setMaxDate(System.currentTimeMillis());
        dialog.show();
    }

    private void applyFilter() {
        if (accountAdapter == null || binding.accountSpinner.getSelectedItem() == null) return;
        String desde = text(binding.fromDate), hasta = text(binding.toDate);
        if (!desde.isEmpty() && !hasta.isEmpty() && desde.compareTo(hasta) > 0) {
            binding.errorText.setText("La fecha inicial no puede ser posterior a la fecha final.");
            binding.errorText.setVisibility(View.VISIBLE);
            return;
        }
        Account account = (Account) binding.accountSpinner.getSelectedItem();
        viewModel.load(account.id, desde, hasta);
    }

    private void observe() {
        viewModel.getAccounts().observe(this, state -> {
            if (state == null) return;
            if (state.status == UiState.Status.SUCCESS) {
                List<Account> accounts = state.data;
                accountAdapter = new AccountSpinnerAdapter(this, accounts);
                binding.accountSpinner.setAdapter(accountAdapter);
                if (!accounts.isEmpty()) viewModel.load(accounts.get(0).id, DateUtils.monthAgo(), DateUtils.today());
            } else if (state.status == UiState.Status.ERROR) showError(state.error);
        });
        viewModel.getMovements().observe(this, state -> {
            if (state == null) return;
            Ui.visible(binding.progress, state.isLoading());
            Ui.visible(binding.errorText, state.status == UiState.Status.ERROR);
            if (state.status == UiState.Status.ERROR) binding.errorText.setText(state.error);
            if (state.status == UiState.Status.SUCCESS) {
                adapter.setItems(state.data);
                updateSummary(state.data);
                Ui.visible(binding.emptyState, state.data.isEmpty());
            } else Ui.visible(binding.emptyState, false);
        });
    }
    private void updateSummary(List<Movement> movements) {
        double income = 0;
        double expenses = 0;
        for (Movement movement : movements) {
            if (MovementAdapter.isCredit(movement)) income += Math.abs(movement.monto);
            else expenses += Math.abs(movement.monto);
        }
        binding.incomeValue.setText(Money.format(income));
        binding.expenseValue.setText(Money.format(expenses));
        binding.netValue.setText(Money.format(income - expenses));
        binding.summaryCount.setText(movements.size() + " " + getString(R.string.movement_count));
    }

    private String text(com.google.android.material.textfield.TextInputEditText input) { return input.getText() == null ? "" : input.getText().toString().trim(); }
    private void showError(String message) { binding.errorText.setText(message); binding.errorText.setVisibility(View.VISIBLE); }
}
