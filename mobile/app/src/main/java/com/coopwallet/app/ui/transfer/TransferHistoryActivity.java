package com.coopwallet.app.ui.transfer;

import android.content.ContentResolver;
import android.net.Uri;
import android.os.Bundle;
import android.view.View;
import android.widget.AdapterView;

import androidx.activity.result.ActivityResultLauncher;
import androidx.activity.result.contract.ActivityResultContracts;
import androidx.appcompat.app.AlertDialog;
import androidx.lifecycle.ViewModelProvider;

import com.coopwallet.app.R;
import com.coopwallet.app.data.model.Account;
import com.coopwallet.app.data.model.Movement;
import com.coopwallet.app.databinding.ActivityTransferHistoryBinding;
import com.coopwallet.app.databinding.DialogReceiptBinding;
import com.coopwallet.app.ui.BaseActivity;
import com.coopwallet.app.ui.adapter.AccountSpinnerAdapter;
import com.coopwallet.app.ui.adapter.MovementAdapter;
import com.coopwallet.app.util.DateUtils;
import com.coopwallet.app.util.Money;
import com.coopwallet.app.util.ReceiptManager;
import com.coopwallet.app.util.Ui;
import com.coopwallet.app.util.UiState;

import java.io.File;
import java.io.FileInputStream;
import java.io.OutputStream;
import java.util.List;

public class TransferHistoryActivity extends BaseActivity {
    private ActivityTransferHistoryBinding binding;
    private HistoryViewModel viewModel;
    private MovementAdapter adapter;
    private AccountSpinnerAdapter accountAdapter;
    private ReceiptManager receiptManager;
    private ActivityResultLauncher<String> saveReceipt;
    private File receiptFile;
    private Movement receiptMovement;
    private DialogReceiptBinding receiptDialog;
    private AlertDialog dialog;

    @Override protected void onCreate(Bundle savedInstanceState) {
        super.onCreate(savedInstanceState);
        binding = ActivityTransferHistoryBinding.inflate(getLayoutInflater());
        setContentView(binding.getRoot());
        Ui.toolbar(this, binding.toolbarInclude.getRoot(), getString(R.string.transfer_history));
        viewModel = new ViewModelProvider(this).get(HistoryViewModel.class);
        receiptManager = new ReceiptManager(this);
        saveReceipt = registerForActivityResult(new ActivityResultContracts.CreateDocument("application/pdf"), uri -> {
            if (uri != null && receiptFile != null) copyReceipt(uri);
        });
        adapter = new MovementAdapter(this::showReceiptDialog);
        binding.recycler.setLayoutManager(new androidx.recyclerview.widget.LinearLayoutManager(this));
        binding.recycler.setAdapter(adapter);
        binding.accountSpinner.setOnItemSelectedListener(new AdapterView.OnItemSelectedListener() {
            @Override public void onItemSelected(AdapterView<?> parent, View view, int position, long id) {
                if (accountAdapter != null && position < accountAdapter.getCount()) load();
            }
            @Override public void onNothingSelected(AdapterView<?> parent) { }
        });
        observe();
        viewModel.loadAccounts();
    }

    private void load() {
        if (binding.accountSpinner.getSelectedItem() instanceof Account) {
            Account account = (Account) binding.accountSpinner.getSelectedItem();
            viewModel.load(account.id);
        }
    }

    private void showReceiptDialog(Movement movement) {
        if (movement.id == null || movement.id.trim().isEmpty()) { Ui.toast(this, "Esta transferencia no tiene un ID de comprobante."); return; }
        receiptMovement = movement;
        receiptFile = null;
        receiptDialog = DialogReceiptBinding.inflate(getLayoutInflater());
        receiptDialog.receiptSummary.setText(Money.format(Math.abs(movement.monto)) + "\n" + DateUtils.display(movement.fecha)
                + "\nReferencia: " + (movement.referencia.isEmpty() ? movement.id : movement.referencia));
        receiptDialog.downloadButton.setEnabled(false);
        receiptDialog.shareButton.setEnabled(false);
        receiptDialog.receiptProgress.setVisibility(View.VISIBLE);
        receiptDialog.downloadButton.setOnClickListener(view -> saveReceipt.launch("CoopWallet-comprobante-" + movement.id + ".pdf"));
        receiptDialog.shareButton.setOnClickListener(view -> receiptManager.share(receiptFile));
        dialog = new AlertDialog.Builder(this).setView(receiptDialog.getRoot()).setNegativeButton(R.string.close, null).create();
        dialog.show();
        receiptManager.download(movement, new ReceiptManager.Callback() {
            @Override public void complete(File file, boolean generatedLocally) {
                if (dialog == null || !dialog.isShowing()) return;
                receiptFile = file;
                receiptDialog.receiptProgress.setVisibility(View.GONE);
                receiptDialog.downloadButton.setEnabled(true);
                receiptDialog.shareButton.setEnabled(true);
                receiptDialog.receiptStatus.setVisibility(generatedLocally ? View.VISIBLE : View.GONE);
                if (generatedLocally) receiptDialog.receiptStatus.setText("El servidor no entregó un PDF válido. Se generó un comprobante local de respaldo.");
            }
            @Override public void error(String message) {
                if (receiptDialog == null) return;
                receiptDialog.receiptProgress.setVisibility(View.GONE);
                receiptDialog.receiptStatus.setVisibility(View.VISIBLE);
                receiptDialog.receiptStatus.setText(message);
            }
        });
    }

    private void copyReceipt(Uri uri) {
        new Thread(() -> {
            try (FileInputStream input = new FileInputStream(receiptFile);
                 OutputStream output = getContentResolver().openOutputStream(uri, "w")) {
                if (output == null) throw new IllegalStateException("No se pudo abrir el destino");
                byte[] buffer = new byte[8192];
                int read;
                while ((read = input.read(buffer)) != -1) output.write(buffer, 0, read);
                output.flush();
                runOnUiThread(() -> Ui.toast(this, "Comprobante guardado"));
            } catch (Exception e) { runOnUiThread(() -> Ui.toast(this, "No se pudo guardar el comprobante")); }
        }, "receipt-save").start();
    }

    private void observe() {
        viewModel.getAccounts().observe(this, state -> {
            if (state == null) return;
            if (state.status == UiState.Status.SUCCESS) {
                List<Account> accounts = state.data;
                accountAdapter = new AccountSpinnerAdapter(this, accounts);
                binding.accountSpinner.setAdapter(accountAdapter);
                if (!accounts.isEmpty()) viewModel.load(accounts.get(0).id);
            } else error(state.error);
        });
        viewModel.getTransfers().observe(this, state -> {
            if (state == null) return;
            Ui.visible(binding.progress, state.isLoading());
            Ui.visible(binding.errorText, state.status == UiState.Status.ERROR);
            if (state.status == UiState.Status.ERROR) binding.errorText.setText(state.error);
            if (state.status == UiState.Status.SUCCESS) {
                adapter.setItems(state.data);
                boolean empty = state.data.isEmpty();
                Ui.visible(binding.emptyState, empty);
                Ui.visible(binding.recycler, !empty);
            } else {
                Ui.visible(binding.emptyState, false);
                Ui.visible(binding.recycler, true);
            }
        });
    }
    private void error(String message) { binding.errorText.setText(message); binding.errorText.setVisibility(View.VISIBLE); }
}
