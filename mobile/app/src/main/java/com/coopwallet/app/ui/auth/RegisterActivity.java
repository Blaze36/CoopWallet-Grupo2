package com.coopwallet.app.ui.auth;

import android.os.Bundle;
import android.view.View;

import androidx.annotation.Nullable;
import androidx.lifecycle.ViewModelProvider;

import com.coopwallet.app.databinding.ActivityRegisterBinding;
import com.coopwallet.app.ui.BaseActivity;
import com.coopwallet.app.util.FormValidators;
import com.coopwallet.app.util.Ui;
import com.coopwallet.app.util.UiState;

public class RegisterActivity extends BaseActivity {
    private ActivityRegisterBinding binding;
    private AuthViewModel viewModel;
    private String registeredEmail = "";

    @Override protected void onCreate(@Nullable Bundle savedInstanceState) {
        super.onCreate(savedInstanceState);
        setStatusBarIconsDark(false);
        getWindow().getDecorView().setBackgroundColor(getColor(com.coopwallet.app.R.color.brand_primary_dark));
        binding = ActivityRegisterBinding.inflate(getLayoutInflater());
        setContentView(binding.getRoot());
        Ui.toolbar(this, binding.toolbarInclude.getRoot(), getString(com.coopwallet.app.R.string.register));
        viewModel = new ViewModelProvider(this).get(AuthViewModel.class);
        binding.passwordLayout.setEndIconOnClickListener(view -> Ui.togglePassword(binding.password, binding.passwordLayout));
        binding.registerButton.setOnClickListener(view -> register());
        binding.verifyButton.setOnClickListener(view -> verify());
        binding.loginAfterVerify.setOnClickListener(view -> { finish(); });
        observe();
    }

    private void register() {
        String name = value(binding.name), email = value(binding.email), member = value(binding.memberNumber), password = value(binding.password);
        if (!FormValidators.required(name)) { binding.nameLayout.setError("Ingresa tu nombre"); return; }
        if (!FormValidators.email(email)) { binding.emailLayout.setError("Ingresa un correo válido"); return; }
        if (!FormValidators.required(member)) { binding.memberLayout.setError("Ingresa tu número de socio"); return; }
        if (!FormValidators.password(password)) { binding.passwordLayout.setError("Mínimo 8 caracteres, una letra y un número"); return; }
        registeredEmail = email;
        viewModel.register(name, email, password, member);
    }

    private void verify() {
        String code = value(binding.verifyCode);
        if (code.isEmpty()) { binding.codeLayout.setError("Ingresa el código enviado a tu correo"); return; }
        String email = registeredEmail.isEmpty() ? value(binding.email) : registeredEmail;
        viewModel.verifyEmail(email, code);
    }

    private void observe() {
        viewModel.registerState.observe(this, state -> {
            if (state == null) return;
            viewModel.registerState.setValue(null);
            loading(state.isLoading());
            if (state.status == UiState.Status.ERROR) error(state.error);
            if (state.status == UiState.Status.SUCCESS) {
                binding.verifyMessage.setText(state.data + " Enviamos instrucciones a " + registeredEmail + ".");
                binding.verifyCard.setVisibility(View.VISIBLE);
                binding.verifyCard.post(() -> binding.getRoot().smoothScrollTo(0, binding.verifyCard.getTop()));
            }
        });
        viewModel.verifyState.observe(this, state -> {
            if (state == null) return;
            viewModel.verifyState.setValue(null);
            loading(state.isLoading());
            if (state.status == UiState.Status.ERROR) error(state.error);
            if (state.status == UiState.Status.SUCCESS) {
                Ui.toast(this, state.data);
                binding.verifyButton.setEnabled(false);
                binding.verifyCode.setEnabled(false);
                binding.loginAfterVerify.setVisibility(View.VISIBLE);
                binding.errorText.setVisibility(View.GONE);
            }
        });
    }
    private void loading(boolean loading) {
        binding.progress.setVisibility(loading ? View.VISIBLE : View.GONE);
        binding.registerButton.setEnabled(!loading);
        binding.verifyButton.setEnabled(!loading);
    }
    private void error(String message) { binding.errorText.setText(message); binding.errorText.setVisibility(View.VISIBLE); }
    private String value(com.google.android.material.textfield.TextInputEditText input) { return input.getText() == null ? "" : input.getText().toString().trim(); }
}
