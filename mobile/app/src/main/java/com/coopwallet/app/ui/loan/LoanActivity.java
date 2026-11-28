package com.coopwallet.app.ui.loan;

import android.os.Bundle;
import android.view.View;
import android.widget.AdapterView;
import android.widget.ArrayAdapter;

import androidx.appcompat.app.AlertDialog;
import androidx.lifecycle.ViewModelProvider;

import com.coopwallet.app.R;
import com.coopwallet.app.data.model.LoanQuote;
import com.coopwallet.app.data.model.LoanRequest;
import com.coopwallet.app.databinding.ActivityLoanBinding;
import com.coopwallet.app.ui.BaseActivity;
import com.coopwallet.app.util.AppNotifications;
import com.coopwallet.app.util.LoanCalculator;
import com.coopwallet.app.util.Money;
import com.coopwallet.app.util.Ui;
import com.coopwallet.app.util.UiState;

import java.util.ArrayList;
import java.util.List;

public class LoanActivity extends BaseActivity {
    private ActivityLoanBinding binding;
    private LoansViewModel viewModel;
    private LoanQuote quote;
    private double selectedAmount;

    @Override protected void onCreate(Bundle savedInstanceState) {
        super.onCreate(savedInstanceState);
        binding = ActivityLoanBinding.inflate(getLayoutInflater());
        setContentView(binding.getRoot());
        Ui.toolbar(this, binding.toolbarInclude.getRoot(), getString(R.string.loans));
        viewModel = new ViewModelProvider(this).get(LoansViewModel.class);
        setupTerms();
        binding.typeSpinner.setOnItemSelectedListener(new AdapterView.OnItemSelectedListener() {
            @Override public void onItemSelected(AdapterView<?> parent, View view, int position, long id) { setupTerms(); clearQuote(); }
            @Override public void onNothingSelected(AdapterView<?> parent) { }
        });
        binding.termSpinner.setOnItemSelectedListener(new AdapterView.OnItemSelectedListener() {
            @Override public void onItemSelected(AdapterView<?> parent, View view, int position, long id) { clearQuote(); }
            @Override public void onNothingSelected(AdapterView<?> parent) { }
        });
        binding.personalProduct.setOnClickListener(view -> selectProduct(0));
        binding.consumerProduct.setOnClickListener(view -> selectProduct(1));
        binding.simulateButton.setOnClickListener(view -> simulate());
        binding.requestButton.setOnClickListener(view -> confirmRequest());
        binding.requestsButton.setOnClickListener(view -> launch(RequestsActivity.class));
        observe();
    }

    private String type() { return binding.typeSpinner.getSelectedItemPosition() == 1 ? LoanCalculator.CONSUMO : LoanCalculator.PERSONAL; }
    private int months() {
        Object selected = binding.termSpinner.getSelectedItem();
        return selected instanceof Integer ? (Integer) selected : LoanCalculator.defaultTermsFor(type());
    }
    private void setupTerms() {
        List<Integer> terms = new ArrayList<>();
        for (int month = LoanCalculator.minTerms(); month <= LoanCalculator.maxTermsFor(type()); month++) terms.add(month);
        ArrayAdapter<Integer> adapter = new ArrayAdapter<>(this, android.R.layout.simple_spinner_item, terms);
        adapter.setDropDownViewResource(android.R.layout.simple_spinner_dropdown_item);
        binding.termSpinner.setAdapter(adapter);
        int defaultIndex = terms.indexOf(LoanCalculator.defaultTermsFor(type()));
        if (defaultIndex >= 0) binding.termSpinner.setSelection(defaultIndex);
        binding.terms.setText((LoanCalculator.CONSUMO.equals(type()) ? "15%" : "18%") + " anual · Sin comisiones");
        updateProductSelection();
    }

    private void selectProduct(int position) {
        if (binding.typeSpinner.getSelectedItemPosition() != position) binding.typeSpinner.setSelection(position);
        updateProductSelection();
        clearQuote();
    }

