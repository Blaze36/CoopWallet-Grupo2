package com.coopwallet.app.ui.auth;

import android.os.Bundle;
import android.view.View;

import androidx.annotation.Nullable;
import androidx.lifecycle.ViewModelProvider;

import com.coopwallet.app.R;
import com.coopwallet.app.databinding.ActivityForgotPasswordBinding;
import com.coopwallet.app.ui.BaseActivity;
import com.coopwallet.app.util.FormValidators;
import com.coopwallet.app.util.Ui;
import com.coopwallet.app.util.UiState;

public class ForgotPasswordActivity extends BaseActivity {
    private ActivityForgotPasswordBinding binding;
    private AuthViewModel viewModel;
    private boolean resetStep;

    @Override protected void onCreate(@Nullable Bundle savedInstanceState) {
        super.onCreate(savedInstanceState);
        setStatusBarIconsDark(false);
        getWindow().getDecorView().setBackgroundColor(getColor(R.color.brand_primary_dark));
        binding = ActivityForgotPasswordBinding.inflate(getLayoutInflater());
        setContentView(binding.getRoot());
        Ui.toolbar(this, binding.toolbarInclude.getRoot(), getString(R.string.forgot_password));
        viewModel = new ViewModelProvider(this).get(AuthViewModel.class);
        binding.passwordLayout.setEndIconOnClickListener(view -> Ui.togglePassword(binding.newPassword, binding.passwordLayout));
        binding.confirmLayout.setEndIconOnClickListener(view -> Ui.togglePassword(binding.confirmPassword, binding.confirmLayout));
        binding.submitButton.setOnClickListener(view -> submit());
        observe();
    }
    private void submit() {
        String email = value(binding.email);
        if (!FormValidators.email(email)) { binding.emailLayout.setError("Ingresa un correo válido"); return; }
        if (!resetStep) viewModel.forgotPassword(email);
        else {
            String code = value(binding.code), password = value(binding.newPassword), confirmation = value(binding.confirmPassword);
            if (code.isEmpty()) { binding.codeLayout.setError("Ingresa el código o token"); return; }
            if (!FormValidators.password(password)) { binding.passwordLayout.setError("Mínimo 8 caracteres, una letra y un número"); return; }
            if (!password.equals(confirmation)) { binding.confirmLayout.setError("Las contraseñas no coinciden"); return; }
            viewModel.resetPassword(email, code, password);
        }
    }
    private void observe() {
        viewModel.forgotState.observe(this, state -> {
            if (state == null) return;
            viewModel.forgotState.setValue(null);
            loading(state.isLoading());
            if (state.status == UiState.Status.ERROR) error(state.error);
            if (state.status == UiState.Status.SUCCESS) {
                resetStep = true;
                binding.title.setText(R.string.reset_password);
                binding.stepLabel.setText("Ingresa el código o token recibido y define una nueva contraseña.");
                binding.codeLayout.setVisibility(View.VISIBLE);
                binding.passwordLayout.setVisibility(View.VISIBLE);
                binding.confirmLayout.setVisibility(View.VISIBLE);
                binding.submitButton.setText(R.string.reset_password);
                binding.errorText.setVisibility(View.GONE);
                binding.email.setEnabled(false);
                Ui.toast(this, state.data);
            }
        });
        viewModel.resetState.observe(this, state -> {
            if (state == null) return;
            viewModel.resetState.setValue(null);
            loading(state.isLoading());
            if (state.status == UiState.Status.ERROR) error(state.error);
            if (state.status == UiState.Status.SUCCESS) {
                Ui.toast(this, state.data);
                finish();
            }
        });
    }
    private void loading(boolean loading) { binding.progress.setVisibility(loading ? View.VISIBLE : View.GONE); binding.submitButton.setEnabled(!loading); }
    private void error(String message) { binding.errorText.setText(message); binding.errorText.setVisibility(View.VISIBLE); }
    private String value(com.google.android.material.textfield.TextInputEditText input) { return input.getText() == null ? "" : input.getText().toString().trim(); }
}
