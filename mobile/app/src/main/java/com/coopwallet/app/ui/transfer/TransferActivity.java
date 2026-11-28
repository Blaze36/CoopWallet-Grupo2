package com.coopwallet.app.ui.transfer;

import android.os.Bundle;
import android.view.View;
import android.widget.AdapterView;

import androidx.annotation.NonNull;
import androidx.appcompat.app.AlertDialog;
import androidx.lifecycle.ViewModelProvider;
import androidx.recyclerview.widget.LinearLayoutManager;

import com.coopwallet.app.R;
import com.coopwallet.app.data.model.Account;
import com.coopwallet.app.data.model.Member;
import com.coopwallet.app.data.model.Movement;
import com.coopwallet.app.data.model.OtpResult;
import com.coopwallet.app.data.model.TransferDraft;
import com.coopwallet.app.databinding.ActivityTransferBinding;
import com.coopwallet.app.databinding.DialogConfirmBinding;
import com.coopwallet.app.ui.BaseActivity;
import com.coopwallet.app.ui.adapter.AccountSpinnerAdapter;
import com.coopwallet.app.util.AppNotifications;
import com.coopwallet.app.util.FormValidators;
import com.coopwallet.app.util.Money;
import com.coopwallet.app.util.Ui;
import com.coopwallet.app.util.UiState;

import java.util.List;

public class TransferActivity extends BaseActivity {
    private ActivityTransferBinding binding;
    private TransferViewModel viewModel;
    private AccountSpinnerAdapter accountAdapter;
    private List<Member> recipients;
    private double pendingAmount;

    @Override protected void onCreate(Bundle savedInstanceState) {
        super.onCreate(savedInstanceState);
        binding = ActivityTransferBinding.inflate(getLayoutInflater());
        setContentView(binding.getRoot());
        Ui.toolbar(this, binding.toolbarInclude.getRoot(), getString(R.string.transfer));
        viewModel = new ViewModelProvider(this).get(TransferViewModel.class);
        recipients = viewModel.getRecipients();
        binding.originSpinner.setOnItemSelectedListener(new AdapterView.OnItemSelectedListener() {
            @Override public void onItemSelected(AdapterView<?> parent, View view, int position, long id) { updateAvailable(); }
            @Override public void onNothingSelected(AdapterView<?> parent) { }
        });
        binding.selectRecipient.setOnClickListener(view -> selectRecipient());
        binding.requestOtpButton.setOnClickListener(view -> requestOtp());
        binding.confirmButton.setOnClickListener(view -> confirmTransfer());
        binding.cancelButton.setOnClickListener(view -> cancelDraft());
        binding.historyButton.setOnClickListener(view -> launch(TransferHistoryActivity.class));
        binding.newTransferButton.setOnClickListener(view -> resetForm());
        observe();
        restoreDraft();
        viewModel.loadAccounts();
    }

    private void requestOtp() {
        binding.errorText.setVisibility(View.GONE);
        if (binding.originSpinner.getSelectedItem() == null) { error("No tienes una cuenta de origen disponible."); return; }
        Account origin = (Account) binding.originSpinner.getSelectedItem();
        String destination = value(binding.destination).trim();
        Double amount = Money.parse(value(binding.amount));
        if (!FormValidators.required(destination)) { binding.destinationLayout.setError("Ingresa el número de cuenta, por ejemplo 001-000002"); return; }
        if (amount == null || amount <= 0) { binding.amountLayout.setError("Ingresa un monto mayor que cero"); return; }
        if (amount > origin.saldo) { binding.amountLayout.setError("El monto supera tu saldo disponible"); return; }
        if (origin.id.equals(destination)) { binding.destinationLayout.setError("La cuenta destino debe ser diferente"); return; }
        String recipientName = "Socio " + destination;
        for (Member member : recipients) if (destination.equals(member.cuentaId)) { recipientName = member.nombre; break; }
        pendingAmount = amount;
        viewModel.requestOtp(origin.id, destination, amount, recipientName);
    }

