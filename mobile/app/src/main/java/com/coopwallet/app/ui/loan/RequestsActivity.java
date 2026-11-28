package com.coopwallet.app.ui.loan;

import android.os.Bundle;
import android.view.View;

import androidx.appcompat.app.AlertDialog;
import androidx.lifecycle.ViewModelProvider;
import androidx.recyclerview.widget.LinearLayoutManager;

import com.coopwallet.app.R;
import com.coopwallet.app.data.model.LoanRequest;
import com.coopwallet.app.databinding.ActivityRequestsBinding;
import com.coopwallet.app.databinding.DialogLoanDecisionBinding;
import com.coopwallet.app.ui.BaseActivity;
import com.coopwallet.app.ui.adapter.LoanRequestAdapter;
import com.coopwallet.app.util.AppNotifications;
import com.coopwallet.app.util.Money;
import com.coopwallet.app.util.Roles;
import com.coopwallet.app.util.Ui;
import com.coopwallet.app.util.UiState;

public class RequestsActivity extends BaseActivity {
    private ActivityRequestsBinding binding;
    private LoansViewModel viewModel;
    private LoanRequestAdapter adapter;
    private AlertDialog decisionDialog;
    private DialogLoanDecisionBinding decisionBinding;
    private LoanRequest selected;

    @Override protected void onCreate(Bundle savedInstanceState) {
        super.onCreate(savedInstanceState);
        binding = ActivityRequestsBinding.inflate(getLayoutInflater());
        setContentView(binding.getRoot());
        Ui.toolbar(this, binding.toolbarInclude.getRoot(), getString(R.string.requests));
        viewModel = new ViewModelProvider(this).get(LoansViewModel.class);
        boolean canReview = Roles.canReviewLoans(session.getRole());
        binding.roleInfo.setText(canReview ? "Como oficial de créditos puedes aprobar o rechazar solicitudes con un comentario."
                : "Aquí puedes consultar el estado de tus solicitudes.");
        adapter = new LoanRequestAdapter(canReview, this::showDecision);
        binding.recycler.setLayoutManager(new LinearLayoutManager(this));
        binding.recycler.setAdapter(adapter);
        observe();
        viewModel.loadRequests();
    }

    private void showDecision(LoanRequest request) {
        selected = request;
        decisionBinding = DialogLoanDecisionBinding.inflate(getLayoutInflater());
        decisionBinding.dialogTitle.setText(request.estado.equals("Pendiente") ? "Revisar solicitud" : request.estado);
        decisionBinding.dialogSummary.setText(request.getLoanLabel() + " · " + Money.format(request.monto) + " · " + request.meses + " meses");
        decisionBinding.approveButton.setOnClickListener(view -> submit("Aprobada"));
        decisionBinding.rejectButton.setOnClickListener(view -> submit("Rechazada"));
        decisionDialog = new AlertDialog.Builder(this).setView(decisionBinding.getRoot()).setNegativeButton(R.string.cancel, null).create();
        decisionDialog.show();
    }

    private void submit(String decision) {
        String comment = decisionBinding.comment.getText() == null ? "" : decisionBinding.comment.getText().toString().trim();
        if (comment.length() < 3) { decisionBinding.commentLayout.setError("Explica la decisión en un comentario"); return; }
        decisionBinding.commentLayout.setError(null);
        decisionBinding.approveButton.setEnabled(false);
        decisionBinding.rejectButton.setEnabled(false);
        decisionBinding.progress.setVisibility(View.VISIBLE);
        viewModel.decide(selected.id, decision, comment);
    }

    private void observe() {
        viewModel.getRequests().observe(this, state -> {
            if (state == null) return;
            binding.progress.setVisibility(state.isLoading() ? View.VISIBLE : View.GONE);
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
        viewModel.decision.observe(this, state -> {
            if (state == null) return;
            if (state.status == UiState.Status.ERROR) {
                if (decisionBinding != null) {
                    decisionBinding.progress.setVisibility(View.GONE);
                    decisionBinding.approveButton.setEnabled(true);
                    decisionBinding.rejectButton.setEnabled(true);
                    decisionBinding.dialogSummary.setText(state.error);
                }
                return;
            }
            if (state.status == UiState.Status.SUCCESS) {
                String decision = state.data.estado;
                String comment = state.data.comentario;
                viewModel.decision.setValue(null);
                if (decisionDialog != null) decisionDialog.dismiss();
                String requestId = selected != null ? selected.id : state.data.id;
                AppNotifications.success(this, "Solicitud " + decision.toLowerCase(),
                        "La solicitud " + requestId + " fue " + decision.toLowerCase() + (comment.isEmpty() ? "." : ": " + comment), "prestamo");
                Ui.toast(this, "Decisión registrada");
                viewModel.loadRequests();
            }
        });
    }
}