    private void updateProductSelection() {
        boolean personal = binding.typeSpinner.getSelectedItemPosition() != 1;
        float density = getResources().getDisplayMetrics().density;
        binding.personalProduct.setStrokeColor(getColor(personal ? R.color.teal : R.color.brand_border));
        binding.personalProduct.setStrokeWidth(Math.round(density * (personal ? 2 : 1)));
        binding.consumerProduct.setStrokeColor(getColor(personal ? R.color.brand_border : R.color.teal));
        binding.consumerProduct.setStrokeWidth(Math.round(density * (personal ? 1 : 2)));
        binding.personalProduct.setContentDescription(getString(R.string.personal_product_title)
                + (personal ? ", " + getString(R.string.selected_product) : ""));
        binding.consumerProduct.setContentDescription(getString(R.string.consumer_product_title)
                + (personal ? "" : ", " + getString(R.string.selected_product)));
    }

    private void clearQuote() { quote = null; binding.resultCard.setVisibility(View.GONE); binding.errorText.setVisibility(View.GONE); }

    private void simulate() {
        Double amount = Money.parse(value(binding.amount));
        if (amount == null || amount <= 0) { binding.amountLayout.setError("Ingresa un monto mayor que cero"); return; }
        selectedAmount = amount;
        clearQuote();
        viewModel.simulate(type(), amount, months());
    }

    private void confirmRequest() {
        if (quote == null) return;
        new AlertDialog.Builder(this).setTitle("Solicitar préstamo prototipo")
                .setMessage("Solicitarás " + Money.format(selectedAmount) + " a " + quote.meses
                        + " meses. Esta app es un prototipo y no constituye una oferta real de crédito. ¿Continuar?")
                .setNegativeButton(R.string.cancel, null)
                .setPositiveButton(R.string.request_loan, (dialog, which) -> viewModel.request(quote.tipo, selectedAmount, quote.meses))
                .show();
    }

    private void observe() {
        viewModel.getSimulation().observe(this, state -> {
            if (state == null) return;
            viewModel.simulation.setValue(null);
            binding.progress.setVisibility(state.isLoading() ? View.VISIBLE : View.GONE);
            binding.simulateButton.setEnabled(!state.isLoading());
            Ui.visible(binding.errorText, state.status == UiState.Status.ERROR);
            if (state.status == UiState.Status.ERROR) binding.errorText.setText(state.error);
            if (state.status == UiState.Status.SUCCESS) {
                quote = state.data;
                binding.monthlyPayment.setText(Money.format(quote.cuotaMensual));
                binding.totalPayment.setText(Money.format(quote.totalPagar));
                binding.totalInterest.setText(Money.format(quote.intereses));
                java.math.BigDecimal annualPercent = quote.tasaAnual.compareTo(java.math.BigDecimal.ONE) <= 0
                        ? quote.tasaAnual.multiply(new java.math.BigDecimal("100")) : quote.tasaAnual;
                binding.quoteDetails.setText(quote.meses + " cuotas mensuales · Tasa " + annualPercent.stripTrailingZeros().toPlainString()
                        + "% anual · Sin comisiones");
                binding.resultCard.setVisibility(View.VISIBLE);
                binding.resultCard.post(() -> binding.getRoot().smoothScrollTo(0, binding.resultCard.getTop()));
            }
        });
        viewModel.info.observe(this, message -> { if (message != null) { Ui.toast(this, message); viewModel.info.setValue(null); } });
        viewModel.created.observe(this, state -> {
            if (state == null) return;
            viewModel.created.setValue(null);
            binding.progress.setVisibility(state.isLoading() ? View.VISIBLE : View.GONE);
            binding.requestButton.setEnabled(!state.isLoading());
            Ui.visible(binding.errorText, state.status == UiState.Status.ERROR);
            if (state.status == UiState.Status.ERROR) binding.errorText.setText(state.error);
            if (state.status == UiState.Status.SUCCESS) {
                LoanRequest request = state.data;
                AppNotifications.success(this, "Solicitud de préstamo enviada",
                        request.getLoanLabel() + " por " + Money.format(request.monto) + ". Estado: " + request.estado, "prestamo");
                new AlertDialog.Builder(this).setTitle("Solicitud enviada")
                        .setMessage("Tu solicitud quedó registrada como " + request.estado + ". Puedes seguir su estado en Solicitudes.")
                        .setPositiveButton(R.string.requests, (dialog, which) -> launch(RequestsActivity.class))
                        .setNegativeButton(R.string.close, null).show();
                clearQuote();
            }
        });
    }
    private String value(com.google.android.material.textfield.TextInputEditText input) { return input.getText() == null ? "" : input.getText().toString(); }
}