    private void confirmTransfer() {
        String otp = value(binding.otp);
        if (!FormValidators.otp(otp)) { binding.otpLayout.setError("Ingresa los 6 dígitos del OTP"); return; }
        TransferDraft draft = viewModel.getDraft();
        if (draft == null) { error("La transferencia ya no está pendiente. Solicita un nuevo OTP."); return; }
        DialogConfirmBinding dialog = DialogConfirmBinding.inflate(getLayoutInflater());
        dialog.confirmTitle.setText(R.string.confirm_transfer);
        dialog.confirmMessage.setText("Transferirás " + Money.format(draft.amount) + " a la cuenta " + draft.destinationId
                + ". Verifica que los datos sean correctos.");
        new AlertDialog.Builder(this).setView(dialog.getRoot())
                .setNegativeButton(R.string.cancel, null)
                .setPositiveButton(R.string.confirm_transfer, (ignored, which) -> viewModel.confirm(otp)).show();
    }

    private void selectRecipient() {
        if (recipients == null || recipients.isEmpty()) {
            Ui.toast(this, "Aún no hay socios recientes. Ingresa manualmente el ID de la cuenta destino.");
            return;
        }
        String[] labels = new String[recipients.size()];
        for (int i = 0; i < recipients.size(); i++) labels[i] = recipients.get(i).nombre + " · " + recipients.get(i).cuentaId;
        new AlertDialog.Builder(this).setTitle(R.string.select_member).setItems(labels, (dialog, which) -> {
            Member member = recipients.get(which);
            binding.destination.setText(member.cuentaId);
            binding.destinationLayout.setError(null);
        }).setNegativeButton(R.string.cancel, null).show();
    }

    private void cancelDraft() {
        new AlertDialog.Builder(this).setTitle("¿Cancelar transferencia?")
                .setMessage("Se descartará el OTP y esta operación pendiente.")
                .setNegativeButton(R.string.cancel, null)
                .setPositiveButton("Descartar", (dialog, which) -> {
                    viewModel.cancelDraft();
                    resetForm();
                    Ui.toast(this, "Transferencia pendiente descartada");
                }).show();
    }

    private void restoreDraft() {
        TransferDraft draft = viewModel.getDraft();
        if (draft == null || !draft.otpRequested) return;
        binding.destination.setText(draft.destinationId);
        binding.amount.setText(String.valueOf(draft.amount));
        pendingAmount = draft.amount;
        showOtpStep(draft);
    }

    private void observe() {
        viewModel.getAccounts().observe(this, state -> {
            if (state == null) return;
            if (state.status == UiState.Status.SUCCESS) {
                List<Account> accounts = state.data;
                accountAdapter = new AccountSpinnerAdapter(this, accounts);
                binding.originSpinner.setAdapter(accountAdapter);
                if (!accounts.isEmpty()) updateAvailable();
                TransferDraft draft = viewModel.getDraft();
                if (draft != null && draft.otpRequested) {
                    for (int i = 0; i < accounts.size(); i++) if (accounts.get(i).id.equals(draft.originId)) binding.originSpinner.setSelection(i);
                }
            } else error(state.error);
        });
        viewModel.otpState.observe(this, state -> {
            if (state == null) return;
            viewModel.otpState.setValue(null);
            setLoading(state.isLoading());
            if (state.status == UiState.Status.ERROR) error(state.error);
            if (state.status == UiState.Status.SUCCESS && viewModel.getDraft() != null) {
                binding.errorText.setVisibility(View.GONE);
                showOtpStep(viewModel.getDraft());
                displayOtpResult(state.data);
                binding.otp.requestFocus();
            }
        });
        viewModel.transferState.observe(this, state -> {
            if (state == null) return;
            viewModel.transferState.setValue(null);
            setLoading(state.isLoading());
            if (state.status == UiState.Status.ERROR) error(state.error + " Puedes reintentar con el mismo OTP sin duplicar la transferencia.");
            if (state.status == UiState.Status.SUCCESS) completed(state.data);
        });
    }

    private void displayOtpResult(OtpResult result) {
        boolean demonstration = result.demoOtp != null && !result.demoOtp.trim().isEmpty();
        binding.otpMessage.setText(demonstration
                ? "Código de demostración: " + result.demoOtp.trim() : result.message);
        binding.otpMessage.setTextColor(getColor(demonstration ? R.color.brand_primary : R.color.brand_muted));
        binding.otpMessage.setTypeface(android.graphics.Typeface.DEFAULT, demonstration
                ? android.graphics.Typeface.BOLD : android.graphics.Typeface.NORMAL);
        binding.otpMessage.setTextSize(demonstration ? 16 : 14);
    }

