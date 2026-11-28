package com.coopwallet.app.ui.admin;

import android.os.Bundle;
import android.view.View;

import androidx.lifecycle.ViewModelProvider;
import androidx.recyclerview.widget.LinearLayoutManager;

import com.coopwallet.app.R;
import com.coopwallet.app.data.model.Movement;
import com.coopwallet.app.databinding.ActivityTransactionsReportBinding;
import com.coopwallet.app.ui.BaseActivity;
import com.coopwallet.app.ui.adapter.MovementAdapter;
import com.coopwallet.app.util.Money;
import com.coopwallet.app.util.Roles;
import com.coopwallet.app.util.Ui;
import com.coopwallet.app.util.UiState;

import java.util.List;

public class TransactionsReportActivity extends BaseActivity {
    private ActivityTransactionsReportBinding binding;
    private AdminViewModel viewModel;
    private MovementAdapter adapter;

    @Override protected void onCreate(Bundle savedInstanceState) {
        super.onCreate(savedInstanceState);
        if (!Roles.isAdmin(session.getRole())) { Ui.toast(this, "Acceso restringido a administradores."); finish(); return; }
        binding = ActivityTransactionsReportBinding.inflate(getLayoutInflater());
        setContentView(binding.getRoot());
        Ui.toolbar(this, binding.toolbarInclude.getRoot(), getString(R.string.transaction_report));
        viewModel = new ViewModelProvider(this).get(AdminViewModel.class);
        adapter = new MovementAdapter(null);
        binding.recycler.setLayoutManager(new LinearLayoutManager(this));
        binding.recycler.setAdapter(adapter);
        observe();
        viewModel.loadTransactions();
    }
    private void observe() {
        viewModel.transactions.observe(this, state -> {
            if (state == null) return;
            binding.progress.setVisibility(state.isLoading() ? View.VISIBLE : View.GONE);
            Ui.visible(binding.errorText, state.status == UiState.Status.ERROR);
            if (state.status == UiState.Status.ERROR) binding.errorText.setText(state.error);
            if (state.status == UiState.Status.SUCCESS) {
                List<Movement> items = state.data;
                double volume = 0;
                for (Movement item : items) volume += Math.abs(item.monto);
                adapter.setItems(items);
                binding.totalVolume.setText(Money.format(volume));
                binding.transactionCount.setText(items.size() + " tx");
                Ui.visible(binding.emptyText, items.isEmpty());
            } else Ui.visible(binding.emptyText, false);
        });
    }
}
