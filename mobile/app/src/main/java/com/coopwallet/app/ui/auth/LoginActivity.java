package com.coopwallet.app.ui.auth;

import android.content.Intent;
import android.os.Bundle;
import android.view.View;

import androidx.annotation.Nullable;
import androidx.lifecycle.ViewModelProvider;

import com.coopwallet.app.BuildConfig;
import com.coopwallet.app.R;
import com.coopwallet.app.data.SessionManager;
import com.coopwallet.app.databinding.ActivityLoginBinding;
import com.coopwallet.app.ui.BaseActivity;
import com.coopwallet.app.ui.main.MainActivity;
import com.coopwallet.app.util.BiometricGate;
import com.coopwallet.app.util.FormValidators;
import com.coopwallet.app.util.Ui;
import com.coopwallet.app.util.UiState;

public class LoginActivity extends BaseActivity {
    private ActivityLoginBinding binding;
    private AuthViewModel viewModel;

    @Override protected void onCreate(@Nullable Bundle savedInstanceState) {
        super.onCreate(savedInstanceState);
        setStatusBarIconsDark(false);
        getWindow().getDecorView().setBackgroundColor(getColor(com.coopwallet.app.R.color.brand_primary_dark));
        binding = ActivityLoginBinding.inflate(getLayoutInflater());
        setContentView(binding.getRoot());
        viewModel = new ViewModelProvider(this).get(AuthViewModel.class);
        binding.apiUrl.setText(session.getBaseUrl());
        binding.apiUrl.setOnFocusChangeListener((view, focused) -> {
            if (!focused) saveTestingUrlQuietly();
        });
        binding.loginButton.setOnClickListener(view -> login());
        binding.registerLink.setOnClickListener(view -> {
            if (saveTestingUrlQuietly()) startActivity(new Intent(this, RegisterActivity.class));
        });
        binding.forgotLink.setOnClickListener(view -> {
            if (saveTestingUrlQuietly()) startActivity(new Intent(this, ForgotPasswordActivity.class));
        });
        binding.passwordLayout.setEndIconOnClickListener(view -> Ui.togglePassword(binding.password, binding.passwordLayout));
        if (BuildConfig.DEBUG) {
            binding.demoButton.setVisibility(View.VISIBLE);
            binding.demoButton.setOnClickListener(view -> {
                binding.email.setText(getString(R.string.demo_email));
                binding.password.setText(getString(R.string.demo_password));
                binding.apiUrl.setText(BuildConfig.API_BASE_URL);
                binding.emailLayout.setError(null);
                binding.passwordLayout.setError(null);
                binding.apiUrlLayout.setError(null);
                hideError();
                Ui.toast(this, "Datos de demostración cargados");
            });
        }
        binding.biometricButton.setVisibility(session.isLoggedIn() && BiometricGate.available(this) ? View.VISIBLE : View.GONE);
        binding.biometricButton.setOnClickListener(view -> BiometricGate.authenticate(this, new BiometricGate.Result() {
            @Override public void success() { openHome(); }
            @Override public void failed(String message) { showError(message); }
            @Override public void unavailable() { showError("No hay biometría disponible en este dispositivo."); }
        }));
        String message = getIntent().getStringExtra("message");
        if (message != null) showError(message);
        observe();
        requestNotificationPermission();
    }

    private boolean saveTestingUrlQuietly() {
        String raw = binding.apiUrl.getText() == null ? "" : binding.apiUrl.getText().toString().trim();
        if (raw.isEmpty()) raw = BuildConfig.API_BASE_URL;
        if (!raw.toLowerCase(java.util.Locale.ROOT).matches("^https?://.*")) raw = "https://" + raw;
        if (android.net.Uri.parse(raw).getHost() == null) {
            showError("Ingresa una URL de servidor válida, por ejemplo https://api.ejemplo.com");
            return false;
        }
        String value;
        try {
            value = SessionManager.normalizeUrl(raw);
        } catch (IllegalArgumentException invalidUrl) {
            showError(invalidUrl.getMessage());
            return false;
        }
        session.setBaseUrl(value);
        return true;
    }

    private void login() {
        if (!saveTestingUrlQuietly()) return;
        String email = value(binding.email);
        String password = value(binding.password);
        if (!FormValidators.email(email)) { binding.emailLayout.setError("Ingresa un correo válido"); return; }
        if (password.isEmpty()) { binding.passwordLayout.setError("Ingresa tu contraseña"); return; }
        hideError();
        viewModel.login(email, password, session.getBaseUrl());
    }

    private void observe() {
        viewModel.loginState.observe(this, state -> {
            if (state == null) return;
            viewModel.loginState.setValue(null);
            setLoading(state.isLoading());
            if (state.status == UiState.Status.ERROR) showError(state.error);
            if (state.status == UiState.Status.SUCCESS) openHome();
        });
    }
    private void setLoading(boolean loading) {
        binding.progress.setVisibility(loading ? View.VISIBLE : View.GONE);
        binding.loginButton.setEnabled(!loading);
    }
    private void openHome() {
        startActivity(new Intent(this, MainActivity.class));
        finish();
    }
    private String value(com.google.android.material.textfield.TextInputEditText input) {
        return input.getText() == null ? "" : input.getText().toString().trim();
    }
    private void showError(String message) {
        binding.errorText.setText(message);
        binding.errorText.setVisibility(View.VISIBLE);
    }
    private void hideError() { binding.errorText.setVisibility(View.GONE); }
}