    private void showOtpStep(TransferDraft draft) {
        setTransferStep(2);
        binding.stepLabel.setText("Paso 2 de 2 · Confirma tu transferencia");
        binding.detailsCard.setVisibility(View.GONE);
        binding.otpCard.setVisibility(View.VISIBLE);
        binding.summary.setText(Money.format(draft.amount) + " → cuenta " + draft.destinationId
                + (draft.transferId == null || draft.transferId.isEmpty() ? "" : "\nID de transferencia: " + draft.transferId));
        binding.otpMessage.setText(draft.createdAt > 0 ? "Continúa la transferencia pendiente o solicita un nuevo código si venció." : "");
    }

    private void completed(Movement movement) {
        setTransferStep(3);
        binding.errorText.setVisibility(View.GONE);
        binding.otpCard.setVisibility(View.GONE);
        binding.successCard.setVisibility(View.VISIBLE);
        binding.stepLabel.setText("Operación finalizada");
        String reference = movement.referencia.isEmpty() ? movement.id : movement.referencia;
        double completedAmount = movement.monto != 0 ? Math.abs(movement.monto) : pendingAmount;
        binding.successMessage.setText((reference.isEmpty() ? "" : "Referencia: " + reference + "\n")
                + Money.format(completedAmount));
        AppNotifications.success(this, "Transferencia completada",
                "Enviaste " + Money.format(completedAmount) + (reference.isEmpty() ? "." : ". Referencia " + reference), "transferencia");
        binding.successCard.post(() -> binding.getRoot().smoothScrollTo(0, binding.successCard.getTop()));
    }

    private void resetForm() {
        setTransferStep(1);
        binding.successCard.setVisibility(View.GONE);
        binding.detailsCard.setVisibility(View.VISIBLE);
        binding.otpCard.setVisibility(View.GONE);
        binding.stepLabel.setText("Paso 1 de 2 · Datos de la transferencia");
        binding.amount.setText("");
        binding.otp.setText("");
        binding.errorText.setVisibility(View.GONE);
        if (!recipients.isEmpty() && binding.originSpinner.getSelectedItem() != null) {
            // Destination remains available for convenience; a new OTP always creates a new idempotency key.
        }
    }

    private void setTransferStep(int step) {
        boolean first = step >= 1;
        boolean second = step >= 2;
        binding.stepOne.setBackgroundResource(first ? R.drawable.bg_step_active : R.drawable.bg_step_inactive);
        binding.stepOne.setTextColor(getColor(first ? R.color.white : R.color.brand_muted));
        binding.stepTwo.setBackgroundResource(second ? R.drawable.bg_step_active : R.drawable.bg_step_inactive);
        binding.stepTwo.setTextColor(getColor(second ? R.color.white : R.color.brand_muted));
        binding.stepOneLabel.setTextColor(getColor(first ? R.color.teal : R.color.brand_muted));
        binding.stepTwoLabel.setTextColor(getColor(second ? R.color.teal : R.color.brand_muted));
        binding.stepLine.setBackgroundResource(second ? R.drawable.bg_step_line_active : R.drawable.bg_step_line);
    }

    private void updateAvailable() {
        if (binding.originSpinner.getSelectedItem() instanceof Account) {
            Account account = (Account) binding.originSpinner.getSelectedItem();
            binding.availableText.setText("Disponible: " + Money.format(account.saldo));
        }
    }
    private void setLoading(boolean loading) {
        binding.progress.setVisibility(loading ? View.VISIBLE : View.GONE);
        binding.requestOtpButton.setEnabled(!loading);
        binding.confirmButton.setEnabled(!loading);
        binding.cancelButton.setEnabled(!loading);
    }
    private void error(String message) { binding.errorText.setText(message); binding.errorText.setVisibility(View.VISIBLE); }
    private String value(com.google.android.material.textfield.TextInputEditText input) { return input.getText() == null ? "" : input.getText().toString(); }
}
